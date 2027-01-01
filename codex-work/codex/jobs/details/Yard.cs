using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Land;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

/// What already stands on the ground in front of every house of the estate, so that a woodpile finds a dry place at the wall that is really free.
static class Yard
{
    public static List<TownPlan> Plans(string game)
    {
        var data = System.IO.Path.Combine(game, "Assets", "StreamingAssets"); var all = TownPlan.LoadEstate(System.IO.Path.Combine(data, "Estate")); all[LandSession.City] = TownPlan.Load(System.IO.Path.Combine(data, "Town")); return all.Values.ToList();
    }
    public static float Foot = .02f; // how far the plinth may stick out
    /// Every stretch of the front between x and x+wide that is free up to this depth and height, as free places for its middle.
    public static bool[] Taken(Kit k, float hx, float hz, float deep, float high)
    {
        var m = k.Bake("x"); int n = (int)(hx * 40) + 1; var taken = new bool[n]; foreach (var t in m.T.Values) for (int i = 0; i < t.Count; i += 3)
        {
            Vector3 a = m.V[t[i]], b = m.V[t[i + 1]], c = m.V[t[i + 2]]; var lo = Vector3.Min(a, Vector3.Min(b, c)); var hi = Vector3.Max(a, Vector3.Max(b, c)); if (hi.z < hz + Foot || lo.z > hz + deep || lo.y > high || hi.y < .07f) continue;
            for (int x = Mathf.Max(0, (int)((lo.x + hx) * 20)); x <= Mathf.Min(n - 1, (int)((hi.x + hx) * 20)); x++) taken[x] = true;
        }
        return taken;
    }
    public static void Go(string game)
    {
        foreach (var style in new[] { "RowA3", "RowE3", "HouseA1", "Cottage1", "StoneCottage1" }) foreach (float foot in new[] { .04f, .08f, .12f, .16f, .2f, .25f }) { Foot = foot; var z = House.Sizes[House.Kind(style)]; var s = new TownPlan.Site { Id = "house:x", Model = style, Hx = z[0] / 100f, Hz = z[1] / 100f }; Console.WriteLine($"{style} {foot:0.00} " + new string(Taken(HouseMaker.House(s, style, 2, 1), s.Hx, s.Hz, .46f, 1.1f).Select(t => t ? '#' : '.').ToArray()) + $" door {s.DoorX:0.00}"); }
        foreach (var kind in House.Sizes.Keys) for (int d = 1; d <= 6; d += 5) { string style = kind + d; var z = House.Sizes[kind]; var s = new TownPlan.Site { Id = "house:x", Model = style, Hx = z[0] / 100f, Hz = z[1] / 100f }; var m = HouseMaker.House(s, style, 2, 1).Bake("x"); float top = 0, far = 0, a = 9, b = -9; foreach (var t in m.T.Values) for (int i = 0; i < t.Count; i += 3) { var v = new[] { m.V[t[i]], m.V[t[i + 1]], m.V[t[i + 2]] }; if (v.Max(p => p.y) > .32f || v.Max(p => p.z) < s.Hz + .24f) continue; foreach (var p in v) { top = Mathf.Max(top, p.y); far = Mathf.Max(far, p.z - s.Hz); a = Mathf.Min(a, p.x - s.DoorX); b = Mathf.Max(b, p.x - s.DoorX); } } Console.WriteLine($"{style}: step {top:0.00} high, {far:0.00} deep, {a:0.00} to {b:0.00}"); }
        int houses = 0, none = 0; var by = new Dictionary<string, int[]>(); foreach (var plan in Plans(game)) foreach (var s in plan.Sites.Values.Where(s => s.Role == "home" && HouseMaker.Known(s.Model)))
        {
            if (!by.TryGetValue(s.Model, out var tell)) by[s.Model] = tell = new int[6]; if (tell[0] >= 12) continue; houses++; tell[0]++; var taken = Taken(HouseMaker.House(s, s.Model, 2, 1), s.Hx, s.Hz, .46f, 1.1f); float best = 0, at = 0; foreach (int side in new[] { -1, 1 })
            {
                int run = 0; for (int i = 0; i < taken.Length; i++) { float x = -s.Hx + i * .05f; bool ok = x * side > .1f && Math.Abs(x - s.DoorX) > .85f && !taken[i]; run = ok ? run + 1 : 0; if (run * .05f > best) { best = run * .05f; at = x - best / 2; } }
            }
            if (best < 1.05f) none++; tell[1] = Math.Min(tell[1] == 0 ? 999 : tell[1], (int)(best * 100)); tell[2] = Math.Max(tell[2], (int)(best * 100)); tell[3] += best < 1.05f ? 1 : 0;
        }
        foreach (var b in by.OrderBy(b => b.Key, StringComparer.Ordinal)) Console.WriteLine($"{b.Key}: {b.Value[0]} looked at, widest free stretch {b.Value[1]} to {b.Value[2]} cm, too little {b.Value[3]}"); Console.WriteLine($"{houses} houses, {none} without a metre");
    }
}

