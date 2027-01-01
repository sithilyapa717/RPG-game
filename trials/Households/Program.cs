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
        if(args.FirstOrDefault()=="hearths"){if(args.Length>3) HearthChecks.Days(int.Parse(args[1]),int.Parse(args[2]),int.Parse(args[3])); else if(args.Length>2) HearthChecks.Ways(args[1],int.Parse(args[2])); else HearthChecks.Days(int.Parse(args[1]));return;}
        if(args.FirstOrDefault()=="oldsave"){HearthChecks.Old(args[1]);return;}
        if(args.FirstOrDefault()=="wall"){WallChecks.Go();return;}
        if(args.FirstOrDefault()=="purpose"){PurposeChecks.Go(args.Length>1?int.Parse(args[1]):1);return;}
        if(args.FirstOrDefault()=="talks"){TalkChecks.Go(args.Length>1?int.Parse(args[1]):1,args.Length>2?int.Parse(args[2]):0,args.Length>3?int.Parse(args[3]):0);return;}
        if(args.FirstOrDefault()=="runa"){RunaProbe.Go(int.Parse(args[1]));return;}
        if(args.FirstOrDefault()=="samelives"){LivesChecks.Same(args[1]);return;}
        if(args.FirstOrDefault()=="drift"){var r=LivesChecks.Fresh(int.Parse(args[1])); int from=int.Parse(args[2])*365; for(int d=0;d<from;d++) r.Step(); DriftProbe.Go(r,r.Step,int.Parse(args[3])*365);return;}
        if(args.FirstOrDefault()=="places_"){PlaceProbe.Go(int.Parse(args[1]),int.Parse(args[2]));return;}
        if(args.FirstOrDefault()=="shock"){ShockChecks.Run(args[1],int.Parse(args[2]),int.Parse(args[3]),args.Length<5);return;}
        if(args.FirstOrDefault()=="people"){ShockChecks.People(int.Parse(args[1]));return;}
        if(args.FirstOrDefault()=="homes"){HomeProbe.Go();return;}
        if(args.FirstOrDefault()=="indoors"){IndoorChecks.Go(int.Parse(args[1]),int.Parse(args[2]));return;}
        if(args.FirstOrDefault()=="lives"){LivesChecks.Compare(args.Length>1?int.Parse(args[1]):3,args.Length>2);return;}
        if(args.FirstOrDefault()=="livescost"){LivesProbe.Plan(args.Length>1?int.Parse(args[1]):6);return;}
        if(args.FirstOrDefault()=="journey"){JourneyChecks.Run();return;}
        if(args.FirstOrDefault()=="fair"){JourneyChecks.Fair();return;}
        if(args.FirstOrDefault()=="houses"){HousingChecks.Run(args.Length>1?int.Parse(args[1]):1459,args.Length>2?int.Parse(args[2]):3);return;}
        if(args.FirstOrDefault()=="saving"){HousingChecks.Saving(args.Length>1?int.Parse(args[1]):1459,args.Length>2?int.Parse(args[2]):25,args.Length>3?int.Parse(args[3]):12);return;}
        if(args.FirstOrDefault()=="places"){SettlementChecks.Run(args.Length>1?int.Parse(args[1]):0,args.Length>2?int.Parse(args[2]):1);return;}
        if(args.FirstOrDefault()=="whywalk"){WalkChecks.Why(args[1]);return;}
        if(args.FirstOrDefault()=="around"){WalkChecks.Around(args[1],float.Parse(args[2],System.Globalization.CultureInfo.InvariantCulture),float.Parse(args[3],System.Globalization.CultureInfo.InvariantCulture));return;}
        if(args.FirstOrDefault()=="doors"){WalkChecks.Doors(args[1]);return;}
        if(args.FirstOrDefault()=="drawdoor"){WalkChecks.Draw(args[1],args[2]);return;}
        if(args.FirstOrDefault()=="lively"){WalkChecks.Streets(args[1]);return;}
        if(args.FirstOrDefault()=="jobs"){WalkChecks.Jobs(args.Skip(1).ToArray());return;}
        if(args.FirstOrDefault()=="walls"){bool city=args.Length<3;WalkChecks.Run(city?0:int.Parse(args[1]),city?1:int.Parse(args[2]),city);return;}
        if(args.FirstOrDefault()=="spots"){bool city=args.Length<3;WalkChecks.Spots(city?0:int.Parse(args[1]),city?1:int.Parse(args[2]),city);return;}
        if(args.FirstOrDefault()=="crimes"){if(args.Length==1) CrimeChecks.Cases(); else if(args[1]=="long") CrimeChecks.Long(int.Parse(args[2])); else CrimeChecks.Live(int.Parse(args[1]),int.Parse(args[2]),args.Length>3 && args[3]!="-"?args[3]:null,args.Length>4?args[4]:null);return;}
        if(args.FirstOrDefault()=="leaps"){WalkChecks.Leaps(args.Skip(1).ToArray());return;}
        if(args.FirstOrDefault()=="feet"){PedestrianChecks.Run();return;}
        if(args.FirstOrDefault()=="street"){NetworkChecks.Street();return;}
        if(args.FirstOrDefault()=="years"){NetworkChecks.Years(int.Parse(args[1]),args.Length>2?int.Parse(args[2]):10);return;}
        if(args.FirstOrDefault()=="choices"){NetworkChecks.Choices();return;}
        if(args.FirstOrDefault()=="reserve"){NetworkChecks.Reserve();return;}
        if(args.FirstOrDefault()=="opening"){NetworkChecks.Opening();return;}
        if(args.FirstOrDefault()=="season"){NetworkChecks.Season(args.Length>1?int.Parse(args[1]):120);return;}
        if(args.FirstOrDefault()=="network"){NetworkChecks.Run();return;}
        if(args.FirstOrDefault()=="land"){LandChecks.Run();return;}
        if(args.FirstOrDefault()=="plans"){PlanningChecks.Run();return;}
        if(args.FirstOrDefault()=="decade"){EstateChecks.Decade(args.Length>1?int.Parse(args[1]):1459,args.Length>2?int.Parse(args[2]):10);return;}
        if(args.FirstOrDefault()=="compare"){EstateChecks.Compare();return;}
        if(args.FirstOrDefault()=="bench"){EstateChecks.Bench(args.Length>1?int.Parse(args[1]):1459);return;}
        if(args.FirstOrDefault()=="estate"){EstateChecks.Run();return;}
        if(args.FirstOrDefault()=="check"){Checks.Run();return;}
        World w;
        if(args.Contains("linked"))
        {
            var folder=System.IO.Path.Combine(AppContext.BaseDirectory,"Town");
            w=new World(folder,1459);
            w.StartEstate(folder,1459);
        }
        else { w=New(); w.EnableSchools(); }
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
        foreach(var kid in w.Children)
            Console.WriteLine($"{kid.Name} fee {kid.PaidFee} sponsor {kid.Sponsor??""} private classes {kid.ExtraClasses} relief {kid.ReliefMeals} supervised {kid.AwakeTicks-kid.AloneTicks}/{kid.AwakeTicks}");
        Console.WriteLine($"New local scholars {w.Children.Count(c=>c.Terms>0)} deaths {w.LocalDeaths} aid {w.NeighbourAid}");
        foreach(var c in w.Children.Where(x=>x.Missing || x.Bereaved))
            Console.WriteLine($"{c.Name} guardian {c.Guardian?.Name??"none"} distress {c.Distress} memories {string.Join(", ",c.Memories.Select(m=>m.Minute+" "+m.Event))}");
        Console.WriteLine($"Tutorials reassigned by patrons {w.Displacements}");
        Console.WriteLine(string.Join(", ",w.Counts.Select(x=>x.Key+" "+x.Value)));
    }
}
