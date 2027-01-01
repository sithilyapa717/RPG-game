using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class CastleWorks
    {
        sealed partial class Ward
        {
            void RoyalFloors()
            {
                // Keep the existing switchback. The return lands at z 1.7..4.2 on each storey.
                Block(9.7f,7,0,.6f,21.5f,18);
                foreach(int s in Both) Block(2.9f,7,s*8.7f,13,21.5f,.6f);
                Block(-3.47f,7,-2.4f,.26f,21.5f,8.2f);
                for(int i=1;i<=4;i++)
                {
                    float floor=i*7.125f;
                    Block(2.9f,floor-.25f,0,13,.25f,16.8f,i==4?Ashlar:Oak);
                    if(i==4) break;
                    using(k.In(new V(0,floor,0)))
                    {
                        Block(-3.47f,3.5f,2.95f,.26f,3.36f,2.5f);
                        for(int j=-1;j<=1;j++)
                            k.Box(2.9f,6.62f,5.65f*j,13,.53f,.36f,Bark);
                        using(k.In(new V(9.4f,0,0),-90))
                            foreach(int t in Both) LightBay(3.12f*t,1.34f,0,3.04f,4.45f,2,false);
                        foreach(int s in Both) using(k.In(new V(0,0,8.4f*s),s>0?180:0))
                            LightBay(-4.12f*s,1.34f,0,3.04f,4.45f,2,false);
                        if(i<3) Suites(i==2);
                        else StateRoom();
                    }
                }
            }
            void Suites(bool family)
            {
                using(k.In(new V(2.9f,0,.6f))) k.Side(13,6.875f,.25f,Cream,new Gap(-1.64f,0,2.9f,1.86f),new Gap(1.64f,0,2.9f,1.86f));
                Block(2.9f,0,-3.9f,.22f,6.875f,9,Cream);
                foreach(int s in Both)
                {
                    float x=2.9f+s*3.25f;
                    using(k.In(new V(x,0,-8.4f)))
                    {
                        k.Box(0,2.9f,.12f,5.86f,.2f,.25f,Bark);
                        Face(.9f*s,1.99f,.065f,2.61f,1.75f,family?Plum:Navy);
                        Face(.9f*s,1.99f,.088f,2.34f,1.5f,Gold);
                        Face(.9f*s,1.99f,.111f,2.23f,1.39f,family?Rust:Teal);
                        k.Box(s*.92f,2.04f,.15f,.7f,.69f,.09f,Gold,Quaternion.Euler(0,0,45));
                    }
                    Cot(x+s*.95f,-6.58f,family?Plum:Teal,2.07f,2.76f);
                    Strongbox(x+s*.95f,-4.45f,1.83f);
                    Table(x-s*1.51f,-7.38f,2.1f); Ledger(x-s*1.51f,-7.38f);
                    Bench(x-s*1.51f,-6.3f,1.1f);
                    using(k.In(new V(x+s*3.06f,0,-1.51f),-s*90)) Wash(0,.47f);
                    Top(x,.029f,-2.71f,3.9f,2.27f,Gold);
                    Top(x,.051f,-2.71f,3.66f,2.03f,family?Rust:Navy);
                    LampAt(x,3.59f,1.08f);
                    using(k.In(new V(x,0,.46f),180)) LampAt(0,3.52f,.38f);
                    k.Box(x+s*.25f,1.43f,.81f,1.84f,2.86f,.14f,Wood);
                }
                // Household steward below, family solar above. Both overlook the petition court.
                using(k.In(new V(2.9f,0,4.56f))) k.Side(13,6.875f,.22f,Plaster,new Gap(0,0,2.89f,2.15f));
                foreach(int s in Both)
                {
                    float x=2.9f+s*3.46f;
                    Table(x,6.53f,3.18f);
                    if(!family) Ledger(x,6.53f);
                    else
                    {
                        k.Tube(x,.95f,6.53f,.42f,.22f,Brass,8,.59f);
                        for(int j=-1;j<2;j++) k.Ball(x+.27f*j,1.13f,6.53f,.32f,.31f,.31f,j==0?Gold:Rust,6,3);
                    }
                    Bench(x,7.78f,2.55f);
                    LampAt(x,3.66f,5);
                }
            }
            void StateRoom()
            {
                using(k.In(new V(2.9f,0,-2.55f))) k.Side(13,6.875f,.36f,Cream,new Gap(-4.48f,0,3.24f,2),new Gap(4.48f,0,3.24f,2));
                Block(2.9f,0,-5.56f,.23f,6.875f,5.68f,Cream);
                foreach(int s in Both)
                {
                    float x=2.9f+s*4.48f;
                    foreach(int t in Both) k.Box(x+t*1.1f,1.65f,-2.33f,.2f,3.3f,.23f,Bark);
                    k.Box(x,3.36f,-2.32f,2.67f,.24f,.32f,Bark);
                    Face(x,3.37f,-2.13f,2.49f,.08f,Gold);
                    k.Box(x,4.09f,-2.37f,2.18f,1.17f,.11f,Plum);
                    Face(x,4.09f,-2.28f,1.69f,.13f,Gold);
                    k.Box(x-s*1.84f,1.59f,-2.84f,1.32f,3.18f,.18f,Wood);
                    foreach(float y in new[]{.36f,2.83f}) k.Box(x-s*1.84f,y,-2.94f,1.31f,.11f,.04f,Brass);
                }
                // Dressing room and private map study.
                Wash(-1.17f,-7.71f);
                Strongbox(1.52f,-7.76f,1.67f);
                for(int i=0;i<4;i++)
                {
                    float x=.36f+i*.56f;
                    Block(x,0,-4.77f,.55f,2.95f,.81f,Bark);
                    Face(x,1.47f,-4.334f,.5f,2.73f,i%2==0?Plum:Rust);
                    k.Box(x,1.41f,-4.3f,.09f,.21f,.11f,Gold);
                }
                Table(6.21f,-5.98f,3.69f,1.62f); Ledger(5.26f,-6.12f);
                Top(6.95f,.897f,-5.94f,1.34f,1.06f,Sand);
                Bench(6.21f,-7.38f,1.44f);
                using(k.In(new V(3.17f,0,-5.58f),90))
                {
                    Block(0,0,.19f,4.55f,3.25f,.41f,Wood);
                    for(int i=0;i<4;i++)
                    {
                        k.Box(0,.32f+i*.72f,.45f,4.55f,.12f,.32f,Oak);
                        for(int j=-6;j<=6;j++) Face(j*.34f,.65f+i*.72f,.47f,.31f,.54f,(i+j)%2==0?Red:Navy);
                    }
                }
                foreach(int s in Both) using(k.In(new V(2.9f+s*3.24f,0,-2.72f),180)) LampAt(0,3.38f,.48f);
                using(k.In(new V(2.9f,0,-.39f)))
                {
                    Top(0,.026f,2.72f,8.7f,8.84f,Gold);
                    Top(0,.047f,2.72f,8.43f,8.57f,Plum);
                    Top(0,.07f,2.72f,7.52f,7.66f,Gold);
                    Top(0,.091f,2.72f,7.34f,7.48f,Rust);
                    // The three towers of the gate woven into the foot of the carpet.
                    for(int i=-1;i<=1;i++)
                    {
                        Top(i*.94f,.115f,4.47f,.67f,i==0?2.1f:1.46f,Gold);
                        Top(i*.94f,.14f,4.85f,.25f,.57f,Rust);
                    }
                    using(k.In(new V(0,.1f,0))) Cot(0,0,Plum,3.56f,3.46f);
                    Block(0,.1f,-1.83f,3.93f,2.16f,.22f,Bark);
                    Face(0,1.36f,-1.68f,3.73f,1.59f,Gold);
                    Face(0,1.36f,-1.65f,3.56f,1.43f,Navy);
                    Sun(1.34f,-1.55f,.41f);
                    // Crown cornice and a second textile behind the bed.
                    k.Box(0,5.41f,-1.97f,5.93f,.26f,.34f,Bark);
                    Face(0,3.27f,-1.95f,5.56f,4.13f,Plum);
                    foreach(int s in Both)
                    {
                        Face(s*2.63f,3.27f,-1.92f,.1f,4.07f,Gold);
                        k.Box(s*2.02f,3.74f,0,.33f,.29f,3.91f,Gold);
                        foreach(int t in Both)
                        {
                            float x=s*2.03f,z=t*1.79f;
                            Block(x,0,z,.21f,4.23f,.21f,Bark);
                            k.Tube(x,4.45f,z,.19f,.73f,Gold,6,.024f);
                            foreach(float y in new[]{.47f,2.12f,3.78f}) k.Box(x,y,z,.31f,.17f,.31f,Gold);
                            k.Box(x,1.02f,z,.48f,1.93f,.49f,Plum,null,.55f);
                            k.Box(x,2.91f,z,.27f,1.94f,.27f,Plum,null,1.93f);
                        }
                        LampAt(2.76f*s,3.55f,-1.54f);
                        k.Box(s*2.02f,2,-1.52f,.16f,3.63f,.77f,Plum);
                        k.Box(.86f*s,.75f,-1,.94f,.31f,.62f,Cream,null,.75f);
                        Strongbox(s*2.62f,-1.23f,.81f);
                    }
                    k.Box(0,4.03f,0,4.58f,.37f,4.09f,Plum);
                    k.Box(0,4.24f,0,4.69f,.15f,4.17f,Gold);
                    k.Box(0,4.58f,0,4.39f,.59f,3.91f,Navy,null,.58f);
                    for(int i=-3;i<=3;i++)
                        k.Tri(new V(i*.6f-.29f,3.92f,2.07f),new V(i*.6f,3.57f,2.07f),new V(i*.6f+.29f,3.92f,2.07f),Gold);
                    Bench(0,2.47f,3.43f,.1f);
                }
                foreach(int s in Both)
                {
                    Table(2.9f+s*3.51f,6.49f,2.39f);
                    Bench(2.9f+s*3.51f,7.67f,2);
                    LampAt(2.9f+s*3.51f,4.91f,5.81f);
                    k.Box(2.9f+s*3.51f,5.84f,5.81f,.07f,1.34f,.07f,Brass);
                }
            }
        }
    }
}