static class YardPicture
{
    internal static PersonRig Body()
    {
        var man = new GameObject("man"); var rig = man.AddComponent<PersonRig>(); var pose = new GameObject("Pose").transform; pose.SetParent(man.transform, false); rig.Height = 1.76f; rig.Stiff = true;
        Transform Part(Vector3 at, Transform on, Action<Kit> draw) { var g = new GameObject("part", typeof(MeshFilter), typeof(MeshRenderer)); var t = g.transform; t.SetParent(on, false); t.localPosition = at; var k = new Kit(); draw(k); g.GetComponent<MeshFilter>().sharedMesh = k.Bake("x"); return t; }
        Vector3 waist = new Vector3(0, .9f, 0), neck = new Vector3(0, 1.37f, 0), shoulder = new Vector3(.2f, 1.24f, 0), elbow = new Vector3(.265f, 1.03f, 0), hip = new Vector3(.105f, .9f, 0), knee = new Vector3(.105f, .47f, 0); Vector3 L(Vector3 v) => new Vector3(-v.x, v.y, v.z);
        rig.body = Part(waist, pose, k => { k.Box(0, .2f, 0, .36f, .46f, .22f, Kit.Teal); k.Box(0, .42f, 0, .1f, .1f, .1f, Kit.Cream); }); rig.head = Part(neck - waist, rig.body, k => k.Ball(0, .13f, 0, .22f, .26f, .23f, Kit.Cream)); Transform Arm(Vector3 s, Vector3 e, out Transform fore) { var arm = Part(s - waist, rig.body, k => k.Beam(Vector3.zero, e - s, .1f, Kit.Teal)); fore = Part(e - s, arm, k => { k.Beam(Vector3.zero, new Vector3(0, -.24f, 0), .085f, Kit.Cream); k.Ball(0, -.27f, .02f, .1f, .1f, .1f, Kit.Rust); }); return arm; }
        rig.armL = Arm(L(shoulder), L(elbow), out rig.foreL); rig.armR = Arm(shoulder, elbow, out rig.foreR); Transform Leg(Vector3 h, Vector3 kn, out Transform shin) { var leg = Part(h, pose, k => k.Beam(Vector3.zero, kn - h, .14f, Kit.Navy)); shin = Part(kn - h, leg, k => { k.Beam(Vector3.zero, new Vector3(0, -.42f, 0), .12f, Kit.Navy); k.Box(0, -.44f, .05f, .11f, .06f, .24f, Kit.Brown); }); return leg; }
        rig.legL = Leg(L(hip), L(knee), out rig.shinL); rig.legR = Leg(hip, knee, out rig.shinR); return rig;
    }
    internal static void Put(Scene s, GameObject g, Vector3 at, float turn)
    {
        g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, turn, 0); foreach (var f in g.GetComponentsInChildren<MeshFilter>()) { if (!f.gameObject.activeSelf || f.sharedMesh == null) continue; var m = f.sharedMesh; foreach (var t in m.T.Values) for (int i = 0; i < t.Count; i += 3) { var p = new[] { m.V[t[i]], m.V[t[i + 1]], m.V[t[i + 2]] }.Select(x => f.transform.TransformPoint(x)).ToArray(); var u = m.U[t[i]]; var n = Vector3.Cross(p[1] - p[0], p[2] - p[0]); if (n.sqrMagnitude < 1e-16f) continue; foreach (var x in p) s.P.Add(x); s.N.Add(n.normalized); s.C.Add(Scene.Colour((int)(u.x * 8) + 10 * (int)((1 - u.y) * 8))); } }
    }
    public static void Go(string file, string style, int level, int dirt, float eye, bool people)
    {
        EstateArt.Get ??= new EstateArt { paint = new Material() }; var z = House.Sizes[House.Kind(style)]; var site = new TownPlan.Site { Id = "house:x", Model = style, Hx = z[0] / 100f, Hz = z[1] / 100f }; site.WoodSide = Frontage.Best(site); var s = new Scene(); Program.Put(s, HouseMaker.House(site, style, 2, 1), Vector3.zero, 0, 1); s.Quad(new Vector3(-20, 0, -20), new Vector3(-20, 0, 20), new Vector3(20, 0, 20), new Vector3(20, 0, -20), 0x9a968c);
        float wood = Frontage.Wood(site), block = Frontage.Block(site); void Piece(int i, float x, float ahead, float turn = 0) => Program.Put(s, Yardwork.Shape(i), new Vector3(x, .002f, site.Hz + ahead), turn, 1); Piece(level, wood, .38f); Piece(Yardwork.Block, block, .4f); Piece(Yardwork.Loose, block - Math.Sign(wood) * .1f, .85f); if (!people) { Piece(Yardwork.Axe, block, .4f); Piece(Yardwork.Log, block + .1f, 1.1f, 30); } if (dirt > 0) Piece(Yardwork.Dirt + (dirt - 1) * 4 + 1, site.DoorX, .85f); if (dirt > 0) using (var _ = (IDisposable)null) { var k = new Kit(); using (k.In(Matrix4x4.TRS(new Vector3(site.DoorX, .1f, site.Hz + .38f), Quaternion.identity, new Vector3(.85f, 1, .42f)))) Yardwork.Shape(Yardwork.Dirt + (dirt - 1) * 4 + 2).CopyTo(k, Vector3.zero, 0); Program.Put(s, k, Vector3.zero, 0, 1); }
        if (people) for (int i = 0; i < 3; i++) { var rig = Body(); rig.Take(Hold.Axe); rig.Pose(Act.Chop, 0, false, false, new[] { 1.9f, .5f, 8.3f }[i]); Put(s, rig.gameObject, new Vector3(block - Math.Sign(wood) * i * 1.5f, 0, site.Hz + 1.12f), i == 0 ? 180 : 250); }
        if (people) { var rig = Body(); rig.Take(Hold.Log); rig.Pose(Act.Idle, .02f, false, false, .02f); Put(s, rig.gameObject, new Vector3(wood, 0, site.Hz + 1.6f), 20); } if (people) { var rig = Body(); rig.Take(Hold.Firewood); rig.Pose(Act.Idle, .02f, false, false, .02f); Put(s, rig.gameObject, new Vector3(block - Math.Sign(wood) * 1.2f, 0, site.Hz + 1.8f), 160); }
        s.Shadows(); Scene.Png(file, s.Render(new Vector3(wood * .5f + eye, 1.7f, site.Hz + 4.4f), new Vector3(wood * .6f, .55f, site.Hz + .5f), 40, 1100, 720), 1100, 720);
    }
}

