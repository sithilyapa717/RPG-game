using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static Aldermere.Town.Editing.Models.Rural;
using W = Aldermere.Town.Editing.Models.WorkRow;
using I = Aldermere.Town.Editing.Models.GuildSquare;

namespace Aldermere.Town.Editing.Models
{
    /// Where a village meets: inn, chapel, hall and school.
    public static partial class VillageRow
    {
        public static void Inn(Place p)
        {
            var k = p.K; using (Ground(p, 5, 5)) { const float h = 3.25f; Walls(p, 0, 0, 4.9f, 4.9f, h, Cream, 1, true, Door('f', 0), Light('f', -3.1f, 1.3f), Light('f', 3.1f, 1.3f), Light('r', 2.9f, 1.2f), Light('r', .2f, 1.2f), Light('l', 3.2f, 1), Light('b', -3, .9f, 1.3f, 2.2f, false), Light('b', 2.6f, .9f, 1.3f, 2.2f, false));
                Cover(k, 0, 0, 4.9f, 4.9f, h, 4.3f, Thatch, true, Cream, true); foreach (int s in S) Dormer(k, s * 2.4f, 4.15f, 1.4f, 4.35f, 1, Thatch, Cream, true, 0, 4.9f, h, 4.3f); foreach (int s in S) Settle(k, s * 3.1f, 5.3f, 0, 1.9f); Slab(k, 0, 5.35f, 2.3f, .9f);
                Sign(k, -2, 2.32f, 4.95f, Green, m => { m.Ball(.02f, -.06f, .02f, .44f, .2f, .05f, Cream, 8, 4); m.Ball(.2f, -.03f, .03f, .2f, .15f, .05f, Cream, 7, 4); m.Box(.12f, .05f, .05f, .2f, .05f, .03f, Cream, Q(0, 0, 14)); m.Box(.1f, .01f, .055f, .18f, .04f, .03f, Sand, Q(0, 0, 6)); m.Box(.23f, -.02f, .06f, .05f, .012f, .01f, Ink); m.Ball(-.22f, -.07f, .02f, .09f, .09f, .05f, White, 6, 4); });
                Fireplace(k, -4.05f, .7f, 90, 8.7f, 2.1f); if (Plain) return;
                // the back of the house is the family's own
                using (k.In(V(0, 0, -2.95f))) k.Side(9.2f, h, .2f, Cream, new Gap(-3.1f, 0, 2.3f, 1.4f)); W.Curtain(p, -3.1f, -3f); W.Counter(k, 1.6f, -1.45f, 3.6f, .7f); p.Stand("work", .7f, -2.25f, 0); p.Stand("work", 2.5f, -2.25f, 0); p.Stand("visit", .6f, -.65f, 180); p.Stand("visit", 2, -.65f, 180);
                I.Keg(k, 3.9f, 0, -2.5f); for (int i = 0; i < 2; i++) { k.Box(1.5f, 1.45f + i * .5f, -2.72f, 3.1f, .05f, .26f, Plank); for (int j = 0; j < 7; j++) { if ((i * 3 + j) % 5 == 4) continue; if ((i + j) % 2 == 0) I.Mug(k, .2f + j * .42f, 1.475f + i * .5f, -2.72f, j % 4 == 0 ? Clay : Oak, 1.1f, j * 50); else I.Jug(k, .2f + j * .42f, 1.475f + i * .5f, -2.72f, j % 3 == 0 ? Teal : Clay, j * 70, .9f); } } I.Mug(k, 2.9f, 1.105f, -1.4f, Oak, 1.2f, 30); I.Plate(k, 1.3f, 1.105f, -1.5f, 1, 20); I.Jug(k, .15f, 1.105f, -1.5f, Clay, 200);
                Long(p, 2.85f, .8f, 1.7f, 3, true); Long(p, 2.85f, 3.45f, 1.7f, 5, true); W.Table(k, -2.7f, 3.45f, 1.5f, .8f, .76f); W.Seats(p, -2.7f, 2.72f, 2, 0); k.Solid(-2.7f, .4f, 3.45f, 1.5f, .8f, .8f); I.Mug(k, -3, .76f, 3.3f, Oak, 1, 10); I.Plate(k, -2.35f, .76f, 3.35f, 0, 40); I.Stick(k, -2.7f, .76f, 3.6f, true);
                Lamp(p, 0, 2.6f, h - .2f); Lamp(p, .4f, -1, h - .2f, 2.55f); I.Hooks(k, 4.55f, 1.75f, -1.6f, -90, Brown, Teal, Green); I.Broom(k, -4.3f, 0, -2.3f, -.12f, -.2f); for (int i = 0; i < 3; i++) I.Ham(k, -1.6f + i * .5f, 3.1f, -2.2f, i);
            }
        }
        /// A long table with a bench on either side, two seats each.
        static void Long(Place p, float x, float z, float w, int seed, bool candle) { var k = p.K; W.Table(k, x, z, w, .78f, .76f); W.Seats(p, x, z - .72f, 2, 0); W.Seats(p, x, z + .72f, 2, 180); if (Plain) return; for (int i = 0; i < 4; i++) { float a = x - w * .28f + i % 2 * w * .56f, b = z + (i < 2 ? -.2f : .2f); if (R(seed, i) > .25f) I.Mug(k, a + .16f, .76f, b, i % 2 == 0 ? Oak : Clay, 1, i * 77); if (R(seed, i + 7) > .4f) I.Plate(k, a - .1f, .76f, b, (seed + i) % 3, i * 50); } if (candle) I.Stick(k, x, .76f, z, true); }

