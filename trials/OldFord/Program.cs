using OldFord;
using static OldFord.Asset;
using static OldFord.Trial;
using System.Text;

static Trial Run(Conditions settings)
{
    var world = new Trial(settings);
    world.Advance(8 * Day);
    return world;
}

static string At(int? minute) => minute.HasValue ? Date(minute.Value) : "pending";
static string Report(Trial t)
{
    var b = new StringBuilder();
    b.AppendLine($"Total copper {t.Books.Total(Copper)} / Ready {At(t.Ready)} / Delivered {At(t.Delivered)}");
    foreach (var e in t.Events.Where(e => e.Action is not ("ate" or "purchase" or "hungry" or "restock")))
        b.AppendLine($"{Date(e.Minute)}  {t.People[e.Actor].Name,-15} {e.Detail}");
    b.AppendLine("Copper transfers");
    foreach (var x in t.Books.Entries.Where(x => x.Asset == Copper))
        b.AppendLine($"{Date(x.Minute)}  {x.From} -> {x.To}   {x.Units}c   {x.Reason}");
    b.AppendLine("Resident             Coins   Meals   Failed meal attempts");
    foreach (var p in t.People.Values)
        b.AppendLine($"{p.Name,-20} {t.Books[p.Duty, Copper],5} {p.Meals,7} {p.Misses,8}");
    return b.ToString();
}

var baseline = Run(new Conditions());
var shortfall = Run(new Conditions(Rivets: 0));
Console.WriteLine("OLD FORD  /  two rivets");
Console.WriteLine(Report(baseline));
Console.WriteLine("OLD FORD  /  no rivets");
Console.WriteLine(Report(shortfall));

Console.WriteLine("Changed personal histories");
foreach (var (key, p) in baseline.People)
{
    var other = shortfall.People[key];
    if (!p.Memory.SequenceEqual(other.Memory))
        Console.WriteLine($"{p.Name} ({key})");
}
if (args.Contains("--check")) Checks.Verify();
