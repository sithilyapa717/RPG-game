using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        static void Rack(Kit k, float x, float z, float turn)
        {
            using (k.In(V(x, .2f, z), turn))
            {
                k.Solid(0, 1.1f, 0, 3.45f, 2.2f, .64f);
                foreach (int s in Both) k.Box(s * 1.58f, 1, 0, .19f, 2, .56f, Timber);
                k.Box(0, .19f, 0, 3.39f, .35f, .6f, Wood);
                k.Box(0, 1.38f, -.08f, 3.31f, .17f, .21f, Oak);
                for (int i = -3; i <= 3; i++) using (k.In(V(i * .43f, 0, .1f)))
                {
                    if (i <= 0)
                    {
                        k.Box(0, 1.29f, 0, .08f, 2, .08f, Plank);
                        k.Box(0, 2.38f, 0, .23f, .46f, .15f, Silver, null, .06f);
                    }
                    else
                    {
                        k.Box(0, .94f, 0, .16f, 1.2f, .07f, Silver);
                        k.Box(0, 1.55f, 0, .39f, .065f, .11f, Gold);
                        k.Box(0, 1.76f, 0, .09f, .39f, .09f, Iron);
                    }
                }
            }
        }
        static void Chart(Kit k)
        {
            using (k.In(V(13.68f, 2.44f, 1), -90))
            {
                k.Box(0, 0, 0, 6, .12f, .16f, Timber);
                Face(k, 0, 0, .11f, 5.84f, 3.56f, Sand);
                foreach (int s in Both) k.Box(0, s * 1.78f, .11f, 6.24f, .15f, .2f, Timber);
                for (int i = 0; i < 9; i++)
                {
                    float X(int j) => .77f * Sin(j * .87f) - .46f;
                    float y = i * .38f - 1.71f;
                    k.Quad(V(X(i) - .16f, y, .199f), V(X(i) + .16f, y, .199f), V(X(i + 1) + .16f, y + .38f, .199f), V(X(i + 1) - .16f, y + .38f, .199f), Teal);
                }
                for (int i = 0; i < 5; i++)
                {
                    float x = -2.67f + i * .92f, y = .76f - .33f * Sin(i * 1.9f);
                    k.Tri(V(x, y, .14f), V(x + 1.05f, y, .14f), V(x + .51f, y + .65f, .14f), Stone);
                    k.Tri(V(x + .33f, y + .43f, .17f), V(x + .69f, y + .43f, .17f), V(x + .51f, y + .65f, .17f), White);
                }
                for (int i = 0; i < 3; i++) for (int j = 0; j < 4; j++)
                {
                    float x = 1.45f + j * .32f - i * .1f, y = -.93f + .41f * i;
                    k.Tri(V(x - .18f, y, .168f + i * .022f), V(x + .18f, y, .168f + i * .022f), V(x, y + .49f, .168f + i * .022f), Green);
                }
                foreach (var a in new[] { V(-2.35f, -1.26f, .16f), V(2.38f, 1.16f, .16f), V(.14f, -1.72f, .16f) })
                    Stripe(k, .53f, -.2f, a.x, a.y, .25f, .071f, Brown);
                k.Tube(.53f, -.2f, .32f, .43f, .073f, Rust, 8, -1, Quaternion.Euler(90, 0, 0));
                foreach (int s in Both) Face(k, .53f + s * .166f, -.2f, .38f, .104f, .36f, Cream);
                Face(k, .53f, -.23f, .39f, .31f, .13f, Cream);
            }
        }
        static void Trophy(Kit k, float x, float y, float z, float size)
        {
            using (k.In(V(x, y, z), 0, size))
            {
                var q = Quaternion.Euler(90, 0, 0);
                k.Tube(0, 0, 0, 1.09f, .25f, Timber, 8, -1, q);
                k.Tube(0, 0, .17f, .94f, .14f, Teal, 8, -1, q);
                k.Ball(0, 0, .69f, 1.35f, 1.55f, 1.53f, Cream, 7, 4);
                k.Box(0, -.38f, 1.29f, .58f, .83f, .51f, Plaster, null, 1.37f);
                foreach (int s in Both)
                {
                    k.Box(s * .36f, .042f, 1.32f, .33f, .25f, .19f, Soot, Quaternion.Euler(0, s * 24, s * 25));
                    k.Tube(s * .212f, -.89f, 1.39f, .011f, .59f, White, 5, .147f);
                    k.Beam(V(s * .4f, .4f, .6f), V(s * 1.2f, .81f, .7f), .39f, Oak);
                    k.Box(s * 1.36f, 1.19f, .75f, .43f, 1.14f, .39f, Gold, Quaternion.Euler(7, 0, -s * 25), .05f);
                }
            }
        }
        static void GuildFittings(Place p)
        {
            var k = p.K;
            Deck(k, 0, .222f, -1.67f, 27.36f, 16.79f, Oak);
            Deck(k, 0, .245f, 1.2f, 5.93f, 10.92f, Navy);
            foreach (int s in Both)
            {
                Deck(k, s * 2.77f, .267f, 1.2f, .085f, 10.92f, Gold);
                k.Box(s * 7.04f, 5.44f, -10.02f, 13.92f, .41f, .26f, Timber);
                k.Box(s * 7.04f, 9.43f, -10.02f, 13.92f, .42f, .28f, Timber);
                k.Box(s * 4.14f, 6.42f, -9.99f, .33f, 12.45f, .27f, Timber);
                k.Box(s * 8.82f, 4.9f, -9.96f, .37f, 9.38f, .33f, Timber);
                foreach (float a in new[] { .83f, 2.21f, 5.53f, 9, 10.45f, 11.9f })
                    Pane(k, s * a, 6.86f, -10.1f, .99f, 2.06f, true, true);
                for (int i = 0; i < 2; i++) Pane(k, s * (1.05f + i * 1.45f), 10.22f, -10.1f, 1.03f, 3.1f - i * .68f, true, true);
                for (int j = 0; j < 3; j++)
                {
                    int c = new[] { Teal, Rust, Green, Plum, Navy, Red }[j + (s < 0 ? 3 : 0)];
                    using (k.In(V(s * (2.81f + 1.72f * j), 8.64f, -8.13f)))
                    {
                        k.Box(0, .06f, 0, 1.56f, .11f, .14f, Gold);
                        k.Beam(V(0, .06f, 0), V(0, .8f, -.27f), .07f, Iron);
                        k.Box(0, -1.68f, 0, 1.24f, 3.4f, .065f, c);
                        k.Tri(V(-.62f, -3.38f, .032f), V(0, -4, .032f), V(.62f, -3.38f, .032f), c);
                        for (int i = 0; i <= j; i++) foreach (int d in Both)
                            Stripe(k, 0, -1.02f - i * .53f, d * .44f, -1.37f - i * .53f, .057f, .158f, Gold);
                        Face(k, 0, -3.13f, .057f, 1.24f, .11f, Gold);
                    }
                }
                Trophy(k, s * 3.48f, 3.05f, -9.9f, .72f);
                foreach (float z in new[] { -2.8f, 2.8f })
                {
                    k.Beam(V(s * 7.3f, 9.5f, z), V(s * 3.61f, 13.71f, z), .32f, Timber);
                    k.Box(s * 7.4f, 9.46f, z, 1.92f, .42f, .42f, Timber);
                }
                Lantern(p, s * 2.17f, 5.16f, -2.8f, 9.4f);
            }
            Trophy(k, 0, 4.62f, -8.43f, 1.05f);
            Chart(k);
            using (k.In(V(0, 0, 6.69f), 180))
            {
                foreach (float a in new[] { -12.4f, -6, -2.28f, 2.28f, 7.68f, 10.32f })
                    k.Box(a, 2.75f, .06f, .21f, 5.1f, .18f, Timber);
                foreach (float a in new[] { -11, -9.5f, -8 }) Pane(k, a, 3.65f, 0, 1.1f, 1.12f, false, true); // above the notice board outside
            }
            foreach (float a in new[] { 8, 9.5f, 11 }) Pane(k, a, 3.65f, 7, 1.1f, 1.12f, false, true);
            foreach (float a in new[] { -5.49f, -7.51f, -9.72f, -12.95f }) Pane(k, a, 1.5f, -10.1f, 1.08f, 2.23f);
            foreach (float a in new[] { -9.03f, -4.52f, 4.39f, 10.49f })
            {

                k.Box(a, 2.79f, -10.46f, .29f, 5.16f, .24f, Timber);
            }
            using (k.In(V(0, 0, -10.4f), 180))
            {
                foreach (int s in Both)
                {
                    Batten(k, s * 2.04f, 2.84f, 0, .46f, 5.35f, .21f, StonePale);
                    Pane(k, s * 3.21f, 1.86f, 0, .87f, 2.11f, false, true);
                }
            }
            // The rear door faces the practice yard. A pair of scales marks the buyer.
            using (k.In(V(7, 4.41f, -10.51f), 180))
            {
                k.Box(0, 0, 0, 2.64f, 1.31f, .29f, Teal);
                Face(k, 0, .27f, .17f, 1.98f, .094f, Gold);
                k.Tube(0, .24f, .21f, .165f, .12f, Gold, 9, -1, Quaternion.Euler(90, 0, 0));
                foreach (int s in Both)
                {
                    foreach (int e in Both) Stripe(k, s * .77f, .27f, s * .77f + e * .316f, -.238f, .17f, .052f, Gold);
                    k.Quad(V(s * .77f - .227f, -.438f, .17f), V(s * .77f + .227f, -.438f, .17f),
                           V(s * .77f + .386f, -.216f, .17f), V(s * .77f - .386f, -.216f, .17f), Gold);
                }
                k.Box(7, -1.66f, -.01f, 3.37f, 5.11f, .34f, StoneLight);
                k.Box(7, -3.76f, -.01f, 3.51f, .88f, .43f, StonePale);
                foreach (int e in Both)
                {
                    k.Box(e * 1.82f, .55f, .22f, .11f, .12f, .73f, Timber);
                    Lantern(p, e * 1.82f, -.31f, .53f, .56f);
                }
            }
            using (k.In(V(14, 0, 0), 90))
            {
                foreach (float a in new[] { -6.68f, -3.35f, 7.59f, 10.22f }) Batten(k, a, 2.74f, 0, .33f, 5.24f, .21f);
            }
            Rack(k, 13.27f, -7.18f, -90);
            for (int i = 0; i < 3; i++)
            {
                k.Barrel(-9.55f + 1.18f * i, .222f, -8.96f, .49f, 1.23f);
                k.Solid(-9.55f + 1.18f * i, .82f, -8.96f, .91f, 1.21f, .91f);
            }
            for (int i = 0; i < 5; i++)
                k.Tube(-12.71f + i * .26f, 1.39f, -3.65f, .107f, .239f, Gold, 7);
            for (int i = 0; i < 3; i++)
            {
                Deck(k, .8f + i * 1.3f, 1.287f, .25f, .62f, .69f, Sand);
                k.Tube(.64f + i * 1.3f, 1.304f, .42f, .073f, .03f, Red, 6);
            }
            k.Box(4.03f, 1.34f, .26f, .59f, .15f, .51f, Plum);
            for (int i = 0; i < 4; i++)
            {
                k.Tube(9.76f + i * .21f, 1.58f, -6.24f, .11f, .66f, Cream, 5, 0, Quaternion.Euler(0, 0, i * 10 - 16));
                k.Ball(11.45f + i * .2f, 1.49f, -6.2f, .2f, .65f, .21f, i % 2 == 0 ? Green : Mint, 5, 3);
            }
        }
    }
}