        public static void Chapel(Place p)
        {
            var k = p.K; using (Ground(p, 4.6f, 8, StoneLight)) { const float h = 4.1f; Walls(p, 0, 0, 4.4f, 7.75f, h, White, .7f, false, Door('f', 0, 2, 2.9f, Brown), Round('r', -4.6f), Round('r', -1.4f), Round('r', 1.8f), Round('r', 5), Round('l', -4.6f), Round('l', -1.4f), Round('l', 1.8f), Round('l', 5)); Cover(k, 0, 0, 4.4f, 7.75f, h, 4.7f, Shingle, false, White, false, 0, 4, .6f, .35f);
                foreach (int s in S) foreach (float z in new[] { -6.2f, -3, .2f, 3.4f, 6.6f }) { k.Box(s * 4.48f, 1.1f, z, .34f, 2.6f, .6f, Stone, null, .8f); k.Box(s * 4.46f, 2.45f, z, .36f, .1f, .62f, StoneLight); } Sun(k, 0, 4.55f, 7.84f, .62f); Slab(k, 0, 8.3f, 3, 1); Slab(k, 0, 8.6f, 3.8f, 1, -.14f);
                // the bell hangs over the door
                using (k.In(V(0, 8.55f, 6.3f))) { k.Box(0, .25f, 0, 1.5f, .9f, 1.5f, Wood); foreach (int a in S) foreach (int b in S) k.Box(a * .62f, 1.35f, b * .62f, .16f, 1.4f, .16f, Timber); k.Box(0, 2.05f, 0, 1.6f, .14f, 1.6f, Timber); Vector3 top = V(0, 3.5f, 0), A = V(-1.02f, 2.08f, 1.02f), B = V(1.02f, 2.08f, 1.02f), C = V(1.02f, 2.08f, -1.02f), D = V(-1.02f, 2.08f, -1.02f); k.Tri(A, B, top, Timber); k.Tri(B, C, top, Wood); k.Tri(C, D, top, Timber); k.Tri(D, A, top, Wood); k.Quad(D, C, B, A, Timber); k.Ball(0, 3.55f, 0, .2f, .2f, .2f, Gold, 7, 4); if (!Plain) { k.Tube(0, 1.36f, 0, .36f, .5f, Brass, 9, .2f); k.Tube(0, 1.08f, 0, .42f, .1f, Brass, 9, .37f); k.Tube(0, 1.02f, 0, .07f, .14f, Iron, 6); k.Box(0, 1.66f, 0, 1.24f, .14f, .14f, Oak); k.Box(0, 1.94f, 0, .05f, .5f, .05f, Iron); } }
                if (Plain) return;
                // four rows of two benches, the altar with the rising sun on two steps, candles
                for (int i = 0; i < 4; i++) foreach (int s in S) { float z = 4.6f - i * 1.75f; k.Box(s * 2.5f, .41f, z, 2.3f, .08f, .44f, Plank); foreach (int e in S) k.Box(s * 2.5f + e * 1, .2f, z, .1f, .4f, .4f, Wood); k.Box(s * 2.5f, .78f, z + .23f, 2.3f, .34f, .05f, Oak); foreach (int e in S) k.Box(s * 2.5f + e * 1, .6f, z + .23f, .09f, .5f, .06f, Wood); k.Solid(s * 2.5f, .45f, z + .1f, 2.3f, .9f, .5f); if (i < 3) { p.Stand("sit", s * 1.95f, z, 180); if (i < 2) p.Stand("sit", s * 3.1f, z, 180); } } for (int i = 0; i < 6; i++) p.Stand("pray", -2.6f + i % 3 * 2.6f, -2.5f - i / 3 * 1.2f, 180);
                k.Wall(0, .1f, -6.1f, 4.2f, .2f, 2.5f, StoneLight); p.Floor(0, -6.1f, 2.1f, 1.25f, .4f); k.Wall(0, .72f, -6.35f, 1.9f, 1.04f, .8f, StonePale); k.Box(0, 1.28f, -6.35f, 2.1f, .1f, .95f, White); k.Box(0, 1.1f, -5.94f, .7f, .6f, .03f, Gold); W.Mat(k, 0, .225f, -5.2f, 1.5f, .7f, Red); W.Mat(k, 0, .03f, .8f, 1.3f, 11, Plum); foreach (int s in S) { I.Stick(k, s * .7f, 1.33f, -6.35f, true, .28f); k.Tube(s * 1.75f, .75f, -6.3f, .05f, 1.1f, Brass, 7); k.Tube(s * 1.75f, 1.3f, -6.3f, .06f, .1f, Brass, 8, .15f); Fires.Torch(k, s * 1.75f, 1.35f, -6.3f, .6f, 5 + s, false); }
                using (k.In(V(0, 0, -7.38f))) { k.Box(0, 2.9f, 0, 3.2f, .12f, .14f, Gold); Sun(k, 0, 2.96f, .06f, .8f, 11); k.Box(0, 2.2f, .02f, 3.2f, 1.3f, .05f, Teal); for (int i = 0; i < 4; i++) k.Box(-1.1f + i * .73f, 2.1f + i % 2 * .1f, .06f, .5f, .07f, .02f, i % 2 == 0 ? Pale : White); } p.Stand("work", 0, -5.25f, 0); W.Curtain(p, 3.1f, -6.1f, 0);
                foreach (float z in new[] { 3.5f, -1.5f }) Lamp(p, 0, z, h - .2f, 3.1f); k.Tube(-3.5f, .5f, 6.5f, .22f, 1, StoneLight, 8, .3f); k.Tube(-3.5f, 1.03f, 6.5f, .42f, .16f, StonePale, 9, .46f); k.Tube(-3.5f, 1.115f, 6.5f, .36f, .01f, Teal, 9); k.Solid(-3.5f, .5f, 6.5f, .8f, 1, .8f);
            }
        }

