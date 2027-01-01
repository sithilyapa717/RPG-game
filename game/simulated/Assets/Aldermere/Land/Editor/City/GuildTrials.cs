using UnityEngine;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        // The badge repeats at both ends of the exam walk.
        internal static void Dividers(Kit k,float x,float y,float z,float scale)
        {
            using(k.In(V(x,y,z),0,scale))
            {
                foreach(int s in Both) Stripe(k,0,.56f,.52f*s,-.46f,.022f,.13f,Gold);
                if(!Plain)k.Tube(0,.56f,.058f,.16f,.08f,Gold,7,-1,Quaternion.Euler(90,0,0));
            }
        }
        static void Colours(Kit k,float x)
        {
            using(k.In(V(x,0,10.68f)))
            {
                k.Box(0,10.91f,-.11f,2.08f,.18f,.44f,Brass);
                if(Plain)Face(k,0,8.77f,.055f,1.75f,4.24f,Teal);
                else k.Box(0,8.77f,0,1.75f,4.24f,.11f,Teal);
                foreach(int s in Both)
                {
                    Vector3 a=V(s*.875f,6.67f,.055f),b=V(0,6.67f,.055f),c=V(s*.875f,5.9f,.055f);
                    k.Tri(a,b,c,Teal);k.Tri(b,a,c,Teal);
                }
                Dividers(k,0,9.44f,.056f,1.1f);
                for(int j=0;j<3;j++)foreach(int s in Both)
                    Stripe(k,0,8.45f-j*.46f,.54f*s,8.12f-j*.46f,.077f,.11f,Gold);
            }
        }
        static void FieldOffice(Place p)
        {
            var k=p.K;
            Counter(p,10.95f,2.34f,180,3.19f,1,2);
            using(k.In(V(10.95f,0,2.34f),180))
            {
                for(int i=0;i<3;i++)
                {
                    k.Box(-.92f,1.34f+i*.14f,0,.8f,.14f,.6f,i==1?Plum:Navy);
                    foreach(int s in Both)Stripe(k,0,.84f-i*.16f,s*.2f,.73f-i*.16f,.44f,.065f,Gold);
                }
                Deck(k,.48f,1.29f,0,.85f,.6f,Sand);
                k.Tube(.61f,1.42f,.06f,.12f,.3f,Brass,6);
            }
            // The chart ends before the side jamb. The passage leads behind the firing line.
            using(k.In(V(14,0,5.45f),90))
            {
                foreach(int s in Both) k.Box(s*1.23f,1.81f,0,.14f,3.22f,.48f,Timber);
                k.Box(0,3.58f,.04f,2.85f,.32f,.49f,Timber);
                k.Box(0,4.37f,0,1.46f,1.35f,.48f,Teal);
                Dividers(k,0,4.29f,.24f,.89f);
                using(k.In(V(0,0,-.24f),180))Dividers(k,0,4.29f,0,.89f);
            }
            // The register hangs in sight of both the training passage and the main aisle.
            using(k.In(V(10.95f,3.82f,2.34f),180))
            {
                k.Box(0,0,0,2.61f,.96f,.16f,Navy);
                foreach(int s in Both)k.Box(s*1.04f,.94f,0,.06f,1.05f,.06f,Brass);
                for(int i=-1;i<=1;i++)
                {
                    Face(k,i*.76f,0,.103f,.62f,.81f,i<0?Green:i>0?Plum:Rust);
                    for(int j=0;j<=i+1;j++)foreach(int t in Both)
                        Stripe(k,i*.76f,.3f-j*.2f,i*.76f+t*.22f,.18f-j*.2f,.125f,.065f,Gold);
                }
            }
            // Triage at the hearth end, screened from drinkers yet visible to the healer.
            Bed(k,-4.86f,.2f,-9.11f,90,Teal);
            k.Wall(-6.63f,.66f,-8.72f,.85f,.92f,1.64f,Oak);
            k.Tube(-6.63f,1.24f,-8.31f,.24f,.24f,Cream,8,.32f);
            for(int i=0;i<3;i++)k.Tube(-6.89f+i*.25f,1.34f,-9.1f,.11f,.44f,White,6);
            k.Wall(-5.62f,1.22f,-7.57f,2.94f,2.04f,.14f,Teal);
            foreach(int s in Both)k.Box(-5.62f+s*1.47f,1.35f,-7.57f,.13f,2.31f,.2f,Bark);
            k.Box(-5.62f,2.29f,-7.57f,3.22f,.13f,.23f,Oak);
            Face(k,-5.62f,1.26f,-7.478f,.1f,1.11f,White);
            foreach(int s in Both) Stripe(k,-5.62f,1.1f,-5.62f+s*.44f,1.54f,-7.478f,.24f,Mint);
            p.Stand("work",-3.76f,-7.81f,210);
            // Reward weights and coin tray on the receiving side of the specimen desk.
            k.Box(8.97f,1.33f,-6.25f,.61f,.16f,.64f,Bark);
            for(int j=0;j<2;j++)k.Tube(8.85f+j*.24f,1.51f,-6.21f,.11f,.2f,Gold,7);
        }
    }
}

