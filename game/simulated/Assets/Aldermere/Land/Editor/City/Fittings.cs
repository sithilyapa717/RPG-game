using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        internal static void Table(Kit k,float x,float z,float w,float d,float h=.93f,int c=Plank)
        {
            k.Box(x,h-.08f,z,w,.16f,d,c);
            foreach(int s in S)k.Box(x+s*(w/2-.17f),(h-.16f)/2,z,.18f,h-.16f,d*.8f,Wood);
            k.Solid(x,h/2,z,w,h,d);
        }
        internal static void Counter(Kit k,float x,float z,float w,float d=.86f)
        {
            k.Wall(x,.5f,z,w-.1f,1,d-.09f,Wood);
            k.Box(x,1.04f,z,w,.13f,d,Plank);
            foreach(int s in S) k.Box(x,.21f,z+s*(d/2-.04f),w,.14f,.14f,Timber);
        }
        internal static void Seats(Place p,float x,float z,int n,float turn=0)
        {
            using(p.K.In(V(x,0,z),turn))
            {
                Table(p.K,0,0,n*.94f,.53f,.45f);
                for(int i=0;i<n;i++) p.Stand("sit",(i-(n-1)*.5f)*.94f,0,0);
            }
        }
        internal static void Rack(Kit k,float x,float z,float w,int rows,System.Action<int,float> stock,float gap=.62f)
        {
            using(k.In(V(x,0,z)))
            {
                float h=rows*gap+.12f;
                foreach(int s in S)k.Box(s*(w/2-.05f),h/2,0,.11f,h,.55f,Timber);
                for(int i=0;i<rows;i++)
                {
                    float y=.38f+i*gap;
                    k.Box(0,y-.055f,0,w,.11f,.56f,Wood);
                    stock(i,y);
                }
                k.Solid(0,h/2,0,w,h,.55f);
            }
        }
        internal static void Sack(Kit k,float x,float z,float y=0)
        {
            k.Tube(x,y+.36f,z,.37f,.72f,Sand,6,.29f);
            k.Tube(x,y+.78f,z,.13f,.16f,Straw,5,.19f);
            k.Solid(x,y+.37f,z,.65f,.74f,.65f);
        }
        internal static void Pen(Kit k,float x,float y,float z)
        {
            Mat(k,x,y+.023f,z,.52f,.36f,White);
            for(int i=-1;i<=1;i++)Mat(k,x-.04f,y+.027f,z+i*.075f,.29f,.023f,Timber);
            k.Tube(x+.42f,y+.09f,z,.11f,.18f,Navy,6);
            k.Beam(V(x+.42f,y+.1f,z),V(x+.65f,y+.53f,z),.043f,Cream);
        }
        internal static void Scales(Kit k,float x,float y,float z)
        {
            k.Box(x,y+.46f,z,.105f,.93f,.1f,Timber);
            k.Box(x,y+.84f,z,1.36f,.075f,.08f,Brass);
            foreach(int s in S)
            {
                k.Tube(x+s*.6f,y+.21f,z,.18f,.12f,Gold,7,.29f);
                foreach(int t in S)k.Beam(V(x+s*.6f,y+.85f,z),V(x+s*.6f,y+.25f,z+.24f*t),.031f,Iron);
            }
        }
        internal static void Barrel(Kit k,float x,float z,float y=0)
        {
            k.Tube(x,y+.54f,z,.45f,1.08f,Oak,8);
            foreach(float h in new[]{.18f,.88f})k.Tube(x,y+h,z,.47f,.09f,Iron,8);
            k.Solid(x,y+.54f,z,.84f,1.08f,.84f);
        }
        internal static void Hearth(Kit k,float x,float z,float top,bool forge)
        {
            float h=forge?.8f:.26f;
            k.Wall(x,h/2,z,2.85f,h,1.68f,StoneDark);
            k.Box(x,1.1f,z-.68f,2.72f,2,.32f,Soot);
            foreach(int s in S)k.Wall(x+s*1.21f,1.03f,z,.39f,2.06f,1.56f,Brick);
            k.Box(x,2.09f,z,3.02f,.23f,1.93f,Iron);
            k.Box(x,2.97f,z,3,1.56f,2.04f,Brick,null,.52f);
            Stack(k,x,z,3.6f,top,forge?1.56f:1);
            if(Plain)return;
            if(forge)Fires.Forge(k,x,h,z+.14f,1.9f,1.1f);
            else Fires.Hearth(k,x,h,z+.1f,1.8f,.95f,1.35f);
        }
        internal static void Trough(Kit k,float x,float z,float w)
        {
            k.Wall(x,.37f,z,w,.74f,.85f,StoneLight);
            Mat(k,x,.76f,z,w-.2f,.65f,Teal);
            foreach(int s in S)k.Box(x,.76f,z+s*.39f,w,.12f,.1f,StonePale);
        }
        internal static void Wheel(Kit k,float x,float y,float z,float r,int n,bool mill=false)
        {
            using(k.In(V(x,y,z)))
            {
                int count=Plain?10:n;
                for(int i=0;i<count;i++)
                {
                    float a=i*PI*2/count,b=(i+1)*PI*2/count;
                    Vector3 Point(float t,float size,float dz)=>V(Cos(t)*size,Sin(t)*size,dz);
                    if(!mill||Plain)
                    {
                        k.Quad(Point(a,r,0),Point(b,r,0),Point(b,r*.83f,0),Point(a,r*.83f,0),Wood);
                        if(i%2==0)Stripe(k,0,0,r*.94f*Cos(a),r*.94f*Sin(a),0,.085f*r,Oak);
                        continue;
                    }
                    foreach(int s in S)
                    {
                        k.Beam(Point(a,r,s*.44f),Point(b,r,s*.44f),.18f,Timber,.24f);
                        if(i%2==0)k.Beam(V(0,0,s*.44f),Point(a,r,s*.44f),.15f,Oak,.18f);
                    }
                    k.Box(Cos(a)*r,Sin(a)*r,0,.54f,.12f,1.1f,Plank,Q(0,0,a*Rad2Deg));
                }
                k.Tube(0,0,-.08f,.19f*r,mill?1.44f:.23f,Iron,8,-1,Q(90));
            }
        }
    }
}

