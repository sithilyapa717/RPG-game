using static OldFord.Asset;
namespace OldFord;

public sealed class Trial
{
    public readonly Books Books = new();
    public readonly Dictionary<string, Person> People;
    public readonly List<Observation> Events = new();
    public readonly Conditions Setup;
    readonly Person[] foodQueue;
    public const int Day = 1440;
    public int Now { get; private set; }
    public int Local => (Now + 360) % Day;
    public int? Due, Ready, Collected, Departure, Delivered;
    public string Custodian => Books["forge", Shield] == 1 ? "forge" : "carrier";
    public bool Closed => Collected.HasValue;
    public int PlannedDeparture => 3 * Day + 120; // independent 08:00 freight booking
    public int Supper => PlannedDeparture + 10 * 60;
    public int Served { get; private set; }
    int prep = 45, fit = 30, test = 15, freightKm;
    int? curedAt;
    int lastResupply = -1;
    int? requestedAt;
    bool deliveredSupply;
    const int Price = 18, Deposit = 6;

    public Trial(Conditions? conditions = null)
    {
        Setup = conditions ?? new Conditions();
        freightKm = Setup.MetalKm;
        if (freightKm < 1) throw new ArgumentException("Route must have positive length");
        if (Setup.CargoTravel < 15 || Setup.CargoTravel % 15 != 0) throw new ArgumentException("Quarter hour trips only");
        var input = File.ReadLines(Path.Combine(AppContext.BaseDirectory, "people.csv")).Skip(1);
        People = input.Select(line =>
        {
            var f = line.Split(',');
            if (f[3] == "carrier") f[4] = Setup.CarrierBudget.ToString();
            return new Person(f, Books);
        }).ToDictionary(p => p.Duty);
        foodQueue = People.Values.OrderBy(p => p.Id, StringComparer.Ordinal).ToArray();
        Books.Open("forge", Copper, 6);
        Books.Open("forge", Rivet, Setup.Rivets);
        Books.Open("supplier", Rivet, Setup.OnShelf);
        Books.Open("miner", Rivet, Setup.Incoming);
        Books.Open("carrier", Shield, 1);
        Books.Open("dispatcher", Cargo, 1);
        Books.Open("dispatcher", Shield, Setup.SpareShield ? 1 : 0);
        Books.Open("packed", Meal, 10);
        Books.Open("stall", Meal, Setup.CookPortions);
        Books.Open("farm", Meal, Setup.FarmPortions);
        Books.Open("stall", Copper, 10);
        Books.Open("inn", Meal, Setup.SafetyStock);
        Books.Open("weaver reserve", Meal, 4);
        Books.Require(0, "innkeeper", "dispatcher", Copper, 20, "prepaid provisions");
        if (People.Count != 12 || People.Values.Select(p => p.Id).Distinct().Count() != 12)
            throw new InvalidOperationException("Expected 12 different residents");
    }

    public static string Date(int t) => $"{10 + (360 + t) / Day:00} Reaping {(360 + t) % Day / 60:00}:{t % 60:00}";
    void Note(string who, string action, string text, params string[] witnesses)
    {
        var e = new Observation(Now, who, action, text);
        Events.Add(e);
        People[who].Memory.Add(e);
        foreach (var w in witnesses) People[w].Memory.Add(e);
    }

    // Each advance processes the same boundaries, even when a caller skips several days.
    public void Advance(int minutes)
    {
        if (minutes < 0 || minutes % 15 != 0) throw new ArgumentException("Advance by whole quarter hours");
        int end = checked(Now + minutes);
        while (Now < end)
        {
            Now += 15;
            foreach (var p in foodQueue) ConsiderFood(p);
            if (Local >= 7 * 60 && Local < 17 * 60) Counter();
            Supply();
            Work();
            Dispatch();
            Social();
            Books.Audit();
        }
    }

