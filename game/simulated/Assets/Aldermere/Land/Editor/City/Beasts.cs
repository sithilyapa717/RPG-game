using System;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static Aldermere.Town.Editing.Models.Rural;

namespace Aldermere.Town.Editing.Models
{
    /// The animals of the land and what they pull. Bodies, necks and legs are skins drawn over rings, so that a horse has hocks and a chest and not four sticks under a box.
    public static class VillageBeasts
    {
        /// One cut through a limb: where it is and how far it reaches to the side and along the cut.
        struct Ring { internal Vector3 At; internal float W, H; internal int Colour; }
        static Ring O(float y, float z, float w, float h, int colour = -1, float x = 0) => new Ring { At = new Vector3(x, y, z), W = w, H = h, Colour = colour };
        /// A skin over the rings, closed at both ends. The far one is square and goes over the rings that are named for it.
        static void Skin(Kit k, int colour, int sides, int[] far, params Ring[] rings) => Skin(k, colour, sides, far, null, rings);
        /// `paint` gives single faces another colour: the ring it starts at, and the side, counted from the belly round. With 100 or 200 added it is only the one or the other half of the face.
        static void Skin(Kit k, int colour, int sides, int[] far, Func<int, int, int> paint, Ring[] rings)
        {
            var which = Plain ? far : null;
            float shift = .5f, grow = 1; if (Plain) { if (far.Length == 0) return; var few = new Ring[far.Length]; for (int i = 0; i < far.Length; i++) few[i] = rings[far[i]]; rings = few; sides = 4; grow = 1.2f; }
            int n = rings.Length; var p = new Vector3[n][]; for (int i = 0; i < n; i++) { var u = (rings[Mathf.Min(n - 1, i + 1)].At - rings[Mathf.Max(0, i - 1)].At).normalized; var f = Vector3.Cross(Vector3.right, u).normalized; var r = Vector3.Cross(u, f); p[i] = new Vector3[sides]; for (int s = 0; s < sides; s++) { float a = (s + shift) * Mathf.PI * 2 / sides; p[i][s] = rings[i].At + r * Mathf.Sin(a) * rings[i].W * grow + f * Mathf.Cos(a) * rings[i].H * grow; } }
            for (int i = 0; i + 1 < n; i++) { int c = rings[i].Colour >= 0 ? rings[i].Colour : colour; for (int s = 0; s < sides; s++) { int t = (s + 1) % sides; int d = paint == null ? -1 : paint(which == null ? i : which[i], which == null ? s : s * 2); if (d < 100) { k.Quad(p[i][t], p[i + 1][t], p[i + 1][s], p[i][s], d >= 0 ? d : c); continue; } k.Tri(p[i][t], p[i + 1][t], p[i + 1][s], d < 200 ? d - 100 : c); k.Tri(p[i][t], p[i + 1][s], p[i][s], d < 200 ? c : d - 200); } }
            if (Plain && n < 3 && rings[0].W < .12f) return; for (int s = 1; s + 1 < sides; s++) { k.Tri(p[n - 1][0], p[n - 1][s], p[n - 1][s + 1], rings[n - 1].Colour >= 0 ? rings[n - 1].Colour : colour); k.Tri(p[0][0], p[0][s + 1], p[0][s], rings[0].Colour >= 0 ? rings[0].Colour : colour); }
        }
        static readonly int[] None = new int[0];

