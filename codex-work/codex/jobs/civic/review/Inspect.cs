using UnityEngine;
using Aldermere.Town.Editing;
using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
class Inspect {
 static void Main(){
    var pages=new List<(string,Place)>();
    int sum=0,far=0,seats=0,lights=0,cols=0;
    foreach(var method in Workshop.All()){
        Place Make(bool small){
            Kit.Plain=small;
            var p=new Place();
            method.Value.Invoke(null,new object[]{p});return p;
        }
        var p=Make(false);var q=Make(true);Kit.Plain=false;
        var k=p.K;var name=method.Key;
        int n=k.Vertices/3,f=q.K.Vertices/3;
        if(f*8>n)Console.WriteLine(name+" FAR "+f+" / "+n);
        sum+=n;far+=f;seats+=p.Stations.Count;lights+=p.Lamps.Count;cols+=k.Colliders.Count;
        bool Hit(Vector3 pt){
            foreach(var c in k.Colliders){
                var v=Quaternion.Inverse(c.turn)*(pt-c.at);
                if(Math.Abs(v.x)<c.size.x*.5f-.001f && Math.Abs(v.y)<c.size.y*.5f-.001f && Math.Abs(v.z)<c.size.z*.5f-.001f)return true;
            }
            return false;
        }
        foreach(var t in p.Stations){
            if(Hit(new Vector3(t.X,p.Height(t.X,t.Z)+.88f,t.Z)))Console.WriteLine(name+" "+t.Use+" overlaps prop "+t.X+"/"+t.Z);
            foreach(var u in p.Stations){
                float d=MathF.Sqrt(MathF.Pow(t.X-u.X,2)+MathF.Pow(t.Z-u.Z,2)); if(d>0&&d<.8f)Console.WriteLine(name+" separation "+d);
            }
        }
        void Clear(float cx,float hw,float h){
            for(float x=cx-hw;x<cx+hw+.001f;x+=.1f)for(float z=-p.Hz;z<=p.Hz;z+=.14f)for(float y=.1f;y<h+.001f;y+=.2f)
                if(Hit(new Vector3(x,y,z))){Console.WriteLine(name+" collision at "+x+","+y+","+z);return;}
        }
        if(name.StartsWith("Gate")){Clear(0,2,4.2f);Clear(4.22f,.8f,2.4f);}
        if(name=="PassageArch")Clear(0,1.125f,2.6f);
        foreach(var c in k.Colliders.Where(x=>x.size.y==.16f&&x.size.z>4)){
            var l=c.size.z;
            for(float t=-l*.5f;t<=l*.5f;t+=.1f)for(float y=.3f;y<=2.201f;y+=.1f)foreach(float x in new[]{-.51f,0,.51f}){
                var pt=c.at+c.turn*new Vector3(x,0,t)+Vector3.up*y;
                if(Hit(pt)){Console.WriteLine(name+" stair obstruction "+pt.x+","+pt.y+","+pt.z);goto next;}
            }
            next:;
        }
        pages.Add((name,q));
    }
    Console.WriteLine($"Totals {sum} {far} {seats} {lights} {cols}");
    Square.Preview();
    const int w=380,h=300;
    var pixels=new byte[4*w*5*h*3];
    int j=0;
    foreach(var item in pages){
        var p=item.Item2;
        var m=p.K.Bake(item.Item1);
        var top=m.V.Max(v=>v.y);float r=Math.Max(Math.Max(p.Hx,p.Hz),top*.65f);
        var scene=new Scene();scene.Add(m,Vector3.zero,0);scene.Shadows();
        var data=scene.Render(new Vector3(-r*1.4f,r*.89f+top*.55f,2.13f*r),new Vector3(0,top*.46f,0),55,w,h);
        for(int y=0;y<h;y++)Buffer.BlockCopy(data,y*w*3,pixels,((j/4*h+y)*4*w+(j%4)*w)*3,w*3);
        j++;
    }
    Scene.Png("pictures/Distant.png",pixels,w*4,h*5);
 }
}

