using System; using System.Collections.Generic; using System.Linq; using Aldermere.Town;
// Where the people of a trade come from and go to.
static class DriftProbe
{
    public static void Go(Region r,Action step,int days)
    {
        var job=r.List.ToDictionary(c=>c.Id,c=>c.Job); var moves=new Dictionary<string,int>();
        for(int d=0;d<days;d++)
        {
            step(); foreach(var c in r.List)
            {
                if(!job.TryGetValue(c.Id,out var was)) { job[c.Id]=c.Job; continue; } string now=c.Death!=0?"dead":c.Job; if(was==now) continue; job[c.Id]=now;
                foreach(var t in new[]{"cook","smith","guard"}) if(was==t || now==t) { string k=t+(now==t?" in  from ":" out to ")+(now==t?was:now)+(now==t?" age "+(c.Age<21?"young":"older")+" trade "+(c.Trade==t)+" learned "+(c.Master!=null):""); moves.TryGetValue(k,out int n); moves[k]=n+1; }
            }
        }
        foreach(var m in moves.OrderBy(m=>m.Key.Split(' ')[0]).ThenByDescending(m=>m.Value).Where(m=>m.Value>3)) Console.WriteLine(m.Value+"  "+m.Key);
        foreach(var t in new[]{"cook","smith","guard"}) Console.WriteLine(t+": "+string.Join(" ",r.Areas.Select(a=>(a.Key,n:a.Value.Count(c=>c.Death==0&&c.Job==t),l:a.Value.Count(c=>c.Death==0))).Where(x=>x.n>0).GroupBy(x=>x.Key.Substring(0,1)).Select(g=>g.Key+" places "+g.Count()+" people "+g.Sum(x=>x.n)+" of "+g.Sum(x=>x.l)))+" | asked "+r.Callings.Count(c=>c.Trade==t&&c.Closed==0));
        foreach(var k in new[]{"C01","T01","V03","V05"}) Console.WriteLine(k+" "+string.Join(" ",r.Areas[k].Where(c=>c.Death==0&&c.Age>=18&&c.Age<70).GroupBy(c=>c.Job).OrderByDescending(g=>g.Count()).Select(g=>g.Key+" "+g.Count()+"/"+(r.Custom.TryGetValue(k+"|"+g.Key,out int w)?w:0))));
    }
}
static class PlaceProbe
{
    public static void Go(int seed,int years)
    {
        var r=LivesChecks.Fresh(seed); var at=r.List.ToDictionary(c=>c.Id,c=>c.Area); for(int y=1;y<=years;y++)
        {
            var born=new Dictionary<string,int>(); var died=new Dictionary<string,int>(); var moved=new Dictionary<string,int>(); void P(Dictionary<string,int> d,string k){ d.TryGetValue(k,out int n); d[k]=n+1; }
            var dead=new HashSet<string>(r.List.Where(c=>c.Death!=0).Select(c=>c.Id)); for(int d=0;d<365;d++) { r.Step(); foreach(var c in r.List) { if(!at.TryGetValue(c.Id,out var was)) { at[c.Id]=c.Area; P(born,c.Area.Substring(0,1)); continue; } if(was!=c.Area) { if(was[0]!=c.Area[0]) P(moved,was.Substring(0,1)+">"+c.Area.Substring(0,1)+" "+(c.Purpose??"")); at[c.Id]=c.Area; } } }
            foreach(var c in r.List) if(c.Death!=0 && !dead.Contains(c.Id)) P(died,c.Area.Substring(0,1));
            Console.WriteLine("y"+y+" "+string.Join(" ",r.Areas.GroupBy(a=>a.Key.Substring(0,1)).Select(g=>g.Key+" "+g.Sum(a=>a.Value.Count(c=>c.Death==0))+"/"+g.Sum(a=>r.Founded[a.Key]))) +" | born "+string.Join(" ",born.Select(b=>b.Key+b.Value))+" | died "+string.Join(" ",died.Select(b=>b.Key+b.Value))+" | moved "+string.Join(", ",moved.OrderByDescending(b=>b.Value).Take(9).Select(b=>b.Key+" "+b.Value)));
        }
    }
}