        // ---------- the horse ----------
        /// Middle of the back at z = 0, hooves on y = 0. `lift` is the hind leg that rests on the tip of its hoof: -1 left, 1 right.
        static void Steed(Kit k, int coat, int dark, int lift, float nod = 0, bool blaze = true)
        {
            Skin(k, coat, 8, new[] { 1, 5, 6 }, O(1.3f, -.93f, .09f, .1f), O(1.28f, -.85f, .22f, .26f), O(1.27f, -.58f, .285f, .335f), O(1.21f, -.22f, .275f, .31f), O(1.16f, .12f, .295f, .355f), O(1.18f, .42f, .265f, .4f), O(1.19f, .62f, .2f, .32f), O(1.17f, .74f, .11f, .17f));
            // the neck rises out of the shoulders and bends at the poll
            Skin(k, coat, 7, new[] { 0, 2 }, O(1.3f, .3f, .16f, .31f), O(1.5f, .58f, .125f, .255f), O(1.74f + nod * .5f, .75f, .09f, .185f), O(1.93f + nod, .84f, .075f, .135f), O(1.99f + nod, .9f, .05f, .07f));
            Skin(k, coat, 6, new[] { 1, 3 }, O(2.02f + nod, .84f, .06f, .07f), O(1.94f + nod, .95f, .098f, .14f), O(1.83f + nod, 1.05f, .082f, .115f), O(1.68f + nod, 1.155f, .058f, .08f, dark), O(1.585f + nod, 1.215f, .062f, .077f, dark), O(1.55f + nod, 1.23f, .04f, .05f, dark));
            if (!Plain)
            {
                foreach (int s in new[] { -1, 1 }) { k.Box(s * .062f, 2.1f + nod, .83f, .055f, .17f, .035f, coat, Q(-8, s * 20, s * -10), .15f); k.Box(s * .09f, 1.93f + nod, .985f, .02f, .042f, .05f, Ink, Q(38, 0, 0)); k.Box(s * .052f, 1.62f + nod, 1.235f, .022f, .035f, .03f, Ink, Q(30, 0, 0)); }
                if (blaze) k.Box(0, 1.86f + nod, 1.128f, .05f, .27f, .02f, White, Q(-36, 0, 0), .6f);
                // the mane lies over to the right, a lock falls between the ears
                for (int i = 0; i < 5; i++) { float t = i / 4f; var at = Vector3.Lerp(V(0, 1.68f, .33f), V(0, 2.06f + nod, .75f), t) + V(0, .05f * Mathf.Sin(t * 3.1f), -.045f * Mathf.Sin(t * 3.1f)); k.Box(at.x + .045f, at.y - .07f, at.z + .02f, .065f, .24f - t * .04f, .2f, dark, Q(-42, 0, 16)); } k.Box(.01f, 2.03f + nod, .965f, .05f, .16f, .04f, dark, Q(-30, 0, 6), .5f);
            }
            Skin(k, dark, 5, new[] { 1, 3 }, O(1.5f, -.88f, .035f, .04f), O(1.45f, -.99f, .05f, .055f), O(1.15f, -1.07f, .075f, .08f), O(.8f, -1.05f, .065f, .075f), O(.5f, -1.01f, .025f, .03f));
            foreach (int s in new[] { -1, 1 })
            {
                float x = s * .15f; Leg(k, x, coat, dark, V(0, 0, s < 0 ? .05f : 0), new[] { O(1.02f, .44f, .1f, .16f), O(.84f, .42f, .072f, .1f), O(.56f, .43f, .056f, .064f), O(.49f, .435f, .048f, .052f, dark), O(.2f, .425f, .036f, .042f, dark), O(.13f, .435f, .047f, .054f, dark), O(.085f, .46f, .038f, .042f, dark) }, V(x, 0, .49f), 0);
                bool rest = s == lift; if (rest) Leg(k, x, coat, dark, V(0, 0, 0), new[] { O(1.1f, -.6f, .12f, .21f), O(.84f, -.58f, .085f, .13f), O(.6f, -.73f, .055f, .076f), O(.53f, -.735f, .05f, .065f, dark), O(.24f, -.6f, .036f, .044f, dark), O(.17f, -.575f, .047f, .054f, dark), O(.12f, -.585f, .036f, .042f, dark) }, V(x, .035f, -.58f), 48);
                else Leg(k, x, coat, dark, V(0, 0, 0), new[] { O(1.1f, -.62f, .12f, .21f), O(.82f, -.67f, .085f, .13f), O(.58f, -.85f, .055f, .076f), O(.51f, -.855f, .05f, .065f, dark), O(.21f, -.8f, .037f, .044f, dark), O(.14f, -.785f, .048f, .055f, dark), O(.09f, -.76f, .038f, .043f, dark) }, V(x, 0, -.73f), 0);
            }
        }
        static void Leg(Kit k, float x, int coat, int dark, Vector3 move, Ring[] rings, Vector3 hoof, float tip)
        {
            for (int i = 0; i < rings.Length; i++) { rings[i].At += V(x * (i < 1 ? .75f : 1), 0, 0) + move * (i < 1 ? 0 : 1); } var h = hoof + move; if (Plain) { var a = rings[0]; var b = rings[3]; a.W = .1f; a.H = .12f; b.W = .06f; b.H = .065f; var c = new Ring { At = new Vector3(h.x, 0, h.z - .03f), W = .055f, H = .065f }; a.W = a.H = .09f; Skin(k, coat, 4, new[] { 0, 1 }, a, c); return; }
            Skin(k, coat, 5, None, rings); using (k.In(Matrix4x4.TRS(h, Q(tip, 0, 0), Vector3.one))) k.Box(0, .047f, .005f, .125f, .094f, .145f, Ink, null, .74f);
        }
        public static void Horse(Place p) { p.Size(.45f, 1.25f); Steed(p.K, Brown, Bark, 1); p.K.Solid(0, 1, 0, .7f, 2, 1.9f); }

