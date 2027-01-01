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
 if(args.Length>0){
 Kit.Plain=true; CastleWorks.Castle(p);
 var scene=new Scene(); scene.Add(p.K.Bake("Castle"),V.zero,0); scene.Shadows();
 Scene.Png("../pictures/far.png",scene.Render(new V(71,70,103),new V(0,14,0),49,1000,720),1000,720);return 0;}
 CastleWorks.Castle(p);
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
 walk.Enqueue((Index(0,35),0));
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
 for(int dx=-2;dx<=2;dx++)for(int dz=-2;dz<=2;dz++)if(seen.Contains((i+dx+W*dz,y)))return;
 Console.WriteLine(string.Join(",",seen.Where(a=>a.Item1==i).Select(a=>a.Item2.ToString("R"))));errors++;if(errors<=12)Console.WriteLine($"Blocked {name} {x} {y} {z}");}
 for(int j=-9;j<9;j++)if(j<0||j>=3)
 foreach(float z in new[]{-27,-18,-14,-5})Goal("cell",j*4+2,1.2f,z);
 Goal("intake",4,1.2f,-7);
 for(int i=0;i<=2;i++){
 Goal("staff",-33,6+4*i,-15.5f);Goal("barracks",-28,3+4*i,22.7f);}
 for(int i=1;i<=3;i++){
 float h=6+i*7.125f;
 Goal("west",27,h,-20.6f); Goal("east",33,h,-20.6f);Goal("front",30,h,-11.3f);}
 Goal("roof",28,34.5f,-13);Goal("hall",0,6,-15);Goal("chapel",-22.6f,6,-17);
 Console.WriteLine($"{count-errors}/{count} destinations reached from gate. {seen.Count} floor samples.");
 return errors==0?0:1;
 }
}

