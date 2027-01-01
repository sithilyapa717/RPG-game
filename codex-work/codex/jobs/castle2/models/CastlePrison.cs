using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class CastleWorks
    {
        sealed partial class Ward
        {
            // Only the upper deck belongs to the single-valued outdoor walk map.
            void Undercroft()
            {
                if(far) { Terrace(-41,41,-30,-2,6); return; }
                p.Floor(0,-16,41,14,6);
                Block(0,-1,-16,82,2.2f,28,StoneDark);
                Block(0,5.625f,-16,82,.375f,28,Stone);
                Top(0,6.021f,-16,82,28,Ashlar);
                foreach(int s in Both) Block(38.4f*s,1.2f,-16,5.2f,4.425f,28,Stone);
                Block(0,1.2f,-29.6f,72,4.425f,.8f,Stone);
                Block(-15.5f,1.2f,-2.5f,41,4.425f,1,Stone);
                Block(22.5f,1.2f,-2.5f,27,4.425f,1,Stone);
                // Nine steps behind the lintel, with an unobstructed street-height threshold.
                Block(7,1.2f,-2.42f,4,1.8f,.84f,Stone);
                using(k.In(new V(7,1.2f,-4.46f),180)) Flight(4,3.24f,1.8f,9);
                foreach(int side in Both)
                {
                    float x=7+side*1.9f;
                    Block(x,1.2f,-4.54f,.2f,2.75f,3.11f,Stone);
                    k.Beam(new V(x,4.08f,-2.93f),new V(x,2.37f,-6.1f),.18f,Oak);
                    Block(x,3,-1.86f,.53f,2.68f,.37f,StoneDark);
                    k.Box(x,5.56f,-1.78f,.79f,.29f,.49f,Ashlar);
                }
                foreach(int s in Both) LampAt(7+s*2.42f,4.98f,-1.54f);
                k.Box(7,5.8f,-1.86f,4.9f,.32f,.44f,Ashlar);
                // Booking desk and issue bench, then two cross-passages joined by a guarded spine.
                using(k.In(new V(0,1.2f,0)))
                {
                    Table(2.6f,-5.5f,3); Ledger(2.6f,-5.5f);
                    Bench(2.6f,-4.35f,2.4f);
                    Strongbox(10.52f,-4.1f,1.62f);
                    using(k.In(new V(2.6f,0,-3),180)) Keys();
                    foreach(int s in Both)
                    {
                        float x=s<0?0:12;
                        Block(x,0,-5.35f,.34f,4.425f,4.7f,Stone);
                        Block(x,0,-16,.34f,4.425f,9.4f,Stone);
                        Block(x,0,-26.65f,.34f,4.425f,5.3f,Stone);
                        Block(x,3.3f,-16,.34f,1.125f,17,Stone);
                        using(k.In(new V(x,0,-16),-90*s))
                        {
                            for(int i=-1;i<=1;i++) Block(3*i,0,.37f,2.75f,1.08f,.68f,Oak);
                            LampAt(0,2.7f,.54f);
                        }
                    }
                    using(k.In(new V(6,0,-15.7f))) k.Side(12,4.425f,.42f,Stone,new Gap(0,0,3,3.6f));
                    Block(6,3,-15.7f,4,.3f,.71f,Bark);
                    Bench(6,-28.4f,5);
                    foreach(float z in new[]{-9.5f,-22.65f})
                    {
                        k.Box(0,4.23f,z,72,.44f,.41f,Bark);
                        foreach(float x in new[]{-30,-18,-6,6,18,30}) LampAt(x,3.59f,z);
                        foreach(int s in Both)
                        {
                            float depth=z<-16?4.95f:4.61f;
                            float edge=z+s*(z<-16?1.6f:1.9f);
                            for(int i=-9;i<9;i++)
                            {
                                if(i>=0 && i<3) continue;
                                using(k.In(new V(4*i+2,0,edge),s<0?0:180)) Cell(depth,(i+9)%3);
                            }
                        }
                    }
                    foreach(float z in new[]{-9.5f,-22.65f})
                    {
                        Top(0,.03f,z,71.6f,2.46f,Stone);
                        foreach(int side in Both)
                            Top(0,.053f,z+side*1.12f,71.6f,.12f,Sand);
                        foreach(int x in new[]{-32,-24,-16,-8,16,24,32})
                        {
                            k.Box(x,3.85f,z,.35f,.45f,4.13f,Oak);
                            foreach(int side in Both)
                                Block(x,0,z+side*1.68f,.36f,3.8f,.49f,StoneLight);
                        }
                    }
                    Block(-18,0,-16.08f,36,4.425f,.55f,Stone);
                    Block(24,0,-16.08f,24,4.425f,.55f,Stone);
                }
            }
            void Keys()
            {
                Block(0,1.32f,.06f,2.48f,.78f,.18f,Bark);
                for(int i=-2;i<=2;i++)
                {
                    float x=i*.42f;
                    k.Box(x,1.76f,.21f,.09f,.12f,.25f,Iron);
                    k.Tube(x,1.68f,.29f,.12f,.05f,Brass,6,-1,Quaternion.Euler(90,0,0));
                    k.Box(x,1.48f,.29f,.06f,.35f,.06f,Brass);
                    k.Box(x+.05f,1.33f,.29f,.14f,.09f,.06f,Brass);
                }
            }
            void Cell(float d,int variant)
            {
                // Side walls shared along a bank. Flush iron grilles beside a 1.8 m open leaf.
                Block(-2,0,-d/2,.18f,4.425f,d,Stone);
                Face(0,3.03f,.182f,3.97f,.73f,StoneLight);
                Face(0,3.03f,.207f,.64f,.48f,Bark);
                for(int j=0;j<=variant;j++) Face(.15f*(j-variant*.5f),3.03f,.234f,.074f,.27f,Gold);
                Block(0,2.63f,0,4,1.795f,.32f,Stone);
                foreach(int s in Both)
                {
                    Block(s*1.44f,0,0,1.08f,.73f,.32f,Stone);
                    k.Solid(s*1.44f,1.68f,0,1.08f,1.9f,.12f);
                    for(int i=0;i<3;i++) Bar(s*(.96f+i*.35f),.73f,2.63f);
                    k.Box(1.18f*s,.23f,-2.91f,1.03f,.46f,2.08f,variant==1?Sand:Straw);
                    k.Solid(1.18f*s,.23f,-2.91f,1.03f,.46f,2.08f);
                    Top(1.18f*s,.484f,-2.53f,1.01f,1.25f,variant+s==0?Slate:Brown);
                }
                // Strapped leaves folded back to the jambs. The aperture remains usable.
                foreach(int s in Both)
                {
                    using(k.In(new V(s*.73f,0,-.43f),90*s))
                    {
                        Block(0,0,.25f,.89f,2.54f,.12f,variant==0?Bark:Wood);
                        foreach(float y in new[]{.41f,2.16f}) Face(0,y,.335f,.89f,.14f,Iron);
                        Face(s*.23f,1.22f,.335f,.14f,.24f,Brass);
                    }
                }
                // Square-section bars without buried caps.
                void Bar(float x,float a,float b)
                {
                    using(k.In(new V(x,(a+b)/2,0)))
                        for(int i=0;i<4;i++) using(k.In(V.zero,i*90)) Face(0,0,.045f,.09f,b-a,Iron);
                }
            }
        }
    }
}
