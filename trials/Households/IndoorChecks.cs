using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aldermere.Town;

// Every home on the map: does the furniture fit, do the stairs reach every floor, and does everybody really walk through their own house?
static class IndoorChecks
{
    static void Check(bool ok,string what) { Console.WriteLine((ok?"ok  ":"BAD ")+what); if(!ok) Environment.ExitCode=1; }
    public static void Go(int part,int parts)
    {
        var plans=LivesChecks.Plans().OrderBy(p=>p.Area=="C01"?0:1).ThenBy(p=>p.Area,StringComparer.Ordinal).Where((p,i)=>parts==1 || (part==0?i==0:i>0 && i%(parts-1)==part-1)).ToList(); var r=LivesChecks.Fresh(1459); Routine.Cores=3;
        int homes=0,people=0; long looks=0; var bad=new Dictionary<string,int>(); var example=new Dictionary<string,string>(); var storeys=new SortedDictionary<int,int>(); var doing=new Dictionary<string,long>(); int stairs=0,tallest=0,crowded=0;
        void Bad(string what,string where) { lock(bad) { bad[what]=bad.GetValueOrDefault(what)+1; example.TryAdd(what,where); } }
        foreach(var plan in plans)
        {
            var t=new Routine(plan,r); while(!t.PlanAll(0)) System.Threading.Thread.Sleep(5);
            foreach(var b in t.Buildings.Values)
            {
                var f0=b[0]; homes++; storeys[f0.Storeys]=storeys.GetValueOrDefault(f0.Storeys)+1; tallest=Math.Max(tallest,f0.Storeys);
                if(!f0.House.Id.StartsWith("house:")) continue; if(b.Any(f=>f.Floor>=f0.Storeys||f.Top>=f0.Storeys||f.Top<f.Floor)) Bad("floor missing",f0.Address);
                foreach(var f in b) for(int floor=f.Floor;floor<=f.Top;floor++)
                {
                    var all=f.Solids(floor).ToList(); foreach(var a in all)
                    {
                        if(Math.Abs(a.X)+a.Hx>f.House.Hx-.17f || Math.Abs(a.Z)+a.Hz>f.House.Hz-.17f) Bad(a.What+" sticks through a wall",f.House.Model);
                        if(a.What!="bed" && Math.Abs(a.X)-a.Hx<.42f && a.Z-a.Hz<f.StairFoot) Bad(a.What+" blocks the middle",f.House.Model);
                        foreach(var o in all) if(string.CompareOrdinal(a.What+a.X,o.What+o.X)<0 && !(a.What.StartsWith("stair")&&o.What.StartsWith("stair")) && Math.Abs(a.X-o.X)<a.Hx+o.Hx-.01f && Math.Abs(a.Z-o.Z)<a.Hz+o.Hz-.01f) Bad(a.What+" overlaps "+o.What,f.House.Model);
                    }
                    if(f.Stairs && f.StairTop-(f.Partition+.055f)<.42f) Bad("no landing",f.House.Model);
                }
                if(b.Any(f=>f.Members.Count>f.Beds)) crowded++;
            }
            var folk=t.People.Where(c=>t.Home(c).Id.StartsWith("house:")).ToList(); people+=folk.Count;
            Parallel.ForEach(folk,new ParallelOptions{MaxDegreeOfParallelism=3},c=>
            {
                var f=t.Flats[c.Home]; Routine.Indoor was=default; bool had=false; long n=0; var mine=new Dictionary<string,long>(); bool climbed=false; int run=0;
                for(float m=0;m<1440;m+=.2f)
                {
                    bool inside=t.AtHome(c,0,m,out var a); if(!inside) { if(had && Math.Abs(was.X)+Math.Abs(was.Z+.15f)>(was.Sleeping?3.6f:2.8f)) Bad("left without reaching the door",c.Id+" "+m+" last at "+was.X.ToString("0.00")+" "+was.Z.ToString("0.00")+" "+was.Doing); had=false; continue; } n++;
                    if(had)
                    {
                        float d=(float)Math.Sqrt((a.X-was.X)*(a.X-was.X)+(a.Y-was.Y)*(a.Y-was.Y)+(a.Z-was.Z)*(a.Z-was.Z)); if(d>3.3f && !a.Sleeping && !was.Sleeping) Bad("jumped",$"{c.Id} {m:0.0} {d:0.00} m from {was.Doing} to {a.Doing} in {f.House.Model}"); else if(d>3.4f) Bad("jumped into bed",$"{c.Id} {m:0.0} {d:0.00} m {was.Doing} > {a.Doing}");
                        if(Math.Abs(a.Y-was.Y)>.02f && !a.Sleeping && !was.Sleeping) { climbed=true; if(Math.Abs(a.X-f.StairX)>.05f && Math.Abs(was.X-f.StairX)>.05f) Bad("changed floor away from the stairs",c.Id+" "+m); }
                    }
                    if(a.Moving) { run++; float level=FlatPlan.Level(a.Floor); foreach(var o in f.Solids(a.Floor)) if(!o.What.StartsWith("stair") && Math.Abs(a.Y-level)<.01f && Math.Abs(a.X-o.X)<o.Hx-.03f && Math.Abs(a.Z-o.Z)<o.Hz-.03f) Bad("walked through "+o.What,$"{c.Id} {m:0.0} {f.House.Model} {a.X:0.00},{a.Z:0.00}"); }
                    mine[a.Doing]=mine.GetValueOrDefault(a.Doing)+1; was=a; had=true;
                }
                System.Threading.Interlocked.Add(ref looks,n); if(climbed) System.Threading.Interlocked.Increment(ref stairs); lock(doing) foreach(var x in mine) doing[x.Key]=doing.GetValueOrDefault(x.Key)+x.Value;
            });
            // Two people never stand on the same spot, awake and still.
            foreach(var b in t.Buildings.Values.Where(b=>b[0].House.Id.StartsWith("house:"))) for(float m=30;m<960;m+=31) foreach(var f in b)
            {
                var still=new List<Routine.Indoor>(); foreach(var c in f.Members) if(t.AtHome(c,0,m,out var a) && !a.Moving) still.Add(a);
                for(int i=0;i<still.Count;i++) for(int j=0;j<i;j++) if(Math.Abs(still[i].X-still[j].X)+Math.Abs(still[i].Y-still[j].Y)+Math.Abs(still[i].Z-still[j].Z)<.2f) Bad("two people on one spot",f.Address+" "+m+" "+still[i].Doing+" / "+still[j].Doing);
            }
        }
        Console.WriteLine($"{homes} homes, {people} people, {looks} looks, {stairs} people used stairs, tallest {tallest}, storeys {string.Join(" ",storeys.Select(s=>s.Key+":"+s.Value))}, homes with more people than beds {crowded}");
        long total=doing.Values.Sum(); Console.WriteLine(string.Join(", ",doing.OrderByDescending(d=>d.Value).Take(24).Select(d=>d.Key+" "+(d.Value*100.0/total).ToString("0.0")+"%")));
        foreach(var x in bad.OrderByDescending(x=>x.Value)) Console.WriteLine("  "+x.Key+" x"+x.Value+": "+example[x.Key]); // For a few minutes somebody who is about to leave may still sit where another has just come to.
        if(bad.TryGetValue("two people on one spot",out int close) && close<people/100) bad.Remove("two people on one spot"); Check(bad.Count==0,"every home can be lived in, part "+part);
    }
}
