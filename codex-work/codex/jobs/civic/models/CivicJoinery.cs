using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        // Facades are drawn in a local frame with the outside towards +z.
        static void Lights(Kit k, float x, float y, float w, float h, int count = 1, bool warm = false, bool pointed = false, bool inside = true)
        {
            float span = (w + .14f) * count;
            for (int i = 0; i < count; i++)
            {
                float u = x + (i - (count - 1) * .5f) * (w + .14f);
                float rise = pointed ? w * .41f : 0;
                void Pane(float width, float height, float z, int col)
                {
                    Panel(k, u, y - rise / 2, z, width, height - rise, col);
                    if (pointed) k.Tri(V(u - width / 2, y + height / 2 - rise, z), V(u + width / 2, y + height / 2 - rise, z), V(u, y + height / 2, z), col);
                }
                if (!Plain) Pane(w + .21f, h + .26f, .023f, Dark);
                k.Glow = warm; Pane(w, h, .046f, Glass); k.Glow = false;
                if (Plain) continue;
                if (!pointed) Panel(k, u, y, .09f, .068f, h, Timber);
                Panel(k, u, y + .1f, .068f, w, .084f, Timber);
                if (inside) using (k.In(V(u, 0, -.28f), 180))
                {
                    Panel(k, 0, y, .023f, w + .18f, h + .2f, Timber);
                    k.Glow = warm; Panel(k, 0, y, .046f, w, h, Glass); k.Glow = false;
                    Panel(k, 0, y, .068f, .07f, h, Timber); Panel(k, 0, y + .1f, .09f, w, .08f, Timber);
                }
            }
            if (Plain) return;
            k.Box(x, y - h / 2 - .085f, .1f, span + .26f, .17f, .27f, Timber);
            if (!pointed) k.Box(x, y + h / 2 + .075f, .075f, span + .2f, .16f, .18f, Timber);
        }
        static void Grid(Kit k, float w, float low, float high, int n, int c = Timber, bool crosses = false, float gap = 0)
        {
            high -= .2f;
            if (Plain)
            {
                if (w > 4) for (int i = 0; i <= n; i++)
                {
                    float x = (i / (float)n - .5f) * (w - .14f);
                    if (Mathf.Abs(x) >= gap / 2) Panel(k, x, (low + high) / 2, .09f, .21f, high - low, c);
                }
                if (gap == 0) Panel(k, 0, low + .16f, .13f, w, .32f, c);
                Panel(k, 0, high - .15f, .13f, w, .3f, c);
                return;
            }
            float b = w / n;
            k.Box(0, high - .14f, .06f, w + .18f, .28f, .23f, c);
            if (gap > 0)
            {
                foreach (int s in Both) k.Box(s * (w + gap) * .25f, low + .14f, .06f, (w - gap) / 2, .28f, .23f, c);
            }
            else k.Box(0, low + .14f, .06f, w + .18f, .28f, .23f, c);
            for (int i = 0; i <= n; i++)
            {
                float x = -w / 2 + i * b;
                if (Mathf.Abs(x) < gap / 2) continue;
                k.Box(x, (low + high) / 2, .045f, .22f, high - low, .18f, c);
                if (!crosses || i == n) continue;
                int m = b > 3.3f ? 2 : 1;
                for (int j = 0; j < m; j++) foreach (int s in Both)
                {
                    float u = x + b * (j + .5f) / m, d = (b / m - .14f) * .5f;
                    k.Beam(V(u - s * d, low + .22f, s * .018f + .05f), V(u + s * d, low + 1.38f, s * .018f + .05f), .13f, c, .14f);
                }
                if (m == 2) k.Box(x + b / 2, low + .8f, .07f, .14f, 1.14f, .18f, c);
            }
            if (crosses) k.Box(0, low + 1.38f, .075f, w, .16f, .24f, c);
        }
        static void Portal(Kit k, float x, float floor, float w, float h, int door = Plum)
        {
            if (Plain) return;
            foreach (int s in Both)
            {
                float u = x + s * (w * .75f + .2f);
                k.Box(x + s * (w / 2 + .1f), floor + h / 2, .04f, .2f, h, .22f, Timber);
                k.Wall(u, floor + h / 2, .102f, w * .5f, h - .04f, .1f, door);
                foreach (int j in Both)
                {
                    Panel(k, u + j * w * .084f, floor + h / 2, .178f, .025f, h - .08f, Dark);
                    k.Box(u, floor + h * (.5f + j * .33f), .16f, w * .46f, .105f, .1f, Iron);
                }
                k.Box(u + s * w * .18f, floor + h * .42f, .211f, .12f, .24f, .13f, Gold);
            }
            k.Box(x, floor + h + .14f, .085f, w + .67f, .28f, .34f, Timber);
        }
        static void Knee(Kit k, float x, float y, float z, float d = 1)
        {
            k.Box(x, y, z, .31f, .28f, d + .4f, Timber);
            k.Beam(V(x, y - 1.18f, z - d * .5f), V(x, y, z + d * .44f), .24f, Timber, .25f);
        }
        static void Banner(Kit k, float x, float y, float z, float w, float h, int col)
        {
            using (k.In(V(x, y, z)))
            {
                Panel(k, 0, 0, 0, w, h, col);
                k.Tri(V(-w / 2, -h / 2, 0), V(0, -h / 2 - w * .4f, 0), V(w / 2, -h / 2, 0), col);
                if (Plain) return;
                k.Box(0, h / 2, 0, w + .38f, .095f, .24f, Timber);
                Panel(k, 0, -h * .35f, .022f, w, .09f, Gold);
                k.Box(0, 0, .05f, w * .44f, w * .44f, .06f, Gold, Quaternion.Euler(0, 0, 45));
            }
        }
        static void Fronts(Kit k, float x, float z, float e, float y, int n, bool lit = false)
        {
            foreach (int a in Both)
            {
                using (k.In(V(0, 0, z * a), a > 0 ? 0 : 180))
                {
                    Grid(k, 2 * x, .19f, e, n, gap: a == 1 ? (n == 7 ? 3.1f : 2.4f) : 0);
                    for (int i = 0; i < n; i++) if (a < 0 || Mathf.Abs(i - (n - 1) * .5f) > 1)
                        Lights(k, x * ((2f * i + 1) / n - 1), y, .81f, 1.64f, 2, lit);
                }
                using (k.In(V(x * a, 0, 0), 90 * a))
                {
                    Grid(k, z * 2, .19f, e, 4);
                    foreach (int b in Both) Lights(k, z * .73f * b, y, .83f, 1.66f, 2, lit);
                }
            }
        }
    }
}
