using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        static readonly int[] Both = { -1, 1 };
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static void DistantPost(Kit k, float x, float low, float high, float z, float size, int colour)
        {
            using (k.In(V(x, (low + high) * .5f, z)))
                for (int i = 0; i < 4; i++)
                    using (k.In(Vector3.zero, 90 * i)) Face(k, 0, 0, size / 2, size, high - low, colour);
        }
        static Quaternion Q(float turn) => Quaternion.Euler(0, turn, 0);
        static void Face(Kit k, float x, float y, float z, float w, float h, int c)
        {
            k.Quad(V(x - w / 2, y - h / 2, z), V(x + w / 2, y - h / 2, z), V(x + w / 2, y + h / 2, z), V(x - w / 2, y + h / 2, z), c);
        }
        static void Stripe(Kit k, float a, float b, float x, float y, float z, float w, int c)
        {
            var t = V(y - b, a - x, 0).normalized * (w / 2);
            var l = V(a, b, z); var r = V(x, y, z);
            k.Quad(l + t, r + t, r - t, l - t, c);
        }
        static void Deck(Kit k, float x, float y, float z, float w, float d, int c)
        {
            k.Quad(V(x - w / 2, y, z - d / 2), V(x - w / 2, y, z + d / 2), V(x + w / 2, y, z + d / 2), V(x + w / 2, y, z - d / 2), c);
        }
        static void Base(Place p, float x, float z, float w, float d, float top = .2f, int c = Stone)
        {
            p.K.Wall(x, (top - 1.1f) / 2, z, w, top + 1.1f, d, c);
            p.Floor(x, z, w / 2, d / 2, top);
        }
        // Applied joinery. Keep large bands on the distant silhouette.
        static void Batten(Kit k, float x, float y, float z, float w, float h, float d = .15f, int c = Timber)
        {
            if (Plain) Face(k, x, y, z + .023f, w, h, c);
            else k.Box(x, y, z + d * .45f, w, h, d * 1.1f, c);
        }
        static void Pane(Kit k, float x, float sill, float z, float w, float h, bool awake = true, bool pointed = false)
        {
            void Cut(float width, float low, float high, float depth, int c)
            {
                float tip = pointed ? w * .43f : 0;
                Face(k, x, (low + high - tip) / 2, depth, width, high - low - tip, c);
                if (pointed) k.Tri(V(x - width / 2, high - tip, depth), V(x + width / 2, high - tip, depth), V(x, high, depth), c);
            }
            if (!Plain) Cut(w + .16f, sill - .06f, sill + h + .1f, z + .021f, Timber);
            k.Glow = awake; Cut(w, sill, sill + h, z + (Plain ? .02f : .043f), Glass); k.Glow = false;
            if (Plain || pointed) return;
            Face(k, x, sill + h / 2, z + .065f, .073f, h, Timber);
            Face(k, x, sill + h * .53f, z + .067f, w, .08f, Timber);
            k.Box(x, sill - .065f, z + .075f, w + .32f, .14f, .22f, Timber);
            Face(k, x, sill + h + .08f, z + .05f, w + .28f, .18f, Timber);
        }
        static void Entry(Kit k, float x, float floor, float z, float w, float h, int colour, bool pair = true)
        {
            using (k.In(V(x, floor, z)))
            {
                if (Plain) { Face(k, 0, h / 2, -.1f, w, h, Soot); return; }
                foreach (int s in Both)
                {
                    k.Box(s * (w / 2 + .083f), h / 2, 0, .204f, h, .33f, Timber);
                    if (s == -1 && !pair) continue;
                    float a = pair ? w / 2 : w, mid = s * (w / 2 + .13f + a / 2);
                    k.Wall(mid, h / 2, .185f, a, h - .04f, .09f, colour);
                    foreach (float y in new[] { .32f, h - .32f })
                        Face(k, mid, y, .252f, a * .94f, .12f, Iron);
                    k.Box(mid + s * (a / 2 - .21f), h * .46f, .28f, .12f, .36f, .12f, Gold);
                }
                k.Box(0, h + .12f, 0, w + .68f, .25f, .45f, Timber);
            }
        }
        // Local +z faces the public room. Only the jambs and the lintel stop people.
        static void Curtain(Place p, float x, float z, float turn, int cloth)
        {
            var k = p.K;
            using (k.In(V(x, .2f, z), turn))
            {
                // The inside faces enclose 1.60 x 1.40 m, measured from the cloth.
                k.Wall(0, 1.15f, -1.48f, 1.92f, 2.3f, .16f, Soot);
                k.Wall(0, 2.4f, -.68f, 1.96f, .2f, 1.8f, Timber);
                Deck(k, 0, .046f, -.7f, 1.6f, 1.4f, Soot);
                foreach (int s in Both)
                {
                    k.Wall(s * .88f, 1.15f, -.7f, .16f, 2.3f, 1.4f, Dark);
                    k.Wall(s * .83f, 1.15f, .095f, .26f, 2.3f, .19f, Timber);
                    k.Box(s * .35f, 1.175f, 0, .70f, 2.25f, .08f, cloth);
                    Face(k, s * .369f, .22f, .069f, .662f, .072f, Gold);
                    Face(k, s * .035f, 1.175f, .068f, .07f, 2.25f, Soot);
                    foreach (float a in new[] { .16f, .44f })
                    {
                        float u = s * a;
                        var bottom = V(u, .29f, .092f);
                        var top = V(u, 2.3f, .148f);
                        foreach (int e in Both)
                        {
                            var l = V(u + e * .04f, .29f, .04f);
                            var h = V(u + e * .09f, 2.3f, .04f);
                            if (e < 0) k.Quad(l, bottom, top, h, cloth == Teal ? Navy : Brick);
                            else k.Quad(bottom, l, h, top, cloth);
                        }
                    }
                }
                p.Stand("door", 0, -.7f, 180);
            }
        }
        static void Lantern(Place p, float x, float y, float z, float top)
        {
            if (Plain) return;
            var k = p.K; p.Lamp(x, y, z);
            k.Box(x, (top + y + .27f) / 2, z, .052f, top - y - .27f, .052f, Iron);
            k.Glow = true; k.Box(x, y, z, .32f, .48f, .32f, Lit); k.Glow = false;
            k.Box(x, y + .29f, z, .48f, .16f, .48f, Iron, null, .54f);
            k.Box(x, y - .28f, z, .39f, .09f, .39f, Iron);
        }
        static void Rail(Kit k, float x, float floor, float z, float length, float turn = 0, int bays = 2, bool cross = false, bool joinEnds = false)
        {
            using (k.In(V(x, floor, z), turn))
            {
                k.Solid(0, .54f, 0, length, 1.08f, .13f);
                if (Plain)
                {
                    Face(k, 0, .96f, 0, length, .19f, Timber);
                    using (k.In(Vector3.zero, 180)) Face(k, 0, .96f, 0, length, .19f, Timber);
                    return;
                }
                k.Box(0, 1, 0, length + .12f, .14f, .18f, Oak);
                k.Box(0, .23f, 0, length, .1f, .12f, Timber);
                for (int i = 0; i <= bays; i++)
                {
                    float a = length * (i / (float)bays - .5f);
                    if (!joinEnds || (i > 0 && i < bays)) k.Box(a, .53f, 0, .15f, 1.1f, .15f, Timber);
                    if (cross && i < bays) foreach (int s in Both)
                        k.Beam(V(a, .58f + s * .33f, 0), V(a + length / bays, .58f - s * .33f, 0), .09f, Timber);
                }
            }
        }
        // Flight rises towards +z. Underside follows the collision plane.
        static void Flight(Kit k, float x, float y, float start, float end, float width, float rise, int n)
        {
            float run = end - start, d = run / n, h = rise / n;
            var q = Quaternion.Euler(-Atan2(rise, run) * Rad2Deg, 0, 0);
            k.Wall(x, y + rise / 2 - .07f, start + run / 2, width, .16f, Sqrt(run * run + rise * rise), Timber, q);
            foreach (int s in Both)
            {
                float a = x + s * (width / 2 - .06f);
                k.Solid(a, y + rise / 2 + .5f, start + run / 2, .14f, 1.05f, run / Cos(Atan2(rise, run)), q);
                if (Plain) continue;
                k.Beam(V(a, y + 1, start), V(a, y + rise + 1, end), .14f, Oak);
                k.Beam(V(a, y, start), V(a, y + rise, end), .24f, Timber);
                for (int i = 0; i <= 4; i++) k.Box(a, y + .49f + rise * i / 4, start + i * run / 4, .13f, 1.06f, .13f, Timber);
            }
            if (Plain) return;
            for (int i = 1; i <= n; i++)
            {
                float b = start + (i - 1) * d, t = y + h * i;
                Deck(k, x, t, b + d / 2, width, d, Plank);
                using (k.In(V(x, t - h / 2, b), 180)) Face(k, 0, 0, 0, width, h, Wood);
                foreach (int s in Both)
                {
                    var a = V(x + s * width / 2, t, b); var m = V(a.x, t - h, b); var f = V(a.x, t, b + d);
                    if (s > 0) k.Tri(a, f, m, Wood); else k.Tri(a, m, f, Wood);
                }
            }
        }
        static void Counter(Place p, float x, float z, float turn, float w, int staff, int guests, float floor = .2f)
        {
            var k = p.K;
            using (k.In(V(x, floor, z), turn))
            {
                k.Wall(0, .47f, 0, w, .94f, .78f, Wood);
                k.Box(0, 1, 0, w + .24f, .13f, 1, Plank);
                k.Box(0, .1f, 0, w + .12f, .2f, .85f, Timber);
                for (int i = 0; i <= guests; i++) k.Box(w * (i / (float)guests - .5f), .53f, .39f, .11f, .81f, .1f, Timber);
                for (int i = 0; i < staff; i++) p.Stand("work", 1.4f * (i - (staff - 1) * .5f), -1.04f, 0);
                for (int i = 0; i < guests; i++) p.Stand("visit", 1.19f * (i - (guests - 1) * .5f), 1.1f, 180);
            }
        }
        static void Stool(Place p, float x, float z, float turn)
        {
            var k = p.K;
            using (k.In(V(x, 0, z), turn))
            {
                p.Stand("sit", 0, 0, 0);
                k.Wall(0, .59f, 0, .54f, .12f, .52f, Plank);
                foreach (int s in Both) k.Box(s * .17f, .37f, 0, .095f, .34f, .38f, Timber);
            }
        }
        static void Round(Place p, float x, float z, int count = 4, float turn = 0)
        {
            var k = p.K;
            using (k.In(V(x, .2f, z)))
            {
                k.Tube(0, .74f, 0, .94f, .13f, Plank, 10);
                k.Tube(0, .34f, 0, .45f, .68f, Wood, 6, .24f);
                k.Solid(0, .4f, 0, 1.62f, .8f, 1.62f);
                for (int i = 0; i < count; i++)
                    using (k.In(Vector3.zero, turn + i * 360f / count)) Stool(p, 0, 1.36f, 180);
                // A jug of beer and a smaller one of wine.
                Jug(k, .15f, .805f, .11f, Teal, 70);
                Jug(k, -.15f, .805f, -.11f, Clay, -10, .74f);
            }
        }
        static void Bed(Kit k, float x, float y, float z, float turn, int colour, bool bunk = false)
        {
            using (k.In(V(x, y, z), turn))
            {
                float h = bunk ? 1.95f : .78f;
                foreach (int s in Both) foreach (int e in Both) k.Box(s * .57f, h / 2, e * 1.06f, .13f, h, .13f, Timber);
                k.Solid(0, h / 2, 0, 1.24f, h, 2.24f);
                for (int i = 0; i < (bunk ? 2 : 1); i++) using (k.In(V(0, i * 1.28f, 0)))
                {
                    k.Box(0, .285f, 0, 1.2f, .21f, 2.14f, Wood);
                    k.Box(0, .42f, 0, 1.08f, .12f, 2.04f, Cream);
                    k.Box(0, .44f, .32f, 1.12f, .14f, 1.44f, colour);
                    k.Box(0, .56f, -.74f, .75f, .16f, .42f, White, null, .86f);
                }
            }
        }
    }
}
