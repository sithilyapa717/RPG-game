using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // Clock, ownership, promises and the action a person is carrying out.
    // Space.cs handles doors, roads and objects. Mind.cs chooses. Social.cs answers. Wrongs.cs covers theft.
    public sealed partial class World
    {
        public const int Tick = 15, Day = 1440;
        public const string Copper = "copper", Outside = "outside";
        public readonly List<Person> People = new List<Person>();
        public readonly Dictionary<string, Person> ById = new Dictionary<string, Person>();
        public readonly Dictionary<string, int> Price = new Dictionary<string, int>(), Food = new Dictionary<string, int>();
        public readonly List<Recipe> Recipes = new List<Recipe>();
        public readonly List<Offer> Offers = new List<Offer>();
        public readonly List<Booking> Calendar = new List<Booking>();
        public readonly List<Gear> Gears = new List<Gear>();
        public readonly List<Promise> Promises = new List<Promise>();
        public readonly List<Crime> Crimes = new List<Crime>();
        public readonly List<Decision> Decisions = new List<Decision>();
        public readonly List<string> Log = new List<string>();
        public readonly SortedDictionary<string, int> Counts = new SortedDictionary<string, int>(StringComparer.Ordinal);
        readonly Dictionary<string, Dictionary<string, int>> stock = new Dictionary<string, Dictionary<string, int>>();
        readonly Dictionary<string, int> expected = new Dictionary<string, int>(); // what must exist in total
        int seed;
        public int Now { get; private set; }
        public int Clock => (Now + 360) % Day; // opens at 06:00 on 10 Reaping
        public int Today => (Now + 360) / Day;

        World() { }
        public World(string folder, int seed = 1459, Action<World> change = null)
        {
            this.seed = seed; string f = folder;
            LoadSpace(f);
            foreach (var r in Table.Rows(f, "goods")) { Price.Add(r[0], int.Parse(r[1])); Food.Add(r[0], int.Parse(r[2])); }
            foreach (var r in Table.Rows(f, "recipes"))
            {
                var x = new Recipe
                {
                    Id = r[0], Label = r[1], Skill = r[2], Level = int.Parse(r[3]), Place = r[4], Needs = Table.Words(r[5]), Minutes = int.Parse(r[6]), Heavy = r[7] == "1",
                    Cure = int.Parse(r[8]), Tool = r[9] == "1", Inputs = Table.Pairs(r[10]), Outputs = Table.Pairs(r[11]), Mends = Table.Number(r[12])
                };
                x.Required = x.Inputs.ToList(); if (x.Tool) x.Required.Add(new KeyValuePair<string, int>("tool", 1));
                Recipes.Add(x);
            }
            foreach (var r in Table.Rows(f, "outside"))
                Offers.Add(new Offer { Buys = r[0] == "buys", Item = r[1], Skill = r[2], Place = r[3], Price = int.Parse(r[4]), Daily = int.Parse(r[5]), Left = r[6].Length > 0 ? 0 : int.Parse(r[5]), Every = Table.Number(r[6]), First = Table.Number(r[7]), From = Table.Number(r[8]) * 60, To = Table.Number(r[9]) * 60 });
            foreach (var r in Table.Rows(f, "calendar"))
                Calendar.Add(new Booking { Kind = r[0], Every = int.Parse(r[1]), First = int.Parse(r[2]), By = r[3], To = r[4], Item = r[5], Qty = int.Parse(r[6]), Pay = int.Parse(r[7]), Hours = int.Parse(r[8]) });
            foreach (var r in Table.Rows(f, "people"))
            {
                var p = new Person
                {
                    Id = r[0], Name = r[1], Household = r[2], Usual = r[3], Generous = int.Parse(r[6]), Careful = int.Parse(r[7]),
                    Diligent = int.Parse(r[8]), Social = int.Parse(r[9]), Proud = int.Parse(r[10]), Honest = int.Parse(r[11]), ToolWear = int.Parse(r[14])
                };
                p.At = p.Home; p.Full = 110 + Roll(40, p, "breakfast"); p.Rest = 640 + Roll(120, p, "sleep"); p.Keys.Add(p.Home);
                Open(p.Id, Copper, int.Parse(r[4]));
                foreach (var s in Table.Pairs(r[5])) p.Skills.Add(s.Key, s.Value);
                foreach (var s in Table.Pairs(r[12])) Open(Food[s.Key] > 0 && s.Value <= 3 ? p.Id : p.Box, s.Key, s.Value); // pockets hold a little food, the chest holds the rest
                foreach (var g in Table.Pairs(r[13])) Gears.Add(new Gear { Id = g.Key + " of " + p.First, Kind = g.Key, Owner = p, Holder = p, Wear = g.Value });
                People.Add(p); ById.Add(p.Id, p);
            }
            People.Sort((a, b) => string.CompareOrdinal(a.Id, b.Id));
            foreach (var p in People) foreach (var q in People) if (p != q) p.Toward(q);
            foreach (var r in Table.Rows(f, "bonds"))
            {
                var b = ById[r[0]].Toward(ById[r[1]]);
                b.Trust = int.Parse(r[2]); b.Warmth = int.Parse(r[3]); b.Why = r[4];
            }
            foreach (var r in Table.Rows(f, "keys")) ById[r[1]].Keys.Add(r[0]);
            foreach (var r in Table.Rows(f, "ambitions"))
                ById[r[0]].Ambitions.Add(new Ambition { Kind = r[1], Item = r[2], Target = int.Parse(r[3]), With = r[4].Length > 0 ? ById[r[4]] : null, Why = r[5] });
            LoadThings(f);
            Open(Outside, Copper, 6000); foreach (var i in new[] { "rivet", "provision", "iron", "fleece" }) Open(Outside, i, 4000);
            change?.Invoke(this);
        }

        // ---- ownership: a pocket and a chest per person ----
        public int Count(string owner, string item) => stock.TryGetValue(owner, out var s) && s.TryGetValue(item, out var n) ? n : 0;
        public int Has(Person p, string item) => Count(p.Id, item) + Count(p.Box, item);
        public int Reach(Person p, string item) => Count(p.Id, item) + (p.At == p.Usual && !p.Travelling ? Count(p.Box, item) : 0);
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
        // Goods leave a person only from the pocket, or from the chest when they stand beside it.
        void Give(Person p, string to, string item, int n)
        {
            if (Reach(p, item) < n) throw new InvalidOperationException(p.Name + " cannot reach " + n + " " + item);
            int box = p.At == p.Usual ? Math.Min(n, Count(p.Box, item)) : 0;
            Move(p.Box, to, item, box); Move(p.Id, to, item, n - box);
        }
        void Make(string owner, string item, int n) { if (item == Copper) throw new InvalidOperationException("Nobody mints copper"); Put(owner, item, n); expected[item] = Expected(item) + n; }
        void Use(string owner, string item, int n) { if (item == Copper) throw new InvalidOperationException("Copper cannot vanish"); Put(owner, item, -n); expected[item] = Expected(item) - n; }
        void Spend(Person p, string item, int n) { int box = p.At == p.Usual ? Math.Min(n, Count(p.Box, item)) : 0; if (box > 0) Use(p.Box, item, box); if (n > box) Use(p.Id, item, n - box); }
        void Unpack(Person p) // back at their own chest, people put away what they need not carry
        {
            if (p.At != p.Usual || p.Travelling || !stock.TryGetValue(p.Id, out var s)) return;
            foreach (var item in Price.Keys) { int keep = Food[item] > 0 ? 2 : 0, n = Count(p.Id, item) - keep; if (n > 0) Move(p.Id, p.Box, item, n); }
        }
        public void Audit()
        {
            foreach (var item in expected.Keys)
            {
                int sum = 0; foreach (var s in stock.Values) if (s.TryGetValue(item, out var n)) { if (n < 0) throw new InvalidOperationException("Overdraft"); sum += n; }
                if (sum != expected[item]) throw new InvalidOperationException("Lost or invented " + item);
            }
            foreach (var t in Things)
            {
                if (t.Users.Count > t.Slots) throw new InvalidOperationException("Too many people at " + t.Id);
                foreach (var u in t.Users) if (u.Station != t || u.At != t.Place) throw new InvalidOperationException(u.Name + " uses " + t.Id + " from somewhere else");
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
        static readonly string[] months = { "Thaw", "Rill", "Bloom", "Leaf", "Hay", "Sun", "Reaping", "Sheaf", "Press", "Smoke", "Frost", "Dark", "Hearth" };
        /// <summary>Twelve months of 30 days and five Hearth Days. The world opens on 10 Reaping, day 190 of the year 418.</summary>
        public static string Date(int minute) { int day = (189 + (minute + 360) / Day) % 365; return day % 30 + 1 + " " + months[day / 30]; }
        public static string Stamp(int minute) => Date(minute) + " " + ((minute + 360) % Day / 60).ToString("00") + ":" + ((minute + 360) % 60).ToString("00");
        public void Note(string text) => Log.Add(Stamp(Now) + "  " + text);
        void Tally(string what) { Counts.TryGetValue(what, out var n); Counts[what] = n + 1; }

        public void Advance(int minutes)
        {
            if(Lives.Count!=0) { AdvanceHomes(minutes); return; }
            if (minutes < 0) throw new ArgumentException("Time only runs forward");
            for (int end = Now + minutes; Now < end;)
            {
                if (Now == 0) Morning();
                Now++;
                if (Clock == 360) Morning();
                Visitors();
                if (Now % Tick == 0) foreach (var p in People) Body(p);
                foreach (var p in People) Finish(p);
                if (Now % 5 == 0) foreach (var p in People) if (!p.Travelling && !p.Asleep) Notice(p);
                if (Now % Tick == 0) Deadlines();
                // Rotate who thinks first so nobody permanently wins ties.
                for (int i = 0; i < People.Count; i++) { var p = People[(i + Now) % People.Count]; if (p.Doing == null) Think(p); }
                if (Now % Tick == 0) Audit();
            }
        }

        void Morning()
        {
            foreach (var o in Offers) o.Left = !o.Visitor || Visiting(o) ? o.Daily : 0;
            if (Now > 0) foreach (var p in People)
            {
                int due = 3 + Math.Max(0, Has(p, Copper) - 50) / 8, paid = Math.Min(due, Has(p, Copper)); // rent and dues leave town
                Move(p.Id, Outside, Copper, paid); p.Arrears += due - paid;
                p.Company = Math.Max(0, p.Company - 15);
                foreach (var k in p.Borrowed) p.Keys.Remove(k);
                p.Borrowed.Clear();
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

        // ---- carrying out a choice ----
        IEnumerable<KeyValuePair<string, int>> Carries(Option o)
        {
            if (o.Verb == "make" || o.Verb == "mend") return o.Recipe.Required;
            if (o.Verb == "sell" || o.Verb == "deliver" || o.Verb == "gift" || o.Verb == "offer" || o.Verb == "eat" || o.Verb == "peddle") return new[] { new KeyValuePair<string, int>(o.Item, Math.Max(1, o.Qty)) };
            if (o.Verb == "barter") return new[] { new KeyValuePair<string, int>(o.Swap, 1) };
            return Enumerable.Empty<KeyValuePair<string, int>>();
        }
        void Pack(Person p, Option o)
        {
            if (o.Place == p.Usual) return; // work happens beside the chest
            foreach (var x in Carries(o)) { int n = Math.Min(Count(p.Box, x.Key), x.Value - Count(p.Id, x.Key)); if (n > 0) Move(p.Box, p.Id, x.Key, n); }
        }

        void Start(Person p, Option o)
        {
            p.Doing = o; Rest(p);
            bool fetch = o.Place != p.Usual && Carries(o).Any(x => Count(p.Id, x.Key) < x.Value && Count(p.Box, x.Key) > 0);
            if (fetch && p.At == p.Usual) { Pack(p, o); fetch = false; }
            p.Fetching = fetch; Go(p, fetch ? p.Usual : o.Place);
        }
        void Rest(Person p)
        {
            p.Working = p.Heavy = p.Asleep = p.Travelling = p.Fetching = p.Waiting = false; p.Route = null;
            Release(p);
        }

        void Begin(Person p)
        {
            var o = p.Doing; string trouble = Ready(p, o);
            if (trouble != null) { Fail(p, o, trouble); return; }
            p.Until = Now + Math.Max(1, o.Minutes); p.LegStart = Now; p.Phase = 0;
            if (o.Verb == "make" || o.Verb == "mend")
            {
                if (o.Recipe.Needs.Count > 0)
                {
                    if (!Claim(p, o.Recipe.Needs[0])) { Fail(p, o, "in use"); return; }
                    p.Until = Now + o.Recipe.Minutes / o.Recipe.Needs.Count;
                }
                foreach (var i in o.Recipe.Inputs) Spend(p, i.Key, i.Value); // interrupted work does not give materials back
                p.Working = true; p.Heavy = o.Recipe.Heavy;
            }
            // Somebody idling will stay to finish a conversation.
            else if (o.With != null && o.Verb != "haul" && o.Verb != "steal" && o.With.Doing != null && o.With.Doing.Verb == "wait") o.With.Until = Math.Max(o.With.Until, p.Until + 1);
            if (o.Verb == "haul") { p.Working = p.Heavy = true; Depart(p, o); }
            else if (o.Verb == "sleep") { p.Asleep = true; Claim(p, "sleep"); LockIn(p); }
            else if (o.Verb == "eat" || o.Verb == "talk" || o.Verb == "lesson") Claim(p, "sit");
            else if (o.Verb == "wait") { if (p.At != p.Usual || !Claim(p, "trade")) Claim(p, "sit"); }
        }

        string Ready(Person p, Option o)
        {
            if (o.Verb == "make" || o.Verb == "mend")
            {
                foreach (var i in o.Recipe.Required) if (Reach(p, i.Key) < i.Value) return "no " + i.Key;
                if (o.Verb == "mend" && (o.Gear.Holder != p || o.Gear.Strength(Now) == 2)) return "nothing to mend";
            }
            if (o.Promise != null && !o.Promise.Open) return "already settled";
            if (o.Offer != null && o.Offer.Visitor && !Visiting(o.Offer)) return "merchant gone";
            if (o.With != null && o.Verb != "escort" && o.Verb != "haul" && o.Verb != "unload" && o.Verb != "steal" && (o.With.At != p.At || o.With.Asleep || o.With.Travelling))
            {
                p.Facts.Remove("where:" + o.With.Id); AskAround(p, o.With);
                return "away";
            }
            return null;
        }

        void Fail(Person p, Option o, string why)
        {
            int wait = why == "away" ? 90 : why == "in use" ? 60 : why == "not now" ? 180 : why == "road blocked" ? 30 : why == "locked" ? 240 : why == "does not know" ? 3 * Day : 720;
            p.Refused[Key(o)] = Now + wait;
            if (why == "locked") p.Block = new Block { Kind = why, Place = p.Fetching ? p.Usual : o.Place, Step = p.At, Wanted = o, Until = Now + 240 };
            if (why == "in use") p.Block = new Block { Kind = why, Place = p.At, Need = o.Recipe.Needs[0], Wanted = o, Until = Now + 120 };
            p.Current.Result = "failed: " + why; Tally("setback: " + (why.StartsWith("no ") ? "missing goods" : why));
            p.Doing = null; Rest(p);
        }
        static string Key(Option o) => o.Verb + "|" + (o.With == null ? "" : o.With.Id) + "|" + (o.Recipe != null && o.Verb != "order" ? o.Recipe.Id : o.Item) + "|" + (o.Promise == null || o.Verb == "make" ? 0 : o.Promise.Id) + (o.With == null && o.Item == null ? "|" + o.Place : "");

        void Finish(Person p)
        {
            if (p.Doing == null || Now < p.Until) return;
            var o = p.Doing;
            if (p.Travelling) { Walk(p); return; }
            if ((o.Verb == "make" || o.Verb == "mend") && p.Phase + 1 < o.Recipe.Needs.Count)
            {
                if (!Claim(p, o.Recipe.Needs[p.Phase + 1])) { if (!p.Waiting) { p.Waiting = true; p.WaitSince = Now; Tally("waited in line"); } p.Until = Now + 1; return; }
                p.Waiting = false; p.Phase++; p.LegStart = Now;
                p.Until = Now + (p.Phase == o.Recipe.Needs.Count - 1 ? o.Recipe.Minutes - o.Recipe.Minutes / o.Recipe.Needs.Count * p.Phase : o.Recipe.Minutes / o.Recipe.Needs.Count); return;
            }
            string problem = Apply(p, o);
            if (p.Doing != o || p.Travelling) return; // one action led straight into the next
            if (problem != null) { Fail(p, o, problem); return; }
            p.Current.Result = "done"; p.Doing = null; Rest(p); Unpack(p);
        }

        // Results of completed actions. Returns a reason when something or somebody said no.
        string Apply(Person p, Option o)
        {
            switch (o.Verb)
            {
                case "wait": case "sleep": case "escort": return null;
                case "queue": if (Free(p, o.Block.Place, o.Block.Need)) { p.Refused.Remove(Key(o.Block.Wanted)); p.Block = null; } return null;
                case "force":
                    var door = Places[o.Block.Place]; door.Locked = false; door.Forced = true; Clear(p, o.Block); Tally("door forced");
                    Note(p.First + " forced the door of the " + door.Label);
                    foreach (var w in Near(o.Block.Place)) if (w != p && !w.Keys.Contains(door.Id)) Learn(w, new Fact { Key = "forced:" + door.Id + Now, Kind = "forced", About = p, Text = door.Id, SeenAt = Now, Witness = w });
                    return null;
                case "knock": return Knock(p, o);
                case "steal": return Steal(p, o);
                case "putback": return PutBack(p, o);
                case "acquire": return Acquire(p, o);
                case "eat":
                    if (Reach(p, o.Item) < 1) return "no " + o.Item;
                    Spend(p, o.Item, 1); p.Full = Math.Min(200, p.Full + Food[o.Item]); p.Meals++; return null;
                case "make":
                    foreach (var x in o.Recipe.Outputs) { Make(p.At == p.Usual ? p.Box : p.Id, x.Key, x.Value); p.Lacks.Remove(x.Key); }
                    if (o.Promise != null && o.Promise.Kind == "goods" && o.Recipe.Outputs.Any(x => x.Key == o.Promise.Item)) Note(p.First + " made " + o.Promise.Item + " for " + o.Promise.To.First);
                    Worked(p, o.Recipe);
                    foreach (var x in o.Recipe.Outputs)
                        foreach (var offer in Offers) if (offer.Buys && offer.Item == x.Key && offer.Place == p.At) SellOut(p, offer, Has(p, x.Key));
                    return null;
                case "mend":
                    o.Gear.Wear = 0; o.Gear.Patch = o.Recipe.Mends; o.Gear.CuredAt = Now + o.Recipe.Cure;
                    if (o.Promise != null) { o.Promise.WorkDone = true; o.Promise.Recipe = o.Recipe; }
                    Worked(p, o.Recipe);
                    Note(p.First + " mended the " + o.Gear.Id + " (" + o.Recipe.Label + ")");
                    return null;
                case "sell": SellOut(p, o.Offer, o.Qty); return null;
                case "import":
                    int n = Math.Min(o.Qty, Math.Min(o.Offer.Left, Has(p, Copper) / o.Offer.Price)); if (n < 1) return "too dear";
                    Move(p.Id, Outside, Copper, n * o.Offer.Price); Move(Outside, p.Id, o.Item, n); o.Offer.Left -= n; p.Lacks.Remove(o.Item);
                    if (o.Offer.Visitor) Note(p.First + " bought " + n + " " + o.Item + " from the visiting merchant"); return null;
                case "haul": return ComeBack(p, o);
                case "unload": return Arrive(p, o);
                default: return Meet(p, o);
            }
        }

        void Worked(Person p, Recipe r)
        {
            if (r.Skill.Length > 0) { p.Practice.TryGetValue(r.Skill, out var n); p.Practice[r.Skill] = n + 1; }
            if (r.Tool && ++p.ToolWear >= 26) { Spend(p, "tool", 1); p.ToolWear = 0; Note(p.First + "'s working tool wore out"); Tally("tool worn out"); }
        }

        void SellOut(Person p, Offer offer, int qty)
        {
            int n = Math.Min(Math.Min(offer.Left, Math.Min(qty, Math.Min(Reach(p, offer.Item), Spare(p, offer.Item)))), Count(Outside, Copper) / offer.Price);
            if (n < 1) return;
            Give(p, Outside, offer.Item, n); Move(Outside, p.Id, Copper, n * offer.Price); offer.Left -= n;
        }

        // ---- fetching goods along the dangerous road ----
        void Depart(Person p, Option o)
        {
            Move(o.Promise.Crate, p.Id + ":cart", o.Promise.Item, o.Promise.Qty);
            o.Promise.Place = "road"; if (o.Promise.Parent != null) o.Promise.Parent.Place = "road";
            Note(p.First + " set out to fetch goods for " + o.Promise.Recipient.First + ", " + o.Way);
            if (o.With != null)
            {
                var g = o.With; if (g.Current != null && g.Doing != null) g.Current.Result = "left with " + p.First;
                Rest(g); g.Doing = new Option { Goal = "word", Way = "escort " + p.First, Verb = "escort", Place = p.At, Minutes = o.Minutes };
                g.Current = new Decision { Minute = Now, Who = g, Chosen = g.Doing, Rejected = new List<Option>() }; Decisions.Add(g.Current);
                g.Until = Now + o.Minutes + 1; g.LegStart = Now; g.Working = true; g.At = "road";
            }
            p.At = "road";
        }
        public static int Risk(int strength, bool escorted) => escorted ? 3 : strength == 2 ? 4 : strength == 1 ? 12 : 30;

        string ComeBack(Person p, Option o)
        {
            var pr = o.Promise; string cart = p.Id + ":cart"; int qty = Count(cart, pr.Item);
            bool attacked = Roll(100, p, "road" + pr.Id) < Risk(o.Gear == null ? 0 : o.Gear.Strength(Now), o.With != null);
            Tally("trip: " + o.Way.Split('(')[0].Trim());
            if (o.Gear != null) o.Gear.Wear++;
            if (attacked)
            {
                int lost = (qty + 1) / 2; Move(cart, Outside, pr.Item, lost); p.Rest = Math.Max(0, p.Rest - 250);
                if (o.Gear != null) o.Gear.Wear = Gear.WornOut;
                Note(p.First + " was robbed on the road and lost " + lost + " " + pr.Item); Tally("robbery");
            }
            p.At = "gate"; pr.Place = "cart"; if (pr.Parent != null) pr.Parent.Place = "cart";
            if (o.With != null) { o.With.At = p.At; o.With.Toward(p).Shift(1, 3); p.Toward(o.With).Shift(3, 3); }
            p.Doing = new Option { Goal = "word", Way = "bring the goods to " + pr.Recipient.First, Verb = "unload", Place = pr.Recipient.Usual, Minutes = 5, Promise = pr, Item = pr.Item };
            Rest(p); Go(p, p.Doing.Place); return null;
        }
        string Arrive(Person p, Option o)
        {
            var pr = o.Promise; string cart = p.Id + ":cart"; int qty = Count(cart, pr.Item);
            Move(cart, pr.Recipient.Box, pr.Item, qty);
            Note(p.First + " delivered " + qty + " " + pr.Item + " to " + pr.Recipient.First + (Now > pr.FirstDue ? ", late" : ""));
            Settle(pr, qty == pr.Qty); return null;
        }

        // ---- promises ----
        void Settle(Promise pr, bool whole)
        {
            bool late = Now > pr.Due;
            Move(pr.Purse, pr.By.Id, Copper, Count(pr.Purse, Copper));
            pr.State = PromiseState.Kept;
            if (pr.Parent != null && pr.Parent.Open) Settle(pr.Parent, whole);
            Judge(pr, late ? -4 : whole ? 5 : 0, late ? "was late" : "kept their word");
            Credit(pr.By, late ? 0 : 1);
            Tally(late ? "promise kept late" : "promise kept");
        }
        public void Break(Promise pr, string why)
        {
            if (!pr.Open) return;
            pr.State = PromiseState.Broken; Tally("promise broken"); Credit(pr.By, -5);
            if (pr.Parent != null) pr.Parent.Child = null;
            if (pr.Child != null && pr.Child.Open) { pr.Child.State = PromiseState.Released; Move(pr.Child.Purse, pr.Purse, Copper, Count(pr.Child.Purse, Copper)); }
            if (pr.Parent != null) Move(pr.Purse, pr.Parent.Purse, Copper, Count(pr.Purse, Copper));
            string payer = pr.To == null || pr.Kind == "haul" && pr.Parent == null ? Outside : pr.To.Id;
            Move(pr.Purse, payer, Copper, Count(pr.Purse, Copper));
            if (pr.Gear != null && pr.Kind == "mend") pr.Gear.Holder = pr.Gear.Owner;
            if (pr.Kind == "haul" && pr.Parent == null) Move(pr.Crate, Outside, pr.Item, Count(pr.Crate, pr.Item));
            if (pr.To != null) pr.By.Toward(pr.To).Regret = true;
            Note(pr.By.First + " broke a promise to " + (pr.To == null ? "the guests" : pr.To.First) + " (" + pr.Kind + " " + pr.Item + "): " + why);
            Judge(pr, -20, "broke their word");
        }
        // Only the other party and people who are present form an opinion. Everyone else has to be told.
        void Judge(Promise pr, int trust, string text)
        {
            if (trust == 0) return;
            foreach (var w in People)
            {
                if (w == pr.By || w != pr.To && (w.At != pr.By.At || w.Travelling || w.Asleep)) continue;
                Learn(w, new Fact { Key = "word:" + pr.Id, Kind = "word", About = pr.By, Promise = pr, Value = trust, SeenAt = Now, Witness = w, Text = pr.By.First + " " + text });
            }
        }

        void Deadlines()
        {
            for (int i = 0; i < Promises.Count; i++)
            {
                var pr = Promises[i]; if (!pr.Open) continue;
                if (pr.Kind == "supper" && Now >= pr.Due)
                {
                    int n = Math.Min(pr.Qty, Has(pr.By, pr.Item)), box = Math.Min(n, Count(pr.By.Box, pr.Item)); Use(pr.By.Box, pr.Item, box); Use(pr.By.Id, pr.Item, n - box);
                    int each = pr.Pay / pr.Qty; Move(pr.Purse, pr.By.Id, Copper, n * each); Move(pr.Purse, Outside, Copper, Count(pr.Purse, Copper));
                    Counts.TryGetValue("guests fed", out var fed); Counts["guests fed"] = fed + n;
                    Counts.TryGetValue("guests turned away", out var away); Counts["guests turned away"] = away + pr.Qty - n;
                    if (n < pr.Qty) Note(pr.By.First + " fed " + n + " of " + pr.Qty + " guests");
                    pr.State = n == pr.Qty ? PromiseState.Kept : PromiseState.Broken; Credit(pr.By, n == pr.Qty ? 1 : -3);
                }
                else if (Now > pr.Due + 6 * Day && pr.Place != "road" && pr.Place != "cart") Break(pr, "far too late");
            }
        }
    }
}