        // ---------- harness ----------
        static void Band(Kit k, int colour, int sides, Ring at, Vector3 way, float wide, float thick) { way = way.normalized * wide / 2; Ring a = at, b = at; a.At -= way; b.At += way; a.W += thick; b.W += thick; a.H += thick; b.H += thick; Skin(k, colour, sides, None, a, b); }
        static void Harness(Kit k, int leather)
        {
            if (Plain) return; Band(k, leather, 7, O(1.42f, .49f, .142f, .285f), V(0, .2f, .24f), .1f, .035f); Band(k, leather, 8, O(1.165f, .2f, .292f, .368f), Vector3.forward, .07f, .014f); k.Beam(V(0, 1.535f, .24f), V(0, 1.56f, -.2f), .05f, leather, .03f); k.Beam(V(0, 1.55f, -.2f), V(0, 1.625f, -.6f), .05f, leather, .03f); k.Beam(V(0, 1.625f, -.6f), V(0, 1.5f, -.9f), .04f, leather, .03f);
            Band(k, leather, 6, O(1.73f, 1.12f, .068f, .094f), V(0, -.15f, .1f), .035f, .008f); foreach (int s in new[] { -1, 1 }) { k.Beam(V(s * .075f, 1.73f, 1.1f), V(s * .102f, 2.02f, .9f), .022f, leather); k.Tube(s * .078f, 1.7f, 1.09f, .03f, .015f, Brass, 6, .03f, Q(0, 0, 90)); }
        }

        // ---------- what the horses pull ----------
        public static void HorseCart(Place p)
        {
            var k = p.K; p.Size(1.05f, 3.4f); using (k.In(V(0, 0, 2.6f))) { Steed(k, Brown, Bark, -1, -.04f); Harness(k, Dark); }
            foreach (int s in new[] { -1, 1 })
            {
                k.Beam(V(s * .44f, .74f, .3f), V(s * .4f, 1.06f, 3.14f), .075f, Wood); if (!Plain) { k.Beam(V(s * .4f, 1.05f, 3.05f), V(s * .2f, 1.3f, 3.06f), .035f, Dark); k.Beam(V(s * .075f, 1.66f, 3.68f), V(s * .2f, 1.52f, 2.7f), .018f, Dark); k.Beam(V(s * .2f, 1.52f, 2.7f), V(s * .12f, 1.4f, .62f), .018f, Dark); k.Beam(V(s * .4f, 1, 2.75f), V(s * .3f, 1.16f, 2.8f), .03f, Dark); }
                foreach (float z in new[] { -1.5f, .05f }) Wheel(k, V(s * .95f, .5f, z), .5f);
                for (int i = 0; i < 2; i++) k.Box(s * .78f, .95f + i * .19f, -.8f, .045f, .17f, 2.7f, i == 0 ? Oak : Plank); if (!Plain) foreach (float z in new[] { -2.05f, -1.2f, -.45f }) k.Box(s * .82f, .96f, z, .05f, .5f, .08f, Wood);
            }
            foreach (float z in new[] { -1.5f, .05f }) { k.Box(0, .5f, z, 1.85f, .09f, .1f, Wood); k.Box(0, .64f, z, 1.1f, .2f, .1f, Wood); } k.Box(0, .76f, -.8f, 1.5f, .07f, 2.66f, Plank); k.Box(0, 1.04f, -2.13f, 1.6f, .4f, .05f, Oak); k.Box(0, 1.14f, .1f, 1.5f, .06f, .4f, Plank); foreach (int s in new[] { -1, 1 }) k.Box(s * .6f, .96f, .1f, .06f, .32f, .34f, Oak); k.Box(0, .9f, .56f, 1.6f, .22f, .05f, Oak, Q(-20, 0, 0));
            // eight sacks, four below and four across them, and two barrels at the back
            if (Plain) { k.Box(0, 1.1f, -1.1f, 1.3f, .6f, 1.5f, Sand); return; } for (int i = 0; i < 4; i++) { Sack(k, i % 2 == 0 ? -.38f : .38f, .8f, -.72f - i / 2 * .46f, i * 7, i == 1 ? Cream : Sand); Sack(k, i % 2 == 0 ? -.34f : .36f, 1.05f, -.76f - i / 2 * .44f, 90 + i * 9, i == 2 ? Cream : Sand); } foreach (int s in new[] { -1, 1 }) { k.Tube(s * .36f, 1.01f, -1.79f, .235f, .43f, Oak, 8, .27f); k.Tube(s * .36f, 1.38f, -1.79f, .27f, .31f, Oak, 8, .235f); k.Tube(s * .36f, 1.22f, -1.79f, .279f, .06f, Iron, 8); k.Tube(s * .36f, 1.545f, -1.79f, .2f, .02f, Plank, 8); }
            k.Beam(V(-.8f, 1.2f, -.72f), V(0, 1.37f, -.95f), .022f, Sand); k.Beam(V(0, 1.37f, -.95f), V(.8f, 1.2f, -1.2f), .022f, Sand); k.Beam(V(-.8f, 1.2f, -1.79f), V(.8f, 1.2f, -1.49f), .022f, Sand);
        }
        /// A full sack that lies on its side.
        static void Sack(Kit k, float x, float y, float z, float turn, int colour) { using (k.In(V(x, y, z), turn)) { Skin(k, colour, 6, None, O(.1f, -.33f, .1f, .05f), O(.14f, -.24f, .2f, .13f), O(.14f, .14f, .21f, .14f), O(.12f, .26f, .1f, .07f), O(.12f, .36f, .11f, .07f)); } }

