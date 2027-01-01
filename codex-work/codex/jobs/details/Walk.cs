using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks; using Path = System.IO.Path; using UnityEngine; using Aldermere.Land; using Aldermere.Town; using Aldermere.Town.Editing; using V = UnityEngine.Vector3;
// The walking map outside Unity: the same placing as BuildTown and BuildEstate, the same stamping as BakeWalk. walk <game folder> [C01 or a letter of places]
static class WalkBake
{
    const float Low = .32f, High = 1.75f; static float Far(Vector2 p, float x, float y) => (p.x - x) * (p.x - x) + (p.y - y) * (p.y - y);
    sealed class Form { public V[] V; public int[] T; public float Floor; public List<(float x, float z, float hx, float hz, float back, float front)> Grounds = new List<(float, float, float, float, float, float)>(); public float Height(float x, float z) { float h = 0; foreach (var p in Grounds) if (Math.Abs(x - p.x) <= p.hx && Math.Abs(z - p.z) <= p.hz) h = Math.Max(h, p.back + (p.front - p.back) * (z - p.z + p.hz) / (2 * p.hz)); return h; } }
    static readonly Dictionary<string, Form> forms = new Dictionary<string, Form>(); static readonly HashSet<string> absent = new HashSet<string>();
    static Form Get(string name)
    {
        lock (forms)
        {
            if (forms.TryGetValue(name, out var f)) return f; if (!TownModels.All.TryGetValue(name, out var draw)) { absent.Add(name); return forms[name] = null; } Kit.Clear = !HouseMaker.Known(name); TownModels.Model m; try { m = draw(); } finally { Kit.Clear = false; } var mesh = m.Kit.Bake(name); f = new Form { V = mesh.V.ToArray(), T = mesh.T.Values.SelectMany(t => t).ToArray() };
            if (m.Doors.Count > 0) f.Floor = m.Floor + .03f; if (m.Place != null) foreach (var p in m.Place.Grounds) f.Grounds.Add((p.X, p.Z, p.Hx, p.Hz, p.Back, p.Front)); return forms[name] = f;
        }
    }
    sealed class Baker
    {
        public readonly WalkMap Map = new WalkMap(); public TownPlan Plan; readonly List<V> cut = new List<V>(), next = new List<V>();
        void Clip(float at, float sign) { next.Clear(); for (int i = 0; i < cut.Count; i++) { V a = cut[i], b = cut[(i + 1) % cut.Count]; float p = (a.y - at) * sign, q = (b.y - at) * sign; if (p >= 0) next.Add(a); if (p >= 0 != q >= 0) next.Add(V.Lerp(a, b, p / (p - q))); } cut.Clear(); cut.AddRange(next); }
        public void Put(string model, float e, float n, float turn, float stretch = 1)
        {
            var f = Get(model); if (f == null) return; var q = Quaternion.Euler(0, turn, 0); var at = new V(e, 0, n); float floor = f.Floor; bool raised = f.Grounds.Count > 0; if (model == "Pier") { floor = .695f; for (int side = -1; side <= 1; side += 2) for (float z = -21.8f / 2 + 1.3f; z <= 21.8f / 2 - 1.3f; z += .1f) { var edge = at + q * new V(side * 2.1f, 0, z); Map.Stamp(WalkMap.At(edge.x), WalkMap.At(edge.z)); } }
            float top = High; foreach (var p in f.Grounds) top = Math.Max(top, Math.Max(p.back, p.front) + High);
            for (int i = 0; i < f.T.Length; i += 3)
            {
                V a = f.V[f.T[i]], b = f.V[f.T[i + 1]], c = f.V[f.T[i + 2]]; a.x *= stretch; b.x *= stretch; c.x *= stretch; float lo = Math.Min(a.y, Math.Min(b.y, c.y)) - floor, hi = Math.Max(a.y, Math.Max(b.y, c.y)) - floor; if (hi < Low || lo > top) continue; cut.Clear(); cut.Add(a); cut.Add(b); cut.Add(c); Clip(floor + Low, 1); if (cut.Count > 2) Clip(floor + top, -1); if (cut.Count < 3) continue;
                for (int k = 1; k + 1 < cut.Count; k++)
                {
                    V p = cut[0], u = cut[k] - p, v = cut[k + 1] - p; float uy = u.y, vy = v.y; u.y = v.y = 0; int m = Math.Max(1, (int)Math.Ceiling(Math.Max(u.magnitude, Math.Max(v.magnitude, (u - v).magnitude)) / .11f));
                    for (int x = 0; x <= m; x++) for (int y = 0; y <= m - x; y++) { var w = p + u * ((float)x / m) + v * ((float)y / m); if (raised) { float body = p.y + uy * x / m + vy * y / m - floor - f.Height(w.x, w.z); if (body < Low || body > High) continue; } var o = at + q * new V(w.x, 0, w.z); Map.Stamp(WalkMap.At(o.x), WalkMap.At(o.z)); }
                }
            }
        }
        public bool Free(float e, float n, float r, bool estate) { foreach (var s in Plan.Sites.Values) { float de = e - s.E, dn = n - s.N, hx = estate ? Math.Max(s.Hx, s.Wide) : s.Hx, hz = estate ? Math.Max(s.Hz, s.Deep) : s.Hz; if (Math.Abs(de * s.FaceN - dn * s.FaceE) < hx + r && Math.Abs(de * s.FaceE + dn * s.FaceN) < hz + r) return false; } return !estate || !Plan.NearWater(e, n, 3); }
        public bool OffStreet(float e, float n, float r) { foreach (var l in Plan.Links) { float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Mathf.Clamp01(((e - l.A.E) * de + (n - l.A.N) * dn) / Math.Max(.01f, l.Length * l.Length)); if (TownPlan.Gap(e, n, l.A.E + de * t, l.A.N + dn * t) < l.Width / 2 + r) return false; } return true; }
        // BuildEstate.Site
        public void Site(TownPlan.Site s)
        {
            if (s.Role == "field" || s.Role == "pasture") { if (s.Role != "pasture") return; string kind = s.Model.StartsWith("Pasture") ? s.Model.Substring(7) : "Sheep"; if (kind == "Sheep" && s.Model != "PastureSheep") Put(s.Model, s.E, s.N, s.Turn); var tr = s.At(-s.Hx * .6f, s.Hz - 1.4f); Put("Trough", tr.E, tr.N, s.Turn); return; }
            if (!(s.Id.StartsWith("house:") || s.Id.StartsWith("home:") || s.Id.StartsWith("lot"))) Put(s.Model, s.E, s.N, s.Turn); if (s.Model == "Pier" || s.Model == "FishWeir" || s.Role == "lot" || s.Model == "Bench" || s.Model.StartsWith("Stall")) return;
            if (s.Role == "barn") { var at = s.At(-s.Hx - 2.4f, 0); if (Free(at.E, at.N, 1.6f, true) && OffStreet(at.E, at.N, 1.6f)) Put("Haystack", at.E, at.N, 0); }
            if (s.Role == "store" || s.Role == "barn" || s.Role == "mill") { var at = s.At(s.Hx + 1.8f, s.Hz - 2); if (Free(at.E, at.N, 1.2f, true) && OffStreet(at.E, at.N, 1)) Put("Cart", at.E, at.N, s.Turn + 90); }
        }
        public void Lights(string kind)
        {
            float gap = kind == "town" ? 30 : kind == "village" ? 36 : 48; int most = kind == "town" ? 70 : kind == "village" ? 26 : 5; if (kind == "farm" || kind == "city") return; var posts = new List<Vector2>();
            foreach (var l in Plan.Links.Where(l => l.Width >= 3.4f).OrderBy(l => l.A.E * l.A.E + l.A.N * l.A.N)) for (float t = 3; t < l.Length - 1; t += 4)
            {
                float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length; int side = posts.Count % 2 == 0 ? 1 : -1; float off = l.Width / 2 + .5f, e = l.A.E + de * t + dn * side * off, n = l.A.N + dn * t - de * side * off; if (posts.Count >= most) return; if (posts.Any(p => Far(p, e, n) < gap * gap) || !Free(e, n, .3f, true) || !OffStreet(e, n, .25f)) continue; posts.Add(new Vector2(e, n)); Put("LampPost", e, n, Mathf.Atan2(-dn * side, de * side) * Mathf.Rad2Deg);
            }
        }
        public void Signs() { foreach (var l in Plan.Links.Where(l => l.Width >= 3 && Math.Abs(TownPlan.Gap(0, 0, l.A.E, l.A.N) - TownPlan.Gap(0, 0, l.B.E, l.B.N)) > 2).GroupBy(l => Mathf.RoundToInt(Mathf.Atan2(l.A.E, l.A.N) * 1.5f)).Select(x => x.OrderByDescending(l => l.A.E * l.A.E + l.A.N * l.A.N).First()).Take(4)) { float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length, off = l.Width / 2 + .8f, e = l.A.E + dn * off, m = l.A.N - de * off; if (Free(e, m, .3f, true) && OffStreet(e, m, .3f)) Put("Signpost", e, m, Mathf.Atan2(de, dn) * Mathf.Rad2Deg); } }
        // BuildTown: Buildings, Objects, Edges, Decorate
        public void City(string data)
        {
            foreach (var s in Plan.Sites.Values)
            {
                if (s.Role == "pasture")
                {
                    for (int side = 0; side < 4; side++) { bool along = side % 2 == 0; float length = along ? s.Hx * 2 : s.Hz * 2, off = along ? s.Hz : s.Hx; int n = Mathf.RoundToInt(length / 3); for (int i = 0; i < n; i++) { float t = -length / 2 + (i + .5f) * length / n; if (side == 0 && Math.Abs(t) < 2) continue; var at = along ? s.At(t, side == 0 ? off : -off) : s.At(side == 1 ? off : -off, t); Put("Fence", at.E, at.N, s.Turn + (along ? 0 : 90)); } }
                    for (int i = 0; i < 9; i++) { var at = s.At(Mathf.Sin(i * 2.4f) * s.Hx * .75f, Mathf.Cos(i * 1.7f) * s.Hz * .7f); Put("Sheep", at.E, at.N, i * 71); } continue;
                }
                if (!(s.Id.StartsWith("house:") || s.Id.StartsWith("home:") || s.Id.StartsWith("lot"))) Put(s.Model, s.E, s.N, s.Turn);
            }
            var places = Table.Rows(data, "places").ToDictionary(r => r[0]); foreach (var r in Table.Rows(data, "things"))
            {
                var p = places[r[2]]; float x = Table.Metres(r[4]), z = Table.Metres(r[5]), px = Table.Metres(p[2]) + x, pz = Table.Metres(p[3]) + z; var at = new V(TownPlan.QuarterEast(px, pz), 0, TownPlan.QuarterNorth(px, pz)); var turned = Quaternion.Euler(0, TownPlan.QuarterTurn, 0); if (Plan.Nodes.TryGetValue(r[2], out var far) && Table.Number(p[5]) > 0) at = new V(far.E, 0, far.N) + turned * new V(x, 0, z);
                float turn = TownPlan.QuarterTurn + (z > 0 ? 180 : 0); if (r[1] == "bed" || r[1] == "loom") turn = TownPlan.QuarterTurn; if (r[1] == "chair") { var d = turned * new V(-x, 0, -z); turn = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } Put("thing:" + r[1], at.x, at.z, turn);
            }
            float M(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture); foreach (var row in File.ReadAllLines(data + "/walls.csv").Skip(1).Select(l => l.Split(','))) Put(row[0], M(row[1]), M(row[2]), M(row[3]), row[0] == "WallRun" || row[0] == "WallStair" ? M(row[4]) : 1);
            var gate = Plan.Nodes["gate"]; Put("OldGate", gate.E, gate.N, 25.283f + 180); Put("Wharf", TownPlan.East(31, -14), TownPlan.North(31, -14), 115.283f); var q = Plan.Nodes["quarry"]; Put("QuarryRock", q.E, q.N, 60);
            bool Country(TownPlan.Link l) { bool Out(string id) => id.StartsWith("south") || id.StartsWith("west") || id.StartsWith("north") || id.StartsWith("east") || id.StartsWith("river") && id != "riverbank" || id == "quarry" || id == "pasture" || id == "postern"; return Out(l.A.Id) || Out(l.B.Id); } bool Doorway(float e, float n) => Plan.Sites.Values.Any(s => s.Role != "bench" && s.Role != "well" && TownPlan.Gap(e, n, s.Door.E, s.Door.N) < 1.25f);
            var posts = new List<Vector2>(); int k = 0; foreach (var l in Plan.Links.Where(l => l.Width >= 4 && !Country(l))) for (float t = 5; t < l.Length - 3; t += 3)
            {
                float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length, apart = l.Width >= 7 ? 21 : 27; int side = k % 2 == 0 ? 1 : -1; bool put = false; for (int turn = 0; turn < 2 && !put; turn++, side = -side)
                { float off = l.Width / 2 + .12f, e = l.A.E + de * t + dn * side * off, n = l.A.N + dn * t - de * side * off; if (posts.Any(p => Far(p, e, n) < apart * apart)) break; if (!Free(e, n, .2f, false) || !OffStreet(e, n, -.02f) || l.A.Id == "bridgeW" || Doorway(e, n)) continue; posts.Add(new Vector2(e, n)); k++; Put("LampPost", e, n, Mathf.Atan2(-dn * side, de * side) * Mathf.Rad2Deg); put = true; }
            }
            var stood = new List<Vector2>(); int c = 0; foreach (var s in Plan.Sites.Values.Where(s => s.Role != "home" && s.Role != "bench" && s.Role != "well" && s.Hx > 3))
            {
                string[] things = s.Role == "store" || s.Role == "smith" || s.Role == "weaver" ? new[] { "Cart", "Crates" } : s.Role == "tavern" || s.Role == "cook" || s.Role == "gate" || s.Id == "market" ? new[] { "Crates" } : new string[0]; foreach (var thing in things)
                {
                    float r = thing == "Cart" ? 1.5f : .8f; bool done = false; foreach (float far in new[] { 1.6f, 2.6f }) foreach (int side in new[] { 1, -1 }) foreach (bool beside in new[] { false, true })
                    { if (done) continue; var at = beside ? s.At(side * (s.Hx + far), s.Hz - 2) : s.At(side * (s.Hx - 1.4f), s.Hz + far); if (!Free(at.E, at.N, r, false) || !OffStreet(at.E, at.N, r * .7f) || Doorway(at.E, at.N) || posts.Any(p => Far(p, at.E, at.N) < 4) || stood.Any(p => Far(p, at.E, at.N) < 8)) continue; done = true; stood.Add(new Vector2(at.E, at.N)); Put(thing, at.E, at.N, s.Turn + (beside ? 0 : 90) + c++ % 3 * 7 - 7); }
                }
            }
#if !OLD
            { var kept = posts.Select(p => new[] { p.x, p.y, .35f }).Concat(stood.Select(p => new[] { p.x, p.y, 1.9f })).ToList(); foreach (var h in Aldermere.Town.Editing.Models.Alleys.Places(Plan, kept)) Put(h.Model, h.E, h.N, h.Turn); }
#endif
        }
        public void Save(string file)
        {
            var used = new List<float[]>(); foreach (var s in Plan.Sites.Values) { if (TownPlan.Rooms.TryGetValue(s.Model, out var rooms)) foreach (var kind in rooms.Values) foreach (var p in kind) { var at = s.At(p.X, p.Z); used.Add(new[] { at.E, at.N }); } if (s.Id.StartsWith("place:") || s.Id.StartsWith("home:")) used.Add(new[] { s.E, s.N }); } Map.Fill(60, used); Map.Save(file);
        }
    }
    public static void Go(string game, string only)
    {
        string town = Path.Combine(game, "Assets/StreamingAssets/Town"), estate = Path.Combine(game, "Assets/StreamingAssets/Estate"), walk = Path.Combine(estate, "walk"); Console.WriteLine(TownModels.WriteStations(town) + " places for people in rooms"); var city = TownPlan.Load(town, false); var kinds = Table.Rows(estate, "areas").ToDictionary(r => r[0], r => r[4]);
        if (only == "" || only == "C01")
        {
            var b = new Baker { Plan = city }; b.City(town); var around = TownPlan.Load(town); var own = new HashSet<string>(Table.Rows(estate, "city").Select(r => r[1])); b.Plan = around; foreach (var s in around.Sites.Values) if (own.Contains(s.Id)) b.Site(s); b.Plan = city; b.Save(Path.Combine(walk, "C01.bytes")); Console.WriteLine("C01 " + b.Map.Tiles + " tiles");
        }
        if (only != "C01") { int n = 0; Parallel.ForEach(TownPlan.LoadEstate(estate).Where(p => p.Key != "C01" && p.Key.StartsWith(only)), new ParallelOptions { MaxDegreeOfParallelism = 3 }, p => { var b = new Baker { Plan = p.Value }; foreach (var s in p.Value.Sites.Values) b.Site(s); b.Lights(kinds[p.Key]); b.Signs(); b.Save(Path.Combine(walk, p.Key + ".bytes")); System.Threading.Interlocked.Increment(ref n); }); Console.WriteLine(n + " places"); }
        if (absent.Count > 0) Console.WriteLine("NO MODEL " + string.Join(" ", absent));
    }
    /// Beside which buildings two maps of one place differ.
    public static void Where(string game, string area, string a, string b)
    {
        string town = Path.Combine(game, "Assets/StreamingAssets/Town"); var city = TownPlan.Load(town, area == "C01"); var plan = area == "C01" ? city : TownPlan.LoadEstate(Path.Combine(game, "Assets/StreamingAssets/Estate"))[area]; var x = WalkMap.Load(a); var y = WalkMap.Load(b); var n = new Dictionary<string, int>();
        for (int i = -4000; i < 4000; i++) for (int j = -4000; j < 4000; j++) { float e = (i + .5f) * .25f, m = (j + .5f) * .25f; bool p = x.Solid(e, m), q = y.Solid(e, m); if (p == q) continue; var s = plan.Sites.Values.OrderBy(t => TownPlan.Gap(t.E, t.N, e, m) - Math.Max(t.Hx, t.Hz)).First(); string k = (p ? "only first " : "only second ") + s.Model + " " + s.Id; n[k] = n.TryGetValue(k, out int c) ? c + 1 : 1; }
        foreach (var k in n.OrderByDescending(k => k.Value).Take(40)) Console.WriteLine(k.Value + " " + k.Key);
    }
    /// How far two sets of maps differ, in squares.
    public static void Compare(string a, string b) { foreach (var f in Directory.GetFiles(a, "*.bytes").OrderBy(x => x)) { var x = WalkMap.Load(f); var y = WalkMap.Load(Path.Combine(b, Path.GetFileName(f))); int both = 0, one = 0, two = 0; for (int i = -4000; i < 4000; i++) for (int j = -4000; j < 4000; j++) { float e = (i + .5f) * .25f, n = (j + .5f) * .25f; bool p = x.Solid(e, n), q = y.Solid(e, n); if (p && q) both++; else if (p) one++; else if (q) two++; } Console.WriteLine($"{Path.GetFileNameWithoutExtension(f)} same {both} only first {one} only second {two}"); } }
}
