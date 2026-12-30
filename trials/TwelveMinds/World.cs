using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Minds
{
    // Clock, ownership and physical consequences. Choices live in Mind.cs, answers in Social.cs.
    public sealed partial class World
    {
        public const int Tick = 15, Day = 1440;
        public const string Copper = "copper", Outside = "outside";
        public readonly List<Person> People = new List<Person>();
        public readonly Dictionary<string, Person> ById = new Dictionary<string, Person>();
        public readonly Dictionary<string, int> Distance = new Dictionary<string, int>();
        public readonly Dictionary<string, int> Price = new Dictionary<string, int>();
        public readonly Dictionary<string, int> Food = new Dictionary<string, int>();
        public readonly List<Recipe> Recipes = new List<Recipe>();
        public readonly List<Offer> Offers = new List<Offer>();
        public readonly List<Booking> Calendar = new List<Booking>();
        public readonly List<Gear> Gears = new List<Gear>();
        public readonly List<Promise> Promises = new List<Promise>();
        public readonly List<Decision> Decisions = new List<Decision>();
        public readonly List<string> Log = new List<string>();
        public readonly SortedDictionary<string, int> Counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
        readonly Dictionary<string, Dictionary<string, int>> stock = new Dictionary<string, Dictionary<string, int>>();
        readonly Dictionary<string, int> expected = new Dictionary<string, int>(); // what must exist in total
        readonly int seed;
        public int Now { get; private set; }
        public int Clock => (Now + 360) % Day; // the trial opens at 06:00 on 10 Reaping
        public int Today => (Now + 360) / Day;

        public World(Setup setup)
        {
            seed = setup.Seed;
            string f = setup.Folder;
            foreach (var r in Table.Rows(f, "places")) Distance.Add(r[0], int.Parse(r[1]));
            foreach (var r in Table.Rows(f, "goods")) { Price.Add(r[0], int.Parse(r[1])); Food.Add(r[0], int.Parse(r[2])); }
            foreach (var r in Table.Rows(f, "recipes"))
                Recipes.Add(new Recipe
                {
                    Id = r[0], Skill = r[1], Level = int.Parse(r[2]), Place = r[3], Minutes = int.Parse(r[4]), Heavy = r[5] == "1",
                    Cure = int.Parse(r[6]), Inputs = Table.Pairs(r[7]), Outputs = Table.Pairs(r[8]), Mends = r[9].Length == 0 ? 0 : int.Parse(r[9])
                });
            foreach (var r in Table.Rows(f, "outside"))
                Offers.Add(new Offer { Buys = r[0] == "buys", Item = r[1], Skill = r[2], Place = r[3], Price = int.Parse(r[4]), Daily = int.Parse(r[5]), Left = int.Parse(r[5]) });
            foreach (var r in Table.Rows(f, "calendar"))
                Calendar.Add(new Booking { Kind = r[0], Every = int.Parse(r[1]), First = int.Parse(r[2]), By = r[3], To = r[4], Item = r[5], Qty = int.Parse(r[6]), Pay = int.Parse(r[7]), Hours = int.Parse(r[8]) });
            foreach (var r in Table.Rows(f, "people"))
            {
                var p = new Person
                {
                    Id = r[0], Name = r[1], Household = r[2], Usual = r[3], Generous = int.Parse(r[6]), Careful = int.Parse(r[7]),
                    Diligent = int.Parse(r[8]), Social = int.Parse(r[9]), Proud = int.Parse(r[10])
                };
                p.At = p.Home; p.Full = 110 + Roll(40, p, "breakfast"); p.Rest = 640 + Roll(120, p, "sleep");
                Distance[p.Home] = Math.Max(15, Distance[p.Usual] == 60 ? 45 : 15);
                Open(p.Id, Copper, int.Parse(r[4]));
                foreach (var s in Table.Pairs(r[5])) p.Skills.Add(s.Key, s.Value);
                foreach (var s in Table.Pairs(r[11])) Open(p.Id, s.Key, s.Value);
                foreach (var g in Table.Pairs(r[12]))
                    Gears.Add(new Gear { Id = g.Key + " of " + p.First, Kind = g.Key, Owner = p, Holder = p, Wear = g.Value });
                People.Add(p); ById.Add(p.Id, p);
            }
            People.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            foreach (var p in People) foreach (var q in People) if (p != q) p.Toward(q);
            foreach (var r in Table.Rows(f, "bonds"))
            {
                var b = ById[r[0]].Toward(ById[r[1]]);
                b.Trust = int.Parse(r[2]); b.Warmth = int.Parse(r[3]); b.Why = r[4];
            }
            Open(Outside, Copper, 6000); Open(Outside, "rivet", 2000); Open(Outside, "provision", 4000); Open(Outside, "iron", 1000);
            setup.Change?.Invoke(this);
        }

        // ---- ownership ----
        public int Has(Person p, string item) => Count(p.Id, item);
        public int Count(string owner, string item) => stock.TryGetValue(owner, out var s) && s.TryGetValue(item, out var n) ? n : 0;
        public void Open(string owner, string item, int n)
        {
            if (Now != 0 || n < 0) throw new InvalidOperationException("Opening stock only");
            int old = Count(owner, item); Put(owner, item, n - old); expected[item] = Expected(item) + n - old;
        }
        int Expected(string item) => expected.TryGetValue(item, out var n) ? n : 0;
        void Put(string owner, string item, int change)
        {
            if (!stock.TryGetValue(owner, out var s)) stock.Add(owner, s = new Dictionary<string, int>());
            s.TryGetValue(item, out var n);
            if (n + change < 0) throw new InvalidOperationException(owner + " does not have " + item);
            s[item] = n + change;
        }
        void Move(string from, string to, string item, int n)
        {
            if (n < 0) throw new ArgumentException("negative transfer");
            if (n == 0) return;
            Put(from, item, -n); Put(to, item, n);
        }
        void Make(string owner, string item, int n) { if (item == Copper) throw new InvalidOperationException("Nobody mints copper"); Put(owner, item, n); expected[item] = Expected(item) + n; }
        void Use(string owner, string item, int n) { if (item == Copper) throw new InvalidOperationException("Copper cannot vanish"); Put(owner, item, -n); expected[item] = Expected(item) - n; }
        public void Audit()
        {
            foreach (var item in expected.Keys)
            {
                int sum = 0; foreach (var s in stock.Values) if (s.TryGetValue(item, out var n)) { if (n < 0) throw new InvalidOperationException("Overdraft"); sum += n; }
                if (sum != expected[item]) throw new InvalidOperationException("Lost or invented " + item);
            }
        }

        // ---- time ----
        // Repeatable chance. The same person, moment and reason always gives the same roll.
        public int Roll(int sides, Person p, string why)
        {
            unchecked
            {
                uint h = 2166136261u ^ (uint)seed;
                foreach (char c in p.Id) h = (h ^ c) * 16777619u;
                foreach (char c in why) h = (h ^ c) * 16777619u;
                h = (h ^ (uint)Now) * 16777619u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13;
                return (int)(h % (uint)sides);
            }
        }
        public static string Stamp(int minute) => (10 + (minute + 360) / Day) + " Reaping " + ((minute + 360) % Day / 60).ToString("00") + ":" + (minute % 60).ToString("00");
        public void Note(string text) => Log.Add(Stamp(Now) + "  " + text);
        void Tally(string what) { Counts.TryGetValue(what, out var n); Counts[what] = n + 1; }

        public void Advance(int minutes)
        {
            if (minutes < 0 || minutes % Tick != 0) throw new ArgumentException("Whole quarter hours only");
            for (int end = Now + minutes; Now < end;)
            {
                if (Now == 0) Morning();
                Now += Tick;
                if (Clock == 360) Morning();
                foreach (var p in People) Body(p);
                foreach (var p in People) Finish(p);
                foreach (var p in People) if (!p.Travelling && !p.Asleep) Notice(p);
                Deadlines();
                // Rotate who thinks first so nobody permanently wins ties.
                for (int i = 0; i < People.Count; i++) { var p = People[(i + Now / Tick) % People.Count]; if (p.Doing == null) Think(p); }
                Audit();
            }
        }

        void Morning()
        {
            foreach (var o in Offers) o.Left = o.Daily;
            if (Now > 0) foreach (var p in People)
            {
                int due = 3 + Math.Max(0, Has(p, Copper) - 50) / 8, paid = Math.Min(due, Has(p, Copper)); // rent and dues leave town
                Move(p.Id, Outside, Copper, paid); p.Arrears += due - paid;
                if (p.Company > 0) p.Company = Math.Max(0, p.Company - 15);
            }
            foreach (var b in Calendar)
            {
                if (Today < b.First || (Today - b.First) % b.Every != 0) continue;
                var by = ById[b.By]; int qty = b.Kind == "supper" ? 1 + Roll(b.Qty, by, "guests") : b.Qty;
                int pay = b.Kind == "supper" ? qty * b.Pay : b.Pay;
                if (Count(Outside, Copper) < pay || (b.Kind == "haul" && Count(Outside, b.Item) < qty)) continue;
                var pr = Promise(b.Kind, by, b.To == Outside ? null : ById[b.To], b.Item, qty, pay, b.Hours * 60);
                Move(Outside, pr.Purse, Copper, pay);
                if (b.Kind == "haul") { Move(Outside, pr.Crate, b.Item, qty); pr.Place = by.Usual; }
            }
        }

        Promise Promise(string kind, Person by, Person to, string item, int qty, int pay, int minutes)
        {
            var p = new Promise { Id = Promises.Count + 1, Kind = kind, By = by, To = to, Item = item, Qty = qty, Pay = pay, Made = Now, Due = Now + minutes, FirstDue = Now + minutes };
            Promises.Add(p); return p;
        }

        void Body(Person p)
        {
            p.Full = Math.Max(0, p.Full - (p.Asleep ? 1 : p.Heavy ? 3 : 2));
            p.Rest = Math.Max(0, Math.Min(800, p.Rest + (p.Asleep ? 24 : p.Heavy ? -14 : -10)));
            if (p.Full < 20) p.HungryTicks++;
            p.WorstHunger = Math.Min(p.WorstHunger, p.Full);
            if (Now % 120 == 0 && !p.Asleep) p.Company = Math.Max(0, p.Company - 3);
        }

        public int Travel(string a, string b) => a == b ? 0 : Math.Max(Distance[a], Distance[b]);

        void Start(Person p, Option o)
        {
            p.Doing = o; p.Working = p.Heavy = p.Asleep = false;
            if (p.At != o.Place) { p.Travelling = true; p.Until = Now + Travel(p.At, o.Place); }
            else Begin(p);
        }

        void Begin(Person p)
        {
            var o = p.Doing;
            string trouble = Ready(p, o);
            if (trouble != null) { Fail(p, o, trouble); return; }
            p.Until = Now + Math.Max(Tick, o.Minutes);
            p.Asleep = o.Verb == "sleep"; p.Working = o.Verb == "make" || o.Verb == "mend" || o.Verb == "haul"; p.Heavy = p.Working && (o.Recipe == null || o.Recipe.Heavy);
            // Inputs are used at the start. Interrupted work does not give them back.
            if (o.Verb == "make" || o.Verb == "mend") foreach (var i in o.Recipe.Inputs) Use(p.Id, i.Key, i.Value);
            if (o.Verb == "haul") Depart(p, o);
        }

        string Ready(Person p, Option o)
        {
            if (o.Verb == "make" || o.Verb == "mend")
            {
                foreach (var i in o.Recipe.Inputs) if (Has(p, i.Key) < i.Value) return "no " + i.Key;
                if (o.Verb == "mend" && (o.Gear.Holder != p || o.Gear.Strength(Now) == 2)) return "nothing to mend";
            }
            if (o.Promise != null && !o.Promise.Open) return "already settled";
            if (o.With != null && o.Verb != "escort" && o.Verb != "haul" && (o.With.At != p.At || o.With.Asleep || o.With.Travelling))
            {
                p.Facts.Remove("where:" + o.With.Id); AskAround(p, o.With);
                return "away";
            }
            return null;
        }

        void Fail(Person p, Option o, string why)
        {
            p.Refused[Key(o)] = Now + (why == "away" ? 90 : why == "not now" ? 180 : why == "does not know" ? 3 * Day : 720);
            p.Current.Result = "failed: " + why; Tally("setback: " + (why.StartsWith("no ") ? "missing goods" : why));
            p.Doing = null; p.Travelling = p.Asleep = p.Working = p.Heavy = false;
        }
        static string Key(Option o) => o.Verb + "|" + (o.With == null ? "" : o.With.Id) + "|" + o.Item + "|" + (o.Promise == null ? 0 : o.Promise.Id);

        void Finish(Person p)
        {
            if (p.Doing == null || Now < p.Until) return;
            var o = p.Doing;
            if (p.Travelling) { p.Travelling = false; p.At = o.Place; Begin(p); return; }
            string problem = Apply(p, o);
            if (p.Doing != o) return; // the meeting led straight into a joint journey
            if (problem != null) { Fail(p, o, problem); return; }
            p.Current.Result = "done"; p.Doing = null; p.Asleep = p.Working = p.Heavy = false;
        }

        // Results of completed actions. Returns a reason when the other side said no.
        string Apply(Person p, Option o)
        {
            switch (o.Verb)
            {
                case "wait": case "sleep": case "escort": return null;
                case "eat":
                    if (Has(p, o.Item) < 1) return "no " + o.Item;
                    Use(p.Id, o.Item, 1); p.Full = Math.Min(200, p.Full + Food[o.Item]); p.Meals++; return null;
                case "make":
                    foreach (var x in o.Recipe.Outputs) { Make(p.Id, x.Key, x.Value); p.Lacks.Remove(x.Key); }
                    foreach (var x in o.Recipe.Outputs)
                        foreach (var offer in Offers) if (offer.Buys && offer.Item == x.Key && offer.Place == p.At) SellOut(p, offer, Has(p, x.Key));
                    return null;
                case "mend":
                    o.Gear.Wear = 0; o.Gear.Patch = o.Recipe.Mends; o.Gear.CuredAt = Now + o.Recipe.Cure;
                    if (o.Promise != null) { o.Promise.WorkDone = true; o.Promise.Recipe = o.Recipe; }
                    Note(p.First + " mended the " + o.Gear.Id + " by " + (o.Recipe.Mends == 2 ? "refitting the rim" : "binding it with cloth"));
                    return null;
                case "sell": SellOut(p, o.Offer, o.Qty); return null;
                case "import":
                    int n = Math.Min(o.Qty, Math.Min(o.Offer.Left, Has(p, Copper) / o.Offer.Price)); if (n < 1) return "too dear";
                    Move(p.Id, Outside, Copper, n * o.Offer.Price); Move(Outside, p.Id, o.Item, n); o.Offer.Left -= n; p.Lacks.Remove(o.Item); return null;
                case "haul": return Arrive(p, o);
                default: return Meet(p, o);
            }
        }

        void SellOut(Person p, Offer offer, int qty)
        {
            int n = Math.Min(Math.Min(offer.Left, Math.Min(qty, Spare(p, offer.Item))), Count(Outside, Copper) / offer.Price); // stock may have changed on the way
            if (n < 1) return;
            Move(p.Id, Outside, offer.Item, n); Move(Outside, p.Id, Copper, n * offer.Price); offer.Left -= n;
        }

        // ---- the road ----
        void Depart(Person p, Option o)
        {
            Move(o.Promise.Crate, p.Id + ":cart", o.Promise.Item, o.Promise.Qty);
            o.Promise.Place = "road"; if (o.Promise.Parent != null) o.Promise.Parent.Place = "road";
            Note(p.First + " set out with goods for " + o.Promise.Recipient.First + ", " + o.Way);
            if (o.With != null)
            {
                var g = o.With; g.Doing = new Option { Goal = "word", Way = "escort " + p.First, Verb = "escort", Place = p.At, Minutes = o.Minutes };
                g.Current = new Decision { Minute = Now, Who = g, Chosen = g.Doing, Rejected = new List<Option>() }; Decisions.Add(g.Current);
                g.Until = Now + o.Minutes; g.Travelling = g.Asleep = false; g.Working = true; g.At = "road";
            }
            p.At = "road";
        }
        public static int Risk(int strength, bool escorted) => escorted ? 3 : strength == 2 ? 4 : strength == 1 ? 12 : 30;

        string Arrive(Person p, Option o)
        {
            var pr = o.Promise; int qty = pr.Qty; string cart = p.Id + ":cart";
            bool attacked = Roll(100, p, "road" + pr.Id) < Risk(o.Gear == null ? 0 : o.Gear.Strength(Now), o.With != null);
            Tally("trip: " + o.Way.Split('(')[0].Trim());
            if (o.Gear != null) o.Gear.Wear++;
            if (attacked)
            {
                int lost = (qty + 1) / 2; Move(cart, Outside, pr.Item, lost); qty -= lost; p.Rest = Math.Max(0, p.Rest - 250);
                if (o.Gear != null) o.Gear.Wear = Gear.WornOut;
                Note(p.First + " was robbed on the road and lost " + lost + " " + pr.Item); Tally("robbery");
            }
            Move(cart, pr.Recipient.Id, pr.Item, qty); p.At = pr.Recipient.Usual;
            if (o.With != null) { o.With.At = p.At; o.With.Toward(p).Shift(1, 3); p.Toward(o.With).Shift(3, 3); }
            Note(p.First + " delivered " + qty + " " + pr.Item + " to " + pr.Recipient.First + (Now > pr.FirstDue ? ", late" : ""));
            Settle(pr, qty == pr.Qty);
            return null;
        }

        // ---- promises ----
        void Settle(Promise pr, bool whole)
        {
            bool late = Now > pr.Due;
            Move(pr.Purse, pr.By.Id, Copper, Count(pr.Purse, Copper));
            pr.State = PromiseState.Kept;
            if (pr.Parent != null && pr.Parent.Open) { pr.Parent.Place = "road"; Settle(pr.Parent, whole); }
            Judge(pr, late ? -4 : whole ? 5 : 0, late ? "was late" : "kept their word");
            Tally(late ? "promise kept late" : "promise kept");
        }
        public void Break(Promise pr, string why)
        {
            if (!pr.Open) return;
            pr.State = PromiseState.Broken; Tally("promise broken");
            if (pr.Child != null && pr.Child.Open) Move(pr.Child.Purse, pr.Purse, Copper, Count(pr.Child.Purse, Copper));
            if (pr.Parent != null) Move(pr.Purse, pr.Parent.Purse, Copper, Count(pr.Purse, Copper));
            string payer = pr.To == null || pr.Kind == "haul" && pr.Parent == null ? Outside : pr.To.Id;
            Move(pr.Purse, payer, Copper, Count(pr.Purse, Copper));
            if (pr.Gear != null && pr.Kind == "mend") pr.Gear.Holder = pr.Gear.Owner;
            if (pr.Kind == "haul" && pr.Parent == null) Move(pr.Crate, Outside, pr.Item, Count(pr.Crate, pr.Item));
            if (pr.Parent != null) pr.Parent.Child = null;
            if (pr.Child != null && pr.Child.Open) pr.Child.State = PromiseState.Released;
            Note(pr.By.First + " broke a promise to " + (pr.To == null ? "the guests" : pr.To.First) + " (" + pr.Kind + " " + pr.Item + "): " + why);
            Judge(pr, -20, "broke their word");
        }
        // Only the other party and people who are present form an opinion. Everyone else has to be told.
        void Judge(Promise pr, int trust, string text)
        {
            if (trust == 0) return;
            var f = new Fact { Key = "word:" + pr.Id, Kind = "word", About = pr.By, Promise = pr, Value = trust, SeenAt = Now, Text = pr.By.First + " " + text };
            foreach (var w in People)
            {
                if (w == pr.By || w != pr.To && (w.At != pr.By.At || w.Travelling || w.Asleep)) continue;
                f.Witness = w; Learn(w, f.Told(null)); w.Facts["word:" + pr.Id].Hops = 0;
            }
        }

        void Deadlines()
        {
            for (int i = 0; i < Promises.Count; i++)
            {
                var pr = Promises[i]; if (!pr.Open) continue;
                if (pr.Kind == "supper" && Now >= pr.Due)
                {
                    int n = Math.Min(pr.Qty, Has(pr.By, pr.Item)); Use(pr.By.Id, pr.Item, n);
                    int each = pr.Pay / pr.Qty; Move(pr.Purse, pr.By.Id, Copper, n * each); Move(pr.Purse, Outside, Copper, Count(pr.Purse, Copper));
                    Counts.TryGetValue("guests fed", out var fed); Counts["guests fed"] = fed + n;
                    Counts.TryGetValue("guests turned away", out var away); Counts["guests turned away"] = away + pr.Qty - n;
                    if (n < pr.Qty) Note(pr.By.First + " fed " + n + " of " + pr.Qty + " guests");
                    pr.State = n == pr.Qty ? PromiseState.Kept : PromiseState.Broken;
                }
                else if (Now > pr.Due + 6 * Day && pr.Place != "road") Break(pr, "far too late");
            }
        }
    }
}