/// Rubbish in the back alleys: does any of it block a door or a way? The whole town walks one day, first without it and then with it.
static class Alley
{
    public static void Go(string game)
    {
        string data = System.IO.Path.Combine(game, "Assets", "StreamingAssets", "Town"); TownPlan Load() { var p = TownPlan.Load(data); if (!p.Measured) p.Measure(); return p; }
        var clock = System.Diagnostics.Stopwatch.StartNew(); var plan = Load(); var loose = Aldermere.Town.Editing.Models.Alleys.Places(plan, new List<float[]>()); var near = loose.Where(h => Spots(h).Any(q => plan.Walk.Solid(q.E, q.N))).ToList(); Console.WriteLine($"{loose.Count} places, {near.Count} of them where a lamp, a cart or something like it may stand: " + string.Join("; ", near.Take(30).Select(h => $"{h.Wall.Id} {h.Wall.Model} {h.E:0},{h.N:0}"))); var heaps = Aldermere.Town.Editing.Models.Alleys.Places(plan, new List<float[]>(), plan.Walk); Console.WriteLine($"{heaps.Count} places in {clock.ElapsedMilliseconds} ms: " + string.Join(", ", heaps.GroupBy(h => h.Model).OrderBy(g => g.Key).Select(g => g.Key + " " + g.Count())));
        int walls = heaps.Count(h => Spots(h).Any(q => plan.Walk.Solid(q.E, q.N))); Console.WriteLine($"{walls} touch something that is solid already"); foreach (var h in heaps.Where(h => Spots(h).Any(q => plan.Walk.Solid(q.E, q.N))).Take(8)) Console.WriteLine($"  {h.Model} at {h.E:0.0},{h.N:0.0} behind {h.Wall.Id}");
        var r = new Region(); r.Init(data, 1459); var before = Walk(plan, r, null); var second = Load(); foreach (var h in heaps.Where(h => !h.Flat)) second.Walk.Box(h.E, h.N, h.Turn, h.Hx, h.Hz); var r2 = new Region(); r2.Init(data, 1459); var after = Walk(second, r2, heaps.Where(h => !h.Flat).ToList());
        Console.WriteLine($"ways that could not be walked: {before.Lost} before, {after.Lost} after; people on foot who touch a heap: {after.Hit}; metres walked {before.Far:0} and {after.Far:0}"); bool ok = after.Lost <= before.Lost && after.Hit == 0 && walls == 0; Console.WriteLine(ok ? "ok  rubbish blocks nobody" : "BAD"); if (!ok) Environment.ExitCode = 1;
    }
    static IEnumerable<(float E, float N)> Spots(Aldermere.Town.Editing.Models.Alleys.Heap h) { float fe = Mathf.Sin(h.Turn * Mathf.Deg2Rad), fn = Mathf.Cos(h.Turn * Mathf.Deg2Rad); foreach (float x in new[] { -.9f, -.45f, 0, .45f, .9f }) foreach (float z in new[] { -.4f, .9f }) yield return (h.E + fn * x * h.Hx + fe * z * h.Hz, h.N - fe * x * h.Hx + fn * z * h.Hz); }
    static (int Lost, int Hit, double Far) Walk(TownPlan plan, Region r, List<Aldermere.Town.Editing.Models.Alleys.Heap> heaps)
    {
        Routine.Cores = 4; var t = new Routine(plan, r); while (!t.PlanAll(1)) System.Threading.Thread.Sleep(1); int hit = 0; double far = 0; var grid = new Dictionary<(int, int), List<Aldermere.Town.Editing.Models.Alleys.Heap>>(); if (heaps != null) foreach (var h in heaps) for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) { var k = ((int)Math.Floor(h.E / 4) + a, (int)Math.Floor(h.N / 4) + b); if (!grid.TryGetValue(k, out var l)) grid[k] = l = new List<Aldermere.Town.Editing.Models.Alleys.Heap>(); l.Add(h); }
        foreach (var c in t.People) { float e = 0, n = 0; for (float m = 0; m < 1440; m += .5f) { var s = t.See(c, 1, m); if (m > 0) { double d = TownPlan.Gap(s.E, s.N, e, n); if (d < 60) far += d; } e = s.E; n = s.N; if (s.Indoors || !grid.TryGetValue(((int)Math.Floor(e / 4), (int)Math.Floor(n / 4)), out var l)) continue; foreach (var h in l) { float de = e - h.E, dn = n - h.N, fe = Mathf.Sin(h.Turn * Mathf.Deg2Rad), fn = Mathf.Cos(h.Turn * Mathf.Deg2Rad); if (Math.Abs(de * fn - dn * fe) < h.Hx && Math.Abs(de * fe + dn * fn) < h.Hz) { hit++; if (hit % 40 == 1) Console.WriteLine($"  {c.Id} {s.Doing} in {h.Model} behind {h.Wall.Id}"); } } } }
        return (t.Streets.Unreachable, hit, far);
    }
}

