using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using V=UnityEngine.Vector3;
class Routes {
 const int W=501,H=401;
 static List<(float bottom,float top)>[] spans=new List<(float,float)>[W*H];
 static int Index(float x,float z)=>250+(int)MathF.Round(x*5)+W*(200+(int)MathF.Round(z*5));
 static readonly int[] around={-1,1,-W,W};
 static int Main(string[] args){
 var p=new Place();
 void Build(){ typeof(NobleCourts).GetMethod("NobleHouse"+args[0]).Invoke(null,new object[]{p}); }
 if(args.Length>1){
 Kit.Plain=true; Build();
 var scene=new Scene(); scene.Add(p.K.Bake("Castle"),V.zero,0); scene.Shadows();
 Scene.Png("../pictures/"+args[0]+"far.png",scene.Render(new V(23,25,34),new V(0,6,0),49,1000,720),1000,720);return 0;}
 Build();
 // Intersect each vertical grid line with the three local slabs of each oriented box.
 foreach(var c in p.K.Colliders){
 var q=Quaternion.Inverse(c.turn); var d=q*V.up;
 float r=c.size.magnitude/2+.2f;
 for(int x=Math.Max(-249,(int)((c.at.x-r)*5));x<=Math.Min(249,(int)((c.at.x+r)*5));x++)
 for(int z=Math.Max(-199,(int)((c.at.z-r)*5));z<=Math.Min(199,(int)((c.at.z+r)*5));z++){
 var a=q*(new V(x*.2f,0,z*.2f)-c.at);
 float lo=-100,hi=100;
 bool Slice(float start,float step,float width){
 if(Math.Abs(step)<.00001f) return Math.Abs(start)<=width/2+.001f;
 float mid=-start/step,half=width*.5f/Math.Abs(step);
 lo=Math.Max(lo,mid-half);hi=Math.Min(hi,mid+half);return lo<=hi;}
 if(Slice(a.x,d.x,c.size.x)&&Slice(a.y,d.y,c.size.y)&&Slice(a.z,d.z,c.size.z))
 (spans[250+x+W*(200+z)]??=new List<(float,float)>()).Add((lo,hi));
 }}
 var seen=new HashSet<(int,float)>(); var walk=new Queue<(int,float)>();
 bool Fits(int i,float y){
 for(int z=-1;z<=1;z++)for(int x=-1;x<=1;x++){
 var column=spans[i+x+z*W];if(column==null)continue;
 foreach(var b in column) if(b.top>y+.24f&&b.bottom<y+2.2f)return false;
 }return true;}
 walk.Enqueue((Index(0,14),.005f));
 while(walk.Count>0){
 var (i,y)=walk.Dequeue();foreach(var dir in around){
 var col=spans[i+dir]; if(col==null)continue;
 foreach(var (_,h) in col){
 if(Math.Abs(h-y)>.205f||seen.Contains((i+dir,h))||!Fits(i+dir,h))continue;
 seen.Add((i+dir,h));walk.Enqueue((i+dir,h));}
 }}
 int count=0, errors=0;
 void Goal(string name,float x,float y,float z){
 count++;int i=Index(x,z);
 for(int dx=-2;dx<=2;dx++)for(int dz=-2;dz<=2;dz++)if(seen.Any(a=>a.Item1==i+dx+W*dz && Math.Abs(a.Item2-y)<.001f))return;
 Console.WriteLine(string.Join(",",seen.Where(a=>a.Item1==i).Select(a=>a.Item2.ToString("R"))));errors++;if(errors<=12)Console.WriteLine($"Blocked {name} {x} {y} {z}");}
 void CheckWing(int sign,float y,int n){
 for(int j=0;j<n;j++){
 float z=-8.2f+11.4f*(j+.5f)/n;
 Goal("inner room",sign*6.36f,y,z);
 }}
 if(args[0]=="C"){
 foreach(float z in new[]{-6.3f,-2.5f})Goal("maids",-6.36f,4.99f,z);
 CheckWing(1,4.99f,2);CheckWing(-1,9,2);CheckWing(1,9,3);
 Goal("office",-8,4.99f,1.42f);Goal("bow",-7.81f,4.99f,3.9f);
 Goal("loggia",7.2f,4.99f,4.32f);
 }else if(args[0]=="B"){
 foreach(float y in new[]{4.99f,9}){
 CheckWing(-1,y,2);CheckWing(1,y,2);Goal("private", -1.23f,y,-4.17f);}
 Goal("reading bay",-1.1f,4.99f,3.72f);
 }else {CheckWing(-1,4.99f,3);CheckWing(1,4.99f,2);CheckWing(-1,9,3);CheckWing(1,9,2);}
 Goal("landing",1.84f,9,-7.2f);Goal("landing",1.84f,4.99f,-7.2f);
 Console.WriteLine($"{count-errors}/{count} destinations reached from gate. {seen.Count} floor samples.");
 return errors==0?0:1;
 }
}

