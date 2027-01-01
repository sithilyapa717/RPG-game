using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class CastleWorks
    {
        public static void Castle(Place p) => new Ward(p).Build();

        sealed partial class Ward
        {
            readonly Place p;
            readonly Kit k;
            static readonly int[] Both = { -1, 1 };
            const int Lime = StoneLight, Ashlar = StonePale, RoofBlue = Navy;
            readonly bool far = Kit.Plain;
            internal Ward(Place place) { p = place; k = p.K; }

            internal void Build()
            {
                p.Size(48,37);
                Courts();
                Curtain();
                Gate();
                using (k.In(new V(27.2f,6,-17))) Keep();
                using (k.In(new V(-.8f,6,-15.5f))) Hall();
                using (k.In(new V(-22.58f,6,-17.55f),0,.92f)) Chapel();
                Garden();
                Bailey();
                using(k.In(new V(-34.5f,6,-15.5f))) Lodgings(false);
                using(k.In(new V(-27,3,22.7f),180)) Lodgings(true);
            }

            // Front-facing surfaces in the current local frame.
            void Face(float x,float y,float z,float w,float h,int c)
            {
                k.Quad(new V(x-w/2,y-h/2,z),new V(x+w/2,y-h/2,z),
                       new V(x+w/2,y+h/2,z),new V(x-w/2,y+h/2,z),c);
            }
            void Top(float x,float y,float z,float w,float d,int c)
            {
                k.Quad(new V(x-w/2,y,z-d/2),new V(x-w/2,y,z+d/2),
                       new V(x+w/2,y,z+d/2),new V(x+w/2,y,z-d/2),c);
            }
            void Block(float x,float low,float z,float w,float h,float d,int colour=Lime)
                => k.Wall(x,low+h/2,z,w,h,d,colour);

            void Terrace(float a,float b,float back,float front,float y,int surface=Ashlar)
            {
                float x=(a+b)/2,z=(back+front)/2,w=b-a,d=front-back;
                p.Floor(x,z,w/2,d/2,y);
                Block(x,-1,z,w,y+1,d,Stone);
                Top(x,y+.021f,z,w,d,surface);
            }
            void Barrier(float a,float b,float y,float z,bool balusters=false)
            {
                float x=(a+b)/2,w=b-a;
                Block(x,y,z,w,balusters?.46f:1,.46f,Lime);
                if(far) return;
                k.Box(x,y+1.075f,z,w,.19f,.56f,Ashlar);
                if(!balusters) return;
                k.Solid(x,y+.76f,z,w,.6f,.34f);
                int n=Mathf.CeilToInt(w/1.3f);
                for(int i=0;i<=n;i++) k.Box(a+.2f+(w-.4f)*i/n,y+.72f,z,.38f,.55f,.38f,Ashlar);
            }
            void SideRail(float x,float a,float b,float y)
            {
                using(k.In(new V(x,0,0),-90)) Barrier(a,b,y,0);
            }

            // Rise from either end. Outside flights have solid masonry cheeks down to grade.
            void Approach(float x,float w,float a,float b,float back,float front,bool steps=false)
            {
                float z=(a+b)/2,y=(back+front)/2,d=b-a,h=back-front;
                float length=Mathf.Sqrt(d*d+h*h);
                var q=Quaternion.Euler(Mathf.Atan2(h,d)*Mathf.Rad2Deg,0,0);
                p.Ramp(x,z,w/2,d/2,back,front);
                k.Solid(x,y-.08f,z,w,.16f,length,q);
                using(k.In(new V(x,0,0)))
                {
                    if(!steps||far)
                        k.Quad(new V(-w/2,back+.025f,a),new V(-w/2,front+.025f,b),new V(w/2,front+.025f,b),new V(w/2,back+.025f,a),steps?Ashlar:Sand);
                    else
                    {
                        int count=Mathf.CeilToInt(Mathf.Abs(h)/.2f);
                        for(int i=0;i<count;i++)
                        {
                            int j=h>0?i:count-1-i;
                            float t=a+j*d/count,r=Mathf.Max(back,front)-Mathf.Abs(h)*i/count;
                            Top(0,r,t+d/count/2,w,d/count,Ashlar);
                            using(k.In(new V(0,r,t+(h>0?d/count:0)),h>0?0:180))
                                Face(0,-Mathf.Abs(h)/count/2,0,w,Mathf.Abs(h)/count,Lime);
                        }
                    }
                    Face(0,(front-1)/2,b,w,front+1,Stone);
                    using(k.In(V.zero,180)) Face(0,(back-1)/2,-a,w,back+1,Stone);
                    foreach(int s in Both)
                    {
                        float u=s*w/2;
                        using(k.In(new V(u,0,z),s*90))
                        {
                            float l=s*d/2;
                            V A=new V(l,-1,0),B=new V(-l,-1,0),C=new V(-l,front+1,0),D=new V(l,back+1,0);
                            if(s==1) k.Quad(B,A,D,C,Stone); else k.Quad(A,B,C,D,Stone);
                            V e=new V(0,0,-.46f);
                            if(s==1) k.Quad(C+e,D+e,A+e,B+e,Lime); else k.Quad(D+e,C+e,B+e,A+e,Lime);
                        }
                        k.Quad(new V(u-.23f*s-.23f,back+1,a),new V(u-.23f*s-.23f,front+1,b),
                               new V(u-.23f*s+.23f,front+1,b),new V(u-.23f*s+.23f,back+1,a),Ashlar);
                        if(!far)
                        {
                            Face(u-s*.23f,front+.5f,b,.46f,1,Lime);
                            using(k.In(V.zero,180)) Face(-u+s*.23f,back+.5f,-a,.46f,1,Lime);
                        }
                        k.Solid(u-s*.23f,y+.49f,z,.46f,1.19f,length,q);
                        if(!far)
                        {
                            k.Box(u-s*.23f,y+1.08f,z,.57f,.19f,length,Ashlar,q);
                            if(x!=0)
                            {
                                float foot=h>0?b:a;
                                Block(u-s*.23f,Mathf.Min(back,front),foot,.67f,1.23f,.68f);
                                k.Box(u-s*.23f,Mathf.Min(back,front)+1.21f,foot,.81f,.28f,.82f,Ashlar,null,.67f);
                            }
                        }
                    }
                }
            }
            void Courts()
            {
                Undercroft();
                Terrace(-41,41,-2,16,3);
                Terrace(-41,-3.5f,16,30,3);
                Terrace(3.5f,41,16,30,3);
                Terrace(-3.5f,3.5f,34,36.5f,0,Sand);
                Approach(0,7,16,34,3,0);
                Approach(-26.45f,6.1f,-2,16,6,3);
                Approach(13,6,-2,4,6,3,true);
                Barrier(-41,-29.5f,6,-2.22f);
                Barrier(-23.4f,10,6,-2.22f,true);
                Barrier(16,41,6,-2.22f);
                Approach(-32,3,-30,-24,9,6,true);
                Approach(32,3,18,30,3,9,true);
            }

            void Teeth(float width,float y,float z,int count,float h=1)
            {
                float pitch=width/count;
                for(int i=0;i<count;i++)
                {
                    float x=(i+.5f)*pitch-width/2;
                    if(!far)
                    {
                        float w=pitch*.59f;
                        Top(x,y+h,z,w,.68f,Ashlar);
                        foreach(int t in Both)
                        {
                            using(k.In(new V(x,y,z),90*t)) Face(0,h/2,w/2,.68f,h,Ashlar);
                            using(k.In(new V(x,y,z),90*t+90)) Face(0,h/2,.34f,w,h,Ashlar);
                        }
                    }
                    else
                    {
                        Face(x,y+h/2,z+.34f,pitch*.59f,h,Ashlar);
                        using(k.In(new V(x,0,z-.34f),180)) Face(0,y+h/2,0,pitch*.59f,h,Ashlar);
                    }
                }
            }
            void WallRun(float a,float b,float z,float turn)
            {
                using(k.In(new V(0,0,0),turn))
                {
                    float x=(a+b)/2,w=b-a;
                    var c=k.M.MultiplyPoint3x4(new V(x,0,z));
                    p.Floor(c.x,c.z,turn==0||turn==180?w/2:1.5f,turn==0||turn==180?1.5f:w/2,9);
                    using(k.In(new V(x,0,z)))
                    {
                        Block(0,-1,0,w,10,3);
                        Block(0,9,1.15f,w,1,.7f,Ashlar);
                        Teeth(w,10,1.15f,Mathf.RoundToInt(w/2.65f));
                        int bays=Mathf.RoundToInt(w/11);
                        if(far)
                        {
                            Face(0,1.18f,1.58f,w,2.45f,Stone);
                            Face(0,8.77f,1.56f,w,.42f,Ashlar);
                            for(int i=0;i<bays;i++)
                            {
                                float u=w*i/bays-w/2;
                                if(i>0) Face(u,4.6f,1.62f,1.24f,8.18f,Ashlar);
                                if(i%2==0) Face(u+w/(2*bays),6.57f,1.54f,.35f,1.22f,Soot);
                            }
                        }
                        if(!far)
                        {
                            k.Box(0,8.67f,1.51f,w,.31f,.41f,Stone);
                            k.Box(0,8.92f,1.51f,w,.2f,.56f,Ashlar);
                            k.Box(0,8.79f,-1.51f,w,.31f,.42f,Ashlar);
                            // Battered scarp. The returns disappear inside the gate or drum.
                            k.Quad(new V(-w/2,-1,2.37f),new V(w/2,-1,2.37f),new V(w/2,2.41f,1.5f),new V(-w/2,2.41f,1.5f),Stone);
                            k.Solid(0,.74f,1.71f,w,3.49f,.46f,Quaternion.Euler(-14.3f,0,0));
                            k.Box(0,2.42f,1.51f,w,.23f,.36f,Ashlar);
                            for(int i=0;i<bays;i++)
                            {
                                float mid=w*((i+.5f)/bays-.5f);
                                for(int j=0;j<2;j++) using(k.In(V.zero,j*180))
                                {
                                    if(i%2==0) Slit(mid,j==0?6.57f:7.48f,1.53f);
                                    for(int stone=0;stone<6;stone++)
                                    {
                                        float u=((i*7+stone*11)%19-9)*.39f;
                                        float y=j==0?2.94f+.39f*((i*3+stone*5)%14):6.36f+.37f*((i+stone*5)%6);
                                        Face(mid+u,y,1.523f,stone%2==0?.86f:1.18f,.34f,stone%3==0?Ashlar:Stone);
                                    }
                                }
                                if(i%3==1)
                                {
                                    k.Box(mid,8.39f,1.96f,.58f,.43f,1.29f,Ashlar);
                                    Face(mid,8.39f,2.628f,.37f,.21f,Soot);
                                }
                            }
                            for(int i=1;i<bays;i++)
                            {
                                float pier=w*i/bays-w/2;
                                k.Box(pier,4.57f,1.56f,1.34f,8.25f,1.03f,Lime,null,.68f);
                                k.Solid(pier,4.21f,1.73f,1.23f,8.43f,.54f);
                                k.Box(pier,1.04f,1.84f,1.57f,2.2f,.93f,Stone,null,.9f);
                                k.Box(pier,2.21f,1.84f,1.62f,.23f,.99f,Ashlar);
                                k.Box(pier,8.38f,1.69f,1.48f,.51f,.8f,Ashlar);
                            }
                        }
                    }
                }
            }
            void Curtain()
            {
                WallRun(-44,44,31.5f,180);
                foreach(int s in Both)
                {
                    WallRun(-30,30,42.5f,s*90);
                    WallRun(s<0?-44:6,s<0?-6:44,31.5f,0);
                    SideRail(41.2f*s,-26.5f,26.5f,9);
                    p.Stand("guard",18*s,31.45f*s,s>0?0:180);
                    foreach(int t in Both)
                    {
                        Terrace(s*39.25f-1.75f,s*39.25f+1.75f,t*28.25f-1.75f,t*28.25f+1.75f,9);
                        SideRail(37.7f*s,t*28.25f-1.75f,t*28.25f+1.75f,9);
                        Barrier(39.25f*s-1.75f,39.25f*s+1.75f,9,26.7f*t);
                        using(k.In(new V(44*s,0,33*t))) Drum(s,t);
                    }
                }
                Barrier(-37.5f,-33.5f,9,-30.2f);
                Barrier(-30.5f,37.5f,9,-30.2f);
                Barrier(-37.5f,30.5f,9,30.2f);
                Barrier(33.5f,37.5f,9,30.2f);
            }
            // Four watches. Tall beacons on opposite corners, timber over the
            // stables and a broad open battery on the sheltered side of the keep.
            void Drum(int side,int end)
            {
                bool beacon=side==end, gallery=!beacon && end>0;
                float h=beacon?(end>0?16:17.55f):gallery?11.92f:11.28f;
                int n=far?8:12;
                k.Tube(0,(h-1)/2,0,3.65f,h+1,Lime,n);
                for(int i=0;i<4;i++) k.Solid(0,(h-1)/2,0,7.05f,h+1,2.92f,Quaternion.Euler(0,45*i,0));
                if(!far)
                {
                    k.Tube(0,.65f,0,3.98f,3.3f,Stone,n,3.65f);
                    for(int i=0;i<n;i++) using(k.In(V.zero,15+30*i))
                    {
                        Slit(0,10.52f,3.54f);
                        if(beacon) Slit(0,h-2.14f,3.54f);
                        if(i%2==0) Slit(0,6.44f,3.54f);
                        if(!gallery) k.Box(0,h-.42f,3.62f,.53f,.83f,.54f,Ashlar,null,1.28f);
                    }
                }
                if(far) for(int i=0;i<8;i++) using(k.In(V.zero,22.5f+45*i))
                    Face(0,beacon?h-2.14f:10.52f,3.41f,.34f,1.28f,Soot);
                if(gallery)
                {
                    k.Tube(0,h+.68f,0,4.55f,1.42f,Oak,10);
                    k.Tube(0,h+1.87f,0,3.65f,1.04f,Dark,10);
                    k.Tube(0,h+2.83f,0,4.91f,1.17f,RoofBlue,10,3.19f);
                    k.Tube(0,h+3.83f,0,3.19f,.83f,RoofBlue,10,0);
                    for(int i=0;i<10;i++) using(k.In(V.zero,18+36*i))
                    {
                        k.Box(1.29f,h+1.8f,4.22f,.3f,1.14f,.31f,Bark);
                        if(far) continue;
                        k.Beam(new V(0,h-1.55f,3.38f),new V(0,h,4.42f),.31f,Timber);
                        k.Box(0,h,4.31f,2.91f,.24f,.28f,Bark);
                        k.Box(0,h+1.33f,4.31f,2.91f,.17f,.24f,Bark);
                        for(int j=-2;j<=2;j++) Face(j*.51f,h+.67f,4.36f,.046f,1.17f,Brown);
                    }
                    return;
                }
                k.Tube(0,h+.11f,0,3.63f,.48f,Stone,n,4);
                k.Tube(0,h+.68f,0,4,.68f,Ashlar,n);
                if(beacon)
                {
                    k.Tube(0,h+1.42f,0,3.69f,.84f,Lime,n);
                    k.Tube(0,h+2.1f,0,4.26f,.72f,RoofBlue,n,3.42f);
                    k.Tube(0,h+5.47f,0,3.42f,6.04f,RoofBlue,n,0);
                    k.Tube(0,h+8.51f,0,.37f,1.28f,Gold,6,0);
                    if(end<0) Flag(h+8.46f,3.08f);
                    else k.Box(0,h+9.24f,0,.31f,1.87f,.31f,Gold,null,.24f);
                    if(!far) for(int i=0;i<n;i++) using(k.In(V.zero,15+30*i))
                        Face(0,h+1.36f,3.6f,.62f,.61f,Soot);
                }
                else if(far)
                {
                    k.Tube(0,h+1.22f,0,4,.45f,Ashlar,12);
                    for(int i=0;i<12;i++) using(k.In(V.zero,15+30*i))
                    {
                        Face(0,h+1.86f,3.82f,1.07f,.84f,Ashlar);
                        using(k.In(V.zero,180)) Face(0,h+1.86f,-3.14f,1.07f,.84f,Ashlar);
                    }
                }
                else for(int i=0;i<12;i++) using(k.In(V.zero,15+30*i))
                {
                    k.Box(0,h+1.23f,3.43f,1.85f,.44f,.74f,Ashlar);
                    k.Box(0,h+1.86f,3.43f,1.07f,.84f,.73f,Ashlar);
                }
            }
            void Flag(float baseY,float length)
            {
                k.Box(0,baseY+1,0,.31f,2.26f,.31f,Brass);
                V a=new V(0,baseY+2,0),b=a+new V(-length,-.46f,.37f),
                  c=b+new V(length*.27f,-.35f,-.14f),d=b-V.up*.98f,e=a-V.up;
                k.Quad(a,b,c,e,Rust); k.Tri(c,d,e,Rust);
                k.Quad(e,c,b,a,Rust); k.Tri(e,d,c,Rust);
            }
            void Slit(float x,float y,float z)
            {
                Face(x,y,z,.35f,1.22f,Stone);
                Face(x,y,z+.021f,.21f,1.11f,Soot);
                // A flared lower opening for a downward shot.
                k.Tri(new V(x-.26f,y-.51f,z+.046f),new V(x+.26f,y-.51f,z+.046f),new V(x,y-.12f,z+.046f),Soot);
            }
            // Hipped tiles, with a short ridge running along z.
            void Hip(float x,float y,float z,float w,float d,float rise,float ridge)
            {
                foreach(int s in Both) using(k.In(new V(x,y,z),s>0?0:180))
                {
                    V a=new V(-w,0,d),b=new V(w,0,d),c=new V(0,rise,ridge);
                    k.Tri(a,b,c,RoofBlue);
                    k.Quad(b,new V(w,0,-d),new V(0,rise,-ridge),c,RoofBlue);
                    if(!far&&s>0) k.Box(0,rise,0,.22f,.24f,2*ridge+.24f,Bark);
                }
            }
            void Arms()
            {
                using(k.In(new V(0,8.68f,36.76f)))
                {
                    void Shield(float r,float z,int colour)
                    {
                        Face(0,.47f*r,z,2*r,1.26f*r,colour);
                        k.Tri(new V(-r,-.16f*r,z),new V(0,-1.28f*r,z),new V(r,-.16f*r,z),colour);
                    }
                    Shield(1.43f,0,Cream); Shield(1.26f,.04f,Brass); Shield(1.12f,.08f,RoofBlue);
                    if(far)
                    {
                        for(int i=-1;i<=1;i++) Face(.56f*i,.29f,.14f,.43f,i==0?1:.66f,Gold);
                        return;
                    }
                    // The three gold towers over the white water of the mere.
                    for(int i=-1;i<=1;i++)
                    {
                        float x=i*.56f,h=i==0?.82f:.56f;
                        k.Box(x,h/2-.09f,.15f,.39f,h,.16f,Gold);
                        k.Box(x,h-.09f,.15f,.52f,.17f,.21f,75);
                        Face(x,.14f,.252f,.095f,.21f,Brown);
                    }
                    for(int i=-2;i<2;i++)
                    {
                        V Water(int j)=>new V(j*.37f,-.37f+.08f*(j%2==0?1:-1),.16f);
                        V drop=V.up*.16f;
                        k.Quad(Water(i)-drop,Water(i+1)-drop,Water(i+1),Water(i),White);
                    }
                }
            }
            void Gate()
            {
                // The ground map is single-valued. Leave the bridge over the gate to physics.
                foreach(int sign in Both)
                {
                    p.Floor(4.75f*sign,31.5f,1.25f,1.5f,9);
                    SideRail(3.72f*sign,16,27.5f,3);
                }
                Block(0,6.6f,31.5f,12,2.4f,3);
                Barrier(-3.5f,3.5f,9,30.21f);
                Block(0,9,34.75f,7,1.31f,3.5f);
                Block(0,10.31f,34.39f,7,.91f,2.78f);
                Block(0,11.22f,36.29f,7.12f,.9f,1.2f,Ashlar);
                Teeth(7,12.12f,36.52f,4);
                Arms();
                Block(0,6.6f,34.75f,7,2.4f,3.5f);
                if(!far)
                {
                    k.Box(0,10.31f,36.5f,7.19f,.24f,.45f,Stone);
                    k.Box(0,8.61f,36.58f,1.59f,2.19f,.32f,Stone);
                    // Bevel the edges of the shield down to the arch wall.
                    foreach(int t in Both)
                    {
                        V a=new V(1.43f*t,10.253f,36.76f),b=new V(a.x,8.4512f,36.76f),c=new V(0,6.8496f,36.76f);
                        V d=V.forward*.28f;
                        if(t>0){k.Quad(a,b,b-d,a-d,Cream); k.Quad(b,c,c-d,b-d,Lime);}
                        else {k.Quad(a,a-d,b-d,b,Cream); k.Quad(b,b-d,c-d,c,Lime);}
                    }
                    Top(0,10.253f,36.62f,2.86f,.28f,Cream);
                    for(int i=-3;i<=3;i++)
                    {
                        k.Box(i,10.78f,36.02f,.46f,.96f,1.33f,Ashlar,null,1.32f);
                        if(i<3) Face(i+.5f,10.78f,35.804f,.65f,.91f,StoneDark);
                    }
                    foreach(int s in Both)
                    {
                        using(k.In(new V(s*3.5f,0,31.5f),-s*90)) LampAt(0,4.44f,.43f);
                        using(k.In(new V(s*6,0,27.5f),180))
                        {
                            Pennon(0,10.11f,.15f,1.66f,4.3f);
                            LampAt(s*1.48f,5.8f,.4f);
                        }
                    }
                    for(int j=-5;j<=5;j++)
                    {
                        float x=.59f*j, y=4.77f-.014f*j*j;
                        k.Box(x,(6.75f+y)/2,35.35f,.17f,6.75f-y,.2f,Iron);
                        k.Box(x,y-.24f,35.35f,.023f,.51f,.023f,Steel,null,10);
                    }
                    foreach(float y in new[]{4.93f,5.55f,6.17f})
                        k.Box(0,y,35.26f,6.42f,.16f,.22f,Iron);
                }
                using(k.In(new V(0,0,36))) Arch(3.5f,3.275f,1);
                foreach(int s in Both)
                {
                    Pennon(s*6,12.34f,36.7f,2.14f,6.57f);
                    if(far) foreach(int t in Both) Face(6*s+1.05f*t,14.68f,36.55f,.35f,1.22f,Soot);
                    LampAt(s*4.45f,4.22f,36.9f);
                    using(k.In(new V(6*s,0,32),s*90)) Teeth(8,18,2.46f,4);
                }

                foreach(int s in Both)
                {
                    Block(6*s,-1,28.75f,5,18,2.5f);
                    Block(6*s,-1,34.7f,5,18,3.6f);
                    Block(6*s,12.44f,31.45f,5,4.56f,2.9f);
                    Block(4.75f*s,-1,31.45f,2.5f,7.6f,2.9f);
                    if(!far)
                    {
                        using(k.In(new V(6*s,0,36.5f)))
                        {
                            foreach(int t in Both) Corner(t*2.5f,0,17);
                            k.Box(0,16.86f,0,5.54f,.37f,.54f,Stone);
                            foreach(int i in new[]{-2,0,2}) k.Box(i,16.59f,0,.53f,.65f,.68f,Ashlar);
                        }
                        using(k.In(new V(8.5f*s,0,32),90*s))
                        {
                            foreach(int t in Both) Corner(t*4.5f,0,17);
                            foreach(int i in new[]{-3,0,3}) Slit(i,14.46f,.03f);
                        }
                    }
                    if(!far)
                    {
                        foreach(int j in Both)
                        {
                            Slit(6*s+j*1.05f,14.68f,36.53f);
                            Slit(6*s+j*1.65f,8.65f,36.53f);
                        }
                        k.Box(6*s,13.19f,36.51f,5.17f,.29f,.32f,Ashlar);
                        using(k.In(new V(6*s,0,32),180)) LampAt(0,11.46f,-.51f);
                    }
                    using(k.In(new V(6*s,17,32)))
                    {
                        Block(0,0,0,5.6f,1,9.5f,Ashlar);
                        Hip(0,1,0,2.31f,4.21f,6.3f,1.8f);
                        Flag(7.25f,2.97f);
                        foreach(int t in Both) Teeth(5.6f,1,4.4f*t,3);
                    }
                    p.Stand("guard",s*2.55f,35.5f,0);
                    p.Stand("guard",s*2.5f,17,180);
                }
            }
            void Peak(float w,float d,float y,float rise,int trim=Bark,int tile=RoofBlue,float extension=.6f)
            {
                float r=y+rise, e=y-extension*rise/d;
                foreach(int s in Both)
                {
                    V a=new V(-w-.5f,r,0), b=new V(-w-.5f,e,s*(d+extension)), f=new V(2*w+1,0,0);
                    V t=V.up*.24f;
                    if(s<0){a+=f;b+=f;f=-f;}
                    k.Quad(a+t,b+t,b+f+t,a+f+t,tile);
                    k.Quad(b,b+f,b+f+t,b+t,trim);
                    k.Quad(a+f,b+f,b,a,Wood);
                    if(far)
                    {
                        k.Quad(a,b,b+t,a+t,trim);
                        k.Quad(a+f+t,b+f+t,b+f,a+f,trim);
                    }
                    using(k.In(new V(s*w,0,0),90*s))
                    {
                        V l=new V(-d,y,0),m=new V(0,r,0),n=new V(d,y,0);
                        k.Tri(l,n,m,Ashlar);
                        if(!far) k.Tri(l,m,n,Lime);
                    }
                    if(!far)
                    {
                        foreach(int side in Both)
                            k.Beam(new V(side*(w+.5f),r+.1f,0),new V(side*(w+.5f),e+.1f,s*(d+extension)),.18f,trim,.34f);
                        k.Solid(0,(y+r)/2,s*d/2,2*w,.22f,Mathf.Sqrt(d*d+rise*rise),Quaternion.Euler(s*Mathf.Atan2(rise,d)*Mathf.Rad2Deg,0,0));
                    }
                }
            }
            // Spandrel and intrados above a rectangular clear opening.
            void Arch(float radius,float spring,float depth,bool leaves=true,int c=Lime)
            {
                float rise=radius*.95f,d=depth/2,b=radius*.19f;
                if(far)
                {
                    if(radius>1.7f)
                    {
                        foreach(int s in Both)
                        {
                            V a=new V(s*radius,spring,d),peak=new V(0,spring+rise,d),v=new V(s*radius,spring+rise,d);
                            V offset=new V(0,0,depth);
                            if(s>0)
                            {
                                k.Tri(a,v,peak,c); k.Tri(a-offset,peak-offset,v-offset,c);
                                k.Quad(a,peak,peak-offset,a-offset,Stone);
                            }
                            else
                            {
                                k.Tri(a,peak,v,c); k.Tri(a-offset,v-offset,peak-offset,c);
                                k.Quad(a,a-offset,peak-offset,peak,Stone);
                            }
                            if(leaves) Face(s*(radius*1.51f+b),spring/2,d+.1f,radius,spring,Rust);
                        }
                    }
                    return;
                }
                V Point(int i,float add,float z)
                {
                    float u=i*.5f;
                    return new V((radius+add)*u,spring+(rise+add)*(1-.55f*Mathf.Abs(u)-.45f*u*u),z);
                }
                for(int i=-2;i<2;i++)
                {
                    V a=Point(i,0,d),v=Point(i+1,0,d),r=new V(0,0,depth);
                    V m=new V(a.x,spring+rise,d),n=new V(v.x,spring+rise,d);
                    k.Quad(a,v,n,m,c);
                    k.Quad(m-r,n-r,v-r,a-r,c);
                    k.Quad(a,a-r,v-r,v,Stone);
                    k.Quad(Point(i,0,d+.024f),Point(i+1,0,d+.024f),Point(i+1,b,d+.024f),Point(i,b,d+.024f),Cream);
                }
                foreach(int s in Both)
                {
                    float x=s*(radius+b/2);
                    k.Box(x,spring/2,d,b,spring,.21f,Cream);
                    if(!leaves) continue;
                    x=s*(radius*1.51f+b);
                    k.Box(x,spring/2,d+.1f,radius,spring-.08f,.15f,Rust);
                    foreach(float y in new[]{.45f,spring-.48f})
                    {
                        Face(x,y,d+.197f,radius*.96f,.14f,Iron);
                        Face(x+s*radius*.35f,y,d+.218f,.075f,.075f,Gold);
                    }
                }
            }
            void Entrance(float x,float z,float r,float spring,float d=.6f)
            {
                using(k.In(new V(x,0,z))) Arch(r,spring,d);
            }
            void LampAt(float x,float y,float z)
            {
                if(far) return;
                k.Box(x,y+.41f,z-.21f,.095f,.12f,.68f,Iron);
                k.Box(x,y+.29f,z,.48f,.18f,.48f,Iron,null,.55f);
                k.Glow=true;
                k.Box(x,y,z,.34f,.47f,.34f,Lit);
                k.Glow=false;
                k.Box(x,y-.28f,z,.42f,.13f,.42f,Iron);
                p.Lamp(x,y,z);
            }
            void Pennon(float x,float y,float z,float w,float h)
            {
                Face(x,y-h*.38f,z,w,h*.76f,Rust);
                k.Tri(new V(x-w/2,y-h,z),new V(x,y-h*.76f,z),new V(x-w/2,y-h*.76f,z),Rust);
                k.Tri(new V(x+w/2,y-h*.76f,z),new V(x,y-h*.76f,z),new V(x+w/2,y-h,z),Rust);
                if(far) return;
                k.Box(x,y,z,w*1.24f,.16f,.17f,Gold);
                k.Box(x,y+.17f,z-.06f,.14f,.4f,.2f,Brass);
            }
            void LightBay(float x,float sill,float z,float w,float h,int panes=3,bool lit=true)
            {
                if(far)
                {
                    k.Glow=lit;
                    for(int i=0;i<panes;i++)
                        Face(x-w/2+(i+.5f)*w/panes,sill+h/2,z+.023f,w/panes*.85f,h,Glass);
                    k.Glow=false;
                    return;
                }
                float step=w/panes,half=step*.42f,rise=Mathf.Min(half*1.38f,h*.24f);
                Face(x,sill+h/2,z+.022f,w+.25f,h+.25f,Ashlar);
                for(int i=0;i<panes;i++)
                {
                    float mid=x-w/2+step*(i+.5f);
                    void Lance(float r,float depth,float y,int col)
                    {
                        float top=sill+h-rise;
                        Face(mid,(top+y)/2,depth,r*2,top-y,col);
                        k.Tri(new V(mid-r,top,depth),new V(mid+r,top,depth),new V(mid,top+rise*r/half,depth),col);
                    }
                    Lance(half,z+.044f,sill,Soot);
                    k.Glow=lit; Lance(half-.09f,z+.066f,sill+.07f,Glass); k.Glow=false;
                }
                k.Box(x,sill-.105f,z+.08f,w+.48f,.24f,.41f,Cream);
                if(h>2.5f) k.Box(x,sill+h*.55f,z+.09f,w+.16f,.18f,.14f,Ashlar);
            }
            void Corner(float x,float z,float h)
            {
                if(far) return;
                int n=Mathf.CeilToInt(h/.95f);
                for(int i=0;i<n;i++)
                {
                    float w=i%2==0?.94f:.62f;
                    Face(x-Mathf.Sign(x)*w/2,h*(i+.5f)/n,z+.023f,w,h/n,Ashlar);
                }
            }
            void Stack(float x,float z,float start,float top)
            {
                k.Box(x,(start+top)/2,z,1.26f,top-start,1.19f,Ashlar);
                k.Box(x,top,z,1.57f,.54f,1.52f,Rust);
                if(!far) k.Box(x,top-.36f,z,1.4f,.2f,1.32f,Bark);
            }
            void SideDoor(float width,float height,float z,float x,float r,float spring,int col=Lime)
            {
                if(far){ k.Box(0,height/2,z,width,height,.6f,col); Face(x,spring/2,z+.33f,r*2,spring,Soot); return; }
                using(k.In(new V(0,0,z))) k.Side(width,height,.6f,col,new Gap(x,0,spring+.95f*r,2*r));
                Entrance(x,z,r,spring);
            }
            void Sun(float y,float z,float r)
            {
                k.Tube(0,y,z,r,.22f,Gold,12,-1,Quaternion.Euler(90,0,0));
                if(far) return;
                for(int i=-4;i<=4;i++)
                {
                    V Ray(float d,float t) => new V(d*Mathf.Sin(t*.355f),y+d*Mathf.Cos(t*.355f),z);
                    V a=Ray(r*.93f,i+.4f),b=Ray(r*.93f,i-.4f),c=Ray(i%2==0?1.93f*r:1.6f*r,i);
                    k.Tri(a,c,b,Gold); k.Tri(b,c,a,Gold);
                }
                k.Box(0,y-r*.26f,z+.12f,3*r,r*.28f,.25f,Brass);
            }
            void Keep()
            {
                SideDoor(20,7,8.7f,1,1.72f,3.64f);
                foreach(int s in Both) Block(s*9.7f,0,0,.6f,7,16.8f);
                Block(0,0,-8.7f,20,7,.6f);
                RoofStair(); Records(); Crown();
                p.Stand("guard",4.41f,10.3f,0);
                foreach(int s in Both)
                {
                    if(s<0) Teeth(20.8f,29.46f,-9,8,1.54f);
                    else foreach(int t in Both)
                        using(k.In(new V(5.98f*t,0,0))) Teeth(8.84f,29.46f,9.1f,4,1.54f);
                    using(k.In(V.zero,90*s)) Teeth(18,29.46f,10,7,1.54f);
                    using(k.In(V.zero,s==1?0:180)) KeepFace(10,9,s==1);
                    using(k.In(V.zero,90*s)) KeepFace(9,10,false);
                    Pennon(1+s*4.1f,7.1f,9.18f,1.6f,5);
                    using(k.In(new V(1+s*2.57f,0,9))) LampAt(0,3,.38f);
                }
                using(k.In(new V(-8,0,8)))
                {
                    k.Tube(0,15.5f,0,2.9f,31,Lime);
                    k.Tube(0,31,0,3.15f,.55f,Ashlar);
                    k.Tube(0,33.1f,0,3.33f,3.8f,RoofBlue,8,0);
                    k.Solid(0,15,0,5,30,5);
                    if(!far)
                    {
                        k.Tube(0,27,0,3.1f,.56f,Ashlar);
                        for(int i=0;i<8;i++) using(k.In(V.zero,22.5f+45*i))
                            for(int j=0;j<6;j++) Face(0,4.1f+5*j,2.71f,.38f,1.45f,Soot);
                    }
                    else for(int i=0;i<8;i++) using(k.In(V.zero,22.5f+45*i))
                        for(int j=0;j<5;j++) Face(0,9.1f+5*j,2.71f,.38f,1.45f,Soot);
                    k.Box(0,36,0,.3f,2.5f,.3f,Gold);
                    k.Tube(0,37.26f,0,.22f,.31f,Gold,6);
                    foreach(int s in Both)
                    {
                        V a=new V(0,37,0),b=new V(-5.8f,36,.45f),c=new V(-4,35.6f,.26f),d=new V(-5.8f,34.5f,.45f),e=new V(0,35.5f,0);
                        if(s==1){k.Quad(a,b,c,e,Rust); k.Tri(c,d,e,Rust);}
                        else {k.Quad(e,c,b,a,Rust); k.Tri(e,d,c,Rust);}
                    }
                }
            }
            // The overlapping flights are player space, above the single-valued court map.
            // Two flights share each return landing. The stone spine guards both inside edges.
            void RoofStair()
            {
                if(far)
                {
                    Block(0,7,0,20,21.5f,18);
                    Block(0,28.5f,0,20.8f,.96f,18.8f,Ashlar);
                    return;
                }
                RoyalFloors();
                Block(-9.7f,7,0,.6f,21.5f,18);
                Block(-6.5f,7,-7.75f,5.8f,21.5f,2.5f);
                Block(-6.5f,7,6.6f,5.8f,21.5f,4.8f);
                Block(-3.39f,0,-1.16f,.42f,7,11.56f);
                Block(-6.5f,0,-6.72f,5.8f,7,.44f);
                using(k.In(new V(-6.5f,0,4.41f))) k.Side(5.8f,7,.42f,Lime,new Gap(1.52f,0,3.6f,2.44f));
                foreach(int s in Both)
                {
                    Block(0,28.5f,s>0?9.14f:-9,20.8f,.96f,s>0?.52f:.8f,Ashlar);
                    Block(10*s,28.5f,.14f,.8f,.96f,17.48f,Ashlar);
                    k.Box(0,28.29f,9*s,20.6f,.42f,.63f,Stone);
                    k.Box(10*s,28.29f,0,.63f,.42f,17.55f,Stone);
                    Block(-6.5f+s*2.99f,28.5f,-2.35f,.28f,1.18f,8.5f,Ashlar);
                }
                // A low firing step overlooks the city through the wide central embrasure.
                Block(0,28.5f,7.46f,7.65f,.19f,2.84f,Ashlar);
                Block(-6.5f,28.5f,-6.63f,6.27f,1.18f,.29f,Ashlar);
                Block(-5.05f,28.5f,1.82f,3.14f,1.18f,.28f,Ashlar);
                Block(-6.5f,0,-1.15f,.28f,29.68f,5.7f,Stone);
                // Close the ground approach to the underside of the returning flight.
                Block(-8.02f,0,1.54f,2.76f,4,.32f,Stone);
                const float rise=3.5625f,run=5.7f;
                for(int j=0;j<8;j++)
                {
                    bool outwards=(j&1)==0;
                    float y=j*rise;
                    Block(-6.5f,y+rise-.28f,outwards?-5.25f:2.95f,5.8f,.28f,2.5f,Ashlar);
                    using(k.In(new V(outwards?-4.98f:-8.02f,y,-1.15f),outwards?0:180))
                    {
                        for(int i=0;i<19;i++)
                        {
                            float h=rise-i*.1875f,z=-run/2+i*.3f;
                            Top(0,h,z+.15f,2.76f,.3f,Ashlar);
                            Face(0,h-.09375f,z+.3f,2.76f,.1875f,Lime);
                        }
                        var q=Quaternion.Euler(Mathf.Atan2(rise,run)*Mathf.Rad2Deg,0,0);
                        float len=Mathf.Sqrt(run*run+rise*rise);
                        k.Solid(0,rise/2-.08f,0,2.76f,.16f,len,q);
                        k.Box(0,rise/2-.17f,0,2.76f,.26f,len,Lime,q);
                        k.Box(-1.32f,rise/2+1,0,.15f,.15f,len,Bark,q);
                        if(j<7) using(k.In(new V(0,rise,-5.35f))) LampAt(.11f,2.61f,.4f);
                    }
                }
            }
            // Local +z faces the public room. The closed back is 1.4 m
            // behind the hanging fabric. No collider across the two folds.
            void PrivateDoor(bool inset)
            {
                if(!inset)
                {
                    foreach(int s in Both) Block(.91f*s,0,-.11f,.42f,2.3f,.22f,Stone);
                    Block(0,2.3f,-.11f,2.24f,.4f,.22f,Stone);
                }
                float start=inset?.54f:.22f;
                foreach(int s in Both)
                {
                    Block(.96f*s,0,-(.7f+start/2),.32f,2.5f,1.4f-start,Dark);
                    k.Box(.35f*s,1.175f,0,.7f,2.25f,.09f,s<0?Rust:Brick);
                    k.Box(.614f*s,1.175f,.049f,.16f,2.25f,.084f,Rust);
                    Face(.35f*s,.24f,.07f,.7f,.075f,Gold);
                    k.Box(.81f*s,1.19f,.034f,.2f,2.38f,.2f,Bark);
                }
                Block(0,0,-1.49f,2.24f,2.5f,.18f,Soot);
                Block(0,2.31f,-.71f,1.62f,.19f,1.4f,Dark);
                Top(0,inset?.072f:.035f,-.73f,1.58f,1.34f,Soot);
                k.Box(0,2.43f,.07f,2.22f,.25f,.26f,Bark);
                k.Box(0,2.32f,.17f,1.95f,.08f,.13f,Brass);
                p.Stand("door",0,-.7f,180);
            }
            void Records()
            {
                if(far) return;
                Top(3.11f,.047f,0,12.56f,16.81f,Plank);
                using(k.In(new V(3.11f,0,-4.71f)))
                    k.Side(12.62f,7,.54f,Stone,new Gap(-2.8f,0,2.3f,1.4f));
                using(k.In(new V(.31f,0,-4.44f))) PrivateDoor(true);
                using(k.In(new V(4.98f,0,-4.42f)))
                {
                    k.Door(0,0,2.48f,3.51f,Rust,StonePale);
                    k.Box(0,1.63f,.13f,2.81f,.2f,.18f,Iron);
                    k.Box(0,1.63f,.26f,.38f,.43f,.12f,Brass);
                    LampAt(2,3,.41f);
                    p.Stand("guard",1.94f,1.24f,0);
                }
                foreach(int s in Both)
                {
                    float x=1.74f+s*2.36f;
                    Table(x,.08f,3.28f); Ledger(x,.1f);
                    p.Stand("work",x,-1.23f,0);
                    k.Box(x,6.75f,1.91f,.39f,.53f,12.9f,Bark);
                    k.Box(x,5.26f,.17f,.065f,2.74f,.065f,Iron);
                    LampAt(x,3.64f,.17f);
                }
                using(k.In(new V(9.39f,0,.15f),-90))
                {
                    Block(0,0,.32f,7.52f,3.5f,.63f,Bark);
                    for(int j=0;j<4;j++)
                    {
                        k.Box(0,.47f+j*.76f,.68f,7.73f,.15f,.34f,Oak);
                        for(int i=-7;i<=7;i++)
                        {
                            int n=(i+7+3*j)%5;
                            float h=.38f+.048f*n;
                            Face(.49f*i,.53f+h/2+.76f*j,.68f,.45f,h,n==0?Rust:n==1?Teal:n==2?Plank:n==3?Brown:Sand);
                            Face(.49f*i,.8f+.76f*j,.71f,.38f,.09f,Cream);
                        }
                    }
                }
                using(k.In(V.zero,-90)) LightBay(5.9f,2.1f,-9.4f,2,3.36f,2,false);
            }
            // A tall cap over the stair and the centre of the deck. All four
            // sides remain open above head height, including the last landing.
            void Crown()
            {
                Hip(0,31.38f,0,7.72f,6.61f,7.98f,2.47f);
                k.Box(0,31.23f,0,15.52f,.34f,13.31f,Bark);
                k.Solid(0,31.23f,0,15.52f,.34f,13.31f);
                foreach(int s in Both)
                {
                    foreach(int t in Both)
                    {
                        float x=t<0?-3.5f:6.8f;
                        Block(x,28.5f,s*5.74f,.4f,2.62f,.4f,Bark);
                        if(!far) k.Beam(new V(x,29.78f,s*5.74f),new V(x-t*1.33f,31.19f,s*5.74f),.24f,Timber);
                    }
                    if(!far)
                    {
                        // Brackets out over the stair opening.
                        k.Box(-5.42f,30.91f,5.74f*s,4.25f,.32f,.35f,Bark);
                        k.Beam(new V(-3.5f,29.74f,s*5.74f),new V(-6.2f,31,s*5.74f),.24f,Bark);
                    }
                }
            }
            void KeepFace(float x,float z,bool front)
            {
                foreach(float y in new[]{7.25f,14.35f,21.48f})
                {
                    if(far) Face(0,y,z+.04f,2*x,.39f,Ashlar);
                    else
                    {
                        k.Box(0,y,z,2*x+.72f,.39f,.72f,Ashlar);
                        k.Box(0,y-.28f,z,2*x+.5f,.17f,.5f,Stone);
                    }
                }
                foreach(int s in Both)
                {
                    // The spiral drum already buttresses the south-west corner.
                    bool drumCorner=(front && s<0)||(x==9 && s>0 && k.M.MultiplyVector(V.forward).x<0);
                    if(!far && !drumCorner)
                    {
                        float pier=s*(x-.84f);
                        Block(pier,0,z,1.34f,26.76f,.73f,Ashlar);
                        Block(pier,0,z+.12f,1.66f,7.91f,.94f);
                        foreach(float level in new[]{7.25f,14.35f,21.48f,26.82f})
                            k.Box(pier,level,z+.19f,1.76f,.61f,.94f,Cream,null,.72f);
                    }
                    else if(far && !drumCorner) Face(s*(x-.84f),13.4f,z+.07f,1.36f,26.8f,Ashlar);
                    foreach(float y in new[]{8.53f,15.62f,22.65f})
                    {
                        float mid=s*(x-5.88f);
                        LightBay(mid,y,z,3.04f,4.45f,2);
                        if(!far)
                        {
                            foreach(int t in Both) k.Box(mid+1.59f*t,y+2.21f,z+.09f,.19f,4.53f,.29f,Ashlar);
                            k.Box(mid,y+4.55f,z+.1f,3.63f,.22f,.39f,Cream);
                            // Deep reveals along the jambs and over each pointed light.
                            k.Box(mid,y+1.8f,z+.15f,.19f,3.61f,.21f,Ashlar);
                            foreach(int t in Both) foreach(int u in Both)
                            {
                                V apex=new V(mid+.76f*t,y+4.45f,z+.04f);
                                V spring=apex+new V(.64f*u,-.88f,0),v=V.forward*.21f;
                                if(u>0) k.Quad(apex+v,spring+v,spring,apex,Stone);
                                else k.Quad(spring+v,apex+v,apex,spring,Stone);
                                V lift=V.up*.18f;
                                if(u>0) k.Quad(apex+v,spring+v,spring+v+lift,apex+v+lift,Ashlar);
                                else k.Quad(spring+v,apex+v,apex+v+lift,spring+v+lift,Ashlar);
                            }
                        }
                    }
                    if(!front) LightBay(s*4.5f,2.1f,z,2.13f,3.36f,2,false);
                }
                if(front)
                {
                    using(k.In(new V(0,0,z)))
                    {
                        k.Box(0,8.09f,0,1.95f,2.39f,1.74f,Ashlar,null,2);
                        Block(0,9.23f,.74f,3.68f,4.1f,1.51f);
                        LightBay(0,9.51f,1.495f,3.12f,3.55f,2);
                        if(!far) foreach(int t in Both) using(k.In(new V(1.84f*t,0,.74f),90*t))
                            LightBay(0,9.51f,0,1.06f,3.55f,1);
                        k.Box(0,13.32f,.8f,4,.31f,1.77f,Cream);
                        Hip(0,13.45f,0,2.16f,1.85f,1.99f,0);
                    }
                }
                if(!far)
                {
                    int n=Mathf.RoundToInt(x);
                    for(int i=1;i<n;i++) k.Box(2*i-x,27.96f,z,.86f,.68f,.68f,Ashlar);
                }
            }
            void Hall()
            {
                SideDoor(30,10,6.7f,11,1.4f,3.1f);
                using(k.In(V.zero,180)) SideDoor(30,10,6.7f,-10,1.15f,2.85f);
                foreach(int s in Both)
                {
                    Block(s*14.7f,0,0,.6f,10,12.8f);
                    using(k.In(V.zero,90*s))
                    {
                        if(!far)
                        {
                            k.Box(0,10,15,14,.44f,.4f,Bark);
                            k.Box(0,12.86f,15.06f,.41f,6.1f,.33f,Bark);
                            k.Box(0,12.63f,15.04f,8.94f,.36f,.28f,Bark);
                            foreach(int t in Both)
                            {
                                k.Box(t*2.5f,11.32f,15,.33f,2.66f,.4f,Bark);
                                k.Beam(new V(0,16.92f,15),new V(7*t,10,15),.46f,Bark);
                            }
                        }
                        LightBay(0,2,15,5,6.45f);
                    }
                }
                Peak(15,7,10,7);
                foreach(int s in Both) using(k.In(V.zero,s<0?180:0))
                {
                    foreach(int t in Both) Corner(15*t,7,10);
                    foreach(float mid in new[]{-10f,-3f,4f})
                        LightBay(s*mid,s==1?1.68f:5,7,4.82f,s==1?7:3.5f);
                    if(far) continue;
                    k.Box(0,9.69f,7,30,.51f,.48f,Bark);
                    foreach(float x in new[]{-14,-6.5f,.5f,7.5f,14.3f})
                    {
                        k.Box(x*s,8.56f,7,.38f,2.37f,.45f,Bark);
                        k.Beam(new V(x*s,7.7f,7),new V((x+(x>11?-1:1)*1.32f)*s,9.62f,7),.31f,Bark);
                    }
                }
                foreach(float x in new[]{-6.5f,.5f,7.48f}) Pennon(x,6.4f,7.18f,1.22f,3.9f);
                Stack(-8.05f,-6.09f,4,22.19f);
                Stack(3.3f,-7.48f,4,21.92f);
                using(k.In(new V(11,0,8.34f),90)) Peak(1.54f,2.36f,4.69f,2.3f);
                if(!far)
                {
                    foreach(int s in Both)
                    {
                        Block(11+s*2.16f,0,9.56f,.4f,4.69f,.4f,Bark);
                        k.Box(11+s*2.16f,4.52f,8.32f,.4f,.4f,3.38f,Bark);
                        k.Beam(new V(11+2.13f*s,3.3f,9.6f),new V(11+1.06f*s,4.58f,9.6f),.21f,Bark);
                        Block(11+s*2.16f,0,9.56f,.65f,.66f,.65f,Ashlar);
                    }
                    k.Box(11,4.58f,9.77f,4.85f,.32f,.35f,Bark);
                    k.Box(11,5.71f,9.91f,.28f,2.28f,.25f,Bark);
                    LampAt(11,3.8f,9.9f);
                }
                HallLife();
                Kitchen();
            }
            void Table(float x,float z,float width,float depth=1.18f)
            {
                k.Solid(x,.42f,z,width,.84f,depth);
                k.Box(x,.794f,z,width,.14f,depth,Plank);
                foreach(int s in Both)
                    k.Box(x+s*(width/2-.32f),.37f,z,.21f,.74f,depth*.81f,Bark);
            }
            void Ledger(float x,float z)
            {
                k.Box(x,.89f,z,.72f,.08f,.5f,Rust);
                Top(x,.953f,z,.66f,.46f,Cream);
                Top(x,.974f,z,.02f,.46f,Brown);
                k.Tube(x+.57f,.954f,z,.108f,.18f,Ink,5);
                k.Beam(new V(x+.57f,.99f,z),new V(x+.7f,1.37f,z+.08f),.044f,White);
            }
            void Hearth(float x,float z,float h)
            {
                using(k.In(new V(x,0,z)))
                {
                    Block(0,0,0,3.45f,.26f,2.05f,Stone);
                    Block(0,.26f,-.77f,3.1f,2.22f,.39f,StoneDark);
                    foreach(int s in Both) Block(1.42f*s,.26f,-.22f,.45f,2.24f,1.57f,Ashlar);
                    Block(0,2.46f,-.18f,3.62f,.37f,1.84f,Stone);
                    k.Box(0,3.56f,-.28f,3.3f,1.51f,1.58f,Lime,null,.54f);
                    if(h>4.3f) Block(0,4.3f,-.34f,1.7f,h-4.3f,1.1f);
                    k.Glow=true;
                    for(int i=-1;i<=1;i++) k.Tube(i*.43f,i==0?.79f:.64f,0,.35f,i==0?1.06f:.76f,i==1?Orange:Fire,5,0);
                    k.Glow=false;
                    k.Box(0,.38f,.31f,1.83f,.25f,.26f,Bark);
                    k.Solid(0,1.2f,0,2.6f,2,.94f);
                }
            }
            void Truss(float x,float span,float eave,float rise)
            {
                k.Box(x,eave-.35f,0,.38f,.51f,span*2,Bark);
                k.Box(x,eave+rise/2-.2f,0,.31f,rise,.31f,Timber);
                foreach(int s in Both)
                {
                    k.Beam(new V(x,eave+rise-.24f,0),new V(x,eave-.24f,s*span),.35f,Bark,.44f);
                    k.Beam(new V(x,eave-.58f,s*span*.32f),new V(x,eave-3.5f,s*(span-.55f)),.32f,Bark,.39f);
                    k.Box(x,eave-2.5f,s*(span-.61f),.43f,4.21f,.46f,Bark);
                    k.Box(x,eave-4.56f,s*(span-.61f),.64f,.31f,.67f,Stone);
                    k.Beam(new V(x,eave-.32f,0),new V(x,eave+rise*.47f,s*span*.5f),.24f,Timber);
                }
            }
            void HallLife()
            {
                if(far) return;
                Top(0,.052f,0,28.82f,12.82f,Plank);
                Top(1.7f,.077f,0,25.3f,3.66f,Rust);
                foreach(int s in Both)
                {
                    Top(1.7f,.1f,1.63f*s,25.3f,.1f,Gold);
                    for(int j=0;j<18;j++)
                    {
                        float x=12.84f-j*1.28f,z=s*1.31f;
                        k.Quad(new V(x-.26f,.102f,z),new V(x,.102f,z+.16f),new V(x+.26f,.102f,z),new V(x,.102f,z-.16f),Gold);
                    }
                    using(k.In(new V(0,0,s*6.4f),s>0?180:0))
                    {
                        if(s>0) foreach(float x in new[]{-10f,-3f,4f}) LightBay(-x,1.68f,0,4.82f,7);
                        else foreach(float x in new[]{-12.6f,-3f,7.1f}) LightBay(x,4.42f,0,2.74f,3.5f,2);
                    }
                    Table(0,s*3.48f,11.38f);
                    Bench(0,s*4.73f,11.18f,.05f);
                    for(int i=0;i<8;i++)
                    {
                        float x=(i-3.5f)*1.38f;
                        p.Stand("sit",x,s*4.73f,s>0?180:0);
                        k.Tube(x,.891f,s*3.68f,.23f,.05f,Cream,6);
                    }
                }
                foreach(float x in new[]{-13.5f,-6.5f,.5f,7.5f,13.6f}) Truss(x,7,10,7);
                // Paired standards above the tables, seen from either end.
                foreach(float x in new[]{-6.5f,7.5f}) foreach(int s in Both)
                {
                    using(k.In(new V(x,0,3.89f*s),90))
                    {
                        k.Box(0,9,0,.09f,1.27f,.09f,Gold);
                        foreach(int t in Both) using(k.In(V.zero,t*90+90))
                        {
                            Pennon(0,8.53f,.02f,1.49f,4.11f);
                            for(int j=-1;j<=1;j++)
                                Face(.31f*j,7.17f,.046f,.22f,j==0?.85f:.59f,Gold);
                            Face(0,6.54f,.046f,1.08f,.095f,Cream);
                        }
                    }
                }
                foreach(float x in new[]{-6.5f,.5f,7.5f})
                {
                    k.Box(x,7.65f,0,.065f,3.6f,.065f,Iron);
                    k.Box(x,5.85f,0,.16f,.14f,3.6f,Iron);
                    foreach(int s in Both) LampAt(x,5.41f,1.49f*s);
                }
                Hearth(-8.05f,-5.45f,11);
                for(int i=0;i<6;i++) p.Stand("visit",-6.27f+1.54f*i,0,-90);
                Table(-7.92f,2.58f,2.08f,.93f); Ledger(-7.95f,2.58f);
                p.Stand("work",-7.92f,3.72f,180);
                // Dais and the high seat
                Block(-11.92f,0,0,4.97f,.18f,12.8f,Stone);
                Block(-12.16f,.18f,0,4.49f,.18f,12.79f,Ashlar);
                p.Floor(-12.72f,-15.5f,2.485f,6.4f,6.18f);
                p.Floor(-12.96f,-15.5f,2.245f,6.4f,6.36f);
                using(k.In(new V(-11.44f,.36f,-4.82f))) PrivateDoor(false);
                using(k.In(new V(-12,.36f,0),90))
                {
                    Block(0,0,0,1.72f,.45f,1.32f,Bark);
                    Block(0,0,-.59f,1.73f,2.9f,.19f,Bark);
                    k.Box(0,1.69f,-.45f,1.35f,2.17f,.14f,Rust);
                    k.Box(0,.5f,0,1.34f,.12f,1.16f,Rust);
                    foreach(int s in Both)
                    {
                        k.Box(s*.77f,.68f,0,.22f,.62f,1.37f,Wood);
                        k.Tube(s*.76f,2.86f,-.59f,.18f,.51f,Gold,5,0);
                        Pennon(s*3.74f,6.64f,-2.22f,2.12f,5.68f);
                    }
                    k.Tube(0,2.36f,-.34f,.29f,.16f,Gold,6,-1,Quaternion.Euler(90,0,0));
                    p.Stand("work",0,1.18f,0);
                    LightBay(0,4.23f,-2.4f,3.92f,4.47f,3);
                }
            }
            void Kitchen()
            {
                using(k.In(new V(6,0,-10.6f)))
                {
                    Block(0,0,-3.3f,14,5,.6f);
                    Block(6.7f,0,.25f,.6f,5,6.7f);
                    using(k.In(new V(-3.4f,0,.3f),-90)) SideDoor(6.6f,5,3.3f,0,1,2.64f);
                    Peak(7,3.6f,5,3,Bark,RoofBlue,.19f);
                    if(far) return;
                    foreach(int s in Both)
                    {
                        Truss(s*4.76f,3.6f,5,3);
                        using(k.In(V.zero,180)) LightBay(s*3,1.53f,3.6f,3.2f,2.61f,2);
                    }
                    using(k.In(V.zero,180)) Hearth(2.7f,-2.64f,6);
                    // Deliveries beside the service entrance, dry goods under the sill.
                    foreach(float x in new[]{1.55f,2.54f,3.53f})
                    {
                        k.Crate(x,.02f,-2.46f,.89f);
                        k.Solid(x,.46f,-2.46f,.89f,.92f,.89f);
                    }
                    foreach(float x in new[]{-4.93f,-4.02f})
                    {
                        k.Barrel(x,0,-2.44f,.43f,1.15f);
                        k.Solid(x,.57f,-2.44f,.79f,1.15f,.79f);
                    }
                    using(k.In(new V(-7,0,-2.6f),-90))
                    {
                        k.Solid(0,.53f,.74f,1.81f,1.06f,.94f);
                        for(int j=0;j<4;j++) for(int i=0;i<6-j;i++)
                            k.Tube((i-2.5f+j*.5f)*.3f,.16f+j*.262f,.74f,.158f,.94f-.04f*(i%3),i%2==0?Wood:Oak,6,-1,Quaternion.Euler(90,0,0));
                    }
                    p.Stand("work",-2.7f,1.06f,0);
                    Table(1,-.4f,3.7f);
                    p.Stand("work",.84f,.81f,180);
                    p.Stand("work",5.19f,-1.35f,90);
                    Block(5.99f,0,-1.33f,.74f,.97f,2.92f,Wood);
                    foreach(int i in new[]{-1,0,1})
                    {
                        k.Tube(.27f+i*.62f,.99f,-.32f,.24f,.26f,i==0?Clay:Straw,6,.3f);
                        k.Tube(5.93f,1.2f,-1.31f+i*.82f,.26f,.46f,i==0?Teal:Clay,6,.19f);
                    }
                    foreach(int s in Both) LightBay(s*3,1.53f,-3,3.2f,2.61f,2);
                    k.Box(0,6.54f,0,14,.23f,.32f,Bark);
                    k.Box(0,5,0,.07f,3,.07f,Iron);
                    LampAt(0,3.27f,0);
                }
            }
            void ChapelLife()
            {
                if(far) return;
                Top(0,.05f,0,8.81f,16.82f,StonePale);
                Top(0,.075f,-.9f,2.9f,14.7f,Navy);
                foreach(int s in Both)
                {
                    Top(1.32f*s,.098f,-.9f,.1f,14.7f,Gold);
                    for(int j=0;j<4;j++)
                        p.Stand("pray",s*2.24f,-2.1f+j*1.82f,180);
                    using(k.In(V.zero,-90*s))
                        foreach(int x in new[]{-6,-2,2,6}) LightBay(x,1.75f,-4.4f,1.94f,6.24f,1);
                    Pennon(3*s,6.72f,-8.31f,1.29f,4.97f);
                    LampAt(2.76f*s,2.38f,-7.98f);
                }
                foreach(int i in new[]{-4,0,4}) using(k.In(V.zero,90)) Truss(i,5,9,7);
                Face(0,5.16f,-8.36f,4.37f,7.54f,Navy);
                Sun(4.67f,-8.21f,1.56f);
                Block(0,0,-6.07f,3.32f,1.08f,1.07f);
                k.Box(0,1.11f,-6.07f,3.58f,.18f,1.27f,Cream);
                k.Box(0,1.02f,-5.48f,1.56f,.11f,.23f,Gold);
                p.Stand("work",0,-7.35f,0);
            }
            void Chapel()
            {
                ChapelLife();
                SideDoor(10,9,8.7f,0,1.18f,2.85f);
                Block(0,0,-8.7f,10,9,.6f);
                using(k.In(V.zero,90)) Peak(9,5,9,7,Ashlar);
                LightBay(0,5,9,2.25f,6.64f,1);
                Sun(16.6f,9.45f,.67f);
                foreach(int s in Both)
                {
                    Corner(s*5,9,9);
                    using(k.In(V.zero,90*s))
                    {
                        Block(0,0,4.7f,16.8f,9,.6f);
                        foreach(int x in new[]{-6,-2,2,6}) LightBay(x,1.75f,5,1.94f,6.24f,1);
                        if(!far) foreach(int x in new[]{-8,-4,0,4,8}) Block(x,0,5,.68f,8,.91f,Ashlar);
                    }
                }
            }
            // Low domes of box and sage. A narrow crown breaks the
            // outline without the pointed tips of the old leaf fans.
            void Herb(float x,float y,float z,float size,int colour)
            {
                V Ring(int i,float r,float h)=>new V(x+size*r*Mathf.Sin(i*1.256637f),y+size*h,z+size*r*Mathf.Cos(i*1.256637f));
                for(int j=0;j<5;j++)
                {
                    V a=Ring(j,.73f,0), b=Ring(j+1,.73f,0), c=Ring(j+1,.55f,.55f),d=Ring(j,.55f,.55f);
                    k.Quad(a,b,c,d,colour);
                    k.Tri(d,c,new V(x,y+size*.74f,z),colour);
                }
            }
            void Flower(float x,float y,float z,int c)
            {
                V root=new V(x-.08f,.68f,z),top=new V(x,y,z);
                foreach(int s in Both)
                {
                    V v=new V(s*.026f,0,0);
                    k.Quad(root-v,root+v,top+v,top-v,46);
                }
                for(int j=0;j<5;j++)
                {
                    V Petal(int i)=>top+new V(.155f*Mathf.Sin(i*1.256637f),.106f+.054f*Mathf.Cos(i*1.256637f),.155f*Mathf.Cos(i*1.256637f));
                    k.Tri(top,Petal(j+1),Petal(j),c==Gold?75:c);
                    k.Tri(Petal(j),Petal(j+1),top+V.up*.168f,c==Gold?75:Cream);
                }
            }
            void BayTree(float x,float y,float z)
            {
                if(far) return;
                k.Tube(x,y+.48f,z,.41f,.96f,Clay,7,.64f);
                k.Tube(x,y+.92f,z,.69f,.2f,Rust,7,.65f);
                k.Solid(x,y+.64f,z,1,1.28f,1);
                Herb(x,y+.96f,z,1.12f,46);
                Herb(x+.12f,y+1.34f,z,.81f,46);
            }
            void Bed(float x,float z,int sign)
            {
                const float w=5.8f;
                using(k.In(new V(x,3,z),x<15?(z<15?0:90):(z<15?-90:180)))
                {
                    if(far) { k.Box(0,.41f,0,w,.8f,w,Green); return; }
                    // Cut the inside corner to leave room to pass the dial.
                    k.Solid(0,.32f,-.28f,w,.65f,5.24f);
                    k.Solid(-.28f,.32f,2.62f,5.24f,.65f,.56f);
                    k.Box(0,.33f,-2.59f,w,.65f,.62f,46);
                    k.Box(-2.59f,.33f,0,.62f,.65f,4.56f,46);
                    k.Box(-.29f,.33f,2.59f,5.22f,.65f,.62f,46);
                    k.Box(2.59f,.33f,-.29f,.62f,.65f,3.98f,46);
                    k.Box(2.38f,.33f,2.38f,.94f,.60f,.58f,46,Quaternion.Euler(0,45,0));
                    Top(0,.46f,0,4.62f,4.62f,Green);
                    for(int i=-1;i<=1;i++) for(int j=-1;j<=1;j++)
                    {
                        float a=i*1.48f,b=j*1.48f;
                        Herb(a,.43f,b,i*j==0?.86f:.78f,i*j==0?Green:i*j==sign?47:46);
                        if(i*j==0)
                        {
                            Flower(a-.23f,1.17f,b-.12f,Gold);
                            Flower(a+.19f,1.07f,b+.19f,Gold);
                            Flower(a+.21f,1.26f,b-.23f,sign>0?White:Orange);
                        }
                    }
                    foreach(int i in Both) foreach(int j in Both)
                    {
                        Herb(i*.74f,.44f,j*.74f,.76f,46);
                        Flower(i*.85f,1.01f,j*.76f,sign>0?White:Orange);
                    }
                }
            }
            void Pear(float x)
            {
                k.Solid(x,1,.48f,4.6f,2,.43f);
                k.Box(x,1,.47f,.21f,2,.2f,Brown,null,.53f);
                foreach(int s in Both) for(int j=0;j<2;j++)
                {
                    float y=.39f+.72f*j;
                    k.Beam(new V(x,y,.47f),new V(x+s*.55f,y+.38f,.47f),.115f,Brown);
                    k.Box(x+1.19f*s,y+.38f,.47f,1.42f,.11f,.12f,Brown);
                    for(int i=0;i<3;i++)
                    {
                        float u=x+(.58f+.63f*i)*s;
                        Herb(u,y+.36f,.55f,.67f,(i+j)%2==0?46:Green);
                        if(i!=j) k.Tube(u,y+.39f,.86f,.112f,.23f,75,4,.043f);
                    }
                }
            }
            void Dial()
            {
                using(k.In(new V(15,3,15)))
                {
                    k.Solid(0,.58f,0,.62f,1.15f,.62f);
                    k.Tube(0,.14f,0,.42f,.21f,Ashlar,8,.35f);
                    k.Tube(0,.66f,0,.26f,.9f,Lime,8,.18f);
                    k.Tube(0,1.1f,0,.28f,.22f,Cream,8,.46f);
                    k.Tube(0,1.24f,0,.41f,.064f,Brass,12);
                    foreach(int s in Both)
                        k.Tri(new V(.32f*s,1.27f,0),new V(-.32f*s,1.27f,0),new V(-.27f,1.68f,0),Gold);
                }
            }
            void Bench(float x,float z,float w,float y=0)
            {
                k.Solid(x,y+.225f,z,w,.45f,.48f);
                k.Box(x,y+.38f,z,w,.14f,.48f,Oak);
                foreach(int sign in Both) k.Box(x+sign*(w/2-.2f),y+.16f,z,.18f,.32f,.41f,Bark);
            }
            void Garden()
            {
                Top(15.5f,3.05f,16,24,24,Sand);
                foreach(int s in Both) foreach(int t in Both) Bed(15+s*4,15+t*4,s*t);
                if(!far) Dial();
                using(k.In(new V(25,3,16),90))
                {
                    Block(0,0,2,24,4.12f,.6f);
                    Peak(12,2.25f,4.12f,1.6f);
                    foreach(int s in Both) Block(11.78f*s,0,0,.44f,4.12f,3.44f);
                    if(far)
                    {
                        for(int j=-3;j<=3;j++) k.Box(j*4,1.92f,-2,.64f,3.84f,.64f,Ashlar);
                        k.Box(0,3.6f,-2,24,.61f,.6f,Bark);
                    }
                    if(!far)
                    {
                        for(int i=-3;i<=3;i++)
                        {
                            float x=i*4;
                            Block(x,0,-2,.58f,4.12f,.58f,Ashlar);
                            k.Box(x,.24f,-2,.83f,.48f,.86f,Cream);
                            k.Box(x,2.35f,-2,.8f,.19f,.81f,Cream);
                            if(i<3) using(k.In(new V(x+2,0,-2),180)) Arch(1.71f,2.35f,.58f,false);
                        }
                        k.Box(0,4.01f,-2,24.58f,.42f,.65f,Bark);
                        foreach(int s in Both)
                        {
                            Bench(5*s,1.06f,4.4f,.05f);
                            foreach(int j in Both) p.Stand("sit",s*5+j,1.06f,180);
                            using(k.In(new V(8*s,0,1.7f),180)) LampAt(0,2.47f,.39f);
                        }
                    }
                }
                using(k.In(new V(4,3,15),90))
                {
                    Block(-6.25f,0,0,13.5f,1.95f,.55f);
                    Block(9.25f,0,0,7.5f,1.95f,.55f);
                    foreach(int s in Both) Block(3+2.13f*s,0,0,.77f,4.29f,.82f);
                    using(k.In(new V(3,0,0))) Arch(1.75f,2.64f,.7f,false);
                    k.Box(3,4.4f,0,3.69f,.24f,.75f,Ashlar);
                    if(!far)
                    {
                        k.Box(-6.25f,2,0,13.5f,.23f,.7f,Ashlar);
                        k.Box(9.25f,2,0,7.5f,.23f,.7f,Ashlar);
                        foreach(int s in Both)
                        {
                            float x=3+2.13f*s;
                            k.Box(x,4.35f,0,.92f,.38f,.98f,Ashlar,null,.44f);
                        }
                        LampAt(5.12f,3.22f,.81f);
                        Pear(-8.1f); Pear(-3.19f);
                    }
                }
                foreach(int s in Both)
                {
                    BayTree(13+s*4.19f,3,4.29f);
                    BayTree(13+s*4.31f,6,-3.39f);
                    BayTree(15+s*7.28f,3,23.37f);
                    BayTree(5.59f,3,12+s*3.36f);
                }
                p.Stand("visit",6.43f,12,95); p.Stand("visit",6.53f,13.35f,146);
                p.Stand("visit",16.27f,15,17); p.Stand("work",20.27f,7.22f,0);
                using(k.In(new V(-26.45f,6,-2.43f)))
                {
                    foreach(int s in Both)
                    {
                        Block(s*3.48f,0,0,1.77f,6.1f,.93f);
                        Block(s*3.48f,6.1f,0,2.02f,.39f,1.22f,Ashlar);
                        p.Stand("guard",s*2.04f,-1.08f,0);
                    }
                    Block(0,5.39f,0,5.2f,.94f,.93f);
                    if(!far) foreach(int s in Both)
                    {
                        using(k.In(new V(s*3.48f,0,.46f)))
                        {
                            k.Box(0,.36f,0,1.94f,.72f,.52f,Ashlar);
                            LampAt(0,3.77f,.4f);
                        }
                    }
                    Arch(2.6f,2.92f,.93f,false);
                }
            }
            void Steed(float x,float z,int coat)
            {
                using(k.In(new V(x,0,z)))
                {
                    k.Solid(0,.94f,.18f,.76f,1.88f,2.54f);
                    k.Box(0,1.26f,0,.73f,.72f,1.83f,coat,null,.89f);
                    k.Beam(new V(0,1.23f,.55f),new V(0,2.12f,1.08f),.46f,coat,.65f);
                    k.Beam(new V(0,2.13f,1.02f),new V(0,1.86f,1.74f),.38f,coat,.42f);
                    k.Beam(new V(0,1.56f,.38f),new V(0,2.31f,.89f),.19f,Soot,.24f);
                    k.Beam(new V(0,1.46f,-.83f),new V(0,.61f,-1.19f),.19f,Soot,.25f);
                    foreach(int s in Both)
                    {
                        k.Box(.13f*s,2.32f,1.09f,.11f,.27f,.19f,coat,null,.35f);
                        foreach(int t in Both)
                            k.Beam(new V(s*.24f,.01f,.78f*t+.13f*s),new V(s*.24f,1.1f,.67f*t),.15f,coat,.19f);
                    }
                }
            }
            void Shed(int bays,float d)
            {
                float w=bays*1.82f;
                Block(0,0,-d+.2f,w*2,4,.4f);
                Peak(w,d,4,2.65f,Bark,Clay);
                foreach(int s in Both) Block(s*(w-.21f),0,.14f,.42f,4,2*d-.29f);
                k.Box(0,3.83f,d-.18f,w*2,.39f,.45f,Bark);
                for(int i=0;i<=bays;i++)
                {
                    float x=i*3.64f-w;
                    Block(x,0,d-.18f,.33f,4,.33f,Bark);
                    if(far) continue;
                    k.Box(x,3.84f,0,.29f,.28f,2*d,Bark);
                    foreach(int s in Both)
                        if(i+s>=0&&i+s<=bays)
                            k.Beam(new V(x,2.72f,d-.18f),new V(x+s*.94f,3.8f,d-.18f),.23f,Bark);
                }
            }
            void HayCart()
            {
                k.Solid(0,1,0,2.36f,2,3.14f);
                k.Box(0,.78f,0,2.49f,.21f,.24f,Bark);
                k.Box(0,.93f,0,1.83f,.17f,3.15f,Wood);
                foreach(int s in Both)
                {
                    k.Box(0,1.32f,1.48f*s,1.68f,.66f,.14f,Plank);
                    for(int j=0;j<3;j++)
                        k.Box(.88f*s,1.11f+.23f*j,0,.16f,.194f,3.27f,Oak);
                    foreach(int t in Both)
                        k.Box(.94f*s,1.27f,1.24f*t,.16f,.99f,.18f,Bark);
                    k.Beam(new V(.58f*s,.89f,1.42f),new V(.58f*s,.08f,3.65f),.15f,Wood);
                    k.Solid(.58f*s,.48f,2.53f,.15f,.15f,2.39f,Quaternion.Euler(20,0,0));
                    using(k.In(new V(1.13f*s,.78f,0),90*s))
                    {
                        for(int j=0;j<10;j++)
                        {
                            V R(int i,float r,float z)=>new V(r*Mathf.Sin(i*.62832f),r*Mathf.Cos(i*.62832f),z);
                            k.Quad(R(j,.77f,.09f),R(j+1,.77f,.09f),R(j+1,.77f,-.09f),R(j,.77f,-.09f),Iron);
                            k.Quad(R(j,.61f,.09f),R(j+1,.61f,.09f),R(j+1,.77f,.09f),R(j,.77f,.09f),Brown);
                            k.Quad(R(j,.77f,-.09f),R(j+1,.77f,-.09f),R(j+1,.61f,-.09f),R(j,.61f,-.09f),Brown);
                            k.Quad(R(j,.61f,-.09f),R(j+1,.61f,-.09f),R(j+1,.61f,.09f),R(j,.61f,.09f),Wood);
                            if(j<5) k.Beam(R(j,.68f,0),R(j+5,.68f,0),.092f,Oak);
                        }
                        k.Tube(0,0,0,.19f,.48f,Timber,7,-1,Quaternion.Euler(90,0,0));
                    }
                }
                for(int i=-1;i<=1;i++)
                    k.Box(0,1.68f,i*.89f,1.66f,1.26f,.96f,i==0?Gold:Straw,null,.91f);
                k.Box(0,2.59f,.09f,1.31f,.71f,2.15f,Straw,null,.68f);
                foreach(int s in Both)
                {
                    k.Box(0,2.96f,.65f*s,.94f,.05f,.095f,Brown);
                    foreach(int t in Both)
                    {
                        k.Beam(new V(.86f*t,1.57f,.65f*s),new V(.78f*t,2.31f,.65f*s),.088f,Brown);
                        k.Beam(new V(.78f*t,2.31f,.65f*s),new V(.44f*t,2.96f,.65f*s),.088f,Brown);
                    }
                }
            }
            void Stable()
            {
                Shed(6,3.35f);
                if(!far)
                {
                    using(k.In(new V(-14,0,1),-90)) HayCart();
                    using(k.In(new V(3.7f,0,4.21f)))
                    {
                        Block(0,0,0,3.8f,.72f,.94f,Stone);
                        foreach(int s in Both)
                        {
                            k.Box(0,.74f,.41f*s,3.83f,.16f,.16f,Ashlar);
                            k.Box(1.82f*s,.74f,0,.17f,.16f,.71f,Ashlar);
                        }
                        Top(0,.747f,0,3.56f,.73f,Slate);
                    }
                }
                if(far) return;
                for(int i=0;i<6;i++)
                {
                    float x=(i-2.5f)*3.64f;
                    if(i!=1&&i!=4) Steed(x+.18f,.16f,i==2?StonePale:i==5?Wood:Brown);
                    if(i>0)
                    {
                        Block(x-1.82f,0,-.17f,.15f,1.26f,5.58f,Oak);
                        k.Box(x-1.82f,1.31f,-.17f,.2f,.15f,5.71f,Bark);
                    }
                    Block(x,0,-2.49f,2.86f,.83f,.83f,Wood);
                    k.Box(x,.85f,-2.49f,2.71f,.35f,.73f,Straw,null,.71f);
                    Block(x-1.09f,0,2.53f,1.39f,.86f,.19f,Wood);
                    k.Box(x-1.09f,.93f,2.53f,1.48f,.19f,.29f,Bark);
                }
                p.Stand("work",-5.19f,-1.29f,180);
                p.Stand("visit",-1.67f,4.15f,180);
                LampAt(-7.28f,2.67f,3.57f);
            }
            void Smith()
            {
                Shed(3,3);
                Stack(0,-2.11f,4,9.31f);
                if(far) return;
                Hearth(0,-1.63f,5.83f);
                k.Tube(0,.41f,1.21f,.52f,.82f,Wood,7,.43f);
                k.Solid(0,.57f,1.21f,.96f,1.14f,.88f);
                k.Box(0,.97f,1.21f,.58f,.33f,.48f,Steel,null,.72f);
                k.Box(0,1.21f,1.21f,1.19f,.21f,.47f,Iron);
                k.Tube(.86f,1.23f,1.21f,.21f,.63f,Steel,5,.015f,Quaternion.Euler(0,0,-90));
                Table(-3.64f,-1.77f,2.59f);
                for(int i=0;i<3;i++) k.Box(-4.09f+i*.36f,.94f,-1.76f,.28f,.16f,.74f,Steel,null,.74f);
                k.Tube(3.33f,.48f,1,.74f,.96f,StoneDark,9,.85f);
                k.Tube(3.33f,.97f,1,.69f,.041f,Slate,9);
                k.Solid(3.33f,.48f,1,1.46f,.96f,1.46f);
                k.Box(-.41f,1.37f,1.21f,.16f,.14f,.34f,Steel);
                k.Box(-.13f,1.38f,1.21f,.57f,.074f,.07f,Oak);
                p.Stand("work",1.04f,.68f,-63);
                p.Stand("visit",-1.18f,3.37f,143);
            }
            void Watch()
            {
                SideDoor(13,5,4.2f,2.43f,1.23f,2.71f);
                Block(0,0,-4.2f,13,5,.6f);
                if(!far)
                {
                    Pennon(-1.86f,4.17f,-3.76f,1.29f,2.69f);
                    foreach(int i in Both) LightBay(-1.86f+i*2.53f,1.71f,-3.9f,1.17f,2.03f,1);
                    Top(0,.04f,0,11.81f,7.81f,Oak);
                }
                foreach(int s in Both) Block(s*6.2f,0,0,.6f,5,7.8f);
                Peak(6.5f,4.5f,5,3.75f);
                LightBay(-3,1.41f,4.5f,3.47f,2.75f);
                if(far) return;
                using(k.In(V.zero,180)) LightBay(3,1.41f,-3.9f,3.47f,2.75f);
                foreach(int s in Both)
                {
                    Truss(s*3,4.5f,5,3.75f);
                    Bench(-1.89f,s*1.23f,3.46f);
                    foreach(int j in Both) p.Stand("sit",-1.89f+j*.85f,s*1.23f,s==1?180:0);
                }
                Table(-1.89f,0,3.65f);
                k.Box(-1.82f,.89f,0,1.14f,.05f,.81f,Cream);
                Block(4.91f,0,-1.26f,.75f,.77f,4.1f,Wood);
                for(int j=-2;j<=2;j++)
                {
                    float z=-1.26f+j*.78f;
                    k.Box(4.91f,2.1f,z,.088f,2.75f,.088f,Brown);
                    k.Tube(4.91f,3.58f,z,.16f,.5f,Silver,4,0);
                    k.Tube(4.5f,1.22f,z,.39f,.15f,j%2==0?Navy:Rust,7,-1,Quaternion.Euler(0,0,90));
                }
                k.Box(4.77f,1.79f,-1.26f,.31f,.18f,4.13f,Bark);
                k.Box(0,4.38f,0,12,.28f,.3f,Bark);
                LampAt(0,3.91f,0); LampAt(.3f,2.97f,4.87f);
            }
            void Well()
            {
                k.Tube(0,.51f,0,1.55f,1.02f,Lime,10);
                k.Tube(0,1.02f,0,1.71f,.28f,Ashlar,10);
                Peak(1.94f,1.56f,3.44f,1.57f);
                if(far) return;
                k.Solid(0,.58f,0,2.89f,1.16f,2.89f);
                k.Tube(0,1.18f,0,1.26f,.06f,Slate,10);
                foreach(int s in Both)
                {
                    Block(s*1.51f,0,0,.33f,4.79f,.33f,Bark);
                    k.Box(0,3.36f,s*1.49f,4.52f,.26f,.27f,Bark);
                    k.Beam(new V(s*1.5f,2.48f,0),new V(s*1.5f,3.37f,1.49f),.22f,Bark);
                    k.Beam(new V(s*1.5f,2.48f,0),new V(s*1.5f,3.37f,-1.49f),.22f,Bark);
                    k.Box(1.51f*s,3.37f,0,.25f,.24f,3.11f,Bark);
                }
                k.Tube(0,2.5f,0,.21f,3.9f,Oak,7,-1,Quaternion.Euler(0,0,90));
                k.Box(0,2.09f,0,.061f,.72f,.061f,Straw);
                k.Tube(0,1.51f,0,.31f,.49f,Wood,8,.38f);
                k.Box(1.95f,2.24f,0,.12f,.63f,.14f,Iron);
                k.Box(2.13f,2,0,.44f,.1f,.1f,Bark);
                Block(3.4f,0,.97f,1.32f,.83f,3.7f,Stone);
                Top(3.4f,.856f,.97f,1.06f,3.36f,Slate);
                k.Box(3.01f,.9f,.8f,.71f,.13f,1.1f,Cream);
                k.Box(2.73f,.59f,.81f,.13f,.64f,1.11f,Cream);
                p.Stand("work",2,.88f,90);
                p.Stand("visit",-.45f,2.28f,180);
            }
            void Range()
            {
                foreach(int s in Both)
                {
                    using(k.In(new V(-18.39f+s*1.88f,3,-.57f)))
                    {
                        k.Solid(0,1.23f,-.18f,2.17f,2.46f,1.08f);
                        foreach(int t in Both)
                        {
                            k.Beam(new V(.89f*t,0,0),new V(.53f*t,2,0),.15f,Timber);
                            k.Beam(new V(.89f*t,0,-.81f),new V(.54f*t,1.87f,0),.15f,Timber);
                        }
                        k.Tube(0,1.55f,.14f,1.06f,.4f,Straw,12,-1,Quaternion.Euler(90,0,0));
                        for(int i=0;i<5;i++)
                        {
                            float r=.87f-i*.18f,z=.365f+i*.022f;
                            V Rim(int j)=>new V(r*Mathf.Sin(j*.523599f),1.55f+r*Mathf.Cos(j*.523599f),z);
                            for(int j=0;j<12;j++) k.Tri(new V(0,1.55f,z),Rim(j+1),Rim(j),i%2==0?Rust:Cream);
                        }
                        p.Stand("train",0,12.16f,180);
                        Top(0,.052f,11.54f,2.42f,.19f,Cream);
                    }
                    using(k.In(new V(-18.39f+s*3.76f,3,3.84f),-90*s))
                    {
                        k.Solid(0,1,0,3.25f,2,.81f);
                        foreach(int t in Both)
                        {
                            k.Box(1.42f*t,.15f,0,.27f,.3f,.96f,Bark);
                            k.Box(1.42f*t,.91f,0,.19f,1.66f,.25f,Timber);
                        }
                        k.Box(0,.32f,0,3.29f,.27f,.49f,Wood);
                        k.Box(0,1.46f,0,3.24f,.19f,.21f,Oak);
                        for(int j=-2;j<=2;j++)
                        {
                            float x=j*.52f;
                            k.Box(x,1.61f,.17f,.096f,2.44f,.11f,Brown);
                            k.Tube(x,3,.17f,.14f,.47f,Silver,4,0);
                            if(j%2==0)
                            {
                                k.Tube(x,1.08f,.28f,.39f,.12f,j==0?Rust:RoofBlue,8,-1,Quaternion.Euler(90,0,0));
                                k.Tube(x,1.08f,.38f,.115f,.14f,Brass,6,.064f,Quaternion.Euler(90,0,0));
                            }
                        }
                    }
                }
            }
            void Bailey()
            {
                if(!far) Range();
                using(k.In(new V(-37,3,11),90)) Stable();
                using(k.In(new V(-14,3,24),180)) Watch();
                using(k.In(new V(34.7f,3,9),-90)) Smith();
                using(k.In(new V(-11,3,8))) Well();
                p.Stand("guard",-6.16f,18.61f,180);
            }
        }
    }
}
