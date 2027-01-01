using System;
using System.Linq;
using UnityEngine;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using static System.MathF;

static class Proof
{
    static readonly (float x,float z)[][] objects = {
        new[]{(2.6f,-2f),(0f,-.4f),(-2.8f,-2.2f),(3f,1.4f),(-3f,1.4f)},
        new[]{(-2.6f,-2f),(2.6f,-2f),(0f,-2.4f)},
        new[]{(2.4f,-2f),(-.4f,.6f),(-2.8f,-2f)},
        new[]{(3f,-2.4f),(0f,-1.6f),(-3.2f,-2.4f),(2.8f,1f),(1.4f,1.6f),(-1.4f,1.6f),(-2.8f,1f)},
        new[]{(1.6f,-1.6f),(-1.8f,-1.8f),(-2.8f,1f)},
        new[]{(0f,-1.8f),(-2.8f,-2f)},
        new[]{(1.9f,-1.6f),(-1.9f,-1.6f),(0f,-1.8f),(-.9f,.6f),(.9f,.6f)}
    };
    static Vector3 V(float x,float y,float z)=>new Vector3(x,y,z);
    static int Main(string[] args)
    {
        var builds=new Action<Place>[] {Quarter.Smithy,Quarter.Storehouse,Quarter.FoodShop,Quarter.Tavern,
            Quarter.WeaverShop,Quarter.LetterOffice,Quarter.SmallHome1,Quarter.SmallHome2,Quarter.SmallHome3};
        const int w=480,h=340;
        var rgb=new byte[9*w*h*3];
        int bad=0;
        for(int i=0;i<9;i++)
        {
            Kit.Plain=false; var p=new Place();builds[i](p);
            Kit.Plain=true; var q=new Place();builds[i](q);
            var m=p.K.Bake("near"); var f=q.K.Bake("far");
            var items=objects[Math.Min(i,6)];
            var name=builds[i].Method.Name;
            void Check(bool b,string s) { if(!b){Console.WriteLine(name+" ERROR "+s);bad++;} }
            float door=i<2?2.6f:i<5?1.6f:i<6?1.5f:1.4f;
            Check(p.Hx==(i<6?4.4f:3.3f)&&p.Hz==(i<6?3.7f:3f),"size");
            Check(p.K.Vertices/3<=(i<6?5000:3500)&&q.K.Vertices*8<=p.K.Vertices,"budget");
            Check(p.Stations.Count==1&&p.Stations[0].Use=="door","station");
            float min=9;
            // Distance to the planar bounding box of each triangle, conservative on diagonals.
            void Bounds(Vector3 a,Vector3 b,string part)
            {
                if(b.y<=.1001f||a.y>=2.45f-.0001f)return;
                if(a.z<p.Hz+.55f && b.z>p.Hz-.25f && a.x<door/2-.001f && b.x>-door/2+.001f)
                    Check(false,"door "+part+" "+a.x+","+a.y+","+a.z);
                if(a.y>=2.3f)return;
                foreach(var (x,z) in items)
                {
                    float dx=Max(0,Max(a.x-x,x-b.x)),dz=Max(0,Max(a.z-z,z-b.z));
                    float r=Sqrt(dx*dx+dz*dz);
                    if(r<min && r<.74999f) Check(false,$"{part} near {x},{z}, distance {r:F3} at {a.x:F2},{a.y:F2},{a.z:F2}");
                    min=Min(min,r);
                }
            }
            foreach(var (at,size,turn) in p.K.Colliders)
            {
                var b=Vector3.zero;
                for(int s=-1;s<=1;s+=2) for(int t=-1;t<=1;t+=2) for(int u=-1;u<=1;u+=2)
                    b=Vector3.Max(b,turn*V(size.x*s,size.y*t,size.z*u)/2);
                Bounds(at-b,at+b,"solid");
            }
            for(int j=0;j<m.V.Count;j+=3)
            {
                var a=m.V[j];var b=m.V[j+1];var c=m.V[j+2];
                Bounds(Vector3.Min(a,Vector3.Min(b,c)),Vector3.Max(a,Vector3.Max(b,c)),"face");
            }
            Console.WriteLine($"{name} | {items.Length} reserves, min {min:F3} m | {p.K.Vertices/3} / {q.K.Vertices/3}");
            if(args.Length==0) continue;
            var scene=new Scene();
            scene.Quad(V(-18,0,-18),V(-18,0,18),V(18,0,18),V(18,0,-18),0x988b7f);
            scene.Add(args[0]=="far"?f:m,Vector3.zero,0);scene.Shadows();
            var view=args[0]=="inside"?scene.Render(V(i==0||i==2?-1.57f:.3f,1.7f,-p.Hz+1.83f),V(-.33f,1.58f,p.Hz),81,w,h):
                args[0]=="far"?scene.Render(V(-8,6.2f,16),V(0,i==3?5:3.5f,0),i==3?47:38,w,h):
                scene.Render(V(3,1.7f,p.Hz+19.8f),V(0,i==3?5:3.5f,0),i==3?34:28,w,h);
            for(int y=0;y<h;y++) Buffer.BlockCopy(view,y*w*3,rgb,((i/3*h+y)*3*w+i%3*w)*3,w*3);
        }
        if(args.Length!=0) Scene.Png("pictures/"+args[0]+".png",rgb,3*w,3*h);
        return bad==0?0:1;
    }
}
