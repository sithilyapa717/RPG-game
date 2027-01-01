using System;
using UnityEngine;
using Aldermere.Town.Editing;
using Aldermere.Town.Editing.Models;
using V=UnityEngine.Vector3;
class Routes {
 static void Main(string[] args){
 if(args.Length>0){
 var m=new Place();GuildSquare.MerchantsGuild(m);
 foreach(var c in m.K.Colliders){
 for(int j=0;j<=150;j++)
 for(int i=0;i<=40;i++)
 for(int h=0;h<=40;h++){
 V q=new V(6.24f+i*.1f,.201f+h*.1f,-7.5f+j*.1f);
 V v=Quaternion.Inverse(c.turn)*(q-c.at);
 if(Math.Abs(v.x)<c.size.x/2 && Math.Abs(v.y)<c.size.y/2 && Math.Abs(v.z)<c.size.z/2)
 throw new Exception($"Cart blocked by {c.at.x} {c.at.y} {c.at.z}");
 }}
 Console.WriteLine("4 x 4 m cart lane clear at 10 cm intervals.");
 Kit.Plain=true;m=new Place();GuildSquare.MerchantsGuild(m);
 var distant=new Scene();distant.Add(m.K.Bake("exchange"),V.zero,0);distant.Shadows();
 Scene.Png("../pictures/MerchantsFar.png",distant.Render(new V(20,15,27),new V(0,5,0),55,1000,620),1000,620);
 return;
 }
 foreach(bool far in new[]{false,true}){
 Kit.Plain=far;
 var a=new Place();var b=new Place();
 GuildSquare.GuildHall(a); GuildSquare.TrainingGround(b);
 var scene=new Scene();
 V offset=new V(38,0,-4.5f);
 scene.Add(a.K.Bake("guild"),V.zero,0);
 scene.Add(b.K.Bake("yard"),offset,0);
 scene.Quad(new V(-60,-.01f,-60),new V(-60,-.01f,60),new V(80,-.01f,60),new V(80,-.01f,-60),0xa69d84);
 scene.Shadows();
 void View(string name,V eye,V aim)=>Scene.Png("../pictures/"+name+".png",scene.Render(eye,aim,55,1000,620),1000,620);
 if(far)View("farBoth",new V(58,40,61),new V(19,4,0));
 else{
 View("examApproach",new V(10,1.92f,5.45f),new V(23,2,5.45f));
 View("examReturn",new V(24,1.86f,5.45f),new V(11,2,5.45f));
 void Clear(Place p,V d){
 for(int i=0;i<=280;i++){
 float x=10+i*.1f,z=x<18?5.45f:6.22f;
 foreach(var c in p.K.Colliders){
 for(int side=-1;side<=1;side++)
 for(float y=.41f;y<2.39f;y+=.12f){
 var v=Quaternion.Inverse(c.turn)*(new V(x,y,z+side*.51f)-d-c.at);
 if(Math.Abs(v.x)<c.size.x/2&&Math.Abs(v.y)<c.size.y/2&&Math.Abs(v.z)<c.size.z/2)throw new Exception($"crossing blocked at {x},{z} by {c.at.x},{c.at.z}");
 }
 }
 }}
 Clear(a,V.zero);Clear(b,offset);Console.WriteLine("Exam passage unobstructed");
 }
 }}
}
