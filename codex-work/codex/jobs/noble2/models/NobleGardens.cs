using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class NobleCourts
    {
        private sealed partial class Court
        {
            void Grounds()
            {
                Base(0,0,27.5f,29.6f,.005f,Sand);
                foreach(int s in pair)
                {
                    k.Wall(13.72f*s,.48f,-8,.36f,2.96f,13.45f,StoneLight);
                    k.Wall(13.72f*s,.48f,7.73f,.36f,2.96f,13.85f,StoneLight);
                    if(s<0)k.Wall(-13.72f,.48f,-.25f,.36f,2.96f,2.3f,StoneLight);
                    k.Wall(6.86f*s,.48f,-14.73f,13.72f,2.96f,.36f,StoneLight);
                    if(!far)
                    {
                        k.Box(13.72f*s,2.02f,-8,.49f,.17f,13.54f,StonePale);
                        k.Box(13.72f*s,2.02f,7.83f,.49f,.17f,13.98f,StonePale);
                        if(s<0)k.Box(-13.72f,2.02f,-.2f,.49f,.17f,2.32f,StonePale);
                        k.Box(6.86f*s,2.02f,-14.73f,13.6f,.16f,.45f,StonePale);
                        foreach(float z in new[]{-14.67f,-10.3f,-5.91f,-1.48f,.97f,5.4f,10,14.65f})
                            Pier(s*13.67f,z,z>14?2.8f:2.27f);
                        for(int j=-2;j<=2;j++)Pier(j*5.23f,-14.65f,2.24f);
                    }
                }
                Screen();
                Coach();
                k.Tube(0,.021f,10,4.72f,.03f,StonePale,12);
                if(!far)
                {
                    k.Tube(0,.043f,10,3.96f,.034f,StoneLight,12);
                    k.Tube(0,.065f,10,3.55f,.032f,StonePale,12);
                    Top(-6.26f,.034f,9.66f,4.57f,4.33f,StonePale);
                    using(k.In(new V(13.66f,0,-.28f),90))
                    {
                        k.Wall(0,2.62f,0,2.9f,.33f,.43f,Dark);
                        foreach(int s in pair)k.Wall(s*1.18f,2.23f,0,.27f,.74f,.32f,Dark);
                        using(k.In(new V(0,0,-.26f),180))Leaf(2.21f,0,0,2.02f,2.38f);
                    }
                }
                foreach(int s in pair)
                {
                    Bed(s*8.8f,-11.68f,6.1f,2.62f);
                    Bed(6.51f+s*1.76f,12.51f,3.15f,1.62f);
                }
                if(far)return;
                p.Stand("work",-5.11f,-11.72f,-90);
                Bench(-2.6f,0,-14.01f,0);
                Bench(12.97f,0,10,-90);
                if(A)
                {
                    k.Tube(10.34f,.03f,10.39f,1.94f,.04f,Wood,12);
                    k.Tube(10.34f,.05f,10.39f,1.83f,.038f,StonePale,12);
                    Pell(11.06f,10.34f);
                    k.Wall(-12.39f,1.22f,-5.75f,1.43f,4.44f,1.43f,StonePale);
                    k.Box(-12.39f,3.92f,-5.75f,1.93f,1.35f,1.93f,Plaster);
                    for(int i=-1;i<=1;i++)foreach(float y in new[]{3.65f,4.16f})
                        Face(-12.39f+i*.56f,y,-4.76f,.29f,.33f,Soot);
                    Hip(-12.39f,4.74f,-5.75f,1.19f,1.19f,1.31f,0,Navy);
                }
                if(B)
                {
                    for(int i=0;i<6;i++)for(int j=0;j<4;j++)Top(6.35f+i,.034f,7.95f+j,1,1,(i+j)%2==0?StoneLight:StonePale);
                    foreach(int s in pair)Pell(8.93f+s*1.71f,9.4f);
                }
                if(C) Boat();
                Dial();
            }
            void Pier(float x,float z,float h)
            {
                k.Wall(x,(h-1)/2,z,.6f,h+1,.6f,StonePale);
                k.Box(x,h,z,.62f,.18f,.62f,Stone);
            }
            void Screen()
            {
                const float z=14.55f;
                foreach(int s in pair)
                {
                    float x=s*2.09f;
                    k.Wall(x,1.76f,z,.96f,5.52f,.79f,StoneLight);
                    if(!far)
                    {
                        k.Box(x,4.42f,z,1.14f,.29f,.93f,StonePale);
                        k.Box(x,.38f,z,1.16f,.78f,.87f,StonePale);
                        Lamp(x,3.21f,15.03f);
                        using(k.In(new V(x,0,14.05f),180)) Leaf(0,0,0,.88f,3.88f);
                    }
                    float a=s==1?4.81f:2.57f,w=13.72f-a,u=s*(a+w/2);
                    k.Wall(u,-.08f,z,w,1.84f,.41f,StoneLight);
                    k.Solid(u,1.78f,z,w,1.93f,.16f);
                    if(!far)
                    {
                        k.Box(u,.91f,z,w,.21f,.59f,StonePale);
                        k.Box(u,2.65f,z,w,.12f,.14f,Iron);
                        int count=Mathf.RoundToInt(w/.41f);
                        for(int i=1;i<count;i++)Baluster(s*(a+w*i/count),1.82f,z,.065f,1.68f,.074f,Iron);
                        for(int j=1;j<3;j++)Pier(s*(a+w*j/3),z,2.8f);
                    }
                }
                using(k.In(new V(0,0,z)))Arch(1.61f,3.62f,1.02f,.74f,StoneLight);
                k.Wall(0,4.83f,z,5.21f,.43f,.85f,StonePale);
                k.Wall(4.58f,1.14f,z,.46f,4.28f,.62f,StoneLight);
                using(k.In(new V(3.46f,0,z)))Arch(.89f,2.52f,.67f,.57f,StoneLight);
                k.Box(3.52f,3.31f,z,2.69f,.27f,.76f,StonePale);
                if(far)return;
                Arms(0,4.99f,15,.62f);
                using(k.In(new V(5.28f,0,14.19f),180))Leaf(0,0,0,1.76f,2.41f);
                p.Stand("guard",-2.27f,13.42f,0);
                p.Stand("work",2.35f,13.42f,0);
            }
            void Coach()
            {
                using(k.In(new V(-11.29f,0,C?10.39f:9.82f),90))
                {
                    k.Wall(0,1.19f,-2.25f,7.63f,4.38f,.23f,Dark);
                    foreach(int s in pair)
                        k.Wall(3.71f*s,1.19f,0,.22f,4.38f,4.46f,StonePale);
                    k.Wall(.77f,1.19f,2.08f,.28f,4.38f,.32f,Dark);
                    Hip(0,3.57f,0,4.11f,2.64f,2.43f,2.46f,roof);
                    if(far)return;
                    k.Box(0,3.07f,2.06f,7.39f,.41f,.41f,Dark);
                    k.Wall(.77f,.71f,0,.18f,1.43f,4.11f,Wood);
                    k.Wall(2.74f,.61f,2.06f,1.88f,1.22f,.16f,Oak);
                    k.Box(2.74f,1.21f,2.06f,1.91f,.12f,.24f,Dark);
                    k.Wall(2.22f,.31f,-1.67f,2.51f,.62f,.65f,Wood);
                    k.Box(2.22f,.68f,-1.67f,2.44f,.15f,.61f,Straw);
                    foreach(int s in pair)
                    {
                        k.Box(s*3.55f,1.66f,2.16f,.26f,3.35f,.28f,Dark);
                        k.Beam(new V(s*3.5f,2.04f,2.18f),new V(s*2.57f,3,2.18f),.15f,Dark);
                        k.Beam(new V(-1.51f+s*.66f,.54f,.22f),new V(-1.51f+s*.66f,.52f,2.33f),.1f,Dark);
                        k.Tube(-1.51f+s*.99f,.68f,-.41f,.68f,.18f,Dark,10,-1,Quaternion.Euler(0,0,90));
                        k.Tube(-1.51f+s*1.11f,.68f,-.41f,.21f,.12f,Brass,8,-1,Quaternion.Euler(0,0,90));
                    }
                    k.Wall(-1.51f,.92f,-.52f,1.83f,.71f,2.05f,field);
                    k.Box(-1.51f,1.34f,-.52f,2,.16f,2.13f,Dark);
                    k.Solid(-1.51f,.47f,.44f,1.89f,.57f,3.75f);
                }
            }
            void Bed(float x,float z,float w,float d)
            {
                k.Wall(x,.21f,z,w,.45f,d,Green);
                if(far)return;
                Top(x,.458f,z,w-.54f,d-.54f,Wood);
                foreach(int s in pair)
                    k.Box(x,.51f,z+s*(d/2-.16f),w,.21f,.32f,Green);
                int count=w>4?5:2;
                for(int i=0;i<count;i++)
                {
                    float u=x+(i-(count-1)*.5f)*1.07f;
                    k.Ball(u,.59f,z,1.34f,1.07f,d*.79f,i%2==0?Tunic:Green,5,3);
                    foreach(int s in pair)
                    {
                        float a=u+s*.23f;
                        k.Box(a,.94f,z,.05f,.51f,.05f,Green);
                        k.Ball(a,1.21f,z,.49f,.46f,.53f,C?(s==1?Red:Plum):Gold,5,2);
                    }
                }
            }
            void Pell(float x,float z)
            {
                k.Wall(x,1,z,.21f,2,.22f,Wood);
                k.Tube(x,1.47f,z,.31f,.7f,Straw,7);
                k.Box(x,.15f,z,1.15f,.28f,.56f,Dark);
                k.Box(x,1.01f,z,1.55f,.15f,.18f,Wood);
            }
            void Dial()
            {
                using(k.In(new V(0,0,-11.7f)))
                {
                    k.Tube(0,.15f,0,.77f,.29f,StoneLight);
                    k.Tube(0,.78f,0,.41f,.98f,StonePale,8,.29f);
                    k.Tube(0,1.34f,0,.63f,.18f,Brass);
                    k.Solid(0,.71f,0,1,1.42f,1);
                    if(!B)
                    {
                        V a=new V(0,1.43f,-.38f),b=a+V.forward*.77f,c=a+V.up*.58f;
                        k.Tri(a,b,c,Dark); k.Tri(b,a,c,Dark);
                    }
                    else
                    {
                        k.Ball(0,2.11f,0,.73f,.73f,.73f,Navy,8,4);
                        k.Box(0,1.8f,0,.11f,.76f,.11f,Brass);
                        foreach(int s in pair)using(k.In(V.zero,s*41))
                        {
                            V Point(int i)=>new V(.78f*Mathf.Sin(i*Mathf.PI/6),2.17f+.78f*Mathf.Cos(i*Mathf.PI/6),0);
                            for(int i=0;i<12;i++)k.Beam(Point(i),Point(i+1),.078f,Gold);
                        }
                    }
                }
            }
            void Boat()
            {
                using(k.In(new V(8.61f,0,9.12f)))
                {
                    k.Tube(0,.28f,0,2.07f,.56f,StoneLight,10);
                    k.Tube(0,.57f,0,1.84f,.055f,StoneDark,10);
                    k.Solid(0,.41f,0,3.51f,.83f,3.51f);
                    k.Box(0,.91f,0,.98f,.66f,.34f,Brass,null,2.3f);
                    k.Box(0,2,0,.12f,2,.12f,Brass);
                    V a=new V(-1,1.48f,0),b=new V(0,1.48f,0),c=new V(0,2.89f,0);
                    k.Tri(a,b,c,Gold);k.Tri(a,c,b,Gold);
                }
            }
        }
    }
}
