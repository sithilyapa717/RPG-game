namespace OldFord;

// Quantities are whole units. The books never create money or stock after opening.
public enum Asset { Copper, Meal, Rivet, Shield, Cargo }
public sealed class Books
{
    readonly Dictionary<(string, Asset), int> holdings = new();
    readonly Dictionary<Asset, int> opening = new();
    public readonly List<Transfer> Entries = new();
    public int this[string owner, Asset asset] => holdings.GetValueOrDefault((owner, asset));

    public void Open(string owner, Asset asset, int units)
    {
        if (Entries.Count != 0 || units < 0) throw new InvalidOperationException("Invalid opening balance");
        holdings.Add((owner, asset), units);
        opening[asset] = opening.GetValueOrDefault(asset) + units;
    }

    public bool Move(int time, string from, string to, Asset asset, int units, string why)
    {
        if (from == to || units <= 0) throw new ArgumentException("Invalid transfer");
        if (this[from, asset] < units) return false;
        holdings[(from, asset)] -= units;
        holdings[(to, asset)] = this[to, asset] + units;
        Entries.Add(new Transfer(time, from, to, asset, units, why));
        return true;
    }

    public void Require(int time, string from, string to, Asset asset, int units, string why)
    {
        if (!Move(time, from, to, asset, units, why))
            throw new InvalidOperationException($"Unfunded {why} from {from}");
    }

    public bool Buy(int time, string buyer, string seller, Asset asset, int units, int cost, string why)
    {
        if (units <= 0 || cost <= 0 || buyer == seller || asset == Asset.Copper)
            throw new ArgumentException("Invalid offer");
        if (this[buyer, Asset.Copper] < cost || this[seller, asset] < units) return false;
        Move(time, buyer, seller, Asset.Copper, cost, why);
        Move(time, seller, buyer, asset, units, why);
        return true;
    }

    public void Audit()
    {
        Span<int> totals = stackalloc int[(int)Asset.Cargo + 1];
        totals.Clear();
        foreach (var (key, units) in holdings)
        {
            if (units < 0) throw new InvalidOperationException("Overdraft");
            totals[(int)key.Item2] += units;
        }
        foreach (var (asset, amount) in opening)
            if (totals[(int)asset] != amount) throw new InvalidOperationException($"Unbalanced {asset}");
    }
    public int Total(Asset asset) => holdings.Where(x => x.Key.Item2 == asset).Sum(x => x.Value);
}

public record Transfer(int Minute, string From, string To, Asset Asset, int Units, string Reason);
public record Observation(int Minute, string Actor, string Action, string Detail);

public sealed class Person
{
    public readonly string Id, Name, Home, Duty;
    public readonly int Metabolism;
    public int Hunger, Meals, Misses;
    public readonly List<Observation> Memory = new();
    public bool Knows(string fact) => Memory.Any(e => e.Action == fact);

    public Person(string[] f, Books books)
    {
        Id = f[0]; Name = f[1]; Home = f[2]; Duty = f[3];
        books.Open(Duty, Asset.Copper, int.Parse(f[4]));
        books.Open(Duty, Asset.Meal, int.Parse(f[5]));
        Hunger = 16 * int.Parse(f[6]); // sixteenths, so a quarter hour is an integer
        Metabolism = int.Parse(f[7]);
    }
}

public record Conditions(int Rivets = 2, int OnShelf = 0, int Incoming = 2, int CarrierBudget = 24,
    int CookPortions = 4, int FarmPortions = 24, bool ClerkPresent = true, bool FriendsMeet = true,
    bool SpareShield = false, int CargoTravel = 180, int SafetyStock = 0, int MetalKm = 60);