        /// The edge of the carriage's side: where its upper and its lower line run.
        static readonly float[] Along = { -2.1f, -1.85f, -1.4f, -.85f, -.35f, .25f, .75f, 1.3f, 1.7f, 1.92f }, Upper = { 1.8f, 1.8f, 1.73f, 1.6f, 1.52f, 1.47f, 1.47f, 1.5f, 1.58f, 1.68f }, Lower = { 1.3f, 1.05f, .86f, .8f, .78f, .78f, .78f, .82f, 1, 1.3f };
        public static void Carriage(Place p)
        {
            var k = p.K; p.Size(1.2f, 5.6f); foreach (int s in new[] { -1, 1 })
            {
                using (k.In(V(s * .62f, 0, 4.6f))) { Steed(k, s < 0 ? Bark : Rust, s < 0 ? Ink : Bark, s, s < 0 ? .03f : -.03f, s > 0); Harness(k, Dark); } if (!Plain) { k.Beam(V(s * .55f, 1.66f, 5.68f), V(s * .5f, 1.56f, 4.6f), .018f, Dark); k.Beam(V(s * .5f, 1.56f, 4.6f), V(s * .12f, 1.5f, 1.9f), .018f, Dark); foreach (int e in new[] { -1, 1 }) k.Beam(V(s * .62f + e * .2f, 1.25f, 5.02f), V(s * .62f + e * .24f, .86f, 2.72f), .03f, Dark); k.Beam(V(s * .44f, 1.18f, 5.12f), V(s * .05f, 1.02f, 5.45f), .03f, Dark); } k.Box(s * .62f, .86f, 2.7f, .74f, .06f, .07f, Wood);
                foreach (float z in new[] { -1.5f, 1.5f }) Wheel(k, V(s * 1.1f, .6f, z), .6f, 10, Red, .08f);
                for (int i = 0; i + 1 < Along.Length; i++) { if (Plain && i % 3 != 0) continue; int j = Plain ? i + 3 : i + 1; float x = s * .93f, y = s * .87f; Vector3 a = V(x, Lower[i], Along[i]), b = V(x, Upper[i], Along[i]), c = V(x, Upper[j], Along[j]), d = V(x, Lower[j], Along[j]), a2 = V(y, Lower[i], Along[i]), b2 = V(y, Upper[i], Along[i]), c2 = V(y, Upper[j], Along[j]), d2 = V(y, Lower[j], Along[j]); if (s > 0) { k.Quad(a, b, c, d, Teal); if (!Plain) { k.Quad(d2, c2, b2, a2, Navy); k.Quad(d, d2, a2, a, Navy); } } else { k.Quad(d, c, b, a, Teal); if (!Plain) { k.Quad(a2, b2, c2, d2, Navy); k.Quad(a, a2, d2, d, Navy); } } k.Beam((b + b2) / 2, (c + c2) / 2, .1f, Gold, .05f); if (!Plain && i > 1 && i < 7) k.Beam(V(s * .935f, Lower[i] + .1f, Along[i]), V(s * .935f, Lower[j] + .1f, Along[j]), .018f, Gold, .03f); }
                if (!Plain) { foreach (float z in new[] { -.33f, .27f }) k.Box(s * .936f, 1.14f, z, .016f, .7f, .025f, Gold); k.Box(s * .95f, 1.26f, .17f, .04f, .03f, .1f, Brass); k.Box(s * 1.02f, .5f, -.03f, .26f, .035f, .38f, Wood); k.Beam(V(s * .95f, .52f, .12f), V(s * .86f, .8f, .12f), .03f, Iron); k.Beam(V(s * .95f, .52f, -.18f), V(s * .86f, .8f, -.18f), .03f, Iron); foreach (float z in new[] { -1.5f, 1.5f }) { k.Beam(V(s * .8f, .68f, z - .42f), V(s * .8f, .6f, z), .05f, Iron); k.Beam(V(s * .8f, .6f, z), V(s * .8f, .68f, z + .42f), .05f, Iron); } }
                k.Beam(V(s * .9f, 1.5f, 1.86f), V(s * 1.02f, 1.48f, 1.98f), .035f, Iron); Lantern(p, s * 1.04f, 1.66f, 1.98f);
            }
            foreach (float z in new[] { -1.5f, 1.5f }) k.Box(0, .6f, z, 2.1f, .1f, .1f, Wood); k.Box(0, .9f, -.05f, 1.76f, .08f, 3.5f, Plank); k.Box(0, .76f, 0, .22f, .16f, 3.6f, Wood); k.Beam(V(0, .76f, 1.5f), V(0, 1.02f, 5.5f), .09f, Wood); k.Box(0, .86f, 2.72f, 2, .07f, .08f, Wood);
            k.Box(0, 1.52f, -2.1f, 1.86f, .5f, .06f, Teal); k.Box(0, 1.16f, -1.98f, 1.78f, .32f, .06f, Teal, Q(-26, 0, 0)); k.Box(0, 1.8f, -2.1f, 1.94f, .05f, .1f, Gold); k.Box(0, 1.49f, 1.91f, 1.86f, .34f, .06f, Teal); k.Box(0, 1.16f, 1.8f, 1.78f, .36f, .06f, Teal, Q(33, 0, 0)); k.Box(0, 1.68f, 1.92f, 1.94f, .05f, .1f, Gold);
            foreach (float z in new[] { -1.4f, -.2f, 1.2f }) { k.Box(0, 1.09f, z, 1.7f, .3f, .44f, Navy); k.Box(0, 1.29f, z + .01f, 1.7f, .12f, .5f, Red); k.Box(0, 1.5f, z - .29f, 1.7f, .44f, .1f, Red, Q(-9, 0, 0)); if (Plain) continue; k.Box(0, 1.73f, z - .33f, 1.74f, .045f, .13f, Gold); foreach (float x in new[] { -.42f, 0, .42f }) k.Box(x, 1.5f, z - .235f, .02f, .36f, .03f, Plum, Q(-9, 0, 0)); }
            // the trunk on its rack
            k.Box(0, 1.02f, -2.5f, 1.3f, .05f, .66f, Wood); foreach (int s in new[] { -1, 1 }) k.Beam(V(s * .5f, .78f, -1.7f), V(s * .5f, 1, -2.8f), .05f, Iron); k.Box(0, 1.24f, -2.5f, 1.1f, .38f, .5f, Brown); k.Box(0, 1.46f, -2.5f, 1.14f, .08f, .54f, Timber); if (!Plain) { foreach (int s in new[] { -1, 1 }) k.Box(s * .34f, 1.27f, -2.5f, .07f, .47f, .56f, Dark); k.Box(0, 1.36f, -2.765f, .1f, .12f, .03f, Brass); k.Box(-.2f, 1.58f, -2.48f, .5f, .16f, .34f, Plum); k.Box(-.2f, 1.58f, -2.48f, .05f, .18f, .36f, Straw); }
        }

