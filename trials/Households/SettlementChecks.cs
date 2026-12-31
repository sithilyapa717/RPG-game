using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Town;

// Every settlement outside the city: is the plan sound, and can the people really live a day in it?
static class SettlementChecks
{
    static string Root=>AppContext.BaseDirectory;
    static readonly List<string> faults=new List<string>();
    static void Check(bool ok,string what) { if(!ok) faults.Add(what); }
    static bool Overlap(TownPlan.Site a,TownPlan.Site b)
    {
        float de=b.E-a.E,dn=b.N-a.N; if(de*de+dn*dn>900 && Math.Sqrt(de*de+dn*dn)>a.Hx+a.Hz+b.Hx+b.Hz) return false;
        float cc=Math.Abs(a.FaceE*b.FaceE+a.FaceN*b.FaceN), ss=Math.Abs(a.FaceE*b.FaceN-a.FaceN*b.FaceE);
        bool Apart(TownPlan.Site p,TownPlan.Site q) => Math.Abs(de*p.FaceN-dn*p.FaceE)>p.Hx+q.Hx*cc+q.Hz*ss-.05f || Math.Abs(de*p.FaceE+dn*p.FaceN)>p.Hz+q.Hx*ss+q.Hz*cc-.05f;
        return !Apart(a,b) && !Apart(b,a);
    }
    public static void Run(int part=0,int parts=1)
    {
        var plans=TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate")); var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459);
        Check(plans.Count==199,"199 places"); int people=0,outside=0,walking=0,jumps=0,full=0; var clock=System.Diagnostics.Stopwatch.StartNew(); var seen=new SortedDictionary<string,int>();
        foreach(var plan in plans.Values.OrderBy(p=>p.Area,StringComparer.Ordinal).Where((p,i)=>i%parts==part))
        {
            string at=plan.Area; plan.Measure(); var sites=plan.Sites.Values.ToList(); Check(sites.Any(s=>s.Role=="home"),at+" no homes"); if(sites.All(s=>s.Role!="home")) continue;
            Check(sites.Any(s=>s.Role=="lot"),at+" no free plot"); Check(sites.Any(s=>s.Role=="field"),at+" no farmland"); Check(sites.Any(s=>s.Role=="well"),at+" no well");
            for(int i=0;i<sites.Count;i++) for(int j=i+1;j<sites.Count;j++) if(Overlap(sites[i],sites[j])) Check(false,at+" "+sites[i].Id+" overlaps "+sites[j].Id);
            var first=plan.Nodes.Values.First(); foreach(var n in plan.Nodes.Values) if(plan.Distance(first.Id,n.Id)>9000) { Check(false,at+" street "+n.Id+" cut off"); break; }
            foreach(var s in sites) if(s.Model!="Pier" && s.Model!="FishWeir") { if(plan.NearWater(s.E,s.N,0)) Check(false,at+" "+s.Id+" in the river"); }
            var town=new Routine(plan,r); people+=town.People.Count; Check(town.People.Count==r.Areas[at].Count,at+" people");
            Check(town.People.All(c=>plan.Sites.ContainsKey(town.Home(c).Id)),at+" addresses");
            var last=new Dictionary<string,Routine.Sight>();
            for(float m=0;m<1000;m+=1)
                foreach(var c in town.People)
                {
                    var s=town.See(c,1,m); if(last.TryGetValue(c.Id,out var o) && TownPlan.Gap(o.E,o.N,s.E,s.N)>World.MetresPerMinute*1.45f) jumps++; last[c.Id]=s;
                    if(m==200) { if(!s.Indoors) outside++; if(s.Moving) walking++; string d=s.Doing.Replace("on the way: ",""); seen.TryGetValue(d,out int n); seen[d]=n+1; }
                }
            full+=town.FullStops;
        }
        Console.WriteLine($"part {part}: {people} people, 09:20 {outside} outside, {walking} walking, jumps {jumps}, full {full}, {clock.ElapsedMilliseconds} ms"); if(part==0) Console.WriteLine(string.Join(", ",seen.OrderByDescending(x=>x.Value).Take(34).Select(x=>x.Key+" "+x.Value)));
        if(jumps>0) faults.Add("jumps"); if(faults.Count>0) { Console.WriteLine(faults.Count+" faults: "+string.Join("; ",faults.Take(12))); Environment.ExitCode=1; }
    }
}
