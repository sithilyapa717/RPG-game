using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        static void Arch(Kit k,float x,float z)
        {
            if(Plain){Face(k,x,1.69f,z+.04f,3,3.38f,Soot);return;}
            using(k.In(V(x,0,z)))
            {
                Vector3 Arc(int i,float r,float d)=>V(Cos(i*PI/10)*r,2.55f+Sin(i*PI/10)*r*.69f,d);
                for(int i=0;i<10;i++)
                {
                    var a=Arc(i,1.5f,0);var b=Arc(i+1,1.5f,0);
                    foreach(float d in new[]{0f,-.24f})
                    {
                        var u=Arc(i,1.5f,d);var v=Arc(i+1,1.5f,d);
                        if(d<0)(u,v)=(v,u);
                        k.Quad(v,u,V(u.x,3.6f,d),V(v.x,3.6f,d),Stone);
                    }
                    k.Quad(a,b,Arc(i+1,1.5f,-.24f),Arc(i,1.5f,-.24f),StoneDark);
                    if(!Plain)k.Quad(Arc(i,1.8f,.05f),Arc(i+1,1.8f,.05f),Arc(i+1,1.5f,.05f),Arc(i,1.5f,.05f),i==4||i==5?StonePale:StoneLight);
                }
                if(Plain){Face(k,0,1.8f,-.27f,3,3.6f,Soot);return;}
                foreach(int s in S)
                {
                    k.Box(1.69f*s,2.52f,.04f,.57f,.21f,.43f,StonePale);
                    k.Wall(s*1.95f,1.24f,.13f,.82f,2.46f,.18f,Rust);
                    foreach(float h in new[]{.32f,2.11f})Face(k,1.95f*s,h,.25f,.82f,.13f,Iron);
                    Face(k,s*1.94f,1.21f,.24f,.05f,2.4f,Timber);
                }
            }
        }
        public static void ForgeHouse(Place p)
        {
            var k=p.K;
            using(Base(p,6,5.5f,StoneLight))
            {
                Walls(p,4.6f,Stone,-2.4f);
                Front(p,4.6f,Stone,new Gap(-2.7f,0,3.6f,3),new Gap(2.7f,0,3.6f,3));
                foreach(int s in S)Arch(k,2.7f*s,5.5f);
                Upper(p,4.6f,3.25f,0,3);
                Roof(p,7.85f,4.8f,Tile,true);
                Monitor(k,-1.1f,12.8f,0,4.2f,1.5f,Rust);
                Hearth(k,2.63f,-3.83f,15.25f,true);
                if(Plain)return;
                Curtain(p,-.15f,-3.65f);
                Lamp(p,-2.5f,1,4.4f);Lamp(p,2.3f,.1f,4.4f);
                foreach(int s in S)
                {
                    float x=s<0?-2.14f:3.5f, z=s<0?2.85f:2.3f;
                    k.Tube(x,.33f,z,.42f,.66f,Oak,8,.37f);
                    k.Box(x,.7f,z,.85f,.12f,.56f,Iron);
                    k.Box(x,.88f,z,.49f,.31f,.4f,Steel);
                    k.Box(x,1.07f,z,1.01f,.16f,.49f,Steel);
                    k.Tube(x+.69f,1.06f,z,.17f,.53f,Silver,6,.025f,Q(0,0,-90));
                    k.Solid(x,.59f,z,1.21f,1.18f,.71f);
                    p.Stand("work",x,z-.98f,0);
                }
                p.Stand("work",2.5f,-2.36f,180);
                Trough(k,4.4f,-.94f,2.2f);
                k.Wall(4.94f,.48f,-3.89f,1.25f,.96f,1.13f,Wood);
                for(int i=0;i<4;i++)k.Box(4.92f,1.01f+i*.16f,-3.89f,1.42f,.17f,1.09f,i%2==0?Dark:Rust,null,.81f);
                k.Beam(V(4.4f,1.58f,-4),V(5.34f,1.96f,-2.76f),.12f,Oak);
                using(k.In(V(5.7f,0,1.76f),-90))
                {
                    k.Box(0,1.67f,0,3.08f,.21f,.2f,Oak);
                    for(int i=-2;i<=2;i++)
                    {
                        k.Box(i*.57f,1.32f,.14f,.09f,.94f,.12f,Wood);
                        k.Box(i*.57f,1.72f,.17f,.42f,.18f,.17f,Steel);
                    }
                }
                foreach(int s in S)
                {
                    k.Box(-3.08f,.12f,-2.72f+s*.91f,1.65f,.22f,.16f,Oak);
                    foreach(int t in S)k.Box(-3.08f+t*.74f,.33f,-2.72f+s*.91f,.12f,.66f,.16f,Wood);
                }
                for(int i=0;i<6;i++)k.Box(-3.6f+i*.21f,.4f,-2.72f,.16f,.36f,2.64f,Steel);
                k.Solid(-3.08f,.3f,-2.72f,1.53f,.6f,2.64f);
                Counter(k,0,3.75f,1.94f);
                for(int i=-3;i<=3;i++)
                {
                    k.Box(i*.27f,1.72f,4.06f,.07f,1.28f,.08f,Iron);
                    k.Tube(i*.27f,2.43f,4.06f,.103f,.23f,Steel,4,0);
                }
                foreach(float y in new[]{1.29f,2.1f}) k.Box(0,y,4.06f,1.78f,.09f,.1f,Iron);
                foreach(int s in S)
                {
                    p.Stand("visit",s*1.63f,3.8f,-90*s);
                    foreach(int t in S) k.Beam(V(s*.5f+t*.16f,2.16f,4.16f),V(s*.5f-t*.09f,1.38f,4.22f),.06f,Silver);
                }
            }
        }
        internal static void Loom(Place p,float x,float z,int cloth)
        {
            var k=p.K;
            using(k.In(V(x,0,z)))
            {
                foreach(int s in S)
                {
                    k.Box(s*1.08f,1.18f,0,.15f,2.36f,.18f,Wood);
                    k.Box(s*1.08f,.13f,0,.19f,.24f,1.4f,Timber);
                    k.Box(s*1.08f,.91f,.29f,.15f,.18f,.83f,Wood);
                    k.Beam(V(s*1.08f,.14f,-.58f),V(s*1.08f,1.55f,0),.13f,Oak);
                }
                k.Box(0,2.29f,0,2.43f,.19f,.24f,Timber);
                foreach(float y in new[]{.9f,1.95f})k.Tube(0,y,y<1?.48f:0,.123f,2.42f,Plank,6,-1,Q(0,0,90));
                k.Box(0,1.29f,.29f,1.9f,.91f,.06f,cloth,Q(-24));
                k.Box(0,.62f,.55f,1.84f,.63f,.05f,cloth);
                for(int i=-6;i<=6;i++) Face(k,i*.14f,1.81f,.084f,.044f,.32f,Cream);
                k.Box(0,.45f,.59f,1.84f,.07f,.04f,Straw);
                k.Solid(0,1.14f,0,2.27f,2.28f,1.29f);
                p.Stand("work",0,1.25f,180);
            }
        }
        public static void LoomHall(Place p)
        {
            var k=p.K;
            using(Base(p,7,5.5f))
            {
                Walls(p,4.8f,Plaster,2.6f);
                Front(p,4.8f,Plaster,new Gap(0,0,3.1f,2.4f),new Gap(-4.25f,.75f,3.76f,4.55f),new Gap(4.25f,.75f,3.76f,4.55f));
                Entry(k,0,5.5f,2.4f,3.1f,Rust);
                Upper(p,4.8f,3.35f,.35f,3,Plaster,true);
                Roof(p,8.15f,5.4f,Tile,false,.35f,Tile);
                foreach(int s in S)
                {
                    Lights(k,4.25f*s,5.5f,4.55f,.75f,3.01f,5);
                    k.Box(4.29f*s,5.52f,6.07f,1.86f,2.36f,.09f,s>0?Teal:Plum);
                    if(!Plain)
                    {
                        k.Box(4.29f*s,6.73f,6.04f,2.47f,.14f,.16f,Oak);
                        foreach(int t in S)k.Box(4.29f*s+t*1.12f,6.73f,5.97f,.106f,.15f,.44f,Iron);
                        foreach(float y in new[]{4.53f,4.72f}) Face(k,4.29f*s,y,6.137f,1.86f,.085f,Straw);
                    }
                }
                k.Box(0,3.83f,5.66f,1.72f,.52f,.16f,Red);
                if(Plain)return;
                foreach(int s in S)k.Tri(V(s*.85f,3.83f-s*.26f,5.74f),V(s*1.31f,3.83f,5.74f),V(s*.85f,3.83f+s*.26f,5.74f),Red);
                k.Box(0,3.83f,5.78f,1.53f,.1f,.13f,Wood);k.Box(0,3.83f,5.82f,.9f,.31f,.16f,Cream);
                Curtain(p,-1,-3.65f);
                Lamp(p,2,1,4.6f);Lamp(p,-2,-1,4.6f);
                Loom(p,-3.64f,2.58f,Red);Loom(p,-3.64f,-1.22f,Teal);
                Loom(p,4.83f,2.58f,Plum);Loom(p,4.83f,-1.22f,Gold);
                Table(k,1.27f,1.15f,2.26f,1.1f);
                Mat(k,1.27f,.955f,1.17f,2.04f,.96f,Teal);
                k.Box(1.27f,.99f,.82f,2.13f,.08f,.12f,Kit.Light);
                p.Stand("work",1.5f,0,0);
                foreach(int s in S)p.Stand("visit",1.27f+s*.61f,2.32f,180);
                Rack(k,-3.64f,-4.91f,2.8f,4,(i,y)=>{
                    for(int j=-2;j<=2;j++)k.Tube(j*.47f,y+.18f,0,.194f,.36f,new[]{Plum,Cream,Teal,Red}[i],6);
                });
                using(k.In(V(5.11f,0,-4.87f)))
                {
                    k.Wall(0,1,0,2.72f,2,.17f,Wood);
                    foreach(int s in S)for(int i=0;i<4;i++)k.Box(s*1,.38f+i*.42f,.21f,.09f,.09f,.42f,Oak);
                    for(int i=0;i<7;i++) Stripe(k,i%2==0?-1:1,.37f+i*.21f,i%2==0?1:-1,.58f+i*.21f,.32f,.06f,Straw);
                }
            }
        }
    }
}
