using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;

// Do the watchmen really get up the wall, walk it, and come down again without a jump?
static class WallChecks
{
    public static void Go()
    {
        var plans=LivesChecks.Plans(); var r=LivesChecks.Fresh(1459); var lives=new Lives(r,plans); lives.Until(720,true); r.Step(); lives.Until(1,true); var town=lives.Town("C01"); int day=r.Days; var walls=town.Plan.Walls;
        Console.WriteLine($"{walls.Towers.Count} towers"); foreach(var t in walls.Towers) Console.WriteLine($"  {walls.Pieces[t.Number].Model,-12} {t.Number,3}  climb {t.Climb:0.0} min, walk {t.Reach:0} m, door free {town.Streets.Map.Clear(t.Door.E,t.Door.N)}");
        float worst=0; string where=""; int up=0,samples=0; var posts=new Dictionary<int,int>(); var guards=town.People.Where(c=>c.Job=="guard").ToList(); var at=new int[24]; var use=town.People.Where(c=>town.For(c,day).Stops.Any(s=>s.Spot.Tower!=null)).ToList();
        foreach(var c in use)
        {
            Routine.Sight last=default; bool first=true; for(float m=0;m<1439;m+=.05f)
            {
                var s=town.See(c,day,m); samples++; if(s.Rise>7.4f) { up++; if(Math.Abs(m%60-30)<.026f) at[(int)(m/60)]++; }
                if(!first) { float d=TownPlan.Gap(s.E,s.N,last.E,last.N)+Math.Abs(s.Rise-last.Rise); if(d>worst) { worst=d; where=$"{c.Name} {m:0.0} {last.Doing} -> {s.Doing} rise {last.Rise:0.0} to {s.Rise:0.0}"; } } last=s; first=false;
            }
            foreach(var s in town.For(c,day).Stops) if(s.Spot.Tower!=null) posts[s.Spot.Tower.Number]=posts.TryGetValue(s.Spot.Tower.Number,out int n)?n+1:1;
        }
        Console.WriteLine($"{guards.Count} guards, {use.Count} of them on the wall today, {posts.Count} towers manned, {up*.05/60:0} hours up there, largest step in 1/20 minute {worst:0.00} m ({where})");
        for(int i=0;i<use.Count;i++) for(int j=i+1;j<use.Count;j++) foreach(var x in town.For(use[i],day).Stops) foreach(var y in town.For(use[j],day).Stops) if(x.Spot.Tower!=null && x.Spot.Tower==y.Spot.Tower && Math.Min(x.To,y.To)-Math.Max(x.From,y.From)>1) Console.WriteLine($"  two at once on {x.Spot.Tower.Number}: {use[i].Name} {x.From:0}-{x.To:0}, {use[j].Name} {y.From:0}-{y.To:0}");
        Console.WriteLine("on the wall by hour from 06:00: "+string.Join(" ",at)); foreach(var s in town.For(use[0],day).Stops) Console.WriteLine($"   {(6+(int)s.From/60)%24:00}:{(int)s.From%60:00} {s.Doing}");
        if(worst>1.6f) throw new Exception("somebody jumps"); if(posts.Count<walls.Towers.Count-2) throw new Exception("towers without a watchman"); Console.WriteLine("ok");
    }
}
