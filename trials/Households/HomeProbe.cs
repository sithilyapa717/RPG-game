using System;
using System.Linq;
using System.Collections.Generic;
using Aldermere.Town;
// How many families and people share each house, by model, and which other buildings people spend time inside.
static class HomeProbe
{
    public static void Go()
    {
        var plans=LivesChecks.Plans(); var r=LivesChecks.Fresh(1459); var rows=new List<(string model,int fam,int people,int most,string area,float hx,float hz)>(); var empty=new Dictionary<string,int>();
        foreach(var p in plans)
        {
            var t=new Routine(p,r); foreach(var b in t.Buildings) { var s=p.Sites[b.Key]; rows.Add((s.Model,b.Value.Count,b.Value.Sum(f=>f.Members.Count),b.Value.Max(f=>f.Members.Count),p.Area,s.Hx,s.Hz)); }
            foreach(var s in p.Sites.Values.Where(s=>s.Role=="home"&&!t.Buildings.ContainsKey(s.Id))) empty[s.Model]=empty.GetValueOrDefault(s.Model)+1;
        }
        foreach(var g in rows.GroupBy(x=>(x.model.TrimEnd('1','2','3','4','5'),x.area=="C01")).OrderBy(g=>g.Key)) Console.WriteLine($"{g.Key} {g.First().hx}x{g.First().hz} houses {g.Count()} families {string.Join(" ",g.GroupBy(x=>x.fam).OrderBy(x=>x.Key).Select(x=>x.Key+":"+x.Count()))} | biggest family {g.Max(x=>x.most)} people {g.Average(x=>x.people):0.0}");
        Console.WriteLine("empty "+string.Join(" ",empty.Select(e=>e.Key+" "+e.Value)));
        Console.WriteLine("roles "+string.Join(" ",plans.SelectMany(p=>p.Sites.Values).GroupBy(s=>s.Role+"/"+s.Model).OrderByDescending(g=>g.Count()).Select(g=>g.Key+" "+g.Count()+$" {g.First().Hx:0.#}x{g.First().Hz:0.#};")));
    }
}
