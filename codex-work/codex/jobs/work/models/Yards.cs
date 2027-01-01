using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        // Green swatches at the end of the Fire row have no Kit names in this workshop.
        const int Leaf=47, Pine=46;
        public static void YardBeds(Place p)
        {
            p.Size(3.5f,2.5f);var k=p.K;
            Mat(k,0,.02f,0,7,5,StoneLight);
            foreach(int s in S)foreach(int t in S)
            {
                float x=s*1.92f,z=t*1.36f;
                if(Plain){Mat(k,x,.41f,z,2.65f,1.59f,t>0?Leaf:Green);continue;}
                k.Wall(x,-.31f,z,2.65f,1.22f,1.59f,Wood);
                Mat(k,x,.32f,z,2.46f,1.39f,Bark);
                if(Plain)continue;
                foreach(int i in new[]{-1,1})
                {
                    if(s==t)
                        for(int j=-1;j<=1;j++)k.Ball(x+j*.74f,.48f,z+i*.34f,.64f,t>0?.51f:.68f,.59f,t>0?Leaf:Green,4,2);
                    else for(int j=-2;j<=2;j++)
                        {
                            float a=x+j*.46f;
                            var root=V(a,.31f,z+i*.32f);
                            var tip=V(a,.83f+t*.12f,z+i*.32f);
                            foreach(int m in S)
                            {
                                var b=root+V(m*.2f,.24f,m*.17f);
                                var c=root+V(-m*.16f,.18f,m*.11f);
                                k.Quad(root,b,tip,c,t>0?Green:Pine);
                            }
                        }
                }
            }
        }
        public static void YardArbour(Place p)
        {
            var k=p.K;p.Size(4.5f,3.5f);
            if(Plain)
            {
                k.Box(0,2.39f,-1.5f,4.38f,.31f,2.56f,Leaf);
                foreach(int s in S)foreach(int t in S)
                    Face(k,s*1.76f*t,1.16f,-1.5f+t*.97f,.19f*t,2.32f,Wood);
                Mat(k,3.46f,.75f,1.73f,1.48f,1.56f,Bark);
                return;
            }
            foreach(int s in S)
            {
                foreach(int t in S) k.Wall(s*1.76f,1.12f,-1.5f+t*.97f,.17f,2.45f,.16f,Wood);
                k.Box(0,2.27f,-1.5f+s*.97f,4.35f,.16f,.19f,Timber);
                k.Box(s*1.72f,1.71f,-2.44f,.61f,1.46f,.61f,Green);
            }
            k.Box(0,2.4f,-1.5f,4.38f,.31f,2.56f,Leaf,null,.78f);
            if(Plain)return;
            foreach(int s in S)
            {
                k.Box(s*1.37f,2.22f,-.62f,1.74f,.38f,.76f,Pine,null,.72f);
                k.Box(3.46f,.54f,1.73f+s*.75f,1.58f,.12f,.14f,Wood);
            }
            Table(k,0,-1.95f,2.94f,.59f,.45f);
            k.Wall(3.46f,.34f,1.73f,1.48f,.81f,1.56f,Plank);
            Mat(k,3.46f,.77f,1.73f,1.33f,1.38f,Bark);
            for(int i=0;i<3;i++)
            {
                k.Beam(V(-3.71f,-.12f,i*1.12f),V(-3.25f,2.04f,i*1.12f),.095f,Oak);
                k.Box(-3.49f,.97f,i*1.12f,.53f,1.49f,.49f,Green,Q(0,0,-12),.53f);
            }
            k.Solid(-3.5f,.91f,1.12f,.49f,1.82f,2.79f);
        }
        public static void YardLines(Place p)
        {
            p.Size(3,1.6f);var k=p.K;
            foreach(int s in S)
            {
                if(Plain){Face(k,2.71f*s,1.08f,0,.16f*s,2.22f,Timber);continue;}
                k.Wall(2.71f*s,1.1f,0,.16f,2.36f,.16f,Timber);
                k.Box(s*2.71f,2.15f,0,.15f,.14f,2.29f,Wood);
                k.Box(0,2.15f,s*.96f,5.51f,.04f,.04f,Bark);
                for(int i=-2;i<=2;i++)
                {
                    float h=i%2==0?1.34f:.91f;
                    if(Plain){Face(k,i*s,2.16f-h/2,s*.96f,s*.81f,h,new[]{Teal,Cream,Plum,Red,Sand}[2+i]);continue;}
                    k.Box(i-.27f,2.16f,s*.96f,.057f,.19f,.11f,Plank);
                    k.Box(i,2.16f-h/2,s*.96f,i%2==0?.87f:.74f,h,.065f,new[]{Teal,Cream,Plum,Red,Sand}[2+i*s]);
                }
            }
        }
        public static void YardShed(Place p)
        {
            p.Size(2.2f,1.7f);var k=p.K;
            k.Wall(0,1.16f,-1.34f,3.97f,2.43f,.18f,Wood);
            foreach(int s in S) k.Wall(s*1.88f,.83f,1.26f,.18f,1.89f,.18f,Timber);
            k.Box(0,2.14f,0,4.31f,.17f,3.39f,Tile,Q(12));
            if(Plain)return;
            foreach(int s in S)
            {
                k.Box(s*1.88f,1.77f,1.26f,.23f,.17f,.27f,Wood);
                k.Beam(V(s*1.88f,1.08f,1.26f),V(s*1.88f,1.98f,.21f),.14f,Timber);
            }
            for(int i=-2;i<=2;i++)k.Box(i*.18f,.15f,-.76f,.065f,.23f,.08f,Iron);
            k.Wall(0,1.29f,-1.21f,3.78f,.16f,.15f,Timber);
            foreach(int i in new[]{-1,0,1})
            {
                k.Box(i,.88f,-.91f,.09f,1.81f,.09f,Plank,Q(-12));
                k.Box(i,.29f,-.76f,i==0?.89f:.4f,i==0?.13f:.52f,.15f,Steel);
            }
            k.Solid(0,.84f,-.89f,2.72f,1.68f,.39f);
        }
        public static void YardWood(Place p)
        {
            p.Size(1.8f,1.2f);var k=p.K;
            if(Plain){k.Box(-.52f,.62f,-.26f,2.18f,1.25f,1.22f,Wood);k.Box(1.06f,.34f,.41f,.79f,.69f,.79f,Oak);return;}
            for(int j=0;j<3;j++)for(int i=0;i<5-j;i++)
            {
                float x=-1.41f+.44f*i+.22f*j,y=.21f+.38f*j;
                k.Tube(x,y,-.26f,.23f,1.3f,Bark,5,-1,Q(90));
                Face(k,x,y,.411f,.239f,.234f,Plank);
            }
            foreach(int s in S) k.Box(-.52f+s*1.11f,.33f,-.26f,.13f,.77f,.19f,Wood);
            k.Solid(-.52f,.58f,-.26f,2.15f,1.16f,1.3f);
            k.Tube(1.06f,.34f,.41f,.45f,.7f,Oak,7,.39f);
            k.Solid(1.06f,.34f,.41f,.72f,.7f,.72f);
            k.Box(1.03f,.77f,.42f,.33f,.23f,.13f,Steel);
            k.Box(1.31f,1,.42f,.09f,.78f,.11f,Wood,Q(0,0,-49));
        }
    }
}
