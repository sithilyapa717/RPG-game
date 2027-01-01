using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class TempleHill
    {
        // Head toward local +z. Bed height includes the mattress.
        internal static void Bed(Kit k,float y,bool ward)
        {
            k.Wall(0,y+.16f,0,1.18f,.32f,2.16f,Oak);
            k.Box(0,y+.39f,0,1.16f,.14f,2.14f,White);
            k.Box(0,y+.48f,-.31f,1.19f,.09f,1.56f,ward?Pale:Navy);
            k.Box(0,y+.524f,.72f,.85f,.16f,.45f,White,null,.84f);
            k.Box(0,y+.53f,1.07f,1.23f,1.04f,.13f,Brown);
        }
        static void Hand(Kit k)
        {
            k.Box(0,0,0,1.38f,1.42f,.16f,Teal);
            foreach(int s in Both) using(k.In(V(0,0,s*.08f),s>0?0:180))
            {
                k.Box(0,-.12f,.048f,.55f,.53f,.1f,White,null,1.1f);
                k.Box(0,-.43f,.05f,.37f,.26f,.09f,White);
                for(int i=0;i<4;i++)
                {
                    float h=i==1?.46f:i==3?.3f:.39f;
                    k.Box((i-1.5f)*.158f,.12f+h/2,.05f,.124f,h,.09f,White);
                }
                k.Beam(V(-.2f,-.22f,.05f),V(-.52f,.12f,.05f),.14f,White);
            }
        }
        public static void Clinic(Place p)
        {
            Site(p,8,6,Plaster);
            var k=p.K;
            using(k.In(V(0,0,-.17f),90)) Pitch(k,5.67f,7.84f,4.88f,9.64f);
            foreach(int s in Both)
            {
                using(k.In(V(0,0,s>0?5.35f:-5.69f),s>0?0:180))
                {
                    if(s>0) k.Side(15.68f,4.93f,.3f,White,new Gap(0,0,3.21f,2.42f));
                    else k.Wall(0,2.46f,0,15.68f,4.92f,.3f,White);
                    foreach(int u in Both)
                    {
                        k.Box(u*4.58f,.56f,0,6.59f,1.08f,.48f,StonePale);
                        foreach(float a in new[]{3.46f,5.76f}) Pane(k,u*a,2.51f,1.32f,1.99f);
                        if(!Plain) foreach(float a in new[]{1.32f,7.66f}) k.Box(u*a,2.56f,.11f,.26f,4.4f,.28f,Brown);
                    }
                    k.Box(0,4.11f,.15f,15.78f,.47f,.19f,Teal);
                    k.Box(0,4.65f,.1f,15.88f,.32f,.33f,Brown);
                    if(!Plain)
                    {
                        foreach(int u in Both)
                        {
                            k.Box(u*4.59f,2.46f,.13f,.18f,2.83f,.21f,Brown);
                            k.Box(u*4.59f,4.59f,.29f,.32f,.26f,.28f,Oak);
                        }
                    }
                    if(s>0) Leaves(k,0,2.42f,3.03f);
                }
                using(k.In(V(7.69f*s,0,-.17f),s*90))
                {
                    k.Wall(0,2.45f,0,10.74f,4.9f,.3f,White);
                    k.Box(0,.56f,0,10.84f,1.08f,.48f,StonePale);
                    k.Box(0,4.11f,.15f,11.39f,.47f,.19f,Teal);
                    Pane(k,-s*3.75f,2.48f,1.52f,2.01f);
                    for(int i=0;i<3;i++) Pane(k,s*(4.27f-2.33f*i),3.25f,1.32f,.94f);
                }
            }
            using(k.In(V(0,0,5.72f))) Pitch(k,2.19f,.77f,3.68f,5.75f,White,.32f,false);
            if(Plain)
            {
                foreach(int u in Both)
                {
                    k.Box(u*1.98f,1.83f,5.86f,.32f,3.66f,.32f,Brown);
                    using(k.In(V(0,0,u>0?5.52f:-5.86f),u>0?0:180))
                    {
                        Panel(k,0,4.68f,.15f,15.84f,.32f,Brown);
                        foreach(float a in new[]{-7.66f,-4.59f,-1.32f,1.32f,4.59f,7.66f}) Panel(k,a,2.5f,.02f,.21f,4.54f,Brown);
                    }
                }
                Panel(k,0,4.47f,6.7f,1.38f,1.42f,Teal);
                Panel(k,0,4.41f,6.75f,.61f,1,White);
                return;
            }
            using(k.In(V(0,4.47f,6.62f))) Hand(k);
            foreach(int s in Both)
            {
                k.Wall(s*1.98f,1.81f,5.86f,.26f,3.62f,.28f,Brown);
                k.Box(s*1.98f,.47f,5.86f,.49f,.99f,.48f,StoneLight);
                k.Box(s*1.98f,3.46f,5.94f,.28f,.32f,1.31f,Brown);
                k.Wall(4.59f*s,2.17f,1.41f,6.05f,4.34f,.27f,White);
                k.Box(4.59f*s,3.83f,1.41f,6.09f,.32f,.42f,Teal);
                k.Box(4.59f*s,1.02f,1.41f,6.09f,.22f,.41f,Pale);
                k.Box(1.56f*s,2.29f,1.41f,.23f,4.52f,.4f,Brown);
                k.Beam(V(1.56f*s,3.02f,1.41f),V(.54f*s,4.42f,1.41f),.18f,Brown);
                k.Wall(2.26f*s,2.31f,-4.18f,.23f,4.62f,2.78f,StonePale);
                for(int i=0;i<3;i++)
                {
                    float z=-4.43f+i*2.32f;
                    using(k.In(V(6.21f*s,F,z),90*s)) Bed(k,0,true);
                    p.Stand("sleep",6.21f*s,z,-90*s);
                }
                p.Stand("work",4.17f*s,-2.15f,90*s);
            }
            for(int i=-2;i<=2;i++) k.Box(i*3.3f,4.59f,-.17f,.27f,.39f,10.9f,Brown);
            k.Box(0,4.52f,1.41f,15.28f,.35f,.33f,Brown);
            k.Box(0,4.52f,-3.77f,15.28f,.35f,.33f,Brown);
            Lamp(p,0,3.26f,1.41f,4.53f); Lamp(p,0,3.25f,6.48f,3.68f);
            using(k.In(V(0,0,-2.82f))) k.Side(4.55f,4.61f,.23f,White,new Gap(0,0,2.98f,1.96f));
            Bench(p,-4.55f,4.67f,180,4.88f,4);
            k.Wall(4.56f,.69f,3.42f,3.64f,1.02f,.78f,Oak);
            k.Box(4.56f,1.22f,3.42f,3.84f,.16f,.94f,Brown);
            k.Box(4.56f,1.34f,3.42f,.88f,.08f,.62f,Teal);
            k.Box(4.56f,1.4f,3.42f,.78f,.055f,.55f,Plaster);
            k.Box(4.56f,.72f,3.84f,3.44f,.64f,.07f,Pale);
            k.Wall(0,1.53f,-5.16f,4.12f,2.72f,.54f,Oak);
            for(int j=0;j<3;j++)
            {
                float y=.68f+j*.83f;
                k.Box(0,y,-4.81f,4.25f,.11f,.56f,Brown);
                for(int i=-3;i<=3;i++)
                {
                    float a=i*.534f;
                    k.Tube(a,y+.23f,-4.74f,.16f,.36f,j==0?Clay:j==1?Teal:Green,6,.2f);
                    if(j==2) Sprig(k,a,y+.4f,-4.74f,.38f,i%2==0?Leaf:Green);
                    else k.Tube(a,y+.46f,-4.74f,.22f,.12f,Kit.Light,6,.16f);
                }
            }
            foreach(int s in Both)
            {
                k.Box(s*1.69f,2.9f,-2.69f,.85f,.18f,.22f,Brown);
                k.Box(s*1.69f,1.55f,-2.65f,.82f,2.55f,.12f,Teal);
                k.Box(s*1.69f,1.36f,-2.54f,.13f,.18f,.1f,Gold);
                k.Box(s*1.07f,1.57f,-2.78f,.19f,2.96f,.32f,Brown);
                k.Box(s*4.59f,4.32f,-.17f,.17f,.26f,10.9f,Brown);
                k.Box(s*4.59f,4.65f,0,.21f,.51f,.21f,Brown);
                k.Box(s*4.59f,4.65f,-3.77f,.21f,.51f,.21f,Brown);
                Lamp(p,s*4.59f,3.11f,-3.77f,4.32f);
                k.Box(s*6.08f,2.86f,-2.16f,2.95f,.21f,6.97f,Teal);
                k.Box(s*4.64f,2.82f,-2.16f,.12f,.09f,6.97f,Gold);
                for(int i=0;i<3;i++)
                {
                    float z=-4.43f+i*2.32f;
                    k.Box(6.6f*s,.733f,z-.02f,.19f,.08f,1.21f,White);
                    k.Box(7.42f*s,1.57f,z,.15f,1.48f,1.46f,Pale);
                    k.Box(7.31f*s,1.89f,z,.1f,.16f,1.52f,White);
                }
                for(int i=0;i<=3;i++)
                {
                    float z=-5.45f+2.23f*i;
                    k.Wall(s*4.72f,1.57f,z,.11f,2.79f,.12f,Brown);
                    k.Solid(s*6.3f,1.67f,z,1.95f,2.26f,.12f);
                    k.Box(s*4.72f,2.97f,z,.21f,.21f,.21f,Gold);
                    k.Box(s*6.3f,1.67f,z,1.95f,2.26f,.091f,Pale);
                    for(int j=0;j<4;j++)
                        k.Box(s*(5.44f+.42f*j),1.69f,z,.22f,2.29f,.19f,Teal);
                }
            }
            k.Box(0,3.1f,-2.78f,4.56f,.26f,.41f,Brown);
            // Mortar, pestle and folded dressings for the ward.
            Table(k,-3.2f,.74f,2.44f,.77f,.91f);
            k.Tube(-3.72f,1.24f,.7f,.18f,.31f,StoneLight,8,.32f);
            k.Beam(V(-3.72f,1.31f,.68f),V(-3.41f,1.73f,.69f),.105f,Oak);
            for(int i=0;i<3;i++) k.Box(-2.84f,1.17f+i*.14f,.74f,.65f,.15f,.51f,i==1?Mint:White);
            foreach(int s in Both)
            {
                k.Tube(s*3.16f,.435f,6.29f,.32f,.97f,Clay,8,.53f);
                k.Tube(s*3.16f,.95f,6.29f,.58f,.16f,Rust,8);
                k.Solid(s*3.16f,.82f,6.29f,.91f,1.32f,.91f);
                Sprig(k,s*3.16f,1,6.29f,.99f,Green,Lit);
                k.Box(s*1.98f,3.31f,5.86f,.43f,.16f,.41f,Oak);
                k.Beam(V(s*1.98f,2.72f,5.86f),V(s*1.23f,3.68f,5.86f),.17f,Brown);
            }
            p.Stand("work",4.56f,2.41f,0);
            Vestry(p,-6.1f,2.68f,90,Teal,Navy);
            foreach(int s in Both) p.Stand("visit",4.56f+s*.85f,4.43f,180);
        }
    }
}