        // ---------- cows, goats and sheep ----------
        /// A short leg with one joint and a cloven hoof.
        static void Stick(Kit k, float x, float z, float top, float w, float bend, int colour, int low, int hoof) { if (Plain) { Skin(k, colour, 4, new[] { 0, 1 }, O(top, z, w * 1.1f, w * 1.2f, -1, x), O(0, z, w * .8f, w * .8f, -1, x)); return; } Skin(k, colour, 5, None, O(top, z + bend * .6f, w * 1.45f, w * 2.1f, -1, x * .9f), O(top * .55f, z + bend, w * .95f, w * 1.15f, low, x), O(top * .47f, z + bend, w * .85f, w, low, x), O(w, z, w * .72f, w * .8f, low, x)); k.Box(x, w * .62f, z + w * .25f, w * 1.9f, w * 1.24f, w * 2.3f, hoof, null, .8f); }
        static void Neat(Place p, int coat, int second, bool grazing, Func<int, int, int> patch)
        {
            var k = p.K; p.Size(.45f, 1.2f); p.K.Solid(0, .7f, 0, .66f, 1.4f, 1.8f); Skin(k, coat, 8, new[] { 1, 3, 5 }, patch, new[] { O(1.13f, -.86f, .11f, .12f), O(1.07f, -.79f, .24f, .27f), O(1.03f, -.48f, .295f, .32f), O(.97f, -.02f, .335f, .38f), O(1, .36f, .285f, .37f), O(1.03f, .6f, .21f, .29f), O(1, .71f, .11f, .17f) });
            Vector3 poll = grazing ? V(0, .66f, 1.02f) : V(0, 1.23f, 1); Skin(k, coat, 6, new[] { 0, 2 }, O(1.08f, .46f, .17f, .27f), O((1.05f + poll.y) / 2 + (grazing ? .03f : -.03f), .76f, .125f, .205f), O(poll.y - .05f, poll.z - .06f, .1f, .135f)); foreach (int s in new[] { -1, 1 }) { Stick(k, s * .17f, .43f, .72f, .062f, -.02f, coat, second, Dark); Stick(k, s * .17f, -.66f + (s > 0 ? .1f : 0), .82f, .066f, -.07f, coat, second, Dark); }
            using (k.In(Matrix4x4.TRS(poll, Q(grazing ? 74 : 44, 0, 0), Vector3.one))) { Skin(k, coat, 6, new[] { 1, 3 }, O(0, -.1f, .07f, .07f), O(-.01f, .02f, .118f, .13f), O(-.03f, .2f, .09f, .11f), O(-.045f, .36f, .075f, .085f, Sand), O(-.045f, .43f, .07f, .07f, Sand)); foreach (int s in new[] { -1, 1 }) { k.Beam(V(s * .07f, .06f, -.05f), V(s * .2f, .1f, -.1f), .045f, StonePale); k.Beam(V(s * .195f, .095f, -.1f), V(s * .235f, .2f, -.14f), .032f, StonePale); if (Plain) continue; k.Box(s * .19f, .01f, -.04f, .17f, .09f, .03f, second == Cream ? coat : second, Q(0, s * 16, s * -14)); k.Box(s * .112f, .03f, .1f, .018f, .04f, .04f, Ink); k.Box(s * .045f, -.02f, .436f, .025f, .025f, .012f, Ink); } if (!Plain) k.Box(0, .1f, .12f, .07f, .03f, .18f, second == Cream ? Cream : White, Q(6, 0, 0)); }
            if (!Plain) { Skin(k, SkinA, 6, None, O(.68f, -.62f, .09f, .05f), O(.64f, -.5f, .14f, .1f), O(.68f, -.32f, .09f, .05f)); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) k.Box(a * .06f, .535f, -.5f + b * .05f, .025f, .07f, .025f, SkinA); } k.Beam(V(0, 1.24f, -.87f), V(0, .62f, -.94f), .035f, coat); k.Box(0, .53f, -.945f, .075f, .22f, .07f, second == Cream ? Bark : second, null, .6f);
        }
        public static void Cow(Place p) => Neat(p, Rust, Cream, false, (r, s) => s == 7 || s == 0 || s == 6 && r > 1 && r < 4 || s == 1 && r > 1 && r < 4 ? Cream : -1);
        public static void CowPied(Place p) => Neat(p, White, Dark, true, (r, s) => r == 1 ? s == 3 || s == 4 ? Dark : s == 2 ? 200 + Dark : s == 5 ? 100 + Dark : -1 : r == 2 ? s == 3 ? 100 + Dark : s == 5 ? Dark : s == 6 ? 200 + Dark : -1 : r == 3 ? s == 1 || s == 5 ? 100 + Dark : s == 2 ? Dark : s == 3 ? 200 + Dark : -1 : r == 4 ? s == 2 ? 200 + Dark : s == 4 || s == 5 ? Dark : -1 : r == 0 && s == 4 ? 100 + Dark : -1);
        public static void Goat(Place p)
        {
            var k = p.K; p.Size(.3f, .7f); k.Solid(0, .4f, 0, .36f, .8f, 1); Skin(k, StoneLight, 7, new[] { 1, 3 }, (r, s) => s == 3 ? Bark : s == 0 || s == 6 ? Cream : -1, new[] { O(.63f, -.47f, .06f, .07f), O(.6f, -.42f, .125f, .15f), O(.57f, -.08f, .165f, .19f), O(.59f, .25f, .14f, .185f), O(.6f, .37f, .07f, .1f) });
            Skin(k, StoneLight, 6, new[] { 0, 2 }, O(.64f, .24f, .09f, .14f), O(.8f, .38f, .062f, .09f), O(.93f, .45f, .05f, .065f)); foreach (int s in new[] { -1, 1 }) { Stick(k, s * .09f, .24f, .44f, .034f, -.01f, StoneLight, Bark, Ink); Stick(k, s * .09f, -.36f, .48f, .036f, -.045f, StoneLight, Bark, Ink); }
            using (k.In(Matrix4x4.TRS(V(0, .97f, .46f), Q(32, 0, 0), Vector3.one))) { Skin(k, StoneLight, 6, new[] { 1, 2 }, O(0, -.06f, .04f, .04f), O(0, .02f, .06f, .07f), O(-.02f, .16f, .042f, .05f), O(-.025f, .22f, .03f, .035f, Bark)); foreach (int s in new[] { -1, 1 }) { var a = V(s * .03f, .05f, -.02f); var b = V(s * .045f, .1f, -.1f); var c = V(s * .065f, .08f, -.19f); var d = V(s * .085f, 0, -.25f); k.Beam(a, b, .036f, Bark); k.Beam(b, c, .03f, Bark); if (Plain) continue; k.Beam(c, d, .02f, Bark); k.Box(s * .1f, 0, -.03f, .11f, .045f, .02f, StoneLight, Q(0, s * 24, s * -24)); k.Box(s * .057f, .02f, .06f, .012f, .024f, .024f, Ink); } if (!Plain) k.Box(0, -.12f, .14f, .035f, .13f, .04f, Cream, Q(-32, 0, 0), 1.5f); }
            k.Box(0, .74f, -.49f, .06f, .12f, .05f, Cream, Q(-30, 0, 0), .5f);
        }
        public static void Sheep(Place p)
        {
            var k = p.K; p.Size(.35f, .65f); k.Solid(0, .4f, 0, .44f, .8f, .95f); Skin(k, White, 8, new[] { 1, 3 }, (r, s) => (r * 5 + s * 3) % 7 == 0 ? Cream : -1, new[] { O(.52f, -.5f, .1f, .12f), O(.51f, -.43f, .19f, .2f), O(.49f, -.2f, .235f, .25f), O(.48f, .06f, .225f, .24f), O(.5f, .28f, .19f, .215f), O(.5f, .4f, .11f, .13f) });
            Skin(k, White, 7, new[] { 0, 2 }, O(.52f, .24f, .14f, .18f), O(.42f, .44f, .125f, .145f), O(.33f, .5f, .085f, .1f)); foreach (int s in new[] { -1, 1 }) { Stick(k, s * .11f, .2f, .32f, .032f, -.01f, Dark, Dark, Ink); Stick(k, s * .11f, -.3f + (s < 0 ? .07f : 0), .34f, .034f, -.03f, Dark, Dark, Ink); }
            using (k.In(Matrix4x4.TRS(V(0, .33f, .52f), Q(66, 0, 0), Vector3.one))) { Skin(k, Dark, 6, new[] { 1, 2 }, O(0, -.06f, .05f, .05f), O(0, .03f, .068f, .075f), O(-.02f, .2f, .045f, .052f), O(-.025f, .255f, .034f, .038f)); k.Ball(0, .055f, -.03f, .14f, .09f, .13f, White, 6, 3); if (!Plain) foreach (int s in new[] { -1, 1 }) { k.Box(s * .1f, .01f, -.02f, .11f, .045f, .022f, Dark, Q(0, s * 14, s * -20)); k.Box(s * .063f, .022f, .07f, .012f, .024f, .024f, White); } } k.Box(0, .5f, -.53f, .08f, .2f, .06f, White, Q(8, 0, 0), 1.3f);
        }
        public static void Chicken(Place p)
        {
            var k = p.K; p.Size(.15f, .25f); Skin(k, White, 6, new[] { 1, 3 }, O(.25f, -.17f, .03f, .035f), O(.2f, -.08f, .075f, .08f), O(.185f, .04f, .08f, .088f), O(.25f, .1f, .05f, .06f), O(.33f, .1f, .035f, .037f), O(.385f, .12f, .026f, .025f)); if (!Plain) foreach (int i in new[] { -1, 0, 1 }) k.Box(i * .02f, .3f, -.18f, .012f, .14f, .09f, i == 0 ? White : Cream, Q(-34 + i * 8, i * 14, 0), 1.25f); for (int i = 0; i < (Plain ? 1 : 3); i++) k.Box(0, .395f + (i == 1 ? .008f : 0), .1f + i * .022f, .012f, .036f, .018f, Red, Q(-12 + i * 12, 0, 0), .6f); k.Box(0, .358f, .158f, .02f, .018f, .035f, Orange, Q(14, 0, 0)); if (Plain) return; k.Box(0, .332f, .141f, .012f, .032f, .016f, Red);
            foreach (int s in new[] { -1, 1 }) { k.Box(s * .038f, .37f, .125f, .006f, .012f, .012f, Ink); k.Box(s * .081f, .2f, -.03f, .016f, .08f, .15f, Cream, Q(12, 0, 0)); k.Box(s * .035f, .065f, .02f, .012f, .13f, .012f, Orange); k.Box(s * .035f, .006f, .035f, .05f, .012f, .06f, Orange); }
        }

