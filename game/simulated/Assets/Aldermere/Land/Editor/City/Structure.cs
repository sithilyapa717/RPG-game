using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        static readonly int[] S = {-1,1};
        static Vector3 V(float x,float y,float z) => new Vector3(x,y,z);
        static Quaternion Q(float a=0,float b=0,float c=0) => Quaternion.Euler(a,b,c);
        internal static void Face(Kit k,float x,float y,float z,float w,float h,int c)
        {
            k.Quad(V(x-w/2,y-h/2,z),V(x+w/2,y-h/2,z),V(x+w/2,y+h/2,z),V(x-w/2,y+h/2,z),c);
        }
        internal static void Mat(Kit k,float x,float y,float z,float w,float d,int c)
        {
            k.Quad(V(x-w/2,y,z-d/2),V(x-w/2,y,z+d/2),V(x+w/2,y,z+d/2),V(x+w/2,y,z-d/2),c);
        }
        internal static void Stripe(Kit k,float x,float y,float u,float v,float z,float w,int c)
        {
            var a=V(x,y,z); var b=V(u,v,z); var t=V(y-v,u-x,0).normalized*w/2;
            k.Quad(a-t,b-t,b+t,a+t,c);
        }
        // The workshop floor is local zero for all joinery and furnishings.
        static System.IDisposable Base(Place p,float w,float d,int floor=Oak)
        {
            p.Size(w,d); p.Floor(0,0,w,d,.2f);
            var k=p.K;
            k.Wall(0,-.4f,0,2*w,1.2f,2*d,Stone);
            if(!Plain) Mat(k,0,.222f,0,2*w-.35f,2*d-.36f,floor);
            return k.In(V(0,.2f,0));
        }
        static void Walls(Place p,float h,int c=Plaster,float back=99,float front=0,bool lights=true)
        {
            float w=p.Hx,d=p.Hz;
            var k=p.K;
            if(Plain)
            {
                k.Box(0,h/2,front/2,2*w,h,2*d+front,c);
                if(back!=99)using(k.In(V(0,0,-d),180))Face(k,-back,1.4f,.04f,2,2.8f,Dark);
                return;
            }
            foreach(int s in S) k.Wall(s*(w-.12f),h/2,front/2,.24f,h,2*d+front,c);
            bool gate=back!=99;
            using(k.In(V(0,0,-d+.12f))) k.Side(2*w-.48f,h,.24f,c,gate?new[]{new Gap(back,0,2.8f,2)}:new Gap[0]);
            using(k.In(V(0,0,-d),180))
            {
                if(gate) Entry(k,-back,0,2,2.8f,Oak);
                for(int i=-2;i<=2;i++)
                {
                    float x=i*(w-.18f)/2;
                    if(!gate||Abs(x+back)>1.2f) Bat(k,x,h/2,0,.2f,h);
                }
                Bat(k,0,h-.16f,0,2*w,.3f);
                foreach(int s in S)
                {
                    float x=s*w*.68f;
                    if(!lights||gate&&Abs(x+back)<2.8f) continue;
                    Window(k,x,1.3f,0,.77f,1.32f,2,false);
                }
            }
            if(Plain)return;
            for(int i=-1;i<=1;i++)
            {
                float z=i*d*.57f;
                k.Box(.78f,h-.36f,z,2*w-1.88f,.26f,.26f,Timber);
                k.Box(w-.29f,h/2,z,.19f,h,.23f,Timber);
                k.Beam(V(w-.3f,h-1.17f,z),V(w-1.21f,h-.34f,z),.16f,Timber);
            }
        }
        static void Bat(Kit k,float x,float y,float z,float w,float h,int c=Timber)
        {
            if(Plain)Face(k,x,y,z+.03f,w,h,c);
            else k.Box(x,y,z+.055f,w,h,.15f,c);
        }
        internal static void Window(Kit k,float x,float sill,float z,float w,float h,int n=1,bool glow=true)
        {
            float span=n*(w+.15f);
            if(!Plain)Face(k,x,sill+h/2,z+.025f,span+.03f,h+.15f,Timber);
            for(int i=0;i<n;i++)
            {
                float a=x+(i-(n-1)*.5f)*(w+.15f);
                k.Glow=glow;Face(k,a,sill+h/2,z+.05f,w,h,Glass);k.Glow=false;
                if(Plain)continue;
                Face(k,a,sill+h/2,z+.074f,.064f,h,Timber);
                Face(k,a,sill+h*.55f,z+.076f,w,.075f,Timber);
            }
            if(Plain)return;
            k.Box(x,sill-.07f,z+.09f,span+.24f,.14f,.21f,Timber);
            Bat(k,x,sill+h+.075f,z,span+.2f,.15f);
        }
        static void Entry(Kit k,float x,float z,float w,float h,int c,bool split=false)
        {
            if(Plain){ Face(k,x,h/2,z+.04f,w,h,Soot);return; }
            k.Box(x,h+.13f,z,w+.57f,.26f,.42f,Timber);
            foreach(int s in S)
            {
                k.Box(x+s*(w/2+.095f),h/2,z,.19f,h,.35f,Timber);
                float a=x+s*(w*.75f+.14f);
                k.Wall(a,h/2,z+.21f,w/2,h-.04f,.085f,c);
                foreach(float y in new[]{.32f,h-.3f})Face(k,a,y,z+.274f,w*.46f,.1f,Iron);
                if(split)Face(k,a,1.17f,z+.274f,w/2,.06f,Dark);
                k.Box(a+s*(w/4-.16f),1,z+.29f,.12f,.18f,.08f,Brass);
            }
        }
        // Stack full floors over the public room. Stairs rise toward the yard.
        static void Upper(Place p,float y,float h,float jet,int bays,int c=Plaster,bool loft=false,bool second=false)
        {
            var k=p.K;float w=p.Hx,d=p.Hz;
            if(!Plain)Flight(p,second?y-3.2f:0,second?3.2f:y,jet);
            foreach(int s in S)
            {
                k.Wall(s*(w-.12f),y+h/2,jet/2,.24f,h,2*d+jet,c);
                using(k.In(V(0,y,s>0?d+jet:-d),s>0?0:180))
                {
                    k.Wall(0,h/2,-.12f,2*w-.48f,h,.24f,c);
                    Bat(k,0,.03f,0,w*2,.32f);
                    Bat(k,0,h-.12f,0,w*2,.24f);
                    float span=(2*w-.32f)/bays;
                    for(int i=0;i<=bays;i++)
                    {
                        float x=(i-bays*.5f)*span;
                        Bat(k,x,h/2,0,.22f,h-.2f);
                        if(s>0&&jet>0&&!second&&!Plain)
                        {
                            k.Box(x,-.28f,-jet/2,.29f,.24f,jet+.37f,Timber);
                            k.Beam(V(x,-1,-jet-.02f),V(x,-.3f,.04f),.2f,Timber);
                        }
                        if(i==bays)continue;
                        x+=span/2;
                        if(loft&&Abs(x)<.1f){ Hatch(k,0,.2f,0,2.25f,2.4f); continue; }
                        int n=span>3.8f?3:span>2.7f?2:1;
                        Window(k,x,1,0,.82f,1.46f,n,!loft&&s>0);
                        if(Plain)continue;
                        foreach(int t in S)Stripe(k,x-t*span*.43f,.17f,x+t*span*.43f,.9f,.036f,.115f,Timber);
                    }
                    if(!Plain)using(k.In(V(0,0,-.24f),180))
                        for(int i=0;i<bays;i++)
                        {
                            float a=(i-(bays-1)*.5f)*span;
                            if(!loft||Abs(a)>.1f)Window(k,a,1,0,.8f,1.45f,span>2.7f?2:1,false);
                        }
                }
            }
            if(!Plain) k.Wall(0,y+h-.075f,jet/2,2*w-.49f,.15f,2*d+jet-.48f,Timber);
        }
        static void Flight(Place p,float low,float rise,float jet)
        {
            Stair(p.K,p.Hx,p.Hz,low,rise,jet);
        }
        static void Stair(Kit k,float w,float d,float low,float rise,float jet)
        {
            int n=CeilToInt(rise/.2f);
            float run=n*.27f, top=low+rise, x=-w+.94f, b=-d+1.94f, f=b+run;
            float edge=-w+1.68f;
            k.Wall(.74f,top-.1f,jet/2,2*w-1.88f,.2f,2*d+jet-.4f,Oak);
            foreach(int s in S)
            {
                float a=s<0?-d+.2f:f, end=s<0?b:d+jet-.2f;
                k.Wall(x,top-.1f,(a+end)/2,1.48f,.2f,end-a,Oak);
            }
            for(int i=0;i<n;i++)
            {
                float z=f-i*.27f, y=low+(i+1)*rise/n;
                Mat(k,x,y,z-.135f,1.38f,.27f,Plank);
                Face(k,x,y-rise/n/2,z,1.38f,rise/n,Wood);
            }
            float angle=Atan2(rise,run)*Rad2Deg;
            k.Wall(x,low+rise/2-.055f,(b+f)/2,1.38f,.16f,Sqrt(run*run+rise*rise),Timber,Q(angle));
            foreach(float height in new[]{.07f,1.02f})
            {
                k.Beam(V(x+.66f,low+height,f),V(x+.66f,top+height,b),.115f,Timber);
                k.Box(edge,top+height,(b+f)/2,.1f,.11f,run,Timber);
                k.Box(x,top+height,f,1.44f,.11f,.12f,Timber);
            }
            for(int i=0;i<=4;i++)
            {
                float z=b+run*i/4;
                k.Box(edge,top+.53f,z,.115f,1.08f,.115f,Timber);
                k.Box(x+.66f,top+.51f-rise*i/4,z,.112f,1.1f,.112f,Wood);
            }
            k.Solid(edge,top+.55f,(b+f)/2,.12f,1.1f,run);
            k.Solid(x,top+.55f,f,1.44f,1,.12f);
            k.Solid(x+.66f,low+rise/2+.53f,(b+f)/2,.1f,.9f,Sqrt(run*run+rise*rise),Q(angle));
        }
        static void Hatch(Kit k,float x,float y,float z,float w,float h)
        {
            Bat(k,x,y+h/2,z,w+.28f,h+.24f);
            Face(k,x,y+h/2,z+.145f,w,h,Oak);
            if(Plain)return;
            Face(k,x,y+h/2,z+.162f,.045f,h,Dark);
            foreach(int s in S)foreach(float v in new[]{.22f,h-.22f})
                Face(k,x+s*w*.36f,y+v,z+.163f,w*.32f,.1f,Iron);
        }
        internal static void Curtain(Place p,float x,float z,float turn=0)
        {
            var k=p.K;
            using(k.In(V(x,0,z),turn))
            {
                p.Stand("door",0,-.7f,180);
                foreach(int s in S)
                {
                    k.Wall(s*.89f,1.24f,-.74f,.18f,2.48f,1.68f,Dark);
                    k.Wall(s*.84f,1.15f,0,.28f,2.3f,.2f,Timber);
                    k.Box(s*.35f,1.185f,.045f,.704f,2.27f,.095f,s>0?Plum:Rust);
                }
                k.Wall(0,1.2f,-1.49f,1.6f,2.4f,.18f,Soot);
                k.Wall(0,2.39f,-.73f,1.98f,.18f,1.7f,Timber);
            }
        }
        internal static void Lamp(Place p,float x,float z,float ceiling,float y=2.87f)
        {
            var k=p.K;p.Lamp(x,y,z);
            k.Box(x,(ceiling+y+.2f)/2,z,.055f,ceiling-y-.17f,.055f,Iron);
            k.Glow=true;k.Box(x,y,z,.3f,.46f,.3f,Lit);k.Glow=false;
            k.Box(x,y+.28f,z,.44f,.14f,.44f,Iron,null,.58f);
            k.Box(x,y-.26f,z,.37f,.09f,.37f,Iron);
        }
    }
}
