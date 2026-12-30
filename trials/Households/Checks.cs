using System;
using System.IO;
using System.Linq;
using Aldermere.Town;

static class Checks
{
    static void Require(bool ok,string label)
    {
        if(!ok) throw new Exception(label);
    }

    static void LastMeal(int care,int full,bool give)
    {
        var w=Program.New();
        var p=w.ById["C01-0001-2"];
        var l=w.Lives[p.Id];
        l.Care=care;
        w.Open(World.Shelf(p),"meal",0);
        w.Open(p.Id,"meal",1);
        w.Open(p.Box,"meal",0);
        w.Open(p.Id,"provision",0);
        w.Open(p.Box,"provision",0);
        p.Full=full;
        l.Children[0].Full=5;
        l.Children[0].EarlyMinutes=0;
        w.AdvanceHomes(17);
        var action=w.Decisions.First(d=>d.Who==p).Chosen;
        var choice=action.Verb;
        if(choice=="make") Require(action.Recipe.Outputs.Any(x=>x.Key=="meal" || x.Key=="provision"),"produce food");
        Console.WriteLine($"Care {care} fullness {full} chose {choice}, gifts {l.Sacrifices}");
        Require(choice==(give?"bringhome":full<15?"eat":"make"),"last meal choice");
        Require(give ? l.Sacrifices==1 && l.Children[0].Meals==1 : l.Sacrifices==0 && (full<15?p.Meals==1:l.Children[0].Meals==0),"last meal outcome");
        w.Audit();
    }

    static void VerifyReplay(World w)
    {
        var file=System.IO.Path.GetTempFileName();
        try
        {
            w.AdvanceHomes(777);
            w.Save(file);
            var copy=World.Load(file);
            copy.AdvanceHomes(720);
            w.AdvanceHomes(200);
            w.AdvanceHomes(520);
            w.Save(file);
            var expected=File.ReadAllBytes(file);
            copy.Save(file);
            Require(expected.SequenceEqual(File.ReadAllBytes(file)),"save replay");
        }
        finally { File.Delete(file); File.Delete(file+".new"); }
    }

    static void CareChecks()
    {
        var w=Program.New();
        w.EnableSchools();
        w.MissingTurners();
        VerifyReplay(w);
        var siblings=w.Children.Where(c=>c.Missing).ToList();
        var cadel=w.ById["C01-0001-2"];
        Require(siblings.Count==2 && siblings.All(c=>c.Guardian==cadel && c.Parents.Count==2 &&
            c.Parents.All(p=>!w.People.Contains(p)) && c.Home==cadel.Household),"safe sibling placement");
        Require(w.Count("shelf:C01-0003","meal")==0,"pantry moved");
        w.AdvanceHomes(2*World.Day-w.Now-1);
        int worry=siblings[0].Distress;
        Require(siblings.All(c=>c.Missing && !c.Bereaved),"no early news");
        w.AdvanceHomes(1);
        Require(siblings.All(c=>c.Bereaved && !c.Missing) && siblings[0].Distress>worry,"news causes grief");
        int grief=siblings[0].Distress;
        w.AdvanceHomes(2*World.Day);
        Require(siblings.All(c=>c.Trust[cadel.Id]>20 && c.Meals>0 && c.Distress<grief),"care builds trust");
        w.Audit();

        var alone=Program.New();
        alone.EnableSchools();
        alone.MissingTurners();
        var kids=alone.Children.Where(c=>c.Missing).ToList();
        foreach(var p in alone.People)
            foreach(var parent in kids[0].Parents) p.Toward(parent).Trust=30;
        alone.AdvanceHomes(2*World.Day);
        Require(kids.All(c=>c.Guardian==null && c.HungryTicks>0),"no invented rescuer");
        kids.Single(c=>c.Age>=6).Trust["C01-0001-2"]=32;
        alone.AdvanceHomes(World.Day);
        Require(kids.Any(c=>c.Memories.Any(m=>m.Event=="Asked for shelter")) && kids.All(c=>c.Guardian!=null),"trusted neighbour can intervene later");
        alone.Audit();
        Console.WriteLine("Guardianship checks passed.");
    }

    static void SchoolChecks()
    {
        var w=Program.New();
        w.EnableSchools();
        w.FundTestCohort();
        var walter=w.Children.Single(c=>c.Name=="Walter Weaver");
        var parent=walter.Parents.Single();
        w.AdvanceHomes(1);
        Require(walter.Campus=="Sword" && w.Children.Any(c=>c.Campus=="Mere"),"both tracks");
        var boarders=w.Children.Where(c=>c.Campus!="").ToList();
        Require(World.Colleges.Sum(s=>w.Count(s,World.Copper))==boarders.Count*World.Tuition,"fees");
        w.AdvanceHomes(World.TermDays*World.Day-2);
        foreach(var c in boarders)
        {
            Require(c.Campus==c.Preference && c.BoardMeals==c.Meals && c.Meals>0 && c.SharedMeals==0,"term residence");
            Require(c.Lessons+c.Skipped==12+c.Invitations && c.Intelligence==20+c.Lessons,"study");
            Require((c.Campus=="Sword"?c.Sword:c.Magic)==2*c.Lessons,"specialty");
        }
        Require(boarders.Any(c=>c.Skipped>0),"skipping");
        w.AdvanceHomes(1);
        Require(boarders.All(c=>c.Campus=="" && c.Returns==1),"vacation");
        w.AdvanceHomes(2*World.Day-1);
        Require(boarders.All(c=>c.Campus=="" && c.Meals>c.BoardMeals),"home food");
        w.Audit();

        var poor=Program.New();
        poor.EnableSchools();
        Require(World.Tuition==1200,"boarding price");
        poor.AdvanceHomes(5*World.Day);
        Require(poor.Children.All(c=>c.Terms==0) && poor.Children.Any(c=>c.Practice>0),"ordinary household route");
        Require(poor.Children.Single(c=>c.Id==walter.Id).Terms==0,"unaffordable");
        var saved=Program.New();
        saved.EnableSchools();
        string purse="tuition:"+parent.Id;
        saved.Open(purse,World.Copper,World.Tuition);
        saved.AdvanceHomes(World.Cycle*World.Day);
        var returning=saved.Children.Single(c=>c.Id==walter.Id);
        Require(returning.Terms==2 && saved.Count(purse,World.Copper)==0 &&
            saved.Count("Sword",World.Copper)==World.Tuition,"saved tuition paid once");
        saved.Audit();
        var empty=Program.New();
        empty.EnableSchools();
        empty.FundTestCohort();
        empty.Open("Sword","meal",0);
        empty.AdvanceHomes(1);
        Require(empty.Count("Sword",World.Copper)==0,"no boarding without food");
        Console.WriteLine("Academy checks passed.");
    }

