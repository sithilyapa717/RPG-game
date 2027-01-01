using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using Plan = Aldermere.Town.TownPlan;

namespace Aldermere.Town.Editing.Models
{
    /// What people throw out at the back: ash and rags, burst barrels, broken crates, shards, loose stones, straw and leaves. Every heap stands with its back (-z) against a wall.
    /// Places() decides where, and keeps every door, street and passage free.
    public static class Alleys
    {
        static float R(int a, int b) { uint h = unchecked((uint)(a * 73856093 ^ b * 19349663)); h ^= h >> 13; h = unchecked(h * 1274126177u); h ^= h >> 16; return (h & 0xffff) / 65536f; }
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Quaternion Q(float x, float y, float z) => Quaternion.Euler(x, y, z);

        // ---------- small bits that lie flat ----------
        static void Litter(Kit k, int seed, int n, float hx, float hz, float low = .006f)
        {
            for (int i = 0; i < n; i++)
            {
                float x = (R(seed, i * 5 + 1) * 2 - 1) * hx, z = (R(seed, i * 5 + 2) * 2 - 1) * hz, turn = R(seed, i * 5 + 3) * 360, s = R(seed, i * 5 + 4); switch ((i + seed) % 6)
                {
                    case 0: k.Box(x, low + .005f, z, .012f, .01f, .1f + s * .1f, Straw, Q(0, turn, 0)); break;
                    case 1: k.Box(x, low + .012f, z, .05f, .005f, .07f, i % 4 == 0 ? Rust : Brown, Q(10, turn, 8)); break;
                    case 2: { float a = .03f + s * .04f; k.Box(x, low + a * .32f, z, a * 1.3f, a, a * 1.1f, i % 2 == 0 ? StoneDark : Stone, Q(14, turn, 10)); break; }
                    case 3: k.Box(x, low + .008f, z, .03f + s * .03f, .014f, .05f, Clay, Q(4, turn, 6)); break;      // a shard
                    case 4: k.Box(x, low + .006f, z, .018f, .012f, .12f + s * .12f, Wood, Q(0, turn, 0)); break;      // a splinter
                    default: k.Box(x, low + .008f, z, .09f + s * .07f, .012f, .06f + s * .05f, Sand, Q(3, turn, 2)); break;
                }
            }
        }
        // Trodden dirt: a few flat, uneven patches one over the other.
        static void Dirt(Kit k, int seed, int n, float hx, float hz)
        {
            for (int i = 0; i < n; i++) k.Tube((R(seed, 90 + i) * 2 - 1) * hx * .6f, .0025f + i * .0013f, (R(seed, 110 + i) * 2 - 1) * hz * .55f, .2f + R(seed, 130 + i) * .3f * Mathf.Min(1, hz * 2), .005f, i % 3 == 0 ? Stone : i % 3 == 1 ? StoneLight : Timber, 9);
        }

