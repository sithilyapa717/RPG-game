using System;
using System.Linq;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static Aldermere.Town.Editing.Models.Rural;
using W = Aldermere.Town.Editing.Models.WorkRow;

namespace Aldermere.Town.Editing.Models
{
    /// How the country builds: a foot of field stones, thick walls, few colours, and a roof of straw or split wood that comes down low over them.
    public static partial class VillageRow
    {
        const float T = .32f; // how thick a wall is
        static readonly int[] S = { -1, 1 };
        internal const int Thatch = 0, Shingle = 1, Tiles = 2, Slates = 3;
        internal struct Hole { internal char Side; internal float X, Low, High, Wide; internal int Kind; internal bool Lit; internal int Colour; }
        /// A door with two leaves that stand open, flat against the wall outside.
        static Hole Door(char side, float x, float wide = 1.7f, float high = 2.6f, int colour = Oak) => new Hole { Side = side, X = x, High = high, Wide = wide, Kind = 0, Colour = colour };
        /// An opening without leaves.
        static Hole Way(char side, float x, float wide, float high) => new Hole { Side = side, X = x, High = high, Wide = wide, Kind = 2 };
        static Hole Light(char side, float x, float wide = 1, float low = 1.05f, float high = 2.3f, bool lit = true, int shutter = Teal) => new Hole { Side = side, X = x, Low = low, High = high, Wide = wide, Kind = 1, Lit = lit, Colour = shutter };
        static Hole Round(char side, float x, float wide = .8f, float low = 1.4f, float high = 3.2f) => new Hole { Side = side, X = x, Low = low, High = high, Wide = wide, Kind = 3, Lit = true, Colour = -1 };

        /// The slab under everything. What is drawn while it is open stands on the floor.
        static IDisposable Ground(Place p, float hx, float hz, int floor = Oak) { p.Size(hx, hz); p.Floor(0, 0, hx, hz, .2f); p.K.Wall(0, -.4f, 0, 2 * hx, 1.2f, 2 * hz, Stone); if (!Plain) W.Mat(p.K, 0, .222f, 0, 2 * hx - .5f, 2 * hz - .5f, floor); return p.K.In(V(0, .2f, 0)); }
        static void Two(Kit k, Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour) { k.Quad(a, b, c, d, colour); k.Quad(d, c, b, a, colour); }
        static void Slab(Kit k, float x, float z, float w, float d, float top = -.08f) { k.Box(x, (top - 1.2f) / 2, z, w, top + 1.2f, d, StoneLight); k.Solid(x, top - .1f, z, w, .2f, d); }

