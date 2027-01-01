using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Aldermere.Town;

// Does everybody in Aldermere have a life of their own, and is what hangs, lies and stands about really made by somebody?
static class PurposeChecks
{
    public static void Go(int days)
    {
        var clock=Stopwatch.StartNew(); Routine.Cores=6; var plans=LivesChecks.Plans(); var r=LivesChecks.Fresh(1459); long cash=r.Money(); var lives=new Lives(r,plans); for(int d=0;d<days;d++) { lives.Until(720,true); r.Step(); } lives.Until(1,true);
        var town=lives.Town("C01"); int day=r.Days; Console.WriteLine($"{days} days lived in {clock.ElapsedMilliseconds} ms, {town.People.Count} people in Aldermere");
        var by=new Dictionary<string,double[]>(); var idle=new List<string>(); var same=new Dictionary<string,int>(); int seats=0,badSeats=0; var doing=new Dictionary<string,double>();
        foreach(var c in town.People)
        {
            string kind=c.Age<4?"baby":c.Age<10?"child":c.Age<18?"young":c.Age>=70||c.Job=="retired"?"old":"adult"; if(!by.TryGetValue(kind,out var sum)) by[kind]=sum=new double[7]; double work=0; sum[6]++; var stops=town.For(c,day).Stops; var key=new System.Text.StringBuilder();
            foreach(var s in stops)
            {
                float from=Math.Max(0,s.From),to=Math.Min(960,s.To),t=Math.Max(0,to-from); key.Append(s.Doing).Append((int)s.From).Append('|'); bool home=s.Spot.Indoors && s.Spot.Site==town.Home(c); bool job=s.Aim==Aim.Work||s.Aim==Aim.Build||s.Aim==Aim.Study||s.Aim==Aim.Errand||s.Aim==Aim.Heal; if(job) work+=t; sum[job?0:home?1:s.Spot.Indoors?2:3]+=t; sum[4]+=s.Length/s.Speed; if(!s.Spot.Indoors) { doing.TryGetValue(s.Doing,out double o); doing[s.Doing]=o+t; }
                if(s.Spot.Seat && s.Spot.Site.Role=="bench") { seats++; float x=(s.Spot.E-s.Spot.Site.E)*s.Spot.Site.FaceN-(s.Spot.N-s.Spot.Site.N)*s.Spot.Site.FaceE; if(Math.Abs(Math.Abs(x)-.48f)>.02f || Math.Abs(s.Spot.Turn-s.Spot.Site.Turn)>.1f) badSeats++; }
            }
            if(kind=="adult" && work<60) idle.Add($"{c.Name} {c.Job}: "+string.Join(", ",stops.Skip(1).Take(4).Select(s=>s.Doing))); same.TryGetValue(key.ToString(),out int n); same[key.ToString()]=n+1;
        }
        Console.WriteLine("minutes of the waking day (06:00 to 22:00) per person: at work or lessons, at home, in other rooms, outside, walking"); foreach(var k in by) Console.WriteLine($"  {k.Key,-6} {k.Value[6],4} people: {string.Join("  ",k.Value.Take(5).Select(v=>(v/k.Value[6]).ToString("0")))}");
        Console.WriteLine($"grown-ups with less than an hour of work: {idle.Count}"); foreach(var s in idle.Take(6)) Console.WriteLine("   "+s); Console.WriteLine($"days that are exactly alike, babies aside: {same.Where(x=>x.Value>1).Sum(x=>x.Value)-(int)by["baby"][6]}");
        Console.WriteLine("standing outside, person-hours: "+string.Join("; ",doing.OrderByDescending(x=>x.Value).Take(16).Select(x=>$"{x.Key} {x.Value/60:0}"))); Console.WriteLine($"bench visits {seats}, not properly on a place {badSeats}");
        foreach(var g in town.Plan.Sites.Values.Where(s=>s.Role=="green").OrderBy(s=>s.Id)) { var line=new System.Text.StringBuilder("  "+g.Id+" by hour:"); for(int h=1;h<17;h++) { int n=0; foreach(var c in town.People) { var s=town.See(c,day,h*60+20); if(!s.Indoors && !s.Moving && TownPlan.Gap(s.E,s.N,g.E,g.N)<18) n++; } line.Append($" {(h+6)%24}h {n}"); } Console.WriteLine(line); }
        int sitting=0; for(int h=1;h<17;h++) foreach(var c in town.People) { var s=town.See(c,day,h*60+20); if(s.Seated && s.Site?.Role=="bench") sitting++; } Console.WriteLine($"people on the 18 benches, average {sitting/16.0:0.0}");
        var w=r.WorkshopOf("C01"); Console.WriteLine("inside, person-hours: "+string.Join("; ",town.People.SelectMany(c=>town.For(c,day).Stops.Where(s=>s.Spot.Indoors && s.Spot.Site!=town.Home(c))).GroupBy(s=>s.Doing).Select(g=>(g.Key,T:g.Sum(s=>s.To-s.From)/60,N:g.Count())).OrderByDescending(x=>x.T).Take(40).Select(x=>$"{x.Key} {x.T:0}/{x.N}"))); Console.WriteLine($"smiths {town.People.Count(c=>c.Age>=18&&(c.Job=="smith"||c.Job=="farrier"))} weavers {town.People.Count(c=>c.Age>=18&&c.Job=="weaver")} hand workers {town.People.Count(c=>c.Age>=18&&(c.Job=="farmer"||c.Job=="labourer"||c.Job=="woodworker"||c.Job=="miner"))}"); Console.WriteLine($"workshops: iron {w.Iron} wool {w.Wool} yarn {w.Yarn} cloth {w.Cloth} dyed {w.Dyed} clothes {w.Clothes} tools {w.Tools}; made {w.ToolsMade} tools and {w.ClothesMade} clothes, mended {w.ToolsMended}, sold {w.ToolsSold} tools {w.ClothesSold} clothes, broke {w.Broken}, waiting {w.Waiting.Count}; tolls {r.Tolls}, washes {r.Washes}, hanging now {r.Hanging.Count}; estate ore {r.Ore} fleeces {r.Fleeces}");
        if(r.Money()!=cash) throw new Exception($"coins {cash} became {r.Money()}"); if(badSeats>0) throw new Exception("somebody sits beside a bench"); Console.WriteLine($"ok, {clock.ElapsedMilliseconds} ms");
    }
}
