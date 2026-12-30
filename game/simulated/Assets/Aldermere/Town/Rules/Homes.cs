using System;
using System.IO;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed partial class Child
    {
        public string Id, Name, Home;
        public int Age, Full, Health=100, Meals, HungryTicks, Attention=60, EarlyMinutes, SharedMeals;
        public string Activity="Sleeping";
        public List<Person> Parents = new List<Person>();
    }

    public sealed class Life
    {
        public int Intelligence, Care, Comfort, Health=100, Water=90, Wellbeing=60, NextBreak, LastVisit=-1440;
        public int Supplied, Shared, Breaks, Visits, Sacrifices;
        public string Activity,Occupation;
        public List<Child> Children = new List<Child>();
    }

    // Household extension of the existing neighbourhood. No Unity scene or runtime dependency.
    public sealed partial class World
    {
        public readonly Dictionary<string,Life> Lives=new Dictionary<string,Life>();
        public readonly List<Child> Children=new List<Child>();
        public static string Shelf(Person p) => "shelf:"+p.Household;
        public int Portions(Person p) => Count(Shelf(p),"meal");

        public void SetUpHomes(string folder)
        {
            if(Now!=0 || Lives.Count!=0) throw new InvalidOperationException("Set up homes exactly once at opening");
            foreach(var f in Table.Rows(folder,"priorities"))
            {
                if(!ById.ContainsKey(f[0])) throw new InvalidDataException(f[0]);
                Lives.Add(f[0],new Life{ Intelligence=20+Roll(71,ById[f[0]],"reasoning"),Care=int.Parse(f[1]),Comfort=int.Parse(f[2]),Activity=f[3] });
            }
            if(Lives.Count!=People.Count) throw new InvalidDataException("Missing preference");
            foreach(var f in Table.Rows(folder,"Residents"))
            {
                if(ById.ContainsKey(f[0]) && int.Parse(f[3])>=18)
                {
                    Adults.Add(f[0]);
                    Lives[f[0]].Occupation=f[6];
                }
                if(ById.ContainsKey(f[0]) || int.Parse(f[3])>=18) continue;
                var parents=f.Skip(7).Where(ById.ContainsKey).Select(id=>ById[id])
                    .Where(p=>p.Household==f[2]).Distinct().ToList();
                if(parents.Count==0) continue;
                var c=new Child{Id=f[0],Name=f[4],Home=f[2],Age=int.Parse(f[3]),Parents=parents};
                c.Full=76+Roll(45,parents[0],"breakfast:"+c.Id);
                c.EarlyMinutes=15*Roll(5,parents[0],"morning:"+c.Id);
                c.Activity=c.EarlyMinutes==0?"Home care":"Sleeping";
                Children.Add(c);
                foreach(var parent in parents) c.Trust[parent.Id]=50;
                foreach(var adult in parents) Lives[adult.Id].Children.Add(c);
            }
            foreach(var g in Children.GroupBy(c=>c.Home))
                Open("shelf:"+g.Key,"meal",g.Count()*2); // one declared day of prepared food
            Audit();
        }

        static int Bound(int n) => Math.Min(100,Math.Max(0,n));
        void Needs()
        {
            foreach(var p in People)
            {
                Body(p);
                var l=Lives[p.Id];
                if(Now%60!=0) continue;
                l.Water=Bound(l.Water-(p.Asleep?1:p.Heavy?6:4));
                l.Wellbeing=Bound(l.Wellbeing-(p.Full<30 || p.Rest<100 ? 3:1));
                if(p.Full==0 || l.Water==0 || p.Rest==0) l.Health=Bound(l.Health-3);
                else if(p.Full>=60 && l.Water>=30 && p.Rest>=300) l.Health=Bound(l.Health+1);
            }
            // Hungriest first, with stable IDs for ties. A portion is consumed exactly once.
            foreach(var c in Children.OrderBy(x=>x.Full).ThenBy(x=>x.Id,StringComparer.Ordinal))
            {
                if(c.Died>0) continue;
                if(Now%60==0) c.Attention=Bound(c.Attention-1);
                int wake=360+c.EarlyMinutes,bed=c.Age<7?1170:c.Age<13?1230:1290;
                bool awake=Clock>=wake && Clock<bed;
                c.Activity=!awake?"Sleeping":c.Age<4?"Home care":Clock<540?"Helping at home":
                    Clock<780?"Study":Clock<1020 && c.Age>=13?"Chores":"Playing";
                Supervise(c,awake);
                int appetite=awake?2:1;
                if(c.Activity=="Chores" && Clock%60==0) appetite++;
                c.Full=Math.Max(0,c.Full-appetite);
                if(Schools) Learn(c);
                if((c.Missing || c.Bereaved) && c.Guardian==null && awake && Clock<540)
                    c.Activity=c.Age>=6?"Seeking help":"Waiting for an adult";
                string shelf=c.Campus==""?"shelf:"+c.Home:c.Campus;
                Rescue(c,shelf);
                bool bedtime=Clock==bed-Tick && c.Age<7;
                if(c.Full<=(bedtime?68:55) && awake && Count(shelf,"meal")>0)
                {
                    if(c.Campus!="") c.BoardMeals++;
                    Use(shelf,"meal",1);c.Full+=Food["meal"]; c.Meals++;Tally("dependent meals");
                }
                if(c.Full<20) c.HungryTicks++;
                if(Now%60==0) c.Health=Bound(c.Health+(c.Full==0?-3:c.Full>=60?1:0));
                if(c.Health==0) ChildDeath(c);
            }
        }

        // A parent plans the next day's meals. The partner's in-flight trip counts once.
        int Shortfall(Person p,Life l)
        {
            int incoming=People.Where(q=>q!=p && q.Household==p.Household && q.Doing?.Verb=="bringhome")
                .Sum(q=>q.Doing.Qty);
            int target=l.Children.Count(c=>c.Campus=="")*2;
            if(EstateRegion!=null && target>0)
            {
                // Daily uncertainty in judging how much the household will eat.
                int noise=Roll(81,p,"pantry:"+Today)-40;
                target=Math.Max(1,target+(int)Math.Round(target*noise*(100-l.Intelligence)/10000.0));
            }
            return Math.Max(0,target-Portions(p)-incoming);
        }

        public List<Option> FamilyChoices(Person p)
        {
            Weigh(p); // populates the shared option list, including hunger, work, debts and ambitions
            var l=Lives[p.Id];
            foreach(var o in options)
            {
                if(o.Recipe!=null && o.Recipe.Heavy) o.Score-=(100-l.Health)*3;
                if(o.Verb=="haul" && o.With==null && o.Gear==null)
                    o.Score-=(100-l.Health)+l.Children.Count*p.Careful/4;
            }
            if(l.Water<=44)
            {
                int u=l.Water<15?1000:90+4*(44-l.Water);
                Add(p,"survival","drink at home","water",p.Home,10,u,100,0);
                Add(p,"survival","drink at the public well","water","square",10,u-8,100,0);
            }
            bool awake=Clock>=360 && Clock<1260;
            int reserve=Shortfall(p,l);
            var local=l.Children.Where(c=>c.Campus=="").ToList();
            if(local.Count>0)
            {
                var need=local.OrderBy(c=>c.Full).First();
                bool critical=need.Full<20 && Portions(p)==0;
                int urge=critical?650+l.Care*3:125+l.Care+Math.Max(0,80-need.Full)*3;
                if(reserve>0 && (awake || critical))
                {
                    int own=Spare(p,"meal");
                    bool protect=p.Full<60 && !(critical && l.Care>=90 && p.Full>=15);
                    int take=Math.Min(2,Math.Min(reserve,own-(protect?1:0)));
                    if(take>0)
                    {
                        // Travel to the chest before attempting to leave with its goods.
                        if(Count(p.Id,"meal")<take && p.At!=p.Usual)
                            Add(p,"family","collect food for home","gather",p.Usual,5,urge,100,0);
                        else
                            Add(p,"family","stock the home shelf for "+need.Name,"bringhome",p.Home,12,urge,100,0,null,"meal",take);
                    }
                    else if(p.Full>=30)
                        Get(p,"family","meal",Math.Min(3,reserve+1),urge);
                }
                if(awake && Clock<1170 && Now-l.LastVisit>=Day/2)
                {
                    // Eat together when a parent has food in hand and a child is ready.
                    if(Portions(p)>0 && Count(p.Id,"meal")>0 && Spare(p,"meal")>0 &&
                       need.Full<=85 && need.Activity!="Sleeping" && p.Full<=110)
                        Add(p,"family","share a meal with "+need.Name,"table",p.Home,25,
                            255+l.Care+(110-p.Full)*3,100,0,null,need.Id);
                    var lonely=local.Where(c=>c.Activity!="Sleeping").OrderBy(c=>c.Attention-c.Distress).FirstOrDefault();
                    if(lonely!=null) Add(p,"family","spend time with "+lonely.Name,"visitfamily",p.Home,45,l.Care+Math.Max(0,65-lonely.Attention+lonely.Distress)*3,100,0);
                }
                if(Portions(p)>local.Count && p.Full<40 && Has(p,"meal")==0)
                    Add(p,"hunger","eat from the family shelf","sharedmeal",p.Home,15,640,100,0);
            }
            if(awake && p.Full>=50 && p.Rest>=200 && l.Water>=30 && Now>=l.NextBreak)
            {
                int want=l.Comfort+Math.Max(0,60-l.Wellbeing)*2+(Clock>=1020?40:0);
                Add(p,"comfort",l.Activity,"leisure",p.Home,60,want,100,0);
            }
            // Keep a small buffer for food and the morning levy before discretionary purchases.
            if(reserve>0)
                foreach(var o in options.Where(x=>x.Verb=="acquire" && Has(p,Copper)-p.Dream.Target<3+reserve*Price["meal"])) o.Score-=400;
            return options.OrderByDescending(o=>o.Score).ToList();
        }

        void ChooseForHome(Person p)
        {
            var choices=FamilyChoices(p);var o=choices[0];
            p.Current=new Decision{Minute=Now,Who=p,Chosen=o,Rejected=choices.Skip(1).Take(4).ToList()};
            Decisions.Add(p.Current);
            if(o.Verb=="bringhome" && Count(p.Id,"meal")<o.Qty)
            {
                int n=o.Qty-Count(p.Id,"meal");
                if(p.At!=p.Usual) throw new InvalidOperationException("Remote food");
                Move(p.Box,p.Id,"meal",n);
            }
            Start(p,o);
        }

        void FinishAtHome(Person p)
        {
            var o=p.Doing;
            if(o==null || Now<p.Until) return;
            if(p.Travelling || p.Fetching) {Finish(p);return;}
            var l=Lives[p.Id];
            switch(o.Verb)
            {
                case "water": l.Water=100;break;
                case "gather": break; // next choice is made beside the chest
                case "sharedmeal":
                    if(Portions(p)<=l.Children.Count(c=>c.Campus=="")){Fail(p,o,"reserved");return;}
                    Use(Shelf(p),"meal",1); p.Full=Math.Min(200,p.Full+Food["meal"]);p.Meals++;l.Shared++;break;
                case "bringhome":
                    int n=Math.Min(o.Qty,Math.Min(Count(p.Id,"meal"),Math.Max(0,Spare(p,"meal"))));
                    if(p.At!=p.Home || n==0){Fail(p,o,"no meal");return;}
                    if(p.Full<60 && Has(p,"meal")==n && Has(p,"provision")==0 && Portions(p)==0 && l.Children.Any(c=>c.Campus=="" && c.Full<20))
                    {l.Sacrifices++; Note(p.Name+" gave up the last personal meal for a hungry child.");}
                    Move(p.Id,Shelf(p),"meal",n); l.Supplied+=n;
                    Note(p.Name+" brought home "+n+" meal(s).");break;
                case "table":
                    var child=l.Children.SingleOrDefault(x=>x.Id==o.Item);
                    if(child==null){Fail(p,o,"absent");return;}
                    if(child.Campus!="" || child.Full>85 || child.Activity=="Sleeping" || Portions(p)<1 ||
                       Count(p.Id,"meal")<1 || Spare(p,"meal")<1)
                    {Fail(p,o,"table changed");return;}
                    Use(Shelf(p),"meal",1);
                    Use(p.Id,"meal",1);
                    child.Full+=Food["meal"];child.Meals++;child.SharedMeals++;
                    p.Full=Math.Min(200,p.Full+Food["meal"]);p.Meals++;
                    Tally("dependent meals"); Tally("shared table");
                    Note(p.Name+" ate with "+child.Name+".");
                    goto case "visitfamily";
                case "visitfamily":
                    if(l.Children.All(c=>c.Campus!="" || c.Activity=="Sleeping")){Fail(p,o,"asleep");return;}
                    foreach(var c in l.Children.Where(x=>x.Campus=="" && x.Activity!="Sleeping" && x.Joined<=p.Current.Minute)) { c.Attention=Bound(c.Attention+24); ComfortChild(c,p); }
                    l.LastVisit=Now; l.Visits++; l.Wellbeing=Bound(l.Wellbeing+12);
                    p.Company=Bound(p.Company+18);
                    foreach(var q in People.Where(x=>x!=p && x.Household==p.Household && x.At==p.Home && !x.Travelling && !x.Asleep))
                        q.Toward(p).Shift(0,1);
                    break;
                case "leisure":
                    l.Breaks++;l.Wellbeing=Bound(l.Wellbeing+35);l.NextBreak=Now+Day;break;
                default: Finish(p);return;
            }
            p.Current.Result="done";p.Doing=null;Rest(p);Unpack(p);
        }

        // Same event order as World.Advance, with household options added at decision boundaries.
        public void AdvanceHomes(int minutes)
        {
            if(minutes<0) throw new ArgumentOutOfRangeException(nameof(minutes));
            int end=checked(Now+minutes);
            while(Now<end)
            {
                if(Now==0) { Morning(); if(Schools) SchoolMorning(); }
                Now++;
                if(Clock==360) { EstateRegion?.Step(); ReceiveNews(); Morning(); if(Schools) SchoolMorning(); }
                Visitors();
                if(Now%Tick==0) Needs();
                if(Now%60==0) CareHour();
                if(Schools && Clock==1020) VisitingTeacher();
                if(Schools && Clock==960) TutorialsAtFour();
                foreach(var p in People) FinishAtHome(p);
                if(Now%5==0) foreach(var p in People) if(!p.Travelling && !p.Asleep) Notice(p);
                if(Now%Tick==0) Deadlines();
                for(int i=0;i<People.Count;i++)
                {
                    var p=People[(i+Now)%People.Count];
                    if(p.Doing==null) ChooseForHome(p);
                }
                if(Now%Tick==0) Audit();
            }
        }
    }
}
