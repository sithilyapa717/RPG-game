using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Aldermere.Town;

// Every check compares runs of the same rules. No check tells a resident what to do.
static class Checks
{
    const int Day = World.Day;
    sealed class Result { public string Group, Text; public bool Ok; }
    static Person Of(World w, string name) => w.People.First(p => p.First == name);
    static int N(World w, string key) => w.Counts.Where(c => c.Key.StartsWith(key, StringComparison.Ordinal)).Sum(c => c.Value);
    static World New(Action<World> change = null, int seed = 1459) => new World(Program.Folder, seed, change);
    static IEnumerable<Decision> By(World w, string name) => w.Decisions.Where(d => d.Who.First == name);
    static int Until(World w, Func<bool> done, int limit) { int start = w.Now; while (!done() && w.Now - start < limit) w.Advance(1); return w.Now - start; }

    // Everything that happened and everything that is currently true.
    public static string Digest(World w)
    {
        var b = new StringBuilder(); foreach (var l in w.Log) b.AppendLine(l);
        foreach (var d in w.Decisions) b.Append(d.Minute).Append(d.Who.Id).Append(d.Chosen.Way).Append(d.Chosen.Score).Append(d.Result).AppendLine();
        foreach (var p in w.People)
        {
            b.Append(p.Id).Append(p.At).Append(p.Full).Append('/').Append(p.Rest).Append('/').Append(p.Company).Append('/').Append(p.Until).Append(string.Join(",", w.Price.Keys.Select(i => w.Has(p, i)))).Append(w.Has(p, World.Copper));
            foreach (var f in p.Facts.Values) b.Append(f.Key).Append(f.Value).Append(f.SeenAt); foreach (var q in w.People) if (q != p) { var x = p.Toward(q); b.Append(x.Trust).Append(x.Warmth).Append(x.Owed); }
        }
        foreach (var t in w.Things) b.Append(t.Id).Append(string.Join(",", t.Users.Select(u => u.Id))); foreach (var p in w.Places.Values) b.Append(p.Locked);
        using (var h = SHA256.Create()) return BitConverter.ToString(h.ComputeHash(Encoding.UTF8.GetBytes(b.ToString())));
    }

    static readonly Dictionary<string, Func<IEnumerable<(string, bool)>>> Groups = new Dictionary<string, Func<IEnumerable<(string, bool)>>>
    {
        ["survive"] = Survive, ["save"] = Save, ["goals"] = Goals, ["theft"] = Theft, ["door"] = Door, ["anvil"] = Anvil, ["merchant"] = MerchantVisit, ["road"] = Road, ["objects"] = Objects, ["order"] = Order
    };
    public static int Run(string only)
    {
        var all = new List<Result>();
        Parallel.ForEach(Groups.Where(g => only == null || g.Key == only), new ParallelOptions { MaxDegreeOfParallelism = Math.Max(2, Environment.ProcessorCount / 2) }, g =>
        {
            var mine = new List<Result>();
            try { foreach (var (text, ok) in g.Value()) mine.Add(new Result { Group = g.Key, Text = text, Ok = ok }); }
            catch (Exception e) { mine.Add(new Result { Group = g.Key, Text = "crashed: " + e, Ok = false }); }
            lock (all) all.AddRange(mine);
        });
        foreach (var r in all.OrderBy(r => Groups.Keys.ToList().IndexOf(r.Group))) Console.WriteLine((r.Ok ? "PASS  " : "FAIL  ") + r.Group.PadRight(9) + r.Text);
        Console.WriteLine(all.Count(r => r.Ok) + " of " + all.Count + " checks pass");
        return all.All(r => r.Ok) ? 0 : 1;
    }

