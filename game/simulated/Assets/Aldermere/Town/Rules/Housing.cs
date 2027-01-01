using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        // The building site this person works on today, or null.
        public string WorkSite;
        public int HousesBuilt;
    }

    // One plot of land and whatever stands on it. Every home in the estate is one of these, except the twelve detailed residents' own.
    public sealed class House
    {
        public string Id,Area,Site,Style,Owner,Task="",Client;
        public bool Standing;
        public float Wide=9,Deep=9;
        public bool Fits(string style){ var s=Size(style); return s[0]<=Wide*100+1 && s[1]<=Deep*100+1; }
        public int Condition,Built,Need,Done,Escrow,Timber,Stone,Arrives,Extra,Started;
        public List<string> Crew=new List<string>();

        // Half width, half depth, people it holds in comfort, days of work to raise it.
        public static readonly Dictionary<string,int[]> Sizes=new Dictionary<string,int[]>
        {
            ["Cottage"]=new[]{300,290,4,26}, ["StoneCottage"]=new[]{310,300,4,30}, ["HouseE"]=new[]{320,330,5,32},
            ["HouseD"]=new[]{280,440,5,34}, ["HouseB"]=new[]{340,400,6,38}, ["HouseA"]=new[]{360,370,6,38},
            ["HouseF"]=new[]{370,380,7,42}, ["HouseC"]=new[]{460,340,7,44}, ["Farmhouse"]=new[]{520,360,8,52},
            // The joined houses of the city: mender, weaver, baker, cloth trader, smith, carter, corner shop and clerk. A digit behind the name says which district's colours it wears.
            ["RowA"]=new[]{325,450,5,34}, ["RowB"]=new[]{350,500,6,40}, ["RowC"]=new[]{375,525,7,46}, ["RowD"]=new[]{425,575,9,60},
            ["RowE"]=new[]{425,525,7,48}, ["RowF"]=new[]{475,575,9,62}, ["RowG"]=new[]{425,500,7,50}, ["RowH"]=new[]{425,525,8,64}
        };
        public static bool Joined(string style)=>style!=null && style.StartsWith("Row",StringComparison.Ordinal);
        /// Beside which window the front door is. Old village houses have it in the middle.
        public static float DoorAt(string style,string site)
        {
            if(!Joined(style)) return 0; string k=Kind(style); float wide=Size(style)[0]/100f; uint h=2166136261u; foreach(char c in site+k) h=unchecked((h^c)*16777619u); h^=h>>13;
            if(k=="RowD" || k=="RowG" || k=="RowH") return 0; float way=(h&1)==0?-1:1; return (float)Math.Round(way*Math.Min(wide*.4f,1.15f+(h>>3)%3*.15f),2); // a trader, an apothecary and a clerk receive people in the middle of their front
        }
        public static string Kind(string style)=>style==null?"Cottage":style.TrimEnd('1','2','3','4','5','6','7','8','9');
        static int[] Size(string style)=>Sizes.TryGetValue(Kind(style),out var s)?s:Sizes["HouseA"];
        public float Hx=>Size(Style)[0]/100f;
        public float Hz=>Size(Style)[1]/100f;
        public int Holds=>Size(Style)[2]+Extra*2;
        // Storeys above what this kind of house usually has, for the tall lodging houses of the city.
        public int Raised;
        public static int Usual(string style) { if(style!=null && style.IndexOf((char)62)>0) style=style.Substring(0,style.IndexOf((char)62)); string k=Kind(style); return k=="RowC" || k=="RowD" || k=="RowF" || k=="RowG" || k=="RowH"?3:k=="HouseB" || k=="HouseD" || Joined(k)?2:1; }
        /// How many floors the house really has. A room added by the builders is a floor added, wherever there is space for a staircase.
        public int Storeys=>Size(Style)[1]<320?1:Math.Min(5,Usual(Style)+Raised+Extra);
        /// Half the width and depth of a kind of house. Behind the > stands what is to be built where the old one comes down.
        public static void Half(string style,bool coming,out float x,out float z) { int cut=style.IndexOf('>'); if(cut>=0) style=coming?style.Substring(cut+1):style.Substring(0,cut); var s=Size(style); x=s[0]/100f; z=s[1]/100f; }
        public static int Labour(string style)=>Size(style)[3];
        // What a passer-by sees. 0 empty plot, 1 rubble, 2 footings, 3 timber frame, 4 walls going up, 5 a finished house.
        public int Stage
        {
            get
            {
                if(Task=="Clear") return Done*2<Need?5:1;
                if(Task=="New") return Done*100<Need*18?2:Done*100<Need*55?3:4;
                return Standing?5:0;
            }
        }
        public bool Scaffold=>Task=="Repair" || Task=="Extend";
    }

    public sealed class BuildersYard { public int Timber,Stone,Sold,Logs,Split; } // Logs and split billets are for the hearths, timber is for building

    public sealed partial class Region
    {
        public Dictionary<string,House> Houses=new Dictionary<string,House>();
        public Dictionary<string,string> Addresses=new Dictionary<string,string>();
        // Families without a house of their own right now, and whose roof they sleep under.
        public Dictionary<string,string> Lodging=new Dictionary<string,string>();
        public Dictionary<string,BuildersYard> Yards=new Dictionary<string,BuildersYard>();
        public Dictionary<string,string> Parents=new Dictionary<string,string>();
        public long BuildingFund;
        public int HousesBuilt,HousesCleared,HousesRepaired,HousesExtended,HousesSold,HousesLost,NewHouseholds,HousingVersion;
        public List<string> HousingNews=new List<string>();
        [Rebuilt] Dictionary<string,List<House>> streets;
        // Counted afresh each morning: people under each roof, families with a claim to it, and families waiting for builders.
        [Rebuilt] Dictionary<string,int> under,claims;
        [Rebuilt] HashSet<string> waiting;
        const int Working=18, Elderly=70;
        void CountRoofs()
        {
            under=new Dictionary<string,int>(); claims=new Dictionary<string,int>(); waiting=new HashSet<string>();
            foreach(var home in Homes)
            {
                int n=0; foreach(var c in home.Value) if(c.Death==0) n++;
                var h=n==0?null:HouseOf(home.Key); if(h==null) continue;
                under.TryGetValue(h.Id,out int old); under[h.Id]=old+n;
            }
            foreach(var a in Addresses.Values) { claims.TryGetValue(a,out int n); claims[a]=n+1; }
            foreach(var h in Houses.Values) if(h.Client!=null) waiting.Add(h.Client);
        }
        int Under(House h)=>under.TryGetValue(h.Id,out int n)?n:0;

        static string Plot(string area,string site)=>area+"/"+site;
        public House HouseOf(string home)
        {
            if(Lodging.TryGetValue(home,out var id) || Addresses.TryGetValue(home,out id)) return Houses[id];
            return null;
        }
        public House HouseAt(string area,string site)=>Houses.TryGetValue(Plot(area,site),out var h)?h:null;
        public List<House> Street(string area)
        {
            if(streets==null) streets=Houses.Values.GroupBy(h=>h.Area).ToDictionary(g=>g.Key,g=>g.ToList());
            return streets.TryGetValue(area,out var list)?list:new List<House>();
        }
        void HouseNews(string text)
        {
            if(HousingNews.Count>=60) HousingNews.RemoveAt(0);
            HousingNews.Add(Days+" "+text);
        }
        IEnumerable<Citizen> Living(string home)=>Homes[home].Where(c=>c.Death==0);

        // Reads every home and free plot in the city and the estate from the same tables the scene is built from.
        void SurveyHousing(string directory)
        {
            string estate=System.IO.Path.Combine(directory,"..","Estate");
            if(!System.IO.File.Exists(System.IO.Path.Combine(estate,"areas.csv"))) return;
            var plans=TownPlan.LoadEstate(estate); plans.Add(LandSession.City,TownPlan.Load(directory));
            var plots=new List<House>();
            foreach(var plan in plans.Values)
                foreach(var s in plan.Sites.Values)
                {
                    bool home=s.Role=="home" && !s.Id.StartsWith("home:",StringComparison.Ordinal);
                    if(!home && s.Role!="lot") continue;
                    plots.Add(new House{Area=plan.Area,Site=s.Id,Style=home?s.Model:null,Standing=home,Wide=s.Wide>0?s.Wide:s.Hx,Deep=s.Deep>0?s.Deep:s.Hz});
                }
            OpenHousing(plots,Table.Rows(estate,"areas").ToDictionary(r=>r[0],r=>r[5]));
        }

        // Every household gets a real address before the first morning.
        public void OpenHousing(IEnumerable<House> plots,Dictionary<string,string> parents)
        {
            foreach(var p in parents) Parents.Add(p.Key,p.Value);
            foreach(var h in plots)
            {
                h.Id=Plot(h.Area,h.Site); Houses.Add(h.Id,h);
                if(h.Standing) { h.Condition=52+Roll(h.Id,820,46); h.Built=-365*(3+Roll(h.Id,821,60)); }
            }
            streets=null;
            foreach(var pair in Areas)
            {
                int people=pair.Value.Count;
                Yards.Add(pair.Key,new BuildersYard{Timber=10+people/12,Stone=6+people/20});
                var ready=Street(pair.Key).Where(h=>h.Standing).OrderBy(h=>h.Site,StringComparer.Ordinal).ToList();
                var families=pair.Value.Select(c=>c.Home).Distinct().OrderBy(x=>x,StringComparer.Ordinal).ToList();
                if(ready.Count==0) throw new InvalidOperationException("No houses in "+pair.Key);
                // In the city every house gets a family first, then the second floors fill, then the third. Which house it is has nothing to do with the order in the census.
                if(pair.Key==LandSession.City)
                {
                    ready=ready.SelectMany(h=>Enumerable.Range(0,House.Usual(h.Style)).Select(n=>(h,n))).OrderBy(x=>x.n).ThenBy(x=>Roll2(x.h.Id,819+x.n,100000)).ThenBy(x=>x.h.Id,StringComparer.Ordinal).Select(x=>x.h).ToList();
                    families=families.OrderBy(f=>Roll2(f,818,100000)).ThenBy(f=>f,StringComparer.Ordinal).ToList();
                }
                for(int i=0;i<families.Count;i++)
                {
                    var h=ready[i%ready.Count];
                    Addresses.Add(families[i],h.Id); if(h.Owner==null) h.Owner=families[i];
                }
                foreach(var g in families.GroupBy(f=>Addresses[f])) { var h=Houses[g.Key]; h.Raised=Math.Max(0,g.Count()-House.Usual(h.Style)); }
                // The census lists woodworkers only in the hamlets. Each larger place has a builder's yard, staffed from its porters and labourers.
                int have=pair.Value.Count(c=>c.Job=="woodworker"), want=people<150?0:Math.Max(3,people/75);
                foreach(var c in pair.Value.Where(c=>c.Age>=20 && c.Age<62 && (c.Job=="porter" || c.Job=="labourer" || c.Job=="domestic"))
                    .OrderBy(c=>c.Job=="domestic").ThenBy(c=>Roll(c.Id,822,10000)).Take(Math.Max(0,want-have)).ToList()) c.Job="woodworker";
            }
        }

        // Which skilled hands belong to which yard.
        string YardFor(string area,int timber,int stone)
        {
            if(Yards[area].Timber>=timber && Yards[area].Stone>=stone) return area;
            if(Parents.TryGetValue(area,out var p) && Yards[p].Timber>=timber && Yards[p].Stone>=stone) return p;
            string best=null; int most=0;
            foreach(var y in Yards)
                if(y.Value.Timber>=timber && y.Value.Stone>=stone && y.Value.Timber+y.Value.Stone>most) { best=y.Key; most=y.Value.Timber+y.Value.Stone; }
            return best;
        }

        void HousingDay()
        {
            if(Houses.Count==0) return;
            int season=(Days-1)%365; CountRoofs();
            foreach(var pair in Areas)
            {
                var yard=Yards[pair.Key]; int cap=30+pair.Value.Count/4;
                foreach(var c in pair.Value)
                {
                    if(c.WorkSite!=null && (c.Death!=0 || !Houses[Plot(c.Area,c.WorkSite)].Crew.Contains(c.Id))) c.WorkSite=null;
                    if(c.WorkSite!=null || c.Age<Working || c.Age>=Elderly || c.Hunger>1) continue;
                    if(c.Job=="woodworker" && yard.Timber<cap && Free(c)) yard.Timber++;
                    else if(c.Job=="miner" && yard.Stone<cap && Free(c)) yard.Stone++;
                    else if(c.Job=="porter" && yard.Stone<cap/3 && Roll(c.Id,823,12)==0 && Free(c)) yard.Stone++;
                }
            }
            foreach(var home in Homes)
            {
                // Newcomers and families whose house is being rebuilt sleep under someone else's roof.
                if(!Addresses.ContainsKey(home.Key) && !Lodging.ContainsKey(home.Key) && home.Value.Any(c=>c.Death==0)) Shelter(home.Key);
            }
            foreach(var h in Houses.Values)
            {
                if(h.Task!="") { WorkOn(h); continue; }
                if(!h.Standing) continue;
                if((Days+Roll2(h.Id,824,45))%45==0)
                {
                    h.Condition=Math.Max(0,h.Condition-1-(h.Owner==null?2:0));
                    if(h.Condition==0) { if(Under(h)>0) h.Condition=1; else Collapse(h); } // people prop up the roof over their heads
                }
            }
            int slot=Days%30;
            foreach(var home in Addresses.Keys.Concat(Lodging.Keys.Where(k=>!Addresses.ContainsKey(k))).ToList())
                if(Roll2(home,825,30)==slot) HouseholdMonth(home,season);
            foreach(var home in Homes)
                if(!Addresses.ContainsKey(home.Key) && !Lodging.ContainsKey(home.Key) && home.Value.Any(c=>c.Death==0)) Shelter(home.Key);
        }
        // The same answer on every day, unlike Roll.
        int Roll2(string id,int salt,int sides)
        {
            uint h=unchecked((uint)(Seed+salt*7919)); foreach(char c in id) h=unchecked((h^c)*16777619);
            return (int)((h^(h>>15))%(uint)sides);
        }

        void Shelter(string home)
        {
            string area=Homes[home].First(c=>c.Death==0).Area;
            var empty=Street(area).Where(h=>h.Standing && h.Task=="" && h.Owner==null && h.Condition>10).OrderByDescending(h=>h.Condition).FirstOrDefault();
            if(empty!=null) { empty.Owner=home; Addresses[home]=empty.Id; HousingVersion++; return; }
            if(under==null) CountRoofs();
            var host=Street(area).Where(h=>h.Standing && h.Task!="Clear").OrderBy(h=>Under(h)-h.Holds).ThenBy(h=>h.Id,StringComparer.Ordinal).FirstOrDefault();
            if(host==null) return;
            Lodging[home]=host.Id; under[host.Id]=Under(host)+Homes[home].Count(c=>c.Death==0); HousingVersion++;
        }

        // The family gives up whatever roof they had here.
        void Unhouse(string home)
        {
            if(Addresses.TryGetValue(home,out var left)) { Addresses.Remove(home); var old=Houses[left]; if(old.Owner==home) Vacate(old); }
            Lodging.Remove(home); under=null; HousingVersion++;
        }
        void Vacate(House h)
        {
            h.Owner=Addresses.Where(a=>a.Value==h.Id && Homes[a.Key].Any(c=>c.Death==0)).Select(a=>a.Key).OrderBy(x=>x,StringComparer.Ordinal).FirstOrDefault();
        }
        void Collapse(House h)
        {
            h.Standing=false; h.Condition=0; HousesLost++; HousingVersion++;
            Yards[h.Area].Timber+=2;
            foreach(var a in Addresses.Where(a=>a.Value==h.Id).Select(a=>a.Key).ToList()) { Addresses.Remove(a); }
            foreach(var l in Lodging.Where(l=>l.Value==h.Id).Select(l=>l.Key).ToList()) Lodging.Remove(l);
            h.Owner=null; HouseNews("An old house in "+h.Area+" fell down");
        }

        static int Spare(Citizen c)=>Math.Max(0,c.Coins-14-c.Debt)+c.Savings;
        int Collect(List<Citizen> adults,int amount)
        {
            int due=amount;
            foreach(var c in adults.OrderByDescending(Spare))
            {
                int saved=Math.Min(due,c.Savings); c.Savings-=saved; due-=saved;
                int coins=Math.Min(due,Math.Max(0,c.Coins-14-c.Debt)); c.Coins-=coins; due-=coins;
                if(due==0) break;
            }
            return amount-due;
        }

        // Once a month a family looks at its roof, its beds and its purse.
        void HouseholdMonth(string home,int season)
        {
            var family=Living(home).ToList();
            if(family.Count==0)
            {
                if(Addresses.TryGetValue(home,out var left)) { Addresses.Remove(home); var old=Houses[left]; if(old.Owner==home) Vacate(old); HousingVersion++; }
                Lodging.Remove(home); return;
            }
            var adults=family.Where(c=>c.Age>=Working && Free(c)).ToList(); if(adults.Count==0) return;
            var head=adults.OrderByDescending(c=>c.Influence+c.Age/8).ThenBy(c=>c.Id,StringComparer.Ordinal).First();
            bool guest=Lodging.ContainsKey(home); Addresses.TryGetValue(home,out var address);
            var house=address!=null?Houses[address]:null;
            if(house!=null && house.Task!="") return; // already waiting for the builders
            if(guest && house!=null && house.Standing) { Lodging.Remove(home); HousingVersion++; guest=false; }
            if(waiting.Contains(home)) return;
            int purse=adults.Sum(Spare); string area=head.Area;
            if(house!=null)
            {
                // A cold, leaking house wears people down in winter.
                if(season>=270 && house.Condition<25) foreach(var c in family) if(c.Health>55) c.Health=Math.Max(55,c.Health-3);
                // Some who have done well would rather start again than live in a poor old house.
                if(house.Owner==home && !Shared(house) && house.Condition<72 && head.Temper>54 && Days-house.Built>3650)
                {
                    string grand=Choice(head,family.Count,purse-24,house);
                    if(grand!=null && House.Labour(grand)>=House.Labour(house.Style)+4)
                    { Order(house,"Clear",grand,home,adults,Price(grand)+6); Remember(head,"Pull down the old house and build a "+Words(grand)); return; }
                }
                int noticed=Estimate(head,100-house.Condition,Roll(head.Id,826,61)-30);
                int patience=62-head.Loyalty/6-(family.Any(c=>c.Age<6)?8:0);
                if(house.Owner==home && noticed>patience)
                {
                    int cost=4+(100-house.Condition)/7;
                    bool worn=house.Condition<30, proud=head.Temper>62 || head.Influence>4;
                    string better=Choice(head,family.Count,purse-14,house);
                    if(worn && (proud || house.Condition<14) && better!=null && !Shared(house) && purse>=Price(better)+10)
                    { Order(house,"Clear",better,home,adults,Price(better)+6); Remember(head,"Pull down the old house and build a "+Words(better)); return; }
                    if(purse>=cost) { Order(house,"Repair",house.Style,home,adults,cost); Remember(head,"Have the roof and walls mended"); return; }
                    if(house.Condition<20 && Treasury>=cost*4)
                    { Treasury-=cost; Begin(house,"Repair",house.Style,home,cost); Remember(head,"Take council help to save the house"); return; }
                    // No money for a builder: patch it with their own hands.
                    house.Condition=Math.Min(70,house.Condition+3+Math.Min(5,adults.Max(c=>c.Experience)/12)); head.Intention="Patch the roof"; return;
                }
            }
            bool alone=house!=null && !Shared(house); int beds=house!=null?house.Holds:0;
            var couple=Leaving(family,head);
            int crowd=house==null?99:Under(house);
            bool wants=house==null || (!alone && (purse>70 || crowd>beds)) || crowd>beds+1;
            if(couple!=null && crowd>beds-1)
            {
                var own=new List<Citizen>{couple,Residents[couple.Partner]}; int nest=own.Sum(Spare);
                var target=Find(area,own.Count+couple.Kin.Count,nest,couple,out var style);
                if(target!=null) { string fresh=Found(couple); Settle(target,style,fresh,own); Remember(couple,"Set up a home of their own"); return; }
            }
            if(!wants) return;
            if(alone && house.Owner==home && house.Extra<1 && purse>=22 && head.Temper<=62)
            { Order(house,"Extend",house.Style,home,adults,22); Remember(head,"Add a room for the family"); return; }
            var plot=Find(area,family.Count,purse,head,out var plan);
            if(plot!=null) { Settle(plot,plan,home,adults); Remember(head,plot.Standing?"Buy a house of their own":"Build a "+Words(plan)); }
        }
        void Remember(Citizen c,string intention) { c.Intention=intention; Record(c,intention); }
        static string Words(string style) { string k=House.Kind(style); return House.Joined(k)?"town house":k=="Cottage"?"cottage":k=="StoneCottage"?"stone cottage":k=="Farmhouse"?"farmhouse":"timber house"; }
        bool Shared(House h)=>claims.TryGetValue(h.Id,out int n) && n>1;

        // A grown child with a partner who still lives under the parents' roof.
        Citizen Leaving(List<Citizen> family,Citizen head)=>family.FirstOrDefault(c=>c!=head && c.Partner!=null && c.Partner!=head.Id && c.Age>=20 && c.Age<50 &&
            Residents[c.Partner].Home==c.Home && Residents[c.Partner].Death==0 && c.Due==0 && Free(c) && Free(Residents[c.Partner]));

        string Found(Citizen a)
        {
            var b=Residents[a.Partner]; var old=Homes[a.Home]; string home="house-"+(++NewHouseholds)+"-"+a.Id;
            var moving=old.Where(x=>x==a || x==b || (x.Death==0 && x.Age<18 && (x.A==a.Id || x.B==a.Id || x.A==b.Id || x.B==b.Id || x.Guardian==a.Id || x.Guardian==b.Id))).ToList();
            Homes.Add(home,new List<Citizen>());
            foreach(var x in moving) { old.Remove(x); x.Home=home; Homes[home].Add(x); }
            return home;
        }
        static int Price(string style)=>House.Labour(style)+House.Labour(style)/4;
        // Bigger families and richer ones want more house. Stone in the hills, farmhouses on the land.
        string Choice(Citizen head,int people,int purse,House plot)
        {
            // A plot in a city row must be filled from neighbour to neighbour, and only there do houses share their side walls.
            bool row=plot.Area==LandSession.City && plot.Site.StartsWith("house:",StringComparison.Ordinal);
            string best=null; int score=int.MinValue; bool land=Grower(head);
            foreach(var s in House.Sizes)
            {
                if(House.Joined(s.Key)!=row || row && s.Value[0]<plot.Wide*100-1) continue;
                if(Price(s.Key)>purse || s.Key=="Farmhouse" && !land || !plot.Fits(s.Key)) continue;
                int fit=Math.Min(s.Value[2],people+1)*12-(s.Value[2]<people?40:0)-Price(s.Key)*(100-head.Temper)/160+Roll(head.Id+s.Key,827,24)+(s.Key=="Farmhouse"?10:0)+(s.Key=="StoneCottage" && Yards[head.Area].Stone>20?14:0);
                if(fit>score) { score=fit; best=s.Key; }
            }
            if(row && best!=null) return best+(plot.Style!=null && House.Joined(plot.Style.Split('>')[0])?plot.Style.Split('>')[0].Substring(4):"2");
            return best==null?null:best.StartsWith("House",StringComparison.Ordinal) || best.EndsWith("ottage",StringComparison.Ordinal)?best+(1+Roll(head.Id,828,3)):best;
        }
        // An empty house someone left, or a free plot, whichever this buyer can afford and prefers.
        House Find(string area,int people,int purse,Citizen buyer,out string style)
        {
            style=null; House vacant=null; House plot=null;
            foreach(var h in Street(area))
            {
                if(h.Task!="" || h.Owner!=null) continue;
                if(h.Standing) { if(h.Condition>15 && Asking(h)<=purse && h.Holds>=people-1 && (vacant==null || h.Condition>vacant.Condition)) vacant=h; }
                else if(plot==null || Roll(h.Id+buyer.Id,829,1000)<Roll(plot.Id+buyer.Id,829,1000)) plot=h;
            }
            string plan=plot==null?null:Choice(buyer,people,purse,plot);
            if(vacant!=null && (plan==null || buyer.Temper<55 || Asking(vacant)*2<Price(plan))) return vacant;
            style=plan; return plan==null?vacant:plot;
        }
        static int Asking(House h)=>4+Price(h.Style)*h.Condition/170;

        void Settle(House target,string style,string home,List<Citizen> payers)
        {
            if(target.Standing)
            {
                int price=Asking(target); int paid=Collect(payers,price); Treasury+=paid; HousesSold++; // empty houses revert to the estate, which sells them
                if(Addresses.TryGetValue(home,out var before)) { Addresses.Remove(home); if(Houses[before].Owner==home) Vacate(Houses[before]); }
                Lodging.Remove(home); Addresses[home]=target.Id; target.Owner=home; HousingVersion++;
                HouseNews(payers[0].Name+" bought a house in "+target.Area);
            }
            else Order(target,"New",style,home,payers,Price(style));
        }
        void Order(House h,string task,string style,string home,List<Citizen> payers,int cost)
        {
            int paid=Collect(payers,cost); if(paid!=cost) throw new InvalidOperationException("A family ordered more than it could pay for");
            Begin(h,task,style,home,cost);
            string verb=task=="New"?" is building a "+Words(style):task=="Clear"?" is pulling down an old house to build a "+Words(style):task=="Extend"?" is adding a room":" called in the builders";
            HouseNews(payers[0].Name+verb+" in "+h.Area);
        }
        // The money is held for the builders, who draw it as they work.
        void Begin(House h,string task,string style,string home,int cost)
        {
            h.Task=task; h.Client=home; waiting?.Add(home); h.Escrow=cost; BuildingFund+=cost; h.Done=0; h.Started=Days; h.Arrives=0; HousingVersion++;
            if(task=="Repair") { h.Need=Math.Max(3,(100-h.Condition)/10); h.Timber=2; h.Stone=0; }
            else if(task=="Extend") { h.Need=12; h.Timber=6; h.Stone=2; }
            else if(task=="Clear") { h.Need=8; h.Timber=h.Stone=0; h.Style=h.Style+">"+style; foreach(var a in Addresses.Where(a=>a.Value==h.Id).Select(a=>a.Key).ToList()) { Lodging.Remove(a); Move(a,h); } }
            else { h.Style=style; h.Owner=home; h.Need=House.Labour(style); h.Timber=h.Need/3; h.Stone=House.Kind(style)=="StoneCottage"?h.Need/3:h.Need/8; }
        }
        void Move(string home,House from)
        {
            Addresses.Remove(home); Lodging.Remove(home); Shelter(home);
            // Remember which house is theirs, even while they lodge elsewhere.
            // On a lone farm there is no neighbour, so they camp beside the works.
            if(!Addresses.ContainsKey(home)) Addresses[home]=from.Id;
        }

        void WorkOn(House h)
        {
            if(!Homes.TryGetValue(h.Client,out var family) || family.All(c=>c.Death!=0)) { Abandon(h); return; }
            if(h.Timber+h.Stone>0)
            {
                var from=YardFor(h.Area,h.Timber,h.Stone); if(from==null) return;
                var yard=Yards[from]; yard.Timber-=h.Timber; yard.Stone-=h.Stone; yard.Sold+=h.Timber+h.Stone;
                PayYard(from,h,Math.Min(h.Escrow/3,h.Timber+h.Stone)); h.Timber=h.Stone=0; h.Arrives=Days+(from==h.Area?0:3);
            }
            if(h.Arrives>Days) return;
            foreach(var id in h.Crew.ToList()) { var c=Residents[id]; if(c.Death!=0 || c.Area!=h.Area || c.Jail>Days || c.Age>=Elderly) { h.Crew.Remove(id); c.WorkSite=null; } }
            int size=h.Task=="Repair"?2:4;
            if(h.Crew.Count<size)
                foreach(var c in Areas[h.Area])
                {
                    if(c.Job!="woodworker" || c.WorkSite!=null || c.Age<Working || c.Age>=Elderly || c.Hunger>1 || !Free(c)) continue;
                    h.Crew.Add(c.Id); c.WorkSite=h.Site; c.Intention=h.Task=="Clear"?"Pull down a house":"Work on a house"; if(h.Crew.Count==size) break;
                }
            if(h.Crew.Count==0)
            {
                // Farms and lone families raise their own roof with whoever is free, more slowly.
                foreach(var c in family) if(c.Death==0 && c.Age>=16 && c.Age<Elderly && c.WorkSite==null && c.Hunger==0 && Free(c) && h.Crew.Count<2) { h.Crew.Add(c.Id); c.WorkSite=h.Site; }
            }
            foreach(var id in h.Crew)
            {
                var c=Residents[id]; if(!Free(c) || c.Hunger>1) continue;
                if(Everyday!=null) { int there=c.SiteTime; c.SiteTime=0; if(there<60) continue; } // only those who really came
                bool trade=c.Job=="woodworker"; if(!trade && Days%2==0) continue;
                h.Done++; if(trade && h.Escrow>0) { h.Escrow--; BuildingFund--; c.Coins++; }
            }
            if(h.Done>=h.Need) Finish(h);
        }
        void PayYard(string area,House h,int amount)
        {
            var sellers=Areas[area].Where(c=>c.Death==0 && (c.Job=="woodworker" || c.Job=="miner")).ToList();
            h.Escrow-=amount; BuildingFund-=amount;
            if(sellers.Count==0) { Treasury+=amount; return; }
            for(int i=0;i<amount;i++) sellers[(i+Days)%sellers.Count].Coins++;
        }
        void Dismiss(House h) { foreach(var id in h.Crew) Residents[id].WorkSite=null; h.Crew.Clear(); }
        void Finish(House h)
        {
            if(h.Task=="Clear")
            {
                // Sound beams from the old house go into the new one or back to the yard.
                Dismiss(h); HousesCleared++; Yards[h.Area].Timber+=5; string next=h.Style.Substring(h.Style.IndexOf('>')+1);
                h.Standing=false; h.Extra=h.Raised=0; h.Condition=0; int money=h.Escrow; BuildingFund-=money; HouseNews("The builders in "+h.Area+" have cleared an old house");
                Begin(h,"New",next,h.Client,money); return;
            }
            var client=Homes[h.Client].First(c=>c.Death==0);
            foreach(var id in h.Crew) Residents[id].HousesBuilt+=h.Task=="New"?1:0;
            // Whatever is left over goes to the crew for finishing.
            var crew=h.Crew.Select(id=>Residents[id]).ToList(); while(h.Escrow>0) { if(crew.Count==0) Treasury++; else crew[h.Escrow%crew.Count].Coins++; h.Escrow--; BuildingFund--; }
            Dismiss(h); HousingVersion++;
            if(h.Task=="Repair") { h.Condition=Math.Min(96,h.Condition+38+Roll(h.Id,830,12)); HousesRepaired++; }
            else if(h.Task=="Extend") { h.Extra++; h.Condition=Math.Min(96,h.Condition+8); HousesExtended++; HouseNews(client.Name+" has a new room"); }
            else
            {
                h.Standing=true; h.Condition=97; h.Built=Days; HousesBuilt++; Lodging.Remove(h.Client);
                if(Addresses.TryGetValue(h.Client,out var before) && before!=h.Id) { Addresses.Remove(h.Client); if(Houses[before].Owner==h.Client) Vacate(Houses[before]); }
                Addresses[h.Client]=h.Id; h.Owner=h.Client; Remember(client,"Moved into the new house"); HouseNews(client.Name+" moved into a new "+Words(h.Style)+" in "+h.Area);
            }
            h.Task=""; h.Client=null; h.Need=h.Done=0;
        }
        void Abandon(House h)
        {
            Treasury+=h.Escrow; BuildingFund-=h.Escrow; h.Escrow=0; Dismiss(h);
            if(h.Task=="Clear") h.Style=h.Style.Substring(0,h.Style.IndexOf('>'));
            if(h.Task=="New") h.Standing=false;
            h.Task=""; h.Client=null; h.Need=h.Done=h.Timber=h.Stone=0; HousingVersion++; Vacate(h);
        }
        void FloodHouses(string area,int percent)
        {
            foreach(var h in Street(area))
                if(h.Standing && Roll(h.Id,831,100)<percent/2) { h.Condition=Math.Max(1,h.Condition-10-Roll(h.Id,832,22)); }
        }
    }
}
