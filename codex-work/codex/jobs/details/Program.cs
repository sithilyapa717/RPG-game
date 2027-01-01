using System; using System.Collections.Generic; using System.Linq; using UnityEngine; using Aldermere.Land; using Aldermere.Town; using Aldermere.Town.Editing; using V = UnityEngine.Vector3;
// Draws and checks the small things of Aldermere: fires, floors, rooms. The models are the game's own, nothing is copied.
static class Program
{
    static readonly System.Globalization.CultureInfo plain = System.Globalization.CultureInfo.InvariantCulture;
    static void Main(string[] a)
    {
        System.Threading.Thread.CurrentThread.CurrentCulture = plain; switch (a[0]) { case "walk": WalkBake.Go(a[1], a.Length > 2 ? a[2] : ""); break; case "walkwhere": WalkBake.Where(a[1], a[2], a[3], a[4]); break; case "walkdiff": WalkBake.Compare(a[1], a[2]); break; case "yard": Yard.Go(a[1]); break; case "prison": PrisonPicture.Go(a[1], float.Parse(a[2], plain), a.Skip(3).Select(x => float.Parse(x, plain)).ToArray()); break; case "alleys": Alley.Go(a[1]); break; case "alley": { var q = a.Skip(2).Select(x => float.Parse(x, plain)).ToArray(); AlleyPicture.Go(a[1], q[0], q[1], q[2], q[3], q[4], q[5]); break; } case "wood": YardPicture.Go(a[1], a[2], int.Parse(a[3]), int.Parse(a[4]), float.Parse(a[5]), a.Length > 6); break; case "family": Family(a[1]); break; case "fires": Checks(); break; case "floors": Floors(); break; case "check": case "sheet": Environment.ExitCode = (int)typeof(Workshop).GetMethod("Main", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static).Invoke(null, new object[] { a[0] == "check" ? a : a.Skip(1).ToArray() }); break; case "look": Look(a); break; case "box": { var k = Get(a[1]); var m = k.Bake("x"); var t = m.T[m.subMeshCount - 1]; V lo = m.V[t[0]], hi = lo; foreach (int i in t) { lo = V.Min(lo, m.V[i]); hi = V.Max(hi, m.V[i]); } Console.WriteLine($"{lo.x} {lo.y} {lo.z} to {hi.x} {hi.y} {hi.z}"); break; } }
    }
    /// The model as it looks at one moment. Fire shines by itself.
    public static void Put(Scene s, Kit k, V at, float turn, float time, float clip = 1e9f) => Put(s, k.Bake("x"), k.Burns, k.Shines, at, turn, time, clip);
    static void Put(Scene s, Mesh m, bool burns, bool shines, V at, float turn, float time, float clip)
    {
        var q = Quaternion.Euler(0, turn, 0); int last = m.subMeshCount - 1; foreach (var part in m.T) { bool fire = burns && part.Key == last, lit = fire || shines && part.Key == 1; var t = part.Value; for (int i = 0; i < t.Count; i += 3)
        {
            var p = new V[3]; for (int e = 0; e < 3; e++) { int j = t[i + e]; p[e] = fire ? Fires.Moved(m.V[j], m.From[j], m.How[j], time) : m.V[j]; } if (p.Any(x => x.y > clip) && !fire && p.Min(x => x.y) > clip - .01f) continue; if (p.Max(x => x.y) > clip) continue; var n = V.Cross(p[1] - p[0], p[2] - p[0]); if (n.sqrMagnitude < 1e-16f) continue; var u = m.U[t[i]]; int rgb = Scene.Colour((int)(u.x * 8) + 10 * (int)((1 - u.y) * 8)); bool smoke = fire && Math.Abs(m.How[t[i]].w - 2) < .1f; foreach (var x in p) s.P.Add(at + q * x); s.N.Add(q * n.normalized); s.C.Add(rgb | (lit && !smoke ? 1 << 24 : 0));
        } }
    }
    static void Family(string file)
    {
        const int w = 420, h = 420; var what = new (string, Action<Kit>, V, V, float)[]
        {
            ("hearth", k => { k.Box(0, .6f, -.42f, 1.5f, 1.2f, .1f, Kit.Brick); foreach (int s in new[] { -1, 1 }) k.Box(s * .74f, .6f, -.1f, .16f, 1.2f, .6f, Kit.StoneDark); k.Box(0, 1.28f, -.1f, 1.7f, .18f, .7f, Kit.Stone); k.Box(0, -.03f, 0, 1.9f, .06f, 1, Kit.Stone); Fires.Hearth(k, 0, 0, -.08f, 1.2f, .5f, .9f); }, new V(.5f, 1, 2.5f), new V(0, .5f, 0), 38),
            ("forge", k => { k.Box(0, .4f, 0, 1.5f, .8f, 1.1f, Kit.Brick); k.Box(0, .84f, .5f, 1.5f, .12f, .12f, Kit.StoneDark); k.Box(0, .84f, -.5f, 1.5f, .12f, .12f, Kit.StoneDark); Fires.Forge(k, 0, .8f, 0, 1.2f, .8f); }, new V(.9f, 2, 2), new V(0, .95f, 0), 36),
            ("torch", k => { k.Beam(new V(0, -.5f, -.18f), new V(0, 0, 0), .05f, Kit.Wood); k.Box(0, -.3f, -.14f, .12f, .05f, .16f, Kit.Iron); k.Box(0, 0, -.35f, 1.4f, 2, .2f, Kit.Stone); Fires.Torch(k, 0, 0, 0); }, new V(.45f, .35f, 1.3f), new V(0, .15f, 0), 46),
            ("candle", k => { k.Tube(0, .06f, 0, .025f, .12f, Kit.White, 8); k.Tube(0, .005f, 0, .07f, .01f, Kit.Brass, 10); Fires.Candle(k, 0, .12f, 0); }, new V(.1f, .2f, .42f), new V(0, .1f, 0), 36),
            ("campfire", k => { k.Box(0, -.05f, 0, 4, .1f, 4, Kit.Green); Fires.Camp(k, 0, 0, 0); }, new V(1, 1.6f, 2.9f), new V(0, .55f, 0), 38),
        };
        var all = new byte[w * what.Length * h * 3 * 3]; for (int row = 0; row < 3; row++) for (int c = 0; c < what.Length; c++)
        {
            var (name, draw, eye, at, fov) = what[c]; var k = new Kit(); draw(k); var s = new Scene { Dark = true }; Put(s, k, V.zero, 0, 3.1f + row * .23f); s.Shadows(); var px = s.Render(eye, at, fov, w, h); for (int y = 0; y < h; y++) Array.Copy(px, y * w * 3, all, ((row * h + y) * w * what.Length + c * w) * 3, w * 3);
            if (row == 0) { var m = k.Bake(name); Console.WriteLine($"{name}: {m.T.Sum(x => x.Value.Count) / 3} triangles, {(k.Burns ? m.T[m.subMeshCount - 1].Count / 3 : 0)} of them burn"); }
        }
        Scene.Png(file, all, w * what.Length, h * 3);
    }
    /// One model from outside, or from anywhere inside: look name file eyeX eyeY eyeZ atX atY atZ fov [clip] [dark]
    static void Look(string[] a)
    {
        var f = a.Skip(3).Take(7).Select(x => float.Parse(x, plain)).ToArray(); float clip = a.Length > 10 ? float.Parse(a[10], plain) : 1e9f; var s = new Scene { Dark = a.Length > 11 }; var k = Get(a[1]); Put(s, k, V.zero, 0, 2.7f, clip); if (!a[1].StartsWith("home")) { s.Quad(new V(-60, -.02f, -60), new V(-60, -.02f, 60), new V(60, -.02f, 60), new V(60, -.02f, -60), 0x8a8f72); } s.Shadows(); Scene.Png(a[2], s.Render(new V(f[0], f[1], f[2]), new V(f[3], f[4], f[5]), f[6], 1100, 780), 1100, 780);
    }
    static Kit Get(string name)
    {
        if (name.StartsWith("open:")) { var o = name.Split(':'); var z = House.Sizes[House.Kind(o[1])]; var site = new TownPlan.Site { Id = "house:x", Model = o[1], Hx = z[0] / 100f, Hz = z[1] / 100f }; var k = HouseMaker.House(site, o[1], int.Parse(o[2]), 1); for (int i = 0; i < int.Parse(o[2]); i++) Home(o[1], i, 1, int.Parse(o[2]), 4).CopyTo(k, V.zero, 0); return k; }
        if (!name.StartsWith("home")) { Kit.Clear = !HouseMaker.Known(name); try { return TownModels.All[name]().Kit; } finally { Kit.Clear = false; } }
        var q = name.Split(':'); var size = House.Sizes[House.Kind(q[1])]; return Home(q[1], int.Parse(q[2]), int.Parse(q[3]), int.Parse(q[4]), 4);
    }
    static Kit Home(string style, int floor, int side, int storeys, int people)
    {
        var size = House.Sizes[House.Kind(style)]; var f = new FlatPlan(new TownPlan.Site { Id = "house:x", Model = style, Hx = size[0] / 100f, Hz = size[1] / 100f }, "x", floor, floor + people, storeys, side); for (int i = 0; i < people; i++) f.Members.Add(new Citizen { Id = "c" + i, Name = "x", Job = "", Food = 9, Age = new[] { 40, 38, 9, 5, 2 }[i % 5] }); return HouseMaker.Rooms(f, floor);
    }
    /// Every fire of the game at forty moments: does a flame ever go through the masonry or the wood around it? Does anything still burn that is not one of the new fires?
    static void Checks()
    {
        int bad = 0, fires = 0; var all = TownModels.All.Keys.OrderBy(x => x, StringComparer.Ordinal).Where(x => !TownModels.Homes.Contains(x)).ToList(); foreach (var name in all) One(name, Get(name), ref fires, ref bad);
        foreach (var kind in House.Sizes.Keys) foreach (int side in new[] { -1, 1 }) for (int floor = 0; floor < 4; floor++) One("home:" + kind + ":" + floor + ":" + side, Home(kind, floor, side, 4, 5), ref fires, ref bad);
        Console.WriteLine($"{all.Count} models and {House.Sizes.Count * 8} homes looked at, {fires} with a fire, {bad} bad"); if (bad > 0) Environment.ExitCode = 1;
    }
    static void One(string name, Kit k, ref int fires, ref int bad)
    {
        var m = k.Bake("x"); var fire = Kit.Swatch(Kit.Fire); int part = 1; if (k.Shines) { if (m.T[1].Any(i => Same(m.U[i], fire)) && name != "used:anvil") { bad++; Console.WriteLine("OLD FIRE in " + name); } } if (!k.Burns) return; fires++; part = m.subMeshCount - 1; var t = m.T[part];
        var log = new[] { Kit.Bark, Kit.Soot, Kit.Iron, Kit.Sand }.Select(Kit.Swatch).ToList(); var box = new Bounds(m.V[t[0]], V.zero); foreach (int i in t) box.Encapsulate(m.V[i]); box.Expand(.6f); var near = new List<(V, V, V, int)>(); foreach (var p in m.T) if (p.Key != part) for (int i = 0; i < p.Value.Count; i += 3) { V a = m.V[p.Value[i]], b = m.V[p.Value[i + 1]], c = m.V[p.Value[i + 2]]; if (log.Any(u => Same(u, m.U[p.Value[i]]))) continue; var lo = V.Min(a, V.Min(b, c)); var hi = V.Max(a, V.Max(b, c)); if (lo.x > box.max.x || lo.y > box.max.y || lo.z > box.max.z || hi.x < box.min.x || hi.y < box.min.y || hi.z < box.min.z) continue; var w = m.U[p.Value[i]]; near.Add((a, b, c, (int)(w.x * 8) + 10 * (int)((1 - w.y) * 8))); }
        var hit = new Dictionary<int, (int, V)>(); int n = 0; for (int step = 0; step < 40; step++) foreach (int i in t) { if (m.How[i].w > 1.5f) continue; n++; var q = Fires.Moved(m.V[i], m.From[i], m.How[i], step * .271f); var r = new V(m.From[i].x, m.From[i].y, m.From[i].z) + V.up * .012f; if ((q - r).magnitude < .03f) continue; foreach (var w in near) if (Cross(r, q, w.Item1, w.Item2, w.Item3)) { hit[w.Item4] = (hit.TryGetValue(w.Item4, out var o) ? o.Item1 + 1 : 1, q); break; } }
        string cost = $"{t.Count / 3} burning"; if (hit.Count == 0) { if (!name.StartsWith("home")) Console.WriteLine($"ok   {name}, {cost}"); return; } bad++; Console.WriteLine($"BAD  {name}, {cost}: " + string.Join(", ", hit.Select(h => $"colour {h.Key} x{h.Value.Item1} near {h.Value.Item2.x:0.00} {h.Value.Item2.y:0.00} {h.Value.Item2.z:0.00}")) + $" of {n}");
    }
    /// What the boards cost in every building, and what is still one flat piece.
    static void Floors()
    {
        int all = 0, more = 0; foreach (var name in TownModels.Workshop.OrderBy(x => x, StringComparer.Ordinal)) { var m = typeof(TownModels).Assembly.GetTypes().Where(t => t.Namespace == "Aldermere.Town.Editing.Models").SelectMany(t => t.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)).First(x => x.Name == name || TownModels.InCity(x.Name) == name && x.GetParameters().Length == 1); var p = new Aldermere.Town.Editing.Place(); m.Invoke(null, new object[] { p }); int before = Count(p.K), n = p.K.Lay(), after = Count(p.K); all += before; more += after - before; if (n > 0) Console.WriteLine($"{name}: {n} floors, {before} triangles, boards add {after - before}"); }
        Console.WriteLine($"together {all}, boards add {more}"); foreach (var kind in House.Sizes.Keys) { var size = House.Sizes[kind]; var k = HouseMaker.House(new TownPlan.Site { Id = "house:x", Model = kind + "1", Hx = size[0] / 100f, Hz = size[1] / 100f }, kind + "1", 3, 1); Console.WriteLine($"open {kind}1 with 3 storeys: {Count(k)} triangles"); }
    }
    static int Count(Kit k) => k.Bake("x").T.Values.Sum(t => t.Count) / 3;
    static bool Same(Vector2 a, Vector2 b) => Math.Abs(a.x - b.x) + Math.Abs(a.y - b.y) < .01f;
    static bool Cross(V p, V q, V a, V b, V c)
    {
        V d = q - p, e = b - a, f = c - a, h = V.Cross(d, f); float det = V.Dot(e, h); if (Math.Abs(det) < 1e-9f) return false; V s = p - a; float u = V.Dot(s, h) / det; if (u < 0 || u > 1) return false; var g = V.Cross(s, e); float v = V.Dot(d, g) / det; if (v < 0 || u + v > 1) return false; float w = V.Dot(f, g) / det; return w > 0 && w < 1;
    }
}