    static IEnumerable<(string, bool)> Survive()
    {
        var runs = new[] { 1459, 1, 2, 3, 4, 5 }.AsParallel().WithDegreeOfParallelism(3).Select(s => { var w = New(null, s); w.Advance(60 * Day); return w; }).ToList();
        int hungry = runs.Sum(w => w.People.Sum(p => p.HungryTicks)), ticks = 6 * 12 * 60 * 96;
        yield return ("sixty days on six seeds, badly hungry " + hungry + " of " + ticks + " quarter-hours, goods and coins balanced every quarter-hour", hungry < ticks / 200);
        yield return ("work goes on to the end (promises kept in the last ten days: " + string.Join(", ", runs.Select(w => w.Promises.Count(p => p.State == PromiseState.Kept && p.Made > 50 * Day))) + ")", runs.All(w => w.Promises.Count(p => p.State == PromiseState.Kept && p.Made > 50 * Day) > 10));
        yield return ("different seeds give different stories", runs.Select(Digest).Distinct().Count() == 6);
        var a = New(); a.Advance(8 * Day); var b = New(); for (int i = 0; i < 8 * Day; i++) b.Advance(1);
        yield return ("one long wait and minute-by-minute play give the same story", Digest(a) == Digest(b));
    }

    static IEnumerable<(string, bool)> Save()
    {
        string folder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "aldermere-save-check-" + Guid.NewGuid().ToString("N")); Directory.CreateDirectory(folder);
        try
        {
            const int end = 24 * Day; var files = new List<string>(); int travelling = 0, working = 0, road = 0;
            var straight = New(w => { }); 
            foreach (int at in new[] { 0, 1, 37, 191 }.Concat(Enumerable.Range(1, 28).Select(i => i * 1187)).Where(x => x < end))
            {
                straight.Advance(at - straight.Now); string f = System.IO.Path.Combine(folder, at + ".save"); straight.Save(f); files.Add(f);
                travelling += straight.People.Count(p => p.Travelling); working += straight.People.Count(p => p.Station != null && p.Working); road += straight.People.Count(p => p.At == "road");
            }
            straight.Advance(end - straight.Now); string want = Digest(straight);
            int same = files.AsParallel().WithDegreeOfParallelism(3).Count(f => { var w = World.Load(f); w.Advance(end - w.Now); return Digest(w) == want; });
            yield return (same + " of " + files.Count + " loaded games continue identically (saves caught " + travelling + " people walking, " + working + " at work, " + road + " on the far road)", same == files.Count && travelling > 0 && working > 0 && road > 0);
            var chain = New(); string one = System.IO.Path.Combine(folder, "chain.save"); while (chain.Now < end) { chain.Advance(Math.Min(1511, end - chain.Now)); chain.Save(one); chain = World.Load(one); }
            yield return ("saving and loading again and again changes nothing", Digest(chain) == want);
            var bytes = File.ReadAllBytes(one); File.WriteAllBytes(one, bytes.Take(bytes.Length / 2).ToArray()); bool refused = false; try { World.Load(one); } catch (Exception) { refused = true; }
            yield return ("a damaged save is refused (a good one is " + bytes.Length / 1024 + " KB)", refused);
        }
        finally { Directory.Delete(folder, true); }
    }

    static IEnumerable<(string, bool)> Goals()
    {
        var w = New(); w.Advance(60 * Day); var none = New(x => { foreach (var p in x.People) p.Ambitions.Clear(); }); none.Advance(60 * Day);
        var first = w.People.Select(p => p.Ambitions[0]).ToList(); var done = first.Where(a => a.DoneAt >= 0).ToList();
        yield return (done.Count + " of 12 first goals reached, between day " + done.Min(a => a.DoneAt) / Day + " and day " + done.Max(a => a.DoneAt) / Day + ", the rest still being worked on", done.Count >= 4 && done.Max(a => a.DoneAt) > 14 * Day);
        yield return ("people act on their goals (" + w.Decisions.Count(d => d.Chosen.Goal == "dream") + " choices) and pick new ones afterwards", w.Decisions.Count(d => d.Chosen.Goal == "dream") > 50 && w.People.Any(p => p.Ambitions.Count > 1));
        var tenn = Of(w, "Tenn"); yield return ("Tenn learnt from Runa and can now do harder work (skill " + tenn.Skill("smith") + ", without the goal " + Of(none, "Tenn").Skill("smith") + ")", tenn.Skill("smith") == 2 && Of(none, "Tenn").Skill("smith") == 1);
        int extra = w.Things.Count - none.Things.Count; yield return (extra + " new workstations were bought from savings and stand in the world", extra >= 1);
    }

    static IEnumerable<(string, bool)> Theft()
    {
        Func<int, int> thefts = honest => new[] { 1, 2, 3 }.Sum(s => { var x = New(y => { foreach (var p in y.People) p.Honest = honest; }, s); x.Advance(25 * Day); return x.Crimes.Count(c => c.Thief != c.Victim); });
        int crooked = thefts(0), saints = thefts(100);
        yield return ("honesty matters: " + crooked + " thefts among the dishonest, " + saints + " among the very honest", crooked > 5 && saints == 0);
        // Somebody takes Runa's tool at night. What she does next is her choice.
        var calm = New(); calm.Advance(12 * Day); var w = New(); w.Advance(Day + 1200); bool took = w.Take(Of(w, "Frida"), Of(w, "Runa"), "tool", 1);
        w.Advance(12 * Day - w.Now); var runa = Of(w, "Runa");
        yield return ("Runa finds her tool gone and looks for answers (" + string.Join("; ", By(w, "Runa").Where(d => d.Chosen.Goal == "justice").Select(d => d.Chosen.Way).Distinct().Take(3)) + ")", took && runa.Wrongs.Count == 1 && By(w, "Runa").Any(d => d.Chosen.Goal == "justice"));
        yield return ("she gets working again (" + string.Join("; ", By(w, "Runa").Where(d => d.Chosen.Item == "tool" && d.Minute > Day + 1200).Select(d => d.Chosen.Way).Distinct().Take(3)) + ")", By(w, "Runa").Any(d => d.Minute > Day + 1200 && d.Chosen.Verb == "make" && d.Chosen.Recipe.Tool && d.Result == "done"));
        yield return ("the theft changes other people's days too", By(w, "Tenn").Select(d => d.Chosen.Way).SequenceEqual(By(calm, "Tenn").Select(d => d.Chosen.Way)) == false);
        var ends = new SortedDictionary<string, int>(StringComparer.Ordinal);
        foreach (int hour in new[] { 480, 1200 }) foreach (var thief in new[] { "Frida", "Tenn", "Isabel", "Antony" }) foreach (int seed in new[] { 1459, 7, 8 }) // by day and by night
        {
            var x = New(null, seed); x.Advance(Day + hour); x.Take(Of(x, thief), Of(x, "Runa"), "tool", 1); x.Advance(8 * Day); bool any = false;
            foreach (var k in x.Counts.Keys.Where(k => k.StartsWith("thief ") || k == "false accusation" || k == "theft quietly returned" || k == "theft reported" || k.StartsWith("witness"))) { ends.TryGetValue(k, out var n); ends[k] = n + 1; any = true; }
            if (!any) { ends.TryGetValue("never solved", out var n); ends["never solved"] = n + 1; }
        }
        yield return ("the same theft by four people, by day and by night, ends differently: " + string.Join(", ", ends.Select(e => e.Key + " " + e.Value)), ends.Count >= 4);
    }

    static IEnumerable<(string, bool)> Door()
    {
        var ways = new HashSet<string>(); int worked = 0, runs = 0; var firsts = new List<string>();
        foreach (var keyless in new[] { false, true }) foreach (int seed in new[] { 1459, 2 })
        {
            // Runa has lost her key. In the second case nobody else has one either.
            var w = New(x => { x.Places["forge"].Locked = true; Of(x, "Runa").Keys.Remove("forge"); if (keyless) foreach (var p in x.People) p.Keys.Remove("forge"); }, seed);
            w.Advance(3 * Day); runs++;
            foreach (var d in By(w, "Runa").Concat(By(w, "Tenn")).Where(d => d.Chosen.Block != null)) ways.Add(d.Chosen.Way);
            firsts.Add(string.Join(" > ", By(w, "Runa").Where(d => d.Chosen.Block != null || d.Result.EndsWith("locked")).Select(d => d.Chosen.Way).Take(3)));
            if (By(w, "Runa").Any(d => d.Chosen.Verb == "make" && d.Chosen.Place == "forge" && d.Result == "done")) worked++;
        }
        yield return ("a locked workshop is dealt with in different ways: " + string.Join("; ", ways), ways.Count >= 2);
        yield return ("Runa is working at the forge again within three days in " + worked + " of " + runs + " cases", worked == runs);
        int hard = 0; foreach (int seed in Enumerable.Range(20, 10)) { var x = New(y => { foreach (var q in y.Places.Values) if (q.Door) q.Locked = true; foreach (var p in y.People) p.Keys.RemoveWhere(k => !k.StartsWith("home:")); }, seed); x.Advance(4 * Day); hard += x.People.Count(p => p.Meals >= 4); }
        yield return ("ten towns with every workplace locked and all keys lost still feed " + hard + " of 120 people", hard >= 114);
        var night = New(); bool shut = false; Until(night, () => shut |= night.Clock > 60 && night.Clock < 180 && night.Places["home:" + Of(night, "Emmet").Household].Locked, 2 * Day);
        yield return ("careful people lock up at night", shut);
    }

    static IEnumerable<(string, bool)> Anvil()
    {
        var w = New(x => { foreach (var n in new[] { "Runa", "Tenn" }) { x.Open(Of(x, n).Box, "iron", 12); x.Open(Of(x, n).Box, "rivet", 6); } }); int peak = 0, waits = 0, both = 0;
        for (int i = 0; i < 8 * Day; i++)
        {
            w.Advance(1); var anvils = w.Things.Where(t => t.Can.Contains("shape") && t.Place == "forge").ToList(); peak = Math.Max(peak, anvils.Max(a => a.Users.Count));
            waits += w.People.Count(p => p.Waiting); if (Of(w, "Runa").Working && Of(w, "Tenn").Working) both++;
        }
        int queued = w.Decisions.Count(d => d.Chosen.Verb == "queue");
        yield return ("one anvil never has two users, though both smiths worked at once for " + both + " minutes", peak == 1 && both > 0);
        yield return ("people wait for each other (" + waits + " minutes) or queue and try again (" + queued + " times)", waits > 0 || queued > 0);
        yield return ("both still finish work", new[] { "Runa", "Tenn" }.All(n => By(w, n).Any(d => d.Chosen.Verb == "make" && d.Result == "done")));
    }

    static IEnumerable<(string, bool)> MerchantVisit()
    {
        // A merchant knocks at the stall while its keeper sleeps there. First exhausted, then only dozing.
        World tired = null, light = null;
        foreach (var deep in new[] { true, false })
        {
            var x = New(y => { var a = Of(y, "Antony"); a.At = "square"; a.Rest = deep ? 40 : 460; a.Full = 200; foreach (var o in y.Offers.Where(o => o.Visitor)) { o.First = 0; o.From = 400; o.To = 480; } });
            // Too tired to stay up, or merely dozing.
            x.Advance(41); if (deep) tired = x; else light = x;
        }
        yield return ("a tired shopkeeper sleeps through the merchant", N(tired, "slept through") == 1);
        yield return ("one who is only dozing is woken by the knock or already up", N(light, "slept through") == 0 && Of(light, "Antony").Facts.Values.Any(f => f.Kind == "merchant"));
        var w = New(); w.Advance(6 * Day); var known = w.People.Where(p => w.Decisions.Any(d => d.Who == p && d.Chosen.Offer != null && d.Chosen.Offer.Visitor && d.Result == "done")).Select(p => p.First).ToList();
        yield return ("only people who saw or heard of the merchant can trade (" + string.Join(", ", known) + " did)", known.Count > 0 && known.Count < 12);
        yield return ("news of the merchant is passed on by people", w.Decisions.Any(d => d.Chosen.Way.EndsWith("about the merchant") && d.Result == "done"));
    }

    static IEnumerable<(string, bool)> Road()
    {
        var calm = New(); calm.Advance(4 * Day); var w = New(); w.Advance(Day); w.Block("b", "c"); w.Advance(3 * Day);
        int turned = N(w, "turned back"), know = w.People.Count(p => p.Facts.ContainsKey("closed:b~c"));
        yield return ("people meet the barrier and go round (" + turned + " turned back, " + know + " know of it)", know > 0 && w.Decisions.Count(d => d.Minute > Day && d.Result == "done") > 200);
        yield return ("some hear about it from others first", w.People.Any(p => p.Facts.TryGetValue("closed:b~c", out var f) && f.HeardFrom != null));
        // Cut the west gate off completely. Goods cannot come in by road.
        var cut = New(); cut.Advance(Day / 2); cut.Block("gate", "w"); cut.Advance(6 * Day);
        int normal = New().Also(x => x.Advance(Day / 2 + 6 * Day)).Log.Count(l => l.Contains(" delivered ")), blocked = cut.Log.Count(l => l.Contains(" delivered "));
        yield return ("closing the only way to the gate stops deliveries (" + blocked + " instead of " + normal + ")", blocked < normal);
        cut.Block("gate", "w", false); int before = cut.Log.Count(l => l.Contains(" delivered ")); cut.Advance(5 * Day);
        yield return ("deliveries start again when it reopens (" + (cut.Log.Count(l => l.Contains(" delivered ")) - before) + ")", cut.Log.Count(l => l.Contains(" delivered ")) > before);
    }
    static T Also<T>(this T x, Action<T> f) { f(x); return x; }

    static IEnumerable<(string, bool)> Objects()
    {
        // Swap the forge and anvil for one object nobody has seen before. It has the same abilities.
        var w = New(x => { x.Things.RemoveAll(t => t.Kind == "forge" || t.Kind == "anvil"); x.Things.Add(new Thing { Id = "stone-1", Kind = "ember stone", Place = "forge", Owner = Of(x, "Runa"), Can = new List<string> { "heat", "shape" }, Slots = 1 }); });
        w.Advance(4 * Day); int made = w.Decisions.Count(d => d.Chosen.Verb == "make" && d.Chosen.Place == "forge" && d.Result == "done");
        yield return ("smiths use an unknown object by what it can do (" + made + " jobs)", made > 0);
        var broken = New(x => x.Things.First(t => t.Kind == "forge").Broken = true); broken.Advance(4 * Day);
        yield return ("a broken forge stops smithing, and Runa does other things", !broken.Decisions.Any(d => d.Chosen.Verb == "make" && d.Chosen.Place == "forge" && d.Chosen.Recipe.Needs.Contains("heat")) && By(broken, "Runa").Any(d => d.Chosen.Goal == "living" && d.Result == "done"));
        string rules = Environment.GetEnvironmentVariable("TOWN_RULES") ?? "../../game/simulated/Assets/Aldermere/Town/Rules";
        string code = string.Join("\n", Directory.GetFiles(rules, "*.cs").Select(File.ReadAllText)); var names = w.People.SelectMany(p => new[] { p.First, p.Name }).Distinct().Where(n => Regex.IsMatch(code, "\\b" + n + "\\b")).ToList();
        yield return ("no rule names a resident" + (names.Count > 0 ? " (found " + string.Join(", ", names) + ")" : ""), names.Count == 0);
    }

    static IEnumerable<(string, bool)> Order()
    {
        var w = New(); w.Advance(60 * Day); var orders = w.Promises.Where(p => p.Kind == "goods" && p.By.First == "Runa" && p.State == PromiseState.Kept).ToList();
        yield return ("people ordered from Runa and she delivered " + orders.Count + " times, for " + string.Join(", ", orders.Select(o => o.To.First).Distinct()), orders.Count > 0);
        var o1 = orders.FirstOrDefault(o => w.Decisions.Any(d => d.Who == o.By && d.Chosen.Verb == "make" && d.Chosen.Promise == o && d.Result == "done")); if (o1 == null) { yield return ("she made one of them herself", false); yield break; }
        var x = New(); x.Advance(o1.Made); var steps = new List<string>();
        while (x.Now < o1.Due + Day && x.Promises[o1.Id - 1].Open) { x.Advance(1); var r = Of(x, "Runa"); if (r.Doing != null && r.Doing.Verb == "make" && r.Doing.Promise != null && r.Doing.Promise.Id == o1.Id && r.Station != null && (steps.Count == 0 || steps[steps.Count - 1] != r.Station.Kind)) steps.Add(r.Station.Kind); }
        yield return ("order " + o1.Id + ": " + o1.To.First + " asked for a " + o1.Item + " on " + World.Stamp(o1.Made) + ", Runa used " + string.Join(", ", steps) + " and handed it over", steps.Count >= 3);
    }
}
