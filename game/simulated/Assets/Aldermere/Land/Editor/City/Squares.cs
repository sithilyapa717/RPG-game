using System;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static Aldermere.Town.Editing.Models.Rural;

namespace Aldermere.Town.Editing.Models
{
    /// What stands on the squares of the city: the knight, four kinds of market stall, and the first gate of the town.
    public static class CitySquares
    {
        // ---------- market stalls ----------
        // Counter to the street, the seller behind it, and the back open so that goods can come in.
        static void Counter(Place p, int cloth)
        {
            var k = p.K; p.Size(1.9f, 1.3f); foreach (int s in new[] { -1, 1 }) { Post(k, s * 1.68f, .78f, 2.42f, .11f); Post(k, s * 1.68f, -1.02f, 2.42f, .11f); k.Box(s * 1.68f, 2.3f, -.12f, .08f, .1f, 1.9f, Oak); k.Solid(s * 1.68f, 1, .78f, .14f, 2, .14f); k.Solid(s * 1.68f, 1, -1.02f, .14f, 2, .14f); if (!Plain) k.Beam(V(s * 1.68f, 1.9f, .78f), V(s * 1.34f, 2.28f, .78f), .06f, Oak); }
            k.Box(0, 2.36f, .78f, 3.5f, .1f, .09f, Oak); k.Box(0, 2.36f, -1.02f, 3.5f, .1f, .09f, Oak);
            k.Box(0, .88f, .34f, 3.24f, .07f, .78f, Plank); k.Box(0, .17f, .62f, 3.02f, 1.34f, .05f, Oak); foreach (int s in new[] { -1, 1 }) k.Box(s * 1.53f, .13f, .33f, .06f, 1.44f, .6f, Wood); k.Solid(0, .45f, .34f, 3.24f, .92f, .74f);
            if (Plain) return; for (int i = 0; i < 6; i++) k.Box(-1.29f + i * .516f, .4f, .655f, .48f, .8f, .02f, i % 3 == 1 ? Plank : Wood); k.Box(0, .79f, .66f, 3.24f, .12f, .05f, Wood); for (int i = 0; i < 11; i++) k.Box(-1.5f + i * .3f, .74f, .69f, .3f, .2f - i % 2 * .05f, .015f, i % 2 == 0 ? cloth : Cream); // a strip of the awning's cloth along the edge
        }
        static void Places(Place p) { p.Stand("work", 0, -.75f, 0); p.Stand("visit", -.72f, 1.28f, 180); p.Stand("visit", .72f, 1.28f, 180); }
        // Strips of cloth from back to front with a little gap of shade between them, and flaps along the edge.
        static void Cloth(Kit k, float x0, float x1, int n, Func<float, Vector3[]> line, int colour, int other, float flap, bool pointed)
        {
            float w = (x1 - x0) / n; for (int i = 0; i < n; i++)
            {
                int c = i % 2 == 0 ? colour : other; Vector3[] a = line(x0 + w * i), b = line(x0 + w * (i + 1)); for (int j = 0; j + 1 < a.Length; j++) { k.Quad(a[j], a[j + 1], b[j + 1], b[j], c); k.Quad(a[j], b[j], b[j + 1], a[j + 1], c); }
                if (Plain || flap <= 0) continue; foreach (int end in new[] { 0, 1 }) { Vector3 e = end == 0 ? a[0] : a[a.Length - 1], f = end == 0 ? b[0] : b[b.Length - 1], lowE = e + Vector3.down * flap * (pointed ? .45f : 1), lowF = f + Vector3.down * flap * (pointed ? .45f : 1), tip = (e + f) / 2 + Vector3.down * flap; k.Quad(e, f, lowF, lowE, c); k.Quad(e, lowE, lowF, f, c); if (pointed) { k.Tri(lowE, lowF, tip, c); k.Tri(lowE, tip, lowF, c); } }
            }
        }
        static void Board(Kit k, float x, float y, int colour) { if (Plain) return; k.Box(x, y, .8f, .34f, .24f, .02f, Ink); k.Box(x, y, .795f, .4f, .3f, .015f, Plank); foreach (int e in new[] { -1, 1 }) k.Box(x + e * .15f, (y + .12f + 2.32f) / 2, .795f, .014f, 2.2f - y, .014f, Sand); for (int i = 0; i < 3; i++) k.Box(x - .03f + i % 2 * .03f, y + .06f - i * .06f, .812f, .2f - i * .04f, .018f, .006f, i == 0 ? colour : Cream); }

