using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class WorkRow
    {
        public static void CarpenterHall(Place p)
        {
            var k=p.K;
            using(Base(p,7,6,StoneLight))
            {
                Walls(p,5,Plaster,0);
                Roof(p,5,5.3f,Tile,true);
                Monitor(k,0,10.6f,0,6.45f,1.91f,Slate,true);
                k.Box(0,4.78f,5.86f,14,.44f,.43f,Timber);
                foreach(float x in new[]{-6.76f,0f,6.76f})
                {
                    k.Wall(x,2.36f,5.79f,.41f,4.72f,.42f,Timber);
                    foreach(int s in S)if(Abs(x+s*1.34f)<7) k.Beam(V(x,3.11f,5.79f),V(x+s*1.59f,4.67f,5.79f),.29f,Timber);
                }
                if(Plain){Face(k,0,2.31f,6.04f,13.6f,4.55f,Dark);return;}
                Curtain(p,-2.25f,-4.16f);
                Lamp(p,-3.6f,0,4.84f);Lamp(p,3.6f,0,4.84f);
                foreach(int s in S)
                {
                    float z=s*3.42f;
                    k.Box(0,4.78f,z,13.74f,.31f,.34f,Timber);
                    foreach(int t in S)k.Beam(V(6.73f*t,4.85f,z),V(0,8.23f,z),.21f,Timber);
                    k.Box(0,6.46f,z,.25f,3.46f,.24f,Timber);
                }
                k.Box(0,4.75f,0,13.64f,.31f,.35f,Timber);
                using(k.In(V(-3.52f,0,3.62f)))
                {
                    foreach(int s in S)
                    {
                        k.Box(0,.13f,s*.68f,4.91f,.22f,.13f,Wood);
                        k.Box(.46f,1.57f+s*.21f,s*.97f,.45f,.12f,.14f,Timber);
                    }
                    k.Wall(0,.065f,0,4.64f,.13f,1.34f,Dark);
                    foreach(int s in S)
                    {
                        foreach(int t in S) k.Beam(V(s*1.83f,.04f,t*.69f),V(s*1.83f,1.18f,-t*.36f),.18f,Wood);
                        k.Box(s*1.83f,.76f,0,.27f,.15f,1.35f,Oak);
                    }
                    k.Tube(0,1.15f,0,.36f,5.55f,Bark,9,.29f,Q(0,0,90));
                    k.Tube(-2.78f,1.15f,0,.258f,.05f,Straw,9,-1,Q(0,0,90));
                    k.Solid(0,.78f,0,5.51f,1.46f,1.38f);
                    k.Box(.46f,1.57f,0,.07f,.4f,2.03f,Silver,Q(-12));
                    foreach(int s in S) p.Stand("work",.46f,1.31f*s,s>0?180:0);
                }
                foreach(int s in S)
                {
                    float x=3.83f*s;
                    Table(k,x,-1.04f,3.84f,1.34f);
                    p.Stand("work",x,.25f,180);
                    for(int i=0;i<(s<0?4:2);i++)
                        k.Box(x-1.39f+i*(s<0?.42f:2.14f),1.03f,-1.04f,s<0?.4f:.14f,.19f,1.12f,Kit.Light);
                    foreach(int t in S)k.Box(x-.32f,1.17f,-1.04f+t*.47f,2.24f,.12f,.13f,Wood);
                    k.Box(x+1.38f,1.04f,-.81f,.18f,.2f,.68f,Oak);
                    k.Box(x+1.38f,1.15f,-1.1f,.48f,.16f,.19f,Steel);
                }
                Counter(k,3.84f,3.27f,3);
                foreach(int s in S)p.Stand("visit",3.85f+s*.61f,4.35f,180);
                Wheel(k,0,3.43f,6.16f,1.16f,14);
                k.Box(0,3.43f,6.03f,.28f,.29f,.45f,Wood);
                for(int i=0;i<9;i++)
                {
                    float h=2.1f+i*.27f;
                    k.Box(2.1f+i*.5f,h/2,-5.32f,.45f,h,.29f,i%2==0?Oak:Plank,Q(-8));
                }
                k.Wall(4.1f,.58f,-4.87f,4.65f,.17f,.21f,Timber);
                foreach(int s in S)k.Box(4.1f+s*2.24f,.5f,-4.87f,.16f,1,.22f,Timber);
                k.Solid(4.1f,1.74f,-5.27f,4.62f,3.48f,.84f);
                foreach(int s in S)
                {
                    k.Wall(s*5.93f,1.88f,6.06f,1.49f,3.76f,.13f,Oak);
                    foreach(float y in new[]{.45f,3.24f})Face(k,s*5.93f,y,6.16f,1.48f,.15f,Iron);
                }
            }
        }
    }
}
