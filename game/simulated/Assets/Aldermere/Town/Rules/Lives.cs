using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Aldermere.Town
{
    /// What a part of somebody's day is for. The deed itself is done when that part of the day is really lived.
    public enum Aim { None, Errand, Work, Build, Study, Company, Meal, Heal }

    public sealed partial class Citizen
    {
        // How this person woke up. The day is planned from this, so a day planned again after loading is the same day.
        public int DawnHunger,DawnHealth=100,DawnDebt,DawnJail;
        public bool DawnCare;                                   // the only grown-up at home with a small child
        public string Errand;                                   // what they mean to get done today
        public int Ate,Toil,Given,StudyTime,SiteTime,Prowled,Heard;
        public int Struck; public string StruckBy,StruckCause;  // fell today, mourned from this evening
        public List<string> Met=new List<string>();             // people they really ran into lately, newest last
    }

    // The deeds. They are the same whether a day is lived minute by minute or, in long trials without a map, gone through in one go.
    public sealed partial class Region
    {
        [Rebuilt] public Lives Everyday;
        public int Lived;               // minutes of today that everybody has already lived
        public long Meetings,FieldMinutes,MealsShared; public int Encounters;
        bool inDay;
        internal const int FullDay=490; // minutes in the field that bring in a normal day's yield

        bool Able(Citizen c)=>c.Death==0 && c.Struck==0 && c.Jail<=Days && c.ReturnDay==0 && c.DrainUntil<=Days && (Haul==null || !Haul.Away(c.Id));
        /// Whether somebody is where their day says, instead of on the road, in the cells or past helping.
        public bool About(Citizen c)=>c.Death==0 && c.Struck==0 && c.ReturnDay==0 && (c.Jail<=Days || c.DawnJail>Days) && (Haul==null || !Haul.Away(c.Id));

        void Wake()
        {
            foreach(var c in List)
            {
                if(c.Death!=0) continue;
                c.DawnHunger=c.Hunger; c.DawnHealth=c.Health; c.DawnDebt=c.Debt; c.DawnJail=c.Jail; c.Toil=c.Given=0; c.DawnCare=c.Intention=="Stay home as sole carer";
            }
            foreach(var home in Homes.Values)
            {
                bool small=false; int adults=0; Citizen only=null; foreach(var c in home) { if(c.Death!=0) continue; if(c.Age<4) small=true; else if(Available(c)) { adults++; only=c; } }
                if(!small) continue; if(adults==1) { if(only.Age>=18) only.DawnCare=true; } else if(adults==0) foreach(var c in home) if(c.Death==0 && c.Age>=18) c.DawnCare=true;
            }
        }
        internal void Breakfast(Citizen c)
        {
            if(c.Death!=0 || c.Struck!=0 || c.Ate==Days+1) return; c.Ate=Days+1; Feed(c,Markets[c.Area]);
        }
        // Whoever has something put by feeds the hungry at their own table.
        internal void Supper(Citizen c)
        {
            if(c.Food<1 || c.Struck!=0) return;
            foreach(var x in Homes[c.Home]) if(x.Death==0 && x.Struck==0 && x.Hunger>0) { c.Food--; Consumed++; MealsShared++; x.Hunger=0; return; }
        }
        internal static float Craft(Citizen c)=>.62f+.38f*Math.Min(1f,c.Mastery/45f);
        /// Portions a grower brings in on a full day at this time of year.
        float Yield(Citizen c)
        {
            int season=Math.Max(0,Days-1)%365; float craft=Craft(c)*1.07f*Tools(c.Area);
            return c.Job=="herder"?(season<270?8:6)*craft:season<270?11*craft:0;
        }
        internal void Toiled(Citizen c,int minutes,bool field)
        {
            if(!Able(c)) return; c.Toil+=minutes; bool grower=Grower(c);
            if(!grower && !field) return; FieldMinutes+=minutes; if(c.Flooded) return;
            float full=grower?Yield(c):Math.Max(0,Days-1)%365<270?6:0; int due=(int)(full*Math.Min(1.2f,c.Toil/(float)FullDay)); int n=due-c.Given; if(n<=0) return; c.Given=due;
            var m=Markets[c.Area]; if(c.Job=="herder"){ m.Stored+=n; Surplus+=n; Harvest+=n; } else m.Growing+=n;
        }
        internal void Meet(Citizen a,Citizen b)
        {
            Meetings++; Know(a,b.Id); Know(b,a.Id); a.Heard=b.Heard=Math.Max(a.Heard,b.Heard);
        }
        static void Know(Citizen c,string id) { if(c.Met.Count>0 && c.Met[c.Met.Count-1]==id) return; c.Met.Remove(id); if(c.Met.Count>=6) c.Met.RemoveAt(0); c.Met.Add(id); }
        /// Somebody they have really met, or in trials without a map anybody of the same place.
        Citizen Acquaintance(Citizen c,int salt,List<Citizen> others)
        {
            if(Everyday!=null)
            {
                if(c.Met.Count==0) return null; var known=Residents[c.Met[Roll(c.Id,salt,c.Met.Count)]]; return known.Death==0 && known.Area==c.Area?known:null;
            }
            return others[Roll(c.Id,salt,others.Count)];
        }
        internal bool Tempted(Citizen c)=>c.Age>=18 && Roll(c.Id,22,1000)<(c.Bandit?100:4);
        internal void Prowl(Citizen c,Citizen victim,Citizen witness) { Encounters++; Road(c,victim,witness); }
        internal void Treated(Citizen c,bool healer) { if(c.Struck==0) c.Health=Math.Min(100,c.Health+(healer?4:1)); }

        // A whole day in one go, for trials that run for decades without anybody watching.
        void WholeDay()
        {
            foreach(var area in Areas.Values)
            {
                for(int i=0;i<area.Count;i++)
                {
                    var c=area[(i+Days*73)%area.Count]; if(c.Death==0) Feed(c,Markets[c.Area]);
                }
                foreach(var c in area)
                {
                    if(c.Death!=0 || c.Age<18 || !Free(c)) continue;
                    ThinkDay(c);
                    if(c.Death!=0 || !Tempted(c)) continue;
                    var victim=area[Roll(c.Id,23,area.Count)];
                    var witness=Roll(c.Id,24,2)==0?null:area[Roll(c.Id,25,area.Count)];
                    if(witness==null && Councils[c.Area].Patrol)
                        witness=area.FirstOrDefault(g=>g.Job=="guard" && Free(g));
                    Road(c,victim,witness);
                }
            }
        }
        // The dead are mourned in the evening, when everybody is home.
        internal void Dusk()
        {
            inDay=false;
            for(int i=0;i<List.Count;i++) { var c=List[i]; if(c.Struck==0) continue; c.Struck=0; Residents.TryGetValue(c.StruckBy??"",out var killer); string cause=c.StruckCause; c.StruckBy=c.StruckCause=null; if(c.Death==0) Die(c,cause,killer); }
        }
        internal void Daybreak() { inDay=true; Lived=0; }
        internal void Resume() { inDay=true; }
    }

    /// Everybody's life, everywhere, all day long. Every resident has a day planned on foot in their own streets, and whatever they do in it happens at that minute and that place,
    /// whether or not anybody is there to see it. Drawing only looks at these days, it never makes them.
    public sealed class Lives
    {
        struct Moment { public float At; public int Who,Stop; public byte Kind; } // 0 leaves a stop, 1 arrives, 2 breakfast
        sealed class Community { public Routine Town; public Moment[] Moments; public int Next; public readonly Dictionary<string,List<Citizen>> Present=new Dictionary<string,List<Citizen>>(); }
        readonly Region region; readonly List<Community> all=new List<Community>(); readonly Dictionary<string,Routine> towns=new Dictionary<string,Routine>();
        Task worker; volatile bool stop; volatile string wanted; bool ready;
        public bool Ready=>ready; public int Areas=>all.Count; public string Trouble;
        /// Everybody's day of the whole estate is known.
        public Routine Town(string area)=>towns.TryGetValue(area,out var t)?t:null;

        public Lives(Region region,IEnumerable<TownPlan> plans)
        {
            this.region=region; foreach(var p in plans.OrderBy(p=>p.Area,StringComparer.Ordinal))
            {
                if(!region.Areas.ContainsKey(p.Area)) continue; if(!p.Measured) p.Measure(); var t=new Routine(p,region){Estate=this}; towns[p.Area]=t; all.Add(new Community{Town=t});
            }
            region.Everyday=this; region.Resume(); Begin();
        }
        /// Stops the planning when another game is loaded.
        public void Close() { stop=true; try { worker?.Wait(); } catch(AggregateException) { } if(region.Everyday==this) region.Everyday=null; }
        /// The place somebody is looking at is planned first.
        public void Hurry(string area) { if(!ready) wanted=area; }

        void Begin()
        {
            ready=false; int day=region.Days; foreach(var c in all) { c.Moments=null; c.Next=0; c.Present.Clear(); }
            worker=Task.Run(()=>
            {
                var left=new List<Community>(all.OrderByDescending(c=>c.Town.People.Count));
                while(left.Count>0 && !stop)
                {
                    string first=wanted; int i=Math.Max(0,left.FindIndex(c=>c.Town.Plan.Area==first)); var c=left[i]; left.RemoveAt(i);
                    while(!stop && !c.Town.Work(day)) { }
                    if(!stop) c.Moments=Timeline(c.Town,day);
                }
            });
        }
        static Moment[] Timeline(Routine town,int day)
        {
            var list=new List<Moment>(town.People.Count*24);
            for(int p=0;p<town.People.Count;p++)
            {
                var stops=town.For(town.People[p],day).Stops; float meal=stops[0].To<300?stops[0].To-2:40+p%50; list.Add(new Moment{At=Math.Max(0,meal),Who=p,Stop=0,Kind=2});
                if(stops.Count>1 && stops[0].Aim!=Aim.None) list.Add(new Moment{At=stops[0].To,Who=p,Stop=0,Kind=0});
                for(int s=1;s<stops.Count;s++)
                {
                    if(stops[s].From<1440) list.Add(new Moment{At=stops[s].From,Who=p,Stop=s,Kind=1});
                    if(s+1<stops.Count && stops[s].To<1440) list.Add(new Moment{At=stops[s].To,Who=p,Stop=s,Kind=0});
                }
            }
            var a=list.ToArray(); Array.Sort(a,(x,y)=>x.At!=y.At?x.At.CompareTo(y.At):x.Who!=y.Who?x.Who.CompareTo(y.Who):x.Stop!=y.Stop?x.Stop.CompareTo(y.Stop):x.Kind.CompareTo(y.Kind)); return a;
        }
        bool Prepared(bool wait)
        {
            if(ready) return true; if(wait) worker.Wait(); else if(!worker.IsCompleted) return false;
            if(worker.IsFaulted) throw worker.Exception; if(stop) return false;
            // After loading, everybody is put back among the people they were with.
            foreach(var c in all) while(c.Next<c.Moments.Length && c.Moments[c.Next].At<region.Lived) Attend(c,c.Moments[c.Next++]);
            return ready=true;
        }
        /// Lives on until this minute of the day. Without waiting it does nothing while the days are still being planned, and catches up afterwards.
        public bool Until(int minute,bool wait=false)
        {
            if(region.Lived>=minute) return true; if(!Prepared(wait)) return false;
            while(region.Lived<minute)
            {
                int m=region.Lived; foreach(var c in all) while(c.Next<c.Moments.Length && c.Moments[c.Next].At<m+1) { var x=c.Moments[c.Next++]; Happen(c,x); Attend(c,x); }
                region.Lived=m+1;
            }
            return true;
        }
        /// The rest of today. Called before the estate turns to a new day.
        public void Finish() { Prepared(true); Until(1440,true); region.Dusk(); }
        public void Dawn() { region.Daybreak(); foreach(var c in all) c.Town.Refresh(); Begin(); }

        static string Key(Routine.Stop s)=>s.Spot.Site==null?null:s.Spot.Site.Id;
        static void Attend(Community c,Moment m)
        {
            if(m.Kind==2) return; var who=c.Town.People[m.Who]; var stop=c.Town.For(who,c.Town.Today).Stops[m.Stop]; string key=Key(stop); if(key==null) return;
            if(!c.Present.TryGetValue(key,out var list)) c.Present[key]=list=new List<Citizen>(); if(m.Kind==1) list.Add(who); else list.Remove(who);
        }
        Citizen Other(List<Citizen> here,Citizen c,int salt,Func<Citizen,bool> fits)
        {
            int n=here.Count; if(n==0) return null; int from=region.Roll(c.Id,salt,n); for(int i=0;i<Math.Min(n,12);i++) { var x=here[(from+i)%n]; if(x!=c && x.Home!=c.Home && region.About(x) && fits(x)) return x; } return null;
        }
        static bool Public(string role)=>role=="green"||role=="well"||role=="stall"||role=="tavern"||role=="temple"||role=="court"||role=="hall"||role=="alms";
        void Happen(Community c,Moment m)
        {
            var who=c.Town.People[m.Who]; if(m.Kind==2) { region.Breakfast(who); return; } if(!region.About(who)) return;
            var stop=c.Town.For(who,c.Town.Today).Stops[m.Stop]; string key=Key(stop); c.Present.TryGetValue(key??"",out var here);
            if(m.Kind==1)
            {
                if(stop.Aim==Aim.Meal) region.Supper(who); if(stop.Spot.Site==null || who.Age<8) return; if(Public(stop.Spot.Site.Role)) who.Heard=region.Days;
                if(here==null || here.Count==0) return; var met=Other(here,who,1200+m.Stop,x=>x.Age>=8); if(met!=null) region.Meet(who,met);
                if(stop.Spot.Indoors || who.Prowled==region.Days || !region.Tempted(who)) return; var victim=Other(here,who,23,x=>x.Age>=18 && x.Coins>0); if(victim==null) return;
                who.Prowled=region.Days; region.Prowl(who,victim,Other(here,who,25,x=>x!=victim && x.Age>=16)); return;
            }
            int minutes=(int)(Math.Min(1440,stop.To)-stop.From);
            switch(stop.Aim)
            {
                case Aim.Errand: region.DoErrand(who); break;
                case Aim.Work: region.Toiled(who,minutes,stop.Spot.Site?.Role=="field"); break;
                case Aim.Build: if(region.Residents[who.Id].WorkSite!=null) who.SiteTime+=minutes; break;
                case Aim.Study: who.StudyTime+=minutes; break;
                case Aim.Heal: region.Treated(who,here!=null && here.Any(x=>x.Job=="healer" && region.About(x))); break;
            }
        }
        /// Who is at one address at this moment, for anybody who opens the door.
        public IEnumerable<Citizen> At(string area,string site) { foreach(var c in all) if(c.Town.Plan.Area==area) return c.Present.TryGetValue(site,out var l)?l.Where(region.About).ToList():new List<Citizen>(); return new List<Citizen>(); }
    }
}