static class AlleyPicture
{
    public static void Go(string file, float x, float y, float z, float ax, float ay, float az)
    {
        var s = new Scene(); s.Quad(new Vector3(-20, 0, -20), new Vector3(-20, 0, 20), new Vector3(20, 0, 20), new Vector3(20, 0, -20), 0x9a968c); foreach (var (style, px, turn) in new[] { ("RowA3", -5.6f, 90f), ("RowB5", 6.0f, -90f) }) for (int i = 0; i < 2; i++) { var size = House.Sizes[House.Kind(style)]; var site = new TownPlan.Site { Id = "house:" + i + style, Model = style, Hx = size[0] / 100f, Hz = size[1] / 100f }; Program.Put(s, HouseMaker.House(site, style, 2, 1), new Vector3(px + (px < 0 ? -1.8f : 1.8f), 0, (i - .5f) * 2 * site.Hx), px < 0 ? -90 : 90, 1); }
        float l = -2.9f, r = 2.8f; void P(string m, float a, float b, float t) => Program.Put(s, TownModels.All[m]().Kit, new Vector3(a, 0, b), t, 1); P("AlleyHeap", l + .5f, 2.6f, 90); P("AlleyCrates", l + .55f, .2f, 90); P("AlleyPlanks", r - .45f, 1.2f, -90); P("AlleyBarrel", r - .55f, 3.9f, -90); P("AlleyPots", l + .45f, 4.6f, 90); P("AlleyStones", r - .5f, -1.6f, -90); P("AlleyDirtA", l + .55f, -2, 90); P("AlleyDirtC", r - .4f, 6, -90); P("AlleyDirtB", l + .45f, 6.3f, 90);
        s.Shadows(); Scene.Png(file, s.Render(new Vector3(x, y, z), new Vector3(ax, ay, az), 58, 1100, 760), 1100, 760);
    }
}

