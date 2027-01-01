using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static void Battlements(Kit k, float width, float y, int count)
        {
            k.Wall(0, y + .32f, 0, width, .64f, .58f, StoneLight);
            if (Plain)
            {
                for (int i = 0; i < count; i++) foreach (int s in Both) using (k.In(V(0, 0, .28f * s), s == 1 ? 0 : 180))
                    Panel(k, (i + .5f) * width / count - width * .5f, y + 1.06f, 0, width / count * .6f, .95f, StoneLight);
                return;
            }
            float span = width / count;
            for (int i = 0; i < count; i++)
            {
                float x = (i + .5f) * span - width / 2;
                k.Wall(x, y + 1.05f, 0, span * .57f, .86f, .56f, StoneLight);
                k.Box(x, y + 1.47f, 0, span * .61f, .15f, .65f, StonePale);
            }
        }
        static void Curtain(Kit k)
        {
            if (Plain)
            {
                foreach (int a in Both) using (k.In(V(0, 0, a * 1.44f), a > 0 ? 0 : 180))
                {
                    Panel(k, 0, 3.25f, 0, 10, 8.5f, StoneLight);
                    if (a < 0) Panel(k, 0, 7.96f, 0, 10, .92f, Stone);
                    else
                    {
                        Panel(k, 0, 7.82f, 0, 10, .64f, StoneLight);
                        for (int i = -2; i <= 2; i++) Panel(k, i * 2, 8.58f, 0, 1.2f, .9f, StonePale);
                    }
                }
                Deck(k, 0, 7.5f, 0, 10, 2.88f, StoneLight);
                foreach (int s in Both) using (k.In(V(s * 5, 0, 0), s * 90)) Panel(k, 0, 3.25f, 0, 2.88f, 8.5f, StoneLight);
                return;
            }
            // Recess the curtain face so even the batter of the pier fits z <= 1.5.
            k.Wall(0, 3.25f, -.112f, 10, 8.5f, 2.656f, StoneLight);
            k.Wall(0, 7.82f, 1.14f, 10, .64f, .58f, StoneLight);
            k.Box(0, -.03f, -.112f, 10, 1.94f, 2.75f, Stone);
            k.Box(0, 7.13f, 0, 10, .32f, 2.99f, StonePale);
            k.Box(0, 2.21f, -.105f, 10, .14f, 2.775f, StonePale);
            k.Box(-3.83f, 2.83f, 1.2f, 1.17f, 7.66f, .59f, Stone, null, .62f);
            k.Solid(-3.83f, 2.83f, 1.345f, 1.02f, 7.66f, .265f);
            k.Box(-3.83f, 6.73f, 1.21f, .82f, .24f, .44f, StonePale, null, 1.24f);
            foreach (int s in Both) using (k.In(V(0, 0, s > 0 ? 1.216f : -1.44f), s > 0 ? 0 : 180))
            {
                foreach (float x in new[] { -1.74f, 2.55f })
                {
                    Panel(k, x * s, 5.39f, .021f, .43f, 1.43f, Stone);
                    Panel(k, x * s, 5.39f, .042f, .17f, 1.13f, Ink);
                }
                Panel(k, -2.74f, 1.57f, .021f, .82f, .32f, StonePale);
                Panel(k, .8f, 3.37f, .021f, .93f, .34f, StonePale);
                Panel(k, 1.58f, 3.75f, .021f, .57f, .32f, StonePale);
                Panel(k, 4.18f, 5.83f, .021f, .69f, .33f, StonePale);
            }
            // Five two-metre pitches, with half a crenel at either end.
            for (int i = -2; i <= 2; i++) using (k.In(V(2 * i, 8.14f, 1.14f)))
            {
                k.Solid(0, .45f, 0, 1.16f, .9f, .56f);
                foreach (int a in Both)
                {
                    Panel(k, 0, .45f, .28f * a, 1.16f * a, .9f, StoneLight);
                    Panel(k, 0, .822f, .304f * a, 1.2f * a, .156f, StonePale);
                    using (k.In(V(.58f * a, 0, 0), a * 90)) Panel(k, 0, .45f, 0, .56f, .9f, StoneLight);
                }
                Deck(k, 0, .9f, 0, 1.2f, .608f, StonePale);
            }
        }
        public static void WallRun(Place p)
        {
            p.Size(5, 1.5f); Curtain(p.K);
            if (!Plain) p.K.Wall(0, 7.97f, -1.32f, 10, .94f, .21f, Stone);
        }
        public static void WallStair(Place p)
        {
            p.Size(5, 3); var k = p.K; Curtain(k);
            ReturnSteps(k, 2, -3.49f, 7.5f, 1.34f, 5.32f, 20);
            k.Wall(2.84f, 7.34f, -2.105f, 1.68f, .32f, 1.37f, StoneLight);
            if (!Plain)
            {
                using (k.In(V(2.84f, 7.5f, -2.81f))) Rail(k, 1.68f);
                using (k.In(V(3.67f, 7.5f, -2.12f), 90)) Rail(k, 1.39f);
                foreach (float x in new[] { -1.4f, 4.31f }) using (k.In(V(x, 7.5f, -1.39f))) Rail(k, x < 0 ? 6.8f : 1);
                k.Wall(3.39f, 3.1f, -2.07f, .42f, 8.2f, .53f, Stone);
            }
        }
        static void Drum(Kit k, float r, float e, float t)
        {
            int n = Plain ? 7 : 14;
            k.Tube(0, (e - 1) / 2, 0, r, e + 1, StonePale, n);
            if (!Plain)
            {
                k.Tube(0, 2.37f, 0, r + .154f, .24f, StoneLight, n);
                for (int i = 0; i < 7; i++) using (k.In(Vector3.zero, 360f * (i * 2 + 1.5f) / 14))
                {
                    float z = r * .975f;
                    k.Box(0, e - .99f, z, .43f, .69f, .45f, StoneLight, null, 1.28f);
                    k.Box(0, e * .43f, z, .31f, .95f, .094f, StoneLight);
                    Panel(k, 0, e * .43f, z + .07f, .137f, .76f, Ink);
                }
            }
            k.Tube(0, (e + t) / 2, 0, r + .49f, t - e, Rust, n, 0);
            for (int i = 0; i < 4; i++) k.Solid(0, (e - 1) / 2, 0, r * 1.87f, e + 1, r * .76f, Quaternion.Euler(0, 45 * i, 0));
            if (!Plain)
            {
                for (int i = 0; i < 7; i++) using (k.In(Vector3.zero, 360f * (i * 2 + .5f) / 14))
                {
                    float z = r * .975f;
                    Panel(k, 0, e * .67f, z + .022f, .29f, 1.24f, Stone);
                    Panel(k, 0, e * .67f, z + .044f, .16f, 1.03f, Ink);
                    k.Box(0, e - .99f, z, .43f, .69f, .45f, StoneLight, null, 1.28f);
                }
                k.Tube(0, .7f, 0, r + .23f, 3.4f, Stone, n, r + .05f);
                k.Tube(0, e - .7f, 0, r + .03f, .62f, StoneLight, n, r + .32f);
                k.Tube(0, e - .28f, 0, r + .32f, .56f, StonePale, n);
            }
        }
        public static void WallTower(Place p)
        {
            var k = p.K;
            p.Size(4, 4); Drum(k, 3.8f, 9.4f, 12);
            // Closed town door and a lookout dormer above it, both face -z.
            using (k.In(Vector3.zero, 180))
            {
                k.Box(0, 10.03f, 3.04f, 1.63f, 1.28f, 1.54f, Cream);
                using (k.In(V(0, 0, 3.04f), 90)) Gable(k, .77f, .84f, 10.67f, 11.44f, Rust, Cream);
                if (Plain)
                {
                    Panel(k, 0, 10.14f, 3.84f, .94f, .81f, Glass);
                    Panel(k, 0, 1.33f, 4, 1.78f, 2.66f, Dark);
                    return;
                }
                using (k.In(V(0, 0, 3.81f))) Lights(k, 0, 10.1f, .47f, .72f, 2, inside:false);
                foreach (int s in Both) k.Box(s * .76f, 10.05f, 3.83f, .14f, 1.34f, .16f, Timber);
                k.Wall(0, 1.33f, 3.75f, 2.26f, 2.66f, .54f, StoneLight);
                k.Door(0, 4.05f, 1.68f, 2.48f, Oak);
                k.Box(0, 2.77f, 3.87f, 2.43f, .22f, .72f, StonePale);
            }
        }
        public static void GateSouth(Place p) => Gate(p, 12, 7, 0);
        public static void GateWest(Place p) => Gate(p, 8, 6.5f, 1);
        public static void GateEast(Place p) => Gate(p, 11, 6, 2);
        static void Gate(Place p, float x, float z, int type)
        {
            var k = p.K; p.Size(x, z);
            const float depth = 6.2f;
            void Pier(float l, float r)
            {
                k.Wall((l + r) / 2, 3.25f, 0, r - l, 8.5f, depth, StoneLight);
            }
            Pier(-x, -2.45f); Pier(2.45f, 3.22f); if (Plain) Pier(5.22f, x);
            else GuardRoom(p, x);
            Arch(k, 4.9f, 3.92f, 1.94f, 7.5f, depth, StoneLight, .46f);
            using (k.In(V(4.22f, 0, 0))) Arch(k, 2, 2.24f, .91f, 7.5f, depth, StoneLight);
            k.Wall(0, 7.27f, 0, 2 * x, .46f, 6.46f, StonePale);
            foreach (int s in Both)
            {
                using (k.In(V(0, 0, 3.1f * s), s > 0 ? 0 : 180))
                {
                    Banner(k, -s * 3.88f, 5.26f, .113f, 1.08f, 2.62f, Brick);
                    if (!Plain)
                    {
                        foreach (float u in new[] { -2.7f, 2.7f })
                        {
                            k.Box(u, 2, .055f, .5f, 4, .24f, StonePale);
                            k.Box(u, 3.91f, .11f, .68f, .31f, .38f, StonePale);
                        }
                        k.Box(0, 6.04f, .149f, .8f, .98f, .31f, StonePale, null, 1.32f);
                    }
                }
            }
            Toll(p, x, type);
            GateDetails(p, type);
            ReturnSteps(k, -2.25f, -5.38f, 7.5f, 1.46f, 5.22f, 20);
            k.Wall(-1.32f, 7.35f, -3.82f, 1.86f, .3f, 1.49f, StonePale);
            if (!Plain) using (k.In(V(-1.32f, 7.5f, -4.59f))) Rail(k, 1.86f);
            if (type == 1)
            {
                // The winch room is also the link between the two wall walks.
                using (k.In(V(0, 7.5f, -2.7f))) k.Side(11.44f, 4.6f, .28f, Cream, new Gap(-1.32f, 0, 3.12f, 1.86f));
                k.Wall(0, 9.8f, 2.7f, 11.44f, 4.6f, .28f, Cream);
                k.Wall(0, 12, 0, 11.17f, .2f, 5.32f, Wood);
                foreach (int a in Both) using (k.In(V(5.58f * a, 7.5f, 0), a * 90))
                    k.Side(5.12f, 4.6f, .28f, Cream, new Gap(0, 0, 3.1f, 2.08f));
                foreach (int a in Both) using (k.In(V(0, 0, 2.84f * a), a > 0 ? 0 : 180))
                {
                    Grid(k, 11.3f, 7.54f, 12.12f, 4, Timber, a > 0, a < 0 ? 4.84f : 0);
                    foreach (float u in new[] { -4.24f, -1.42f, 1.42f, 4.24f }) if (a > 0 || u != 1.42f) Lights(k, u, 10, .79f, 1.75f, 2, true);
                }
                using (k.In(Vector3.zero, 90)) Gable(k, 2.84f, 5.72f, 12.1f, 17, Rust, Cream);
            }
            else
            {
                foreach (int s in Both)
                {
                    if (type == 0) using (k.In(V(8.74f * s, 0, 3.52f))) Drum(k, 3.1f, 13.6f, 19);
                    else
                    {
                        k.Wall(s * 8.14f, 6.22f, 2.95f, 5.36f, 14.44f, 5.4f, StonePale);
                        if (!Plain)
                        {
                            k.Box(s * 8.14f, .78f, 2.95f, 5.66f, 2.65f, 5.68f, Stone);
                            k.Box(s * 8.14f, 13.02f, 2.95f, 5.75f, .5f, 5.77f, StoneLight);
                            foreach (int b in Both) foreach (float y in new[] { 4.65f, 9.76f })
                            {
                                Panel(k, s * 8.14f + b * 1.1f, y, 5.672f, .2f, 1.33f, Ink);
                                using (k.In(V(s * 10.842f, y, 2.3f), s * 90)) Panel(k, b * 1.6f, 0, 0, .2f, 1.33f, Ink);
                            }
                        }
                        foreach (int a in Both)
                        {
                            using (k.In(V(s * 8.14f, 0, 2.95f + 2.45f * a))) Battlements(k, 5.52f, 13.44f, 3);
                            using (k.In(V(s * 8.14f + a * 2.45f, 0, 2.95f), 90)) Battlements(k, 4.36f, 13.44f, 3);
                        }
                    }
                }
                using (k.In(V(0, 0, 2.89f))) Battlements(k, 11.1f, 7.5f, 6);
                Hip(k, 4.4f, 2.3f, 10.55f, type == 0 ? 13.56f : 12, 2.2f, Rust);
                foreach (int s in Both) foreach (int a in Both) k.Wall(s * 3.78f, 8.96f, a * 1.78f, .34f, 3.12f, .34f, Timber);
            }
        }

        // The town end of the wicket is clear of both the stair and the toll queue.
        static void GuardRoom(Place p, float extent)
        {
            var k = p.K;
            const float z = -1.46f, edge = 5.22f, back = edge + 1.4f;
            k.Wall((back + extent) / 2, 3.25f, 0, extent - back, 8.5f, 6.2f, StoneLight);
            using (k.In(V(edge, 0, z), -90))
            {
                foreach (int s in Both)
                {
                    float end = 3.1f - s * z;
                    k.Wall(s * (end + .8f) / 2, 3.25f, -.7f, end - .8f, 8.5f, 1.4f, StoneLight);
                    k.Wall(s * .7f, 1.15f, -.055f, .2f, 2.3f, .23f, StonePale);
                    using (k.In(V(.8f * s, 0, -.7f), -s * 90))
                        Panel(k, 0, 1.15f, .022f, 1.4f, 2.3f, StoneDark);
                }
                k.Wall(0, 4.9f, -.7f, 1.6f, 5.2f, 1.4f, StoneLight);
                k.Wall(0, -.5f, -.7f, 1.6f, 1, 1.4f, Stone);
                Panel(k, 0, 1.15f, -1.378f, 1.6f, 2.3f, Soot);
                Deck(k, 0, 2.278f, -.7f, 1.6f, -1.4f, Dark);
                k.Box(0, 2.46f, 0, 1.87f, .32f, .28f, Timber);
                k.Box(0, 2.46f, .147f, .28f, .28f, .08f, Brass, Quaternion.Euler(0, 0, 45));
                k.Wall(1.43f, 1.16f, .067f, 1.18f, 2.26f, .09f, Oak);
                foreach (int s in Both) k.Box(1.43f, 1.15f + .75f * s, .14f, 1.17f, .106f, .07f, Iron);
                k.Box(1.88f, 1.06f, .15f, .1f, .21f, .088f, Brass);
                p.Stand("door", 0, -.7f, 180);
            }
        }

        static void Toll(Place p, float extent, int type)
        {
            var k = p.K;
            float x = type == 1 ? 6.66f : 7.79f;
            using (k.In(V(x, 0, -3.13f), 180))
            {
                if (Plain) foreach (int a in Both) k.Box(a * 1.47f, 1.12f, 2.18f, .31f, 4.24f, .31f, Timber);
                k.Wall(0, 3.48f, 1.12f, 3.54f, .32f, 2.84f, Rust, Tilt(10));
                if (!Plain)
                {
                    foreach (int a in Both)
                    {
                        k.Wall(a * 1.47f, 1.12f, 2.18f, .21f, 4.24f, .21f, Timber);
                        k.Beam(V(1.47f * a, 2.45f, 2.18f), V(.68f * a, 3.39f, 2.18f), .155f, Timber);
                    }
                    Table(k, 0, 0, 1.83f, 2.68f, .81f, 1.02f, Oak, true);
                    Papers(k, 0, 1.02f, 1.83f);
                    k.Box(-.89f, 1.22f, 1.83f, .54f, .4f, .41f, Timber);
                    k.Box(-.89f, 1.29f, 2.04f, .13f, .16f, .055f, Brass);
                    p.Stand("work", 0, .85f, 0); p.Stand("visit", 0, 2.79f, 180);
                    Hang(p, 0, 3.45f, 1.88f, 2.74f);
                }
            }
            if (Plain) return;
            k.Solid(0, 8.61f, .32f, 3.19f, .89f, .66f);
            p.Stand("guard", -3.76f, 4.38f, 0); p.Stand("guard", 2.86f, 4.23f, 0);
            p.Stand("guard", -3.11f, -3.97f, 180); p.Stand("guard", 2.86f, -4.3f, 180);
            foreach (int s in Both)
            {
                using (k.In(V(0, 0, s * 3.1f), s == 1 ? 0 : 180))
                {
                    k.Box(2.82f, 3.28f, .38f, .12f, .14f, .91f, Iron);
                    Light(p, 2.82f, 2.64f, .69f);
                }
                k.Wall(s * 1.28f, 8.18f, .32f, .25f, 1.36f, .38f, Timber);
                k.Box(1.54f * s, 8.81f, .32f, .13f, 1.2f, .12f, Iron);
            }
            k.Tube(0, 8.81f, .32f, .33f, 3.16f, Oak, 10, -1, Quaternion.Euler(0, 0, 90));
            foreach (int s in Both) k.Tube(s * .74f, 8.81f, .32f, .42f, .59f, Straw, 10, -1, Quaternion.Euler(0, 0, 90));
            using (k.In(V(-.4f, 7.5f, -3.84f), 90)) Rail(k, 1.5f);
            using (k.In(V((extent - .4f) / 2, 7.5f, -3.08f))) Rail(k, extent + .4f);
            using (k.In(V(-(extent + 2.25f) / 2, 7.5f, -3.08f))) Rail(k, extent - 2.25f);
        }

        static void GateDetails(Place p, int type)
        {
            var k = p.K;
            if (Plain)
            {
                foreach (int a in Both)
                {
                    if (type == 0) Banner(k, a * 8.74f, 6.91f, 6.66f, 1.22f, 3.75f, Brick);
                    if (type == 1)
                    {
                        k.Box(a * 6.98f, 3.53f, 3.23f, 1.4f, 7.7f, .82f, StonePale);
                        Banner(k, a * 6.98f, 5.49f, 3.74f, 1.14f, 2.15f, Teal);
                    }
                    if (type == 2) Banner(k, a * 8.14f, 7.19f, 5.82f, 1.52f, 3.97f, Brick);
                }
                return;
            }
            // The portcullis is up. The tips sit well above the cart envelope.
            for (int i = -5; i <= 5; i++)
            {
                float x = i * .39f;
                k.Box(x, 5.75f, 2.66f, .127f, 1.7f, .132f, Iron);
                k.Box(x, 4.76f, 2.66f, .04f, .32f, .04f, Steel, null, 3.35f);
            }
            k.Box(0, 5.18f, 2.66f, 4.57f, .145f, .17f, Iron);
            foreach (int a in Both)
            {
                k.Box(2.34f * a, 2.21f, 2.66f, .17f, 4.58f, .2f, Iron);
                using (k.In(V(a * 2.425f, 0, .13f), -a * 90))
                {
                    k.Box(0, 1.96f, 0, 4.42f, 3.94f, .096f, Green);
                    foreach (int b in Both) k.Box(0, 1.95f + b * 1.39f, .07f, 4.37f, .17f, .13f, Iron);
                    for (int j = -2; j <= 2; j++) Panel(k, .78f * j, 1.98f, .071f, .033f, 3.87f, Timber);
                }
                k.Solid(a * 2.37f, 1.96f, .13f, .2f, 3.94f, 4.42f);
                k.Box(a * 2.84f, .4f, 3.23f, .74f, .84f, .45f, Stone);
                k.Box(a * 2.84f, .88f, 3.23f, .76f, .14f, .46f, StonePale);
                k.Box(a * 2.84f, .4f, -3.23f, .74f, .84f, .45f, Stone);
                k.Box(a * 2.84f, .88f, -3.23f, .76f, .14f, .46f, StonePale);
                if (type != 1)
                {
                    k.Box(0, 10.19f, 1.78f * a, 8.23f, .26f, .34f, Timber);
                    foreach (int b in Both) k.Beam(V(b * 3.78f, 9.08f, a * 1.78f), V(b * 2.67f, 10.16f, a * 1.78f), .16f, Timber);
                    k.Box(a * 3.78f, 10.23f, 0, .31f, .23f, 4.27f, Timber);
                }
                if (type == 1)
                {
                    using (k.In(V(0, 0, 2.84f * a), a > 0 ? 0 : 180))
                    {
                        k.Box(0, 13.61f, .086f, 7.81f, .21f, .18f, Timber);
                        foreach (int b in Both) k.Box(1.85f * b, 13.59f, .074f, .25f, 3.26f, .2f, Timber);
                        k.Box(0, 12.89f, .173f, 1.26f, 1.31f, .14f, Oak);
                        foreach (int b in Both) k.Box(0, 12.89f + b * .37f, .249f, 1.26f, .12f, .12f, Iron);
                    }
                    using (k.In(V(6.89f * a, 0, 2.86f))) Battlements(k, 2.22f, 7.5f, 1);
                    k.Wall(6.98f * a, 3.53f, 3.23f, 1.4f, 7.7f, .82f, StonePale);
                    k.Box(6.98f * a, 1, 3.23f, 1.68f, 2.4f, 1.07f, Stone);
                    Banner(k, 6.98f * a, 5.49f, 3.74f, 1.14f, 2.15f, Teal);
                }
                if (type == 2)
                {
                    float x = 8.14f * a;
                    foreach (int b in Both) k.Box(x + b * .84f, 9.18f, 5.71f, .17f, .18f, .37f, Iron);
                    Banner(k, x, 7.19f, 5.82f, 1.52f, 3.97f, Brick);
                    k.Box(x, 7.14f, 2.95f, 5.53f, .28f, 5.62f, StoneLight);
                    for (int j = -2; j <= 2; j++)
                    {
                        k.Box(x + j * 1.1f, 12.48f, 5.68f, .37f, .84f, .42f, StoneLight, null, 1.46f);
                        k.Box(x + j * 1.1f, 12.48f, .24f, .37f, .84f, .42f, StoneLight, null, 1.46f);
                    }
                }
                if (type == 0)
                {
                    using (k.In(V(a * 8.74f, 0, 3.52f)))
                    {
                        k.Tube(0, 7.25f, 0, 3.21f, .31f, StoneLight, 14);
                        using (k.In(Vector3.zero, -a * 12.857f))
                            Banner(k, 0, 6.91f, 3.13f, 1.22f, 3.75f, Brick);
                    }
                }
            }
            k.Box(4.22f, 3.26f, 3.19f, .49f, .51f, .26f, StonePale, null, 1.28f);
            k.Box(0, 6.38f, 3.3f, 1.05f, 1.05f, .15f, Navy, Quaternion.Euler(0, 0, 45));
            k.Box(0, 6.38f, 3.42f, .63f, .63f, .16f, Gold, Quaternion.Euler(0, 0, 45));
            foreach (int a in Both)
            {
                k.Box(-1.31f + .73f * a, 7.04f, -3.76f, .22f, .32f, 1.73f, Timber);
                k.Beam(V(-1.31f + .73f * a, 5.64f, -3.04f), V(-1.31f + .73f * a, 7.05f, -4.34f), .19f, Timber);
            }
        }
    }
}
