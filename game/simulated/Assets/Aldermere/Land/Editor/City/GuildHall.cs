using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        const float Loft = 5.6f;
        public static void GuildHall(Place p)
        {
            p.Size(16, 10.5f);
            var k = p.K;
            Base(p, -1.5f, 0, 28.15f, 21);
            using (k.In(V(-1.5f, 0, 0)))
            {
                HallWalls(k);
                Stonework(p);
                GreatRoof(k);
                k.Box(0, 12.41f, -9.21f, 2, 13.6f, .91f, Brick);
                k.Box(0, 19.12f, -9.21f, 2.32f, .33f, 1.24f, Timber);
                Porch(p);
                Watch(k);
                Gallery(k);
                if (Plain) return;
                HallWork(p);
                GuildFittings(p);
            }
        }
        static void HallWalls(Kit k)
        {
            using (k.In(V(0, .2f, 6.85f))) k.Side(28, 5.15f, .3f, StoneLight, new Gap(-9, 0, 2.85f, 2.35f), new Gap(0, 0, 3.6f, 4.25f));
            Entry(k, 0, .2f, 7, 4.25f, 3.6f, Navy);
            Entry(k, -9, .2f, 7, 2.35f, 2.85f, Brown);
            using (k.In(V(0, .2f, -10.25f))) k.Side(28, 5.15f, .3f, StoneLight, new Gap(7, 0, 3.1f, 3));
            using (k.In(V(0, 0, -10.4f), 180)) Entry(k, -7, .2f, 0, 3, 3.1f, Navy);
            foreach (int s in Both)
            {
                if (s > 0) k.Wall(13.85f, 2.775f, -1.625f, .3f, 5.15f, 16.95f, StoneLight);
                else using (k.In(V(-13.85f, .2f, -1.625f), -90))
                    k.Side(16.95f, 5.15f, .3f, StoneLight, new Gap(-4.575f, 0, 3, 2.1f));
                if (s < 0) k.Wall(-13.85f, 7.45f, 0, .3f, 4.2f, 20.2f, Plaster);
                else using (k.In(V(13.85f, 5.35f, 0), 90)) k.Side(20.2f, 4.2f, .3f, Plaster, new Gap(1.17f, .25f, 3.2f, 1.66f));
                k.Wall(0, 7.45f, s * 10.25f, 28, 4.2f, .3f, Plaster);
                using (k.In(V(s * 14, 0, 0), 90 * s))
                {
                    if (s < 0) Batten(k, 0, 5.55f, 0, 20.95f, .51f, .25f);
                    else
                    {
                        Batten(k, -5.38f, 5.55f, 0, 10.18f, .51f, .25f);
                        Batten(k, 9.04f, 5.55f, 0, 2.87f, .51f, .25f);
                    }
                    Batten(k, 0, 9.34f, 0, 20.95f, .36f, .22f);
                    for (int i = -2; i <= 2; i++) Batten(k, i * 5.1f, 7.45f, 0, .33f, 3.85f, .17f);
                    for (int i = -2; i < 2; i++)
                    {
                        float a = (i + .5f) * 5.1f;
                        if (s == 1 && (i == 0 || i == 1)) continue;
                        foreach (int e in Both) Pane(k, a + e * .69f, 6.7f, 0, 1.05f, 1.98f, false);
                        if (!Plain) foreach (int e in Both) Stripe(k, a - 2.35f, 6.18f - e * .42f, a + 2.35f, 6.18f + e * .42f, .023f, .14f, Timber);
                    }
                }
                using (k.In(V(0, 0, s * 10.4f), s > 0 ? 0 : 180))
                {
                    Batten(k, 0, 5.57f, 0, 28.31f, .55f, .28f);
                    Batten(k, 0, 9.38f, 0, 28.36f, .44f, .23f);
                    Batten(k, 0, 6.8f, 0, 27.9f, .22f);
                    foreach (float a in new[] { -13.65f, -7, -4, 4, 7, 13.65f })
                        Batten(k, a, 7.53f, 0, .48f, 3.86f, .22f);
                    foreach (int e in Both)
                    {
                        foreach (float a in new[] { .83f, 2.21f, 5.53f, 9, 10.45f, 11.9f })
                            Pane(k, e * a, 6.86f, 0, .99f, 2.06f, true, true);
                        if (s < 0 && e > 0) foreach (float a in new[] { 5.49f, 7.51f, 9.72f, 12.95f }) Pane(k, a, 1.5f, 0, 1.08f, 2.23f);
                        if (s < 0 && e < 0) foreach (float a in new[] { 11.3f, 12.8f }) Pane(k, -a, 1.5f, 0, .92f, 2.23f);
                        if (Plain && s < 0) continue;
                        float[] xs = { 0, 4, 7, 10.45f, 13.65f };
                        for (int i = 1; i < xs.Length; i++)
                        {
                            if (!Plain && (i != 1 || e == 1)) Batten(k, e * xs[i - 1], 6.28f, 0, .24f, .99f, .17f);
                            foreach (int d in Both) Stripe(k, e * xs[i - 1], 6.27f + d * .5f, e * xs[i], 6.27f - d * .5f, .032f, .203f, Timber);
                        }
                    }
                }
            }
        }

        static void Stonework(Place p)
        {
            var k = p.K;
            void Course(float a, float b)
            {
                Batten(k, (a + b) / 2, .65f, 0, b - a, .9f, .095f, Stone);
                Batten(k, (a + b) / 2, 1.14f, 0, b - a, .17f, .16f, StonePale);
            }
            using (k.In(V(-14, 0, 0), -90))
            {
                Course(-10.42f, -7.25f);
                Course(-5.15f, 7);
                Entry(k, -6.2f, .2f, 0, 2.1f, 3, Navy);
                foreach (int s in Both)
                {
                    if (Plain) Face(k, -6.2f + s * 1.70f, 1.7f, .24f, 1.05f, 3, Navy);
                    else k.Box(-6.2f + s * 1.14f, 1.7f, -.21f, .18f, 3, .29f, Timber);
                }
                if (!Plain) k.Box(-6.2f, 3.32f, -.26f, 2.49f, .24f, .24f, Timber);
                k.Box(-6.2f, 4.68f, .36f, .16f, .18f, .96f, Timber);
                Lantern(p, -6.2f, 3.92f, .72f, 4.68f);
                foreach (float u in new[] { -9.21f, -3.13f, -1.74f, 1.36f, 2.75f, 4.72f, 6.11f })
                {
                    Pane(k, u, 1.65f, 0, 1.02f, 2.36f);
                    if (!Plain) using (k.In(V(u, 0, -.30f), 180)) Pane(k, 0, 1.65f, 0, 1.02f, 2.36f);
                }
                foreach (float u in new[] { -10.18f, -4.01f, -.23f, 3.74f, 6.86f })
                    Batten(k, u, 3.26f, 0, .23f, 4.09f, .16f, Timber);
            }
            using (k.In(V(14, 0, 0), 90))
            {
                Course(-7, -.2f); Course(7.5f, 10.42f);
                foreach (float a in new[] { -5.72f, -4.35f, -2.41f, -1.04f, 8.27f, 9.61f })
                    Pane(k, a, 1.65f, 0, .93f, 2.36f, false);
            }
            using (k.In(V(17.46f, 0, -3.65f), 90))
            {
                Course(-3.85f, 3.85f);
                foreach (int s in Both) Pane(k, 2.24f * s, 1.91f, 0, .46f, 2.12f, false, true);
            }
            using (k.In(V(0, 0, 7)))
            {
                Course(-14, -10.18f); Course(-7.82f, -2.13f);
                Course(2.13f, 6.5f); Course(11.5f, 14);
                foreach (float a in new[] { -12.02f, -5.55f, 5.49f, 12.65f })
                    Pane(k, a, 1.6f, 0, 1.25f, 2.21f, true, true);
            }
        }

        // Three parallel ridges. Each wing falls to the same valley as the main gable.
        static void GreatRoof(Kit k)
        {
            const float top = 18.35f, edge = 9.5f, span = 7.3f, run = 10.9f;
            const float half = 3.62f, wing = edge + half * (top - edge) / span;
            void Slope(float x, float y, float foot, float back, float front, float low = edge)
            {
                var a = V(x, y, back); var b = V(x, y, front);
                var c = V(foot, low, front); var d = V(foot, low, back);
                if (foot < x) (a, b, c, d) = (b, a, d, c);
                var up = V(0, .35f, 0);
                k.Quad(a + up, b + up, c + up, d + up, Tile);
                k.Quad(d, c, b, a, Wood);
                if (Abs(foot) > span) k.Quad(d, d + up, c + up, c, Tile);
            }
            foreach (int e in Both)
            {
                float ridge = e * (span + half);
                Slope(0, top, e * span, -run, run);
                Slope(ridge, wing, e * span, -run, run);
                if (e < 0) Slope(ridge, wing, ridge - half, -run, run);
                else
                {
                    // Stop at the tower wall so the third flight has a clear head.
                    Slope(ridge, wing, ridge + half, -run, -7.5f);
                    Slope(ridge, wing, 14.12f, -7.5f, .2f, edge + (ridge + half - 14.12f) * (top - edge) / span);
                    Slope(ridge, wing, ridge + half, .2f, run);
                }
                k.Box(ridge, wing + .3f, 0, .4f, .4f, 22.49f, Timber);
                k.Box(e * 13.85f, 9.89f, 0, .31f, 1.19f, 20.8f, Timber);
            }
            foreach (int s in Both)
            {
                using (k.In(Vector3.zero, s == 1 ? 0 : 180))
                {
                    void Gable(float x, float width, float peak, float trim)
                    {
                        k.Tri(V(x - width, edge, 10.4f), V(x + width, edge, 10.4f), V(x, peak, 10.4f), Plaster);
                        k.Tri(V(x + width, edge, 10.1f), V(x - width, edge, 10.1f), V(x, peak, 10.1f), Plaster);
                        foreach (int e in Both)
                        {
                            var toe = V(x + e * width, edge, run);
                            k.Beam(V(x, peak + .09f, run + .12f), toe + V(e * .12f, -.06f, .12f), trim, Tile, trim + .06f);
                            k.Beam(V(x, peak - .34f, 10.72f), toe + V(0, -.36f, -.18f), .25f, Timber, .42f);
                        }
                    }
                    Gable(0, span, top, .51f);
                    foreach (int e in Both)
                    {
                        float x = e * (span + half);
                        Gable(x, half, wing, .42f);
                        Batten(k, x, (edge + wing) / 2, 10.4f, .32f, wing - edge, .18f);
                        foreach (int d in Both)
                            Stripe(k, x, 9.57f, x + d * 1.84f, 11.6f, 10.44f, .22f, Timber);
                        Batten(k, e * 4, 11.2f, 10.4f, .46f, 3.66f, .2f);
                    }
                    Batten(k, 0, 13.75f, 10.4f, .54f, 8.74f, .18f);
                    if (s == 1) Crest(k);
                    else foreach (int e in Both)
                        for (int j = 0; j < 2; j++) Pane(k, e * (1.05f + j * 1.45f), 10.22f, 10.4f, 1.03f, 3.1f - j * .68f, true, true);
                    if (!Plain)
                    {
                        foreach (int e in Both)
                        {
                            k.Beam(V(0, top, 8.4f), V(e * span, edge, 8.4f), .35f, Timber, .4f);
                            k.Beam(V(0, top, 2.8f), V(e * span, edge, 2.8f), .35f, Timber, .4f);
                        }
                        foreach (float z in new[] { 2.8f, 8.4f })
                        {
                            k.Box(0, 9.5f, z, 14.85f, .42f, .42f, Timber);
                            k.Box(0, 13.92f, z, .34f, 8.76f, .36f, Timber);
                        }
                    }
                }
            }
            k.Box(0, top + .32f, 0, .51f, .49f, 22.55f, Timber);
        }
        static void Crest(Kit k)
        {
            using (k.In(V(0, 9.5f, 10.65f)))
            {
                float[] x = { 0, 1.1f, 1.96f, 2.46f, 2.61f, 2.65f, 0 };
                float[] y = { 0, .8f, 1.8f, 3, 4.26f, 5.32f, 6.07f };
                var o = V(0, 3.34f, .41f);
                foreach (int s in Both)
                {
                    for (int i = 0; i < 6; i++)
                    {
                        var a = V(s * x[i], y[i], .16f); var b = V(s * x[i + 1], y[i + 1], .16f);
                        if (s < 0) (a, b) = (b, a);
                        k.Tri(o, a, b, Teal);
                        k.Quad(a, a - Vector3.forward * .42f, b - Vector3.forward * .42f, b, Navy);
                    }
                    k.Beam(V(0, 4.91f, .53f), V(s * 1.83f, 1.66f, .53f), .31f, Gold, .39f);
                }
                if (!Plain)
                {
                    k.Tube(0, 4.91f, .76f, .565f, .22f, Gold, 14, -1, Quaternion.Euler(90, 0, 0));
                    k.Tube(0, 4.91f, .89f, .2f, .06f, Iron, 10, -1, Quaternion.Euler(90, 0, 0));
                }
                else
                {
                    for (int i = 0; i < 10; i++)
                    {
                        Vector3 Pin(int j) => V(.56f * Cos(j * PI / 5), 4.91f + .56f * Sin(j * PI / 5), .706f);
                        k.Tri(V(0, 4.91f, .706f), Pin(i), Pin(i + 1), Gold);
                    }
                    Face(k, 0, 4.91f, .729f, .33f, .33f, Iron);
                }
            }
        }
        static void Porch(Place p)
        {
            var k = p.K;
            foreach (float a in new[] { -13.5f, -4.5f, 4.5f, 13.5f })
            {
                k.Wall(a, 1.68f, 9.89f, 1, 2.96f, 1, StonePale);
                if (Plain)
                {
                    Face(k, a, 2.95f, 10.53f, 1.45f, .37f, StonePale);
                    Face(k, a, .55f, 10.51f, 1.4f, .7f, StoneLight);
                    foreach (int s in Both) if (Abs(a + s * .64f) < 14)
                        Stripe(k, a, 3.95f, a + s * .64f, 5.4f, 10.52f, .43f, Timber);
                    continue;
                }
                k.Wall(a, .53f, 9.89f, 1.4f, .66f, 1.22f, StoneLight);
                k.Box(a, .92f, 9.89f, 1.37f, .19f, 1.2f, StonePale, null, .79f);
                k.Box(a, 2.95f, 9.89f, 1.45f, .37f, 1.26f, StonePale);
                foreach (int s in Both)
                    if (Abs(a + s * .64f) < 14)
                    {
                        k.Beam(V(a, 3.95f, 10.32f), V(a + s * .64f, 5.4f, 10.64f), .43f, Timber, .45f);
                        k.Box(a + s * .64f, 5.41f, 10.53f, .52f, .44f, .66f, Timber);
                    }
                k.Box(a, 4.72f, 10.43f, .39f, 1.36f, .32f, Timber);
            }
            foreach (int a in new[] { -9, 0, 9 })
            {
                using (k.In(V(a, 0, 9.9f)))
                {
                    Vector3 Point(int i, float r = 0)
                    {
                        float t = (i - 6) * PI / 15;
                        return V((4.21f + r) * Sin(t), 2.38f + (2.35f + r) * Cos(t), .5f);
                    }
                    for (int i = 0; i < 12; i++)
                    {
                        var l = Point(i); var r = Point(i + 1);
                        var b = V(r.x, 5.39f, .5f); var c = V(l.x, 5.39f, .5f);
                        var d = Vector3.forward;
                        k.Quad(l, r, b, c, StoneLight);
                        k.Quad(c - d, b - d, r - d, l - d, StoneLight);
                        k.Quad(l, l - d, r - d, r, StoneLight);
                        if (!Plain) k.Quad(l + d * .03f, r + d * .03f, Point(i + 1, .27f) + d * .03f, Point(i, .27f) + d * .03f, StonePale);
                    }
                    foreach (int s in Both) k.Box(s * 4.25f, 4.26f, 0, .5f, 2.27f, .98f, StoneLight);
                }
            }
            if (Plain)
            {
                Face(k, 9, 2.06f, 7.18f, 4.86f, 2.64f, Timber);
                for (int j = -1; j <= 1; j++) Face(k, 9 + j * 1.27f, 2.14f, 7.21f, .87f, 1.23f, Sand);
                Face(k, -9, 4.02f, 8.18f, 1.62f, 1.31f, Navy);
                Face(k, -8.9f, 4, 8.22f, .73f, .76f, Gold);
                foreach (int e in Both) Face(k, e * 3.28f, 2, 7.16f, 2.11f, 3.58f, Navy);
                return;
            }
            k.Box(9, 2.06f, 7.11f, 4.86f, 2.64f, .22f, Timber);
            Face(k, 9, 2.06f, 7.245f, 4.52f, 2.24f, Wood);
            for (int i = -2; i <= 2; i++)
            {
                float a = 9 + i * .87f;
                float t = 2.42f + (i % 2) * .13f;
                Face(k, a, t, 7.266f, .71f, .97f, i == 1 ? Straw : Sand);
                Face(k, a, t + .32f, 7.288f, .12f, .13f, Rust);
                for (int j = 0; j < 3; j++) Face(k, a, t - .01f - j * .107f, 7.288f, .43f - j * .045f, .03f, Wood);
                if (i != 1) Face(k, a, 1.411f, 7.27f, .66f, .61f, Cream);
                p.Stand("visit", 9 + i * 1.11f, i % 2 == 0 ? 8.31f : 9.35f, 180);
            }
            k.Box(-9, 4.69f, 7.62f, .15f, .14f, 1.3f, Timber);
            k.Box(-9, 4.02f, 8.18f, 1.62f, 1.31f, .16f, Navy);
            Face(k, -8.9f, 4, 8.29f, .73f, .76f, Gold);
            k.Tube(-9.33f, 4, 8.3f, .28f, .07f, Gold, 8, -1, Quaternion.Euler(90, 0, 0));
            k.Tube(-9.33f, 4, 8.36f, .15f, .06f, Navy, 8, -1, Quaternion.Euler(90, 0, 0));
            foreach (int s in Both) Lantern(p, s * 3.32f, 3.49f, 8.17f, 5.36f);
        }

        static void Watch(Kit k)
        {
            // Five flights inside the masonry shaft. The first shares the archive landing.
            k.Wall(15.73f, 2.27f, -3.65f, 3.46f, 6.66f, 7.7f, StoneLight);
            k.Wall(17.35f, 11.89f, -3.65f, .26f, 12.58f, 7.7f, Plaster);
            k.Wall(14.14f, 13.84f, -3.65f, .28f, 8.68f, 7.7f, Plaster);
            foreach (int s in Both)
            {
                float z = -3.65f + s * 3.72f;
                k.Wall(15.61f, 11.9f, z, 3.22f, 12.6f, .26f, Plaster);
                using (k.In(V(15.84f, 0, z + s * .13f), s > 0 ? 0 : 180))
                    for (int j = 0; j < 3; j++) Pane(k, 0, 7.3f + 3.54f * j, 0, .33f, 1.33f, false, true);
            }
            using (k.In(V(17.48f, 0, -3.65f), 90))
                for (int j = 0; j < 3; j++) Pane(k, 0, 7.68f + 3.67f * j, 0, .38f, 1.35f, false, true);
            if (Plain) Deck(k, 15.74f, 18.6f, -3.65f, 3.47f, 7.53f, Wood);
            else
            {
                for (int i = 0; i < 5; i++)
                {
                    bool back = i % 2 == 0;
                    float y = Loft + i * 2.6f;
                    using (k.In(V(back ? 15.015f : 16.485f, y, -3.82f), back ? 180 : 0))
                        Flight(k, 0, 0, -1.82f, 1.82f, 1.47f, 2.6f, 13);
                    k.Wall(15.74f, y + 2.47f, back ? -6.44f : -1.03f, 3.44f, .26f, back ? 1.6f : 1.94f, Wood);
                }
                k.Wall(16.55f, 18.45f, -2.85f, 1.5f, .3f, 5.58f, Wood);
                Rail(k, 15.86f, 18.6f, -3.82f, 3.64f, 90);
                k.Wall(15.08f, 18.45f, -1.03f, 1.54f, .3f, 1.94f, Wood);
                Rail(k, 15.08f, 18.6f, -2, 1.54f, 0, 2, false, true);
            }
            using (k.In(V(15.74f, 0, -3.65f)))
            {
                foreach (int s in Both)
                {
                    k.Box(s * 1.88f, 18.28f, 0, .78f, .64f, 8.13f, StonePale);
                    k.Box(0, 18.27f, s * 3.86f, 3.05f, .66f, .59f, StonePale);
                    k.Box(s * 1.91f, 18, 0, .59f, .39f, 7.91f, StoneLight);
                    Rail(k, 0, 18.61f, s * 3.76f, 3.91f, 0, 2, true, true);
                    Rail(k, s * 1.96f, 18.61f, 0, 7.52f, 90, 4, true, true);
                    foreach (int e in Both) k.Box(s * 1.96f, 19.8f, e * 3.76f, .38f, 2.56f, .38f, Timber);
                }
                k.Box(0, 21.13f, 0, 5.31f, .25f, 8.71f, Timber);
                // Two short hips keep the cap visible from the foot of the tower.
                foreach (int s in Both) using (k.In(Vector3.zero, s > 0 ? 0 : 180))
                {
                    k.Tri(V(-2.66f, 21.25f, 4.36f), V(2.66f, 21.25f, 4.36f), V(0, 23.4f, 2.18f), Slate);
                    k.Quad(V(2.66f, 21.25f, 4.36f), V(2.66f, 21.25f, -4.36f),
                           V(0, 23.4f, -2.18f), V(0, 23.4f, 2.18f), Slate);
                }
                using (k.In(V(0, 0, 2.18f)))
                {
                    k.Box(0, 24, 0, Plain ? .3f : .18f, 1.82f, .18f, Gold);
                    k.Tube(0, 24.84f, 0, .19f, .32f, Gold, 8, .09f);
                    var a = V(0, 24.64f, 0); var b = V(-3.89f, 24.29f, .27f); var c = V(-2.86f, 23.84f, .12f);
                    var d1 = V(-3.89f, 23.18f, .27f); var e1 = V(0, 23.59f, 0);
                    k.Quad(a, b, c, e1, Navy); k.Tri(c, d1, e1, Navy);
                    k.Quad(e1, c, b, a, Navy); k.Tri(e1, d1, c, Navy);
                }
            }
        }
        static void Gallery(Kit k)
        {
            k.Wall(0, 5.45f, 7.73f, 28.2f, .3f, 5.46f, Wood);
            Rail(k, 0, Loft, 5, 11.8f, 0, 6, true);
            foreach (int s in Both)
            {
                k.Wall(s * 11, 5.45f, -2.7f, 6, .3f, 15.4f, Wood);
                Flight(k, s * 7, .2f, -2.56f, 5, 2, 5.4f, 28);
                Rail(k, s * 8, Loft, -2.58f, 15.16f, 90, 7);
                if (Plain) continue;
                foreach (float z in new[] { -6.7f, -2.9f, 1, 4.82f })
                {
                    k.Wall(s * 8.25f, 5.03f, z, .4f, 9.66f, .4f, Timber);
                    k.Box(s * 11, 5.18f, z, 5.9f, .31f, .31f, Timber);
                    k.Beam(V(s * 8.25f, 3.87f, z), V(s * 9.6f, 5.15f, z), .24f, Timber);
                }
                k.Box(s * 8.2f, 9.53f, -.05f, .46f, .49f, 20.33f, Timber);
                for (int j = 0; j < 4; j++)
                {
                    float z = -6.7f + 3.82f * j;
                    k.Box(s * 10.48f, 9.47f, z, 6.8f, .33f, .34f, Timber);
                    k.Box(s * 13.59f, 7.48f, z, .24f, 3.86f, .27f, Timber);
                    if (s == 1 && j < 2) continue;
                    using (k.In(V(s * 13.7f, 0, z + 1.91f), -90 * s))
                        foreach (int e in Both) Pane(k, e * .7f, 6.7f, 0, 1.06f, 1.92f, false);
                }
                k.Box(s * 8.2f, 5.38f, -2.54f, .5f, .5f, 15.2f, Timber);
                for (int i = 0; i < 7; i++)
                    k.Box(s * (1 + i * 2), 5.14f, 8.08f, .22f, .32f, 2.75f, Timber);
                if (s == -1) for (int i = 0; i < 4; i++) Bed(k, -12.39f, Loft, -8 + i * 3.37f, 90, i % 2 == 0 ? Navy : Rust, true);

            }
            if (Plain) return;
            using (k.In(V(0, 0, 10.1f), 180))
            {
                k.Box(0, 9.34f, .14f, 27.62f, .42f, .3f, Timber);
                foreach (int s in Both)
                {
                    foreach (float a in new[] { .83f, 2.21f, 5.53f, 9, 10.45f, 11.9f })
                        Pane(k, s * a, 6.86f, 0, .99f, 2.06f, true, true);
                    foreach (float a in new[] { 4f, 7.1f, 13.4f })
                        k.Box(s * a, 7.54f, .12f, .35f, 3.96f, .24f, Timber);
                    k.Wall(s * 3.3f, 6.39f, 1.19f, 3.04f, .13f, 1.12f, Plank);
                    foreach (int e in Both)
                    {
                        k.Box(s * 3.3f + e * 1.24f, 5.96f, 1.19f, .2f, .73f, .96f, Timber);
                        k.Wall(s * 3.3f + e * .78f, 5.84f, 2.25f, .51f, .48f, .51f, Oak);
                        Deck(k, s * 3.3f + e * .78f, 6.48f, 1.31f, .64f, .68f, Sand);
                    }
                }
            }
            for (int j = 0; j < 4; j++) using (k.In(V(13.22f, Loft, j < 2 ? -8.46f + j * 3.11f : 1.87f + (j - 2) * 3.9f), -90))
            {
                k.Wall(0, 1.36f, 0, 2.8f, 2.72f, .56f, Timber);
                for (int r = 0; r < 4; r++)
                {
                    Face(k, 0, .42f + r * .63f, .31f, 2.56f, .54f, Dark);
                    for (int i = 0; i < 6; i++)
                    {
                        float h = .32f + (j + r + i) % 3 * .08f;
                        Face(k, -1.02f + i * .39f, .15f + r * .63f + h / 2, .332f, .35f, h, new[] { Oak, Brick, Navy, Green, Plank }[(r * 3 + i + j) % 5]);
                    }
                }
            }
        }
        static void HallWork(Place p)
        {
            var k = p.K;
            Counter(p, 2.24f, .25f, 0, 4.65f, 2, 3);
            Counter(p, -11.65f, -3.65f, 0, 3.11f, 1, 2);
            Curtain(p, -11.29f, -8.54f, 0, Rust);
            k.Wall(-11.29f, 4, -9.33f, 1.85f, 2.6f, 1.54f, Plaster);
            foreach (int e in Both) k.Box(-11.29f + e * .82f, 4, -8.53f, .19f, 2.6f, .18f, Timber);
            Curtain(p, 4.18f, -1.94f, -90, Teal);
            // The desk-side return carries the register shelves alongside the stair.
            k.Wall(5.04f, 1.35f, -.88f, 1.89f, 2.3f, .19f, Timber);
            for (int j = 0; j < 3; j++)
            {
                Face(k, 5, 1.04f + .56f * j, -.75f, 1.53f, .48f, Soot);
                for (int i = 0; i < 5; i++)
                    Face(k, 4.43f + i * .29f, 1.01f + .56f * j, -.725f, .24f, .42f, new[] { Oak, Brick, Navy }[(i + j) % 3]);
            }
            Counter(p, 10.86f, -6.23f, 180, 3.83f, 1, 2);
            foreach (float z in new[] { .53f, 4.48f }) Round(p, -11, z);
            Round(p, -3.51f, .32f); Round(p, -3.51f, -4.24f);
            foreach (float z in new[] { -1.18f, 2.89f })
            {
                k.Wall(11, .94f, z, 1.4f, .15f, 2.1f, Plank);
                foreach (int s in Both)
                {
                    k.Box(11, .535f, z + s * .75f, 1, .67f, .15f, Timber);
                    Stool(p, 11 + s * 1.16f, z, s * -90);
                }
                Stool(p, 11, z + 1.48f, 180);
                Deck(k, 11, 1.04f, z, .92f, 1.2f, Sand);
            }
            k.Wall(0, .42f, -9, 5, .44f, 2.1f, Stone);
            foreach (int s in Both) k.Wall(s * 1.94f, 1.65f, -9.18f, .76f, 2.04f, 1.74f, StonePale);
            k.Box(0, 2.83f, -9.18f, 5, .48f, 2, StoneLight);
            k.Box(0, 4.39f, -9.18f, 4.52f, 2.64f, 1.9f, StoneLight, null, .45f);
            k.Box(0, 2.99f, -9.18f, 5.28f, .18f, 2.23f, Timber);
            k.Box(0, 5.53f, -9.18f, 2.52f, .32f, 1.31f, StonePale);

            Face(k, 0, 1.6f, -10.07f, 3.26f, 2, Soot);
            k.Glow = true;
            for (int i = -2; i <= 2; i++) k.Tube(i * .44f, 1.12f - Abs(i) * .092f, -9, .32f, .98f - Abs(i) * .18f, i % 2 == 0 ? Fire : Gold, 5, 0);
            k.Glow = false;
            foreach (int s in Both)
            {
                Lantern(p, s * 4, 3.75f, 5.83f, 5.31f);
                Lantern(p, s * 10, 3.65f, -.6f, 5.31f);
            }
        }
    }
}
