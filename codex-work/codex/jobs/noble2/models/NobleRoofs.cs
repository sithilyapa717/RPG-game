using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class NobleCourts
    {
        private sealed partial class Court
        {
            void Skyline()
            {
                using(k.In(new V(0,Lift,0))) Roofline();
                if(!B) Tower();
                if(C) using(k.In(new V(0,Lift,0))) Gable();
            }
            void Roofline()
            {
                Hip(0,E,-2.5f,11,6.52f,B?5.35f:4.55f,A?7:5.3f,roof);
                foreach(int s in pair)
                {
                    float x=s*8.92f;
                    k.Box(x,11,-2.75f,1.04f,4.5f,1.89f,StonePale);
                    foreach(int t in pair)
                    {
                        float z=-2.75f+t*.52f;
                        k.Box(x,13.97f,z,.75f,1.65f,.74f,A?StonePale:Brick);
                        k.Box(x,14.7f,z,.97f,.31f,.95f,Dark);
                        if(!far) k.Box(x,14.46f,z,.88f,.15f,.86f,Cream);
                    }
                    foreach(int j in new[]{-1,0,1})
                    {
                        if(s>0 && ((A&&j==1)||(C&&j!=0)||(B&&j==0)))continue;
                        using(k.In(new V(5.14f*j,9.42f,-2.5f+s*5.8f),s>0?0:180))
                        {
                            k.Box(0,.74f,-1.19f,1.68f,1.6f,2.38f,lime);
                            k.Tri(new V(-1.03f,1.54f,0),new V(1.03f,1.54f,0),new V(0,2.68f,0),lime);
                            Bay(0,.25f,0,.94f,1.1f,1,false);
                            foreach(int t in pair)
                            {
                                V a=new V(0,2.68f,-3.86f),b=new V(0,2.68f,.28f),c=new V(1.12f*t,1.44f,.28f);
                                if(t==1)k.Quad(a,b,c,c-V.forward*4.14f,roof);
                                else k.Quad(b,a,c-V.forward*3.28f,c,roof);
                                if(!far)
                                {
                                    if(t==1)k.Quad(b,a,c-V.forward*4.14f,c,Dark);
                                    else k.Quad(a,b,c,c-V.forward*4.14f,Dark);
                                    k.Beam(b,c,.16f,Dark);
                                    k.Beam(c,c-V.forward*3.42f,.12f,Dark);
                                }
                            }
                        }
                    }
                }
                if(B)
                {
                    k.Tube(0,14.05f,-2.5f,1.46f,2.36f,Dark,8);
                    k.Glow=true; k.Tube(0,15.74f,-2.5f,1.29f,1.17f,Glass,8); k.Glow=false;
                    k.Tube(0,17,-2.5f,1.83f,1.56f,roof,8,0);
                    if(!far)
                    {
                        k.Tube(0,15.23f,-2.5f,1.67f,.24f,Gold,8);
                        k.Tube(0,14.93f,-2.5f,1.55f,.37f,StonePale,8);
                    }
                    if(!far) for(int j=0;j<8;j++) using(k.In(new V(0,0,-2.5f),45*j))
                        k.Box(0,15.7f,1.3f,.16f,1.19f,.2f,Gold);
                    k.Tube(0,17.94f,-2.5f,.13f,.68f,Gold,6,0);
                }

            }
            void Tower()
            {
                float x=A?7.55f:-7.81f,z=A?5.68f:5.21f,r=A?2.68f:2.04f,h=A?10.93f+Lift:13.46f;
                using(k.In(new V(x,0,z),18))
                {
                    if(C&&!far)
                    {
                        // A seven-sided bow opens into the upper library.
                        k.Tube(0,1.91f,0,r,5.82f,Plaster,10);
                        k.Tube(0,11.19f,0,r,4.54f,Plaster,10);
                        k.Solid(0,U-.14f,0,2.22f,.28f,3.68f,Quaternion.Euler(0,-18,0));
                        k.Solid(0,U-.14f,0,3.54f,.28f,2.32f,Quaternion.Euler(0,-18,0));
                        for(int j=-3;j<=3;j++)using(k.In(V.zero,36*j-18))
                        {
                            k.Wall(0,6.94f,1.82f,1.29f,4.08f,.24f,Plaster);
                            if(Mathf.Abs(j)<3)using(k.In(new V(0,0,1.7f),180))Bay(0,5.89f,0,.65f,2.3f,1);
                        }
                        using(k.In(V.zero,-18))
                        {
                            k.Wall(0,U-.12f,-1.72f,2.34f,.24f,.61f,Oak);
                            foreach(int s in pair)k.Wall(s*1.14f,6.93f,-1.7f,.22f,4.06f,.69f,Plaster);
                        }
                    }
                    else k.Tube(0,(h-1)/2,0,r,h+1,A?StoneLight:Plaster,10);
                    if(!far)foreach(int s in new[]{0,45,90,135}) k.Solid(0,A?h/2:2.3f,0,r*1.89f,A?h:4.6f,r*.76f,Quaternion.Euler(0,s,0));
                    k.Tube(0,U-.24f,0,r+.18f,.42f,trim,10);
                    k.Tube(0,h-.25f,0,r+.18f,.43f,trim,10);
                    if(C&&!far) k.Tube(0,U-.045f,0,r-.14f,.09f,Oak,10);
                    k.Tube(0,h+(A?1.64f:2.5f),0,r+.45f,A?3.28f:5,roof,10,0);
                    for(int i=-2;i<=2;i++) using(k.In(V.zero,36*i-18))
                    {
                        float d=r*.95106f;
                        if(A)
                        {
                            
                            Face(0,7.27f,d+.02f,.33f,1.49f,Soot);
                            if(!far)
                            {
                                k.Box(0,10.19f+Lift,d,.43f,.61f,.29f,StonePale,null,1.33f);
                                Face(0,10.98f,d+.022f,.33f,1.42f,Soot);
                                if(i==0) Banner(0,9.85f+Lift,d+.25f,1.46f,5.67f);
                            }
                        }
                        else
                        {
                            Bay(0,1.56f,d,.65f,2.3f,1);
                            Bay(0,5.89f,d,.65f,2.3f,1);
                            Bay(0,10.18f,d,.78f,2.31f,1);
                        }
                    }
                    if(C)k.Tube(0,9.37f,0,r+.13f,.34f,Navy,10);
                }
                if(A)
                {
                    k.Wall(x,1.85f,5.95f,5.44f,5.7f,4.92f,StoneLight);
                    k.Box(x,4.75f,5.95f,5.79f,.41f,5.15f,StonePale);
                    if(!far)
                    {
                        k.Box(x,.43f,5.95f,5.69f,.86f,5.08f,Stone);
                        foreach(int t in pair)
                        {
                            Bay(x+t*1.14f,1.39f,8.41f,1.15f,2.48f,1);
                            using(k.In(new V(x+t*2.72f,0,5.95f),90*t))
                            {
                                Bay(0,1.39f,0,1.61f,2.51f,2);
                                foreach(int j in pair)k.Box(2.24f*j,2.6f,0,.36f,3.53f,.24f,StonePale);
                            }
                        }
                    }
                    k.Box(x,15.07f+Lift,z,far?.3f:.105f,2.22f,far?.3f:.105f,Brass);
                    k.Ball(x,16.21f+Lift,z,.29f,.29f,.29f,Gold,6,3);
                    V a=new V(x,15.1f+Lift,z),b=a+V.up*.95f,d=V.right*2.85f;
                    V notch=(a+b)*.5f+d*.68f;
                    k.Tri(a,a+d,notch,Rust); k.Tri(a,notch,b,Rust); k.Tri(b,notch,b+d,Rust);
                    k.Tri(notch,a+d,a,Rust); k.Tri(b,notch,a,Rust); k.Tri(b+d,notch,b,Rust);
                }
                else k.Tube(x,18.42f,z,.19f,.91f,Gold,6,0);
            }
            void Banner(float x,float top,float z,float width,float h)
            {
                k.Box(x,top,z-.12f,width+.28f,.11f,.36f,Gold);
                Face(x,top-.42f*h,z,width,.84f*h,field);
                foreach(int s in pair)
                {
                    V a=new V(x,top-.84f*h,z),b=a+V.right*(s*width/2),c=b-V.up*.16f*h;
                    if(s==1) k.Tri(a,c,b,field); else k.Tri(a,b,c,field);
                }
                Arms(x,top-h*.33f,z+.02f,width*.42f);
            }
            void Gable()
            {
                using(k.In(new V(7.08f,0,3.61f)))
                {
                    for(int i=-3;i<=3;i++)
                    {
                        float h=5.82f-1.33f*Mathf.Abs(i);
                        k.Box(i,9+h/2,0,1,h,.49f,Cream);
                        k.Box(i,9+h,0,1.08f,.21f,.64f,Navy);
                    }
                    foreach(int t in pair)
                    {
                        V a=new V(0,14.06f,.01f),b=a-V.forward*5.8f,c=new V(3.41f*t,9.18f,0);
                        if(t==1)k.Quad(b,a,c,c-V.forward*5.8f,roof);
                        else k.Quad(a,b,c-V.forward*5.8f,c,roof);
                    }
                    k.Tri(new V(3.41f,9.18f,-5.8f),new V(-3.41f,9.18f,-5.8f),new V(0,14.06f,-5.79f),Cream);
                    k.Box(0,10.76f,.28f,1.81f,2.45f,.12f,Teal);
                    k.Box(0,12.48f,1.16f,.32f,.36f,2.81f,Dark);
                    if(far)return;
                    k.Beam(new V(0,11.75f,.26f),new V(0,12.4f,1.86f),.18f,Dark);
                    k.Box(0,11.68f,2.39f,.055f,1.57f,.055f,Iron);
                    k.Tube(0,12.39f,2.39f,.26f,.46f,Brass,8,-1,Quaternion.Euler(0,0,90));
                    k.Box(0,10.88f,2.39f,.3f,.14f,.15f,Steel);
                    foreach(int s in pair) Face(0,10.74f+s*.8f,.37f,1.76f,.14f,Dark);
                    Bay(0,13.11f,.26f,.6f,1.01f,1,false);
                }
            }
            void Porch()
            {
                Base(0,4.64f,5.42f,2.08f,F,StonePale);
                Steps(0,5.68f,4.62f,0);
                foreach(int s in pair)
                {
                    float x=s*2.26f;
                    k.Wall(x,2.52f,5.31f,.49f,4.28f,.5f,trim);
                    if(far)continue;
                    k.Box(x,.69f,5.31f,.77f,.61f,.77f,StoneLight);
                    k.Box(x,3.36f,5.31f,.69f,.24f,.67f,StonePale);
                    k.Box(x,4.52f,4.4f,.52f,.38f,2.19f,trim);
                    Lamp(x,2.55f,5.59f);
                }
                using(k.In(new V(0,0,5.31f)))Arch(2.03f,3.37f,1.09f,.48f,trim);
                k.Box(0,4.64f,4.5f,5.37f,.38f,2.43f,trim);
                if(B)
                {
                    k.Wall(0,6.97f,5.37f,4.92f,4.2f,.28f,Plaster);
                    k.Wall(0,4.87f,4.305f,4.92f,.24f,2.15f,Oak);
                    if(!far)k.Box(0,U+.021f,3.35f,4.18f,.053f,.36f,Wood);
                    k.Wall(0,8.95f,4.28f,4.92f,.25f,2.2f,Dark);
                    foreach(int s in pair) k.Wall(s*2.32f,6.97f,4.32f,.28f,4.2f,2.01f,Plaster);
                    if(!far)using(k.In(new V(0,0,5.23f),180))Bay(0,5.81f,0,3.96f,2.81f,4);
                    Bay(0,5.81f,5.52f,3.96f,2.81f,4);
                    // Half hip ends on the outside face. A full hip would pierce the upper landing.
                    V a=new V(-2.96f,9.2f,5.98f),b=new V(2.96f,9.2f,5.98f);
                    V l=new V(-1.5f,11.61f,3.45f),r=new V(1.5f,11.61f,3.45f);
                    k.Box(0,9.13f,4.74f,5.92f,.19f,2.48f,Dark);
                    k.Quad(a,b,r,l,roof);
                    k.Tri(b,new V(2.96f,9.2f,3.45f),r,roof);
                    k.Tri(new V(-2.96f,9.2f,3.45f),a,l,roof);
                    if(!far)foreach(int s in pair)using(k.In(new V(2.46f*s,0,4.53f),s*90))Bay(0,5.81f,0,1.2f,2.81f,1);
                }
                if(A)
                {
                    Hip(0,5.01f,4.65f,2.86f,1.53f,1.43f,1.19f,roof);
                    using(k.In(new V(-6.7f,0,5.31f)))
                    {
                        for(int i=-1;i<=1;i++)k.Wall(i*3.46f,2.1f,0,.49f,6.2f,.57f,StonePale);
                        foreach(int s in pair)using(k.In(new V(s*1.73f,0,0)))Arch(1.5f,3.28f,1.06f,.48f,StonePale);
                        k.Box(0,4.53f,-.76f,7.6f,.41f,2.31f,StonePale);
                        Hip(0,4.91f,-.72f,4.1f,1.49f,1.37f,2.9f,Navy);
                    }
                }
                if(C)
                {
                    foreach(float x in new[]{-5.41f,5.46f,8.11f,10.26f})
                        k.Wall(x,3.91f,5.31f,.32f,9.82f,.37f,Navy);
                    foreach(int s in pair)k.Box(s*2.26f,6.92f,5.31f,.34f,4.31f,.38f,Navy);
                    k.Box(2.42f,4.78f,4.51f,16.12f,.35f,2.29f,Teal);
                    k.Box(2.42f,8.95f,4.49f,16.65f,.31f,2.54f,Navy);
                    k.Box(2.42f,9.24f,4.49f,16.65f,.21f,2.57f,Teal,Quaternion.Euler(9,0,0));
                    if(!far)
                    {
                        k.Solid(2.42f,4.83f,4.51f,16.12f,.32f,2.29f);
                        Rail(2.42f,5.38f,16,U);
                        foreach(float x in new[]{-5.41f,-2.26f,2.26f,5.46f,8.11f,10.26f})
                            k.Box(x,6.03f,5.31f,.49f,.19f,.51f,StonePale);
                        foreach(int s in pair)using(k.In(new V(2.42f+s*7.85f,0,4.39f),90)) Rail(0,0,2,U);
                    }
                }
                if(!far)
                {
                    k.Box(0,4.72f,5.75f,.45f,.34f,A?1.06f:.38f,Dark);
                    Arms(0,4.75f,A?6.29f:5.96f,.81f);
                }
            }
        }
    }
}

