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
    static PersonRig Body()
    {
        var man = new GameObject("man"); var rig = man.AddComponent<PersonRig>(); var pose = new GameObject("Pose").transform; pose.SetParent(man.transform, false); rig.Height = 1.76f; rig.Stiff = true;
        Transform Part(Vector3 at, Transform on, Action<Kit> draw) { var g = new GameObject("part", typeof(MeshFilter), typeof(MeshRenderer)); var t = g.transform; t.SetParent(on, false); t.localPosition = at; var k = new Kit(); draw(k); g.GetComponent<MeshFilter>().sharedMesh = k.Bake("x"); return t; }
        Vector3 waist = new Vector3(0, .9f, 0), neck = new Vector3(0, 1.37f, 0), shoulder = new Vector3(.2f, 1.24f, 0), elbow = new Vector3(.265f, 1.03f, 0), hip = new Vector3(.105f, .9f, 0), knee = new Vector3(.105f, .47f, 0); Vector3 L(Vector3 v) => new Vector3(-v.x, v.y, v.z);
        rig.body = Part(waist, pose, k => { k.Box(0, .2f, 0, .36f, .46f, .22f, Kit.Teal); k.Box(0, .42f, 0, .1f, .1f, .1f, Kit.Cream); }); rig.head = Part(neck - waist, rig.body, k => k.Ball(0, .13f, 0, .22f, .26f, .23f, Kit.Cream)); Transform Arm(Vector3 s, Vector3 e, out Transform fore) { var arm = Part(s - waist, rig.body, k => k.Beam(Vector3.zero, e - s, .1f, Kit.Teal)); fore = Part(e - s, arm, k => { k.Beam(Vector3.zero, new Vector3(0, -.24f, 0), .085f, Kit.Cream); k.Ball(0, -.27f, .02f, .1f, .1f, .1f, Kit.Rust); }); return arm; }
        rig.armL = Arm(L(shoulder), L(elbow), out rig.foreL); rig.armR = Arm(shoulder, elbow, out rig.foreR); Transform Leg(Vector3 h, Vector3 kn, out Transform shin) { var leg = Part(h, pose, k => k.Beam(Vector3.zero, kn - h, .14f, Kit.Navy)); shin = Part(kn - h, leg, k => { k.Beam(Vector3.zero, new Vector3(0, -.42f, 0), .12f, Kit.Navy); k.Box(0, -.44f, .05f, .11f, .06f, .24f, Kit.Brown); }); return leg; }
        rig.legL = Leg(L(hip), L(knee), out rig.shinL); rig.legR = Leg(hip, knee, out rig.shinR); return rig;
    }
    static void Put(Scene s, GameObject g, Vector3 at, float turn)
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
