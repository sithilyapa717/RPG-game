using UnityEngine;
using static UnityEngine.Mathf;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Quarter
    {
        sealed partial class House
        {
            void Street()
            {
                if(!Plain) { Goods(); Personality(); }
                if(!home)
                {
                    if(!Plain)
                    {
                        k.Box(0,3.26f,.235f,.12f,.125f,.56f,Iron);
                        Lantern(0,2.92f,.44f,.36f);
                    }
                    if(use!=Use.Store) Badge();
                }
                switch(use)
                {
                    case Use.Forge:
                        k.Box(0,3.45f,.552f,6.93f,.19f,1.273f,roof,Quaternion.Euler(19,0,0));
                        k.Box(0,3.1f,.98f,6.8f,.23f,.21f,frame);
                        foreach(int s in Both)
                        {
                            k.Wall(3.13f*s,1.05f,.96f,.3f,4.1f,.3f,frame);
                            k.Box(3.13f*s,.29f,.96f,.42f,.64f,.42f,Stone);
                            if(!Plain) k.Beam(V(s*3.13f,2.28f,.96f),V(s*2.34f,3.05f,.96f),.18f,frame);
                        }
                        break;
                    case Use.Store:

                        using(k.In(V(w,0,-d))) Landing();
                        break;
                    case Use.Baker: Market(); break;
                    case Use.Inn:
                        k.Wall(2.73f,.453f,.54f,2.46f,.133f,.52f,Oak);
                        foreach(int s in Both) k.Wall(2.73f+s*.88f,-.24f,.54f,.31f,1.28f,.41f,Wood);
                        if(!Plain) {k.Barrel(-3.43f,.0f,.61f,.432f,1.12f);k.Solid(-3.43f,.56f,.61f,.8f,1.12f,.8f);}
                        break;
                    case Use.Loom:
                        foreach(int s in Both) k.Wall(-2.79f+s*1.15f,.59f,.85f,.13f,3.18f,.13f,Wood);
                        k.Box(-2.79f,2.01f,.85f,2.62f,.139f,.139f,Wood);
                        for(int i=0;i<3;i++)
                        {
                            float x=-3.48f+i*.69f;
                            k.Box(x,1.3f+i*.12f,.85f,.61f,1.61f-i*.24f,.17f,i==0?Red:i==1?Teal:Straw);
                            if(!Plain) Face(x,.65f+i*.24f,.96f,.61f,.069f,Plaster);
                        }
                        k.Solid(-2.79f,1.24f,.85f,2.13f,1.62f,.17f);
                        break;
                    case Use.Post:
                        Strip(-1.34f,1.36f,.12f,.69f,.32f,Brass);
                        Face(-1.34f,1.36f,.142f,.56f,.112f,Ink);
                        k.Wall(2.66f,1.03f,.29f,2.67f,.14f,.67f,Oak);
                        foreach(int s in Both) k.Beam(V(2.66f+.87f*s,.53f,0),V(2.66f+.87f*s,1,.49f),.14f,frame);
                        break;
                }
            }

            void Landing()
            {
                // Four risers down toward the street. Side delivery shelf under the hatch.
                k.Wall(.78f,-.12f,-.9f,1.54f,1.76f,1.8f,Stone);
                p.Floor(w+.78f,-.9f,.77f,.9f,.76f);
                for(int i=0;i<4;i++)
                {
                    float h=(4-i)*.19f;
                    k.Box(.78f,(h-1)/2,(i+.5f)*.36f,1.54f,h+1,.36f,StoneLight);
                }
                p.Ramp(w+.78f,.72f,.77f,.72f,.76f,0);
                k.Solid(.78f,.3f,.72f,1.54f,.16f,1.63f,Quaternion.Euler(27.82f,0,0));
                foreach(float z in new[]{-1.74f,0,1.4f})
                {
                    float top=z>0?1.11f:1.76f;
                    k.Box(1.46f,top/2,z,.14f,top,.14f,frame);
                }
                k.Box(.15f,1.26f,-1.74f,.14f,1,.14f,frame);
                foreach(float y in new[]{1.25f,1.76f})
                {
                    k.Box(.81f,y,-1.74f,1.46f,.12f,.12f,frame);
                    k.Box(1.46f,y,-.87f,.12f,.12f,1.74f,frame);
                    k.Beam(V(1.46f,y,0),V(1.46f,y-.65f,1.4f),.125f,frame);
                }
                k.Solid(1.46f,1.25f,-.87f,.14f,1.08f,1.74f);
                k.Solid(.81f,1.25f,-1.74f,1.46f,1.08f,.14f);
                k.Solid(1.46f,.92f,.7f,.14f,1.08f,1.56f,Quaternion.Euler(25,0,0));
                using(k.In(V(0,0,-.95f),90)) Window(0,2.45f,2,.64f,1.05f,true);
            }

            void Hoist()
            {
                Strip(0,1.22f,.095f,2.28f,2.43f,frame);
                Face(0,1.21f,.118f,2,2.11f,Oak);
                Face(0,1.21f,.14f,.052f,2.11f,frame);
                foreach(float y in new[]{.38f,2.03f}) Face(0,y,.164f,2.21f,.134f,Iron);
                k.Box(0,2.64f,.55f,.33f,.31f,1.29f,frame);
                if(Plain)
                {
                    Face(0,1.16f,.91f,.092f,2.82f,Straw);
                    Face(0,-.254f,.94f,.27f,.34f,Iron);
                }
                if(Plain) return;
                k.Beam(V(0,3.37f,0),V(0,2.69f,.93f),.18f,frame);
                k.Tube(0,2.41f,.91f,.214f,.24f,Iron,10,-1,Quaternion.Euler(0,0,90));
                k.Box(0,1.08f,.91f,.072f,2.37f,.072f,Straw);
                k.Box(0,-.22f,.91f,.24f,.33f,.24f,Iron);
                k.Beam(V(0,-.35f,.91f),V(.13f,-.53f,.91f),.072f,Iron);
                k.Beam(V(.13f,-.53f,.91f),V(-.19f,-.54f,.91f),.081f,Iron);
                k.Beam(V(-.19f,-.54f,.91f),V(-.24f,-.37f,.91f),.081f,Iron);
            }

            void Loft()
            {
                k.Box(0,1.45f,.33f,2.25f,1.44f,.68f,Oak);
                k.Box(0,2.27f,.41f,2.54f,.18f,.96f,Slate,Quaternion.Euler(14,0,0));
                foreach(int s in Both) k.Beam(V(.85f*s,.18f,0),V(.85f*s,.74f,.57f),.15f,frame);
                foreach(float h in new[]{1.05f,1.71f})
                {
                    k.Box(0,h-.25f,.42f,2.41f,.115f,.89f,Wood);
                    for(int i=-1;i<=1;i++) Face(i*.67f,h,.695f,.39f,.39f,Soot);
                }
            }

            void Badge()
            {
                float x=use==Use.Forge?-2.04f:use==Use.Loom?2.68f:-2.68f;
                using(k.In(V(x,use==Use.Forge?2.65f:3.03f,inn?.72f:.53f)))
                {
                    if(!Plain) foreach(int s in Both)
                    {
                        k.Box(.42f*s,.56f,inn?-.35f:-.25f,.087f,.1f,inn?.86f:.66f,Iron);
                        k.Box(.42f*s,.413f,0,.047f,.37f,.047f,Iron);
                    }
                    int c=use==Use.Loom?Red:use==Use.Post?Navy:use==Use.Baker?Green:Dark;
                    if(use==Use.Loom)
                    {
                        foreach(int s in Both)
                        {
                            k.Tri(V(.48f*s,-.3f*s,.08f),V(.91f*s,0,.08f),V(.48f*s,.3f*s,.08f),Red);
                            if(!Plain) k.Tri(V(.48f*s,.3f*s,-.08f),V(.91f*s,0,-.08f),V(.48f*s,-.3f*s,-.08f),Red);
                        }
                        k.Box(0,0,0,.965f,.6f,.16f,Red);
                    }
                    else if(use!=Use.Inn) k.Box(0,0,0,1.38f,.68f,.16f,c);
                    if(use==Use.Forge)
                    {
                        for(int i=-1;i<=1;i++)
                        {
                            Face(i*.35f,.175f,.103f,.239f,.105f,Gold);
                            k.Tri(V(i*.35f,-.26f,.104f),V(i*.35f+.064f,.127f,.104f),V(i*.35f-.064f,.127f,.104f),Gold);
                        }
                    }
                    if(use==Use.Post)
                    {
                        Face(0,0,.102f,.96f,.54f,Plaster);
                        k.Tri(V(0,-.1f,.124f),V(.47f,.26f,.124f),V(-.47f,.26f,.124f),Sand);
                        Face(0,-.07f,.146f,.21f,.21f,Red);
                    }
                    if(use==Use.Inn)
                    {
                        foreach(int s in Both)
                        {
                            k.Tube(0,s*.254f,0,s<0?.346f:.46f,.508f,Oak,8,s<0?.46f:.346f);
                            if(!Plain)
                            {
                                k.Tube(0,s*.331f,0,.403f,.103f,Iron,8);
                                k.Box(.388f*s,.42f,0,.077f,.25f,.079f,Iron);
                            }
                        }
                        if(!Plain) k.Tube(0,0,0,.47f,.079f,Brass,8);
                    }
                    if(use==Use.Baker) k.Ball(0,0,.094f,1.04f,.5f,.28f,Gold,8,4);
                    if(use==Use.Loom)
                    {
                        Face(0,0,.105f,1.08f,.098f,Wood);
                        Face(0,0,.128f,.7f,.3f,Plaster);
                    }
                }
            }

            void Market()
            {
                k.Wall(2.57f,.93f,.275f,2.61f,.143f,.656f,Wood);
                foreach(int s in Both) k.Beam(V(2.57f+s*.96f,.38f,0),V(2.57f+s*.96f,.9f,.5f),.163f,frame);
                for(int i=-3;i<=3;i++)
                {
                    float x=2.57f+i*.436f;
                    int c=i%2==0?Plaster:Red;
                    k.Box(x,2.91f,.532f,.436f,.092f,1.373f,c,Quaternion.Euler(26,0,0));
                    if(Plain) Face(x,2.49f,1.159f,.436f,.26f,c);
                    else k.Box(x,2.49f,1.12f,.436f,.26f,.078f,c);
                }
                if(Plain) return;
                for(int i=-1;i<=1;i++)
                {
                    float x=2.57f+i*.78f;
                    k.Tube(x,1.125f,.349f,.21f,.25f,Oak,8,.34f);
                    k.Tube(x,1.239f,.349f,.35f,.06f,Kit.Light,8);
                    if(i<0) foreach(int s in Both) k.Ball(x+s*.126f,1.32f,.345f,.25f,.24f,.48f,Straw,6,3);
                    if(i==0) k.Tube(x,1.325f,.349f,.233f,.219f,Gold,8);
                    if(i>0) k.Ball(x,1.423f,.35f,.267f,.249f,.23f,Red,6,3);
                    if(i>0) for(int j=0;j<5;j++) k.Ball(x+.18f*Sin(j*1.256f),1.3f,.35f+.18f*Cos(j*1.256f),.21f,.22f,.21f,Red,5,3);
                }
            }
        }
    }
}
