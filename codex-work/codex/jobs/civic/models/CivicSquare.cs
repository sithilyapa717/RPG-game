using UnityEngine;
using static Aldermere.Town.Editing.Kit;
namespace Aldermere.Town.Editing.Models
{
    public static partial class Civic
    {

        static void Ring(Kit k, float r, float inner, float y, float height, int n, int c)
        {
            for (int i = 0; i < n; i++) using (k.In(Vector3.zero, 360f * i / n))
            {
                float a = Mathf.PI / n;
                Vector3 P(float radius, int s) => V(radius * Mathf.Sin(a) * s, y, radius * Mathf.Cos(a));
                var a1 = P(r, -1); var b = P(r, 1); var d = P(inner, -1); var e = P(inner, 1);
                var h = Vector3.up * height;
                k.Quad(a1, b, b + h, a1 + h, c); k.Quad(e, d, d + h, e + h, c); k.Quad(a1 + h, b + h, e + h, d + h, c);
                if (!Plain) k.Quad(b, a1, d, e, c);
            }
        }
        static void Notices(Kit k)
        {
            for (int i = -1; i <= 1; i++) using (k.In(Matrix4x4.TRS(V(.57f * i, 1.45f + .112f * i, .105f), Quaternion.Euler(0, 0, i == 0 ? 4 : -6), Vector3.one)))
            {
                k.Box(0, 0, 0, .46f, i == 1 ? .65f : .77f, .05f, i == 0 ? Cream : Sand);
                k.Box(0, .27f, .045f, .054f, .054f, .06f, Gold);
                for (int j = 0; j < 3; j++) Panel(k, 0, .12f - j * .085f, .05f, j == 2 ? .2f : .32f, .022f, Wood);
                k.Tube(.105f, -.197f, .062f, .07f, .05f, Brick, 6, -1, Tilt(90));
            }
        }
        static void Light(Place p, float x, float y, float z, float size = 1)
        {
            var k = p.K; p.Lamp(x, y, z);
            using (k.In(V(x, y, z), 0, size))
            {
                k.Glow = true; k.Box(0, 0, 0, .44f, .68f, .44f, Lit, null, 1.17f); k.Glow = false;
                k.Box(0, .48f, 0, .76f, .3f, .76f, Navy, null, .21f);
                if (Plain) return;
                k.Box(0, .314f, 0, .58f, .086f, .58f, Brass);
                k.Box(0, -.39f, 0, .57f, .14f, .57f, Iron);
                foreach (int a in Both) foreach (int b in Both) k.Beam(V(a * .21f, -.33f, b * .21f), V(a * .25f, .34f, b * .25f), .056f, Iron);
            }
        }
        public static void LampPost(Place p)
        {
            var k = p.K; p.Size(.3f, .3f);
            if (Plain)
            {
                for (int i = 0; i < 4; i++) using (k.In(Vector3.zero, 90 * i))
                {
                    Panel(k, 0, .27f, .123f, .246f, .54f, Stone);
                    Panel(k, 0, 1.42f, .092f, .184f, 1.78f, Iron);
                    k.Glow = true; Panel(k, 0, 2.72f, .27f, .54f, .82f, Lit); k.Glow = false;
                    k.Tri(V(-.43f, 3.13f, .43f), V(.43f, 3.13f, .43f), V(0, 3.43f, 0), Teal);
                }
                return;
            }
            k.Tube(0, -.27f, 0, .175f, 1.46f, Stone, 8, .156f);
            k.Tube(0, .51f, 0, .176f, .14f, StonePale, 8, .157f);
            k.Solid(0, -.21f, 0, .35f, 1.58f, .35f);
            k.Wall(0, 1.44f, 0, .17f, 1.8f, .17f, Iron);
            k.Box(0, .66f, 0, .239f, .22f, .239f, Brass, null, .78f);
            k.Box(0, 1.94f, 0, .228f, .13f, .228f, Brass);
            // A forked iron bracket keeps the lantern over the kerb.
            foreach (int a in Both)
            {
                k.Beam(V(0, 1.83f, 0), V(a * .39f, 2.34f, 0), .083f, Iron);
                k.Box(a * .385f, 2.38f, 0, .086f, .23f, .105f, Iron);
            }
            k.Box(0, 2.335f, 0, .84f, .115f, .59f, Iron);
            p.Lamp(0, 2.77f, 0);
            k.Glow = true; k.Box(0, 2.77f, 0, .49f, .76f, .49f, Lit, null, 1.18f); k.Glow = false;
            foreach (int a in Both) foreach (int b in Both)
                k.Beam(V(a * .24f, 2.37f, b * .24f), V(a * .29f, 3.15f, b * .29f), .055f, Iron);
            k.Box(0, 3.11f, 0, .69f, .09f, .69f, Brass);
            k.Box(0, 3.285f, 0, .88f, .3f, .88f, Teal, null, .17f);
        }
        public static void WallLamp(Place p)
        {
            var k = p.K; p.Size(.25f, .4f);
            if (Plain) { FarLamp(k, .55f, 2.52f); return; }
            k.Box(0, 1.63f, 0, .18f, 3.26f, .14f, Timber);
            k.Box(0, 2.66f, 0, .26f, 1.22f, .2f, Iron);
            k.Box(0, 3.2f, .31f, .14f, .14f, .75f, Iron);
            k.Beam(V(0, 2.56f, 0), V(0, 3.19f, .43f), .078f, Iron);
            k.Solid(0, 1.6f, 0, .18f, 3.2f, .14f);
            Light(p, 0, 2.52f, .55f);
        }
        static void FarLamp(Kit k, float z, float y)
        {
            float v = y - .38f;
            for (int i = 0; i < 3; i++) using (k.In(V(0, 0, z), 120 * i))
            {
                Panel(k, 0, v / 2, .059f, .205f, v, Timber);
                k.Glow = true; Panel(k, 0, y, .175f, .607f, .76f, Lit); k.Glow = false;
                k.Tri(V(-.304f, y + .38f, .175f), V(.304f, y + .38f, .175f), V(0, y + .63f, 0), Navy);
            }
        }
        public static void StoneBench(Place p)
        {
            var k = p.K; p.Size(1, .35f);
            if (Plain) { k.Box(0, .206f, 0, 2, .49f, .64f, StonePale); return; }
            foreach (int s in Both)
            {
                k.Box(s * .69f, .06f, 0, .48f, .17f, .62f, StoneLight);
                k.Box(s * .69f, .275f, 0, .49f, .11f, .57f, StoneLight, null, 1.2f);
                k.Box(s * .69f, .1f, 0, .32f, .44f, .5f, Stone);
                p.Stand("sit", s * .48f, 0, 0);
            }
            k.Box(0, .29f, 0, 1.94f, .061f, .59f, StoneLight);
            k.Wall(0, .37f, 0, 2, .16f, .64f, StonePale);
        }
        public static void NoticeBoard(Place p)
        {
            var k = p.K; p.Size(1.2f, .4f);
            if (Plain)
            {
                foreach (int a in Both) using (k.In(Vector3.zero, a == 1 ? 0 : 180))
                {
                    Panel(k, 0, 1.45f, .08f, 2, 1.55f, Wood);
                    Panel(k, 1, 1, .01f, .2f, 2, Timber);
                    Panel(k, -1, 1, .01f, .2f, 2, Timber);
                }
            }
            else
            {
                Notices(k);
                foreach (int a in Both)
                {
                    k.Box(a, .17f, 0, .27f, .38f, .27f, Stone);
                    k.Beam(V(a, 1.54f, -.102f), V(a * .37f, 2.14f, -.102f), .12f, Timber);
                }
                k.Box(0, .78f, 0, 2.23f, .145f, .24f, Timber);
                k.Box(0, 2.16f, 0, 2.34f, .165f, .27f, Timber);
            }
            foreach (int s in Both)
            {
                k.Wall(s, 1, 0, .17f, 2.48f, .17f, Timber);
                p.Stand("visit", s * .5f, .94f, 180);
            }
            k.Wall(0, 1.44f, 0, 2, 1.31f, .14f, Wood);
            Hip(k, 1.37f, .53f, 2.35f, 2.8f, .44f, Tile);
        }
        public static void WellHouse(Place p)
        {
            var k = p.K; p.Size(1.6f, 1.6f);
            if (!Plain)
            {
                k.Box(-1.52f, 1.8f, 0, .14f, .56f, .12f, Iron);
                k.Box(-1.72f, 1.56f, 0, .43f, .09f, .1f, Oak);
                foreach (int a in Both)
                {
                    k.Box(.63f + a * .235f, 1.53f, .69f, .04f, .35f, .04f, Iron);
                    k.Box(a * 1.25f, 2.65f, 0, .24f, .16f, 2.58f, Timber);
                    foreach (int b in Both) k.Beam(V(a * 1.25f, 2.05f, 0), V(a * 1.25f, 2.65f, b * .91f), .147f, Wood);
                }
                k.Box(.63f, 1.71f, .69f, .51f, .054f, .054f, Iron);
                Ring(k, 1.13f, .84f, -1, 1.77f, 12, StoneLight);
                Ring(k, 1.21f, .81f, .77f, .21f, 12, StonePale);
                k.Tube(0, .06f, 0, .89f, .08f, Glass, 12);
                k.Tube(0, 1.99f, 0, .12f, 3.1f, Wood, 8, -1, Quaternion.Euler(0, 0, 90));
                k.Tube(0, 1.99f, 0, .192f, .55f, Straw, 10, -1, Quaternion.Euler(0, 0, 90));
                k.Box(0, 1.08f, .16f, .046f, 1.9f, .046f, Straw);
                k.Tube(.63f, 1.19f, .69f, .206f, .43f, Oak, 9, .257f);
                k.Tube(.63f, 1.371f, .69f, .27f, .084f, Iron, 9);
                k.Tube(.63f, 1.42f, .69f, .219f, .022f, Dark, 9);
            }
            else
            {
                k.Tube(0, 0, 0, 1.13f, 1.94f, StoneLight, 6);
                foreach (int a in Both) k.Box(a * 1.25f, 1.4f, 0, .31f, 3.12f, .31f, Timber);
            }
            k.Solid(0, .4f, 0, 2, .85f, 2);
            foreach (int s in Both) k.Wall(s * 1.25f, 1.4f, 0, .22f, 3.12f, .25f, Timber);
            Hip(k, 1.72f, 1.44f, 2.84f, 4.24f, .92f, Tile);
            for (int i = 0; i < 4; i++) using (k.In(Vector3.zero, 45 + 90 * i)) p.Stand("visit", 0, 1.78f, 180);
        }
        public static void Fountain(Place p)
        {
            var k = p.K; p.Size(2.6f, 2.6f);
            int facets = Plain ? 7 : 12;
            Vector3 WaterEdge(int i)
            {
                float a = (2 * i + 1) * Mathf.PI / facets;
                return V(2.11f * Mathf.Sin(a), .69f, 2.11f * Mathf.Cos(a));
            }
            for (int i = 0; i < facets; i++) k.Tri(V(0, .69f, 0), WaterEdge(i), WaterEdge(i + 1), Teal);
            if (Plain)
            {
                k.Tube(0, -.19f, 0, 2.56f, 1.67f, Stone, 7);
                k.Tube(0, 1, 0, .83f, 1.6f, StonePale, 5);
                k.Tube(0, 3.1f, 0, .7f, 2.64f, Navy, 6, .31f);
                k.Tube(0, 3.48f, 0, .79f, .45f, Slate, 5, .41f);
                foreach (int a in Both) using (k.In(V(1, 2.72f, .22f), a == 1 ? 0 : 180))
                {
                    Panel(k, 0, 0, 0, .15f, 4.85f, Brass);
                    Panel(k, -.63f * a, .72f, 0, 1.22f, .3f, Slate);
                }
                return;
            }
            k.Tube(0, -.33f, 0, 2.56f, 1.4f, Stone, 12);
            for (int i = 0; i < 3; i++) using (k.In(Vector3.zero, -18 + i * 120))
            {
                k.Box(0, 1.42f, .71f, .26f, .23f, .38f, Brass);
                // Three facets around a short parabolic stream, with a pale crest.
                Vector3 Jet(int j, int edge)
                {
                    float t = j * .25f;
                    return V(edge * .065f, 1.42f + .67f * t - 1.45f * t * t + (edge == 0 ? .105f : 0), .84f + .94f * t);
                }
                for (int j = 0; j < 4; j++)
                {
                    k.Quad(Jet(j,-1), Jet(j+1,-1), Jet(j+1,0), Jet(j,0), Ice);
                    k.Quad(Jet(j,0), Jet(j+1,0), Jet(j+1,1), Jet(j,1), Teal);
                    k.Quad(Jet(j,1), Jet(j+1,1), Jet(j+1,-1), Jet(j,-1), Teal);
                }
            }
            Ring(k, 2.46f, 2.09f, .31f, .41f, 12, StoneLight);
            Ring(k, 2.57f, 2.03f, .72f, .16f, 12, StonePale);
            k.Tube(0, 1.74f, 0, .83f, .21f, StoneLight);
            k.Tube(0, .55f, 0, 1.03f, .4f, StonePale);
            k.Tube(0, 3.5f, 0, .78f, .56f, Slate, 9, .38f);
            k.Ball(0, 3.99f, .21f, .66f, .79f, .66f, Ink, 9, 5);
            k.Ball(0, 3.94f, .309f, .48f, .59f, .49f, Steel, 8, 4);
            k.Box(0, 3.94f, .564f, .106f, .19f, .145f, Steel, null, .46f);
            k.Tube(0, 3.78f, .459f, .076f, .33f, StoneDark, 6, .187f);
            foreach (int a in Both)
            {
                k.Beam(V(a * .31f, 3.73f, .391f), V(a * .29f, 4.19f, .406f), .102f, Slate);
                k.Beam(V(a * .29f, 4.19f, .406f), V(0, 4.36f, .374f), .106f, Slate);
                k.Box(a * .104f, 3.998f, .546f, .089f, .034f, .04f, Ink);
            }
            foreach (int a in Both) k.Beam(V(a * .09f, 2.71f, .56f), V(a * .27f, 1.85f, .59f), .097f, Slate);
            k.Tube(0, 4.34f, 0, .371f, .56f, Navy, 8, .06f);
            k.Tube(0, 2.71f, 0, .56f, .157f, Steel, 9, .552f);
            k.Tube(0, 3.39f, .636f, .138f, .085f, Brass, 9, -1, Tilt(90));
            k.Beam(V(.48f, 3.39f, 0), V(.74f, 3.1f, .24f), .36f, Navy);
            k.Beam(V(.74f, 3.1f, .24f), V(.99f, 3.54f, .22f), .31f, Slate);
            k.Ball(1, 3.55f, .22f, .29f, .34f, .28f, Steel, 6, 3);
            k.Beam(V(-.46f, 3.39f, 0), V(-.67f, 2.86f, .18f), .35f, Navy);
            k.Beam(V(-.67f, 2.86f, .18f), V(-.16f, 2.89f, .48f), .33f, Slate);
            k.Ball(-.1f, 2.9f, .5f, .29f, .25f, .22f, Steel, 6, 3);
            k.Tube(0, 1, 0, .86f, 1.6f, StonePale, 8, .61f);
            k.Tube(0, 2.74f, 0, .69f, 1.92f, Navy, 8, .4f);
            k.Ball(0, 3.96f, 0, .8f, 1, .86f, Navy, 8, 4);
            k.Tube(.834f, 4.97f, .22f, .086f, .18f, Gold, 7);
            k.Beam(V(1.33f, .35f, .22f), V(.81f, 5.11f, .22f), .106f, Brass);
            for (int i = 0; i < 3; i++) k.Solid(0, .4f, 0, 4.86f, .9f, 2.42f, Quaternion.Euler(0, 60 * i, 0));
            k.Solid(0, 2.49f, 0, 1.34f, 3.8f, 1.4f);
        }
        public static void PassageArch(Place p)
        {
            var k = p.K; p.Size(1.5f, 5);
            if (Plain)
            {
                foreach (int s in Both)
                {
                    k.Wall(s * 1.36f, 1.29f, 0, .28f, 4.58f, 10, Plaster);
                    using (k.In(V(0, 0, s * 5.36f), s > 0 ? 0 : 180))
                    {
                        Panel(k, 0, 5.2f, 0, 3, 3.2f, Cream);
                        Lights(k, 0, 5.43f, .75f, 1.34f, 2, true);
                    }
                    using (k.In(V(s * 1.5f, 0, 0), s * 90))
                        Panel(k, 0, 5.2f, 0, 10.72f, 3.2f, Cream);
                }
                k.Box(0, 3.47f, 0, 3, .38f, 10.72f, Timber);
                using (k.In(Vector3.zero, 90)) Gable(k, 5.36f, 1.5f, 6.8f, 9, Tile, Cream);
                return;
            }
            foreach (int s in Both) k.Wall(s * 1.36f, 1.29f, 0, .28f, 4.58f, 10, Plaster);
            Arch(k, 2.44f, 2.95f, .51f, 3.6f, 10, Plaster, .19f);
            foreach (int a in Both) k.Wall(0, 5.204f, 5.22f * a, 3, 3.19f, .28f, Cream);
            foreach (int s in Both) k.Wall(s * 1.36f, 5.204f, 0, .28f, 3.19f, 10.16f, Cream);
            k.Wall(0, 3.6f, 0, 3, .17f, 10.72f, Timber);
            if (!Plain) foreach (int a in Both) using (k.In(V(0, 0, a * 5.36f), a == 1 ? 0 : 180))
            {
                foreach (int b in Both)
                {
                    k.Beam(V(b * 1.32f, 3.94f, .062f), V(b * .2f, 4.63f, .062f), .118f, Timber);
                    k.Box(1.35f * b, 1.46f, -.35f, .29f, 2.97f, .22f, StonePale);
                }
                k.Box(0, 7.12f, .072f, 1.89f, .16f, .21f, Timber);
            }
            foreach (int s in Both)
            {
                k.Box(1.32f * s, .36f, 0, .32f, .8f, 10.1f, StoneLight);
                k.Box(1.32f * s, 2.91f, 0, .36f, .16f, 10.18f, StonePale);
                foreach (float z in new[] { -3.3f, 0, 3.3f })
                {
                    k.Box(s * 1.32f, 1.52f, z, .34f, 2.97f, .28f, StonePale);
                    k.Beam(V(s * 1.2f, 2.99f, z), V(s * .74f, 3.3f, z), .14f, Timber);
                    k.Beam(V(s * .74f, 3.3f, z), V(0, 3.44f, z), .14f, Timber);
                }
            }
            using (k.In(V(0, 2.98f, 0), 0, .69f)) Light(p, 0, 0, 0);
            foreach (int a in Both) using (k.In(V(0, 0, a * 5.36f), a > 0 ? 0 : 180))
            {
                Grid(k, 2.82f, 3.61f, 6.8f, 1);
                Lights(k, 0, 5.43f, .75f, 1.34f, 2, true);
                if (!Plain) foreach (int b in Both) Knee(k, 1.34f * b, 3.58f, -.25f, .51f);
            }
            using (k.In(Vector3.zero, 90)) Gable(k, 5.36f, 1.5f, 6.8f, 9, Tile, Cream);
        }
    }
}
