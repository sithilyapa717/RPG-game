using System;
using System.Linq;
using System.Collections.Generic;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using UnityEngine;
using V=UnityEngine.Vector3;
class Review
{
 static Place p=new Place();
 static int problems=0;
 static int sections=0;
 static void Test(V a,V b)
 {
  int n=(int)Math.Ceiling((b-a).magnitude*12);
  var d=(b-a).normalized; var side=V.Cross(d,V.up).normalized*.36f;
  for(int i=0;i<=n;i++)
  {
   for(int j=-1;j<=1;j++)
   {
    V at=V.Lerp(a,b,(float)i/n)+side*j;
    float height=-9999,roof=9999;int who=-1;
    int idx=-1;
    foreach(var c in p.K.Colliders)
    {
      idx++; var q=Quaternion.Inverse(c.turn);var start=q*(at-c.at);var u=q*V.up;
      float low=-9999,high=9999;
      void Axis(float x,float v,float e){
       if(Math.Abs(v)<.0001f){if(Math.Abs(x)>e+.001f)high=-10000;}
       else {float lo=(-e-x)/v,hi=(e-x)/v;low=Math.Max(low,Math.Min(lo,hi));high=Math.Min(high,Math.Max(lo,hi));}
      }
      Axis(start.x,u.x,c.size.x/2);Axis(start.y,u.y,c.size.y/2);Axis(start.z,u.z,c.size.z/2);
      if(low>high)continue;
      if(high<.15f)height=Math.Max(height,high);
      else if(low<roof){who=idx;roof=low;}
    }
    if(height<-.11f||roof<2.2f)
    {
      if(at.y==0&&height<0&&roof>=2.2f)continue;
      Console.WriteLine($"Clearance at {at.x} {at.y} {at.z} surface {height}, ceiling {roof}, collider {who}");
      problems++;return;
    }
   }
   sections++;
  }
 }
 static void Path(params V[] a){for(int j=1;j<a.Length;j++)Test(a[j-1],a[j]);}
 static void Main(string[] args)
 {
   CastleWorks.Castle(p); if(args.Length>0){ Views.Draw(p,args[0]);return; }
   foreach(var g in p.Stations.GroupBy(t=>t.Use))Console.WriteLine($"{g.Key} {g.Count()}");
   Console.WriteLine("min spacing "+p.Stations.Min(t=>p.Stations.Where(s=>s.X!=t.X||s.Z!=t.Z).Min(s=>new V(s.X-t.X,0,s.Z-t.Z).magnitude)));
   Path(new V(0,0,37),new V(0,0,34),new V(0,3,16),new V(0,3,14));
   Path(new V(-26.45f,3,17),new V(-26.45f,3,16),new V(-26.45f,6,-2),new V(-26.45f,6,-5));
   Path(new V(13,3,6),new V(13,3,4),new V(13,6,-2),new V(13,6,-4),new V(10.2f,6,-4),new V(10.2f,6,-13));
   Path(new V(32,3,16),new V(32,3,18),new V(32,9,30),new V(32,9,31.35f));
   Path(new V(-32,6,-22),new V(-32,6,-24),new V(-32,9,-30),new V(-32,9,-31.35f));
   foreach(int s in new[]{-1,1})
   {
    Test(new V(40.38f*s,9,-28.36f),new V(40.38f*s,9,28.36f));
    Test(new V(-37,9,31.35f*s),new V(37,9,31.35f*s));
    foreach(int t in new[]{-1,1})
     Path(new V(40.38f*s,9,t*28.36f),new V(37*s,9,28.36f*t),new V(37*s,9,31.35f*t));
   }
   V K(float x,float y,float z)=>new V(x+27.2f,y+6,z-17);
   Path(K(1,0,12),K(1,0,6.17f),K(-4.98f,0,6.17f),K(-4.98f,0,1.7f));
   for(int i=0;i<8;i++){
    float x=i%2==0?-4.98f:-8.02f,y=i*3.5625f,z=i%2==0?-4:1.7f;
    float stop=z+(i%2==0?-1.25f:1.25f);
    Path(K(x,y,-2.3f-z),K(x,y+3.5625f,z),K(x,y+3.5625f,stop),K(-13-x,y+3.5625f,stop));
    if(i<7)Test(K(-13-x,y+3.5625f,stop),K(-13-x,y+3.5625f,z));
   }
   Test(K(-4.98f,28.5f,2.95f),K(4,28.5f,2.95f));
   // Check the final approaches, including the step onto the dais.
   Path(K(.31f,0,-1.12f),K(.31f,0,-5.14f));
   Path(new V(-10.06f,6,-18.8f),new V(-10.4f,6.18f,-18.8f));
   Path(new V(-10.93f,6.36f,-18.8f),new V(-12.24f,6.36f,-18.8f),new V(-12.24f,6.36f,-21.02f));
   foreach(int sign in new[]{-1,1})
   {
       Path(new V(18*sign,9,31.35f*sign),new V(18*sign,9,31.45f*sign));
       Path(new V(-18.39f+sign*1.88f,3,14),new V(-18.39f+sign*1.88f,3,11.59f));
   }
   foreach(var t in p.Stations.Where(t=>t.Use!="sit"))
   {
       V at=new V(t.X,p.Height(t.X,t.Z),t.Z);
       Test(at,at+new V(.01f,0,0));
       Test(at,at+new V(0,0,.01f));
   }
   Console.WriteLine($"{sections} route sections checked, {problems} problems");
   var f=new Place();Kit.Plain=true;CastleWorks.Castle(f);var scene=new Scene();scene.Add(f.K.Bake("far"),V.zero,0);scene.Shadows();
   Scene.Png("pictures/Far.png",scene.Render(new V(-60,52,102),new V(0,12,0),46,1140,760),1140,760);
 }
}

