using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        const float Rooms = 5.2f;
        public static void CoachingInn(Place p)
        {
            p.Size(17, 15);
            var k = p.K;
            foreach (int s in Both)
            {
                Base(p, 12.49f * s, 0, 9.02f, 30);
                Base(p, s * 5.62f, 11, 4.74f, 8);
                k.Wall(12.5f * s, 5.05f, 0, 9, .3f, 30, Wood);
                k.Wall(5.63f * s, 2.56f, 14.85f, 4.74f, 4.72f, .3f, Stone);
                if (s > 0) k.Wall(5.63f, 2.56f, 7.15f, 4.74f, 4.72f, .3f, Stone);
                else using (k.In(V(-5.63f, .2f, 7.15f))) k.Side(4.74f, 4.72f, .3f, Stone, new Gap(0, 0, 2.96f, 2.3f));
                k.Wall(3.4f * s, 2.56f, 11, .3f, 4.7f, 7.4f, Stone);
                k.Wall(16.85f * s, 2.55f, 0, .3f, 4.7f, 29.4f, Stone);
                k.Wall(12.5f * s, 2.55f, 14.85f, 9, 4.7f, .3f, Stone);
                k.Wall(12.5f * s, 2.55f, -14.85f, 9, 4.7f, .3f, Stone);
                k.Wall(16.85f * s, 7.12f, 0, .3f, 3.84f, 29.4f, Cream);
                foreach (int e in Both)
                {
                    k.Wall(12.5f * s, 7.12f, e * 14.85f, 9, 3.84f, .3f, Cream);
                    using (k.In(V(12.5f * s, 0, e * 15), e > 0 ? 0 : 180)) InnGable(k);
                }
                using (k.In(V(s * 12.5f, 0, 0), 90))
                    Saddle(k, 15, 4.5f, 9, 4.32f, Rust);
                using (k.In(V(s * 17, 0, 0), s * 90))
                {
                    Batten(k, 0, 5.08f, 0, 30.32f, .44f, .21f);
                    Batten(k, 0, 8.84f, 0, 30.32f, .31f, .16f);
                    for (int i = -2; i <= 2; i++)
                    {
                        float u = i * 6;
                        Batten(k, u - 3, 7, 0, .29f, 3.8f, .16f);
                        foreach (int e in Both)
                        {
                            Pane(k, u + e * .72f, 6.38f, 0, 1.09f, 1.92f, false);
                            if (s > 0 || i == 2) Pane(k, u + e * .72f, 1.61f, 0, 1.11f, 1.93f);
                            else Pane(k, u + e * .72f, 2.46f, 0, 1.12f, 1.05f, false);
                            if (!Plain) Stripe(k, u + e * 1.57f, 5.39f, u + e * 2.84f, 6.98f, .033f, .17f, Timber);
                        }
                    }
                    Batten(k, 14.86f, 7, 0, .29f, 3.8f, .16f);
                }
                using (k.In(V(s * 8.15f, Rooms, 0), -s * 90))
                {
                    k.Side(29.4f, 3.83f, .3f, Cream,
                        new Gap(-11 * s, 0, 2.64f, 1.8f), new Gap(-5 * s, 0, 2.64f, 1.8f),
                        new Gap(s, 0, 2.64f, 1.8f), new Gap(9 * s, 0, 2.64f, 1.8f));
                    for (int j = 0; j < 4; j++)
                    {
                        float z = j < 3 ? j * 6 - 11 : 9;
                        if (Plain)
                        {
                            Face(k, z * s, 1.32f, .11f, 1.8f, 2.64f, Soot);
                            Face(k, z * s + 1.93f, 1.32f, .172f, 1.8f, 2.64f, Green);
                        }
                        else
                        {
                            Entry(k, z * s, 0, .15f, 1.8f, 2.64f, Green, false);
                            Pane(k, (z - 2 * s) * s, 1.17f, .15f, 1.02f, 1.72f, false);
                        }
                    }
                }
                if (!Plain)
                {
                    foreach (float z in new[] { -9f, -3, 4.8f })
                        k.Wall(12.5f * s, 7.1f, z, 8.43f, 3.8f, .16f, Cream);
                    k.Box(s * 12.5f, 9, 0, 8.93f, .13f, 29.8f, Wood);
                    int index = 0;
                    foreach (float z in new[] { -12f, -6, 0, 8.5f })
                    {
                        foreach (int e in Both) Bed(k, 15.49f * s, Rooms, z + e * 1.39f, -90 * s, index % 2 == 0 ? Navy : Rust);
                        using (k.In(V(16.69f * s, 0, z == 8.5f ? 6 : z), -90 * s))
                        {
                            Face(k, 0, 7.34f, .02f, 2.68f, 2.19f, Timber);
                            foreach (int e in Both)
                            {
                                Face(k, e * .688f, 7.34f, .041f, 1.15f, 1.89f, Glass);
                                Face(k, e * .688f, 7.34f, .064f, .068f, 1.9f, Timber);
                            }
                            Face(k, 0, 7.34f, .066f, 2.51f, .085f, Timber);
                            k.Box(0, 6.31f, .083f, 2.82f, .16f, .22f, Oak);
                        }
                        k.Box(s * 12.51f, 8.81f, z, 8.44f, .27f, .27f, Timber);
                        k.Wall(12.2f * s, 5.5f, z + 2.31f, 1.45f, .6f, .74f, Wood);
                        using (k.In(V(s * 12.2f, 5.65f, z + 1.918f), 180)) Face(k, 0, 0, 0, .19f, .23f, Brass);
                        k.Box(12.2f * s, 5.84f, z + 2.31f, 1.54f, .12f, .78f, Oak);
                        Deck(k, 11.47f * s, 5.23f, z, 2.6f, 2.85f, index % 2 == 0 ? Teal : Brick);
                        index++;
                    }
                }
            }
            k.Wall(12.87f, 9.33f, -13.86f, 1.32f, 9.01f, .81f, Brick);
            k.Box(12.87f, 13.99f, -13.86f, 1.56f, .32f, 1.02f, StonePale);
            InnStreet(p);
            Bridge(p);
            if (!Plain) GuestLounge(k);
            InnWalk(p);
            using (k.In(V(8.15f, .2f, -3.85f), -90))
                k.Side(21.7f, 4.7f, .3f, Stone, new Gap(-6.15f, 0, 2.93f, 2.05f), new Gap(5.85f, 0, 3, 2.7f));
            using (k.In(V(-8.15f, .2f, 0), 90))
                k.Side(29.4f, 4.7f, .3f, Stone, new Gap(10.9f, 0, 3.72f, 3.8f), new Gap(3.7f, 0, 3.72f, 3.8f), new Gap(-3.9f, 0, 3.72f, 3.8f), new Gap(-11, 0, 3.26f, 3.64f));
            if (!Plain)
            {
                Taproom(p);
                Stables(p);
                InnDetails(p);
            }
        }
        // Ridge runs along X. Trim sits beneath the broad tile planes.
        static void Saddle(Kit k, float length, float depth, float eave, float rise, int tile)
        {
            float pitch = Atan2(rise, depth), run = Sqrt(depth * depth + rise * rise);
            foreach (int s in Both)
            {
                var q = Quaternion.Euler(s * pitch * Rad2Deg, 0, 0);
                k.Box(0, eave + rise * .5f - .063f, s * (depth * .5f + .25f), length * 2 + 1.02f, .29f, run + .89f, tile, q);
                if (!Plain)
                {
                    k.Box(0, eave + rise * .5f - .34f, s * (depth * .5f + .19f), length * 2 + .88f, .22f, run + .72f, Timber, q);
                    foreach (int e in Both)
                        k.Box(e * (length + .49f), eave + rise * .5f - .16f, s * (depth * .5f + .23f), .22f, .42f, run + .82f, tile, q);
                }
            }
            k.Box(0, eave + rise + .16f, 0, length * 2 + 1.28f, .33f, .36f, Timber);
        }
        static void InnGable(Kit k)
        {
            k.Tri(V(-4.5f, 9, 0), V(4.5f, 9, 0), V(0, 13.32f, 0), Cream);
            Batten(k, 0, 5.05f, 0, 9.2f, .46f, .23f);
            Batten(k, 0, 8.84f, 0, 9.22f, .37f, .18f);
            Batten(k, 0, 12.29f, 0, .32f, 1.83f, .16f);
            foreach (int e in Both)
            {
                Batten(k, e * 4.34f, 7, 0, .34f, 3.92f, .19f);
                foreach (float x in new[] { 1.46f, 2.76f })
                {
                    Pane(k, x * e, 6.32f, 0, 1.02f, 1.94f, false);
                    Pane(k, x * e, 1.55f, 0, 1.03f, 2.06f);
                }
                if (Plain)
                {
                    foreach (int s in Both) Face(k, e * 2.11f + s * 1.61f, 7.29f, .022f, .58f, 1.91f, Teal);
                    continue;
                }
                foreach (int s in Both)
                {
                    Stripe(k, e * .38f, 5.77f - s * .49f, e * 3.87f, 5.77f + s * .49f, .034f, .15f, Timber);
                    Face(k, e * 2.11f + s * 1.61f, 7.29f, .088f, .58f, 1.91f, Teal);
                }
                k.Box(e * 4.29f, 2.54f, .04f, .34f, 4.67f, .24f, StoneLight);
                k.Box(e * 2.8f, 4.7f, .11f, .36f, .46f, .38f, Timber, null, 1.58f);
                Stripe(k, e * 3.28f, 8.99f, e * 1.52f, 10.85f, .029f, .19f, Timber);
            }
            Batten(k, 0, 7.04f, 0, .32f, 3.85f, .17f);
            Pane(k, 0, 9.67f, 0, 1.31f, 1.58f, false);
            foreach (int e in Both)
            {
                Face(k, e * 1.07f, 10.46f, .081f, .62f, 1.68f, Teal);
                if (!Plain) foreach (int d in Both)
                    Face(k, e * 1.07f, 10.46f + d * .51f, .107f, .58f, .09f, Iron);
            }
        }
        static void InnStreet(Place p)
        {
            var k = p.K;
            foreach (int s in Both)
            {
                Batten(k, s * 10.46f, .53f, 15, 13.08f, .53f, .08f, StoneDark);
                foreach (float a in new[] { 8.15f, 16.8f })
                {
                    if (Plain) Face(k, s * a, 2.52f, 15.13f, .55f, 4.63f, StoneLight);
                    else for (int i = 0; i < 8; i++)
                    {
                        float width = i % 2 == 0 ? .91f : .57f;
                        k.Box(s * (a == 16.8f ? 17.09f - width / 2 : a), .49f + i * .58f,
                              15.065f, width, .54f, .32f, i % 2 == 0 ? StonePale : StoneLight);
                    }
                }
                // A row of boxes beneath the common room windows.
                k.Box(s * 5.93f, 6.02f, 15.31f, 3.36f, .33f, .5f, Oak);
                k.Box(s * 5.93f, 6.27f, 15.33f, 3.26f, .32f, .4f, Green);
                if (!Plain)
                {
                    foreach (int e in Both)
                        k.Box(s * 5.93f + e * 1.2f, 5.76f, 15.23f, .17f, .23f, .57f, Timber);
                    k.Box(s * 5.93f, 6.08f, 15.57f, 3.42f, .09f, .08f, Timber);
                    for (int i = 0; i < 9; i++)
                    {
                        float x = s * (4.51f + i * .35f);
                        k.Box(x, 6.4f + (i % 3) * .06f, 15.47f, .32f, .27f, .31f, new[] { Red, Gold, White }[i % 3], null, .66f);
                    }
                }
            }
            // Broad stone steps on the stable side. The drive stays open.
            for (int i = 0; i < 2; i++)
            {
                float x = -5.24f - .68f * i, h = .19f * (i + 1);
                k.Wall(x, (h - 1) / 2, 15.58f, .68f, h + 1, 1.04f, i == 1 ? StoneLight : StonePale);
                p.Floor(x, 15.58f, .34f, .52f, h);
            }
            if (Plain)
            {
                k.Box(10.38f, .4f, 15.45f, 3.1f, .8f, .56f, Wood);
                k.Tube(-9.39f, .59f, 15.6f, .5f, 1.2f, Oak, 6, .57f);
                return;
            }
            k.Wall(10.38f, .39f, 15.49f, 3.09f, .12f, .63f, Plank);
            foreach (int e in Both) k.Wall(10.38f + e * 1.21f, -.34f, 15.49f, .24f, 1.38f, .56f, Timber);
            k.Wall(10.38f, .88f, 15.21f, 3.05f, .31f, .12f, Oak);
            foreach (int e in Both) k.Box(10.38f + e * 1.21f, .71f, 15.2f, .15f, .72f, .18f, Timber);
            using (k.In(V(-9.39f, 0, 15.6f)))
            {
                k.Solid(0, .61f, 0, 1.04f, 1.22f, 1.04f);
                k.Tube(0, .59f, 0, .47f, 1.2f, Oak, 10, .56f);
                foreach (int s in Both) k.Tube(0, .61f + s * .43f, 0, .54f + s * .04f, .1f, Iron, 10);
                k.Tube(0, 1.21f, 0, .49f, .055f, Teal, 10);
            }
        }
        static void Bridge(Place p)
        {
            var k = p.K;
            k.Wall(0, 5.05f, 11, 16, .3f, 8, Wood);
            k.Box(0, 9, 11, 16, .17f, 8, Wood);
            k.Wall(0, 7.1f, 14.85f, 16, 3.8f, .3f, Cream);
            using (k.In(V(0, Rooms, 7.15f))) k.Side(16, 3.84f, .3f, Cream, new Gap(0, 0, 2.7f, 2.8f));
            using (k.In(V(0, 0, 11))) Saddle(k, 7.72f, 4, 9, 3.57f, Rust);
            Batten(k, 0, 8.88f, 15, 16.4f, .33f, .17f);
            Batten(k, 0, 5.07f, 15, 16.22f, .52f, .27f);
            Batten(k, 0, 6.34f, 15, 16, .23f, .18f);
            foreach (int s in Both)
            {
                using (k.In(V(8 * s, 9, 11), s * 90)) k.Tri(V(-4, 0, 0), V(4, 0, 0), V(0, 3.57f, 0), Cream);
                Batten(k, 4 * s, 7.08f, 15, .37f, 3.74f, .21f);
                for (int i = 0; i < 3; i++) Pane(k, s * (4.7f + i * 1.26f), 6.48f, 15, .92f, 1.81f, false);
                foreach (int e in Both) Pane(k, s * 5.68f + e * .71f, 1.54f, 15, 1.13f, 2.11f);
                foreach (float z in new[] { 7.18f, 14.87f })
                {
                    k.Wall(s * 3.42f, 2.06f, z, .56f, 6.19f, .62f, StoneLight);
                    if (!Plain)
                    {
                        k.Wall(s * 3.42f, .47f, z, .91f, .94f, .86f, StonePale);
                        k.Box(s * 3.42f, 4.18f, z, .91f, .44f, .81f, StonePale);
                        k.Beam(V(s * 3.14f, 3.53f, z), V(s * 1.56f, 5, z), .38f, Timber, .44f);
                    }
                }
                Lantern(p, s * 2.82f, 3.58f, 11.45f, 4.93f);
                if (Plain)
                {
                    Face(k, s * 1.11f, 8, 15.58f, .13f, 1.66f, Iron);
                    for (int j = 0; j < 4; j++)
                        Face(k, s * (4.66f + .84f * j), 6.42f, 15.6f, .52f, .28f, j % 2 == 0 ? Red : Gold);
                }
                foreach (int e in Both)
                {
                    Stripe(k, s * 4.16f, 5.78f + e * .53f, s * 7.92f, 5.78f - e * .53f, 15.04f, .17f, Timber);
                    Stripe(k, s * 1.81f, 6.44f + e * 1.53f, s * 3.81f, 6.44f - e * 1.53f, 15.03f, .18f, Timber);
                }
                if (Plain) continue;
                for (int j = 0; j < 3; j++) k.Box(s * (4.54f + j * 1.4f), 4.63f, 15.16f, .29f, .51f, .46f, Timber, null, 1.4f);
                k.Box(s * 1.11f, 7.98f, 15.6f, .092f, 1.94f, .11f, Iron);
                k.Box(s * 1.11f, 8.81f, 15.34f, .19f, .19f, .78f, Timber);
            }
            if (Plain) k.Box(0, 6.53f, 15.28f, .67f, .44f, .63f, Timber);
            k.Tube(0, 6.53f, 15.64f, 1.87f, .28f, Navy, 10, -1, Quaternion.Euler(90, 0, 0));
            if (!Plain)
            {
                foreach (int s in Both)
                {
                    for (int i = 0; i < 4; i++)
                    {
                        float a = (i + .35f) * PI / 9;
                        k.Tube(s * .99f * Cos(a), 6.37f - .99f * Sin(a), 15.84f, .063f, .06f, Timber, 6, -1, Quaternion.Euler(90, 0, 0));
                    }
                    Lantern(p, s * 3.45f, 3.18f, 15.64f, 4.08f);
                    k.Box(s * 3.45f, 4.04f, 15.42f, .13f, .13f, .76f, Iron);
                    k.Box(s * 2.94f, 4.28f, 11, .24f, .28f, 7.42f, Timber);
                    for (int i = 0; i < 3; i++)
                    {
                        float z = 8.26f + 2.67f * i;
                        if (s > 0) k.Box(0, 4.77f, z, 6.57f, .32f, .32f, Timber);
                        k.Box(s * 3.21f, 1.94f, z, .28f, 5.92f, .29f, Timber);
                        k.Beam(V(s * 3.18f, 3.46f, z), V(s * 1.97f, 4.8f, z), .22f, Timber);
                    }
                }
            }
            for (int i = 0; i < 10; i++)
            {
                Vector3 Arc(int j, float radius) => V(radius * Sin((j - 5) * PI / 10), 6.37f - radius * Cos((j - 5) * PI / 10), 15.8f);
                k.Quad(Arc(i, .79f), Arc(i, 1.2f), Arc(i + 1, 1.2f), Arc(i + 1, .79f), Gold);
            }
            foreach (int s in Both)
            {
                Face(k, s * .995f, 6.77f, 15.8f, .41f, .83f, Gold);
                Face(k, s * .995f, 7.23f, 15.82f, .68f, .21f, Gold);
            }
        }
        static void InnWalk(Place p)
        {
            var k = p.K;
            k.Wall(0, 5.06f, 6, 16, .28f, 2, Wood);
            Rail(k, -1.63f, Rooms, 5, 8.74f, 0, 5, true);
            Rail(k, 5.4f, Rooms, 5, 1.25f, 0, 1, true);
            // A timber luggage bay under the landing keeps the turn clear.
            foreach (float x in new[] { 2.59f, 4.91f })
            {
                if (Plain) DistantPost(k, x, -1, 4.96f, 5.18f, .29f, Timber);
                k.Wall(x, 1.96f, 5.18f, .29f, 5.97f, .39f, Timber);
                k.Wall(x, .16f, 6.09f, .29f, 2.36f, 1.78f, Wood);
                k.Box(x, 1.35f, 6.09f, .34f, .13f, 1.82f, Oak);
            }
            k.Wall(3.75f, .64f, 7.02f, 2.4f, 3.33f, .51f, Wood);
            foreach (int s in Both)
            {
                k.Box(s * 6.15f, 4.97f, -5, .41f, .43f, 20.14f, Timber);
                if (Plain)
                {
                    for (int i = 0; i < 6; i++) DistantPost(k, s * 6.04f, 5.2f, 6.2f, -14.9f + 3.97f * i, .14f, Timber);
                    if (s == 1) foreach (float x in new[] { -4f, -2f, 0, 2, 4.85f }) DistantPost(k, x, 5.2f, 6.2f, 5, .14f, Timber);
                }
                k.Wall(s * 7, 5.06f, -5, 2, .28f, 20, Wood);
                Rail(k, s * 7, Rooms, -14.94f, 2);
                Rail(k, s * 6.04f, Rooms, -5, 20, 90, 10);
                for (int i = 0; i <= 5; i++)
                {
                    float z = new[] { -14.83f, -13.22f, -8.45f, -.15f, 1.32f, 5.67f }[i];
                    if (s > 0) z = new[] { -14.83f, -11.82f, -7.6f, -4.22f, -.31f, 5.31f }[i];
                    float post = s > 0 && (i == 3 || i == 4) ? 6.54f : 6.19f;
                    if (Plain) DistantPost(k, s * post, -1, 4.94f, z, .28f, Timber);
                    k.Wall(s * post, 1.93f, z, .28f, 6.01f, .28f, Timber);
                    if (!Plain)
                    {
                        k.Beam(V(s * post, 3.74f, z), V(s * 7.57f, 5, z), .18f, Timber);
                        k.Box(s * 7, 4.83f, z, 2.12f, .2f, .23f, Timber);
                    }
                }
                Lantern(p, s * 7, 3.48f, -5.1f, 4.99f);
                Lantern(p, s * 7, 3.48f, 2.32f, 4.99f);
            }
            if (Plain)
            {
                using (k.In(V(0, 0, 7), 180))
                {
                    Face(k, 0, 6.55f, -.04f, 2.8f, 2.7f, Soot);
                    foreach (int e in Both)
                        for (int j = 0; j < 3; j++) Face(k, e * (4.65f + j * 1.22f), 7.33f, .035f, .85f, 1.73f, Glass);
                }
                k.Box(-4.91f, .49f, -7.19f, 1.08f, .98f, 2.78f, StoneLight);
                k.Box(-4.89f, .41f, -13.63f, 3.3f, .82f, 1.54f, Straw);
            }
            Flight(k, 3.75f, .2f, -2.28f, 5, 2, 5, 26);
            p.Ramp(3.75f, 1.36f, 1, 3.64f, .2f, Rooms);
            p.Floor(3.75f, 6, 1, 1, Rooms);
            Base(p, 3.75f, -3.32f, 2.16f, 2.13f);
        }
        static void Taproom(Place p)
        {
            var k = p.K;
            using (k.In(V(8, 0, 0), -90))
            {
                Entry(k, 2, .2f, 0, 2.7f, 3, Green);
                Entry(k, -10, .2f, 0, 2.05f, 2.93f, Green);
            }
            using (k.In(V(12.43f, .2f, -5.31f))) k.Side(8.5f, 4.7f, .22f, Cream, new Gap(-2.19f, 0, 3, 2.32f), new Gap(.22f, 0, 2.5f, 1.92f));
            Curtain(p, 12.65f, -5.39f, 0, Rust);
            Counter(p, 13.68f, -2.52f, 0, 4.56f, 2, 2);
            Round(p, 13.35f, 2.26f, 6, 30);
            Round(p, 11.28f, 7.23f, 6);
            Round(p, 7.12f, 11.47f, 6, 30);
            KitchenDetails(p);
            k.Wall(15.86f, .68f, -8, 1.21f, .96f, 3.89f, Wood);
            p.Stand("work", 13.74f, -12.35f, 180);
            p.Stand("work", 14.48f, -8, 90);
            Lantern(p, 12.86f, 3.35f, -9, 4.93f);
            foreach (float z in new[] { .5f, 6.33f, 11.63f }) Lantern(p, 12.61f, 3.35f, z, 4.93f);
        }
        static void Stables(Place p)
        {
            var k = p.K;
            using (k.In(V(-12.5f, .2f, 6.98f))) k.Side(8.44f, 4.7f, .21f, Cream, new Gap(-1.5f, 0, 2.81f, 2));
            Tack(p);
            Curtain(p, -6.14f, 13.14f, 180, Teal);
            k.Wall(-6.14f, 3.8f, 13.93f, 1.9f, 2.2f, 1.54f, Cream);
            // Bed sign above the lodgers' curtain, visible from the yard.
            using (k.In(V(-6.14f, 3.27f, 13.16f), 180))
            {
                k.Box(0, 0, 0, 1.39f, .87f, .17f, Navy);
                Face(k, 0, -.064f, .11f, .99f, .19f, Gold);
                Face(k, -.43f, 0, .132f, .1f, .49f, Gold);
                Face(k, .44f, -.13f, .132f, .1f, .25f, Gold);
                Face(k, -.22f, .13f, .11f, .25f, .14f, Cream);
            }
            Counter(p, -11.03f, 10.94f, 90, 3.91f, 1, 1);
            // Give the three full-width yard openings a visible timber reveal.
            using (k.In(V(-8.15f, .2f, 0), 90))
                foreach (float a in new[] { 10.9f, 3.7f, -3.9f })
                {
                    k.Box(a, 3.84f, 0, 4.23f, .24f, .48f, Timber);
                    foreach (int e in Both) k.Box(a + e * 2, 1.86f, 0, .2f, 3.72f, .44f, Timber);
                }
            for (int i = 0; i < 6; i++)
            {
                float z = -14.6f + i * 3.56f;
                if (i > 0) k.Wall(-14.33f, 1, z, 4.78f, 1.6f, .15f, Wood);
                using (k.In(V(-16.69f, 0, z + 1.9f), 90)) Pane(k, 0, 2.45f, 0, 1.69f, 1.05f, false);
                k.Wall(-12, 2.51f, z, .27f, 4.64f, .27f, Timber);
                k.Beam(V(-11.89f, .33f, z + .16f), V(-11.89f, 1.48f, z + 1.47f), .1f, Timber);
                k.Wall(-12, .84f, z + .81f, .18f, 1.28f, 1.47f, Oak);
                Deck(k, -14.35f, .225f, z + 1.78f, 4.45f, 3.34f, Straw);
                k.Wall(-16.32f, .75f, z + 1.78f, .74f, 1.1f, 1.4f, Wood);
            }
            k.Wall(-4.91f, .49f, -7.19f, 1.08f, .98f, 2.78f, StoneLight);
            Deck(k, -4.91f, 1.01f, -7.19f, .85f, 2.53f, Teal);
            for (int i = 0; i < 3; i++) k.Wall(-5.98f + i * 1.09f, .41f, -13.63f, 1.03f, .82f, 1.54f, Straw);
        }
    }
}
