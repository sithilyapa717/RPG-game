using UnityEngine;
using static Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {
        // Local origin is the cloth at floor level. The public side is +z.
        static void PrivateRooms(Place p, float x, float z, float turn, int cloth, bool narrow = false)
        {
            var k = p.K;
            using (k.In(V(x, .18f, z), turn))
            {
                float w = narrow ? 1.2f : 1.4f;
                k.Wall(0, 1.15f, -1.46f, 1.84f, 2.3f, .12f, Soot);
                k.Wall(0, 2.39f, -.7f, 1.84f, .18f, 1.64f, Bark);
                Deck(k, 0, .022f, -.71f, 1.6f, 1.42f, Dark);
                foreach (int s in Both)
                {
                    k.Wall(.86f * s, 1.15f, -.7f, .12f, 2.3f, 1.4f, Bark);
                    float edge = w / 2;
                    k.Wall(s * (edge + .92f) / 2, 1.15f, .06f, .92f - edge, 2.3f, .12f, Timber);
                    // Deep returns keep the centre seam opaque at oblique angles.
                    k.Box(s * (w / 4 - .012f), 1.175f, s * .012f, w / 2 + .06f, 2.25f, .085f, cloth);
                    for (int j = 0; j < 3; j++)
                        Panel(k, s * (j + .21f) * w / 6, 1.175f, .078f, .057f, 2.25f, cloth == Plum ? Brick : Navy);
                    Panel(k, s * w / 4, .19f, .1f, w / 2, .065f, Straw);
                    k.Box(s * (edge + .1f), 2.31f, .09f, .23f, .18f, .19f, Oak);
                }
                k.Box(0, 2.42f, .085f, 1.94f, .22f, .16f, Timber);
                p.Stand("door", 0, -.7f, 180);
            }
        }

        static void Registry(Place p)
        {
            var k = p.K;
            PrivateRooms(p, -6.6f, -2.55f, 0, Teal);
            using (k.In(V(-12.02f, .18f, 1.04f), 90)) Bench(p, 0, 0, 0, 3);
            using (k.In(V(7.32f, .18f, 2.75f), 180)) Bench(p, 0, 0, 0, 3);

            // A painted survey of the ring, the three roads, the keep and the market.
            using (k.In(V(-1.6f, 2.57f, -4.08f)))
            {
                k.Box(0, 0, .056f, 5.43f, 2.97f, .14f, Timber);
                Panel(k, 0, 0, .147f, 5.16f, 2.72f, Sand);
                void Oval(float rx, float ry, float z, int c)
                {
                    Vector3 Tip(int i) => V(rx * Mathf.Cos(i * Mathf.PI / 7), ry * Mathf.Sin(i * Mathf.PI / 7), z);
                    for (int i = 0; i < 14; i++) k.Tri(V(0, 0, z), Tip(i), Tip(i + 1), c);
                }
                Oval(2.13f, 1.16f, .168f, Bark);
                Oval(2, 1.06f, .19f, Cream);
                for (int i = -4; i <= 4; i++)
                {
                    float u = i * .4f;
                    float height = .74f - i * i * .024f;
                    foreach (int s in Both)
                    {
                        if (i == -1 && s < 0) continue;
                        float h = height - (i == 0 ? .14f : 0);
                        Panel(k, u, s * (.13f + h / 2) + .04f * i, .211f, .31f, h,
                            i < -2 ? Green : i == 2 && s < 0 ? Teal : (i + s) % 3 == 0 ? Brick : Clay);
                        Panel(k, u, s * (.13f + h * .6f) + .04f * i, .232f, .33f, .048f, Cream);
                    }
                }
                foreach (int s in Both) Panel(k, s * 2.08f, s * .14f, .256f, .27f, .26f, Navy);
                Panel(k, -.43f, -1.09f, .256f, .31f, .23f, Navy);
                Panel(k, -1.16f, .61f, .256f, .51f, .31f, Slate);
                Panel(k, 0, 0, .256f, .62f, .21f, Gold);
                for (int i = 0; i < 8; i++) using (k.In(Matrix4x4.TRS(V(2.16f, .93f, .184f), Quaternion.Euler(0,0,i*45), Vector3.one)))
                    k.Tri(V(-.08f,0,0), V(.08f,0,0), V(0,i%2==0?.35f:.2f,0), i%2==0?Navy:Gold);
            }

            // Deed rolls, with the open ends turned out for the clerks.
            using (k.In(V(-12.47f, .18f, -1.96f), 90))
            {
                k.Solid(0, 1.18f, .22f, 2.92f, 2.36f, .44f);
                k.Box(0, 1.18f, .06f, 2.9f, 2.36f, .12f, Soot);
                k.Box(0, .46f, .24f, 2.89f, .92f, .45f, Wood);
                for (int i = 0; i <= 3; i++) k.Box(0, .96f + i * .46f, .28f, 3, .082f, .45f, Oak);
                for (int i = -3; i <= 3; i++)
                {
                    k.Box(i * .47f, 1.65f, .28f, .08f, 1.38f, .39f, Timber);
                    if (i == 3) continue;
                    for (int j = 0; j < 3; j++)
                    {
                        if ((i + j * 2) % 4 == 0) continue;
                        float u = (i + .5f) * .47f, y = 1.12f + j * .46f;
                        k.Tube(u, y, .36f, .128f, .48f, j == 1 ? Sand : Cream, 7, -1, Tilt(90));
                        k.Tube(u, y, .6f, .059f, .045f, Brown, 6, -1, Tilt(90));
                    }
                }
            }
        }
    }
}
