using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Aldermere.Town.Editing
{
    // Lays out the walled city of Aldermere. Three country roads come in by three gates and meet in the market. The castle stands in the northwest corner, the noble courts below it,
    // academy and temple to the north, looms and freight towards the river, the guild in the southeast, inns by the south gate and the cheap lanes along the south wall.
    // u runs across the river to the east, v runs upstream. Writes streets.csv, links.csv, buildings.csv and walls.csv, which both the scene and the rules read.
    public static class OriginalLayout
    {
        // Face is an angle: 0 looks upstream, 90 across the river, clockwise. Ends says which sides stand free: 1 left, 2 right.
        /// A side is joined only where the house next door covers nearly all of it. Every other side is seen from the street and gets its timbers and windows.
        static void Ends()
        {
            foreach (var h in Lots.Where(l => l.Model.StartsWith("Row")))
            {
                h.Ends = 0; float t = h.Face * (float)Math.PI / 180, fu = (float)Math.Sin(t), fv = (float)Math.Cos(t); var near = Lots.Where(o => o != h && o.Model.StartsWith("Row") && Math.Abs(o.U - h.U) + Math.Abs(o.V - h.V) < 28).ToList();
                foreach (int side in new[] { -1, 1 })
                {
                    int covered = 0; for (int i = 0; i < 9; i++)
                    {
                        float z = -h.Hz + h.Hz * 2 * (i + .5f) / 9, x = side * (h.Hx + .35f), u = h.U + fu * z + fv * x, v = h.V + fv * z - fu * x;
                        if (near.Any(o => { float a = o.Face * (float)Math.PI / 180, s = (float)Math.Sin(a), c = (float)Math.Cos(a), du = u - o.U, dv = v - o.V; return Math.Abs(du * c - dv * s) < o.Hx && Math.Abs(du * s + dv * c) < o.Hz; })) covered++;
                    }
                    if (covered < 7) h.Ends |= side < 0 ? 1 : 2;
                }
            }
        }
        public sealed class Lot { public string Id, Model, Role, Label; public float U, V, Hx, Hz, Face; public int Ends = 3; }
        public sealed class Way { public string A, B; public float W; public bool Row = true; }
        public static List<Lot> Lots; public static Dictionary<string, float[]> Nodes; public static List<Way> Ways; public static List<string> Walls;
        static readonly CultureInfo Plain = CultureInfo.InvariantCulture;
        static string F(float f) => f.ToString("0.###", Plain);

        // The line of the wall, from the river below the old quarter round to the river above the mill.
        public static readonly float[][] Ring = { new[]{-46f,-124f}, new[]{-120f,-152f}, new[]{-210f,-181f}, new[]{-285f,-190f}, new[]{-362f,-183f}, new[]{-450f,-148f}, new[]{-522f,-84f}, new[]{-556f,-8f}, new[]{-560f,30f}, new[]{-558f,82f}, new[]{-541f,166f}, new[]{-500f,234f}, new[]{-404f,256f}, new[]{-297f,258f}, new[]{-200f,252f}, new[]{-112f,234f}, new[]{-34f,200f} };

        public static string Write(string folder)
        {
            Lots = new List<Lot>(); Nodes = new Dictionary<string, float[]>(); Ways = new List<Way>(); Walls = new List<string>();
            Quarter(folder); Streets(); Raster(); Landmarks(); Things(); Homes(); Ends(); Yards(); Wall();
            File.WriteAllLines(System.IO.Path.Combine(folder, "streets.csv"), new[] { "id,east,north" }.Concat(Nodes.Select(n => n.Key + "," + F(TownPlan.East(n.Value[0], n.Value[1])) + "," + F(TownPlan.North(n.Value[0], n.Value[1])))));
            File.WriteAllLines(System.IO.Path.Combine(folder, "links.csv"), new[] { "from,to,width" }.Concat(Ways.Select(w => w.A + "," + w.B + "," + F(w.W))));
            File.WriteAllLines(System.IO.Path.Combine(folder, "buildings.csv"), new[] { "id,model,role,label,east,north,turn,half_width,half_depth,ends" }.Concat(Lots.Select(l =>
                l.Id + "," + l.Model + "," + l.Role + "," + l.Label + "," + F(TownPlan.East(l.U, l.V)) + "," + F(TownPlan.North(l.U, l.V)) + "," + F(((l.Face + 25.283f) % 360 + 360) % 360) + "," + F(l.Hx) + "," + F(l.Hz) + "," + l.Ends)));
            File.WriteAllLines(System.IO.Path.Combine(folder, "walls.csv"), new[] { "model,east,north,turn,scale" }.Concat(Walls));
            return Lots.Count + " sites, " + Lots.Count(l => l.Role == "home") + " homes, " + Nodes.Count + " corners, " + Ways.Count + " streets, " + Walls.Count + " pieces of wall";
        }
        static void Node(string id, float u, float v) => Nodes.Add(id, new[] { u, v });
        static void Road(float w, params string[] ids) { for (int i = 1; i < ids.Length; i++) Ways.Add(new Way { A = ids[i - 1], B = ids[i], W = w }); }
        static void Path_(float w, params string[] ids) { int n = Ways.Count; Road(w, ids); for (; n < Ways.Count; n++) Ways[n].Row = false; }

        // The twelve residents' quarter, exactly as their rules measure it.
        static void Quarter(string folder)
        {
            var models = new Dictionary<string, string> { ["forge"] = "Smithy", ["yard"] = "Storehouse", ["shop"] = "FoodShop", ["inn"] = "Tavern", ["loom"] = "WeaverShop", ["office"] = "LetterOffice" };
            foreach (var r in Table.Rows(folder, "places"))
            {
                float x = Table.Metres(r[2]), z = Table.Metres(r[3]), u = TownPlan.SmithyU - z, v = TownPlan.SmithyV + x; bool home = r[0].StartsWith("home:", StringComparison.Ordinal);
                if (r[4] == "1") Lots.Add(new Lot { Id = home ? r[0] : "place:" + r[0], Model = home ? "SmallHome" : models[r[0]], Role = home ? "home" : r[0] == "inn" ? "tavern" : "place", Label = r[1], U = u, V = v, Face = z > 0 ? 90 : 270, Hx = home ? 3.3f : 4.4f, Hz = home ? 3 : 3.7f });
                else if (r[0] != "pasture" && r[0] != "quarry") Node(r[0], u, v);
            }
            foreach (var r in Table.Rows(folder, "paths")) if (Nodes.ContainsKey(r[0]) && Nodes.ContainsKey(r[1])) { bool main = r[0].Length == 1 && r[1].Length == 1 || r[0] == "gate"; Path_(main ? 5 : 3, r[0], r[1]); }
            // short doorsteps, so everybody else can reach these doors too
            foreach (var r in Table.Rows(folder, "paths")) if (Nodes.ContainsKey(r[0]) && !Nodes.ContainsKey(r[1]) && Lots.Any(l => l.Id == r[1] || l.Id == "place:" + r[1]))
            { var l = Lots.First(q => q.Id == r[1] || q.Id == "place:" + r[1]); float s = l.Face == 90 ? 1 : -1; Node("door:" + r[1], l.U + s * (l.Hz + 1.1f), l.V); Path_(2, r[0], "door:" + r[1]); }
        }

        static void Streets()
        {
            // The main street, from the west gate through the market to the bridge.
            Node("gateW", -560, 30); Node("m1", -506, 34); Node("m2", -455, 28); Node("m3", -400, 23); Node("m4", -331, 20); Node("mk", -291, 21); Node("m6", -250, 23); Node("m7", -205, 30); Node("m8", -162, 28); Node("m9", -126, 22);
            Road(8.5f, "gateW", "m1", "m2", "m3", "m4", "mk", "m6", "m7", "m8", "m9"); Path_(8, "m9", "ne");
            // The south road.
            Node("gateS", -285, -190); Node("sr1", -287, -146); Node("sr2", -297, -102); Node("sr3", -300, -60); Node("sr4", -294, -20); Road(8, "gateS", "sr1", "sr2", "sr3", "sr4", "mk");
            // The north road slips past the town hall into the market.
            Node("gateN", -297, 258); Node("a1", -295, 208); Node("a2", -284, 162); Node("a3", -268, 116); Node("a4", -259, 78); Node("mne", -255, 50); Road(7, "gateN", "a1", "a2", "a3", "a4", "mne", "m6");
            Node("mnw", -331, 50); Node("mn", -291, 51.5f); Path_(6, "m4", "mnw", "mn", "mne");
            // South and west: craft streets, then the lanes by the wall.
            Node("w1", -517, -14); Node("w2", -462, -19); Node("w3", -410, -13); Node("w4", -352, -21); Road(5.5f, "m1", "w1", "w2", "w3", "w4", "sr4");
            Node("x1", -506, -56); Node("x2", -458, -63); Node("x3", -404, -56); Node("x4", -350, -65); Road(5.5f, "w1", "x1", "x2", "x3", "x4", "sr3");
            Node("y1", -458, -103); Node("y2", -402, -99); Node("y3", -350, -108); Road(4.6f, "x1", "y1", "y2", "y3", "sr2");
            Node("z2", -398, -141); Node("z3", -345, -150); Road(4.6f, "y1", "z2", "z3", "sr1");
            Road(5, "m2", "w2", "x2", "y1"); Road(5, "m3", "w3", "x3", "y2", "z2"); Road(4.6f, "w4", "x4", "y3", "z3");
            // South and east: the guild square and the inns.
            Node("t1", -240, -17); Node("t2", -190, -13); Node("q1", -127, -20); Road(5.5f, "sr4", "t1", "t2", "q1"); Node("q2", -128, -60); Node("q3", -128, -96); Road(5.5f, "m9", "q1", "q2", "q3"); Path_(3, "q2", "nw");
            Node("r1", -246, -58); Node("gs1", -204, -56); Road(5.5f, "sr3", "r1", "gs1"); Node("gsw", -206, -88); Node("gse", -164, -88); Node("gsn", -168, -56); Path_(6, "gs1", "gsw", "gse", "gsn"); Road(5.5f, "gsn", "t2"); Road(5.5f, "gsn", "q2"); Path_(5, "gs1", "gsn");
            Node("r2s", -248, -100); Road(5.5f, "gsw", "r2s", "sr2"); Road(5, "gse", "q3"); Road(5, "t1", "r1", "r2s");
            Node("l1", -228, -128); Node("l2", -212, -147); Node("l3", -160, -142); Node("l4", -114, -128); Road(4.6f, "r2s", "l1", "l2", "l3", "l4", "q3");
            Node("og", -73, -95); Path_(5, "gate", "og"); Road(5, "og", "q3");
            // Market to river, north side.
            Node("nn1", -212, 73); Node("nn2", -168, 69); Node("nn3", -128, 65); Road(5.5f, "a4", "nn1", "nn2", "nn3"); Road(5.5f, "m7", "nn1"); Road(5.5f, "m8", "nn2"); Road(5.5f, "m9", "nn3");
            Node("green", -72, 45); Node("g2", -74, 72); Node("g3", -77, 112); Node("g4", -80, 156); Node("g5", -86, 197); Path_(6, "f", "green"); Road(6, "green", "g2", "g3", "g4", "g5"); Road(5.5f, "nn3", "g2");
            Node("r2", -40, 20); Path_(8, "ne", "f"); Path_(7, "se", "r2"); Node("r3", -42, 62); Node("r4", -43, 112); Node("r5", -44, 156); Node("r6", -52, 184); Road(6, "r2", "r3", "r4", "r5", "r6", "g5");
            // The temple square.
            Node("p1", -232, 107); Node("tq", -195, 103); Node("p2", -160, 107); Node("nn4", -127, 110); Path_(6, "p1", "tq", "p2"); Road(5.5f, "a3", "p1"); Road(5.5f, "p2", "nn4", "g3", "r4"); Road(5.5f, "nn1", "tq"); Road(5.5f, "nn3", "nn4");
            Node("o1", -236, 171); Node("o2", -190, 175); Node("nn5", -131, 161); Road(5.5f, "a2", "o1", "o2", "nn5", "g4", "r5"); Road(5, "nn4", "nn5");
            Node("o3", -240, 215); Node("o4", -186, 216); Node("nn6", -139, 204); Road(4.6f, "a1", "o3", "o4", "nn6", "g5"); Road(4.6f, "o1", "o3"); Road(4.6f, "nn5", "nn6"); Road(4.6f, "o2", "o4");
            // Castle and noble courts.
            Node("d1", -336, 92); Node("d2", -346, 130); Node("d3", -372, 128); Node("k1", -404, 129); Node("k2", -462, 129); Node("k3", -528, 126); Road(6, "mnw", "d1", "d2", "d3", "k1"); Path_(8, "k1", "k2"); Path_(6, "k2", "k3"); Road(5.5f, "d2", "a2");
            Node("j1", -386, 75); Road(6, "m3", "j1", "d3"); Node("k4", -390, 176); Node("k5", -372, 222); Road(5, "d3", "k4", "k5", "a1");
            // The bridge and the east bank.
            Node("bridgeW", -29, 20); Node("bridgeE", 31, 20); Path_(7, "r2", "bridgeW", "bridgeE"); Node("e1", 44, 20); Node("e2", 100, 20); Node("e3", 160, 20); Node("eb1", 44, -35); Node("eb2", 44, -95); Node("tannery", 44, -140); Node("ec1", 100, -35); Node("ec2", 100, -95); Node("ec3", 160, -35);
            Path_(6, "bridgeE", "e1"); Road(6, "e1", "e2", "e3"); Road(5, "e1", "eb1", "eb2"); Road(4.6f, "eb2", "tannery"); Road(4.6f, "eb1", "ec1", "ec3"); Road(4.6f, "eb2", "ec2"); Road(4.6f, "e2", "ec1", "ec2"); Road(4.6f, "e3", "ec3"); Node("pasture", 125, 78); Path_(3, "e2", "pasture");
            // Roads out, meeting the estate's long roads.
            Node("south1", -286, -233); Node("south2", -289, -353); Path_(6, "gateS", "south1", "south2"); Node("west1", -604, 24); Node("west2", -668, -60); Node("west3", -690, -220); Node("west4", -707, -334); Path_(6, "gateW", "west1", "west2", "west3", "west4");
            Node("north1", -314, 296); Node("north2", -348, 368); Path_(6, "gateN", "north1", "north2"); Node("east1", 205, 30); Node("eastout", 262, 55); Path_(5, "e3", "east1", "eastout");
            Node("postern", -48, -78); Node("river0", -39, -121); Node("riverout", -39, -131); Node("river1", -50, -200); Node("river2", -62, -340); Node("quarry", -70, -468); Path_(2.5f, "sw", "postern", "river0", "riverout", "river1", "river2", "quarry");
            // Cart tracks between the fields outside the wall.
            void Track(string from, string name, params float[] at) { string last = from; for (int i = 0; i < at.Length; i += 2) { string id = name + i / 2; Node(id, at[i], at[i + 1]); Path_(3, last, id); last = id; } }
            Track("south1", "southeast", -215, -262, -140, -262); Track("south2", "southeastfar", -210, -372, -130, -392); Track("south1", "southwest", -365, -262, -445, -248, -520, -205); Track("south2", "southwestfar", -385, -365, -480, -352, -570, -318);
            Track("west1", "westhill", -668, 82, -735, 128, -790, 190); Track("west2", "westfield", -752, -46, -838, -28); Track("west3", "westlow", -628, -238); Track("north1", "northwest", -405, 322, -492, 318, -575, 292); Track("north2", "northwestfar", -440, 402, -530, 418); Track("north1", "northeast", -232, 322, -150, 312); Track("north2", "northeastfar", -262, 402, -180, 408);
            Track("east1", "eastnorth", 206, 112, 212, 196); Track("east1", "eastsouth", 212, -48, 208, -132);
        }

        // ---------- what is taken ----------
        const float Cell = .25f, U0 = -640, V0 = -270; const int Across = 3760, Up = 2400; static byte[] taken; // 1 street, 2 building, 4 kept free
        static bool Inside(float u, float v)
        {
            if (u > -34) return false; bool on = false; for (int i = 0, j = Ring.Length + 1; i < Ring.Length + 2; j = i++) { var a = Corner(i); var b = Corner(j); if (a[1] > v != b[1] > v && u < (b[0] - a[0]) * (v - a[1]) / (b[1] - a[1]) + a[0]) on = !on; } return on;
        }
        static float[] Corner(int i) => i < Ring.Length ? Ring[i] : i == Ring.Length ? new[] { -30f, 200f } : new[] { -30f, -124f };
        static void Box(float u, float v, float face, float hx, float hz, Func<int, bool> each)
        {
            double r = face * Math.PI / 180; float s = (float)Math.Sin(r), c = (float)Math.Cos(r), reach = hx + hz; int x0 = (int)((u - reach - U0) / Cell), x1 = (int)((u + reach - U0) / Cell), y0 = (int)((v - reach - V0) / Cell), y1 = (int)((v + reach - V0) / Cell);
            for (int y = Math.Max(0, y0); y <= Math.Min(Up - 1, y1); y++) for (int x = Math.Max(0, x0); x <= Math.Min(Across - 1, x1); x++)
            { float du = (x + .5f) * Cell + U0 - u, dv = (y + .5f) * Cell + V0 - v; if (Math.Abs(du * c - dv * s) <= hx && Math.Abs(du * s + dv * c) <= hz && !each(y * Across + x)) return; }
        }
        static void Mark(float u, float v, float face, float hx, float hz, byte what) => Box(u, v, face, hx, hz, i => { taken[i] |= what; return true; });
        static bool Free(float u, float v, float face, float hx, float hz, int against) { bool ok = true; Box(u, v, face, hx, hz, i => ok = (taken[i] & against) == 0); return ok; }
        static void Raster()
        {
            taken = new byte[Across * Up];
            foreach (var w in Ways) { var a = Nodes[w.A]; var b = Nodes[w.B]; float du = b[0] - a[0], dv = b[1] - a[1], l = (float)Math.Sqrt(du * du + dv * dv); Mark((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (float)(Math.Atan2(du, dv) * 180 / Math.PI), w.W / 2 + .3f, l / 2 + .4f, 1); }
            // Inside the wall a lane stays open for the watch. On the west bank nothing is built outside, on the east bank nothing on the water's edge.
            for (int y = 0; y < Up; y++) for (int x = 0; x < Across; x++) { float u = (x + .5f) * Cell + U0, v = (y + .5f) * Cell + V0; if (u < 0 ? !Inside(u, v) : u < 36 || v > 44 || v < -160) taken[y * Across + x] |= 4; }
            for (int i = 1; i < Ring.Length; i++) { var a = Ring[i - 1]; var b = Ring[i]; float du = b[0] - a[0], dv = b[1] - a[1]; Mark((a[0] + b[0]) / 2, (a[1] + b[1]) / 2, (float)(Math.Atan2(du, dv) * 180 / Math.PI), 4.2f, (float)Math.Sqrt(du * du + dv * dv) / 2 + 2, 4); }
            Mark(-71.5f, -28, 0, 37.5f, 44, 4); // the twelve's quarter
            foreach (var s in new[] { new[] { -291f, 37, 41, 21 }, new[] { -186f, -78, 21, 18 }, new[] { -195f, 101, 18, 13 }, new[] { -57f, 45, 14, 14 }, new[] { -462f, 131, 26, 9 }, new[] { 80f, 2, 10, 8 } }) Mark(s[0], s[1], 0, s[2], s[3], 4);
        }

        static Lot Put(string id, string model, string role, string label, float u, float v, float face, float hx, float hz)
        {
            double r = face * Math.PI / 180; float fu = (float)Math.Sin(r), fv = (float)Math.Cos(r);
            // Nothing else is built on a doorstep, round a well, in front of a counter or in a gateway.
            if (taken != null && role != "pasture")
            {
                if (role == "gate" && id != "gate:bridge") Mark(u, v, face, hx + .6f, hz + 1, 2);
                else if (role == "bench" || role == "well" || role == "green" || role == "stall" && hx < 3) Mark(u + fu * .7f, v + fv * .7f, face, hx + 1, hz + 1.7f, 4);
                else Mark(u + fu * (hz + 1.6f), v + fv * (hz + 1.6f), face, Math.Max(1.4f, hx - .6f), 1.5f, 1);
            }
            if (taken != null && (role != "gate" || id == "gate:bridge") && (role != "stall" || hx > 3) && role != "bench" && role != "green" && role != "well" && role != "pasture") { if (!Free(u, v, face, hx - .1f, hz - .1f, 3)) Problems.Add(id); Mark(u, v, face, hx + .4f, hz + .4f, 2); }
            var l = new Lot { Id = id, Model = Named(model), Role = role, Label = label, U = u, V = v, Face = face, Hx = hx, Hz = hz }; Lots.Add(l); return l;
        }
        // Some city buildings have smaller namesakes in the villages.
        static string Named(string model) => model == "GuildHall" || model == "ShopHouse" || model == "Clinic" || model == "Granary" || model == "Statue" ? "City" + model : model;
        public static readonly List<string> Problems = new List<string>();

        static void Landmarks()
        {
            Problems.Clear(); const float N = 0, E = 90, S = 180, W = 270;
            Put("gate:south", "GateSouth", "gate", "South Gate", -285, -190, S, 12, 7); Put("gate:west", "GateWest", "gate", "West Gate", -560, 30, W, 8, 6.5f); Put("gate:north", "GateEast", "gate", "North Gate", -297, 258, N, 11, 6); Put("gate:bridge", "GuardPost", "gate", "Bridge watch", 38.5f, 28.5f, S, 3, 2.5f);
            // The castle and the noble courts.
            Put("manor", "Castle", "manor", "Aldermere Castle", -462, 177, S, 46, 37);
            Put("noble:1", "NobleHouseA", "noble", "House Amsel", -520, 55, S, 14, 15); Put("noble:2", "NobleHouseB", "noble", "House Corvane", -486, 54, S, 14, 15); Put("noble:3", "NobleHouseC", "noble", "House Merrow", -452, 50, S, 14, 15); Put("noble:4", "NobleHouseA", "noble", "House Tarn", -419, 46, S, 14, 15);
            Put("noble:5", "NobleHouseB", "noble", "House Ashdown", -514, 105, N, 14, 15); Put("noble:6", "NobleHouseC", "noble", "House Lyle", -480, 107, N, 14, 15); Put("green:garden", "PublicGarden", "green", "Castle garden", -432, 108, N, 16, 13); Mark(-432, 108, 0, 17, 14, 2);
            // Round the market.
            Put("hall", "TownHall", "hall", "Town hall", -291, 64, S, 13, 7.5f); Put("market", "MarketHall", "stall", "Market hall", -291, 36.5f, S, 14, 6); Put("court", "CourtHall", "court", "Court hall", -319, 73, S, 10, 7.5f); Put("registry", "ShopHouse", "office", "Town registry", -245, 62, W, 4.25f, 5.25f);
            Put("bakery", "BakeHouse", "cook", "Bakehouse", -340, 8.5f, N, 5, 5.5f); Put("kitchen", "BakeHouse", "cook", "Cook house", -240, 11.5f, N, 5, 5.5f); Put("market:shop1", "ShopHouse", "stall", "Lamp and ribbon shop", -350, 9.5f, N, 4.25f, 5.25f); Put("market:shop2", "ShopHouse", "stall", "Potion and pen shop", -230, 12.5f, N, 4.25f, 5.25f);
            // Learning, care and the temple.
            Put("temple", "DawnTemple", "temple", "Temple of the Dawn", -195, 135, S, 9.5f, 17.5f); Put("school", "Academy", "school", "Aldermere Academy", -316, 183.5f, E, 19, 15); Put("clinic", "Clinic", "clinic", "Remedy Row clinic", -167, 119, S, 8, 6); Put("lantern", "LanternHouse", "alms", "Lantern House", -222, 120, S, 7, 6.5f); Put("apothecary", "ShopHouse", "clinic", "Apothecary", -150, 118, S, 4.25f, 5.25f);
            Put("baths", "Bathhouse", "baths", "Bathhouse", -102, 82, S, 12, 8);
            // The guild and the inns.
            Put("guild", "GuildHall", "office", "Adventurers' guild", -190, -109, N, 16, 10.5f); Put("training", "TrainingGround", "training", "Guild training ground", -152, -113.5f, N, 21, 14); Put("inn:gate", "CoachingInn", "tavern", "The Lifted Horseshoe", -266, -151, W, 17, 15); Put("stable", "LiveryStable", "store", "Gate stables", -305.5f, -165, E, 8, 5); Put("lodge", "WatchHouse", "store", "Watch house", -272, -118.5f, W, 6, 5);
            Put("inn:market", "Tavern2", "tavern", "The Red Shuttle", -204, 14, N, 6, 6.5f); Put("inn:river", "Tavern2", "tavern", "The Dry Anchor", -55.5f, 79, W, 6, 6.5f);
            // Work.
            Put("smithy2", "ForgeHouse", "smith", "Anvil Lane forge", -431, -26.5f, S - 6.5f + 180, 6, 5.5f); Put("smithy3", "ForgeHouse", "smith", "Farrier", -330, -165.5f, N, 6, 5.5f); Put("smithy4", "ForgeHouse", "smith", "Wharf forge", 92, -65, E, 6, 5.5f); Put("smithy5", "ForgeHouse", "smith", "Nailmakers", -57, 100, W, 6, 5.5f); Put("smithy6", "ForgeHouse", "smith", "Bridge forge", 128, 11, N, 6, 5.5f);
            Put("weave1", "LoomHall", "weaver", "Weaver Lane looms", -154, 40, W, 7, 5.5f); Put("weave2", "LoomHall", "weaver", "Red Shuttle looms", -114, 44, W, 7, 5.5f); Put("weave3", "LoomHall", "weaver", "Cloak hall", -99, 121, S, 7, 5.5f); Put("weave4", "LoomHall", "weaver", "Dyers' yard", -61, 170, W, 7, 5.5f); Put("weave5", "LoomHall", "weaver", "Fullers' hall", -424, -69, N, 7, 5.5f); Put("weave6", "LoomHall", "weaver", "East bank looms", 118, -25, S, 7, 5.5f);
            Put("carpenter", "CarpenterHall", "store", "Carpenter's yard", -432, -91.3f, S, 7, 6); Put("granary", "Granary", "store", "Granary", -58, 131, W, 13, 6); Put("mill", "WaterMill", "store", "Old Ford mill", -33.5f, 90, W, 6, 5.5f);
            Put("wharf", "RiverStore", "store", "Lower wharf", 54.5f, -8, W, 9, 7); Put("iron", "RiverStore", "store", "Iron and salt store", 54.5f, -54, W, 9, 7); Put("freight", "RiverStore", "store", "Freight store", 54.5f, -76, W, 9, 7); Put("tannery", "TanYard", "store", "Tannery", 53, -128, W, 7, 5); Put("customs", "ShopHouse", "office", "Toll house", 52, 29.5f, S, 4.25f, 5.25f);
            Put("pasture", "Pasture", "pasture", "Pasture", 135, 90, W, 14, 12);
        }

        // Who lives where decides what a street looks like.
        static int District(float u, float v)
        {
            float D(float a, float b) => (float)Math.Sqrt((u - a) * (u - a) + (v - b) * (v - b));
            if (u > 0) return 4; if (D(-291, 36) < 72) return 5; if (u < -340 && v > 20 || u < -395 && v > 0) return 8; if (D(-186, -78) < 58) return 6; if (v > 88 && u < -140) return 7; if (u > -100 && v > 20) return 4; if (Math.Abs(u + 290) < 50 && v < -70) return 2; if (v < -86) return 1; return 3;
        }
        static readonly string[] Mix = { "", "AAABAFAB", "FCAFCBFE", "BEBABCEB", "FEAFBEAF", "DCGDCHDB", "CFEGCBFE", "HGHCHBHG", "HDHDGHDC" };
        static float Wide(char k) => House.Sizes["Row" + k][0] / 100f; static float Deep(char k) => House.Sizes["Row" + k][1] / 100f;

        static void Homes()
        {
            int n = 0; uint seed = 7; uint Next() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return seed; }
            foreach (var w in Ways.Where(w => w.Row).OrderByDescending(w => w.W).ToList())
            {
                var a = Nodes[w.A]; var b = Nodes[w.B]; float du = b[0] - a[0], dv = b[1] - a[1], length = (float)Math.Sqrt(du * du + dv * dv); du /= length; dv /= length;
                foreach (int side in new[] { 1, -1 })
                {
                    float nu = dv * side, nv = -du * side, face = (float)(Math.Atan2(-nu, -nv) * 180 / Math.PI); // the front looks back at the street
                    // Looking out of the door, the row runs to the left on one side of the street and to the right on the other.
                    Lot before = null, way = null; int run = 0, most = 5 + (int)(Next() % 5); char last = ' ', older = ' ';
                    for (float s = -6; s < length + 6;)
                    {
                        float mu = a[0] + du * s, mv = a[1] + dv * s; int district = District(mu + nu * 9, mv + nv * 9); string mix = Mix[district]; Lot put = null;
                        if (run >= most) { run = 0; most = 5 + (int)(Next() % 5); way = before; before = null; s += 3; continue; } // a way through to the yards
                        int first = (int)(Next() % (uint)mix.Length); for (int t = 0; t < mix.Length + 1 && put == null; t++)
                        {
                            char k = t < mix.Length ? mix[(first + t) % mix.Length] : 'A'; if (t < mix.Length && (k == last || k == older && t < 3)) continue; float hx = Wide(k), hz = Deep(k), off = w.W / 2 + .75f + hz, u = mu + du * hx + nu * off, v = mv + dv * hx + nv * off;
                            if (!Free(u, v, face, hx - .13f, hz - .1f, 7) || !Free(u + nu * (hz + 1.6f), v + nv * (hz + 1.6f), face, hx - .2f, 1.6f, 2 | 1) || !Free(u - nu * (hz + 1.4f), v - nv * (hz + 1.4f), face, hx + .6f, 1.3f, 2)) continue;
                            put = new Lot { Id = "house:" + n++, Model = "Row" + k + district, Role = "home", Label = "House", U = u, V = v, Face = face, Hx = hx, Hz = hz }; older = last; last = k;
                        }
                        if (put == null) { s += .5f; before = way = null; run = 0; continue; }
                        if (way != null) { float off = w.W / 2 + .75f + 4.5f, m = s - 1.5f; Piece("PassageArch", a[0] + du * m + nu * off, a[1] + dv * m + nv * off, face, 1); Mark(a[0] + du * m + nu * off, a[1] + dv * m + nv * off, face, 1.4f, 5, 2); way = null; }
                        Lots.Add(put); Mark(put.U, put.V, put.Face, put.Hx - .1f, put.Hz, 2); Mark(put.U - nu * (put.Hz + 1.4f), put.V - nv * (put.Hz + 1.4f), put.Face, put.Hx + .55f, 1.3f, 1); if (before != null) { before.Ends &= side > 0 ? ~1 : ~2; put.Ends &= side > 0 ? ~2 : ~1; } before = put; run++; s += put.Hx * 2;
                    }
                }
            }
        }

        // Behind the rows: vegetable beds, drying lines, sheds and wood. No bare ground is left over inside the walls.
        static void Yards()
        {
            var kinds = new[] { ("YardBeds", 3.5f, 2.5f), ("YardArbour", 4.5f, 3.5f), ("YardLines", 3f, 1.6f), ("YardBeds", 3.5f, 2.5f), ("YardShed", 2.2f, 1.7f) }; int k = 0; var homes = Lots.Where(l => l.Role == "home" || l.Hx > 4).ToList();
            for (float v = -185; v < 250; v += 4) for (float u = -552; u < 165; u += 4)
            {
                if (u > -34 && u < 60 || !Free(u, v, 0, 1.4f, 1.4f, 7)) continue; var near = homes.OrderBy(h => (h.U - u) * (h.U - u) + (h.V - v) * (h.V - v)).First(); if ((near.U - u) * (near.U - u) + (near.V - v) * (near.V - v) > 26 * 26) continue;
                for (int t = 0; t < 6; t++) { var (model, hx, hz) = t < 5 ? kinds[(k + t) % 5] : ("YardWood", 1.8f, 1.2f); if (t == 5 && (int)(Math.Abs(u * 7 + v * 13)) % 5 > 0 || !Free(u, v, near.Face, hx + .6f, hz + .6f, 7)) continue; Piece(model, u, v, near.Face, 1); Mark(u, v, near.Face, hx + 1.4f, hz + 1.4f, 2); k += 1 + t; break; }
            }
        }

        static void Things()
        {
            const float N = 0, E = 90, S = 180, W = 270; Put("green:cross", "Fountain", "green", "Market Cross", -57, 46, W, 8, 8); Put("green:temple", "Statue", "green", "Temple square", -180, 97, S, 1.5f, 1.5f); Put("green:guild", "Fountain", "green", "Guild square", -186, -78, N, 7, 7); Put("green:east", "Statue", "green", "East green", 80, 1, N, 8, 8); Put("green:west", "Statue", "green", "Castle place", -427, 137, S, 1.5f, 1.5f);
            Put("well:reserve", "WellHouse", "well", "Reserve well", -66, 62, W, 1.4f, 1.4f); Put("well:east", "WellHouse", "well", "East well", 110, -8, W, 1.4f, 1.4f); Put("well:west", "WellHouse", "well", "Craft well", -398, -65, N, 1.4f, 1.4f); Put("well:quarter", "WellHouse", "well", "Market well", -66.8f, -33.5f, E, 1.4f, 1.4f); Put("well:market", "WellHouse", "well", "Town hall well", -266, 57, W, 1.4f, 1.4f); Put("well:south", "WellHouse", "well", "South lanes well", -352, -112.5f, N, 1.4f, 1.4f); Put("well:north", "WellHouse", "well", "Temple well", -212, 108, S, 1.4f, 1.4f);
            int s = 0; void Stall(float u, float v, float f) => Put("stall:" + s, "Stall" + "ABCD"[s++ % 4], "stall", "Market stall", u, v, f, 1.9f, 1.3f);
            Stall(-52, -25.5f, W); Stall(-52, -30, W); Stall(-51.8f, -9.5f, W); Stall(-46, 38, W); Stall(-46, 54, W); foreach (float u in new[] { -319f, -313, -269, -263 }) Stall(u, 28.5f, S); foreach (float u in new[] { -319f, -313, -269 }) Stall(u, 45, N); Stall(-199, -70, E); Stall(-199, -76, E); Stall(-172, -70, W); Stall(66, 10, S); Stall(74, 10, S);
            int b = 0; void Bench(float u, float v, float f) => Put("bench:" + b++, "StoneBench", "bench", "Bench", u, v, f, .9f, .3f);
            Bench(-64.5f, 40, W); Bench(-50, 47, E); Bench(-204, 96, E); Bench(-184, 92, N); Bench(-204, 112, E); Bench(-184, 113, S); Bench(-196, -84.2f, E); Bench(-176, -84.2f, W); Bench(-176, -66, W); Bench(-450, 126.5f, N); Bench(-430, 126.5f, N); Bench(-300, 54, S); Bench(-282, 54, S); Bench(76, 6.5f, S); Bench(96, 8, E); Bench(-34.5f, 60, E); Bench(-34.5f, 45, E); Bench(-35, 140, E);
        }

        static void Piece(string model, float u, float v, float face, float scale) => Walls.Add(model + "," + F(TownPlan.East(u, v)) + "," + F(TownPlan.North(u, v)) + "," + F(((face + 25.283f) % 360 + 360) % 360) + "," + F(scale));
        // Curtain wall, towers at every corner and stairs up to the walk. The three gates sit in the line of the wall.
        static void Wall()
        {
            var gates = new Dictionary<int, float> { [3] = 12, [8] = 8, [13] = 11 }; int stairs = 0;
            for (int i = 0; i < Ring.Length; i++) if (!gates.ContainsKey(i)) { var p = Ring[Math.Max(0, i - 1)]; var q = Ring[Math.Min(Ring.Length - 1, i + 1)]; float bend = 0; if (i > 0 && i + 1 < Ring.Length) { bend = Math.Abs(Outward(p, Ring[i]) - Outward(Ring[i], q)); if (bend > 180) bend = 360 - bend; } Piece(i == 0 ? "WallTowerD" : i + 1 == Ring.Length ? "WallTowerE" : bend > 30 ? "WallTowerC" : bend > 14 ? "WallTowerB" : "WallTower", Ring[i][0], Ring[i][1], Outward(p, q), 1); }
            for (int i = 1; i < Ring.Length; i++)
            {
                var a = Ring[i - 1]; var b = Ring[i]; float du = b[0] - a[0], dv = b[1] - a[1], length = (float)Math.Sqrt(du * du + dv * dv), lo = gates.TryGetValue(i - 1, out float g) ? g - .4f : 3.2f, hi = length - (gates.TryGetValue(i, out g) ? g - .4f : 3.2f), face = Outward(a, b); du /= length; dv /= length; int n = Math.Max(1, (int)Math.Round((hi - lo) / 10));
                int steps = i % 4 == 2 && stairs++ < 5 ? n / 2 : -1; // one stretch has open stairs up from the street
                for (int k = 0; k < n; k++) { float t = lo + (k + .5f) * (hi - lo) / n; Piece(k == steps ? "WallStair" : "WallRun", a[0] + du * t, a[1] + dv * t, face, (hi - lo) / n / 10); }
            }
            Piece("WatchTower", -32, -119, 90, 1); // beside the postern on the river path
        }
        // The ring runs clockwise from the river, so outside is always on the left hand.
        static float Outward(float[] a, float[] b) => (float)(Math.Atan2(b[0] - a[0], b[1] - a[1]) * 180 / Math.PI) - 90;
    }
}