        /// Vegetables, under a plain slope of red and cream.
        public static void StallA(Place p)
        {
            Counter(p, Red); var k = p.K; Cloth(k, -1.95f, 1.95f, 13, x => new[] { V(x, 2.98f, -1.16f), V(x, 2.74f, -.3f), V(x, 2.4f, 1.16f) }, Red, Cream, .22f, false); foreach (int s in new[] { -1, 1 }) Post(k, s * 1.68f, -1.02f, 2.92f, .1f, Wood, 2.3f); k.Box(0, 2.92f, -1.06f, 3.6f, .07f, .07f, Oak);
            for (int i = 0; i < 4; i++) { float x = -1.2f + i * .8f; using (k.In(Matrix4x4.TRS(V(x, .95f, .36f), Q(14, 0, 0), Vector3.one))) { k.Box(0, .02f, 0, .72f, .03f, .6f, Plank); if (!Plain) { foreach (int s in new[] { -1, 1 }) { k.Box(s * .35f, .07f, 0, .025f, .12f, .6f, Oak); k.Box(0, .07f, s * .29f, .72f, .12f, .025f, Oak); } } switch (i) { case 0: Fruit(k, 0, .04f, 0, 3, 2, .22f, .23f, Green, 1, .9f, 47); break; case 1: Fruit(k, 0, .04f, 0, 4, 3, .16f, .15f, Red, 2, .95f, Gold); break; case 2: for (int n = 0; n < (Plain ? 0 : 9); n++) k.Tube(-.28f + n * .07f, .08f, .02f + n % 2 * .05f, .026f, .36f, Orange, 4, .006f, Q(90, 0, 0)); if (Plain) k.Box(0, .07f, 0, .64f, .07f, .5f, Orange); break; default: Fruit(k, 0, .04f, 0, 4, 2, .165f, .18f, Straw, 4, .8f, Brown); break; } } }
            Basket(k, -1.2f, 0, -.35f, .24f, .34f, Green); k.Sack(1.2f, 0, -.3f, Sand); if (!Plain) { Fruit(k, -1.2f, .33f, -.35f, 2, 2, .16f, .17f, Green, 7); for (int i = 0; i < 4; i++) { float x = -.9f + i * .6f; k.Box(x, 2.24f, .74f, .015f, .2f, .015f, Sand); for (int n = 0; n < 3; n++) k.Box(x + (n - 1) * .03f, 2.1f - n * .07f, .74f, .065f, .065f, .065f, i % 2 == 0 ? White : Rust, Q(35, 45 + n * 30, 0)); } } // onions and garlic on strings
            Board(k, 1.36f, 1.5f, Green); Places(p);
        }
        /// Bread and cheese, under a little gable of blue and white.
        public static void StallB(Place p)
        {
            Counter(p, Navy); var k = p.K; Cloth(k, -1.95f, 1.95f, 13, x => new[] { V(x, 2.44f, -1.2f), V(x, 3.04f, -.12f), V(x, 2.4f, 1.14f) }, Navy, White, .2f, true); k.Box(0, 2.98f, -.12f, 3.7f, .07f, .07f, Oak); foreach (int s in new[] { -1, 1 }) k.Box(s * 1.68f, 2.66f, -.12f, .08f, .66f, .08f, Oak);
            k.Box(-.82f, 1, .34f, 1.3f, .18f, .64f, Wood); k.Box(-.82f, 1.17f, .22f, 1.3f, .17f, .36f, Wood); if (Plain) { k.Box(-.82f, 1.3f, .3f, 1.1f, .2f, .5f, Rust); k.Tube(.8f, 1.02f, .34f, .3f, .24f, Straw, 7); } else
            {
                for (int i = 0; i < 4; i++) { Loaf(k, -1.3f + i * .32f, 1.09f, .52f, 74 + i * 8, .28f, .15f); Loaf(k, -1.3f + i * .32f, 1.255f, .24f, 90, .3f, .17f); } for (int i = 0; i < 5; i++) k.Tube(-.1f + i * .075f, 1.16f, .22f, .03f, .5f, Rust, 5, .022f, Q(0, 0, 8 + i * 5)); Basket(k, .06f, .915f, .22f, .2f, .22f, Brown);
                Cheese(k, .58f, .915f, .3f, .2f, .15f, Straw, false); Cheese(k, .58f, 1.065f, .3f, .17f, .12f, Gold, false); Cheese(k, 1.02f, .915f, .24f, .22f, .17f, Lit, true); Cheese(k, 1.36f, .915f, .5f, .13f, .1f, Cream, false); k.Box(.98f, .93f, .58f, .3f, .03f, .16f, Oak); k.Box(1, .95f, .58f, .22f, .008f, .03f, Steel); k.Box(.86f, .95f, .58f, .09f, .02f, .03f, Wood);
                for (int i = 0; i < 3; i++) { k.Box(.5f + i * .42f, 2.26f, .74f, .012f, .2f, .012f, Sand); k.Ball(.5f + i * .42f, 2.07f, .74f, .13f, .2f, .13f, i == 1 ? Sand : Lit, 6, 4); }
            }
            k.Barrel(1.3f, 0, -.34f, .25f, .7f); Basket(k, -1.25f, 0, -.36f, .25f, .4f, Brown); Board(k, -1.36f, 1.5f, Gold); Places(p);
        }
        static void Loaf(Kit k, float x, float y, float z, float turn, float l, float h) { using (k.In(V(x, y, z), turn)) { k.Ball(0, h * .42f, 0, h * 1.25f, h, l, Rust, 6, 4); foreach (int i in new[] { -1, 1 }) k.Box(0, h * .87f, i * l * .13f, h * .7f, .012f, .02f, Sand, Q(0, 24, 0)); } }
        static void Cheese(Kit k, float x, float y, float z, float r, float h, int colour, bool cut)
        {
            if (!cut) { k.Tube(x, y + h / 2, z, r, h, colour, 11); k.Tube(x, y + h + .002f, z, r * .8f, .004f, Sand, 11); return; } const int n = 11; for (int i = 0; i < n - 2; i++) { float a = i * Mathf.PI * 2 / n, b = (i + 1) * Mathf.PI * 2 / n; Vector3 A = V(x + Mathf.Sin(a) * r, y, z + Mathf.Cos(a) * r), B = V(x + Mathf.Sin(b) * r, y, z + Mathf.Cos(b) * r), C = V(x, y + h, z), up = Vector3.up * h; k.Quad(A, B, B + up, A + up, colour); k.Quad(B, A, A + up, B + up, colour); k.Tri(C, A + up, B + up, colour); if (i == 0) { k.Quad(V(x, y, z), A, A + up, C, Cream); k.Quad(A, V(x, y, z), C, A + up, Cream); } if (i == n - 3) { k.Quad(B, V(x, y, z), C, B + up, Cream); k.Quad(V(x, y, z), B, B + up, C, Cream); } }
        }
        /// Cloth and ribbons, under a pointed tent of gold and plum.
        public static void StallC(Place p)
        {
            Counter(p, Gold); var k = p.K; var tip = V(0, 3.42f, -.02f); float[] xs = { -1.95f, -1.3f, -.65f, 0, .65f, 1.3f, 1.95f }, zs = { -1.18f, -.38f, .36f, 1.14f }; void Side(Vector3 a, Vector3 b, int c) { var m = Vector3.Lerp(a, tip, .55f) + Vector3.down * .1f; var n = Vector3.Lerp(b, tip, .55f) + Vector3.down * .1f; k.Quad(a, m, n, b, c); k.Quad(a, b, n, m, c); k.Tri(m, tip, n, c); k.Tri(m, n, tip, c); if (Plain) return; var d = Vector3.down * .1f; k.Quad(a, b, b + d, a + d, c); k.Quad(a, a + d, b + d, b, c); var low = (a + b) / 2 + Vector3.down * .22f; k.Tri(a + d, b + d, low, c); k.Tri(a + d, low, b + d, c); }
            for (int i = 0; i < 6; i++) { Side(V(xs[i + 1], 2.42f, 1.14f), V(xs[i], 2.42f, 1.14f), i % 2 == 0 ? Gold : Plum); Side(V(xs[i], 2.42f, -1.18f), V(xs[i + 1], 2.42f, -1.18f), i % 2 == 0 ? Gold : Plum); } for (int i = 0; i < 3; i++) { Side(V(-1.95f, 2.42f, zs[i + 1]), V(-1.95f, 2.42f, zs[i]), i % 2 == 0 ? Plum : Gold); Side(V(1.95f, 2.42f, zs[i]), V(1.95f, 2.42f, zs[i + 1]), i % 2 == 0 ? Plum : Gold); }
            Log(k, V(0, 2.4f, -.02f), V(0, 3.62f, -.02f), .035f, Oak, 6); k.Box(0, 2.38f, -.02f, 3.4f, .08f, .08f, Oak); k.Ball(0, 3.66f, -.02f, .13f, .13f, .13f, Brass, 6, 4);
            int[] bolts = { Teal, Rust, Cream, Navy, Green, Plum }; for (int i = 0; i < 6; i++) { float x = -1.28f + i * .34f; k.Tube(x, 1.03f, .36f, .095f, .66f, bolts[i], 7, .095f, Q(90, 0, 0)); if (Plain) continue; k.Tube(x, 1.03f, .36f, .03f, .7f, Plank, 5, .03f, Q(90, 0, 0)); if (i < 5) k.Tube(x + .17f, 1.2f, .36f, .09f, .62f, bolts[(i + 3) % 6], 7, .09f, Q(90, 0, 0)); }
            if (!Plain)
            {
                k.Box(1.18f, .955f, .36f, .62f, .08f, .46f, White); k.Box(1.18f, 1.03f, .36f, .58f, .07f, .44f, Teal); k.Box(1.16f, 1.1f, .36f, .56f, .07f, .44f, Sand); for (int i = 0; i < 9; i++) k.Box(-1.2f + i * .3f, 2.08f - i % 3 * .05f, .74f, .035f, .46f + i % 3 * .1f, .008f, new[] { Red, Gold, Teal, Plum, Green }[i % 5]); k.Box(0, 2.32f, .74f, 2.9f, .03f, .03f, Plank); // ribbons
                k.Box(0, 1.5f, -1.05f, 1, 1.5f, .025f, Teal); for (int i = -1; i <= 1; i++) k.Box(i * .3f, 1.5f, -1.035f, .05f, 1.5f, .008f, Gold); k.Box(.5f, .945f, .6f, .7f, .018f, .035f, Brass); // the measure lies ready
            }
            Places(p);
        }
        /// Pots and small tools, under a round cover of green and sand.
        public static void StallD(Place p)
        {
            Counter(p, Green); var k = p.K; Cloth(k, -1.95f, 1.95f, 9, x => { var l = new Vector3[8]; for (int i = 0; i < 8; i++) { float a = (-82 + i * 164f / 7) * Mathf.Deg2Rad; l[i] = V(x, 2.3f + Mathf.Cos(a) * .72f, -.02f + Mathf.Sin(a) * 1.18f); } return l; }, Green, Sand, 0, false); foreach (float x in new[] { -1.9f, 0, 1.9f }) for (int i = 0; i < (Plain ? 0 : 6); i++) { float a = (-80 + i * 26.6f) * Mathf.Deg2Rad, b = (-80 + (i + 1) * 26.6f) * Mathf.Deg2Rad; k.Beam(V(x, 2.28f + Mathf.Cos(a) * .7f, -.02f + Mathf.Sin(a) * 1.15f), V(x, 2.28f + Mathf.Cos(b) * .7f, -.02f + Mathf.Sin(b) * 1.15f), .04f, Oak); } foreach (int s in new[] { -1, 1 }) k.Beam(V(s * 1.68f, 2.38f, -1.02f), V(s * 1.9f, 2.44f, -1.13f), .05f, Oak);
            for (int i = 0; i < 5; i++) Jar(k, -1.3f + i * .36f, .915f, .22f + i % 2 * .06f, .15f + i % 3 * .03f, i % 2 == 0 ? Clay : i == 1 ? Teal : Brick); if (!Plain)
            {
                for (int i = 0; i < 3; i++) Jar(k, -1.16f + i * .34f, .915f, .56f, .1f, i % 2 == 0 ? Cream : Clay); for (int i = 0; i < 2; i++) k.Tube(.1f, .94f + i * .035f, .56f, .1f, .032f, i == 0 ? Clay : Cream, 8, .13f);
                k.Box(1, .935f, .36f, 1.1f, .03f, .62f, Navy); k.Box(.62f, .965f, .36f, .03f, .03f, .42f, Plank); k.Box(.62f, .98f, .54f, .17f, .06f, .05f, Iron); k.Box(.82f, .96f, .42f, .05f, .014f, .3f, Steel); k.Box(.82f, .965f, .2f, .045f, .03f, .14f, Wood); foreach (int s in new[] { -1, 1 }) k.Box(1.03f, .965f, .36f, .025f, .018f, .44f, Iron, Q(0, s * 9, 0)); for (int i = 0; i < 4; i++) k.Box(1.22f + i * .075f, .962f, .34f + i % 2 * .03f, .028f, .018f, .26f + i % 2 * .07f, i % 2 == 0 ? Iron : Steel); for (int i = 0; i < 4; i++) k.Box(1.3f + R(5, i) * .2f, .958f, .56f + R(6, i) * .08f, .012f, .012f, .07f, Iron, Q(0, R(7, i) * 180, 0));
                for (int i = 0; i < 6; i++) { float x = -1.2f + i * .48f; k.Box(x, 2.2f, .74f, .015f, .24f, .015f, Iron); if (i % 2 == 0) { k.Tube(x, 2, .74f, .1f, .12f, Iron, 7, .13f); k.Box(x, 2.1f, .74f, .22f, .012f, .012f, Iron); } else { k.Box(x, 1.97f, .74f, .03f, .24f, .02f, Plank); k.Tube(x, 1.84f, .74f, .07f, .03f, Brass, 6, .05f); } }
            }
            k.Crate(-1.2f, 0, -.42f, .46f); Jar(k, 1.25f, 0, -.36f, .26f, Brick); Board(k, 1.36f, 1.5f, Clay); Places(p);
        }
        static void Jar(Kit k, float x, float y, float z, float r, int colour) { k.Tube(x, y + r * .7f, z, r * .62f, r * 1.4f, colour, 7, r); k.Tube(x, y + r * 1.72f, z, r, r * .64f, colour, 7, r * .55f); if (Plain) return; k.Tube(x, y + r * 2.12f, z, r * .55f, r * .18f, colour, 7, r * .68f); k.Tube(x, y + r * 2.215f, z, r * .5f, .006f, Ink, 7); k.Tube(x, y + r * 1.42f, z, r * 1.015f, r * .1f, Sand, 7); }

