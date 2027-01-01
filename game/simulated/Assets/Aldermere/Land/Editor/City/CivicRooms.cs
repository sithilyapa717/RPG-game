using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static void Table(Kit k, float x, float y, float z, float w, float d, float height = .87f, int col = Wood, bool front = false)
        {
            k.Solid(x, y + height / 2, z, w, height, d);
            k.Box(x, y + height - .075f, z, w, .15f, d, col);
            foreach (int a in Both)
            {
                k.Box(x + a * (w / 2 - .18f), y + height * .45f, z, .19f, height * .91f, d - .16f, Timber);
                k.Box(x + a * (w / 2 - .18f), y + .09f, z, .31f, .18f, d - .05f, Timber);
            }
            if (front) k.Box(x, y + height * .46f, z + d / 2 - .11f, w - .11f, height * .88f, .12f, Oak);
        }
        static void Bench(Place p, float x, float y, float z, int count, bool seated = true, float spacing = 1, bool back = true)
        {
            var k = p.K;
            Table(k, x, y, z, count * spacing, .56f, .45f, Oak);
            if (back)
            {
                k.Wall(x, y + .74f, z - .26f, count * spacing, .44f, .105f, Wood);
                foreach (int a in Both) k.Box(x + a * (count * spacing / 2 - .12f), y + .53f, z - .24f, .14f, 1.06f, .15f, Timber);
            }
            if (seated) for (int j = 0; j < count; j++) p.Stand("sit", x + spacing * (j - (count - 1) * .5f), z, 0);
        }
        static void Papers(Kit k, float x, float y, float z)
        {
            k.Box(x, y + .036f, z, .56f, .072f, .39f, Cream, Quaternion.Euler(0, 14, 0));
            k.Tube(x + .36f, y + .08f, z + .08f, .08f, .16f, Ink, 6, .057f);
            k.Beam(V(x + .36f, y + .12f, z + .08f), V(x + .48f, y + .43f, z + .13f), .041f, White);
        }
        static void BenchOfJustice(Place p, float y, float z)
        {
            var k = p.K;
            Table(k, 0, y, z, 4.26f, 1, 1.08f, Dark, true); Papers(k, 0, y + 1.08f, z);
            Bench(p, 0, y, z - 1.99f, 1, false, 1.38f);
            k.Box(0, y + 1.32f, z - 2.24f, 1.4f, 1.35f, .19f, Dark);
            k.Box(0, y + 1.33f, z - 2.14f, 1.06f, 1.04f, .09f, Plum);
            Banner(k, 0, y + .63f, z + .49f, .88f, .61f, Plum);
            k.Tube(1.4f, y + 1.21f, z, .138f, .28f, Timber, 8, -1, Tilt(90));
            k.Box(1.12f, y + 1.2f, z, .48f, .095f, .085f, Wood);
        }
        static void Rafters(Kit k, float x, float back, float front, float y, int n)
        {
            for (int i = 0; i < n; i++) k.Box(0, y - .29f, back + (i + .5f) * (front - back) / n, x * 2, .25f, .24f, Timber);
        }
        static void Hang(Place p, float x, float top, float z, float y)
        {
            p.K.Box(x, (top + y + .56f) / 2, z, .06f, top - y - .5f, .06f, Iron);
            Light(p, x, y, z);
        }
        static void Slab(Kit k, float y, float hx, float hz, float left, float right, float back, float front, float depth = .26f, bool hoist = false)
        {
            void Part(float a, float b, float l, float r)
            {
                if (b > a && r > l) k.Wall((a + b) / 2, y - depth / 2, (l + r) / 2, b - a, depth, r - l, Wood);
            }
            Part(-hx, left, -hz, hz);
            if (hoist)
            {
                Part(right, 9.2f, -hz, hz); Part(10.8f, hx, -hz, hz);
                Part(9.2f, 10.8f, -hz, 1.72f); Part(9.2f, 10.8f, 3.32f, hz);
            }
            else Part(right, hx, -hz, hz);
            Part(left, right, -hz, back); Part(left, right, front, hz);
            foreach (float x in new[] { left, right }) using (k.In(V(x, y, (back + front) / 2), 90)) Rail(k, front - back);
        }
        static void TownRooms(Place p)
        {
            var k = p.K;
            if (Plain) return;
            Slab(k, 5.15f, 12.93f, 7.42f, 10.22f, 12.37f, -5, 2.2f);
            using (k.In(V(11.295f, .18f, 2.2f), 180)) Flight(k, 2.13f, 7.2f, 4.97f, 26, 0);
            using (k.In(V(11.295f, 5.15f, 2.2f))) Rail(k, 2.15f);
            Rafters(k, 10.2f, -7, 3.2f, 4.89f, 6); Rafters(k, 12.8f, -7.2f, 7.2f, 10.12f, 8);
            using (k.In(V(-1.6f, .18f, -4.18f))) k.Side(18.8f, 4.72f, .2f, Cream, new Gap(7.1f, 0, 2.9f, 2));
            foreach (int a in Both) k.Wall(-1.6f + a * 9.4f, 2.53f, -5.54f, .19f, 4.71f, 2.8f, Cream);
            using (k.In(V(0, 0, -4.07f))) Portal(k, 5.5f, .18f, 2, 2.9f, Green);
            k.Box(5.5f, 3.6f, -4.035f, 1.38f, .54f, .19f, Dark);
            k.Box(5.5f, 3.61f, -3.92f, .77f, .27f, .08f, Sand);
            Hang(p, 1.42f, 4.94f, -5.5f, 3.52f);
            Table(k, -1, .18f, -5.01f, 3, .75f);
            Papers(k, -1, 1.05f, -5.04f); p.Stand("work", -1, -5.92f, 0);
            for (int i = 0; i < 3; i++)
            {
                float x = -9.27f + 2.71f * i;
                k.Wall(x, 1.68f, -6.63f, 2.63f, 3, .48f, Timber);
                for (int j = 0; j < 4; j++)
                {
                    k.Box(x, .52f + .64f * j, -6.29f, 2.56f, .1f, .38f, Oak);
                    for (int a = -2; a <= 2; a++)
                        k.Box(x + a * .47f, .82f + .64f * j, -6.31f, .41f, .51f, .31f, (a + j + i) % 3 == 0 ? Green : Plank);
                }
            }
            Table(k, 0, .18f, -1.04f, 9, .98f, 1.01f, Timber, true);
            for (int j = -1; j <= 1; j++)
            {
                float x = j * 3;
                Papers(k, x, 1.19f, -1.14f);
                using (k.In(V(x, 0, -.54f)))
                {
                    k.Box(0, .68f, 0, 1.32f, .55f, .16f, Green);
                    k.Box(0, .68f, .12f, .81f, .31f, .11f, Cream);
                    foreach (int b in Both) k.Tube(.39f * b, .68f, .19f, .085f, .41f, Straw, 7);
                    k.Tube(0, .59f, .21f, .12f, .071f, Red, 8, -1, Tilt(90));
                }
                p.Stand("work", x, -2.03f, 0);
                foreach (int a in Both) p.Stand("visit", x + a * .55f, 0, 180 + a * 21);
                using (k.In(V(x, 0, -.69f))) Arch(k, 2.65f, 2.32f, .54f, 3.11f, .18f, Green, .12f);
            }
            for (int j = 0; j < 4; j++) k.Box(j * 3 - 4.5f, 2.12f, -.69f, .35f, 2, .24f, Timber);
            k.Solid(0, 2.95f, -.69f, 9.7f, .26f, .27f);
            k.Box(0, 3.18f, -.69f, 9.77f, .18f, .38f, Timber);
            using (k.In(V(-5.95f, .18f, 3.57f)))
            {
                k.Wall(0, 1.48f, 0, 2.56f, 1.64f, .19f, Timber); Notices(k);
            }
            foreach (int a in Both)
            {
                Hang(p, 5 * a, 4.94f, 5.2f, 3.54f);
                Hang(p, 4 * a, 4.94f, .72f, 3.72f);
                Hang(p, a * 4, 10.16f, .2f, 8.38f);
                for (int i = 0; i < 3; i++) using (k.In(V(3.52f * a, 5.15f, .66f + i * 1.85f), 180))
                    Bench(p, 0, 0, 0, 4, false, 1.04f);
                using (k.In(V(7.52f * a, 5.15f, -2.85f), -90 * a))
                {
                    Table(k, 0, 0, 0, 4.77f, .87f); Bench(p, 0, 0, -1.22f, 4, false); Papers(k, 0, .87f, 0);
                }
            }
            BenchOfJustice(p, 5.15f, -3.99f);
            Table(k, 0, 5.15f, -.87f, 1.66f, .79f, 1.08f);
            Registry(p);
        }


        static void CourtRooms(Place p)
        {
            var k = p.K; if (Plain) return;
            Rafters(k, 9.56f, -6.95f, 4.88f, 6.17f, 8);
            BenchOfJustice(p, .18f, -3.89f); p.Stand("work", 0, -5.03f, 0);
            Table(k, -4.38f, .18f, -2.31f, 2.64f, .89f, .92f, Wood, true);
            Papers(k, -4.38f, 1.1f, -2.31f); p.Stand("work", -4.38f, -3.17f, 0);
            Table(k, 0, .18f, -1.61f, 3.54f, .59f, .98f, Oak, true);
            for (int i = -1; i <= 1; i++) p.Stand("visit", i * 1.08f, -.81f, 180);
            foreach (int a in Both)
            {
                using (k.In(V(4.45f * a, 0, 0), 180))
                {
                    foreach (float z in new[] { -1.94f, .14f }) Bench(p, 0, .18f, z, 3, true, 1.14f);
                }
                float x = a * 6.58f;
                k.Wall(a * 3.67f, 3.18f, -5.62f, .23f, 6, 3.03f, StoneLight);
                k.Wall(x, 4.69f, -4.14f, 5.83f, 2.98f, .24f, StoneLight);
                k.Wall(x, 3.12f, -4.14f, 5.84f, .25f, .33f, Timber);
                float center = a * 7.56f;
                k.Solid(center, 1.61f, -4.14f, 3.93f, 2.86f, .15f);
                for (int i = -8; i <= 8; i++) k.Box(center + i * .24f, 1.6f, -4.14f, .076f, 2.86f, .09f, Iron);
                foreach (float y in new[] { .5f, 2.62f }) k.Box(center, y, -4.14f, 3.95f, .13f, .16f, Iron);
                using (k.In(V(a * 8.13f, 0, -6.38f))) Bench(p, 0, .18f, 0, 1, true, 1.58f, false);
                Banner(k, a * 2.56f, 4.31f, -6.87f, 1.32f, 2.5f, Plum);
                Hang(p, 4.4f * a, 6.22f, .34f, 4.34f);
            }
            p.Stand("guard", 5.16f, -2.92f, 147);
            PrivateRooms(p, 2.56f, -5.38f, 0, Plum);
        }
        static void Refuge(Place p)
        {
            var k = p.K; if (Plain) return;
            foreach (int a in Both)
            {
                using (k.In(V(0, 0, 6.36f * a), a == 1 ? 0 : 180))
                {
                    k.Box(0, 6.32f, .065f, 9.42f, .2f, .21f, Timber);
                    foreach (int s in Both)
                    {
                        k.Box(2.09f * s, 6.33f, .038f, .221f, 3.94f, .182f, Timber);
                        k.Beam(V(s * 4.47f, 4.28f, .05f), V(s * 2.13f, 6.24f, .05f), .169f, Timber);
                    }
                    k.Box(0, 7.23f, .14f, 1.26f, 1.55f, .14f, Timber);
                    k.Box(0, 7.22f, .238f, 1.07f, 1.31f, .12f, Wood);
                    foreach (int s in Both) k.Box(-.41f, 7.22f + s * .37f, .303f, .56f, .11f, .08f, Dark);
                }
                k.Box(a * 6.71f, .47f, 0, .46f, .59f, 12.81f, Stone);
                k.Box(a * 4.69f, .47f, 6.3f, 4.05f, .59f, .48f, Stone);
            }
            k.Box(0, 3.34f, -2.55f, 2.5f, .23f, .28f, Wood);
            foreach (int a in Both)
            {
                k.Box(1.11f * a, 1.71f, -2.55f, .19f, 3.12f, .29f, Timber);
                k.Box(a * 3.88f, .83f, -2.55f, 5.34f, 1.32f, .21f, Oak);
                k.Box(a * 3.88f, 1.45f, -2.55f, 5.49f, .14f, .31f, Timber);
                k.Box(a * 6.46f, .89f, .1f, .26f, 1.44f, 11.89f, Wood);
                k.Box(a * 6.44f, 1.58f, .1f, .33f, .12f, 11.93f, Timber);
                foreach (float z in new[] { -5.93f, -2.44f, .84f, 4.29f })
                    k.Box(6.37f * a, 2.26f, z, .23f, 4.23f, .21f, Timber);
                k.Box(3.32f * a, 4.1f, -.04f, .21f, .32f, 11.92f, Timber);
            }
            using (k.In(V(-3.91f, .18f, -2.37f)))
            {
                k.Box(0, 2.11f, 0, 3.01f, .21f, .27f, Timber);
                for (int i = -2; i <= 2; i++)
                {
                    k.Box(i * .52f, 1.82f, .13f, .056f, .59f, .06f, Iron);
                    k.Ball(i * .52f, 1.54f, .17f, .32f, .39f, .19f, i % 2 == 0 ? Oak : Steel, 7, 3);
                }
            }
            Rafters(k, 6.61f, -6, 6, 4.36f, 7);
            using (k.In(V(0, .18f, -2.57f))) k.Side(13.2f, 4.16f, .16f, Sand, new Gap(0, 0, 3.09f, 2.04f));
            foreach (int a in Both)
            {
                for (int j = 0; j < 2; j++)
                {
                    float x = a * (2.2f + 2.61f * j);
                    k.Wall(x, .31f, -4.94f, 1.25f, .26f, 2.14f, Wood);
                    k.Wall(x, .54f, -4.94f, 1.18f, .2f, 2.09f, Cream);
                    k.Box(x, .662f, -4.61f, 1.21f, .06f, 1.39f, j == 0 ? Green : Brick);
                    k.Box(x, .72f, -5.66f, .91f, .19f, .41f, White, null, .78f);
                    k.Box(x, .64f, -6.01f, 1.26f, .92f, .09f, Timber);
                    p.Stand("sleep", x, -4.94f, 0);
                }
                using (k.In(V(-3.46f + a * 1.15f, .18f, 1.55f), -a * 90)) Bench(p, 0, 0, 0, 5, true, 1, false);
            }
            using (k.In(V(-3.46f, .18f, 1.55f), 90))
            {
                Table(k, 0, 0, 0, 5.22f, 1.21f, .79f, Plank);
                for (int i = -2; i <= 2; i++) foreach (int a in Both)
                    k.Tube(i, .88f, .31f * a, .12f, .18f, Clay, 7, .207f);
            }
            using (k.In(V(3.16f, .18f, 1.59f), -90))
            {
                Table(k, 0, 0, 0, 4.72f, .91f, .94f, Wood, true);
                foreach (int a in Both)
                {
                    p.Stand("work", 1.12f * a, -.98f, 0);
                    for (int i = 0; i < 2; i++) p.Stand("visit", a * (.56f + i * 1.12f), 1, 180);
                    k.Tube(a * 1.12f, 1.19f, 0, .36f, .51f, Iron, 9, .46f);
                    k.Tube(a * 1.12f, 1.46f, 0, .386f, .035f, Orange, 9);
                    k.Beam(V(a * 1.18f, 1.39f, 0), V(a * 1.59f, 1.8f, -.19f), .072f, Wood);
                }
            }
            k.Wall(6, .44f, 1, 1.16f, .52f, 2.79f, Stone);
            k.Box(6, 2.26f, 1, 1.18f, 1.1f, 2.86f, Brick, null, .76f);
            foreach (int a in Both) k.Wall(6, 1.21f, 1 + a * 1.12f, 1.05f, 1.12f, .35f, StoneLight);
            k.Glow = true;
            foreach (int a in Both) k.Tube(5.78f, 1, 1 + a * .26f, .28f, .69f, Fire, 6, 0);
            k.Glow = false;
            for (int i = -2; i <= 2; i++)
            {
                float x = i * .48f;
                k.Box(x + 4.59f, 2.22f, -2.24f, .48f, .12f, .51f, Wood);
                k.Tube(x + 4.59f, 2.49f, -2.2f, .144f, .43f, i % 2 == 0 ? Clay : Cream, 7, .19f);
                k.Tube(x + 4.59f, 2.76f, -2.2f, .2f, .13f, i % 2 == 0 ? Clay : Cream, 7, .09f);
            }
            PrivateRooms(p, 5.26f, 4.53f, 180, Teal);
            Hang(p, -3.46f, 4.39f, 1.55f, 3.06f); Hang(p, 3.1f, 4.39f, -.56f, 3.06f);
        }
        static void Watch(Place p)
        {
            var k = p.K; if (Plain) return;
            Bench(p, -1.35f, .18f, 1.24f, 1, true, 1.93f);
            p.Stand("guard", 1.29f, 1.98f, 0);
            PrivateRooms(p, .36f, -.57f, 0, Plum, true);
            Table(k, -1.56f, .18f, -1.63f, 1.88f, .76f); Papers(k, -1.56f, 1.05f, -1.65f);
            k.Wall(1.93f, .72f, -1.61f, 1.14f, 1.07f, .85f, Wood);
            k.Box(1.93f, 1.24f, -1.61f, 1.21f, .16f, .94f, Timber);
            k.Box(1.93f, 1.14f, -1.16f, .18f, .29f, .1f, Brass);
            foreach (int a in Both)
            {
                k.Box(a * 2.68f, .51f, 2.19f, .5f, .62f, .51f, Stone);
                k.Beam(V(a * 2.68f, 2.51f, 2.19f), V(a * 1.89f, 3.47f, 2.19f), .16f, Timber);
            }
            Banner(k, -2.66f, 2.62f, 2.43f, .57f, .89f, Brick);
            k.Box(-2.66f, 3.05f, 2.32f, .18f, .15f, .37f, Iron);
            Hang(p, 0, 3.64f, -.44f, 2.85f);
            using (k.In(V(0, 0, -2.4f), 180))
            {
                Grid(k, 5.7f, .18f, 3.8f, 2); Lights(k, 1.45f, 2.1f, .73f, 1.22f, 2, true);
            }
        }

        static void CourtPorch(Place p)
        {
            var k = p.K;
            // The balance appears on the porch as well as behind the judge.
            using (k.In(V(0, 7.28f, 7.58f)))
            {
                Panel(k, 0, 0, 0, 2.37f, 1.98f, Navy);
                k.Tri(V(-1.185f, -.99f, 0), V(0, -1.51f, 0), V(1.185f, -.99f, 0), Navy);
                if (!Plain)
                {
                    k.Box(0, 0, -.14f, 2.31f, 1.91f, .26f, Timber);
                    k.Box(0, .35f, .054f, 2.04f, .103f, .17f, Gold);
                    k.Box(0, -.19f, .081f, .13f, 1.29f, .16f, Gold);
                    k.Box(0, -.84f, .071f, .67f, .115f, .18f, Gold);
                    k.Tube(0, .51f, .117f, .211f, .157f, Gold, 9, -1, Tilt(90));
                    foreach (int a in Both)
                    {
                        foreach (int b in Both) k.Beam(V(a * .727f, .35f, .069f), V(a * .727f + b * .301f, -.292f, .069f), .055f, Gold);
                        k.Tube(a * .727f, -.37f, .063f, .115f, .18f, Gold, 8, .378f);
                    }
                }
            }
            if (Plain) return;
            k.Box(0, 2.88f, -6.92f, 3.52f, 5.4f, .21f, Timber);
            k.Box(0, 2.87f, -6.79f, 3.19f, 5.09f, .14f, Plum);
            k.Box(0, 3.81f, -6.67f, 2.36f, .12f, .16f, Gold);
            k.Box(0, 3.44f, -6.66f, .16f, 1.31f, .16f, Gold);
            k.Tube(0, 4.1f, -6.61f, .21f, .19f, Gold, 10, -1, Tilt(90));
            foreach (int a in Both)
            {
                foreach (int b in Both) k.Beam(V(a * .82f, 3.81f, -6.65f), V(a * .82f + b * .38f, 3.05f, -6.65f), .055f, Gold);
                k.Tube(a * .82f, 2.96f, -6.63f, .14f, .2f, Gold, 8, .44f);
            }
            k.Box(0, 5.87f, 6.26f, 6.49f, .29f, 2.24f, Dark);
            foreach (int a in Both)
            {
                k.Box(3 * a, .54f, 7, .92f, .79f, .95f, StoneLight);
                k.Box(3 * a, 3.12f, 7, .93f, .36f, .94f, StonePale);
                k.Box(3 * a, 5.59f, 7, 1.16f, .69f, 1.13f, Timber, null, 1.28f);
                k.Ball(3 * a, 9.52f, 7, .28f, .33f, .28f, Gold, 6, 3);
                k.Box(3 * a, 5.2f, 6.02f, .42f, .41f, 2.05f, Timber);
                k.Beam(V(a * 3, 4.18f, 6.95f), V(a * 3, 5.26f, 5.66f), .27f, Timber);
                k.Box(a * 6.54f, .61f, 5.21f, 6.52f, .86f, .4f, StoneLight);
                k.Box(a * 9.71f, .61f, -1.03f, .53f, .86f, 12.37f, StoneLight);
                using (k.In(V(a * 9.8f, 0, -1.05f), 90 * a))
                {
                    k.Box(0, 8.03f, .055f, 8.16f, .22f, .22f, Timber);
                    foreach (int s in Both) k.Box(s * 1.81f, 8.05f, .06f, .21f, 3.59f, .19f, Timber);
                }
                using (k.In(V(a * 6.7f, 0, 5.2f)))
                {
                    foreach (int s in Both) foreach (int b in Both) k.Beam(V(s * 1.4f + b * 1.23f, 1.09f, .062f), V(s * 1.4f - b * 1.23f, 2.18f, .062f), .14f, Timber);
                    k.Box(0, 2.2f, .117f, 5.79f, .16f, .213f, Timber);
                }
                for (int j = 0; j < 4; j++) k.Box(a * 9.42f, 1.7f, 3.4f - 3.09f * j, .26f, 3.05f, .23f, Timber);
                k.Box(a * 9.49f, .95f, -1.03f, .21f, 1.56f, 11.92f, Wood);
                k.Box(a * 9.41f, 1.78f, -1.03f, .23f, .15f, 11.92f, Timber);
                k.Box(a * 3.65f, 3.28f, -4.15f, .37f, .44f, .39f, StonePale);
                k.Box(a * 5.54f, 1.65f, -4.15f, .105f, 2.97f, .18f, Iron);
                // Sliding grille parked against the fixed bars.
                foreach (float y in new[] { .67f, 2.48f }) k.Box(a * 6.49f, y, -4.02f, 1.9f, .126f, .09f, Steel);
                for (int i = 0; i <= 7; i++) k.Box(a * (5.58f + i * .26f), 1.68f, -4.02f, .064f, 2.8f, .094f, Steel);
                k.Box(a * 5.67f, 1.52f, -3.938f, .22f, .28f, .083f, Brass);
            }
            k.Box(0, .61f, -7.26f, 19.6f, .86f, .55f, StoneLight);
            Hang(p, 0, 5.83f, 6.21f, 4.15f);
        }
    }
}