    void ConsiderFood(Person p)
    {
        p.Hunger = Math.Min(1600, p.Hunger + p.Metabolism);
        if (Local < 360 || Local >= 1320 || p.Hunger < 16 * 65) return;
        var last = p.Memory.LastOrDefault(e => e.Actor == p.Duty && e.Action == "hungry");
        if (last != null && Now - last.Minute < 180) return;
        bool home = Books[p.Duty, Meal] > 0;
        bool onRoad = p.Duty == "carrier" && Departure != null && Delivered == null;
        if (!home && !onRoad && Local < 20 * 60 && Books[p.Duty, Copper] >= 2)
        {
            int lot = Math.Min(6, Books["farm", Meal]);
            if (Books["stall", Meal] == 0 && lot > 0 && Books.Buy(Now, "stall", "farm", Meal, lot, lot, "restock"))
            {
                Books.Require(Now, "farm", "herder", Copper, lot, "produce payment");
                Note("cook", "restock", $"Bought {lot} portions from Afon.", "herder");
            }
            if (Books.Buy(Now, p.Duty, "stall", Meal, 1, 2, "meal"))
            {
                Books.Require(Now, "stall", "cook", Copper, 1, "vendor draw");
                Note(p.Duty, "purchase", "Paid Bryn's stall 2c for food.", "cook");
            }
        }
        if (Books.Move(Now, p.Duty, "consumed", Meal, 1, "eat"))
        {
            p.Hunger -= 16 * 44; p.Meals++;
            Note(p.Duty, "ate", home ? "Used a personal portion." : "Ate from the stall.");
        }
        else
        {
            p.Misses++;
            Note(p.Duty, "hungry", onRoad ? "No travel ration." : Books[p.Duty, Copper] < 2 ? "Cannot afford a meal." : "Stall closed or empty.");
        }
    }

    void Counter()
    {
        var guard = People["guard"];
        if (!guard.Knows("no_sale") && !guard.Knows("quoted"))
        {
            int ceiling = Math.Min(68, Books["guard", Copper]);
            int minimum = 48 + 2 * 12 + 8;
            Note("guard", ceiling < minimum ? "no_sale" : "quoted", $"Sword budget {ceiling}c, shop minimum {minimum}c.", "smith");
        }
        if (Local < 7 * 60 + 45 || Due != null || People["carrier"].Knows("declined")) return;
        if (Books["carrier", Copper] < Price)
        {
            Note("carrier", "declined", "Cannot afford 18c. Keeps damaged shield.", "smith"); return;
        }
        Books.Require(Now, "carrier", "escrow", Copper, Deposit, "deposit");
        Books.Require(Now, "carrier", "forge", Shield, 1, "custody");
        Due = Now + 3 * Day;
        Note("smith", "order", $"SH17 booked for {Date(Due.Value)}. 6c held against 18c.", "carrier", "apprentice");
    }

    void Supply()
    {
        if (requestedAt == null && Books["miner", Rivet] > 0 && Due != null && fit > 0 &&
            Books["forge", Rivet] + Books["supplier", Rivet] < 2)
        {
            requestedAt = Now;
            Note("supplier", "request", "Requested the next lot from Frida's route.", "miner");
        }
        if (requestedAt < Now && !deliveredSupply && Local > 7 * 60 && Local <= 14 * 60)
        {
            freightKm--; // 4 km/h during a seven-hour haul
            if (freightKm == 0)
            {
                int units = Math.Min(2, Books["miner", Rivet]);
                if (Books.Buy(Now, "supplier", "miner", Rivet, units, units, "incoming lot"))
                {
                    deliveredSupply = true;
                    Note("miner", "restocked", "Antony took delivery of the metal lot.", "supplier");
                }
            }
        }
        if (Due == null || fit <= 0 || Local < 7 * 60 || Local >= 17 * 60) return;
        int shortage = 2 - Books["forge", Rivet];
        if (shortage > 0 && Books.Buy(Now, "forge", "supplier", Rivet, shortage, shortage + 1, "rivets"))
        {
            lastResupply = Now;
            Note("smith", "resupply", $"Bought {shortage} rivets from Antony.", "supplier");
        }
    }

    void Work()
    {
        if (Due == null || Ready != null || Local <= 8 * 60 || Local > 16 * 60) return;
        if (prep > 0)
        {
            if (People["apprentice"].Hunger >= 1500) return;
            prep -= 15;
            if (prep == 0) Note("apprentice", "cut", "Prepared the strap.", "smith");
            return;
        }
        if (People["smith"].Hunger >= 1500) return;
        if (fit > 0)
        {
            if (lastResupply == Now) return; // cannot use a purchase for work in the preceding quarter hour
            if (Books["forge", Rivet] < 2)
            {
                if (!People["smith"].Knows("blocked"))
                    Note("smith", "blocked", "Cannot fit the rim without two rivets.", "apprentice");
                return;
            }
            fit -= 15;
            if (fit == 0)
            {
                Books.Require(Now, "forge", "installed", Rivet, 2, "fit SH17");
                curedAt = Now + 40 * 60;
                Note("smith", "fitted", "Rim fitted. Waiting for sealant to cure.", "apprentice");
            }
            return;
        }
        if (Now - 15 < curedAt) return;
        test -= 15;
        if (test == 0)
        {
            Ready = Now;
            Note("smith", "ready", "Load test passed. Awaiting collection.");
        }
    }

