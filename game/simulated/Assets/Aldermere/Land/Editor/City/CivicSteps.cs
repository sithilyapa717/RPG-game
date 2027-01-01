using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static void Rail(Kit k, float length)
        {
            if (Plain) return;
            k.Solid(0, .52f, 0, length, 1.04f, .11f);
            k.Box(0, 1, 0, length, .13f, .15f, Timber);
            k.Box(0, .36f, 0, length, .075f, .08f, Wood);
            int n = Mathf.CeilToInt(length / 1.6f);
            for (int i = 0; i <= n; i++) k.Box((i / (float)n - .5f) * (length - .11f), .52f, 0, .12f, 1.12f, .12f, Timber);
        }
        // A flight rises in local +z. The sawtooth shares a continuous ramp collider.
        static void Flight(Kit k, float width, float run, float height, int n, int rail, int c = Wood)
        {
            float len = Mathf.Sqrt(run * run + height * height);
            var q = Tilt(-Mathf.Atan(height / run) * Mathf.Rad2Deg);
            k.Solid(0, height / 2 - .01f, run / 2, width, .16f, len, q);
            if (Plain)
            {
                k.Box(0, height / 2 - .08f, run / 2, width, .24f, len, c, q);
                return;
            }
            float d = run / n, h = height / n;
            k.Box(0, height / 2 - .08f, run / 2, width, .15f, len, c, q);
            for (int i = 0; i < n; i++)
            {
                float y = (i + 1) * h, z = i * d;
                Deck(k, 0, y, z + d / 2, width, d, c);
                Panel(k, 0, y - h / 2, z, -width, h, c);
                foreach (int s in Both) k.Tri(V(s * width / 2, y, z), V(s * width / 2, s > 0 ? y : y - h, s > 0 ? z + d : z), V(s * width / 2, s > 0 ? y - h : y, s > 0 ? z : z + d), c);
            }
            foreach (int a in Both)
            {
                float x = a * (width / 2 - .008f);
                k.Box(x, height / 2 - .018f, run / 2, .126f, .29f, len, Timber, q);
                if (rail != 0 && a != rail) continue;
                k.Box(x, height / 2 + 1, run / 2, .11f, .12f, len, Timber, q);
                k.Solid(x, height / 2 + .52f, run / 2, .1f, .91f, len, q);
                for (int i = 0; i <= 4; i++) k.Box(x, height * i / 4 + .52f, run * i / 4, .105f, 1.08f, .105f, Timber);
            }
        }
        static void ReturnSteps(Kit k, float start, float back, float y, float width, float run, int n)
        {
            float end = start - run;
            using (k.In(V(start, 0, back), -90)) Flight(k, width, run, y / 2, n, 0, StonePale);
            using (k.In(V(end, y / 2, back + width + .06f), 90)) Flight(k, width, run, y / 2, n, 0, StonePale);
            k.Wall(end - width / 2, y / 2 - .14f, back + width / 2 + .03f, width, .28f, width * 2 + .06f, StoneLight);
            k.Wall(end - width / 2, y / 4 - .14f, back + width / 2 + .03f, width - .15f, y / 2 - .28f, width * 2 - .12f, Stone);
            if (Plain) return;
            foreach (float z in new[] { back - width / 2, back + 1.5f * width + .06f })
                using (k.In(V(end - width / 2, y / 2, z))) Rail(k, width);
            using (k.In(V(end - width, y / 2, back + width / 2 + .03f), 90)) Rail(k, width * 2 + .06f);
        }
    }
}
