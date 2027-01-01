using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        static void Hip(Kit k)
        {
            // A short ridge with a full hipped end above each wet room.
            foreach(int s in Both)
            {
                Vector3 a=V(-4.75f,9,0), b=V(4.75f,9,0);
                Vector3 c=V(9.8f,5.08f,s*8.22f),d=V(-9.8f,5.08f,s*8.22f);
                var l=V(s*9.8f,5.08f,-8.22f);var r=V(s*9.8f,5.08f,8.22f);
                var t=V(s*4.75f,9,0);
                k.Quad(a,b,c,d,Slate);k.Quad(d,c,b,a,Slate);
                k.Tri(l,r,t,Slate); k.Tri(t,r,l,Slate);
                k.Box(0,5,s*8.19f,19.64f,.29f,.24f,Brown);
                k.Box(s*9.77f,5,0,.24f,.29f,16.17f,Brown);
                k.Solid(0,7.04f,s*4.11f,9.5f,.17f,9.1f,Quaternion.Euler(s*25.5f,0,0));
            }
            for(int i=-1;i<=1;i++)
            {
                float x=i*3.89f;
                k.Tube(x,8.91f,0,1.29f,2.03f,StonePale,8,1.06f);
                k.Tube(x,10.15f,0,.94f,.6f,Soot,8);
                k.Tube(x,10.69f,0,1.36f,.65f,Slate,8,.39f);
                if(Plain) continue;
                k.Tube(x,9.86f,0,1.21f,.2f,White,8);
                for(int j=0;j<8;j++) using(k.In(V(x,10.11f,0),45*j)) k.Box(0,0,.95f,.17f,.65f,.18f,Brown);
            }
        }
        public static void Bathhouse(Place p)
        {
            Site(p,12,8,StoneLight);
            var k=p.K;
            using(k.In(V(-2.5f,0,0))) Hip(k);
            foreach(int s in Both)
            {
                using(k.In(V(-2.5f,0,s*7.57f),s==1?0:180))
                {
                    float door=s==1?2.5f:-6.67f;
                    k.Side(18.64f,5.29f,.3f,White,new Gap(door,0,3.11f,2.28f));
                    if(s<0) Leaves(k,door,2.28f,2.93f);
                    else using(k.In(Vector3.zero,180)) Leaves(k,-door,2.28f,2.93f);
                    k.Box(0,4.98f,.08f,18.86f,.33f,.39f,Brown);
                    if(!Plain)
                    {
                        foreach(int u in Both)
                        {
                            float start=door+u*1.21f,end=u*9.32f;
                            k.Box((start+end)/2,.69f,0,Mathf.Abs(end-start),1.36f,.54f,StonePale);
                            k.Box((start+end)/2,1.39f,0,Mathf.Abs(end-start),.16f,.59f,StoneLight);
                            k.Box(9.03f*u,2.81f,.13f,.31f,4.05f,.34f,Brown);
                            k.Box(9.03f*u,4.4f,.24f,.49f,.35f,.45f,Oak);
                        }
                        foreach(float a in new[]{-8.78f,-5.62f,-2.65f,.4f,4.28f,8.44f})
                            if(Mathf.Abs(a-door)>2.42f)
                            {
                                k.Box(a,3.1f,.14f,.21f,3.66f,.21f,Brown);
                                k.Beam(V(a,4.18f,.17f),V(a+.63f,4.97f,.17f),.16f,Brown);
                            }
                    }
                    foreach(float a in new[]{-7.14f,-4.1f,-1.19f,2.2f,6.39f})
                    {
                        if(Mathf.Abs(a-door)<2.92f) continue;
                        Pane(k,a,2.97f,1.59f,1.76f);
                    }
                }
                using(k.In(V(-2.5f+9.17f*s,0,0),s*90))
                {
                    if(s>0) k.Side(14.84f,5.29f,.3f,White,new Gap(-.32f,0,3.24f,2.21f));
                    else k.Wall(0,2.645f,0,14.84f,5.29f,.3f,White);
                    k.Box(0,4.98f,.1f,14.87f,.34f,.33f,Brown);
                    if(!Plain)
                    {
                        foreach(int j in Both)
                        {
                            k.Box(j*4.4f,.69f,0,5.97f,1.36f,.54f,StonePale);
                            k.Box(j*4.4f,1.39f,0,5.97f,.16f,.59f,StoneLight);
                            foreach(float a in new[]{3.49f,6.91f}) k.Box(j*a,3.13f,.13f,.22f,3.61f,.22f,Brown);
                        }
                        if(s<0) k.Box(0,.7f,0,3.16f,1.33f,.49f,StonePale);
                    }
                    foreach(float a in new[]{-5.2f,-1.8f,1.8f,5.2f})
                        if(s<0 || Mathf.Abs(a)>3) Pane(k,a,3.22f,1.59f,1.52f);
                }
                k.Wall(9.29f,1.26f,s*7.55f,5.13f,2.52f,.39f,StonePale);
            }
            k.Wall(11.6f,1.26f,0,.45f,2.52f,14.72f,StonePale);
            if(!Plain)
            {
                foreach(int s in Both)
                {
                    k.Box(9.27f,.73f,7.55f*s,5.12f,.21f,.48f,Pale);
                    k.Box(9.27f,2.17f,7.55f*s,5.12f,.21f,.48f,Pale);
                    k.Box(8.81f,1.27f,7.55f*s,.52f,2.54f,.59f,StoneLight);
                    k.Box(11.6f,1.27f,3.7f*s,.62f,2.54f,.59f,StoneLight);
                    k.Box(6.76f+s*.04f,1.73f,.32f+s*1.2f,.41f,3.46f,.22f,Brown);
                }
                k.Box(6.75f,3.36f,.32f,.51f,.24f,2.97f,Brown);
                // Fuel arrives directly at the furnace from the back lane.
                k.Wall(2.43f,.54f,-5.95f,.84f,.72f,1.79f,Brown);
                for(int j=0;j<3;j++)
                    for(int i=0;i<4-j;i++)
                        k.Tube(2.43f,.998f+.21f*j,-6.51f+.35f*i+.17f*j,.17f,.93f,Oak,6,-1,Quaternion.Euler(0,0,90));
            }
            using(k.In(V(0,0,7.57f))) Pitch(k,2.19f,.69f,3.81f,5.82f,White,.35f,false);
            foreach(int s in Both) k.Wall(s*1.97f,1.96f,7.84f,.31f,3.92f,.31f,Brown);
            if(Plain)
            {
                Panel(k,0,4.54f,8.41f,1.36f,1.06f,Teal);
                Panel(k,0,4.43f,8.45f,.94f,.25f,White);
                foreach(int u in Both) using(k.In(V(-2.5f,0,7.73f*u),u>0?0:180))
                {
                    float door=u==1?2.5f:-6.67f;
                    foreach(int j in Both)
                    {
                        float start=door+1.2f*j,end=9.32f*j;
                        Panel(k,(start+end)/2,.69f,.1f,Mathf.Abs(start-end),1.38f,StonePale);
                        Panel(k,9.03f*j,2.81f,.12f,.31f,4.05f,Brown);
                    }
                    Panel(k,0,4.98f,.14f,18.86f,.33f,Brown);
                }
                return;
            }
            foreach(int s in Both)
            {
                k.Box(s*1.97f,.44f,7.85f,.46f,.94f,.45f,StonePale);
                k.Box(s*1.97f,3.66f,7.74f,.3f,.33f,1.51f,Brown);
                k.Beam(V(s*1.97f,2.74f,7.85f),V(s*1.07f,3.73f,7.85f),.21f,Brown);
                k.Box(9.28f,2.55f,s*7.55f,5.32f,.21f,.61f,White);
                k.Box(11.57f,1.46f,s*7.52f,.7f,2.82f,.71f,StoneLight);
                k.Box(11.57f,2.87f,s*7.52f,.91f,.19f,.94f,StonePale);
            }
            k.Box(11.6f,2.55f,0,.62f,.23f,14.8f,White);
            Lamp(p,0,3.11f,8.28f,3.85f);
            // Enamel bath sign with three wisps.
            k.Box(0,4.54f,8.31f,1.36f,1.06f,.15f,Teal);
            k.Box(0,4.32f,8.41f,.71f,.22f,.09f,White,null,1.49f);
            for(int i=-1;i<=1;i++)
            {
                k.Beam(V(i*.27f,4.5f,8.41f),V(i*.27f+.07f,4.69f,8.41f),.064f,White);
                k.Beam(V(i*.27f+.07f,4.69f,8.41f),V(i*.27f,4.87f,8.41f),.064f,White);
            }
            k.Box(0,4.07f,8.34f,1.43f,.09f,.22f,Gold);
            k.Box(0,5.08f,8.34f,1.43f,.09f,.22f,Gold);
            using(k.In(V(-2.5f,0,3.16f))) k.Side(18.05f,5.29f,.29f,StonePale,new Gap(1.29f,0,3.43f,2.83f));
            using(k.In(V(1.8f,0,-2.14f),90)) k.Side(10.5f,5.29f,.29f,StonePale,new Gap(-2.45f,0,3.27f,2.29f));
            k.Wall(4.18f,2.71f,-3.11f,4.81f,5.42f,.3f,StonePale);
            foreach(int s in Both)
            {
                if(s<0) k.Box(-4.87f,1.53f,-7.38f,13.12f,.22f,.48f,Pale);
                if(s<0) k.Box(-4.87f,1.33f,-7.38f,13.12f,.12f,.48f,White);
                if(s<0) k.Box(-11.42f,1.53f,-2.23f,.25f,.22f,10.51f,Pale);
                if(s<0) k.Box(4.12f,1.33f,-2.88f,4.91f,.14f,.31f,Teal);
                k.Box(3.09f+s*.86f,4.76f,.1f,.22f,.26f,6.22f,Brown);
            }
            Lamp(p,3.95f,3.39f,.3f,4.79f);
            k.Box(4.17f,4.81f,-5.21f,.24f,.26f,4.59f,Brown);
            Lamp(p,4.17f,3.38f,-5.99f,4.81f);
            k.Wall(4.19f,1.45f,-4.04f,3.42f,2.76f,1.64f,Brick);
            k.Box(4.19f,4.21f,-3.81f,1.65f,3.76f,1.08f,Brick);
            Span(k,V(4.19f,5.86f,-3.81f),V(1.39f,7.91f,0),.91f,.92f,Brick);
            k.Tube(1.39f,7.96f,0,.59f,.81f,Brick,8);
            using(k.In(V(4.19f,0,-4.87f),180))
            {
                k.Box(0,1.13f,0,2.21f,1.78f,.21f,Iron);
                Panel(k,0,1.09f,.127f,1.78f,1.21f,Soot);
                // The fire burns behind the bars, on a sill of its own.
                k.Box(0,.43f,.3f,2.2f,.1f,.52f,StoneDark);
                foreach(int s in Both) k.Box(s*.99f,1.1f,.3f,.2f,1.25f,.48f,Brick);
                k.Box(0,1.8f,.3f,2.2f,.14f,.5f,StoneDark);
                Fires.Hearth(k,0,.48f,.27f,1.6f,.26f,1.15f);
                for(int i=-3;i<=3;i++) k.Box(i*.24f,1.1f,.5f,.05f,1.26f,.05f,Iron);
                k.Box(0,2.14f,0,2.7f,.24f,.49f,StoneDark);
            }
            k.Wall(4.17f,.86f,-2.46f,3.41f,1.38f,1.2f,Brick);
            k.Box(4.17f,.42f,-2.42f,3.61f,.42f,1.25f,StoneDark);
            k.Box(4.17f,1.33f,-2.42f,3.54f,.13f,1.24f,Iron);
            k.Box(4.17f,.94f,-1.84f,2.74f,.56f,.12f,Soot);
            for(int i=-4;i<=4;i++)
            {
                Fires.Slit(k,4.17f+i*.28f,.94f,-1.755f,.13f,.37f,i+9);
            }
            for(int i=-2;i<=2;i++)
                k.Tube(4.17f+i*.49f,1.96f,-2.51f,.31f,.28f,i%2==0?StoneDark:Stone,7,.21f);
            foreach(int j in Both)
            {
                k.Box(4.17f+j*1.91f,2.77f,-2.9f,.18f,4.97f,.22f,Brown);
                k.Box(4.17f+j*1.9f,2.61f,-2.75f,.37f,.38f,.33f,Brass);
                k.Box(1.8f,1.75f,.31f+j*1.25f,.49f,3.5f,.24f,Brown);
            }
            k.Box(1.8f,3.38f,.31f,.56f,.27f,3.03f,Brown);
            k.Box(4.17f,3.37f,-2.83f,4.48f,.19f,.33f,Brown);
            for(int i=-1;i<=1;i++)
            {
                k.Box(4.17f+i*.94f,2.74f,-2.831f,.53f,.53f,.13f,Teal,Quaternion.Euler(0,0,45));
                k.Box(4.17f+i*.94f,2.74f,-2.754f,.29f,.29f,.11f,Gold,Quaternion.Euler(0,0,45));
            }
            k.Box(4.17f,1.57f,-2.46f,3.63f,.22f,1.33f,StonePale);
            for(int i=-3;i<=3;i++) k.Tube(4.17f+i*.43f,1.78f,-2.45f,.31f,.23f,i%2==0?Stone:StoneDark,6,.19f);
            k.Box(4.17f,1.27f,5.32f,3.16f,.16f,.96f,Oak);
            for(int i=0;i<3;i++) k.Box(4.85f,1.45f+.18f*i,5.32f,.74f-i*.05f,.18f,.63f,i==1?Pale:White);
            k.Wall(-7.67f,1.76f,7.05f,6.82f,3.21f,.54f,Oak);
            for(int i=-3;i<=3;i++)
            {
                float a=-7.67f+i*.93f;
                k.Box(a,1.8f,6.68f,.84f,2.84f,.23f,i%3==0?Pale:Teal);
                k.Box(a+.24f,1.64f,6.52f,.1f,.22f,.11f,Gold);
                k.Box(a,2.87f,6.55f,.23f,.1f,.09f,Brass);
                k.Box(a,1.96f,3.41f,.14f,.44f,.31f,Brown);
                if(i%3!=0) k.Box(a,1.63f,3.58f,.62f,1.04f,.13f,i%2==0?White:Mint);
            }
            p.Stand("work",4.21f,-5.72f,0);
            Vestry(p,-9.9f,5.85f,90,Teal,Navy);
            k.Wall(4.17f,.72f,5.32f,2.82f,1.08f,.79f,Wood);
            p.Stand("work",4.16f,4.22f,0);
            foreach(int s in Both) p.Stand("visit",4.17f+.74f*s,6.32f,180);
            Bench(p,-7.64f,3.79f,0,5.56f,0);
            Bench(p,4.18f,2.56f,180,3.62f,0);
            Bench(p,10.88f,0,-90,6,0);
            // Shallow pool. Two broad steps down from the raised stone surround.
            k.Box(-5,.23f,-2.24f,7.2f,.09f,5.08f,Teal);
            foreach(int s in Both)
            {
                float z=-2.24f+2.51f*s;
                k.Box(-5,.29f,z,7.35f,.065f,.09f,Pale);
                for(int i=0;i<6;i++)
                    k.Box(-8.45f+i*1.37f,.45f,z,.24f,.25f,.15f,White,Quaternion.Euler(0,0,45));
            }
            // Ewers and bowls on the wash shelf.
            k.Wall(-11.19f,.63f,-2.09f,.73f,.91f,5.92f,StonePale);
            k.Box(-11.19f,1.12f,-2.09f,.81f,.17f,6.05f,White);
            for(int i=-1;i<=1;i++)
            {
                float z=-2.09f+i*2;
                k.Tube(-11.16f,1.32f,z,.26f,.24f,Pale,8,.46f);
                k.Tube(-11.16f,1.445f,z,.37f,.041f,Teal,8);
                k.Tube(-11.22f,1.51f,z+.7f,.19f,.67f,Clay,7,.22f);
                k.Tube(-11.22f,1.87f,z+.7f,.23f,.11f,Rust,7,.16f);
            }
            k.Wall(-1.09f,.275f,-2.24f,.4f,.19f,5.07f,StoneLight);
            p.Floor(-1.09f,-2.24f,.2f,2.535f,.37f);
            foreach(int s in Both)
            {
                k.Box(-5,.44f,-2.24f+s*2.58f,7.32f,.11f,.28f,Teal);
                k.Box(-5,.46f,-2.24f+s*3.391f,7.98f,.13f,.07f,Pale);
                k.Box(-1.21f+s*1.55f,1.87f,3.16f,.31f,3.72f,.49f,Brown);
                k.Box(-1.21f+s*1.55f,.61f,3.16f,.57f,1.09f,.65f,StoneLight);
                k.Wall(9.78f,.53f,5.66f*s,2.09f,.89f,1.61f,StonePale);
                Sprig(k,9.78f,.91f,5.66f*s,1.13f,Leaf);
            }
            k.Box(-1.21f,3.48f,3.16f,3.72f,.32f,.52f,Brown);
            foreach(int s in Both)
            {
                float z=-2.24f+s*2.96f;
                k.Wall(-5,.37f,z,7.95f,.38f,.87f,StonePale);
                p.Floor(-5,z,3.975f,.435f,.56f);
                Bench(p,-5,z,s>0?180:0,6.77f,4,"sit",false,.56f);
            }
            k.Wall(-8.84f,.37f,-2.24f,.59f,.38f,5.07f,StonePale);
            p.Floor(-8.84f,-2.24f,.295f,2.535f,.56f);
            for(int i=0;i<2;i++)
            {
                k.Wall(-1.49f-i*.4f,.37f-i*.095f,-2.24f,.4f,.38f-i*.19f,5.07f,StonePale);
                p.Floor(-1.49f-i*.4f,-2.24f,.2f,2.535f,.56f-i*.19f);
            }
            foreach(float x in new[]{-9f,-5f,-1f,3f})
                k.Box(x,5.08f,0,.34f,.33f,15.04f,Brown);
            Lamp(p,-5,3.81f,5.42f,5.18f);Lamp(p,-5,3.91f,-2.2f,5.18f);
        }
    }
}