        // ---------- the knight ----------
        /// Both hands on the pommel, the point of the sword between the feet. Great flat planes, so that it reads from across the square.
        public static void CityStatue(Place p)
        {
            var k = p.K; p.Size(1.5f, 1.5f); k.Box(0, -.34f, 0, 3, .96f, 3, Stone); k.Box(0, .2f, 0, 2.5f, .18f, 2.5f, StoneLight); k.Box(0, .74f, 0, 1.56f, .94f, 1.56f, Stone); k.Box(0, .35f, 0, 1.8f, .14f, 1.8f, StonePale); k.Box(0, 1.24f, 0, 1.86f, .1f, 1.86f, StoneLight); k.Box(0, 1.345f, 0, 1.68f, .11f, 1.68f, StonePale); k.Solid(0, .1f, 0, 3, .1f, 3); k.Solid(0, 1, 0, 1.8f, 2, 1.8f);
            if (!Plain) { foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Box(a * .74f, .8f, b * .74f, .13f, .78f, .13f, StoneLight); k.Box(0, .8f, .79f, .96f, .46f, .03f, Brass); for (int i = 0; i < 3; i++) k.Box(0, .9f - i * .11f, .808f, .7f - i * .14f, .03f, .012f, Ink); k.Box(0, .8f, -.785f, .9f, .4f, .02f, StonePale); for (int i = 0; i < 5; i++) k.Box(0, .7f + .0f, -.8f, .06f, .44f, .02f, StoneLight, Q(0, 0, -60 + i * 30)); }
            const int body = StonePale, edge = StoneLight, deep = Stone; using (k.In(V(0, 1.4f, 0)))
            {
                foreach (int s in new[] { -1, 1 })
                {
                    using (k.In(V(s * .24f, 0, .02f), s * 14)) { k.Box(0, .07f, .1f, .2f, .14f, .46f, edge); k.Box(0, .16f, .02f, .19f, .2f, .26f, body); k.Box(0, .48f, 0, .2f, .52f, .24f, body, null, 1.18f); k.Box(0, .72f, .05f, .24f, .16f, .26f, edge); k.Box(0, .98f, .01f, .25f, .46f, .29f, body, null, 1.15f); if (!Plain) k.Box(0, .48f, .125f, .05f, .5f, .03f, edge); }
                    // arms bent to the middle, where both hands rest
                    Vector3 sh = V(s * .44f, 1.94f, 0), el = V(s * .5f, 1.5f, .14f), hand = V(s * .06f, 1.33f, .5f); k.Box(s * .43f, 1.97f, 0, .32f, .24f, .36f, edge, Q(0, 0, s * -16), .8f); k.Box(s * .47f, 1.83f, .01f, .27f, .12f, .32f, body, Q(0, 0, s * -10)); k.Beam(sh, el, .19f, body); k.Box(el.x, el.y, el.z, .2f, .2f, .2f, edge, Q(20, s * 30, 0)); k.Beam(el, hand, .17f, body); k.Box(hand.x, hand.y + .01f, hand.z, .15f, .13f, .17f, edge, Q(0, s * 30, 0));
                }
                k.Box(0, 1.26f, .01f, .62f, .2f, .4f, edge, null, .9f); if (!Plain) for (int i = -2; i <= 2; i++) k.Box(i * .135f, 1.13f, .17f - Mathf.Abs(i) * .03f, .12f, .24f, .05f, i % 2 == 0 ? body : edge, Q(-8, 0, 0)); k.Box(0, 1.37f, .01f, .52f, .07f, .36f, deep); k.Box(0, 1.68f, .01f, .5f, .58f, .36f, body, null, 1.28f); k.Box(0, 1.76f, .19f, .36f, .36f, .09f, edge, Q(-6, 0, 0), .7f); k.Box(0, 1.99f, 0, .5f, .1f, .3f, edge);
                if (!Plain) { k.Tube(0, 1.78f, .245f, .09f, .02f, body, 10, .09f, Q(84, 0, 0)); for (int i = 0; i < 5; i++) k.Box(Mathf.Cos((i * 45) * Mathf.Deg2Rad) * .13f, 1.78f + Mathf.Sin(i * 45 * Mathf.Deg2Rad) * .13f, .24f, .06f, .018f, .014f, body, Q(0, 0, i * 45)); } // the rising sun on the breast
                // helmet: open face, brow and cheeks, a low comb
                k.Box(0, 2.1f, 0, .2f, .14f, .2f, deep); k.Box(0, 2.25f, .01f, .24f, .3f, .27f, deep); k.Box(0, 2.3f, -.025f, .3f, .36f, .3f, body, null, .84f); foreach (int s in new[] { -1, 1 }) k.Box(s * .125f, 2.21f, .1f, .07f, .22f, .16f, edge, Q(0, s * -12, 0)); k.Box(0, 2.4f, .1f, .3f, .07f, .17f, edge, Q(12, 0, 0)); k.Box(0, 2.25f, .155f, .04f, .18f, .05f, body); k.Box(0, 2.49f, -.03f, .05f, .12f, .36f, edge);
                // the cloak falls in four straight folds
                for (int i = 0; i < 4; i++) { float x = (i - 1.5f) * .24f; k.Box(x, 1.02f, -.3f - (i % 2) * .05f, .27f, 1.96f, .08f, i % 2 == 0 ? edge : body, Q(5, 0, (i - 1.5f) * -3)); } k.Box(0, 2, -.2f, .74f, .14f, .16f, body);
                // the sword stands on its point
                k.Box(0, .64f, .52f, .115f, 1.22f, .035f, body, null, 1); k.Box(0, .64f, .54f, .03f, 1.1f, .02f, edge); k.Box(0, .03f, .52f, .07f, .08f, .03f, body); k.Box(0, 1.26f, .52f, .56f, .07f, .08f, edge); foreach (int s in new[] { -1, 1 }) k.Box(s * .29f, 1.25f, .52f, .07f, .11f, .1f, body); k.Box(0, 1.4f, .52f, .06f, .24f, .06f, deep); k.Ball(0, 1.53f, .52f, .14f, .13f, .14f, edge, 7, 4);
            }
        }

