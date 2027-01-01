using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Aldermere.Town
{
    // The streets and buildings of Aldermere in true map metres (east, north). No Unity types, so the fast test runner checks the same town.
    public sealed class TownPlan
    {
        public sealed class Node { public string Id; public float E, N; public int Index; }
        public sealed class Link { public Node A, B; public float Width, Length; }
        // Turn is the compass direction the front door faces, in degrees.
        public sealed class Site
        {
            public string Id, Model, Role, Label;
            public float E, N, Turn, Hx, Hz, Wide, Deep; // Wide and Deep are the plot a home stands on
            public int WoodSide; // at which end of its front a home keeps its firewood: -1 or 1, 0 where there is no room for any. Settled with the walking map
            public int Ends = 3; // which sides of a house stand free: 1 the left one, 2 the right one. The others touch a neighbour
            public float FaceE => (float)Math.Sin(Turn * Math.PI / 180);
            public float FaceN => (float)Math.Cos(Turn * Math.PI / 180);
            // right and ahead are measured from the centre, looking out through the door
            public Spot At(float right, float ahead, bool indoors = false)
            {
                // Everybody at a pier stands on its deck. In front of it means the end that touches land.
                if (Model == "Pier") { right = Math.Max(-1.4f, Math.Min(1.4f, right)); ahead = ahead > Hz ? -Hz - 1.7f : Math.Max(-Hz, ahead); }
                if (Model == "FishWeir") ahead = -Hz - 1.2f; // the weir stands in the water, its people on the bank
                return new Spot { Site = this, E = E + FaceE * ahead + FaceN * right, N = N + FaceN * ahead - FaceE * right, Turn = Turn, Indoors = indoors };
            }
            // How far beside the middle the front door is. It belongs to the kind of house, so it changes when a family builds another.
            string doorOf; float doorX; public float DoorX { get { if (!ReferenceEquals(doorOf, Model)) { doorX = House.DoorAt(Model, Id); doorOf = Model; } return doorX; } }
            Spot door; float doorAt;
            // Kept, so that its street is looked up only once. Houses move their front wall when they grow.
            public Spot Door { get { float at = Hz + 1.1f; if (door == null || doorAt != at + DoorX) { door = At(DoorX, at); doorAt = at + DoorX; } return door; } }
        }
        public sealed class Spot { public Site Site; public float E, N, Turn; public bool Indoors, Seat, Bed, Behind; public Ramparts.Tower Tower; public int Cell; public Link Link; public float Along; }

        // ---------- rooms you can walk into ----------
        /// A place for one person in a building whose rooms are really there: at the counter, on a chair, in a pew. Behind the curtain ("door") lie the private rooms nobody sees.
        public struct Station { public float X, Z, Turn; }
        /// For every model with real rooms: what people do there, and where. Written by the editor from the models themselves.
        public static Dictionary<string, Dictionary<string, Station[]>> Rooms = new Dictionary<string, Dictionary<string, Station[]>>();
        public static bool Real(Site s) => s != null && (s.Id.StartsWith("place:", StringComparison.Ordinal) || Rooms.ContainsKey(s.Model));
        public static int Places(Site s, string use) => s != null && Rooms.TryGetValue(s.Model, out var r) && r.TryGetValue(use, out var list) ? list.Length : 0;
        static void Furnish(string folder)
        {
            Rooms = new Dictionary<string, Dictionary<string, Station[]>>(); if (!System.IO.File.Exists(System.IO.Path.Combine(folder, "stations.csv"))) return;
            foreach (var model in Table.Rows(folder, "stations").GroupBy(r => r[0])) Rooms[model.Key] = model.GroupBy(r => r[1]).ToDictionary(g => g.Key, g => g.Select(r => new Station { X = Num(r[2]), Z = Num(r[3]), Turn = Num(r[4]) }).ToArray());
        }

        // The town is square to the river, which runs 25 degrees off north here. u points across the water to the east bank, v points upstream.
        const double Lean = 25.283 * Math.PI / 180;
        static readonly float C = (float)Math.Cos(Lean), S = (float)Math.Sin(Lean);
        public const float RiverE = -29, SmithyU = -72, SmithyV = -20;
        public static float East(float u, float v) => RiverE + C * u + S * v;
        public static float North(float u, float v) => -S * u + C * v;
        // The twelve residents' own quarter keeps the exact distances their simulation uses.
        public static float QuarterEast(float x, float z) => East(SmithyU - z, SmithyV + x);
        public static float QuarterNorth(float x, float z) => North(SmithyU - z, SmithyV + x);
        public const float QuarterTurn = -64.717f; // compass direction of the quarter's own z axis

        // Every other settlement keeps its coordinates relative to its own centre, so far corners of the estate stay exact.
        public string Area = LandSession.City; public float CentreE, CentreN;
        public readonly List<float[]> Waters = new List<float[]>(); // east, north, east, north, half width
        public bool NearWater(float e, float n, float bank)
        {
            if (Area == LandSession.City) return Math.Abs((e - RiverE) * .904f - n * .427f) < 28 + bank;
            foreach (var w in Waters)
            {
                float x = w[2] - w[0], z = w[3] - w[1], l = x * x + z * z, t = l < 0.01f ? 0 : Math.Max(0, Math.Min(1, ((e - w[0]) * x + (n - w[1]) * z) / l));
                if (Gap(e, n, w[0] + x * t, w[1] + z * t) < w[4] + bank) return true;
            }
            return false;
        }
        // Yards and sheds without a front wall: people stand in them, not behind a door.
        public static bool OpenSided(string model) => model == "OpenForge" || model == "Workshop" || model == "WeavingShed" || model == "Stable" || model == "SawYard" || model == "MasonYard" || model == "ThreshingFloor" || model == "MineHead";
        // Ground people walk over, rather than walls they walk around.
        public static bool Ground(string role) => role == "pasture" || role == "gate" || role == "bench" || role == "field" || role == "burial" || role == "ground";

        public readonly Dictionary<string, Node> Nodes = new Dictionary<string, Node>();
        public readonly List<Link> Links = new List<Link>();
        public readonly Dictionary<string, Site> Sites = new Dictionary<string, Site>();
        float[,] far; int[,] via;
        string walkFile = ""; WalkMap walk;
        /// Everything solid that was really built here, apart from houses.
        public WalkMap Walk => walk ??= WalkMap.Load(walkFile);
        public void ForgetWalk() => walk = null;

        internal static float Num(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        /// The city, together with the free plots, fields and yards laid out around it later. Pass false for the city's own three tables only.
        public static TownPlan Load(string folder, bool additions = true)
        {
            Furnish(folder); var t = new TownPlan { walkFile = System.IO.Path.Combine(folder, "..", "Estate", "walk", LandSession.City + ".bytes") };
            foreach (var r in Table.Rows(folder, "streets")) t.Nodes.Add(r[0], new Node { Id = r[0], E = Num(r[1]), N = Num(r[2]), Index = t.Nodes.Count });
            foreach (var r in Table.Rows(folder, "links")) t.Join(r[0], r[1], Num(r[2]));
            foreach (var r in Table.Rows(folder, "buildings"))
                t.Sites.Add(r[0], new Site { Id = r[0], Model = r[1], Role = r[2], Label = r[3], E = Num(r[4]), N = Num(r[5]), Turn = Num(r[6]), Hx = Num(r[7]), Hz = Num(r[8]), Ends = r.Length > 9 ? (int)Num(r[9]) : 3 });
            if (additions && System.IO.File.Exists(System.IO.Path.Combine(folder, "..", "Estate", "city.csv")))
                foreach (var r in Table.Rows(System.IO.Path.Combine(folder, "..", "Estate"), "city"))
                    t.Sites.Add(r[1], new Site { Id = r[1], Model = r[2], Role = r[3], Label = r[4], E = Num(r[5]), N = Num(r[6]), Turn = Num(r[7]), Hx = Num(r[8]), Hz = Num(r[9]), Wide = Num(r[10]), Deep = Num(r[11]) });
            t.Walls = Ramparts.Load(folder); t.Measure(); return t;
        }
        /// The city wall, for the only place that has one.
        public Ramparts Walls;
        /// All the settlements outside the city, read once from tables with an area column.
        public static Dictionary<string, TownPlan> LoadEstate(string folder)
        {
            var all = new Dictionary<string, TownPlan>();
            foreach (var r in Table.Rows(folder, "areas")) all.Add(r[0], new TownPlan { Area = r[0], CentreE = Num(r[1]), CentreN = Num(r[2]), walkFile = System.IO.Path.Combine(folder, "walk", r[0] + ".bytes") });
            foreach (var r in Table.Rows(folder, "waters")) all[r[0]].Waters.Add(new[] { Num(r[1]), Num(r[2]), Num(r[3]), Num(r[4]), Num(r[5]) });
            foreach (var r in Table.Rows(folder, "streets")) { var t = all[r[0]]; t.Nodes.Add(r[1], new Node { Id = r[1], E = Num(r[2]), N = Num(r[3]), Index = t.Nodes.Count }); }
            foreach (var r in Table.Rows(folder, "links")) all[r[0]].Join(r[1], r[2], Num(r[3]));
            foreach (var r in Table.Rows(folder, "buildings"))
                all[r[0]].Sites.Add(r[1], new Site { Id = r[1], Model = r[2], Role = r[3], Label = r[4], E = Num(r[5]), N = Num(r[6]), Turn = Num(r[7]), Hx = Num(r[8]), Hz = Num(r[9]), Wide = Num(r[10]), Deep = Num(r[11]) });
            return all;
        }
        public bool Measured => order != null;
        public void Join(string a, string b, float width)
        {
            var x = Nodes[a]; var y = Nodes[b]; Links.Add(new Link { A = x, B = y, Width = width, Length = Gap(x.E, x.N, y.E, y.N) });
        }
        public static float Gap(float e, float n, float e2, float n2) => (float)Math.Sqrt((e - e2) * (e - e2) + (n - n2) * (n - n2));

        public void Measure() // shortest way between every pair of corners
        {
            int n = Nodes.Count; far = new float[n, n]; via = new int[n, n];
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { far[i, j] = i == j ? 0 : 1e9f; via[i, j] = -1; }
            foreach (var l in Links) far[l.A.Index, l.B.Index] = far[l.B.Index, l.A.Index] = l.Length;
            for (int k = 0; k < n; k++) for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
                if (far[i, k] + far[k, j] < far[i, j] - 0.001f) { far[i, j] = far[i, k] + far[k, j]; via[i, j] = k; }
            order = Nodes.Values.OrderBy(x => x.Index).ToArray(); _ = Walk;
        }
        Node[] order;
        public float Distance(string a, string b) => far[Nodes[a].Index, Nodes[b].Index];
        void Corners(int a, int b, List<Node> into) { int k = via[a, b]; if (k < 0) { into.Add(order[b]); return; } Corners(a, k, into); Corners(k, b, into); }

        // Where the nearest street passes this spot.
        public void Attach(Spot s)
        {
            float best = float.MaxValue;
            foreach (var l in Links)
            {
                float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Math.Max(0, Math.Min(1, ((s.E - l.A.E) * de + (s.N - l.A.N) * dn) / (l.Length * l.Length)));
                float d = Gap(s.E, s.N, l.A.E + de * t, l.A.N + dn * t); if (d >= best) continue; best = d; s.Link = l; s.Along = t * l.Length;
            }
        }
        static float[] On(Link l, float along) { float t = along / l.Length; return new[] { l.A.E + (l.B.E - l.A.E) * t, l.A.N + (l.B.N - l.A.N) * t }; }

        // A walk along the streets from one spot to another, as corner points.
        public List<float[]> Route(Spot a, Spot b)
        {
            if(a.Indoors && b.Indoors && a.Site==b.Site) return new List<float[]>{new[]{a.E,a.N},new[]{b.E,b.N}};
            var exit=a.Indoors?a.Site.Door:a; var entry=b.Indoors?b.Site.Door:b;
            if (exit.Link == null) Attach(exit); if (entry.Link == null) Attach(entry);
            a.Link=exit.Link; a.Along=exit.Along; b.Link=entry.Link; b.Along=entry.Along;
            var r = new List<float[]> { new[] { a.E, a.N } };
            if (a.Indoors)
            {
                var inner=a.Site.At(a.Site.DoorX,a.Site.Hz-.8f);
                r.Add(new[]{inner.E,inner.N});
                r.Add(new[]{exit.E,exit.N});
            }
            bool same = a.Site != null && a.Site == b.Site;
            if (!same)
            {
                r.Add(On(a.Link, a.Along));
                if (a.Link != b.Link)
                {
                    float best = float.MaxValue; Node from = null, to = null;
                    foreach (var x in new[] { a.Link.A, a.Link.B }) foreach (var y in new[] { b.Link.A, b.Link.B })
                    {
                        float d = (x == a.Link.A ? a.Along : a.Link.Length - a.Along) + far[x.Index, y.Index] + (y == b.Link.A ? b.Along : b.Link.Length - b.Along);
                        if (d < best) { best = d; from = x; to = y; }
                    }
                    r.Add(new[] { from.E, from.N });
                    if (from != to) { var c = new List<Node>(); Corners(from.Index, to.Index, c); foreach (var n in c) r.Add(new[] { n.E, n.N }); }
                }
                r.Add(On(b.Link, b.Along));
            }
            if (b.Indoors)
            {
                var inner=b.Site.At(b.Site.DoorX,b.Site.Hz-.8f);
                r.Add(new[]{entry.E,entry.N});
                r.Add(new[]{inner.E,inner.N});
            }
            r.Add(new[] { b.E, b.N });
            RoundCounter(r,a,true);
            RoundCounter(r,b,false);
            for (int i = r.Count - 1; i > 0; i--) if (Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]) < 0.05f) r.RemoveAt(i);
            return r;
        }
        // A market lane can lie behind the counter. Approach the shopper's
        // side around the nearest end. Leave space for corner smoothing.
        static void RoundCounter(List<float[]> route,Spot stop,bool leaving)
        {
            var s=stop.Site;
            if(s?.Role!="stall" || route.Count<3) return;
            float u=s.FaceE,v=s.FaceN;
            float front=(stop.E-s.E)*u+(stop.N-s.N)*v;
            if(front<s.Hz) return; // staff station
            int index=leaving?1:route.Count-1;
            var road=route[leaving?1:index-1];
            float x=road[0]-s.E,z=road[1]-s.N;
            float depth=x*u+z*v;
            if(depth>=s.Hz+.35f) return;
            float side=(stop.E-s.E+x)*v-(stop.N-s.N+z)*u;
            float end=(side<0?-1:1)*(s.Hx+1.15f);
            var near=s.At(end,s.Hz+1.05f);
            var far=s.At(end,Math.Min(depth,-s.Hz-.95f));
            route.Insert(index,new[]{near.E,near.N});
            route.Insert(leaving?index+1:index,new[]{far.E,far.N});
        }
        public static float Length(List<float[]> r) { float d = 0; for (int i = 1; i < r.Count; i++) d += Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]); return d; }
        /// <summary>The length of every piece of a way, so that following it needs no square roots.</summary>
        public static float[] Legs(List<float[]> r) { var l = new float[r.Count]; for (int i = 1; i < r.Count; i++) l[i] = Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]); return l; }
        public static void Sample(List<float[]> r, float metres, out float e, out float n, out float de, out float dn, float[] legs = null)
        {
            de = 0; dn = 1; e = r[0][0]; n = r[0][1];
            for (int i = 1; i < r.Count; i++)
            {
                float d = legs != null ? legs[i] : Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]); if (d < 0.0001f) continue; if (metres > d && i < r.Count - 1) { metres -= d; continue; }
                de = (r[i][0] - r[i - 1][0]) / d; dn = (r[i][1] - r[i - 1][1]) / d;
                if (metres <= d || i == r.Count - 1) { float m = Math.Max(0, Math.Min(d, metres)); e = r[i - 1][0] + de * m; n = r[i - 1][1] + dn * m; return; }
                metres -= d;
            }
        }
    }
}
