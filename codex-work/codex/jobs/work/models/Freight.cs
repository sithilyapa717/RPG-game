using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        public static void RiverStore(Place p)
        {
            var k=p.K;
            using(Base(p,9,7,StoneLight))
            {
                Walls(p,5.2f,Stone,0);
                Front(p,5.2f,Stone,new Gap(-3.25f,0,4.25f,3),new Gap(3.25f,0,4.25f,3));
                foreach(int s in S)Entry(k,s*3.25f,7,3,4.25f,Oak);
                Upper(p,5.2f,3.14f,0,5,Plank,true);
                Roof(p,8.34f,6.29f,Brick,false,0,Plank,0,true);
                Hoist(k,0,11.38f,7);
                if(Plain)return;
                Lamp(p,-3.4f,0,5);Lamp(p,3.4f,0,5);
                Curtain(p,2.7f,-5.17f);
                foreach(int s in S)
                {
                    foreach(int t in S)
                    {
                        float x=s*6.05f,z=t*3.66f;
                        Mat(k,x,.047f,z,3.48f,3.93f,Wood);
                        Mat(k,x,.052f,z,3.24f,3.66f,s>0?Oak:Plank);
                        p.Stand("work",x,t*(t>0?1.4f:2.03f),t>0?0:180);
                    }
                }
                for(int i=0;i<3;i++)
                {
                    for(int j=0;j<2;j++)
                    {
                        float x=-6.58f+i*1.06f;
                        if(i<2)Barrel(k,x,-4.85f+j*1.12f,.05f);
                        Sack(k,5.32f+i*.86f,2.29f+j*.93f,.04f);
                        float u=5.27f+i*.95f;
                        k.Wall(u,.56f+j,-3.91f,.91f,.98f,2.26f,j==0?Sand:Cream);
                        foreach(int t in S)k.Box(u,.56f+j,-3.91f+t*.69f,.95f,1.01f,.11f,Brown);
                    }
                    k.Wall(-6.77f+i*.78f,.49f,3.16f,.71f,.89f,2.17f,Steel);
                    foreach(int t in S)k.Box(-6.77f+i*.78f,.49f,3.16f+t*.66f,.76f,.93f,.12f,Iron);
                }
                Counter(k,0,3.56f,3.74f,1.3f);
                Scales(k,-.86f,1.11f,3.6f);Pen(k,.72f,1.11f,3.68f);
                foreach(int s in S)
                {
                    p.Stand("visit",.86f*s,4.86f,180);
                    k.Wall(s*1.78f,1.3f,2.91f,.17f,2.6f,2.39f,Timber);
                }
                k.Box(0,2.66f,2.95f,3.81f,.17f,2.54f,Navy);
            }
        }
        static void Hide(Kit k,float x,float y,float z,int c)
        {
            using(k.In(V(x,y,z)))
            {
                foreach(int s in S)
                {
                    k.Box(s*1,1.29f,0,.13f,2.58f,.15f,Bark);
                    k.Box(0,1.27f+s*1.12f,0,2.19f,.13f,.15f,Wood);
                    if(!Plain)foreach(int t in S)k.Beam(V(.54f*s,1.25f+t*.66f,0),V(s,1.25f+t*1.13f,0),.04f,Straw);
                }
                var outline=new[]{(-.8f,.33f),(0f,.55f),(.8f,.33f),(.55f,1.23f),(.86f,2.12f),(.28f,1.92f),(0f,2.26f),(-.28f,1.92f),(-.86f,2.12f),(-.55f,1.23f)};
                for(int i=0;i<outline.Length;i++)
                {
                    var a=outline[i];var b=outline[(i+1)%outline.Length];
                    var v=V(a.Item1,a.Item2,0);var u=V(b.Item1,b.Item2,0);
                    k.Tri(V(0,1.28f,0),v,u,c);
                    if(!Plain)k.Tri(V(0,1.28f,0),u,v,c);
                }
                k.Solid(0,1.27f,0,2.12f,2.54f,.15f);
            }
        }
        public static void TanYard(Place p)
        {
            var k=p.K;
            using(Base(p,7,5,Stone))
            {
                Roof(p,7.34f,4.41f,Brick,true,0,Plank,2.99f,false,.65f);
                Monitor(k,0,11.83f,0,5.78f,1.24f,Bark);
                foreach(int s in S)
                {
                    k.Wall(s*6.88f,3.67f,0,.24f,7.34f,9.94f,Plank);
                    k.Box(0,4.01f,s*4.79f,14,.35f,.38f,Bark);
                    k.Box(0,7.16f,s*4.79f,14,.36f,.39f,Bark);
                    for(int i=-2;i<=2;i++)
                    {
                        float x=3.39f*i;
                        k.Wall(x,3.58f,s*4.76f,.32f,7.16f,.35f,Timber);
                        if(!Plain)foreach(int t in S)if(Abs(x+t)<7)k.Beam(V(x,2.85f,s*4.76f),V(x+t,3.95f,s*4.76f),.17f,Bark);
                    }
                    if(!Plain)
                    {
                        k.Box(0,5.18f,s*4.8f,13.8f,.14f,.16f,Timber);
                        k.Solid(0,4.71f,s*4.8f,13.7f,1.06f,.16f);
                        for(int i=-3;i<=3;i++)k.Box(i*1.66f,4.67f,s*4.79f,.11f,.99f,.13f,Timber);
                    }
                }
                foreach(int s in S)Hide(k,s*1.68f,4.22f,4.54f,s>0?Clay:Sand);
                if(Plain){k.Box(0,4.1f,0,14,.21f,10,Wood);return;}
                Flight(p,0,4.2f,0);
                Curtain(p,5.05f,-3.72f,-90);
                Lamp(p,.55f,0,4);
                for(int i=0;i<4;i++)foreach(int s in S)
                {
                    float x=-3.75f+2.53f*i,z=s*1.95f;
                    k.Tube(x,.48f,z,1,.96f,StoneLight,10,.96f);
                    k.Tube(x,.98f,z,.83f,.04f,new[]{Bark,Rust,Plum,Teal}[s>0?i:3-i],10);
                    k.Solid(x,.49f,z,1.93f,.98f,1.93f);
                }
                p.Stand("work",-1.22f,.35f,0);p.Stand("work",1.31f,-.35f,180);
                foreach(float z in new[]{-1.42f,.86f})
                {
                    k.Box(5.75f,.75f,z,.72f,.24f,2.24f,Wood,Q(24));
                    k.Wall(5.75f,.55f,z-.55f,.62f,1.1f,.39f,Timber);
                    k.Box(5.75f,.86f,z,.82f,.08f,1.72f,Sand,Q(24));
                    k.Solid(5.75f,.6f,z,.72f,1.17f,2.11f);
                }
                p.Stand("work",5.76f,2.53f,180);
                Hide(k,-1.64f,0,4.23f,Straw);Hide(k,4.98f,0,4.21f,Clay);
                p.Stand("visit",4.98f,4.93f,180);
            }
        }
        public static void WaterMill(Place p)
        {
            var k=p.K;
            using(Base(p,6,5.5f,StoneLight))
            {
                Walls(p,4.4f,Stone);
                Front(p,4.4f,Stone,new Gap(-1.5f,0,3.23f,2.46f));
                Entry(k,-1.5f,5.5f,2.46f,3.23f,Oak);
                Window(k,3.8f,1.25f,5.5f,.78f,1.42f,3,false);
                using(k.In(V(-1.5f,0,0)))
                {
                    var tower=new Place();tower.Size(4.5f,5.5f);
                    // The stone side aisle remains under the lower roof.
                    foreach(int s in S)
                    {
                        k.Wall(s*4.38f,6.82f,0,.24f,4.84f,11,Plaster);
                        using(k.In(V(0,4.4f,s*5.5f),s>0?0:180))
                        {
                            k.Wall(0,2.42f,-.12f,8.52f,4.84f,.24f,Plaster);
                            foreach(int i in new[]{-1,0,1})
                            {
                                Bat(k,i*4.36f,2.4f,0,.23f,4.82f);
                                if(i==0)continue;
                                Window(k,i*2.16f,1.21f,0,.86f,1.98f,2,false);
                                if(!Plain)foreach(int t in S)Stripe(k,i*2.16f-1.97f*t,.17f,i*2.16f+1.97f*t,1.11f,.05f,.16f,Timber);
                            }
                            foreach(float y in new[]{0f,3.59f,4.74f}) Bat(k,0,y,0,9,.26f);
                        }
                    }
                    
                    Roof(tower,9.24f,5.17f,Brick,false,0,Plank,0,true);
                    tower.K.CopyTo(k,Vector3.zero,0);
                    Hoist(k,0,12.31f,5.5f);
                }
                k.Box(4.4f,5.55f,0,3.6f,.24f,11.78f,Brick,Q(0,0,-32));
                foreach(int s in S)
                {
                    var a=V(3,4.4f,s*5.5f);var b=V(6,4.4f,s*5.5f);var c=V(3,6.42f,s*5.5f);
                    if(s>0)k.Tri(a,b,c,Plank);else k.Tri(b,a,c,Plank);
                }
                using(k.In(V(-.98f,0,-6.32f),180))Wheel(k,0,2.78f,0,2.77f,18,true);
                if(Plain)return;
                Wheel(k,4.49f,5.06f,5.59f,.66f,12);
                foreach(int s in S)k.Wall(-.98f+s*3.27f,-.18f,-6.21f,.34f,1.78f,1.42f,StoneDark);
                k.Solid(-.98f,2.71f,-6.28f,5.79f,5.47f,1.32f);
                Flight(p,0,4.4f,0);
                Curtain(p,4.54f,-3.65f);
                Lamp(p,1,2.4f,4.2f);Lamp(p,-2.3f,-1,4.2f);
                k.Tube(-.98f,2.78f,-4.8f,.26f,3.44f,Wood,9,-1,Q(90));
                k.Box(-.98f,1.38f,-3.17f,.44f,2.76f,.46f,Timber);
                k.Solid(-.98f,1.38f,-3.17f,.44f,2.76f,.46f);
                foreach(int s in S)
                {
                    k.Tube(-.98f,.73f+s*.31f,-1.9f,1.41f,.59f,s>0?StonePale:Stone,12);
                    Sack(k,-3.46f,1+s*.54f);
                }
                k.Solid(-.98f,.69f,-1.9f,2.68f,1.38f,2.68f);
                k.Tube(-.98f,1.97f,-1.9f,.32f,1.36f,Oak,4,1.23f);
                p.Stand("work",-.98f,.13f,180);
                Counter(k,2.29f,3.28f,3.64f);
                Scales(k,1.61f,1.11f,3.27f);Sack(k,3.42f,3.27f,1.11f);
                foreach(int s in S)p.Stand("visit",2.21f+s*.81f,4.36f,180);
                p.Stand("work",1.61f,2.21f,0);
                foreach(float z in new[]{-1.63f,.23f})
                {
                    k.Wall(4.68f,.6f,z,1.83f,1.2f,1.51f,Wood);
                    Mat(k,4.68f,1.22f,z,1.61f,1.33f,Cream);
                }
                k.Box(1.84f,2.76f,-1.85f,.06f,3.01f,.06f,Straw);
                Sack(k,1.84f,-1.85f,.6f);
            }
        }
    }
}