        public static void AlleyHeap(Place p)
        {
            p.Size(.8f, .45f); var k = p.K; Dirt(k, 3, 3, .8f, .45f); k.Ball(0, .02f, -.1f, 1.15f, .5f, .62f, StoneDark, 9, 5); k.Ball(-.3f, .02f, .02f, .62f, .3f, .5f, Soot, 8, 4); k.Ball(.36f, .02f, -.04f, .6f, .36f, .5f, Timber, 8, 4); // kitchen ash and sweepings
            k.Box(.2f, .22f, .06f, .3f, .04f, .22f, Plum, Q(28, 30, 8)); k.Box(-.16f, .2f, .1f, .26f, .035f, .2f, Cream, Q(24, -20, -6)); k.Box(.02f, .25f, -.12f, .05f, .05f, .5f, Plank, Q(-22, 50, 0)); k.Tube(-.42f, .17f, .12f, .09f, .15f, Clay, 8, .12f, Q(64, 20, 0)); k.Box(.46f, .2f, .12f, .16f, .012f, .1f, Clay, Q(30, 10, 20));
            Litter(k, 4, 26, .76f, .42f); k.Solid(0, .16f, -.08f, 1.1f, .32f, .58f);
        }
        public static void AlleyCrates(Place p)
        {
            p.Size(.9f, .5f); var k = p.K; Dirt(k, 8, 3, .8f, .45f); using (k.In(V(-.4f, 0, -.12f), 8)) { k.Crate(0, 0, 0, .58f); k.Solid(0, .29f, 0, .6f, .58f, .6f); }
            // The other one lost its front and its lid.
            using (k.In(V(.36f, 0, -.1f), -14)) { k.Box(0, .03f, 0, .54f, .05f, .54f, Oak); k.Box(0, .27f, -.25f, .54f, .5f, .04f, Plank); foreach (int s in new[] { -1, 1 }) for (int i = 0; i < 3; i++) if (s < 0 || i < 2) k.Box(s * .25f, .12f + i * .165f, 0, .04f, .14f, .52f, i % 2 == 0 ? Plank : Kit.Light, Q(s > 0 && i == 1 ? 14 : 0, 0, 0)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Box(a * .25f, b > 0 ? .2f : .27f, b * .25f, .07f, b > 0 ? .4f : .54f, .07f, Wood); for (int i = 0; i < 14; i++) k.Box((R(12, i) - .5f) * .4f, .07f + R(13, i) * .07f, (R(14, i) - .5f) * .4f, .014f, .014f, .26f, Straw, Q(R(15, i) * 30 - 15, R(16, i) * 180, 0)); k.Solid(0, .27f, 0, .58f, .54f, .58f); }
            k.Box(.3f, .03f, .34f, .54f, .028f, .1f, Plank, Q(0, 24, 0)); k.Box(-.2f, .018f, .36f, .46f, .026f, .09f, Oak, Q(0, -12, 0)); Litter(k, 9, 20, .84f, .46f);
        }
        public static void AlleyBarrel(Place p)
        {
            p.Size(.8f, .5f); var k = p.K; Dirt(k, 21, 3, .75f, .45f); k.Barrel(-.38f, 0, -.16f, .29f, .82f); k.Solid(-.38f, .41f, -.16f, .5f, .82f, .5f);
            // A burst one: the hoops still hold half of the staves.
            using (k.In(V(.34f, .25f, -.06f), 74)) { for (int i = 0; i < 9; i++) { float a = (-150 + i * 27) * Mathf.Deg2Rad; k.Box(Mathf.Cos(a) * .235f, Mathf.Sin(a) * .235f, 0, .03f, .112f, .7f - i % 3 * .05f, i % 2 == 0 ? Oak : Wood, Q(0, 0, a * Mathf.Rad2Deg)); } foreach (float z in new[] { -.22f, .2f }) for (int i = 0; i < 12; i++) { float a = i * 30 * Mathf.Deg2Rad; k.Box(Mathf.Cos(a) * .256f, Mathf.Sin(a) * .256f, z, .014f, .142f, .035f, Iron, Q(0, 0, i * 30)); } }
            k.Solid(.34f, .25f, -.06f, .74f, .5f, .52f); k.Box(.1f, .022f, .36f, .62f, .024f, .1f, Oak, Q(0, 12, 2)); k.Box(.5f, .02f, .38f, .4f, .024f, .09f, Wood, Q(0, -32, 0)); Litter(k, 22, 18, .74f, .46f);
        }
        public static void AlleyPots(Place p)
        {
            p.Size(.7f, .4f); var k = p.K; Dirt(k, 31, 2, .6f, .36f); void Pot(float x, float z, float s, int c, float tilt) { using (k.In(V(x, tilt == 0 ? 0 : s * .15f, z), x * 90)) { var q = Q(tilt, 0, 0); k.Tube(0, q.y == 0 ? s * .14f : s * .14f, 0, s * .13f, s * .28f, c, 10, s * .2f, q); var up = q * Vector3.up; k.Tube(up.x * s * .17f, s * .14f + up.y * s * .17f, up.z * s * .17f, s * .2f, s * .07f, c, 10, s * .13f, q); k.Tube(up.x * s * .215f, s * .14f + up.y * s * .215f, up.z * s * .215f, s * .145f, s * .03f, c, 10, s * .155f, q); k.Tube(up.x * s * .235f, s * .14f + up.y * s * .235f, up.z * s * .235f, s * .12f, s * .012f, Ink, 10, -1, q); } }
            Pot(-.34f, -.14f, 1.25f, Clay, 0); Pot(.02f, -.18f, .95f, Brick, 0); Pot(.36f, -.02f, 1, Clay, 88); // an old basket without a handle
            using (k.In(V(-.02f, 0, .16f))) { k.Tube(0, .09f, 0, .14f, .18f, Straw, 10, .18f); k.Tube(0, .186f, 0, .19f, .03f, Sand, 10); k.Tube(0, .2f, 0, .155f, .01f, Timber, 10); } for (int i = 0; i < 9; i++) k.Box(.3f + (R(33, i) - .5f) * .5f, .012f, .2f + (R(34, i) - .5f) * .22f, .05f + R(35, i) * .06f, .014f, .05f + R(36, i) * .03f, i % 3 == 0 ? Brick : Clay, Q(R(37, i) * 16 - 8, R(38, i) * 180, 6));
            Litter(k, 32, 12, .66f, .36f); k.Solid(-.18f, .24f, -.14f, .72f, .48f, .42f);
        }
        public static void AlleyPlanks(Place p)
        {
            p.Size(1.1f, .4f); var k = p.K; Dirt(k, 41, 2, .9f, .36f); for (int i = 0; i < 4; i++) { float x = -.86f + i * .21f, top = 1.9f - i % 3 * .28f; k.Beam(V(x, .012f, .02f - i % 2 * .05f), V(x + .05f * (i % 2 * 2 - 1), top, -.35f), .17f, i % 2 == 0 ? Plank : Oak, .032f); }
            for (int row = 0; row < 3; row++) for (int i = 0; i < 3 - row; i++) k.Box(.44f + row * .03f, .05f + row * .085f, -.24f + i * .2f + row * .08f, 1.16f - row * .12f, .075f, .17f, (row + i) % 2 == 0 ? Oak : Wood, Q(0, (i - 1) * 2, 0)); k.Box(.44f, .006f, -.05f, .08f, .012f, .7f, Timber); // old boards somebody means to use again
            k.Solid(-.55f, .6f, -.2f, .86f, 1.2f, .36f); k.Solid(.44f, .15f, -.06f, 1.2f, .3f, .6f); Litter(k, 42, 16, 1.02f, .36f);
        }
        public static void AlleyStones(Place p)
        {
            p.Size(.8f, .45f); var k = p.K; Dirt(k, 51, 2, .7f, .4f); for (int i = 0; i < 11; i++) { float row = i < 6 ? 0 : i < 10 ? 1 : 2, n = i < 6 ? i : i < 10 ? i - 6 : 0, x = (n - (row == 0 ? 2.5f : row == 1 ? 1.5f : 0)) * .25f + (R(52, i) - .5f) * .04f; k.Box(x, .075f + row * .15f, -.2f + row * .03f + (R(53, i) - .5f) * .05f, .21f + R(54, i) * .04f, .145f, .3f, i % 3 == 0 ? StoneLight : i % 3 == 1 ? Stone : StoneDark, Q(0, R(55, i) * 14 - 7, 0)); }
            for (int i = 0; i < 7; i++) { float s = .09f + R(56, i) * .08f; k.Box((R(57, i) - .5f) * 1.3f, s * .4f, .14f + R(58, i) * .2f, s * 1.3f, s, s * 1.1f, i % 2 == 0 ? Stone : StoneDark, Q(8, R(59, i) * 90, 5)); } k.Solid(0, .22f, -.18f, 1.45f, .44f, .36f); Litter(k, 53, 14, .74f, .4f);
        }
        public static void AlleyDirtA(Place p) { p.Size(.9f, .5f); Dirt(p.K, 61, 5, .85f, .45f); Litter(p.K, 62, 40, .85f, .45f, .012f); }
        public static void AlleyDirtB(Place p) { p.Size(.7f, .4f); Dirt(p.K, 71, 4, .6f, .36f); Litter(p.K, 73, 28, .64f, .36f, .012f); }
        public static void AlleyDirtC(Place p) { p.Size(1.2f, .35f); Dirt(p.K, 81, 6, 1.05f, .3f); Litter(p.K, 86, 46, 1.14f, .32f, .012f); }

        // ---------- where it lies ----------
        public sealed class Heap { public string Model; public float E, N, Turn, Hx, Hz; public bool Flat; public Plan.Site Wall; }
        static readonly (string Model, float Hx, float Hz)[] big = { ("AlleyHeap", .8f, .45f), ("AlleyCrates", .9f, .5f), ("AlleyBarrel", .8f, .5f), ("AlleyPots", .7f, .4f), ("AlleyPlanks", 1.1f, .4f), ("AlleyStones", .8f, .45f) }, small = { ("AlleyDirtA", .9f, .5f), ("AlleyDirtB", .7f, .4f), ("AlleyDirtC", 1.2f, .35f) };
        static uint Key(string s, int salt) { uint h = unchecked(2166136261u + (uint)salt * 7919u); foreach (char c in s) h = unchecked((h ^ c) * 16777619u); h ^= h >> 13; h = unchecked(h * 1274126177u); return h ^ h >> 16; }
        // Half width and half depth of what the town layout sets down besides buildings.
        static (float X, float Z) Bulk(Ramparts.Piece w) => w.Model == "WallRun" ? (5.2f * w.Scale, 1.9f) : w.Model == "WallStair" ? (5.2f, 3.7f) : w.Model == "PassageArch" ? (1.8f, 5.2f) : w.Model.StartsWith("Yard", StringComparison.Ordinal) ? Yard(w.Model) : (6.5f, 6.5f);
        static readonly Dictionary<string, (float, float)> yards = new Dictionary<string, (float, float)>();
        static (float, float) Yard(string model) { if (yards.TryGetValue(model, out var s)) return s; var k = TownModels.All[model]().Kit.Bake("size"); var v = k.vertices; float x = 0, z = 0; foreach (var p in v) { x = Mathf.Max(x, Mathf.Abs(p.x)); z = Mathf.Max(z, Mathf.Abs(p.z)); } return yards[model] = (x + .1f, z + .1f); }
        /// Along the backs and blind sides of houses, where another wall is near. Nothing big where less than a good metre and a half would stay free, nothing at all on a street, at a door or where somebody has a place. Taken lists what stands there already: east, north, radius. Seen is for tests only, because the map of a built town already holds the heaps.
        public static List<Heap> Places(Plan plan, List<float[]> taken, WalkMap seen = null)
        {
            var all = new List<Heap>(); var solid = plan.Sites.Values.Where(s => s.Role != "pasture" && s.Role != "field" && s.Role != "bench" && s.Role != "ground").ToList(); if (plan.Walls != null) foreach (var w in plan.Walls.Pieces) { var b = Bulk(w); solid.Add(new Plan.Site { Id = "", Model = w.Model, Role = "wall", E = w.E, N = w.N, Turn = w.Turn, Hx = b.X, Hz = b.Z }); }
            var cells = new Dictionary<(int, int), List<Plan.Site>>();
            foreach (var s in solid) { int r = (int)((s.Hx + s.Hz + 10) / 16) + 1, a = (int)Math.Floor(s.E / 16), b = (int)Math.Floor(s.N / 16); for (int i = -r; i <= r; i++) for (int j = -r; j <= r; j++) { if (!cells.TryGetValue((a + i, b + j), out var l)) cells[(a + i, b + j)] = l = new List<Plan.Site>(); l.Add(s); } }
            bool Inside(float e, float n, float by, Plan.Site but) { if (!cells.TryGetValue(((int)Math.Floor(e / 16), (int)Math.Floor(n / 16)), out var l)) return false; foreach (var s in l) { if (s == but) continue; float de = e - s.E, dn = n - s.N, x = Math.Abs(de * s.FaceN - dn * s.FaceE), z = Math.Abs(de * s.FaceE + dn * s.FaceN); float more = by + (s.Role == "home" || s.Role == "wall" ? 0 : .5f); if (x < s.Hx + more && z < s.Hz + more) return true; } return false; }
            float Street(float e, float n, out float width) { float best = 1e9f; width = 0; foreach (var l in plan.Links) { float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Mathf.Clamp01(((e - l.A.E) * de + (n - l.A.N) * dn) / Mathf.Max(.01f, l.Length * l.Length)), d = Plan.Gap(e, n, l.A.E + de * t, l.A.N + dn * t); if (d - l.Width / 2 < best) { best = d - l.Width / 2; width = l.Width; } } return best; }
            foreach (var s in solid.Where(s => s.Hx > 2 && s.Role != "wall" && House.Sizes.ContainsKey(House.Kind(s.Model))))
                foreach (int side in new[] { 0, 1, 2 }) // the back, then the two ends
                {
                    float half = side == 0 ? s.Hx : s.Hz; for (float t = -half + 1.2f + Key(s.Id, side) % 10 * .1f; t < half - 1.1f; t += 1.9f)
                    {
                        uint h = Key(s.Id, 10 + side * 40 + (int)((t + half) * 3)); if (h % 100 > 40) continue; bool flat = h / 100 % 100 < 55; var pick = flat ? small[h / 10000 % 3] : big[h / 10000 % (uint)big.Length]; float turn = s.Turn + (side == 0 ? 180 : side == 1 ? 90 : -90), off = (side == 0 ? s.Hz : s.Hx) + pick.Hz + .12f;
                        var at = side == 0 ? s.At(-t, -off) : side == 1 ? s.At(off, t) : s.At(-off, t); float fe = (float)Math.Sin(turn * Math.PI / 180), fn = (float)Math.Cos(turn * Math.PI / 180); bool free = true;
                        foreach (float x in new[] { -1f, -.5f, 0, .5f, 1 }) foreach (float z in new[] { -.9f, 1 }) if (Inside(at.E + fn * x * pick.Hx + fe * z * pick.Hz, at.N - fe * x * pick.Hx + fn * z * pick.Hz, .06f, s)) free = false; if (!free) continue;
                        if (seen != null) foreach (float x in new[] { -.9f, 0, .9f }) foreach (float z in new[] { -.4f, .2f, .9f }) if (seen.Solid(at.E + fn * x * pick.Hx + fe * z * pick.Hz, at.N - fe * x * pick.Hx + fn * z * pick.Hz)) free = false; if (!free) continue; // lamps, carts and whatever somebody set down by hand
                        // How far is it to the next wall across the passage?
                        float open = 9; for (float d = 0; d < 9 && open == 9; d += .2f) foreach (float x in new[] { -1f, 0, 1 }) if (Inside(at.E + fn * x * pick.Hx + fe * (pick.Hz + d), at.N - fe * x * pick.Hx + fn * (pick.Hz + d), 0, s)) { open = d; break; }
                        float street = Street(at.E, at.N, out float width); bool lane = width <= 3.1f; if (open > 7.5f && !(lane && street < 3)) continue; if (!flat && open < 1.7f || open < .35f) continue; if (street < (flat ? .05f : .25f) + pick.Hz - (lane ? .25f : 0)) continue;
                        if (plan.Sites.Values.Any(o => o.Role != "bench" && o.Role != "well" && Plan.Gap(at.E, at.N, o.Door.E, o.Door.N) < 1.5f + pick.Hx) || taken.Any(q => Plan.Gap(at.E, at.N, q[0], q[1]) < q[2] + pick.Hx) || plan.NearWater(at.E, at.N, 2) || all.Any(o => Plan.Gap(at.E, at.N, o.E, o.N) < o.Hx + pick.Hx + .25f)) continue;
                        // Towers, stairs and the wall itself.
                        if (plan.Walls != null && plan.Walls.Towers.Any(w => Plan.Gap(at.E, at.N, w.Door.E, w.Door.N) < 9)) continue; all.Add(new Heap { Model = pick.Model, E = at.E, N = at.N, Turn = turn, Hx = pick.Hx, Hz = pick.Hz, Flat = flat, Wall = s });
                    }
                }
            return all;
        }
    }
}
