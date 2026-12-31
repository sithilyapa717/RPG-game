using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public sealed class Technique { public string Name, Source; public int Skill, Day, Today; public List<string> Contexts = new List<string>(); }
    public sealed class Entry { public string Tab, Text, Source; public int At; }
    /// <summary>One living or working creature. It keeps its wounds, and once it is gone it is gone.</summary>
    public sealed class Beast { public string Id, Kind, Ruin = ""; public float E, N; public int Health, Gone, Hurt; public bool Calm, Seen, Heard, Asleep; }
    public sealed class RuinState { public string Id; public bool Heard, Found, Entered, Open, Taken, Copied, Settled; public int Drained; public List<string> Searched = new List<string>(); }

    /// <summary>The player: one body, one pack and one memory. Nothing in here tells the town what to do.</summary>
    public sealed class Journey
    {
        public int Health = 100, Mana = 60, Focus = 6, Fed = 100, Down, WeakUntil, Armour; public float Stamina = 80;
        public int ManaAt, FocusAt, MoteUntil, Lit, Falls;
        public Dictionary<string, int> Bag = new Dictionary<string, int>(); public Dictionary<string, Technique> Known = new Dictionary<string, Technique>();
        public string Weapon = "Travel staff"; public int Loaded; // charges left in the stone you are using
        public HashSet<string> Facts = new HashSet<string>(); public List<Entry> Book = new List<Entry>(); public string Pinned = "";
        public Dictionary<string, Beast> Beasts = new Dictionary<string, Beast>(); public Dictionary<string, RuinState> Ruins = new Dictionary<string, RuinState>();
        public Dictionary<string, int> Shelves = new Dictionary<string, int>(); public int Restocked;

        // the guild
        public List<Posting> Board = new List<Posting>(); public int Rank = -1, Service, Issued, Finished, GuildFund, Custody; public Dictionary<string, int> Credits = new Dictionary<string, int>();
        // the river
        public Rescue River = new Rescue(); public List<Deed> Deeds = new List<Deed>(); public int Due, Wake;

        public int MostStamina(int now) => now < WeakUntil ? 50 : 80;
        public int Has(string item) => Bag.TryGetValue(item, out int n) ? n : 0;
        public void Take(string item, int n = 1) { int left = Has(item) + n; if (left < 0) throw new InvalidOperationException("No " + item); if (left == 0) Bag.Remove(item); else Bag[item] = left; }
        public int Skill(string name) => Known.TryGetValue(name, out var t) ? t.Skill : 0;
        public bool Can(string name) => Known.ContainsKey(name);
        /// <summary>Words for a proficiency, as a stranger would put it.</summary>
        public static string Word(int skill) => skill >= 80 ? "mastery" : skill >= 50 ? "reliable" : skill >= 20 ? "working use" : "familiar";
    }

    /// <summary>Something you did that people talk about. The story travels, and not every teller gets it right.</summary>
    public sealed class Deed { public string Text, Wrong, Area; public int At; public HashSet<string> Heard = new HashSet<string>(), Put = new HashSet<string>(); }

    public sealed partial class World
    {
        // The traveller's purse sits in the audited town ledger. Copper crosses to and from everybody else here.
        internal void Earn(int n) { if (n <= 0) return; Put("traveller", Copper, n); expected[Copper] = Expected(Copper) + n; }
        internal void PayOut(int n) { if (n <= 0) return; Put("traveller", Copper, -n); expected[Copper] = Expected(Copper) - n; }
        internal void PayIn(string id, int n) { Put(id, Copper, n); expected[Copper] = Expected(Copper) + n; } // to one of the twelve
        internal void EatOwn() => Use("traveller", "meal", 1);
    }

    public sealed partial class LandSession
    {
        public Journey You;
        public int Day => Town.Now / World.Day;
        /// <summary>Starts the player's own story. A session without one runs exactly as before.</summary>
        public void BeginJourney(string estate)
        {
            if (You != null) return; Lore.Load(estate); You = new Journey(); var y = You; y.ManaAt = y.FocusAt = Town.Now; y.Bag["Travel staff"] = 1; y.Bag["Half a brass token"] = 1; y.Bag["Folded letter"] = 1; y.Bag["Dressing"] = 2;
            int purse = Town.Count("traveller", World.Copper); if (purse < 24) Town.Earn(24 - purse); // two silver
            y.Known["Staff work"] = new Technique { Name = "Staff work", Skill = 10, Source = "Years on the road" };
            foreach (var n in Lore.Nests) y.Beasts[n.Id] = new Beast { Id = n.Id, Kind = n.Kind, E = n.E, N = n.N, Health = Lore.Kinds[n.Kind].Health, Asleep = n.Kind == "M005" || n.Kind == "M006" };
            // A glassback rattles in a trapped mooring at the east steps, and has since before you came.
            y.Beasts["Steps"] = new Beast { Id = "Steps", Kind = "M001", E = TownPlan.East(24, -6), N = TownPlan.North(24, -6), Health = Lore.Kinds["M001"].Health };
            foreach (var g in Lore.Goods) y.Shelves[g.Name] = g.Stock;
            Write("Now", "Tavia, who taught you, promised to meet you here. She did not come.", "What you know"); y.Due = Town.Now + 1; OpenBoard();
        }

        // ---------- the journal ----------
        public Entry Write(string tab, string text, string source)
        {
            var old = You.Book.Find(e => e.Tab == tab && e.Text == text); if (old != null) return null; var n = new Entry { Tab = tab, Text = text, Source = source, At = Town.Now }; You.Book.Add(n); if (You.Book.Count > 400) You.Book.RemoveAt(1); return n;
        }
        public bool Knows(string fact) => You.Facts.Contains(fact);
        internal bool Learn(string fact) => You.Facts.Add(fact);

        // ---------- time passing for the player ----------
        void YouTick()
        {
            var y = You; Restore(); RiverTick(); BoardTick(); Gossip(); if (Town.Now - y.Restocked >= 3 * World.Day) { y.Restocked = Town.Now; foreach (var g in Lore.Goods) if (y.Shelves[g.Name] < g.Stock) y.Shelves[g.Name]++; }
            foreach (var b in y.Beasts.Values) if (b.Gone == 0 && b.Hurt > 0 && Town.Now - b.Hurt > World.Day) { b.Health = Lore.Kinds[b.Kind].Health; b.Hurt = 0; }
            y.Due = NextMoment();
        }
        int NextMoment() { int hour = (Town.Now / 60 + 1) * 60, next = hour; foreach (int t in RiverMoments()) if (t > Town.Now && t < next) next = t; foreach (var p in You.Board) if (p.DoneAt > Town.Now && p.DoneAt < next) next = p.DoneAt; return next; }
        /// <summary>Quiet time gives back focus, mana and strength. Calling it more often changes nothing.</summary>
        public void Restore()
        {
            var y = You; while (Town.Now - y.FocusAt >= 10) { y.FocusAt += 10; if (y.Focus < 6) y.Focus++; }
            while (Town.Now - y.ManaAt >= 60)
            {
                y.ManaAt += 60; bool night = Clocked(y.ManaAt) < 360 || Clocked(y.ManaAt) >= 1320; y.Mana = Math.Min(60, y.Mana + (night ? 10 : 5)); y.Fed = Math.Max(0, y.Fed - 3); if (y.Down == 0 && y.Fed > 0) y.Health = Math.Min(100, y.Health + (night ? 4 : 2));
            }
        }
        static int Clocked(int minute) => (minute + 360) % World.Day;
        /// <summary>Danger or pain: concentration has to start again.</summary>
        public void Disturb() => You.FocusAt = Town.Now;
        public string Eat()
        {
            if (Town.Count("traveller", "meal") == 0) return "You have no meal left."; if (You.Fed > 85) return "You are not hungry."; Town.EatOwn(); You.Fed = Math.Min(100, You.Fed + 45); You.Health = Math.Min(100, You.Health + 8); return "You eat. That helps.";
        }
        public string Dress()
        {
            if (You.Has("Dressing") == 0) return "You have no dressing. Cooks and healers sell them."; if (You.Health >= 100) return "You are not hurt."; You.Take("Dressing", -1); int heal = You.Can("Graft Read") ? 35 : 25; You.Health = Math.Min(100, You.Health + heal); return "You bind the wound.";
        }

        // ---------- the body ----------
        public void Breathe(float seconds) { var y = You; y.Stamina = Math.Min(y.MostStamina(Town.Now), y.Stamina + 12 * seconds); }
        public bool Exert(float cost) { if (You.Down > 0 || You.Stamina < cost) return false; You.Stamina -= cost; return true; }
        public int Harm(int amount)
        {
            var y = You; if (y.Down > 0 || amount <= 0) return 0; int n = Math.Max(1, amount * (100 - y.Armour) / 100); Disturb(); y.Health = Math.Max(0, y.Health - n); if (y.Health == 0) { y.Down = 1; y.Falls++; } return n;
        }
        /// <summary>Somebody reached you in time.</summary>
        public void Stabilise(string who, int fee)
        {
            var y = You; y.Down = 0; y.Health = 10; y.WeakUntil = Town.Now + World.Day; y.Stamina = Math.Min(50, y.Stamina); int paid = Math.Min(fee, Purse); if (paid > 0) { Town.PayOut(paid); Town.EstateRegion.Treasury += paid; }
            Write("People", who + " bound your wounds when you were down.", "You remember it");
        }
        public int Strike(bool heavy)
        {
            var y = You; int hit = y.Weapon == "Travel staff" ? 10 : y.Weapon.EndsWith("sword", StringComparison.Ordinal) ? 14 : 18; if (heavy) hit = hit * 5 / 2; return hit + hit * y.Skill("Staff work") / 200;
        }
        public string Wield(string item) { if (You.Has(item) == 0) return "You do not have that."; You.Weapon = item; return "You carry the " + item.ToLowerInvariant() + " in your hand."; }
        public static bool IsWeapon(string item) => item == "Travel staff" || item.EndsWith("sword", StringComparison.Ordinal) || Lore.Ruins.Values.Any(r => r.FindKind == "legendary" && r.Find == item);

        // ---------- learning ----------
        public bool Teach(string name, string source)
        {
            if (You.Known.ContainsKey(name)) return false; You.Known[name] = new Technique { Name = name, Skill = 5, Source = source, Day = Day, Today = 6 }; Write("Changes", "You learned the first steps of " + name + ".", source); return true;
        }
        /// <summary>A new situation teaches 3, a deliberate repeat that worked 1, the same solved thing nothing. Six a day at most.</summary>
        public int Practise(string name, string context, bool worked = true)
        {
            if (!You.Known.TryGetValue(name, out var t)) return 0; if (t.Day != Day) { t.Day = Day; t.Today = 0; } int gain = !t.Contexts.Contains(context) ? 3 : worked && Lore.Hash(name + context, Town.Now / 60, 3) == 0 ? 1 : 0; gain = Math.Min(gain, Math.Min(6 - t.Today, 100 - t.Skill)); if (gain <= 0) return 0;
            if (!t.Contexts.Contains(context)) { t.Contexts.Add(context); if (t.Contexts.Count > 60) t.Contexts.RemoveAt(0); } t.Skill += gain; t.Today += gain; return gain;
        }
        /// <summary>Half the angle of the cone in which an aimed working lands: 12 degrees for a beginner, 2 for a master.</summary>
        public float Aim(string name) => 12 - You.Skill(name) / 10f;

        // ---------- magic ----------
        public string CannotCast(string name)
        {
            var y = You; var w = Lore.Magic(name); if (w == null || !y.Can(name)) return "You have not learned " + name + "."; if (y.Down > 0) return "You cannot stand.";
            bool slot = y.Has("Slotted wand") > 0, tool = w.Tool == "wand" ? slot || y.Has("Plain scale wand") > 0 || y.Has("Borrowed wand") > 0 : w.Tool == "slot" ? slot : w.Tool == "clasp" ? y.Has("Guard clasp") > 0 : y.Has("Socketed sword") > 0 && y.Weapon == "Socketed sword" || y.Weapon == "Answer";
            if (!tool) return w.Tool == "wand" ? "You need a wand." : w.Tool == "slot" ? "You need a slotted wand." : w.Tool == "clasp" ? "You need a guard clasp." : "You need a socketed sword in your hand."; if (y.Mana < w.Mana) return "Not enough mana."; if (y.Focus < w.Focus) return "You cannot concentrate. Rest a little.";
            return y.Loaded + y.Has("Charged ringstone") * 3 < w.Charge ? "You need a charged ringstone." : null;
        }
        public string Cast(string name, string context)
        {
            string no = CannotCast(name); if (no != null) return no; var y = You; var w = Lore.Magic(name); y.Mana -= w.Mana; y.Focus -= w.Focus; if (y.Focus == 6 - w.Focus) y.FocusAt = Town.Now; Drain(w.Charge); if (name == "Lantern mote") y.MoteUntil = Town.Now + 10; Practise(name, context); return null;
        }
        void Drain(int n) { var y = You; while (n-- > 0) { if (y.Loaded == 0) { y.Take("Charged ringstone", -1); y.Loaded = 3; } if (--y.Loaded == 0) y.Take("Empty ringstone"); } }
        /// <summary>An artifact or a legendary weapon uses one charge each time its magic is woken.</summary>
        public string Wake(string item) { if (You.Has(item) == 0) return "You do not have that."; if (You.Loaded + You.Has("Charged ringstone") < 1) return "It stays quiet. It needs a charged ringstone."; Drain(1); return null; }

        // ---------- buying ----------
        static readonly string[] shops = { "smith", "cook", "weaver" };
        public IEnumerable<Lore.Good> Sold(string trade) => Lore.Goods.Where(g => g.Seller == trade);
        public string Buy(string item, string area)
        {
            var g = Lore.Goods.Find(x => x.Name == item); if (g == null) return "Nobody sells that."; var r = Town.EstateRegion; if (You.Shelves[item] <= 0) return "Sold out. More comes in every few days."; if (Purse < g.Price) return "That costs " + g.Price + " copper. You have " + Purse + ".";
            var seller = r.Areas[area].Where(c => c.Job == g.Seller && r.Available(c)).OrderBy(c => c.Coins).FirstOrDefault(); if (seller == null) return "Nobody here can sell you that."; if (item.StartsWith("Recharge", StringComparison.Ordinal)) { if (You.Has("Empty ringstone") == 0) return "Bring an empty ringstone to exchange."; You.Take("Empty ringstone", -1); item = "Charged ringstone"; }
            Town.PayOut(g.Price); seller.Coins += g.Price; You.Shelves[g.Name]--; You.Take(item); if (item == "Padded coat") You.Armour = 25; if (item.EndsWith("sword", StringComparison.Ordinal)) You.Weapon = item; Town.Note("Traveller bought: " + item.ToLowerInvariant() + ", from " + seller.Name); return seller.Name + " sold you: " + item.ToLowerInvariant() + ".";
        }
        /// <summary>The practice yard lends a plain wand and shows you the first light, against a silver you get back.</summary>
        public string BorrowWand()
        {
            if (You.Has("Borrowed wand") > 0) { You.Take("Borrowed wand", -1); You.GuildFund -= 12; Town.Earn(12); return "You hand the wand back and get your silver."; } if (Purse < 12) return "The deposit is one silver, 12 copper."; Town.PayOut(12); You.GuildFund += 12; You.Take("Borrowed wand"); Teach("Lantern mote", "A lesson in the guild yard"); return "You leave a silver and learn to wake a light. Press 1 to try it.";
        }

        // ---------- what people tell you ----------
        /// <summary>Asks somebody for news. What you hear goes into Tales, with who said it.</summary>
        public string News(string id, string name, string area)
        {
            var y = You; int roll = Lore.Hash(id, Day, 100);
            foreach (var d in y.Deeds) if (d.Heard.Contains(area) && !d.Put.Contains(area)) { string said = d.Wrong != null && Lore.Hash(id + d.Text, 5, 100) < 45 ? d.Wrong : d.Text; if (Write("Tales", said, name) != null) return said; }
            if (roll < 45) { var b = Nearest(area, x => !x.Heard && x.Ruin == "" && !x.Asleep); if (b != null) { b.Heard = true; var k = Lore.Kinds[b.Kind]; string s = "Keep your eyes open " + Direction(area, b.E, b.N) + ". " + Capital(k.Trace) + "."; Write("Tales", s, name); return s; } }
            if (roll < 85) { var near = Lore.Ruins.Values.Where(d => d.Area == Catchment(area) && !State(d.Id).Heard && d.E != 0).OrderBy(d => Lore.Hash(d.Id + id, 2, 1000)).FirstOrDefault(); if (near != null) { State(near.Id).Heard = true; string s = "There is an old place " + Direction(near.Area, near.E, near.N) + ". " + Capital(near.Trace) + ". Nobody goes in."; Write("Tales", s, name); return s; } }
            var news = Bulletin.Count > 0 && roll % 2 == 0 ? Bulletin : Town.EstateRegion.News; if (news.Count == 0) return "Nothing new. That is good news."; string last = news[news.Count - 1 - roll % Math.Min(6, news.Count)]; Write("Tales", last, name); return last;
        }
        static string Capital(string s) => s.Length == 0 ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
        public RuinState State(string id) { if (!You.Ruins.TryGetValue(id, out var s)) You.Ruins[id] = s = new RuinState { Id = id }; return s; }
        /// <summary>The district a settlement belongs to for its ruins.</summary>
        public string Catchment(string area)
        {
            if (Lore.Ruins.Values.Any(d => d.Area == area)) return area; string at = area; for (int i = 0; i < 40 && Roads.TryGetValue(at, out var e); i++) { at = e.To; if (Lore.Ruins.Values.Any(d => d.Area == at)) return at; } return City;
        }
        static Dictionary<string, float[]> Spots; // where each settlement lies, told by the map and the same for every game
        public static void Survey(IEnumerable<KeyValuePair<string, float[]>> places) => Spots = places.ToDictionary(p => p.Key, p => p.Value);
        public static float Apart(float a, float b, float c, float d) => (float)Math.Sqrt((a - c) * (a - c) + (b - d) * (b - d));
        Beast Nearest(string area, Func<Beast, bool> which) { if (Spots == null || !Spots.TryGetValue(area, out var s)) return null; Beast best = null; float near = 6000; foreach (var b in You.Beasts.Values) { if (b.Gone != 0 || b.Calm || !which(b)) continue; float d = Apart(b.E, b.N, s[0], s[1]); if (d < near) { near = d; best = b; } } return best; }
        public string Direction(string area, float e, float n)
        {
            if (Spots == null || !Spots.TryGetValue(area, out var s)) return "out there"; double turn = Math.Atan2(e - s[0], n - s[1]) * 180 / Math.PI; string[] names = { "north", "north-east", "east", "south-east", "south", "south-west", "west", "north-west" }; float km = Apart(e, n, s[0], s[1]) / 1000; return (km < .8f ? "close by, " : km < 1.6f ? "about a mile " : (int)Math.Round(km) + " km ") + names[((int)Math.Round(turn / 45) + 8) % 8] + " of here";
        }
        /// <summary>Stories travel a settlement or two a day along the roads.</summary>
        void Gossip()
        {
            if (Town.Now % World.Day != 0) return; foreach (var d in You.Deeds) { if (d.Heard.Count > 60) continue; foreach (var e in Roads.Values) { bool a = d.Heard.Contains(e.From), b = d.Heard.Contains(e.To); if (a != b && Lore.Hash(e.From + d.Text, Day, 3) == 0) d.Put.Remove(a ? e.To : e.From); if (a != b && Lore.Hash(e.From + d.Text, Day, 3) == 0) d.Heard.Add(a ? e.To : e.From); } }
        }
        public void Did(string text, string wrong, string area) { You.Deeds.Add(new Deed { Text = text, Wrong = wrong, Area = area, At = Town.Now, Heard = { area } }); Write("Changes", text, "You were there"); Town.EstateRegion.Publish(text); }
        /// <summary>Pays the Guild of Letters to put a false story right where it is told. Older copies elsewhere stay wrong.</summary>
        public string Correct(string area)
        {
            var d = You.Deeds.Find(x => x.Wrong != null && x.Heard.Contains(area) && !x.Put.Contains(area) && You.Book.Any(e => e.Tab == "Tales" && e.Text == x.Wrong)); if (d == null) return "You have not heard a false story here."; if (Purse < 2) return "A reading costs two copper."; Town.PayOut(2); Town.EstateRegion.Treasury += 2; d.Put.Add(area); Write("Tales", "Corrected here: " + d.Text, "Guild of Letters"); return "They read out the right account and pin it up. Other places still tell it the old way.";
        }

        // ---------- creatures ----------
        /// <summary>A blow landed. Returns true when that ended it.</summary>
        public bool Wound(Beast b, int amount, string how)
        {
            if (b.Gone != 0) return false; b.Health = Math.Max(0, b.Health - Math.Max(1, amount)); b.Hurt = Math.Max(1, Town.Now); b.Seen = true; Practise("Staff work", b.Kind); if (b.Health > 0) return false; Lost(b, how); return true;
        }
        void Lost(Beast b, string how)
        {
            b.Gone = Town.Now + 1; var k = Lore.Kinds[b.Kind]; string area = Around(b.E, b.N); int salvage = 1 + k.Rank / 2 + (You.Can("Winnow") ? 1 : 0); You.Take("Salvage: " + k.Trace, salvage); Did("The " + k.Name.ToLowerInvariant() + " near " + Name(area) + " is gone. A traveller " + how + " it.", Lore.Hash(b.Id, 7, 100) < 60 ? "The watch finally dealt with the " + k.Name.ToLowerInvariant() + " near " + Name(area) + "." : null, area);
            if (b.Id == "Sexton") River.TongueWhole = false;
        }
        /// <summary>The way round a fight the book describes. The creature stays alive and lets people be.</summary>
        public string Settle(Beast b)
        {
            var k = Lore.Kinds[b.Kind]; if (b.Gone != 0 || b.Calm) return ""; b.Calm = b.Seen = true; string area = Around(b.E, b.N); Practise("Horse Calm", b.Kind); if (b.Id == "Sexton") { River.TongueWhole = true; You.Take("Sexton command tongue"); }
            Did("The " + k.Name.ToLowerInvariant() + " near " + Name(area) + " troubles nobody now. A traveller found another way: " + k.Response + ".", null, area); return Capital(k.Response) + ". It lets you be.";
        }
        public string Sell(string item, string area)
        {
            var r = Town.EstateRegion; if (You.Has(item) == 0) return "You do not have that."; bool scrap = item.StartsWith("Salvage", StringComparison.Ordinal); var find = Lore.Ruins.Values.FirstOrDefault(x => "Book: " + x.Find == item || x.Find == item); if (!scrap && find == null) return "Nobody here wants that."; int price = scrap ? 6 : find.FindKind == "legendary" ? 240 : find.FindKind == "artifact" ? 90 : 24;
            var buyer = r.Areas[area].Where(c => c.Job == "trader" && r.Available(c) && c.Coins >= 6).OrderByDescending(c => c.Coins).FirstOrDefault(); if (buyer == null) return "No trader here has coin to spare."; price = Math.Min(price, buyer.Coins * 3 / 4); buyer.Coins -= price; Town.Earn(price); You.Take(item, -1); if (You.Weapon == item && You.Has(item) == 0) You.Weapon = "Travel staff"; return buyer.Name + " paid " + price + " copper.";
        }
        public string Around(float e, float n) { if (Spots == null) return City; string best = City; float near = float.MaxValue; foreach (var s in Spots) { float d = Apart(e, n, s.Value[0], s.Value[1]); if (d < near) { near = d; best = s.Key; } } return best; }
        static Dictionary<string, string> Names; public static void Call(Dictionary<string, string> names) => Names = names;
        public string Name(string area) => Names != null && Names.TryGetValue(area, out var n) ? n : area;

        // ---------- ruins ----------
        /// <summary>The toll robbers' ledger belongs to the watch, which has a small fund for it.</summary>
        public string Ledger() { if (You.Has("Toll robbers' ledger") == 0) return "\"What ledger?\""; You.Take("Toll robbers' ledger", -1); int fee = Math.Min(12, Math.Max(0, Town.EstateRegion.Treasury)); Town.EstateRegion.Treasury -= fee; Town.Earn(fee); You.Service += 2; Did("The watch has the toll robbers' ledger. A traveller brought it in.", null, City); return "\"So that is where it went.\" " + (fee > 0 ? fee + " copper from the return fund." : "The return fund is empty, but they will remember it."); }
        public bool Search(string ruin, string what) { var s = State(ruin); if (s.Searched.Contains(what)) return false; s.Searched.Add(what); return true; }
        /// <summary>First time through the door: whoever lives there is living there from now on.</summary>
        public RuinState EnterRuin(string id)
        {
            var d = Lore.Ruins[id]; var s = State(id); s.Heard = s.Found = true; if (s.Entered) return s; s.Entered = true; var plan = RuinPlan.Of(d); Write("People", "You went into " + d.Name + ". " + d.History, "You were there");
            if (id == "D001") { You.Beasts["Sexton"] = New("Sexton", "M004", d); You.Beasts["D001.husk"] = New("D001.husk", "M003", d); return s; }
            int top = d.Scope == "delve" ? 2 : d.Scope == "vault" ? 3 : 4; var named = Lore.Kinds.Values.FirstOrDefault(k => string.Equals(k.Name, d.Risk, StringComparison.OrdinalIgnoreCase)); string[] indoor = { "Cave", "Built ground", "Burial grounds", "Arcane works" }; int n = 0;
            foreach (var room in plan.Rooms.Where(r => r.Use == "guard"))
            {
                int most = n == 0 && d.Scope == "complex" ? top : top - 1; var pool = Lore.Kinds.Values.Where(k => !k.Unique && indoor.Contains(k.Habitat) && k.Rank <= most && k.Rank >= most - 1).ToList(); var kind = n == 0 && named != null ? named : pool[Lore.Hash(id, 60 + n, pool.Count)]; string key = id + "." + n++; You.Beasts[key] = New(key, kind.Id, d);
            }
            return s;
        }
        static Beast New(string key, string kind, Lore.Ruin d) => new Beast { Id = key, Kind = kind, Ruin = d.Id, E = d.E, N = d.N, Health = Lore.Kinds[kind].Health };
        /// <summary>Copy: you learn what it says and leave it for others. Take: the thing itself is in your pack.</summary>
        public string Find(string id, bool copy)
        {
            var d = Lore.Ruins[id]; var s = State(id); if (s.Taken) return "The place where it lay is empty."; bool book = d.FindKind == "book"; if (copy && s.Copied) return "You have that already.";
            if (book) Teach(d.Find, "Read in " + d.Name); if (copy) { s.Copied = true; You.Take("Rubbing from " + d.Name); Did("A traveller found " + d.Name + " and left everything where it was.", null, d.Area); return book ? "You copy what matters and leave the book. You know the first steps of " + d.Find + "." : "You take a careful rubbing and leave it where it lies."; }
            s.Taken = true; if (id == "D001") return "The bell floor is empty now."; You.Take(book ? "Book: " + d.Find : d.Find); if (d.FindKind == "legendary") You.Weapon = d.Find; Did("Somebody emptied " + d.Name + ".", "Thieves have been at " + d.Name + ".", d.Area); return "You take " + (book ? "the book on " : "") + d.Find + ".";
        }
        /// <summary>Hands a find back to the people it came from.</summary>
        public string Return(string area)
        {
            var d = Lore.Ruins.Values.FirstOrDefault(x => x.Area == Catchment(area) && You.Has(x.FindKind == "book" ? "Book: " + x.Find : x.Find) > 0 && State(x.Id).Taken && !State(x.Id).Settled); if (d == null) return "You carry nothing that belongs here."; string item = d.FindKind == "book" ? "Book: " + d.Find : d.Find; You.Take(item, -1); if (You.Weapon == item) You.Weapon = "Travel staff"; State(d.Id).Settled = true;
            var r = Town.EstateRegion; int thanks = 0; foreach (var c in r.Areas[d.Area].Where(c => r.Available(c) && c.Coins > 20).OrderByDescending(c => c.Coins).Take(8)) { c.Coins -= 2; thanks += 2; } Town.Earn(thanks); You.Service += 2; Did("A traveller brought " + d.Find + " back to " + Name(d.Area) + ".", null, d.Area); return "They did not expect to see it again. " + (thanks > 0 ? "They collect " + thanks + " copper for you." : "");
        }
    }
}
