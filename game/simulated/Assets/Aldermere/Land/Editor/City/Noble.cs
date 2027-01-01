using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class NobleCourts
    {
        public static void NobleHouseA(Place p) => new Court(p,0).Build();
        public static void NobleHouseB(Place p) => new Court(p,1).Build();
        public static void NobleHouseC(Place p) => new Court(p,2).Build();

        private sealed partial class Court
        {
            readonly Place p;
            readonly Kit k;
            readonly bool A,B,C,far = Plain;
            readonly int roof, field, lime, trim;
            const float F=.39f, U=4.99f, E=9.25f;
            static readonly int[] pair={-1,1};
            internal Court(Place plot,int family)
            {
                p=plot; k=p.K;
                A=family==0; B=family==1; C=family==2;
                roof=A?Navy:B?Slate:Teal;
                field=A?Rust:B?Plum:Navy;
                lime=A?StoneLight:B?Plaster:Cream;
                trim=B?Dark:StonePale;
            }
            internal void Build()
            {
                p.Size(14,15);
                Shell();
                UpperShell();
                Skyline();
                Porch();
                Grounds();
                if(!far) Rooms();
            }
            void Face(float x,float y,float z,float w,float h,int col)
            {
                k.Quad(new V(x-w/2,y-h/2,z),new V(x+w/2,y-h/2,z),
                       new V(x+w/2,y+h/2,z),new V(x-w/2,y+h/2,z),col);
            }
            // A member let into rails or masonry has no exposed end grain.
            void Baluster(float x,float y,float z,float w,float h,float d,int col)
            {
                V a=new V(x-w/2,y-h/2,z+d/2),b=a+V.right*w,c=b-V.forward*d,e=c-V.right*w,u=V.up*h;
                k.Quad(a,b,b+u,a+u,col); k.Quad(b,c,c+u,b+u,col);
                k.Quad(c,e,e+u,c+u,col); k.Quad(e,a,a+u,e+u,col);
            }
            void Top(float x,float y,float z,float w,float d,int col)
            {
                k.Quad(new V(x-w/2,y,z-d/2),new V(x-w/2,y,z+d/2),
                       new V(x+w/2,y,z+d/2),new V(x+w/2,y,z-d/2),col);
            }
            void Base(float x,float z,float w,float d,float y,int col)
            {
                k.Wall(x,(y-1)/2,z,w,y+1,d,col);
                p.Floor(x,z,w/2,d/2,y);
            }
            void Lamp(float x,float y,float z)
            {
                k.Box(x,y+.35f,z,.07f,.07f,.62f,Iron);
                k.Box(x,y+.24f,z+.24f,.35f,.2f,.35f,Steel,null,.35f);
                k.Glow=true;
                k.Box(x,y,z+.24f,.27f,.35f,.27f,Lit);
                k.Glow=false;
                k.Box(x,y-.2f,z+.24f,.34f,.09f,.34f,Silver);
                p.Lamp(x,y,z+.24f);
            }
            // Three households sign their work with a blade, a cut jewel and a sail.
            void Arms(float x,float y,float z,float size)
            {
                using(k.In(new V(x,y,z),0,size))
                {
                    void Shield(float w,float d,int col)
                    {
                        Face(0,.21f*w,d,2*w,1.48f*w,col);
                        k.Tri(new V(-w,-.53f*w,d),new V(0,-1.39f*w,d),new V(w,-.53f*w,d),col);
                    }
                    Shield(1,0,Gold); Shield(.87f,.025f,field);
                    if(A)
                    {
                        k.Quad(new V(-.13f,-.42f,.05f),new V(.13f,-.42f,.05f),new V(.13f,.38f,.05f),new V(-.13f,.38f,.05f),White);
                        k.Tri(new V(-.13f,.38f,.05f),new V(.13f,.38f,.05f),new V(0,.68f,.05f),White);
                        Face(0,-.43f,.06f,.85f,.13f,Gold); Face(0,-.66f,.05f,.13f,.38f,Gold);
                    }
                    if(B)
                    {
                        k.Quad(new V(-.62f,0,.05f),new V(0,-.8f,.05f),new V(.62f,0,.05f),new V(0,.63f,.05f),Gold);
                        k.Tri(new V(0,-.55f,.075f),new V(.36f,0,.075f),new V(-.36f,0,.075f),Plum);
                    }
                    if(C)
                    {
                        k.Tri(new V(-.48f,-.2f,.05f),new V(.14f,-.2f,.05f),new V(.14f,.65f,.05f),White);
                        k.Tri(new V(.22f,-.2f,.05f),new V(.54f,-.2f,.05f),new V(.22f,.39f,.05f),Pale);
                        k.Quad(new V(-.64f,-.31f,.05f),new V(-.31f,-.63f,.05f),new V(.31f,-.63f,.05f),new V(.64f,-.31f,.05f),Gold);
                    }
                }
            }
            // Pointed transoms, cheap enough to repeat on the room side of the wall.
            void Bay(float x,float bottom,float z,float w,float h,int n=3,bool lit=true)
            {
                if(far)
                {
                    k.Glow=lit; Face(x,bottom+h/2,z+.02f,w,h,Glass); k.Glow=false;
                    return;
                }
                int casing=B?Dark:A?Cream:StonePale;
                Face(x,bottom+h*.44f,z+.021f,w+.25f,h*.88f+.2f,casing);
                for(int j=0;j<n;j++)
                {
                    float u=x+w*((j+.5f)/n-.5f), r=w/n*.5f;
                    void Pane(float a,float b,float d,int c)
                    {
                        float y=bottom+h*.86f;
                        Face(u,(bottom+y)/2,d,2*a,y-bottom,c);
                        k.Tri(new V(u-a,y,d),new V(u+a,y,d),new V(u,bottom+h+b,d),c);
                    }
                    Pane(r+.025f,.12f,z+.042f,casing);
                    k.Glow=lit; Pane(r-.055f,0,z+.064f,Glass); k.Glow=false;
                }
                Face(x,bottom+h*.6f,z+.087f,w,.085f,casing);
                Face(x,bottom-.09f,z+.13f,w+.42f,.17f,A?StonePale:StoneLight);
                Top(x,bottom-.005f,z+.065f,w+.42f,.13f,A?StonePale:StoneLight);
                foreach(int s in pair)using(k.In(new V(x+s*(w/2+.21f),bottom-.09f,z+.065f),90*s))
                    Face(0,0,0,.13f,.17f,StoneLight);
            }
            void Arch(float radius,float spring,float rise,float depth,int col)
            {
                float d=depth/2;
                V Curve(int j,float a,float z)
                {
                    float t=j/3f;
                    return new V((radius+a)*t,spring+(rise+a)*(1-.27f*Mathf.Abs(t)-.73f*t*t),z);
                }
                if(far) {k.Box(0,spring+rise*.75f,0,radius*2,rise*.5f,depth,col);return;}
                for(int j=-3;j<3;j++)
                {
                    V a=Curve(j,0,d),b=Curve(j+1,0,d),c=new V(a.x,spring+rise,d),e=new V(b.x,spring+rise,d),v=V.forward*depth;
                    k.Quad(a,b,e,c,col); k.Quad(c-v,e-v,b-v,a-v,col); k.Quad(a,a-v,b-v,b,StoneLight);
                    k.Quad(Curve(j,0,d+.021f),Curve(j+1,0,d+.021f),Curve(j+1,.18f,d+.021f),Curve(j,.18f,d+.021f),Cream);
                }
            }
            // Eaves are closed underneath so the same solid reads at street level and from the castle.
            void Hip(float x,float y,float z,float w,float d,float rise,float ridge,int col)
            {
                using(k.In(new V(x,y,z)))
                {
                    k.Box(0,-.1f,0,2*w,far?.31f:.21f,2*d,Dark);
                    foreach(int s in pair) using(k.In(V.zero,s==1?0:180))
                    {
                        V l=new V(-w,0,d),r=new V(w,0,d),t=new V(ridge,rise,0);
                        k.Quad(l,r,t,new V(-ridge,rise,0),col);
                        k.Tri(r,new V(w,0,-d),t,col);
                    }
                }
            }
            void Leaf(float x,float y,float z,float w,float h)
            {
                k.Box(x,y+h/2,z,w,h,.105f,Plum);
                if(far)return;
                foreach(int s in pair)
                    k.Box(x,y+h*(.5f+s*.32f),z+.061f,w*.93f,.105f,.05f,Iron);
                Face(x,y+h*.5f,z+.062f,w*.74f,h*.48f,field);
            }
            void Shell()
            {
                Base(0,-2.5f,21.2f,12.2f,F,Stone);
                if(far)
                {
                    k.Box(0,4.8f,-2.5f,21,8.86f,12,lime);
                    Face(0,1.9f,3.52f,2.7f,3.05f,Soot);
                    using(k.In(new V(5.5f,0,-8.53f),180)) Face(0,1.83f,0,1.9f,2.9f,Soot);
                }
                else
                {
                    using(k.In(new V(0,F,3.35f)))
                        {
                        k.Side(21,U-F,.3f,lime,new Gap(0,0,3.15f,2.7f));
                        using(k.In(V.up*(U-F)))
                        {
                            if(A)k.Side(21,E-U,.3f,lime);
                            else if(B)k.Side(21,E-U,.3f,lime,new Gap(0,0,3.7f,4.19f));
                            else k.Side(21,E-U,.3f,lime,new Gap(-4.64f,0,2.95f,1.83f),new Gap(-7.81f,0,3.28f,2.09f));
                        }
                    }
                    using(k.In(new V(0,F,-8.35f)))
                        k.Side(21,E-F,.3f,lime,new Gap(5.5f,0,2.9f,2));
                    foreach(int s in pair)
                    {
                        k.Wall(s*10.35f,(F+E)/2,-2.5f,.3f,E-F,11.4f,lime);
                        Leaf(s*2.01f,F,3.57f,1.3f,3.08f);
                        using(k.In(new V(5.5f,0,-8.57f),180)) Leaf(1.51f*s,F,0,.99f,2.86f);
                    }
                }
                foreach(int s in pair)
                {
                    bool front=s==1;
                    using(k.In(new V(0,0,-2.5f+6*s),front?0:180))
                    {
                        if(B && front)foreach(int t in pair)k.Box(6.5f*t,U-.17f,0,8.3f,.31f,.39f,trim);
                        else k.Box(0,U-.17f,0,21.3f,.31f,.39f,trim);
                        if(!far)
                        {
                            k.Box(0,E-.36f,0,21.4f,.26f,.42f,trim);
                            foreach(float x in new[]{-10.21f,-3.46f,3.46f,10.21f})
                            {
                                k.Box(x,4.71f,0,.44f,8.65f,.35f,trim);
                                k.Box(x,.77f,0,.69f,.76f,.55f,StoneLight);
                                k.Box(x,8.74f,0,.72f,.34f,.53f,StonePale);
                            }
                        }
                        for(int floor=0;floor<2;floor++)
                        {
                            float b=floor==0?1.32f:5.85f,h=floor==0?2.85f:2.62f;
                            void Lights(float x,float width=2.25f,int count=2)
                            {
                                Bay(x,b,0,width,h,count,floor==0 || front);
                                if(!far)using(k.In(new V(0,0,-.30f),180)) Bay(-x,b,0,width,h,count,floor==0 || front);
                            }
                            foreach(int side in pair)
                            {
                                if(front && C && side==-1)
                                {
                                    if(floor==0) Lights(-4.76f,1.67f);
                                    else if(!far) Leaf(-5.97f,U,.08f,.78f,2.89f);
                                    continue;
                                }
                                if(front && A && side==1)
                                {
                                    if(!far)using(k.In(new V(7.55f,floor==0?F:U,-.37f),180))
                                    {
                                        k.Box(0,1.43f,0,2.13f,2.86f,.15f,Dark);
                                        Leaf(0,0,.09f,1.83f,2.64f);
                                    }
                                    continue;
                                }
                                if(front && B) Lights(side*6.84f,5.32f,5);
                                else
                                {
                                    Lights(side*8.42f);
                                    if(front||floor==1||side==1) Lights(side*5.3f);
                                }
                            }
                            if(floor==1 && (!front || !B))
                            {
                                if(B) Lights(1.28f,2.16f,2);
                                else Lights(0,3.68f,4);
                            }
                            if(!front&&floor==0) Lights(-1.45f,1.95f);
                        }
                    }
                    using(k.In(new V(10.5f*s,0,-2.5f),90*s))
                    {
                        k.Box(0,U-.15f,0,12,.32f,.38f,trim);
                        for(int i=-1;i<=1;i++) for(int j=0;j<2;j++)
                        {
                            float x=i*3.85f, y=1.32f+j*4.54f;
                            if(j==1 && (B || s>0))
                            {
                                if(i==0)continue;
                                x=i*2.85f;
                            }
                            if(i==0&&j==0)
                            {
                                if(!far) Banner(0,4.35f,.18f,1.11f,2.97f);
                                continue;
                            }
                            Bay(x,y,0,2.48f,2.56f,3,j==0);
                            if(!far)using(k.In(new V(0,0,-.3f),180))Bay(-x,y,0,2.48f,2.56f,3,j==0);
                        }
                    }
                }
                if(!far) using(k.In(new V(5.5f,0,-8.6f),180))
                {
                    k.Box(0,3.44f,0,2.36f,.26f,.29f,Dark);
                    Lamp(-1.5f,2.55f,.13f);
                }
                Steps(5.5f,-8.6f,2.55f,180);
            }
            void Steps(float x,float z,float width,int turn)
            {
                using(k.In(new V(x,0,z),turn))
                {
                    if(!far)
                    {
                        for(int i=0;i<3;i++)
                            k.Box(0,(F-i*.13f-1)/2,.165f+.33f*i,width+.22f*i,1+F-i*.13f,.33f,StonePale);
                        var q=Quaternion.Euler(Mathf.Atan2(F,.99f)*Mathf.Rad2Deg,0,0);
                        k.Solid(0,F/2-.025f,.495f,width,.16f,1.07f,q);
                    }
                    else k.Box(0,.17f,.48f,width,.34f,1,StonePale);
                }
                p.Ramp(x,z+(turn==0?.495f:-.495f),width/2,.495f,turn==0?F:0,turn==0?0:F);
            }
        }
    }
}
