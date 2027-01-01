using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using V = UnityEngine.Vector3;

namespace Aldermere.Town.Editing.Models
{
    public static partial class NobleCourts
    {
        private sealed partial class Court
        {
            const float Lift=3.75f, Upper=9, Ceiling=12.65f;
            void UpperShell()
            {
                float h=E+Lift;
                if(far)k.Box(0,(h+9.2f)/2,-2.5f,21,h-9.2f,12,lime);
                else k.Wall(0,Ceiling+.14f,-2.5f,20.5f,.28f,11.5f,Dark);
                foreach(int s in pair)
                {
                    using(k.In(new V(0,0,-2.5f+s*6),s>0?0:180))
                    {
                        if(!far)k.Wall(0,E+Lift/2,-.15f,21,Lift,.3f,lime);
                        k.Box(0,E-.04f,0,21.48f,.32f,.52f,trim);
                        foreach(int t in pair)
                        {
                            if(s>0 && (A&&t==1 || C&&t==-1))continue;
                            UpperLight(t*6.94f,3.64f,3);
                        }
                        if(!B || s<0) UpperLight(B?1.23f:0,2.35f,2);
                        if(!far)foreach(float x in new[]{-10.21f,-3.46f,3.46f,10.21f})
                            k.Box(x,11.06f,0,.37f,3.8f,.3f,trim);
                    }
                    using(k.In(new V(s*10.5f,0,-2.5f),90*s))
                    {
                        if(!far) k.Wall(0,E+Lift/2,-.15f,11.4f,Lift,.3f,lime);
                        k.Box(0,E-.04f,0,12,.32f,.52f,trim);
                        if(B || (A && s>0) || (C && s<0))
                            foreach(int t in pair) UpperLight(t*2.85f,2.48f,3);
                        else for(int i=-1;i<=1;i++) UpperLight(i*3.8f,1.64f,2);
                    }
                }
            }
            void UpperLight(float x,float w,int n)
            {
                Bay(x,10.06f,0,w,2.22f,n,false);
                if(!far)using(k.In(new V(0,0,-.3f),180))Bay(-x,10.06f,0,w,2.22f,n,false);
            }
            void UpperStair()
            {
                // Same direction as the rising flight below. Cross the gallery to its front to go up.
                void Deck(float a,float b,float c,float e)
                    =>k.Wall((a+b)/2,Upper-.125f,(c+e)/2,b-a,.25f,e-c,Oak);
                Deck(-10.23f,.7f,-8.23f,3.23f); Deck(2.98f,10.23f,-8.23f,3.23f);
                Deck(.7f,2.98f,-8.23f,-6.4f);Deck(.7f,2.98f,.32f,3.23f);
                const float run=6.72f, rise=Upper-U, x=1.84f;
                float length=Mathf.Sqrt(run*run+rise*rise);
                var q=Quaternion.Euler(Mathf.Atan2(rise,run)*Mathf.Rad2Deg,0,0);
                k.Wall(x,(Upper+U)/2-.08f,-3.04f,2.28f,.16f,length,Dark,q);
                for(int j=0;j<21;j++)
                {
                    float z=.32f-j*.32f,y=U+rise*(j+1)/21;
                    Top(x,y,z-.16f,2.28f,.32f,Oak);
                    Face(x,y-rise/42,z,2.28f,rise/21,Wood);
                }
                Rail(x,.32f,2.28f,Upper);
                foreach(int s in pair)
                {
                    float u=x+s*1.14f;
                    using(k.In(new V(u,0,-3.04f),90))Rail(0,0,run,Upper);
                    k.Box(u,(Upper+U)/2+1,-3.04f,.14f,.17f,length,Dark,q);
                    k.Solid(u,(Upper+U)/2+.5f,-3.04f,.14f,1,length,q);
                    for(int i=0;i<=7;i++)Baluster(u,U+.5f+rise*i/7,.32f-.96f*i,.1f,1,.1f,Wood);
                }
            }
            enum Room { Kin, Maids, Watch, Office }
            void Apartments()
            {
                if(B) { Corvane(); return; }
                if(C) { Merrow(); return; }
                // Amsel's long west suites, with the counting room above the arcade.
                Wing(-2.24f,U,Room.Maids,Room.Maids,Room.Office);
                Wing(4.96f,U,Room.Watch,Room.Watch);
                Wing(-2.24f,Upper,Room.Kin,Room.Kin,Room.Kin);
                Wing(4.96f,Upper,Room.Kin,Room.Kin);
                foreach(float y in new[]{U,Upper})
                {
                    Rug(-.74f,1.78f,2.41f,2.27f,y);
                    foreach(int s in pair)using(k.In(new V(3.44f,0,s==1?3.2f:-8.2f),s>0?180:0)) Lamp(0,y+2.94f,0);
                }
            }
            void Corvane()
            {
                foreach(float y in new[]{U,Upper})
                {
                    bool top=y==Upper;
                    Room left=top?Room.Kin:Room.Watch,right=top?Room.Kin:Room.Maids;
                    Wing(-5.16f,y,left,left);
                    Wing(5.16f,y,right,right);
                    using(k.In(new V(-1.23f,y,-8.2f)))
                    {
                        float h=top?3.65f:3.76f;
                        foreach(int s in pair) k.Wall(s*1.81f,h/2,3.79f,.16f,h,7.58f,Plaster);
                        using(k.In(new V(0,0,7.58f)))k.Side(3.78f,h,.18f,Cream,new Gap(0,0,2.71f,1.8f));
                        k.Box(0,2.79f,7.58f,2.18f,.18f,.34f,Dark);
                        foreach(int s in pair)Leaf(s*1.35f,0,7.74f,.83f,2.59f);
                        Pendant(0,2.91f,4.14f,h);
                        if(top) Bedroom(3.58f,7.49f,1);
                        else Office(3.58f,7.49f);
                    }
                    Rug(-1.2f,1.44f,4.1f,2.76f,y);
                    using(k.In(new V(2.04f,0,-8.2f)))Lamp(0,y+2.92f,0);
                }
                // The jewel in the arms repeats in the inlaid compass at the bay.
                foreach(float y in new[]{U,Upper})
                {
                    for(int j=0;j<8;j++) using(k.In(new V(-1.19f,y+.106f,1.5f),45*j))
                        k.Tri(new V(-.18f,0,.13f),new V(0,0,j%2==0?1.03f:.76f),new V(.18f,0,.13f),Gold);
                    using(k.In(new V(-1.23f,y,-.49f))) Arms(0,3.15f,.02f,.31f);
                }
                Desk(.22f,U,4.53f,false);
                Bench(.22f,U,3.47f,0,1.12f);
                foreach(int s in pair)
                {
                    using(k.In(new V(s*1.79f,U,4.42f),-s*90))
                        {
                            k.Wall(0,.46f,0,1.49f,.92f,.64f,Wood);
                            for(int j=0;j<4;j++)
                                k.Box(-.25f,.99f+j*.14f,0,.65f,.14f,.46f,j%2==0?Plum:Navy);
                    }
                }
                using(k.In(new V(-1.18f,Upper,3.18f),180))
                {
                    Face(0,1.92f,.03f,2.55f,2.53f,Gold);
                    Face(0,1.92f,.06f,2.38f,2.36f,Navy);
                    k.Tube(0,1.92f,.1f,.49f,.06f,Gold,12,-1,Quaternion.Euler(90,0,0));
                    k.Tube(.16f,2.04f,.13f,.42f,.055f,Navy,12,-1,Quaternion.Euler(90,0,0));
                    for(int i=-2;i<=2;i++) Face(i*.4f,1.25f+.09f*i,.11f,.09f,.09f,Cream);
                }
            }
            void Merrow()
            {
                // The office takes the bow. The outer gallery stays public.
                Wing(-2.7f,U,Room.Maids,Room.Maids);
                Wing(5,U,Room.Watch,Room.Watch);
                Wing(-3.48f,Upper,Room.Kin,Room.Kin);
                Wing(4.91f,Upper,Room.Kin,Room.Kin,Room.Kin);
                k.Wall(-6.45f,U+1.88f,-.6f,7.5f,3.76f,.16f,Cream);
                using(k.In(new V(-6.27f,U,1.3f),90))
                {
                    k.Side(3.8f,3.76f,.18f,Cream,new Gap(0,0,2.6f,1.81f));
                    foreach(int s in pair)Leaf(s*1.37f,0,.15f,.84f,2.55f);
                    k.Box(0,2.7f,0,2.25f,.24f,.32f,Navy);
                }
                Rug(-8.25f,1.26f,3.25f,3.12f,U);
                Desk(-7.81f,U,5.69f,false);
                Bench(-7.81f,U,4.56f,180,1.24f);
                Bench(-9.65f,U,1.52f,90,2.24f);
                using(k.In(new V(-8.12f,U,-.49f))) { Trunk(0,.42f,Navy); Banner(0,2.89f,.09f,1.44f,1.61f); }
                Pendant(-8.1f,U+2.93f,1.3f,8.75f);
                foreach(float y in new[]{U,Upper})
                {
                    Rug(-1.16f,1.73f,3.1f,2.46f,y);
                    using(k.In(new V(-3.44f,y,-8.2f))) Lamp(0,2.97f,0);
                }
                using(k.In(new V(-3.4f,Upper,-2.5f),90))
                {
                    Banner(0,3.13f,.09f,1.07f,1.85f);
                    Trunk(0,.46f,Teal);
                }
                k.Box(-7.81f,U+.024f,3.34f,2.08f,.056f,.39f,Oak);
                k.Box(-4.64f,U+.024f,3.34f,1.82f,.056f,.43f,Oak);
                k.Box(-7.81f,7.96f,3.17f,2.4f,.24f,.21f,Navy);
                foreach(int s in pair)
                {
                    k.Box(-7.81f+1.14f*s,6.44f,3.17f,.22f,2.92f,.21f,Teal);
                    k.Box(-7.81f+1.14f*s,7.78f,3.17f,.28f,.16f,.29f,Brass);
                }
                // A brace of sample bolts in the gallery, clear of the door to the loggia.
                k.Wall(-4.6f,U+.38f,-.21f,2.5f,.76f,.58f,Wood);
                for(int i=-1;i<=1;i++)
                    k.Tube(-4.6f+i*.68f,U+1,-.21f,.24f,.62f,i<0?Teal:i==0?Plum:Rust,8,-1,Quaternion.Euler(0,0,90));
            }
            void Wing(float wall,float y,params Room[] rooms)
            {
                int side=wall<0?-1:1;
                float depth=10.2f-Mathf.Abs(wall),w=(C && side<0 && y==U?7.6f:11.4f)/rooms.Length,h=y==Upper?Ceiling-y:Upper-.25f-y;
                for(int i=0;i<rooms.Length;i++)
                {
                    float z=-8.2f+(i+.5f)*w;
                    using(k.In(new V(10.2f*side,y,z),-90*side))
                    {
                        // The aisle runs along the inner side. Never enter a room to get to the next one.
                        if(i>0)k.Wall(-side*w/2,h/2,depth/2,.16f,h,depth,Plaster);
                        using(k.In(new V(0,0,depth)))k.Side(w,h,.18f,Cream,new Gap(0,0,2.62f,1.72f));
                        k.Box(0,2.71f,depth,2.12f,.19f,.37f,Dark);
                        foreach(int t in pair)
                        {
                            k.Box(t*.92f,1.31f,depth,.13f,2.62f,.27f,Dark);
                            Leaf(t*1.35f,0,depth+.15f,.85f,2.52f);
                            if(t>0) Face(t*1.35f,1.43f,depth+.24f,.28f,.37f,i==0?Teal:i==1?Gold:Silver);
                        }
                        k.Box(0,h-.13f,depth*.5f,.19f,.25f,depth,Wood);
                        Lamp(0,h-.71f,depth*.5f-.22f);
                        switch(rooms[i])
                        {
                            case Room.Kin: Bedroom(w,depth,i);break;
                            case Room.Office: Office(w,depth);break;
                            default: Servants(w,depth,rooms[i]==Room.Watch,i); break;
                        }
                    }
                }
            }
            void Sleep(float x,float z,int col,float w)
            {
                k.Solid(x,.23f,z,w,.46f,2.22f);
                k.Box(x,.16f,z,w,.32f,2.22f,Dark);
                k.Box(x,.39f,z,w,.14f,2.22f,Cream);
                k.Box(x,.49f,z+.29f,w+.04f,.09f,1.67f,col);
                Top(x,.56f,z+.86f,w,.11f,Gold);
                k.Box(x,.53f,z-.75f,w*.76f,.16f,.43f,White,null,.74f);
                k.Box(x,.51f,z-1.12f,w+.07f,1.02f,.13f,Wood);
            }
            void Trunk(float x,float z,int col)
            {
                k.Wall(x,.29f,z,1.16f,.58f,.65f,Wood);
                k.Box(x,.63f,z,1.2f,.15f,.7f,col,null,.85f);
                Face(x,.52f,z+.35f,.16f,.2f,Brass);
            }
            void Bedroom(float w,float d,int i)
            {
                float x=w*.25f;
                int colour=i==0?field:i==1?Teal:Plum;
                Sleep(-x,1.45f,colour,1.48f);
                Table(x,0,.85f,1.48f,.93f);
                Top(x-.09f,.89f,.88f,.71f,.43f,White);
                for(int j=0;j<3;j++) Top(x-.11f,.912f,.79f+.09f*j,.47f,.021f,Ink);
                k.Tube(x+.49f,.96f,.83f,.11f,.2f,Ink,5);
                k.Beam(new V(x+.49f,1,.83f),new V(x+.61f,1.44f,.91f),.047f,Cream);
                k.Wall(x+.09f,.24f,1.92f,.66f,.48f,.61f,Oak);
                k.Box(x+.09f,.5f,1.92f,.71f,.1f,.66f,colour);
                if(d<6)
                {
                    Table(x,0,3.89f,1.2f,.61f);
                    k.Tube(x,.95f,3.89f,.14f,.19f,Brass,6,.19f);
                }
                Trunk(-x,3.14f,colour);
                Rug(0,(d+3.5f)/2,w-1.2f,d-3.87f,0);
                if(d>6)
                {
                    Table(x,0,4.69f,1.21f,.83f);
                    k.Tube(x,.99f,4.69f,.26f,.27f,Brass,8,.35f);
                    using(k.In(new V(i==2?w/2-.08f:-w/2+.08f,0,2.45f),i==2?-90:90)) Banner(0,2.82f,.09f,.97f,1.28f);
                }
            }
            void Office(float w,float d)
            {
                Desk(0,0,2.49f,false);
                Bench(0,0,1.43f,0,1.26f);
                Bench(1.29f,0,4.12f,-90,1.87f);
                Rug(0,3.11f,w-1,3.96f,0);
                Trunk(0,.52f,Iron);
                using(k.In(new V(w/2-.08f,0,d-1.56f),-90))
                {
                    k.Wall(0,1.22f,.2f,2.51f,2.44f,.4f,Dark);
                    for(int j=0;j<3;j++)for(int i=-3;i<=3;i++)
                    {
                        Face(i*.32f,.57f+j*.7f,.425f,.29f,.53f,(i+j)%2==0?Rust:Oak);
                        Face(i*.32f,.68f+j*.7f,.449f,.21f,.12f,Cream);
                    }
                }
            }
            void Servants(float w,float d,bool guard,int i)
            {
                foreach(int t in pair)
                {
                    float x=t*(w/2-.85f);
                    Sleep(x,1.52f,guard?Navy:Green,1.13f);
                    Trunk(x,3.16f,guard?Iron:Oak);
                }
                float mid=w>5?.59f:d-2.14f;
                using(k.In(new V(w>5?0:1.31f,0,0)))
                {
                k.Wall(0,.41f,mid,1.3f,.82f,.66f,Oak);
                k.Tube(0,.93f,mid,.21f,.24f,Cream,7,.3f);
                k.Tube(0,1.06f,mid,.245f,.025f,Slate,7);
                }
                if(guard) k.Tube(1.51f,1.76f,d-.13f,.41f,.1f,i==0?Rust:Teal,8,-1,Quaternion.Euler(90,0,0));

            }
        }
    }
}

