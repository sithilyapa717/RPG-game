using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Aldermere.Town.Editing
{
    // Lays out Aldermere after the settlement plan in atlas.svg: the gate and market quarter, the manor, court, temple, Lantern House, mill, bridge, wharf and east bank.
    // u runs across the river to the east, v runs upstream. Writes streets.csv, links.csv and buildings.csv, which both the scene and the rules read.
    public static class TownLayout
    {
        sealed class Lot { public string Id, Model, Role, Label; public float U, V, Hx, Hz; public char Face; public float Du => Face == 'N' || Face == 'S' ? Hx : Hz; public float Dv => Face == 'N' || Face == 'S' ? Hz : Hx; }
        sealed class Way { public string A, B; public float W; }
        static List<Lot> lots; static Dictionary<string, float[]> nodes; static List<Way> ways; static List<float[]> kept;
        static readonly CultureInfo Plain = CultureInfo.InvariantCulture;

        public static string Write(string folder)
        {
            lots = new List<Lot>(); nodes = new Dictionary<string, float[]>(); ways = new List<Way>(); kept = new List<float[]>();
            Quarter(folder); Streets(); Landmarks(); Homes();
            string F(float f) => f.ToString("0.###", Plain);
            File.WriteAllLines(System.IO.Path.Combine(folder, "streets.csv"), new[] { "id,east,north" }.Concat(nodes.Select(n => n.Key + "," + F(TownPlan.East(n.Value[0], n.Value[1])) + "," + F(TownPlan.North(n.Value[0], n.Value[1])))));
            File.WriteAllLines(System.IO.Path.Combine(folder, "links.csv"), new[] { "from,to,width" }.Concat(ways.Select(w => w.A + "," + w.B + "," + F(w.W))));
            File.WriteAllLines(System.IO.Path.Combine(folder, "buildings.csv"), new[] { "id,model,role,label,east,north,turn,half_width,half_depth" }.Concat(lots.Select(l =>
                l.Id + "," + l.Model + "," + l.Role + "," + l.Label + "," + F(TownPlan.East(l.U, l.V)) + "," + F(TownPlan.North(l.U, l.V)) + "," + F(l.Face == 'E' ? 115.283f : l.Face == 'W' ? 295.283f : l.Face == 'N' ? 25.283f : 205.283f) + "," + F(l.Hx) + "," + F(l.Hz))));
            return lots.Count + " sites, " + lots.Count(l => l.Role == "home") + " homes, " + nodes.Count + " corners, " + ways.Count + " streets";
        }
        static void Node(string id, float u, float v) => nodes.Add(id, new[] { u, v });
        static void Road(float w, params string[] ids) { for (int i = 1; i < ids.Length; i++) ways.Add(new Way { A = ids[i - 1], B = ids[i], W = w }); }
        static Lot Put(string id, string model, string role, string label, float u, float v, char face, float hx, float hz) { var l = new Lot { Id = id, Model = model, Role = role, Label = label, U = u, V = v, Face = face, Hx = hx, Hz = hz }; lots.Add(l); return l; }

        // The twelve residents' quarter, exactly as their rules measure it.
        static void Quarter(string folder)
        {
            var models = new Dictionary<string, string> { ["forge"] = "Smithy", ["yard"] = "Storehouse", ["shop"] = "FoodShop", ["inn"] = "Tavern", ["loom"] = "WeaverShop", ["office"] = "LetterOffice" };
            foreach (var r in Table.Rows(folder, "places"))
            {
                float x = Table.Metres(r[2]), z = Table.Metres(r[3]), u = TownPlan.SmithyU - z, v = TownPlan.SmithyV + x; bool home = r[0].StartsWith("home:", StringComparison.Ordinal);
                if (r[4] == "1") Put(home ? r[0] : "place:" + r[0], home ? "SmallHome" : models[r[0]], home ? "home" : r[0] == "inn" ? "tavern" : "place", r[1], u, v, z > 0 ? 'E' : 'W', home ? 3.3f : 4.4f, home ? 3 : 3.7f);
                else if (r[0] != "pasture" && r[0] != "quarry") Node(r[0], u, v);
            }
            foreach (var r in Table.Rows(folder, "paths")) if (nodes.ContainsKey(r[0]) && nodes.ContainsKey(r[1])) { bool main = r[0].Length == 1 && r[1].Length == 1 || r[0] == "gate"; Road(main ? 5 : 3, r[0], r[1]); }
            // short doorsteps, so everybody else can reach these doors too
            foreach (var r in Table.Rows(folder, "paths")) if (nodes.ContainsKey(r[0]) && !nodes.ContainsKey(r[1]) && lots.Any(l => l.Id == r[1] || l.Id == "place:" + r[1]))
            { var l = lots.First(q => q.Id == r[1] || q.Id == "place:" + r[1]); float s = l.Face == 'E' ? 1 : -1; Node("door:" + r[1], l.U + s * (l.Hz + 1.1f), l.V); Road(2, r[0], "door:" + r[1]); }
            kept.Add(new float[] { -109, -34, -72, 16 });
            kept.Add(new float[] { -282, -260, 82, 118 }); // the manor's forecourt
        }

        static void Streets()
        {
            // columns: riverside, high street, middle lane, west lane, manor road. rows: south lane, weaver lane, cart road, temple street, north street
            float[] us = { -72, -130, -195, -258 }, vs = { -60, -22, 20, 85, 150 };
            for (int i = 1; i < 4; i++) for (int j = 0; j < 5; j++) Node("c" + i + j, us[i], vs[j]);
            Node("h3", -72, 85); Node("h4", -72, 150); Node("r2", -40, 20); Node("r3", -40, 85); Node("mill", -40, 108); Node("green", -72, 45);
            Road(4, "c10", "c11", "c12", "c13", "c14"); Road(4, "c20", "c21", "c22", "c23", "c24"); Road(4, "c30", "c31", "c32", "c33", "c34");
            Road(4, "nw", "c10", "c20", "c30"); Road(4, "c11", "c21", "c31"); Road(4, "r3", "h3", "c13", "c23", "c33"); Road(4, "h4", "c14", "c24", "c34"); Road(4, "r2", "r3", "mill");
            Road(6, "ne", "c12", "c22", "c32"); Road(5, "f", "green", "h3", "h4");
            Node("gateW", -316, 20); Node("gateN", -72, 185); Node("postern", -48, -72); Road(6, "c32", "gateW"); Road(5, "h4", "gateN"); Road(3, "sw", "postern");
            Node("bridgeW", -29, 20); Node("bridgeE", 31, 20); Road(6, "se", "r2", "bridgeW", "bridgeE");
            Node("e1", 44, 20); Node("e2", 100, 20); Node("e3", 160, 20); Node("w1", 44, -35); Node("w2", 44, -95); Node("tannery", 44, -140); Node("x1", 100, -35); Node("x2", 100, -95); Node("x3", 160, -35);
            Road(6, "bridgeE", "e1", "e2", "e3"); Road(5, "e1", "w1", "w2"); Road(4, "w2", "tannery"); Road(4, "w1", "x1", "x3"); Road(4, "w2", "x2"); Road(4, "e2", "x1", "x2"); Road(4, "e3", "x3");
            Node("pasture", 125, 78); Road(3, "e2", "pasture");
            // roads out, meeting the estate's long roads
            Node("south1", -72, -112); Node("south2", -190, -132); Node("southwest", -350, -158); Road(5, "gate", "south1", "south2", "southwest");
            Node("west1", -334, 14); Node("west2", -344, -70); Road(5, "gateW", "west1", "west2", "southwest");
            Node("north1", -78, 212); Node("north2", -180, 250); Node("northwest", -297, 260); Road(5, "gateN", "north1", "north2", "northwest");
            Node("east1", 205, 30); Node("eastout", 262, 55); Road(5, "e3", "east1", "eastout");
            Node("river1", -50, -200); Node("river2", -62, -340); Node("quarry", -70, -468); Road(2.5f, "postern", "river1", "river2", "quarry");
        }

        static void Landmarks()
        {
            foreach (var g in new[] { new { id = "gate:south", u = -72f, v = -72f, f = 'S', m = "Gatehouse", l = "South Gate" }, new { id = "gate:west", u = -316f, v = 20f, f = 'W', m = "Gatehouse", l = "West Gate" }, new { id = "gate:north", u = -72f, v = 185f, f = 'N', m = "Gatehouse", l = "North Gate" }, new { id = "gate:bridge", u = 38f, v = 20f, f = 'E', m = "BridgePost", l = "Bridge watch" } }) Put(g.id, g.m, "gate", g.l, g.u, g.v, g.f, 3.4f, 1.2f);
            Put("inn:gate", "Inn", "tavern", "Gate Inn", -84, -93, 'E', 5, 5); Put("stable", "Stable", "store", "Gate stables", -59.5f, -92, 'W', 6.5f, 4); Put("lodge", "Guardhouse", "store", "Watch lodge", -60, -80.5f, 'W', 3, 3.2f);
            Put("court", "CourtHall", "court", "Court hall", -103, 33.5f, 'S', 10, 7.5f); Put("lantern", "LanternHouse", "alms", "Lantern House", -83.5f, 62, 'E', 7, 6.5f);
            Put("guild", "GuildHall", "office", "Adventurers' guild", -56, 74, 'S', 7, 5.5f); Put("temple", "Temple", "temple", "Temple of the Dawn", -92.5f, 117, 'E', 8, 15); Put("school", "School", "school", "Temple school", -118, 94, 'S', 7, 5);
            Put("mill", "Mill", "store", "Old Ford mill", -31.5f, 121, 'S', 5, 6); Put("granary", "Barn", "store", "Granary", -54, 113, 'E', 7.5f, 5); Put("manor", "Manor", "manor", "West manor", -290, 100, 'E', 17, 11);
            Put("clinic", "Clinic", "clinic", "Remedy Row clinic", -137.5f, 36, 'E', 5, 4.5f); Put("apothecary", "ShopHouse", "clinic", "Apothecary", -137, 48, 'E', 4, 4); Put("registry", "ShopHouse", "office", "Town registry", -122.5f, 33, 'W', 4, 4.2f);
            Put("bakery", "Bakery", "cook", "Bakehouse", -122.5f, 5, 'W', 4.5f, 4.5f); Put("kitchen", "Bakery", "cook", "Cook house", -137.5f, 5, 'E', 4.5f, 4.5f);
            Put("smithy2", "OpenForge", "smith", "Anvil Lane forge", -160, -13.5f, 'S', 5, 4); Put("smithy3", "OpenForge", "smith", "Farrier", -187, 34, 'E', 5, 4); Put("smithy4", "OpenForge", "smith", "Wharf forge", 93, -52, 'E', 5, 4);
            Put("smithy5", "OpenForge", "smith", "Nailmakers", -237, 78, 'S', 5, 4); Put("smithy6", "OpenForge", "smith", "Bridge forge", 125, 12, 'N', 5, 4);
            Put("weave5", "WeavingShed", "weaver", "Fullers' shed", -228, -30, 'N', 6, 4); Put("weave6", "WeavingShed", "weaver", "East bank looms", 118, -27, 'S', 6, 4);
            Put("weave1", "WeavingShed", "weaver", "Weaver Lane sheds", -147, -30, 'N', 6, 4); Put("weave2", "WeavingShed", "weaver", "Weaver Lane sheds", -162, -30, 'N', 6, 4); Put("weave3", "WeavingShed", "weaver", "Weaver Lane sheds", -178, -30, 'N', 6, 4); Put("weave4", "WeavingShed", "weaver", "Dyers' yard", -212, -14, 'S', 6, 4);
            Put("carpenter", "Workshop", "store", "Carpenter's yard", -176, -13.5f, 'S', 5, 4);
            Put("wharf", "Warehouse", "store", "Lower wharf", 53, -8, 'W', 8, 6); Put("iron", "Warehouse", "store", "Iron and salt store", 53, -54, 'W', 8, 6); Put("freight", "Warehouse", "store", "Freight store", 53, -75, 'W', 8, 6); Put("tannery", "Workshop", "store", "Tannery", 52, -128, 'W', 5, 4); Put("customs", "ShopHouse", "office", "Toll house", 51, 30, 'S', 4, 4);
            Put("well:reserve", "Well", "well", "Reserve well", -83, 43, 'E', 1.4f, 1.4f); Put("well:east", "Well", "well", "East well", 110, -8, 'W', 1.4f, 1.4f); Put("well:west", "Well", "well", "West well", -205, 60, 'E', 1.4f, 1.4f); Put("well:quarter", "Well", "well", "Market well", -66.8f, -33.5f, 'E', 1.4f, 1.4f);
            Put("green:cross", "Cross", "green", "Market Cross", -56, 45, 'W', 8, 8); Put("green:temple", "Statue", "green", "Temple close", -118, 122, 'E', 8, 8); Put("green:east", "Statue", "green", "East green", 80, 1, 'N', 8, 8); Put("green:west", "Statue", "green", "Weaver green", -227, 52, 'E', 8, 8);
            Put("pasture", "Pasture", "pasture", "Pasture", 135, 90, 'W', 14, 12);
            // stalls: the marketplace by the smithy, Market Cross and the wharf
            int s = 0; void Stall(float u, float v, char f) => Put("stall:" + s, "Stall" + "ABCD"[s++ % 4], "stall", "Market stall", u, v, f, 1.9f, 1.3f);
            Stall(-52, -25.5f, 'W'); Stall(-52, -30, 'W'); Stall(-51.8f, -9.5f, 'W'); Stall(-60.5f, 30, 'N'); Stall(-51, 30, 'N'); Stall(-46, 41, 'W'); Stall(-46, 49, 'W'); Stall(-52, 60, 'S'); Stall(-61, 60, 'S'); Stall(60, 10, 'S'); Stall(70, 10, 'S');
            int b = 0; void Bench(float u, float v, char f) => Put("bench:" + b++, "Bench", "bench", "Bench", u, v, f, 0.9f, 0.3f);
            Bench(-62.5f, 50.5f, 'E'); Bench(-62.5f, 40, 'E'); Bench(-76.3f, 98, 'E'); Bench(-76.3f, 30, 'E'); Bench(-122, 114, 'S'); Bench(-134, 62, 'E'); Bench(-222, 47, 'W'); Bench(76, 6.5f, 'S'); Bench(96, 8, 'E'); Bench(-198.8f, -8, 'W'); Bench(-34.5f, 60, 'E'); Bench(-34.5f, 45, 'E'); Bench(-126, 128, 'E');
        }

        static bool Hits(float u, float v, float du, float dv, float gap)
        {
            foreach (var l in lots) if (Math.Abs(u - l.U) < du + l.Du + gap && Math.Abs(v - l.V) < dv + l.Dv + gap) return true;
            foreach (var k in kept) if (u + du > k[0] && u - du < k[1] && v + dv > k[2] && v - dv < k[3]) return true;
            foreach (var w in ways) { var a = nodes[w.A]; var b = nodes[w.B]; float h = w.W / 2 + 0.6f; if (u + du > Math.Min(a[0], b[0]) - h && u - du < Math.Max(a[0], b[0]) + h && v + dv > Math.Min(a[1], b[1]) - h && v - dv < Math.Max(a[1], b[1]) + h && (Math.Abs(a[0] - b[0]) < 1 || Math.Abs(a[1] - b[1]) < 1)) return true; }
            bool west = u < 0; return west ? u + du > -31 || u - du < -311 || v - dv < -68 || v + dv > 181 : u - du < 36 || v + dv > 40 && u < 90;
        }
        static void Homes()
        {
            // name, half width, half depth
            var kinds = new[] { new { m = "HouseA", w = 3.6f, d = 3.7f }, new { m = "HouseB", w = 3.4f, d = 4f }, new { m = "HouseC", w = 4.6f, d = 3.4f }, new { m = "HouseD", w = 2.8f, d = 4.4f }, new { m = "HouseE", w = 3.2f, d = 3.3f }, new { m = "HouseF", w = 3.7f, d = 3.8f } };
            int n = 0, seed = 0;
            foreach (var w in ways.Where(w => !"pasture quarry south1 south2 southwest west1 west2 north1 north2 northwest east1 eastout river1 river2 gate postern bridgeE bridgeW".Split(' ').Contains(w.B)).ToList())
            {
                var a = nodes[w.A]; var b = nodes[w.B]; bool up = Math.Abs(a[0] - b[0]) < 1; if (!up && Math.Abs(a[1] - b[1]) > 1) continue;
                float lo = Math.Min(up ? a[1] : a[0], up ? b[1] : b[0]), hi = Math.Max(up ? a[1] : a[0], up ? b[1] : b[0]);
                foreach (int side in new[] { 1, -1 })
                    for (float s = lo; s < hi;)
                    {
                        var k = kinds[(seed * 7 + seed / 5) % kinds.Length]; float at = s + k.w, off = w.W / 2 + 1.3f + (seed * 13 % 5) * 0.25f + k.d, u = up ? a[0] + side * off : at, v = up ? at : a[1] + side * off; char face = up ? side > 0 ? 'W' : 'E' : side > 0 ? 'S' : 'N';
                        float du = up ? k.d : k.w, dv = up ? k.w : k.d;
                        if (at + k.w > hi + 1 || Hits(u, v, du, dv, 0.7f)) { s += 0.8f; continue; }
                        Put("house:" + n++, k.m + "123"[seed % 3], "home", "House", u, v, face, k.w, k.d); seed++; s = at + k.w + 0.8f + seed % 3 * 0.5f;
                    }
            }
        }
    }
}
