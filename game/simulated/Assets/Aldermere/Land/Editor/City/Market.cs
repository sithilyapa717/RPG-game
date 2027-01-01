using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        static void Bread(Kit k,float x,float y,float z)
        {
            k.Ball(x,y+.121f,z,.53f,.285f,.37f,Straw,6,3);
            foreach(int s in S) k.Box(x+s*.105f,y+.246f,z,.037f,.023f,.17f,Cream,Q(0,-23));
        }
        public static void BakeHouse(Place p)
        {
            var k=p.K;
            using(Base(p,5,5.5f,Plank))
            {
                Walls(p,4.2f,Plaster,-1.5f,0,false);
                Front(p,4.2f,Plaster,new Gap(-1.71f,0,2.74f,1.92f),new Gap(2.36f,.95f,2.85f,4.1f));
                Entry(k,-1.71f,5.5f,1.92f,2.74f,Rust,true);
                Upper(p,4.2f,3.18f,.28f,3,Cream);
                Roof(p,7.38f,5.1f,Tile,true,.28f);
                Monitor(k,-1.38f,12.61f,0,2.46f,1.25f,Tile);
                Awning(k,2.31f,3.19f,5.5f,4.86f,Green);
                k.Wall(2.36f,.96f,5.42f,4.48f,.17f,1.02f,Wood);
                k.Tube(2.17f,1.04f,-4.27f,1.81f,2.08f,Brick,12);
                k.Tube(2.17f,2.6f,-4.27f,1.84f,1.12f,Clay,12,.84f);
                Stack(k,2.17f,-4.27f,3.05f,11.37f,1.29f);
                if(Plain){Face(k,2.36f,1.9f,5.38f,4.1f,1.9f,Dark);return;}
                foreach(int s in S)
                {
                    k.Box(2.36f+s*2.1f,1.94f,5.5f,.16f,1.99f,.37f,Timber);
                    k.Box(2.36f+s*1.02f,2.88f,5.94f,2.01f,.13f,1.06f,Oak,Q(9));
                }
                for(int i=-3;i<=3;i++)Bread(k,2.36f+i*.57f,1.05f,5.64f);
                foreach(float x in new[]{1f,2.35f,3.7f})p.Stand("visit",x,6.55f,180);
                Lamp(p,1.36f,2.7f,4);Lamp(p,-1.49f,-1,4);
                Curtain(p,-3.5f,-3.64f);
                k.Solid(2.17f,1.09f,-4.27f,3.36f,2.16f,3.56f);
                k.Wall(2.17f,.44f,-2.39f,2.98f,.88f,1.14f,Stone);
                k.Box(2.17f,1.37f,-2.45f,2.15f,1.08f,.28f,Soot);
                foreach(int s in S)k.Box(2.17f+s*1.17f,1.38f,-2.42f,.33f,1.21f,.66f,Rust);
                k.Box(2.17f,1.99f,-2.51f,2.77f,.27f,.88f,Brick);
                Fires.Hearth(k,2.17f,.88f,-2.08f,1.75f,.44f,.84f);
                k.Beam(V(.46f,.04f,-1.92f),V(.77f,2.14f,-2.25f),.082f,Wood);
                k.Box(.52f,.42f,-1.98f,.43f,.69f,.11f,Plank,Q(-9,0,-9));
                Table(k,1.73f,.67f,2.55f,1.12f,.85f);
                foreach(int s in S)
                {
                    k.Box(1.73f+s*1.21f,.95f,.67f,.12f,.26f,1.11f,Wood);
                    k.Box(1.73f,.95f,.67f+s*.51f,2.42f,.26f,.1f,Wood);
                    k.Ball(1.67f+s*.42f,.94f,.65f,.83f,.34f,.72f,Cream,7,4);
                }
                p.Stand("work",1.73f,-.52f,0);
                p.Stand("work",2.55f,4.29f,0);
                using(k.In(V(4.42f,0,2.54f),-90))
                    Rack(k,0,0,3,4,(i,y)=>{for(int j=-1;j<=1;j++)Bread(k,j*.72f,y,0);},.54f);
                Sack(k,-.04f,-4.67f);Sack(k,.07f,-3.82f);
                foreach(int s in S) Seats(p,-1.83f,1.28f+s*.97f,2,s>0?180:0);
                Table(k,-1.83f,1.28f,1.93f,.78f,.77f);
                Bread(k,-1.83f,.77f,1.28f);
            }
        }
        static void Goods(Kit k,float w,int i,float y)
        {
            if(i%3==0)
            {
                for(int j=-2;j<=2;j++)
                {
                    float x=j*w*.171f;
                    k.Tube(x,y+.14f,0,.13f,.28f,j%2==0?Teal:Green,5,.113f);
                    k.Tube(x,y+.345f,0,.065f,.13f,Gold,5);
                }
            }
            else if(i%3==1)
                for(int j=-2;j<=2;j++)k.Box(j*w*.16f,y+.19f,0,w*.138f,.38f,.39f,j%2==0?Rust:Navy);
            else for(int j=-2;j<=2;j++)k.Tube(j*w*.16f,y+.13f,0,.13f,.46f, j%2==0?Cream:Straw,6,-1,Q(90));
        }
        public static void ShopHouse(Place p)
        {
            var k=p.K;
            using(Base(p,4.25f,5.25f,Plank))
            {
                Walls(p,4.2f,Cream,99,0,false);
                Front(p,4.2f,Cream,new Gap(0,0,2.87f,1.84f),new Gap(-2.68f,.81f,3.11f,2.26f),new Gap(2.68f,.81f,3.11f,2.26f));
                Entry(k,0,5.25f,1.84f,2.87f,Plum);
                Upper(p,4.2f,3.2f,.47f,3,Cream);
                Upper(p,7.4f,3.15f,.47f,2,Cream,false,true);
                Roof(p,10.55f,5.09f,Tile,false,.47f);
                foreach(int s in S)
                {
                    Lights(k,s*2.68f,5.25f,2.26f,.81f,2.3f,2);
                    Awning(k,s*2.68f,3.39f,5.25f,2.78f,Green);
                    if(Plain)continue;
                    k.Wall(s*2.68f,.46f,4.67f,2.29f,.92f,.69f,Timber);
                    using(k.In(V(s*2.68f,.92f,4.78f),0,1.18f))Goods(k,2.26f,s>0?0:2,0);
                }
                if(Plain)return;
                Lamp(p,.16f,2.91f,4);Lamp(p,1,-2.42f,4);
                Curtain(p,-1.48f,-3.43f);
                Counter(k,-.29f,-.26f,4.26f);
                p.Stand("work",-.54f,-1.33f,0);
                foreach(float a in new[]{-1.61f,-.29f,1.03f})p.Stand("visit",a,.81f,180);
                Scales(k,-.8f,1.11f,-.26f);Pen(k,.71f,1.11f,-.26f);
                Rack(k,1.61f,-4.69f,4.16f,6,(i,y)=>Goods(k,4.16f,i,y),.604f);
                using(k.In(V(3.69f,0,-2.15f),-90))
                    Rack(k,0,0,3.91f,6,(i,y)=>Goods(k,3.91f,i+1,y),.604f);
                Table(k,2.33f,-2.44f,1.5f,.89f,.84f);
                Pen(k,2.14f,.84f,-2.44f);
                p.Stand("work",2.25f,-1.39f,180);
                Seats(p,2.36f,-3.36f,1);
            }
        }
        public static void Tavern2(Place p)
        {
            var k=p.K;
            using(Base(p,6,6.5f))
            {
                Walls(p,4.6f,Cream);
                Front(p,4.6f,Cream,new Gap(0,0,2.85f,2.21f));
                Entry(k,0,6.5f,2.21f,2.85f,Green);
                Upper(p,4.6f,3.33f,.64f,4,Cream);
                Roof(p,7.93f,5.39f,Rust,false,.64f);
                foreach(int s in S)Window(k,3.93f*s,1.07f,6.5f,.82f,1.68f,3);
                Hearth(k,3.86f,-5.31f,11,false);
                using(k.In(V(0,3.54f,6.92f)))
                {
                    k.Tube(0,0,0,.52f,.66f,Oak,10,-1,Q(90));
                    k.Tube(0,0,.33f,.53f,.08f,Iron,10,-1,Q(90));
                    k.Tube(0,0,.38f,.44f,.04f,Plank,10,-1,Q(90));
                    foreach(int s in S) k.Box(.34f*s,.4f,0,.08f,.84f,.1f,Iron);
                }
                if(Plain)return;
                foreach(int s in S) Face(k,s*.21f,3.54f,7.324f,.045f,.73f,Iron);
                Face(k,0,3.54f,7.325f,.05f,.88f,Wood);
                Table(k,-.17f,-4.34f,2.27f,.51f,1.1f);
                for(int i=0;i<5;i++)k.Tube(-.98f+i*.39f,1.26f,-4.34f,.11f,.32f,Gold,6);
                Curtain(p,-2.52f,-4.67f);
                Lamp(p,-1.8f,-1.25f,4.4f);Lamp(p,2.54f,2.24f,4.4f);
                Counter(k,-1.62f,-1.42f,4.96f);
                foreach(int s in S)
                {
                    p.Stand("work",-1.62f+s*1.1f,-2.49f,0);
                    p.Stand("visit",-1.62f+s*1.1f,-.36f,180);
                    Barrel(k,-.26f+s*.54f,-5.57f);
                }
                for(int i=0;i<5;i++)k.Tube(-3+i*.67f,1.23f,-1.47f,.11f,.26f,Brass,6);
                foreach(var a in new[]{(-2.62f,1.66f),(-2.62f,4.77f),(3.49f,3.98f),(3.49f,.39f)})
                {
                    float x=a.Item1,z=a.Item2;
                    k.Tube(x,.78f,z,.78f,.13f,Plank,10);
                    k.Tube(x,.36f,z,.38f,.74f,Wood,6,.18f);
                    k.Solid(x,.43f,z,1.33f,.86f,1.33f);
                    GuildSquare.Jug(k,x+.13f,.845f,z-.09f,x<0?Teal:Clay,x*40);
                    GuildSquare.Laid(k,x,.845f,z,.5f,3,x<0?90:0,(int)(z*3)+5);
                    for(int j=0;j<3;j++)
                    {
                        float t=(j*120+(x<0?90:0))*Deg2Rad;
                        float u=x+Sin(t)*1.17f,v=z+Cos(t)*1.17f;
                        k.Tube(u,.39f,v,.29f,.12f,Oak,7);
                        k.Wall(u,.18f,v,.35f,.36f,.35f,Wood);
                        p.Stand("sit",u,v,t*Rad2Deg+180);
                    }
                }
                Seats(p,5.37f,-2.87f,2,-90);
                // Kegs behind the counter, food out of reach of the mice, and the day's dishes by the door.
                for(int i=0;i<2;i++)GuildSquare.Keg(k,-4.95f+i*.76f,.2f,-5.95f);
                k.Solid(-4.57f,.6f,-5.95f,1.6f,.8f,.74f);
                k.Box(-1.8f,4.47f,-2.7f,7.4f,.2f,.2f,Timber);
                for(int i=0;i<6;i++)GuildSquare.Ham(k,-4.6f+i*1.1f,4.38f,-2.7f,i%3);
                GuildSquare.Hooks(k,-5.78f,2.02f,3.2f,90,Green,0,Brown,Navy);
                GuildSquare.Mug(k,.3f,1.1f,-1.3f,Oak,1,30);GuildSquare.Mug(k,.48f,1.1f,-1.52f,Clay,1,140);GuildSquare.Plate(k,-3.7f,1.1f,-1.3f,0,10);
                using(k.In(V(5.78f,0,2.2f),-90))
                {
                    k.Box(0,1.75f,.03f,1.3f,.95f,.06f,Timber);
                    k.Box(0,1.75f,.065f,1.16f,.81f,.02f,Plank);
                    for(int i=0;i<5;i++)k.Box(-.38f+i%3*.37f,1.95f-i/3*.39f,.08f,.25f,.28f,.008f,i%2==0?Cream:Sand,Quaternion.Euler(0,0,i*41%11-5));
                }
                GuildSquare.Broom(k,5.5f,.2f,-.9f,.2f,.1f);
                k.Wall(1.39f,.16f,-4.72f,2.1f,.32f,2.89f,Plank);
                p.Floor(1.39f,-4.72f,1.05f,1.445f,.52f);
                k.Box(1.39f,1.82f,-6.14f,2.13f,3.35f,.13f,Plum);
                k.Box(1.39f,3.53f,-6.08f,2.45f,.15f,.21f,Gold);
            }
        }
    }
}
