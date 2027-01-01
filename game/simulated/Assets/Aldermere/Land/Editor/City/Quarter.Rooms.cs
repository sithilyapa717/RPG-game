using UnityEngine;
using static UnityEngine.Mathf;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Quarter
    {
        sealed partial class House
        {
            void Hearth()
            {
                bool smith=use==Use.Forge;
                if(!home && !smith && !inn && use!=Use.Baker) return;
                float x=home?0:smith?2.6f:inn?3:2.4f;
                float z=smith?-2: .28f-d;
                float size=smith?1.39f:.74f;
                float high=eave+rise*(1-Abs((across?-z:x)-apex)/((across?d:w)-apex))+ (smith?3.3f:1.73f);
                k.Box(x,(high+3)/2,z,size,high-3,size,Brick);
                k.Box(x,high,z,size+.24f,.23f,size+.24f,StonePale);
                if(Plain) return;
                k.Box(x,high-.18f,z,size+.13f,.15f,size+.13f,frame);
                k.Box(x,high+.129f,z,size*.74f,.03f,size*.74f,Soot);
                // Masonry against the wall only. The pot / forge and grate belong to the simulation.
                float back=.2f-d, depth=smith?2.38f:1.13f, width=smith?2.48f:2.06f;
                k.Wall(x,1.33f,back+.067f,width,2.46f,.16f,StoneDark);
                if(!smith)
                {
                    k.Box(x,1.976f,back+.117f,width,.94f,.163f,StoneLight);
                    k.Box(x,1.52f,back+.116f,width+.15f,.158f,.227f,StonePale);
                    if(home)
                    {
                        foreach(int s in Both)
                        {
                            k.Box(x+s*.62f,1.743f,back+.206f,.094f,.301f,.091f,Brass);
                            k.Box(x+s*.62f,1.916f,back+.206f,.058f,.083f,.058f,Plaster);
                        }
                    }
                    k.Box(x,.215f,back+.119f,width,.224f,.211f,Stone);
                    k.Box(x,.79f,back+.158f,1.56f,1.31f,.035f,Soot);
                    foreach(int s in Both)
                        k.Beam(V(x+.34f*s,.35f,back+.2f),V(x+.46f*s,.68f,back+.2f),.066f,Iron);
                }
                foreach(int s in Both)
                    k.Wall(x+s*(width/2-.108f),1.31f,back+.104f,.218f,2.42f,.245f,StonePale);
                k.Box(x,2.55f,back+depth/2,width+.12f,.22f,depth+.08f,smith?Iron:StoneLight);
                k.Box(x,3.05f,back+depth/2,width,.81f,depth,smith?Brick:StonePale,null,smith?.54f:.42f);
                k.Solid(x,2.55f,back+depth/2,width+.12f,.22f,depth+.08f);
            }

            void Alcove(float x,float z,float yaw)
            {
                using(k.In(V(x,0,z),yaw))
                {
                    p.Stand("door",0,-.7f,180);
                    // The outer masonry closes the back. Line all three faces in darkness.
                    Face(0,1.25f,-1.379f,1.61f,2.3f,Soot);
                    k.Wall(0,2.49f,-.69f,1.88f,.18f,1.59f,frame);
                    foreach(int s in Both)
                    {
                        k.Wall(.855f*s,1.25f,-.7f,.11f,2.3f,1.4f,wall);
                        k.Box(.916f*s,.278f,-.7f,.071f,.343f,1.39f,Wood);
                        k.Box(.914f*s,2.26f,-.7f,.073f,.153f,1.39f,frame);
                        k.Box(.913f*s,1.32f,-1.302f,.067f,1.89f,.14f,frame);
                        using(k.In(V(.779f*s,0,-.7f),-90*s)) Face(0,1.25f,0,1.4f,2.3f,Soot);
                        k.Wall(.78f*s,1.26f,.025f,.16f,2.32f,.165f,frame);
                        k.Box(.35f*s,1.28f,0,.7f,2.26f,.074f,cloth);
                        Face(.35f*s,.312f,.061f,.69f,.083f,Straw);
                        foreach(float t in new[]{.16f,.51f}) k.Box(s*t,1.29f,.05f,.09f,2.22f,.083f,cloth);
                    }
                    k.Box(0,2.49f,.126f,1.97f,.18f,.156f,Wood);
                }
            }

            void Lantern(float x,float y,float z,float hanger)
            {
                using(k.In(V(x,y,z)))
                {
                    k.Box(0,hanger/2+.11f,0,.048f,hanger-.18f,.048f,Iron);
                    k.Box(0,.225f,0,.4f,.16f,.4f,Iron,null,.46f);
                    k.Box(0,-.196f,0,.34f,.085f,.34f,Iron);
                    foreach(int a in Both) foreach(int b in Both)
                        k.Box(a*.138f,0,b*.138f,.036f,.35f,.036f,Iron);
                    k.Glow=true;
                    k.Box(0,0,0,.28f,.34f,.28f,Lit);
                    k.Glow=false;
                    p.Lamp(0,0,0);
                }
            }

            void Shelf(float x,float y,float z,float yaw,float length)
            {
                using(k.In(V(x,y,z),yaw))
                {
                    k.Wall(0,0,.177f,length,.106f,.376f,Wood);
                    foreach(int s in Both)
                    {
                        float u=s*(length/2-.21f);
                        k.Beam(V(u,-.36f,0),V(u,-.04f,.31f),.11f,frame);
                    }
                    for(int i=-2;i<=2;i++)
                    {
                        float u=i*length*.17f;
                        if(use==Use.Forge)
                        {
                            for(int j=0;j<=i*i%3;j++)
                                k.Box(u,.119f+.119f*j,.18f,.271f,.127f,.28f,Steel,null,.77f);
                        }
                        else if(use==Use.Loom || use==Use.Post)
                        {
                            k.Box(u,.215f,.18f,.275f,.33f,.265f,i%2==0?cloth:Plaster);
                            k.Box(u,.219f,.18f,.286f,.062f,.284f,Gold);
                        }
                        else
                        {
                            int c=i%2==0?Teal:Clay;
                            k.Tube(u,.19f,.185f,.108f,.28f,c,6,.134f);
                            k.Tube(u,.38f,.185f,.063f,.11f,c,6);
                        }
                    }
                }
            }

            void Interior()
            {
                foreach(float z in new[]{-d*.53f,0,d*.53f})
                    k.Box(0,plate-.116f,z,2*w-.32f,.236f,.21f,frame);
                Lantern(0,2.84f,0,plate-2.84f);
                if(use==Use.Forge || use==Use.Baker) Alcove(0,-2.1f,0);
                else if(use==Use.Post) Alcove(2.65f,-2.1f,0);
                else if(use==Use.Store) Alcove(-2.8f,0,90);
                else if(inn) Alcove(2.8f,-.7f,-90);
                else Alcove(w-1.6f,home?1.85f:2.1f,-90);
                DressRoom();
                if(home)
                {
                    Shelf(-3.1f,1.54f,1.14f,90,1.88f);
                    k.Wall(-2.01f,.88f,2.33f,1.63f,.13f,.81f,Oak);
                    foreach(int s in Both)
                        k.Wall(-2.01f+s*.59f,.46f,2.33f,.155f,.73f,.69f,Wood);
                }
                else
                {
                    if(use!=Use.Store) Shelf(-4.2f,1.68f,.94f,90,2.01f);
                    if(use==Use.Loom || inn) Shelf(0,1.91f,-3.5f,0,2.12f);
                }
                Trusses();
            }
        }
    }
}
