using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using Aldermere.Town;
using Path=System.IO.Path;

// Everybody lives their whole day everywhere. These checks compare lives, not pictures.
static class LivesChecks
{
    static string Root=>AppContext.BaseDirectory;
    public static List<TownPlan> Plans()
    {
        var plans=TownPlan.LoadEstate(Path.Combine(Root,"Estate")); plans["C01"]=TownPlan.Load(Path.Combine(Root,"Town")); System.Threading.Tasks.Parallel.ForEach(plans.Values,p=>{ if(!p.Measured) p.Measure(); }); return plans.Values.ToList();
    }
    public static Region Fresh(int seed) { var r=new Region(); r.Init(Path.Combine(Root,"Town"),seed); return r; }
    // One number for everything that has happened to everybody.
    public static ulong Mark(Region r)
    {
        ulong h=14695981039346656037; void N(long x) { h=unchecked((h^(ulong)x)*1099511628211); } void S(string s) { if(s==null) { N(7); return; } foreach(char c in s) N(c); }
        foreach(var c in r.List) { N(c.Coins); N(c.Food); N(c.Hunger); N(c.Health); N(c.Death); N(c.Struck); N(c.Toil); N(c.Given); N(c.Debt); N(c.Jail); N(c.StudyTime); N(c.SiteTime); N(c.Heard); N(c.TalkAt); N(c.TalkDay); N((int)c.TalkAbout); S(c.TalkWith); N(c.Trust); N(c.Grudge); S(c.Friend); S(c.Job); S(c.Area); S(c.Home); S(c.Errand); S(c.Intention); S(c.Friend); S(c.Rival); foreach(var m in c.Met) S(m); N(c.Record); N(c.Cell); N(c.Seized); N(c.Escort); N((int)(c.SeizedAt*100)); S(c.SeizedBy); N(c.Sentence); N(c.Vengeful); }
        foreach(var f in r.Cases) { N(f.Number); S(f.Named); N(f.Held); N(f.Closed); N(f.Asked.Count); N(f.Missed.Count); N(f.Clues.Count); N(f.Misses); S(f.Officer); }
        foreach(var m in r.Markets.Values) { N(m.Stored); N(m.Growing); } N(r.Treasury); N(r.Lived); N(r.Meetings); return h;
    }
    /// Names the first few things in which two lands differ.
    public static void Differ(Region a,Region b)
    {
        int shown=0; var flags=System.Reflection.BindingFlags.Public|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance;
        string Text(object o)=>o==null?"-":o is string s?s:o is System.Collections.IEnumerable l?string.Join(",",l.Cast<object>().Select(x=>x?.ToString())):o.ToString();
        void One(string name,object x,object y) { foreach(var f in x.GetType().GetFields(flags)) { if(shown>=25) return; if(f.IsDefined(typeof(RebuiltAttribute),false)) continue; string p=Text(f.GetValue(x)),q=Text(f.GetValue(y)); if(p!=q) { shown++; Console.WriteLine($"  differs {name}.{f.Name}: {(p.Length>90?p.Substring(p.Length-90):p)} | {(q.Length>90?q.Substring(q.Length-90):q)}"); } } }
        for(int i=0;i<a.Cases.Count && i<b.Cases.Count;i++) One("case "+a.Cases[i].Number,a.Cases[i],b.Cases[i]); foreach(var c in a.List) if(b.Residents.TryGetValue(c.Id,out var d)) One(c.Id,c,d);
    }
    public static string Tell(Region r) { int live=r.List.Count-r.Deaths; return $"day {r.Days} live {live} births {r.Births} deaths {r.Deaths} food/person {r.Surplus/(double)live:0.0} growing {r.Markets.Values.Sum(m=>m.Growing)} harvest {r.Harvest} eaten {r.Consumed} hungry {r.List.Count(c=>c.Death==0&&c.Hunger>0)} price {r.PriceIndex} met {r.Meetings} robbed {r.Robberies} encounters {r.Encounters} errands {r.CompletedPlans}/{r.ChosenPlans} fails {r.FailedSteps} jobs refilled {r.Refilled} moved {r.MovedHouseholds} hands {r.Hands} money {r.Money()}"; }
    public static void Compare(int days,bool swift)
    {
        var clock=Stopwatch.StartNew(); Routine.Cores=6; Routine.Swift=swift; var plans=Plans(); var a=Fresh(1459); long cash=a.Money(); var lives=new Lives(a,plans); Console.WriteLine($"set up {clock.ElapsedMilliseconds} ms"); clock.Restart();
        for(int d=0;d<days;d++)
        {
            lives.Until(720,true); var farm=a.List.Where(c=>c.Job=="farmer"&&c.Age>=18&&c.Age<70&&c.Death==0).ToList(); a.Step(); if(d<2) Console.WriteLine("  "+Tell(a));
        }
        lives.Until(1439,true); var growers=a.List.Where(c=>(c.Job=="farmer"||c.Job=="herder")&&c.Age>=18&&c.Age<70&&c.Death==0).ToList(); foreach(var g in growers.GroupBy(c=>c.Job)) Console.WriteLine($"  {g.Key}: {g.Count()} people, minutes at work avg {g.Average(c=>c.Toil):0}, below 150: {g.Count(c=>c.Toil<150)}, brought in avg {g.Average(c=>c.Given):0.0}, craft {g.Average(c=>.62+.38*Math.Min(1,c.Mastery/45.0)):0.00}");
        Console.WriteLine($"lived {clock.ElapsedMilliseconds} ms: {Tell(a)}"); var b=Fresh(1459); for(int d=0;d<days;d++) b.Step(); Console.WriteLine("in one go: "+Tell(b)); if(a.Money()!=cash) throw new Exception("coins "+cash+" became "+a.Money());
    }
    static void Check(bool ok,string what) { Console.WriteLine((ok?"ok  ":"BAD ")+what); if(!ok) throw new Exception(what); }
    public static LandSession Session(int seed,List<TownPlan> plans,int cores,string look)
    {
        Routine.Cores=cores; var s=new LandSession(Path.Combine(Root,"Town"),seed){Waits=true}; s.Wake(plans); s.Town.EstateRegion.Everyday.Hurry(look); return s;
    }
    // The same people do the same things with the same results, wherever the player stands, however fast the computer is, and after loading.
    public static void Same(string part)
    {
        var clock=Stopwatch.StartNew(); var plans=Plans(); int until=World.Day+430; ulong a,b;
        if(part=="place")
        {
            var one=Session(1459,plans,6,"C01"); one.Town.EstateRegion.Everyday.Hurry("C01"); one.AdvanceSeconds(until*60.0); a=Mark(one.Town.EstateRegion); one.Town.EstateRegion.Everyday.Close();
            var two=Session(1459,plans,3,"H21"); for(int m=0;m<until;m+=7) { if(m%70==0) two.Town.EstateRegion.Everyday.Hurry(m%140==0?"T02":"V12"); two.AdvanceSeconds(Math.Min(7,until-m)*60.0); } b=Mark(two.Town.EstateRegion);
            Check(a==b,$"standing in Aldermere or in a far hamlet gives the same lives ({a:x} {b:x}), {clock.ElapsedMilliseconds} ms"); return;
        }
        string file=Path.Combine(Path.GetTempPath(),"lives-check-"+Environment.ProcessId+".save"); int half=int.Parse(part);
        var whole=Session(1459,plans,6,"C01"); whole.AdvanceSeconds(half*60.0); whole.Save(file); var saved=Stopwatch.StartNew(); whole.AdvanceSeconds((until-half)*60.0); a=Mark(whole.Town.EstateRegion); whole.Town.EstateRegion.Everyday.Close();
        var again=LandSession.Load(file); again.Waits=true; again.Wake(plans); again.AdvanceSeconds((until-half)*60.0); b=Mark(again.Town.EstateRegion); Console.WriteLine($"  save {new System.IO.FileInfo(file).Length/1e6:0.0} MB"); System.IO.File.Delete(file);
        Check(a==b,$"saved at minute {half} and loaded, life goes on exactly the same ({a:x} {b:x}), {clock.ElapsedMilliseconds} ms");
    }
}
