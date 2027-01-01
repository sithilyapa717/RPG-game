using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static void Balance(Kit k, float y)
        {
            k.Wall(0, y + .91f, 0, .18f, 1.82f, .18f, Timber);
            k.Box(0, y + 1.82f, 0, 2.23f, .12f, .12f, Brass);
            k.Tube(0, y + 1.82f, 0, .19f, .24f, Gold, 8, -1, Tilt(90));
            foreach (int s in Both)
            {
                float x = s * .94f;
                k.Tube(x, y + .9f, 0, .29f, .14f, Gold, 10, .44f);
                foreach (int a in Both) k.Beam(V(x, y + 1.82f, 0), V(x + a * .42f, y + .964f, 0), .036f, Iron);
            }
        }
        static void Stock(Kit k, int type)
        {
            for (int i = -1; i <= 1; i++) using (k.In(V(i * .78f, 0, 0)))
            {
                switch (type)
                {
                    case 0: // folds with a turned-down selvedge
                        for (int j = 0; j < 3; j++) k.Box(0, .089f + j * .17f, 0, .68f, .176f, .75f, (i + j) % 2 == 0 ? Teal : Red);
                        k.Box(.18f, .268f, 0, .08f, .536f, .773f, Straw);
                        break;
                    case 1:
                        k.Tube(0, .139f, 0, .35f, .278f, Gold, 9);
                        k.Tube(0, .148f, 0, .36f, .08f, Brick, 9);
                        if (i == 0) k.Tube(0, .42f, 0, .33f, .29f, Straw, 9);
                        break;
                    case 2:
                        foreach (int a in Both)
                        {
                            k.Ball(.16f * a, .105f, -.06f, .245f, .243f, .68f, Silver, 6, 3);
                            k.Box(.16f * a, .11f, .291f, .176f, .13f, .16f, Slate, Quaternion.Euler(0, 45, 0));
                            k.Box(.16f * a, .192f, -.23f, .05f, .046f, .048f, Ink);
                        }
                        break;
                    case 3:
                        int col = i == 0 ? Brick : Clay;
                        k.Tube(0, .23f, 0, .198f, .46f, col, 7, .34f);
                        k.Tube(0, .565f, 0, .34f, .21f, col, 7, .15f);
                        k.Tube(0, .706f, 0, .184f, .09f, col, 7);
                        k.Tube(0, .762f, 0, .129f, .024f, Dark, 7);
                        break;
                    case 4:
                        foreach (int a in Both) k.Ball(a * .186f, .132f, 0, .365f, .309f, .77f, Straw, 7, 4);
                        break;
                    case 5:
                        foreach (int a in Both) foreach (int b in Both) k.Ball(.18f * a, .169f, b * .21f, .384f, .388f, .371f, i < 0 ? Red : i > 0 ? Green : Orange, 6, 3);
                        break;
                    case 6:
                        k.Tube(0, .14f, 0, .249f, .28f, Plank, 8, .34f);
                        k.Tube(0, .362f, 0, .32f, .21f, i < 0 ? Gold : i > 0 ? Rust : Plum, 8, .055f);
                        break;
                    case 7:
                        foreach (int a in Both)
                        {
                            k.Box(a * .159f, .078f, 0, .074f, .082f, .755f, Oak);
                            k.Box(a * .159f, .086f, -.27f, .28f, .16f, .156f, Steel);
                        }
                        break;
                }
            }
        }
        static void Market(Place p)
        {
            var k = p.K;
            foreach (int a in Both) for (int i = 0; i < 4; i++)
            {
                float x = (i < 2 ? i - 2.5f : i - .5f) * 4.34f; int type = i + (a < 0 ? 4 : 0);
                using (k.In(V(x, .18f, a * 4.09f), a > 0 ? 0 : 180))
                {


                    int col = new[] { Red, Green, Navy, Brick, Brick, Teal, Plum, Green }[type];
                    if (Plain)
                    {
                        k.Box(0, .46f, 0, 2.81f, .92f, 1, Oak);
                        Panel(k, 0, .55f, .53f, 2.83f, .64f, col);
                        k.Box(0, 3, .99f, 3.82f, .15f, 1.08f, col, Tilt(21));
                        Panel(k, 0, 2.69f, 1.49f, 3.8f, .26f, col);
                        continue;
                    }
                    Table(k, 0, 0, 0, 2.88f, 1.04f, .9f, Oak, true);
                    k.Box(0, .55f, .53f, 2.83f, .64f, .07f, col);
                    Panel(k, 0, .32f, .587f, 2.82f, .063f, Sand);
                    using (k.In(V(0, .9f, 0))) Stock(k, type);
                    p.Stand("work", 0, -1.08f, 0); p.Stand("visit", 0, 1.04f, 180);
                    foreach (int b in Both) k.Beam(V(b * 1.99f, 2.48f, .53f), V(b * 1.81f, 2.81f, 1.47f), .073f, Timber);
                    k.Box(0, 3.21f, .53f, 4.32f, .18f, .18f, Timber);
                    for (int j = -2; j <= 2; j++)
                    {
                        int cloth = j % 2 == 0 ? col : Cream;
                        k.Box(j * .76f, 3, .99f, .76f, .067f, 1.08f, cloth, Tilt(21));
                        k.Box(j * .76f, 2.69f, 1.49f, .758f, .26f, .075f, cloth);
                    }
                }
            }
            if (Plain)
            {
                k.Box(2.18f, 1.45f, -4.46f, 2.82f, 2.54f, 2.16f, Wood);
                using (k.In(V(2.18f, .18f, -4.46f))) Hip(k, 1.62f, 1.26f, 2.68f, 3.59f, .85f, Green);
                return;
            }
            Table(k, 0, .18f, 0, 3.24f, 1.29f, .8f, Oak, true);
            foreach (int a in Both)
            {
                k.Box(a * 1.53f, 1.059f, 0, .12f, .158f, .51f, Brass);
                using (k.In(V(a * 13.01f, 0, 0), a * 90))
                {
                    k.Box(0, 4.72f, 0, 9.46f, .24f, .36f, Dark);
                    k.Box(0, 4.31f, .23f, 2.46f, 1.07f, .18f, Green);
                    k.Box(0, 4.46f, .36f, 1.84f, .087f, .093f, Gold);
                    k.Box(0, 4.33f, .381f, .092f, .67f, .081f, Gold);
                    foreach (int s in Both)
                    {
                        foreach (int b in Both) k.Beam(V(s * .72f, 4.46f, .382f), V(s * .72f + .26f * b, 4.09f, .382f), .045f, Gold);
                        k.Tube(s * .72f, 4.03f, .37f, .108f, .144f, Gold, 7, .26f);
                    }
                }
            }
            Balance(k, .98f); p.Stand("work", 0, -1.18f, 0);
            foreach (int a in Both)
            {
                p.Stand("visit", a * .83f, 1.24f, 180);
                Hang(p, a * 4.34f, 4.98f, 0, 3.3f);
            }
            using (k.In(V(2.18f, .18f, -4.46f), 0))
            {
                k.Wall(0, 1.27f, 0, 2.82f, 2.54f, 2.16f, Wood);
                Hip(k, 1.62f, 1.26f, 2.68f, 3.59f, .85f, Green);
                k.Door(0, 1.129f, 1.69f, 2.41f, Green);
                k.Box(.68f, 1.13f, 1.27f, .46f, .1f, .076f, Iron);
                k.Box(.66f, 1.02f, 1.36f, .213f, .246f, .118f, Gold);
            }
        }
        // Squashed sacks with gathered ends. A stack shares the bin footprint collider.
        static void GrainSack(Kit k, float x, float y, float z, int colour)
        {
            k.Box(x, y + .21f, z, .91f, .42f, .62f, colour, null, .81f);
            k.Box(x + .43f, y + .16f, z, .17f, .19f, .23f, colour, null, .57f);
        }

        static void GrainBay(Kit k, int index)
        {
            int colour = new[] { Green, Brick, Navy, Plum }[index];
            k.Solid(0, .59f, 0, 3.76f, 1.18f, 2.14f);
            k.Box(-.6f, .57f, 0, 2.56f, 1.14f, 2.12f, Oak);
            k.Box(-.6f, 1.32f, 0, 2.41f, .4f, 1.99f, index % 2 == 0 ? Straw : Sand, null, .44f);
            k.Box(-.6f, 1.1f, 1.05f, 2.62f, .15f, .16f, Timber);
            foreach (int a in Both)
            {
                k.Box(-.6f + 1.18f * a, .61f, 1.06f, .16f, 1.22f, .18f, Bark);
                Panel(k, -.6f, .6f + .3f * a, 1.082f, 2.24f, .043f, Wood);
            }
            Panel(k, -.6f, .62f, 1.105f, .89f, .65f, colour);
            for (int j = 0; j <= index; j++) Panel(k, -.6f + (j - .5f * index) * .16f, .62f, 1.128f, .071f, .39f, Cream);
            k.Box(1.29f, .46f, -.325f, 1.16f, .92f, 1.46f, Sand);
            for (int i = 0; i < 3; i++) GrainSack(k, 1.25f, .42f * i, .736f - .05f * i, i == 1 ? Straw : Plaster);
        }

        static void SackLift(Kit k)
        {
            using (k.In(V(10, 0, 2.52f)))
            {
                // Raised lid on the east edge, solid rails on the three open edges.
                k.Wall(.84f, 5.18f, 0, .1f, 1.6f, 1.6f, Oak);
                foreach (int a in Both)
                {
                    k.Box(.77f, 5.18f, a * .55f, .08f, 1.61f, .1f, Iron);
                    k.Wall(0, 4.91f, a * .84f, 1.7f, 1.06f, .1f, Timber);
                    k.Box(0, 4.15f, a * .85f, 1.98f, .22f, .17f, Timber);
                    k.Box(a * .88f, 4.15f, 0, .16f, .22f, 1.55f, Timber);
                    GrainSack(k, a * .62f, .7f, 0, Sand);
                }
                k.Wall(-.84f, 4.91f, 0, .1f, 1.06f, 1.7f, Timber);
                k.Box(0, 7.43f, 0, .21f, .3f, 2.64f, Bark);
                k.Tube(0, 7.14f, 0, .26f, .28f, Iron, 8, -1, Quaternion.Euler(0,0,90));
                k.Box(0, 5, .21f, .079f, 4.32f, .079f, Straw);
                k.Ball(0, 2.27f, .21f, .92f, 1.08f, .85f, Sand, 7, 4);
                k.Tube(0, 2.8f, .21f, .105f, .25f, Plaster, 6, .18f);
                k.Solid(0, 2.28f, .21f, .77f, 1.02f, .76f);
            }
        }

        static void Stores(Place p)
        {
            var k = p.K; if (Plain) return;
            Slab(k, 4.38f, 12.82f, 5.88f, -12.39f, -10.55f, -2.76f, 3.52f, .18f, true);
            Slab(k, 7.8f, 12.82f, 5.88f, -10.38f, -8.54f, -2.76f, 3.52f);
            using (k.In(V(-11.47f, .18f, 3.52f), 180)) Flight(k, 1.81f, 6.28f, 4.2f, 22, 1);
            using (k.In(V(-9.46f, 4.38f, -2.76f))) Flight(k, 1.81f, 6.28f, 3.42f, 18, 0);
            using (k.In(V(-11.47f, 4.38f, 3.52f))) Rail(k, 1.84f);
            using (k.In(V(-9.46f, 7.8f, -2.76f))) Rail(k, 1.84f);
            k.Wall(-10.42f, 2.17f, -.86f, .16f, 4, 9.35f, Bark);
            k.Wall(-8.35f, 5.96f, .84f, .16f, 3.23f, 9.79f, Bark);
            Table(k, 5.52f, .18f, -.94f, 3.36f, 1.11f, .79f, Oak, true);
            using (k.In(V(5.52f, 0, -.94f))) Balance(k, .97f);
            p.Stand("work", 5.52f, -1.99f, 0); p.Stand("visit", 5.52f, .18f, 180);
            Table(k, -4.97f, .18f, 1, 3, .98f, .92f, Wood, true);
            Papers(k, -4.97f, 1.1f, 1); p.Stand("work", -4.97f, .08f, 0); p.Stand("visit", -4.97f, 1.98f, 180);
            k.Wall(9.99f, .44f, 2.52f, 2.42f, .52f, 1.4f, Oak);
            PrivateRooms(p, -9.1f, -1.58f, 0, Teal);
            for (int i = 0; i < 4; i++)
                using (k.In(V(new[] { -7.3f, -3.2f, 3.2f, 8.99f }[i], .18f, -4.29f)))
                    GrainBay(k, i);
            SackLift(k);
            p.Stand("work", 9.99f, 1.34f, 0);
            foreach (float y in new[] { 4.38f, 7.8f })
            {
                for (int i = 0; i < 4; i++)
                {
                    float x = i * 4.91f - 5.85f;
                    k.Wall(x, y + .62f, -3.64f, 4.44f, 1.24f, 3.12f, Wood);
                    k.Box(x, y + 1.26f, -3.64f, 4.19f, .14f, 2.86f, Straw, null, .75f);
                    k.Box(x, y + 1.2f, -2.05f, 4.55f, .18f, .19f, Bark);
                }
                k.Box(6.5f, y + 1.38f, 6.05f, 2.76f, 2.76f, .21f, Bark);
                foreach (int s in Both)
                {
                    k.Box(6.5f + s * .62f, y + 1.32f, 6.17f, 1.17f, 2.53f, .13f, Oak);
                    k.Beam(V(6.5f + s * .09f, y + .18f, 6.27f), V(6.5f + s * 1.16f, y + 2.51f, 6.27f), .105f, Iron);
                }
            }
            k.Box(6.5f, 11.63f, 6.19f, .34f, .35f, 1.98f, Bark);
            k.Tube(6.5f, 11.38f, 6.91f, .32f, .46f, Iron, 9, -1, Quaternion.Euler(0, 0, 90));
            k.Box(6.5f, 8.03f, 7.1f, .067f, 6.6f, .067f, Straw);
            k.Box(6.5f, 4.76f, 6.94f, .115f, .11f, .4f, Iron);
            for (int i = 0; i < 5; i++)
            {
                float x = -8.91f + 4.9f * i;
                if (i != 3) k.Box(x, 4.03f, 0, .23f, .36f, 11.28f, Bark);
                k.Box(x, 3.99f, -5.76f, .31f, .29f, 1.23f, Bark);
                k.Beam(V(x, 2.98f, -5.72f), V(x, 4.06f, -6.18f), .21f, Bark);
            }
            for (int i = 0; i < 4; i++) using (k.In(V(0, 0, -5.8f), 180)) Lights(k, -9 + i * 6, 2.36f, .62f, 1.11f, 2);
            foreach (int a in Both)
            {
                k.Beam(V(6.5f + a * 1.52f, 9.56f, 6), V(6.5f + a * 1.52f, 11.14f, 6.92f), .215f, Bark);
                k.Box(6.5f + a * 1.52f, 11.12f, 6.28f, .29f, .28f, 1.52f, Bark);
            }
            foreach (float y in new[] { 4.38f, 7.8f })
            {
                k.Box(6.5f, y + 1.36f, 5.67f, 2.8f, 2.74f, .15f, Bark);
                foreach (int s in Both)
                {
                    k.Box(6.5f + s * .62f, y + 1.32f, 5.56f, 1.17f, 2.52f, .13f, Oak);
                    k.Box(6.5f, y + 1.36f + s * .76f, 5.44f, 2.5f, .17f, .14f, Iron);
                }
            }
            Hang(p, .04f, 4.22f, .02f, 3.11f);
        }
    }
}
