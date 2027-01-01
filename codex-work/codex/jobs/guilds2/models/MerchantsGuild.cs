using UnityEngine;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        public static void MerchantsGuild(Place p)
        {
            var k=p.K;
            p.Size(11,7.5f);
            Base(p,0,0,21.98f,14.98f,.2f,StonePale);
            // The weigh house and carriage shed share an open colonnade at x=5.45.
            k.Wall(-2.7f,3.28f,-7.28f,16.42f,6.16f,.34f,StoneLight);
            k.Wall(-10.73f,3.28f,0,.34f,6.16f,14.24f,StoneLight);
            k.Wall(5.45f,3.28f,-5.02f,.36f,6.16f,4.59f,StoneLight);
            foreach(float x in new[]{-10.68f,-5.36f,1.16f,5.45f})
            {
                ExchangePillar(k,x,7.11f,6.36f);
                if(!Plain) Lantern(p,x,3.35f,7.67f,4.43f);
                k.Box(x,4.43f,7.48f,.15f,.14f,.79f,Iron);
            }
            foreach(float z in new[]{-7.06f,-2.66f,2.21f,7.11f})
            {
                if(z>-7 && z<7)ExchangePillar(k,5.45f,z,6.36f);
                ExchangePillar(k,10.7f,z,4.98f);
                k.Beam(V(5.34f,6.19f,z),V(10.69f,4.82f,z),.27f,Timber);
                k.Beam(V(10.7f,4.12f,z),V(9.52f,5.06f,z),.22f,Wood);
            }
            k.Box(10.7f,4.82f,0,.53f,.38f,15.38f,Timber);
            k.Box(8.04f,5.83f,0,6.24f,.35f,15.8f,Rust,Quaternion.Euler(0,0,-14.35f));
            k.Box(10.99f,5.02f,0,.31f,.41f,15.83f,Dark);
            if(Plain) k.Box(-2.62f,6.22f,0,16.99f,.48f,15.46f,Dark);
            else foreach(int s in Both)
            {
                k.Box(-2.66f,6.22f,s*7.38f,16.99f,.48f,.71f,Dark);
                k.Box(-2.66f+8.12f*s,6.22f,0,.73f,.48f,14.1f,Dark);
            }
            // A second, glazed lantern running the length of the exchange.
            HipExchange(k,6.43f,8.74f,7.89f,2.69f,4.11f,4.53f,Tile);
            if(Plain)k.Box(-2.66f,9.99f,0,8.22f,1.82f,9.06f,Cream);
            else foreach(int s in Both)
            {
                k.Box(-2.66f,9.99f,4.43f*s,8.22f,1.82f,.2f,Cream);
                k.Box(-2.66f+4.01f*s,9.99f,0,.2f,1.82f,8.66f,Cream);
                using(k.In(V(-2.66f,0,4.33f*s),s<0?0:180))
                    for(int i=-2;i<=2;i++) Pane(k,i*1.47f,9.41f,0,1.06f,1.15f,false);
                using(k.In(V(-2.66f+3.91f*s,0,0),-90*s))
                    for(int i=-2;i<=2;i++) Pane(k,i*1.6f,9.41f,0,1.16f,1.15f,false);
            }
            HipExchange(k,10.91f,4.57f,4.96f,2.56f,0,1.44f,Slate);
            foreach(int s in Both)
            {
                using(k.In(V(-2.66f,0,s*4.53f),s<0?180:0))
                    for(int i=-2;i<=2;i++) Pane(k,i*1.47f,9.41f,0,1.06f,1.15f,false);
                using(k.In(V(-2.66f+s*4.11f,0,0),s*90))
                    for(int i=-2;i<=2;i++) Pane(k,i*1.6f,9.41f,0,1.16f,1.15f,false);
                if(Plain)continue;
                k.Box(-2.66f,9.18f,4.54f*s,8.52f,.23f,.25f,Dark);
                k.Box(-2.66f+s*4.13f,9.18f,0,.25f,.23f,9.21f,Dark);
                k.Box(-2.66f,10.85f,4.54f*s,8.52f,.22f,.25f,Gold);
                k.Box(-2.66f+s*4.13f,10.85f,0,.25f,.22f,9.21f,Gold);
            }
            k.Box(-2.66f,13.47f,0,.39f,.36f,3.36f,Brass);
            foreach(float z in new[]{-5.23f,-.68f,4.45f})
            {
                using(k.In(V(-10.9f,0,z),-90))Pane(k,0,1.46f,0,2.44f,2.87f,true,true);
                if(!Plain)using(k.In(V(-10.56f,0,z),90))Pane(k,0,1.46f,0,2.44f,2.87f,true,true);
            }
            for(int i=0;i<3;i++)using(k.In(V(-8.04f+5.45f*i,0,-7.45f),180))
            {
                foreach(int s in Both) Pane(k,s*.87f,1.45f,0,1.26f,2.63f,i!=0,true);
                k.Box(0,.71f,0,5.44f,1.02f,.23f,Stone);
            }
            foreach(float x in new[]{-10.72f,-5.44f,.02f,5.45f})
                ExchangePillar(k,x,-7.22f,6.36f);
            k.Box(-2.62f,5.35f,7.13f,16.82f,1.42f,.53f,Oak);
            foreach(float x in new[]{-8.02f,-2.1f,3.31f})
                foreach(int s in Both) k.Beam(V(x+s*1.96f,3.61f,7.12f),V(x+s*.76f,4.81f,7.12f),.31f,Timber);
            foreach(int s in Both)
            {
                float x=s<0?-8.02f:3.31f;
                k.Box(x,4.72f,7.53f,3.92f,.24f,1.45f,Green,Quaternion.Euler(16,0,0));
                for(int j=-2;j<=2;j++)
                    k.Box(x+j*.76f,4.34f,8.19f,.76f,.46f,.12f,j%2==0?Green:Straw);
            }
            using(k.In(V(-2.1f,5.94f,8.06f)))
            {
                k.Box(0,0,-.29f,5.45f,2.58f,.96f,Dark);
                Face(k,0,0,.212f,5.12f,2.35f,Green);
                ScaleSign(k);
            }
            if(Plain)
            {
                k.Box(-2.64f,3.1f,-2.7f,15.96f,5.9f,.32f,StoneLight);
                foreach(float x in new[]{-7.93f,-1.82f,3.53f}) Face(k,x,1.6f,-2.51f,1.88f,2.83f,Dark);
                foreach(float x in new[]{1.63f,-6.63f})k.Box(x,.73f,2.87f,.88f,1.06f,6.96f,Wood);
                return;
            }
            Deck(k,-2.7f,.223f,0,15.57f,14.19f,Plank);
            Deck(k,-2.09f,.246f,2.35f,3.11f,9.49f,Green);
            foreach(int s in Both)Deck(k,-2.09f+s*1.39f,.268f,2.35f,.078f,9.49f,Gold);
            foreach(float z in new[]{-5.39f,-2.69f,.26f,3.43f,6.15f})
            {
                k.Box(-2.64f,5.84f,z,16.21f,.36f,.34f,Wood);
                if(z>0) Lantern(p,-2.1f,4.49f,z,5.88f);
            }
            for(int i=0;i<3;i++)
                ContractRoom(p,i);
            foreach(float z in new[]{.78f,4.96f})
            {
                Counter(p,-6.63f,z,90,2.58f,1,2);
                Counter(p,1.63f,z,-90,2.58f,1,2);
                using(k.In(V(-6.63f,1.27f,z),90)) Scale(k);
                using(k.In(V(1.63f,1.27f,z),-90)) Samples(k,z>2);
            }
            // Staff access from two blind recesses. The full cart track remains clear.
            Curtain(p,-8.91f,-.65f,90,Green);
            Curtain(p,-8.91f,3.74f,90,Rust);
            Loading(p);
        }
        static void ExchangePillar(Kit k,float x,float z,float top)
        {
            if(Plain){DistantPost(k,x,.2f,top,z,.59f,StonePale);return;}
            k.Wall(x,(top+.2f)/2,z,.58f,top-.2f,.58f,StonePale);
            k.Box(x,.68f,z,.82f,.96f,.79f,Stone);
            k.Box(x,top-.37f,z,.9f,.57f,.87f,Cream,null,1.25f);
            foreach(float y in new[]{1.19f,top-.74f})k.Box(x,y,z,.77f,.17f,.79f,Brass);
        }
        static void HipExchange(Kit k,float y,float w,float d,float rise,float a,float b,int colour)
        {
            foreach(int s in Both)using(k.In(V(-2.66f,y,0),s>0?0:180))
            {
                var l=V(-w,0,d);var r=V(w,0,d);var t=V(a,rise,b);
                k.Quad(l,r,t,V(-a,rise,b),colour);
                k.Quad(r,V(w,0,-d),V(a,rise,-b),t,colour);
                k.Box(0,0,d,w*2+.18f,.23f,.21f,Bark);
                k.Box(w,0,0,.21f,.23f,d*2,Bark);
                if(!Plain)
                {
                    k.Quad(V(-a,rise,b),t,r,l,Oak);
                    k.Quad(t,V(a,rise,-b),V(w,0,-d),r,Oak);
                }
                k.Beam(r,t,.16f,Brick);
                k.Beam(l,V(-a,rise,b),.16f,Brick);
            }
        }
        static void ScaleSign(Kit k)
        {
            Face(k,0,-.18f,.234f,.13f,1.68f,Gold);
            Face(k,0,.55f,.234f,3.54f,.14f,Gold);
            Face(k,0,-.93f,.234f,1.17f,.14f,Gold);
            foreach(int s in Both)
            {
                float x=s*1.43f;
                foreach(int t in Both)Stripe(k,x,.55f,x+t*.62f,-.44f,.234f,.08f,Gold);
                k.Quad(V(x-.46f,-.72f,.234f),V(x+.46f,-.72f,.234f),V(x+.68f,-.43f,.234f),V(x-.68f,-.43f,.234f),Gold);
            }
        }
        static void Scale(Kit k)
        {
            k.Tube(0,.08f,0,.31f,.16f,Iron,8);
            k.Box(0,.74f,0,.104f,1.46f,.11f,Brass);
            k.Box(0,1.43f,0,2.12f,.092f,.1f,Gold);
            foreach(int s in Both)
            {
                float x=.84f*s;
                foreach(int t in Both) k.Beam(V(x,1.44f,0),V(x+t*.35f,.52f,0),.033f,Iron);
                k.Tube(x,.43f,0,.25f,.17f,Brass,8,.41f);
                k.Tube(x,.57f,0,.13f,.14f,s>0?Iron:Gold,6);
            }
        }
        static void Samples(Kit k,bool cloth)
        {
            for(int i=-2;i<=2;i++)
            {
                float x=i*.53f;
                if(cloth)
                {
                    k.Tube(x,.22f,0,.218f,.79f,new[]{Rust,Green,Plum,Teal,Navy}[i+2],8,-1,Quaternion.Euler(90,0,0));
                    k.Tube(x,.22f,.41f,.12f,.04f,Sand,7,-1,Quaternion.Euler(90,0,0));
                }
                else
                {
                    k.Box(x,.12f,0,.46f,.24f,.65f,Wood);
                    k.Box(x,.27f,0,.4f,.13f,.59f,i<0?Steel:i==0?Brass:Iron,null,.7f);
                }
            }
        }
        static void ContractRoom(Place p,int i)
        {
            var k=p.K;
            float x=-8+5.35f*i;
            using(k.In(V(x,.2f,-2.7f)))
            {
                if(i==0)using(k.In(V(0,0,-4.41f)))foreach(int t in Both)Pane(k,t*.87f,1.25f,0,1.26f,2.63f,false,true);
                if(i>0)k.Wall(-2.675f,2.96f,-2.2f,.22f,5.92f,4.4f,Plaster);
                float entry=i==0?.07f:.83f;
                k.Side(5.35f,5.89f,.29f,StoneLight,new Gap(entry,0,2.86f,1.88f));
                Entry(k,entry,0,.16f,1.88f,2.86f,i==0?Iron:Green);
                k.Box(0,3.74f,.2f,5.34f,.19f,.21f,Wood);
                k.Box(.05f,4.23f,.2f,2.26f,.89f,.14f,i==0?Iron:Green);
                for(int j=0;j<=i;j++)k.Box(.05f+j*.36f-i*.18f,4.22f,.3f,.14f,.52f,.08f,Gold);
                if(i==0)
                {
                    foreach(int t in Both)
                    {
                        k.Wall(t*1.83f,.46f,-2.52f,1,.92f,2.63f,Dark);
                        k.Box(t*1.83f,.91f,-2.52f,1.07f,.15f,2.72f,Iron);
                        k.Box(t*1.28f,.73f,-2.52f,.11f,.39f,.35f,Brass);
                        k.Box(t*1.21f,.76f,-2.52f,.056f,.14f,.066f,Soot);
                        for(int n=0;n<3;n++)
                            k.Box(t*1.83f,1.05f+n*.13f,-2.13f,.46f,.13f,.31f,Gold,null,.82f);
                        for(int j=-1;j<=1;j++)k.Box(t*1.83f,.99f,-2.52f+.8f*j,1.06f,.18f,.08f,Brass);
                    }
                    foreach(int t in Both)
                        for(int j=-1;j<=1;j++)
                        {
                            k.Box(.87f*t+j*.31f,2.45f,-4.31f,.068f,2.59f,.09f,Iron);
                            k.Box(.87f*t+j*.31f,2.45f,-4.85f,.068f,2.59f,.09f,Iron);
                        }
                    k.Box(-1.6f,1.67f,.42f,1.31f,1.41f,.17f,Iron);
                    k.Tube(-1.6f,1.67f,.54f,.47f,.14f,Brass,8,-1,Quaternion.Euler(90,0,0));
                    p.Stand("guard",-1.35f,.97f,0);
                }
                else
                {
                    k.Wall(-.77f,.77f,-2.23f,2.62f,.15f,1.06f,Oak);
                    foreach(int t in Both)k.Box(-.77f+t,.36f,-2.23f,.2f,.72f,.92f,Timber);
                    Deck(k,-.77f,.867f,-2.23f,1.3f,.72f,Cream);
                    k.Tube(-1.59f,.96f,-2.23f,.11f,.24f,Ink,7);
                    p.Stand("work",-.77f,-3.32f,0);p.Stand("visit",-.77f,-1.09f,180);
                    using(k.In(V(0,0,-4.41f)))foreach(int t in Both)Pane(k,t*.87f,1.25f,0,1.26f,2.63f,true,true);
                }
                Lantern(p,0,4,-2.69f,5.72f);
            }
        }
        static void Loading(Place p)
        {
            var k=p.K;
            foreach(int s in Both)Deck(k,8.03f+.88f*s,.222f,0,.18f,14.6f,Stone);
            k.Wall(5.38f,.47f,.1f,1.03f,.54f,4.21f,Stone);
            for(int i=-1;i<=1;i++)
            {
                k.Crate(5.37f,.74f,i*1.17f,.91f);
                k.Solid(5.37f,1.19f,i*1.17f,.93f,.93f,.93f);
            }
            p.Stand("work",4.11f,.25f,90);
            foreach(float z in new[]{-.95f,2.21f,4.95f})k.Box(5.99f,5.78f,z,.15f,.98f,.17f,Iron);
            k.Box(5.99f,5.31f,1.91f,.33f,.38f,6.62f,Timber);
            k.Tube(5.99f,5,3.78f,.31f,.37f,Brass,9,-1,Quaternion.Euler(0,0,90));
            k.Box(5.99f,3.31f,3.78f,.05f,3.11f,.05f,Iron);
            k.Beam(V(5.99f,1.76f,3.78f),V(5.89f,1.91f,3.78f),.087f,Iron);
        }
    }
}
