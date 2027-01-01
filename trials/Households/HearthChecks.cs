using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;

/// Firewood and doorsteps: every billet that burns was fetched, split and stacked by somebody, every clean step was swept, and nothing of it stands in anybody's way.
static class HearthChecks
{
    static void Check(bool ok,string what) { Console.WriteLine((ok?"ok  ":"BAD ")+what); if(!ok) Environment.ExitCode=1; }
    static long Billets(Region r)=>r.Wood.Values.Sum(w=>(long)w.Stack+w.Loose+16L*w.Logs);
    public static void Days(int days,int from=0,int sick=0)
    {
        var plans=LivesChecks.Plans(); Routine.Cores=6; var r=LivesChecks.Fresh(1459); for(int i=0;i<from;i++) r.Step(); long cash=r.Money(); var ill=r.Homes.Where(h=>h.Value.Any(c=>c.Death==0)).Select(h=>h.Key).Where((_,i)=>sick>0&&i%sick==0).ToList(); var lives=new Lives(r,plans); var cold=new Dictionary<string,int>(); int longest=0; string who=null; var dirty=new List<double>();
        for(int d=0;d<days;d++)
        {
            foreach(var h in r.Homes) if(h.Value.Any(c=>c.Death==0) && r.HouseOf(h.Key)!=null) { var w=r.WoodOf(h.Key); int n=w.Stack==0?cold.GetValueOrDefault(h.Key)+1:0; cold[h.Key]=n; if(n>longest) { longest=n; who=h.Key; } }
            int chopped=r.Chopped,brought=r.Carried,burned=r.Burned,cool=r.Cold,swept=r.Brushed; lives.Until(1439,true); var level=r.Houses.Values.Where(x=>x.Standing).Select(x=>(double)r.Dust(x.Area,x.Site)).ToList(); dirty.Add(level.Average());
            Console.WriteLine($"day {r.Days}: logs split {r.Chopped-chopped}, bundles brought {r.Carried-brought}, steps swept {r.Brushed-swept}, homes without wood {r.Homes.Count(h=>h.Value.Any(c=>c.Death==0)&&r.HouseOf(h.Key)!=null&&r.WoodOf(h.Key).Stack==0)}, whole logs lying {r.Wood.Values.Sum(w=>w.Logs)}, loose {r.Wood.Values.Count(w=>w.Loose>0)}, stacked {r.Wood.Values.Average(w=>w.Stack):0.0} most {r.Wood.Values.Max(w=>w.Stack)}, dust {level.Average():0.00}, dirtiest tenth {level.OrderBy(x=>x).ElementAt(level.Count*9/10):0.00}, full {level.Count(x=>x>=1)}, logs at stores {r.Yards.Values.Sum(y=>y.Logs)}");
            lives.Finish(); r.Step(); foreach(var h in ill) foreach(var c in r.Homes[h]) c.Health=Math.Min(c.Health,45); lives.Dawn(); if(d>2) Check(r.Cold-cool<r.Homes.Count/50,$"{r.Cold-cool} of {r.Homes.Count} homes went short of wood, {r.Burned-burned} billets burned");
        }
        if(sick>0) Check(r.Carried>0,$"{r.Carried} bundles brought to {ill.Count} homes where nobody is well");
        Check(longest<5,$"longest without wood {longest} days ({who})"); Check(r.Money()==cash,"no coin came or went"); Check(r.Wood.Values.All(w=>w.Stack>=0&&w.Logs>=0&&w.Loose>=0),"no pile below nothing"); Check(r.Wood.Values.Max(w=>w.Stack)<90,"no pile grows without end");
        Console.WriteLine(LivesChecks.Tell(r)); r.Everyday?.Close();
    }
    /// Is every place where somebody chops, stacks, washes or sweeps free, and does nobody's way lead through a woodpile?
    public static void Ways(string area,int day)
    {
        var r=LivesChecks.Fresh(1459); var plan=LivesChecks.Plans().First(p=>p.Area==area); var town=new Routine(plan,r); int none=0,homes=0,blocked=0,near=0,through=0,stops=0,seen=0; var boxes=new List<(float E,float N,float Hx,float Hz,TownPlan.Site S,string What)>();
        foreach(var s in plan.Sites.Values.Where(s=>s.Role=="home" && House.Sizes.ContainsKey(House.Kind(s.Model))))
        {
            homes++; if(s.WoodSide==0) { none++; continue; } float wood=Frontage.Wood(s),block=Frontage.Block(s),rack=Frontage.Rack(s); float Gap(float x,float half)=>Math.Abs(x-s.DoorX)-half; if(Gap(wood,.5f)<.85f || Gap(block,.2f)<.75f || Gap(rack,.93f)<.85f || Math.Abs(rack-block)<1.1f || Math.Abs(rack)+.93f>s.Hx+.05f) { near++; if(near<9) Console.WriteLine($"  tight: {s.Id} {s.Model} door {s.DoorX} wood {wood:0.00} block {block:0.00} rack {rack:0.00} half {s.Hx}"); }
            foreach(var (x,z,what) in new[]{(wood,1.12f,"stack"),(block,1.12f,"block")}) { var p=s.At(x,s.Hz+z); if(!town.Streets.Map.Clear(p.E,p.N)) { blocked++; if(blocked<9) Console.WriteLine($"  blocked {what} at {s.Id} {s.Model} {p.E:0.0},{p.N:0.0}"); } }
            foreach(float side in new[]{-1f,1f}) { var p=town.Sweeping(s,side); if(!town.Streets.Map.Clear(p.E,p.N)) { blocked++; Console.WriteLine($"  no room to sweep at {s.Id} {s.Model}"); } }
            void Put(float x,float z,float hx,float hz,string what) { var p=s.At(x,s.Hz+z); boxes.Add((p.E,p.N,hx,hz,s,what)); } Put(wood,.38f,.5f,.19f,"stack"); Put(block,.4f,.18f,.18f,"block");
        }
        var grid=new Dictionary<(int,int),List<int>>(); for(int i=0;i<boxes.Count;i++) { var k=((int)Math.Floor(boxes[i].E/4),(int)Math.Floor(boxes[i].N/4)); for(int a=-1;a<=1;a++) for(int b=-1;b<=1;b++) { var q=(k.Item1+a,k.Item2+b); if(!grid.TryGetValue(q,out var l)) grid[q]=l=new List<int>(); l.Add(i); } }
        int out_=0; var tell=new Dictionary<string,int>(); foreach(var c in town.People) for(float t=0;t<1440;t+=.5f)
        {
            var s=town.See(c,day,t); if(s.Indoors) continue; seen++; if(!grid.TryGetValue(((int)Math.Floor(s.E/4),(int)Math.Floor(s.N/4)),out var l)) continue;
            foreach(int i in l) { var b=boxes[i]; float de=s.E-b.E,dn=s.N-b.N,x=Math.Abs(de*b.S.FaceN-dn*b.S.FaceE),z=Math.Abs(de*b.S.FaceE+dn*b.S.FaceN); if(x<b.Hx+.1f && z<b.Hz+.1f) { if(out_++%12==0) Console.WriteLine($"    {c.Id} {s.Doing} moving {s.Moving} at {b.S.Id} door {b.S.DoorX} side {b.S.WoodSide} {b.What}: {de*b.S.FaceN-dn*b.S.FaceE:0.00} {de*b.S.FaceE+dn*b.S.FaceN:0.00} spot site {s.Site?.Id} t {t}"); if(s.Moving) through++; else stops++; string k=(s.Moving?"walking ":"")+s.Doing+" @"+b.What; tell[k]=tell.GetValueOrDefault(k)+1; } }
        }
        Console.WriteLine($"  unreachable {town.Streets.Unreachable}, no free place {town.FullStops}"); foreach(var k in tell.OrderByDescending(x=>x.Value).Take(8)) Console.WriteLine($"  {k.Key} x{k.Value}");
        Check(near==0,$"{area}: {homes} homes, {none} without room for a woodpile, {near} with too little room at the door or between wood and washing"); Check(blocked==0,$"{blocked} places to chop, stack or sweep that are not free"); Check(through+stops==0,$"{seen} moments outdoors of {town.People.Count} people, {through} walking through wood, {stops} standing in it");
    }
    /// A game saved before there was any firewood goes on, and everybody finds wood at the door.
    public static void Old(string file)
    {
        var s=LandSession.Load(file); s.Waits=true; s.Wake(LivesChecks.Plans()); var r=s.Town.EstateRegion; int day=r.Days,live=r.List.Count(c=>c.Death==0); s.AdvanceSeconds(1500*60.0); Check(r.Days>day,"an old save goes on"); Check(r.Wood.Count>3000 && r.Wood.Values.All(w=>w.Stack>0),$"{r.Wood.Count} homes have wood"); Check(r.List.Count(c=>c.Death==0)>live-20,"nobody died of it"); Check(r.Steps.Count>500,$"{r.Steps.Count} steps swept");
        string again=file+".again"; s.Save(again); var t=LandSession.Load(again); Check(t.Town.EstateRegion.Wood.Count==r.Wood.Count && t.Town.EstateRegion.Steps.Count==r.Steps.Count,"saved and loaded once more with all its wood"); System.IO.File.Delete(again);
    }
}
