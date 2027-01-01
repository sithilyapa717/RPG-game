using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Town;

// Does anybody walk through a stall, a cart or a wall? Follows whole days on foot against the map of everything solid.
static class WalkChecks
{
    static string Root=>AppContext.BaseDirectory;
    public static void Why(string area)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plan=area=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate"))[area]; if(!plan.Measured) plan.Measure();
        var clock=System.Diagnostics.Stopwatch.StartNew(); var town=new Routine(plan,r); var lost=new System.Collections.Concurrent.ConcurrentDictionary<string,int>(); town.Streets.Lost=k=>lost.AddOrUpdate(k,1,(_,n)=>n+1); Console.WriteLine($"{area} set up {clock.ElapsedMilliseconds} ms, {town.People.Count} people"); clock.Restart(); int stops=0; foreach(var c in town.People) stops+=town.For(c,1).Stops.Count;
        Console.WriteLine($"{clock.ElapsedMilliseconds} ms, {stops} stops, unreachable {town.Streets.Unreachable}"); Console.WriteLine(string.Join("; ",lost.OrderByDescending(x=>x.Value).Take(25).Select(x=>x.Key+" x"+x.Value)));
    }
    // A little drawing of what is solid around a door: # solid, + too close to walk, o the doorstep.
    public static void Draw(string area,string site)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plan=area=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate"))[area]; if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r); var s=plan.Sites[site];
        for(float z=6;z>=(s.Model=="Pier"?-s.Hz*2-6:-s.Hz-1);z-=.25f) { var line=new System.Text.StringBuilder(); for(float x=-7;x<=7;x+=.25f) { var p=s.At(x,s.Hz+z); line.Append(Math.Abs(x)<.1f && Math.Abs(z-1.1f)<.13f?'o':town.Streets.Map.Solid(p.E,p.N)?'#':plan.NearWater(p.E,p.N,.6f)&&town.Streets.Map.Clear(p.E,p.N)?'~':town.Streets.Map.Clear(p.E,p.N)?town.Streets.Clear(p.E,p.N,null)?'.':',':'+'); } Console.WriteLine(line); }
        foreach(var q in plan.Sites.Values) if(q!=s && TownPlan.Gap(q.E,q.N,s.E,s.N)<14) Console.WriteLine(q.Id+" "+q.Model+" gap "+TownPlan.Gap(q.E,q.N,s.E,s.N).ToString("0.0"));
    }
    // The same drawing around any point, and every house whose doorstep is not free.
    public static void Around(string area,float e,float n)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plan=area=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate"))[area]; if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r); var map=town.Streets.Map;
        for(float z=9;z>=-9;z-=.25f) { var line=new System.Text.StringBuilder(); for(float x=-14;x<=14;x+=.25f) line.Append(Math.Abs(x)<.1f&&Math.Abs(z)<.1f?'o':map.Solid(e+x,n+z)?'#':plan.NearWater(e+x,n+z,.6f)&&map.Clear(e+x,n+z)?'~':map.Clear(e+x,n+z)?'.':'+'); Console.WriteLine(line); }
        foreach(var q in plan.Sites.Values) if(TownPlan.Gap(q.E,q.N,e,n)<20) Console.WriteLine($"{q.Id} {q.Model} {q.Role} at {q.E-e:0.0},{q.N-n:0.0} turn {q.Turn:0} half {q.Hx} {q.Hz}");
    }
    public static void Doors(string area)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plan=area=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate"))[area]; if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r); int bad=0;
        foreach(var s in plan.Sites.Values) { if(s.Role=="lot"||s.Role=="field"||s.Role=="pasture") continue; int shut=0; for(float z=.7f;z<2.6f;z+=.3f) { var p=s.At(s.DoorX,s.Hz+z); if(!town.Streets.Map.Clear(p.E,p.N)) shut++; } if(shut>0) { bad++; var d=s.At(s.DoorX,s.Hz+1.2f); var near=plan.Sites.Values.Where(q=>q!=s).OrderBy(q=>{float x=(d.E-q.E)*q.FaceN-(d.N-q.N)*q.FaceE,y=(d.E-q.E)*q.FaceE+(d.N-q.N)*q.FaceN;return Math.Max(Math.Abs(x)-q.Hx,Math.Abs(y)-q.Hz);}).First(); Console.WriteLine($"{s.Id} {s.Model} {shut}/7 by {near.Id} {near.Model} at {d.E:0.0},{d.N:0.0}"); } }
        Console.WriteLine($"{bad} blocked doorsteps of {plan.Sites.Count}");
    }
    // Nobody may be in one place and a moment later somewhere else.
    public static void Leaps(string[] areas)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var all=TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate")); if(areas.Length==0) areas=all.Keys.ToArray();
        int n=0,people=0; foreach(var a in areas) { var plan=a=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):all[a]; if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r);
            foreach(var c in town.People) { people++; float e=0,north=0; bool first=true; string was=""; for(double t=0;t<1440;t+=.25) { var s=town.See(c,1,(float)t); if(!first && TownPlan.Gap(s.E,s.N,e,north)>45) { n++; if(n<=12) Console.WriteLine($"{a} {c.Id} {World.Stamp(1440+(int)(t+1440-360)%1440)} {TownPlan.Gap(s.E,s.N,e,north):0.0} m from {e:0.0},{north:0.0} to {s.E:0.0},{s.N:0.0}: {was} > {s.Doing}{(s.Indoors?" in":"")}"); } first=false; e=s.E; north=s.N; was=s.Doing+(s.Indoors?" in":"")+(s.Moving?" moving":""); } } }
        Console.WriteLine((n==0?"ok  ":"BAD ")+$"{people} people in {areas.Length} places, {n} leaps");
    }
    // How lively is every street, hour by hour? Counts who is outside within 35 metres of the middle of each street.
    public static void Streets(string area)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plan=area=="C01"?TownPlan.Load(System.IO.Path.Combine(Root,"Town")):TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate"))[area]; if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r);
        var sum=new Dictionary<TownPlan.Link,int[]>(); foreach(var l in plan.Links) sum[l]=new int[24]; var line=new System.Text.StringBuilder(area+" outside by hour:");
        for(int h=0;h<24;h++) { int n=0; foreach(var c in town.People) { var s=town.See(c,1,h*60+20); if(s.Indoors) continue; n++; foreach(var l in plan.Links) { float x=(l.A.E+l.B.E)/2,z=(l.A.N+l.B.N)/2; if(TownPlan.Gap(s.E,s.N,x,z)<35) sum[l][h]++; } } line.Append(" "+(h+6)%24+"h "+n); }
        Console.WriteLine(line); var quiet=plan.Links.Select(l=>(l,day:sum[l].Skip(2).Take(12).Average())).OrderBy(x=>x.day).ToList(); Console.WriteLine($"{plan.Links.Count} streets; with nobody near for most of the day {quiet.Count(x=>x.day<1)}, under 5 {quiet.Count(x=>x.day<5)}, over 60 {quiet.Count(x=>x.day>60)}");
        foreach(var q in quiet.Take(14)) { float x=(q.l.A.E+q.l.B.E)/2,z=(q.l.A.N+q.l.B.N)/2; Console.WriteLine($"  {q.l.A.Id}-{q.l.B.Id} at {x:0},{z:0} length {q.l.Length:0}: {q.day:0.0} a day hour, homes within 60 m {plan.Sites.Values.Count(s=>s.Role=="home"&&TownPlan.Gap(s.E,s.N,x,z)<60)}"); }
        // Blocks of 60 metres with houses in them, and the people outside there on average between 08:00 and 20:00.
        var blocks=plan.Sites.Values.Where(s=>s.Role=="home").GroupBy(s=>((int)Math.Floor(s.E/60),(int)Math.Floor(s.N/60))).ToDictionary(g=>g.Key,g=>(homes:g.Count(),seen:new List<int>())); for(int h=2;h<=14;h++) { var n=new Dictionary<(int,int),int>(); foreach(var c in town.People) { var s=town.See(c,1,h*60+20); if(s.Indoors) continue; var k=((int)Math.Floor(s.E/60),(int)Math.Floor(s.N/60)); n[k]=n.TryGetValue(k,out int o)?o+1:1; } foreach(var b in blocks) b.Value.seen.Add(n.TryGetValue(b.Key,out int m)?m:0); }
        Console.WriteLine("blocks "+blocks.Count+", people outside per home, quietest first: "+string.Join("; ",blocks.OrderBy(b=>b.Value.seen.Average()/b.Value.homes).Take(9).Select(b=>$"({b.Key.Item1*60},{b.Key.Item2*60}) {b.Value.homes} homes {b.Value.seen.Average():0.0} people, least {b.Value.seen.Min()}")));
        var lived=new HashSet<string>(town.People.Select(c=>town.Home(c).Id)); Console.WriteLine("homes nobody lives in: "+plan.Sites.Values.Count(s=>s.Role=="home"&&!lived.Contains(s.Id))+" of "+plan.Sites.Values.Count(s=>s.Role=="home")+"; workplaces nobody visits: "+string.Join(" ",plan.Sites.Values.Where(s=>s.Role!="home"&&s.Role!="lot"&&!town.People.Any(c=>town.For(c,1).Stops.Any(t=>t.Spot.Site==s))).Select(s=>s.Id)));
    }
    public static void Jobs(string[] areas)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); foreach(var a in areas) { var p=r.Areas[a].Where(c=>c.Death==0).ToList(); Console.WriteLine(a+" "+p.Count+": under 4 "+p.Count(c=>c.Age<4)+", 4-9 "+p.Count(c=>c.Age>=4&&c.Age<10)+", 10-17 "+p.Count(c=>c.Age>=10&&c.Age<18)+", 70+ "+p.Count(c=>c.Age>=70)+" | "+string.Join(", ",p.Where(c=>c.Age>=18).GroupBy(c=>c.Job).OrderByDescending(g=>g.Count()).Select(g=>g.Key+" "+g.Count()))); }
        foreach(var plan in new[]{TownPlan.Load(System.IO.Path.Combine(Root,"Town"))}.Concat(TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate")).Values).Where(p=>areas.Contains(p.Area))) Console.WriteLine(plan.Area+" "+string.Join(", ",plan.Sites.Values.GroupBy(s=>s.Role).Select(g=>g.Key+" "+g.Count()+(g.Key=="home"||g.Key=="field"?"":" ("+string.Join(" ",g.Select(s=>s.Model).Distinct())+")"))));
    }
    // Who stands in a building with real rooms without a place made for it, and who stands in something solid?
    public static void Spots(int part,int parts,bool city)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plans=city?new[]{TownPlan.Load(System.IO.Path.Combine(Root,"Town"))}.ToList():TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate")).Values.OrderBy(p=>p.Area,StringComparer.Ordinal).Where((p,i)=>i%parts==part).ToList();
        var loose=new Dictionary<string,int>(); var stuck=new Dictionary<string,int>(); var used=new Dictionary<string,int>(); int stops=0; void Add(Dictionary<string,int> d,string k)=>d[k]=d.TryGetValue(k,out int n)?n+1:1;
        foreach(var plan in plans)
        {
            if(!plan.Measured) plan.Measure(); var town=new Routine(plan,r); foreach(var c in town.People) foreach(var t in town.For(c,1).Stops)
            {
                stops++; var s=t.Spot.Site; if(s!=null && t.Spot.Indoors && !t.Spot.Behind && TownPlan.Rooms.TryGetValue(s.Model,out var rooms))
                {
                    string use=""; foreach(var k in rooms) foreach(var p in k.Value) { var at=s.At(p.X,p.Z); if(TownPlan.Gap(at.E,at.N,t.Spot.E,t.Spot.N)<.3f) use=k.Key; }
                    if(use=="") Add(loose,s.Model+" / "+t.Doing); else Add(used,s.Model+" "+use);
                }
                if(s!=null && t.Spot.Indoors && Math.Min(s.Hx,s.Hz)<2.3f) Add(loose,s.Model+" is too small / "+t.Doing); if(!t.Spot.Indoors && t.Spot.Site?.Role!="bench" && !town.Streets.Map.Clear(t.Spot.E,t.Spot.N) && t.To-t.From>1) { TownPlan.Site near=plan.Sites.Values.OrderBy(x=>TownPlan.Gap(x.E,x.N,t.Spot.E,t.Spot.N)-Math.Max(x.Hx,x.Hz)).First(); Add(stuck,$"{plan.Area} {c.Id} {near.Model} {near.Id} / {t.Doing} {t.From:0}-{t.To:0} at {t.Spot.E:0.0},{t.Spot.N:0.0}"); }
            }
        }
        Console.WriteLine($"{stops} stops; indoors without a place {loose.Values.Sum()}, outside in something solid {stuck.Values.Sum()}"); foreach(var x in loose.OrderByDescending(x=>x.Value).Take(25)) Console.WriteLine("  loose "+x.Value+" "+x.Key); foreach(var x in stuck.Take(12)) Console.WriteLine("  solid "+x.Key); Console.WriteLine("used: "+string.Join(", ",used.OrderBy(x=>x.Key,StringComparer.Ordinal).Select(x=>x.Key+" "+x.Value)));
    }
    public static void Run(int part,int parts,bool city)
    {
        var r=new Region(); r.Init(System.IO.Path.Combine(Root,"Town"),1459); var plans=city?new[]{TownPlan.Load(System.IO.Path.Combine(Root,"Town"))}.ToList():TownPlan.LoadEstate(System.IO.Path.Combine(Root,"Estate")).Values.OrderBy(p=>p.Area,StringComparer.Ordinal).Where((p,i)=>i%parts==part).ToList();
        int people=0,inside=0,bare=0,lost=0,stands=0; long samples=0; double worst=0,total=0; var by=new Dictionary<string,int>(); int late=0; var why=new Dictionary<string,int>(); var whom=new Dictionary<string,int>();
        foreach(var plan in plans)
        {
            if(!plan.Measured) plan.Measure(); if(plan.Walk.Tiles==0) bare++;
            var clock=System.Diagnostics.Stopwatch.StartNew(); var town=new Routine(plan,r); town.Streets.Lost=x=>{ lock(why) { why.TryGetValue(x,out int n); why[x]=n+1; var to=x.Substring(x.IndexOf(" > ",StringComparison.Ordinal)+3).Split(' '); string m=to.Length>1?"to "+to[1]:"to ?"; whom.TryGetValue(m,out n); whom[m]=n+1; } }; foreach(var c in town.People) town.For(c,1); double ms=clock.Elapsed.TotalMilliseconds; total+=ms; worst=Math.Max(worst,ms); lost+=town.Streets.Unreachable; people+=town.People.Count;
            foreach(var c in town.People)
            {
                var day=town.For(c,1); if(day.Stops[day.Stops.Count-1].From>1440 || !day.Stops[day.Stops.Count-1].Spot.Indoors) { late++; Console.WriteLine("  out late "+c.Id+" "+c.Name+" "+c.Job+": "+string.Join(" | ",day.Stops.TakeLast(5).Select(x=>$"{x.From:0}-{x.To:0} {x.Doing}{(x.Spot.Indoors?"":" (outside)")} way {x.Length:0}"))); }
                for(float m=0;m<1440;m+=city?.31f:.23f)
                {
                    var s=town.See(c,1,m); if(s.Indoors) continue; samples++; if(s.Piece>=0) continue; /* on top of the city wall: `wall` looks at those */ if(town.Streets.Map.Clear(s.E,s.N)) continue; TownPlan.Site near=null; float best=9; foreach(var x in plan.Sites.Values) { float g=TownPlan.Gap(x.E,x.N,s.E,s.N)-Math.Max(x.Hx,x.Hz); if(g<best) { best=g; near=x; } }
                    if(near!=null && Footpaths.Doorway(near,s.E,s.N,false)) continue; if(!s.Moving) { stands++; string w=$"standing {plan.Area} {c.Id} {c.Job} {near?.Model} {near?.Id} / {s.Doing} at {s.E:0.0},{s.N:0.0}"; if(by.Count<400 || by.ContainsKey(w)) { by.TryGetValue(w,out int sn); by[w]=sn+1; } continue; } inside++; string k=(near?.Model??"open")+(near==s.Site?" own":"")+" / "+s.Doing.Replace("on the way: ",""); by.TryGetValue(k,out int n); by[k]=n+1;
                }
            }
        }
        Console.WriteLine($"{people} people, {samples} looks outside, walking through something {inside}, standing against something {stands}, unreachable {lost}, places without a map {bare}, out after dark {late}; planning {total:0} ms, worst place {worst:0} ms");
        if(by.Count>0) Console.WriteLine(string.Join("; ",by.OrderByDescending(x=>x.Value).Take(14).Select(x=>x.Key+" "+x.Value)));
        if(why.Count>0) Console.WriteLine("cannot reach: "+string.Join(", ",whom.OrderByDescending(x=>x.Value).Select(x=>x.Key+" x"+x.Value))+" | "+string.Join("; ",why.OrderByDescending(x=>x.Value).Take(8).Select(x=>x.Key+" x"+x.Value)));
        if(bare>0 || inside>samples/5000) Environment.ExitCode=1;
    }
}
