using UnityEngine;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using System;
static class Square
{
    public static void Preview()
    {
        var scene = new Scene();
        void Add(Action<Place> model,float x,float z,float turn=0)
        {
            var p=new Place(); model(p);
            scene.Add(p.K.Bake("civic"),new Vector3(x,0,z),turn);
        }
        var paving = new Kit();
        paving.Box(0,-.52f,0,140,1,140,Kit.StoneLight);
        paving.Box(0,-.10f,2,52,.2f,7,Kit.StonePale);
        foreach(int s in new[]{-1,1}){
            paving.Box(s*14,-.10f,22,7,.2f,33,Kit.StonePale);
            paving.Box(s*10.32f,-.11f,22,.33f,.2f,33,Kit.Stone);
        }
        scene.Add(paving.Bake("paving"),Vector3.zero,0);
        Add(Civic.TownHall,0,-7.5f);
        Add(Civic.CourtHall,-24,-7.5f);
        Add(Civic.LanternHouse,21,-6.5f);
        Add(Civic.MarketHall,21,17,-90);
        Add(Civic.Fountain,-5.5f,16);
        Add(Civic.NoticeBoard,9,3,-27);
        Add(Civic.WellHouse,10,13);
        Add(Civic.LampPost,-11,7);
        Add(Civic.LampPost,12,6);
        Add(Civic.StoneBench,-6,11,9);
        Add(Civic.StoneBench,-10,17,80);
        Add(Civic.GuardPost,-21,12,90);
        // Preview figures for street scale only, never exported as civic meshes.
        void Walker(float x,float z,float turn,int coat,int hair,bool pack=false,bool skirt=false,float scale=1)
        {
            var k=new Kit();
            foreach(int a in new[]{-1,1}){
                k.Box(a*.126f,.331f,a*.076f,.17f,.66f,.178f,Kit.Bark);
                k.Box(a*.126f,.084f,.035f+a*.076f,.18f,.168f,.27f,Kit.Dark);
                k.Box(a*.257f,.995f,0,.157f,.48f,.21f,Kit.Cream);
                k.Box(a*.257f,1.162f,0,.184f,.268f,.24f,coat);
                k.Box(a*.257f,.721f,.02f,.139f,.154f,.154f,Kit.SkinB);
            }
            k.Tube(0,skirt?.63f:.925f,0,skirt?.416f:.34f,skirt?1.17f:.716f,coat,8,.229f);
            k.Tube(0,1.268f,0,.356f,.296f,coat,7,.176f);
            k.Tube(0,1.38f,0,.245f,.112f,Kit.Plank,7,.214f);
            k.Ball(0,1.569f,0,.371f,.441f,.376f,Kit.SkinB,7,4);
            k.Tube(0,1.716f,-.023f,.234f,.178f,hair,8,.144f);
            k.Box(0,1.568f,-.112f,.333f,.248f,.176f,hair);
            k.Box(0,1.553f,.183f,.078f,.078f,.064f,Kit.SkinB);
            if(pack){
                k.Box(0,1.02f,-.321f,.439f,.5f,.247f,Kit.Timber);
                k.Box(0,1.141f,-.389f,.461f,.218f,.161f,Kit.Wood);
                k.Tube(0,1.334f,-.354f,.103f,.561f,Kit.Plank,7,-1,Quaternion.Euler(0,0,90));
            }
            var copy=new Kit();
            k.CopyTo(copy,new Vector3(x,0,z),turn,scale);
            scene.Add(copy.Bake("scale"),Vector3.zero,0);
        }
        Walker(8.64f,13.82f,123,Kit.Green,Kit.Sand,false,true);
        Walker(10.75f,14.41f,200,Kit.Brick,Kit.Dark);
        Walker(13.51f,11.11f,89,Kit.Slate,Kit.Oak);
        Walker(13.54f,22.85f,84,Kit.Plum,Kit.Hair,false,true);
        Walker(12.77f,23.76f,61,Kit.Green,Kit.Brown,true);
        Walker(-8.72f,15,91,Kit.Slate,Kit.Bark);
        Walker(-8.27f,14.04f,4,Kit.Oak,Kit.Sand,false,true);
        Walker(8.99f,4.07f,155,Kit.Brick,Kit.Wood);
        Walker(1.3f,2.32f,175,Kit.Slate,Kit.Iron,true);
        Walker(-2.42f,2,22,Kit.Green,Kit.Brown);
        Walker(8.11f,24.51f,207,Kit.Slate,Kit.Hair,true);
        Walker(7.28f,24.13f,198,Kit.Rust,Kit.Clay,true,false,.94f);
        scene.Shadows();
        Scene.Png("pictures/MarketSquare.png",scene.Render(new Vector3(4.5f,1.72f,32),new Vector3(0,7,0),63,1680,1000),1680,1000);
    }
}

