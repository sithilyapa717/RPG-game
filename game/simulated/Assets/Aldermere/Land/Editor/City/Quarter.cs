using UnityEngine;
using static UnityEngine.Mathf;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Quarter
    {
        public static void Smithy(Place p) => new House(p, Use.Forge, 2.6f, 3.9f, 3.25f, -.27f, StoneLight, Brick);
        public static void Storehouse(Place p) => new House(p, Use.Store, 2.6f, 4.1f, 4.18f, .08f, Plank, Rust);
        public static void FoodShop(Place p) => new House(p, Use.Baker, 1.6f, 3.72f, 3.36f, -.31f, Cream, Tile);
        public static void Tavern(Place p) => new House(p, Use.Inn, 1.6f, 3.92f, 4.74f, .16f, Cream, Rust);
        public static void WeaverShop(Place p) => new House(p, Use.Loom, 1.6f, 3.64f, 4.21f, -.38f, Plaster, Tile);
        public static void LetterOffice(Place p) => new House(p, Use.Post, 1.5f, 3.83f, 3.84f, .11f, White, Slate);
        public static void SmallHome1(Place p) => new House(p, Use.Sage, 1.4f, 3.48f, 3.26f, .32f, Sand, Clay);
        public static void SmallHome2(Place p) => new House(p, Use.Rose, 1.4f, 3.55f, 2.9f, -.21f, Cream, Tile);
        public static void SmallHome3(Place p) => new House(p, Use.Flax, 1.4f, 3.72f, 3.6f, -.34f, Plaster, Slate);

        enum Use { Forge, Store, Baker, Inn, Loom, Post, Sage, Rose, Flax }

        sealed partial class House
        {
            static readonly int[] Both = { -1, 1 };
            readonly Kit k;
            readonly Place p;
            readonly Use use;
            readonly bool home, across, inn;
            readonly float w, d, door, plate, eave, rise, apex, jet;
            readonly int wall, roof, frame, cloth;
            static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);

            internal House(Place plot, Use job, float opening, float beam, float lift, float offset, int fill, int tile)
            {
                p = plot; k = p.K; use = job;
                home = use >= Use.Sage;
                inn = use == Use.Inn;
                across = use == Use.Forge || use == Use.Baker || use == Use.Rose;
                w = home ? 3.3f : 4.4f; d = home ? 3 : 3.7f;
                door = opening; plate = beam; jet = inn ? .51f : 0;
                eave = plate + (inn ? 2.86f : 0);
                rise = lift; apex = offset;
                wall = fill; roof = tile;
                frame = use == Use.Store || use == Use.Sage ? Bark : Timber;
                cloth = use switch { Use.Post or Use.Flax => Navy, Use.Inn or Use.Rose => Plum,
                    Use.Loom or Use.Forge => Red, Use.Store => Slate, _ => Green };
                p.Size(w, d);
                p.Floor(0, 0, w, d, .1f);
                Flooring();
                k.Step(0, d, opening + .4f);
                foreach (int s in Both)
                {
                    using (k.In(V(0,0,s*d), s > 0 ? 0 : 180)) Elevation(w, s > 0 ? 0 : 2);
                    using (k.In(V(s*w,0,0), s*90)) Elevation(d, s);
                }
                using (k.In(V(0,0,jet/2), across ? 90 : 0))
                    Cover(across ? d : w, across ? w : d+jet/2);
                if (inn) Upper();
                if(use==Use.Baker) Dormer(-1.48f);
                if(Plain) Distance();
                Hearth();
                if (!Plain) Interior();
                using (k.In(V(0,0,d))) Street();
            }

            void Face(float x, float y, float z, float width, float height, int c)
            {
                float a=x-width/2, b=x+width/2, l=y-height/2, h=y+height/2;
                k.Quad(V(a,l,z),V(b,l,z),V(b,h,z),V(a,h,z),c);
            }

            // Wall trim in the local outward frame. Keep the painted face at distance.
            void Strip(float x, float y, float z, float width, float height, int c)
            {
                Face(x,y,z,width,height,c);
                if (Plain) return;
                float a=x-width/2, b=x+width/2, l=y-height/2, h=y+height/2;
                if (height > width)
                {
                    k.Quad(V(a,l,0),V(a,l,z),V(a,h,z),V(a,h,0),c);
                    k.Quad(V(b,l,z),V(b,l,0),V(b,h,0),V(b,h,z),c);
                }
                else
                {
                    k.Quad(V(a,h,z),V(b,h,z),V(b,h,0),V(a,h,0),c);
                    k.Quad(V(a,l,0),V(b,l,0),V(b,l,z),V(a,l,z),c);
                }
            }

            void Window(float x, float y, int count, float pane, float height, bool inside=false)
            {
                float pitch=pane+.14f, span=count*pitch;
                Strip(x,y,.052f,span+.11f,height+.16f,frame);
                for (int i=0;i<count;i++)
                {
                    float u=x+(i-(count-1)*.5f)*pitch;
                    k.Glow = use != Use.Store && use != Use.Forge;
                    Face(u,y,.075f,pane,height,Glass);
                    k.Glow=false;
                    if (Plain) continue;
                    Face(u,y,.097f,.055f,height,frame);
                    Face(u,y+.07f,.12f,pane,.067f,frame);
                }
                if (!Plain)
                {
                    foreach(int s in Both) k.Box(x,y+s*(height/2+.07f),.075f,span+.28f,.145f,.19f,frame);
                    if (!inside && y<3)
                        using(k.In(V(x,0,-.2f),180)) Window(0,y,count,pane,height,true);
                }
            }

            // An open lattice in a side wall: a timber frame, a sill and turned bars. Air and light come through.
            void Grille(float x, float width)
            {
                foreach(int s in Both)
                {
                    k.Box(x+s*(width/2+.05f),1.88f,0,.1f,1.45f,.3f,frame);
                    k.Box(x,1.78f+s*.66f,0,width+.34f,.12f,.34f,frame);
                }
                int bars=Mathf.RoundToInt(width/.3f);
                for(int i=1;i<bars;i++) k.Box(x-width/2+width*i/bars,1.78f,-.1f,.055f,1.25f,.055f,frame);
                k.Box(x,1.78f,-.1f,width,.06f,.06f,frame);
                k.Solid(x,1.78f,-.1f,width,1.25f,.1f);
            }

            void Elevation(float half, int side)
            {
                bool front=side==0, rear=side==2, end=front||rear;
                float length=2*half-(end?0:.4f);
                float light=home?1.49f:use==Use.Store?2.36f:1.98f;
                bool grille=side==-1 && use!=Use.Store;
                float opening=home?.73f:1.6f;
                if (!Plain)
                {
                    using(k.In(V(0,.1f,-.1f)))
                        k.Side(length,plate-.1f,.2f,wall,front && use==Use.Forge ? new[]{new Gap(0,0,2.35f,door),new Gap(-2.91f,1.01f,2.51f,1.86f),new Gap(2.91f,1.01f,2.51f,1.86f)} :
                            front && use==Use.Baker ? new[]{new Gap(0,0,2.35f,door),new Gap(2.57f,.85f,2.31f,2.2f)} : front ? new[]{new Gap(0,0,2.35f,door)} :
                            grille ? new[]{new Gap(-light,1.155f,2.405f,opening)} : new Gap[0]);
                }
                else
                {
                    if(front)
                    {
                        foreach(int s in Both) Face(s*(w+door/2)/2,1.275f,0,w-door/2,2.35f,wall);
                        Face(0,(plate+2.45f)/2,0,2*w,plate-2.45f,wall);
                    }
                    else Face(0,(plate+.1f)/2,0,2*half,plate-.1f,wall);
                }
                if(!Plain)
                {
                    Weather(half,side);
                    if(front)
                    {
                        foreach(int s in Both)
                            k.Box(s*(door/2+.089f),1.306f,-.232f,.178f,2.412f,.124f,frame);
                        k.Box(0,2.559f,-.238f,door+.57f,.21f,.178f,frame);
                    }
                    if(rear && (use==Use.Post || use==Use.Forge))
                    {
                        foreach(int s in Both)
                        {
                            k.Box(s*1.39f,2.06f,.041f,.21f,2.74f,.127f,frame);
                            k.Beam(V(1.39f*s,1.55f,.058f),V(.06f*s,plate-.19f,.058f),.182f,frame);
                        }
                    }
                }
                float foot=use==Use.Store ? 1.08f : .7f;
                foreach(int s in Both)
                {
                    float start=front ? door/2 : 0;
                    Strip(s*(half+start)/2,(foot-1)/2,.055f,half-start,foot+1,Stone);
                    Strip(s*(half-.105f),(plate+foot)/2,.09f,.236f,plate-foot,frame);
                    if(front) Strip(s*(door/2+.12f),1.35f,.123f,.24f,2.52f,frame);
                    if(!Plain && !end)
                        k.Beam(V(s*(half-.18f),plate-1.12f,.04f),V(s*(half-1.07f),plate-.12f,.04f),.155f,frame);
                }
                Strip(0,plate-.105f,.15f,half*2+.24f,.24f,frame);
                if (front)
                {
                    k.Box(0,2.57f,.069f,door+.74f,.24f,.229f,frame);
                    float bay=home ? 2.04f : 2.68f;
                    if(use==Use.Store) return;
                    if(use==Use.Forge)
                    {
                        foreach(int s in Both)
                        {
                            if(Plain) Face(2.91f*s,1.86f,.034f,1.86f,1.5f,Soot);
                            else
                            {
                                k.Box(2.91f*s,1.09f,-.08f,2.13f,.11f,.48f,StonePale);
                                k.Box(2.91f*s,2.71f,-.08f,2.28f,.2f,.36f,frame);
                            }
                        }
                        return;
                    }
                    if(use!=Use.Rose) Window(-bay,1.83f,home && use!=Use.Sage ? 1 : 2,home?.62f:.77f,1.32f);
                    if(use!=Use.Baker && use!=Use.Rose)
                        Window(bay,1.83f,home?use==Use.Flax?2:1:3,home?use==Use.Flax?.62f:.94f:.69f,1.32f);
                    if(use==Use.Rose)
                    {
                        Window(-2,1.77f,2,.62f,1.14f);
                        Strip(2.05f,1.85f,.086f,1.25f,1.56f,frame);
                        Face(2.05f,1.85f,.109f,1.09f,1.3f,Green);
                        if(!Plain) foreach(int s in Both) Face(2.05f,1.85f+s*.42f,.132f,1.16f,.115f,Wood);
                    }
                }
                else if(rear)
                {
                    foreach(int s in Both)
                        if(home || s>0 && use!=Use.Forge && use!=Use.Post || use==Use.Loom || use==Use.Store)
                            Window(s*(home?1.94f:2.65f),1.99f,home?1:2,.68f,1.13f);
                }
                else
                {
                    if(use!=Use.Store || side<0) Strip(0,(plate+foot)/2,.086f,.2f,plate-foot,frame);
                    if(use==Use.Store) Window(-2.36f*side,2.22f,2,.62f,.9f);
                    else if(grille && !Plain) Grille(-light,opening);
                    else Window(side*light,1.88f,home?1:2,.73f,1.25f);
                }
            }

            // Ridge can be off centre. Use the same pair of planes at both distances.
            void Cover(float span, float depth)
            {
                float peak=eave+rise, run=depth+.45f;
                foreach(int s in Both)
                {
                    float x=s*(span+.39f), y=eave-.39f*rise/(span-s*apex);
                    var a=V(apex,peak,-run*s); var b=V(apex,peak,run*s);
                    var c=V(x,y,run*s); var f=V(x,y,-run*s); var t=V(0,.28f,0);
                    k.Quad(a+t,b+t,c+t,f+t,roof);
                    k.Quad(a,f,c,b,frame);
                    k.Quad(b,c,c+t,b+t,roof);
                    k.Quad(c,f,f+t,c+t,roof);
                    k.Quad(f,a,a+t,f+t,roof);
                    using(k.In(V(0,eave,s*depth),s>0?0:180))
                    {
                        var tip=V(apex*s,rise,0);
                        k.Tri(V(-span,0,0),V(span,0,0),tip,use==Use.Loom ? Tile : wall);
                        if(!Plain)
                        {
                            k.Tri(V(span,0,0),V(-span,0,0),tip,wall);
                            foreach(int q in Both)
                                k.Beam(V(q*(span-.08f),0,.066f),tip+V(0,-.09f,.066f),.19f,frame);
                        }
                        if(!Plain && (s<0 || use!=Use.Loom && use!=Use.Post))
                        {
                            foreach(int q in Both)
                            {
                                float h=rise*(span-1.29f)/(span-q*apex*s);
                                k.Box(1.29f*q,h/2,.056f,.17f,h,.141f,frame);
                                k.Beam(V(q*(span-.25f),.04f,.057f),V(q*1.29f,h*.72f,.057f),.16f,frame);
                            }
                        }
                        if(s<0 && home && !across)
                        {
                            if(use==Use.Flax) foreach(int q in Both)
                                Strip(.81f*q,.63f,.072f,.52f,1.26f,Wood);
                            continue;
                        }
                        if(s==1 && use==Use.Store) Hoist();
                        else if(s==1 && use==Use.Post) Loft();
                        else
                        {
                            Strip(0,1.14f,.1f,.99f,1.3f,frame);
                            Face(0,1.14f,.126f,.81f,1.08f,Brown);
                            if(!Plain)
                            {
                                Face(0,1.14f,.15f,.03f,1.07f,frame);
                                foreach(float h in new[]{.8f,1.46f}) Face(-.34f,h,.17f,.37f,.12f,Iron);
                            }
                        }
                    }
                    if(use==Use.Rose && s<0)
                    {
                        // Replacement pantiles above the street eave.
                        for(int i=0;i<3;i++)
                        {
                            var one=Vector3.Lerp(b,c,.46f+i*.135f)+t;
                            var two=Vector3.Lerp(b,c,.59f+i*.135f)+t;
                            float left=.36f+i*.24f;
                            if(!Plain)
                                k.Quad(V(two.x,two.y,left),V(two.x,two.y+.061f,left),V(two.x,two.y+.061f,left-1.52f),V(two.x,two.y,left-1.52f),Brick);
                            k.Quad(V(one.x,one.y+(Plain?.021f:.061f),left),V(one.x,one.y+(Plain?.021f:.061f),left-1.52f),
                                V(two.x,two.y+(Plain?.021f:.061f),left-1.52f),V(two.x,two.y+(Plain?.021f:.061f),left),Clay);
                        }
                    }
                    if(Plain || inn) continue;
                    foreach(int q in Both)
                        k.Beam(V(s*(span-.12f),eave-.09f,q*depth*.53f),V(apex,peak-.1f,q*depth*.53f),.2f,frame);
                }
            }

            void Upper()
            {
                k.Box(0,plate+.04f,jet/2,2*w,.21f,2*d+jet,Wood);
                foreach(int s in Both)
                {
                    using(k.In(V(0,plate,s*d+(s>0?jet:0)),s>0?0:180))
                    {
                        Face(0,1.43f,0,2*w,2.86f,wall);
                        Strip(0,.08f,.13f,2*w+.23f,.29f,frame);
                        Strip(0,2.76f,.11f,2*w+.19f,.23f,frame);
                        foreach(float x in new[]{-4.3f,-1.24f,1.24f,4.3f})
                        {
                            Strip(x,1.43f,.07f,.21f,2.86f,frame);
                            if(!Plain && s>0)
                            {
                                k.Box(x,-.12f,-.17f,.33f,.23f,.91f,frame);
                                k.Beam(V(x,-.83f,-.51f),V(x,-.19f,.04f),.22f,frame);
                            }
                        }
                        foreach(int q in Both)
                        {
                            Window(q*2.73f,1.61f,2,.78f,1.48f,true);
                            if(!Plain) foreach(int a in Both) foreach(int b in Both)
                            {
                                float x=q*2.73f+.45f*a;
                                k.Beam(V(x-.43f*b,.18f,.04f),V(x+.43f*b,.82f,.04f),.109f,frame);
                            }
                        }
                        Window(0,1.61f,1,.92f,1.48f,true);
                    }
                    using(k.In(V(s*w,plate,jet/2),s*90))
                    {
                        Face(0,1.43f,0,2*d+jet,2.86f,wall);
                        Strip(0,1.43f,.09f,.22f,2.86f,frame);
                        foreach(int t in Both) Strip(t*(d+jet/2-.13f),1.43f,.076f,.23f,2.86f,frame);
                        Strip(0,.09f,.1f,2*d+jet,.24f,frame);
                        foreach(int q in Both) Window(q*1.94f,1.57f,2,.72f,1.32f,true);
                    }
                }
            }
        }
    }
}