        /// Four walls around (x, z), u and l to the outside, h high. Holes count along the world's x and z from the middle of the house.
        static void Walls(Place p, float x, float z, float u, float l, float h, int colour, float foot, bool timber, params Hole[] holes)
        {
            foreach (char side in "fbrl") { bool front = side == 'f' || side == 'b'; float half = front ? u : l, turn = side == 'f' ? 0 : side == 'b' ? 180 : side == 'r' ? 90 : -90; int way = side == 'f' || side == 'l' ? 1 : -1; using (p.K.In(V(x + (side == 'r' ? u : side == 'l' ? -u : 0), 0, z + (side == 'f' ? l : side == 'b' ? -l : 0)), turn)) One(p, half, front ? 0 : T, h, colour, foot, timber, holes.Where(q => q.Side == side).Select(q => { q.X = (q.X - (front ? x : z)) * way; return q; }).OrderBy(q => q.X).ToArray(), side); }
        }
        /// One wall. Its outside is the plane z = 0 and looks along +z.
        static void One(Place p, float half, float less, float h, int colour, float foot, bool timber, Hole[] holes, int seed)
        {
            var k = p.K; if (Plain) { k.Box(0, h / 2, -T / 2, half * 2, h, T, colour); if (foot > .2f) W.Face(k, 0, foot / 2, .05f, half * 2, foot, Stone); foreach (var q in holes) { k.Glow = q.Lit; W.Face(k, q.X, (q.Low + q.High) / 2, .07f, q.Wide, q.High - q.Low, q.Kind == 1 || q.Kind == 3 ? Glass : Soot); k.Glow = false; } return; }
            using (k.In(V(0, 0, -T / 2))) k.Side(half * 2 - less * 2, h, T, colour, holes.Select(q => new Gap(q.X, q.Low, q.High, q.Wide)).ToArray());
            // the foot of field stones runs between the doors
            if (foot > .2f) { float at = -half; foreach (var q in holes.Where(q => q.Low < .1f).Append(new Hole { X = half + .05f })) { float end = q.X - q.Wide / 2 - (q.Kind == 0 ? .16f : 0); if (end - at > .15f) { k.Box((at + end) / 2, foot / 2, .035f, end - at, foot, .07f, Stone); k.Box((at + end) / 2, foot + .03f, .05f, end - at, .07f, .13f, StoneLight); int n = Mathf.RoundToInt((end - at) / .85f); for (int i = 0; i < n; i++) { float w = .34f + R(seed, i) * .26f; k.Box(at + (i + .5f) * (end - at) / n + R(seed + 5, i) * .2f - .1f, .2f + R(seed + 9, i) * (foot - .36f), .075f, w, .19f + R(seed, i + 40) * .08f, .05f, i % 3 == 0 ? StoneDark : StoneLight); } } at = q.X + q.Wide / 2 + (q.Kind == 0 ? .16f : 0); } }
            if (timber)
            {
                k.Box(0, h - .12f, .045f, half * 2 + .1f, .24f, .1f, Timber); foreach (int s in S) k.Box(s * (half - .09f), (foot + h) / 2, .045f, .2f, h - foot, .1f, Timber); float was = -half + .1f; bool first = true; foreach (var q in holes.Append(new Hole { X = half - .1f })) { float a = was, b = q.X - q.Wide / 2 - .14f; if (q.Wide == 0) b = half - .1f; if (b - a > 1.5f) { int n = Mathf.Max(1, Mathf.RoundToInt((b - a) / 1.5f)); for (int i = 1; i < n; i++) k.Box(a + (b - a) * i / n, (foot + h) / 2, .04f, .15f, h - foot - .2f, .09f, Timber); if (first) k.Beam(V(a + .06f, foot + .1f, .035f), V(a + Mathf.Min(1.1f, (b - a) / n), h - .3f, .035f), .13f, Timber, .07f); if (q.Wide == 0) k.Beam(V(b - .06f, foot + .1f, .035f), V(b - Mathf.Min(1.1f, (b - a) / n), h - .3f, .035f), .13f, Timber, .07f); } first = false; was = q.X + q.Wide / 2 + .14f; }
            }
            else foreach (int s in S) Quoins(k, s * half, .02f, foot + .05f, h - .1f, .24f, s, 1);
            foreach (var q in holes) using (k.In(V(q.X, 0, 0))) { if (q.Kind == 0) Leaves(k, q.Wide, q.High, q.Colour, foot > .2f ? .15f : .06f); else if (q.Kind == 1) Pane(k, q.Wide, q.Low, q.High, q.Lit, q.Colour); else if (q.Kind == 3) Arched(k, q.Wide, q.Low, q.High, colour); }
        }
        static void Leaves(Kit k, float w, float h, int colour, float z)
        {
            k.Box(0, h + .1f, -T / 2 + .03f, w + .4f, .22f, T + .14f, Timber); foreach (int s in S) { k.Box(s * (w / 2 + .03f), h / 2, -T / 2 + .03f, .14f, h, T + .12f, Timber); float a = s * (w * .75f + .1f); k.Wall(a, h / 2, z, w / 2 - .02f, h - .08f, .06f, colour); foreach (float y in new[] { .35f, h - .4f }) k.Box(a, y, z + .04f, w * .42f, .09f, .025f, Iron); k.Box(a + s * (w / 4 - .12f), 1.05f, z + .05f, .05f, .2f, .05f, Iron); } k.Box(0, .012f, -T / 2, w, .03f, T, StoneLight);
        }
        static void Pane(Kit k, float w, float low, float high, bool lit, int shutter)
        {
            float h = high - low, y = (low + high) / 2, z = -.13f; k.Glow = lit; Two(k, V(-w / 2, low, z), V(w / 2, low, z), V(w / 2, high, z), V(-w / 2, high, z), Glass); k.Glow = false; k.Box(0, y, z, .06f, h, .07f, Timber); k.Box(0, low + h * .6f, z, w, .05f, .07f, Timber); foreach (int s in S) { k.Box(s * (w / 2 + .03f), y, -T / 2 + .02f, .1f, h + .1f, T + .08f, Timber); if (shutter < 0) continue; k.Box(s * (w * .75f + .1f), y, .1f, w / 2, h, .05f, shutter); foreach (int t in S) k.Box(s * (w * .75f + .1f), y + t * h * .3f, .13f, w / 2 - .06f, .07f, .02f, Timber); }
            k.Box(0, high + .06f, -T / 2 + .03f, w + .3f, .15f, T + .12f, Timber); k.Box(0, low - .05f, -T / 2 + .06f, w + .26f, .1f, T + .2f, StoneLight);
        }
        static void Arched(Kit k, float w, float low, float high, int wall)
        {
            float r = w / 2, spring = high - r, z = -.14f; k.Glow = true; Two(k, V(-r, low, z), V(r, low, z), V(r, spring, z), V(-r, spring, z), Glass); const int n = 6; for (int i = 0; i < n; i++)
            {
                float a = Mathf.PI * i / n, b = Mathf.PI * (i + 1) / n; Vector3 A = V(-Mathf.Cos(a) * r, spring + Mathf.Sin(a) * r, 0), B = V(-Mathf.Cos(b) * r, spring + Mathf.Sin(b) * r, 0), c = V(0, spring, z), up = V(0, high, 0), d = Vector3.back * T; k.Glow = true; var g = Vector3.forward * z; k.Tri(c, B + g, A + g, Glass); k.Tri(c, A + g, B + g, Glass); k.Glow = false; Vector3 A2 = V(A.x, high, 0), B2 = V(B.x, high, 0);
                k.Quad(A, B, B2, A2, wall); k.Quad(B + d, A + d, A2 + d, B2 + d, wall); k.Quad(A + d, B + d, B, A, StoneLight); var mid = (A + B) / 2; var o = (mid - V(0, spring, 0)).normalized; k.Box(mid.x + o.x * .09f, mid.y + o.y * .09f, .02f, .2f, (B - A).magnitude * 1.12f, .1f, i % 2 == 0 ? StonePale : StoneLight, Q(0, 0, Mathf.Atan2(o.y, o.x) * Mathf.Rad2Deg));
            }
            k.Glow = false; k.Box(0, (low + high) / 2, z, .05f, high - low, .06f, Timber); k.Box(0, low + (spring - low) * .5f, z, w, .05f, .06f, Timber); k.Box(0, spring, z, w, .05f, .06f, Timber); foreach (int s in S) for (int i = 0; i < 3; i++) k.Box(s * (r + .1f + i % 2 * .04f), low + (i + .5f) * (spring - low) / 3, .02f, .2f + i % 2 * .08f, (spring - low) / 3 - .03f, .1f, i % 2 == 0 ? StoneLight : StonePale); k.Box(0, low - .06f, -T / 2 + .07f, w + .5f, .12f, T + .2f, StonePale);
        }

