using UnityEngine;
using static UnityEngine.Mathf;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Quarter
    {
        sealed partial class House
        {
            void Weather(float half,int side)
            {
                int seed=(int)use+side+2;
                foreach(int s in Both)
                {
                    float edge=s*(half-.43f);
                    Face(edge,.23f,.078f,.83f,.31f,StoneLight);
                    Face(edge-s*.81f,.21f,.079f,.67f,.26f,StoneDark);
                    Face(edge-.23f*s,.52f,.08f,.59f,.219f,StonePale);
                    if((seed+s+2)%3!=0)
                    {
                        Face(edge,.101f,.101f,.68f,.13f,Green);
                        Face(edge-s*.18f,.177f,.121f,.23f,.106f,Green);
                    }
                    if(use==Use.Forge)
                    {
                        for(int j=0;j<4;j++) Face(edge-s*(j%2)*.29f,.84f+.46f*j,.021f,.52f,.39f,
                                                    (j+seed)%2==0?Stone:StonePale);
                    }
                }
                if(use==Use.Store)
                    for(int i=-9;i<=9;i++)
                    {
                        float x=i*(half-.26f)/9;
                        if(side!=0 || Abs(x)>1.42f) Face(x,2.52f,.023f,.036f,2.88f,Wood);
                    }
            }

            void Shoe(float x,float y,float z,float scale)
            {
                using(k.In(V(x,y,z),0,scale))
                {
                    Vector3 Point(int i) => V(.45f*Sin(i*.55f),-.51f*Cos(i*.55f),0);
                    for(int i=-4;i<4;i++) k.Beam(Point(i),Point(i+1),.172f,Steel,.182f);
                    foreach(int s in Both)
                    {
                        k.Box(s*.36f,.31f,0,.254f,.18f,.204f,Steel);
                        k.Box(.39f*s,-.23f,.073f,.086f,.086f,.079f,Brass);
                    }
                }
            }

            void Goods()
            {
                if(use==Use.Forge)
                {
                    Shoe(2.05f,2.688f,1.104f,.838f);
                    foreach(int s in Both) k.Box(2.05f+s*.301f,2.986f,1.091f,.046f,.302f,.059f,Iron);
                }
                if(use==Use.Baker)
                {
                    foreach(int s in Both)
                    {
                        float x=2.57f+s*1.17f;
                        k.Box(x,1.71f,-.09f,.14f,1.56f,.36f,frame);
                        k.Beam(V(x,2.24f,0),V(x,2.57f,1.11f),.1f,frame);
                    }
                    k.Box(2.57f,2.54f,-.09f,2.67f,.26f,.38f,frame);
                    k.Box(2.57f,2.56f,1.035f,3.02f,.081f,.076f,frame);
                }
                if(use==Use.Loom)
                {
                    k.Box(2.68f,2.38f,.192f,2.46f,.084f,.109f,Wood);
                    foreach(int s in Both)
                    {
                        float x=2.68f+s*.82f;
                        k.Box(x,2.38f,.13f,.112f,.136f,.28f,Brass);
                        k.Box(x,1.87f,.204f,.57f,1.097f,.116f,s<0?Teal:Plum);
                        Face(x,1.46f,.284f,.57f,.084f,Gold);
                    }
                    foreach(int s in Both)
                    {
                        float x=2.34f+s*.363f,h=s<0?.53f:.82f;
                        k.Tube(x,h*.36f,.56f,.239f,h*.82f,Clay,8,.345f);
                        k.Tube(x,h*.875f,.56f,.345f,h*.21f,Brick,8,.269f);
                        k.Tube(x,h,.56f,.269f,.067f,Clay,8);
                        k.Tube(x,h+.034f,.56f,.22f,.022f,s<0?Teal:Red,8);
                        k.Solid(x,h/2,.56f,.61f,h,.61f);
                    }
                }
                if(use==Use.Post)
                {
                    k.Box(2.43f,1.116f,.384f,.631f,.037f,.38f,White,Quaternion.Euler(0,12,0));
                    k.Tube(3.35f,1.22f,.38f,.126f,.24f,Navy,7,.082f);
                    k.Beam(V(3.35f,1.29f,.38f),V(3.68f,1.991f,.38f),.035f,Gold);
                    k.Beam(V(3.49f,1.58f,.38f),V(3.68f,1.991f,.38f),.101f,Plaster,.208f);
                }
                if(home)
                {
                    float x=use==Use.Sage?-2.16f:2.1f;
                    k.Wall(x,-.279f,.435f,1.77f,1.39f,.57f,Wood);
                    k.Box(x,.415f,.435f,1.86f,.116f,.63f,Oak);
                    for(int i=-2;i<=2;i++)
                    {
                        float u=x+i*.314f;
                        k.Ball(u,.52f,.452f,.46f,.55f+.147f*Sin(i+roof),.51f,Green,5,3);
                        k.Ball(u,.715f+.046f*Cos(i),.56f,.18f,.21f,.207f,use==Use.Sage?Gold:Red,5,3);
                    }
                }
            }

            void DressRoom()
            {
                if(use==Use.Post)
                {
                    k.Box(-.59f,1.85f,-3.429f,3.88f,1.98f,.163f,Dark);
                    for(int i=0;i<5;i++)
                        k.Box(-.59f,1.02f+i*.44f,-3.28f,4.06f,.087f,.482f,Oak);
                    for(int i=-3;i<=3;i++)
                        k.Box(-.59f+i*.64f,1.9f,-3.27f,.084f,1.85f,.42f,Wood);
                    for(int i=0;i<6;i++) for(int j=0;j<4;j++)
                    {
                        if((i+j*3)%5==0) continue;
                        float x=-2.19f+i*.64f, y=1.16f+j*.44f;
                        k.Box(x,y,-3.173f,.432f,.219f,.26f,i%2==0?White:Sand);
                        Face(x,y,-3.02f,.089f,.084f,Red);
                    }
                    k.Solid(-.59f,1.9f,-3.27f,4,1.91f,.468f);
                }
                if(use==Use.Forge)
                {
                    k.Box(-2.67f,2.07f,-3.419f,2.59f,.239f,.193f,Wood);
                    for(int i=-2;i<=2;i++)
                    {
                        float x=-2.67f+i*.446f;
                        k.Box(x,2.07f,-3.24f,.118f,.12f,.24f,Iron);
                        k.Box(x,1.76f,-3.19f,.088f,.82f,.087f,Oak);
                        k.Box(x,2.1f,-3.19f,.323f,.16f,.19f,Steel);
                    }
                }
                if(use==Use.Store)
                {
                    foreach(int s in Both)
                    {
                        k.Crate(3.43f*s,.1f,2.54f,1.23f);
                        k.Solid(3.43f*s,.715f,2.54f,1.23f,1.23f,1.23f);
                        k.Sack(3.43f*s,1.34f,2.54f);
                    }
                }
                if(use==Use.Baker) Shelf(4.2f,1.54f,1.51f,-90,2.6f);
                if(inn)
                {
                    Shelf(0,1.23f,-3.5f,0,2.12f);
                    foreach(int s in Both)
                    {
                        k.Barrel(s*1.63f,.1f,-3.01f,.414f,1.24f);
                        k.Solid(s*1.63f,.72f,-3.01f,.81f,1.24f,.81f);
                    }
                }
                if(home)
                {
                    foreach(int s in Both)
                    {
                        float x=s*1.94f;
                        k.Box(x,2.84f,-2.68f,1.79f,.117f,.269f,frame);
                        k.Box(x+s*.71f,1.84f,-2.681f,.32f,2.08f,.128f,cloth);
                        k.Box(x+s*.71f,1.73f,-2.681f,.349f,.106f,.179f,Gold);
                    }
                    k.Box(-2.01f,.961f,2.33f,.51f,.036f,.829f,cloth);
                    k.Tube(-2.01f,1.064f,2.33f,.129f,.19f,Straw,8,.251f);
                    k.Tube(-2.01f,1.16f,2.33f,.207f,.02f,Brick,8);
                }
            }
        }
    }
}