/// The cells under the castle with people in them, exactly where the rules put them. prison out.png minute eyeX eyeY eyeZ atX atY atZ fov
static class PrisonPicture
{
    public static void Go(string file, float minute, float[] f)
    {
        EstateArt.Get ??= new EstateArt { paint = new Material() }; var castle = new TownPlan.Site { Id = "manor", Model = "Castle" }; var s = new Scene { Dark = true }; Program.Put(s, TownModels.All["Castle"]().Kit, Vector3.zero, 0, 1); var gate = new Kit(); Cellgate.Shape(gate);
        for (int cell = 1; cell <= Gaol.Cells; cell++)
        {
            Gaol.Door(cell, out float x, out float z, out float turn); bool kept = cell % 3 != 0; float d = turn == 0 ? 1 : -1; var k = new Kit(); gate.CopyTo(k, Vector3.zero, 0); Program.Put(s, k, new Vector3(x + d * Cellgate.Hinge, Gaol.Floor, z + d * Cellgate.Ahead), turn - (kept ? 0 : Cellgate.Open), 1); if (!kept) continue;
            var stop = new Routine.Stop { Spot = Gaol.Head(castle, cell), From = 0, To = 1440 }; var look = new Routine.Sight { Site = castle }; Gaol.Sight(stop, "C01-" + cell, minute, ref look); var rig = YardPicture.Body(); rig.Pose(look.Act, 0, look.Lying, look.Seated, .02f); YardPicture.Put(s, rig.gameObject, new Vector3(look.E, look.Above, look.N), (float)(Math.Atan2(look.FaceE, look.FaceN) * 180 / Math.PI) + (look.Lying ? 180 : 0));
        }
        s.Shadows(); Scene.Png(file, s.Render(new Vector3(f[0], f[1], f[2]), new Vector3(f[3], f[4], f[5]), f[6], 1000, 700), 1000, 700);
    }
}
