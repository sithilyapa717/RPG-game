using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class CastleWorks
    {
        sealed partial class Ward
        {
            void Flight(float width,float run,float rise,int count)
            {
                float depth=run/count, step=rise/count;
                var q=Quaternion.Euler(Mathf.Atan2(rise,run)*Mathf.Rad2Deg,0,0);
                float length=Mathf.Sqrt(rise*rise+run*run);
                k.Solid(0,rise/2-.08f,0,width,.16f,length,q);
                k.Box(0,rise/2-.15f,0,width,.23f,length,Stone,q);
                for(int i=0;i<count;i++)
                {
                    float y=rise-i*step,z=depth*(i+1)-run/2;
                    Top(0,y,z-depth/2,width,depth,Ashlar);
                    Face(0,y-step/2,z,width,step,Lime);
                }
            }
            void Strongbox(float x,float z,float w)
            {
                Block(x,0,z,w,.57f,.67f,Wood);
                k.Box(x,.61f,z,w+.05f,.16f,.73f,Oak,null,.85f);
                foreach(int s in Both) k.Box(x+s*w*.34f,.34f,z,.086f,.69f,.76f,Iron);
                k.Box(x,.47f,z+.355f,.15f,.18f,.06f,Brass);
            }
            void Wash(float x,float z)
            {
                Table(x,z,1.87f,.84f);
                k.Tube(x-.28f,1,z,.23f,.29f,StonePale,8,.36f);
                k.Tube(x-.28f,1.147f,z,.287f,.022f,Slate,8);
                k.Tube(x+.46f,1.06f,z,.18f,.4f,Clay,7,.11f);
                k.Tube(x+.46f,1.31f,z,.1f,.15f,Clay,7,.16f);
                k.Box(x-.52f,.63f,z+.43f,.48f,.64f,.05f,Cream);
            }
            void Cot(float x,float z,int colour,float w=1.22f,float length=2.24f)
            {
                Block(x,0,z,w,.3f,length,Bark);
                k.Box(x,.38f,z,w,.16f,length,Cream);
                k.Box(x,.48f,z+.14f*length,w+.04f,.08f,length*.72f,colour);
                k.Box(x,.54f,z+.41f*length,w+.07f,.06f,.14f,Gold);
                k.Box(x,.54f,z-.34f*length,w*.78f,.18f,.44f,White,null,.78f);
                k.Box(x,.57f,z-length/2,w+.1f,1.14f,.16f,Oak);
            }
            // The warders face the range. The domestic staff face the kitchen court.
            void Lodgings(bool military)
            {
                int coat=military?Navy:Rust;
                if(far) Block(0,0,0,11,12,11);
                else
                {
                    SideDoor(11,4,5.2f,0,1.11f,2.44f);
                    Block(0,4,5.2f,11,8,.6f);
                    Block(0,0,-5.2f,11,12,.6f);
                    foreach(int s in Both) Block(5.2f*s,0,0,.6f,12,9.8f);
                }
                Peak(5.5f,5.5f,12,military?4.1f:5.25f,Bark,military?Navy:Slate);
                foreach(int s in Both)
                {
                    using(k.In(V.zero,s>0?0:180))
                    {
                        foreach(float x in new[]{-3.42f,3.42f})
                            for(int j=0;j<3;j++) LightBay(x,1.14f+j*4,5.5f,1.73f,2.17f,2,j==0);
                        if(!far) foreach(int t in Both) Corner(t*5.32f,5.48f,12);
                    }
                    using(k.In(V.zero,s*90))
                    {
                        LightBay(0,12.24f,5.5f,1.32f,1.95f,2,false);
                        for(int j=0;j<3;j++) foreach(int t in Both)
                            LightBay(2*t,1.18f+4*j,5.5f,1.21f,2.07f,1,j==0);
                    }
                }
                foreach(float y in new[]{4,8,12}) foreach(int s in Both) { k.Box(0,y,s*5.5f,11.32f,.27f,.32f,y==12?Bark:Ashlar); k.Box(s*5.5f,y,0,.32f,.27f,10.68f,y==12?Bark:Ashlar); }
                if(far) return;
                Pennon(0,10.87f,5.65f,1.5f,4.82f);
                LampAt(1.56f,3.22f,5.94f);
                // Stair slot x -4.9..-2.9, landings 2.1 deep. Full-height spine with landing doors.
                for(int j=0;j<2;j++)
                {
                    float y=4*j;
                    using(k.In(new V(-3.9f,y,0))) Flight(2,5.6f,4,20);
                    Block(1,y+3.73f,0,7.8f,.27f,9.8f,Oak);
                    foreach(int s in Both) Block(-3.9f,y+3.73f,3.85f*s,2,.27f,2.1f,Oak);
                    k.Beam(new V(-4.83f,y+5,-2.8f),new V(-4.83f,y+1,2.8f),.16f,Oak);
                }
                Block(-2.8f,0,0,.2f,12,5.6f,Stone);
                Block(-3.9f,0,-2.83f,2,3.73f,.16f,Stone);
                Block(-3.9f,8,2.82f,2,1.14f,.18f,Oak);
                Block(0,11.68f,0,9.8f,.32f,9.8f,Oak);
                for(int j=0;j<3;j++)
                {
                    using(k.In(new V(0,j*4,0)))
                    {
                        k.Box(1,3.55f,0,7.8f,.37f,.27f,Bark);
                        LampAt(1,3.04f,0);
                        using(k.In(new V(4.9f,0,0),-90))
                            foreach(int t in Both) LightBay(2*t,1.18f,0,1.21f,2.07f,1,j==0);
                        if(j==0)
                        {
                            // Armour issue or dry stores, with a clear working side to the bench.
                            Table(1,-1.78f,3.8f); Ledger(.76f,-1.78f);
                            p.Stand("work",1,-3.13f,0); p.Stand("visit",1,-.45f,180);
                            if(military)
                            {
                                using(k.In(new V(4.78f,0,0),-90)) Rack();
                                using(k.In(new V(.6f,0,-4.77f))) Rack();
                            }
                            else
                            {
                                for(int i=0;i<3;i++)
                                {
                                    Block(4.17f,0,-3.4f+2.65f*i,1.24f,.97f,2.38f,Wood);
                                    for(int t=-1;t<=1;t++) k.Sack(4.17f,.97f,-3.4f+2.65f*i+.69f*t,t==0?Straw:Sand);
                                }
                                Strongbox(-1.57f,-4.4f,1.82f);
                            }
                            continue;
                        }
                        // Separate enclosed dormitories. The passage beside the stair bypasses both.
                        using(k.In(new V(-.94f,0,0),90)) k.Side(9.8f,3.73f,.2f,Plaster,new Gap(0,0,2.61f,1.8f));
                        foreach(int s in Both)
                        {
                            using(k.In(new V(0,0,s*4.9f),s>0?180:0))
                            {
                                LightBay(-3.42f*s,1.14f,0,1.73f,2.17f,2,false);
                                k.Box(-1.02f*s,2.54f,.09f,2.85f,.21f,.23f,Oak);
                                Face(-1.02f*s,1.85f,.064f,2.71f,1.21f,coat);
                            }
                        }
                        foreach(int s in Both)
                            using(k.In(V.zero,s>0?0:180))
                                foreach(float x in new[]{.24f,2.53f})
                                    Cot(x*s,-3.52f,coat);
                        foreach(int s in Both)
                            using(k.In(new V(4.81f,0,1.82f*s),-90)) Strongbox(0,.35f,1.54f);
                        using(k.In(new V(4.84f,0,0),-90)) Wash(0,.44f);
                        using(k.In(new V(-.86f,0,0),90))
                        {
                            k.Box(1.8f,1.27f,.09f,1.78f,2.54f,.13f,Wood);
                            Face(1.8f,1.3f,.18f,.56f,.64f,j==1?Teal:Plum);
                            Face(1.8f,1.3f,.21f,.28f,.32f,Gold);
                        }
                    }
                }
            }
            void Rack()
            {
                Block(0,0,.31f,4,.52f,.56f,Bark);
                k.Box(0,1.75f,.27f,4,.18f,.28f,Oak);
                k.Solid(0,1.59f,.33f,4,2.15f,.48f);
                for(int j=-2;j<=2;j++)
                {
                    float x=.78f*j;
                    k.Box(x,1.58f,.44f,.084f,2.2f,.09f,Wood);
                    k.Tube(x,2.86f,.44f,.144f,.45f,Silver,4,0);
                    if(j%2==0)
                    {
                        k.Tube(x,1.03f,.55f,.47f,.14f,Navy,8,-1,Quaternion.Euler(90,0,0));
                        k.Tube(x,1.03f,.67f,.16f,.15f,Brass,6,.08f,Quaternion.Euler(90,0,0));
                    }
                }
            }
        }
    }
}