        // ---------- roofs ----------
        static readonly int[][] Covers = { new[] { Straw, Straw, Sand, Straw, Straw, Sand }, new[] { Brown, Timber, Brown, Brown, Wood, Timber, Brown }, new[] { Tile, Tile, Brick, Tile, Tile, Brick }, new[] { StoneDark, Stone, StoneDark, StoneDark, Stone, StoneDark, StoneDark } };
        /// Two slopes with the ridge along z. u is half the house across, l half along, both to the outside of the walls. The roof rests on the walls at `eave`.
        static void Pitch(Kit k, float u, float l, float eave, float rise, int kind, float over = .55f, float verge = .4f, bool inside = true, int ties = 3, bool left = true, bool right = true)
        {
            float run = u + over, fall = rise * over / u, high = rise + fall, L = l + verge, thick = kind == Thatch ? .3f : .11f, lip = kind == Thatch ? .09f : .05f; int n = Plain ? 1 : kind == Thatch ? 4 : Mathf.Clamp(Mathf.RoundToInt(Mathf.Sqrt(run * run + high * high) / .7f), 3, 11); Vector3 P(int s, float t, float z, float lift) => V(s * run * (1 - t), eave - fall + high * t + lift * Mathf.Sqrt(1 + rise * rise / u / u), z);
            foreach (int s in S)
            {
                if (s < 0 && !left || s > 0 && !right) continue; void Q4(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour) { if (s > 0) k.Quad(a, b, c, d, colour); else k.Quad(d, c, b, a, colour); } void T3(Vector3 a, Vector3 b, Vector3 c, int colour) { if (s > 0) k.Tri(a, b, c, colour); else k.Tri(c, b, a, colour); } var cover = Covers[kind];
                Q4(P(s, 0, -L, 0), P(s, 0, L, 0), P(s, 1, L, 0), P(s, 1, -L, 0), kind == Thatch ? Sand : Oak); foreach (int e in S) { int edge = kind == Thatch ? Sand : Timber; if (e > 0) Q4(P(s, 0, L, 0), P(s, 0, L, thick), P(s, 1, L, thick), P(s, 1, L, 0), edge); else Q4(P(s, 1, -L, 0), P(s, 1, -L, thick), P(s, 0, -L, thick), P(s, 0, -L, 0), edge); }
                for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1f) / n; int c = Plain ? cover[0] : cover[(i * 5 + (s > 0 ? 0 : 2)) % cover.Length]; float low = i == 0 ? 0 : thick; Q4(P(s, a, L, thick + lip), P(s, a, -L, thick + lip), P(s, b, -L, thick), P(s, b, L, thick), c); Q4(P(s, a, L, low), P(s, a, -L, low), P(s, a, -L, thick + lip), P(s, a, L, thick + lip), kind == Thatch ? Sand : c); if (Plain) continue; T3(P(s, a, L, thick), P(s, a, L, thick + lip), P(s, b, L, thick), c); T3(P(s, b, -L, thick), P(s, a, -L, thick + lip), P(s, a, -L, thick), c); }
                if (Plain) continue; if (kind == Shingle) for (int i = 0; i < n * 2; i++) { float a = (i % n + .5f) / n, z = (R(i, 3 + s) * 2 - 1) * (L - .3f); var c = P(s, a, z, thick + lip * .8f); k.Box(c.x, c.y, c.z, run / n * 1.15f, .03f, .26f + R(i, 8) * .5f, i % 3 == 0 ? StoneDark : i % 3 == 1 ? Wood : Timber, Q(0, 0, -s * Mathf.Atan2(rise, u) * Mathf.Rad2Deg)); } // boards that were split at another time
                if (inside) { int m = Mathf.Max(2, Mathf.RoundToInt(2 * l / 1.5f)); for (int i = 0; i <= m; i++) { float z = -l + T + .1f + i * (2 * l - 2 * T - .2f) / m; k.Beam(P(s, .04f, z, -.07f), P(s, .985f, z, -.07f), .11f, Oak, .15f); } k.Beam(P(s, .55f, .1f - l, -.2f), P(s, .55f, l - .1f, -.2f), .14f, Wood, .16f); }
            }
            float top = eave + rise + thick * Mathf.Sqrt(1 + rise * rise / u / u); if (!left || !right) return; if (Plain) return;
            if (kind == Thatch) { foreach (int s in S) { k.Box(s * .2f, top - .13f * rise / u, 0, .5f, .12f, 2 * L + .06f, Straw, Q(0, 0, -s * Mathf.Atan2(rise, u) * Mathf.Rad2Deg)); int m = Mathf.RoundToInt(L * 1.6f); for (int i = 0; i < m; i++) k.Box(s * .26f, top + .03f - .17f * rise / u, -L + (i + .5f) * 2 * L / m, .42f, .05f, .07f, Oak, Q(0, 0, -s * Mathf.Atan2(rise, u) * Mathf.Rad2Deg)); } k.Box(0, top + .08f, 0, .16f, .1f, 2 * L + .06f, Straw); }
            else foreach (int s in S) k.Box(s * .1f, top + .03f - .1f * rise / u, 0, .3f, .07f, 2 * L + .04f, kind == Tiles ? Brick : kind == Slates ? StoneDark : Timber, Q(0, 0, -s * Mathf.Atan2(rise, u) * Mathf.Rad2Deg));
            if (inside) for (int i = 0; i < ties; i++) { float z = ties == 1 ? 0 : -l * .68f + i * l * 1.36f / (ties - 1); k.Box(0, eave - .13f, z, 2 * u - T, .24f, .2f, Oak); k.Box(0, eave + rise * .33f, z, .16f, rise * .66f + .1f, .16f, Oak); foreach (int s in S) k.Beam(V(s * .05f, eave + .1f, z), V(s * u * .46f, eave + rise * .47f, z), .12f, Wood); }
        }
        /// The three cornered end of a house, outside at z = 0.
        static void Gable(Kit k, float u, float eave, float rise, int colour, bool timber, int hole = 0)
        {
            Vector3 a = V(-u, eave, 0), b = V(u, eave, 0), c = V(0, eave + rise, 0), d = Vector3.back * T; k.Tri(a, b, c, colour); if (Plain) return; k.Tri(b + d, a + d, c + d, colour); if (timber) { k.Box(0, eave + .02f, .05f, 2 * u + .1f, .22f, .12f, Timber); k.Box(0, eave + rise * .48f, .04f, .17f, rise * .9f, .09f, Timber); float y = eave + rise * .42f, w = u * .56f; k.Box(0, y, .045f, 2 * w, .16f, .09f, Timber); foreach (int s in S) { k.Beam(V(s * u * .82f, eave + .1f, .035f), V(s * w * .25f, y, .035f), .13f, Timber, .07f); k.Box(s * w * .62f, eave + rise * .21f, .035f, .13f, rise * .4f, .07f, Timber); } }
            if (hole == 1) { k.Box(0, eave + rise * .36f, .08f, .95f, 1.05f, .08f, Timber); k.Box(0, eave + rise * .36f, .12f, .78f, .9f, .05f, Oak); k.Box(0, eave + rise * .36f, .15f, .7f, .08f, .03f, Iron); } else if (hole == 2) { k.Tube(0, eave + rise * .42f, .05f, .42f, .1f, StonePale, 12, .42f, Q(90, 0, 0)); k.Tube(0, eave + rise * .42f, .07f, .3f, .1f, Soot, 12, .3f, Q(90, 0, 0)); foreach (float t in new[] { 0, 90f }) k.Box(0, eave + rise * .42f, .13f, .6f, .05f, .03f, StoneLight, Q(0, 0, t + 45)); }
        }
        /// A whole roof over walls around (x, z): along x when `across`, both gables included.
        static void Cover(Kit k, float x, float z, float u, float l, float eave, float rise, int kind, bool across, int gable, bool timber, int hole = 1, int ties = 3, float over = .55f, float verge = .4f) { using (k.In(V(x, 0, z), across ? 90 : 0)) { float a = across ? l : u, b = across ? u : l; Pitch(k, a, b, eave, rise, kind, over, verge, true, ties); foreach (int s in S) using (k.In(V(0, 0, s * b), s > 0 ? 0 : 180)) Gable(k, a, eave, rise, gable, timber, hole); } }
        /// A small roof with its gable towards +z that runs back into the slope of a bigger one and ends there, so that nothing of it shows in the room below.
        /// f is the front, u half the width. The bigger roof rests on a wall at z = at, its own middle line is z0. With cheeks it stands on that roof, without them on posts.
        static void Wing(Kit k, float x, float f, float u, float eave, float rise, int kind, float over, float verge, float z0, float at, float bigEave, float bigRise, int wall, bool cheeks)
        {
            float L = at - z0, fall = rise * over / u, run = u + over, high = rise + fall, thick = kind == Thatch ? .26f : .1f, lip = kind == Thatch ? .08f : .045f, lift = Mathf.Sqrt(1 + rise * rise / u / u); int n = Plain ? 1 : kind == Thatch ? 3 : Mathf.Clamp(Mathf.RoundToInt(Mathf.Sqrt(run * run + high * high) / .7f), 3, 9); float Back(float y) => Mathf.Min(at - .04f, z0 + L * (1 - (y - .07f - bigEave) / bigRise)); float Y(float t) => eave - fall + high * t; using (k.In(V(x, 0, 0)))
            {
                foreach (int s in S)
                {
                    Vector3 P(float t, float z, float more) => V(s * run * (1 - t), Y(t) + more * lift, z); void Q4(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour) { if (s > 0) k.Quad(a, b, c, d, colour); else k.Quad(d, c, b, a, colour); } float e = f + verge; var cover = Covers[kind]; int under = kind == Thatch ? Sand : Oak;
                    for (int i = 0; i < n; i++) { float a = i / (float)n, b = (i + 1f) / n, za = Back(Y(a) + thick * lift), zb = Back(Y(b) + thick * lift); int c = Plain ? cover[0] : cover[(i * 5 + (s > 0 ? 0 : 2)) % cover.Length]; Q4(P(a, e, thick + lip), P(a, za, thick + lip), P(b, zb, thick), P(b, e, thick), c); Q4(P(a, e, i == 0 ? 0 : thick), P(a, za, i == 0 ? 0 : thick), P(a, za, thick + lip), P(a, e, thick + lip), kind == Thatch ? Sand : c); float ua = Mathf.Min(e, Back(Y(a))), ub = Mathf.Min(e, Back(Y(b))); if (cheeks) { ua = Mathf.Max(ua, Mathf.Min(f, e)); ub = ua; } Q4(P(a, ua, 0), P(a, e, 0), P(b, e, 0), P(b, ub, 0), under); }
                    Q4(P(0, e, 0), P(0, e, thick + lip), P(1, e, thick), P(1, e, 0), kind == Thatch ? Sand : Timber);
                    if (cheeks) { float low = f >= at ? bigEave : bigEave + bigRise * (1 - (f - z0) / L), back = Back(eave); k.Box(s * (u - .05f), (low + eave) / 2, f - .05f, .1f, eave - low + .1f, .1f, wall); Vector3 a = V(s * u, low - .05f, f), b = V(s * u, eave + .1f, f), c = V(s * u, eave + .1f, back); if (s > 0) k.Tri(a, c, b, wall); else k.Tri(a, b, c, wall); if (f >= at) { Vector3 d = V(s * u, bigEave, at - .04f); if (s > 0) k.Tri(a, d, c, wall); else k.Tri(a, c, d, wall); } }
                }
                if (!Plain) { float back = Back(eave + rise), m = f + verge; foreach (int s in S) k.Box(s * .1f, eave + rise + thick * lift + .02f - .1f * rise / u, (back + m) / 2, .3f, .07f, m - back, kind == Thatch ? Straw : kind == Tiles ? Brick : kind == Slates ? StoneDark : Timber, Q(0, 0, -s * Mathf.Atan2(rise, u) * Mathf.Rad2Deg)); }
                if (cheeks) { float low = f >= at ? bigEave : bigEave + bigRise * (1 - (f - z0) / L) - .05f; W.Face(k, 0, (low + eave) / 2, f, 2 * u, eave - low, wall); }
                using (k.In(V(0, 0, f))) { Vector3 a = V(-u, eave, 0), b = V(u, eave, 0), c = V(0, eave + rise, 0); k.Tri(a, b, c, wall); if (!cheeks && !Plain) k.Tri(b + Vector3.back * .12f, a + Vector3.back * .12f, c + Vector3.back * .12f, wall); }
            }
        }
        /// A window in the roof under a little gable of its own.
        static void Dormer(Kit k, float x, float f, float w, float sill, float h, int kind, int wall, bool lit, float z0, float at, float bigEave, float bigRise)
        {
            Wing(k, x, f, w / 2, sill + h, w * .5f, kind, .22f, .2f, z0, at, bigEave, bigRise, wall, true); using (k.In(V(x, sill, f))) { k.Box(0, h * .5f, .02f, w * .74f, h * .84f, .06f, Timber); k.Glow = lit; W.Face(k, 0, h * .5f, .06f, w * .58f, h * .68f, Glass); k.Glow = false; if (Plain) return; k.Box(0, h * .5f, .07f, .05f, h * .68f, .03f, Timber); k.Box(0, h * .06f, .07f, w * .86f, .08f, .14f, Timber); foreach (int s in S) k.Box(s * (w / 2 - .05f), h / 2, .02f, .1f, h, .08f, Timber); }
        }
        /// Beams on the gable of a Wing.
        static void Braces(Kit k, float x, float f, float u, float eave, float rise) { if (Plain) return; using (k.In(V(x, 0, f))) { k.Box(0, eave + .02f, .05f, 2 * u + .1f, .22f, .12f, Timber); k.Box(0, eave + rise * .48f, .04f, .17f, rise * .9f, .09f, Timber); float y = eave + rise * .42f, w = u * .56f; k.Box(0, y, .045f, 2 * w, .16f, .09f, Timber); foreach (int s in S) { k.Beam(V(s * u * .82f, eave + .1f, .035f), V(s * w * .25f, y, .035f), .13f, Timber, .07f); k.Box(s * w * .62f, eave + rise * .21f, .035f, .13f, rise * .4f, .07f, Timber); } } }
        /// A chimney of field stones from `low` up to `top`.
        static void Stack(Kit k, float x, float z, float low, float top, float size, bool smoke = true) { k.Wall(x, (low + top) / 2, z, size, top - low, size, Stone); k.Box(x, top, z, size + .18f, .16f, size + .18f, StoneLight); if (Plain) return; W.Mat(k, x, top + .09f, z, size * .6f, size * .6f, Soot); int n = Mathf.RoundToInt((top - low) / .55f); for (int i = 0; i < n; i++) foreach (int s in S) { k.Box(x + s * size * .2f, low + (i + .5f) * .55f, z, size * .5f, .22f, size + .06f, (i + s) % 3 == 0 ? StoneDark : StoneLight); k.Box(x, low + (i + .3f) * .55f, z + s * size * .22f, size + .06f, .2f, size * .46f, (i + s) % 2 == 0 ? StoneLight : Stone); } foreach (int s in S) k.Tube(x + s * size * .2f, top + .24f, z, size * .15f, .34f, Clay, 7, size * .12f); }
        /// A hearth of stones against a wall, open to +z, with its chimney.
        static void Fireplace(Kit k, float x, float z, float turn, float top, float w = 1.9f)
        {
            using (k.In(V(x, 0, z), turn)) { k.Wall(0, .13f, 0, w, .26f, 1.1f, StoneDark); foreach (int s in S) k.Wall(s * (w / 2 - .17f), .8f, -.06f, .34f, 1.6f, .98f, Stone); k.Box(0, .9f, -.45f, w - .6f, 1.5f, .2f, Soot); k.Box(0, 1.56f, 0, w + .2f, .24f, 1.16f, Oak); k.Box(0, 2.3f, -.08f, w, 1.3f, .94f, Plaster, null, .6f); Stack(k, 0, -.1f, 2.85f, top, .82f); if (Plain) return; Fires.Hearth(k, 0, .26f, -.05f, w - .8f, .62f, .9f); k.Box(0, 1.72f, .42f, w - .3f, .05f, .2f, Plank); for (int i = 0; i < 3; i++) k.Tube(-.5f + i * .45f, 1.82f, .42f, .07f, .16f, i == 1 ? Teal : Clay, 7, .05f); k.Solid(0, 1, 0, w, 2, 1.1f); }
        }
        /// A bench in front of a house. Its legs go deep.
        static void Settle(Kit k, float x, float z, float turn, float w, bool back = true) { using (k.In(V(x, -.2f, z), turn)) { k.Box(0, .43f, 0, w, .08f, .42f, Plank); foreach (int s in S) k.Box(s * (w / 2 - .18f), -.1f, 0, .1f, 1, .36f, Wood); if (back) k.Box(0, .78f, -.19f, w, .26f, .05f, Oak); foreach (int s in S) if (back) k.Box(s * (w / 2 - .18f), .62f, -.2f, .09f, .5f, .07f, Wood); k.Solid(0, .3f, 0, w, .5f, .44f); } }
        /// A board on an iron arm that looks to both sides of the street.
        static void Sign(Kit k, float x, float y, float z, int board, Action<Kit> mark) { k.Box(x, y + .46f, z + .5f, .06f, .06f, 1.05f, Iron); if (Plain) { k.Box(x, y, z + .55f, .1f, .74f, .86f, board); return; } k.Beam(V(x, y + .1f, z), V(x, y + .44f, z + .5f), .04f, Iron); foreach (float d in new[] { .25f, .85f }) k.Box(x, y + .4f, z + d, .03f, .12f, .03f, Iron); k.Box(x, y, z + .55f, .07f, .72f, .88f, Timber); k.Box(x, y, z + .55f, .09f, .62f, .78f, board); foreach (int s in S) using (k.In(V(x + s * .05f, y, z + .55f), s * 90)) mark(k); }
        static void Sun(Kit k, float x, float y, float z, float r, int rays = 9) { using (k.In(V(x, y, z))) { k.Tube(0, 0, 0, r, .06f, Gold, Plain ? 7 : 14, r, Q(90, 0, 0)); if (Plain) return; k.Tube(0, 0, .035f, r * .72f, .03f, Brass, 14, r * .72f, Q(90, 0, 0)); for (int i = 0; i < rays; i++) { float a = Mathf.PI * i / (rays - 1); k.Box(Mathf.Cos(a) * r * 1.42f, Mathf.Sin(a) * r * 1.42f, -.03f, r * .55f, r * .13f, .1f, Gold, Q(0, 0, a * Mathf.Rad2Deg), 1); } } }
        static void Lamp(Place p, float x, float z, float ceiling, float y = 2.5f) => W.Lamp(p, x, z, ceiling, y);
        /// A flower or herb bed in a stone frame that reaches into the ground.
        static void Bed(Kit k, float x, float z, float w, float d, int seed, params int[] flowers) { k.Box(x, -.45f, z, w, 1.2f, d, StoneLight); k.Box(x, .15f, z, w - .16f, .04f, d - .16f, Soot); if (Plain) { k.Box(x, .1f, z, w - .2f, .3f, d - .2f, Green); return; } int n = Mathf.RoundToInt(w / .34f); for (int i = 0; i < n; i++) { float a = x - w / 2 + (i + .5f) * w / n, b = z + (R(seed, i) - .5f) * d * .4f, h = .2f + R(seed, i + 9) * .22f; k.Box(a, .14f + h / 2, b, .24f, h, .22f, i % 2 == 0 ? Green : 46, Q(0, R(seed, i + 3) * 90, 0), .55f); k.Box(a + .03f, h + .17f, b, .1f, .09f, .1f, flowers[i % flowers.Length], Q(20, 45, 0)); } }
    }
}
