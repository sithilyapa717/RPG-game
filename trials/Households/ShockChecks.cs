using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;

// Hurts the estate badly in one stroke, then watches for years whether people put it right by themselves.
static class ShockChecks
{
    static int Alive(Region r)=>r.List.Count-r.Deaths;
    static bool Works(Citizen c)=>c.Death==0&&c.Age>=18&&c.Age<70;
    static int Kill(Region r,IEnumerable<Citizen> who,string cause) { int n=0; foreach(var c in who.ToList()) { if(c.Death!=0) continue; r.Die(c,cause); n++; } return n; }
    static IEnumerable<Citizen> Part(Region r,IEnumerable<Citizen> all,int percent)=>all.Where(c=>r.Roll(c.Id,7001,100)<percent);
    public static void Run(string kind,int seed,int years,bool heal)
    {
        var r=LivesChecks.Fresh(seed); r.Resilient=heal; for(int d=0;d<400;d++) r.Step(); int before=Alive(r); long cash=r.Money(); int struck=0; string what=""; var home=r.Areas.Keys.OrderBy(k=>k,StringComparer.Ordinal).ToList();
        switch(kind)
        {
            case "none": what="nothing happens"; break;
            case "farmers": struck=Kill(r,Part(r,r.List.Where(c=>Works(c)&&(c.Job=="farmer"||c.Job=="herder")),75),"disaster"); what="three of four farmers and herders die"; break;
            case "healers": struck=Kill(r,r.List.Where(c=>Works(c)&&c.Job=="healer"),"disaster"); what="every healer dies"; break;
            case "trades": struck=Kill(r,Part(r,r.List.Where(c=>Works(c)&&new[]{"smith","miller","cook","farrier","healer","carter"}.Contains(c.Job)),80),"disaster"); what="four of five smiths, millers, cooks, farriers, healers and carters die"; break;
            case "plague": struck=Kill(r,Part(r,r.List.Where(c=>c.Death==0),40),"disaster"); what="a plague kills four in ten"; break;
            case "village": struck=Kill(r,Part(r,r.Areas["V03"].Where(c=>c.Death==0),90),"disaster"); what="V03 loses nine in ten"; break;
            case "great": struck=Kill(r,r.List.Where(c=>Works(c)&&Region.Great(c)),"disaster"); what="everybody great dies"; break;
        }
        int low=int.MaxValue; int hungerBefore=0; r.Causes.TryGetValue("hunger",out hungerBefore); var text=new System.Text.StringBuilder($"{kind} seed {seed} healing {heal}: {what}, {struck} dead of {before}\n"); int village0=r.Areas["V03"].Count(c=>c.Death==0);
        var clock=System.Diagnostics.Stopwatch.StartNew(); for(int y=1;y<=years;y++)
        {
            long short_=0; for(int d=0;d<365;d++) { r.Step(); if(d%15==0) short_+=r.List.Count(c=>c.Death==0&&c.Hunger>1); } int live=Alive(r); low=Math.Min(low,live); r.Causes.TryGetValue("hunger",out int h);
            if(y<=6||y%3==0||y==years) text.AppendLine($"  {clock.ElapsedMilliseconds/1000}s y{y,2} live {live} V03 {r.Areas["V03"].Count(c=>c.Death==0)} growers/1000 {r.List.Count(c=>Works(c)&&(c.Job=="farmer"||c.Job=="herder"))*1000/live} food {r.Surplus/(double)live:0} price {r.PriceIndex} starved {h-hungerBefore} hungry {short_/24} | healer {r.Cover("*","healer"):0.00} smith {r.Cover("*","smith"):0.00} miller {r.Cover("*","miller"):0.00} cook {r.Cover("*","cook"):0.00} carter {r.Cover("*","carter"):0.00} guard {r.Cover("*","guard"):0.00} tools {r.ToolState.Values.DefaultIfEmpty(1).Average():0.00} | took up trades {r.Refilled} families moved {r.MovedHouseholds} hands {r.Hands} lean days {r.RationDays} births {r.Births} gaps {r.Gaps.Count(g=>g.Closed!=0)}/{r.Gaps.Count} forgotten {r.Forgotten}");
            Console.Write(text); text.Clear();
        }
        if(r.Money()!=cash) throw new Exception("coins changed"); foreach(var a in r.Areas) foreach(var c in a.Value) if(c.Area!=a.Key) throw new Exception("lost person"); foreach(var x in r.Homes) if(x.Value.Where(c=>c.Death==0).Select(c=>c.Area).Distinct().Count()>1) throw new Exception("household in two places "+x.Key);
        foreach(var g in r.Gaps.Where(g=>g.Closed!=0).Take(3)) text.AppendLine("  "+g.Name+", "+g.Trade+": "+g.Outcome+" after "+(g.Closed-g.Day)/30+" months"); Console.Write(text);
    }
    // Who could marry or have children, and what stands in the way.
    public static void People(int years)
    {
        var r=LivesChecks.Fresh(1459); int b=0,m=0,dd=0;
        for(int y=1;y<=years;y++)
        {
            for(int d=0;d<365;d++) r.Step(); if(y%4!=0&&y>1) continue; var l=r.List.Where(c=>c.Death==0).ToList(); var single=l.Where(c=>c.Age>=20&&c.Age<=42&&c.Partner==null).ToList(); var pairs=l.Where(c=>c.Partner!=null&&string.CompareOrdinal(c.Id,c.Partner)<0).Select(c=>(a:c,b:r.Residents[c.Partner])).ToList(); var fit=pairs.Where(p=>p.a.Age>=20&&p.b.Age>=20&&p.a.Age<=42&&p.b.Age<=45).ToList();
            Console.WriteLine($"y{y} big homes {r.Homes.Values.Count(h=>h.Count(c=>c.Death==0)>8)} most {r.Homes.Values.Max(h=>h.Count(c=>c.Death==0))} homes {r.Homes.Values.Count(h=>h.Any(c=>c.Death==0))} growers {l.Count(c=>c.Job=="farmer"||c.Job=="herder")} food {r.Surplus/l.Count} live {l.Count} under18 {l.Count(c=>c.Age<18)} 18-42 {l.Count(c=>c.Age>=18&&c.Age<=42)} 43-69 {l.Count(c=>c.Age>42&&c.Age<70)} 70+ {l.Count(c=>c.Age>=70)} | births {r.Births-b} weddings {r.Marriages-m} deaths {r.Deaths-dd} | single 20-42 {single.Count} pairs {pairs.Count} of age {fit.Count}, full {fit.Count(p=>p.a.Kin.Count>=6)}, expecting {fit.Count(p=>p.a.Due!=0)}, resting {fit.Count(p=>p.a.Due==0&&p.a.RestUntil>r.Days)}, weak {fit.Count(p=>p.a.Health<75||p.b.Health<75)}, order wrong {fit.Count(p=>p.a.Age>42)}, children avg {fit.Average(p=>p.a.Kin.Count):0.0} | promised {l.Count(c=>c.Betrothed!=null)} friends {l.Count(c=>c.Friend!=null)} causes {string.Join(" ",r.Causes.Select(c=>c.Key+" "+c.Value))}");
            b=r.Births; m=r.Marriages; dd=r.Deaths;
        }
    }
}
