using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        // Build in ridge coordinates. Only the fore and aft edges can overhang.
        static void Roof(Place p,float h,float rise,int tile=Tile,bool across=false,float jet=0,int wall=Plaster,float hip=0,bool load=false,float over=.43f)
        {
            var k=p.K; float u=across?p.Hz+jet/2:p.Hx, d=across?p.Hx:p.Hz+jet/2;
            float w=across?u+over:u, l=across?d:d+over, toe=h-(w-u)*rise/u;
            using(k.In(V(0,0,jet/2),across?90:0))
            {
                var up=V(0,.32f,0);
                foreach(int s in S)
                {
                    var a=V(0,h+rise,hip-l);var b=V(0,h+rise,l-hip);
                    var c=V(w*s,toe,l);var e=V(w*s,toe,-l);
                    if(s<0){(a,b)=(b,a);(c,e)=(e,c);}
                    k.Quad(a+up,b+up,c+up,e+up,tile); k.Quad(e,c,b,a,Timber);
                    k.Quad(c,e,e+up,c+up,tile);
                    if(hip>0)
                    {
                        var left=V(-s*w,toe,s*l);var right=V(s*w,toe,s*l);
                        k.Tri(left+up,right+up,b+up,tile); k.Tri(left,b,right,Timber);
                        k.Quad(left,right,right+up,left+up,tile);
                        continue;
                    }
                    k.Quad(b,c,c+up,b+up,tile); k.Quad(e,a,a+up,e+up,tile);
                    using(k.In(V(0,h,s*d),s>0?0:180))
                    {
                        k.Tri(V(-u,0,0),V(u,0,0),V(0,rise,0),wall);
                        if(!Plain)k.Tri(V(0,rise,0),V(u,0,0),V(-u,0,0),wall);
                        if(across)continue;
                        Bat(k,0,.01f,0,2*u,.24f);
                        float high=load?2.95f:rise*.44f;
                        float span=u*(1-high/rise);
                        Bat(k,0,high,0,span*2,.19f);
                        foreach(int t in S)
                        {
                            if(!Plain)k.Beam(V(t*(u-.1f),0,.06f),V(0,rise-.1f,.06f),.18f,Timber);
                            Stripe(k,t*(u-.24f),.08f,t*span*.48f,high,.05f,.16f,Timber);
                            Bat(k,t*span*.48f,high/2,0,.17f,high);
                        }
                        Bat(k,0,(rise+high)/2,0,.17f,rise-high-.16f);
                        if(load)Hatch(k,0,.19f,0,2.36f,2.46f);
                        else Hatch(k,0,high*.26f,0,.83f,high*.6f);
                    }
                }
                if(!Plain) k.Box(0,h+rise+.27f,0,.24f,.23f,(l-hip)*2,tile);
            }
        }
        static void Monitor(Kit k,float x,float y,float z,float width,float depth,int colour,bool glass=false)
        {
            k.Box(x,y-.21f,z,width,1.62f,depth,glass?Glass:Soot);
            k.Box(x,y+.65f,z,width+.39f,.19f,depth+.38f,colour);
            if(Plain)return;
            foreach(int s in S)
            {
                for(int i=-2;i<=2;i++)k.Box(x+i*(width-.14f)/4,y-.16f,z+s*depth/2,.15f,1.54f,.16f,Timber);
                for(int j=0;j<(glass?1:3);j++)k.Box(x,y+.32f-j*.24f,z+s*(depth/2+.07f),width,.096f,.18f,Wood,Q(18*s));
            }
        }
        static void Stack(Kit k,float x,float z,float low,float top,float size)
        {
            k.Wall(x,(low+top)/2,z,size,top-low,size,Brick);
            k.Box(x,top,z,size+.24f,.23f,size+.24f,StonePale);
            Mat(k,x,top+.13f,z,size*.71f,size*.71f,Soot);
            if(!Plain)k.Box(x,top-.26f,z,size+.11f,.16f,size+.11f,Rust);
        }
        static void Hoist(Kit k,float x,float y,float z)
        {
            k.Box(x,y,z+.38f,.28f,.3f,1.58f,Timber);
            k.Beam(V(x,y+1, z-.05f),V(x,y+.08f,z+.94f),.18f,Timber);
            if(Plain)return;
            k.Tube(x,y-.19f,z+.99f,.21f,.26f,Iron,8,-1,Q(0,0,90));
            k.Box(x,y-1.13f,z+1.11f,.062f,2,.062f,Straw);
            k.Box(x,y-2.13f,z+1.11f,1.24f,.12f,.13f,Iron);
        }
        static void Awning(Kit k,float x,float y,float z,float w,int c)
        {
            k.Box(x,y,z+.5f,w,.16f,1.32f,c,Q(25));
            foreach(int s in S) k.Beam(V(x+s*(w/2-.18f),y-.95f,z-.03f),V(x+s*(w/2-.18f),y-.21f,z+.94f),.14f,Timber);
        }
        static void Front(Place p,float h,int c,params Gap[] gaps)
        {
            var k=p.K;float w=p.Hx,d=p.Hz;
            if(Plain)return;
            using(k.In(V(0,0,d-.12f)))k.Side(2*w-.48f,h,.24f,c,gaps);
            foreach(int s in S) Bat(k,s*(w-.15f),h/2,d,.27f,h);
            Bat(k,0,h-.12f,d,w*2,.24f);
        }
        // Clear lower lights above the sill. The upper lights alone use opaque glass.
        static void Lights(Kit k,float x,float z,float w,float sill,float h,int n)
        {
            k.Solid(x,sill+h/2,z-.12f,w,h,.15f);
            if(Plain){Face(k,x,sill+h/2,z+.04f,w,h,Glass);return;}
            k.Glow=true;k.Box(x,sill+h-.41f,z-.08f,w,.82f,.07f,Glass);k.Glow=false;
            for(int i=0;i<=n;i++)k.Box(x-w/2+w*i/n,sill+h/2,z,.095f,h,.19f,Timber);
            foreach(float y in new[]{sill,sill+h-.82f,sill+h})k.Box(x,y,z,w+.27f,.14f,.32f,Timber);
        }
    }
}