    public static void Run()
    {
        var folder=System.IO.Path.Combine(AppContext.BaseDirectory,"Town");
        var integrated=new World(folder,1459);
        integrated.StartEstate(folder,1459);
        var receiver=integrated.People.First();
        integrated.Stop=receiver.At;
        integrated.Meet(receiver,true);
        if(integrated.Count("traveller","meal")!=5 || integrated.EstateRegion.List.Count!=15976) throw new Exception("traveller");
        var seller=integrated.ById["C01-0007-2"];
        seller.At=seller.Usual;
        seller.Full=100;
        integrated.Stop=seller.At;
        integrated.BuyMeal();
        integrated.Audit();
        if(integrated.Count("traveller","meal")!=6 || integrated.Count("traveller",World.Copper)>=20) throw new Exception("purchase");
        VerifyReplay(integrated);
        if(integrated.EstateRegion.Days!=1) throw new Exception("clock");
        CareChecks();
        SchoolChecks();
        var open=Program.New();
        open.EnableSchools();
        open.CourtScenario();
        open.NoblePressure=open.RoyalOrder=false;
        var court=Program.New();
        court.EnableSchools();
        court.CourtScenario();
        foreach(var city in new[]{open,court})
        {
            city.AdvanceHomes(World.TermDays*World.Day);
            city.Audit();
            var ward=city.Children.Single(c=>c.Noble);
            Console.WriteLine($"Ward invited {ward.Invitations} rank {ward.LastRank}, displaced {city.Displacements}");
            Require(city.Children.Sum(c=>c.Invitations)==6,"one tutor");
        }
        Require(court.Displacements>0 && court.Children.Single(c=>c.Noble).Invitations>open.Children.Single(c=>c.Noble).Invitations,"patrons matter");
        Require(court.Children.Single(c=>c.Noble).LastRank>1 && court.Children.Any(c=>!c.Noble && c.LastRank==1),"open victory");
        var trial=Program.New();
        var parent=trial.ById["C01-0001-2"];
        var life=trial.Lives[parent.Id];
        parent.Full=100;
        parent.Rest=500;
        int LeisureScore(int comfort)
        {
            life.Comfort=comfort;
            return trial.FamilyChoices(parent).Single(o=>o.Verb=="leisure").Score;
        }
        Require(LeisureScore(95)>LeisureScore(10),"comfort matters");
        parent.Full=5;
        Require(!trial.FamilyChoices(parent).Any(o=>o.Verb=="leisure"),"hunger interrupts leisure");
        trial.Open(World.Shelf(parent),"meal",0);
        foreach(var child in life.Children) child.Full=0;
        parent.Until=120;
        parent.Doing=new Option{Verb="wait"};
        trial.AdvanceHomes(60);
        Require(life.Children.All(c=>c.Meals==0 && c.Health<100),"no free food while caregiver unavailable");
        LastMeal(95,35,true);
        LastMeal(45,35,false);
        LastMeal(95,5,false);
        var w=Program.New();
        Require(w.Children.Select(c=>c.Id).Distinct().Count()==12 && w.Children.Count==12,"roster");
        Require(w.Children.Count(c=>c.Parents.Count==2)==4,"joint care");
        VerifyReplay(w);
        var campus=Program.New();
        campus.EnableSchools();
        VerifyReplay(campus);
        w.AdvanceHomes(8*World.Day-w.Now);

        w.Audit();
        int left=w.Children.GroupBy(c=>c.Home).Sum(g=>w.Portions(g.First().Parents.First()));
        int supplied=w.Lives.Values.Sum(l=>l.Supplied);
        int eaten=w.Children.Sum(c=>c.Meals);
        int shared=w.Lives.Values.Sum(l=>l.Shared);
        Require(24+supplied==left+eaten+shared,"food accounting");
        Require(w.Children.All(c=>c.Meals>0 && c.HungryTicks==0),"feeding");
        Require(w.Lives.Values.All(l=>l.Breaks>0 && (l.Children.Count==0 || l.Visits>0)),"family and leisure");
        Console.WriteLine($"8 days. Opening 24, supplied {supplied}, children ate {eaten}, adults took {shared}, left {left}, shared tables {w.Children.Sum(c=>c.SharedMeals)}");
        Console.WriteLine("All checks passed.");
    }
}
