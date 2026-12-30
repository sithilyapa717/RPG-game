using Aldermere.Town;
using System;
using System.Linq;
using System.IO;

static class LandChecks
{
    static void Require(bool ok,string what) { if(!ok) throw new Exception(what); }
    public static void Run()
    {
        Require(new RidePlan(54000).Hours==9 && new RidePlan(54001).Hours>19,"night boundary");
        Require(new RidePlan(108000).Hours==28,"second boundary");
        foreach(int length in new[]{50,25650,54001,101440,350000})
        {
            var ride=new RidePlan(length);
            double last=0;
            for(int i=0;i<=1000;i++)
            {
                double h=ride.Sample(i*.01,out var m,out var rest);
                Require(m>=last && m<=length && (i==1000 || m<length),"progress");
                if(rest>0) Require(m%54000==0,"rest distance");
                last=m;
            }
            Require(last==length && ride.Sample(13,out _,out _)==ride.Hours,"arrival");
        }
        Console.WriteLine("Ride timings passed");
        var folder=System.IO.Path.Combine(AppContext.BaseDirectory,"Town");
        var sim=new LandSession(folder,1459){X=53.5f};
        var direct=new LandSession(folder,1459);
        var route=new RidePlan(101440);
        long previous=0;
        for(int i=1;i<=601;i++)
        {
            long us=(long)Math.Round(route.Sample(i/60d,out _,out _)*3600000000);
            sim.AdvanceMicros(us-previous);
            previous=us;
        }
        direct.AdvanceSeconds(route.Hours*3600);
        Require(sim.Town.Now==1614 && sim.Town.EstateRegion.Days==1 && sim.Town.Log.SequenceEqual(direct.Town.Log)
            && sim.Second==direct.Second && sim.Town.EstateRegion.News.SequenceEqual(direct.Town.EstateRegion.News),"shared clock");
        var file=System.IO.Path.GetTempFileName();
        try
        {
            sim.Save(file);
            sim=LandSession.Load(file);
            Require(sim.X==53.5f && sim.Second==direct.Second,"location and fraction");
            sim.AdvanceSeconds(86400); direct.AdvanceSeconds(86400);
            Require(sim.Town.Log.SequenceEqual(direct.Town.Log) && sim.Town.EstateRegion.Surplus==direct.Town.EstateRegion.Surplus,"save continuity");
        }
        finally { File.Delete(file); }
        Console.WriteLine("Estate clock and save passed");
        var data=File.ReadLines(System.IO.Path.Combine(AppContext.BaseDirectory,"LandPaths.txt")).Select(l=>l.Split(',')).ToArray();
        var places=data.Where(a=>a[0]=="place").Select(a=>a[1]).ToHashSet();
        var roads=data.Where(a=>a[0]=="road").ToDictionary(a=>a[1]);
        foreach(var id in places)
        {
            string at=id;
            for(int i=0;at!="C01";i++) { Require(i<places.Count,"cycle"); at=roads[at][2]; }
        }
        var region=sim.Town.EstateRegion;
        Console.WriteLine($"{places.Count} places, {roads.Count} roads. Unmapped markets: {string.Join(",",region.Markets.Keys.Except(places).Take(10))}");
        Require(region.Markets.Keys.All(places.Contains),"market map");
        float RoadLength(string[] row)
        {
            var points=row[4].Split(' ').Select(p=>p.Split(':').Select(v=>float.Parse(v,System.Globalization.CultureInfo.InvariantCulture)).ToArray()).ToArray();
            float length=0;
            for(int i=1;i<points.Length;i++)
            {
                float x=points[i][0]-points[i-1][0], z=points[i][2]-points[i-1][2];
                length+=MathF.Sqrt(x*x+z*z);
            }
            return length;
        }
        var lengths=roads.ToDictionary(pair=>pair.Key,pair=>RoadLength(pair.Value));
        var destinations=data.Where(a=>a[0]=="place" && (a[4]=="city" || a[4]=="town" || a[4]=="village")).Select(a=>a[1]).ToList();
        float longest=0; string pairName="";
        int tested=0;
        foreach(var start in places)
        {
            var up=new System.Collections.Generic.Dictionary<string,float>{{start,0}};
            for(string id=start;id!="C01";id=roads[id][2]) up[roads[id][2]]=up[id]+lengths[id];
            foreach(var end in destinations.Where(d=>d!=start))
            {
                string junction=end; float distance=0;
                while(!up.ContainsKey(junction)) { distance+=lengths[junction]; junction=roads[junction][2]; }
                distance+=up[junction];
                var ride=new RidePlan(distance);
                Require(ride.Sample(10,out var final,out _)==ride.Hours && final==distance,"mapped trip");
                if(distance>longest) { longest=distance; pairName=start+" to "+end; }
                tested++;
            }
        }
        float metres=lengths["V03"];
        Require(roads["V03"][2]=="C01" && metres>25000 && metres<26000,"Millbrook road");
        var open=new LandSession(folder,1459); var closed=new LandSession(folder,1459);
        open.Connect(metres); closed.Connect(metres); closed.ClosedUntil=1440;
        var r=open.Town.EstateRegion; long money=r.Money(), food=r.Surplus;
        open.AdvanceSeconds(14400); closed.AdvanceSeconds(14400);
        Require(open.Cargo==55 && closed.Cargo==0 && r.Money()==money && !r.Available(r.Residents[open.Driver]),"paid and away");
        Require(food==r.Reserve+r.Markets.Values.Sum(m=>m.Stored)+open.Cargo,"freight inventory");
        try {open.Save(file); open=LandSession.Load(file);} finally {File.Delete(file);}
        r=open.Town.EstateRegion;
        open.AdvanceSeconds(open.TripMinutes*60-1);
        Require(open.Cargo==55 && !r.Available(r.Residents[open.Driver]),"in transit");
        open.AdvanceSeconds(1); closed.AdvanceSeconds(open.TripMinutes*60);
        long delta=r.Markets["C01"].Stored-closed.Town.EstateRegion.Markets["C01"].Stored;
        Require(delta==55 && open.Delivered==55 && open.Returning && closed.Held==1,"real delivery");
        Console.WriteLine($"{metres:F1} m, {open.TripMinutes} min, city difference {delta}. {open.Dispatch}");
        open.AdvanceSeconds(86400*5);
        Require(open.Trips>=2 && r.Surplus==r.Reserve+r.Markets.Values.Sum(m=>m.Stored)+open.Cargo,"repeat trips and conservation");
        // Stress fixture only. Empty all other granaries and household pantries.
        int Hungry(bool blocked)
        {
            var stress=new LandSession(folder,1459);
            stress.Connect(metres);
            if(blocked) stress.ClosedUntil=1440;
            var estate=stress.Town.EstateRegion;
            foreach(var market in estate.Markets.Values) market.Stored=0;
            estate.Reserve=estate.ForeignStock=0;
            estate.Surplus=estate.Markets["V03"].Stored=20000;
            foreach(var person in estate.List) person.Food=0;
            stress.AdvanceSeconds(86400);
            return estate.Areas["C01"].Count(c=>c.Hunger>0);
        }
        int missing=Hungry(true), supplied=Hungry(false);
        Console.WriteLine($"Emergency trial. Hungry in city, road held {missing}, open {supplied}.");
        Require(missing>supplied,"households actually eat the cargo");
        var wet=new LandSession(folder,1459);
        wet.Connect(metres); wet.Town.EstateRegion.Flood("V03",1);
        var flood=wet.Town.EstateRegion.Floods["V03"];
        Require(!wet.DrainField("C01") && flood.Lost==1,"location check");
        wet.AdvanceSeconds(14400);
        Require(wet.Held==1 && wet.Cargo==0 && wet.DrainField("V03") && wet.Town.Now==480,"four hours of field work");
        wet.AdvanceSeconds(20*3600);
        Require(wet.Cargo==55 && !wet.DrainField("V03"),"trade resumed");
        Console.WriteLine("Flood halted freight; local intervention restored next departure.");
        long combined=wet.Purse+wet.Town.EstateRegion.Money();
        wet.Carry("C01"); Require(wet.Pack==0,"cannot collect at destination");
        wet.Carry("V03"); wet.Carry("V03");
        Require(wet.Pack==12,"single consignment");
        wet.AdvanceSeconds(86400);
        var linked=wet.Town.EstateRegion;
        Require(linked.Surplus==linked.Markets.Values.Sum(m=>m.Stored)+linked.Reserve+wet.Cargo+wet.Pack,"pack counted overnight");
        wet.Carry("C01"); wet.Carry("C01");
        Require(wet.Purse==21 && wet.HandDelivered==12 && wet.Pack==0 && combined==wet.Purse+linked.Money(),"single payment across ledgers");
        Console.WriteLine("Player delivery paid once and conserved money and food.");
        var far=new RidePlan(longest);
        var timer=System.Diagnostics.Stopwatch.StartNew();
        long prev=0;
        for(int frame=1;frame<=600;frame++)
        {
            long total=(long)Math.Round(far.Sample(frame/60d,out _,out _)*3600000000);
            wet.AdvanceMicros(total-prev); prev=total;
        }
        timer.Stop();
        Console.WriteLine($"{tested} itinerary checks. Longest {pairName} {longest/1000:F2} km, {far.Hours:F2} hours. Simulation only {timer.ElapsedMilliseconds} ms.");
        Console.WriteLine($"Day six: {open.Trips} deliveries, {open.Delivered} rations");
    }
}
