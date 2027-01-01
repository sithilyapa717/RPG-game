using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public enum Act { Rest, Idle, Hammer, Weave, Serve, Carry, Sweep, Guard, Sit, Talk, Play, Study, Shop, Water, Search, Pray, Train, Wash, Hang, Cook, Chop }

    // Where the wider town's residents are at every minute. The estate rules decide each person's work, hunger, health, schooling and arrests once a day.
    // This only turns those facts into a day on foot. It never changes them, and the twelve detailed residents do not use it.
    public sealed partial class Routine
    {
        public sealed class Stop { public TownPlan.Spot Spot; public float From, To, Speed=World.MetresPerMinute; public Act Act; public string Doing; public List<float[]> Way; public float Length; public bool Load; public Goods Goods; public Aim Aim; public int Duty; internal float[] Legs; internal string Walk; }
        public sealed class Day { public int Number; public List<Stop> Stops; public string Mood; }
        /// Above is how high over the foot of their building somebody is who is not on the ground there, or nothing.
        public struct Sight { public int Piece; public float E, N, FaceE, FaceN, Rise, Above; public bool Moving, Indoors, Load, Seated, Lying, Behind; public Goods Goods; public Act Act; public string Doing; public TownPlan.Site Site; }
        const float Pace = World.MetresPerMinute;

        public readonly TownPlan Plan;
        readonly Region region;
        readonly Footpaths streets;
        public Footpaths Streets => streets;
        /// The estate-wide life this town is part of, or null when somebody only looks at one town.
        public Lives Estate; public int Today=>plannedDay;
        /// Straight lines instead of streets, for trials of many years.
        public static bool Swift;
        readonly Dictionary<string, TownPlan.Site> homes = new Dictionary<string, TownPlan.Site>();
        readonly System.Collections.Concurrent.ConcurrentDictionary<string, Day> days = new System.Collections.Concurrent.ConcurrentDictionary<string, Day>();
        readonly Dictionary<string, List<TownPlan.Site>> roles = new Dictionary<string, List<TownPlan.Site>>();
        public readonly List<Citizen> People = new List<Citizen>();

        // A hamlet has no court or clinic of its own. People there use the nearest thing the place does have.
        static readonly Dictionary<string,string[]> instead=new Dictionary<string,string[]>
        {
            ["court"]=new[]{"lodge","hall","office"}, ["school"]=new[]{"temple","hall"}, ["alms"]=new[]{"temple","hall","store"},
            ["clinic"]=new[]{"temple","hall"}, ["tavern"]=new[]{"hall","green","well"}, ["stall"]=new[]{"store","mill","hall","barn"},
            ["green"]=new[]{"well","burial"}, ["well"]=new[]{"green"}, ["bench"]=new[]{"green","well"}, ["store"]=new[]{"barn","mill","hall","carpenter"},
            ["office"]=new[]{"hall","lodge","store","barn"}, ["gate"]=new[]{"lodge","green","well"}, ["lodge"]=new[]{"gate","hall"},
            ["pasture"]=new[]{"field","green"}, ["field"]=new[]{"pasture"}, ["mill"]=new[]{"store","barn"}, ["barn"]=new[]{"store"},
            ["cook"]=new[]{"tavern","hall"}, ["smith"]=new[]{"carpenter","store","barn"}, ["weaver"]=new[]{"store","barn"},
            ["carpenter"]=new[]{"store","barn"}, ["mine"]=new[]{"store","barn"}, ["temple"]=new[]{"hall","burial"}
        };
        List<TownPlan.Site> Role(string role)
        {
            if(roles.TryGetValue(role,out var own) && own.Count>0) return own;
            if(instead.TryGetValue(role,out var others))
                foreach(var other in others) if(roles.TryGetValue(other,out own) && own.Count>0) return own;
            return roles["home"];
        }
        int Posts(string role)=>roles.TryGetValue(role,out var own)?own.Count:0;
        // A place of work for everybody who has one: two at an ordinary stall or yard, as many as there are counters and benches where the rooms are really there.
        readonly Dictionary<string,TownPlan.Site[]> desks=new Dictionary<string,TownPlan.Site[]>();
        TownPlan.Site[] Desks(string role)=>desks.TryGetValue(role,out var all)?all:Array.Empty<TownPlan.Site>();
        void Count()
        {
            desks.Clear(); foreach(var r in roles)
            {
                var all=new List<TownPlan.Site>(); int Room(TownPlan.Site s)=>Math.Max(2,TownPlan.Places(s,r.Key=="gate"?"guard":"work")); int most=r.Value.Max(Room);
                for(int i=0;i<most;i+=2) foreach(var s in r.Value) for(int k=i;k<Math.Min(i+2,Room(s));k++) all.Add(s); desks[r.Key]=all.ToArray();
            }
        }

        public Routine(TownPlan plan, Region region)
        {
            Plan = plan; this.region = region; streets=new Footpaths(plan);
            foreach (var g in plan.Sites.Values.GroupBy(s => s.Role)) roles[g.Key] = g.OrderBy(s => s.Id, StringComparer.Ordinal).ToList();
            // The map groups the watch lodge with store buildings, but carts
            // unloading there used to block the only entrance for patrols.
            if(roles.TryGetValue("store",out var stores)) stores.RemoveAll(s=>s.Model=="Guardhouse" || s.Model=="WatchHouse");
            Count(); free=roles["home"].Where(s=>!s.Id.StartsWith("home:",StringComparison.Ordinal)).ToList();
            if(free.Count==0) throw new InvalidOperationException("The town needs residential buildings");
            while(Common(stride,free.Count)!=1) stride++;
            if(roles.TryGetValue("gate",out var gates)) outside=plan.Nodes.Values.Where(x=>gates.Any(g=>TownPlan.Places(g,"visit")>0 && (x.E-g.E)*g.FaceE+(x.N-g.N)*g.FaceN>14 && TownPlan.Gap(x.E,x.N,g.E,g.N)<160)).OrderBy(x=>x.Id,StringComparer.Ordinal).ToList();
            Refresh();
        }
        readonly Dictionary<string,int> rank=new Dictionary<string,int>();
        readonly Dictionary<string,int> workers=new Dictionary<string,int>();
        readonly List<TownPlan.Site> free;
        readonly System.Collections.Concurrent.ConcurrentDictionary<(TownPlan.Site,string),TownPlan.Site[]> nearby=new System.Collections.Concurrent.ConcurrentDictionary<(TownPlan.Site,string),TownPlan.Site[]>();
        readonly Dictionary<(float,float,string),TownPlan.Spot> waiting=new Dictionary<(float,float,string),TownPlan.Spot>();
        int stride=97;
        static int Common(int a,int b) { while(b!=0) { int t=a%b; a=b; b=t; } return a; }
        public void Refresh() => Still(Renew);
        void Renew()
        {
            version++; plannedDay=-1; People.Clear(); days.Clear(); rank.Clear(); workers.Clear(); homes.Clear();
            // Houses change shape when families rebuild them.
            foreach(var h in region.Street(Plan.Area))
                if(h.Style!=null && Plan.Sites.TryGetValue(h.Site,out var s))
                {
                    // A building site is already as large as the house that is going up, also in a game that has just been loaded.
                    if(h.Stage==5) s.Model=h.Task=="Clear"?h.Style.Substring(0,h.Style.IndexOf('>')):h.Style; House.Half(h.Style,h.Stage<5,out s.Hx,out s.Hz);
                }
            foreach(var c in region.Areas[Plan.Area])
            {
                if(c.Death!=0) continue;
                var house=region.HouseOf(c.Home);
                if(house!=null && Plan.Sites.TryGetValue(house.Site,out var roof)) homes[c.Home]=roof;
                else if(!homes.ContainsKey(c.Home))
                {
                    // Several families occupy different rooms at one address. Preserve named homes
                    // and the existing ward's permutation, including after a save or migration.
                    int id=int.TryParse(c.Home.Substring(c.Home.IndexOf('-')+1),out var n) && n>=0
                        ? n : (int)(Hash(c.Home,47)%(uint)free.Count);
                    homes[c.Home]=Plan.Sites.TryGetValue("home:"+c.Home,out var own)
                        ? own : free[(int)((long)id*stride%free.Count)];
                }
                People.Add(c);
                string role=c.Job=="cook"?"trader":c.Job;
                workers.TryGetValue(role,out int index); rank[c.Id]=index; workers[role]=index+1;
            }
            AssignFlats(); Walls(); Staff(); Lane(0); foreach(var s in Plan.Sites.Values) if(s.Door.Link==null) Plan.Attach(s.Door);
        }
        // Every temple, clinic, field and fold needs somebody, also where no resident has it as a trade. People from the most crowded trades lend a hand there.
        readonly Dictionary<string,(TownPlan.Site Site,int Slot)> posts=new Dictionary<string,(TownPlan.Site,int)>();
        void Staff()
        {
            posts.Clear(); bool Has(params string[] jobs)=>jobs.Any(workers.ContainsKey);
            var open=new List<(TownPlan.Site,int)>(); bool small=People.Count<120;
            void Need(string role,int each,params string[] trades) { if(Has(trades) || !roles.TryGetValue(role,out var list)) return; foreach(var s in list) for(int i=0;i<(small?1:each);i++) open.Add((s,i)); }
            Need("temple",3); Need("clinic",2,"healer"); Need("court",3); Need("alms",3); foreach(var great in new[]{"manor","noble","training","baths"}) if(roles.TryGetValue(great,out var courts)) foreach(var s in courts) { int n=Math.Min(14,TownPlan.Places(s,"guard")+TownPlan.Places(s,"work")); for(int i=0;i<(n>0?n:great=="manor"?4:1);i++) open.Add((s,i)); } Need("hall",2); Need("school",2); Need("tavern",3,"innkeeper"); Need("cook",2,"cook","trader");
            Need("stall",1,"cook","trader"); Need("lodge",2,"guard","watch","warden"); Need("gate",2,"guard","watch","warden"); Need("mill",2,"miller"); Need("barn",2,"farmer"); Need("pasture",2,"herder");
            Need("weaver",2,"weaver"); Need("smith",2,"smith","farrier"); Need("mine",2,"miner"); Need("carpenter",2,"woodworker"); Need("field",3,"farmer","labourer"); Need("burial",1);
            var hands=People.Where(c=>c.Age>=18 && c.Age<70 && c.Job!="retired" && c.Job!="guard" && c.Job!="healer").GroupBy(c=>c.Job).Select(g=>new Queue<Citizen>(g.OrderBy(c=>Hash(c.Id,911)).ThenBy(c=>c.Id,StringComparer.Ordinal))).ToList();
            int most=hands.Sum(q=>q.Count)/3;
            foreach(var p in open)
            {
                if(posts.Count>=most) break;
                var from=hands.OrderByDescending(q=>q.Count).ThenBy(q=>q.Count>0?q.Peek().Id:"",StringComparer.Ordinal).First(); posts[from.Dequeue().Id]=p;
            }
        }
        List<TownPlan.Node> lanes;
        // The lanes round the edge of a settlement, for a stroll or a round of the watch.
        TownPlan.Spot Lane(uint seed)
        {
            if(lanes==null)
            {
                var mid=Plan.Sites.Values.Where(x=>x.Role=="home").ToList(); float e=mid.Average(x=>x.E),n=mid.Average(x=>x.N);
                var all=Plan.Nodes.Values.OrderBy(x=>TownPlan.Gap(x.E,x.N,e,n)).ThenBy(x=>x.Id,StringComparer.Ordinal).ToList(); lanes=all.Skip(all.Count/2).ToList();
            }
            if(lanes.Count==0) return Role("home")[0].At(0,Role("home")[0].Hz+2); var to=lanes[(int)(seed%(uint)lanes.Count)]; return new TownPlan.Spot{E=to.E,N=to.N,Turn=seed/7%360};
        }
        string built="";
        // The walking map follows the builders: a new house is walked around from the day its footings are dug.
        void Walls()
        {
            var now=new System.Text.StringBuilder(); var up=new Dictionary<string,bool>();
            foreach(var h in region.Street(Plan.Area)) { up[h.Site]=h.Stage>1; if(Plan.Sites.TryGetValue(h.Site,out var s)) now.Append(h.Site).Append(h.Stage>1?'+':'-').Append((int)(s.Hx*10)).Append(';'); }
            string text=now.ToString(); if(text==built) return; built=text; rings.Clear();
            streets.Build(s=>up.TryGetValue(s.Id,out bool stands)?stands:s.Role!="lot");
        }
        public TownPlan.Site Home(Citizen c) => homes[c.Home];
        public int Households => homes.Count;
        public void MoveAside(TownPlan.Spot spot,string id)
        {
            var key=(spot.E,spot.N,id);
            if(!waiting.TryGetValue(key,out var p))
            {
                streets.StoppingPlace(spot,Hash(id,17));
                waiting.Add(key,spot);
            }
            else { spot.E=p.E; spot.N=p.N; }
        }

        static uint Hash(string s, int salt) { uint h = unchecked(2166136261u ^ (uint)(salt * 7919)); foreach (char c in s) h = unchecked((h ^ c) * 16777619u); h ^= h >> 15; h = unchecked(h * 2246822519u); return h ^ (h >> 13); }

        // Whoever gets up first is planned first, so nobody is still waiting for a plan when they should be out in the street.
        Citizen[] queue=new Citizen[0];
        static float Rises(Citizen c,int day)=>5+(int)(Hash(c.Id,day*64+1)%95);
        void Begin(int day)
        {
            cursor=0; days.Clear(); occupied.Clear(); shortcuts=fullStops=0;
            queue=People.OrderBy(c=>Rises(c,day)).ThenBy(c=>c.Id,StringComparer.Ordinal).ToArray(); plannedDay=day;
        }
        public bool Planned(Citizen c,int day)=>plannedDay==day && days.ContainsKey(c.Id);

        // Plans are worked out by all processor cores together, away from the picture. A batch is planned side by side against the places taken so far, then entered
        // in the book one by one; whoever finds their place just taken plans again. So the result never depends on how fast the computer is.
        const int Batch=48; static readonly object estate=new object(); static int asking; public static int Cores=Math.Max(1,Environment.ProcessorCount/2); System.Threading.Tasks.Task worker; int version;
        /// The estate must hold still while plans are being made from it, and the other way round.
        public static void Still(Action change) { System.Threading.Interlocked.Increment(ref asking); try { lock(estate) change(); } finally { System.Threading.Interlocked.Decrement(ref asking); } }
        void Advance(int day)
        {
            int first=cursor,count=Math.Min(Batch,queue.Length-first); if(count<=0) return; var made=new Day[count];
            if(Cores>1) System.Threading.Tasks.Parallel.For(0,count,new System.Threading.Tasks.ParallelOptions{MaxDegreeOfParallelism=Cores},i=>made[i]=Make(queue[first+i],day)); else for(int i=0;i<count;i++) made[i]=Make(queue[first+i],day);
            for(int i=0;i<count;i++)
            {
                var c=queue[first+i]; if(!made[i].Stops.All(s=>s.Way==null && !s.Spot.Seat || !Shared(s) || s.Spot==made[i].Stops[0].Spot || Free(s.Spot,s.From,s.To))) made[i]=Make(c,day);
                foreach(var s in made[i].Stops) if(s.Way!=null || s.Spot.Seat) Book(s); days[c.Id]=made[i];
            }
            cursor=first+count;
        }
        /// Sees to it that somebody is working out everybody's day. True when all have one.
        public bool PlanAll(int day)
        {
            if(plannedDay==day && cursor>=queue.Length) return true;
            if(Estate!=null) { Estate.Hurry(Plan.Area); return false; }
            if(worker!=null && !worker.IsCompleted) return false; if(worker!=null && worker.IsFaulted) { var e=worker.Exception; worker=null; throw e; }
            Still(()=>{ if(plannedDay!=day) Begin(day); }); int mine=version;
            worker=System.Threading.Tasks.Task.Run(()=>{ while(true) { lock(estate) { if(version!=mine || plannedDay!=day || cursor>=queue.Length) return; Advance(day); } if(asking>0) System.Threading.Thread.Sleep(1); } }); return false;
        }
        /// A little of the planning of one day. True when it is finished.
        internal bool Work(int day)
        {
            if(asking>0) System.Threading.Thread.Sleep(1);
            lock(estate) { if(plannedDay!=day) Begin(day); if(cursor<queue.Length) Advance(day); return cursor>=queue.Length; }
        }
        /// Until when this person stays exactly where they are now, or -1 while they are on the move.
        public float Settled(Citizen c,int day,float minute)
        {
            var stops=For(c,day).Stops; int i=stops.Count-1; while(i>0 && stops[i].From-stops[i].Length/stops[i].Speed>minute) i--;
            var s=stops[i]; if(minute<s.From && s.Way!=null || s.Act==Act.Play && !s.Spot.Indoors || s.Spot.Tower!=null || s.Spot.Cell!=0) return -1;
            return i+1<stops.Count?stops[i+1].From-stops[i+1].Length/stops[i+1].Speed:1e9f;
        }

        // Minutes are counted from 06:00, when the estate's own day begins.
        public Day For(Citizen c, int day)
        {
            return days.TryGetValue(c.Id, out var d) && d.Number == day ? d : Wake(c, day);
        }
        // Apart from For, because that one is asked thousands of times in every picture and must leave nothing behind to clear away.
        Day Wake(Citizen c, int day)
        {
            Still(()=>{ if(plannedDay!=day) Begin(day); while(cursor<queue.Length && !days.ContainsKey(c.Id)) Advance(day); });
            if(days.TryGetValue(c.Id,out var d)) return d;
            throw new ArgumentException("No active city resident "+c.Id);
        }

        Day Make(Citizen c, int day)
        {
            int salt = day * 64; int Roll(int k, int sides) => (int)(Hash(c.Id, salt + k) % (uint)sides);
            int Always(int k, int sides) => (int)(Hash(c.Id, -k) % (uint)sides); // the same every day
            string profession=c.Job=="cook"?"trader":c.Job;
            int duty=(rank[c.Id]+day*7)%workers[profession];
            float gait=Pace*(.925f+Always(802,21)*.01f);
            if(c.Age<10 || c.Age>=70) gait*=.84f;
            if(c.DawnHealth<60 || c.DawnHunger>1) gait*=.84f;
            var home = homes[c.Home]; var stops = new List<Stop>();
            var bed = home.Model=="SmallHome"?Inside(home,c.Id):home.At(0,-.15f,true); float now = 5 + Roll(1, 95);
            stops.Add(new Stop { Spot = bed, From = 0, To = now, Act = Act.Rest, Doing = "at home" });

            Aim deed=Aim.None;
            void Go(TownPlan.Spot to, float minutes, Act act, string doing, bool load = false)
            {
                var stop=Visit(stops[stops.Count-1],to,minutes,act,doing,load,
                    load?gait*.85f:gait,Hash(c.Id,stops.Count+salt),bed);
                stop.Aim=act==Act.Sit && (doing=="eating at midday" || doing=="having supper")?Aim.Meal:deed;
                // Shopping and well water go home in a basket or a bucket. Goods for work are what the errand says.
                var before=stops[stops.Count-1]; if(load || act==Act.Carry) stop.Goods=Cargo.Of(doing,c.Job,Hash(c.Id,stops.Count+salt+7)); else if(before.Act==Act.Shop && before.Doing.StartsWith("buying",StringComparison.Ordinal)) stop.Goods=Goods.Basket; else if(before.Act==Act.Water) stop.Goods=Goods.Water;
                stops.Add(stop); now=stop.To;
            }
            TownPlan.Site Pick(string role, int k) { var list = Role(role); return list[(int)(Hash(c.Id, k) % (uint)list.Count)]; }
            TownPlan.Site Near(string role,int choices,int k)
            {
                if(!nearby.TryGetValue((home,role),out var list))
                    nearby[(home,role)]=list=Role(role).OrderBy(s=>TownPlan.Gap(s.E,s.N,home.E,home.N)).ToArray();
                return list[Roll(k,Math.Min(choices,list.Length))];
            }
            // Where there is no inn, people meet at the well or on the green instead, out in the open.
            void Inn(int k,float minutes,string doing) { var s=Pick("tavern",k); if(s.Role=="well" || s.Role=="green") Go(s.Role=="well"?Inside(s,c.Id):Front(s,k),minutes,Act.Talk,"talking with the neighbours"); else Go(Inside(s,c.Id),minutes,Act.Sit,s.Role=="home"?"visiting a neighbour":doing); }
            // Trading, meeting and drawing water happen outdoors where you can see them.
            TownPlan.Spot Front(TownPlan.Site s, int k)
            {
                float side=Hash(c.Id,k)%100/100f-.5f;
                float x=side*Math.Max(1.5f,s.Hx*1.5f);
                if(s.Role=="store") x+=(side<0?-1:1)*.95f;
                // People at a storehouse sort, wait and carry in every direction. Only customers all look at the counter.
                if(s.Role!="store") return s.At(x,s.Hz+.9f+Hash(c.Id,k+1)%100/70f);
                var spot=s.At(x*1.25f,s.Hz+.9f+Hash(c.Id,k+1)%100/38f); spot.Turn+=Hash(c.Id,k+2)%240-120; return spot;
            }
            // Close enough to a front wall to work on it, beside the door or at one of the windows.
            TownPlan.Spot Wall(TownPlan.Site s,int k) { float side=Hash(c.Id,k)%2==0?-1:1; float x=side*(.75f+Hash(c.Id,k+1)%100/100f*Math.Max(0,s.Hx-1.5f)); return s.At(s.Role=="home"?Frontage.Clear(s,x):x,s.Hz+.62f); }
            // Beside the door, with the broom towards it, so that nobody has to step over the sweeper.
            TownPlan.Spot Step(int k) { float side=Hash(c.Id,salt+k)%2==0?-1:1; if(home.DoorX*side>home.Hx-1.5f) side=-side; var p=Sweeping(home,side); return p; }
            TownPlan.Spot Yard(TownPlan.Site s, int k) => s.At((Always(k, 2) == 0 ? 1 : -1) * (1.6f + Always(k + 1, 100) / 100f * Math.Max(0.3f, s.Hx - 2)), s.Hz + 1.3f);
            TownPlan.Spot Ring(TownPlan.Site s, int k, float reach) { double a = Hash(c.Id, k) % 628 / 100.0; float r = Math.Max(s.Hx, 1) * reach * (s.Hx < 2 ? 1 : 0.4f + Hash(c.Id, k + 5) % 100 / 160f); if (s.Hx < 2 && s.Role == "green") r = s.Hx * 1.42f + .75f + Hash(c.Id, k + 5) % 100 * .012f; /* round the statue, not on it */ var p = s.At((float)Math.Sin(a) * r, (float)Math.Cos(a) * r); p.Turn = (float)(Math.Atan2(s.E - p.E, s.N - p.N) * 180 / Math.PI); return p; }
            void Leisure(int k)
            {
                if(c.GriefUntil>region.Days && Posts("burial")>0 && Roll(k+3,3)==0) { Go(Ring(Role("burial")[0],salt+k,.7f),20+Roll(k+2,30),Act.Idle,"visiting a grave"); return; }
                // A city has more to offer than a village: baths, a guild hall full of news, a training ground, prayers.
                if(Posts("baths")>0) switch(Roll(k+3,14))
                {
                    case 0: case 1: Go(Inside(Near("baths",1,k+1),c.Id),40+Roll(k+2,40),Act.Sit,"soaking at the bathhouse"); return;
                    case 2: case 3: if(Plan.Sites.TryGetValue("guild",out var guild)) { Go(Inside(guild,c.Id),35+Roll(k+2,50),Act.Sit,"hearing the news at the guild hall"); return; } break;
                    case 4: case 5: if(c.Age>=14 && c.Age<50 && Posts("training")>0) { Go(Inside(Near("training",1,k+1),c.Id),30+Roll(k+2,40),Act.Train,"practising with a master at arms"); return; } break;
                    case 6: case 7: if(Posts("temple")>0) { Go(Inside(Near("temple",2,k+1),c.Id),15+Roll(k+2,25),Act.Pray,"praying at the temple"); return; } break;
                    case 9: if(Posts("court")>0) { Go(Inside(Role("court")[0],c.Id),30+Roll(k+2,30),Act.Sit,"listening to a case at the court"); return; } break;
                    case 10: if(c.Age>=18 && Posts("hall")>0) { Go(Inside(Role("hall")[0],c.Id),10+Roll(k+2,12),Act.Talk,"asking for a permit at the town hall"); return; } break;
                    case 8: if(Plan.Sites.TryGetValue("green:garden",out var garden)) { Go(Inside(garden,c.Id),30+Roll(k+2,40),Act.Sit,"listening to the band in the garden"); return; } break;
                }
                switch (Roll(k, 12))
                {
                    case 9: Go(Front(home,salt+k),12+Roll(k+2,16),Act.Talk,"chatting on the doorstep"); break;
                    case 10: case 11: Go(bed,45+Roll(k+2,60),Act.Rest,"at home"); break;
                    case 6: Go(Lane(Hash(c.Id,salt+k)),3+Roll(k+2,10),Act.Idle,"taking a walk round the edge of town"); break;
                    case 7: Go(Posts("temple")>0 ? Roll(k+2,2)==0?Inside(Near("temple",2,k+1),c.Id):Front(Near("temple",2,k+1),salt+k) : Front(Near("home",6,k+1),salt+k),18+Roll(k+2,25),Act.Idle,Posts("temple")>0?"at the temple":"visiting a neighbour"); break;
                    case 8: Go(Lane(Hash(c.Id,salt+k+9)),12+Roll(k+2,25),Act.Search,"picking herbs by the lane"); break;
                    case 0: Go(Ring(Near("green", 3, k + 1), salt + k, 0.75f), 9 + Roll(k + 2, 14), Act.Talk, "talking with neighbours"); break;
                    case 1: Inn(salt + k, 35 + Roll(k + 2, 60), "at the inn"); break;
                    case 2: Go(Front(Near("stall", 6, k + 1), salt + k), 3 + Roll(k + 2, 6), Act.Shop, "buying food"); break;
                    case 3: Go(Ring(Near("well", 2, k + 1), salt + k, 1.5f), 3 + Roll(k + 2, 4), Act.Water, "drawing water"); break;
                    case 4: Go(Bench(Near("bench", 6, k + 1), c.Id), 14 + Roll(k + 2, 26), Act.Sit, "resting on a bench"); break;
                    default: Go(Front(Near("home", 6, k + 1), salt + k), 12 + Roll(k + 2, 18), Act.Talk, "visiting a neighbour"); break;
                }
            }

            bool hungry = c.DawnHunger > 0, ill = c.DawnHealth < 50; string mood = hungry ? "hungry" : ill ? "unwell" : c.GriefUntil > region.Days ? "grieving" : c.DawnDebt > 0 ? "worried about debt" : "";
            if (c.DawnJail > region.Days) { stops.Clear(); stops.Add(new Stop { Spot = Custody(c), From = 0, To = 1440, Act = Act.Sit, Doing = Held(c) }); return new Day { Number = day, Stops = stops, Mood = "under arrest" }; }
            // Let out this morning: the way home begins where the night was spent.
            if (c.DawnFreed) { now = 25 + Roll(1, 40); stops[0] = new Stop { Spot = Custody(c), From = 0, To = now, Act = Act.Sit, Doing = "waiting to be let out" }; Go(bed, 30 + Roll(2, 60), Act.Rest, "at home again"); }
            var duties = c.DawnDuty == null ? null : c.DawnDuty.Split(';'); if (duties != null && !ill) Early();
            if(c.School!=null && c.Age<18)
            {
                var campus=Role("school")[0];
                stops.Clear();
                stops.Add(new Stop{Spot=Settled(campus,Act.Study,"boarding at",c.Id,0,360),From=0,To=360,Act=Act.Study,Aim=Aim.Study,Doing="boarding at the "+c.School+" academy"});
                Go(Front(campus,84),30,Act.Talk,"on a study break");
                Go(Inside(campus,c.Id),1440,Act.Rest,"in the dormitory");

                return new Day { Number=day, Stops=stops, Mood=mood };
            }
            if (c.Age < 4) { stops[0].To = 1440; return new Day { Number = day, Stops = stops, Mood = mood }; }
            bool washes=(c.DawnChore&Chore.Wash)!=0 && !ill && Flats.ContainsKey(c.Home) && home.Model!="SmallHome", hung=false; if((c.DawnChore&Chore.TakeIn)!=0 && !ill && Flats.ContainsKey(c.Home)) Washing(false);
            if(washes) { if(Posts("well")>0) Go(Ring(Near("well",2,65),salt+65,1.5f),3+Roll(66,3),Act.Water,"drawing water for the washing"); Go(Tub(),16+Roll(67,14),Act.Wash,"washing clothes at the door"); Washing(true); hung=true; }
            if(!ill && Flats.ContainsKey(c.Home) && home.Model!="SmallHome") { if((c.DawnChore&(Chore.Fetch|Chore.Chop|Chore.Stack|Chore.Bundle))!=0) Firewood(); if((c.DawnChore&Chore.Step)!=0) Go(Step(74),5+Roll(75,5),Act.Sweep,"sweeping the step"); }
            deed=Aim.Errand; Errand(); deed=Aim.None;
            if((c.DawnChore&Chore.Mend)!=0 && Posts("smith")>0) { deed=Aim.Mend; Go(Counter(Near("smith",3,68)),3+Roll(69,4),Act.Shop,"leaving a broken tool with the smith"); deed=Aim.None; }
            if((c.DawnChore&Chore.Dress)!=0 && Posts("weaver")>0) { deed=Aim.Dress; Go(Counter(Near("weaver",3,70)),5+Roll(71,6),Act.Shop,"buying new clothes"); deed=Aim.None; }
            if (ill) { deed=Aim.Heal; Go(Inside(Pick("clinic", 3), c.Id), 60 + Roll(3, 60), Act.Sit, "seeing the healer"); deed=Aim.None; }
            else if (hungry)
            {
                Go(Front(Near("stall", 8, 5), salt + 4), 30 + Roll(5, 30), Act.Search, "looking for food");
                if (Roll(6, 2) == 0) Go(Front(Role("alms")[0], salt + 6), 45, Act.Search, "queueing for a free meal");
            }
            bool care=c.DawnCare;
            bool nights=c.Job=="guard" && c.Age>=18 && c.Age<70 && rank[c.Id]%6==0 || posts.TryGetValue(c.Id,out var kept) && kept.Site.Role=="lodge" && kept.Slot==1;
            if(duties!=null) nights=false;
            if(nights && !care && !ill) { Watchman(); return new Day { Number = day, Stops = stops, Mood = mood }; }
            if(care && !ill)
            {
                Go(bed,180,Act.Rest,"caring for family");
                Go(Front(home,71),30,Act.Talk,"checking on the children");
                Go(bed,240,Act.Rest,"caring for family");
            }
            else if (!ill)
            {
                deed=Aim.Company;
                if (c.Age < 10) for (int k = 10; now < 660; k += 4)
                    switch (Roll(k, 8))
                    {
                        case 0: Go(Ring(Near("green", 4, k + 2), salt + k, 0.9f), 20 + Roll(k + 1, 35), Act.Play, "playing on the green"); break;
                        case 1: case 2: case 3: Go(bed, 60 + Roll(k + 1, 70), Act.Rest, "at home"); break;
                        case 4: Go(Step(k), 6 + Roll(k + 1, 8), Act.Sweep, "sweeping the step"); break;
                        default: Go(Front(Roll(k + 3, 2) == 0 ? home : Near("home", 5, k + 2), salt + k), 22 + Roll(k + 1, 35), Act.Play, "playing in the street"); break;
                    }
                else if (c.Age < 18)
                {
                    var teacher = c.Mentor != null && region.Residents.TryGetValue(c.Mentor, out var m) && m.Death == 0 ? m : null;
                    deed=Aim.Study; if (teacher != null && Always(7, 2) == 0) Work(teacher.Job, 330, "learning to be a " + teacher.Job);
                    else Go(Inside(Role("school")[0], c.Id), 210, Act.Study, Posts("school")+Posts("temple")+Posts("hall")>0 ? "at the temple school" : "at lessons in a neighbour's house"); deed=Aim.Company;
                    for (int k = 30; now < 620; k += 4) switch(Roll(k,8))
                    {
                        case 0: if(Posts("well")>0) Go(Ring(Near("well",2,k),salt+k,1.5f),3+Roll(k+1,3),Act.Water,"drawing water for the house"); Go(bed,25+Roll(k+2,30),Act.Rest,"at home"); break;
                        case 1: Go(Front(Near("stall",6,k),salt+k),3+Roll(k+1,5),Act.Shop,"buying bread for the family"); Go(bed,20+Roll(k+2,30),Act.Rest,"at home"); break;
                        case 2: Go(Step(k),9+Roll(k+1,9),Act.Sweep,"sweeping the step"); break;
                        case 3: Go(Ring(Near("green",3,k),salt+k,.9f),12+Roll(k+1,16),Act.Play,"with friends"); break;
                        case 4: Go(Ring(Near("green",3,k),salt+k,.9f),10+Roll(k+1,14),Act.Talk,"talking with friends"); break;
                        case 5: Go(Bench(Near("bench",6,k),c.Id),20+Roll(k+1,25),Act.Study,"reading a book on a bench"); break;
                        case 6: Go(bed,40+Roll(k+1,40),Act.Study,"practising lessons"); break;
                        default: Go(bed,35+Roll(k+1,45),Act.Rest,"at home"); break;
                    }
                }
                else if (c.Age >= 70 || c.Job == "retired") for (int k = 50; now < 600; k += 4) Leisure(k);
                else { deed=Aim.Work; int end = 610 + Roll(8, 110); if(c.Hand && c.WorkSite==null && Posts("field")>0) Tend(Near("field",12,37),0,end); else if(c.WorkSite==null && posts.TryGetValue(c.Id,out var post)) Tend(post.Site,post.Slot,end); else Work(c.Job, end, null); deed=Aim.Company; }
                if(hung) { Washing(false); hung=false; } if (c.Age >= 14 && now < 800) for (int k = 80; k < 80 + 4 * Roll(9, 3); k += 4) Leisure(k);
                if (c.Age >= 16 && !hungry && now < 900 && Roll(90, 100) < 34) Evening();
            }
            if(hung) Washing(false);
            if (duties != null && !ill) Late();
            deed=Aim.None; Go(bed, 0, Act.Rest, "at home"); stops[stops.Count - 1].To = Math.Max(1440, stops[stops.Count - 1].From + 1);
            return new Day { Number = day, Stops = stops, Mood = mood };

            // What the law wants of somebody today: see Crimes.cs. People are at home early and late, so that is when the watch calls.
            bool Order(int i, out string verb, out Citizen whom, out TownPlan.Site at, out string wrong)
            {
                var part = duties[i].Split(':'); verb = part[0]; at = null; region.Residents.TryGetValue(part[2], out whom); int number = int.Parse(part[1]); var f = region.Cases.Find(x => x.Number == number); wrong = f == null || !f.Killing ? "the robbery" : "the killing"; if (f == null) return false;
                if (verb == "report") at = Watchhouse(); else if (verb == "look") { if (f.Place == null || !Plan.Sites.TryGetValue(f.Place, out at)) at = Role("green")[0]; } else if (whom == null || !homes.TryGetValue(whom.Home, out at)) return false; return true;
            }
            void Call(int i, float minutes, Act act, string doing, TownPlan.Site at) { var was = deed; deed = Aim.Inquire; Go(at.Role == "home" ? Step_(at, i) : Front(at, salt + 400 + i), minutes, act, doing); stops[stops.Count - 1].Duty = i; deed = was; }
            TownPlan.Spot Step_(TownPlan.Site s, int i) { var p = s.At(s.DoorX + (i % 2 == 0 ? .55f : -.55f), s.Hz + 1.15f); p.Turn = s.Turn + 180; return p; }
            void Early()
            {
                for (int i = 0; i < duties.Length; i++) if (Order(i, out var verb, out var whom, out var at, out var wrong))
                {
                    if (verb == "catch") { if (stops.Count == 1) stops[0].To = now = 1 + Roll(410, 4); Call(i, 9, Act.Guard, "waiting for " + whom.Name + " at the door", at); }
                    else if (verb == "report") Call(i, 7 + Roll(411 + i, 6), Act.Talk, "telling the watch about a robbery", at); else if (verb == "look") Call(i, 12 + Roll(412 + i, 10), Act.Search, "looking over the place of " + wrong, at);
                }
            }
            void Late()
            {
                for (int i = 0; i < duties.Length; i++) if (Order(i, out var verb, out var whom, out var at, out var wrong) && (verb == "ask" || verb == "await"))
                {
                    if (now < 800) Go(bed, 800 - now, Act.Rest, "at home"); if (now > 1020) return;
                    if (verb == "ask") Call(i, 8 + Roll(420 + i, 6), Act.Talk, "asking " + whom.Name + " about " + wrong, at); else Call(i, 12, Act.Guard, "waiting for " + whom.Name + " at the door", at);
                }
            }

            // The wash is done in a tub beside the own door and dries on a rack there, or on a pole from the upper window when there is one.
            TownPlan.Spot Tub()=>home.At(Frontage.Rack(home)+((Hash(c.Home,71)&1)==0?-.45f:.45f),home.Hz+.75f);
            TownPlan.Spot Counter(TownPlan.Site s)=>TownPlan.Real(s)?Inside(s,c.Id):Front(s,salt+72);
            void Washing(bool up)
            {
                var was=deed; deed=up?Aim.Hang:Aim.TakeIn; string say=up?"hanging out the washing":"taking in the washing"; float time=up?5:3;
                if(Upstairs(c.Home)) Go(bed,time+2+Climb(Flats[c.Home])*2,Act.Hang,say); else { var p=Airing(home,c.Home); p=home.At(p.E,home.Hz+1.15f); p.Turn=home.Turn+180; Go(p,time,Act.Hang,say); } deed=was;
            }
            // A log from the wood store, split on the block in front of the house and stacked against its wall. Whoever cannot do it has a bundle brought.
            void Firewood()
            {
                var was=deed; bool bundle=(c.DawnChore&Chore.Bundle)!=0,fetch=bundle || (c.DawnChore&Chore.Fetch)!=0; TownPlan.Site house=home; if(c.WoodFor!=null && homes.TryGetValue(c.WoodFor,out var theirs)) house=theirs;
                string from=Posts("store")>0?"store":Posts("barn")>0?"barn":null; if(fetch) { deed=bundle?Aim.Bundle:Aim.Fetch; Go(from==null?Front(home,salt+76):Front(Near(from,2,76),salt+76),2+Roll(77,4),Act.Idle,bundle?"asking for split wood at the "+(from??"barn"):from=="store"?"choosing a log at the wood store":"choosing a log for the fire"); }
                TownPlan.Spot At(float x,float ahead) { var p=house.At(x,house.Hz+ahead); p.Turn=house.Turn+180; return p; } bool room=house.WoodSide!=0;
                if((c.DawnChore&Chore.Chop)!=0) { deed=Aim.Chop; Go(room?At(Frontage.Block(house),1.12f):Front(house,salt+80),13+Roll(78,13),Act.Chop,"chopping firewood",fetch); }
                deed=Aim.Stack; Go(room?At(Frontage.Wood(house),1.12f):house.At(house.DoorX,0,true),4+Roll(79,4),Act.Carry,bundle?"stacking firewood for a neighbour":"stacking firewood",true); deed=was;
            }
            // Out by the gate and in again: whoever brings goods pays the toll.
            void Gate(bool toll) { if(!roles.TryGetValue("gate",out var all)) return; var g=all.Where(x=>TownPlan.Places(x,"visit")>0).OrderBy(x=>TownPlan.Gap(x.E,x.N,stops[stops.Count-1].Spot.E,stops[stops.Count-1].Spot.N)).FirstOrDefault(); if(g==null) return; var was=deed; deed=toll?Aim.Toll:Aim.None; Go(Inside(g,c.Id),1.2f+Roll(73,10)*.1f,Act.Talk,toll?"paying the toll at the gate":"showing papers at the gate",toll); deed=was; }

            // Supper at home, then out again until bedtime.
            void Evening()
            {
                Go(bed,Math.Max(25,735+Roll(91,75)-now),Act.Sit,"having supper"); float late=850+Roll(92,150);
                for(int k=93,turn=0;now<late && turn<3;k+=5,turn++) switch(Roll(k,5))
                {
                    case 0: Inn(salt+k,40+Roll(k+1,60),"spending the evening at the inn"); break;
                    case 1: Go(Ring(Near("green",5,k+1),salt+k,.8f),12+Roll(k+2,18),Act.Talk,"telling stories on the green"); break;
                    case 2: Go(Lane(Hash(c.Id,salt+k)),4+Roll(k+1,12),Act.Idle,"taking an evening walk"); break;
                    case 3: Go(Front(Near("home",9,k+1),salt+k),14+Roll(k+2,20),Act.Talk,"talking at a neighbour's door"); break;
                    default: Go(Bench(Near("bench",6,k+1),c.Id),20+Roll(k+2,40),Act.Sit,"enjoying the evening air"); break;
                }
            }
            // Sleeps by day, walks the streets while the others sleep.
            void Watchman()
            {
                float wake=640+Roll(1,90); if(stops.Count==1) { stops[0].To=now=wake; stops[0].Doing="sleeping after the night watch"; } else Go(bed,Math.Max(30,wake-now),Act.Rest,"sleeping after the night watch");
                Go(Bench(Near("bench",5,2),c.Id),15+Roll(3,25),Act.Sit,"sitting in the sun before the watch"); Go(bed,Math.Max(20,770+Roll(4,40)-now),Act.Sit,"having supper");
                int number=rank[c.Id]/6; for(int k=300,turn=0;now<1330 && turn<40;k+=5,turn++)
                {
                    if(c.Job=="guard" && number<Posts("gate")*2) { var post=roles["gate"][number/2]; Go(post.At(number%2==0?-2.7f:2.7f,post.Hz+1),Math.Max(20,Math.Min(110,1350-now)),Act.Guard,"keeping the night watch"); }
                    else if(c.Job=="guard" && Plan.Walls!=null && number-Posts("gate")*2<Plan.Walls.Towers.Count && turn%4!=3 && now<1240) Go(Plan.Walls.Towers[number-Posts("gate")*2].Door,Math.Max(20,Math.Min(130,1350-now)),Act.Guard,"keeping the night watch on the wall");
                    else if(turn%5==4 && now<1240) Go(Inside(Plan.Sites.TryGetValue("lodge",out var lodge)?lodge:Role("lodge")[0],c.Id),20+Roll(k,20),Act.Study,"warming up at the lodge");
                    else Go(now>1240?Front(Near("home",40,salt+k),k):turn%2==0?Front(Pick("home",salt+k),k):Lane(Hash(c.Id,salt+k)),4+Roll(k,7),Act.Guard,"on the night round");
                }
                Go(bed,0,Act.Rest,"at home"); stops[stops.Count-1].To=Math.Max(1440,now+1);
            }
            string Making(bool smith) => c.DawnCraft switch { Craftwork.Spin=>"spinning wool into yarn",Craftwork.Weave=>"weaving cloth",Craftwork.Dye=>"dyeing cloth",Craftwork.Sew=>"sewing clothes",Craftwork.Forge=>"forging new tools",Craftwork.Mend=>"mending a broken tool",Craftwork.Nails=>"making nails and hinges",_=>smith?"working metal":"weaving cloth" };
            // Keeps one particular place going all day.
            void Tend(TownPlan.Site s,int slot,float until)
            {
                for(int k=200,turn=0;now<until && turn<30;k+=5,turn++)
                {
                    float left=Math.Max(10,until-now); if(turn>0 && now>330 && now<420 && Roll(11,3)!=0 && stops.All(x=>x.Doing!="eating at midday")) { Go(bed,25+Roll(k,12),Act.Sit,"eating at midday"); continue; }
                    TownPlan.Spot On(float part) { var at=s.At((Hash(c.Id,salt+k)%200/100f-1)*Math.Max(.4f,s.Hx-1.5f)*part,(Hash(c.Id,salt+k+1)%200/100f-1)*Math.Max(.4f,s.Hz-1.5f)*part); at.Turn=s.Turn+90; return at; }
                    void In(float most,Act act,string doing)=>Go(Inside(s,c.Id),Math.Min(left,most+Roll(k,40)),act,doing); void Out(float most,Act act,string doing)=>Go(Front(s,salt+k),Math.Min(left,most+Roll(k,25)),act,doing);
                    bool outside=(turn+slot)%2==0;
                    switch(s.Role)
                    {
                        case "field": { int season=region.Days%365; bool reap=season%90>75 && season<270; if(turn%4==3) Go(Front(Near("barn",2,k),salt+k),12+Roll(k,16),Act.Carry,reap?"carrying sheaves to the barn":"fetching tools from the barn",reap); else Go(On(1),Math.Min(left,60+Roll(k,60)),Act.Sweep,season<20?"ploughing and sowing":reap?"bringing in the harvest":season<270?"hoeing between the rows":"mending hedges and ditches"); break; }
                        case "pasture": if(turn%4==3) Go(Ring(Near("well",2,k),salt+k,1.5f),9,Act.Water,"drawing water for the animals"); else Go(On(.7f),Math.Min(left,70+Roll(k,50)),turn%3==1?Act.Sweep:Act.Idle,turn%3==1?"mucking out the fold":"watching the animals"); break;
                        case "temple": if(outside) Out(25,Act.Sweep,"sweeping the temple steps"); else In(60,Act.Study,"tending the temple"); break;
                        case "clinic": if(turn%4==3) Go(Ring(Near("well",2,k),salt+k,1.5f),9,Act.Water,"drawing clean water for the sick"); else if(outside) Out(15,Act.Sweep,"airing the bedding"); else In(70,Act.Serve,"nursing the sick"); break;
                        case "court": if(outside) Out(30,Act.Talk,"hearing people's complaints"); else In(60,Act.Study,"writing up the court rolls"); break;
                        case "alms": if(outside) Out(45,Act.Serve,"handing out free meals"); else In(45,Act.Serve,"cooking for the poor"); break;
                        case "noble": case "manor" when TownPlan.Places(s,"guard")>0:
                            if(slot<TownPlan.Places(s,"guard")) In(100,Act.Guard,s.Role=="noble"?"minding the gate of "+s.Label:"on guard at the castle"); else if(turn%4==3 && slot%2==0) Out(20,Act.Sweep,"sweeping before the gate"); else In(90,Act.Serve,s.Role=="noble"?"in service at "+s.Label:"in service at the castle"); break;
                        case "training": In(100,Act.Serve,"teaching at the training ground"); break;
                        case "baths": if(outside && turn>1) Out(15,Act.Sweep,"sweeping the bathhouse steps"); else In(90,Act.Serve,"heating the bathhouse"); break;
                        case "manor": if(slot==0) Out(60,Act.Guard,"keeping the manor door"); else if(outside) Out(35,Act.Sweep,"sweeping the courtyard"); else In(60,Act.Serve,"serving in the manor"); break;
                        case "tavern": if(turn%4==2) Go(Front(Near("stall",4,k),salt+k),7,Act.Shop,"buying food for the kitchen"); else if(turn%4==3) Out(12,Act.Sweep,"sweeping the inn yard"); else In(90,Act.Serve,"serving at the inn"); break;
                        case "stall": Go(s.At(slot%2==0?-.66f:.66f,-.75f),Math.Min(left,95+Roll(k,40)),Act.Serve,"selling at a stall"); break;
                        case "lodge": case "gate": if(turn%3==1) Go(Front(Pick("home",salt+k),k),6+Roll(k,8),Act.Guard,"walking the rounds"); else Go(s.At((slot%2==0?-1:1)*(s.Role=="gate"?2.7f:s.Hx*.6f),s.Hz+1),Math.Min(left,75+Roll(k,40)),Act.Guard,"keeping watch"); break;
                        case "mill": if(outside) Go(Front(Near("barn",2,k),salt+k),9,Act.Carry,"carrying sacks to the mill",true); else In(70,Act.Carry,"grinding grain"); break;
                        case "barn": if(outside) Out(35,Act.Sweep,"threshing in the yard"); else In(45,Act.Carry,"stacking hay"); break;
                        case "burial": Go(On(.8f),Math.Min(left,60+Roll(k,40)),Act.Sweep,"tending the graves"); break;
                        case "smith": case "weaver": case "carpenter": Go(s.At(slot%2==0?-1.9f:1.9f,s.Hz+1),Math.Min(left,70+Roll(k,40)),s.Role=="weaver"?Act.Weave:Act.Hammer,s.Role=="weaver"?"weaving cloth":s.Role=="smith"?"working metal":"sawing beams and boards"); break;
                        case "school": if(outside) Out(20,Act.Sweep,"keeping the school yard tidy"); else In(80,Act.Study,"teaching a class"); break;
                        case "cook": if(turn%3==2) Out(15,Act.Carry,"carrying flour in"); else In(80,Act.Serve,"baking bread"); break;
                        default: if(outside) Out(25,Act.Talk,"answering questions at the door"); else In(60,Act.Study,"keeping things running"); break;
                    }
                }
            }

            // The step this person really took in the estate rules today, acted out on foot.
            void Errand()
            {
                if (c.Age < 18 || c.Errand == null) return;
                string todo = c.Errand; bool Did(string step) => todo == step;
                if (Did("carry goods")) { Go(Front(Pick("store", 60), salt + 60), 10, Act.Carry, "fetching goods to carry"); Go(Front(Near("stall", 5, 61), salt + 61), 10, Act.Carry, "carrying goods for a day's pay", true); }
                else if (Did("withdraw savings")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "withdrawing savings");
                else if (Did("repay loan")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "paying back a debt");
                else if (Did("buy food")) Go(Front(Near("stall", 7, 63), salt + 63), 5+Roll(63,5), Act.Shop, "buying food for the household");
                else if (Did("petition for relief")) Go(Front(Role("alms")[0], salt + 64), 40, Act.Talk, "asking for relief food");
                else if (Did("ask friend")) { var friend = c.Friend != null && region.Residents.TryGetValue(c.Friend, out var x) && homes.TryGetValue(x.Home, out var h) ? h : Near("home", 5, 65); Go(Front(friend, salt + 65), 25, Act.Talk, "asking a friend for food"); }
                else if (Did("seek forest food")) Go(Plan.Nodes.TryGetValue("northwest", out var wild) ? new TownPlan.Spot { E = wild.E, N = wild.N } : Lane(Hash(c.Id, salt + 66)), 120, Act.Search, Plan.Nodes.ContainsKey("northwest") ? "searching the hills for food" : "searching the hedges and woods for food");
                else if (Did("feed household")) Go(bed, 30, Act.Rest, "feeding the family");
                else if (Did("learn from mentor") || Did("practice alone"))
                {
                    string role = c.Job switch { "smith" => "smith", "farrier" => "smith", "weaver" => "weaver", "cook" => "cook", "healer" => "clinic", "woodworker" => "carpenter", "miller" => "mill", "miner" => "mine", "clerk" => "office", "merchant" => "office", "guard" => "lodge", "warden" => "lodge", "watch" => "lodge", "innkeeper" => "tavern", _ => null };
                    string how = Did("learn from mentor") ? "learning from a master of the trade" : "practising the trade"; var act = role == "smith" || role == "carpenter" ? Act.Hammer : role == "weaver" ? Act.Weave : role == "cook" || role == "tavern" ? Act.Serve : Act.Study;
                    if (role != null && Posts(role) > 0) Go(Inside(Pick(role, 21), c.Id), 60, act, how); else Go(bed, 45, Act.Study, how + " at home");
                }
                else Go(bed, 15, Act.Study, "thinking it over at home");
            }

            void Work(string job, float until, string learning)
            {
                // Someone's house is waiting: the crew goes there first and stays until the light goes.
                if(learning==null && c.WorkSite!=null && Plan.Sites.TryGetValue(c.WorkSite,out var yard))
                {
                    var house=region.HouseAt(Plan.Area,c.WorkSite); int stage=house?.Stage??5; bool pull=house?.Task=="Clear";
                    string task=pull?"pulling down an old house":stage==2?"laying the footings of a new house":stage==3?"raising the timber frame of a new house":stage==4?"building the walls of a new house":house?.Task=="Extend"?"adding a room to a house":"mending a roof";
                    deed=Aim.Build; for(int k=400,turn=0;now<until && turn<12;k+=5,turn++)
                    {
                        if(turn%3==2) { Go(Front(Pick("carpenter",salt+k),salt+k),8,Act.Carry,"fetching timber"); Go(Front(yard,salt+k+1),6,Act.Idle,"bringing timber to the building site",true); }
                        else Go(Front(yard,salt+k),Math.Min(Math.Max(20,until-now),80+Roll(k,50)),Act.Hammer,task);
                    }
                    return;
                }
                for (int k = 100, turn = 0; now < until && turn < 40; k += 5, turn++)
                {
                    float left = Math.Max(10, until - now); string Say(string s) => learning ?? s;
                    if (turn > 0 && now > 330 && now < 400 && Roll(11, 2) == 0 && stops.All(s => s.Doing != "eating at midday")) { if(Roll(k+11,6)==0) Go(Bench(Near("bench", 4, 12), c.Id), 25, Act.Sit, "eating at midday");
                        else Go(bed,25+Roll(k,12),Act.Sit,"eating at midday"); continue; }
                    // The same pitch cannot host the whole guild. Rotate staffed posts daily.
                    if((job=="trader" || job=="cook") && learning==null)
                    {
                        if(duty<Desks("stall").Length)
                        {
                            var pitch=Desks("stall")[duty];
                            Go(pitch.At(duty%2==0?-.66f:.66f,-.75f),Math.Min(left,85+Roll(k,35)),Act.Serve,"selling at a stall");
                        }
                        else if(job=="cook") Go(Inside(Pick("cook",26),c.Id),Math.Min(left,75),Act.Serve,"preparing meals");
                        else if(turn%3==1) Go(Front(Pick("store",salt+k),salt+k),10,Act.Carry,"collecting stock",true);
                        else Go(Inside(Pick(turn%2==0?"store":"office",salt+k),c.Id),Math.Min(left,45+Roll(k,40)),Act.Study,"checking stock and prices");
                        continue;
                    }
                    if(job=="guard" && learning==null)
                    {
                        if(duty<Desks("gate").Length)
                        {
                            var post=Desks("gate")[duty]; int place=0; for(int i=0;i<duty;i++) if(Desks("gate")[i]==post) place++;
                            if(place==0 && TownPlan.Places(post,"visit")>0) Go(Inside(post,c.Id),Math.Min(left,120),Act.Serve,"checking papers at the gate"); else
                            Go(post.At(duty%2==0?-2.7f:2.7f,post.Hz+1),Math.Min(left,90),Act.Guard,"on watch");
                        }
                        // Every tower of the wall has its own watch: one by day, another from four o'clock until the night watch comes. They go up the stair and walk the wall.
                        else if(Plan.Walls!=null && duty-Desks("gate").Length<Plan.Walls.Towers.Count && turn%4!=3 && now<570) Go(Plan.Walls.Towers[duty-Desks("gate").Length].Door,Math.Min(left,Math.Min(600-now,95+Roll(k,30))),Act.Guard,"keeping watch on the wall");
                        else if(Plan.Walls!=null && now>=588 && duty-Desks("gate").Length-Plan.Walls.Towers.Count is int late && late>=0 && late<Plan.Walls.Towers.Count) Go(Plan.Walls.Towers[late].Door,Math.Max(60,820+Roll(k,20)-now),Act.Guard,"keeping watch on the wall");
                        else if(turn%3==0) Go(Inside(Plan.Sites.TryGetValue("lodge",out var lodge)?lodge:Role("lodge")[0],c.Id),Math.Min(left,40+Roll(k,30)),Act.Study,"reporting to the watch");
                        else Go(Front(Pick("home",salt+k),k),5+Roll(k,8),Act.Guard,"on patrol");
                        continue;
                    }
                    switch (job)
                    {
                        // A yard has room for a few people. The others work inside the same building.
                        case "smith": case "weaver":
                        {
                            bool smith=job=="smith";
                            int capacity=Desks(job).Length;
                            if(learning==null && duty<capacity)
                            {
                                var shop=Desks(job)[duty];
                                // A loom stands indoors. Everything else is done in front, where the light is.
                                Go(!smith && c.DawnCraft==Craftwork.Weave?Inside(shop,c.Id):shop.At(duty%2==0?-1.9f:1.9f,shop.Hz+1),Math.Min(left,65+Roll(k,50)),
                                    c.DawnCraft==Craftwork.Dye?Act.Wash:smith?Act.Hammer:Act.Weave,Making(smith));
                            }
                            else if(turn%3==1)
                                Go(Front(Pick("store",salt+k),salt+k),9,Act.Carry,Say(smith?"collecting charcoal":"buying thread"));
                            else if(turn%3==2 && Roll(k,3)==0)
                                Go(Front(Pick("home",salt+k),salt+k),12,Act.Talk,Say("taking measurements for an order"));
                            else if(Roll(k+3,5)<3) Go(Front(home,salt+k),Math.Min(left,45+Roll(k,55)),smith?Act.Hammer:Act.Weave,Say(smith?"filing fittings on the doorstep":"spinning yarn on the doorstep"));
                            else Go(bed,Math.Min(left,50+Roll(k,65)),smith?Act.Study:Act.Weave,
                                Say(smith?"filing fittings at home":"spinning yarn at home"),turn%3==2);
                            break;
                        }
                        case "cook":
                            if (Always(25, 3) == 0) Go(Inside(Pick("cook", 26), c.Id), Math.Min(left, 120), Act.Serve, Say("cooking"));
                            else { var s = Pick("stall", 27); Go(s.At(((Always(28, 3)) - 1) * 0.8f, -0.75f), Math.Min(left, 120 + Roll(k, 60)), Act.Serve, Say("selling food")); }
                            break;
                        case "trader": { var s = Pick("stall", 29); if (turn % 4 == 3) Go(Front(Pick("store", salt + k), salt + k), 12, Act.Talk, Say("collecting stock"), true); else Go(s.At((Always(28, 3) - 1) * 0.8f, -0.75f), Math.Min(left, 100 + Roll(k, 60)), Act.Serve, Say("selling at a stall")); break; }
                        case "porter": if(turn%7==6 && outside.Count>0 && learning==null) { var road=outside[Roll(k+4,outside.Count)]; Go(new TownPlan.Spot{E=road.E+Roll(k,40)*.1f-2,N=road.N+Roll(k+1,40)*.1f-2,Turn=Roll(k+2,360)},4+Roll(k+3,5),Act.Carry,"taking over goods on the road"); Gate(true); break; } { bool out_ = turn % 2 == 0; var s = out_ ? Pick("store", salt + k) : Pick(Roll(k + 1, 2) == 0 ? "stall" : "store", salt + k + 2); Go(s.Role=="store" && Roll(k+3,5)<3 ? Inside(s,c.Id) : Front(s, salt + k), 3 + Roll(k + 2, 6), Act.Carry, Say(out_ ? "loading goods" : "delivering goods"), !out_); break; }
                        case "guard": { bool post = Always(31, 3) != 0; var s = post ? Pick("gate", 32) : Role("gate")[(turn + Always(33, 9)) % Role("gate").Count]; Go(Yard(s, 34), Math.Min(left, post ? 150 : 18), Act.Guard, Say(post ? "on watch" : "on patrol")); break; }
                        case "domestic":
                            switch (turn % 4) { case 0: Go(Ring(Near("well", 2, k), salt + k, 1.5f), 8, Act.Water, Say("drawing water")); break; case 1: Go(Step(k), 10 + Roll(k, 12), Act.Sweep, Say("sweeping the step")); break; case 2: Go(Front(Near("stall", 7, k), salt + k), 4+Roll(k+3,6), Act.Shop, Say("buying food")); break; default: Go(bed, Math.Min(left, 70 + Roll(k, 50)), Act.Rest, Say("keeping house")); break; }
                            break;
                        case "healer":
                            if(turn%3==2) Go(Front(Near("home",30,k),salt+k),20+Roll(k,25),Act.Serve,Say("looking in on somebody who is ill"));
                            else if(turn%3==1 && Posts("well")>0) Go(Ring(Near("well",2,k),salt+k,1.5f),9,Act.Water,Say("drawing clean water for the sick"));
                            else Go(Inside(Pick("clinic",3),c.Id),Math.Min(left,90+Roll(k,50)),Act.Serve,Say("nursing the sick")); break;
                        case "clerk": if (turn % 3 == 2) Go(Front(Pick("store", salt + k), salt + k), 15, Act.Study, Say("counting stock")); else Go(Inside(Pick("office", 35), c.Id), Math.Min(left, 110 + Roll(k, 40)), Act.Study, Say("keeping records")); break;
                        case "farmer" when Posts("field")>0:
                        {
                            // The same strips all year, and the work the season asks for.
                            var own=Pick("field",37); if(turn%3==2) own=Pick("field",38); int season=region.Days%365; bool fallow=own.Model=="FieldFallow";
                            string work=fallow?"walking the fallow ground":season<20?"ploughing and sowing":season%90>75 && season<270?"bringing in the harvest":season<270?"hoeing between the rows":"mending hedges and ditches";
                            if(turn%4==3) Go(Front(Pick("barn",39),salt+k),14+Roll(k,20),Act.Carry,Say(season%90>75?"carrying sheaves to the barn":"fetching tools from the barn"),season%90>75);
                            else { var at=own.At((Hash(c.Id,salt+k)%200/100f-1)*(own.Hx-1.5f),(Hash(c.Id,salt+k+1)%200/100f-1)*(own.Hz-1.5f)); at.Turn=own.Turn+90; Go(at,Math.Min(left,60+Roll(k,60)),fallow?Act.Idle:Act.Sweep,Say(work)); }
                            break;
                        }
                        case "herder" when Posts("pasture")>0:
                        {
                            var fold=Pick("pasture",36); if(turn%4==3) Go(Ring(Near("well",2,k),salt+k,1.5f),9,Act.Water,Say("drawing water for the animals"));
                            else Go(fold.At((Hash(c.Id,salt+k)%200/100f-1)*fold.Hx*.7f,(Hash(c.Id,salt+k+1)%200/100f-1)*fold.Hz*.6f),Math.Min(left,70+Roll(k,60)),turn%3==1?Act.Sweep:Act.Idle,Say(turn%3==1?"mucking out the fold":"watching the animals"));
                            break;
                        }
                        case "miller" when Posts("mill")>0:
                            if(turn%3==1) Go(Front(Pick("mill",40),salt+k),9,Act.Carry,Say("carrying sacks to the mill"),true); else if(turn%3==2) Go(Front(Near("store",3,k),salt+k),10,Act.Idle,Say("delivering flour"),true);
                            else Go(Inside(Pick("mill",40),c.Id),Math.Min(left,80+Roll(k,50)),Act.Carry,Say("grinding grain")); break;
                        case "woodworker":
                            if(turn%4==1 && Posts("store")>0) { Go(Front(Near("store",3,k),salt+k),Math.Min(left,35+Roll(k,30)),Act.Chop,Say("splitting logs at the wood store")); break; }
                            if(turn%3==2) Go(Front(Near("store",3,k),salt+k),9,Act.Carry,Say("stacking timber"),true);
                            else { var bench=Pick("carpenter",43); Go(bench.At((Hash(c.Id,44)%200/100f-1)*bench.Hx*.7f,bench.Hz+1.1f),Math.Min(left,70+Roll(k,50)),Act.Hammer,Say("sawing beams and boards")); } break;
                        case "miner": if(turn%3==2) Go(Front(Pick("store",salt+k),salt+k),8,Act.Carry,Say("hauling ore"),true); else { var pit=Pick("mine",45); if(Roll(k+1,4)==0) Go(pit.At((Hash(c.Id,46)%200/100f-1)*pit.Hx*.7f,pit.Hz+1.2f),Math.Min(left,45),Act.Hammer,Say("breaking ore at the pit head")); else Go(Inside(pit,c.Id),Math.Min(left,120+Roll(k,60)),Act.Hammer,Say("down in the workings")); } break;
                        case "innkeeper": if(turn%4==2) Go(Front(Near("stall",4,k),salt+k),8,Act.Shop,Say("buying food for the kitchen")); else Go(Inside(Pick("tavern",47),c.Id),Math.Min(left,110),Act.Serve,Say("serving at the inn")); break;
                        case "farrier": { var forge=Pick("smith",48); if(turn%3==2) Go(Front(Pick("store",salt+k),salt+k),20,Act.Hammer,Say("shoeing a horse")); else Go(forge.At((Hash(c.Id,49)%200/100f-1)*2.6f,forge.Hz+1),Math.Min(left,70+Roll(k,40)),Act.Hammer,Say("making horseshoes")); break; }
                        case "warden": case "watch": if(turn%3==1) Go(Front(Pick("home",salt+k),k),6+Roll(k,8),Act.Guard,Say("walking the rounds")); else { var post=Pick("gate",50); Go(post.At((Always(51,2)==0?-1:1)*(post.Hx+.8f),post.Hz+1),Math.Min(left,80+Roll(k,40)),Act.Guard,Say("keeping watch")); } break;
                        case "carter": case "courier": if(turn%6==5) { Gate(job=="carter"); break; } if(turn%2==0) Go(Front(Pick("store",salt+k),salt+k),25+Roll(k,25),job=="carter"?Act.Carry:Act.Study,Say(job=="carter"?"loading the cart":"sorting letters"),job=="carter"); else Go(Front(Pick(job=="carter"?"store":"home",salt+k+2),salt+k),10,Act.Talk,Say(job=="carter"?"delivering goods":"delivering letters")); break;
                        case "merchant": if(turn%5==4) { Gate(true); break; } if(turn%3==0) Go(Inside(Pick("office",52),c.Id),Math.Min(left,60+Roll(k,30)),Act.Study,Say("going over the accounts")); else Go(Front(Pick(turn%3==1?"stall":"store",salt+k),salt+k),25+Roll(k,25),Act.Talk,Say("bargaining over prices")); break;
                        case "labourer" when Posts("field")>0: { var strip=Pick("field",salt+k); if(turn%3==2) Go(Front(Pick("barn",salt+k),salt+k),12,Act.Idle,Say("carrying for the farmers"),true); else Go(strip.At((Hash(c.Id,salt+k)%200/100f-1)*(strip.Hx-1.5f),(Hash(c.Id,salt+k+1)%200/100f-1)*(strip.Hz-1.5f)),Math.Min(left,60+Roll(k,50)),Act.Sweep,Say("day work in the fields")); break; }
                        case "farmer": case "herder": Go(Ring(Role("pasture")[0], 36, 0.8f), Math.Min(left, 180), Act.Idle, Say("tending animals")); break;
                        default:
                            if(turn%5==4 && outside.Count>0 && learning==null)
                            {
                                var wood=outside[Roll(k+4,outside.Count)]; Gate(false); Go(new TownPlan.Spot{E=wood.E+Roll(k,60)*.1f-3,N=wood.N+Roll(k+1,60)*.1f-3,Turn=Roll(k+2,360)},18+Roll(k+3,20),Act.Search,"gathering firewood outside the wall"); Gate(false); var was=deed; deed=Aim.Sticks; var heap=home.WoodSide!=0?home.At(Frontage.Wood(home),home.Hz+1.12f):bed; if(home.WoodSide!=0) heap.Turn=home.Turn+180; Go(heap,6+Roll(k+1,5),Act.Carry,"stacking firewood at home",true); deed=was; break;
                            }
                            if(turn%3==0) { bool step=Roll(k+3,2)==0; Go(step?Front(home,salt+k):bed,30+Roll(k,55),step?Act.Hammer:Act.Study,Say(step?"mending tools on the doorstep":"preparing tools at home")); }
                            else if(turn%3==1) Go(Front(Pick("store",salt+k),salt+k),8,Act.Carry,Say("collecting materials"));
                            else Go(Wall(Pick("home",salt+k),salt+k),22+Roll(k,28),Act.Hammer,Say("repairing a neighbour's house"),true);
                            break;
                    }
                }
            }
        }
        TownPlan.Spot Inside(TownPlan.Site s, string id)
        {
            // A wayside shrine and a well have no inside. People stand before the shrine in a half circle, round the well on every side, and look at it.
            if(s.Model=="Shrine" || s.Model=="Well")
            {
                float turn=(Hash(id,40)%100/50f-1)*(s.Model=="Well"?3.1f:1.15f),far=s.Hz+.8f+Hash(id,41)%3*.7f; var near=s.At((float)Math.Sin(turn)*far,(float)Math.Cos(turn)*far); near.Turn=s.Turn+180+turn*57.3f; return near;
            }
            var at=s.At((Hash(id,40)%100/50f-1)*(s.Hx-1.2f),(Hash(id,41)%100/50f-1)*0.5f*(s.Hz-1)+0.4f,true);
            // In rooms the player can walk into, nobody stands in the counter or on a table: take the next free spot of the floor.
            if(!s.Id.StartsWith("place:",StringComparison.Ordinal) || Streets.Map.Clear(at.E,at.N)) return at;
            const int wide=11,deep=9; int from=(int)((uint)Hash(id,43)%(wide*deep));
            for(int k=0;k<wide*deep;k++)
            {
                int q=(from+k*31)%(wide*deep); var spot=s.At((q%wide/(wide-1f)*2-1)*(s.Hx-1.1f),(q/wide/(deep-1f)*2-1)*(s.Hz-1.2f),true);
                if(Streets.Map.Clear(spot.E,spot.N)) return spot;
            }
            return at;
        }
        TownPlan.Spot Bench(TownPlan.Site s, string id) => s.Role=="bench"?SeatOn(s,(Hash(id,42)&1)==0?-1:1):s.At((Hash(id,42)%3-1f)*.62f,s.Hz+1);
        /// Whether this household dries its washing on a pole out of an upper window.
        public bool Upstairs(string household)=>Flats.TryGetValue(household,out var f) && f.Top>0;
        /// Where the washing of a household hangs, seen from the middle of the house: along the front, height, out from the wall.
        /// Where somebody with a broom stands to reach the step: a little aside, or closer to the wall where something stands in front of the house.
        public TownPlan.Spot Sweeping(TownPlan.Site s,float side)
        {
            TownPlan.Spot first=null; foreach(var (x,z) in new[]{(.72f,1.35f),(-.72f,1.35f),(.9f,1.02f),(-.9f,1.02f),(1.2f,1.1f),(-1.2f,1.1f)}) { var p=s.At(s.DoorX+x*side,s.Hz+z); p.Turn=s.Turn+180+(x*side<0?-32:32); first??=p; if(streets.Map.Clear(p.E,p.N)) return p; } return first;
        }
        public static TownPlan.Spot Airing(TownPlan.Site house,string household) =>new TownPlan.Spot{E=Frontage.Rack(house),N=.42f};
        List<TownPlan.Node> outside=new List<TownPlan.Node>();

        public Sight See(Citizen c, int day, float minute)
        {
            var d = For(c, day); var stops = d.Stops; int i = stops.Count - 1; while (i > 0 && stops[i].From - stops[i].Length / stops[i].Speed > minute) i--;
            var s = stops[i]; var r = new Sight { Piece = -1, E = s.Spot.E, N = s.Spot.N, Act = s.Act, Doing = s.Doing, Site = s.Spot.Site, Indoors = s.Spot.Indoors, Seated = s.Spot.Seat, Lying = s.Spot.Bed, Behind = s.Spot.Behind, FaceE = (float)Math.Sin(s.Spot.Turn * Math.PI / 180), FaceN = (float)Math.Cos(s.Spot.Turn * Math.PI / 180) };
            if (minute >= s.From || s.Way == null)
            {
                if(s.Act==Act.Carry) r.Goods=s.Goods;
                if(s.Act==Act.Play && !s.Spot.Indoors) PlayOutside(c,s,minute,ref r);
                if(s.Spot.Cell!=0) Gaol.Sight(s,c.Id,minute,ref r);
                if(s.Spot.Tower!=null) Ramparts.Patrol(s.Spot.Tower,minute-s.From,s.To-s.From,ref r);
                return r;
            }
            float metres = s.Length - (s.From - minute) * s.Speed; s.Legs ??= TownPlan.Legs(s.Way); TownPlan.Sample(s.Way, metres, out r.E, out r.N, out r.FaceE, out r.FaceN, s.Legs);
            // Look ahead through corners while keeping position on the measured path.
            TownPlan.Sample(s.Way,metres+.60f,out float e,out float n,out _,out _,s.Legs);
            float ahead=TownPlan.Gap(e,n,r.E,r.N);
            if(ahead>.04f) { r.FaceE=(e-r.E)/ahead; r.FaceN=(n-r.N)/ahead; }
            r.Moving = true; r.Indoors = r.Seated = r.Lying = r.Behind = false; r.Load = s.Load; r.Goods = s.Goods; r.Act = Act.Idle; r.Doing = s.Walk ??= s.Doing == "at home" ? "walking home" : "on the way: " + s.Doing;
            // The first part of a trip belongs to the departure building.
            // A closed house conceals the walker up to its actual threshold.
            var origin=i>0?stops[i-1].Spot:null;
            if(origin!=null && origin.Indoors && AtDoor(origin.Site,r.E,r.N,out r.Indoors))
                r.Site=origin.Site;
            else if(s.Spot.Indoors) AtDoor(s.Spot.Site,r.E,r.N,out r.Indoors);
            return r;
        }
        // ---------- the watch and the cells ----------
        TownPlan.Site Watchhouse() => Plan.Sites.TryGetValue("lodge", out var s) ? s : Role("lodge")[0];
        static string Held(Citizen c) => c.Cell > 0 ? "held in the castle prison" : "held in the cells";
        /// Where somebody is kept: under the castle, in the back room of the court or the watch house, or where a place has neither, with the constable.
        TownPlan.Spot Custody(Citizen c)
        {
            if (c.Cell > 0 && Plan.Sites.TryGetValue("manor", out var castle) && castle.Model == "Castle") return Gaol.Head(castle, c.Cell);
            if (Posts("court") + Posts("lodge") + Posts("hall") + Posts("office") > 0) return Settled(Role("court")[0], Act.Sit, "held in the cells", c.Id, 0, 1440);
            var keeper = region.Constable(Plan.Area); return Inside(keeper != null && homes.TryGetValue(keeper.Home, out var house) ? house : roles["home"][0], c.Id);
        }
        /// From this minute the two walk to the cells together. Both days end differently than they were planned.
        public void Lead(Citizen c, Citizen officer, float minute)
        {
            if (plannedDay != region.Days || !days.TryGetValue(c.Id, out var his) || !days.TryGetValue(officer.Id, out var hers)) return; float speed = Pace * .9f; var to = Custody(c); var desk = to.Cell > 0 ? Gaol.Head(to.Site, Gaol.Desk) : to.Site.Role == "home" ? to.Site.At(to.Site.DoorX + .6f, to.Site.Hz + 1.2f) : Front_(to.Site);
            var a = Cut(c, his, minute); var b = Cut(officer, hers, minute); float wait = minute + .6f; string who = region.Residents[c.Id].Name; a.To = wait; a.Act = Act.Talk; a.Doing = "under arrest";
            var first = Walk(a, to, 3000, Act.Sit, Held(c), speed, 0);
            // The officer waits for them to come out of the door and then walks the same way, a step behind.
            int from = 0; if (a.Spot.Indoors) { float best = 1e9f, run = 0; var door = a.Spot.Site.At(a.Spot.Site.DoorX, a.Spot.Site.Hz + .6f); for (int k = 1; k < first.Way.Count && run < 60; k++) { run += TownPlan.Gap(first.Way[k][0], first.Way[k][1], first.Way[k - 1][0], first.Way[k - 1][1]); float d = TownPlan.Gap(first.Way[k][0], first.Way[k][1], door.E, door.N); if (d < best) { best = d; from = k; } } }
            var second = new Stop { Spot = desk, Speed = speed, Act = Act.Guard, Doing = "keeping the cells", Walk = "bringing " + who + " to the cells", Way = new List<float[]> { new[] { b.Spot.E, b.Spot.N } } }; for (int k = Math.Min(from, first.Way.Count - 1); k < first.Way.Count; k++) second.Way.Add(first.Way[k]); if (to.Cell == 0) second.Way[second.Way.Count - 1] = new[] { desk.E, desk.N };
            // The last few metres differ: one goes inside, the other stops in front. Up to there they stay together.
            float behind = 1.1f; { int p = first.Way.Count - 2, q = second.Way.Count - 2; if (to.Cell == 0 && p >= 0 && q > 0) behind += TownPlan.Gap(second.Way[q][0], second.Way[q][1], desk.E, desk.N) - TownPlan.Gap(first.Way[p][0], first.Way[p][1], first.Way[p + 1][0], first.Way[p + 1][1]); } behind /= speed;
            second.Length = TownPlan.Length(second.Way); second.From = Math.Max(first.From + behind, wait + second.Length / speed); b.To = second.From - second.Length / speed;
            float late = second.From - first.From - behind; if (late > 0) { a.To += late; first.From += late; first.To = Math.Max(first.To, first.From + 1); } b.Act = Act.Guard; b.Doing = "arresting " + who; second.To = Math.Max(second.From + 25, 640);
            first.Walk = "being taken to the cells"; var home = Walk(second, homes[officer.Home].At(0, -.15f, true), 0, Act.Rest, "at home", Pace, .2f); home.To = Math.Max(1440, home.From + 1);
            his.Stops = new List<Stop> { a, first }; hers.Stops = new List<Stop> { b, second, home };
        }
        TownPlan.Spot Front_(TownPlan.Site s) { var p = s.At(s.Hx * .5f, s.Hz + 1.2f); return p; }
        // Where they are right now, as the beginning of something new.
        Stop Cut(Citizen c, Day day, float minute)
        {
            var s = See(c, day.Number, minute); var spot = new TownPlan.Spot { E = s.E, N = s.N, Turn = (float)(Math.Atan2(s.FaceE, s.FaceN) * 180 / Math.PI), Indoors = s.Indoors && s.Site != null, Site = s.Site, Behind = s.Behind, Seat = s.Seated, Bed = s.Lying };
            return new Stop { Spot = spot, From = 0, To = minute, Act = s.Act, Doing = s.Doing };
        }
        Stop Walk(Stop last, TownPlan.Spot to, float minutes, Act act, string doing, float speed, float side)
        {
            var way = Footpaths.Lane(Plan.Route(last.Spot, to), side); streets.Clean(way, last.Spot, to); float length = TownPlan.Length(way), arrive = last.To + length / speed;
            return new Stop { Spot = to, Speed = speed, From = arrive, To = arrive + minutes, Act = act, Doing = doing, Way = way, Length = length };
        }
        static bool AtDoor(TownPlan.Site site,float e,float n,out bool inside)
        {
            float x=e-site.E,z=n-site.N;
            inside=false;
            if(Math.Abs(x)+Math.Abs(z)>2*(site.Hx+site.Hz+1)) return false;
            float side=Math.Abs(x*site.FaceN-z*site.FaceE),ahead=x*site.FaceE+z*site.FaceN;
            inside=side<site.Hx && Math.Abs(ahead)<site.Hz;
            return inside || (side<1 && Math.Abs(ahead-site.Hz)<1);
        }
    }
}
