using System;
using System.Collections.Generic;

namespace Aldermere.Town
{
    /// The vault under the upper court of the castle: sixty cells in four rows, one stair down from the lower yard, and the desk with the keys.
    /// The walking map knows one height for every spot, and up there stands the court. So the way down is written out here, in the castle's own measures, with its height.
    public static class Gaol
    {
        public const int Cells=60, Desk=-1;
        public const float Floor=1.2f, Yard=3, DoorWide=1.8f, DoorHigh=2.6f;
        const float Pace=World.MetresPerMinute;
        struct Step { public float X,Z,Up; public Step(float x,float z,float up) { X=x; Z=z; Up=up; } }
        /// In front of the stair, where everybody on the yard can walk.
        public static TownPlan.Spot Head(TownPlan.Site castle,int cell) { var s=castle.At(7,.4f,true); s.Turn=castle.Turn+180; s.Cell=cell; return s; }

        /// The middle of the doorway of a cell, and which way it looks out.
        public static void Door(int cell,out float x,out float z,out float turn)
        {
            int n=Math.Max(0,Math.Min(Cells-1,cell-1)),row=n/15,i=n%15; i=i<9?i-9:i-6; float passage=row<2?-9.5f:-22.65f; bool back=row%2==0;
            x=4*i+2; z=passage+(back?-1:1)*(row<2?1.9f:1.6f); turn=back?0:180;
        }
        static Step In(int cell,float right,float ahead) { Door(cell,out float x,out float z,out float turn); float s=turn==0?1:-1; return new Step(x+right*s,z+ahead*s,Floor); }
        static readonly Step[][] ways=new Step[Cells+1][];
        static Step[] Way(int cell)
        {
            int key=cell==Desk?Cells:cell-1; if(ways[key]!=null) return ways[key];
            var w=new List<Step>{new Step(7,.4f,Yard),new Step(7,-2.75f,Yard),new Step(7,-6.1f,Floor)};
            if(cell==Desk) { w.Add(new Step(5.4f,-7.1f,Floor)); w.Add(new Step(2.6f,-6.7f,Floor)); return ways[key]=w.ToArray(); }
            Door(cell,out float x,out float z,out _); float passage=z>-16?-9.5f:-22.65f; w.Add(new Step(6.5f,-7.4f,Floor)); if(passage<-16) { w.Add(new Step(6,-14,Floor)); w.Add(new Step(6,-17.4f,Floor)); }
            w.Add(new Step(x<6?3.5f:8.5f,passage,Floor)); w.Add(new Step(x,passage,Floor)); w.Add(In(cell,0,.5f)); w.Add(In(cell,0,-1.2f)); return ways[key]=w.ToArray();
        }
        static float Long(Step a,Step b) => (float)Math.Sqrt((a.X-b.X)*(a.X-b.X)+(a.Z-b.Z)*(a.Z-b.Z)+(a.Up-b.Up)*(a.Up-b.Up));
        /// Minutes from the yard to the place down there.
        public static float Minutes(int cell) { float d=0; var w=Way(cell); for(int i=1;i<w.Length;i++) d+=Long(w[i-1],w[i]); return d/Pace; }

