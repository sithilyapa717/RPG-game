using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using Aldermere.Town;
using Path=System.IO.Path;

// What does it cost to work out a whole day on foot for every resident of the estate?
static class LivesProbe
{
    public static void Plan(int cores)
    {
        string root=AppContext.BaseDirectory; Routine.Cores=cores; long before=GC.GetTotalMemory(true); var clock=Stopwatch.StartNew();
        var r=new Region(); r.Init(Path.Combine(root,"Town"),1459); Console.WriteLine($"region {clock.ElapsedMilliseconds} ms, {r.List.Count} people"); clock.Restart();
        var plans=TownPlan.LoadEstate(Path.Combine(root,"Estate")); plans["C01"]=TownPlan.Load(Path.Combine(root,"Town")); foreach(var p in plans.Values) if(!p.Measured) p.Measure();
        Console.WriteLine($"maps {clock.ElapsedMilliseconds} ms, {(GC.GetTotalMemory(true)-before)/1e6:0} MB"); clock.Restart();
        var towns=new List<(Routine t,double set,double day)>(); foreach(var p in plans.Values)
        {
            var c=Stopwatch.StartNew(); var t=new Routine(p,r); double set=c.Elapsed.TotalMilliseconds; c.Restart(); foreach(var x in t.People) t.For(x,1); towns.Add((t,set,c.Elapsed.TotalMilliseconds));
        }
        Console.WriteLine($"cores {cores}: day 1 for {towns.Sum(x=>x.t.People.Count)} people in {clock.ElapsedMilliseconds} ms (set up {towns.Sum(x=>x.set):0}, plan {towns.Sum(x=>x.day):0}); memory {(GC.GetTotalMemory(true)-before)/1e6:0} MB, stops {towns.Sum(x=>x.t.People.Sum(p=>x.t.For(p,1).Stops.Count))}");
        foreach(var x in towns.OrderByDescending(x=>x.set+x.day).Take(6)) Console.WriteLine($"  {x.t.Plan.Area} {x.t.People.Count} people: set up {x.set:0}, plan {x.day:0}");
        clock.Restart(); foreach(var x in towns) { x.t.Refresh(); } double again=clock.ElapsedMilliseconds; clock.Restart(); foreach(var x in towns) foreach(var p in x.t.People) x.t.For(p,2); Console.WriteLine($"day 2: refresh {again} ms, plan {clock.ElapsedMilliseconds} ms");
    }
}
