using System;
using System.Linq;
using Aldermere.Town;

static class Program
{
    public static World New(int seed=1459)
    {
        var w=new World(System.IO.Path.Combine(AppContext.BaseDirectory,"Town"),seed);
        w.SetUpHomes(System.IO.Path.Combine(AppContext.BaseDirectory,"Town"));
        return w;
    }
    static void Main(string[] args)
    {
        if(args.FirstOrDefault()=="plans"){PlanningChecks.Run();return;}
        if(args.FirstOrDefault()=="decade"){EstateChecks.Decade(args.Length>1?int.Parse(args[1]):1459,args.Length>2?int.Parse(args[2]):10);return;}
        if(args.FirstOrDefault()=="compare"){EstateChecks.Compare();return;}
        if(args.FirstOrDefault()=="bench"){EstateChecks.Bench(args.Length>1?int.Parse(args[1]):1459);return;}
        if(args.FirstOrDefault()=="estate"){EstateChecks.Run();return;}
        if(args.FirstOrDefault()=="check"){Checks.Run();return;}
        var w=New();
        w.EnableSchools();
        if(args.Contains("loss")) w.MissingTurners();
        if(args.Contains("court")) w.CourtScenario();
        int days=args.Length>0?int.Parse(args[0]):8;
        w.AdvanceHomes(days*World.Day);
        Console.WriteLine($"{days} days / {w.People.Count} decision makers / {w.Children.Count} dependents");
        foreach(var p in w.People)
        {
            var l=w.Lives[p.Id];
            Console.WriteLine($"{p.Name,-18} health {l.Health,3}  fed self {p.Meals,3}  supplied {l.Supplied,3}  visits {l.Visits,3}  leisure {l.Breaks,3}  sacrifices {l.Sacrifices}  hunger ticks {p.HungryTicks}");
        }
        foreach(var c in w.Children)
            Console.WriteLine($"{c.Name,-18} age {c.Age,2}  health {c.Health,3} meals {c.Meals,3} hunger ticks {c.HungryTicks,4}  {c.Preference} practice {c.Practice} {c.Apprenticeship} terms {c.Terms} returns {c.Returns} lessons {c.Lessons} skipped {c.Skipped} intellect {c.Intelligence} magic {c.Magic} sword {c.Sword} merit {c.Merit} tutorials {c.Tutorials}/{c.Invitations} last rank {c.LastRank} score {c.LastScore} at {(c.Campus==""?"home":c.Campus)} care by {string.Join(" and ",c.Parents.Select(p=>p.First))}");
        foreach(var c in w.Children.Where(x=>x.Missing || x.Bereaved))
            Console.WriteLine($"{c.Name} guardian {c.Guardian?.Name??"none"} distress {c.Distress} memories {string.Join(", ",c.Memories.Select(m=>m.Minute+" "+m.Event))}");
        Console.WriteLine($"Tutorials reassigned by patrons {w.Displacements}");
        Console.WriteLine(string.Join(", ",w.Counts.Select(x=>x.Key+" "+x.Value)));
    }
}
