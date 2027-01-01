using System;
using System.Linq;
using System.IO;
using UnityEngine;
using Aldermere.Town;
using Aldermere.Town.Editing;
namespace UnityEngine { public class Material {} }
namespace Aldermere.Land {
 public static class HouseMaker {
  public static int District(string n)=>n.Last()-'0';
  public static char Letter(string n)=>n[3];
  public static int Seed(string site) { uint h=2166136261u; foreach(char c in site) h=unchecked((h^c)*16777619u); return (int)((h^h>>15)%64); }
 }
}
class Program {
 static void Main(string[] args){
 var views=new[]{302,658,250};
 var scenes=views.Select(_=>new Scene()).ToArray();
 var rows=File.ReadLines(args[0]).Skip(1).Select(line=>line.Split(',')).ToDictionary(d=>d[0]);
 Vector3 Pos(string[] r)=>new Vector3(float.Parse(r[4]),0,float.Parse(r[5]));
 using var w = new StreamWriter(args[1]);
 w.WriteLine("id,model,x,z,face,hx,hz,ends,left,right,back,front");
 int home=0; int number=0;
 var extras=File.ReadLines(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(args[0]),"walls.csv")).Skip(1)
   .Select(line=>line.Split(',')).Where(r=>r[0].StartsWith("Yard")||r[0]=="PassageArch")
   .Select(r=>string.Join(",","piece"+number++,r[0],"edge","edge",r[1],r[2],r[3],0,0,3));
 foreach(var line in File.ReadLines(args[0]).Skip(1).Concat(extras)){
 var d=line.Split(',');string id=d[0],m=d[1];float x=float.Parse(d[7]),z=float.Parse(d[8]);int ends=int.Parse(d[9]);
 if(m=="SmallHome")m+=1+home++%3;
 float l=0,r=0,b=0,f=0;
 void See(Vector3 a){
 l=Math.Max(l,-a.x);r=Math.Max(r,a.x);b=Math.Max(b,-a.z);f=Math.Max(f,a.z);
 }
 void Measure(Kit k){
 foreach(var a in k.Bake(id).V)See(a);
 foreach(var c in k.Colliders)for(int i=0;i<8;i++)See(c.at+c.turn*new Vector3(((i&1)-.5f)*c.size.x,(((i>>1)&1)-.5f)*c.size.y,((i>>2)-.5f)*c.size.z));
 }
 for(int mode=0;mode<3;mode++){
 Kit.Plain=mode==2; Kit.Clear=mode==1;
 if(m.StartsWith("Row")){
 var size=House.Sizes[House.Kind(m)];
 for(int h=1;h<=5;h++){
 var k=new Kit();
 Fronts.Draw(k,new Fronts.Spec{Kind=m[3],District=m[4]-'0',Hx=size[0]/100f,Hz=size[1]/100f,DoorX=House.DoorAt(m,id),Side=Routine.StairSide(id),Storeys=h,Seed=Aldermere.Land.HouseMaker.Seed(id),Open=mode==1,LeftEnd=(ends&1)!=0,RightEnd=(ends&2)!=0}); Measure(k);
 if(mode==0 && h==House.Usual(m)){
 for(int i=0;i<views.Length;i++){
 var anchor=rows["house:"+views[i]];
 var delta=Pos(d)-Pos(anchor);
 if(delta.magnitude<28)scenes[i].Add(k.Bake(id),delta,float.Parse(d[6]));
 }
 }
 }
 }else if(m=="Pasture"){l=r=x+.2f;b=f=z+.2f;}
 else if(TownModels.All.TryGetValue(m,out var draw))Measure(draw().Kit);
 else if(m=="CityStatue"||m.StartsWith("Stall")||m=="Pasture"){
 // BuildTown.StandIns registers the first matching name, so every CityStatue fallback is the first plot.
 l=r=b=f=1.5f;
 if(mode==0) Console.WriteLine("Plot only "+id+" "+m);
 }else throw new Exception("Missing "+m);
 }
 w.WriteLine(string.Join(",",id,m,d[4],d[5],d[6],x,z,ends,l,r,b,f));
 }
 for(int i=0;i<views.Length;i++){
 var scene=scenes[i];var anchor=rows["house:"+views[i]];
 scene.Quad(new Vector3(-50,-.01f,-50),new Vector3(-50,-.01f,50),new Vector3(50,-.01f,50),new Vector3(50,-.01f,-50),0xb49a80);
 scene.Shadows();
 var eye=i==0?Quaternion.Euler(0,float.Parse(anchor[6]),0)*new Vector3(1,1.7f,10):new Vector3(2,34,11);
 var aim=i==0?new Vector3(1,3.6f,0):new Vector3(4,4,-2);
 Scene.Png(args[1]+views[i]+".png",scene.Render(eye,aim,68,840,540),840,540);
 }
 }
}
