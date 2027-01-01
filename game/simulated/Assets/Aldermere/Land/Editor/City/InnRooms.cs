using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    // What people leave, hang up and use in the rooms of an inn. Nothing here stands where somebody walks or works.
    public static partial class GuildSquare
    {
        /// A mug, or a jug when it is large. Foam or wine shows inside.
        internal static void Mug(Kit k, float x, float y, float z, int colour, float size = 1, float turn = 0)
        {
            using (k.In(V(x, y, z), turn, size)) { k.Tube(0, .065f, 0, .05f, .13f, colour, 8, .045f); k.Tube(0, .131f, 0, .038f, .006f, colour == Clay ? Rust : Cream, 8); k.Box(.068f, .085f, 0, .035f, .014f, .014f, colour); k.Box(.083f, .06f, 0, .012f, .062f, .014f, colour); k.Box(.068f, .035f, 0, .035f, .014f, .014f, colour); }
        }
        internal static void Plate(Kit k, float x, float y, float z, int food, float turn)
        {
            using (k.In(V(x, y, z), turn)) { k.Tube(0, .01f, 0, .09f, .02f, StonePale, 9, .125f); if (food == 0) { k.Ball(.01f, .045f, 0, .15f, .075f, .1f, Straw, 7, 4); k.Box(-.065f, .03f, .03f, .05f, .03f, .06f, Gold); } else if (food == 1) { k.Ball(0, .04f, .01f, .13f, .05f, .09f, Brick, 6, 4); k.Beam(V(.05f, .04f, .01f), V(.11f, .05f, .04f), .016f, Cream); } else k.Box(.02f, .024f, 0, .012f, .006f, .11f, Steel); }
        }
        /// A wax candle in a dish. It burns where guests sit up late, and is out in the bedrooms.
        internal static void Stick(Kit k, float x, float y, float z, bool burns, float high = .15f) { k.Tube(x, y + .012f, z, .065f, .024f, Brass, 9, .075f); k.Tube(x, y + high / 2 + .02f, z, .021f, high, White, 7, .019f); if (burns) Fires.Candle(k, x, y + high + .02f, z, 1, (int)(x * 9)); else k.Box(x, y + high + .03f, z, .006f, .02f, .006f, Soot); }
        /// A jug to pour from.
        internal static void Jug(Kit k, float x, float y, float z, int c, float turn, float size = 1)
        {
            using (k.In(V(x, y, z), turn, size)) { k.Tube(0, .05f, 0, .07f, .1f, c, 9, .1f); k.Tube(0, .15f, 0, .1f, .1f, c, 9, .055f); k.Tube(0, .225f, 0, .055f, .05f, c, 9, .07f); k.Tube(0, .252f, 0, .05f, .004f, Soot, 9); k.Beam(V(.06f, .225f, 0), V(.125f, .19f, 0), .02f, c); k.Beam(V(.125f, .19f, 0), V(.097f, .1f, 0), .02f, c); }
        }
        /// A round table as it looks in the evening. Seats stand around it, count and turn as in Round.
        internal static void Laid(Kit k, float x, float top, float z, float radius, int count, float turn, int seed)
        {
            Stick(k, x - .1f, top, z + .12f, true); for (int i = 0; i < count; i++) { float a = (turn + i * 360f / count) * Deg2Rad; int what = (seed + i * 5) % 7; var s = V(Sin(a), 0, Cos(a)); var r = V(s.z, 0, -s.x); if (what != 3) { var q = s * radius; Plate(k, x + q.x, top, z + q.z, what % 3, a * Rad2Deg); } var m = s * (radius - .05f) + r * .2f; if (what != 5) Mug(k, x + m.x, top, z + m.z, new[] { Wood, Clay, Oak }[(seed + i) % 3], 1, a * Rad2Deg + 60); }
        }
        /// A keg on its side on a cradle, tap to the front (+z).
        internal static void Keg(Kit k, float x, float y, float z, float r = .31f, float l = .68f)
        {
            using (k.In(V(x, y, z))) { var lie = Quaternion.Euler(90, 0, 0); foreach (int s in Both) { k.Tube(0, r + .07f, s * l * .25f, s > 0 ? r : r * .9f, l / 2, s > 0 ? Oak : Oak, 10, s > 0 ? r * .9f : r, lie); k.Tube(0, r + .07f, s * l * .3f, r + .008f, .045f, Iron, 10, -1, lie); k.Box(0, .06f, s * l * .28f, r * 1.7f, .12f, .09f, Timber); } k.Box(0, r - .06f, l / 2 + .045f, .03f, .03f, .1f, Brass); k.Box(0, r - .02f, l / 2 + .07f, .018f, .07f, .018f, Brass); }
        }
        internal static void Ham(Kit k, float x, float y, float z, int kind)
        {
            k.Box(x, y - .1f, z, .012f, .2f, .012f, Straw); if (kind == 0) { k.Ball(x, y - .42f, z, .2f, .4f, .17f, Brick, 7, 5); k.Tube(x, y - .22f, z, .025f, .1f, Cream, 5); } else if (kind == 1) for (int i = 0; i < 7; i++) k.Ball(x + (i % 2 - .5f) * .075f, y - .22f - i * .06f, z + (i / 2 % 2 - .5f) * .05f, .075f, .07f, .075f, i % 3 == 0 ? White : Cream, 6, 4); else { k.Tube(x, y - .34f, z, .1f, .32f, Green, 6, .025f); k.Box(x, y - .2f, z, .05f, .025f, .05f, Straw); }
        }
        internal static void Pan(Kit k, float x, float y, float z, float r, int colour) { k.Box(x, y - .07f, z, .012f, .14f, .012f, Iron); k.Box(x, y - .24f, z, .03f, .22f, .016f, colour); k.Tube(x, y - .34f - r, z, r, .05f, colour, 10, r * .84f, Quaternion.Euler(90, 0, 0)); k.Tube(x, y - .34f - r, z + .024f, r * .8f, .006f, Soot, 10, -1, Quaternion.Euler(90, 0, 0)); }
        /// Hooks with what hangs on them. They look towards +z.
        internal static void Hooks(Kit k, float x, float y, float z, float turn, params int[] coats)
        {
            using (k.In(V(x, y, z), turn)) { float w = coats.Length * .34f; k.Box(0, 0, .02f, w, .1f, .04f, Oak); for (int i = 0; i < coats.Length; i++) { float a = (i - (coats.Length - 1) / 2f) * .34f; k.Box(a, -.01f, .075f, .022f, .022f, .08f, Iron); if (coats[i] == 0) continue; k.Box(a, -.38f, .085f, .26f, .68f, .09f, coats[i], null, .55f); k.Box(a + .03f, -.2f, .138f, .05f, .34f, .02f, coats[i] == Brown ? Bark : Brown); } }
        }
        /// An iron shoe for luck, open side up. It looks towards +z.
        internal static void Shoe(Kit k, float x, float y, float z, float turn, float size = 1, int colour = Steel)
        {
            using (k.In(V(x, y, z), turn, size)) for (int i = 0; i < 8; i++) { Vector3 A(int j) { float a = (-140 + j * 35) * Deg2Rad; return V(.09f * Sin(a), -.11f * Cos(a) * (Abs(j - 4) < 3 ? 1 : 1.08f), .012f); } Vector3 a0 = A(i), a1 = A(i + 1); k.Beam(a0, a1, .034f, colour, .02f); }
        }
        internal static void Broom(Kit k, float x, float y, float z, float leanX, float leanZ) { var foot = V(x, y, z); var head = V(x + leanX, y + 1.35f, z + leanZ); var way = (head - foot).normalized; k.Beam(foot + way * .25f, head, .028f, Kit.Light); var q = Quaternion.FromToRotation(Vector3.up, way); var m = foot + way * .15f; k.Tube(m.x, m.y, m.z, .11f, .3f, Straw, 7, .04f, q); m = foot + way * .29f; k.Tube(m.x, m.y, m.z, .05f, .035f, Brown, 7, -1, q); }
        internal static void Bucket(Kit k, float x, float y, float z, int inside) { k.Tube(x, y + .14f, z, .12f, .28f, Oak, 9, .155f); k.Tube(x, y + .07f, z, .138f, .025f, Iron, 9); k.Tube(x, y + .23f, z, .155f, .025f, Iron, 9); k.Tube(x, y + .272f, z, .135f, .02f, inside, 9); foreach (int s in Both) k.Beam(V(x + s * .15f, y + .28f, z), V(x + s * .03f, y + .4f, z), .014f, Iron); k.Box(x, y + .4f, z, .07f, .022f, .022f, Kit.Light); }
        internal static void Books(Kit k, float x, float y, float z, float w, int seed) { float at = -w / 2; for (int i = 0; at < w / 2 - .06f; i++) { int q = (seed + i * 7) % 11; float t = .035f + q % 4 * .012f, h = .2f + q % 5 * .018f; if (q == 9) { at += .1f; continue; } k.Box(x + at + t / 2, y + h / 2, z, t, h, .16f, new[] { Rust, Navy, Brown, Green, Plum, Teal }[q % 6], q == 4 ? Quaternion.Euler(0, 0, -7) : (Quaternion?)null); at += t + .006f; } }

        static void InnDetails(Place p)
        {
            var k = p.K;
            // ---------- taproom ----------
            Laid(k, 13.35f, 1.005f, 2.26f, .66f, 6, 30, 1); Laid(k, 11.28f, 1.005f, 7.23f, .66f, 6, 0, 4); Laid(k, 7.12f, 1.005f, 11.47f, .66f, 6, 30, 9);
            for (int i = 0; i < 3; i++) Keg(k, 14.3f + i * .78f, .2f, -4.8f); k.Solid(15.08f, .6f, -4.8f, 2.3f, .8f, .74f);
            for (int i = 0; i < 4; i++) Mug(k, 12.1f + i * .17f, 1.265f, -2.72f + i % 2 * .13f, i % 2 == 0 ? Oak : Clay, 1, i * 70); Plate(k, 14.9f, 1.265f, -2.3f, 0, 20); k.Box(15.3f, 1.3f, -2.75f, .3f, .03f, .22f, Brown); k.Box(15.3f, 1.32f, -2.75f, .27f, .02f, .19f, Cream); // the book of debts
            foreach (float z in new[] { -2.2f, 2.7f }) for (int i = 0; i < 6; i++) { if (z > 0 && i % 2 == 0) continue; Ham(k, 9.3f + i * 1.24f, 4.53f, z, (i + (z > 0 ? 1 : 0)) % 3); }
            using (k.In(V(8.31f, 0, -1.25f), 90)) // board with the day's dishes and papers
            {
                k.Box(0, 1.75f, .03f, 1.5f, 1.05f, .06f, Timber); k.Box(0, 1.75f, .065f, 1.36f, .91f, .02f, Plank); for (int i = 0; i < 7; i++) { int c = i % 3; k.Box(-.5f + i % 4 * .33f, 1.97f - i / 4 * .43f, .08f, .22f + c * .03f, .3f, .008f, c == 0 ? Cream : c == 1 ? White : Sand, Quaternion.Euler(0, 0, i * 41 % 11 - 5)); k.Box(-.5f + i % 4 * .33f, 2.08f - i / 4 * .43f, .088f, .022f, .022f, .012f, Red); }
            }
            Hooks(k, 8.31f, 2.0f, 6.28f, 90, Navy, Brown, 0, Rust);
            using (k.In(V(16.69f, 2.0f, 3.02f), -90)) // a target for knives, with the wall around it scarred
            {
                var face = Quaternion.Euler(90, 0, 0); k.Box(0, 0, .02f, 1.15f, 1.15f, .04f, Oak); k.Tube(0, 0, .07f, .43f, .07f, Straw, 14, -1, face); int[] ring = { Red, Cream, Red, Gold }; for (int i = 0; i < 4; i++) k.Tube(0, 0, .108f + i * .004f, .38f - i * .1f, .008f, ring[i], 14, -1, face); foreach (var t in new[] { V(.11f, .06f, 0), V(-.19f, -.14f, 0), V(.43f, .31f, -.06f) }) { k.Beam(V(t.x, t.y, .13f + t.z), V(t.x + .01f, t.y + .03f, .27f + t.z), .022f, Brown); k.Box(t.x, t.y, .125f + t.z, .03f, .008f, .05f, Steel); }
            }
            using (k.In(V(9.9f, 3.9f, -5.2f))) { k.Ball(0, 0, .05f, .34f, .46f, .1f, Kit.Light, 9, 5); k.Tube(0, .02f, .1f, .065f, .012f, Ink, 9, -1, Quaternion.Euler(90, 0, 0)); k.Box(0, .42f, .05f, .05f, .5f, .03f, Wood); k.Box(0, .7f, .045f, .085f, .14f, .03f, Bark); foreach (int s in Both) k.Box(s * .009f, .27f, .108f, .004f, .78f, .004f, Cream); } // a lute, above the door to the kitchen
            foreach (float x in new[] { 11.65f, 12.65f, 13.65f }) Shoe(k, x, 3.75f, -5.2f, 0, 1.9f, x == 12.65f ? Gold : Steel);
            Broom(k, 8.62f, .2f, -4.72f, -.2f, -.28f);
            k.Box(9.1f, .212f, 2, 1.1f, .02f, 1.7f, Straw); k.Box(9.1f, .215f, 2, .9f, .02f, 1.5f, Brown); // mat behind the yard door
            // ---------- kitchen ----------
            k.Box(13.6f, 3.42f, -7.1f, 3.2f, .05f, .05f, Iron); foreach (int s in Both) k.Box(13.6f + s * 1.5f, 4, -7.1f, .03f, 1.14f, .03f, Iron); for (int i = 0; i < 6; i++) Pan(k, 12.35f + i * .5f, 3.42f, -7.1f, .1f + (i * 5 % 4) * .032f, i % 3 == 1 ? Brass : Iron);
            for (int i = 0; i < 7; i++) if (i != 3) Ham(k, 9.1f + i * 1.15f, 4.53f, -12, 2 - i % 3);
            using (k.In(V(9.15f, .222f, -13.75f))) { k.Tube(0, .36f, 0, .36f, .72f, Wood, 9, .33f); k.Tube(0, .725f, 0, .3f, .012f, Kit.Light, 9); k.Solid(0, .36f, 0, .66f, .72f, .66f); k.Box(.06f, .86f, 0, .2f, .15f, .014f, Steel, Quaternion.Euler(0, 24, 14)); k.Beam(V(-.03f, .88f, .02f), V(-.2f, .99f, .09f), .03f, Brown); k.Ball(-.1f, .77f, -.12f, .17f, .09f, .12f, Red, 6, 4); }
            k.Sack(16.25f, .222f, -11.1f); k.Sack(16.2f, .222f, -11.75f, Straw); k.Solid(16.2f, .5f, -11.4f, .75f, .8f, 1.3f); Bucket(k, 16.3f, .222f, -12.75f, Ice); Bucket(k, 15.95f, .222f, -13.25f, Ice); k.Solid(16.13f, .42f, -13, .66f, .4f, .84f);
            k.Beam(V(15.15f, .222f, -14.3f), V(15.28f, 1.95f, -14.64f), .035f, Kit.Light); k.Box(15.285f, 2.06f, -14.655f, .34f, .4f, .025f, Kit.Light, Quaternion.Euler(-11, 0, -4)); // the shovel for the oven
            for (int i = 0; i < 5; i++) k.Tube(15.9f, 1.31f + i * .022f, -6.62f, .1f, .02f, i % 2 == 0 ? StonePale : Cream, 9, .13f); Mug(k, 15.55f, 1.3f, -6.75f, Teal, 1.9f, 40); k.Box(16.05f, 1.33f, -9.4f, .46f, .05f, .34f, Kit.Light); k.Box(15.98f, 1.37f, -9.38f, .24f, .012f, .04f, Steel); k.Box(16.16f, 1.37f, -9.38f, .12f, .028f, .03f, Brown); for (int i = 0; i < 3; i++) k.Ball(15.72f + i * .07f, 1.34f, -9.75f, .1f, .09f, .1f, i == 1 ? Orange : Red, 6, 4);
            // ---------- rooms of the guests ----------
            int room = 0; foreach (int s in Both) foreach (float z in new[] { -12f, -6, 0, 8.5f })
            {
                float y = Rooms, low = z == -12 ? -14.7f : z == -6 ? -8.92f : z == 0 ? -2.92f : 4.88f; int cloth = room % 2 == 0 ? Navy : Rust, other = new[] { Green, Teal, Plum, Gold }[room % 4]; float window = z == 8.5f ? 6 : z;
                using (k.In(V(s * 10.35f, y, low + .3f))) // washstand against the wall beside the door
                {
                    foreach (int a in Both) foreach (int b in Both) k.Box(a * .38f, .36f, b * .19f, .05f, .72f, .05f, Timber); k.Box(0, .74f, 0, .9f, .05f, .5f, Oak); k.Box(0, .24f, 0, .76f, .03f, .4f, Oak); k.Tube(-.12f, .8f, .02f, .12f, .08f, White, 10, .19f); k.Tube(-.12f, .832f, .02f, .165f, .012f, Ice, 10); k.Tube(.28f, .86f, -.04f, .075f, .2f, White, 8, .055f); k.Tube(.28f, .98f, -.04f, .05f, .05f, other, 8, .065f); k.Box(.18f, .262f, 0, .3f, .07f, .26f, White); k.Box(.18f, .33f, 0, .28f, .06f, .25f, other); k.Solid(0, .4f, 0, .9f, .8f, .5f); k.Box(0, 1.62f, -.205f, .44f, .58f, .035f, Oak); k.Box(0, 1.62f, -.184f, .36f, .5f, .012f, Silver);
                }
                Hooks(k, s * 13.1f, y + 1.85f, low + .03f, 0, room % 3 == 0 ? Brown : 0, other, room % 3 == 1 ? Navy : 0);
                float bed = z; using (k.In(V(s * 16.38f, y, bed))) { k.Box(0, .3f, 0, .46f, .6f, .5f, Oak); k.Box(0, .62f, 0, .52f, .05f, .56f, Plank); k.Box(-s * .235f, .36f, 0, .012f, .2f, .36f, Wood); k.Box(-s * .25f, .36f, 0, .03f, .03f, .05f, Brass); k.Solid(0, .32f, 0, .5f, .64f, .54f); }
                Stick(k, s * 16.3f, y + .645f, bed + .12f, false); if (room % 2 == 0) { k.Box(s * 16.36f, y + .67f, bed - .12f, .2f, .05f, .15f, other, Quaternion.Euler(0, 17, 0)); k.Box(s * 16.36f, y + .67f, bed - .12f, .19f, .03f, .154f, Cream, Quaternion.Euler(0, 17, 0)); } else Mug(k, s * 16.35f, y + .645f, bed - .12f, Clay);
                foreach (int e in Both) { k.Box(s * 16.6f, 7.27f, window + e * 1.5f, .1f, 2.34f, .3f, cloth, null, .8f); k.Box(s * 16.57f, 6.98f, window + e * 1.5f, .13f, .07f, .3f, Gold); } k.Tube(s * 16.58f, 8.53f, window, .025f, 3.5f, Brass, 6, -1, Quaternion.Euler(90, 0, 0));
                for (int i = 0; i < 2; i++) { float bx = s * (13.95f + i * .16f), bz = z + 1.39f * (room % 2 == 0 ? 1 : -1); k.Box(bx, y + .14f, bz, .1f, .26f, .11f, Brown); k.Box(bx, y + .045f, bz + .07f, .1f, .08f, .22f, Bark); } // boots at the foot of a bed
                k.Tube(s * 15.1f, y + .1f, z - 1.39f * (room % 2 == 0 ? 1 : -1), .12f, .16f, White, 9, .15f); // and a pot under the other
                using (k.In(V(s * 12.2f, 5.9f, z + 2.31f), room * 9 - 20)) { if (room % 3 != 1) { k.Box(.2f, .1f, 0, .4f, .2f, .24f, Brown, null, .86f); k.Box(.2f, .15f, .125f, .1f, .07f, .02f, Brass); } else { k.Box(.1f, .035f, 0, .5f, .07f, .34f, other); k.Box(.1f, .09f, 0, .46f, .05f, .3f, Cream); } }
                room++;
            }
            // ---------- lounge above the gate ----------
            Stick(k, -1.1f, 6.09f, 11.49f, true, .22f); Stick(k, 1.2f, 6.09f, 11.3f, true, .17f); k.Box(.1f, 6.105f, 11.5f, .5f, .03f, .5f, Bark); for (int i = 0; i < 16; i++) if ((i + i / 4) % 2 == 0) k.Box(-.075f + i % 4 * .115f, 6.123f, 11.33f + i / 4 * .115f, .115f, .008f, .115f, Cream); for (int i = 0; i < 7; i++) k.Tube(-.07f + i * 5 % 4 * .115f, 6.155f, 11.33f + i * 3 % 4 * .115f, .03f, .06f, i % 2 == 0 ? Rust : White, 7, .016f); foreach (int s in Both) { Mug(k, s * .62f, 6.09f, 11.2f + (s > 0 ? .6f : 0), Oak, 1, s * 50); Plate(k, s * 1.55f, 6.09f, 11.72f, s > 0 ? 0 : 2, 30); }
            using (k.In(V(0, Rooms, 14.43f), 180)) // books that travellers left behind
            {
                k.Box(0, 1, -.21f, 3.1f, 2, .04f, Wood); foreach (float x in new[] { -1.53f, -.5f, .5f, 1.53f }) k.Box(x, 1, 0, .06f, 2, .42f, Timber); for (int i = 0; i < 5; i++) k.Box(0, .05f + i * .485f, 0, 3.1f, .05f, .42f, Oak); for (int i = 0; i < 9; i++) { float x = (i % 3 - 1) * 1.02f, y = .56f + i / 3 * .485f; if (i == 4) { k.Ball(x, y + .17f, 0, .26f, .26f, .26f, Teal, 9, 6); k.Tube(x, y + .03f, 0, .09f, .05f, Brass, 8, .04f); } else Books(k, x, y, .03f, .84f - i % 2 * .24f, i * 3); } for (int i = 0; i < 3; i++) { k.Box((i - 1) * 1.02f, .29f, .2f, .92f, .4f, .03f, Wood); k.Box((i - 1) * 1.02f, .31f, .225f, .12f, .03f, .03f, Brass); } k.Solid(0, 1, 0, 3.1f, 2, .44f);
            }
            foreach (int s in Both) { k.Tube(s * 6.9f, 5.42f, 14.2f, .22f, .44f, Clay, 9, .28f); k.Tube(s * 6.9f, 5.65f, 14.2f, .25f, .03f, Bark, 9); for (int i = 0; i < 7; i++) k.Beam(V(s * 6.9f, 5.62f, 14.2f), V(s * 6.9f + Sin(i * 2.4f) * .34f, 6.1f + i % 3 * .17f, 14.1f + Cos(i * 2.4f) * .28f), .075f, Green, .03f); k.Solid(s * 6.9f, 5.6f, 14.2f, .5f, .8f, .5f); }
            // ---------- stable ----------
            for (int i = 0; i < 5; i++) { float z = -14.6f + i * 3.56f + 1.78f; for (int j = 0; j < 16; j++) { float a = j * 2.4f, r = Sqrt((j + .5f) / 16) * 1.35f; k.Box(-14.4f + Sin(a) * r * 1.25f, .213f + j % 3 * .004f, z + Cos(a) * r * .95f, .5f + j % 4 * .12f, .012f, .07f, j % 4 == 0 ? Gold : Straw, Quaternion.Euler(0, j * 47, 0)); } Shoe(k, -11.855f, 2.06f, -14.6f + i * 3.56f, 90, 1.5f, i == 2 ? Gold : Steel); }
            Hooks(k, -8.31f, 2.2f, -6.1f, -90, 0, 0, 0); for (int i = 0; i < 3; i++) using (k.In(V(-8.42f, 2.06f, -6.44f + i * .34f), -90)) for (int j = 0; j < 8; j++) { Vector3 A(int q) => V(.13f * Sin(q * PI / 4), -.3f - .3f * Cos(q * PI / 4), 0); k.Beam(A(j), A(j + 1), .028f, i == 1 ? Bark : Brown); if (j % 4 == 1) k.Box(A(j).x, A(j).y, .018f, .05f, .05f, .02f, Brass); }
            k.Beam(V(-8.75f, .2f, -7.35f), V(-8.36f, 1.75f, -7.4f), .032f, Kit.Light); k.Box(-8.33f, 1.8f, -7.4f, .03f, .03f, .26f, Iron); for (int i = -1; i <= 1; i++) k.Beam(V(-8.33f, 1.8f, -7.4f + i * .11f), V(-8.27f, 2.16f, -7.4f + i * .12f), .018f, Iron); Broom(k, -8.7f, .2f, -7.85f, .28f, .03f); Bucket(k, -8.6f, .2f, -8.5f, Ice); Bucket(k, -8.62f, .2f, -8.9f, Gold); k.Solid(-8.58f, .5f, -8.1f, .5f, .7f, 1.9f);
        }
    }
}
