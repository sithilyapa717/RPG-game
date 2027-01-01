using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        static void KitchenDetails(Place p)
        {
            var k = p.K;
            Deck(k, 12.48f, .222f, 4.68f, 8.41f, 19.94f, Oak);
            Deck(k, 5.92f, .222f, 11, 5.06f, 7.38f, Oak);
            Deck(k, 12.46f, .222f, -10.07f, 8.34f, 9.28f, StoneLight);
            for (int j = 0; j < 6; j++)
            {
                float z = -12 + j * 4.9f;
                k.Box(12.47f, 4.72f, z, 8.56f, .39f, .36f, Timber);
                k.Box(16.56f, 2.56f, z, .29f, 4.72f, .32f, Timber);
                k.Beam(V(16.56f, 3.37f, z), V(15.16f, 4.76f, z), .21f, Timber);
            }
            k.Wall(12.87f, .49f, -13.86f, 3.55f, .55f, 1.65f, Stone);
            k.Box(12.87f, 1.45f, -14.46f, 2.71f, 1.61f, .46f, Soot);
            foreach (int s in Both) k.Wall(12.87f + s * 1.46f, 1.52f, -13.86f, .51f, 1.65f, 1.65f, StonePale);
            k.Box(12.87f, 2.45f, -13.86f, 3.75f, .35f, 1.69f, Timber);
            k.Box(12.87f, 3.5f, -13.86f, 3.4f, 1.88f, 1.62f, Brick, null, .41f);
            k.Box(12.87f, 4.72f, -13.86f, 1.32f, .74f, .81f, Brick);
            k.Glow = true;
            for (int i = 0; i < 5; i++) k.Tube(12.06f + i * .41f, 1.02f, -13.51f, .25f, .56f, Fire, 5, 0);
            k.Glow = false;
            k.Tube(12.87f, 1.53f, -13.5f, .42f, .5f, Iron, 8, .52f);
            k.Box(12.87f, 2.08f, -13.51f, .074f, .68f, .074f, Iron);
            k.Box(15.86f, 1.22f, -8, 1.42f, .15f, 4.12f, Plank);
            for (int j = 0; j < 3; j++)
            {
                k.Ball(15.78f, 1.425f, -8.95f + j * .59f, .61f, .32f, .42f, Straw, 7, 4);
                k.Barrel(15.73f - j * 1.25f, .222f, 13.82f, .48f, 1.23f);
                k.Solid(15.73f - j * 1.25f, .81f, 13.82f, .9f, 1.22f, .9f);
            }
            k.Wall(14.72f, .77f, 14.48f, 3.7f, 1.13f, .31f, Timber);
            for (int j = 0; j < 2; j++)
            {
                k.Box(15.08f, 1.56f + j * .87f, -5.02f, 2.62f, .13f, .43f, Timber);
                for (int i = 0; i < 4; i++)
                    k.Tube(14.13f + i * .62f, 1.85f + j * .87f, -4.99f, .17f, .49f, (i + j) % 2 == 0 ? Navy : Teal, 6, .11f);
            }
            for (int i = 0; i < 4; i++) k.Tube(12.15f + i * .27f, 1.39f, -2.51f, .104f, .24f, Gold, 6);
            using (k.In(V(0, 0, 14.69f), 180))
                foreach (float x in new[] { -6.39f, -4.97f, -11, -9.6f }) Pane(k, x, 1.55f, 0, 1.04f, 2.04f);
            using (k.In(V(16.69f, 0, 0), -90))
                foreach (float z in new[] { -.73f, .73f, 5.28f, 6.72f, 10.6f, 12.79f }) Pane(k, z, 1.6f, 0, 1.11f, 1.94f);
            using (k.In(V(8, 0, 4.93f), -90)) Pane(k, 0, 1.52f, 0, 1.42f, 2.03f);
        }
        static void GuestLounge(Kit k)
        {
            Entry(k, 0, Rooms, 7, 2.8f, 2.7f, Green);
            Deck(k, 0, 5.225f, 11.4f, 11.5f, 4.21f, Brick);
            k.Wall(0, 6.01f, 11.49f, 5, .16f, 1.59f, Plank);
            foreach (int s in Both)
            {
                k.Box(s * 1.81f, 5.56f, 11.49f, .25f, .73f, 1.33f, Timber);
                k.Wall(0, 5.6f, 11.49f + s * 1.36f, 4.5f, .12f, .54f, Wood);
                foreach (int e in Both) k.Box(e * 1.81f, 5.37f, 11.49f + s * 1.36f, .18f, .34f, .43f, Timber);
                for (int i = 0; i < 3; i++)
                {
                    float a = s * (4.65f + i * 1.22f);
                    using (k.In(V(0, 0, 7), 180)) Pane(k, a, 6.47f, 0, .85f, 1.73f, false);
                    using (k.In(V(0, 0, 14.69f), 180)) Pane(k, a, 6.47f, 0, .85f, 1.73f, false);
                }
                k.Box(s * 3.62f, 8.76f, 11, .32f, .38f, 7.61f, Timber);
                k.Box(s * 3.44f, 7.03f, 7.01f, .27f, 3.59f, .34f, Timber);
                k.Box(s * 3.44f, 7.03f, 14.68f, .27f, 3.59f, .34f, Timber);
            }
        }
        static void Tack(Place p)
        {
            var k = p.K;
            Lantern(p, -10, 3.6f, 11.55f, 4.92f);
            Lantern(p, -10, 3.64f, -7, 4.92f);
            foreach (float z in new[] { 8.42f, 10.65f, 12.88f })
            {
                k.Wall(-16.06f, 1.15f, z, 1.24f, .17f, .38f, Wood);
                k.Box(-16.06f, 1.39f, z, 1.15f, .36f, .78f, Brown, null, .8f);
                foreach (int s in Both)
                {
                    k.Box(-16.06f, 1.05f, z + s * .43f, .76f, .76f, .12f, Brick, Quaternion.Euler(-s * 14, 0, 0));
                    k.Box(-16.06f, .81f, z + s * .57f, .16f, .72f, .09f, Timber);
                    k.Box(-16.06f, .5f, z + s * .57f, .31f, .09f, .14f, Brass);
                }
            }
            for (int i = 0; i < 6; i++)
            {
                float z = -14.6f + i * 3.56f;
                k.Box(-14.35f, 4.72f, z, 4.92f, .33f, .33f, Timber);
                k.Box(-14.35f, 1.83f, z, 4.82f, .14f, .19f, Timber);
                k.Box(-12, 1.55f, z + .83f, .26f, .17f, 1.61f, Timber);
                k.Box(-11.86f, 1.12f, z + .77f, .09f, .25f, .39f, Gold);
                k.Box(-16.31f, 1.29f, z + 1.78f, .62f, .21f, 1.27f, Straw);
            }
            k.Box(-12, 4.72f, -3.97f, .32f, .33f, 21.68f, Timber);
            foreach (float x in new[] { -5.98f, -4.89f, -3.8f })
                foreach (int s in Both) k.Box(x, .42f, -13.63f + s * .48f, 1.07f, .86f, .09f, Oak);
            // Saddle fitting bench in the front bay opens directly to the yard.
            k.Wall(-4.08f, .73f, 11.61f, .95f, 1.06f, 4.44f, Wood);
            k.Box(-4.08f, 1.29f, 11.61f, 1.08f, .15f, 4.56f, Plank);
            foreach (int s in Both)
            {
                k.Box(-4.08f, 1.44f, 11.6f + s * .97f, .79f, .16f, 1.29f, s == 1 ? Teal : Rust);
                k.Box(-4.08f, 1.56f, 11.6f + s * .97f, .76f, .1f, 1.21f, Straw);
            }
            using (k.In(V(-5.63f, 0, 7), 180))
            {
                k.Box(0, 3.29f, 0, 2.81f, .26f, .35f, Timber);
                foreach (int e in Both) k.Box(e * 1.25f, 1.68f, 0, .21f, 2.99f, .29f, Timber);
            }
            foreach (int s in Both)
            {
                k.Box(-4.91f + s * .49f, 1.045f, -7.19f, .12f, .16f, 2.78f, StonePale);
                k.Box(-4.91f, 1.045f, -7.19f + s * 1.33f, .88f, .16f, .12f, StonePale);
            }
        }
    }
}
