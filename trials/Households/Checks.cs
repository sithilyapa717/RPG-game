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

    public static void Run()
    {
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



