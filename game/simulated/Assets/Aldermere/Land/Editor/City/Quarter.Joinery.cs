using UnityEngine;
using static UnityEngine.Mathf;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Quarter
    {
        sealed partial class House
        {
            // A woven inset shares the y=.10 plane. All furniture can use the same datum.
            void Flooring()
            {
                if (Plain || use==Use.Forge || use==Use.Store)
                {
                    k.Wall(0,-.45f,0,2*w,1.1f,2*d,use==Use.Forge?Stone:Oak);
                    return;
                }
                k.Box(0,-.47f,0,2*w,1.06f,2*d,Oak);
                k.Solid(0,-.45f,0,2*w,1.1f,2*d);
                void Panel(float l,float r,float a,float b,int c) =>
                    k.Quad(V(l,.1f,a),V(l,.1f,b),V(r,.1f,b),V(r,.1f,a),c);
                float x=home?1.31f:inn?2.01f:1.63f;
                float z=home?.45f:use==Use.Post?.76f:.13f, end=home?.94f:1.23f;
                Panel(-w,-x,-d,d,Oak);
                Panel(x,w,-d,d,Oak);
                Panel(-x,x,-d,z-end,Oak);
                Panel(-x,x,z+end,d,Oak);
                Panel(-x,x,z-end+.2f,z+end-.2f,cloth);
                foreach(int s in Both)
                {
                    float edge=z+s*end;
                    Panel(-x,x,Min(edge,edge-s*.09f),Max(edge,edge-s*.09f),cloth);
                    edge-=s*.09f;
                    for(int i=0;i<19;i++)
                        Panel(-x+2*x*i/19,-x+2*x*(i+1)/19,Min(edge,edge-s*.11f),Max(edge,edge-s*.11f),i%3==1?cloth:Straw);
                }
            }

            void Trusses()
            {
                foreach(int s in Both)
                {
                    foreach(float z in new[]{0,d*.53f,-d*.53f})
                    {
                        float x=s*(w-.223f);
                        k.Box(x,plate-.54f,z,.153f,.92f,.219f,frame);
                        k.Beam(V(x,plate-.87f,z),V(x-s*.77f,plate-.14f,z),.173f,frame);
                    }
                    if(!inn && !across)
                    {
                        float z=d*.53f*s;
                        k.Box(apex,plate+rise/2-.11f,z,.185f,rise,.216f,frame);
                        foreach(int t in Both)
                            k.Beam(V(apex,plate+.16f,z),V((t*w+apex)/2,plate+rise/2-.09f,z),.153f,frame);
                    }
                    if(!home) k.Box(s*(w-.27f),.291f,0,.16f,.38f,2*d-.4f,frame);
                }
                if(use==Use.Store)
                {
                    // Coiled lifting slings over pegs between the two rear lights.
                    foreach(int s in Both)
                    {
                        float x=s*.71f;
                        k.Box(x,2.38f,-3.31f,.133f,.14f,.41f,Iron);
                        for(int j=0;j<8;j++)
                        {
                            Vector3 Knot(int n)=>V(x+.33f*Sin(n*PI/4),1.89f+.61f*Cos(n*PI/4),-3.26f);
                            k.Beam(Knot(j),Knot(j+1),.11f,Straw);
                        }
                    }
                }
                if(use==Use.Baker || use==Use.Loom)
                {
                    float x=use==Use.Baker?-2.4f:0;
                    k.Box(x,2.91f,-3.32f,2.43f,.116f,.125f,Wood);
                    foreach(int s in Both) k.Box(x+1.106f*s,2.91f,-3.39f,.135f,.15f,.29f,frame);
                    for(int i=-2;i<=2;i++)
                    {
                        float u=x+i*.417f;
                        k.Box(u,2.78f,-3.32f,.039f,.3f,.039f,Straw);
                        k.Tube(u,2.495f,-3.32f,.159f,.421f,use==Use.Baker?Green:i%2==0?Straw:Plum,6,.065f);
                    }
                }
                if(home)
                {
                    foreach(int s in Both)
                    {
                        k.Tube(-2.01f+s*.54f,1.01f,2.33f,.082f,.136f,Kit.Light,7,.18f);
                        k.Tube(-2.01f+s*.54f,1.077f,2.33f,.14f,.02f,Oak,7);
                    }
                }
            }

            // Front dormer over the bake shop. The cheeks run into the main pitch.
            void Dormer(float x)
            {
                using(k.In(V(x,plate+.67f,d-.43f)))
                {
                    Face(0,.52f,0,1.47f,1.25f,wall);
                    k.Tri(V(-.735f,1.14f,0),V(.735f,1.14f,0),V(0,2.02f,0),wall);
                    foreach(int s in Both)
                    {
                        var a=V(s*.735f,-.1f,0); var b=V(s*.735f,1.14f,0); var c=V(s*.735f,1.14f,-1.3f);
                        if(s>0) k.Tri(a,c,b,wall); else k.Tri(a,b,c,wall);
                        var u=V(0,2,.25f);var v=V(s*.89f,.94f,.25f);
                        if(s<0)(u,v)=(v,u);
                        var l=u+V(0,0,-2.49f);var r=v+V(0,0,-2.49f);var t=V(0,.18f,0);
                        k.Quad(u+t,v+t,r+t,l+t,roof);
                        k.Quad(u,l,r,v,frame);
                        k.Quad(u,v,v+t,u+t,roof);
                        if(s>0)k.Quad(v,r,r+t,v+t,roof);else k.Quad(l,u,u+t,l+t,roof);
                    }
                    Window(0,.64f,1,.63f,.83f,true);
                }
            }

            void Personality()
            {
                if(use==Use.Sage)
                {
                    k.Box(0,2.966f,.485f,2.77f,.162f,1.241f,Clay,Quaternion.Euler(19,0,0));
                    foreach(int s in Both)
                    {
                        k.Box(s*.94f,2.69f,.489f,.167f,.165f,1.049f,frame);
                        k.Beam(V(.94f*s,2.24f,0),V(.94f*s,2.67f,.803f),.15f,frame);
                    }
                }
                if(use==Use.Flax)
                {
                    foreach(int s in Both)
                    {
                        float x=-2.04f+s*.895f;
                        k.Box(x,1.83f,.116f,.516f,1.5f,.124f,Teal);
                        foreach(int j in Both) Face(x,1.83f+j*.47f,.201f,.513f,.138f,frame);
                    }
                }
                if(inn)
                {
                    foreach(int s in Both)
                    {
                        k.Box(2.73f+s*1.055f,.622f,.311f,.126f,.88f,.154f,Wood);
                        k.Box(2.73f+s*1.055f,.664f,.592f,.134f,.116f,.646f,Oak);
                        k.Box(2.73f+s*1.055f,.572f,.8f,.11f,.201f,.112f,Wood);
                        k.Box(2.8f*s,3.81f,.273f,.327f,.23f,.749f,frame);
                        k.Beam(V(2.8f*s,3.19f,0),V(2.8f*s,3.8f,.541f),.19f,frame);
                    }
                    k.Wall(2.73f,.894f,.315f,2.334f,.221f,.151f,Oak);
                }
                if(use==Use.Post)
                {
                    foreach(int s in Both)
                        using(k.In(V(s*.694f,s>0?5.34f:4.69f,.821f),s*53))
                        {
                            k.Ball(0,.15f,0,.257f,.331f,.379f,s>0?Silver:White,6,3);
                            k.Ball(0,.31f,.128f,.211f,.217f,.222f,Steel,6,3);
                            k.Box(0,.309f,.244f,.061f,.049f,.137f,Gold);
                            k.Box(0,.158f,-.189f,.173f,.052f,.219f,Slate,Quaternion.Euler(18,0,0));
                        }
                }
                if(use==Use.Loom)
                    for(int i=-4;i<=4;i++)
                    {
                        float h=1.031f+.22f*Cos(i*.6f);
                        k.Box(2.68f+.079f*i,2.38f-h/2,.187f,.041f,h,.05f,i%2==0?Straw:Kit.Light);
                    }
            }

            void Distance()
            {
                // Backing and reveals prevent open sky through an unoccupied distant mesh.
                Face(0,1.275f,d-.45f,door+.09f,2.36f,Soot);
                foreach(int s in Both)
                    using(k.In(V(s*door/2,0,d-.225f),-s*90)) Face(0,1.275f,0,.45f,2.35f,frame);
                k.Quad(V(-door/2,2.45f,d-.45f),V(door/2,2.45f,d-.45f),V(door/2,2.45f,d),V(-door/2,2.45f,d),frame);
                using(k.In(V(0,0,d)))
                {
                    if(use==Use.Sage) k.Box(0,2.966f,.485f,2.77f,.162f,1.241f,Clay,Quaternion.Euler(19,0,0));
                    if(home)
                    {
                        float x=use==Use.Sage?-2.16f:2.1f;
                        k.Box(x,-.279f,.435f,1.77f,1.39f,.57f,Wood);
                        k.Box(x,.57f,.435f,1.61f,.36f,.47f,Green);
                    }
                    else if(use!=Use.Store)
                    {
                        float x=use==Use.Forge?-2.04f:use==Use.Loom?2.68f:-2.68f;
                        float y=use==Use.Forge?2.65f:3.03f;
                        foreach(int s in Both)
                        {
                            float a=x+.41f*s,z=inn?.72f:.53f;
                            Face(a,y+.446f,z,.068f,.347f,Iron);
                            using(k.In(V(a,y+.56f,z/2),90*s)) Face(0,0,0,z,.1f,Iron);
                        }
                    }
                }
            }
        }
    }
}
