using System;
using System.Linq;
using System.IO;
using Aldermere.Town;

static class NetworkChecks
{
    static void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
    static readonly string Root=AppContext.BaseDirectory;
    static EstateRoad Edge(string[] row)
    {
        var pts=row[4].Split(' ').Select(p=>p.Split(':').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray();
        float length=0;
        for(int i=1;i<pts.Length;i++)
        {
            float x=pts[i][0]-pts[i-1][0], z=pts[i][2]-pts[i-1][2];
            length+=MathF.Sqrt(x*x+z*z);
        }
        return new EstateRoad{From=row[1],To=row[2],Metres=length};
    }
    static readonly EstateRoad[] Roads=File.ReadLines(System.IO.Path.Combine(Root,"LandPaths.txt"))
        .Select(l=>l.Split(',')).Where(a=>a[0]=="road").Select(Edge).ToArray();
    static LandSession New(int seed=1459)
    {
        var s=new LandSession(System.IO.Path.Combine(Root,"Town"),seed);
        s.MapEstate(Roads);
        return s;
    }
    public static void Years(int seed,int years) => LandSession.Study(System.IO.Path.Combine(Root,"Town"),Roads,seed,years);
    // Prints where every resident of the walkable town is at one moment, for looking at on a map.
    public static void Street()
    {
        var s=New(); s.AdvanceSeconds(10800);
        var town=new Routine(TownPlan.Load(System.IO.Path.Combine(Root,"Town")),s.Town.EstateRegion);
        Console.WriteLine("id,east,north,indoors,walking,doing");
        foreach(var p in town.People)
        {
            var at=town.See(p,s.Town.Now/1440,s.Town.Now%1440);
            Console.WriteLine(FormattableString.Invariant($"{p.Id},{at.E:0.0},{at.N:0.0},{at.Indoors},{at.Moving},{at.Doing}"));
        }
    }
    // Minutes run from 06:00, when the estate's own day begins.
    // Everyone in the streets has one address, sleeps there, can take safe shortcuts and never jumps from place to place.
    static void Town(LandSession s)
    {
        var plan=TownPlan.Load(System.IO.Path.Combine(Root,"Town")); var region=s.Town.EstateRegion;
        var town=new Routine(plan,region); var again=new Routine(TownPlan.Load(System.IO.Path.Combine(Root,"Town")),region);
        int abroad=0, day=s.Town.Now/1440, outside=0, walking=0; double longest=0;
        Check(town.People.Count>800 && town.People.Select(c=>c.Id).Distinct().Count()==town.People.Count,"town residents");
        Check(town.People.GroupBy(c=>c.Home).All(g=>g.Select(town.Home).Distinct().Count()==1),"one address per household");
        foreach(var c in town.People)
        {
            var home=town.Home(c); var night=town.See(c,day,0); var late=town.See(c,day,1439);
            if(!(night.Indoors && night.Site==home && late.Indoors && late.Site==home)) { abroad++; if(abroad<9) Console.WriteLine($"  away at night {c.Id} {c.Job} {c.Age}: 06:00 {night.Site?.Id} {night.Doing} {night.Indoors}, 05:59 {late.Site?.Id} {late.Doing} {late.Indoors}"); }
            var last=night;
            for(int m=2;m<1440;m+=2)
            {
                var at=town.See(c,day,m); var same=again.See(c,day,m);
                Check(at.E==same.E && at.N==same.N && at.Doing==same.Doing,"same day every time "+c.Id);
                double moved=TownPlan.Gap(last.E,last.N,at.E,at.N); longest=Math.Max(longest,moved);
                last=at;
                if(m==300) { if(!at.Indoors) outside++; if(at.Moving) walking++; }
            }
            foreach(var stop in town.For(c,day).Stops)
                if(stop.Way!=null) for(float d=0;d<stop.Length;d+=4)
                {
                    TownPlan.Sample(stop.Way,d,out var e,out var n,out _,out _);
                    if(OnStreet(plan,e,n) || plan.Sites.Values.Any(p=>TownPlan.Gap(e,n,p.E,p.N)<Math.Sqrt(p.Hx*p.Hx+p.Hz*p.Hz)+12)) continue;
                    if(plan.Walls!=null && plan.Walls.Towers.Any(w=>TownPlan.Gap(e,n,w.Door.E,w.Door.N)<22)) continue; // guards on the way to a tower of the wall
                    // Shortcuts may leave a street, but only on dry land and
                    // within half a shortcut of the original street network.
                    Check(Math.Abs((e+29)*.904f-n*.427f)>28 && OnStreet(plan,e,n,20),
                        $"unsafe shortcut {c.Id} at {e}, {n}");
                }
        }
        Console.WriteLine(FormattableString.Invariant($"Walkable town: {town.People.Count} residents, {outside} outdoors and {walking} walking at 11:00, longest two-minute step {longest:0} m."));
        Check(abroad==0,"home at night "+abroad); Check(outside>150 && walking>30,"visible town"); Check(longest<2*World.MetresPerMinute*1.5,"nobody jumps");
    }
    static bool OnStreet(TownPlan plan,float e,float n,float margin=1)
    {
        foreach(var l in plan.Links)
        {
            float x=l.B.E-l.A.E, z=l.B.N-l.A.N, t=Math.Clamp(((e-l.A.E)*x+(n-l.A.N)*z)/(l.Length*l.Length),0,1);
            if(TownPlan.Gap(e,n,l.A.E+x*t,l.A.N+z*t)<=l.Width/2+margin) return true;
        }
        return false;
    }
    public static void Choices()
    {
        var s=New(); var r=s.Town.EstateRegion;
        var household=r.Homes.Values.First(g=>g.Count(r.Available)>=1 && g.Any(c=>c.Age<6));
        var parent=household.First(r.Available); var kid=household.First(c=>c.Age<6);
        foreach(var other in household.Where(c=>c!=parent && c.Age>=18)) other.Health=30;
        Check(!s.TakeShift(parent,600,5,8) && s.CareRefusals==1,"sole carer");
        parent.Loyalty=90; kid.Hunger=2; kid.Food=0;
        s.AidFamily(parent);
        Check(kid.Food==1 && parent.Food==3,"family sharing");
        var worker=r.List.First(c=>r.Available(c) && !r.Homes[c.Home].Any(p=>p.Age<6));
        worker.Skill=0; worker.Temper=0; worker.Intelligence=95; worker.Debt=0;
        Check(!s.TakeShift(worker,2400,95,1),"danger");
        worker.Debt=worker.Coins+1;
        Check(s.TakeShift(worker,900,41,1) && s.DebtShifts==1,"debt shift");
        Console.WriteLine("Caregiving, risk, debt and family food passed.");
    }
    public static void Reserve()
    {
        var s=New(); var r=s.Town.EstateRegion;
        var m=r.Markets["V03"]; m.Population=r.Areas["V03"].Count; m.Workers=20;
        long start=r.Reserve;
        long n=m.Population*120L+1000-m.Stored; m.Stored+=n; r.Reserve-=n;
        s.CloseRoad("V03",1); s.Restock(); Check(s.Carts.Count==0,"blocked reserve");
        s.AdvanceSeconds(60);
        s.Restock(); var shipment=s.Carts.Single();
        Check(shipment.ToReserve && s.InTransit==220 && r.Reserve==start-n,"grain really in transit");
        s.AdvanceSeconds(shipment.Minutes*60);
        Check(r.Reserve==start-n+220 && r.Surplus==r.Reserve+s.InTransit+r.Markets.Values.Sum(x=>x.Stored),"reserve receipt");
        r.Markets["T01"].Stored+=4000000; r.Surplus+=4000000;
        long protectedStock=r.Reserve;
        s.AdvanceSeconds(86400);
        Check(r.Spoiled>0 && r.Reserve>=protectedStock && r.Surplus==r.Reserve+s.InTransit+r.Markets.Values.Sum(x=>x.Stored),"protected store during glut");
        Console.WriteLine("Reserve shipment arrived, balanced, and protected through spoilage.");
    }
    public static void Opening()
    {
        foreach(int seed in new[]{1459,4703,8821})
        {
            var game=New(seed); var r=game.Town.EstateRegion;
            var pregnancies=r.List.Where(c=>c.Due>0).ToArray();
            Check(pregnancies.All(c=>c.Due<=270 && c.RestUntil==0 && c.OtherParent==c.Partner && r.Residents[c.Partner].Partner==c.Id),"pregnancy");
            Check(pregnancies.Select(c=>c.Partner).Intersect(pregnancies.Select(c=>c.Id)).Count()==0,"no duplicate pairs");
            int due=pregnancies.Min(c=>c.Due);
            game.AdvanceSeconds(due*86400);
            Check(r.Births>0 && r.List.Count==15976+r.Births,"opening births");
            Console.WriteLine($"Seed {seed}: {pregnancies.Length} opening pregnancies, first birth day {due}");
        }
    }
    public static void Season(int days)
    {
        var s=New(); var r=s.Town.EstateRegion;
        long opening=r.Money()+s.Purse;
        int peak=0;
        var timer=System.Diagnostics.Stopwatch.StartNew();
        for(int d=1;d<=days;d++)
        {
            s.AdvanceSeconds(86400);
            int hungry=r.List.Count(c=>c.Death==0 && c.Hunger>0);
            peak=Math.Max(peak,hungry);
            Check(r.Money()+s.Purse==opening && r.Surplus==r.Reserve+r.Markets.Values.Sum(m=>m.Stored)+s.InTransit,"accounting day "+d);
            Check(s.Carts.Count==s.Travelling.Count && s.Carts.All(c=>c.Due>s.Town.Now && c.Load>=0),"cart invariant");
            if(hungry>0 && d%20==0)
                Console.WriteLine(string.Join(" ",r.Areas.OrderByDescending(p=>p.Value.Count(c=>c.Death==0 && c.Hunger>0)).Take(3).Select(p=>$"{p.Key} hungry={p.Value.Count(c=>c.Death==0 && c.Hunger>0)} money={p.Value.Sum(c=>c.Coins)} incoming={s.Carts.Where(c=>c.To==p.Key).Sum(c=>c.Load)}")));
            if(d%20==0 || d==days) Console.WriteLine($"Day {d}: births {r.Births}, deaths {r.Deaths}, hungry {hungry}, peak {peak}, reserve {r.Reserve}, grain {r.Surplus}, deliveries {s.Trips}, raids {s.Raids}, watches {s.Patrols}, aid {s.ReliefRuns}, {timer.ElapsedMilliseconds} ms");
        }
        Console.WriteLine(string.Join(", ",r.List.Where(c=>c.Death>0).GroupBy(c=>c.Cause).Select(g=>g.Key+" "+g.Count())));
    }
    public static void Run()
    {
        var s=New();
        var r=s.Town.EstateRegion;
        var all=r.Areas.Keys.SelectMany(s.Locals).ToArray();
        Console.WriteLine($"{all.Length} people, {all.Select(c=>c.Id).Distinct().Count()} unique, {all.Select(c=>c.Area).Distinct().Count()} locations");
        var roster=File.ReadLines(System.IO.Path.Combine(Root,"Town","Residents.csv")).Skip(1).Select(l=>l.Split(',')).ToDictionary(a=>a[0],a=>a[1]);
        foreach(var c in all.Where(c=>roster[c.Id]!=c.Area || c.X*c.X+c.Z*c.Z>1).Take(14)) Console.WriteLine($"{c.Id} {roster[c.Id]} vs {c.Area} {c.X} {c.Z}");
        Check(all.Length==16000 && all.Select(c=>c.Id).Distinct().Count()==16000 && all.All(c=>roster[c.Id]==c.Area && c.X*c.X+c.Z*c.Z<=1),"roster");
        Town(s);
        s.AdvanceSeconds(6*3600);
        Check(s.Locals("C01").Zip(all.Where(c=>c.Area=="C01"),(a,b)=>a.X!=b.X).Any(x=>x),"day movement");
        var book=r.List.Where(c=>c.Job=="merchant" && r.Available(c)).Take(5).ToList();
        var bid=s.Quote(book,"C01",620,8);
        Check(bid.Offers==5 && bid.Fee==book.Min(c=>s.Quote(new System.Collections.Generic.List<Citizen>{c},"C01",620,8).Fee),"competition");
        bid.Merchant.Jail=5;
        Check(s.Quote(book,"C01",620,8).Merchant!=bid.Merchant && s.Quote(book,"C01",620,0).Merchant==null,"eligibility and budget");
        bid.Merchant.Jail=0;
        foreach(string area in r.Areas.Keys)
            Check(s.PathBetween(area,"T02").SequenceEqual(s.PathBetween("T02",area).AsEnumerable().Reverse()),"route symmetry");
        Console.WriteLine($"Competitive bids {bid.Offers}, winning fee {bid.Fee}.");
        var haul=New();
        var ledger=haul.Town.EstateRegion;
        long opening=ledger.Money();
        haul.AdvanceSeconds(14400);
        Console.WriteLine($"{haul.Contracts} new contracts, {haul.Competing} contested. {haul.InTransit} in transit from {haul.Carts.Select(c=>c.From).Distinct().Count()} suppliers.");
        Check(haul.Competing>5 && haul.Contracts==haul.Carts.Count && haul.Carts.All(c=>!ledger.Available(ledger.Residents[c.Driver])),"drivers busy");
        Check(ledger.Money()==opening && ledger.Surplus==ledger.Reserve+ledger.Markets.Values.Sum(m=>m.Stored)+haul.InTransit,"departure accounting");
        Check(ledger.Areas.Keys.Sum(id=>haul.Locals(id).Count())+haul.Travelling.Count==16000,"map identities");
        int first=haul.Carts.Min(c=>c.Due);
        haul.AdvanceSeconds((first-haul.Town.Now)*60-1);
        Check(haul.Delivered==0,"early arrival");
        haul.AdvanceSeconds(1);
        Check(haul.Delivered>0,"on-time arrival");
        var file=System.IO.Path.GetTempFileName();
        try
        {
            haul.Save(file);
            var copy=LandSession.Load(file);
            haul.AdvanceSeconds(86400*2); copy.AdvanceSeconds(86400*2);
            Check(haul.Delivered==copy.Delivered && haul.Bulletin.SequenceEqual(copy.Bulletin) && copy.Travelling.Values.All(c=>copy.Carts.Contains(c)),"freight resume");
            Check(ledger.Surplus==ledger.Reserve+ledger.Markets.Values.Sum(m=>m.Stored)+haul.InTransit && ledger.Money()==opening,"daily accounting");
        }
        finally {File.Delete(file);}
        Console.WriteLine($"Delivered {haul.Delivered}, {haul.Trips} arrivals. Save replay passed.");
        LandSession Shock(bool aid)
        {
            var session=New(); session.ReliefEnabled=aid;
            var estate=session.Town.EstateRegion;
            estate.Reserve+=estate.Markets["V03"].Stored;
            estate.Markets["V03"].Stored=0;
            foreach(var c in estate.Areas["V03"]) {estate.Treasury+=c.Coins;c.Coins=0;c.Food=0;}
            Check(estate.LocalPrice("V03")>estate.LocalPrice("C01"),"scarcity price");
            session.AdvanceSeconds(14400);
            return session;
        }
        var helped=Shock(true); var isolated=Shock(false);
        Check(helped.ReliefRuns>0 && helped.Town.EstateRegion.Markets["V03"].Stored==0,"no instant relief");
        helped.AdvanceSeconds(72000); isolated.AdvanceSeconds(72000);
        int Hunger(LandSession game)=>game.Town.EstateRegion.Areas["V03"].Count(c=>c.Hunger>0);
        Console.WriteLine($"Millbrook shortage, no relief {Hunger(isolated)} hungry vs {Hunger(helped)} with {helped.ReliefRuns} relief runs.");
        Check(Hunger(isolated)>Hunger(helped),"relief mattered");
        var blocked=New(); blocked.CloseRoad("V03",1440);
        blocked.AdvanceSeconds(14400);
        Check(!blocked.Carts.Any(c=>c.Legs.Contains("V03")) && s.Carts.Any(c=>c.Legs.Contains("V03")),"closure at dispatch");
        var testCart=blocked.Carts.First();
        int due=testCart.Due;
        blocked.CloseRoad(testCart.Legs.First(),due);
        Check(testCart.Due>due && blocked.Delayed>0,"in-flight delay");
        var risky=New(); var rr=risky.Town.EstateRegion;
        risky.AdvanceSeconds(14400);
        // Select a reproducible high-risk crossing and make a distressed local available there.
        var chosen=risky.Carts.OrderBy(c=>c.Due).SelectMany(c=>c.Legs.Select(edge=>new {c,edge})).First(x=>
            new Region{Seed=rr.Seed,Days=x.c.Due/1440}.Roll(x.c.Driver+x.edge,801,1000)<23 && rr.Areas[x.edge].Any(rr.Available));
        risky.AdvanceSeconds((chosen.c.Due-risky.Town.Now)*60-1);
        rr.Councils[chosen.edge].Danger=95; rr.Councils[chosen.edge].Patrol=false;
        var desperate=rr.Areas[chosen.edge].First(rr.Available);
        desperate.Debt=desperate.Coins+10;
        int dueRisk=chosen.c.Due;
        risky.AdvanceSeconds(1);
        Check(risky.Raids>0 && chosen.c.Due>dueRisk && !chosen.c.Returning && risky.Stolen>0,"theft and delay");
        Check(rr.Surplus==rr.Markets.Values.Sum(m=>m.Stored)+rr.Reserve+risky.InTransit,"stolen cargo accounted");
        Console.WriteLine(risky.Incidents.Last());
        Check(risky.Patrols+risky.Refusals>0 && desperate.Diary.Count>0,"response to crime");
        var community=New(); var locals=community.Town.EstateRegion;
        var vill=locals.Areas["V03"];
        var kid=vill.First(c=>c.Age<16);
        kid.Food=0; kid.Hunger=2;
        locals.Reserve+=locals.Markets["V03"].Stored; locals.Markets["V03"].Stored=0;
        locals.Flood("V03",30);
        var before=vill.Sum(c=>c.Food);
        community.AdvanceSeconds(14400);
        Check(community.Blocked("V03") && community.Shared+community.FamilyGifts==1 && kid.Food==1 && before==vill.Sum(c=>c.Food),"neighbour action");
        Console.WriteLine(kid.Diary.Last());
        Check(!community.Carts.Any(c=>c.Legs.Contains("V03")) && community.Carts.Any(c=>c.To=="V03" && c.From!="C01"),"tributary trade survives main-road flood");
        community.AdvanceSeconds(86400*2);
        Console.WriteLine($"After flood, relief={community.ReliefRuns} grain={locals.Markets["V03"].Stored} en route={community.Carts.Where(c=>c.To=="V03").Sum(c=>c.Load)}");
        Check(!community.Blocked("V03") && locals.Markets["V03"].Stored>410*7 && community.ReliefRuns==0,"recovered through local trade");
        var trial=LandSession.FloodTrial(System.IO.Path.Combine(Root,"Town"),Roads);
        int initial=Hunger(trial);
        trial.AdvanceSeconds(3600);
        Check(initial>0 && trial.Shared+trial.FamilyGifts>0 && trial.Blocked("V03"),"trial response");
        trial.AdvanceSeconds(86400);
        Console.WriteLine($"Flood trial: children hungry {initial}, neighbour gifts {trial.Shared+trial.FamilyGifts}, next morning hungry {Hunger(trial)}.");
        Check(Hunger(trial)<initial,"trial recovery");
        var sample=new Convoy{Depart=20,Due=120};
        Check(sample.Progress(0,0)==0 && sample.Progress(70,0)==.5f && sample.Progress(120,0)==1,"outbound position");
        sample.Returning=true;
        Check(sample.Progress(10,0)==1 && sample.Progress(120,0)==0,"rest and return position");
        var speed=New(); var once=New();
        var longest=new RidePlan(speed.PathBetween("O07","V07").Sum(k=>speed.Roads[k].Metres));
        long previous=0;
        var clock=System.Diagnostics.Stopwatch.StartNew();
        for(int frame=1; frame<=600; frame++)
        {
            long us=(long)Math.Round(longest.Sample(frame/60d,out _,out _)*3600000000);
            speed.AdvanceMicros(us-previous); previous=us;
        }
        clock.Stop();
        once.AdvanceMicros(previous);
        Check(speed.Delivered==once.Delivered && speed.Incidents.SequenceEqual(once.Incidents) && speed.Bulletin.SequenceEqual(once.Bulletin) &&
            speed.Town.EstateRegion.Surplus==once.Town.EstateRegion.Surplus,"estate ride chunk independence");
        Console.WriteLine($"Mapped journey {longest.Hours:F2} hours in {clock.ElapsedMilliseconds} ms, 600 steps matched single advance.");
        // stages
    }
}
