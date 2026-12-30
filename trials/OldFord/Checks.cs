using static OldFord.Asset;
using static OldFord.Trial;

namespace OldFord;

// Standalone checks, no test runner or external packages needed.
static class Checks
{
    static void Expect(bool condition, string message)
    {
        if (!condition) throw new InvalidOperationException(message);
    }
    static Trial Run(Conditions settings)
    {
        var t = new Trial(settings);
        t.Advance(8 * Day);
        return t;
    }
    static int Paid(Trial t, string from, string to) =>
        t.Books.Entries.Where(x => x.Asset == Copper && x.From == from && x.To == to).Sum(x => x.Units);

    public static void Verify()
    {
        var normal = Run(new());
        var gap = Run(new(Rivets: 0));
        Expect(normal.People.Values.Select(p => p.Id).Distinct().Count() == 12, "Wrong cast");
        Expect(normal.People.Values.Count(p => p.Knows("ate")) == 12, "Missing meal record");
        Expect(normal.Events.Where(e => e.Action == "ate").Select(e => e.Minute).Distinct().Count() > 30, "Synchronized meals");
        Expect(normal.Events.Count(e => e.Action == "no_sale") == 1 && normal.Books["guard", Copper] == 68, "Failed sale moved money");
        Expect(normal.Books.Total(Copper) == 282 && gap.Books.Total(Copper) == 282, "Different opening purses");
        Expect(normal.Delivered == normal.PlannedDeparture + 180 && gap.Delivered > normal.Delivered, "No downstream delay");
        Expect(normal.Ready < normal.Due && gap.Ready > gap.Due, "Bad repair timing");
        Expect(!normal.People["clerk"].Knows("saw_delay") && gap.People["clerk"].Knows("saw_delay"), "Observer");
        Expect(!gap.People["clerk"].Knows("blocked") && !gap.People["innkeeper"].Knows("blocked"), "Hidden cause leaked");
        Expect(gap.People["innkeeper"].Knows("warning") && gap.People["innkeeper"].Knows("covered"), "News ignored");
        Expect(Paid(gap, "weaver reserve", "weaver") == 8 && Paid(normal, "weaver reserve", "weaver") == 0, "Wrong reserve sale");
        Expect(gap.Served == 4 && gap.Books["inn", Meal] == 10 && normal.Served == 4 && normal.Books["inn", Meal] == 6, "Supper inventory");
        Expect(Paid(gap, "supplier", "miner") == 2 && Paid(gap, "forge", "supplier") == 3, "Rivet cost");
        foreach (var t in new[] { normal, gap })
        {
            Expect(Paid(t, "carrier", "escrow") == 6 && Paid(t, "carrier", "forge") == 12 && Paid(t, "escrow", "forge") == 6, "Shop revenue");
            Expect(Paid(t, "forge", "smith") == 12 && Paid(t, "forge", "apprentice") == 3, "Pay missing or duplicated");
            Expect(Paid(t, "smith", "stall") > 0 && Paid(t, "stall", "cook") > 0 && Paid(t, "farm", "herder") > 0, "Meal chain");
            Expect(t.Books.Entries.Any(x => x.From == "smith" && x.To == "stall" && x.Minute > t.Collected), "No purchase after pay");
            Expect(t.Books["smith", Copper] == 7 + 12 - Paid(t, "smith", "stall"), "Personal balance");
            Expect(t.Books["escrow", Copper] == 0 && t.Books["installed", Rivet] == 2, "Unsettled");
            Expect(t.Books.Entries.Count(x => x.Reason == "delivery fee") == 1, "Duplicate delivery");
        }
        Console.WriteLine("PASS  Funded work, supplier, food, shipment, witness, warning, supper");
        foreach (var silent in new[] { Run(new(Rivets: 0, ClerkPresent: false)), Run(new(Rivets: 0, FriendsMeet: false)) })
        {
            Expect(silent.Delivered == gap.Delivered && !silent.People["innkeeper"].Knows("warning"), "News traveled without a witness or meeting");
            Expect(silent.People["innkeeper"].Knows("overdue") && silent.Served == 0, "Incorrect knowledge timing");
        }
        var spare = Run(new(Rivets: 0, SpareShield: true));
        Expect(spare.Ready == gap.Ready && spare.Delivered == normal.Delivered && spare.Closed, "Spare shield failed to decouple work and transport");
        Expect(spare.Books["dispatcher", Shield] == 1 && !spare.People["clerk"].Knows("saw_delay"), "Lost spare");
        var shelf = Run(new(Rivets: 0, OnShelf: 2));
        Expect(shelf.Delivered == normal.Delivered && !shelf.People["miner"].Knows("request"), "Ignored local supply");
        var partial = Run(new(Rivets: 1, OnShelf: 1));
        Expect(!partial.People["miner"].Knows("request") && Paid(partial, "forge", "supplier") == 2, "Excess order");
        var quick = Run(new(Rivets: 0, MetalKm: 5));
        Expect(quick.Delivered == normal.Delivered, "Delivery scripted despite quick supply");
        var stocked = Run(new(Rivets: 0, SafetyStock: 4));
        Expect(stocked.People["innkeeper"].Knows("warning") && !stocked.People["innkeeper"].Knows("covered") && stocked.Served == 4, "Did not check existing stock");
        var partialStock = Run(new(Rivets: 0, SafetyStock: 3));
        Expect(Paid(partialStock, "weaver reserve", "weaver") == 2 && partialStock.Served == 4, "Overbought");
        Console.WriteLine("PASS  Missing witness, missed conversation, spare shield, local stock, short route, reserve levels");
        var poor = Run(new(CarrierBudget: 17));
        Expect(poor.Due == null && poor.Books["escrow", Copper] == 0 && poor.Custodian == "carrier" && poor.Departure == null, "Unfunded repair");
        var missing = Run(new(Rivets: 0, Incoming: 0));
        Expect(missing.Ready == null && missing.Books["escrow", Copper] == 6 && missing.Custodian == "forge" && missing.Delivered == null, "Invented material or payment");
        var empty = Run(new(CookPortions: 1, FarmPortions: 0));
        Expect(Paid(empty, "smith", "stall") == 2 && empty.People["smith"].Misses > normal.People["smith"].Misses, "Infinite stall stock");
        var interrupted = new Trial(new(Rivets: 0));
        interrupted.Advance(105);
        Expect(interrupted.Books["escrow", Copper] == 6 && interrupted.Custodian == "forge", "Deposit custody");
        while (interrupted.Now < 8 * Day) interrupted.Advance(15);
        Expect(interrupted.Events.SequenceEqual(gap.Events) && interrupted.Books.Entries.SequenceEqual(gap.Books.Entries), "Skip changed simulation");
        Console.WriteLine("PASS  Low funds, no replenishment, food shortage, exact quarter-hour replay");
        int count = 0;
        foreach (int rivets in new[] { 0, 1, 2 })
            foreach (int incoming in new[] { 0, 1, 2 })
                foreach (bool spareAvailable in new[] { false, true })
                    foreach (int budget in new[] { 0, 18, 24 })
                        foreach (int meals in new[] { 0, 4 })
                        {
                            var t = Run(new(Rivets: rivets, Incoming: incoming, SpareShield: spareAvailable, CarrierBudget: budget, CookPortions: meals, FarmPortions: 0));
                            t.Books.Audit();
                            Expect(t.Closed == (Paid(t, "forge", "smith") == 12), "Wage without completed sale");
                            Expect(t.Books["inn", Cargo] == (t.Delivered != null ? 1 : 0), "Freight mismatch");
                            Expect(t.Books["escrow", Copper] == (t.Due != null && !t.Closed ? 6 : 0), "Deposit vanished");
                            Expect(t.Books["consumed", Meal] == t.People.Values.Sum(p => p.Meals) + t.Served, "Lost food");
                            count++;
                        }
        Console.WriteLine($"PASS  {count} additional eight-day combinations with conservation checks every tick");
    }
}
