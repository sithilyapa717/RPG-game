using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        const float Upper=4.78f;
        static void Dorm(Kit k,int s)
        {
            float x=13.25f*s;
            if(s<0) k.Wall(x,Upper-.13f,3.75f,10.7f,.26f,21.2f,Oak);
            else
            {
                // 23 risers, ascending from the north.
                k.Wall(12.38f,Upper-.13f,3.75f,8.96f,.26f,21.2f,Oak);
                k.Wall(17.79f,Upper-.13f,7.66f,1.86f,.26f,13.38f,Oak);
                k.Wall(17.79f,Upper-.13f,-6.02f,1.86f,.26f,1.66f,Oak);
                Flight(k,17.72f,F,-5.16f,0,23,1.72f,.266f,.2f);
                Rail(k,16.87f,Upper,-2.08f,6.16f,90);
                Rail(k,17.72f,Upper,-5.17f,1.73f);
            }
            foreach(int u in Both)
            for(int i=0;i<5;i++)
            {
                if(s==1 && u==1 && i<3 || u==-s && i==4) continue;
                using(k.In(V(x+u*3.62f,Upper,-4.8f+i*4.1f),u*90)) Bed(k,0,false);
            }
        }
        static void Classroom(Place p,int s)
        {
            var k=p.K; float x=s*13.25f;
            k.Box(x,2.28f,3.23f,5.82f,2.62f,.21f,Brown);
            Panel(k,x,2.28f,3.36f,5.48f,2.32f,Ink);
            k.Box(x,1.11f,3.43f,5.61f,.11f,.34f,Oak);
            for(int i=0;i<6;i++)
            {
                float a=i*Mathf.PI/3;
                var l=V(x+Mathf.Cos(a),2.31f+Mathf.Sin(a),3.382f);
                var r=V(x+Mathf.Cos(a+1.047f),2.31f+Mathf.Sin(a+1.047f),3.382f);
                k.Beam(l,r,.041f,Cream);
                if(i%2==0) k.Beam(l,V(x,2.31f,3.382f),.04f,Gold);
            }
            Table(k,x,5.5f,3.19f,.96f);
            k.Box(x,1.04f,5.5f,1.29f,.09f,.69f,Teal);
            k.Box(x,1.113f,5.5f,1.16f,.07f,.63f,White);
            p.Stand("work",x,4.52f,0);
            foreach(int u in Both) for(int i=0;i<3;i++)
            {
                float a=x+u*2.36f,z=7.2f+i*2.44f;
                Table(k,a,z,2.72f,.61f);
                Bench(p,a,z+.82f,180,2.62f,2,"learn",false);
            }
        }
        static void Wing(Place p,int s)
        {
            var k=p.K;float x=s*13.25f;
            using(k.In(V(x,0,3.75f))) Pitch(k,5.5f,10.75f,9.23f,14.9f);
            foreach(int u in Both)
            using(k.In(V(x,0,3.75f+10.6f*u),u>0?0:180))
            {
                k.Wall(0,4.65f,0,11,9.3f,.3f,White);
                k.Box(0,.61f,0,11.12f,1.19f,.48f,StonePale);
                k.Box(0,4.71f,.09f,11.14f,.37f,.41f,Brown);
                foreach(int j in Both)
                {
                    Pane(k,3.56f*j,2.8f,1.48f,2.05f);
                    Pane(k,3.56f*j,7.12f,1.38f,2.12f,.3f,false);
                }
                Pane(k,0,2.8f,1.62f,2.05f);
                Pane(k,0,7.12f,1.62f,2.12f,.3f,false);
                foreach(float a in new[]{-5.28f,-1.81f,1.81f,5.28f})
                    {
                        if(Plain) { Panel(k,a,5.16f,.31f,.24f,8.21f,Brown); continue; }
                        k.Box(a,6.95f,.14f,.24f,4.49f,.32f,Brown);
                        k.Box(a,3.03f,.14f,.23f,3.64f,.28f,Brown);
                        foreach(int j in Both)
                        {
                            if(Mathf.Abs(a+j*.81f)>5.4f) continue;
                            k.Beam(V(a,8.51f,.18f),V(a+j*.81f,9.23f,.18f),.14f,Brown);
                        }
                    }
            }
            foreach(int u in Both)
            using(k.In(V(x+u*5.35f,0,3.75f),u*90))
            {
                float A(float z) => u*(3.75f-z);
                if(u==s) k.Wall(0,4.65f,0,21.2f,9.3f,.3f,White);
                else
                {
                    k.Side(21.2f,Upper,.3f,White,new Gap(A(5),0,3.28f,2.36f),new Gap(A(-1),0,3.28f,2.36f));
                    using(k.In(V(0,Upper,0))) k.Side(21.2f,4.52f,.3f,White,new Gap(A(12),0,3.12f,2.56f));
                    Leaves(k,A(5),2.36f,3.1f);
                    Leaves(k,A(-1),2.36f,3.1f);
                }
                k.Box(0,4.71f,.064f,21.12f,.37f,.4f,Brown);
                if(!Plain)
                {
                    k.Box(0,8.98f,.14f,21.18f,.32f,.35f,Brown);
                    if(u==s) k.Box(0,.65f,0,21.17f,1.28f,.47f,StonePale);
                }
                foreach(float z in new[]{-4.4f,0,4,8,12})
                {
                    if(u==s || z==8 || z==-4.4f) Pane(k,A(z),2.62f,1.46f,2,.3f,true,Brown,false);
                    if(u==s || z!=12) Pane(k,A(z),7.1f,1.53f,2,.3f,false,Brown,false);
                    if(!Plain) k.Box(A(z+1.93f),7,.15f,.21f,4.46f,.22f,Brown);
                }
            }
            if(Plain) return;
            Dorm(k,s);
            // Gilt vanes on the two matching street gables.
            k.Tube(x,12.63f,14.53f,.09f,1.11f,Brass,6);
            k.Ball(x,13.18f,14.53f,.48f,.52f,.48f,Gold,6,3);
            k.Wall(x,2.39f,3,10.4f,4.78f,.32f,StonePale);
            Classroom(p,s);
            foreach(float z in new[]{-5f,-1f,2.7f,6.7f,10.7f,13.9f})
                if(s>0 && z<1) k.Box(12.41f,4.49f,z,8.9f,.33f,.27f,Brown);
                else k.Box(x,4.49f,z,10.65f,.33f,.27f,Brown);
            Lamp(p,x,3.23f,10.7f,4.5f);
            Lamp(p,x,3.3f,-1,4.5f);
        }
        static void Stacks(Kit k)
        {
            using(k.In(V(-18.04f,0,-1.78f),90))
            {
                k.Wall(0,2.37f,0,8.87f,4.5f,.62f,Brown);
                int[] spines={Navy,Brick,Teal,Green,Oak,Dark,Plum};
                for(int j=0;j<8;j++)
                {
                    float y=.42f+j*.49f;
                    k.Box(0,y,0,8.93f,.08f,.85f,Wood);
                    for(int i=0;i<31;i++)
                    {
                        float a=(i-15)*.28f,h=.28f+((i+2*j)%4)*.036f;
                        Panel(k,a,y+.038f+h/2,.331f,.253f,h,spines[(3*i+i/4+j)%7]);
                    }
                }
                for(int i=-2;i<=2;i++) k.Box(2.17f*i,2.39f,.29f,.12f,4.46f,.37f,Oak);
            }
        }
        static void Walk(Kit k,float x,float z,float angle,float length,int n)
        {
            using(k.In(V(x,0,z),angle))
            {
                Span(k,V(0,4.46f,-1.35f),V(0,3.61f,1.75f),length,.22f,Slate);
                if(!Plain) k.Box(0,3.52f,1.33f,length,.3f,.34f,Brown);
                for(int i=0;i<=n;i++)
                {
                    float a=(i/(float)n-.5f)*(length-.38f);
                    k.Wall(a,1.91f,1.33f,.33f,3.82f,.33f,StonePale);
                    if(Plain) continue;
                    k.Box(a,.5f,1.33f,.56f,.7f,.53f,StoneLight);
                    k.Box(a,3.28f,1.33f,.5f,.22f,.46f,White);
                    foreach(int s in Both) if(s<0 && i>0 || s>0 && i<n)
                        k.Beam(V(a,2.73f,1.33f),V(a+s*.84f,3.56f,1.33f),.19f,Brown);
                }
            }
        }
        public static void Academy(Place p)
        {
            Site(p,19,15);
            var k=p.K;
            foreach(int s in Both)
            {
                Wing(p,s);
                Walk(k,s*6.55f,1.48f,-90*s,16.7f,4);
                k.Wall(18.59f*s,1.17f,-10.75f,.36f,2.34f,7.5f,StonePale);
            }
            k.Wall(0,1.17f,-14.65f,37.54f,2.34f,.4f,StonePale);
            Walk(k,0,-8.47f,0,15.8f,3);
            if(!Plain) foreach(int i in new[]{-3,-1,1,3})
            {
                k.Wall(i*2.53f,2.2f,-9.57f,.32f,4.4f,.32f,Brown);
                k.Box(i*2.53f,3.92f,-8.47f,.22f,.23f,2.98f,Brown,Quaternion.Euler(15.3f,0,0));
            }
            Walk(k,0,8.6f,180,10.5f,3);
            using(k.In(V(0,0,12.04f),90)) Pitch(k,2.21f,7.75f,8.38f,10.91f);
            k.Wall(0,4.61f,12.04f,15.64f,.34f,4.46f,Oak);
            foreach(int s in Both)
            using(k.In(V(0,0,12.04f+s*2.07f),s>0?0:180))
            {
                k.Wall(0,6.56f,0,15.5f,3.73f,.3f,White);
                for(int i=-2;i<=2;i++)
                {
                    Pane(k,i*2.94f,6.72f,1.37f,1.91f);
                    if(!Plain) k.Box(i*2.94f+1.47f,6.44f,.18f,.21f,3.54f,.21f,Brown);
                }
                for(int i=-1;i<=1;i++) using(k.In(V(5*i,0,0))) Arch(k,4.5f,2.91f,4.36f,4.52f,.49f,StonePale);
                for(int i=-2;i<2;i++) k.Wall(i*5+2.5f,2.24f,0,.54f,4.48f,.6f,StonePale);
            }
            // Open book above the central arch.
            k.Box(0,4.94f,14.45f,2.5f,1.05f,.39f,Navy);
            foreach(int j in Both)
            {
                k.Box(j*.52f,4.9f,14.69f,1,.71f,.08f,Gold,Quaternion.Euler(0,0,10*j));
                k.Box(j*.51f,4.95f,14.76f,.93f,.64f,.09f,White,Quaternion.Euler(0,0,10*j));
                if(!Plain) for(int line=0;line<3;line++) k.Box(j*.52f,4.81f+.14f*line,14.834f,.59f,.045f,.046f,Oak,Quaternion.Euler(0,0,10*j));
            }
            if(Plain) return;
            foreach(int s in Both)
            {
                k.Box(0,4.69f,12.04f+s*2.2f,15.56f,.4f,.38f,Brown);
                k.Box(0,8.18f,12.04f+s*2.18f,15.56f,.29f,.32f,Brown);
                foreach(int i in new[]{-3,-1,1,3})
                {
                    k.Box(i*2.5f,.57f,12.04f+s*2.07f,.84f,.87f,.87f,StoneLight);
                    k.Box(i*2.5f,2.9f,12.04f+s*2.07f,.85f,.27f,.86f,White);
                }
            }
            foreach(int s in Both) Lamp(p,s*4.97f,3.04f,12.04f,4.54f);
            foreach(int s in Both)
            {
                k.Tube(12.32f+s*1.51f,1.11f,-1.53f,.2f,.24f,Clay,7,.41f);
                k.Tube(12.32f+s*1.51f,1.24f,-1.53f,.36f,.04f,Straw,7);
            }
            k.Box(12.32f,1.04f,-1.53f,1.32f,.1f,1.45f,Teal);
            Table(k,12.32f,-1.53f,5.45f,1.36f);
            foreach(int s in Both) Bench(p,12.32f,-1.53f+s*1.23f,s==1?180:0,5.35f,4);
            Stacks(k);
            foreach(int i in new[]{-1,0,1})
                foreach(int s in Both)
                {
                    k.Box(-12.68f+i*1.54f,1.027f,-1.24f+s*.39f,.94f,.089f,.55f,s<0?Teal:Brick);
                    k.Box(-12.68f+i*1.54f,1.098f,-1.24f+s*.39f,.85f,.06f,.5f,White);
                }
            foreach(int u in Both) foreach(int s in Both)
            {
                float a=2.4f*u,b=2.85f*s-.3f;
                k.Wall(a,.41f,b,2.69f,.48f,3.63f,Oak);
                Mat(k,a,.671f,b,2.39f,3.35f,Bark);
                for(int j=-1;j<=1;j++) Sprig(k,a,.65f,b+j*1.04f,.92f,s>0?Green:Lime);
            }
            Table(k,-12.68f,-1.24f,4.85f,1.48f);
            foreach(int s in Both) Bench(p,-12.68f,-1.24f+s*1.31f,s==1?180:0,4.78f,3);
            Table(k,-10.17f,-4.79f,2.67f,.88f);
            p.Stand("work",-10.17f,-5.77f,0);
            foreach(int i in new[]{-1,0,1})
            {
                float x=-12.67f+i*3.24f;
                k.Wall(x,1.65f,-13.08f,.84f,3.3f,.84f,Stone);
                k.Box(x,3.29f,-13.08f,1.18f,.25f,1.18f,StoneLight);
                k.Box(x,.5f,-13.08f,1.28f,.76f,1.28f,StoneDark);
                k.Tube(x,1.99f+i*.23f,-12.647f,.396f,.052f,Soot,7,.32f,Quaternion.Euler(90,0,0));
                k.Tube(x,1.99f+i*.23f,-12.609f,.22f,.042f,StoneDark,6,.13f,Quaternion.Euler(90,0,0));
                k.Tube(x,.19f,-12.67f,1.17f,.032f,StoneDark,7);
            }
            k.Wall(13.35f,.53f,-12.5f,7.31f,.77f,1.88f,Oak);
            for(int i=-2;i<=2;i++) Sprig(k,13.35f+i*1.45f,.88f,-12.5f,1.22f,i%2==0?Leaf:Green);
            for(int i=0;i<4;i++) p.Stand("train",-17+i*2.81f,-9.16f,180);
            Vestry(p,-16.65f,1.35f,180,Navy,Teal); Vestry(p,17.35f,1.35f,180,Navy,Teal);
        }
    }
}
