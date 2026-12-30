using System;
using System.IO;
using System.Linq;

namespace Aldermere.Minds
{
    static class Program
    {
        public static World Run(int days, Action<World> change = null, int seed = 1459)
        {
            var w = new World(new Setup { Folder = Path.Combine(AppContext.BaseDirectory, "Data"), Seed = seed, Change = change });
            w.Advance(days * World.Day); return w;
        }
        static void Main(string[] args)
        {
            int days = args.Length > 0 && int.TryParse(args[0], out var d) ? d : 60;
            if (args.Contains("compare")) { Trials.Compare(); return; }
            if (args.Contains("check")) { Checks.Verify(args[Array.IndexOf(args, "check") + 1]); return; }
            int pick = Array.IndexOf(args, "case"); // for example: 6 Isabel 3 case 7
            var w = Run(days, pick < 0 ? null : Trials.Cases[int.Parse(args[pick + 1])].Value); Report.Town(w);
            if (args.Length > 1) Report.Why(w, args[1], args.Length > 2 ? int.Parse(args[2]) : 2);
        }
    }
    static class Report
    {
        // Every decision with the choices that lost, so a strange act can be explained.
        public static void Why(World w, string name, int days)
        {
            foreach (var d in w.Decisions.Where(d => d.Who.First == name && d.Minute < days * World.Day && d.Chosen.Verb != "sleep"))
                Console.WriteLine(World.Stamp(d.Minute) + "  [" + d.Chosen.Goal + "] " + d.Chosen.Way + " " + d.Chosen.Score + "  -> " + d.Result
                    + (d.Rejected.Count == 0 ? "" : "   | not: " + string.Join(", ", d.Rejected.Select(r => r.Way + " " + r.Score))));
        }
        public static void Town(World w)
        {
            Console.WriteLine("Day " + w.Now / World.Day + "  coins held by residents " + w.People.Sum(p => w.Has(p, World.Copper)));
            Console.WriteLine("Name            Coins Meals/day Hungry% Worst Owes  What they spent decisions on");
            foreach (var p in w.People)
            {
                var goals = w.Decisions.Where(x => x.Who == p).GroupBy(x => x.Chosen.Goal).OrderByDescending(g => g.Count()).Select(g => g.Key + " " + g.Count());
                Console.WriteLine(p.Name.PadRight(15) + w.Has(p, World.Copper).ToString().PadLeft(6) + (p.Meals * 10 / Math.Max(1, w.Now / World.Day) / 10.0).ToString("F1").PadLeft(8)
                    + (p.HungryTicks * 100 / Math.Max(1, w.Now / World.Tick)).ToString().PadLeft(8) + p.WorstHunger.ToString().PadLeft(7) + p.Arrears.ToString().PadLeft(5) + "   " + string.Join(", ", goals));
            }
            Console.WriteLine(string.Join("; ", w.Counts.Select(c => c.Key + " " + c.Value)));
            foreach (var p in w.People)
                Console.WriteLine(p.First.PadRight(8) + "feels closest to " + string.Join(", ", p.Bonds.OrderByDescending(b => b.Value.Warmth).Take(2).Select(b => b.Key.First + " " + b.Value.Warmth))
                    + " / coolest to " + string.Join(", ", p.Bonds.OrderBy(b => b.Value.Warmth).Take(2).Select(b => b.Key.First + " " + b.Value.Warmth)) + " / trusts least " + p.Bonds.OrderBy(b => b.Value.Trust).Select(b => b.Key.First + " " + b.Value.Trust).First());
            Console.WriteLine("Promises: " + string.Join("; ", w.Promises.GroupBy(x => x.Kind + " " + x.State).OrderBy(g => g.Key).Select(g => g.Key + " " + g.Count())));
        }
    }
}
