using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static readonly int[] Both = { -1, 1 };
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        static Quaternion Tilt(float angle) => Quaternion.Euler(angle, 0, 0);
        static void Panel(Kit k, float x, float y, float z, float w, float h, int c)
        {
            var a = V(x - w / 2, y - h / 2, z);
            var b = a + Vector3.right * w;
            k.Quad(a, b, b + Vector3.up * h, a + Vector3.up * h, c);
        }
        static void Deck(Kit k, float x, float y, float z, float w, float d, int c)
        {
            var a = V(x - w / 2, y, z - d / 2);
            var b = a + Vector3.forward * d;
            k.Quad(a, b, b + Vector3.right * w, a + Vector3.right * w, c);
        }
        // Roof edges have a distinct returning fascia and a boarded underside.
        static void Hip(Kit k, float x, float z, float e, float top, float cut, int c)
        {
            float r = x - cut;
            foreach (int s in Both) using (k.In(Vector3.zero, s < 0 ? 180 : 0))
            {
                var a = V(-x, e, z); var b = V(x, e, z); var p = V(r, top, 0); var q = V(-r, top, 0);
                var d = V(x, e, -z); var u = Vector3.up * .24f;
                k.Quad(a, b, p, q, c);
                if (cut > 0) k.Tri(b, d, p, c);
                k.Quad(a - u, b - u, b, a, c);
                if (cut > 0) k.Quad(b - u, d - u, d, b, c);
                if (!Plain)
                {
                    k.Quad(q - u, p - u, b - u, a - u, Timber);
                    if (cut > 0) k.Tri(p - u, d - u, b - u, Timber);
                    k.Box(0, e - .26f, z - .09f, x * 2 - .14f, .13f, .2f, Dark);
                    if (cut > 0) k.Box(x - .09f, e - .26f, 0, .2f, .13f, z * 2 - .23f, Dark);
                }
            }
            if (Plain) Deck(k, 0, e - .2f, 0, x * 2, -2 * z, Timber);
        }
        static void Gable(Kit k, float x, float z, float e, float t, int c, int wall)
        {
            float pitch = (t - e) / z;
            float over = z == 1.5f ? 0 : .54f;
            Hip(k, x + .46f, z + over, e - over * pitch, t, 0, c);
            foreach (int s in Both) using (k.In(V(s * x, 0, 0), s * 90))
            {
                k.Tri(V(-z, e, 0), V(z, e, 0), V(0, t, 0), wall);
                if (!Plain)
                {
                    foreach (int a in Both) k.Beam(V(a * (z + over - .18f), e - (over - .18f) * pitch - .22f, .33f), V(0, t - .22f, .33f), .24f, Timber, .28f);
                    k.Box(0, (t + e) * .5f - .115f, .05f, .24f, t - e - .23f, .18f, Timber);
                }
            }
        }
        static void Base(Place p, float x, float z)
        {
            p.Size(x, z); p.Floor(0, 0, x + .09f, z + .09f, .18f);
            p.K.Wall(0, -.42f, 0, x * 2 + .18f, 1.2f, z * 2 + .18f, StoneLight);
        }
        static void Shell(Kit k, float x, float back, float front, float low, float high, int c, float opening = 0, float door = 0, float h = 3.1f, bool clerk = false, bool ceiling = true)
        {
            if (!ceiling) high -= .18f;
            float y = (low + high) / 2, d = front - back;
            foreach (int s in Both) k.Wall(s * (x - .14f), y, (front + back) / 2, .28f, high - low, d - .56f, c);
            if (clerk)
            {
                using (k.In(V(0, low, back + .14f))) k.Side(2 * x, high - low, .28f, c, new Gap(5, 0, 2.86f, 1.96f));
                using (k.In(V(0, 0, back), 180)) Portal(k, -5, low, 1.96f, 2.86f, Green);
            }
            else k.Wall(0, y, back + .14f, x * 2, high - low, .28f, c);
            using (k.In(V(0, low, front - .14f)))
            {
                if (opening > 0) k.Side(x * 2, high - low, .28f, c, new Gap(door, 0, h, opening));
                else k.Side(x * 2, high - low, .28f, c);
            }
            if (!Plain && ceiling) k.Wall(0, high - .09f, (front + back) / 2, 2 * x - .4f, .18f, d - .4f, Plank);
        }
        // Elliptical masonry spandrel, open soffit and raised archivolt.
        static void Arch(Kit k, float w, float spring, float rise, float high, float depth, int wall, float trim = .26f)
        {
            int n = Plain ? 5 : 12;
            Vector3 A(int i, float r, float z)
            {
                float a = Mathf.PI * i / n;
                return V(-(w / 2 + r) * Mathf.Cos(a), spring + (rise + r) * Mathf.Sin(a), z);
            }
            float f = depth * .5f;
            Deck(k, 0, high, 0, w, depth, wall);
            for (int i = 0; i < n; i++)
            {
                var a = A(i, 0, f); var b = A(i + 1, 0, f);
                var c = A(i + 1, 0, -f); var d = A(i, 0, -f);
                k.Quad(a, d, c, b, wall == Plaster ? Plaster : StoneLight);
                foreach (int s in Both)
                {
                    var l = s > 0 ? a : c; var r = s > 0 ? b : d;
                    k.Quad(l, r, V(r.x, high, r.z), V(l.x, high, l.z), wall);
                    if (!Plain)
                    {
                        float z = s * (f + .085f);
                        int j = s > 0 ? i : i + 1;
                        var u = A(j, 0, z); var v = A(j + s, 0, z);
                        k.Quad(u, v, A(j + s, trim, z), A(j, trim, z), StonePale);
                        k.Quad(l, u, v, r, StonePale);
                        k.Quad(A(j, trim, z), A(j + s, trim, z), A(j + s, trim, r.z), A(j, trim, l.z), StonePale);
                    }
                }
            }
            k.Solid(0, (spring + rise + high) / 2, 0, w, high - spring - rise, depth);
        }
        static void Dial(Kit k)
        {
            k.Tube(0, 13.15f, 7.98f, 2.07f, .3f, Dark, Plain ? 10 : 32, -1, Tilt(90));
            k.Tube(0, 13.15f, 8.16f, 1.91f, .17f, Gold, Plain ? 10 : 32, -1, Tilt(90));
            if (Plain) return;
            k.Tube(0, 13.15f, 8.24f, 1.59f, .13f, Cream, 32, -1, Tilt(90));
            using (k.In(V(0, 13.15f, 8.328f)))
            {
                for (int i = 0; i < 12; i++) using (k.In(Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, i * 30), Vector3.one)))
                    Panel(k, 0, 1.34f, 0, i % 3 == 0 ? .14f : .09f, i % 3 == 0 ? .35f : .23f, Dark);
                k.Beam(V(0, 0, .04f), V(.64f, 1.05f, .04f), .115f, Dark);
                k.Beam(V(0, 0, .04f), V(-.85f, .38f, .04f), .16f, Dark);
                k.Tube(0, 0, .12f, .194f, .16f, Brass, 10, -1, Tilt(90));
            }
        }

        public static void TownHall(Place p)
        {
            var k = p.K; Base(p, 13, 7.5f);
            Shell(k, 12.75f, -7.25f, 3.45f, .18f, 5.15f, StoneLight, 3.4f, clerk: true, ceiling: false);
            for (int i = -2; i <= 2; i++) using (k.In(V(i * 5, 0, 6.88f))) Arch(k, 4.24f, 2.98f, 1.56f, 5.05f, .86f, StoneLight);
            for (int i = 0; i <= 5; i++)
            {
                float x = 5 * i - 12.5f;
                k.Wall(x, 2.6f, 6.88f, .76f, 4.9f, .86f, StoneLight);
                if (!Plain) foreach (float y in new[] { .49f, 2.92f }) k.Box(x, y, 6.88f, 1.04f, .48f, 1.08f, StonePale);
            }
            Shell(k, 13, -7.5f, 7.5f, 5.15f, 10.3f, Cream);
            // Keep the fascia around the slab perimeter clear of the stairwell.
            foreach (int s in Both)
            {
                k.Box(0, 5.05f, 7.4f * s, 26.26f, .44f, .48f, Dark);
                k.Box(12.91f * s, 5.05f, 0, .44f, .44f, 14.34f, Dark);
            }
            Gable(k, 13, 7.5f, 10.3f, 16, Tile, Cream);
            for (int i = 0; i < 5; i++)
            {
                float y = 10.2f + i * 1.36f, w = 10.3f - i * 1.72f;
                k.Box(0, y + .68f, 6, w, 1.36f, 3.56f, StonePale);
                k.Box(0, y + 1.36f, 6, w + .22f, .22f, 3.63f, Brick);
            }
            TownRooms(p); Dial(k);
            foreach (int a in Both)
            {
                using (k.In(V(0, 0, a * 7.5f), a > 0 ? 0 : 180))
                {
                    Grid(k, 25.8f, 5.22f, 10.3f, 5, Dark, true);
                    for (int i = -2; i <= 2; i++) Lights(k, i * 5.16f, 8.04f, .94f, 2.68f, i == 0 ? 4 : 3, true, true);
                }
                using (k.In(V(a * 13, 0, 0), 90 * a))
                {
                    Grid(k, 14.8f, 5.22f, 10.3f, 4, Dark, true);
                    foreach (float x in new[] { -5.55f, -1.85f, 1.85f, 5.55f }) Lights(k, x, 8, .9f, 2.58f, 2, true, true);
                }
                using (k.In(V(a * 12.75f, 0, -1.9f), 90 * a))
                {
                    foreach (int s in Both) Lights(k, s * 2.85f, 2.41f, .94f, 1.85f, 2);
                }
                if (!Plain) using (k.In(V(a * 12.5f, 0, 6.88f)))
                {
                    foreach (int s in Both) if (s != a) Knee(k, 0, 4.82f, .22f, .78f);
                }
            }
            using (k.In(V(0, 0, -7.25f), 180))
                for (int i = -2; i <= 2; i++) if (i != -1) Lights(k, 5 * i, 2.53f, .78f, 1.9f, 3);
            using (k.In(V(0, 0, 3.45f)))
            {
                Portal(k, 0, .18f, 3.4f, 3.1f);
                foreach (int a in Both) Lights(k, a * 9.82f, 2.33f, .92f, 1.92f, 3, true);
            }
            k.Box(0, 16.3f, 5.24f, 3.14f, 4.9f, 3.2f, Cream);
            using (k.In(V(0, 0, 5.24f))) Hip(k, 2.05f, 2.05f, 18.82f, 21.86f, 2.05f, Slate);
            if (Plain)
            {
                k.Beam(V(0, 13.15f, 8.25f), V(.64f, 14.2f, 8.25f), .32f, Dark);
                k.Beam(V(0, 13.15f, 8.26f), V(-.85f, 13.53f, 8.26f), .32f, Dark);
            }
            if (!Plain)
            {
                for (int i = 0; i < 4; i++) using (k.In(V(0, 0, 5.24f), i * 90))
                {
                    k.Box(0, 18.43f, 1.57f, 3.37f, .29f, .26f, Timber);
                    for (int j = -1; j <= 1; j++)
                    {
                        k.Box(j * .79f, 17.66f, 1.59f, .54f, 1.01f, .11f, Timber);
                        for (int h = 0; h < 3; h++) k.Box(j * .79f, 17.36f + h * .31f, 1.68f, .55f, .12f, .19f, Wood, Tilt(22));
                    }
                }
                for (int i = -2; i <= 2; i++) foreach (int a in Both)
                {
                    float x = i * 5 + 1.22f * a;
                    k.Box(x, 4.89f, 6.94f, .29f, .32f, 1.65f, Timber);
                }
                foreach (int a in Both)
                {
                    using (k.In(V(13 * a, 0, 0), 90 * a))
                    {
                        k.Box(0, 12.04f, .047f, 9.67f, .22f, .21f, Dark);
                        foreach (int s in Both) k.Box(s * 2.22f, 11.95f, .065f, .22f, 3.44f, .18f, Dark);
                    }
                    for (int i = -2; i <= 2; i++) using (k.In(V(5 * i, 0, -7.22f), 180)) Knee(k, 2.22f * a, 4.74f, .19f, .58f);
                }
            }
            if (!Plain) k.Ball(0, 21.84f, 5.24f, .38f, .38f, .38f, Gold);
        }
        public static void CourtHall(Place p)
        {
            var k = p.K; Base(p, 10, 7.5f);
            Shell(k, 9.8f, -7.3f, 5.2f, .18f, 6.35f, Cream, 3.1f);
            using (k.In(V(0, 0, -1.05f))) Gable(k, 9.8f, 6.25f, 6.35f, 11.8f, Tile, Cream);
            CourtRooms(p); CourtPorch(p);
            using (k.In(V(0, 0, -1.05f))) Fronts(k, 9.8f, 6.25f, 6.35f, 3.2f, 7);
            using (k.In(V(0, 0, 5.2f))) Portal(k, 0, .18f, 3.1f, 3.1f);
            foreach (int s in Both)
            {
                k.Wall(s * 3, 3.13f, 7, .66f, 6, .72f, StonePale);
                using (k.In(V(s * 3, 0, 7))) Hip(k, .94f, .94f, 6, 9.55f, .94f, Navy);
            }
            using (k.In(V(0, 0, 7))) Arch(k, 5.34f, 3.15f, 2.12f, 6, .6f, StoneLight);
            using (k.In(V(0, 0, 3.7f), 90)) Gable(k, 3.62f, 3.2f, 6, 10.3f, Tile, Cream);
        }
        public static void Granary(Place p)
        {
            var k = p.K; Base(p, 13, 6);
            foreach (int a in Both)
            {
                k.Wall(a * 12.66f, 2.28f, 0, .28f, 4.2f, 11.04f, StoneLight);
                using (k.In(V(a * 13, 0, 0), 90 * a))
                {
                    Grid(k, 11.8f, 4.38f, 11.2f, 4, Bark);
                    foreach (int b in Both) foreach (float y in new[] { 6.26f, 9.56f })
                        Lights(k, b * 1.47f, y, .72f, 1.24f, 2);
                }
                using (k.In(V(0, 0, 6 * a), a > 0 ? 0 : 180))
                {
                    Grid(k, 25.8f, 4.38f, 11.2f, 6, Bark);
                    if (!Plain) k.Box(0, 7.8f, .1f, 26.16f, .27f, .3f, Bark);
                    for (int i = 0; i < 6; i++) foreach (float y in new[] { 6.14f, 9.55f })
                    {
                        float x = (i - 2.5f) * 4.3f;
                        if (a == 1 && i == 4) continue;
                        Lights(k, x, y, .65f, 1.12f, 2);
                    }
                }
            }
            k.Wall(0, 2.28f, -5.66f, 25.6f, 4.2f, .28f, StoneLight);
            using (k.In(V(0, .18f, 5.66f))) k.Side(25.6f, 4.2f, .28f, StoneLight, new Gap(-5.8f, 0, 3, 2.6f), new Gap(6.5f, 0, 4.2f, 4.4f));
            using (k.In(V(0, 0, 5.8f)))
            {
                Portal(k, -5.8f, .18f, 2.6f, 3, Oak);
                Portal(k, 6.5f, .18f, 4.4f, 4.2f, Oak);
                Lights(k, 0, 2.44f, .74f, 1.3f, 3);
            }
            Stores(p);
            // Closed loading leaves stand in the two stacked openings.
            foreach (int a in Both) k.Wall(a * 12.86f, 7.79f, 0, .28f, 6.82f, 11.44f, Plank);
            k.Wall(0, 7.79f, -5.86f, 26, 6.82f, .28f, Plank);
            using (k.In(V(0, 4.38f, 5.86f))) k.Side(26, 6.82f, .28f, Plank, new Gap(6.5f, 0, 6.22f, 2.45f));
            k.Wall(6.5f, 7.49f, 5.86f, 2.45f, 6.22f, .27f, Oak);
            if (!Plain) k.Wall(0, 11.11f, 0, 25.51f, .18f, 11.55f, Bark);
            Gable(k, 13, 6, 11.2f, 15, Brick, Plank);
            using (k.In(V(6.5f, 0, 4.1f), 90)) Gable(k, 2.53f, 2.15f, 11.2f, 13.6f, Brick, Plank);
        }
        public static void LanternHouse(Place p)
        {
            var k = p.K; Base(p, 7, 6.5f);
            Shell(k, 6.86f, -6.36f, 6.36f, .18f, 4.54f, Sand, 2.4f);
            using (k.In(Vector3.zero, 90)) Gable(k, 6.36f, 6.86f, 4.54f, 10.65f, Clay, Sand);
            Refuge(p);
            Fronts(k, 6.86f, 6.36f, 4.54f, 2.3f, 5, true);
            using (k.In(V(0, 0, 6.36f))) Portal(k, 0, .18f, 2.4f, 3.1f, Green);
            if (Plain)
            {
                k.Box(0, 6.37f, 6.76f, .32f, .41f, 1.12f, Timber);
                Panel(k, 0, 6.78f, 6.4f, .25f, 4.37f, Timber);
                Panel(k, 0, 6.32f, 6.41f, 9.42f, .22f, Timber);
                foreach (int a in Both) Panel(k, a * 4.69f, .47f, 6.43f, 4.05f, .59f, Stone);
            }
            k.Box(0, 6.52f, 6.76f, .18f, .18f, 1.12f, Timber);
            k.Box(0, 6.21f, 6.98f, .1f, .6f, .1f, Iron);
            Light(p, 0, 4.92f, 6.98f, 1.78f);
            k.Box(5.76f, 5.36f, 1, 1.05f, 5.4f, 1.06f, Brick);
            k.Box(5.76f, 8.08f, 1, 1.28f, .34f, 1.3f, StonePale);
        }
        public static void MarketHall(Place p)
        {
            var k = p.K; Base(p, 14, 6);
            Market(p);
            Hip(k, 14.72f, 6.68f, 5, 10, 4.45f, Tile);
            foreach (int s in Both)
            {
                for (int i = -3; i <= 3; i++) k.Wall(i * 4.34f, 2.52f, s * 4.64f, .38f, 4.76f, .38f, Timber);
                if (!Plain) for (int i = -3; i <= 3; i++)
                {
                    float x = 4.34f * i, z = s * 4.64f;
                    k.Box(x, .58f, z, .62f, .84f, .62f, Stone);
                    k.Box(x, 1.02f, z, .66f, .18f, .66f, StonePale);
                    foreach (int a in Both) if (Mathf.Abs(i + a) <= 3)
                        k.Beam(V(x, 3.07f, z), V(x + a * 1.53f, 4.63f, z), .205f, Timber);
                    k.Beam(V(x, 3.18f, z), V(x, 4.78f, z - s * 1.55f), .21f, Timber);
                    k.Beam(V(x, 3.35f, z), V(x, 4.76f, z + s * 1.57f), .18f, Timber);
                    if (s > 0) k.Box(x, 4.92f, 0, .28f, .33f, 12.94f, Timber);
                }
                k.Box(0, 4.76f, s * 4.64f, 27.6f, .42f, .46f, Dark);
            }
        }
        public static void GuardPost(Place p)
        {
            var k = p.K; Base(p, 3, 2.5f);
            Shell(k, 2.88f, -2.4f, .66f, .18f, 3.8f, Cream, 1.68f, 1.55f, 2.58f);
            foreach (int s in Both) k.Wall(s * 2.68f, 1.89f, 2.19f, .34f, 3.54f, .34f, Timber);
            using (k.In(V(0, 0, .66f)))
            {
                Lights(k, -1.27f, 2.1f, .68f, 1.15f, 2, true);
                if (!Plain) k.Box(1.55f, 2.86f, 0, 2, .2f, .3f, Dark);
            }
            foreach (int a in Both) using (k.In(V(2.88f * a, 0, -.87f), 90 * a))
            {
                Grid(k, 3.06f, .18f, 3.75f, 1);
                Lights(k, 0, 2, .68f, 1.27f, 2, true);
            }
            if (!Plain)
            {
                k.Wall(0, 3.58f, 1.54f, 5.6f, .16f, 1.89f, Plank);
                foreach (int a in Both)
                {
                    k.Box(a * 2.66f, 3.32f, 1.44f, .23f, .22f, 2.3f, Timber);
                    k.Box(1.55f + a * .913f, 1.52f, .678f, .15f, 2.67f, .17f, Timber);
                }
                k.Wall(.128f, 1.48f, .72f, .84f, 2.48f, .13f, Green);
                k.Box(-.191f, 1.4f, .83f, .114f, .19f, .118f, Brass);
                foreach (int a in Both)
                {
                    k.Box(a * 2.811f, 1.84f, .566f, .21f, 3.36f, .23f, Timber);
                    k.Box(a * 2.811f, 1.84f, -2.32f, .21f, 3.36f, .23f, Timber);
                }
                foreach (int s in Both) k.Box(.128f, 1.48f + s * .82f, .81f, .68f, .091f, .1f, Iron);
            }
            if (!Plain) k.Box(0, 3.45f, 2.19f, 6, .32f, .36f, Timber);
            Watch(p);
            Hip(k, 3.42f, 2.88f, 3.8f, 6, 2.57f, Tile);
        }
    }
}
