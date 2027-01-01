using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// One floor of a house: its rooms, its furniture and its stairs. x runs to the right and z towards the front door, in metres from the middle of the house.
    /// The picture, the people and the checks all read the same numbers, so nobody can stand where a table is.
    public sealed class FlatPlan
    {
        public readonly TownPlan.Site House;
        public readonly string Family;
        public readonly int Floor,Style,Storeys;
        public readonly float Side;                      // the staircase stands against this side wall on every floor, the hearth against the other
        public int Top;                                  // the highest floor this household has to itself
        public readonly List<Citizen> Members=new List<Citizen>();
        public const float Height=2.9f,Slab=.15f,Front=.8f,Wall=.2f,Base=.2f;
        public const int Steps=14;
        /// The joined houses of the city are nine metres deep and more: room for easier stairs, a fire in the middle of the house and a work place by the front window.
        public bool Deep=>Hz>=4.45f;
        public float Run=>Deep?3.3f:2.6f;
        public float StairWide=>Deep?1.1f:.95f;
        public FlatPlan(TownPlan.Site site,string family,int floor,int style,int storeys=1,float side=0)
        { House=site; Family=family; Floor=Top=floor; Style=style; Storeys=Math.Max(storeys,floor+1); Side=side==0?((style&1)!=0?-1:1):side; }
        float Hx=>House.Hx; float Hz=>House.Hz;
        public static bool Roomy(float hz)=>hz>=3.2f;    // a cottage is too shallow for a staircase
        public bool Stairs=>Storeys>1;
        public float StairX=>Side*(Hx-Wall-StairWide/2);
        public float StairEdge=>Side*(Hx-Wall-StairWide);
        public float StairFoot=>Hz-Wall-Front;
        public float StairTop=>StairFoot-Run;
        public float HoleFront=>StairFoot-.2f;           // the floor above begins again here, where there is still headroom
        public float Partition => Stairs?Math.Max(-Hz+2.5f,Math.Min(-Hz+2.97f,StairTop-.6f)):Hz<3.25f?-Hz+2.5f:-Hz+2.97f;
        public float Landing=>Partition+.37f;            // where people cross from the stairs to the middle of the room
        float Inner=>Hx-Wall-(Stairs?StairWide+.2f:.18f);
        public float TableWidth => Math.Min(1.4f,Inner-(Deep?.8f:.5f));
        public float TableDepth => Math.Max(.44f,Math.Min(.84f,(Math.Min(Hz,4.4f)-Partition-2.25f)*.48f));
        public float TableX => Side*(Inner-TableWidth/2);
        public float TableZ => Partition+.72f+TableDepth/2;
        public float ChairZ => TableZ+TableDepth/2+.3f;
        public float ChairX(int n)=>TableX+(n==0?-.27f:.27f)*Side;
        public float HearthX=>-Side*(Hx-.61f); public float HearthZ=>Deep?Hz*.1f:Hz-1.28f;
        // Under the front window: a loom, a counter or a bench, whatever the family lives by.
        public float BenchX=>-Side*(Hx-.58f); public float BenchZ=>Hz-1.3f;
        public float WashX=>-Side*(Hx-.68f); public float WashZ=>Partition+.5f;
        public float PantryWide=>Math.Min(1.1f,Hx-1.1f-.78f); public float PantryX=>-Side*(.74f+PantryWide/2); public float PantryZ=>Partition+.2f;
        public int Columns => Hx>=3.15f?4:3;
        public int Beds=>Columns*2;
        public float Aisle=>Columns==4?0:.56f;
        public float BedX(int n)
        {
            if(n==Beds) return Aisle;
            if(n>Beds) return -Side*(Hx-1.55f-(Deep?Spare(n)%2*.9f:Spare(n)*.85f));
            int column=n%Columns;
            float x=column<2?Hx-.73f:Hx-1.82f;
            return column%2==0?-x:x;
        }
        public float BedZ => -Hz+1.2f;
        // More people than beds: a pallet in the aisle, then by the hearth: two and two in a deep house, three side by side in a smaller one.
        public int Places=>Beds+(Deep?5:4);
        int Spare(int n)=>Math.Min(Places-1,n)-Beds-1;
        public float BedAt(int n)=>n<=Beds?BedZ:HearthZ-.05f+(Deep && Spare(n)>1?1.9f:0);
        public float BedY(int n) => n>=Beds?.09f:.46f+n/Columns*1.12f;
        /// The floor this person sleeps on. The pallets by the hearth are where the hearth is, not under the roof.
        public int BedFloor(int n)=>n>Beds?Floor:Top;
        public string Address => House.Id+" / floor "+(Floor+1);

        // Everything with a hard edge: name, middle and half size.
        public IEnumerable<(string What,float X,float Z,float Hx,float Hz)> Solids(int floor)
        {
            bool beds=floor==Top,living=floor==Floor;
            if(beds) for(int i=0;i<Math.Min(Members.Count,Columns);i++) yield return ("bed",BedX(i),BedZ,.47f,.95f);
            if(Stairs && floor<Storeys-1) yield return ("stairs",StairX,(StairFoot+StairTop)/2,StairWide/2,Run/2);
            if(Stairs && floor>0) yield return ("stairwell",StairX,(HoleFront+StairTop)/2,StairWide/2,(HoleFront-StairTop)/2);
            if(living) { yield return ("table",TableX,TableZ,TableWidth/2,TableDepth/2); yield return ("hearth",HearthX,HearthZ,.38f,.9f); yield return ("wash tub",WashX,WashZ,.36f,.36f); yield return ("pantry",PantryX,PantryZ,PantryWide/2,.14f); if(Deep) yield return ("work bench",BenchX,BenchZ,.34f,.75f); }
            else { yield return ("chest",-Side*(Hx-.6f),Hz-1.1f,.32f,.5f); yield return ("cupboard",-Side*(Hx-.55f),Partition+.75f,.3f,.55f); }
        }

        // ---------- places for people ----------
        public struct Seat { public float X,Z,FaceX,FaceZ; public int Floor; public Act Act; public bool Sit; public string Doing; }
        Seat At(int floor,float x,float z,float fx,float fz,Act act,string doing,bool sit=false)=>new Seat{Floor=floor,X=x,Z=z,FaceX=fx,FaceZ=fz,Act=act,Doing=doing,Sit=sit};
        public Seat Chair(int n)=>At(Floor,ChairX(n),ChairZ,0,-1,Act.Sit,"sitting at the table",true);
        /// Everybody has a place of their own on the rug.
        public Seat Rug(int n,bool above=false)=>At((above || n>5) && Top>Floor?Top:Floor,n%2==0?-.4f:.4f,Landing+.42f+(n/2%3)*Math.Min(.62f,(Hz-1.35f-Landing-.42f)/2),n%2==0?1:-1,0,Act.Play,"playing on the rug");
        public List<Seat> Awake()
        {
            var s=new List<Seat>{ At(Floor,HearthX+Side*.72f,HearthZ-.2f,-Side,0,Act.Cook,"cooking at the hearth"), At(Floor,PantryX,PantryZ+.42f,0,-1,Act.Serve,"putting food away"),
                At(Floor,WashX+Side*.66f,WashZ+.1f,-Side,0,Act.Wash,"washing the dishes"), At(Floor,HearthX+Side*.72f,HearthZ+.62f,-Side,0,Act.Idle,"warming by the fire"), At(Floor,HearthX+Side*1.02f,Hz-.55f,0,1,Act.Idle,"looking out of the window"), At(Floor,WashX+Side*.75f,WashZ+.72f,Side,0,Act.Weave,"mending clothes") };
            if(Deep) s.Add(At(Floor,BenchX+Side*.68f,BenchZ,-Side,0,Act.Weave,"working at the bench"));
            if(Top>Floor) { s.Add(At(Top,-Side*(Hx-1.2f),Hz-1.1f,-Side,0,Act.Serve,"folding clothes")); s.Add(At(Top,0,Hz-.62f,0,1,Act.Idle,"looking out of the window")); s.Add(At(Top,-Side*(Hx-1.15f),Partition+.75f,-Side,0,Act.Sweep,"tidying the bedroom")); }
            else s.Add(At(Floor,Aisle,Partition-.35f,0,-1,Act.Sweep,"making the beds"));
            return s;
        }

        // ---------- walking through the house ----------
        public static float Level(int floor)=>Base+Height*floor;
        /// The way from one spot to another by the middle of the rooms and up or down the stairs: x, height, z.
        public List<float[]> Way(float x,float z,int from,float tx,float tz,int to)
        {
            var w=new List<float[]>(); void P(float a,float b,float h) { if(w.Count==0 || Math.Abs(w[w.Count-1][0]-a)+Math.Abs(w[w.Count-1][2]-b)+Math.Abs(w[w.Count-1][1]-h)>.01f) w.Add(new[]{a,h,b}); }
            float y=Level(from); P(x,z,y); if(from==to && Math.Abs(tx-x)+Math.Abs(tz-z)<.05f) { P(tx,tz,y); return w; } float mid=Out(x,z,y,P); int floor=from;
            while(floor!=to)
            {
                if(to>floor) { P(0,Hz-.6f,y); P(StairX,Hz-.6f,y); P(StairX,StairFoot,y); floor++; y=Level(floor); P(StairX,StairTop,y); P(StairX,Landing,y); P(0,Landing,y); }
                else { P(0,Landing,y); P(StairX,Landing,y); P(StairX,StairTop,y); floor--; y=Level(floor); P(StairX,StairFoot,y); P(StairX,Hz-.6f,y); P(0,Hz-.6f,y); }
            }
            var back=new List<float[]>(); Out(tx,tz,y,(a,b,h)=>back.Add(new[]{a,h,b})); back.Insert(0,new[]{tx,y,tz}); for(int i=back.Count-1;i>=0;i--) P(back[i][0],back[i][2],y);
            return w;
        }
        // From a spot to the clear middle of the front room.
        float Out(float x,float z,float y,Action<float,float,float> p)
        {
            if(z<Partition) { float foot=Partition-.17f; if(Math.Abs(x-Aisle)>.05f) p(x,foot,y); p(Aisle,foot,y); p(0,foot,y); p(0,Landing,y); return Landing; }
            bool table=x*Side>.45f && z<ChairZ+.35f; float lane=table?Math.Min(Hz-.6f,ChairZ+.42f):z; if(table) p(x,lane,y); if(Math.Abs(x)>.45f) p(0,lane,y); return lane;
        }
        public static float Long(List<float[]> w) { float d=0; for(int i=1;i<w.Count;i++) d+=Step(w[i-1],w[i]); return d; }
        static float Step(float[] a,float[] b) { float x=b[0]-a[0],y=b[1]-a[1],z=b[2]-a[2]; return (float)Math.Sqrt(x*x+y*y+z*z); }
        public static void Along(List<float[]> w,float metres,out float x,out float y,out float z,out float fx,out float fz)
        {
            fx=0; fz=1; for(int i=1;i<w.Count;i++)
            {
                float d=Step(w[i-1],w[i]); if(d<.0001f) continue; float a=w[i][0]-w[i-1][0],b=w[i][2]-w[i-1][2],flat=(float)Math.Sqrt(a*a+b*b); if(flat>.0001f) { fx=a/flat; fz=b/flat; }
                if(metres<=d) { float t=metres/d; x=w[i-1][0]+a*t; y=w[i-1][1]+(w[i][1]-w[i-1][1])*t; z=w[i-1][2]+b*t; return; } metres-=d;
            }
            var e=w[w.Count-1]; x=e[0]; y=e[1]; z=e[2];
        }
    }
    public sealed partial class Routine
    {
        public readonly Dictionary<string,FlatPlan> Flats=new Dictionary<string,FlatPlan>();
        /// Every household floor of a house. Several families may share one when the town is crowded.
        public readonly Dictionary<string,List<FlatPlan>> Buildings=new Dictionary<string,List<FlatPlan>>();
        readonly Dictionary<string,(string House,int Floor)> rooms=new Dictionary<string,(string,int)>();
        public int Storeys(TownPlan.Site s)=>region.HouseAt(Plan.Area,s.Id)?.Storeys??1;
        public static float StairSide(string site)=>(Hash(site,93)&1)==0?1:-1;
        void AssignFlats()
        {
            Buildings.Clear(); Flats.Clear(); stays.Clear();
            foreach(var group in People.GroupBy(c=>Home(c)).OrderBy(g=>g.Key.Id,StringComparer.Ordinal))
            {
                var site=group.Key; int storeys=Storeys(site); var families=group.GroupBy(c=>c.Home).OrderBy(g=>g.Key,StringComparer.Ordinal).ToList(); var on=new Dictionary<string,int>(); var taken=new int[storeys];
                // Whoever already lives here keeps their floor.
                foreach(var f in families) if(rooms.TryGetValue(f.Key,out var old) && old.House==site.Id && old.Floor<storeys) { on[f.Key]=old.Floor; taken[old.Floor]++; }
                bool fresh=on.Count==0; for(int i=0;i<families.Count;i++)
                {
                    if(on.ContainsKey(families[i].Key)) continue; int floor=fresh && families.Count<=storeys?i*storeys/families.Count:Array.IndexOf(taken,taken.Min()); on[families[i].Key]=floor; taken[floor]++;
                }
                var list=new List<FlatPlan>(); Buildings.Add(site.Id,list); float side=StairSide(site.Id);
                foreach(var f in families)
                {
                    int floor=on[f.Key]; rooms[f.Key]=(site.Id,floor); var flat=list.Find(x=>x.Floor==floor); if(flat==null) list.Add(flat=new FlatPlan(site,f.Key,floor,(int)(Hash(f.Key,92)%100000),storeys,side));
                    Flats.Add(f.Key,flat); flat.Members.AddRange(f.OrderBy(c=>c.Id,StringComparer.Ordinal));
                }
                list.Sort((a,b)=>a.Floor.CompareTo(b.Floor)); for(int i=0;i<list.Count;i++) list[i].Top=(i+1<list.Count?list[i+1].Floor:storeys)-1;
            }
        }
        public bool Locked(string site,int day,float minute)
        {
            if(!Buildings.TryGetValue(site,out var flats)) return true;
            foreach(var flat in flats)
            foreach(var member in flat.Members)
            {
                if(member.Death!=0 || member.Age<14) continue;
                var s=See(member,day,minute);
                if(s.Site?.Id==site && s.Indoors && minute>=50 && minute<930 &&
                    (member.Debt==0 || member.Intelligence<45)) return false;
            }
            return true;
        }

        // ---------- at home ----------
        /// Where somebody is inside their own house, to the step. It depends only on the plan of the day and the clock, so it is the same whether or not anybody looks.
        public struct Indoor { public float X,Y,Z,FaceX,FaceZ; public int Floor; public bool Moving,Sleeping,Seated; public Act Act; public string Doing; }
        const float Block=48;
        static float Bedtime(Citizen c)=>c.Age<4?780:c.Age<10?825+Hash(c.Id,301)%30:c.Age<16?885+Hash(c.Id,301)%40:940+Hash(c.Id,301)%80;
        static float Rising(Citizen c)=>c.Age<16?40+Hash(c.Id,302)%35:4+Hash(c.Id,302)%36;
        /// False when this person is not in their own house at this minute.
        public bool AtHome(Citizen c,int day,float minute,out Indoor at)
        {
            at=default; if(!Flats.TryGetValue(c.Home,out var flat)) return false; var stops=For(c,day).Stops; int i=stops.Count-1; while(i>0 && Leaves(stops[i])>minute) i--;
            if(!Own(stops[i],flat) || minute<stops[i].From && stops[i].Way!=null && (i==0 || !Own(stops[i-1],flat))) return false;
            int first=i,last=i; while(first>0 && Own(stops[first-1],flat)) first--; while(last+1<stops.Count && Own(stops[last+1],flat)) last++;
            float arrive=first==0?-1e6f:stops[first].From, leave=last+1<stops.Count?Leaves(stops[last+1]):1e6f; int n=flat.Members.IndexOf(c); if(n<0) return false;
            if(!stays.TryGetValue(c.Id,out var stay) || stay.Day!=day || stay.Arrive!=arrive || stay.Leave!=leave) stays[c.Id]=stay=Plan_home(c,flat,n,stops,first,last,arrive,leave,day);
            var legs=stay.Legs; int at_=legs.Count-1; while(at_>0 && legs[at_].Begin>minute) at_--; var leg=legs[at_]; var to=leg.To; float gone=(minute-leg.Begin)*leg.Speed;
            if(gone>=0 && minute<leg.End)
            {
                FlatPlan.Along(leg.Way,gone,out float x,out float y,out float z,out float fx,out float fz); at=new Indoor{X=x,Y=y,Z=z,FaceX=fx,FaceZ=fz,Moving=true,Act=Act.Idle,Doing=at_==legs.Count-1 && leave<1e6f?"on the way out":"walking through the house"};
                at.Floor=(int)Math.Max(0,Math.Round((y-FlatPlan.Base)/FlatPlan.Height)); return true;
            }
            at=new Indoor{X=to.X,Z=to.Z,Floor=to.Floor,Y=FlatPlan.Level(to.Floor)+(leg.Sleep?flat.BedY(n)-.46f:0),FaceX=to.FaceX,FaceZ=to.FaceZ,Act=to.Act,Doing=to.Doing,Sleeping=leg.Sleep,Seated=to.Sit}; return true;
        }
        static float Leaves(Stop s)=>s.From-s.Length/s.Speed;
        static bool Own(Stop s,FlatPlan f)=>s.Spot.Indoors && s.Spot.Site==f.House;
        // One stretch at home: walk to a place, then stay there until the next one.
        sealed class Leg { public float Begin,End,Speed; public List<float[]> Way; public FlatPlan.Seat To; public bool Sleep; }
        sealed class Stay { public int Day; public float Arrive,Leave; public List<Leg> Legs; }
        readonly System.Collections.Concurrent.ConcurrentDictionary<string,Stay> stays=new System.Collections.Concurrent.ConcurrentDictionary<string,Stay>();
        Stay Plan_home(Citizen c,FlatPlan f,int n,List<Stop> stops,int first,int last,float arrive,float leave,int day)
        {
            var times=new SortedSet<float>(); float from=Math.Max(0,arrive),to=Math.Min(1440,leave); times.Add(from); for(int i=first;i<=last;i++) if(stops[i].From>from) times.Add(stops[i].From);
            for(float b=Block;b<1440;b+=Block) times.Add(b); times.Add(Math.Min(Rising(c),leave-14)); times.Add(Bedtime(c)); if(c.Age<3) { times.Add(390); times.Add(480); }
            var legs=new List<Leg>(); var door=new FlatPlan.Seat{X=0,Z=-.15f,FaceZ=1,Act=Act.Idle,Doing="on the way out"};
            void Add(FlatPlan.Seat seat,bool sleep,float since)
            {
                float x=0,z=-.15f; int floor=0; var before=legs.Count>0?legs[legs.Count-1]:null; if(before!=null) { x=before.To.X; z=before.To.Z; floor=before.To.Floor; if(before.Sleep && z<f.Partition) z=f.Partition-.17f; }
                else if(arrive<=0 && !sleep) { x=f.BedX(n); z=f.BedAt(n)<f.Partition?f.Partition-.17f:f.BedAt(n); floor=f.BedFloor(n); } // the day before ended in bed
                var way=before==null && arrive<=0 && sleep?new List<float[]>{new[]{seat.X,FlatPlan.Level(seat.Floor),seat.Z}}:f.Way(x,z,floor,seat.X,seat.Z,seat.Floor); if(sleep && way.Count>1 && seat.Z<f.Partition) way.RemoveAt(way.Count-1); // the last step is into bed
                float begin=before==null?since:Math.Max(since,before.End); legs.Add(new Leg{Begin=begin,End=begin+FlatPlan.Long(way)/Pace,Speed=Pace,Way=way,To=seat,Sleep=sleep});
            }
            foreach(float t in times)
            {
                if(t<from || t>=to || leave<1e6f && t>leave-10 && legs.Count>0 && !stops.Exists(s=>s.Act==Act.Hang && s.From==t)) continue; var seat=Target(c,f,n,stops,first,last,leave,t,out bool sleep); var now=legs.Count>0?legs[legs.Count-1]:null;
                if(now!=null && now.Sleep==sleep && now.To.Floor==seat.Floor && Math.Abs(now.To.X-seat.X)+Math.Abs(now.To.Z-seat.Z)<.01f) { if(now.To.Doing==seat.Doing) continue; }
                Add(seat,sleep,t);
            }
            if(leave<1e6f) while(true)
            {
                if(legs.Count==0) { Add(door,false,from); break; } var l=legs[legs.Count-1]; float z=l.Sleep && l.To.Z<f.Partition?f.Partition-.17f:l.To.Z; float length=FlatPlan.Long(f.Way(l.To.X,z,l.To.Floor,0,-.15f,0)),begin=leave-length/Pace;
                if(l.End<=begin) { Add(door,false,begin); break; } if(legs.Count==1 && arrive<=0) { legs.Clear(); Add(door,false,from); l=legs[0]; l.Speed=FlatPlan.Long(l.Way)/Math.Max(.1f,leave-l.Begin); l.End=leave; break; } legs.RemoveAt(legs.Count-1);
            }
            return new Stay{Day=day,Arrive=arrive,Leave=leave,Legs=legs};
        }
        /// Minutes from the front door to the window on the top floor.
        static float Climb(FlatPlan f)=>FlatPlan.Long(f.Way(0,-.15f,0,0,f.House.Hz-.62f,f.Top))/Pace;
        FlatPlan.Seat Target(Citizen c,FlatPlan f,int n,List<Stop> stops,int first,int last,float leave,float minute,out bool sleep)
        {
            int i=last; while(i>first && stops[i].From>minute) i--; var stop=stops[i]; sleep=false;
            bool plain=stop.Act==Act.Rest; float rise=Math.Min(Rising(c),leave-14), bed=Math.Max(Bedtime(c),0); bool ill=c.DawnHealth<35;
            if(plain && (stop.Doing!="at home" || ill || minute<rise || minute>=bed || c.Age<1 || c.Age<3 && minute>390 && minute<480))
            {
                sleep=true;
                return new FlatPlan.Seat{X=f.BedX(n),Z=f.BedAt(n),Floor=f.BedFloor(n),FaceZ=1,Act=Act.Rest,Doing=ill?"ill in bed":"asleep"};
            }
            if(stop.Act==Act.Hang) return new FlatPlan.Seat{X=0,Z=f.House.Hz-.62f,FaceZ=1,Floor=f.Top,Act=Act.Hang,Doing=stop.Doing};
            if(stop.Act==Act.Sit)
            {
                if(n<2) { var s=f.Chair(n); s.Doing=stop.Doing; return s; } var r=f.Rug(n); r.Act=Act.Sit; r.Doing=stop.Doing; return r;
            }
            // Awake at home: everybody changes place at the same moments, so no two of them ever want the same one.
            int block=(int)Math.Floor(minute/Block),older=0; for(int k=0;k<n;k++) if(f.Members[k].Age>=11) older++;
            FlatPlan.Seat seat; if(c.Age<11) seat=f.Rug(n,block%2==1); else { var all=f.Awake(); if(older<all.Count) seat=all[(older+block*2+(int)(Hash(f.Family,303)%7))%all.Count]; else { seat=f.Rug(n); seat.Act=Act.Idle; seat.Doing="talking with the family"; } }
            if(!plain) { seat.Act=stop.Act; seat.Doing=stop.Doing; } return seat;
        }
    }
}
