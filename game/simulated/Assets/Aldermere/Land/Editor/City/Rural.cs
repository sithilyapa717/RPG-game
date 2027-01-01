using System;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    /// Things that stalls, yards, farms and carts have in common. Everything that stands on the ground reaches well below it, because the land is never quite level.
    internal static class Rural
    {
        internal const float Deep = -.6f; // how far posts go down
        internal static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        internal static Quaternion Q(float x, float y, float z) => Quaternion.Euler(x, y, z);
        internal static float R(int a, int b) { uint h = unchecked((uint)(a * 73856093 ^ b * 19349663)); h ^= h >> 13; h = unchecked(h * 1274126177u); h ^= h >> 16; return (h & 0xffff) / 65536f; }

        internal static void Post(Kit k, float x, float z, float top, float w = .14f, int colour = Wood, float from = Deep) => k.Box(x, (top + from) / 2, z, w, top - from, w, colour);
        /// A round timber, pole, rope or handle between two points.
        internal static void Log(Kit k, Vector3 a, Vector3 b, float r, int colour, int sides = 7, float end = -1) { var d = b - a; var c = (a + b) / 2; k.Tube(c.x, c.y, c.z, r, d.magnitude, colour, sides, end < 0 ? r : end, Quaternion.FromToRotation(Vector3.up, d)); }
        internal static void Trunk(Kit k, Vector3 a, Vector3 b, float r) { Log(k, a, b, r, Bark, 9); if (Plain) return; var d = (b - a).normalized * .008f; Log(k, a - d, a, r * .88f, Plank, 9); Log(k, b, b + d, r * .88f, Plank, 9); }
        /// Hangs in a soft curve.
        internal static void Rope(Kit k, Vector3 a, Vector3 b, float sag, float w = .025f, int colour = Sand, int parts = 5) { if (Plain) return; var was = a; for (int i = 1; i <= parts; i++) { float t = i / (float)parts; var p = Vector3.Lerp(a, b, t) + Vector3.down * sag * 4 * t * (1 - t); k.Beam(was, p, w, colour); was = p; } }
        /// A spoked wheel with an iron tyre. It turns about the x axis. Every bar across the hub is two spokes.
        internal static void Wheel(Kit k, Vector3 at, float r, int spokes = 8, int wood = Oak, float wide = .09f)
        {
            if (Plain) { k.Tube(at.x, at.y, at.z, r, wide, wood, 8, -1, Q(0, 0, 90)); return; } const int n = 13; float q = r - .1f, w = wide / 2; using (k.In(at)) for (int i = 0; i < n; i++)
            {
                float a = i * Mathf.PI * 2 / n, b = (i + 1) * Mathf.PI * 2 / n; Vector3 P(float t, float d, float x) => V(x, Mathf.Cos(t) * d, Mathf.Sin(t) * d); k.Quad(P(a, r, -w), P(a, r, w), P(b, r, w), P(b, r, -w), Iron); k.Quad(P(a, q, w), P(a, q, -w), P(b, q, -w), P(b, q, w), wood);
                k.Quad(P(a, r, w), P(a, q, w), P(b, q, w), P(b, r, w), wood); k.Quad(P(a, q, -w), P(a, r, -w), P(b, r, -w), P(b, q, -w), wood);
            }
            for (int i = 0; i < spokes / 2; i++) k.Box(at.x, at.y, at.z, .045f, r * 2 - .12f, .055f, wood, Q(i * 360f / spokes + 11, 0, 0)); k.Tube(at.x, at.y, at.z, .095f, wide * 2.3f, Iron, 7, .095f, Q(0, 0, 90));
        }
        internal static void Basket(Kit k, float x, float y, float z, float r, float h, int inside) { k.Tube(x, y + h / 2, z, r * .82f, h, Straw, 8, r); k.Tube(x, y + h - .012f, z, r * 1.06f, .035f, Sand, 8); k.Tube(x, y + h + .008f, z, r * .9f, .01f, inside, 8); }
        /// Round things in rows or in a heap: apples, cabbages, loaves, cheeses.
        internal static void Fruit(Kit k, float x, float y, float z, int across, int deep, float gap, float size, int colour, int seed, float flat = 1, int other = -1)
        {
            if (Plain) { k.Box(x, y + size * .4f, z, across * gap, size * .8f, deep * gap, colour); return; }
            for (int i = 0; i < across; i++) for (int j = 0; j < deep; j++) { float s = size * (.9f + R(seed, i * 9 + j) * .2f); k.Ball(x + (i - (across - 1) / 2f) * gap + (j % 2) * gap * .2f, y + s * flat * .42f, z + (j - (deep - 1) / 2f) * gap, s, s * flat, s, other >= 0 && (i * 3 + j + seed) % 4 == 0 ? other : colour, 6, 3); }
        }
        /// A lantern on a hook: glass that glows at night.
        internal static void Lantern(Place p, float x, float y, float z) { var k = p.K; k.Box(x, y + .17f, z, .2f, .05f, .2f, Iron); k.Box(x, y - .14f, z, .18f, .04f, .18f, Iron); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Box(x + a * .08f, y, z + b * .08f, .022f, .3f, .022f, Iron); k.Glow = true; k.Box(x, y, z, .125f, .24f, .125f, Lit); k.Glow = false; k.Box(x, y + .22f, z, .05f, .07f, .05f, Iron); p.Lamp(x, y, z); }
        /// Two rails on posts from a to b, on the ground.
        internal static void Fence(Kit k, Vector3 a, Vector3 b, float h = 1.05f, int rails = 2, float gap = 1.6f) { var d = b - a; int n = Mathf.Max(1, Mathf.RoundToInt(d.magnitude / gap)); for (int i = 0; i <= n; i++) { var p = a + d * i / n; Post(k, p.x, p.z, h + (i % 2) * .05f, .11f); } for (int r = 0; r < rails; r++) { float y = h * (r + 1) / (rails + .25f); k.Beam(a + Vector3.up * y, b + Vector3.up * y, .05f, r % 2 == 0 ? Oak : Wood, .11f); } var c = (a + b) / 2; k.Solid(c.x, h / 2, c.z, .14f, h, d.magnitude, Quaternion.LookRotation(d)); }
        /// A wall of field stones without mortar, with a row of upright ones on top.
        internal static void DryWall(Kit k, Vector3 a, Vector3 b, float h, float w, int seed)
        {
            var d = b - a; float l = d.magnitude; var q = Quaternion.LookRotation(d); var c = (a + b) / 2; k.Box(c.x, h / 2 - .35f, c.z, w, h + .7f, l, StoneDark, q); k.Solid(c.x, h / 2, c.z, w, h + .1f, l, q); if (Plain) return; using (k.In(a, q.eulerAngles.y))
            {
                int rows = Mathf.Max(2, Mathf.RoundToInt(h / .4f)); float rh = h / rows; for (int r = 0; r < rows; r++) { float z = r % 2 * .22f; int i = 0; while (z < l - .12f) { float s = Mathf.Min(l - z, .55f + R(seed + r, i) * .5f); k.Box(0, (r + .5f) * rh, z + s / 2, w + .05f + R(seed, r * 31 + i) * .06f, rh - .035f, s - .035f, (i * 2 + r + seed) % 5 == 0 ? StoneLight : Stone); z += s; i++; } }
                for (float z = .12f; z < l - .08f; z += .38f) k.Box(0, h + .05f, z, w * .9f, .2f + R(seed, (int)(z * 50)) * .07f, .27f, (int)(z * 10) % 3 == 0 ? StoneLight : Stone, Q(12, 0, 0));
            }
        }
        /// Cut stones at a corner, every other one longer.
        internal static void Quoins(Kit k, float x, float z, float from, float to, float w, int outX, int outZ) { if (Plain) return; int n = Mathf.Max(1, Mathf.RoundToInt((to - from) / .42f)); float h = (to - from) / n; for (int i = 0; i < n; i++) { float a = i % 2 == 0 ? w * 1.5f : w, b = i % 2 == 0 ? w : w * 1.5f; k.Box(x - outX * (a / 2 - .03f), from + (i + .5f) * h, z - outZ * (b / 2 - .03f), a, h - .03f, b, i % 3 == 0 ? StonePale : StoneLight); } }
    }
}
