using System;
using System.Linq;
using Aldermere.Town;

static class EstateChecks
{
    public static Region New(int seed=1459)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(AppContext.BaseDirectory,"Town"),seed); return r;
    }
    public static void Decade(int seed,int years=10)
    {
        var r=New(seed);
        long cash=r.Money(), food=r.List.Sum(c=>(long)c.Food);
        int initial=r.List.Count, births=0, deaths=0;
        Console.WriteLine("seed,year,births,deaths,living,pregnant,city_living,reserve,cumulative_hunger_deaths,producers,first_empty_day,extinction_day,careers,family_careers,admissions,hires,inheritances,migrants,imports,forest_trips,scholarships,noble_admissions,tuition_received");
        int empty=0, extinct=0;
        for(int year=1;year<=years;year++)
        {
            for(int day=0;day<365;day++)
            {
                r.Step();
                if(empty==0 && r.Surplus==0) empty=r.Days;
                if(extinct==0 && r.List.Count==r.Deaths) extinct=r.Days;
            }
            if(r.Surplus!=r.Reserve+r.Markets.Values.Sum(m=>m.Stored)) throw new Exception("stock mismatch");
            VerifyRegion(r);
            int alive=r.List.Count(c=>c.Death==0);
            if(initial!=16000 || alive!=initial+r.Births-r.Deaths || r.Money()!=cash ||
                food+r.Opening+r.Imports+r.Harvest!=r.Spoiled+r.Surplus+r.Consumed+r.List.Sum(c=>(long)c.Food))
                throw new Exception($"Annual audit failed for seed {seed}, year {year}");
            int pregnant=r.List.Count(c=>c.Death==0 && c.Due>0);
            int city=r.Areas["C01"].Count(c=>c.Death==0);
            int producers=r.List.Count(c=>c.Death==0 && c.Age>=18 && c.Age<70 && (c.Job=="farmer" || c.Job=="herder"));
            r.Causes.TryGetValue("hunger",out int hunger);
            Console.WriteLine($"{seed},{year},{r.Births-births},{r.Deaths-deaths},{alive},{pregnant},{city},{r.Surplus},{hunger},{producers},{empty},{extinct},{r.Careers},{r.FamilyCareers},{r.Enrolled},{r.Retrained},{r.Inherited},{r.Migrants},{r.Imports},{r.ForestTrips},{r.Scholarships},{r.NobleAdmissions},{r.SchoolFund+r.SchoolCosts}");
            births=r.Births;
            deaths=r.Deaths;
        }
    }

    public static void Bench(int seed=1459)
    {
        var r=New(seed);
        long cash=r.Money(), food=r.List.Sum(c=>c.Food);
        int start=r.List.Count;
        var t=System.Diagnostics.Stopwatch.StartNew();
        for(int i=1;i<=365;i++)
        {
            r.Step();
            if(i!=8 && i!=30 && i!=365) continue;
            t.Stop();
            if(r.Surplus!=r.Reserve+r.Markets.Values.Sum(m=>m.Stored)) throw new Exception("stock mismatch");
            VerifyRegion(r);
            int alive=r.List.Count(c=>c.Death==0);
            if(start!=16000 || r.Money()!=cash || food+r.Opening+r.Imports+r.Harvest!=r.Spoiled+r.Surplus+r.Consumed+r.List.Sum(c=>(long)c.Food)
                || alive!=start+r.Births-r.Deaths) throw new Exception("regional audit");
            Console.WriteLine($"{i} days {t.ElapsedMilliseconds} ms alive {alive} births {r.Births} deaths {r.Deaths} reserve {r.Surplus} robberies {r.Robberies} reports {r.Reports} sentences {r.Sentences} aid {r.Aid}");
            if(i==365) Console.WriteLine($"Seed {seed} weddings {r.Marriages} alliances {r.Alliances} feuds {r.Feuds} trips {r.Trips} investigations {r.Cases.Count} convictions {r.Convictions} orphans {r.Orphans} placed {r.Placed} "+string.Join(" ",r.Causes));
            if(i==365)
            {
                var city=r.Councils["C01"];
                Console.WriteLine($"Aldermere deaths {city.Deaths} weddings {city.Weddings} political {city.Alliances} trips {city.Trips} "+string.Join(" ",r.Areas["C01"].Where(c=>c.Death!=0).GroupBy(c=>c.Cause).Select(g=>g.Key+" "+g.Count())));
            }
            t.Start();
        }
    }

    static void VerifyRegion(Region r)
    {
        if(r.SchoolFund+r.SchoolCosts!=r.List.Sum(x=>(long)x.PaidFee)) throw new Exception("tuition audit");
        if(r.Councils.Values.Sum(c=>c.Deaths)!=r.Deaths || r.Councils.Values.Sum(c=>c.Weddings)!=r.Marriages) throw new Exception("council ledger");
        if(r.Causes.Values.Sum()!=r.Deaths || r.Cases.Count(x=>x.Killing)!=r.List.Count(x=>x.Cause=="homicide"))
            throw new Exception("unexplained deaths");
        foreach(var x in r.List)
        {
            if(r.Homes[x.Home].Count(c=>c==x)!=1 || x.Coins<0 || x.Food<0) throw new Exception("household");
            if(x.Partner!=null)
            {
                var p=r.Residents[x.Partner];
                if(p.Partner!=x.Id || p.Death!=0 || x.Death!=0 || p.Home!=x.Home)
                    throw new Exception("marriage");
            }
            if(x.Cause=="expedition" && x.Expeditions<1) throw new Exception("phantom expedition");
        }
    }

    static void Shortage()
    {
        var r=New();
        // Start with empty warehouses and no food in hand. Disable imports for day one.
        foreach(var m in r.Markets.Values) m.Stored=0;
        r.Surplus=r.Reserve=0;
        foreach(var c in r.List) c.Food=0;
        r.ForeignStock=0;
        r.Step();
        if(r.ForestTrips==0 || r.Foraged<=0 || r.Imports!=0 || !r.Causes.ContainsKey("forest encounter")) throw new Exception("foraging");
        int forestLosses=r.Causes["forest encounter"];
        r.Treasury+=3000;
        long cash=r.Money();
        r.ForeignStock=20000;
        r.Step();
        if(r.Imports<=0 || r.ForeignStock+r.Imports!=20000 || r.Money()!=cash ||
            r.Harvest+r.Imports!=r.Consumed+r.Surplus+r.Spoiled+r.List.Sum(x=>(long)x.Food))
            throw new Exception("emergency trade");
        Console.WriteLine($"Shortage test {r.ForestTrips} forest trips, {r.Foraged} portions gathered, {forestLosses} forest deaths on day one, {r.Imports} imported");
    }

    static void Succession()
    {
        var r=New();
        var owner=r.List.First(x=>x.Job=="farmer" && x.Kin.Count>0 && x.Age<65);
        var heir=r.Residents[owner.Kin[0]];
        heir.Training=60;
        heir.Trade=owner.Job;
        heir.Age=17;
        heir.Birthday=1;
        r.Die(owner,"work accident");
        r.Step();
        if(heir.Plot==0 || heir.Job!="farmer" || heir.Age!=18) throw new Exception("farm succession");
        var child=r.List.First(x=>x.Age>=10 && x.Age<=14 && x.A!=null && r.Residents.ContainsKey(x.A)
            && r.Residents[x.A].Death==0 && r.Residents[x.A].Partner==x.B);
        var parent=r.Residents[child.A];
        parent.Savings=World.Tuition;
        long cash=r.Money();
        for(int i=0;i<29;i++) r.Step();
        if(r.Money()!=cash || r.SchoolFund+r.SchoolCosts!=r.List.Sum(x=>(long)x.PaidFee) || r.Enrolled==0 ||
            r.RefusedFees==0 || parent.Savings>=World.Tuition) throw new Exception("academy savings");
    }

    static void Investigation()
    {
        var r=New();
        var g=r.List.First(c=>c.Job=="guard");
        var a=r.Areas[g.Area].Where(c=>c.Age>=20 && c!=g && c.Job!="guard" && !c.Adventurer).Take(4).ToArray();
        r.Homicide(a[0],a[1],"feud",g);
        r.Homicide(a[2],a[3],"feud",null);
        r.Step(); r.Step();
        if(a[0].Jail!=0) throw new Exception("premature sentence");
        r.Step();
        if(a[0].Jail<=r.Days || a[2].Jail!=0 || r.Cases[1].Closed!=0) throw new Exception("evidence");
        VerifyRegion(r);
    }

    public static void Compare()
    {
        foreach(int seed in new[]{1459,17,83})
        {
            var normal=New(seed);
            var quiet=New(seed);
            quiet.Monsters=false;
            var neutral=New(seed);
            neutral.Politics=false;
            foreach(var r in new[]{normal,quiet,neutral})
            {
                long money=r.Money();
                for(int day=0;day<365;day++) r.Step();
                VerifyRegion(r);
                if(r.Money()!=money) throw new Exception("cash");
            }
            if(quiet.Causes.ContainsKey("monster") || quiet.Causes.ContainsKey("expedition") ||
                neutral.Alliances!=0 || neutral.Feuds!=0 || normal.Trips==0 || normal.Feuds==0)
                throw new Exception("control");
            Console.WriteLine($"Seed {seed} deaths {normal.Deaths}, monsters off {quiet.Deaths}, weddings {normal.Marriages}, alliances {normal.Alliances}, feuds {normal.Feuds}, reconciled {normal.Reconciled}, ordinary policy weddings {neutral.Marriages}");
        }
    }

    public static void Run()
    {
        Succession();
        Shortage();
        var overflow=New();
        const int extra=12000000;
        overflow.Markets["C01"].Stored+=extra;
        overflow.Surplus+=extra;
        long personal=overflow.List.Sum(c=>(long)c.Food);
        overflow.Step();
        if(overflow.Surplus>190L*overflow.List.Count || overflow.Spoiled<=0 ||
            overflow.Opening+extra+overflow.Harvest+personal!=overflow.Surplus+overflow.Spoiled+
            overflow.Consumed+overflow.List.Sum(c=>(long)c.Food)) throw new Exception("stranded surplus");
        Investigation();
        var r=New();
        var p=r.List.First(x=>x.Partner!=null && x.Age<45);
        long cash=r.Money();
        p.Due=1; p.Birthday=1; int age=p.Age;
        r.Step();
        if(r.Births!=1 || p.Age!=age+1 || !p.Kin.Contains("born-1")) throw new Exception("birth");
        r.Die(p); r.Die(p);
        if(r.Money()!=cash || p.Coins!=0 || r.Residents["born-1"].Coins==0) throw new Exception("inheritance");
        var g=r.List.First(x=>x.Job=="guard" && x.Death==0);
        var pool=r.Areas[g.Area].Where(x=>x.Age>=18 && x.Death==0 && x!=g).ToList();
        var a=pool.First(x=>r.Roll(x.Id,33,100)<75);
        var v=pool.First(x=>x!=a);
        a.Bandit=true;
        int before=v.Coins, cases=r.Sentences;
        r.Road(a,v,g);
        if(v.Coins!=before || r.Sentences!=cases+1 || r.Money()!=cash || a.Jail<=r.Days) throw new Exception("restitution");
        Console.WriteLine("Estate checks passed");
    }
}
