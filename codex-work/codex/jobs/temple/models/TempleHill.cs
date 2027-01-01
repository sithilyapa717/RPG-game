using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        const float F = .18f;
        static readonly int[] Both = { -1, 1 };
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static void Site(Place p,float a,float b,int color = Cream)
        {
            p.Size(a,b);
            p.K.Wall(0,(F-1.1f)/2,0,2*a,1.1f+F,2*b,color);
            p.Floor(0,0,a,b,F);
        }
        // A curtained way through to rooms the visitor never sees. The cloth hangs at the local origin, the public side is +z.
        static void Vestry(Place p,float x,float z,float turn,int cloth,int trim)
        {
            var k=p.K;
            if(Plain) return;
            using(k.In(V(x,F,z),turn))
            {
                k.Wall(0,1.15f,-1.46f,1.84f,2.3f,.12f,Soot);
                k.Wall(0,2.39f,-.7f,1.84f,.18f,1.64f,White);
                Mat(k,0,.024f,-.71f,1.6f,1.42f,Dark);
                foreach(int s in Both)
                {
                    k.Wall(.86f*s,1.15f,-.7f,.12f,2.3f,1.4f,White);
                    k.Wall(.81f*s,1.15f,.06f,.22f,2.3f,.12f,Oak);
                    k.Box(s*.338f,1.175f,s*.012f,.76f,2.25f,.085f,cloth);
                    for(int j=0;j<3;j++) Panel(k,s*(j+.21f)*.233f,1.175f,.078f,.05f,2.25f,trim);
                    Panel(k,s*.35f,.19f,.1f,.7f,.065f,Straw);
                }
                k.Box(0,2.42f,.085f,1.94f,.22f,.16f,Oak);
                p.Stand("door",0,-.7f,180);
            }
        }
        // Front-facing sheet and upward-facing inlay.
        static void Panel(Kit k,float x,float y,float z,float w,float h,int c)
        {
            var a=V(x-w/2,y-h/2,z); var b=V(x+w/2,y-h/2,z);
            k.Quad(a,b,b+Vector3.up*h,a+Vector3.up*h,c);
        }
        static void Mat(Kit k,float x,float y,float z,float w,float d,int c)
        {
            var a=V(x-w/2,y,z-d/2); var b=V(x+w/2,y,z-d/2);
            k.Quad(a,a+Vector3.forward*d,b+Vector3.forward*d,b,c);
        }
        static void Span(Kit k,Vector3 a,Vector3 b,float width,float depth,int c,bool solid=false)
        {
            k.Beam(a,b,width,c,depth);
            if(solid)
            {
                var m=(a+b)/2;
                k.Solid(m.x,m.y,m.z,width,depth,(b-a).magnitude,Quaternion.LookRotation(b-a,Vector3.up));
            }
        }
        // Two sloping boards. Local ridge runs from the door toward the back.
        static void Pitch(Kit k,float half,float length,float y,float peak,int wall=White,float over=.5f,bool truss=true)
        {
            foreach(int s in Both)
            {
                var e=V(s*(half+over),y-(peak-y)*over/half,0);
                var r=V(0,peak,0);
                Span(k,r,e,2*length+.8f,.28f,Slate,true);
                float z=length*s;
                var a=V(-half,y,z); var b=V(half,y,z); var t=V(0,peak,z);
                k.Tri(a,b,t,wall);
                k.Tri(t,b,a,wall);
                if(Plain)
                {
                    using(k.In(V(0,y,z),s>0?0:180))
                    {
                        Panel(k,0,0,.06f,2*half,.28f,Brown);
                        if(truss)
                        {
                            Panel(k,0,(peak-y)/2,.06f,.23f,peak-y,Brown);
                            Panel(k,0,(peak-y)*.46f,.06f,half*1.08f,.23f,Brown);
                        }
                    }
                    continue;
                }
                k.Box(e.x,e.y-.11f,0,.16f,.25f,2*length+.78f,Brown);
                k.Box(0,y-.056f,z,2*half+.04f,.24f,.29f,Brown);
                foreach(int u in Both)
                {
                    var d=V(0,-.09f,u*(length+.41f));
                    Span(k,r+d,e+d,.16f,.33f,Brown);
                }
                if(truss)
                {
                    k.Box(0,(peak+y)/2,z,.22f,peak-y,.28f,Brown);
                    k.Box(0,y+(peak-y)*.46f,z,half*1.08f,.2f,.23f,Brown);
                    foreach(int u in Both)
                        k.Beam(V(half*.7f*u,y,z),V(half*.23f*u,y+(peak-y)*.46f,z),.16f,Brown);
                }
            }
        }
        static void Lamp(Place p,float x,float y,float z,float mount)
        {
            if(Plain) return;
            var k=p.K;
            k.Box(x,(mount+y)/2,z,.052f,mount-y,.052f,Iron);
            k.Glow=true; k.Box(x,y,z,.3f,.45f,.3f,Lit); k.Glow=false;
            k.Box(x,y+.28f,z,.48f,.14f,.48f,Brass,null,.52f);
            k.Box(x,y-.265f,z,.38f,.09f,.38f,Iron);
            p.Lamp(x,y,z);
        }
        // Windows on a wall centred on the local X axis. Both faces are dressed.
        static void Pane(Kit k,float x,float y,float w,float h,float thick=.3f,bool awake=true,int frame=Brown,bool deep=true)
        {
            foreach(int s in Both)
            using(k.In(V(x,y,s*thick/2),s==1?0:180))
            {
                if(Plain && s<0) continue;
                if(!Plain) k.Box(0,0,.012f,w+.23f,h+.22f,.026f,frame);
                k.Glow=awake;
                Panel(k,0,0,.048f,w,h,Glass);
                k.Glow=false;
                if(Plain) continue;
                Panel(k,0,0,.071f,.075f,h,frame);
                Panel(k,0,h*.12f,.071f,w,.08f,frame);
                if(s==1 && deep)
                {
                    k.Box(0,-h/2-.09f,.068f,w+.45f,.18f,.28f,frame);
                    k.Box(0,h/2+.08f,.05f,w+.4f,.16f,.19f,frame);
                }
            }
        }
        static void Leaves(Kit k,float x,float w,float h,float thick=.3f,int c=Teal)
        {
            if(Plain)
            {
                foreach(int j in Both) Panel(k,x+j*(.75f*w+.09f),F+h/2,thick/2+.15f,w/2,h,Teal);
                return;
            }
            foreach(int s in Both)
            {
                float a=x+s*(.75f*w+.09f);
                k.Box(a,F+h/2,thick/2+.08f,w/2,h-.05f,.11f,c);
                k.Solid(a,F+h/2,thick/2+.08f,w/2,h-.05f,.11f);
                foreach(int u in Both)
                {
                    Panel(k,a+u*w/12,F+h/2,thick/2+.164f,.03f,h-.12f,Navy);
                    k.Box(a,F+h/2+u*h*.33f,thick/2+.159f,w*.45f,.09f,.05f,Iron);
                }
                k.Box(a+s*w*.17f,F+1.12f,thick/2+.2f,.13f,.2f,.13f,Gold);
                k.Box(x+s*(w/2+.08f),F+h/2,thick/2,.16f,h,.22f,Brown);
            }
            if(h<3) k.Box(x,F+h+.09f,thick/2,w+.5f,.22f,.3f,Brown);
        }
        static void Bench(Place p,float x,float z,float angle,float length,int n,string use="sit",bool back=true,float floor=F)
        {
            var k=p.K;
            using(k.In(V(x,floor,z),angle))
            {
                k.Box(0,.39f,0,length,.12f,.58f,Oak);
                foreach(int s in Both) k.Box(s*(length/2-.2f),.17f,0,.14f,.34f,.49f,Brown);
                if(back) k.Box(0,.63f,-.27f,length,.62f,.11f,Wood);
                k.Solid(0,back?.46f:.225f,0,length,back?.92f:.45f,.58f);
                for(int i=0;i<n;i++) p.Stand(use,(i+.5f-n/2f)*length/n,0,0);
            }
        }
        static void Table(Kit k,float x,float z,float w,float d,float h=.82f,float floor=F)
        {
            k.Box(x,floor+h-.07f,z,w,.14f,d,Oak);
            foreach(int s in Both) k.Box(x+s*(w/2-.22f),floor+(h-.14f)/2,z,.18f,h-.14f,d-.13f,Brown);
            k.Solid(x,floor+h/2,z,w,h,d);
        }
        // Run in local +z, with a landing at each end supplied by the room.
        static void Flight(Kit k,float x,float y,float z,float turn,int count,float w,float step,float rise)
        {
            using(k.In(V(x,y,z),turn))
            {
                float d=count*step,h=count*rise;
                for(int i=0;i<count;i++)
                {
                    Mat(k,0,(i+1)*rise,(i+.5f)*step,w,step,Oak);
                    using(k.In(V(0,(i+.5f)*rise,i*step),180)) Panel(k,0,0,0,w,rise,Brown);
                }
                Span(k,V(0,-.06f,0),V(0,h-.06f,d),w,.16f,Wood,true);
                foreach(int s in Both)
                {
                    float a=s*(w/2-.04f);
                    Span(k,V(a,1,0),V(a,h+1,d),.11f,.12f,Brown);
                    Span(k,V(a,.04f,0),V(a,h+.04f,d),.12f,.28f,Brown);
                    for(int i=0;i<=4;i++) k.Box(a,.52f+i*h/4,i*d/4,.1f,1,.1f,Brown);
                    k.Solid(a,.53f+h/2,d/2,.1f,.88f,Mathf.Sqrt(h*h+d*d),Quaternion.LookRotation(V(0,h,d)));
                }
            }
        }
        static void Rail(Kit k,float x,float y,float z,float w,float angle=0)
        {
            using(k.In(V(x,y,z),angle))
            {
                k.Box(0,1,0,w,.14f,.16f,Brown);
                k.Box(0,.25f,0,w,.12f,.11f,Brown);
                int n=Mathf.CeilToInt(w/.8f);
                for(int i=0;i<=n;i++) k.Box(-w/2+i*w/n,.48f,0,.1f,.98f,.1f,Wood);
                k.Solid(0,.52f,0,w,1.04f,.14f);
            }
        }
    }
}