        // ---------- by hand and by water ----------
        public static void Cart(Place p)
        {
            var k = p.K; p.Size(.9f, 1.9f); k.Solid(0, .7f, -.35f, 1.5f, 1.4f, 2.3f); foreach (int s in new[] { -1, 1 }) { Wheel(k, V(s * .74f, .52f, -.4f), .52f); k.Beam(V(s * .45f, .68f, -1.5f), V(s * .4f, .8f, 1.5f), .075f, Wood); k.Beam(V(s * .4f, .8f, 1.5f), V(s * .39f, .84f, 1.82f), .05f, Oak); k.Box(s * .42f, .33f, .72f, .07f, .82f, .07f, Wood); k.Box(s * .58f, .92f, -.5f, .05f, .32f, 1.9f, Oak); if (!Plain) foreach (float z in new[] { -1.35f, -.5f, .35f }) k.Box(s * .62f, .88f, z, .04f, .44f, .07f, Wood); }
            k.Box(0, .52f, -.4f, 1.4f, .08f, .09f, Wood); k.Box(0, .75f, -.5f, 1.16f, .06f, 1.94f, Plank); k.Box(0, .93f, -1.45f, 1.2f, .32f, .05f, Oak); k.Box(0, .87f, .46f, 1.2f, .2f, .05f, Oak); k.Box(0, .12f, .72f, .8f, .05f, .05f, Oak); k.Crate(-.24f, .78f, -1.1f, .52f); k.Crate(.32f, .78f, -1.14f, .4f, Oak); if (Plain) return; k.Box(-.24f, 1.34f, -1.1f, .36f, .07f, .36f, Teal, Q(0, 12, 0)); Sack(k, -.24f, .78f, -.38f, 8, Sand); Sack(k, -.2f, 1.03f, -.42f, 84, Cream); Basket(k, .3f, .78f, -.5f, .23f, .3f, Rust); Fruit(k, .3f, 1.07f, -.5f, 2, 2, .15f, .15f, Rust, 3, 1, Gold); k.Beam(V(-.58f, 1.06f, .02f), V(.58f, 1.06f, .1f), .03f, Sand);
        }
        public static void Boat(Place p)
        {
            var k = p.K; p.Size(1.1f, 3); k.Solid(0, .42f, 0, 1.7f, .84f, 5.2f); int[] places = Plain ? new[] { 0, 2, 5, 7 } : new[] { 0, 1, 2, 3, 4, 5, 6, 7 }; float[] zs = { -2.72f, -2.1f, -1.3f, -.4f, .5f, 1.4f, 2.2f, 2.85f }, beam = { .62f, .84f, 1, 1.05f, 1.02f, .86f, .52f, .04f }, part = { .1f, .58f, .87f, 1 }, high = { .07f, .24f, .48f, .74f };
            Vector3 P(int i, int j, int s, float more) { float t = zs[i] / 2.8f; return V(s * (beam[i] * part[j] + more), high[j] + (j == 0 ? .1f : .05f + j * .06f) * t * t, zs[i]); }
            for (int n = 0; n + 1 < places.Length; n++) { int i = places[n], m = places[n + 1]; foreach (int s in new[] { -1, 1 }) for (int j = 0; j < 3; j++) { float lap = j > 0 && !Plain ? .028f : 0; Vector3 a = P(i, j, s, lap), b = P(i, j + 1, s, 0), c = P(m, j + 1, s, 0), d = P(m, j, s, lap), e2 = P(i, j, s, 0), h2 = P(m, j, s, 0); int colour = j == 2 ? Teal : j == 1 ? Oak : Plank; if (s > 0) { k.Quad(a, b, c, d, colour); k.Quad(h2, c, b, e2, Oak); } else { k.Quad(d, c, b, a, colour); k.Quad(e2, b, c, h2, Oak); } if (lap > 0) { if (s > 0) k.Quad(e2, a, d, h2, Wood); else k.Quad(h2, d, a, e2, Wood); } } if (!Plain) foreach (int s in new[] { -1, 1 }) k.Beam(P(i, 3, s, .01f), P(m, 3, s, .01f), .07f, Wood); Vector3 e = P(i, 0, -1, 0), f = P(i, 0, 1, 0), g = P(m, 0, 1, 0), h = P(m, 0, -1, 0); k.Quad(e, f, g, h, Wood); k.Quad(h, g, f, e, Wood); }
            for (int j = 0; j < 3; j++) { Vector3 a = P(0, j, -1, 0), b = P(0, j + 1, -1, 0), c = P(0, j + 1, 1, 0), d = P(0, j, 1, 0); k.Quad(a, b, c, d, Oak); k.Quad(d, c, b, a, Oak); } k.Box(0, .06f, -.2f, .08f, .12f, 5.1f, Wood); k.Beam(V(0, .04f, 2.3f), V(0, .24f, 2.8f), .08f, Wood); k.Beam(V(0, .2f, 2.79f), V(0, .98f, 2.9f), .08f, Wood); if (Plain) return;
            k.Box(0, .2f, -.35f, .78f, .035f, 2.9f, Plank); foreach (var (z, w) in new[] { (-1.9f, 1.5f), (-.3f, 1.78f), (1.2f, 1.5f) }) k.Box(0, .55f, z, w, .05f, .28f, Plank); foreach (int s in new[] { -1, 1 }) { Log(k, V(s * .36f, .62f, -1.9f), V(s * .22f, .62f, 1.3f), .026f, Oak, 5); k.Box(s * .21f, .62f, 1.55f, .16f, .025f, .6f, Plank, Q(0, s * -2.5f, 0)); k.Box(s * 1.02f, .84f, .1f, .05f, .1f, .16f, Wood); } k.Tube(.1f, .25f, 1.9f, .2f, .07f, Sand, 8); // a coil of rope in the bow
        }
    }
}
