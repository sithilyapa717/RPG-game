using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public string Learning,Master,Carries;  // the trade being learned, who teaches it, and whose work this person carries on
        public int LearnUntil;
        public bool Hand,Inspired,Flooded;      // lends a hand in the fields; was moved as a child by somebody great; their strips are under water
    }
    /// A council asking for people to take up a trade the place cannot do without.
    public sealed class Calling { public string Area,Trade; public int Posted,Wanted,Taken,Months,Closed; }
    /// What somebody great left behind, and who fills the gap.
    public sealed class Vacancy { public string Who,Name,Trade,Area,Heir,Outcome=""; public int Day,Mastery,Closed; public List<string> Successors=new List<string>(); }

    // How the estate stays on its feet. Nobody is ever added and nothing is given away in secret: councils ask, and people decide for themselves whether to learn a trade, move house,
    // help with the harvest, eat less for a while or raise a larger family.
    public sealed partial class Region
    {
        public Dictionary<string,int> Custom=new Dictionary<string,int>();      // how many of each trade a place had when the story began, by "area|trade"; "*" is the whole estate
        public Dictionary<string,int> Founded=new Dictionary<string,int>();
        public Dictionary<string,float> Covered=new Dictionary<string,float>(); // how well each trade is looked after now, 1 is as it used to be
        public Dictionary<string,float> ToolState=new Dictionary<string,float>();
        public List<Calling> Callings=new List<Calling>(); public List<Vacancy> Gaps=new List<Vacancy>();
        public int NewHearths,Refilled,Declined,MovedHouseholds,Hands,RationDays,Forgotten; public bool Rationing,Resilient=true;

        static readonly string[] Vital={"healer","smith","miller","cook","guard","carter","woodworker","miner","weaver","farrier","warden","watch","innkeeper","trader","merchant","clerk","courier"};
        static readonly string[] Everything=Vital.Concat(new[]{"farmer","herder"}).ToArray();
        static bool Handy(string job)=>job=="labourer"||job=="porter"||job=="domestic";

        void Healers()
        {
            foreach(var area in Areas.OrderBy(a=>a.Key,StringComparer.Ordinal))
            {
                if(area.Value.Count<200) continue; int n=Math.Max(1,area.Value.Count/240);
                var crowded=area.Value.Where(c=>c.Age>=22 && c.Age<62 && !Grower(c) && c.Job!="guard" && c.Job!="retired").GroupBy(c=>c.Job).OrderByDescending(g=>g.Count()).Take(3).SelectMany(g=>g);
                foreach(var c in crowded.OrderByDescending(c=>c.Intelligence).ThenBy(c=>c.Id,StringComparer.Ordinal).Take(n).ToList()) c.Job="healer";
            }
        }
        void Remember()
        {
            Custom["*|people"]=List.Count(c=>c.Death==0);
            foreach(var area in Areas)
            {
                Founded[area.Key]=area.Value.Count(c=>c.Death==0); ToolState[area.Key]=1;
                foreach(var g in area.Value.Where(Working_).GroupBy(c=>c.Job)) { Custom[area.Key+"|"+g.Key]=g.Count(); Custom.TryGetValue("*|"+g.Key,out int all); Custom["*|"+g.Key]=all+g.Count(); }
            }
            Survey();
        }
        static bool Working_(Citizen c)=>c.Death==0 && c.Age>=18 && c.Age<70 && c.Job!="retired";
        int Wanted(string area,string trade,int people)
        {
            if(!Custom.TryGetValue(area+"|"+trade,out int was)) return 0; int then=area=="*"?Custom["*|people"]:Founded[area];
            if(area!="*" && then<150 && !Custom.ContainsKey(area+"|farmer") && !Custom.ContainsKey(area+"|herder")) people=Math.Min(people,then); // an outpost needs its crew, however many families live beside it
            return Math.Max(people>=20?1:0,(int)Math.Round(was*people/(double)Math.Max(1,then)));
        }
        void Survey()
        {
            Covered.Clear(); var all=new Dictionary<string,float>(); int live=List.Count-Deaths;
            foreach(var area in Areas)
            {
                var sum=new Dictionary<string,float>(); int people=0; foreach(var c in area.Value) { if(c.Death!=0) continue; people++; if(!Working_(c) || c.Hand || !Free(c)) continue; sum.TryGetValue(c.Job,out float n); sum[c.Job]=n+Craft(c)*1.07f; }
                foreach(var trade in Everything) { sum.TryGetValue(trade,out float n); all.TryGetValue(trade,out float m); all[trade]=m+n; int want=Wanted(area.Key,trade,people); if(want>0) Covered[area.Key+"|"+trade]=n/want; }
            }
            foreach(var trade in Everything) { int want=Wanted("*",trade,live); if(want>0) { all.TryGetValue(trade,out float n); Covered["*|"+trade]=n/want; } }
        }
        /// How well a trade is looked after in a place. A place that never had it relies on the rest of the estate.
        public float Cover(string area,string trade)=>!Resilient&&Covered.Count==0?1:Covered.TryGetValue(area+"|"+trade,out float x)||Covered.TryGetValue("*|"+trade,out x)?x:1;
        internal float Tools(string area)=>ToolState.TryGetValue(area,out float t)?.8f+.2f*t:1;

        /// The trade a young person starts in: the family's, unless there are far too many of them already and something else is wanted.
        string Useful(Citizen c,string family)
        {
            if(!Resilient) return family; if(family!=null && Covered.TryGetValue(c.Area+"|"+family,out float own) && own<=1.12f) return family; string best=null; float least=family==null?1.5f:1.05f; int at=Roll(c.Id,975,Everything.Length);
            for(int i=0;i<Everything.Length;i++) { string t=Everything[(at+i)%Everything.Length]; if(Covered.TryGetValue(c.Area+"|"+t,out float x) && x<least) { least=x; best=t; } }
            // The next young person to ask hears that this place is taken.
            if(best!=null) Covered[c.Area+"|"+best]=least+.85f/Math.Max(1,Wanted(c.Area,best,Areas[c.Area].Count(x=>x.Death==0))); return best??family;
        }
        // ---------- every day ----------
        void Lean(int live)
        {
            if(!Resilient) { Rationing=false; return; } int season=(Days-1)%365,next=season<=89?89-season:season<=179?179-season:season<=269?269-season:454-season;
            // Bread is cut when the stores will not last until the next harvest, and only while it is really short.
            long days=live>0?Surplus/live:0; Rationing=Rationing?days<Math.Min(next+8,34):days<Math.Min(next,22); if(Rationing) RationDays++;
        }
        bool Goes_without(Citizen c)=>Rationing && c.Age>=14 && c.Age<70 && c.Due==0 && c.Health>=60 && c.Hunger==0 && Roll2(c.Id,961,3)==Days%3;

        // ---------- every month ----------
        void TradesMonth()
        {
            foreach(var area in Areas.Keys) { float good=Math.Min(1,Cover(area,"smith")*.6f+Cover(area,"farrier")*.4f); ToolState.TryGetValue(area,out float t); ToolState[area]=t+Math.Sign(good-t)*Math.Min(Math.Abs(good-t),.04f); }
            foreach(var c in List) if(c.Learning!=null && c.Death==0 && c.LearnUntil<=Days) Qualify(c);
            if(!Resilient) { Survey(); return; }
            LendHands(); Court(); Leave_home(); foreach(var area in Areas.Keys.OrderBy(k=>k,StringComparer.Ordinal).ToList()) { Ask(area); Spread(area); } Settle(); FillGaps(); Survey();
        }
        // A young couple does not stay in a full house for ever.
        void Leave_home()
        {
            foreach(var home in Homes.Keys.ToList())
            {
                var all=Homes[home].Where(c=>c.Death==0).ToList(); if(all.Count<7 && !(all.Count>4 && all.Count(c=>c.Partner!=null)>2)) continue;
                var pairs=all.Where(c=>c.Partner!=null && c.Age>=18 && string.CompareOrdinal(c.Id,c.Partner)<0 && Residents[c.Partner].Home==home).OrderBy(c=>Math.Max(c.Age,Residents[c.Partner].Age)).ThenBy(c=>c.Id,StringComparer.Ordinal).ToList(); List<Citizen> go;
                if(pairs.Count>1) { var a=pairs[0]; var b=Residents[a.Partner]; go=all.Where(x=>x==a || x==b || x.Age<18 && (x.A==a.Id || x.B==a.Id || x.A==b.Id || x.B==b.Id || x.Guardian==a.Id || x.Guardian==b.Id)).ToList(); }
                else { var one=all.Where(c=>c.Partner==null && c.Betrothed==null && c.Age>=22 && c.Age<60 && Free(c) && !all.Any(x=>x.Age<18 && (x.A==c.Id || x.B==c.Id || x.Guardian==c.Id))).OrderByDescending(c=>c.Coins).ThenBy(c=>c.Id,StringComparer.Ordinal).FirstOrDefault(); if(one==null || all.Count<7) continue; go=new List<Citizen>{one}; }
                if(go.Count>=all.Count || go.Any(x=>!Able(x) || x.WorkSite!=null) || !all.Except(go).Any(x=>x.Age>=18) || Roll(go[0].Id,974,100)>=45) continue;
                string next="hearth-"+go[0].Id+"-"+Days; Homes[next]=new List<Citizen>(); foreach(var x in go) { Homes[home].Remove(x); x.Home=next; Homes[next].Add(x); } NewHearths++; Record(go[0],"Set up a household of their own");
            }
        }
        // Single people look for somebody to share their life with: among those they know, in their own streets, or at the fair where the villages meet.
        void Court()
        {
            var singles=Areas.ToDictionary(a=>a.Key,a=>a.Value.Where(c=>c.Age<=44 && Eligible(c)).ToList()); var places=singles.Keys.OrderBy(k=>k,StringComparer.Ordinal).ToList();
            foreach(var area in places) foreach(var a in singles[area])
            {
                if(a.Betrothed!=null || a.Hunger>0) continue; int will=6+(a.Age>=22?3:0)+(a.Age>30?2:0)+(a.Coins>=20?2:0); if(Roll(a.Id,971,100)>=will) continue; Citizen best=null; int liking=0;
                void Look(Citizen b,int fond) { if(b==a || b.Betrothed!=null || Math.Abs(a.Age-b.Age)>12 || a.Rival==b.Id || b.Rival==a.Id || !Eligible(b) || b.Age>44 || Related(a,b)) return; int n=fond+Roll(a.Id+b.Id,972,60)+(a.Bloc==b.Bloc?8:0)-Math.Abs(a.Age-b.Age)*2; if(n>liking) { liking=n; best=b; } }
                foreach(var id in a.Met) Look(Residents[id],35); var near=singles[area]; for(int k=0;k<4 && near.Count>1;k++) Look(near[Roll(a.Id,973+k,near.Count)],15); if(best==null || liking<45) for(int k=0;k<4;k++) { var there=singles[places[Roll(a.Id,980+k,places.Count)]]; if(there.Count>0) Look(there[Roll(a.Id,985+k,there.Count)],5); }
                if(best==null || Roll(best.Id,990,100)>=35+liking/2) { if(best!=null) Refusals++; continue; }
                a.Betrothed=best.Id; best.Betrothed=a.Id; a.Wedding=best.Wedding=Days+21; if(best.Area!=area) Tell(a.Name+" of "+area+" and "+best.Name+" of "+best.Area+" met at the fair and will marry");
            }
        }
        void LendHands()
        {
            int live=List.Count-Deaths,need=Math.Max(0,(live+6)/7+live/60-Workforce); bool grows=(Days-1)%365<255; Hands=0;
            if(need<live/200 || !grows) { foreach(var c in List) c.Hand=false; return; }
            int most=need*2; foreach(var pair in Areas)
            {
                bool land=Custom.ContainsKey(pair.Key+"|farmer") || Custom.ContainsKey(pair.Key+"|herder");
                foreach(var c in pair.Value)
                {
                    c.Hand=false; if(!land && PriceIndex<4 || Hands>=most || !Working_(c) || Grower(c) || !Free(c) || c.Learning!=null || c.WorkSite!=null || c.Job=="healer" || c.Job=="guard" || c.Job=="carter") continue;
                    // Those who are hungry, poor, or feel for their neighbours go first.
                    int will=8+(Handy(c.Job)?25:0)+(PriceIndex-2)*12+c.Loyalty/5+(c.Hunger>0?30:0)+(c.Kin.Count>0?6:0); if(Roll(c.Id,962,100)>=will) continue; c.Hand=true; Hands++;
                }
            }
        }
        void Ask(string area)
        {
            var people=Areas[area]; int live=people.Count(c=>c.Death==0); if(live<20) return; var have=new Dictionary<string,int>();
            foreach(var c in people) { if(!Working_(c) || c.Jail>Days) continue; string t=c.Learning??c.Job; have.TryGetValue(t,out int n); have[t]=n+1; }
            foreach(var trade in Vital)
            {
                int want=Wanted(area,trade,live); have.TryGetValue(trade,out int now); var call=Callings.Find(x=>x.Closed==0 && x.Area==area && x.Trade==trade); int low=Math.Max(1,(int)(want*.85));
                if(want==0 || now>=(call==null?low:want)) { if(call!=null) call.Closed=Days; continue; }
                if(call==null) { Callings.Add(call=new Calling{Area=area,Trade=trade,Posted=Days}); if(want-now>=Math.Max(2,want/3)) { Councils[area].Last=area+" is short of people for the trade of "+trade; Tell(Councils[area].Last); } } call.Months++; call.Wanted=want-now; int open=call.Wanted;
                var teacher=people.Where(c=>c.Job==trade && Free(c) && c.Mastery>=30).OrderByDescending(c=>c.Mastery).ThenBy(c=>c.Id,StringComparer.Ordinal).FirstOrDefault();
                var far=teacher!=null?null:List.Where(c=>c.Job==trade && Free(c) && c.Mastery>=30).OrderByDescending(c=>c.Mastery).ThenBy(c=>c.Id,StringComparer.Ordinal).FirstOrDefault();
                int from=(Days*31+trade.Length*7)%people.Count; for(int i=0;i<people.Count && open>0;i++)
                {
                    var c=people[(from+i)%people.Count]; if(!Consider(c,trade,want,have,live,area,call)) continue;
                    c.Learning=trade; c.Hand=false; var by=teacher??far; c.Master=by?.Id; int time=trade=="healer"||trade=="smith"||trade=="clerk"?150:80; c.LearnUntil=Days+(teacher!=null?time:far!=null?time*3/2:time*3);
                    int grant=Math.Min(Treasury,3+PriceIndex); Treasury-=grant; c.Coins+=grant; PaidWages+=grant; have.TryGetValue(c.Job,out int own); have[c.Job]=own-1; open--; call.Taken++; c.Intention="Learn the trade of "+trade; Record(c,"Answered the call for the trade of "+trade);
                }
                if(open>0 && call.Months>=2 && live<Founded[area]*1.08f) Invite(area,trade,open);
            }
        }
        // Whether somebody gives up what they do for something the place needs more.
        bool Consider(Citizen c,string trade,int want,Dictionary<string,int> have,int live,string area,Calling call)
        {
            if(!Working_(c) || c.Age>55 || !Free(c) || c.Learning!=null || c.Job==trade || c.WorkSite!=null || c.Job=="healer") return false; if(Everyday!=null && c.Heard<call.Posted) return false; // they have not heard of it yet
            bool grower=Grower(c); if(grower && (PriceIndex>=3 || Workforce<(List.Count-Deaths)/6)) return false;
            have.TryGetValue(c.Job,out int own); int usual=Wanted(area,c.Job,live); bool spare=Handy(c.Job) || own>Math.Max(1,usual); if(!spare && own<=usual*.9) return false;
            int will=6+(spare?14:0)+(c.Trade==trade?30:0)+(c.Coins<10?10:0)+c.Loyalty/8+((trade=="healer"||trade=="clerk"?c.Intelligence:c.Skill)-40)/3-c.Mastery/6-(c.Age>45?8:0)+Math.Min(18,call.Months*3);
            foreach(var id in new[]{c.A,c.B}) if(!string.IsNullOrEmpty(id) && Residents.TryGetValue(id,out var p) && p.Job==trade) will+=15;
            if(Roll(c.Id,963+trade.Length,100)<will) return true; Declined++; return false;
        }
        void Qualify(Citizen c)
        {
            Residents.TryGetValue(c.Master??"",out var master); int taught=master==null?8:18+master.Mastery/4+c.Intelligence/8; c.Job=c.Learning; c.Trade=c.Learning; c.Mastery=Math.Min(60,taught); c.Learning=c.Master=null; Refilled++; c.Intention="Took up a new trade"; Record(c,"Became a "+c.Job); if(Grower(c)) c.Plot=1;
        }
        // Nobody here will do it: ask where they have more than they need. Whole families come, or nobody.
        void Invite(string area,string trade,int open)
        {
            foreach(var other in Areas.Keys.Where(a=>a!=area).OrderByDescending(a=>Covered.TryGetValue(a+"|"+trade,out float x)?x:0).ThenBy(a=>a,StringComparer.Ordinal).Take(4).ToList())
            {
                int live=Areas[other].Count(c=>c.Death==0),n=Areas[other].Count(c=>Working_(c) && c.Job==trade); if(n<=Math.Max(1,(int)(Wanted(other,trade,live)*.9))) continue;
                foreach(var c in Areas[other].Where(c=>Working_(c) && c.Job==trade && c.Age<55).ToList()) { if(open==0 || n<=1) break; if(Roll(c.Id,964,100)>=14+(c.Coins<12?14:0)-(c.Moved>0?10:0) || !Move(c.Home,area)) continue; open--; n--; Record(c,"Moved to "+area+" where the trade was needed"); }
                if(open==0) return;
            }
        }
        // Empty farms and houses draw people from crowded places.
        // Where far too many people live by one trade, the least practised of them turn to something that is needed.
        void Spread(string area)
        {
            var people=Areas[area]; int live=people.Count(c=>c.Death==0); if(live==0) return;
            foreach(var trade in Vital)
            {
                var own=people.Where(c=>c.Job==trade && Working_(c)).ToList(); int want=Wanted(area,trade,live), spare=own.Count-(int)Math.Ceiling(want*1.25f); if(spare<=0) continue;
                foreach(var c in own.Where(c=>c.Age<58 && c.Learning==null && c.Carries==null && c.WorkSite==null && Free(c)).OrderBy(c=>c.Mastery).ThenBy(c=>c.Id,StringComparer.Ordinal).Take(1+spare/3).ToList())
                {
                    if(Roll(c.Id,976,100)>=35) continue; string next=Useful(c,null); if(next==null || next==trade) next=Custom.ContainsKey(area+"|farmer")?"farmer":Custom.ContainsKey(area+"|herder")?"herder":null; if(next==null) continue;
                    c.Job=next; c.Mastery=Math.Min(c.Mastery,15); if(next=="farmer" || next=="herder") c.Plot=Math.Max(1,c.Plot); Retrained++; Record(c,"Too many people here live as "+trade+", so turned to work as "+next);
                }
            }
        }
        void Settle()
        {
            var live=Areas.ToDictionary(a=>a.Key,a=>a.Value.Count(c=>c.Death==0)); int moves=Math.Max(3,(List.Count-Deaths)/900); bool crowded=Areas.Keys.Any(a=>live[a]>Founded[a]*1.2f);
            foreach(var to in Areas.Keys.Where(a=>live[a]<Founded[a]*(crowded?1f:.86f)).OrderBy(a=>live[a]/(float)Founded[a]).ThenBy(a=>a,StringComparer.Ordinal).ToList())
            {
                float full=live[to]/(float)Founded[to]; int room=Math.Max(1,(int)((Founded[to]*(crowded?1.02f:.9f)-live[to])/12)); bool land=Custom.ContainsKey(to+"|farmer")||Custom.ContainsKey(to+"|herder");
                foreach(var from in Areas.Keys.Where(a=>live[a]/(float)Founded[a]>full+.12f).OrderByDescending(a=>live[a]/(float)Founded[a]).ThenBy(a=>a,StringComparer.Ordinal).Take(3).ToList())
                {
                    var people=Areas[from]; int start=Days*17%people.Count; for(int i=0;i<people.Count && room>0 && moves>0;i++)
                    {
                        var c=people[(start+i)%people.Count]; if(!Working_(c) || c.Age>48 || !Free(c) || c.Learning!=null || c.Moved>0 && c.Moved+720>Days) continue;
                        int will=1+(c.Coins<12?3:0)+(Handy(c.Job)?3:0)+(c.Hunger>0?4:0)+(Under_roof(c.Home)?0:3)+(c.Temper>60?1:0)-(c.Friend!=null?2:0); if(Roll(c.Id,965,100)>=will) continue; int size=Homes[c.Home].Count(x=>x.Death==0); if(!Move(c.Home,to)) continue;
                        room--; moves--; live[to]+=size; live[from]-=size; Record(c,"Moved to "+to+" for land and a house of their own"); if(land && !Grower(c) && (Handy(c.Job) || PriceIndex>=3)) { c.Job=Custom.ContainsKey(to+"|farmer")?"farmer":"herder"; c.Plot=1; c.Mastery=Math.Min(c.Mastery,15); Retrained++; } i=people.Count; // one family from a place at a time
                    }
                }
                if(moves==0) return;
            }
        }
        bool Under_roof(string home)=>Addresses.ContainsKey(home);
        // Children who go to live with somebody elsewhere set off at the end of the day's rounds.
        [Rebuilt] List<(Citizen who,string to)> leaving;
        void Relocate(Citizen c,string to) { if(c.Area!=to) (leaving??=new List<(Citizen,string)>()).Add((c,to)); }
        void SetOff() { if(leaving==null) return; foreach(var x in leaving) Depart(x.who,x.to); leaving=null; }
        void Depart(Citizen c,string to) { if(c.Area==to) return; Areas[c.Area].Remove(c); c.Area=to; Areas[to].Add(c); c.Moved=Days; c.Met.Clear(); if(c.WorkSite!=null) c.WorkSite=null; }
        /// A whole household leaves for another place. Nobody goes while somebody is away, promised in marriage or halfway through building.
        bool Move(string home,string to)
        {
            var family=Homes[home].Where(c=>c.Death==0).ToList(); if(family.Count==0 || family[0].Area==to || !Areas.ContainsKey(to)) return false;
            foreach(var c in family) if(!Able(c) && c.Death==0 || c.Betrothed!=null || c.School!=null || c.WorkSite!=null || c.ProjectDue!=0 || c.Partner!=null && Residents[c.Partner].Home!=home || Haul!=null && Haul.OnWatch(c)) return false;
            foreach(var h in Houses.Values) if(h.Task.Length>0 && h.Client==home) return false;
            foreach(var c in family) { Areas[c.Area].Remove(c); c.Area=to; Areas[to].Add(c); c.Moved=Days; c.Met.Clear(); if(c.Rival!=null) { c.Rival=null; c.Grudge=0; c.Feuding=false; } }
            Unhouse(home); Migrants+=family.Count; MovedHouseholds++; Tell(family.OrderByDescending(c=>c.Age).First().Name+" and "+(family.Count-1)+" more moved to "+to); return true;
        }
        /// More room and land make larger families, crowding makes smaller ones.
        int Room(string area)
        {
            if(!Resilient || Markets[area].Population==0) return 0; float full=Markets[area].Population/(float)Math.Max(1,Founded[area]),all=(List.Count-Deaths)/(float)Custom["*|people"]; float room=1-(full+all)/2; room+=.04f; return (int)(room>0?Math.Min(.4f,room)*2600:Math.Max(-.7f,room)*6000);
        }

        // ---------- when somebody great is gone ----------
        public static bool Great(Citizen c)=>c.Breakthroughs>0 || c.Mastery>=95;
        void Mourn(Citizen c)
        {
            foreach(var w in Works) if(w.Kind!="Blade" && w.Teachers.Contains(c.Id) && w.Teachers.All(id=>Residents[id].Death!=0)) { Forgotten++; Inscribe(w,c,"Nobody living knows it any more"); Tell("With "+c.Name+" the knowledge of "+w.Title+" is lost"); }
            if(!Resilient || !Great(c) || c.Age<18) return; var gap=new Vacancy{Who=c.Id,Name=c.Name,Trade=c.Job=="retired"?c.Trade??"guard":c.Job,Area=c.Area,Day=Days,Mastery=c.Mastery}; Gaps.Add(gap); var near=Areas[c.Area].Where(x=>x!=c && x.Death==0 && x.Struck==0).ToList();
            foreach(var x in near.Where(x=>x.Job==gap.Trade && x.Age>=18 && x.Age<62 && x.Carries==null).OrderByDescending(x=>(c.KnownWork!=null && x.KnownWork==c.KnownWork?40:0)+(c.Kin.Contains(x.Id)?15:0)+x.Mastery).ThenBy(x=>x.Id,StringComparer.Ordinal).Take(3)) { x.Carries=c.Id; gap.Successors.Add(x.Id); x.Intention="Carry on the work of "+c.Name; Record(x,x.Intention); }
            var child=near.Where(x=>x.Age>=7 && x.Age<16 && !x.Inspired).OrderByDescending(x=>x.Intelligence+(c.Kin.Contains(x.Id)?12:0)+(x.Mentor==c.Id?25:0)).ThenBy(x=>x.Id,StringComparer.Ordinal).FirstOrDefault();
            if(child!=null) { child.Inspired=true; child.Trade=gap.Trade; gap.Heir=child.Id; Record(child,"Wants to be like "+c.Name+" one day"); }
            Tell(c.Name+", the finest "+gap.Trade+" of "+c.Area+", is gone. "+(gap.Successors.Count==0?"Nobody can take the work on yet.":gap.Successors.Count+" people try to carry the work on."));
        }
        void FillGaps()
        {
            foreach(var c in List)
            {
                if(c.Death!=0 || c.Age<18) continue; if(c.Carries!=null && Free(c) && c.Mastery<92 && Roll(c.Id,966,100)<45) c.Mastery++; if(c.Inspired && Free(c) && c.Mastery<100 && Roll(c.Id,967,100)<40+c.Intelligence/3) c.Mastery++;
            }
            foreach(var g in Gaps)
            {
                if(g.Closed!=0) continue; if(g.Heir!=null && Residents[g.Heir] is Citizen heir && heir.Death==0 && heir.Job==g.Trade && heir.Mastery>=88) { Close(g,heir.Name+", who admired "+g.Name+" as a child, became as good"); continue; }
                var left=g.Successors.Select(id=>Residents[id]).Where(x=>x.Death==0 && x.Job==g.Trade).ToList();
                if(left.Count==0) { var next=Areas[g.Area].Where(x=>x.Job==g.Trade && Free(x) && x.Age>=18 && x.Age<62 && x.Carries==null).OrderByDescending(x=>x.Mastery).ThenBy(x=>x.Id,StringComparer.Ordinal).FirstOrDefault(); if(next!=null) { next.Carries=g.Who; g.Successors.Add(next.Id); } continue; }
                if(left.Sum(x=>Math.Max(0,x.Mastery-50))>=(g.Mastery-50)*1.5 && Days-g.Day>=180) Close(g,left.Count==1?left[0].Name+" grew into the work":left.Count+" people together do what "+g.Name+" did alone");
            }
        }
        void Close(Vacancy g,string how) { g.Closed=Days; g.Outcome=how; foreach(var id in g.Successors) if(Residents[id].Carries==g.Who) Residents[id].Carries=null; Tell(how); }
    }
}
