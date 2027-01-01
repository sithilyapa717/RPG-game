using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        // The arcade is solid above the spring, with the soffit exposed.
        static void Arch(Kit k,float gap,float spring,float apex,float top,float depth,int c)
        {
            for(int s=-1;s<=1;s+=2)
            {
                var a=V(s*gap/2,spring,0);
                for(int j=1;j<=3;j++)
                {
                    float t=j/3f;
                    var b=V(s*gap/2*(1-t*t),spring+(apex-spring)*t,0);
                    var l=s>0?b:a; var r=s>0?a:b;
                    var d=V(0,0,depth/2);
                    var u=V(l.x,top,0); var v=V(r.x,top,0);
                    k.Quad(l+d,r+d,v+d,u+d,c);
                    k.Quad(r-d,l-d,u-d,v-d,c);
                    k.Quad(l-d,r-d,r+d,l+d,StoneLight);
                    if(!Plain) Span(k,a,b,depth+.14f,.18f,White);
                    a=b;
                }
            }
        }
        static void Lancet(Kit k,float x,float low,float high,float w,float thickness=.4f)
        {
            foreach(int s in Both)
            using(k.In(V(x,low,thickness*s/2),s<0?180:0))
            {
                if(Plain && s<0) continue;
                float h=high-low, t=h-w*.58f;
                void Face(float pad,float z,int c)
                {
                    float r=w/2+pad;
                    Panel(k,0,(t-pad)/2,z,2*r,t+pad,c);
                    k.Tri(V(-r,t,z),V(r,t,z),V(0,h+pad,z),c);
                }
                if(!Plain) Face(.16f,.023f,StoneLight);
                k.Glow=true; Face(0,.046f,Glass); k.Glow=false;
                if(Plain) continue;
                Panel(k,0,t*.58f,.072f,w,.11f,StonePale);
                Panel(k,0,t/2,.074f,.1f,t,StonePale);
                k.Box(0,-.12f,.08f,w+.49f,.24f,.31f,White);
                foreach(int u in Both) Span(k,V(u*w/2,t,.08f),V(0,h,.08f),.19f,.16f,White);
            }
        }
        static void Wheel(Kit k,float x,float y,float z,float r,bool glass)
        {
            using(k.In(V(x,y,z)))
            {
                int n=Plain?12:24;
                if(!Plain) k.Tube(0,0,-.065f,r+.19f,.09f,glass?StoneLight:Brass,n,-1,Quaternion.Euler(90,0,0));
                Vector3 Point(int i,float a,float depth) => V(Mathf.Cos(i*2*Mathf.PI/n)*a,Mathf.Sin(i*2*Mathf.PI/n)*a,depth);
                for(int i=0;i<n;i++)
                {
                    k.Glow=glass;
                    k.Tri(V(0,0,0),Point(i,r,0),Point(i+1,r,0),glass?Glass:Gold);
                    k.Glow=false;
                    if(Plain) continue;
                    k.Quad(Point(i,r,0),Point(i,r+.21f,0),Point(i+1,r+.21f,0),Point(i+1,r,0),glass?White:Brass);
                    if(glass && i%2==0) k.Tri(Point(i-1,.18f*r,.023f),Point(i,r,.023f),Point(i+1,.18f*r,.023f),StonePale);
                    if(!glass)
                    {
                        if(i%2==0) k.Tri(Point(i-1,r+.16f,0),Point(i,r+(i%4==0?.83f:.59f)*r/1.85f,0),Point(i+1,r+.16f,0),Gold);
                        k.Tri(V(0,0,r*.31f),Point(i,r*.84f,.022f),Point(i+1,r*.84f,.022f),i<12?Lit:Brass);
                        if(i==0) k.Box(0,0,r*.16f,1.9f*r,r*.08f,r*.34f,Gold);
                    }
                }
            }
        }
        // Alternating blue panes and open tracery admit the eastern sky above the gold disc.
        static void EastWindow(Kit k)
        {
            if(Plain)
            {
                k.Wall(0,6,0,10,12,.4f,StonePale);
                Wheel(k,0,9.14f,.25f,2.43f,true);
                return;
            }
            k.Side(10,12,.4f,StonePale,new Gap(0,6.46f,11.82f,5.36f));
            const int n=24;
            Vector3 P(int i,float r,float z)
            {
                float a=i*2*Mathf.PI/n;
                return V(Mathf.Cos(a)*r,Mathf.Sin(a)*r,z);
            }
            using(k.In(V(0,9.14f,0)))
            for(int i=0;i<n;i++)
            {
                var a=P(i,2.38f,.2f);var b=P(i+1,2.38f,.2f);
                var d=V(0,0,.4f);
                k.Quad(a,b,b-d,a-d,StoneLight);
                foreach(int s in Both)
                {
                    var l=P(s*i,1,0);var r=P(s*(i+1),1,0);
                    var z=V(0,0,s*.2f);
                    Vector3 Edge(Vector3 v) => z+v*(2.68f/Mathf.Max(Mathf.Abs(v.x),Mathf.Abs(v.y)));
                    k.Quad(z+l*2.62f,Edge(l),Edge(r),z+r*2.62f,StonePale);
                    k.Quad(z+l*2.38f,z+l*2.62f,z+r*2.62f,z+r*2.38f,White);
                    var g=V(0,0,s*.03f);
                    k.Glow=true;
                    k.Quad(g+l*1.96f,g+l*2.39f,g+r*2.39f,g+r*1.96f,Glass);
                    k.Tri(g,g+l*.52f,g+r*.52f,Glass);
                    if((s>0?i:n-i-1)%2==0) k.Quad(g+l*.52f,g+l*1.96f,g+r*1.96f,g+r*.52f,Glass);
                    k.Glow=false;
                    k.Tri(r*.48f+z,l*.48f+z,l*2.42f+z,White);
                }
            }
        }
        static void BellTower(Place p)
        {
            var k=p.K;
            const float a=2.75f,b=4;
            using(k.In(V(-6.45f,0,13.35f)))
            {
                foreach(int s in Both)
                {
                    using(k.In(V(0,F,s*(b-.18f)),s<0?180:0))
                    {
                        if(s<0 && !Plain) k.Side(2*a,18,.36f,StonePale,new Gap(.2f,0,2.67f,1.84f));
                        else k.Wall(0,9,0,2*a,18,.36f,StonePale);
                        foreach(float y in new[]{4f,10f,14f})
                            if(s<0 || y!=4) Lancet(k,0,y,y+2.5f,.83f,.36f);
                        if(s>0 && Plain)
                        {
                            Panel(k,0,5.36f,.41f,2.23f,6.68f,Teal);
                            Wheel(k,0,6,.49f,.62f,false);
                        }
                        if(s>0 && !Plain)
                        {
                            k.Box(0,5.47f,.29f,2.23f,6.57f,.24f,Teal);
                            k.Box(0,8.82f,.26f,2.8f,.17f,.31f,Gold);
                            foreach(int j in Both)
                            {
                                k.Tri(V(0,2.19f,.41f),V(1.115f*j,2.19f,.41f),V(1.115f*j,1.12f,.41f),Teal);
                                k.Tri(V(0,2.19f,.41f),V(1.115f*j,1.12f,.41f),V(1.115f*j,2.19f,.41f),Teal);
                                k.Box(j*1.02f,5.47f,.435f,.083f,6.55f,.06f,Gold);
                                k.Wall(2.23f*j,1.6f,.08f,.68f,3.2f,.49f,StoneLight);
                                k.Box(2.23f*j,3.16f,.09f,.79f,.21f,.59f,White);
                            }
                            Wheel(k,0,6,.49f,.57f,false);
                        }
                    }
                    using(k.In(V(s*(a-.18f),0,0),s*90))
                    {
                        k.Wall(0,9+F,0,2*b-.72f,18,.36f,StonePale);
                        foreach(int j in Both)
                        {
                            if(!Plain) k.Box(j*3.57f,9.1f,.17f,.5f,18,.35f,White);
                            Lancet(k,j*1.56f,13,16,1,.36f);
                        }
                    }
                }
                foreach(float y in new[]{3.5f,12.9f,18.18f})
                    foreach(int j in Both)
                    {
                        k.Box(0,y,j*3.98f,5.89f,.32f,.42f,White);
                        k.Box(j*2.74f,y,0,.41f,.32f,7.54f,White);
                    }
                foreach(int s in Both)
                {
                    Span(k,V(0,18.25f,s*4.16f),V(0,19,s*2.1f),5.8f,.18f,Slate);
                    Span(k,V(2.88f*s,18.25f,0),V(2.1f*s,19,0),4.22f,.18f,Slate);
                    foreach(int u in Both)
                    {
                        var aa=V(2.88f*s,18.25f,u*4.16f);var bb=V(2.1f*s,19,u*2.1f);var c=V(2.88f*s,18.25f,u*2.1f);
                        k.Tri(aa,bb,c,Slate); k.Tri(aa,c,bb,Slate);
                    }
                    k.Box(0,19,s*1.93f,4.38f,.25f,.43f,White);
                    k.Box(1.93f*s,19,0,.43f,.25f,3.43f,White);
                }
                for(int i=0;i<4;i++) using(k.In(Vector3.zero,i*90))
                {
                    k.Box(1.84f,20.74f,1.84f,.61f,3.6f,.61f,White);
                    using(k.In(V(0,0,1.84f))) Arch(k,3.08f,20.96f,22.36f,22.64f,.6f,StonePale);
                }
                k.Box(0,22.72f,0,4.74f,.32f,4.74f,White);
                k.Tube(0,23.28f,0,3.26f,.88f,Slate,8,2.16f,Quaternion.Euler(0,22.5f,0));
                k.Tube(0,27.77f,0,2.16f,8.1f,Slate,8,.08f,Quaternion.Euler(0,22.5f,0));
                if(Plain) k.Box(0,32.24f,0,.31f,1.13f,.31f,Gold);
                else k.Tube(0,32.24f,0,.082f,1.13f,Gold);
                k.Ball(0,32.67f,0,.66f,.66f,.66f,Gold,8,4);
                k.Tube(0,21.72f,0,.11f,1.8f,Iron);
                k.Tube(0,20.69f,0,.77f,1.24f,Gold,10,.43f);
                k.Tube(0,20.08f,0,.98f,.37f,Brass,10,.72f);
                k.Ball(0,19.84f,0,.42f,.48f,.42f,Iron);
                if(Plain) return;
                k.Beam(V(.8f,16.51f,-2.93f),V(.8f,18.11f,-2.93f),.046f,Brown);
                k.Beam(V(.8f,18.11f,-2.93f),V(.8f,18.11f,0),.046f,Brown);
                k.Beam(V(.8f,18.11f,0),V(.61f,20.37f,0),.046f,Brown);
                k.Beam(V(.56f,16.54f,-2.93f),V(1.04f,16.54f,-2.93f),.07f,Brass);
                // The switchbacks end at the bell's service landing.
                for(int i=0;i<6;i++)
                {
                    int s=i%2==0?1:-1;
                    float h=F+i*2.6f;
                    Flight(k,s*.86f,h,-s*2.16f,s==1?0:180,16,1.72f,.27f,2.6f/16);
                    k.Wall(0,h+2.49f,s*2.91f,4.8f,.22f,1.5f,Oak);
                    foreach(int u in Both) Rail(k,1.71f*u,h+2.6f,s*2.9f,1.46f,90);
                    if(i==5) Rail(k,.86f,h+2.6f,s*2.16f,1.72f);
                }
            }
        }
        static void Candle(Place p,float x,float y,float z,float h,bool light)
        {
            var k=p.K;
            k.Tube(x,y+h/2,z,.078f,h,White,6);
            k.Glow=true; k.Tube(x,y+h+.085f,z,.062f,.17f,Lit,5,0); k.Glow=false;
            if(light) p.Lamp(x,y+h+.07f,z);
        }
        public static void DawnTemple(Place p)
        {
            Site(p,9.5f,17.5f,StonePale);
            var k=p.K;
            BellTower(p);
            using(k.In(V(0,0,-3.5f))) Pitch(k,5,13.5f,12,17.9f,StonePale,.54f,false);
            foreach(int s in Both)
            {
                using(k.In(V(0,0,s>0?9.8f:-16.8f),s>0?0:180))
                {
                    if(s>0)
                    {
                        k.Side(10,12,.4f,StonePale,new Gap(0,0,6,3.6f));
                        Arch(k,3.6f,3.24f,5.18f,6,.4f,StonePale);
                        Leaves(k,0,3.6f,3.06f,.4f);
                        Wheel(k,0,8,.25f,1.45f,true);
                    }
                    else
                    {
                        EastWindow(k);
                    }
                    foreach(int j in Both) Lancet(k,3.6f*j,5.4f,10.9f,1.17f);
                }
                float end=s<0?9.35f:9.6f;
                using(k.In(V(s*8.45f,0,(end-17)/2),s*90))
                {
                    k.Wall(0,2.9f,0,end+17,5.8f,.4f,StonePale);
                    for(int i=0;i<5;i++) Lancet(k,s*((end-17)/2+14.1f-5.3f*i),1.4f,5.22f,1.69f);
                }
                using(k.In(V(s*4.8f,0,-3.5f),s*90))
                {
                    k.Wall(0,10.09f,0,26.2f,4.22f,.4f,StonePale);
                    for(int i=-2;i<=2;i++)
                    {
                        Lancet(k,i*5.25f,8.62f,11.71f,1.8f);
                        if(!Plain) using(k.In(V(i*5.25f,0,0))) Arch(k,4.58f,4.5f,7.65f,8.1f,.47f,StonePale);
                    }
                }
                Span(k,V(4.8f*s,8.45f,-3.6f),V(9.05f*s,5.44f,-3.6f),27.44f,.26f,Slate,true);
                foreach(int u in Both)
                {
                    float z=u<0?-16.8f:9.35f;
                    if(u>0 && s<0) continue;
                    using(k.In(V(s*6.65f,0,z)))
                    {
                        if(u>0) k.Side(3.7f,5.88f,.38f,StonePale,new Gap(0,0,3.2f,2.1f));
                        else { k.Wall(0,2.94f,0,3.7f,5.88f,.38f,StonePale); Lancet(k,0,1.45f,5.15f,1.48f,.38f); }
                        var a=V(-1.85f*s,5.88f,0); var b=V(1.85f*s,5.88f,0);var t=V(-1.85f*s,8.46f,0);
                        k.Tri(a,b,t,StonePale); k.Tri(t,b,a,StonePale);
                    }
                }
                for(int i=0;i<=5;i++)
                {
                    float z=-16.625f+5.25f*i;
                    k.Wall(s*8.93f,2.72f,z,.94f,5.44f,.83f,StoneLight);
                    if(Plain) continue;
                    k.Box(s*8.94f,.6f,z,1.08f,1.18f,1.11f,StonePale);
                    k.Box(s*8.94f,5.34f,z,1.09f,.28f,1.06f,White);
                    k.Box(s*4.8f,9.92f,z,.76f,3.78f,.76f,White);
                    k.Wall(s*4.8f,4.14f,z,.75f,8.28f,.75f,StonePale);
                    k.Box(s*4.8f,.59f,z,.98f,.84f,.98f,StoneLight);
                    k.Box(s*4.8f,4.51f,z,1,.29f,1,White);
                    k.Box(s*4.49f,5.82f,z,.27f,10.85f,.32f,StoneLight);
                    k.Box(s*4.49f,10.96f,z,.55f,.32f,.59f,White);
                    Span(k,V(s*4.57f,10.9f,z),V(s*2.8f,14.31f,z),.34f,.36f,Brown);
                    Span(k,V(s*2.8f,14.31f,z),V(0,17.55f,z),.34f,.36f,Brown);
                }
            }
            using(k.In(V(6.6f,0,12.3f))) Pitch(k,2.2f,2.92f,4.22f,6.92f);
            foreach(int s in Both) k.Wall(6.6f+1.93f*s,2.18f,14.93f,.38f,4.35f,.4f,Brown);
            if(Plain)
            {
                using(k.In(V(0,0,11.34f))) Pitch(k,2.41f,1.6f,4.46f,6.21f,White,.33f,false);
                foreach(int s in Both) k.Box(s*2.16f,2.23f,12.65f,.57f,4.46f,.59f,StonePale);
                k.Box(6.6f,.68f,12.4f,2.64f,1,.76f,Oak);
                k.Box(0,.2f,1,2.46f,.03f,21,Brick);
                using(k.In(V(0,0,12.65f))) Arch(k,3.8f,3.4f,4.39f,4.46f,.55f,StonePale);
                return;
            }
            k.Box(0,.193f,1,2.46f,.03f,21,Brick);
            // Vestry and the stair door under the tower.
            using(k.In(V(-6.55f,0,4.55f)))
            {
                k.Side(3.82f,5.68f,.27f,StonePale,new Gap(0,0,2.8f,1.83f));
                using(k.In(Vector3.zero,180)) Leaves(k,0,1.83f,2.62f,.27f);
            }
            k.Wall(-4.83f,2.55f,6.98f,.32f,5.1f,4.61f,StonePale);
            k.Wall(-8,1.33f,6.7f,.49f,2.32f,2.31f,Wood);
            
            
            k.Box(-6.55f,4.97f,6.95f,3.8f,.2f,4.9f,Oak);
            Lamp(p,-6.55f,3.42f,6.95f,4.97f);
            k.Box(-7.73f,1.29f,6.8f,.08f,.14f,.43f,Brass);
            // Portal porch, with the inner leaves laid back against the wall.
            foreach(int s in Both)
            {
                k.Wall(s*2.16f,1.86f,12.65f,.57f,3.72f,.59f,StonePale);
                k.Box(s*2.16f,.57f,12.65f,.82f,.84f,.86f,StoneLight);
                k.Box(s*2.16f,3.32f,12.65f,.76f,.23f,.78f,White);
                k.Box(s*2.16f,3.84f,11.33f,.32f,.4f,3.18f,Brown);
                k.Box(s*2.16f,3.63f,10.12f,.55f,.78f,.34f,StoneLight);
                k.Box(s*2.16f,3.36f,12.94f,.28f,.13f,.52f,Iron);
                k.Beam(V(s*2.16f,3.02f,12.62f),V(s*2.16f,3.95f,11.71f),.23f,Brown);
                k.Box(s*2.16f,4.04f,12.65f,.56f,1.15f,.59f,StonePale);
                Lamp(p,s*2.16f,2.65f,13.04f,3.4f);
            }
            using(k.In(V(0,0,11.34f))) Pitch(k,2.41f,1.6f,4.46f,6.21f,White,.33f,false);
            using(k.In(V(0,0,12.65f))) Arch(k,3.8f,3.4f,4.39f,4.46f,.55f,StonePale);
            Wheel(k,0,5.16f,13,.42f,false);
            k.Box(6.6f,1.19f,12.4f,2.89f,.16f,.91f,Wood);
            k.Box(6.6f,1.47f,12.4f,.78f,.42f,.51f,Teal);
            k.Box(6.6f,1.7f,12.4f,.84f,.09f,.57f,Gold);
            Wheel(k,6.6f,5.05f,15.29f,.41f,false);
            Mat(k,6.6f,1.768f,12.4f,.4f,.08f,Iron);
            Lamp(p,6.6f,3.13f,15.24f,4.23f);
            for(int i=0;i<4;i++) foreach(int s in Both) Bench(p,s*2.86f,-2.5f+i*2.92f,180,3.22f,3);
            for(int i=-2;i<=2;i++) foreach(int j in Both) p.Stand("pray",i*1.28f,-7.93f+j*.93f,180);
            k.Wall(0,.72f,-12.28f,4.2f,1.08f,1.08f,White);
            k.Box(0,1.3f,-12.28f,4.57f,.19f,1.42f,StoneLight);
            k.Box(0,1.42f,-12.28f,1.74f,.07f,1.53f,Rust);
            foreach(int s in Both)
            {
                k.Box(s*.31f,1.53f,-12.27f,.64f,.11f,.86f,Oak,Quaternion.Euler(0,0,8*s));
                k.Box(s*.31f,1.605f,-12.27f,.6f,.095f,.82f,Plaster,Quaternion.Euler(0,0,8*s));
            }
            k.Box(0,.88f,-11.55f,1.74f,1.08f,.065f,Rust);
            k.Box(0,.39f,-11.54f,1.77f,.13f,.11f,Gold);
            foreach(int s in Both)
            {
                k.Box(s*1.17f,.215f,1,.055f,.023f,20.2f,Gold);
                for(int j=0;j<4;j++)
                {
                    float z=-11.375f+j*5.25f;
                    k.Beam(V(s*4.72f,5.3f,z),V(s*3.93f,5.3f,z),.09f,Iron);
                    Lamp(p,s*3.93f,4.19f,z,5.31f);
                }
                k.Box(s*3.1f,4.22f,-16.48f,.99f,6.25f,.24f,Teal);
                Candle(p,s*1.81f,1.38f,-12.3f,.75f,false);
                k.Box(s*3.1f,1.21f,-16.47f,1.01f,.19f,.34f,Gold);
                k.Box(s*3.1f,7.35f,-16.47f,1.23f,.14f,.4f,Brass);
            }
            p.Stand("work",0,-13.69f,0);
            foreach(int s in Both) Vestry(p,s*7.6f,-15.45f,0,Plum,Brick);
            foreach(int s in Both) p.Stand("work",s*3.26f,-12.9f,-s*35);
            Wheel(k,0,4.22f,-16.54f,1.85f,false);
            k.Wall(6.6f,.68f,12.4f,2.64f,1,.76f,Oak);
            foreach(int s in Both)
            {
                k.Box(6.6f+s*1.93f,4.13f,12.32f,.29f,.32f,5.91f,Brown);
                k.Beam(V(6.6f+s*1.93f,3.13f,14.93f),V(6.6f+s*1.93f,4.15f,13.98f),.21f,Brown);
                k.Box(6.6f+s*1.93f,.55f,14.93f,.59f,.76f,.66f,StoneLight);
                k.Beam(V(6.6f+s*1.93f,3.11f,14.93f),V(6.6f+s*.98f,4.19f,14.93f),.2f,Brown);
                k.Box(6.6f+s*1.93f,3.97f,14.93f,.51f,.31f,.58f,Oak);
                k.Wall(s*4.66f,4.06f,-17.01f,.56f,8.12f,.67f,StoneLight);
                k.Box(s*4.66f,8.19f,-17.01f,.76f,.25f,.9f,White);
            }
            p.Stand("work",6.6f,11.21f,0);
            foreach(int s in Both) p.Stand("visit",6.6f+.72f*s,13.39f,180);
            foreach(float z in new[]{-11f,-5f,2f})
            {
                k.Wall(-7.78f,.7f,z,.68f,1,1.82f,Brown);
                k.Box(-7.78f,1.2f,z,.84f,.12f,1.94f,Brass);
                for(int i=-2;i<=2;i++) Candle(p,-7.78f,1.26f,z+i*.35f,i%2==0?.36f:.2f,i==0);
                p.Stand("visit",-6.75f,z,-90);
            }
        }
    }
}
