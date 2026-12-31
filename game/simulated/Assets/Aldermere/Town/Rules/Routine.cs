using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public enum Act { Rest, Idle, Hammer, Weave, Serve, Carry, Sweep, Guard, Sit, Talk, Play, Study, Shop, Water, Search }

    // Where the wider town's residents are at every minute. The estate rules decide each person's work, hunger, health, schooling and arrests once a day.
    // This only turns those facts into a day on foot. It never changes them, and the twelve detailed residents do not use it.
    public sealed partial class Routine
    {
        public sealed class Stop { public TownPlan.Spot Spot; public float From, To, Speed=World.MetresPerMinute; public Act Act; public string Doing; public List<float[]> Way; public float Length; public bool Load; }
        public sealed class Day { public int Number; public List<Stop> Stops; public string Mood; }
        public struct Sight { public float E, N, FaceE, FaceN; public bool Moving, Indoors, Load; public Act Act; public string Doing; public TownPlan.Site Site; }
        const float Pace = World.MetresPerMinute;

        public readonly TownPlan Plan;
        readonly Region region;
        readonly Footpaths streets;
        public Footpaths Streets => streets;
        readonly Dictionary<string, TownPlan.Site> homes = new Dictionary<string, TownPlan.Site>();
        readonly Dictionary<string, Day> days = new Dictionary<string, Day>();
        readonly Dictionary<string, List<TownPlan.Site>> roles = new Dictionary<string, List<TownPlan.Site>>();
        public readonly List<Citizen> People = new List<Citizen>();

        public Routine(TownPlan plan, Region region)
        {
            Plan = plan; this.region = region; streets=new Footpaths(plan);
            foreach (var g in plan.Sites.Values.GroupBy(s => s.Role)) roles[g.Key] = g.OrderBy(s => s.Id, StringComparer.Ordinal).ToList();
            // The map groups the watch lodge with store buildings, but carts
            // unloading there used to block the only entrance for patrols.
            roles["store"].RemoveAll(s=>s.Model=="Guardhouse");
            free=roles["home"].Where(s=>!s.Id.StartsWith("home:",StringComparison.Ordinal)).ToList();
            if(free.Count==0) throw new InvalidOperationException("The town needs residential buildings");
            while(Common(stride,free.Count)!=1) stride++;
            Refresh();
        }
        readonly Dictionary<string,int> rank=new Dictionary<string,int>();
        readonly Dictionary<string,int> workers=new Dictionary<string,int>();
        readonly List<TownPlan.Site> free;
        readonly Dictionary<(TownPlan.Site,string),TownPlan.Site[]> nearby=new Dictionary<(TownPlan.Site,string),TownPlan.Site[]>();
        readonly Dictionary<(float,float,string),TownPlan.Spot> waiting=new Dictionary<(float,float,string),TownPlan.Spot>();
        int stride=97;
        static int Common(int a,int b) { while(b!=0) { int t=a%b; a=b; b=t; } return a; }
        public void Refresh()
        {
            plannedDay=-1; People.Clear(); days.Clear(); rank.Clear(); workers.Clear();
            foreach(var c in region.Areas[LandSession.City])
            {
                if(c.Death!=0) continue;
                if(!homes.ContainsKey(c.Home))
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
            AssignFlats();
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

        // Minutes are counted from 06:00, when the estate's own day begins.
        public Day For(Citizen c, int day)
        {
            if (days.TryGetValue(c.Id, out var d) && d.Number == day) return d;
            if(plannedDay!=day)
            {
                plannedDay=day; cursor=0; days.Clear(); occupied.Clear(); Shortcuts=FullStops=0;
            }
            // Generate in census order even when the first request comes from Follow.
            while(cursor<People.Count)
            {
                var next=People[cursor++];
                var schedule=days[next.Id]=Make(next,day);
                if(next.Id==c.Id) return schedule;
            }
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
            if(c.Health<60 || c.Hunger>1) gait*=.84f;
            var home = homes[c.Home]; var stops = new List<Stop>();
            var bed = home.Model=="SmallHome"?Inside(home,c.Id):home.At(0,-.15f,true); float now = 5 + Roll(1, 95);
            stops.Add(new Stop { Spot = bed, From = 0, To = now, Act = Act.Rest, Doing = "at home" });

            void Go(TownPlan.Spot to, float minutes, Act act, string doing, bool load = false)
            {
                var stop=Visit(stops[stops.Count-1],to,minutes,act,doing,load,
                    load?gait*.85f:gait,Hash(c.Id,stops.Count+salt),bed);
                stops.Add(stop); now=stop.To;
            }
            TownPlan.Site Pick(string role, int k) { var list = roles[role]; return list[(int)(Hash(c.Id, k) % (uint)list.Count)]; }
            TownPlan.Site Near(string role,int choices,int k)
            {
                if(!nearby.TryGetValue((home,role),out var list))
                    nearby[(home,role)]=list=roles[role].OrderBy(s=>TownPlan.Gap(s.E,s.N,home.E,home.N)).ToArray();
                return list[Roll(k,Math.Min(choices,list.Length))];
            }
            // Trading, meeting and drawing water happen outdoors where you can see them.
            TownPlan.Spot Front(TownPlan.Site s, int k)
            {
                float side=Hash(c.Id,k)%100/100f-.5f;
                float x=side*Math.Max(1.5f,s.Hx*1.5f);
                if(s.Role=="store") x+=(side<0?-1:1)*.95f;
                return s.At(x,s.Hz+.9f+Hash(c.Id,k+1)%100/70f);
            }
            TownPlan.Spot Yard(TownPlan.Site s, int k) => s.At((Always(k, 2) == 0 ? 1 : -1) * (1.6f + Always(k + 1, 100) / 100f * Math.Max(0.3f, s.Hx - 2)), s.Hz + 1.3f);
            TownPlan.Spot Ring(TownPlan.Site s, int k, float reach) { double a = Hash(c.Id, k) % 628 / 100.0; float r = Math.Max(s.Hx, 1) * reach * (s.Hx < 2 ? 1 : 0.4f + Hash(c.Id, k + 5) % 100 / 160f); var p = s.At((float)Math.Sin(a) * r, (float)Math.Cos(a) * r); p.Turn = (float)(Math.Atan2(s.E - p.E, s.N - p.N) * 180 / Math.PI); return p; }
            void Leisure(int k)
            {
                switch (Roll(k, 6))
                {
                    case 0: Go(Ring(Near("green", 2, k + 1), salt + k, 0.75f), 25 + Roll(k + 2, 40), Act.Talk, "talking with neighbours"); break;
                    case 1: Go(Inside(Pick("tavern", salt + k), c.Id), 35 + Roll(k + 2, 60), Act.Sit, "at the inn"); break;
                    case 2: Go(Front(Near("stall", 6, k + 1), salt + k), 3 + Roll(k + 2, 6), Act.Shop, "buying food"); break;
                    case 3: Go(Ring(Near("well", 2, k + 1), salt + k, 1.5f), 8 + Roll(k + 2, 10), Act.Water, "drawing water"); break;
                    case 4: Go(Bench(Near("bench", 5, k + 1), c.Id), 25 + Roll(k + 2, 45), Act.Sit, "resting on a bench"); break;
                    default: Go(Front(Near("home", 6, k + 1), salt + k), 20 + Roll(k + 2, 35), Act.Talk, "visiting a neighbour"); break;
                }
            }

            bool hungry = c.Hunger > 0, ill = c.Health < 50; string mood = hungry ? "hungry" : ill ? "unwell" : c.GriefUntil > region.Days ? "grieving" : c.Debt > 0 ? "worried about debt" : "";
            if (c.Jail > region.Days) { stops.Clear(); stops.Add(new Stop { Spot = Inside(roles["court"][0], c.Id), From = 0, To = 1440, Act = Act.Sit, Doing = "held in the court cells" }); return new Day { Number = day, Stops = stops, Mood = "under arrest" }; }
            if(c.School!=null && c.Age<18)
            {
                var campus=roles["school"][0];
                stops.Clear();
                stops.Add(new Stop{Spot=Inside(campus,c.Id),From=0,To=360,Act=Act.Study,Doing="boarding at the "+c.School+" academy"});
                Go(Front(campus,84),30,Act.Talk,"on a study break");
                Go(Inside(campus,c.Id),1440,Act.Rest,"in the dormitory");

                return new Day { Number=day, Stops=stops, Mood=mood };
            }
            if (c.Age < 4) { stops[0].To = 1440; return new Day { Number = day, Stops = stops, Mood = mood }; }
            Errand();
            if (ill) { Go(Inside(Pick("clinic", 3), c.Id), 60 + Roll(3, 60), Act.Sit, "seeing the healer"); }
            else if (hungry)
            {
                Go(Front(Near("stall", 8, 5), salt + 4), 30 + Roll(5, 30), Act.Search, "looking for food");
                if (Roll(6, 2) == 0) Go(Front(roles["alms"][0], salt + 6), 45, Act.Search, "queueing for a free meal");
            }
            bool care=c.Intention=="Stay home as sole carer" || (c.Age>=18 && region.Homes[c.Home].Any(k=>k.Death==0 && k.Age<4) &&
                !region.Homes[c.Home].Any(a=>a!=c && region.Available(a)));
            if(care && !ill)
            {
                Go(Inside(home,c.Id),180,Act.Rest,"caring for family");
                Go(Front(home,71),30,Act.Talk,"checking on the children");
                Go(Inside(home,c.Id),240,Act.Rest,"caring for family");
            }
            else if (!ill)
            {
                if (c.Age < 10) for (int k = 10; now < 660; k += 4)
                    switch (Roll(k, 4))
                    {
                        case 0: Go(Ring(Near("green", 3, k + 2), salt + k, 0.9f), 35 + Roll(k + 1, 60), Act.Play, "playing on the green"); break;
                        case 1: Go(Inside(home, c.Id), 50 + Roll(k + 1, 60), Act.Rest, "at home"); break;
                        default: Go(Front(Roll(k + 3, 2) == 0 ? home : Near("home", 5, k + 2), salt + k), 30 + Roll(k + 1, 50), Act.Play, "playing in the street"); break;
                    }
                else if (c.Age < 18)
                {
                    var teacher = c.Mentor != null && region.Residents.TryGetValue(c.Mentor, out var m) && m.Death == 0 ? m : null;
                    if (teacher != null && Always(7, 2) == 0) Work(teacher.Job, 330, "learning to be a " + teacher.Job);
                    else Go(Inside(roles["school"][0], c.Id), 210, Act.Study, "at the temple school");
                    for (int k = 30; now < 620; k += 4) if (Roll(k, 3) == 0) Go(Front(home, salt + k), 30 + Roll(k + 1, 30), Act.Sweep, "doing chores"); else if(Roll(k+2,3)==0) Go(Ring(Near("green", 3, k), salt + k, 0.9f), 16 + Roll(k + 1, 28), Act.Play, "with friends");
                    else Go(Inside(home,c.Id),38+Roll(k,39),Act.Study,"practising lessons");
                }
                else if (c.Age >= 70 || c.Job == "retired") for (int k = 50; now < 600; k += 4) Leisure(k);
                else { int end = 610 + Roll(8, 110); Work(c.Job, end, null); }
                if (c.Age >= 14 && now < 800) for (int k = 80; k < 80 + 4 * Roll(9, 3); k += 4) Leisure(k);
            }
            Go(bed, 0, Act.Rest, "at home"); stops[stops.Count - 1].To = Math.Max(1440, stops[stops.Count - 1].From + 1);
            return new Day { Number = day, Stops = stops, Mood = mood };

            // The step this person really took in the estate rules today, acted out on foot.
            void Errand()
            {
                if (c.Age < 18 || c.LastPlanDay != region.Days || c.Diary.Count == 0) return;
                string last = c.Diary[c.Diary.Count - 1]; bool Did(string step) => last.EndsWith("Completed " + step, StringComparison.Ordinal) || last.EndsWith("Failed " + step, StringComparison.Ordinal);
                if (Did("carry goods")) { Go(Front(Pick("store", 60), salt + 60), 10, Act.Idle, "fetching goods to carry"); Go(Front(Near("stall", 5, 61), salt + 61), 10, Act.Idle, "carrying goods for a day's pay", true); }
                else if (Did("withdraw savings")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "withdrawing savings");
                else if (Did("repay loan")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "paying back a debt");
                else if (Did("buy food")) Go(Front(Near("stall", 7, 63), salt + 63), 5+Roll(63,5), Act.Shop, "buying food for the household");
                else if (Did("petition for relief")) Go(Front(roles["alms"][0], salt + 64), 40, Act.Talk, "asking for relief food");
                else if (Did("ask friend")) { var friend = c.Friend != null && region.Residents.TryGetValue(c.Friend, out var x) && homes.TryGetValue(x.Home, out var h) ? h : Near("home", 5, 65); Go(Front(friend, salt + 65), 25, Act.Talk, "asking a friend for food"); }
                else if (Did("seek forest food") && Plan.Nodes.TryGetValue("northwest", out var wild)) Go(new TownPlan.Spot { E = wild.E, N = wild.N }, 120, Act.Search, "searching the hills for food");
                else if (Did("feed household")) Go(Inside(home, c.Id), 30, Act.Rest, "feeding the family");
                else if (Did("learn from mentor") || Did("practice alone")) { string role = c.Job == "smith" || c.Job == "weaver" || c.Job == "cook" ? c.Job : null; if (role != null) Go(Inside(Pick(role, 21), c.Id), 60, role == "smith" ? Act.Hammer : role == "weaver" ? Act.Weave : Act.Serve, "practising a craft"); }
            }

            void Work(string job, float until, string learning)
            {
                for (int k = 100, turn = 0; now < until && turn < 40; k += 5, turn++)
                {
                    float left = Math.Max(10, until - now); string Say(string s) => learning ?? s;
                    if (turn > 0 && now > 330 && now < 400 && Roll(11, 2) == 0 && stops.All(s => s.Doing != "eating at midday")) { if(Roll(k+11,6)==0) Go(Bench(Near("bench", 4, 12), c.Id), 25, Act.Sit, "eating at midday");
                        else Go(Inside(home,c.Id),25+Roll(k,12),Act.Sit,"eating at midday"); continue; }
                    // The same pitch cannot host the whole guild. Rotate staffed posts daily.
                    if((job=="trader" || job=="cook") && learning==null)
                    {
                        if(duty<roles["stall"].Count*2)
                        {
                            var pitch=roles["stall"][duty/2];
                            Go(pitch.At(duty%2==0?-.66f:.66f,-.75f),Math.Min(left,85+Roll(k,35)),Act.Serve,"selling at a stall");
                        }
                        else if(job=="cook") Go(Inside(Pick("cook",26),c.Id),Math.Min(left,75),Act.Serve,"preparing meals");
                        else if(turn%3==1) Go(Front(Pick("store",salt+k),salt+k),10,Act.Carry,"collecting stock",true);
                        else Go(Inside(Pick(turn%2==0?"store":"office",salt+k),c.Id),Math.Min(left,45+Roll(k,40)),Act.Study,"checking stock and prices");
                        continue;
                    }
                    if(job=="guard" && learning==null)
                    {
                        if(duty<roles["gate"].Count*2)
                        {
                            var post=roles["gate"][duty/2];
                            Go(post.At(duty%2==0?-2.7f:2.7f,post.Hz+1),Math.Min(left,90),Act.Guard,"on watch");
                        }
                        else if(turn%3==0) Go(Inside(Plan.Sites["lodge"],c.Id),Math.Min(left,40+Roll(k,30)),Act.Study,"reporting to the watch");
                        else Go(Front(Pick("home",salt+k),k),5+Roll(k,8),Act.Guard,"on patrol");
                        continue;
                    }
                    switch (job)
                    {
                        // A yard has room for a few people. The others work inside the same building.
                        case "smith": case "weaver":
                        {
                            bool smith=job=="smith";
                            int capacity=roles[job].Count*2;
                            if(learning==null && duty<capacity)
                            {
                                var shop=roles[job][duty/2];
                                Go(shop.At(duty%2==0?-1.9f:1.9f,shop.Hz+1),Math.Min(left,65+Roll(k,50)),
                                    smith?Act.Hammer:Act.Weave,smith?"working metal":"weaving cloth");
                            }
                            else if(turn%3==1)
                                Go(Front(Pick("store",salt+k),salt+k),9,Act.Carry,Say(smith?"collecting charcoal":"buying thread"));
                            else if(turn%3==2 && Roll(k,3)==0)
                                Go(Front(Pick("home",salt+k),salt+k),12,Act.Talk,Say("taking measurements for an order"));
                            else Go(Inside(home,c.Id),Math.Min(left,50+Roll(k,65)),smith?Act.Study:Act.Weave,
                                Say(smith?"filing fittings at home":"spinning yarn at home"),turn%3==2);
                            break;
                        }
                        case "cook":
                            if (Always(25, 3) == 0) Go(Inside(Pick("cook", 26), c.Id), Math.Min(left, 120), Act.Serve, Say("cooking"));
                            else { var s = Pick("stall", 27); Go(s.At(((Always(28, 3)) - 1) * 0.8f, -0.75f), Math.Min(left, 120 + Roll(k, 60)), Act.Serve, Say("selling food")); }
                            break;
                        case "trader": { var s = Pick("stall", 29); if (turn % 4 == 3) Go(Front(Pick("store", salt + k), salt + k), 12, Act.Talk, Say("collecting stock"), true); else Go(s.At((Always(28, 3) - 1) * 0.8f, -0.75f), Math.Min(left, 100 + Roll(k, 60)), Act.Serve, Say("selling at a stall")); break; }
                        case "porter": { bool out_ = turn % 2 == 0; var s = out_ ? Pick("store", salt + k) : Pick(Roll(k + 1, 2) == 0 ? "stall" : "store", salt + k + 2); Go(Front(s, salt + k), 3 + Roll(k + 2, 6), Act.Idle, Say(out_ ? "loading goods" : "delivering goods"), !out_); break; }
                        case "guard": { bool post = Always(31, 3) != 0; var s = post ? Pick("gate", 32) : roles["gate"][(turn + Always(33, 9)) % roles["gate"].Count]; Go(Yard(s, 34), Math.Min(left, post ? 150 : 18), Act.Guard, Say(post ? "on watch" : "on patrol")); break; }
                        case "domestic":
                            switch (turn % 4) { case 0: Go(Ring(Near("well", 2, k), salt + k, 1.5f), 8, Act.Water, Say("drawing water")); break; case 1: Go(Front(home, salt + k), 45 + Roll(k, 40), Act.Sweep, Say("sweeping the step")); break; case 2: Go(Front(Near("stall", 7, k), salt + k), 4+Roll(k+3,6), Act.Shop, Say("buying food")); break; default: Go(Inside(home, c.Id), Math.Min(left, 70 + Roll(k, 50)), Act.Rest, Say("keeping house")); break; }
                            break;
                        case "clerk": if (turn % 3 == 2) Go(Front(Pick("store", salt + k), salt + k), 15, Act.Study, Say("counting stock")); else Go(Inside(Pick("office", 35), c.Id), Math.Min(left, 110 + Roll(k, 40)), Act.Study, Say("keeping records")); break;
                        case "farmer": case "herder": Go(Ring(roles["pasture"][0], 36, 0.8f), Math.Min(left, 180), Act.Idle, Say("tending animals")); break;
                        default:
                            if(turn%3==0) Go(Inside(home,c.Id),30+Roll(k,55),Act.Study,Say("preparing tools at home"));
                            else if(turn%3==1) Go(Front(Pick("store",salt+k),salt+k),8,Act.Carry,Say("collecting materials"));
                            else Go(Front(Pick("home",salt+k),salt+k),22+Roll(k,28),Act.Hammer,Say("repairing a neighbour's house"),true);
                            break;
                    }
                }
            }
        }
        TownPlan.Spot Inside(TownPlan.Site s, string id) => s.At((Hash(id, 40) % 100 / 50f - 1) * (s.Hx - 1.2f), (Hash(id, 41) % 100 / 50f - 1) * 0.5f * (s.Hz - 1) + 0.4f, true);
        TownPlan.Spot Bench(TownPlan.Site s, string id) => s.At((Hash(id, 42) % 3 - 1f) * 0.62f, 0.05f);

        public Sight See(Citizen c, int day, float minute)
        {
            var d = For(c, day); var stops = d.Stops; int i = stops.Count - 1; while (i > 0 && stops[i].From - stops[i].Length / stops[i].Speed > minute) i--;
            var s = stops[i]; var r = new Sight { E = s.Spot.E, N = s.Spot.N, Act = s.Act, Doing = s.Doing, Site = s.Spot.Site, Indoors = s.Spot.Indoors, FaceE = (float)Math.Sin(s.Spot.Turn * Math.PI / 180), FaceN = (float)Math.Cos(s.Spot.Turn * Math.PI / 180) };
            if (minute >= s.From || s.Way == null)
            {
                if(s.Act==Act.Play && !s.Spot.Indoors) PlayOutside(c,s,minute,ref r);
                return r;
            }
            float metres = s.Length - (s.From - minute) * s.Speed; TownPlan.Sample(s.Way, metres, out r.E, out r.N, out r.FaceE, out r.FaceN);
            // Look ahead through corners while keeping position on the measured path.
            TownPlan.Sample(s.Way,metres+.60f,out float e,out float n,out _,out _);
            float ahead=TownPlan.Gap(e,n,r.E,r.N);
            if(ahead>.04f) { r.FaceE=(e-r.E)/ahead; r.FaceN=(n-r.N)/ahead; }
            r.Moving = true; r.Indoors = false; r.Load = s.Load; r.Act = Act.Idle; r.Doing = s.Doing == "at home" ? "walking home" : "on the way: " + s.Doing;
            // The first part of a trip belongs to the departure building.
            // A closed house conceals the walker up to its actual threshold.
            var origin=i>0?stops[i-1].Spot:null;
            if(origin!=null && origin.Indoors && AtDoor(origin.Site,r.E,r.N,out r.Indoors))
                r.Site=origin.Site;
            else if(s.Spot.Indoors) AtDoor(s.Spot.Site,r.E,r.N,out r.Indoors);
            return r;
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
