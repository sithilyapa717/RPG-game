using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;

// Crimes, questions, arrests and cells. Nothing here may come from a dice roll alone: every name must come out of something somebody said.
static class CrimeChecks
{
    static void Check(bool ok,string what) { Console.WriteLine((ok?"ok  ":"BAD ")+what); if(!ok) Environment.ExitCode=1; }
    static Region New() { var r=new Region(); r.Init(System.IO.Path.Combine(AppContext.BaseDirectory,"Town"),1459); return r; }
    static Citizen[] Strangers(Region r,string area,int n,Func<Citizen,bool> fits=null)
    {
        var list=new List<Citizen>(); foreach(var c in r.Areas[area]) if(c.Age>=20 && c.Age<60 && c.Death==0 && c.Job!="guard" && !c.Adventurer && !c.Bandit && c.Health>=80 && (fits==null || fits(c)) && list.All(x=>x.Home!=c.Home && !x.Kin.Contains(c.Id) && !c.Kin.Contains(x.Id) && x.Friend!=c.Id && c.Friend!=x.Id)) { list.Add(c); if(list.Count==n) break; } return list.ToArray();
    }
    // Small invented cases without a map.
    public static void Cases()
    {
        {
            var r=New(); var p=Strangers(r,"V03",3); long cash=r.Money(); p[0].Bandit=true; int taken=0; for(int i=0;i<40 && taken==0;i++) { int had=p[1].Coins; r.Road(p[0],p[1],p[2]); taken=had-p[1].Coins; if(taken==0) { p[0].Bandit=true; r.Step(); } }
            Check(taken>0 && p[0].Jail<=r.Days,"a robbery with a witness is not punished on the spot"); for(int i=0;i<12;i++) r.Step(); var f=r.Cases.First(x=>!x.Killing && x.Suspect==p[0].Id); Check(f.Outcome=="solved" && f.Officer!=null && p[0].Record==1,$"a village without a watch finds the robber through its constable: {f.Outcome}, {f.Clues.Count} statements"); Check(r.Money()==cash,"no coin came or went");
            int days=0; while(p[0].Jail>r.Days && days<60) { r.Step(); days++; } Check(days<30 && days>3,$"let out after {days} more days");
        }
        {
            var r=New(); var p=Strangers(r,"C01",2); r.Homicide(p[0],p[1],"feud",null); for(int i=0;i<60;i++) r.Step(); var f=r.Cases.First(x=>x.Killing); Check(f.Named==null && p[0].Jail==0 && f.Outcome=="never found out","nobody saw it, nobody is named: "+(f.Outcome??"still open"));
        }
        {
            // The only witness is the culprit's own friend.
            var r=New(); var p=Strangers(r,"C01",3); p[2].Friend=p[0].Id; r.Homicide(p[0],p[1],"feud",p[2]); for(int i=0;i<60;i++) r.Step(); var f=r.Cases.First(x=>x.Killing); Check(f.Silent==1 && f.Named==null && f.Outcome=="never found out","a friend keeps quiet and it is never found out");
        }
        {
            // A stranger of the same age and trade stands there too, owes the victim a grudge, and is the one people know.
            var r=New(); string job="weaver"; var p=Strangers(r,"C01",4,c=>c.Job==job && c.Age>=30 && c.Age<50); var f=new Inquiry{Number=900,Kind="homicide",Area="C01",Suspect=p[0].Id,Victim=p[1].Id,Opened=0,Reported=1,Looked=1}; f.Present.AddRange(new[]{p[0].Id,p[2].Id,p[3].Id}); f.There.Add(p[2].Id); f.Clues.Add(new Clue{From=p[3].Id,Look=Region.Look(p[0])}); p[1].Rival=p[2].Id; f.Asked.Add(p[3].Id); f.Asked.Add(p[2].Id);
            p[1].Cause="homicide"; r.Cases.Add(f); for(int i=0;i<8;i++) r.Step(); Check(f.Outcome=="the wrong one was sentenced" && p[2].Record==1 && p[0].Record==0,"the watch can be wrong: "+f.Outcome);
        }
        {
            // The same, but a second witness who knows the face is asked while the first suspect waits for the hearing.
            var r=New(); var p=Strangers(r,"C01",5,c=>c.Job=="weaver" && c.Age>=30 && c.Age<50); var f=new Inquiry{Number=901,Kind="homicide",Area="C01",Suspect=p[0].Id,Victim=p[1].Id,Opened=0,Reported=1,Looked=1}; f.Present.AddRange(new[]{p[0].Id,p[2].Id,p[3].Id,p[4].Id}); f.There.Add(p[2].Id); f.Clues.Add(new Clue{From=p[3].Id,Look=Region.Look(p[0])}); p[1].Rival=p[2].Id; f.Asked.Add(p[3].Id); f.Saw.Add(p[4].Id); f.Named=p[2].Id;
            r.Cases.Add(f); for(int i=0;i<14;i++) r.Step(); Check(r.LetGo==1 && f.Outcome=="solved" && p[2].Record==0 && p[2].Jail<=r.Days && p[0].Jail>r.Days,$"somebody innocent is let go when a better witness speaks: {f.Outcome}, let go {r.LetGo}");
        }
        {
            var r=New(); var a=Strangers(r,"C01",2); foreach(var n in Enumerable.Range(1,Gaol.Cells)) { Gaol.Door(n,out float x,out float z,out _); foreach(var m in Enumerable.Range(1,n-1)) { Gaol.Door(m,out float x2,out float z2,out _); if(Math.Abs(x-x2)<.1f && Math.Abs(z-z2)<.1f) throw new Exception("two cells in one place"); } } Check(true,"sixty cells, each in its own place, longest way down "+Enumerable.Range(1,60).Max(Gaol.Minutes).ToString("0.0")+" minutes");
        }
    }
    /// Two years of the whole land in one go, with the thieves it really has: what becomes of it all?
    public static void Long(int days)
    {
        var r=New(); long cash=r.Money(); int most=0,city=0; var ends=new Dictionary<string,int>(); var seen=new HashSet<int>(); void Gather() { foreach(var f in r.Cases) if(f.Closed!=0 && f.Number!=0 && seen.Add(f.Number)) { string k=(f.Killing?"killing: ":"robbery: ")+f.Outcome; ends[k]=ends.TryGetValue(k,out int n)?n+1:1; } }
        for(int d=0;d<days;d++) { r.Step(); int now=0,here=0; foreach(var c in r.List) if(c.Death==0 && c.Jail>r.Days) { now++; if(c.Cell>0) here++; } most=Math.Max(most,now); city=Math.Max(city,here); if(d%30==29) Gather(); } Gather();
        Console.WriteLine($"{days} days: robberies {r.Robberies}, killings {r.Killings}, reports {r.Reports}, arrests {r.Arrests}, sentenced {r.Sentences+r.Convictions}, wrong {r.Wrongful}, let go {r.LetGo}, unsolved {r.Unsolved}, most behind bars at once {most}, of them {city} in the castle, still open {r.Cases.Count(f=>f.Closed==0)}"); foreach(var e in ends.OrderByDescending(e=>e.Value)) Console.WriteLine($"  {e.Value,5} {e.Key}");
        Check(r.Money()==cash,"no coin came or went"); Check(city<=2*Gaol.Cells,"the castle has room for everybody"); Check(r.Cases.All(f=>f.Closed!=0 || r.Days-f.Opened<=90),"no case stays open for ever"); Check(r.List.All(c=>c.Jail<=r.Days+400),"nobody is forgotten in a cell");
    }
    static readonly string[] Inside={"held in the castle prison","held in the cells","waiting to be let out"};
    /// Whole days in every street with many more thieves than usual. Follows everybody the law touches, minute by minute.
    public static void Live(int days,int thieves,string save,string only)
    {
        var clock=System.Diagnostics.Stopwatch.StartNew(); var plans=LivesChecks.Plans(); if(only!=null) plans=plans.Where(p=>only.Split(',').Contains(p.Area)).ToList(); var s=LivesChecks.Session(1459,plans,4,"C01"); var r=s.Town.EstateRegion; long cash=r.Money(); int made=0; foreach(var c in r.List) if(c.Age>=18 && c.Age<60 && c.Job!="guard" && c.Jail==0 && r.Roll(c.Id,4242,1000)<thieves) { c.Bandit=true; made++; } foreach(var a in plans.Select(p=>p.Area)) foreach(var c in Strangers(r,a,5)) c.Sentence=3; Console.WriteLine($"{made} thieves, {clock.ElapsedMilliseconds} ms");
        var last=new Dictionary<string,(float E,float N,float At,string Doing)>(); var held=new HashSet<string>(); int leaps=0,looks=0,wrongcell=0,apart=0,walked=0,freed=0,together=0; double gap=0; var notes=new List<string>(); int down=0; string half=null; var then=new Dictionary<(int,string),string>(); string Small(Citizen c)=>$"{c.TalksHad} {c.TalkAt} {c.TalkWith} {c.TalkAbout} {c.TalkOf} trust {c.Trust} coins {c.Coins} toil {c.Toil} seized {c.Seized}";
        for(int d=0;d<days;d++)
        {
            last.Clear(); var follow=new HashSet<string>();
            for(int m=0;m<1440;m++)
            {
                s.AdvanceSeconds(60); int now=s.Town.Now%World.Day; if(now==0) { last.Clear(); continue; } // the last minute turns the day
                if(save!=null && d==days-1 && half==null && r.List.Any(c=>c.Seized==r.Days+1) && now%60==7) { half=save; s.Save(save); }
                if(half!=null) foreach(var c in r.List) if(r.Everyday.Town(c.Area)!=null) then[(s.Town.Now,c.Id)]=Small(c);
                foreach(var c in r.List)
                {
                    bool law=c.Seized==r.Days+1 || c.Escort==r.Days+1 || c.DawnFreed || c.DawnJail>r.Days || c.DawnDuty!=null; if(!law || c.Death!=0) continue; var town=r.Everyday.Town(c.Area);
                    for(float t=now-1;t<now;t+=.25f)
                    {
                        if((c.Seized==r.Days+1 || c.Escort==r.Days+1) && t<c.SeizedAt) continue; var x=town.See(c,r.Days,t); looks++;
                        if(last.TryGetValue(c.Id,out var was) && TownPlan.Gap(x.E,x.N,was.E,was.N)>1+14*(t-was.At)) { leaps++; if(notes.Count<14) notes.Add($"leap {c.Id} day {r.Days} minute {t:0.0} {TownPlan.Gap(x.E,x.N,was.E,was.N):0.0} m: {was.Doing} > {x.Doing}"); } last[c.Id]=(x.E,x.N,t,x.Doing);
                        if(c.DawnCell>0 && c.DawnJail>r.Days) { down++; var castle=town.Plan.Sites["manor"]; float de=x.E-castle.E,dn=x.N-castle.N,right=de*castle.FaceN-dn*castle.FaceE,ahead=de*castle.FaceE+dn*castle.FaceN; if(castle.Model=="Castle") { Gaol.Door(c.DawnCell,out float dx,out float dz,out _); if(Math.Abs(right-dx)>1.95f || Math.Abs(ahead-dz)>4.7f || Math.Abs(ahead-dz)<.3f || x.Above!=Gaol.Floor) { wrongcell++; if(notes.Count<14) notes.Add($"cell {c.Id} at {right:0.0},{ahead:0.0} door {dx},{dz} up {x.Above}"); } } }
                    }
                    if(c.Seized==r.Days+1 && now>c.SeizedAt && c.SeizedBy!=null && (held.Add(c.Id+r.Days) || follow.Contains(c.Id))) { follow.Add(c.Id); var him=town.See(c,r.Days,now-.01f); var her=town.See(r.Residents[c.SeizedBy],r.Days,now-.01f); if(him.Moving && her.Moving && !him.Indoors) { float g=TownPlan.Gap(him.E,him.N,her.E,her.N); gap+=g; together++; if(g>3) { if(apart++%40==0) notes.Add($"apart {c.Id} {c.SeizedBy} day {r.Days} seized {c.SeizedAt:0.0} minute {now} {g:0.0} m {him.Doing} / {her.Doing}"); } } if(him.Moving && him.Above==0) walked++; }
                    if(c.DawnFreed && now==30) freed++;
                }
            }
            Console.WriteLine($"day {r.Days}: robberies {r.Robberies}, killings {r.Killings}, reports {r.Reports}, arrests {r.Arrests}, sentenced {r.Sentences+r.Convictions}, wrong {r.Wrongful}, let go {r.LetGo}, unsolved {r.Unsolved}, in the castle {r.Areas["C01"].Count(c=>c.Cell>0)}, in cells elsewhere {r.List.Count(c=>c.Jail>r.Days&&c.Cell==0)}, {clock.ElapsedMilliseconds/1000} s");
        }
        foreach(var n in notes) Console.WriteLine("  "+n); foreach(var g in r.Cases.GroupBy(c=>c.Outcome??(c.Held!=0?"waiting for the hearing":c.Named!=null?"looking for them":c.Reported==0?"not reported yet":"asking around"))) Console.WriteLine($"  {g.Count(),4} {g.Key}: statements {g.Average(c=>c.Clues.Count):0.0}, people there {g.Average(c=>c.Present.Count):0.0}, missed {g.Average(c=>c.Misses):0.0}");
        foreach(var f in r.Cases.Where(c=>c.Named!=null).Take(4)) Console.WriteLine($"  case {f.Number} {f.Area} {f.Place} named {(f.Named==f.Suspect?"rightly":"WRONGLY")}: "+string.Join("; ",f.Clues.Select(c=>$"{c.From} {c.Why} {(c.About??c.Look)}")));
        Check(leaps==0,$"{looks} looks at people the law is busy with, {leaps} leaps"); Check(wrongcell==0,$"prisoners are in their own cell, {down} looks, {wrongcell} elsewhere"); Check(together==0 || apart<=together/50,$"officer and prisoner walk together, on average {gap/Math.Max(1,together):0.0} m apart in {together} looks, {apart} times more than 3 m"); Check(r.Arrests==0 || walked>0,$"{r.Arrests} arrests, {walked} minutes seen walking to the cells, {freed} mornings of freedom");
        Check(r.Cases.Where(c=>c.Named!=null).All(c=>c.Clues.Count>0),"everybody named was named by somebody"); Check(r.Money()==cash,"no coin came or went");
        var full=r.Areas["C01"].Where(c=>c.Cell>0).GroupBy(c=>c.Cell).Select(g=>g.Count()).DefaultIfEmpty(0).Max(); Check(full<=2,"at most two to a cell, now "+full);
        if(half!=null) { var again=LandSession.Load(save); again.Waits=true; again.Wake(plans); int odd=0; while(again.Town.Now<s.Town.Now) { again.AdvanceSeconds(60); var g=again.Town.EstateRegion; if(odd==0) foreach(var c in g.List) if(then.TryGetValue((again.Town.Now,c.Id),out var v) && v!=Small(c)) { if(odd++<6) { var x=g.Everyday.Town(c.Area).See(c,g.Days,again.Town.Now%1440); Console.WriteLine($"  first at {again.Town.Now%1440}: {c.Id} {x.Doing} at {x.Site?.Id}: {v} | {Small(c)}"); } } } ulong a=LivesChecks.Mark(r),b=LivesChecks.Mark(again.Town.EstateRegion); if(a!=b) LivesChecks.Differ(r,again.Town.EstateRegion); Check(a==b,$"saved on the way to the cells and loaded, the day goes on the same ({a:x} {b:x})"); }
        Console.WriteLine($"{clock.ElapsedMilliseconds/1000} s");
    }
}