    void Dispatch()
    {
        if (Due != null && !Closed && (Departure == null || Delivered != null) && Now >= Due && Local >= 7 * 60 && Local < 17 * 60)
        {
            if (Ready != null && Books.Move(Now, "carrier", "forge", Copper, Price - Deposit, "collection"))
            {
                Books.Require(Now, "escrow", "forge", Copper, Deposit, "release");
                Books.Require(Now, "forge", "carrier", Shield, 1, "return");
                Books.Require(Now, "forge", "apprentice", Copper, 3, "bench wages");
                Books.Require(Now, "forge", "smith", Copper, 12, "owner draw");
                Collected = Now;
                Note("carrier", "collected", "Paid 12c balance. Shop paid Runa 12c and Tenn 3c.", "smith", "apprentice");
            }
            else if (!People["carrier"].Knows("late"))
                Note("carrier", "late", "Returned without a working shield.", "smith");
        }
        if (Departure == null && Now >= PlannedDeparture && Local >= 8 * 60 && Local < 15 * 60)
        {
            if (!Closed && Books["dispatcher", Shield] == 0)
            {
                if (!People["dispatcher"].Knows("held"))
                {
                    Note("dispatcher", "held", "No equipped escort at the loading bay.", "carrier");
                    if (Setup.ClerkPresent)
                        Note("clerk", "saw_delay", "Saw Isabel keep the loaded cart in the yard.");
                }
                return;
            }
            if (!Closed) Books.Require(Now, "dispatcher", "loan", Shield, 1, "Cadel borrows spare");
            Departure = Now;
            Books.Require(Now, "dispatcher", "carrier", Cargo, 1, "load");
            Note("carrier", "depart", Closed ? "Left with repaired shield." : "Used the available loan shield.", "dispatcher");
        }
        if (Departure != null && Delivered == null && Now >= Departure + Setup.CargoTravel)
        {
            Delivered = Now;
            if (Books["loan", Shield] > 0) Books.Require(Now, "loan", "dispatcher", Shield, 1, "return spare");
            Books.Require(Now, "packed", "inn", Meal, 10, "unpack provisions");
            Books.Require(Now, "carrier", "inn", Cargo, 1, "deliver");
            Books.Require(Now, "dispatcher", "carrier", Copper, 12, "delivery fee");
            Note("carrier", "arrived", "Delivered the inn's provisions. Isabel paid 12c.", "dispatcher", "innkeeper");
        }
    }

    void Social()
    {
        var clerk = People["clerk"];
        var host = People["innkeeper"];
        if (Setup.FriendsMeet && Local >= 9 * 60 && Local < 10 * 60 && clerk.Knows("saw_delay")
           && !host.Knows("warning") && Delivered == null)
            Note("clerk", "warning", "Told Jarl the cart was held. Cause unknown.", "innkeeper");
        // Martin takes his excess rations out of town at ten. An early warning matters.
        if (Now == PlannedDeparture + Setup.CargoTravel && Delivered == null)
            Note("innkeeper", "overdue", "No provisions at the agreed arrival time.");
        bool expectsShortage = host.Knows("warning") || host.Knows("overdue");
        if (Now < PlannedDeparture + 120 && expectsShortage && Books["inn", Meal] < 4)
        {
            int count = 4 - Books["inn", Meal];
            if (Books.Buy(Now, "innkeeper", "weaver reserve", Meal, count, count * 2, "emergency provisions"))
            {
                Books.Require(Now, "innkeeper", "inn", Meal, count, "reserve for guests");
                Books.Require(Now, "weaver reserve", "weaver", Copper, count * 2, "seller receipts");
                Note("innkeeper", "covered", $"Bought {count} extra portions from Martin for guests.", "weaver");
            }
        }
        if (Now == Supper)
        {
            Served = Math.Min(4, Books["inn", Meal]);
            if (Served > 0) Books.Require(Now, "inn", "consumed", Meal, Served, "guest supper");
            Note("innkeeper", "supper", $"Served {Served} of 4 booked guests.");
        }
    }
}