        public static void VillageHall(Place p)
        {
            var k = p.K; using (Ground(p, 6.6f, 4.9f)) { const float h = 3.6f; Walls(p, 0, -1.1f, 6.45f, 3.7f, h, Plaster, 1.1f, true, Door('f', 0, 2.1f, 2.8f, Brown), Light('f', -4.3f, 1.5f, 1.2f, 2.6f), Light('f', 4.3f, 1.5f, 1.2f, 2.6f), Light('r', -.4f, 1.2f, 1.2f, 2.6f), Light('l', -.4f, 1.2f, 1.2f, 2.6f), Light('b', .95f, .8f, 1.4f, 2.5f), Light('b', 3.6f, 1.1f, 1.4f, 2.5f)); Cover(k, 0, -1.1f, 6.45f, 3.7f, h, 4.1f, Shingle, true, Plaster, true, 1, 4, .5f, .45f);
                // the porch where the elder sits
                using (k.In(V(0, 0, 3.55f))) { foreach (float x in new[] { -2.9f, -1.35f, 1.35f, 2.9f }) { k.Box(x, 1.3f, 1.05f, .22f, 2.6f, .22f, Timber); k.Box(x, .2f, 1.05f, .36f, .4f, .36f, StoneLight); k.Solid(x, 1.2f, 1.05f, .25f, 2.4f, .25f); foreach (int s in S) if (!Plain && Mathf.Abs(x + s) < 3) k.Beam(V(x, 2, 1.05f), V(x + s * .5f, 2.55f, 1.05f), .1f, Timber); } k.Box(0, 2.68f, 1.05f, 6.5f, .2f, .22f, Timber); } Wing(k, 0, 4.66f, 3.3f, 2.78f, 2.2f, Shingle, .3f, .32f, -1.1f, 2.6f, h, 4.1f, Plaster, false); Braces(k, 0, 4.66f, 3.3f, 2.78f, 2.2f); k.Tube(0, 3.5f, 4.72f, .36f, .08f, Brass, Plain ? 7 : 12, .36f, Q(90, 0, 0)); Slab(k, 0, 5.3f, 3, .9f);
                Stack(k, 5.1f, -2.6f, 0, 8.6f, .9f); if (Plain) return; W.Seats(p, 2.2f, 3.05f, 1, 0); k.Box(2.2f, .85f, 2.8f, .94f, .6f, .06f, Oak); foreach (int s in S) k.Box(2.2f + s * .44f, .62f, 3.05f, .06f, .36f, .45f, Oak);
                // the long table under the map of the fields, the notices by the door
                W.Table(k, -1, -1.35f, 4.2f, 1, .78f, Oak); W.Seats(p, -1, -2.25f, 4, 0); W.Seats(p, -1, -.45f, 3, 180); for (int i = 0; i < 4; i++) W.Pen(k, -2.5f + i * 1.05f, .78f, -1.35f + (i % 2 - .5f) * .36f); I.Stick(k, -.2f, .78f, -1.35f, true); using (k.In(V(-1.5f, 2, -4.42f))) { k.Box(0, 0, 0, 2.9f, 1.5f, .06f, Timber); k.Box(0, 0, .03f, 2.74f, 1.36f, .03f, Cream); int[] field = { Green, Straw, 46, Gold, Sand, Green, Straw, 46 }; for (int i = 0; i < 8; i++) k.Box(-1.05f + i % 4 * .62f + i / 4 * .14f, .3f - i / 4 * .58f, .05f, .52f - i % 3 * .05f, .44f, .012f, field[i], Q(0, 0, i * 3 - 9)); k.Beam(V(-1.3f, -.6f, .062f), V(.1f, .02f, .062f), .05f, Teal, .01f); k.Beam(V(.1f, .02f, .062f), V(1.3f, .1f, .062f), .05f, Teal, .01f); }
                foreach (int s in S) using (k.In(V(s * 2, 1.75f, 2.74f))) { k.Box(0, 0, 0, 1.3f, 1, .05f, Wood); for (int i = 0; i < 5; i++) k.Box(-.42f + i % 3 * .42f, .2f - i / 3 * .46f, .035f, .28f + i % 2 * .06f, .32f, .012f, i % 2 == 0 ? White : Cream, Q(0, 0, R(s + 3, i) * 10 - 5)); }
                W.Counter(k, 4.1f, -.9f, 2.6f, .7f); p.Stand("work", 3.5f, -1.75f, 0); p.Stand("work", 4.7f, -1.75f, 0); p.Stand("visit", 3.4f, -.05f, 180); p.Stand("visit", 4.6f, -.05f, 180); p.Stand("visit", -3.9f, .7f, 180); W.Pen(k, 3.6f, 1.1f, -.95f); I.Books(k, 4.7f, 1.105f, -.9f, .5f, 3); Fireplace(k, 5.1f, -3.5f, 0, 3.0f, 1.5f); W.Curtain(p, -5.2f, -3f, 0); foreach (float x in new[] { -2.8f, 1, 4.2f }) Lamp(p, x, -.6f, h - .2f, 2.65f); for (int i = 0; i < 3; i++) I.Books(k, 2.2f, 1 + i * .45f, -4.3f, 1.2f, i + 5); for (int i = 0; i < 4; i++) k.Box(2.2f, .97f + i * .45f, -4.3f, 1.4f, .05f, .3f, Plank); foreach (int s in S) k.Box(2.2f + s * .7f, 1.2f, -4.3f, .06f, 2.4f, .3f, Oak); k.Solid(2.2f, 1.2f, -4.3f, 1.46f, 2.4f, .34f);
            }
        }
    }
}
