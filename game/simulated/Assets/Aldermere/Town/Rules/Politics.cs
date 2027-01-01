using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Citizen
    {
        public string Bloc, Friend, Rival, Cause, Killer, Guardian, Betrothed;
        public int Influence, Loyalty, Temper, GriefUntil, Trust, Grudge, Wedding, Mourning;
        public bool Alliance,Feuding;
    }

    public sealed partial class Council
    {
        public bool Patrol;
        public int Weddings,Alliances,Deaths,Trips;
        public string Last="No public notice yet.";
        public int Danger=35, Watch, Clinic, Ballot;
        public float Cold=1; // how many more fall ill for want of warm clothes
    }

    public sealed partial class Region
    {
        public Dictionary<string,Council> Councils=new Dictionary<string,Council>();
        public int Marriages, Alliances, Refusals, Elections, PolicyChanges, Friendships, Feuds, Arguments, Reconciled;
        public bool Politics=true;

        void Profile(Citizen c)
        {
            if(!Councils.ContainsKey(c.Area)) Councils.Add(c.Area,new Council());
            c.Bloc=Roll(c.Id,71,100)<(c.Job=="guard" || c.Job=="warden"?85:c.Job=="merchant"?20:50)?"Watch":"Commons";
            c.Loyalty=Roll(c.Id,72,100);
            c.Influence=1+(c.Job=="merchant" || c.Job=="clerk" || c.Job=="warden"?4:0)+Roll(c.Id,73,3);
            c.Temper=Roll(c.Id,74,100);
            c.Adventurer=c.Age>=18 && c.Age<50 && Roll(c.Id,76,1000)<30;
            c.Intelligence=20+Roll(c.Id,500,71);
            c.Experience=Math.Max(0,c.Age-18);
            c.Mastery=Math.Min(85,c.Experience*2+Roll(c.Id,524,16));
            c.Skill=Roll(c.Id,75,50)+(c.Job=="guard" || c.Job=="warden"?30:0);
        }

        bool Free(Citizen c)=>(Haul==null || (!Haul.Away(c.Id) && !Haul.OnWatch(c))) && c.Death==0 && c.Jail<=Days && c.ReturnDay==0 && c.DrainUntil<=Days && c.ProjectDue==0 && c.Struck==0 && c.Health>=50;
        bool Eligible(Citizen c)=>Free(c) && c.Age>=18 && c.Partner==null && c.Betrothed==null &&
            c.Due==0 && c.Mourning<=Days;

        bool Related(Citizen a,Citizen b)
        {
            if(a.Home==b.Home) return true;
            var ancestors=new HashSet<string>{a.Id};
            foreach(var id in new[]{a.A,a.B})
                if(!string.IsNullOrEmpty(id))
                {
                    ancestors.Add(id);
                    if(Residents.TryGetValue(id,out var p)){ ancestors.Add(p.A); ancestors.Add(p.B); }
                }
            ancestors.Remove(""); ancestors.Remove(null);
            if(ancestors.Contains(b.Id)) return true;
            foreach(var id in new[]{b.A,b.B})
                if(!string.IsNullOrEmpty(id) && (ancestors.Contains(id) ||
                    Residents.TryGetValue(id,out var q) && (ancestors.Contains(q.A)||ancestors.Contains(q.B)))) return true;
            return false;
        }

        void Speak(Citizen a,Citizen b,Council town)
        {
            if(a==b || a.Home==b.Home || !Free(a) || !Free(b)) return;
            bool split=Politics && a.Bloc!=b.Bloc;
            int warmth=Roll(a.Id+b.Id,83,100)+(split?-(a.Loyalty+b.Loyalty)/6:12)+(a.Job==b.Job?10:0);
            if(split && warmth<12 && a.Loyalty>60 && a.Rival==null)
            {
                a.Rival=b.Id; a.Grudge=20+town.Danger/4; Arguments++;
            }
            if(warmth>=65 && (a.Friend==null || a.Friend==b.Id))
            {
                if(a.Friend==null) Friendships++;
                a.Friend=b.Id; a.Trust=Math.Min(100,a.Trust+20);
            }
            if(!Eligible(a) || !Eligible(b) || Math.Abs(a.Age-b.Age)>18 || Related(a,b)) return;
            // A divided council gives influential households a reason to negotiate.
            bool alliance=split && a.Influence+b.Influence>=8 && Math.Abs(town.Ballot)<40;
            if(!alliance && warmth<90) return;
            int appeal=alliance?70:85;
            if(a.Rival==b.Id || b.Rival==a.Id || Roll(a.Id,85,100)>=appeal-(split?a.Loyalty/3:0) ||
                Roll(b.Id,86,100)>=appeal-(split?b.Loyalty/3:0))
            { Refusals++; return; }
            a.Betrothed=b.Id; b.Betrothed=a.Id;
            a.Wedding=b.Wedding=Days+21;
            a.Alliance=b.Alliance=alliance;
            Tell(a.Name+" and "+b.Name+" agreed to "+(alliance?"a council alliance":"marry"));
        }

        void Wedding(Citizen a)
        {
            var b=Residents[a.Betrothed];
            a.Betrothed=b.Betrothed=null;
            if(!Eligible(a) || !Eligible(b) || a.Rival==b.Id || b.Rival==a.Id || Related(a,b))
            { a.Alliance=b.Alliance=false; Refusals++; return; }
            a.Partner=b.Id; b.Partner=a.Id; Marriages++;
            Councils[a.Area].Weddings++;
            if(a.Alliance){ Alliances++; Councils[a.Area].Alliances++; }
            // Move dependents with their caregiver. Never split a household by changing only the index.
            var old=Homes[b.Home];
            foreach(var x in old.Where(x=>x==b || (x.Death==0 && x.Age<18 &&
                (x.A==b.Id || x.B==b.Id || x.Guardian==b.Id))).ToList())
            { old.Remove(x); x.Home=a.Home; Homes[a.Home].Add(x); Relocate(x,a.Area); }
            Councils[a.Area].Last=a.Name+" married "+b.Name+(a.Alliance?" across council lines":"");
            Tell(Councils[a.Area].Last);
        }

        void CouncilDay(List<Citizen> area,Council town)
        {
            var voters=area.Where(c=>c.Age>=18 && Free(c)).ToList();
            if(voters.Count==0) return;
            int votes=0,weight=0;
            foreach(var c in voters)
            {
                bool watch=c.Bloc=="Watch";
                if(c.Alliance && c.Partner!=null) watch=town.Danger>=45;
                int power=Politics?c.Influence:1;
                votes+=watch?power:-power; weight+=power;
            }
            town.Ballot=100*votes/weight;
            bool next=Politics && votes>0;
            if(next!=town.Patrol) PolicyChanges++;
            town.Patrol=next; Elections++;
            foreach(var a in voters)
            {
                if(a.Rival!=null)
                {
                    var rival=Residents[a.Rival];
                    bool lose=(a.Bloc=="Watch")!=next;
                    bool mediate=a.Friend!=null && Residents[a.Friend].Death==0 &&
                        (Residents[a.Friend].Bloc==rival.Bloc || Residents[a.Friend].Alliance);
                    a.Grudge=Math.Min(100,a.Grudge+(lose?9:-6)-(mediate?14:0));
                    if(rival.Death!=0 || a.Grudge<=0 || Roll(a.Id,95,100)<(mediate?55:lose?5:18))
                    {
                        if(rival.Death==0) Reconciled++;
                        a.Rival=null; a.Grudge=0; a.Feuding=false;
                    }
                    else if(!a.Feuding && a.Grudge>=65)
                    {
                        a.Feuding=true; Feuds++;
                        Tell(a.Name+" now blames "+rival.Name+" for repeated council losses");
                    }
                }
                if(a.Friend!=null)
                {
                    var friend=Residents[a.Friend];
                    if(friend.Death!=0){ a.Friend=null; a.Trust=0; }
                    else if(Free(friend))
                    {
                        a.Trust=Math.Min(100,a.Trust+5);
                        if(a.Debt>a.Coins && friend.Coins>14 && a.Trust>=40)
                        { friend.Coins-=2; a.Coins+=2; Aid++; }
                    }
                }
                if(Roll(a.Id,81,100)<20)
                {
                    var other=Acquaintance(a,82,voters);
                    if(other!=null && other.Age>=18) Speak(a,other,town);
                }
            }
        }
    }
    public sealed partial class World
    {
        int DiscussPolicy(Person p,Person q)
        {
            if(EstateRegion==null || !EstateRegion.Politics || EstateRegion.Days==0 ||
                !EstateRegion.Councils.TryGetValue("C01",out var council) ||
                Roll(100,p,"council"+q.Id)>=30) return 0;
            bool first=p.Careful+council.Danger>p.Generous+35;
            bool second=q.Careful+council.Danger>q.Generous+35;
            bool agree=first==second;
            string issue=council.Patrol?"extra patrols":"healer funding";
            Note(p.First+" and "+q.First+(agree?" agreed about ":" disagreed about ")+issue);
            Tally(agree?"political agreement":"political disagreement");
            return agree?-15:20;
        }
    }
}
