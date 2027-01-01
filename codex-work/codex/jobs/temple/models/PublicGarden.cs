using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        const int Leaf=46, Lime=47;
        // Broad folded leaves and faceted flower heads.
        static void Sprig(Kit k,float x,float y,float z,float size,int c,int flower=-1)
        {
            if(Plain) return;
            using(k.In(V(x,y,z),0,size))
            {
                for(int i=0;i<5;i++)
                {
                    using(k.In(Vector3.zero,i*72))
                    {
                        var a=V(0,0,0);var b=V(-.31f,.42f,.4f);var d=V(.31f,.42f,.4f);
                        var t=V(0,i%2==0?.87f:.64f,.77f);
                        k.Tri(a,b,t,c);k.Tri(t,b,a,c);
                        k.Tri(a,t,d,i%2==0?Leaf:c);k.Tri(d,t,a,i%2==0?Leaf:c);
                    }
                }
                k.Tube(0,.4f,0,.35f,.82f,c,5,.45f);
                if(flower<0) return;
                k.Tube(0,1,0,.074f,.59f,Leaf,3);
                k.Tube(0,1.25f,0,.16f,.22f,flower,5,.36f);
                k.Tube(0,1.44f,0,.36f,.16f,flower,5,.13f);
            }
        }
        static void FlowerBed(Kit k,float x,float z,int s)
        {
            if(Plain) return;
            for(int i=-1;i<=1;i++)
            {
                Sprig(k,x,.65f,z+1.48f*i,1.13f,i==0?Green:Lime);
                foreach(int u in Both) Sprig(k,x+u*1.35f,.65f,z+i*1.49f,.77f,i==0?Lime:Green,
                    i==0?White:s>0?Lit:Orange);
            }
        }
        static void Stage(Place p)
        {
            var k=p.K;
            using(k.In(V(0,0,-3.16f)))
            {
                var angle=Quaternion.Euler(0,22.5f,0);
                k.Tube(0,.36f,0,4.34f,.38f,StonePale,8,-1,angle);
                k.Tube(0,4.68f,0,4.79f,.34f,Brown,8,-1,angle);
                k.Tube(0,6.19f,0,4.89f,2.76f,Slate,8,.41f,angle);
                k.Tube(0,7.59f,0,.48f,.26f,Gold,8,.15f);
                k.Ball(0,7.8f,0,.52f,.45f,.52f,Gold,6,3);
                // Narrower strips at the corners match the octagon under the rail.
                foreach(var strip in new[]{(4f,1.66f),(3.77f,1.9f),(3.53f,2.14f),(3.29f,2.38f),(3.05f,2.62f),(2.83f,2.83f),(2.62f,3.05f),(2.38f,3.29f),(2.14f,3.53f),(1.9f,3.77f),(1.66f,4f)})
                {
                    k.Solid(0,.36f,0,2*strip.Item1,.38f,2*strip.Item2);
                    p.Floor(0,-3.16f,strip.Item1,strip.Item2,.55f);
                }
                for(int i=0;i<8;i++) using(k.In(Vector3.zero,45*i))
                {
                    k.Wall(1.52f,2.53f,3.68f,.32f,4.08f,.32f,Brown);
                    if(Plain) continue;
                    k.Box(1.52f,1,3.68f,.6f,.9f,.61f,StonePale);
                    k.Box(1.52f,1.46f,3.68f,.65f,.16f,.65f,StoneLight);
                    k.Box(1.52f,4.02f,3.68f,.48f,.21f,.48f,Gold);
                    foreach(int j in Both) k.Beam(V(j*1.52f,3.62f,3.68f),V(j*.59f,4.54f,3.68f),.17f,Oak);
                    if(i!=0 && i!=4) Rail(k,0,.55f,3.68f,2.96f);
                }
                if(Plain) return;
                foreach(int s in Both)
                {
                    k.Wall(0,.26f,s*4.27f,3.04f,.2f,.59f,StoneLight);
                    p.Floor(0,-3.16f+s*4.27f,1.52f,.295f,.36f);
                    p.Stand("work",s*1.26f,.21f,0);
                    k.Wall(2.57f*s,.91f,-1.22f,.9f,.72f,1.29f,Oak);
                    // Music stands face the players.
                    k.Wall(s*1.26f,1.11f,1.03f,.1f,1.13f,.1f,Brown);
                    k.Box(s*1.26f,.62f,1.03f,.59f,.16f,.43f,Brown);
                    k.Box(s*1.26f,1.69f,1.03f,.76f,.47f,.084f,Oak,Quaternion.Euler(26,0,0));
                    k.Box(s*1.26f,1.71f,.97f,.64f,.38f,.039f,White,Quaternion.Euler(26,0,0));
                    k.Box(2.57f*s,1.31f,-1.22f,.97f,.14f,1.36f,Brown);
                    k.Box(2.12f*s,1.16f,-1.22f,.07f,.22f,.16f,Brass);
                    Lamp(p,s*2.69f,3.61f,0,4.64f);
                }
            }
        }
        static void Arbor(Place p,float x,float z,int s)
        {
            var k=p.K;
            using(k.In(V(x,0,z),-s*90))
            {
                foreach(int u in Both)
                {
                    k.Wall(u*1.74f,1.63f,0,.3f,3.26f,.3f,Wood);
                    if(!Plain) k.Box(0,3.18f,u*.65f,4.42f,.2f,.23f,Brown);
                }
                k.Box(0,3.43f,0,4.53f,.35f,2.33f,Leaf,null,.9f);
                if(Plain) return;
                for(int i=-3;i<=3;i++) k.Box(i*.61f,3.01f,0,.19f,.21f,2.67f,Oak);
                Bench(p,0,0,0,2.71f,2);
                foreach(int j in Both)
                {
                    k.Beam(V(j*1.74f,2.08f,0),V(j*.86f,3.06f,0),.15f,Wood);
                    k.Box(j*1.74f,2.89f,0,.2f,.2f,2.13f,Wood);
                    k.Box(j*1.8f,2.94f,.42f,.57f,1.23f,1.05f,Green,null,1.69f);
                    k.Box(j*1.74f,.55f,0,.49f,.89f,.51f,StonePale);
                }
            }
        }
        public static void PublicGarden(Place p)
        {
            Site(p,16,13,Plaster);
            var k=p.K;
            Stage(p);
            if(!Plain)
            {
                foreach(int s in Both)
                {
                    k.Box(s*10.83f,.193f,0,2.92f,.028f,17.5f,Sand);
                    k.Box(0,.193f,s*9.91f,24.58f,.028f,2.32f,Sand);
                    if(s>0) foreach(int u in Both)
                        k.Box(6.39f*u,.193f,0,5.96f,.028f,2.57f,Sand);
                }
                k.Box(0,.193f,0,6.82f,.028f,17.5f,Sand);
                foreach(int s in Both) k.Box(0,.193f,s*12.035f,3.58f,.028f,1.93f,Sand);
            }
            foreach(int s in Both)
            {
                using(k.In(V(0,0,12.5f*s),s>0?0:180))
                {
                    foreach(int u in Both)
                    {
                        k.Wall(8.86f*u,.55f,0,13.6f,1.08f,.49f,StoneLight);
                        if(!Plain) k.Box(8.86f*u,1.11f,0,13.72f,.22f,.66f,StonePale);
                        k.Wall(8.96f*u,1.07f,-.61f,12.9f,1.14f,.86f,Leaf);
                        k.Wall(2.18f*u,1.25f,0,.81f,2.5f,.88f,StonePale);
                        if(!Plain) k.Box(2.18f*u,2.53f,0,1.09f,.27f,1.1f,White);
                        if(!Plain)
                        {
                            k.Glow=true; k.Box(2.18f*u,2.96f,0,.4f,.61f,.4f,Lit); k.Glow=false;
                            k.Box(2.18f*u,3.31f,0,.77f,.22f,.77f,Slate,null,.38f);
                            p.Lamp(2.18f*u,2.98f,0);
                        }
                    }
                }
                k.Wall(15.62f*s,.56f,0,.51f,1.12f,25.86f,StoneLight);
                if(!Plain) k.Box(15.62f*s,1.14f,0,.66f,.22f,25.86f,StonePale);
                k.Wall(15*s,.98f,0,.8f,1.42f,24.1f,Leaf);
                foreach(int u in Both)
                {
                    Arbor(p,s*13.48f,u*5.46f,s);
                    float x=s*7.48f,z=u*5.31f;
                    k.Wall(x,.41f,z,5.25f,.51f,6.52f,Green);
                    FlowerBed(k,x,z,s*u);
                    if(Plain) k.Box(x,.86f,z,5.25f,.55f,6.52f,Leaf);
                    foreach(int j in Both)
                    {
                        if(Plain) continue;
                        k.Box(x+2.39f*j,.83f,z,.54f,.59f,6.58f,Leaf);
                        k.Box(x,.83f,z+3.01f*j,4.26f,.59f,.55f,Leaf);
                    }
                    p.Stand("visit",s*10.99f,z-1.12f,-s*90);
                }
                p.Stand("visit",s*3.6f,6.24f,-s*90);
            }
            using(k.In(V(0,0,6.23f)))
            {
                if(Plain)
                {
                    k.Tube(0,.5f,0,2.37f,.9f,StonePale,8);
                    k.Tube(0,1.32f,0,.46f,.99f,StonePale,8,1.24f);
                    return;
                }
                k.Tube(0,.36f,0,2.37f,.36f,StoneLight,12);
                for(int i=0;i<6;i++) k.Solid(0,.52f,0,1.14f,.81f,4.7f,Quaternion.Euler(0,30*i,0));
                k.Solid(0,1.5f,0,1.57f,1.55f,1.57f);
                k.Tube(0,.99f,0,.64f,1,StonePale,8,.35f);
                k.Tube(0,1.64f,0,.48f,.4f,StonePale,12,1.29f);
                k.Tube(0,1.89f,0,1.32f,.13f,White,12);
                k.Tube(0,1.97f,0,1.16f,.04f,Stone,12);
                k.Tube(0,2.14f,0,.22f,.35f,StonePale,8,.14f);
                for(int i=0;i<12;i++) using(k.In(Vector3.zero,i*30))
                    {
                    k.Box(0,.67f,2.07f,1.22f,.62f,.44f,StonePale);
                    k.Box(0,.98f,2.07f,1.26f,.17f,.6f,White);
                }
            }
        }
    }
}
