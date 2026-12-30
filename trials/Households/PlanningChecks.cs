using System;
using System.Linq;
using Aldermere.Town;

static class PlanningChecks
{
    static void Expect(bool ok,string why)
    {
        if(!ok) throw new Exception(why);
    }

    static Region Scenario(bool respond)
    {
        var r=EstateChecks.New();
        r.PublicWorks=respond;
        r.Treasury=2000;
        var area=r.Areas.OrderByDescending(x=>x.Value.Count(c=>c.Job=="farmer")).First().Key;
        r.Flood(area,30);
        return r;
    }

    public static void Run()
    {
        var slow=new Citizen{Intelligence=20};
        var sharp=new Citizen{Intelligence=90};
        int low=0,high=0;
        for(int noise=-70;noise<=70;noise++)
        {
            low+=Math.Abs(Region.Estimate(slow,100,noise)-100);
            high+=Math.Abs(Region.Estimate(sharp,100,noise)-100);
        }
        Expect(high<low,"reasoning");
        Console.WriteLine($"Mean error in 141 estimates of 100 plots. Intelligence 20 {low/141.0:F2}, intelligence 90 {high/141.0:F2}");
        var active=Scenario(true);
        var passive=Scenario(false);
        long money=active.Money();
        var plan=active.Plans.First();
        active.Step();
        Expect(plan.Reporter!=null && plan.Elder==null && plan.Steward==null,"no instant news");
        active.Step();
        Expect(plan.Elder!=null && plan.Steward==null,"elder");
        active.Step();
        Expect(plan.Steward!=null && plan.Accepted==0,"offer precedes work");
        for(int i=3;i<90;i++) active.Step();
        for(int i=0;i<90;i++) passive.Step();
        Console.WriteLine($"{plan.Area} lost {plan.Lost} reported {plan.Observed} estimated {plan.Forecast} ordered {plan.Ordered} hired {plan.Accepted} restored {plan.Repaired} spent {plan.Spent} net food delta {active.Harvest-passive.Harvest}");
        Expect(active.Money()==money && plan.Repaired>0 && active.Harvest>passive.Harvest,"repair");
        Expect(passive.Plans.First().Repaired==0,"passive control");
        var r=EstateChecks.New();
        var makers=new[]{"smith","guard","warden"}.Select(job=>r.List.First(c=>c.Job==job && c.Age>=20 && c.Age<60 && !c.Adventurer)).ToArray();
        foreach(var maker in makers)
        {
            maker.Mastery=100; maker.Intelligence=98; maker.Coins=30; maker.Debt=0;
        }
        long cash=r.Money();
        Expect(!r.BeginWork(makers[0],"Blade"),"rare components");
        r.StarIron=3; r.Crystal=2;
        Expect(r.BeginWork(makers[0],"Blade") && r.BeginWork(makers[1],"Footwork") &&
            r.BeginWork(makers[2],"Spell") && !r.BeginWork(makers[1],"Footwork"),"one project per master");
        for(int i=0;i<60;i++) r.Step();
        Expect(r.Works.Select(x=>x.Kind).Distinct().Count()==3 && r.Money()==cash,"works and money");
        foreach(var w in r.Works) Console.WriteLine($"{w.Title} {w.Kind} day {w.Day} quality {w.Quality} students {w.Students}");
        var blade=r.Works.Single(w=>w.Kind=="Blade" && w.Creator==makers[0].Id);
        Expect(r.Works.Where(w=>w.Kind!="Blade" && makers.Any(m=>m.Id==w.Creator)).All(w=>w.Students>0),"students");
        var owner=makers[0];
        Expect(owner.Kin.Count>0 || owner.Partner!=null,"smith has heirs");
        r.Die(owner,"work accident");
        Expect(blade.Creator==owner.Id && blade.Holder!=null && blade.Holder!=owner.Id &&
            r.Residents[blade.Holder].Scouting+r.Residents[blade.Holder].Defence>=blade.Strength,"blade succession");
        Expect(r.Money()==cash,"inheritance balance");
        for(int i=90;i<365;i++) active.Step();
        Console.WriteLine($"Natural projects {active.Trials} finished {active.Works.Count} failed {active.Failures}");
    }
}
