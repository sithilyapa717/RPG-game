using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>One field or pasture. Change the crop or the size and it is laid out again. Crops stand higher as their season goes on.</summary>
    public sealed class DrapedField : Draped
    {
        public Crop crop; [Tooltip("Half its size in metres.")] public Vector2 half = new Vector2(20, 13); public bool fenced; int season = -1; float look;
        protected override bool Shadows => fenced;
        static int Quarter() { var s = LandWorld.Current != null && LandWorld.Current.time != null ? LandWorld.Current.time.Session : null; if (s == null) return 6; int d = s.Town.Now / World.Day % 365; return d >= 270 ? 0 : d % 90 / 9; }
        protected override void Update() { look -= Time.unscaledDeltaTime; if (look <= 0) { look = 3; int q = Quarter(); if (q != season) { season = q; Again(); } } base.Update(); }
        protected override void Shape(Kit k, LandWorld world)
        {
            float hx = half.x, hz = half.y; Vector3 P(float x, float z, float lift) => On(world, x, z, lift); int nx = Mathf.Max(2, Mathf.CeilToInt(hx * 2 / 3.6f)), nz = Mathf.Max(2, Mathf.CeilToInt(hz * 2 / 3.6f)); int soil = crop == Crop.Grass || crop == Crop.Hay ? Kit.Green : crop == Crop.Fallow ? Kit.Oak : Kit.Brown; float grow = season < 0 ? .75f : crop == Crop.Orchard || crop == Crop.Hops ? .9f : season == 9 ? .25f : .38f + season * .078f;
            var g = new Vector3[nx + 1, nz + 1]; for (int i = 0; i <= nx; i++) for (int j = 0; j <= nz; j++) g[i, j] = P(-hx + hx * 2 * i / nx, -hz + hz * 2 * j / nz, i == 0 || j == 0 || i == nx || j == nz ? .015f : .07f); for (int i = 0; i < nx; i++) for (int j = 0; j < nz; j++) k.Quad(g[i, j], g[i, j + 1], g[i + 1, j + 1], g[i + 1, j], soil);
            Vector3 G(float x, float z, float up) { float u = Mathf.Clamp((x + hx) / (hx * 2) * nx, 0, nx - .001f), v = Mathf.Clamp((z + hz) / (hz * 2) * nz, 0, nz - .001f); int i = (int)u, j = (int)v; var p = Vector3.Lerp(Vector3.Lerp(g[i, j], g[i + 1, j], u - i), Vector3.Lerp(g[i, j + 1], g[i + 1, j + 1], u - i), v - j); p.x = x; p.z = z; p.y += up; return p; }
            void Rows(float gap, float wide, float tall, int side, int top) { int steps = Mathf.Max(2, Mathf.CeilToInt(hx * 2 / 4.5f)); int row = 0; for (float z = -hz + gap; z < hz - gap * .5f; z += gap, row++) for (int i = 0; i < steps; i++) { float x0 = -hx + .8f + (hx * 2 - 1.6f) * i / steps, x1 = -hx + .8f + (hx * 2 - 1.6f) * (i + 1) / steps, h = tall * (.88f + (i * 7 + row * 5) % 5 * .05f), w = wide / 2; Vector3 a = G(x0, z - w, 0), b = G(x1, z - w, 0), c = G(x0, z - w * .5f, h), d = G(x1, z - w * .5f, h), e = G(x0, z + w * .5f, h), f = G(x1, z + w * .5f, h), m = G(x0, z + w, 0), n = G(x1, z + w, 0); k.Quad(a, c, d, b, side); k.Quad(c, e, f, d, top); k.Quad(e, m, n, f, side); if (i == 0) k.Quad(m, e, c, a, side); if (i == steps - 1) k.Quad(b, d, f, n, side); } }
            switch (crop)
            {
                case Crop.Wheat: Rows(1.25f, 1, 1 * grow, grow < .6f ? Kit.Green : Kit.Gold, grow < .6f ? Kit.Green : Kit.Straw); break;
                case Crop.Rye: Rows(1.25f, .95f, 1.15f * grow, grow < .6f ? Kit.Green : Kit.Sand, grow < .6f ? Kit.Green : Kit.Sand); break;
                case Crop.Barley: Rows(1.25f, 1, .85f * grow, grow < .5f ? Kit.Green : Kit.Straw, grow < .5f ? Kit.Green : Kit.Gold); break;
                case Crop.Hay: Rows(2.2f, 1.3f, .55f * grow, Kit.Green, Kit.Straw); break;
                case Crop.Greens: Rows(1.6f, .8f, .4f * grow + .1f, Kit.Green, Kit.Green); break;
                case Crop.Fallow: Rows(2.4f, 1.1f, .16f, Kit.Brown, Kit.Oak); break;
                case Crop.Herbs: Rows(1.8f, 1, .45f * grow + .1f, Kit.Green, Kit.Plum); break;
                case Crop.Orchard: for (float x = -hx + 2; x < hx - 1; x += 3.4f) for (float z = -hz + 2; z < hz - 1; z += 3) { var p = G(x, z, .5f); k.Ball(p.x, p.y, p.z, 1.5f, 1.15f, 1.4f, Kit.Green, 7, 4); k.Ball(p.x + .4f, p.y + .35f, p.z + .35f, .3f, .28f, .3f, Kit.Red, 5, 3); k.Ball(p.x - .45f, p.y + .2f, p.z - .4f, .3f, .28f, .3f, Kit.Red, 5, 3); } break;
                case Crop.Hops: for (float x = -hx + 2; x < hx - 1; x += 2.6f) for (float z = -hz + 2; z < hz - 1; z += 2.4f) { var p = G(x, z, 0); k.Box(p.x, p.y + 1.4f, p.z, .08f, 2.9f, .08f, Kit.Wood); k.Tube(p.x, p.y + 1.25f, p.z, .34f, 2.1f, Kit.Green, 6, .18f); } break;
            }
            if (!fenced) return; void Run(float x0, float z0, float x1, float z1) { float l = Mathf.Abs(x1 - x0) + Mathf.Abs(z1 - z0); int n = Mathf.Max(1, Mathf.RoundToInt(l / 2.6f)); for (int i = 0; i <= n; i++) { var p = G(Mathf.Lerp(x0, x1, (float)i / n), Mathf.Lerp(z0, z1, (float)i / n), 0); k.Box(p.x, p.y + .55f, p.z, .13f, 1.3f, .13f, Kit.Wood); if (i == n) break; var q = G(Mathf.Lerp(x0, x1, (i + 1f) / n), Mathf.Lerp(z0, z1, (i + 1f) / n), 0); foreach (float y in new[] { .5f, .95f }) k.Beam(p + Vector3.up * y, q + Vector3.up * y, .06f, Kit.Oak, .11f); } }
            Run(-hx, -hz, hx, -hz); Run(-hx, -hz, -hx, hz); Run(hx, -hz, hx, hz); Run(-hx, hz, -1.8f, hz); Run(1.8f, hz, hx, hz);
        }
    }
}
