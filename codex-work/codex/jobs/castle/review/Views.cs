using System;
using System.Reflection;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using V=UnityEngine.Vector3;
class Views
{
 public static void Draw(Place p,string pass)
 {
    var f=new Place();Kit.Plain=true;CastleWorks.Castle(f);Kit.Plain=false;
    V outside=new V(-107,45,276.7f).normalized*300;
    Scene Make(Place place)
    {
        var sc=new Scene();
        sc.Add(place.K.Bake("Castle"),V.zero,0);
        if(place==p) typeof(Workshop).GetMethod("People",BindingFlags.NonPublic|BindingFlags.Static).Invoke(null,new object[]{sc,p});
        var forward=new V(outside.x,0,outside.z).normalized;
        var right=V.Cross(V.up,forward);
        V Ground(float x,float z)=>x*right+z*forward-V.up*.02f;
        sc.Quad(Ground(-1500,-130),Ground(-1500,360),Ground(1500,360),Ground(1500,-130),0xb8a68d);
        sc.Shadows();return sc;
    }
    var near=Make(p);var far=Make(f);
    bool save=pass=="save";
    int w=save?1500:564,h=w*2/3;
    var all=new byte[w*2*h*4*3];int idx=0;
    void View(string name,V from,V to,float angle)
    {
        if(save && name=="")return;
        // Use an upward lens shift on the garden camera for straighter verticals.
        int extra=name=="Garden"?h/4:0;
        float fov=2*MathF.Atan(MathF.Tan(angle*MathF.PI/360)*(h+extra)/h)*180/MathF.PI;
        var rgb=(name=="Outside"?far:near).Render(from,to,fov,w,h+extra);
        if(save)Scene.Png("pictures/"+name+".png",rgb,w,h);
        else for(int y=0;y<h;y++)Buffer.BlockCopy(rgb,y*w*3,all,((idx/2*h+y)*w*2+idx%2*w)*3,w*3);
        idx++;
    }
    if(pass.StartsWith("close"))
    {
        View("",new V(-27,4.7f,20),new V(-35,4.3f,25),60);
        View("",new V(-30,4.7f,19),new V(-34,4,8),68);
        View("",new V(5,7.7f,-23.98f),new V(5.5f,7,-29),85);
        View("",new V(-6,7.7f,-26),new V(-2,7,-27),65);
        View("",new V(28,7.7f,-18),new V(29,7.5f,-22),78);
        View("",new V(-10,8.06f,-15),new V(-12,7.84f,-20),69);
        View("",new V(28,36.2f,-12),new V(24,36,-15),78);
        View("",new V(13,4.7f,25),new V(11,3.7f,14),58);
    }
    else
    {
    View("Outside",outside,new V(0,16,0),16);
    View("Gate",new V(6.7f,1.7f,61),new V(0,11,34),58);
    View("Court",new V(-13.4f,4.7f,18.7f),new V(-17.5f,6.7f,4),68);
    View("Upper",new V(-22,7.7f,-3.8f),new V(1,13,-10),66);
    View("Garden",new V(17.25f,4.75f,26.65f),new V(7.5f,12.42f,-10),70);
    View("Hall",new V(9.7f,7.7f,-13.72f),new V(-9,11.26f,-16.1f),68);
    View("",new V(12,1.7f,112),new V(0,12,0),42);
    View("",new V(69,48,-100),new V(0,15,0),43);
    }
    if(!save)Scene.Png("review/iterations/"+pass+".png",all,w*2,h*4);
 }
}