        // ---------- the old gate ----------
        /// It was the edge of the town once. Now houses stand on both sides of it, moss sits on its ledges and nobody shuts it any more.
        public static void OldGate(Place p)
        {
            var k = p.K; p.Size(4, 1.6f); const float r = 2.6f, spring = 1.4f, d = .78f, top = 5.15f; foreach (int s in new[] { -1, 1 })
            {
                float x = s * 3.3f, high = s < 0 ? 6 : 5.5f; k.Box(x, (high - 1) / 2, 0, 1.38f, high + 1, 2.9f, Stone); k.Box(x, -.1f, 0, 1.4f, 1.8f, 3.16f, StoneDark); k.Box(x, .86f, 0, 1.4f, .12f, 3.06f, StoneLight); k.Solid(x, high / 2, 0, 1.4f, high, 3.1f); if (!Plain)
                {
                    foreach (int z in new[] { -1, 1 }) { foreach (int e in new[] { -1, 1 }) Quoins(k, x + e * .69f, z * 1.45f, .95f, high - .5f, .26f, e, z); for (int i = 0; i < 6; i++) { float a = R(3 + s, i * 4 + z) * .9f - .45f, b = 1.2f + R(9 + s, i * 4 + z) * (high - 2); k.Box(x + a, b, z * 1.455f, .3f + R(i, 2) * .2f, .17f, .05f, i % 3 == 0 ? StoneLight : StoneDark); } k.Box(x, 3.3f, z * 1.456f, .12f, .8f, .05f, Ink); k.Box(x, 2.84f, z * 1.48f, .34f, .1f, .1f, StoneLight); k.Box(x, 3.76f, z * 1.48f, .3f, .1f, .08f, StoneLight); }
                }
            }
            // the left tower kept its roof, the right one its broken teeth
            k.Box(-3.3f, 5.95f, 0, 1.72f, .16f, 3.2f, StoneLight); var ridge = new[] { V(-3.3f, 7.05f, -.75f), V(-3.3f, 7.05f, .75f) }; Vector3 A = V(-4.28f, 6, 1.75f), B = V(-2.32f, 6, 1.75f), C = V(-2.32f, 6, -1.75f), D = V(-4.28f, 6, -1.75f); k.Tri(B, A, ridge[1], Tile); k.Quad(C, B, ridge[1], ridge[0], Tile); k.Tri(D, C, ridge[0], Tile); k.Quad(A, D, ridge[0], ridge[1], Tile); k.Quad(A, B, C, D, Timber); if (!Plain) { k.Beam(ridge[0], ridge[1], .14f, StoneDark); foreach (var (a, b) in new[] { (A, ridge[1]), (B, ridge[1]), (C, ridge[0]), (D, ridge[0]) }) k.Beam(a, b, .1f, StoneDark); for (int i = 1; i < 4; i++) { float t = i / 4f; k.Beam(Vector3.Lerp(C, ridge[0], t) + V(.03f, .02f, 0), Vector3.Lerp(B, ridge[1], t) + V(.03f, .02f, 0), .035f, Brick); k.Beam(Vector3.Lerp(D, ridge[0], t) + V(-.03f, .02f, 0), Vector3.Lerp(A, ridge[1], t) + V(-.03f, .02f, 0), .035f, Brick); } }
            float[] teeth = { .62f, .2f, .5f, .34f }; for (int i = 0; i < 4; i++) foreach (int e in new[] { -1, 1 }) k.Box(3.3f + e * .56f, 5.5f + teeth[(i + (e + 1)) % 4] / 2, -1.15f + i * .77f, .26f, teeth[(i + (e + 1)) % 4], .5f, i % 2 == 0 ? StoneLight : Stone); k.Box(3.3f, 5.52f, 0, 1.4f, .06f, 2.9f, StoneDark);
            // the arch: cut stones with their joints, and the wall over it
            int n = Plain ? 8 : 15; for (int i = 0; i < n; i++)
            {
                float a0 = Mathf.PI * i / n, a1 = Mathf.PI * (i + 1) / n; Vector3 P(float a, float q, float z) => V(-Mathf.Cos(a) * q, spring + Mathf.Sin(a) * q, z); float xa = P(a0, r, 0).x, xb = P(a1, r, 0).x, ya = P(a0, r, 0).y, yb = P(a1, r, 0).y; foreach (int z in new[] { -1, 1 }) { Vector3 q0 = V(xa, ya, z * d), q1 = V(xb, yb, z * d), q2 = V(xb, top, z * d), q3 = V(xa, top, z * d); if (z > 0) k.Quad(q1, q0, q3, q2, Stone); else k.Quad(q0, q1, q2, q3, Stone); }
                k.Quad(V(xa, ya, d), V(xb, yb, d), V(xb, yb, -d), V(xa, ya, -d), StoneDark); if (Plain) continue; float m = (a0 + a1) / 2, l = r * (a1 - a0) * .95f; var c = P(m, r + .19f, 0); bool key = i == n / 2; foreach (int z in new[] { -1, 1 }) k.Box(c.x, c.y + (key ? .05f : 0), z * (d + .03f), key ? .56f : .42f + i % 2 * .06f, l, .12f, key ? StonePale : i % 2 == 0 ? StoneLight : StonePale, Q(0, 0, -m * Mathf.Rad2Deg + 0), 1);
            }
            k.Quad(V(-2.62f, top, d), V(2.62f, top, d), V(2.62f, top, -d), V(-2.62f, top, -d), StoneDark); k.Solid(0, 4.65f, 0, 5.3f, 1.1f, 1.56f); foreach (int s in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) { Vector3 a = V(s * 2.6f, -1, z * d), b = V(s * 2.6f, spring, z * d); } k.Box(0, top + .05f, 0, 5.3f, .14f, 1.74f, StoneLight);
            if (Plain) return; for (int i = 0; i < 6; i++) { float h = .22f + R(31, i) * .34f; k.Box(-2.1f + i * .84f, top + .1f + h / 2, .62f, .5f, h, .28f, i % 2 == 0 ? Stone : StoneLight); if (i % 2 == 0) k.Box(-2.1f + i * .84f, top + .1f + h / 3, -.62f, .5f, h * .7f, .28f, Stone); }
            k.Tube(0, 4.62f, d + .05f, .2f, .05f, StonePale, 12, .2f, Q(90, 0, 0)); // a sun, nearly worn away
            foreach (int s in new[] { -1, 1 }) foreach (float y in new[] { .6f, 1.9f }) { k.Box(s * 2.585f, y, -.35f, .09f, .12f, .16f, Iron); k.Tube(s * 2.5f, y + .06f, -.35f, .035f, .22f, Iron, 6); } // where the doors used to hang
            void Moss(float x, float y, float z, float a, float b, float h = .05f) => k.Box(x, y, z, a, h, b, 46); Moss(-1.5f, top + .14f, .1f, .9f, .6f); Moss(1.2f, top + .14f, -.2f, 1.2f, .7f); Moss(3.3f, 5.57f, .4f, .7f, .9f); Moss(-3.62f, .94f, 1.42f, .6f, .26f); Moss(3.1f, .94f, 1.42f, .8f, .24f); Moss(3.3f, .94f, -1.43f, 1, .24f); for (int i = 0; i < 7; i++) { float y = .2f + i * .3f, x = 3.86f - R(41, i) * .5f; k.Box(x, y, 1.47f, .26f - i * .016f, .24f, .05f, i % 2 == 0 ? 46 : Green, Q(0, 0, R(42, i) * 50 - 25)); } for (int i = 0; i < 5; i++) k.Box(-2.7f - R(43, i) * .2f, 4.9f - i * .3f, 1.47f, .24f, .28f, .04f, i % 2 == 0 ? Green : 46, Q(0, 0, R(44, i) * 40));
        }
    }
}
