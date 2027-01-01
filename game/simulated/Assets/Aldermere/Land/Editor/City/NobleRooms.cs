using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class NobleCourts
    {
        private sealed partial class Court
        {
            void Rail(float x,float z,float w,float y)
            {
                k.Solid(x,y+.53f,z,w,1.06f,.14f);
                k.Box(x,y+1.02f,z,w,.13f,.19f,Dark);
                k.Box(x,y+.13f,z,w,.18f,.14f,Wood);
                int n=Mathf.CeilToInt(w/.61f);
                for(int j=0;j<=n;j++)Baluster(x+(j/(float)n-.5f)*(w-.1f),y+.55f,z,.105f,.94f,.105f,Wood);
            }
            void Stair()
            {
                const float x=1.84f,w=2.28f,run=6.72f,start=.32f,end=start-run,d=.28f,h=(U-F)/24;
                // Leave the ground map at hall level. The gallery, flights and rails use physics.
                void Slab(float a,float b,float c,float e)
                    =>k.Wall((a+b)/2,U-.14f,(c+e)/2,b-a,.28f,e-c,Oak);
                Slab(-10.23f,.7f,-8.23f,3.23f); Slab(2.98f,10.23f,-8.23f,3.23f);
                Slab(.7f,2.98f,-8.23f,end); Slab(.7f,2.98f,start,3.23f);
                Rail(x,start,w,U);
                for(int j=0;j<24;j++)
                {
                    float y=F+(j+1)*h,z=start-j*d;
                    Top(x,y,z-d/2,w,d,Oak);
                    Face(x,y-h/2,z,w,h,Wood);
                    Top(x,y+.021f,z-d/2,1.38f,d,field);
                    Face(x,y-h/2,z+.021f,1.38f,h,field);
                }
                float angle=Mathf.Atan2(U-F,run)*Mathf.Rad2Deg;
                var q=Quaternion.Euler(angle,0,0);
                float length=Mathf.Sqrt(run*run+(U-F)*(U-F));
                k.Wall(x,(U+F)/2-.005f,start-run/2,w,.16f,length,Dark,q);
                foreach(int s in pair)
                {
                    float u=x+s*w/2;
                    using(k.In(new V(u,0,start-run/2),90))Rail(0,0,run,U);
                    k.Box(u,(U+F)/2,start-run/2,.15f,.32f,length,Wood,q);
                    k.Box(u,(U+F)/2+1.04f,start-run/2,.17f,.15f,length,Dark,q);
                    k.Solid(u,(U+F)/2+.53f,start-run/2,.14f,.95f,length,q);
                    for(int j=0;j<=12;j++)
                    {
                        float y=F+j*h*2,z=start-d*j*2;
                        Baluster(u,y+.54f,z,.13f,1.09f,.13f,Wood);
                    }
                    k.Box(u,F+.62f,start,.27f,1.24f,.27f,Dark);
                    k.Ball(u,F+1.3f,start,.32f,.33f,.32f,Gold,6,3);
                }
            }
            void Curtain()
            {
                using(k.In(new V(-2.39f,F,-6.55f)))
                {
                    foreach(int s in pair)
                    {
                        k.Wall(.81f*s,2.18f,-.11f,.22f,4.36f,.26f,Dark);
                        k.Wall(.91f*s,2.18f,-.93f,.21f,4.36f,1.44f,Dark);
                        k.Box(.351f*s,1.19f,.009f,.707f,2.28f,.1f,field);
                        Face(.49f*s,1.19f,.081f,.085f,2.28f,Gold);
                    }
                    k.Wall(0,3.31f,-.11f,1.4f,2.02f,.26f,Dark);
                    k.Wall(0,1.2f,-1.55f,1.62f,2.4f,.15f,Soot);
                    k.Wall(0,2.44f,-.83f,1.62f,.18f,1.42f,Soot);
                    k.Box(0,2.39f,.07f,1.85f,.16f,.24f,Brass);
                    p.Stand("door",0,-.7f,180);
                }
            }
            void Rooms()
            {
                Top(0,F+.021f,-2.5f,20.51f,11.52f,Plank);
                Stair(); Curtain();
                foreach(float z in new[]{-7.35f,-4.16f,-1.01f,2.17f})
                {
                    float end=z<.32f?.7f:3.5f;
                    k.Box((end-3.5f)/2,U-.39f,z,end+3.5f,.29f,.24f,Dark);
                }
                foreach(int s in pair) using(k.In(new V(s*10.16f,0,.75f),-90*s))
                {
                    Face(0,.89f,0,4.89f,1,Wood);
                    k.Box(0,1.43f,0,4.9f,.11f,.23f,Dark);
                    for(int i=-2;i<=2;i++)Face(.94f*i,.86f,.03f,.81f,.74f,Oak);
                }
                k.Wall(0,9.08f,-2.5f,20.58f,.25f,11.56f,Dark);
                foreach(int s in pair)
                {
                    using(k.In(new V(3.5f*s,F,-2.5f),-90))
                        k.Side(11.45f,U-F-.28f,.22f,Plaster,new Gap(3.15f,0,3.21f,2.65f),new Gap(-2.09f,0,3.21f,2.29f));
                    foreach(float z in new[]{-.76f,2.07f,-5.84f,-3.31f})
                        k.Box(3.5f*s,2.54f,z,.37f,4.31f,.22f,Dark);
                    foreach(float z in new[]{-7.35f,-4.16f,-1.01f,2.17f})
                    {
                        k.Box(s*6.91f,U-.39f,z,6.62f,.29f,.24f,Dark);
                        if(s>0)k.Box(0,8.88f,z,20.45f,.37f,.29f,Wood);
                    }
                    using(k.In(new V(s*3.27f,0,2.07f),-s*90))Lamp(0,3.15f,0);
                }
                using(k.In(new V(6.91f,F,-2.63f)))k.Side(6.71f,4.32f,.22f,Plaster,new Gap(.27f,0,2.98f,2.18f));
                Rug(-.91f,1.06f,2.67f,4.17f,F);
                Desk(-2.51f,F,-2.19f,true);
                Dining();
                Salon();
                Kitchen();
                Gallery();
            }
            void Bench(float x,float y,float z,float angle,float width=2.46f)
            {
                using(k.In(new V(x,y,z),angle))
                {
                    k.Wall(0,.38f,0,width,.14f,.6f,Oak);
                    foreach(int s in pair)k.Box(s*(width/2-.19f),.17f,0,.21f,.36f,.5f,Dark);
                    k.Box(0,.66f,-.27f,width,.49f,.12f,Wood);
                }
            }
            void Rug(float x,float z,float w,float d,float y)
            {
                Top(x,y+.042f,z,w,d,field);
                Top(x,y+.063f,z,w-.34f,d-.34f,Gold);
                Top(x,y+.084f,z,w-.47f,d-.47f,field);
            }
            void Table(float x,float y,float z,float w,float d)
            {
                k.Solid(x,y+.4f,z,w,.8f,d);
                k.Box(x,y+.79f,z,w,.14f,d,Oak);
                foreach(int s in pair)foreach(int t in pair)
                    Baluster(x+s*(w/2-.18f),y+.37f,z+t*(d/2-.18f),.17f,.74f,.17f,Dark);
            }
            void Desk(float x,float y,float z,bool staffed)
            {
                Table(x,y,z,1.67f,1.06f);
                foreach(int s in pair)
                {
                    k.Box(x+s*.18f,y+.88f,z,.35f,.045f,.47f,White);
                    for(int j=-1;j<=1;j++)Top(x+s*.18f,y+.906f,z+j*.09f,.22f,.025f,Dark);
                }
                k.Tube(x+.61f,y+.95f,z,.12f,.18f,Ink,6);
                k.Beam(new V(x+.61f,y+1,z),new V(x+.79f,y+1.42f,z),.05f,Cream);
                if(!staffed)return;
                if(B)for(int i=0;i<3;i++)
                    k.Tube(x-.62f,y+.92f+i*.08f,z,.135f,.091f,Gold,6);
                p.Stand("work",x,z-1.16f,0);
                p.Stand("visit",x,z+1.16f,180);
            }
            void Hearth(float x,float z,int angle)
            {
                using(k.In(new V(x,F,z),angle))
                {
                    k.Wall(0,1.32f,.34f,2.91f,2.64f,.76f,StoneLight);
                    k.Box(0,3.45f,.29f,2.6f,1.72f,.62f,StonePale,null,.62f);
                    Face(0,.99f,.742f,2.16f,1.93f,Soot);
                    foreach(int s in pair)k.Box(1.25f*s,1.03f,.75f,.37f,2.06f,.44f,StonePale);
                    k.Box(0,2.13f,.71f,3.23f,.23f,.83f,Dark);
                    k.Box(0,.12f,.77f,3.13f,.24f,1.23f,Stone);
                    k.Box(0,.34f,.99f,1.76f,.21f,.31f,Wood);
                    k.Glow=true;
                    for(int j=-2;j<=2;j++)k.Tube(j*.3f,.68f,1,.24f,j%2==0?.89f:.56f,j%2==0?Fire:Lit,5,0);
                    k.Glow=false;
                    k.Solid(0,1,.9f,2.93f,2,.41f);
                    Arms(0,2.95f,.65f,.56f);
                }
            }
            void Dining()
            {
                Rug(-6.83f,-.89f,5.28f,5.91f,F);
                Table(-6.83f,F,-.89f,1.74f,4.82f);
                Top(-6.83f,F+.884f,-.89f,.55f,4.81f,field);
                foreach(int s in pair)
                {
                    float x=-6.83f+s*1.5f;
                    Bench(x,F,-.89f,-s*90,3.46f);
                    foreach(int t in pair)
                    {
                        float z=-.89f+t*1.14f;
                        p.Stand("sit",x,z,-90*s);
                        k.Tube(-6.83f+s*.57f,F+.89f,z,.245f,.058f,Cream,8);
                        k.Tube(-6.83f+s*.58f,F+.99f,z+.46f,.099f,.26f,Brass,6,.14f);
                    }
                }
                Hearth(-10.2f,-5.39f,90);
                foreach(int s in pair)
                {
                    float z=-5.46f+s*.74f;
                    Bench(-8.47f,F,z,-90,.95f);
                    p.Stand("sit",-8.47f,z,-90);
                }
                Lamp(-6.94f,3.31f,-8.04f);
                Pendant(-6.83f,3.18f,-1.01f,4.57f);
                if(A)foreach(int s in pair)using(k.In(new V(-3.69f,0,-1.95f+s*.89f),-90))
                {
                    foreach(int t in pair)
                    {
                        k.Beam(new V(-t*.72f,1.48f,0),new V(t*.72f,3.7f,0),.13f,Silver);
                        k.Beam(new V(-t*.96f,2.05f,.04f),new V(-t*.01f,1.56f,.04f),.11f,Gold);
                    }
                    Arms(0,2.68f,.09f,.76f);
                }
            }
            void Salon()
            {
                Rug(6.88f,.32f,5.59f,4.61f,F);
                foreach(int s in pair) Bench(7,F,.32f+s*1.42f,s==1?180:0,3.47f);
                Table(7,F,.32f,2.5f,1.07f);
                k.Tube(7,1.37f,.32f,.32f,.25f,Brass,8,.6f);
                for(int i=-1;i<=1;i++)k.Ball(7+i*.31f,1.54f,.32f,.32f,.34f,.33f,i==0?Red:Gold,6,3);
                p.Stand("visit",5.49f,-7.56f,180);
                using(k.In(new V(9.97f,0,-.81f),-90))Lamp(0,3.24f,0);
            }
            void Kitchen()
            {
                Hearth(10.2f,-4.74f,-90);
                Table(7.6f,F,-6.61f,2.53f,1.03f);
                p.Stand("work",7.6f,-5.46f,180);
                foreach(int s in pair)
                {
                    k.Ball(7.6f+s*.35f,1.39f,-6.61f,.59f,.37f,.39f,Straw,6,3);
                    k.Tube(7.6f+s*.95f,1.41f,-6.61f,.21f,.33f,Clay,7,.15f);
                }
                k.Wall(9.54f,1.05f,-7.44f,1.14f,1.32f,1.12f,Oak);
                Lamp(7.1f,3.21f,-8.02f);
            }
            void Pendant(float x,float y,float z,float ceiling)
            {
                k.Box(x,(ceiling+y)/2,z,.07f,ceiling-y,.07f,Iron);
                k.Box(x,y+.29f,z,.62f,.21f,.62f,Brass,null,.36f);
                k.Glow=true;
                k.Box(x,y,z,.42f,.42f,.42f,Lit);
                k.Glow=false;
                k.Box(x,y-.23f,z,.51f,.11f,.51f,Brass);
                p.Lamp(x,y,z);
            }
            void Plant(float x,float y,float z)
            {
                k.Tube(x,y+.32f,z,.31f,.64f,Clay,6,.49f);
                k.Box(x,y+1,z,.15f,1.18f,.15f,Wood);
                k.Ball(x,y+1.56f,z,1.12f,1.43f,1.09f,Green,6,3);
                k.Solid(x,y+.74f,z,.81f,1.48f,.81f);
            }
            void Gallery()
            {
                if(B)
                {
                    for(int i=0;i<8;i++)for(int j=0;j<9;j++)
                        Top(-8.75f+i,U+.026f,-6.25f+j,1,1,(i+j)%2==0?Plank:Kit.Light);
                    k.Tube(-5.25f,U+.05f,-2.25f,2.41f,.03f,Dark,8);
                    k.Tube(-5.25f,U+.08f,-2.25f,2.24f,.03f,Oak,8);
                    for(int i=0;i<2;i++) Plant(9.38f,F,2.59f-i*4.16f);
                    Pendant(-5.25f,7.86f,-2.25f,9.05f);
                    for(int j=0;j<8;j++)using(k.In(new V(-5.25f,U+.121f,-2.25f),45*j))
                        k.Tri(new V(-.39f,0,.38f),new V(0,0,2.13f),new V(.39f,0,.38f),Gold);
                    foreach(int s in pair)Plant(s*1.43f,U,4.58f);
                }
                else Rug(-5.24f,-2.14f,8.24f,9.2f,U);
                if(!C)Bench(-9.74f,U,-1.5f,90,4.58f);
                Bench(-4.61f,U,-7.77f,0,4.53f);
                Desk(6.89f,U,-4.97f,false);
                if(C)
                {
                    Desk(-7.81f,U,5.74f,false);
                    Bench(-7.81f,U,4.68f,0,1.16f);
                }
                Bench(6.89f,U,-6.06f,0,1.22f);
                for(int i=0;i<3;i++)using(k.In(new V(C?-9.94f:9.94f,U,-4.21f+i*2.26f),C?90:-90))
                {
                    k.Wall(0,1.41f,0,2.19f,2.82f,.49f,Dark);
                    for(int j=0;j<4;j++)
                    {
                        k.Box(0,.21f+j*.64f,.31f,2.18f,.12f,.29f,Oak);
                        for(int t=-3;t<=3;t++)Face(t*.28f,.5f+j*.64f,.27f,.245f,.51f,(j+t)%3==0?Navy:t%2==0?Rust:Plum);
                    }
                }
                foreach(int s in pair)
                    using(k.In(new V(-3.44f,0,s==1?-8.04f:3.04f),s==1?0:180))
                        Lamp(0,7.44f,0);
            }
        }
    }
}
