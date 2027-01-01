using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        public static void LiveryStable(Place p)
        {
            var k=p.K;
            using(Base(p,8,5,StoneLight))
            {
                Walls(p,4.2f,Plank);
                Roof(p,6.84f,4.62f,Rust,true,0,Plank,0,false,1.12f);
                foreach(int s in S)
                {
                    k.Wall(0,5.52f,s*4.87f,16,2.64f,.26f,Plank);
                    k.Wall(s*7.87f,5.52f,0,.26f,2.64f,9.48f,Plank);
                    k.Box(0,4.07f,4.9f*s,16,.34f,.35f,Timber);
                    using(k.In(V(0,4.2f,s*5),s>0?0:180))
                    {
                        Hatch(k,0,.14f,0,2.44f,2.21f);
                        foreach(int t in S)
                        {
                            Bat(k,1.68f*t,1.29f,0,.21f,2.58f);
                            Stripe(k,1.68f*t,.12f,4.55f*t,2.53f,.05f,.24f,Timber);
                            Stripe(k,4.55f*t,2.53f,7.79f*t,.12f,.05f,.24f,Timber);
                        }
                    }
                    for(int i=0;i<=3;i++)
                    {
                        float x=s*(1.66f+i*2.04f);
                        k.Wall(x,1.98f,4.71f,.23f,3.96f,.32f,Timber);
                        if(!Plain)
                        {
                            k.Beam(V(x,3.09f,4.69f),V(x,4.04f,5.83f),.15f,Timber);
                            k.Box(x,4.1f,5.24f,.23f,.19f,1.38f,Timber);
                        }
                        if(i==3)continue;
                        x+=s*1.02f;
                        k.Wall(x,.63f,4.68f,1.82f,1.26f,.15f,Oak);
                        if(Plain)continue;
                        k.Box(x,1.25f,4.68f,1.85f,.14f,.24f,Timber);
                        Stripe(k,x-.83f,.1f,x+.83f,1.18f,4.78f,.13f,Timber);
                        k.Wall(x-.98f*s,.82f,2.72f,.135f,1.64f,3.63f,Wood);
                        k.Box(x,.22f,2.64f,1.77f,.41f,3.21f,Straw);
                        k.Box(x,.99f,1.15f,1.45f,.44f,.49f,Oak);
                        Mat(k,x,1.23f,1.15f,1.31f,.4f,Straw);
                    }
                }
                if(Plain){Face(k,0,2.06f,5.03f,15.55f,3.91f,Dark);return;}
                for(int i=-1;i<=1;i++)
                {
                    k.Box(i*.72f,4.66f,5.36f,.7f,.74f,.62f,Straw);
                    foreach(int t in S) k.Box(i*.72f+t*.2f,4.66f,5.36f,.069f,.78f,.66f,Wood);
                }
                k.Box(0,4.21f,5.21f,2.53f,.17f,1.04f,Timber);
                using(k.In(Vector3.zero,-90))Stair(k,5,8,0,4.2f,0);
                Curtain(p,-6.61f,-3.09f);
                Lamp(p,0,2.5f,4);Lamp(p,3,-1.38f,4);
                Table(k,-4.25f,-2.89f,2.38f,.87f);
                k.Wall(-2.86f,1.67f,-2.57f,.19f,3.34f,1.96f,Plank);
                Rack(k,-4.46f,-4.37f,2.83f,3,(i,y)=>{
                    foreach(int s in S) k.Box(s*.68f,y+.19f,0,1.04f,.38f,.52f,i==1?Straw:Brown,null,.82f);
                });
                k.Box(-4.66f,1.18f,-2.91f,1.04f,.46f,.86f,Rust,null,.69f);
                foreach(int s in S) k.Box(-4.66f+s*.52f,.76f,-2.91f,.12f,.71f,.6f,Brown);
                p.Stand("work",-4.42f,-1.84f,180);
                Trough(k,4.63f,5.44f,2.85f);
                k.Wall(-4.55f,.99f,5.65f,3.68f,.16f,.16f,Wood);
                foreach(int s in S)
                {
                    k.Box(-4.55f+s*1.71f,.5f,5.65f,.18f,1.05f,.18f,Timber);
                    p.Stand("visit",s*2.59f,5.54f,180);
                }
                p.Stand("work",4.72f,.32f,0);
                k.Box(0,3.42f,5.12f,1.51f,1.19f,.14f,Green);
                for(int i=0;i<8;i++)
                {
                    Vector3 Point(int j)=>V(.39f*Cos(PI*(.79f+j*.18f)),3.47f+.42f*Sin(PI*(.79f+j*.18f)),5.27f);
                    k.Beam(Point(i),Point(i+1),.143f,Gold);
                }
                foreach(int s in S)k.Box(s*.52f,3.95f,5.14f,.08f,.58f,.1f,Iron);
            }
        }
        public static void WatchHouse(Place p)
        {
            var k=p.K;
            using(Base(p,6,5,StoneLight))
            {
                Walls(p,4.2f,Stone,99,0,false);
                Front(p,4.2f,Stone,new Gap(0,0,2.84f,2.16f));
                Upper(p,4.2f,3.04f,.25f,3);
                Roof(p,7.24f,4.89f,Slate,true,.25f);
                Entry(k,0,5,2.16f,2.84f,Navy);
                Awning(k,0,3.44f,5,4.7f,Red);
                foreach(int s in S) k.Wall(s*2.25f,1.53f,5.79f,.23f,3.06f,.23f,Timber);
                foreach(int s in S)Window(k,s*3.92f,1.32f,5,.63f,1.46f,2);
                if(Plain)return;
                Lamp(p,0,2,4);Lamp(p,3,-1.22f,4);
                Curtain(p,-2.9f,-3.12f);
                foreach(int s in S)p.Stand("guard",s*1.78f,5.84f,0);
                foreach(float x in new[]{-.93f,2.34f,5.61f})k.Wall(x,1.88f,-3.47f,.19f,3.76f,2.61f,Stone);
                foreach(float x in new[]{.7f,3.97f})
                {
                    k.Solid(x,1.82f,-2.17f,3.21f,3.64f,.1f);
                    Table(k,x,-4.23f,2.55f,.67f,.45f);
                    for(int i=-5;i<=5;i++)k.Box(x+i*.27f,1.87f,-1.98f,.09f,3.68f,.11f,Iron);
                    foreach(float h in new[]{.21f,1.29f,3.51f})k.Box(x,h,-1.93f,3.19f,.12f,.12f,Steel);
                    k.Box(x+.79f,1.3f,-1.84f,.23f,.31f,.1f,Brass);
                }
                foreach(float z in new[]{-.38f,1.12f})
                {
                    k.Wall(4.41f,.2f,z,2.36f,.4f,1.05f,Wood);
                    k.Box(4.41f,.41f,z,2.24f,.1f,1,Teal);
                    k.Box(5.16f,.55f,z,.58f,.18f,.85f,Cream);
                    p.Stand("sleep",4.41f,z,-90);
                }
                Counter(k,.09f,.49f,2.76f);
                Pen(k,0,1.11f,.52f);
                p.Stand("work",0,-.57f,0);p.Stand("visit",0,1.55f,180);
                Seats(p,3.64f,4.32f,4,180);
                k.Wall(-2.9f,.25f,-.52f,1.67f,.5f,.44f,Timber);
                foreach(int s in S)k.Box(-2.9f+s*.8f,.88f,-.62f,.1f,1.1f,.19f,Oak);
                k.Box(-2.9f,1.37f,-.62f,1.76f,.15f,.21f,Wood);
                for(int i=0;i<5;i++)
                {
                    float x=-3.57f+i*.33f;
                    k.Box(x,1.44f,-.46f,.09f,2.48f,.09f,Oak);
                    k.Tube(x,2.82f,-.46f,.14f,.48f,Silver,4,0);
                }
            }
        }
    }
}