        /// Where the person is whose stop leads down here. Whoever walked in comes down the stair first, whoever has somewhere to go afterwards comes up in time.
        internal static void Sight(Routine.Stop stop,string id,float minute,ref Routine.Sight s)
        {
            int cell=stop.Spot.Cell; var castle=stop.Spot.Site; float walk=Minutes(cell),since=minute-stop.From; s.Indoors=true; s.Behind=s.Seated=s.Lying=false;
            if(stop.Way!=null && since<walk) { Along(castle,cell,Math.Max(0,since)*Pace,false,ref s); return; }
            if(stop.To<1440 && minute>stop.To-walk) { Along(castle,cell,Math.Max(0,stop.To-minute)*Pace,true,ref s); return; }
            if(cell==Desk) { Put(castle,2.6f,-6.7f,0,ref s); return; }
            // A day in a cell: asleep on the pallet, sitting on it, or standing behind the bars.
            const float change=.25f; int part=Part(id,minute),before=Part(id,Math.Max(0,minute-change)); float began=Begins(id,minute);
            var to=Place(id,cell,part,out float turn,out bool sit,out bool lie); s.Act=lie?Act.Rest:sit?Act.Sit:Act.Idle; s.Seated=sit; s.Lying=lie;
            if(part!=before && minute>change) { var from=Place(id,cell,before,out _,out _,out _); float t=(minute-began)/change; if(t<1) { float dx=to.X-from.X,dz=to.Z-from.Z; s.Seated=s.Lying=false; s.Act=Act.Idle; s.Moving=true; Put(castle,from.X+dx*t,from.Z+dz*t,dx*dx+dz*dz<.01f?turn:(float)(Math.Atan2(dx,dz)*180/Math.PI),ref s); return; } }
            // A few steps between the door of the cell and wherever they settle.
            float near=Math.Min(stop.Way!=null?(since-walk)/change:1,stop.To<1440?(stop.To-walk-minute)/change:1);
            if(near<1) { var gate=In(cell,0,-1.2f); near=Math.Max(0,near); float dx=to.X-gate.X,dz=to.Z-gate.Z; s.Seated=s.Lying=false; s.Act=Act.Idle; s.Moving=true; Put(castle,gate.X+dx*near,gate.Z+dz*near,(float)(Math.Atan2(dx,dz)*180/Math.PI),ref s); return; }
            Put(castle,to.X,to.Z,turn,ref s);
        }
        // Long sleepers: to bed at nine, up at seven. In between something else every half hour or so.
        static int Hash(string id,int salt) { uint h=unchecked(2166136261u^(uint)(salt*7919)); foreach(char c in id) h=unchecked((h^c)*16777619u); h^=h>>15; return (int)(h&0x7fffffff); }
        static float Length(string id) => 24+Hash(id,3)%21;
        static int Part(string id,float minute) => minute<50+Hash(id,1)%25 || minute>=880+Hash(id,2)%50?-1:(int)(minute/Length(id));
        static float Begins(string id,float minute) { int p=Part(id,minute); if(p<0) return minute<400?0:880+Hash(id,2)%50; return Math.Max(50+Hash(id,1)%25,p*Length(id)); }
        static Step Place(string id,int cell,int part,out float turn,out bool sit,out bool lie)
        {
            Door(cell,out _,out _,out float front); float side=Hash(id,4)%2==0?-1:1; sit=lie=false; turn=front;
            if(part<0) { lie=true; return In(cell,1.18f*side,-2.91f); }
            switch(Hash(id,20+part)%5)
            {
                case 0: return In(cell,1.28f*side,-.62f);                                     // looks out through the grille
                case 1: turn=front+180; return In(cell,.1f*side,-3.5f);                       // stands at the back wall
                case 2: lie=true; return In(cell,1.18f*side,-2.91f);
                default: sit=true; turn=front-90*side; return In(cell,.78f*side,-2.3f);       // on the edge of the pallet, facing the aisle
            }
        }
        static void Put(TownPlan.Site castle,float x,float z,float turn,ref Routine.Sight s) { Put(castle,x,z,Floor,turn,ref s); }
        static void Put(TownPlan.Site castle,float x,float z,float up,float turn,ref Routine.Sight s)
        {
            var at=castle.At(x,z,true); s.E=at.E; s.N=at.N; s.Above=up; double a=(castle.Turn+turn)*Math.PI/180; s.FaceE=(float)Math.Sin(a); s.FaceN=(float)Math.Cos(a);
        }
        static void Along(TownPlan.Site castle,int cell,float metres,bool up,ref Routine.Sight s)
        {
            var w=Way(cell); s.Moving=true; s.Act=Act.Idle;
            for(int i=1;i<w.Length;i++)
            {
                float d=Long(w[i-1],w[i]); if(metres>d && i+1<w.Length) { metres-=d; continue; } float t=Math.Min(1,metres/d); var a=w[i-1]; var b=w[i];
                Put(castle,a.X+(b.X-a.X)*t,a.Z+(b.Z-a.Z)*t,a.Up+(b.Up-a.Up)*t,(float)(Math.Atan2(b.X-a.X,b.Z-a.Z)*180/Math.PI)+(up?180:0),ref s); return;
            }
        }
    }
}
