using System;
using System.IO;
using System.Linq;
using Aldermere.Town;

static class Program
{
    public static string Folder => System.IO.Path.Combine(AppContext.BaseDirectory, "Town");
    public static World Run(int days, Action<World> change = null, int seed = 1459) { var w = new World(Folder, seed, change); w.Advance(days * World.Day); return w; }
    static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "check") return Checks.Run(args.Length > 1 ? args[1] : null);
        int days = args.Length > 0 && int.TryParse(args[0], out var d) ? d : 60;
        if (args.Contains("same")) // one number for a whole story, to compare with the same run inside Unity
        {
            var x = Run(days); int h = 17; unchecked { foreach (var l in x.Log.Concat(x.Decisions.Select(z => z.Minute + z.Who.Id + z.Chosen.Way + z.Chosen.Score + z.Result))) foreach (char c in l) h = h * 31 + c; }
            Console.WriteLine(x.Log.Count + " events, " + x.Decisions.Count + " choices, " + h); return 0;
        }
        if (args.Contains("seeds"))
        {
            foreach (int seed in new[] { 1459, 1, 2, 3, 4, 5 })
            {
                var x = Run(days, null, seed); Console.WriteLine("seed " + seed + "  worst " + x.People.Min(p => p.WorstHunger) + "  hungry quarter-hours " + x.People.Sum(p => p.HungryTicks) + "  poor " + string.Join(",", x.People.Where(p => x.Has(p, World.Copper) < 5).Select(p => p.First)));
                Console.WriteLine("   " + string.Join("; ", x.Counts.Select(c => c.Key + " " + c.Value)));
            }
            return 0;
        }
        if (args.Contains("at")) // what one person is weighing at one moment: at <name> <minute>
        {
            var x = new World(Folder); x.Advance(int.Parse(args[args.Length - 1])); var p = x.People.First(q => q.First == args[args.Length - 2]);
            Console.WriteLine(World.Stamp(x.Now) + " at " + p.At + " food " + p.Full + " rest " + p.Rest + " company " + p.Company + " | " + string.Join(", ", x.Price.Keys.Concat(new[] { World.Copper }).Where(i => x.Has(p, i) > 0).Select(i => i + " " + x.Has(p, i))));
            foreach (var o in x.Weigh(p).Take(25)) Console.WriteLine(o.Score + " (" + o.Urge + ") " + o.Way);
            Console.WriteLine("refused: " + string.Join(", ", p.Refused.Where(r => r.Value > x.Now).Select(r => r.Key + " until " + World.Stamp(r.Value)))); return 0;
        }
        if (args.Contains("setbacks"))
        {
            var x = Run(days); foreach (var g in x.Decisions.Where(d => d.Result == "failed: " + args[2]).GroupBy(d => (args.Contains("who") ? d.Who.First + " " : "") + d.Chosen.Verb + " at " + x.Places[d.Chosen.Place].Label).OrderByDescending(g => g.Count()).Take(18)) Console.WriteLine(g.Count() + "  " + g.Key + "   hours " + string.Join(",", g.GroupBy(d => (d.Minute / 60 + 6) % 24).OrderByDescending(h => h.Count()).Take(4).Select(h => h.Key + "h:" + h.Count()))); return 0;
        }
        var w = Run(days); Report.Town(w);
        if (args.Contains("log")) foreach (var l in w.Log.Take(args.Length > 2 ? int.Parse(args[2]) : 60)) Console.WriteLine(l);
        else if (args.Length > 1) Report.Why(w, args[1], args.Length > 2 ? int.Parse(args[2]) : 1);
        return 0;
    }
}
static class Report
{
    public static void Why(World w, string name, int days)
    {
        foreach (var d in w.Decisions.Where(d => d.Who.First == name && d.Minute < days * World.Day && d.Chosen.Verb != "sleep"))
            Console.WriteLine(World.Stamp(d.Minute) + "  [" + d.Chosen.Goal + "] " + d.Chosen.Way + " " + d.Chosen.Score + "  -> " + d.Result + (d.Rejected.Count == 0 ? "" : "   | not: " + string.Join(", ", d.Rejected.Select(r => r.Way + " " + r.Score))));
    }
    public static void Town(World w)
    {
        int days = Math.Max(1, w.Now / World.Day);
        Console.WriteLine("Day " + w.Now / World.Day + "  coins " + w.People.Sum(p => w.Has(p, World.Copper)));
        foreach (var p in w.People)
            Console.WriteLine(p.Name.PadRight(14) + w.Has(p, World.Copper).ToString().PadLeft(5) + "c meals " + (p.Meals / (double)days).ToString("F1") + " hungry " + p.HungryTicks * 100 / Math.Max(1, w.Now / World.Tick) + "% worst " + p.WorstHunger + " owes " + p.Arrears
                + " | goals " + string.Join("; ", p.Ambitions.Select(a => a.Kind + (a.DoneAt >= 0 ? " done day " + a.DoneAt / World.Day : " " + a.Progress + "/" + a.Target))) + " | " + string.Join(", ", w.Decisions.Where(x => x.Who == p).GroupBy(x => x.Chosen.Goal).OrderByDescending(g => g.Count()).Take(8).Select(g => g.Key + " " + g.Count())));
        Console.WriteLine(string.Join("; ", w.Counts.Select(c => c.Key + " " + c.Value)));
        Console.WriteLine("Promises: " + string.Join("; ", w.Promises.GroupBy(x => x.Kind + " " + x.State).OrderBy(g => g.Key).Select(g => g.Key + " " + g.Count())));
    }
}
