using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        public static void TrainingGround(Place p)
        {
            p.Size(21, 14);
            var k = p.K;
            Base(p, 0, 0, 41.85f, 27.9f, .04f, Green);
            WornPaths(k);
            if (Plain) Deck(k, .7f, .076f, -9.05f, 14.32f, 5.7f, Oak);
            else Base(p, .7f, -9.05f, 14.32f, 5.7f, .076f, Oak);
            Staffs(k);
            Fence(k, 0, -13.83f, 41.64f, 0, 13);
            foreach (int s in Both)
            {
                if(s>0) Fence(k,20.82f,0,27.66f,90,9);
                else ExamGate(p);
                Fence(k, s * 12.19f, 13.83f, 17.26f, 0, 6);
                Standard(k, s * 3.56f, 13.66f, Teal);
            }
            Fence(k, -7.52f, -2.41f, 22.75f, 90, 7);
            Standard(k, 7.64f, -5.79f, Rust);
            Master(p);
            Ring(p, .38f, 2.18f, Teal);
            Ring(p, 12.67f, 2.18f, Rust, .39f);
            for (int i = 0; i < 6; i++) Pell(p, -5.3f + i * 2.26f, -10.33f, i);
            Range(p);
            if (!Plain)
            {
                // Short rail keeps spectators entering the yard behind the archers.
                Fence(k, -10.55f, 9, 6.06f, 0, 2);
                foreach (float x in new[] { -13.58f, -10.55f, -7.52f })
                    k.Box(x, 1.43f, 9, .31f, .14f, .32f, Gold);
            }
            // Two continuous spectator steps, open at either end.
            Base(p, 12.67f, 8.82f, 6.86f, .56f, .22f, Wood);
            Base(p, 12.67f, 9.84f, 6.86f, 1.48f, .4f, Oak);
            if (Plain)
            {
                foreach (int e in Both) using (k.In(V(12.67f, .98f, 9.94f), e * 90 + 90))
                    Face(k, 0, 0, 0, 5.72f, .9f, Oak);
            }
            else
            {
                Deck(k, 12.67f, .245f, 8.62f, 6.86f, .16f, Plank);
                Deck(k, 12.67f, .422f, 9.18f, 6.86f, .16f, Plank);
                foreach (int e in Both)
                {
                    k.Box(12.67f + e * 3.39f, .16f, 9.84f, .16f, .5f, 1.51f, Timber);
                    k.Box(12.67f + e * 3.39f, .1f, 8.82f, .16f, .27f, .56f, Timber);
                }
            }
            k.Wall(12.67f, Plain ? .62f : .79f, 9.62f, 5.92f, Plain ? .46f : .12f, .61f, Plank);
            if (!Plain)
            {
                foreach (int s in Both)
                {
                    k.Box(s * 20.82f, .22f, 13.83f, .29f, 2.44f, .29f, Timber);
                    k.Box(s * 20.82f, 1.44f, 13.83f, .35f, .16f, .35f, Oak, null, .6f);
                }
                k.Box(-7.52f, .22f, -13.76f, .29f, 2.44f, .29f, Timber);
                k.Box(-7.52f, .22f, 9, .29f, 2.44f, .29f, Timber);
                foreach (float x in new[] { 10.26f, 12.67f, 15.08f }) k.Box(x, .57f, 9.62f, .18f, .34f, .53f, Timber);
                foreach (int s in Both) k.Wall(12.67f + s * 2.76f, .96f, 9.91f, .16f, 1.19f, .19f, Timber);
                k.Wall(12.67f, 1.37f, 9.94f, 5.67f, .29f, .11f, Oak);
                k.Box(12.67f, 1.09f, 9.94f, 5.67f, .09f, .11f, Timber);
                for (int j = 0; j < 4; j++) p.Stand("sit", 10.69f + j * 1.32f, 9.62f, 180);
            }
        }

        // The hall is 38 m west and 4.5 m forward. Cross behind the archers.
        static void ExamGate(Place p)
        {
            var k=p.K;
            Fence(k,-20.82f,-2.66f,22.34f,90,7);
            Fence(k,-20.82f,12.61f,2.44f,90,1);
            Deck(k,-14.26f,.087f,10.72f,13.3f,1.95f,Sand);
            if(!Plain)foreach(int s in Both)
                Deck(k,-12.74f,.11f,10.72f+.84f*s,10.03f,.11f,Teal);
            Deck(k,-19.32f,.087f,9.36f,3.19f,.77f,Sand);
            using(k.In(V(-20.69f,0,9.95f),-90))
            {
                if(Plain)
                {
                    foreach(int s in Both) DistantPost(k,1.44f*s,-1,3.89f,0,.44f,Timber);
                    foreach(int s in Both)using(k.In(Vector3.zero,s>0?0:180))
                    {
                        Face(k,0,3.48f,.175f,3.61f,.28f,Wood);
                        Face(k,0,3.75f,.205f,1.36f,1.54f,Teal);
                        Dividers(k,0,3.74f,.205f,1);
                    }
                    return;
                }
                foreach(int s in Both)
                {
                    k.Wall(1.44f*s,1.41f,0,.42f,4.82f,.44f,Timber);
                    k.Box(1.44f*s,.42f,0,.56f,.84f,.56f,StonePale);
                    k.Box(1.44f*s,3.75f,0,.53f,.28f,.52f,Gold,null,.47f);
                    k.Beam(V(1.44f*s,2.49f,0),V(.67f*s,3.39f,0),.21f,Oak);
                }
                k.Wall(0,3.48f,0,3.61f,.28f,.35f,Wood);
                k.Box(0,3.75f,0,1.36f,1.54f,.41f,Teal);
                k.Box(0,4.56f,0,1.55f,.16f,.5f,Brass);
                foreach(int s in Both) k.Box(1.44f*s,2.37f,0,.46f,.12f,.47f,Gold);
                foreach(int s in Both)using(k.In(Vector3.zero,s>0?0:180)) Dividers(k,0,3.74f,.205f,1);
            }
        }
        static void WornPaths(Kit k)
        {
            // Broken edges on the two approaches and where the paths meet behind the rings.
            void Scuff(float x, float z, float w, float d, float turn, int seed, bool light = false)
            {
                using (k.In(V(x, light ? .086f : .062f, z), turn))
                {
                    int n = Plain ? 6 : 13;
                    Vector3 Point(int i)
                    {
                        float a = i * 2 * PI / n;
                        float r = .72f + .091f * ((seed + i * 7) % 5);
                        return V(w * Sin(a) * r, 0, d * Cos(a) * r);
                    }
                    for (int j = 0; j < n; j++)
                        k.Tri(Vector3.zero, Point(j), Point((j + 1) % n), light ? Sand : Straw);
                }
            }
            Scuff(.11f, 11.36f, 1.82f, 2.31f, -6, 2);
            Scuff(.52f, 7.75f, 1.24f, 1.1f, -8, 1);
            Scuff(4.88f, 8.86f, 2.86f, .79f, 13, 1);
            Scuff(10.63f, 7.67f, 2.67f, .65f, 4, 3);
            Scuff(6.36f, 5.21f, .92f, 1.77f, -7, 4);
            Scuff(6.62f, .48f, .8f, 1.76f, 5, 3);
            Scuff(8.16f, -3.45f, 2.61f, .94f, 29, 0);
            Scuff(14.08f, -5.33f, 3.32f, .76f, 2, 2);
            if (Plain) return;
            Scuff(.19f, 9.46f, .72f, 1.73f, -12, 3, true);
            Scuff(2.03f, 9.49f, 1.02f, .31f, 14, 4, true);
            Scuff(6.29f, 7.8f, .71f, .6f, -18, 1, true);
            Scuff(8.15f, 8.11f, 1.46f, .35f, 11, 0, true);
            Scuff(6.69f, 2.79f, .44f, .71f, -4, 3, true);
            Scuff(6.63f, -1.83f, .47f, .84f, -13, 1, true);
            Scuff(11.28f, -4.94f, 1.58f, .44f, 6, 3, true);
            Scuff(5.74f, 3.34f, .23f, .45f, -12, 1);
            Scuff(7.42f, 1.56f, .16f, .37f, 11, 0);
            Scuff(7.46f, -1.94f, .31f, .27f, -2, 2);
            Scuff(8.54f, -2.14f, .46f, .18f, 16, 3);
            Scuff(16.86f, -4.58f, .61f, .22f, 7, 1);
            Scuff(-1.21f, 8.85f, .27f, .47f, -13, 3);
            Scuff(-2.08f, 11.63f, .32f, .52f, -18, 2);
            Scuff(-3.88f, 11.32f, 1.48f, .54f, -8, 2);
            Scuff(-6.97f, 11.7f, 1.24f, .41f, -3, 0);
            Scuff(-10.32f, 11.47f, 1.68f, .53f, 5, 2);
            Scuff(-14.62f, 10.65f, 1.68f, .77f, -24, 1);
            Scuff(-15.74f, 8.69f, .51f, 1.02f, 9, 2);
            for (int i = 0; i < 8; i++)
            {
                float x = 1.93f + i * 1.28f;
                Scuff(x, 8.48f - .19f * x + (i % 2) * 2.48f, .32f + .12f * (i % 3), .19f, 13, i);
            }
        }
        static void Staffs(Kit k)
        {
            using (k.In(V(-6.57f, .04f, -3.64f), 90))
            {
                k.Solid(0, 1.13f, 0, 3.62f, 2.26f, .62f);
                k.Box(0, .19f, 0, 3.62f, .38f, .62f, Timber);
                if (Plain)
                {
                    Face(k, 0, 1.34f, 0, 3.5f, .23f, Wood);
                    using (k.In(Vector3.zero, 180)) Face(k, 0, 1.34f, 0, 3.5f, .23f, Wood);
                }
                else k.Box(0, 1.34f, -.07f, 3.5f, .23f, .18f, Wood);
                for (int i = -3; i <= 3; i++)
                {
                    float x = .54f * i;
                    if (Plain)
                    {
                        if (i % 2 == 0) continue;
                        Face(k, x, 1.29f, .1f, .16f, 1.94f, Plank);
                        using (k.In(V(x, 0, .1f), 180)) Face(k, 0, 1.29f, 0, .16f, 1.94f, Plank);
                        continue;
                    }
                    k.Box(x, 1.29f, .1f, .12f, 2, .12f, Plank);
                    k.Box(x, 1.17f, .1f, .15f, .51f, .15f, Timber);
                    k.Box(x, 2.14f, .1f, .19f, .34f, .19f, i % 2 == 0 ? Teal : Rust);
                }
                if (!Plain) foreach (int e in Both) k.Box(e * 1.71f, .91f, -.09f, .16f, 1.24f, .21f, Timber);
            }
        }
        static void Fence(Kit k, float x, float z, float length, float turn, int n)
        {
            using (k.In(V(x, 0, z), turn))
            {
                k.Solid(0, .65f, 0, length, 1.34f, .24f);
                foreach (float y in new[] { .47f, 1.1f })
                {
                    if (Plain)
                    {
                        Face(k, 0, y, 0, length, .17f, Wood);
                        using (k.In(Vector3.zero, 180)) Face(k, 0, y, 0, length, .17f, Wood);
                    }
                    else k.Box(0, y, 0, length, .16f, .13f, Wood);
                }
                for (int i = 0; i < n; i++)
                {
                    float a = (i / (float)n - .5f) * length;
                    if (Plain)
                    {
                        if (i % 2 != 0) continue;
                        Face(k, a, .61f, .03f, .22f, 1.53f, Timber);
                        using (k.In(Vector3.zero, 180)) Face(k, -a, .61f, .03f, .22f, 1.53f, Timber);
                    }
                    else k.Box(a, .19f, 0, .23f, 2.38f, .24f, Timber);
                }
            }
        }
        static void Standard(Kit k, float x, float z, int colour)
        {
            using (k.In(V(x, 0, z)))
            {
                k.Wall(0, .06f, 0, .74f, 2.12f, .68f, StoneLight);
                k.Box(0, 1.1f, 0, .79f, .22f, .76f, StonePale);
                k.Wall(0, 5.27f, 0, .32f, 8.81f, .32f, Timber);
                k.Box(0, 9.72f, 0, .54f, .56f, .54f, Gold, null, .12f);
                if (!Plain)
                    foreach (float y in new[] { 1.43f, 8.62f, 9.36f }) k.Box(0, y, 0, .39f, .15f, .39f, Gold);
                Vector3 A(float a, float b, float d) => V(-a, b, d);
                var l = A(0, 9.41f, 0); var m = A(2.1f, 9, .36f); var r = A(4.56f, 9.17f, .16f);
                var u = A(0, 7.22f, 0); var v = A(2.1f, 6.83f, .36f); var w = A(4.56f, 6.97f, .16f);
                var notch = A(3.26f, 8, .27f);
                k.Quad(l, m, v, u, colour); k.Quad(u, v, m, l, colour);
                k.Quad(m, r, notch, v, colour); k.Quad(v, notch, r, m, colour);
                k.Tri(v, notch, w, colour); k.Tri(w, notch, v, colour);
                if (!Plain)
                {
                    using (k.In(V(-1.31f, 8.03f, .226f), 9.73f))
                        foreach (int e in Both) using (k.In(Vector3.zero, e > 0 ? 0 : 180))
                        {
                            foreach (int s in Both) Stripe(k, 0, .52f, s * .62f, -.67f, .022f, .14f, Gold);
                            k.Tri(V(-.22f, .53f, .045f), V(.22f, .53f, .045f), V(0, .81f, .045f), Gold);
                        }
                }
            }
        }
        static void Master(Place p)
        {
            var k = p.K;
            Base(p, 14.35f, -9.5f, 11.34f, 6.81f);
            using (k.In(V(14.35f, 0, -9.5f)))
            {
                k.Wall(0, 2, -3.21f, 11.2f, 3.6f, .28f, Plaster);
                foreach (int s in Both)
                {
                    k.Wall(s * 5.46f, 2, 0, .28f, 3.6f, 6.14f, Plaster);
                    k.Wall(s * 5.4f, 2, 3.17f, .36f, 3.6f, .37f, Timber);
                    k.Wall(s * 2.59f, 2, 3.17f, .3f, 3.6f, .34f, Timber);
                    using (k.In(V(s * 5.6f, 0, 0), 90 * s))
                    {
                        k.Tri(V(-3.35f, 3.8f, 0), V(3.35f, 3.8f, 0), V(0, 6.01f, 0), Plaster);
                        Batten(k, 0, 3.69f, 0, 6.81f, .31f);
                        Batten(k, 0, 4.81f, 0, .24f, 2.08f);
                        foreach (int e in Both) Pane(k, e * .63f, 1.43f, 0, .91f, 1.41f, false);
                    }
                }
                Saddle(k, 5.6f, 3.35f, 3.8f, 2.21f, Tile);
                k.Box(0, 3.66f, 3.19f, 11.32f, .35f, .41f, Timber);
                if (Plain) k.Box(0, 3.14f, 3.66f, 2.43f, 1.04f, .61f, Navy);
                k.Box(0, 3.64f, -3.36f, 11.32f, .32f, .28f, Timber);
                if (Plain) return;
                Curtain(p, 0, -1.51f, 0, Teal);
                k.Wall(0, 3.21f, -2.3f, 1.84f, 1.02f, 1.54f, Plaster);
                MasterDetails(k);
                k.Box(0, 3.82f, 0, 11.11f, .18f, 6.42f, Wood);
                foreach (int s in Both) k.Box(s * 5.24f, 3.62f, 0, .31f, .36f, 6.68f, Timber);
                Deck(k, 0, .222f, 0, 10.62f, 6.11f, Oak);
                foreach (int s in Both)
                {
                    k.Box(s * 2.59f, .425f, 3.17f, .51f, .46f, .51f, StoneLight);
                    k.Box(s * 5.4f, .425f, 3.17f, .55f, .46f, .51f, StoneLight);
                    using (k.In(V(s * 4.84f, 3.46f, 3.25f)))
                    {
                        int cloth = s == 1 ? Teal : Rust;
                        k.Box(0, -.79f, 0, .75f, 1.65f, .077f, cloth);
                        k.Tri(V(-.375f, -1.61f, .039f), V(0, -2.02f, .039f), V(.375f, -1.61f, .039f), cloth);
                        k.Tri(V(.375f, -1.61f, -.039f), V(0, -2.02f, -.039f), V(-.375f, -1.61f, -.039f), cloth);
                        foreach (int d in Both) Stripe(k, 0, -.51f, d * .28f, -1.13f, .065f, .09f, Gold);
                        k.Tube(0, -.52f, .089f, .119f, .079f, Gold, 8, -1, Quaternion.Euler(90, 0, 0));
                    }
                }
                foreach (int s in Both)
                {
                    foreach (float a in new[] { 2.59f, 5.4f })
                    {
                        k.Box(a * s, 3.53f, 0, .26f, .31f, 7.51f, Timber);
                        k.Beam(V(s * a, 2.47f, 3.17f), V(s * (a - .92f), 3.56f, 3.17f), .19f, Timber);
                    }
                    Rack(k, s * 3.44f, -2.56f, 0);
                    Lantern(p, s * 2.82f, 2.74f, .31f, 3.81f);
                }
                Counter(p, 0, .5f, 0, 3.86f, 1, 2);
            }
        }
        static void Ring(Place p, float x, float z, int colour, float extra = 0)
        {
            var k = p.K;
            using (k.In(V(x, 0, z)))
            {
                if (Plain)
                {
                    for (int i = 0; i < 12; i++) k.Tri(V(0, .11f, 0), At(i, 4.51f, .11f), At(i + 1, 4.51f, .11f), Straw);
                }
                else k.Tube(0, -.49f, 0, 4.51f + extra, 1.1f, Straw, 12);
                p.Floor(x, z, 3.3f + extra * .7f, 3.3f + extra * .7f, .11f);
                Vector3 At(int i, float r, float h)
                {
                    r += extra;
                    float t = (i - .5f) * PI / 6;
                    return V(r * Sin(t), h, r * Cos(t));
                }
                for (int i = 0; i < 12; i++)
                {
                    var a = At(i, 4.32f, .81f); var b = At(i + 1, 4.32f, .81f);
                    if (Plain)
                    {
                        if (i % 3 == 0 || i == 1)
                        {
                            using (k.In(V(a.x, .5f, a.z), i * 30 - 15))
                                foreach (int s in Both) using (k.In(Vector3.zero, 90 + s * 90)) Face(k, 0, 0, 0, .22f, 1, Timber);
                        }
                        if (i != 0)
                        {
                            var h = V(0, .14f, 0);
                            k.Quad(a, b, b + h, a + h, Sand); k.Quad(b, a, a + h, b + h, Sand);
                        }
                        continue;
                    }
                    k.Wall(a.x, .5f, a.z, .22f, 1.02f, .22f, Timber);
                    k.Box(a.x, .98f, a.z, .26f, .23f, .26f, colour);
                    k.Quad(At(i, 3.76f, .134f), At(i + 1, 3.76f, .134f), At(i + 1, 3.57f, .134f), At(i, 3.57f, .134f), Sand);
                    k.Box(a.x, .81f, a.z, .25f, .092f, .25f, Sand);
                    k.Box(a.x, .21f, a.z, .29f, .25f, .29f, Wood);
                    if (i == 0) continue;
                    var m = (a + b) / 2 - Vector3.up * .14f;
                    k.Beam(a, m, .087f, Sand); k.Beam(m, b, .087f, Sand);
                    var mid = (a + b) / 2;
                    k.Solid(mid.x, .46f, mid.z, (a - b).magnitude, .83f, .085f, Q(30 * i));
                }
                if (Plain) return;
                foreach (int s in Both)
                {
                    p.Stand("train", s * 1.55f, 0, -90 * s);
                    Deck(k, s * 1.22f, .134f, 0, .13f, 1.35f, colour);
                }
            }
        }
        static void Pell(Place p, float x, float z, int i)
        {
            var k = p.K;
            using (k.In(V(x, 0, z)))
            {
                bool full = i % 2 == 1;
                int c = full ? Rust : Straw;
                if (Plain)
                {
                    DistantPost(k, 0, 0, .76f, 0, .31f, Wood);
                    DistantPost(k, 0, .74f, full ? 2.15f : 1.93f, 0, .61f, c);
                    if (full) foreach (int e in Both) using (k.In(Vector3.zero, 90 + e * 90))
                        Face(k, 0, 1.62f, 0, 1.71f, .26f, Oak);
                    return;
                }
                k.Wall(0, .6f, 0, .34f, 2.87f, .34f, Wood);
                k.Box(0, 1.28f, 0, .61f, 1.08f, .54f, c, null, full ? 1.32f : .94f);
                p.Stand("train", 0, 1.42f, 180);
                k.Solid(0, 1.28f, 0, .68f, 1.08f, .61f);
                Deck(k, 0, .1f, 1.72f, 1.12f, .1f, Sand);
                k.Tube(0, .14f, 0, .51f, .28f, Stone, 7, .41f);
                if (full)
                {
                    k.Ball(0, 2, 0, .53f, .58f, .54f, Straw, 7, 4);
                    k.Box(0, 1.62f, 0, 1.71f, .21f, .23f, Oak);
                    foreach (int s in Both)
                    {
                        k.Box(s * .71f, 1.62f, 0, .28f, .31f, .34f, Straw);
                        k.Box(s * .67f, 1.62f, 0, .11f, .34f, .36f, Brick);
                    }
                    k.Box(0, .91f, 0, .712f, .16f, .636f, Timber);
                    k.Solid(0, 1.61f, 0, 1.72f, .28f, .27f);
                    k.Box(0, 2.07f, 0, .53f, .12f, .54f, Navy);
                    k.Tube(0, 1.43f, .369f, .235f, .08f, Sand, 9, -1, Quaternion.Euler(90, 0, 0));
                    k.Tube(0, 1.43f, .422f, .11f, .05f, Red, 8, -1, Quaternion.Euler(90, 0, 0));
                }
                else foreach (int s in Both) k.Box(0, 1.27f + s * .34f, 0, .64f, .18f, .56f, Red);
            }
        }
        static void MasterDetails(Kit k)
        {
            // Crossed practice blades on a blue board above the issue desk.
            foreach (int e in Both) k.Box(e * .91f, 3.54f, 3.68f, .13f, .22f, .94f, Timber);
            using (k.In(V(0, -.21f, .56f)))
            {
                k.Box(0, 3.35f, 3.635f, 2.43f, 1.04f, .245f, Navy);
                k.Box(0, 3.87f, 3.63f, 2.68f, .14f, .19f, Timber);
                foreach (int s in Both)
                {
                    Stripe(k, s * .71f, 3.06f, -s * .76f, 3.76f, 3.778f, .139f, Silver);
                    Stripe(k, s * .52f, 2.91f, s * .74f, 3.39f, 3.8f, .078f, Gold);
                    Stripe(k, s * .64f, 3.12f, s * .94f, 2.99f, 3.8f, .105f, Gold);
                }
            }
            foreach (int s in Both)
            {
                using (k.In(V(s * 5.31f, 0, 0), -90 * s))
                {
                    foreach (int e in Both) Pane(k, e * .63f, 1.43f, 0, .91f, 1.41f, false);
                    k.Box(0, 1.25f, .11f, 2.86f, .17f, .28f, Oak);
                }
                k.Box(s * 5.18f, 2, -3, .24f, 3.6f, .29f, Timber);
                k.Box(s * 5.4f, 2, -3.32f, .38f, 3.6f, .32f, Timber);
                using (k.In(V(0, 0, -3.35f), 180))
                {
                    Batten(k, s * 2.34f, 1.97f, 0, .27f, 3.65f);
                    foreach (float a in new[] { 1.53f, 3.49f, 4.68f }) Pane(k, s * a, 1.52f, 0, .91f, 1.49f, false);
                }
            }
            // The three shields hang on the counter now that the centre bay is in use.
            for (int j = -1; j <= 1; j++)
            {
                var q = Quaternion.Euler(90, 0, 0);
                k.Tube(j * 1.11f, .7f, .95f, .41f, .14f, j == 0 ? Rust : Navy, 8, -1, q);
                k.Tube(j * 1.11f, .7f, 1.07f, .17f, .13f, Gold, 6, .09f, q);
            }
            Deck(k, .56f, 1.29f, .5f, .87f, .64f, Sand);
            k.Box(-1.15f, 1.34f, .5f, .73f, .15f, .51f, Rust);
        }
        static void Bows(Kit k)
        {
            using (k.In(V(-14.11f, .04f, 12.92f), 180))
            {
                k.Solid(0, 1.11f, 0, 5.51f, 2.22f, .59f);
                foreach (int e in Both)
                    k.Box(e * 2.63f, 1.13f, 0, .23f, 2.26f, .49f, Timber);
                foreach (float y in new[] { .19f, 1.21f, 2.04f })
                    k.Box(0, y, 0, 5.33f, .17f, .21f, Wood);
                for (int i = -2; i <= 2; i++)
                {
                    float a = i * 1.03f;
                    k.Beam(V(a + .26f, .29f, .17f), V(a + .26f, 2.12f, .17f), .022f, Sand);
                    foreach (int s in Both)
                    {
                        k.Beam(V(a + .26f, 1.2f + s * .92f, .17f), V(a - .14f, 1.2f + s * .52f, .17f), .087f, Plank);
                        k.Beam(V(a - .14f, 1.2f + s * .52f, .17f), V(a - .25f, 1.2f, .17f), .087f, Oak);
                    }
                    k.Box(a - .25f, 1.21f, .17f, .115f, .34f, .14f, Brick);
                }
            }
        }
        static void Range(Place p)
        {
            var k = p.K;
            k.Box(-14.07f, 1.05f, -11.49f, 12.47f, 4.13f, 4.09f, Brown, null, .81f);
            k.Solid(-14.07f, 1.49f, -11.49f, 11.29f, 3.05f, 3.67f);
            k.Box(-14.07f, 3.15f, -11.49f, 10.32f, .36f, 3.42f, Green, null, .92f);
            for (int i = -1; i <= 1; i++)
            {
                float x = -14.08f + i * 3.85f;
                using (k.In(V(x, 0, -8.54f)))
                {
                    var q = Quaternion.Euler(90, 0, 0);
                    if (Plain)
                    {
                        for (int j = 0; j < 8; j++)
                        {
                            Vector3 Pt(int t) => V(1.18f * Sin(t * PI / 4), 1.59f + 1.18f * Cos(t * PI / 4), .2f);
                            k.Tri(Pt(j + 1), Pt(j), V(0, 1.59f, .2f), Straw);
                            k.Tri(Pt(j), Pt(j + 1), V(0, 1.59f, .2f), Straw);
                            Vector3 Bull(int t) => V(.67f * Sin(t * PI / 4), 1.59f + .67f * Cos(t * PI / 4), .25f);
                            k.Tri(Bull(j + 1), Bull(j), V(0, 1.59f, .25f), Red);
                        }
                    }
                    else k.Tube(0, 1.59f, 0, 1.18f, .43f, Straw, 12, -1, q);
                    if (Plain) continue;
                    foreach (int s in Both) k.Beam(V(s * .93f, 0, .04f), V(s * .42f, 1.76f, -.41f), .18f, Timber);
                    k.Solid(0, 1.36f, 0, 2.11f, 2.72f, .59f);
                    k.Box(0, .36f, -.05f, 1.86f, .19f, .19f, Oak);
                    k.Beam(V(0, 1.45f, -.15f), V(0, 0, -.91f), .19f, Timber);
                    foreach (int s in Both)
                    {
                        float dx = s * .32f;
                        k.Beam(V(dx, 1.47f + s * .15f, .22f), V(dx + .16f, 1.52f + s * .15f, .92f), .034f, Timber);
                        k.Box(dx + .15f, 1.52f + s * .15f, .86f, .051f, .126f, .191f, Teal, Q(12));
                    }
                    for (int j = 0; j < 4; j++)
                    {
                        float r = .94f - j * .235f;
                        for (int t = 0; t < 16; t++)
                        {
                            Vector3 Pt(int n) => V(r * Sin(n * PI / 8), 1.59f + r * Cos(n * PI / 8), .237f + j * .023f);
                            k.Tri(V(0, 1.59f, .237f + j * .023f), Pt(t + 1), Pt(t), new[] { Plaster, Red, White, Red }[j]);
                        }
                    }
                    p.Stand("train", 0, 14.64f, 180);
                }
            }
            if (Plain)
            {
                foreach (int e in Both) using (k.In(V(-14.11f, 0, 12.92f), e * 90 + 90))
                {
                    Face(k, 0, 1.32f, 0, 5.48f, .34f, Wood);
                    foreach (int d in Both) Face(k, d * 2.63f, 1.13f, 0, .23f, 2.26f, Timber);
                    Face(k, 0, 2.1f, 0, 5.48f, .22f, Wood);
                }
                Deck(k, -14.08f, .064f, 5.94f, 12.51f, 2.58f, Wood);
                return;
            }
            Base(p, -14.08f, 5.94f, 12.51f, 2.58f, .117f, Wood);
            Bows(k);
            Deck(k, -14.08f, .14f, 5.34f, 12.44f, .26f, StonePale);
            for (int i = -1; i <= 1; i++)
            {
                float x = -14.08f + i * 3.85f;
                Deck(k, x, .142f, 6.81f, 1.86f, .12f, Straw);
                foreach (int s in Both)
                    Deck(k, x + s * .94f, .142f, 6.08f, .1f, 1.59f, Straw);
                k.Tube(x + 1.32f, .53f, 6.14f, .23f, .83f, Brown, 7, .27f);
                k.Solid(x + 1.32f, .53f, 6.14f, .4f, .86f, .4f);
                k.Tube(x + 1.32f, .92f, 6.14f, .29f, .12f, Gold, 7);
                for (int j = -1; j <= 1; j++)
                {
                    k.Beam(V(x + 1.32f, .86f, 6.14f), V(x + 1.32f + j * .14f, 1.38f - j * .04f, 6.14f + j * .073f), .034f, Kit.Light);
                    k.Box(x + 1.32f + j * .14f, 1.36f - j * .04f, 6.14f + j * .073f, .072f, .17f, .065f, Red);
                }
            }
        }
    }
}

