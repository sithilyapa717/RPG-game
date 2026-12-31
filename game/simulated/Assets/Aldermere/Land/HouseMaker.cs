using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    // Only the nearest houses need their furniture, collision and working door.
    public static class HouseMaker
    {
        public static GameObject Build(Transform parent,string name,Kit kit,Material paint)
        {
            var g=new GameObject(name);
            g.transform.SetParent(parent,false);
            g.AddComponent<MeshFilter>().sharedMesh=kit.Bake(name);
            g.AddComponent<MeshRenderer>().sharedMaterial=paint;
            foreach(var box in kit.Colliders)
            {
                var c=g.AddComponent<BoxCollider>();
                c.center=box.at;
                var d=box.turn*box.size;
                c.size=new Vector3(Mathf.Abs(d.x),Mathf.Abs(d.y),Mathf.Abs(d.z));
            }
            return g;
        }
        public static void Release(GameObject root)
        {
            if(!root) return;
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)) Object.Destroy(f.sharedMesh);
            root.SetActive(false);
            Object.Destroy(root);
        }
        public static Kit House(List<FlatPlan> floors)
        {
            var site=floors[0].House;
            float x=site.Hx,z=site.Hz,h=FlatPlan.Height;
            var k=new Kit();
            int roof=new[]{Kit.Clay,Kit.Slate,Kit.Teal}[floors[0].Style%3];
            k.Plinth(x,z,.2f);
            k.Step(0,z,2);
            foreach(var f in floors)
            using(k.In(new Vector3(0,.2f+h*f.Floor,0)))
            {
                int wall=(f.Style%3==0)?Kit.Cream:Kit.Plaster;
                if(f.Floor>0) k.Wall(0,-.075f,0,2*x,.15f,2*z,Kit.Plank);
                var window=new Kit.Gap(x*.61f,.93f,2.11f,1.17f);
                var left=new Kit.Gap(-window.X,.93f,2.11f,1.17f);
                var front=f.Floor==0?new[]{left,new Kit.Gap(0,0,2.22f,1.48f),window}:new[]{left,window};
                using(k.In(new Vector3(0,0,z-.1f)))
                {
                    k.Side(2*x,h,.2f,wall,front);
                    k.Frame(2*x,0,h,Kit.Timber,1.8f,true,front);
                    foreach(var w in new[]{left,window})
                    {
                        k.Box(w.X,.92f,.1f,1.39f,.1f,.36f,Kit.Oak);
                        k.Box(w.X,1.52f,0,.045f,1.2f,.08f,Kit.Timber);
                        k.Box(w.X,1.68f,0,1.17f,.05f,.08f,Kit.Timber);
                        k.Box(w.X+Mathf.Sign(w.X)*.81f,1.52f,.13f,.38f,1.2f,.09f,roof);
                    }
                }
                using(k.In(new Vector3(0,0,-z+.1f),180)) k.Side(x*2,h,.2f,wall,left,window);
                foreach(int sign in new[]{-1,1})
                {
                    using(k.In(new Vector3(sign*(x-.1f),0,0),90*sign))
                        k.Side(z*2,h,.2f,wall,new Kit.Gap(0,1.05f,2.1f,1.15f));
                    k.Box(sign*x,h-.1f,0,.16f,.2f,2*z,Kit.Timber);
                    k.Box(sign*x,h/2,z,h*.065f,h,.21f,Kit.Timber);
                }
                k.Box(0,h-.1f,z,x*2,.2f,.18f,Kit.Timber);
                // Shared threshold rune, with a clear path to the rear room.
                k.Tube(0,.018f,z-.94f,.56f,.025f,Kit.Brass,12);
                k.Tube(0,.036f,z-.94f,.46f,.024f,Kit.Teal,12);
                Furnish(k,f);
            }
            float eave=.2f+h*floors.Count;
            k.Roof(x,z,eave,2.15f,roof,Kit.Cream,solid:false);
            k.Chimney(-x+.65f,z-1.5f, eave-.6f, eave+2.25f,Kit.Brick);
            return k;
        }
        static void Furnish(Kit k,FlatPlan f)
        {
            float x=f.House.Hx,z=f.House.Hz,s=f.Side;
            int cloth=new[]{Kit.Rust,Kit.Green,Kit.Teal,Kit.Plum,Kit.Navy}[f.Style%5];
            using(k.In(new Vector3(0,0,f.Partition)))
                k.Side(2*x-.4f,2.66f,.11f,Kit.Oak,new Kit.Gap(0,0,2.18f,1.3f));
            for(int i=0;i<f.Members.Count;i++)
            {
                float bx=f.BedX(i), y=f.BedY(i), bz=f.BedZ;
                k.Wall(bx,y-.14f,bz,.94f,.22f,1.96f,Kit.Oak);
                k.Box(bx,y,bz,.9f,.12f,1.9f,Kit.Cream);
                k.Box(bx,y+.07f,bz+.23f,.91f,.08f,1.33f,cloth);
                k.Box(bx,y+.12f,bz-.67f,.62f,.16f,.37f,Kit.White);
                foreach(int a in new[]{-1,1}) foreach(int b in new[]{-1,1})
                    k.Box(bx+a*.43f,y/2,bz+b*.9f,.07f,y,.07f,Kit.Timber);
            }
            float tx=f.TableX*s,tz=f.TableZ;
            k.Box(tx,.77f,tz,f.TableWidth,.09f,f.TableDepth,Kit.Plank);
            k.Solid(tx,.4f,tz,f.TableWidth,.8f,f.TableDepth);
            foreach(int a in new[]{-1,1})
            {
                foreach(int b in new[]{-1,1}) k.Box(tx+a*f.TableWidth*.4f,.37f,tz+b*f.TableDepth*.38f,.07f,.74f,.07f,Kit.Timber);
                float cx=tx+a*.29f, cz=tz+f.TableDepth/2+.32f;
                k.Wall(cx,.24f,cz,.42f,.46f,.4f,Kit.Wood);
                k.Box(cx,.7f,cz+.18f,.42f,.48f,.06f,Kit.Oak);
                k.Tube(cx,.84f,tz,.13f,.05f,Kit.Cream);
                k.Ball(cx,.91f,tz,.14f,.12f,.14f,a==1?Kit.Red:Kit.Straw);
            }
            float hearth=-s*(x-.61f);
            k.Wall(hearth,.41f,z-1.28f,.74f,.82f,1.76f,Kit.Brick);
            k.Box(hearth,.84f,z-1.28f,.8f,.08f,1.8f,Kit.StoneDark);
            k.Box(hearth+s*.38f,.36f,z-1.28f,.04f,.51f,1f,Kit.Soot);
            foreach(int side in new[]{-1,1})
                k.Box(hearth+s*.41f,.22f,z-1.28f+side*.13f,.08f,.11f,.58f,Kit.Wood,Quaternion.Euler(22*side,0,0));
            k.Tube(hearth,1.04f,z-1.5f,.25f,.33f,Kit.Iron);
            k.Tube(hearth,1.21f,z-1.5f,.215f,.02f,Kit.Rust);
            k.Box(hearth,1.67f,z-1.3f,.55f,.09f,1.6f,Kit.Oak);
            for(int i=0;i<4;i++) k.Tube(hearth,1.85f,z-.76f-i*.33f,.115f,.27f,i%2==0?Kit.Clay:Kit.Sand);
            float wash=-s*(x-.86f),wz=f.Partition+.81f;
            k.Wall(wash,.88f,wz+.6f,1.31f,1.76f,.09f,Kit.Plank);
            k.Tube(wash,.29f,wz,.37f,.58f,Kit.Plank);
            k.Tube(wash,.55f,wz,.38f,.075f,Kit.Iron);
            k.Box(wash,1.6f,wz+.54f,.49f,.48f,.04f,Kit.Cream);
            k.Tube(wash,.61f,wz,.31f,.03f,Kit.Ice);
            if(f.Members.Any(m=>m.Age>=65))
            {
                // A high-backed seat by the light, with a stool and folded shawl.
                k.Wall(tx,.24f,z-.61f,.62f,.46f,.58f,Kit.Timber);
                k.Box(tx,.84f,z-.36f,.64f,.9f,.1f,Kit.Wood);
                k.Box(tx,.52f,z-.6f,.58f,.12f,.5f,cloth);
                k.Box(tx,1.15f,z-.29f,.31f,.32f,.05f,Kit.Straw);
            }
            else if(f.Style%2==0) k.Crate(tx,0,z-.57f,.56f);
            else k.Barrel(tx,0,z-.59f,.29f,.58f);
            if(f.Members.Any(m=>m.Job=="weaver"))
            {
                for(int i=-1;i<=1;i++)
                    k.Tube(tx+i*.22f,.98f,tz+.2f,.08f,.28f,i==0?Kit.Teal:cloth);
            }
            else if(f.Members.Any(m=>m.Job=="clerk" || m.Job=="learner"))
            {
                k.Box(tx,.84f,tz-.15f,.24f,.05f,.22f,Kit.Brown);
                k.Box(tx,.87f,tz-.15f,.22f,.02f,.2f,Kit.Cream);
            }
            k.Beam(new Vector3(0,2.8f,.1f),new Vector3(0,2.35f,.1f),.035f,Kit.Iron);
            k.Tube(0,2.3f,.1f,.2f,.08f,Kit.Brass);
            k.Tube(0,2.18f,.1f,.15f,.2f,Kit.Lit);
            k.Box(0,.014f,.12f,1.2f,.02f,1.6f,cloth);
            k.Box(0,.028f,.12f,1.08f,.015f,1.46f,Kit.Sand);
        }
    }
}
