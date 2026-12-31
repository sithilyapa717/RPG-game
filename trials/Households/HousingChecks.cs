using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;

static class HousingChecks
{
    static string Root=>AppContext.BaseDirectory;
    static void Check(bool ok,string what) { if(!ok) throw new Exception(what); }

    // Houses without a map, so the money and building rules can be tried on their own.
    public static Region Synthetic(int seed)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),seed); if(r.Houses.Count>0) return r;
        var plots=new List<House>(); string[] kinds={"Cottage","HouseA","HouseB","HouseC","HouseD","HouseE","HouseF","StoneCottage"};
        foreach(var a in r.Areas)
        {
            int homes=a.Value.Select(c=>c.Home).Distinct().Count(), n=a.Key=="C01"?310:a.Key[0]=='T'?homes*6/10:homes;
            for(int i=0;i<n;i++) plots.Add(new House{Area=a.Key,Site="house:"+i,Style=kinds[i%kinds.Length]+(1+i%3),Standing=true});
            for(int i=0;i<Math.Max(1,n/9);i++) plots.Add(new House{Area=a.Key,Site="lot:"+i});
        }
        r.OpenHousing(plots,r.Areas.Keys.Where(k=>k!="C01").ToDictionary(k=>k,k=>"C01")); return r;
    }
    public static void Verify(Region r)
    {
        foreach(var home in r.Homes) if(home.Value.Any(c=>c.Death==0) && r.HouseOf(home.Key)==null) throw new Exception("no roof for "+home.Key+" day "+r.Days);
        Check(r.BuildingFund==r.Houses.Values.Sum(h=>(long)h.Escrow),"money held for builders");
        foreach(var h in r.Houses.Values)
        {
            Check(h.Condition>=0 && h.Condition<=100,"condition"); Check((h.Task!="")==(h.Client!=null),"client");
            foreach(var id in h.Crew) Check(r.Residents[id].WorkSite==h.Site,"crew at work");
            Check(h.Escrow>=0,"escrow");
        }
        foreach(var a in r.Addresses) { var h=r.Houses[a.Value]; Check(h.Standing || h.Task!="" || !r.Homes[a.Key].Any(c=>c.Death==0),"address without a house "+a.Key+" "+h.Id+" "+h.Task); Check(r.Homes[a.Key].Where(c=>c.Death==0).All(c=>c.Area==h.Area),"lives in the wrong place"); }
    }
    public static void Run(int seed,int years)
    {
        var r=Synthetic(seed); long money=r.Money(); int spare=r.List.Where(c=>c.Age>=18).Sum(c=>c.Coins+c.Savings); var clock=System.Diagnostics.Stopwatch.StartNew(); Verify(r);
        Console.WriteLine($"seed {seed}: {r.Houses.Count} plots, {r.Houses.Values.Count(h=>h.Standing)} houses, {r.Addresses.Count} families, {r.List.Count(c=>c.Job=="woodworker")} builders");
        for(int d=0;d<years*365;d++)
        {
            r.Step(); Check(r.Money()==money,"coins day "+d); if(d%10==0) Verify(r);
            if((d+1)%365==0) { var st=r.Houses.Values.Where(h=>h.Standing).ToList(); Console.WriteLine($"  year {(d+1)/365}: built {r.HousesBuilt} cleared {r.HousesCleared} repaired {r.HousesRepaired} extended {r.HousesExtended} sold {r.HousesSold} lost {r.HousesLost} new families {r.NewHouseholds} | busy {r.Houses.Values.Count(h=>h.Task!="")} empty {st.Count(h=>h.Owner==null)} condition {st.Average(h=>h.Condition):0} lodging {r.Lodging.Count} timber {r.Yards.Values.Sum(y=>y.Timber)} stone {r.Yards.Values.Sum(y=>y.Stone)} | alive {r.List.Count-r.Deaths} hungry {r.Causes.GetValueOrDefault("hunger")} purse {r.List.Where(c=>c.Death==0&&c.Age>=18).Average(c=>c.Coins+c.Savings):0.0}"); }
        }
        Verify(r); Console.WriteLine($"  {clock.ElapsedMilliseconds} ms. "+string.Join(" | ",r.HousingNews.Skip(Math.Max(0,r.HousingNews.Count-5))));
    }

    // Saves in the middle of building work, then lets the saved and the unsaved world go on side by side. Both must stay the same to the last coin.
    public static void Saving(int seed,int before,int after)
    {
        string root=System.IO.Path.Combine(Root,"Town"), file=System.IO.Path.Combine(System.IO.Path.GetTempPath(),"aldermere-housing-"+Environment.ProcessId+".save");
        var a=new LandSession(root,seed); a.Town.AdvanceHomes(before*World.Day+617);
        try
        {
            a.Save(file); var b=LandSession.Load(file); int busy=a.Town.EstateRegion.Houses.Values.Count(h=>h.Task!=""); Check(busy>0,"nothing was being built when saving");
            Check(State(a.Town)==State(b.Town),"a loaded world differs at once");
            for(int d=0;d<after;d++) { a.Town.AdvanceHomes(World.Day); b.Town.AdvanceHomes(World.Day); Check(State(a.Town)==State(b.Town),"the saved world went its own way on day "+(d+1)); }
            Verify(b.Town.EstateRegion); Console.WriteLine($"seed {seed}: saved on day {before} with {busy} building jobs, identical for {after} more days, {new System.IO.FileInfo(file).Length/1024} KB");
        }
        finally { System.IO.File.Delete(file); }
    }
    static string State(World w)
    {
        var r=w.EstateRegion; var b=new System.Text.StringBuilder().Append(w.Now).Append(' ').Append(r.Money()).Append(' ').Append(r.HousesBuilt).Append(' ').Append(r.BuildingFund);
        foreach(var h in r.Houses.Values) b.Append('|').Append(h.Id).Append(h.Style).Append(h.Stage).Append(h.Task).Append(h.Done).Append(h.Condition).Append(h.Owner).Append(h.Escrow).Append(string.Join(",",h.Crew));
        foreach(var c in r.List) b.Append(c.Coins).Append(c.WorkSite).Append(c.Death); foreach(var a in r.Addresses) b.Append(a.Key).Append(a.Value); foreach(var p in w.People) b.Append(p.At).Append(p.Full); return b.ToString();
    }
}
