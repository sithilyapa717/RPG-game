using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Aldermere.Town
{
    /// <summary>What the design tables say about creatures, ruins, techniques and goods. Read once, never changed by play.</summary>
    public static class Lore
    {
        public sealed class Kind { public string Id, Name, Grade, Habitat, Resource, Warning, Response, Trace, Pool; public bool Unique; public int Health; public int Damage => Hits[Grade]; public int Rank => Grades.IndexOf(Grade); }
        public sealed class Ruin { public string Id, Name, Area, History, Scope, Trace, Entry, Risk, FindKind, Find; public float E, N, Turn; }
        public sealed class Nest { public string Id, Kind; public float E, N; }
        public sealed class Working { public string Name, Tool, Effect; public int Mana, Focus, Charge; }
        public sealed class Good { public string Name, Seller, About; public int Price, Stock; }

        public const string Grades = "FEDCBAS";
        static readonly Dictionary<string, int> Hits = new Dictionary<string, int> { { "F", 8 }, { "E", 20 }, { "D", 22 }, { "C", 28 }, { "B", 35 }, { "A", 45 }, { "S", 60 } };
        public static readonly Dictionary<string, Kind> Kinds = new Dictionary<string, Kind>();
        public static readonly Dictionary<string, Ruin> Ruins = new Dictionary<string, Ruin>();
        public static readonly List<Nest> Nests = new List<Nest>();
        static readonly object gate = new object();

        public static void Load(string folder)
        {
            lock (gate)
            {
                if (Kinds.Count > 0) return;
                var spots = File.Exists(System.IO.Path.Combine(folder, "entrances.csv")) ? Table.Rows(folder, "entrances").ToDictionary(r => r[0]) : new Dictionary<string, string[]>();
                foreach (var r in Table.Rows(folder, "ruins"))
                {
                    var d = new Ruin { Id = r[0], Name = r[1], Area = r[2], History = r[4], Scope = r[5], Trace = r[6], Entry = r[7], Risk = r[8], FindKind = r[9], Find = r[10] };
                    if (spots.TryGetValue(d.Id, out var s)) { d.E = Table.Metres(s[1]); d.N = Table.Metres(s[2]); d.Turn = Table.Metres(s[3]); }
                    Ruins.Add(d.Id, d);
                }
                if (File.Exists(System.IO.Path.Combine(folder, "dens.csv"))) foreach (var r in Table.Rows(folder, "dens")) Nests.Add(new Nest { Id = r[0], Kind = r[1], E = Table.Metres(r[2]), N = Table.Metres(r[3]) });
                foreach (var r in Table.Rows(folder, "creatures"))
                    Kinds.Add(r[0], new Kind { Id = r[0], Name = r[1], Grade = r[2], Habitat = r[3], Resource = r[4], Warning = r[5], Response = r[6], Trace = r[7], Unique = r[8] == "unique", Health = int.Parse(r[9]), Pool = r[10] });
            }
        }
        public static int Hash(string text, int salt, int sides)
        {
            uint h = unchecked((uint)salt * 7919u + 2166136261u); foreach (char c in text) h = unchecked((h ^ c) * 16777619u); h = unchecked((h ^ (h >> 15)) * 2654435761u); return (int)((h ^ (h >> 16)) % (uint)sides);
        }

        // ---------- workings and practical techniques ----------
        static Working W(string name, string tool, int mana, int focus, int charge, string effect) => new Working { Name = name, Tool = tool, Mana = mana, Focus = focus, Charge = charge, Effect = effect };
        public static readonly List<Working> Workings = new List<Working>
        {
            W("Lantern mote", "wand", 2, 1, 0, "A light above the tip for ten minutes."), W("Hearthspark", "wand", 2, 1, 0, "Kindles tinder at arm's length and drives animals back."),
            W("Sounding", "wand", 4, 1, 0, "Iron and hollow walls ring differently. Shows what is hidden close by."), W("Gale stroke", "slot", 8, 2, 1, "A short cone that shoves and staggers."),
            W("Reedbind", "slot", 8, 2, 1, "Holds a target's feet to the ground for two seconds."), W("Turning guard", "clasp", 0, 0, 1, "Turns one blow from the front."),
            W("Iron echo", "hilt", 4, 1, 1, "A timed parry that jolts the attacker."), W("Timber brace", "slot", 10, 0, 1, "Holds a damaged beam or gate until dawn."), W("Stillwater", "slot", 10, 0, 1, "Quiets a river curse and slows rising water for a while."),
        };
        /// <summary>Things you learn to do with your hands and eyes. They cost no magic.</summary>
        public static readonly Dictionary<string, string> Crafts = new Dictionary<string, string>
        {
            { "Wring", "Dries soaked cloth: wet floors slow you less." }, { "Hushfelt", "Softens your steps: creatures notice you later." }, { "Still Pick", "You know the pause that keeps ore feeders asleep." }, { "Backwater", "You read a current before it turns." },
            { "Cold Witness", "You compare wear under maker's marks." }, { "Leaf Trace", "You read disturbed undergrowth: dens show on your compass from further away." }, { "True Bearing", "You keep your direction: ruins show on your compass from further away." },
            { "Hill Roll", "You can control a rolling load." }, { "Three Flashes", "You can read and send a watch relay." }, { "Wheel Set", "You can put a pulled wheel right." }, { "Horse Calm", "Animals settle faster when you try to calm them." }, { "Wheel Arrest", "You can stop a turning wheel safely." },
            { "Winnow", "You separate what is useful from what is not: better salvage." }, { "Flail Check", "You can interrupt a swinging weight: blows you dodge cost less breath." }, { "Threadguide", "You can lead a thread, or a line, through a gap." }, { "Graft Read", "You can tell a wound that will heal: dressings work better." }, { "Watch Relief", "You hand over a post without dropping a word." },
            { "Staff work", "Reach and balance with a staff or blade." },
        };
        public static Working Magic(string name) => Workings.Find(w => w.Name == name);
        /// <summary>What somebody with this trade can show you.</summary>
        public static readonly Dictionary<string, string> Teaches = new Dictionary<string, string>
        {
            { "smith", "Sounding" }, { "guard", "Three Flashes" }, { "weaver", "Threadguide" }, { "cook", "Hearthspark" }, { "miller", "Wheel Arrest" }, { "farmer", "Winnow" }, { "herder", "Horse Calm" }, { "porter", "Backwater" }, { "carpenter", "Timber brace" },
            { "woodworker", "Leaf Trace" }, { "clerk", "Lantern mote" }, { "miner", "Still Pick" }, { "trader", "Wheel Set" }, { "domestic", "Wring" },
        };
        static Good G(string name, int price, int stock, string seller, string about) => new Good { Name = name, Price = price, Stock = stock, Seller = seller, About = about };
        public static readonly List<Good> Goods = new List<Good>
        {
            G("Plain scale wand", 36, 4, "smith", "Works Lantern mote, Hearthspark and Sounding."), G("Slotted wand", 72, 2, "smith", "Also takes a ringstone, for stronger workings."), G("Charged ringstone", 72, 3, "smith", "Three charges."),
            G("Recharge an empty stone", 54, 3, "smith", "Hand in an empty stone, take a full one."), G("Guard clasp", 60, 2, "smith", "Turning guard. Leaves your sword hand free."), G("Plain sword", 48, 2, "smith", "Hits harder than a staff."), G("Socketed sword", 80, 1, "smith", "A sword that can carry Iron echo."),
            G("Dressing", 4, 12, "cook", "Binds a wound: 25 health."), G("Padded coat", 30, 3, "weaver", "Takes a quarter off every blow."),
        };

        /// <summary>The licence somebody needs to lead work against this kind.</summary>
        public static int Service(int rank) => new[] { 0, 6, 18, 40, 80, 150, 260 }[rank];
    }

    /// <summary>
    /// The rooms of one ruin. The same ruin always has the same rooms: a delve has three, a vault five and a complex eight with two ways round.
    /// Metres from the entrance, x to the right and z ahead.
    /// </summary>
    public sealed class RuinPlan
    {
        public const float Pitch = 18, Passage = 3;
        public sealed class Room { public int Index, Cx, Cz; public float Wide, Deep; public string Use = ""; public float X => Cx * Pitch; public float Z => Cz * Pitch; }
        public sealed class Way { public Room A, B; public string Trap = ""; public bool Gate; }
        public readonly List<Room> Rooms = new List<Room>(); public readonly List<Way> Ways = new List<Way>(); public string Hazard = "";
        public Room Entry => Rooms[0]; public Room Prize => Rooms.Find(r => r.Use == "prize"); public Room Lever => Rooms.Find(r => r.Use == "lever");
        public Room Named(string use) => Rooms.Find(r => r.Use == use);

        static string Trap(string risk)
        {
            bool Any(params string[] words) => words.Any(w => risk.IndexOf(w, StringComparison.OrdinalIgnoreCase) >= 0);
            if (Any("water", "surge", "flow", "seep", "tide", "flood", "steam", "ebb", "cistern", "drain")) return "water";
            if (Any("ember", "wax", "heat", "resin", "fire", "ward", "spark", "kiln", "pitch")) return "fire";
            if (Any("thorn", "snare", "root", "thread", "net", "rope", "mud", "vine")) return "snare";
            if (Any("press", "gate", "swing", "wheel", "bar", "pull", "boom", "cradle", "cable", "blade", "ramp")) return "beam";
            return "rocks";
        }
        public static RuinPlan Of(Lore.Ruin d)
        {
            var p = new RuinPlan { Hazard = Trap(d.Risk) }; int n = 0;
            Room Add(int x, int z, string use = "") { var r = new Room { Index = p.Rooms.Count, Cx = x, Cz = z, Use = use, Wide = 9 + Lore.Hash(d.Id, 10 + n, 5), Deep = 9 + Lore.Hash(d.Id, 40 + n++, 5) }; p.Rooms.Add(r); return r; }
            Way Join(Room a, Room b, string trap = "", bool gate = false) { var w = new Way { A = a, B = b, Trap = trap, Gate = gate }; p.Ways.Add(w); return w; }
            if (d.Id == "D001")
            {
                // The Old Ford underworks: landing, rope gallery, the dry loft to the west, the bandit store to the east, the valve room behind both and the bell floor below.
                var landing = Add(0, 0, "entry"); var gallery = Add(0, 1, "gallery"); var loft = Add(-1, 1, "loft"); var store = Add(1, 1, "store"); var chain = Add(-1, 2, "chain"); var back = Add(1, 2, "back"); var valve = Add(0, 2, "lever"); var bell = Add(0, 3, "prize");
                bell.Wide = bell.Deep = 14; gallery.Wide = 14; p.Hazard = "water"; Join(landing, gallery); Join(gallery, loft); Join(gallery, store, "beam"); Join(loft, chain); Join(store, back); Join(chain, valve); Join(back, valve); Join(valve, bell, "", true); return p;
            }
            int turn = Lore.Hash(d.Id, 3, 2) == 0 ? 1 : -1; var entry = Add(0, 0, "entry");
            if (d.Scope == "delve")
            {
                var hall = Add(0, 1, "guard"); Room prize; if (Lore.Hash(d.Id, 4, 2) == 0) prize = Add(turn, 1, "prize"); else prize = Add(0, 2, "prize"); Join(entry, hall); Join(hall, prize, p.Hazard);
            }
            else if (d.Scope == "vault")
            {
                var hall = Add(0, 1, "guard"); var side = Add(turn, 1, "lever"); var next = Add(0, 2, "guard"); var prize = Add(-turn, 2, "prize"); Join(entry, hall); Join(hall, side, p.Hazard); Join(hall, next, "", true); Join(next, prize);
            }
            else
            {
                var hall = Add(0, 1, "guard"); var left = Add(turn, 1); var right = Add(-turn, 1, "guard"); var far = Add(turn, 2, "lever"); var other = Add(-turn, 2); var deep = Add(0, 2, "guard"); var prize = Add(0, 3, "prize");
                prize.Wide = prize.Deep = 13; Join(entry, hall); Join(hall, left, p.Hazard); Join(hall, right); Join(left, far); Join(right, other, "beam"); Join(far, deep); Join(other, deep); Join(deep, prize, "", true);
            }
            return p;
        }
        /// <summary>Which rooms can be reached from the entrance. Closed gates count as walls.</summary>
        public HashSet<Room> Reach(bool gatesOpen)
        {
            var seen = new HashSet<Room> { Entry }; bool more = true; while (more) { more = false; foreach (var w in Ways) if ((!w.Gate || gatesOpen) && seen.Contains(w.A) != seen.Contains(w.B)) { seen.Add(w.A); seen.Add(w.B); more = true; } } return seen;
        }
    }
}
