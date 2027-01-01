using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// How a line is said. Bodies show it with the hands and the head.
    public enum Tone { Plain, Ask, Laugh, Sad, Angry, Point, Shrug, Agree, Refuse, Greet, Whisper, Thank }
    /// What two people talk about. Every subject comes from something true in one of their lives.
    public enum Topic { None, Day, Season, Price, Hungry, Grief, Fever, Wound, Expecting, Newborn, Wedding, Moved, Building, Builder, Debt, Saving, Learning, Schooling, Craft, Work, Carries, Quarrel, Friends, Rival, Travels, News, Flood, Danger, Calling, Council, Gone, Rations, Hero, About, Haggle, Elder, Children, Home, Table, Parent, Partner, Kid }

    public sealed partial class Citizen
    {
        // The talk this person is having, or had last. The words are made from these facts when somebody listens.
        public string TalkWith,TalkOf; public Topic TalkAbout; public int TalkDay,TalkAt,TalksHad; public bool TalkLead,TalkGood;
    }

    // Conversations. They happen to all sixteen thousand, near you or not, and they can change things: food is shared, grief eases, quarrels grow or end, friends are made.
    public sealed partial class Region
    {
        public const int TalkLong=3; // minutes, about thirty seconds at normal speed
        public long TalksHeld; public int FoodGiven,Comforted,MadeUp;
        /// What people of a place are saying about the traveller, if anything.
        [Rebuilt] public Func<string,int,string> Rumour;
        struct Subject { public Topic About; public int Weight; public bool Second; public string Of; }
        [Rebuilt] List<Subject> subjects;

        public bool Talking(Citizen c,float minute)=>c.TalkDay==Days+1 && minute>=c.TalkAt && minute<c.TalkAt+TalkLong;
        internal static bool Kin(Citizen a,Citizen b)=>a.Home==b.Home || a.Partner==b.Id || a.Kin.Contains(b.Id) || b.Kin.Contains(a.Id) || a.A==b.Id || a.B==b.Id || b.A==a.Id || b.B==a.Id;
        internal static bool Close(Citizen a,Citizen b)=>a.Friend==b.Id || b.Friend==a.Id || Kin(a,b);
        bool Living(string id,out Citizen c) { c=null; return id!=null && Residents.TryGetValue(id,out c) && c.Death==0; }

        /// Two people stop and talk. What about is decided by what weighs on them today.
        internal void Converse(Citizen a,Citizen b,int minute,string doing,bool trade)
        {
            int salt=9000+minute*8; bool family=a.Home==b.Home; var list=subjects??=new List<Subject>(48); list.Clear();
            void Add(Topic t,int weight,bool second,string of=null) { if(t==a.TalkAbout && a.TalkWith==b.Id) weight/=6; else if(t==a.TalkAbout || t==b.TalkAbout) weight/=2; if(weight>0) list.Add(new Subject{About=t,Weight=weight,Second=second,Of=of}); }
            bool young=a.Age<14 && b.Age<14;
            if(young) { Add(Topic.Children,60,false); if(a.Hunger>0) Add(Topic.Hungry,30,false); if(b.Hunger>0) Add(Topic.Hungry,30,true); }
            else if(a.Home!=b.Home && (a.Age<14 || b.Age<14)) Add(Topic.Kid,60,false);
            else
            {
                Burdens(a,b,false,family,Add); Burdens(b,a,true,family,Add);
                if(a.Rival==b.Id || b.Rival==a.Id) Add(Topic.Quarrel,150,a.Rival!=b.Id);
                if(trade) Add(Topic.Haggle,170,false);
                if(family)
                {
                    Add(Topic.Table,26,false); Add(Topic.Home,22,false); if(a.Partner==b.Id) Add(Topic.Partner,34,false);
                    if(a.Age>=18 && b.Age<18) Add(Topic.Parent,60,false); else if(b.Age>=18 && a.Age<18) Add(Topic.Parent,60,true);
                }
                else
                {
                    Add(Topic.Day,16,Roll(a.Id,salt+1,2)==0,doing); if(a.Job==b.Job && a.Age>=18 && b.Age>=18 && a.Job!="retired") Add(Topic.Craft,20,a.Mastery<b.Mastery); else Add(Topic.Work,15,Roll(a.Id,salt+2,2)==0);
                    if(a.Friend==b.Id || b.Friend==a.Id) Add(Topic.Friends,24,false); if(a.Age>=65 && b.Age<40) Add(Topic.Elder,34,false); else if(b.Age>=65 && a.Age<40) Add(Topic.Elder,34,true);
                }
                if(!family) { Add(Topic.Season,5,false); Add(Topic.Price,PriceIndex>=3?30:5,false); }
                var town=Councils[a.Area]; if(Floods.ContainsKey(a.Area)) Add(Topic.Flood,60,false); if(town.Danger>50) Add(Topic.Danger,16,false); if(Rationing) Add(Topic.Rations,30,false);
                for(int i=Callings.Count-1;i>=0 && i>Callings.Count-12;i--) if(Callings[i].Area==a.Area && Callings[i].Closed==0) { Add(Topic.Calling,14,false,Callings[i].Trade); break; }
                for(int i=Gaps.Count-1;i>=0 && i>Gaps.Count-20;i--) if(Gaps[i].Area==a.Area && Days-Gaps[i].Day<120) { Add(Topic.Gone,22,false,Gaps[i].Who); break; }
                if(town.Deaths+town.Weddings>0) Add(Topic.Council,5,false,town.Last);
                if(News.Count>0) { int back=Math.Min(News.Count,14); string best=null; for(int i=0;i<back && best==null;i++) { var s=News[News.Count-1-i]; if(s.IndexOf(a.Area,StringComparison.Ordinal)>=0) best=s; } best??=News[News.Count-1-Roll(a.Id,salt+3,back)]; Add(Topic.News,22,false,best); }
                string tale=Rumour?.Invoke(a.Area,Roll(a.Id,salt+4,1000)); if(tale!=null) Add(Topic.Hero,26,false,tale);
                // Somebody both of them might know.
                if(a.Met.Count>0 && Living(a.Met[Roll(a.Id,salt+5,a.Met.Count)],out var z) && z!=b && z!=a && Notable(z)) Add(Topic.About,26,false,z.Id);
            }
            if(list.Count==0) Add(Topic.Season,1,false); int all=0; foreach(var s in list) all+=s.Weight; int at=Roll(a.Id+b.Id,salt+6,Math.Max(1,all)); var pick=list[0]; foreach(var s in list) { if(at<s.Weight) { pick=s; break; } at-=s.Weight; }
            var lead=pick.Second?b:a; var other=pick.Second?a:b; bool good=Settle(lead,other,pick.About,salt);
            lead.TalkWith=other.Id; other.TalkWith=lead.Id; lead.TalkOf=other.TalkOf=pick.Of; lead.TalkAbout=other.TalkAbout=pick.About; lead.TalkDay=other.TalkDay=Days+1; lead.TalkAt=other.TalkAt=minute; lead.TalkLead=true; other.TalkLead=false; lead.TalkGood=other.TalkGood=good; lead.TalksHad++; other.TalksHad++; TalksHeld++;
        }
        bool Notable(Citizen z)=>z.GriefUntil>Days || z.FeverUntil>Days || z.Betrothed!=null || z.Due>0 || z.Jail>Days || z.ReturnDay>0 || z.Project!=null || z.Carries!=null || z.Moved>0 && Days-z.Moved<60;
        void Burdens(Citizen x,Citizen y,bool second,bool family,Action<Topic,int,bool,string> add)
        {
            if(x.Age<10) return; bool close=Close(x,y);
            if(x.Hunger>0 && x.Age>=14) add(Topic.Hungry,60,second,null); if(x.GriefUntil>Days) add(Topic.Grief,close?70:40,second,null); if(x.FeverUntil>Days) add(Topic.Fever,45,second,null); if(x.WoundUntil>Days) add(Topic.Wound,45,second,null);
            if(x.Age<16) return; if(x.Due>0) add(Topic.Expecting,30,second,null); if(x.Betrothed!=null && x.Betrothed!=y.Id) add(Topic.Wedding,38,second,x.Betrothed); if(x.Moved>0 && Days-x.Moved<60 && !family) add(Topic.Moved,34,second,null);
            if(x.WorkSite!=null) add(Topic.Builder,24,second,x.WorkSite); var house=HouseOf(x.Home); if(house!=null && house.Task.Length>0) add(Topic.Building,34,second,house.Task);
            if(x.Debt>0) add(Topic.Debt,close?22:9,second,null); if(x.Savings>=30 && close) add(Topic.Saving,14,second,null); if(x.Learning!=null || x.Mentor!=null && x.Age<22) add(Topic.Learning,24,second,x.Learning??x.Trade); if(x.Carries!=null) add(Topic.Carries,26,second,x.Carries);
            if(x.Rival!=null && x.Rival!=y.Id) add(Topic.Rival,x.Grudge>40?22:9,second,x.Rival); if(x.Expeditions>0) add(Topic.Travels,18,second,null);
            if(!family && x.Age>=18) foreach(var k in Homes[x.Home]) { if(k.Death!=0) continue; if(k.Age==0) { add(Topic.Newborn,26,second,k.Id); break; } if(k.School!=null && k.Age<18) { add(Topic.Schooling,16,second,k.Id); break; } }
        }
        /// What comes of it. Returns whether it went well.
        bool Settle(Citizen lead,Citizen other,Topic about,int salt)
        {
            int warm=100-other.Temper; bool close=Close(lead,other);
            switch(about)
            {
                case Topic.Hungry:
                    if(other.Food<3 || other.Hunger>0 || lead.Home==other.Home || !(close || other.Loyalty/2+warm/2>Roll(other.Id,salt+7,100))) return false;
                    other.Food--; lead.Food++; FoodGiven++; Record(lead,other.Name+" gave me food"); Record(other,"Gave food to "+lead.Name); if(lead.Friend==other.Id) lead.Trust=Math.Min(100,lead.Trust+3); return true;
                case Topic.Grief: if(other.Temper>80 && !close) return false; if(lead.GriefUntil>Days+1) { lead.GriefUntil--; Comforted++; } return true;
                case Topic.Quarrel:
                {
                    bool calm=(lead.Temper+other.Temper)/2<Roll(lead.Id+other.Id,salt+7,110); var sore=lead.Rival==other.Id?lead:other;
                    if(calm) { sore.Grudge=Math.Max(0,sore.Grudge-5); if(sore.Grudge==0) { sore.Rival=null; sore.Feuding=false; MadeUp++; Record(sore,"Made peace with "+(sore==lead?other:lead).Name); } } else if(sore.Grudge<60) sore.Grudge+=2; return calm;
                }
                case Topic.Friends: if(lead.Friend==other.Id) lead.Trust=Math.Min(100,lead.Trust+1); if(other.Friend==lead.Id) other.Trust=Math.Min(100,other.Trust+1); return true;
                case Topic.Craft: if(lead.Mastery>=other.Mastery+15 && other.Mastery<60 && Roll(other.Id,salt+7,30)==0) other.Mastery++; return lead.Mastery>=other.Mastery+15;
            }
            // Two people who keep running into each other and get on may become friends.
            if(lead.Friend==null && lead.Age>=16 && other.Age>=16 && lead.Home!=other.Home && lead.Met.Contains(other.Id) && lead.Temper+other.Temper<110 && Roll(lead.Id,salt+8,400)==0) { lead.Friend=other.Id; lead.Trust=25; Friendships++; Record(lead,"Became friends with "+other.Name); }
            return other.Temper<Roll(other.Id,salt+9,120);
        }
    }
}
