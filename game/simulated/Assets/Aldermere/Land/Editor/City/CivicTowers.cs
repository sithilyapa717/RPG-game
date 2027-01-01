using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    // The round towers of the city wall. You go in at street level, climb round the wall inside, and come out on a roofed lookout
    // that opens onto the wall walk on both sides. Angles are in degrees from the outside (+z) towards +x. Ramparts.cs knows the same stairs.
    public static partial class Civic
    {
        const float TowerOut = 3.8f, TowerIn = 3.38f, StairIn = 2f, WalkY = 7.5f;
        public static void WallTower(Place p) => Tower(p, 3.7f, 3.7f, 213, 600, 122);          // on a nearly straight stretch
        public static void WallTowerB(Place p) => Tower(p, 10.2f, 10.2f, 213, 600, 122);       // at a corner
        public static void WallTowerC(Place p) => Tower(p, 23, 23, 213, 807, 273);             // at the sharp corner, with a longer stair
        public static void WallTowerD(Place p) => Tower(p, 0, null, 213, 600, 122);            // where the wall begins
        public static void WallTowerE(Place p) => Tower(p, null, 0, 213, 600, 122);            // where it ends
        public static void WatchTower(Place p) => Tower(p, null, null, 213, 600, 122);         // stands alone

        static Vector3 Round(float r, float angle, float y) => new Vector3(r * Mathf.Sin(angle * Mathf.Deg2Rad), y, r * Mathf.Cos(angle * Mathf.Deg2Rad));
        // A piece of a round wall or floor.
        static void Arc(Kit k, float r0, float r1, float y0, float y1, float from, float to, int c, bool solid = true, bool ends = true, float foot = 0)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((to - from) / 26)); for (int i = 0; i < n; i++)
            {
                float a = Mathf.Lerp(from, to, i / (float)n), b = Mathf.Lerp(from, to, (i + 1) / (float)n), half = (b - a) / 2, mid = (a + b) / 2;
                Vector3 P(float r, float t, float y) => Round(r, t, y);
                k.Quad(P(r1 + foot, a, y0), P(r1 + foot, b, y0), P(r1, b, y1), P(r1, a, y1), c); if (r0 > .01f) k.Quad(P(r0, b, y0), P(r0, a, y0), P(r0, a, y1), P(r0, b, y1), c);
                k.Quad(P(r0, a, y1), P(r1, a, y1), P(r1, b, y1), P(r0, b, y1), c); k.Quad(P(r0, b, y0), P(r1, b, y0), P(r1, a, y0), P(r0, a, y0), c);
                if (ends && i == 0) k.Quad(P(r0, a, y0), P(r1, a, y0), P(r1, a, y1), P(r0, a, y1), c); if (ends && i == n - 1) k.Quad(P(r1, b, y0), P(r0, b, y0), P(r0, b, y1), P(r1, b, y1), c);
                if (!solid) continue; float cos = Mathf.Cos(half * Mathf.Deg2Rad); var at = Round((r0 + r1) / 2 * cos, mid, (y0 + y1) / 2); k.Solid(at.x, at.y, at.z, 2 * r1 * Mathf.Sin(half * Mathf.Deg2Rad), y1 - y0, (r1 - r0) * cos, Quaternion.Euler(0, mid, 0));
            }
        }
        static void Tower(Place p, float? next, float? before, float stairFrom, float stairTo, float holeFrom)
        {
            var k = p.K; p.Size(4, 4); const float wide = 26; const int sides = 14; const float slice = 360f / sides;
            var gaps = new List<(float A, float B)>(); if (next != null) gaps.Add((90 + next.Value - wide, 90 + next.Value + wide)); if (before != null) gaps.Add((270 - before.Value - wide, 270 - before.Value + wide));
            if (Plain)
            {
                k.Tube(0, 3.75f, 0, TowerOut, 9.5f, StonePale, 9); k.Tube(0, 9.3f, 0, 3.1f, 1.6f, Dark, 6); k.Tube(0, 11.55f, 0, 4.5f, 2.9f, Rust, 9, 0); using (k.In(Vector3.zero, 180)) Panel(k, 0, 1.2f, 3.86f, 1.3f, 2.4f, Dark); return;
            }
            // ---- the round wall, with a doorway to the town and slits to the fields ----
            for (int i = 0; i < sides; i++)
            {
                float mid = i * slice, a = mid - slice / 2, b = mid + slice / 2; if (i == 7) { Arc(k, TowerIn, TowerOut, 2.42f, WalkY - .2f, a, b, StonePale); float jamb = 2.2f; Arc(k, TowerIn, TowerOut, -1, 2.42f, a, a + jamb, StoneLight); Arc(k, TowerIn, TowerOut, -1, 2.42f, b - jamb, b, StoneLight); continue; }
                if (i % 2 == 0) { Arc(k, TowerIn, TowerOut, -1, WalkY - .2f, a, b, StonePale, ends: false); continue; }
                const float slit = 1.7f; Arc(k, TowerIn, TowerOut, -1, WalkY - .2f, a, mid - slit, StonePale); Arc(k, TowerIn, TowerOut, -1, WalkY - .2f, mid + slit, b, StonePale); float low = i % 4 == 1 ? 1.5f : 4.7f; Arc(k, TowerIn, TowerOut, -1, low, mid - slit, mid + slit, StonePale); Arc(k, TowerIn, TowerOut, low + 1.25f, WalkY - .2f, mid - slit, mid + slit, StonePale); Arc(k, TowerOut, TowerOut + .05f, low - .16f, low, mid - 5, mid + 5, StoneLight, false);
            }
            // The bands bend at the same corners as the wall behind them.
            Arc(k, TowerOut - .05f, TowerOut + .12f, -1, 1.15f, -6.5f * slice, 6.5f * slice, Stone, false, true, .14f); Arc(k, TowerOut - .05f, TowerOut + .16f, 3.86f, 4.02f, -7.5f * slice, 6.5f * slice, StoneLight, false, false);
            Arc(k, TowerOut - .05f, TowerOut + .22f, 6.95f, WalkY - .16f, .5f * slice, 14.5f * slice, StoneLight, false, false, -.2f);
            // ---- the door stands open against the wall ----
            using (k.In(Round(3.95f, 180 + slice / 2 - 1.2f, 0), 180 + 62)) { k.Box(.55f, 1.17f, 0, 1.1f, 2.3f, .09f, Oak); foreach (float y in new[] { .45f, 1.85f }) k.Box(.55f, y, .055f, 1.04f, .1f, .03f, Iron); k.Solid(.55f, 1.17f, 0, 1.1f, 2.3f, .12f); }
            using (k.In(V(0, 0, 0), 180)) { k.Box(0, 2.5f, 3.86f, 1.9f, .2f, .3f, StoneLight); Light(p, 1.25f, 2.35f, 4.15f, .62f); k.Box(1.25f, 2.05f, 3.8f, .07f, .07f, .78f, Iron); k.Beam(V(1.25f, 1.72f, 3.62f), V(1.25f, 2.03f, 4.1f), .05f, Iron); }
            // ---- ground floor ----
            k.Tube(0, -.49f, 0, TowerIn + .1f, 1, StoneDark, sides); k.Solid(0, -.49f, 0, 5.2f, 1, 5.2f); foreach (int e in Both) k.Solid(0, -.49f, 0, 6.9f, 1, 2.6f, Quaternion.Euler(0, 45 + 45 * e, 0));
            Table(k, 0, 0, 0, 1.3f, .8f, .8f, Oak); Papers(k, .2f, .81f, 0); foreach (int e in Both) k.Wall(e * 1.02f, .23f, 0, .36f, .46f, .36f, Wood);
            Light(p, 0, 3.1f, 0, .7f); k.Box(0, 5.4f, 0, .05f, 3.9f, .05f, Iron);
            // ---- the stair that winds up along the wall ----
            int n = Mathf.RoundToInt((stairTo - stairFrom) / 9.45f); float turn = (stairTo - stairFrom) / n, rise = WalkY / n;
            for (int i = 0; i < n; i++)
            {
                float a = stairFrom + turn * i, top = rise * (i + 1); Arc(k, StairIn, TowerIn + .02f, Mathf.Max(0, top - .3f), top, a, a + turn, i % 2 == 0 ? StoneLight : StonePale, false);
                if (i % 2 == 1) k.Beam(Round(StairIn + .06f, a + turn / 2, top - .1f), Round(StairIn + .06f, a + turn / 2, top + .95f), .07f, Iron); k.Beam(Round(StairIn + .06f, a, top - rise * .5f + .95f), Round(StairIn + .06f, a + turn, top + rise * .5f + .95f), .08f, Timber);
            }
            int m = Mathf.CeilToInt((stairTo - stairFrom) / 14); float part = (stairTo - stairFrom) / m, half = part / 2 * Mathf.Deg2Rad, step = 2 * 2.69f * Mathf.Sin(half), slope = Mathf.Atan2(WalkY / m, step);
            for (int i = 0; i < m; i++)
            {
                float a = stairFrom + part * (i + .5f), y = WalkY * (i + .5f) / m; var c = Round(2.69f, a, y); var q = Quaternion.Euler(0, a, 0) * Quaternion.Euler(0, 0, slope * Mathf.Rad2Deg); var at = c - q * Vector3.up * .1f; k.Solid(at.x, at.y, at.z, 2 * TowerIn * Mathf.Sin(half) / Mathf.Cos(slope) + .06f, .2f, TowerIn - StairIn + .04f, q);
                var r = Round(StairIn + .03f, a, y + .5f); k.Solid(r.x, r.y, r.z, 2 * StairIn * Mathf.Sin(half) + .04f, 1, .07f, Quaternion.Euler(0, a, 0));
            }
            // ---- the lookout ----
            float holeTo = stairTo; while (holeTo - holeFrom > 360) holeTo -= 360; Arc(k, 0, StairIn + .02f, WalkY - .17f, WalkY - .01f, 0, 360, Plank, false, false); for (int e = 0; e < 6; e++) k.Solid(0, WalkY - .09f, 0, 3.88f, .16f, 1.05f, Quaternion.Euler(0, e * 30, 0)); // no corner reaches over the stair
            Arc(k, StairIn, TowerIn + .1f, WalkY - .17f, WalkY - .01f, holeTo, holeFrom + 360, Plank);
            Railing(holeFrom, holeTo - 1); void Railing(float a, float b) { int count = Mathf.CeilToInt((b - a) / 20); for (int i = 0; i < count; i++) { float u = Mathf.Lerp(a, b, i / (float)count), v = Mathf.Lerp(a, b, (i + 1) / (float)count); k.Beam(Round(StairIn - .03f, u, WalkY + 1), Round(StairIn - .03f, v, WalkY + 1), .09f, Timber); k.Beam(Round(StairIn - .03f, u, WalkY), Round(StairIn - .03f, u, WalkY + 1), .09f, Timber); var c = Round((StairIn - .03f) * Mathf.Cos((v - u) / 2 * Mathf.Deg2Rad), (u + v) / 2, WalkY + .5f); k.Solid(c.x, c.y, c.z, 2 * StairIn * Mathf.Sin((v - u) / 2 * Mathf.Deg2Rad), 1, .09f, Quaternion.Euler(0, (u + v) / 2, 0)); } }
            { var a = Round(StairIn, holeFrom - 1, WalkY); var b = Round(TowerIn, holeFrom - 1, WalkY); k.Beam(a + Vector3.up, b + Vector3.up, .09f, Timber); k.Beam(b, b + Vector3.up, .09f, Timber); var c = (a + b) / 2; k.Solid(c.x, WalkY + .5f, c.z, .09f, 1, TowerIn - StairIn, Quaternion.Euler(0, holeFrom - 1, 0)); }
            // Breastwork all round, except where the wall walk comes in.
            var walls = new List<(float A, float B)>(); gaps.Sort((x, y) => x.A.CompareTo(y.A)); if (gaps.Count == 0) walls.Add((0, 360)); else for (int i = 0; i < gaps.Count; i++) walls.Add((gaps[i].B, i + 1 < gaps.Count ? gaps[i + 1].A : gaps[0].A + 360));
            foreach (var (a, b) in walls)
            {
                Arc(k, TowerIn + .08f, TowerOut + .2f, WalkY - .2f, 8.45f, a, b, StoneLight); int posts = Mathf.Max(1, Mathf.RoundToInt((b - a) / 52)); for (int i = 0; i <= posts; i++) { if (walls.Count == 1 && gaps.Count == 0 && i == posts) break; float t = Mathf.Lerp(a + (gaps.Count == 0 ? 0 : 3), b - (gaps.Count == 0 ? 0 : 3), i / (float)posts); k.Beam(Round(3.72f, t, 8.4f), Round(3.72f, t, 10.15f), .2f, Timber); }
                int teeth = Mathf.Max(1, Mathf.RoundToInt((b - a) / 24)); for (int i = 0; i < teeth; i++) { float t = Mathf.Lerp(a, b, (i + .5f) / teeth), front = Mathf.Repeat(t + 180, 360) - 180; if (Mathf.Abs(front) > 82) continue; Arc(k, TowerIn + .1f, TowerOut + .18f, 8.45f, 9.12f, t - 6.6f, t + 6.6f, StoneLight); Arc(k, TowerIn + .06f, TowerOut + .23f, 9.12f, 9.24f, t - 7.2f, t + 7.2f, StonePale, false); }
            }
            Arc(k, 3.55f, 3.9f, 10, 10.2f, 0, 360, Timber, false, false); k.Tube(0, 11.6f, 0, 4.5f, 2.9f, Rust, sides, 0); Arc(k, .3f, 4.4f, 10.13f, 10.16f, 0, 360, Wood, false, false); k.Tube(0, 13.1f, 0, .13f, .5f, Brass, 6, 0); for (int i = 0; i < 4; i++) k.Beam(Round(3.6f, i * 45, 10.1f), Round(3.6f, i * 45 + 180, 10.1f), .16f, Timber); Light(p, 0, 10, 0, .6f);
        }
    }
}
