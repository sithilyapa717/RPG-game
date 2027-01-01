using System.Collections.Generic;
using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing
{
    public static class Fronts
    {
        public struct Spec
        {
            public char Kind;
            public int District;
            public float Hx, Hz, DoorX, Side;
            public int Storeys, Seed;
            public bool Open, LeftEnd, RightEnd;
        }

        // Cumulative projection. Extra storeys repeat the highest plan.
        public static float Jetty(char kind, int floor)
        {
            if (floor < 1) return 0;
            switch (kind)
            {
                case 'A': return .25f;
                case 'B': case 'G': return .5f;
                case 'C': return floor == 1 ? .25f : .5f;
                case 'D': return floor == 1 ? .5f : .75f;
                case 'F': return floor == 1 ? 0 : .5f;
                default: return 0;
            }
        }

        /// <summary>Model a house in the current Kit transform. The interior supplies slabs up to Hz - .2 and the moving door. Plain always draws a closed shell.</summary>
        public static int Door(char kind, int district) => char.IsUpper(kind) ? Town[Mathf.Clamp(district, 1, 9) - 1].door : new[] { Green, Rust, Teal }[(kind + district) % 3];
        public static void Draw(Kit k, Spec s)
        {
            bool glow = k.Glow;
            k.Glow = false;
            new House(k, s).Build();
            k.Glow = glow;
        }

        static readonly (int foot, int wall, int frame, int roof, int trim, int shutter, int door)[] Town =
        {
            (Stone, Sand, Bark, Clay, Wood, Green, Brown),
            (Stone, Cream, Timber, Rust, Oak, Teal, Green),
            (Stone, Plaster, Timber, Tile, Oak, Green, Rust),
            (Stone, Plank, Bark, Brick, Iron, Navy, Oak),
            (StoneLight, Cream, Dark, Tile, Brass, Green, Plum),
            (StoneLight, Plaster, Timber, Tile, Gold, Teal, Navy),
            (StonePale, White, Brown, Slate, Gold, Pale, Teal),
            (StonePale, StonePale, Dark, Slate, Silver, Navy, Plum),
            (StoneLight, StoneLight, Bark, Navy, StonePale, Slate, Rust)
        };

        sealed class House
        {
            const float H = 2.9f;
            readonly Kit k;
            readonly Spec s;
            readonly char type;
            readonly float w, d, e, j, hand;
            readonly int foot, wall, frame, roof, trim, shutter, door;
            readonly bool far, open, farm, left, right, thatch;
            bool simple, ground;
            bool smallRow => !left && !right && s.Storeys == 1;
            static readonly int[] Signs = { -1, 1 };

            // Independent choices so that, e.g., adding a stud never moves a window.
            int Pick(int key, int count)
            {
                unchecked
                {
                    uint t = (uint)s.Seed + (uint)key * 2654435769u;
                    t = (t ^ (t >> 16)) * 2246822519u;
                    t = (t ^ (t >> 13)) * 3266489917u;
                    return (int)((t ^ (t >> 16)) % (uint)count);
                }
            }

            public House(Kit kit, Spec spec)
            {
                k = kit; s = spec; type = s.Kind;
                w = s.Hx; d = s.Hz; e = .2f + H * s.Storeys; j = Jetty(type, s.Storeys - 1);
                far = Plain; open = s.Open && !far;
                farm = type >= 'a'; left = farm || s.LeftEnd; right = farm || s.RightEnd;
                hand = s.DoorX == 0 ? s.Side : Sign(s.DoorX);
                int i = Clamp(s.District - 1, 0, 8);
                (foot, wall, frame, roof, trim, shutter, door) = Town[i];
                if (Pick(1, 5) == 0) roof = Town[i == 8 ? 7 : i + 1].roof;
                if (farm)
                {
                    int family = Clamp(i, 0, 2);
                    thatch = type == 'a' || type == 'i' || type == 'g' && Pick(71, 4) != 0;
                    bool stone = type == 'b' || type == 'f';
                    foot = family == 0 ? Stone : family == 1 ? StoneLight : StoneDark;
                    wall = stone ? (family == 0 ? StoneLight : StonePale) :
                         type == 'd' ? Plank : family == 0 ? Cream : family == 1 ? Sand : Plaster;
                    roof = thatch ? (family == 1 ? Kit.Light : Straw) :
                         type == 'b' || type == 'h' ? Slate : type == 'c' || type == 'e' ? Tile : Oak;
                    frame = family == 1 ? Brown : family == 2 ? Timber : Bark;
                    door = family == 0 ? Teal : family == 1 ? Green : Rust;
                    shutter = family == 0 ? Green : family == 1 ? Rust : Navy;
                    trim = Gold;
                }
            }

            // Local wall coordinates: outward +Z, storey datum Y=0.
            static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
            void Face(float a, float b, float l, float h, float z, int c)
                => k.Quad(V(a, l, z), V(b, l, z), V(b, h, z), V(a, h, z), c);

            // Applied mouldings have no buried back. Long rails need top/bottom,
            // posts need the two returns. Flush distant paint is just one quad.
            void Board(float a, float b, float l, float h, float z, int c, bool ends = false, float back = 0)
            {
                Face(a, b, l, h, z, c);
                if (far || simple && h - l > 1.9f) return;
                if (ends || h - l > b - a)
                {
                    k.Quad(V(a, l, back), V(a, l, z), V(a, h, z), V(a, h, back), c);
                    k.Quad(V(b, l, z), V(b, l, back), V(b, h, back), V(b, h, z), c);
                }
                if (ends || h - l <= b - a)
                {
                    k.Quad(V(a, h, z), V(b, h, z), V(b, h, back), V(a, h, back), c);
                    k.Quad(V(a, l, back), V(b, l, back), V(b, l, z), V(a, l, z), c);
                }
            }

            void Slant(float a, float l, float b, float h, float width, float z, int c)
            {
                float t = width / 2;
                k.Quad(V(a - t, l, z), V(a + t, l, z), V(b + t, h, z), V(b - t, h, z), c);
            }

            public void Build()
            {
                // The owner's slabs stop at the inner face of the ground-floor wall.
                // In the distant mesh the wall planes themselves extend to -1.
                if (!far) foreach (int r in Signs)
                {
                    using (k.In(V(0, 0, r * d), r == 1 ? 0 : 180)) Face(-w, w, -1, .2f, 0, foot);
                    using (k.In(V(r * w, 0, 0), 90 * r)) Face(-d, d, -1, .2f, 0, foot);
                }
                if (open)
                    k.Quad(V(s.DoorX - .6f, .2f, d - .2f), V(s.DoorX - .6f, .2f, d),
                           V(s.DoorX + .6f, .2f, d), V(s.DoorX + .6f, .2f, d - .2f), StonePale);
                if (!open) k.Solid(0, (e - 1) * .5f, 0, 2 * w, e + 1, 2 * d);
                if (far) k.Solid(s.DoorX, 0, d + .3f, 1.62f, .2f, .7f);
                else k.Step(s.DoorX, d, 1.62f);
                if (!far && farm) Woodpile();
                else if (!far && type == 'A' && Pick(6, 2) == 1)
                {
                    float x = (s.DoorX - hand * (w + .51f)) / 2;
                    k.Box(x, .397f, d + .288f, 1.78f, .106f, .394f, Oak);
                    foreach (int r in Signs)
                        k.Box(x + r * .709f, .161f, d + .288f, .153f, .392f, .309f, Wood);
                }
                else if (!far && Pick(6, 2) == 1 && (type == 'E' || type == 'F') && s.Storeys <= 3)
                {
                    using (k.In(V(s.DoorX + hand * 1.19f, 0, d + .269f)))
                        Jar(.574f, .202f, type == 'E' ? Brick : Clay);
                }
                else if (!far && Pick(6, 2) == 1 && "CEFG".IndexOf(type) < 0)
                    using (k.In(V(s.DoorX - hand * 1.14f, 0, d + .267f)))
                    {
                        Jar(.82f, .224f, Clay);
                        if (type != 'D') using (k.In(V(-hand * .427f, 0, 0))) Jar(.59f, .184f, Brick);
                    }
                for (int n = 0; n < s.Storeys; n++)
                {
                    ground = n == 0;
                    simple = s.Storeys >= 4 && n >= 2;
                    float y = .2f + H * n, jet = Jetty(type, n);
                    using (k.In(V(0, y, d + jet))) Elevation(n, true);
                    using (k.In(V(0, y, -d), 180)) Elevation(n, false);
                    foreach (int r in Signs)
                        using (k.In(V(r * w, y, jet / 2), 90 * r)) Return(n, r, jet);
                    // Bridge from Hz - .2 (the slab edge) to this wall's inner face.
                    if (jet > 0)
                    {
                        float a = d + Jetty(type, n - 1), b = d + jet;
                        float q = w - .2f;
                        if (open) k.Quad(V(-q, y - .004f, d - .26f), V(-q, y, b - .2f), V(q, y, b - .2f), V(q, y - .004f, d - .26f), Plank);
                        if (open && a > d)
                            k.Quad(V(-w, y - .16f, a - .2f), V(-w, y - .15f, d - .27f), V(w, y - .15f, d - .27f), V(w, y - .16f, a - .2f), Wood);
                        if (b <= a) continue;
                        k.Quad(V(-w, y - .16f, b), V(-w, y - .15f, a - .27f), V(w, y - .15f, a - .27f), V(w, y - .16f, b), Wood);
                        foreach (int r in Signs)
                            using (k.In(V(r * w, y, (a + b) / 2), 90 * r))
                                Face((a - b) / 2, (b - a) / 2, -.16f, 0, 0, frame);
                    }
                }
                if (open)
                {
                    k.Quad(V(-w, e, d + j), V(-w, e, -d), V(w, e, -d), V(w, e, d + j), Oak);
                    float span = 2 * d + j - .4f;
                    int beams = RoundToInt(span / 2.1f);
                    for (int i = 0; i < beams; i++)
                    {
                        float z = .2f - d + (i + .5f) * span / beams;
                        // Expose only the two cheeks and soffit of each beam.
                        Face(-w + .2f, w - .2f, e - .175f, e, z + .09f, frame);
                        Face(w - .2f, -w + .2f, e - .175f, e, z - .09f, frame);
                        float y = e - .175f;
                        k.Quad(V(-w + .2f, y, z + .09f), V(-w + .2f, y, z - .09f),
                               V(w - .2f, y, z - .09f), V(w - .2f, y, z + .09f), frame);
                    }
                }
                simple = false;
                Roofline();
            }

            readonly List<Gap> gaps = new List<Gap>();
            void Fill(float span, int colour, float height = H)
            {
                if (open)
                    using (k.In(V(0, 0, -.1f))) k.Side(span, height, .2f, colour, gaps.ToArray());
                else Face(-span / 2, span / 2, far && ground ? -1.2f : 0, H, 0, colour);
                gaps.Clear();
            }

            void Return(int n, int r, float jet)
            {
                float b = d + jet / 2;
                bool exposed = r < 0 ? left : right;
                if (exposed)
                {
                    bool litSide = r != s.Side && n < 2;
                    if (litSide)
                        Lights(r * (d * .63f + jet / 2), 1, farm ? .59f : .68f, 1, 1.05f, false, false);
                    if (!far)
                    {
                        if (farm && !litSide && n == s.Storeys - 1 && type != 'b')
                            foreach (int side in Signs)
                                Slant((b - .19f) * side, .65f, (b - 1.21f) * side, H - .113f, .216f, .045f, frame);
                        if (n == 0) Board(-b, b, -.28f, .61f, .045f, foot, true);
                        for (int i = 0; i <= 4; i++)
                        {
                            float x = (b - .14f) * (i - 2) / 2;
                            if (litSide && (i - 2) == r) x = r * b * (farm ? .18f : .35f);
                            if (farm && (i == 1 || i == 3) && !litSide) continue;
                            if (farm && i == 2 && litSide) continue;
                            Board(x - .1f, x + .1f, n == 0 ? .61f : 0, H, .07f, frame);
                        }
                        Board(-b, b, H - .17f, H, .1f, frame);
                    }
                }
                if (!exposed && n >= 1 && !far)
                {
                    // Flush inlay. Applied battens would enter the adjoining bedroom.
                    // Keep the inner face and solid in open houses, with the same outside field in both views.
                    float half = open ? b - .2f : b;
                    if (open)
                    {
                        using (k.In(V(0, 0, -.11f))) k.Side(2 * half, H - .17f, .18f, wall);
                        using (k.In(V(0, H - .17f, -.11f))) k.Side(2 * half, .17f, .18f, frame);
                    }
                    Face(-half, half, H - .17f, H, 0, frame);
                    float start = -half;
                    for (int i = -2; i <= 2; i++)
                    {
                        float x = (b - .14f) * i / 2;
                        float a = Max(-half, x - .1f), end = Min(half, x + .1f);
                        if (a > start) Face(start, a, 0, H - .17f, 0, wall);
                        if (end > a) Face(a, end, 0, H - .17f, 0, frame);
                        start = end;
                    }
                    if (start < half) Face(start, half, 0, H - .17f, 0, wall);
                }
                else Fill(2 * b - (open ? .4f : 0), wall);
            }

            void Elevation(int n, bool front)
            {
                bool entry = front && n == 0;
                float x = s.DoorX;
                if (entry)
                {
                    gaps.Add(new Gap(x, 0, 2.2f, 1.2f));
                    Entrance(x);
                    if (farm) CountryFront(n); else Shop(x);
                }
                else if (front && simple)
                {
                    // Leave wider wall panels on later additions. Keep the bay
                    // axes lined up below a smaller pair of lights at the eaves.
                    bool uppermost = n == s.Storeys - 1;
                    float centre = hand * (Pick(48, 3) - 1) * .22f;
                    float sill = uppermost ? 1.08f : .91f;
                    foreach (int r in Signs)
                    {
                        float u = r * w * .49f + centre / 2;
                        Lights(u, 1, uppermost ? .796f : 1.04f, sill, uppermost ? 1.04f : 1.36f, true, false);
                        if (far || type == 'H') continue;
                        if (uppermost)
                            Slant(r * (w - .16f), .09f, r * (w - .97f), H - .16f, .19f, .04f, frame);
                        else if (n == 2)
                        {
                            Slant(u - .5f, .04f, u + .5f, sill - .135f, .178f, .046f, frame);
                            Slant(u + .5f, .04f, u - .5f, sill - .135f, .178f, .046f, frame);
                        }
                    }
                    if (!far && type != 'H') Face(centre - .094f, centre + .094f, 0, H, .058f, frame);
                }
                else if (front && farm) CountryFront(n);
                else if (front && type != 'B') Upper(n);
                else if (front)
                {
                    int bayPlan = Pick(52 + n, 3);
                    float shift = (Pick(9 + n, 3)) * .083f;
                    if (bayPlan == 0)
                    {
                        foreach (int r in Signs)
                            Lights(r * (w * .49f + shift), 1, 1, 1.01f, 1.32f, true, true);
                        if (!far)
                        {
                            Board(-.13f, .13f, 0, H, .078f, frame);
                            foreach (int r in Signs)
                                Slant(r * (w - .17f), .11f, r * (w - .95f), 2.695f, .166f, .052f, frame);
                        }
                    }
                    else
                    {
                        float direction = bayPlan == 2 ? -hand : hand;
                        Lights(direction * (w * .57f - shift), 1, .94f, 1.01f, 1.32f, true, true);
                        Lights(-direction * (w * .42f - shift), 2, .92f, 1.01f, 1.32f, true, true);
                        float post = direction * w * .15f;
                        if (!far) Board(post - .12f, post + .12f, 0, H, .078f, frame);
                    }
                }
                else
                {
                    float spacing = .42f + Pick(80 + n, 4) * .048f;
                    bool single = simple || farm && w < 3.5f && Pick(61 + n, 3) == 0;
                    if (single)
                        Lights((n % 2 == 0 ? -hand : hand) * w * .26f, 1, .93f, .95f, 1.21f, false, false);
                    else
                    {
                        foreach (int sign in Signs)
                            Lights(sign * w * spacing, 1, .76f + Pick(40 + n, 3) * .075f, .95f, 1.17f, false, false);
                        if (!far) Board(-.1f, .1f, 0, H, .07f, frame);
                    }
                }

                if (n == 0)
                {
                    if (entry)
                    {
                        Board(-w, x - .71f, -.23f, .61f, .044f, foot, true);
                        Board(x + .71f, w, -.23f, .61f, .044f, foot, true);
                    }
                    else if (!far) Board(-w, w, -.23f, .61f, .044f, foot);
                }
                if ((type != 'H' || !front) && (!far || front && n < 2 && !smallRow)) foreach (int sign in Signs)
                {
                    float a = sign * (w - .13f);
                    Board(a - .12f, a + .12f, n == 0 ? .61f : 0, H, .08f, frame);
                }
                float next = front && n + 1 < s.Storeys ? Jetty(type, n + 1) - Jetty(type, n) : 0;
                if (next > 0)
                {
                    Board(-w, w, H - .18f, H + .08f, next + .106f, frame, true, next - .04f);
                    Face(-w, w, H - .16f, H, next, frame);
                    if (!far) Brackets(next, n);
                }
                else if (!far || front) Board(-w, w, H - .21f, H, .113f, type == 'H' && front ? StoneLight : frame);
                if (open && next > 0)
                {
                    foreach (int r in Signs)
                        using (k.In(V(r * w, H, -.1f), 90 * r)) Face(-.1f, .1f, -.16f, 0, 0, frame);
                }
                Fill(w * 2, type == 'E' && n == 0 ? StoneLight : wall, next > 0 ? H - .16f : H);
            }

            void CountryFront(int n)
            {
                if (n == 0)
                {
                    float x = s.DoorX;
                    float space = w + Abs(x) - 1.61f;
                    int count = space > 2.04f && (type == 'a' || type == 'i' || type != 'g' && Pick(42, 3) != 0) ? 2 : 1;
                    float mid = (x - hand * (w + .53f)) * .5f;
                    Lights(mid, count, .66f, .99f, 1.008f, true, false);
                    if (w - Abs(x) > 2.81f) Lights((x + hand * (w + .54f)) * .5f, type == 'i' && w - Abs(x) > 3.66f ? 2 : 1, .65f, 1.03f, .91f, true, false);
                    if (!far && (type == 'b' || type == 'f'))
                    {
                        foreach (int r in Signs)
                            for (int i = 0; i < 5; i++)
                            {
                                float width = i % 2 == 0 ? .47f : .34f;
                                float a = r < 0 ? -w : w - width;
                                Board(a, a + width, .62f + .437f * i, 1.027f + .437f * i, .118f, StoneLight, true);
                            }
                    }
                    if (!far && type == 'g')
                    {
                        k.Box(mid, .453f, .284f, 1.75f, .124f, .414f, Wood);
                        foreach (int r in Signs) k.Box(mid + r * .69f, .183f, .28f, .13f, .451f, .32f, Oak);
                    }
                    if (!far && type == 'i') foreach (int r in Signs)
                    {
                        float u = x + r * 1.063f;
                        Board(u - .092f, u + .092f, .59f, H, .159f, frame);
                        Slant(u, 1.96f, u + r * .81f, H - .15f, .16f, .056f, frame);
                    }
                    if (!far)
                    {
                        float a = x - .942f, b = x + .942f;
                        Board(a, b, 2.416f, 2.575f, .476f, Wood, true);
                        foreach (int r in Signs)
                        {
                            float u = x + r * .681f;
                            k.Beam(V(u, 2.08f, .087f), V(u, 2.465f, .421f), .118f, frame);
                        }
                    }
                }
                else
                {
                    foreach (int r in Signs)
                    {
                        int count = type == 'i' || w > 3.5f && r == hand && Pick(20 + n, 2) == 1 ? 2 : 1;
                        Lights(r * w * .499f, count, .741f, .89f, 1.137f, true, false);
                    }
                    if (!far)
                    {
                        Board(-.098f, .098f, 0, H, .074f, frame);
                        if (type != 'b') foreach (int r in Signs)
                            Slant(r * (w - .2f), 0, r * (w - 1), .83f, .202f, .045f, frame);
                    }
                }
            }

            // Split firewood under the dry, blind end of the eaves.
            void Woodpile()
            {
                using (k.In(V(s.Side * w, 0, -d * .25f), s.Side * 90))
                {
                    foreach (int r in Signs)
                        k.Box(r * .913f, .433f, .295f, .11f, 1.01f, .174f, frame);
                    k.Box(0, .065f, .254f, 1.84f, .175f, .459f, Wood);
                    for (int row = 0; row < 3; row++)
                    {
                        int count = 6 - row;
                        for (int i = 0; i < count; i++)
                        {
                            float x = (i - (count - 1) * .5f) * .28f;
                            float y = .262f + row * .237f;
                            float depth = .45f - .026f * Pick(100 + row * 7 + i, 4);
                            Vector3 Point(int q, float z) => V(x + .145f * Cos(PI * q / 3), y + .145f * Sin(PI * q / 3), z);
                            for (int q = 0; q < 6; q++)
                            {
                                var a = Point(q, depth); var b = Point(q + 1, depth);
                                k.Tri(a, b, V(x, y, depth), (i + row) % 3 == 0 ? Plank : Kit.Light);
                                k.Quad(Point(q, .032f), Point(q + 1, .032f), b, a, (i + row) % 2 == 0 ? Bark : Brown);
                            }
                        }
                    }
                }
            }

            void YardDoors(float mid, float space)
            {
                bool smith = type == 'E';
                float half = Min(space, smith ? 3.45f : 3.92f) / 2;
                float high = smith ? 1.79f : 2.49f;
                if (smith) Lights(mid, 1, 1.23f, 1.99f, .445f, true, false);
                if (open)
                    using (k.In(V(mid, 0, -.2f), 180))
                    {
                        Board(-half, half, 0, high, .044f, Wood, true);
                        Face(-.027f, .027f, 0, high, .065f, frame);
                        foreach (int r in Signs)
                        {
                            Slant(.082f * r, .14f, (half - .091f) * r, high - .18f, .159f, .087f, Brown);
                            Board(-half, half, r < 0 ? .132f : high - .288f, r < 0 ? .28f : high - .14f, .114f, frame, true, .039f);
                        }
                    }
                using (k.In(V(mid, 0, 0)))
                {
                    Board(-half, half, -.21f, high, .073f, frame, true);
                    if (far) return;
                    Board(-half - .14f, half + .14f, high, high + .162f, .19f, frame, true);
                    foreach (int r in Signs)
                    {
                        float x = r * (half + .065f);
                        Board(x - .095f, x + .095f, -.21f, high, .153f, smith ? StoneLight : frame);
                        float width = half - .046f, centre = r * half / 2;
                        Board(centre - width / 2, centre + width / 2, -.21f, high - .037f, .104f, smith ? Brown : Oak, true, .07f);
                        for (int t = 1; t <= 3; t++)
                        {
                            float p = half * t * r * .25f;
                            Face(p - .016f, p + .016f, -.21f, high - .037f, .126f, Wood);
                        }
                        Slant((half - .11f) * r, .26f, .09f * r, high - .335f, .164f, .15f, smith ? Wood : Brown);
                        foreach (float h in new[] { .16f, high - .36f })
                        {
                            float u = r * half * .586f;
                            Board(u - half * .43f, u + half * .43f, h, h + .138f, .178f, Iron, true, .104f);
                            Face(u - .036f, u + .036f, h + .037f, h + .109f, .203f, Silver);
                        }
                        k.Box(r * .164f, 1, .172f, .101f, .214f, .112f, Steel);
                    }
                }
            }

            void Steps(float rise)
            {
                int count = 3 + Pick(31, 3);
                float unit = w / (count + .5f);
                for (int i = -count; i <= count; i++)
                {
                    float a = (i - .5f) * unit, b = a + unit;
                    float h = rise * (1 - Max(0, Abs(i) - .5f) * unit / w) + .42f;
                    if (far)
                    {
                        Face(a, b, 0, h, 0, wall);
                        Face(b, a, 0, h, 0, wall);
                        continue;
                    }
                    float back = -.142f, front = .204f;
                    Face(a, b, 0, h, front, wall);
                    Face(b, a, 0, h, back, wall);
                    k.Quad(V(a, h, front), V(b, h, front), V(b, h, back), V(a, h, back), StonePale);
                    foreach (int r in Signs)
                    {
                        float x = r < 0 ? a : b;
                        float low = i * r < 0 ? h : Max(0, h - rise * unit / w * (i == 0 ? .5f : 1));
                        if (Abs(i) == count && i * r > 0) low = 0;
                        float p = r < 0 ? back : front, q = r < 0 ? front : back;
                        if (low < h) k.Quad(V(x, low, p), V(x, low, q), V(x, h, q), V(x, h, p), wall);
                    }
                    if (!far)
                    {
                        Board(a, b, h - .127f, h + .047f, .26f, StoneLight, true, -.172f);
                    }
                }
                if (far) return;
                Board(-w, w, -.15f, .12f, .272f, StoneLight, true);
                foreach (int r in Signs)
                {
                    float x = r * 1.005f;
                    Board(x - .432f, x + .432f, .58f, 2.19f, .27f, StoneLight, true, .2f);
                    Board(x - .328f, x + .328f, .703f, 2.055f, .301f, Wood, true, .265f);
                    Board(x - .52f, x + .52f, .523f, .695f, .365f, StonePale, true, .2f);
                    foreach (float y in new[] { .95f, 1.75f })
                        Face(x - .328f, x + .328f, y, y + .113f, .323f, Iron);
                }
                using (k.In(V(0, 3.055f, .219f)))
                {
                    k.Tube(0, 0, .05f, .614f, .103f, StoneLight, 10, -1, Quaternion.Euler(90, 0, 0));
                    k.Tube(0, 0, .138f, .489f, .126f, frame, 10, -1, Quaternion.Euler(90, 0, 0));
                    foreach (int r in Signs)
                        Board(.155f * r - .044f, .155f * r + .044f, -.44f, .44f, .25f, StonePale, true, .18f);
                }
            }

            void Shop(float x)
            {
                // Pick the wider bay for the trade, whatever the handed plan.
                float space = w + Abs(x) - 1.55f;
                float mid = (x - hand * (w + .51f)) / 2;
                int count = space >= 2.76f && Pick(8, 3) != 0 ? 3 : 2;
                if (type == 'E' || type == 'F') YardDoors(mid, space);
                else if (type == 'C')
                {
                    float size = Min(2.2f + Pick(8, 3) * .2f, space);
                    Lights(mid, 1, size, .85f, 1.35f, true, false);
                    if (!far)
                    {
                        Board(mid - size / 2 - .165f, mid + size / 2 + .165f, .69f, .843f, .49f, Oak, true);
                        foreach (int q in Signs)
                        {
                            float a = mid + q * .37f;
                            k.Tube(a, .925f, .296f, .163f, .164f, Straw, 8, .104f);
                        }
                        k.Box(mid, 2.349f, .29f, size + .42f, .098f, .68f, Rust, Quaternion.Euler(13, 0, 0));
                        foreach (int r in Signs)
                        {
                            float u = mid + r * (size / 2 + .09f);
                            k.Beam(V(u, .38f, .03f), V(u, .749f, .41f), .105f, frame);
                            k.Beam(V(u, 1.97f, .04f), V(u, 2.28f, .54f), .076f, frame);
                        }
                    }
                }
                else
                {
                    if (type == 'A')
                    {
                        count = 2;
                        if (!far)
                        {
                            Board(mid - 1.08f, mid + 1.08f, .048f, .54f, .077f, Wood, true);
                            for (int q = -2; q <= 2; q++)
                                Face(mid + q * .374f - .014f, mid + q * .374f + .014f, .05f, .539f, .10f, Brown);
                        }
                    }
                    if (type == 'G' && !far)
                    {
                        Board(mid - 1.21f, mid + 1.21f, .62f, .77f, .459f, Wood, true);
                        Board(mid - 1.21f, mid + 1.21f, 2.25f, 2.39f, .43f, Green, true);
                        for (int i = -1; i <= 1; i++)
                        {
                            float u = mid + i * .43f;
                            k.Tube(u, .899f, .232f, .108f, .275f, i == 0 ? Teal : Green, 6, .085f);
                            k.Tube(u, 1.07f, .232f, .069f, .097f, Oak, 5);
                        }
                    }
                    if (type == 'H') count = 2;
                    if (type == 'D' || type == 'G') count = space > 2.16f ? 2 : 1;
                    float width = type == 'A' ? .65f : type == 'B' ? .8f : .85f;
                    Lights(mid, count, Min(width, (space - .26f * (count - 1)) / count), type == 'A' ? .85f : .8f,
                           type == 'A' ? 1 : type == 'H' ? 1.45f : type == 'D' ? 1.4f : 1.3f, true, false);
                }
                float rest = w - Abs(x) - 1.56f;
                if (rest > .74f && (type != 'B' || count == 2 && rest > 1.35f))
                {
                    int c = rest > 2.03f ? 2 : 1;
                    Lights((x + hand * (w + .51f)) / 2, c, Min(.84f, (rest - .26f * (c - 1)) / c), .91f, 1.17f, true, false);
                }
            }

            void Upper(int n)
            {
                int variant = Pick(18 + n, 3);
                bool framed = type == 'G' || type == 'D';
                float centre = variant == 0 ? hand * .255f : 0;
                foreach (int r in Signs)
                {
                    int count = (r == hand && (type == 'A' || variant == 2)) ? 1 : 2;
                    if (type == 'F' && (variant != 2 || r != hand)) count = 3;
                    float size = type == 'A' ? .73f : type == 'C' ? .75f : type == 'F' ? .70f : type == 'H' ? .75f : .86f;
                    float x = r * w * .509f + centre / 2;
                    if (type == 'E') x = r * w * .445f;
                    if (type == 'G' && n == 1 && r == -s.Side && !far)
                    {
                        float half = (count * (size + .26f) - .26f) * .5f;
                        float a = x - (half + .19f), b = x + (half + .19f);
                        Board(a, b, .665f, .79f, .443f, frame, true);
                        Board(a, b, 2.265f, 2.38f, .443f, Green, true);
                        foreach (int sign in Signs)
                        {
                            float u = x + sign * half;
                            using (k.In(V(u, 0, .153f), 90 * sign))
                            {
                                Board(-.153f, .153f, .79f, 2.27f, .077f, frame, true);
                                Face(-.153f, .153f, 2.27f, .79f, 0, frame);
                            }
                            k.Beam(V(u, .18f, 0), V(u, .71f, .36f), .141f, frame);
                        }

                    }
                    Lights(x, count, size, framed ? .94f : type == 'H' ? .80f : .91f, type == 'D' ? 1.39f : type == 'H' ? 1.45f : 1.16f, true, framed, type == 'G' && n == 1 && r == -s.Side && !far);
                }
                if (far || type == 'H') return;
                if (type == 'E') foreach (int r in Signs)
                    Slant(r * (w - .19f), .077f, r * (w - 1.22f), H - .177f, .213f, .043f, frame);
                Board(centre - .115f, centre + .115f, 0, H, .083f, frame);
                if (variant != 1 && type != 'E')
                    foreach (int r in Signs)
                    {
                        float x = r * (w - .59f);
                        Board(x - .081f, x + .081f, 0, H, .061f, frame);
                    }
            }

            void Lights(float x, int count, float width, float sill, float height, bool main, bool cross, bool bay = false)
            {
                float pitch = width + .26f, half = (pitch * count - .26f) / 2;
                float a = x - half, b = x + half, top = sill + height;
                if (bay)
                {
                    gaps.Add(new Gap(x, sill, top, half * 2));
                    k.Box(x, sill - .068f, .16f, half * 2, .136f, .32f, Wood);
                    k.Box(x, top + .066f, .16f, half * 2, .132f, .32f, Wood);
                    if (count == 2) k.Box(x, sill + height * .5f, .287f, .26f, height, .074f, frame);
                }
                using (k.In(V(0, 0, bay ? .298f : 0)))
                {
                    for (int i = 0; i < count; i++)
                    {
                        float u = a + i * pitch, v = u + width, m = (u + v) / 2;
                        if (!bay) gaps.Add(new Gap(m, sill, top, width));
                        Face(u, v, sill, top, .027f, Glass);
                        if (far) continue;
                        Board(u - .098f, u, sill, top, .076f, frame);
                        Board(v, v + .098f, sill, top, .076f, frame);
                        float y = sill + height * .55f;
                        if (open)
                        {
                            Board(m - .03f, m + .03f, sill, top, .053f, frame, false, -.015f);
                            Board(u, v, y - .03f, y + .03f, .074f, frame, false, .01f);
                            Face(m + .03f, m - .03f, sill, top, -.015f, frame);
                            Face(v, u, y - .03f, y + .03f, .01f, frame);
                        }
                        else
                        {
                            Face(m - .03f, m + .03f, sill, top, .053f, frame);
                            Face(u, v, y - .03f, y + .03f, .074f, frame);
                        }
                        if (cross && !bay)
                        {
                            Board(u - .1f, u + .02f, .06f, sill - .07f, .067f, frame);
                            Board(v - .02f, v + .1f, .06f, sill - .07f, .067f, frame);
                            if (type == 'D')
                            {
                                foreach (int r in Signs)
                                {
                                    Slant(m, .05f, m + r * width / 2, sill * .46f, .15f, .042f, frame);
                                    Slant(m + r * width / 2, sill * .46f, m, sill - .09f, .15f, .042f, frame);
                                }
                            }
                            else if (type == 'G')
                            {
                                Slant(m, .05f, v, sill - .09f, .15f, .042f, frame);
                                Slant(m, .05f, u, sill - .09f, .15f, .042f, frame);
                            }
                            else
                            {
                                Slant(u, .05f, v, sill - .09f, .19f, .042f, frame);
                                if (Pick(12, 3) != 2) Slant(v, .05f, u, sill - .09f, .19f, .042f, frame);
                            }
                        }
                    }
                    if (far) return;
                    if ((!main || farm || type == 'A' && sill > .9f) && count == 1 && !simple)
                    {
                        foreach (int r in Signs)
                        {
                            float u = x + r * (half + .303f);
                            Board(u - .161f, u + .161f, sill, top, .062f, shutter, true);
                            foreach (float h in new[] { sill + .15f, top - .22f })
                                Face(u - .16f, u + .16f, h, h + .073f, .084f, frame);
                        }
                    }
                    if (open && simple)
                    {
                        foreach (int r in Signs)
                        {
                            float u = x + r * (half + .083f);
                            Face(u + .08f, u - .08f, sill, top, -.223f, shutter);
                        }
                    }
                    if (open && !simple)
                    {
                        using (k.In(V(x, 0, bay ? -.498f : -.2f), 180))
                        {
                            Board(-half - .077f, half + .077f, sill - .083f, sill, .082f, Wood, true);
                            Face(-half - .077f, half + .077f, top, top + .096f, .024f, frame);
                            foreach (int r in Signs)
                            {
                                float u = r * (half + .048f);
                                Face(u - .049f, u + .049f, sill, top, .022f, frame);
                                if (main && !farm && (count > 1 || type != 'A'))
                                {
                                    // Folding leaves stowed against the inner jambs.
                                    float fold = u + r * .103f;
                                    Face(fold - .059f, fold + .059f, sill, top, .044f, shutter);
                                }
                            }
                        }
                    }
                    Board(a - .16f, b + .16f, sill - .15f, sill, .145f, frame, true);
                    Board(a - .14f, b + .14f, top, top + .15f, .118f, frame, true);
                }
            }

            void Entrance(float x)
            {
                if (!open) Face(x - .6f, x + .6f, 0, 2.2f, .026f, door);
                if (far) return;
                foreach (int r in Signs)
                {
                    float u = x + r * .68f;
                    Board(u - .08f, u + .08f, 0, 2.2f, .109f, frame);
                }
                Board(x - .85f, x + .85f, 2.2f, 2.37f, .156f, frame, true);
                if (open)
                    using (k.In(V(x, 0, -.2f), 180))
                    {
                        Board(-.755f, .755f, 2.2f, 2.339f, .092f, frame, true);
                        foreach (int r in Signs) Board(r * .655f - .055f, r * .655f + .055f, 0, 2.2f, .064f, Wood);
                    }
                if (!open)
                {
                    for (int i = -1; i <= 1; i++) Face(x + i * .30f - .009f, x + i * .30f + .009f, 0, 2.2f, .048f, Dark);
                    if (type == 'C') Board(x - .6f, x + .6f, 1.12f, 1.219f, .086f, Wood, true);
                    float latch = x - hand * .44f;
                    Board(latch - .093f, latch + .093f, .94f, 1.15f, .109f, Gold, true, .02f);
                    if (type != 'B')
                        for (int i = 0; i <= Pick(26, 3); i++)
                        {
                            float a = x + hand * (.43f - i * .143f);
                            Face(a - .035f, a + .035f, .287f, .357f, .072f, trim);
                        }
                }
                if ("AB".IndexOf(type) >= 0) Shuttle(x);
                if (type == 'G' && !open)
                {
                    Board(x - .48f, x + .48f, 1.19f, 2.11f, .082f, frame, true);
                    k.Glow = true;
                    Face(x - .405f, x + .405f, 1.26f, 2.04f, .103f, Glass);
                    k.Glow = false;
                    Face(x - .037f, x + .037f, 1.26f, 2.04f, .127f, frame);
                }
                if (type == 'D')
                {
                    if (!open) Face(x - .021f, x + .021f, 0, 2.2f, .069f, frame);
                    foreach (int r in Signs)
                    {
                        float u = x + r * .787f;
                        Board(u - .153f, u + .153f, 0, 2.18f, .165f, StonePale, true);
                        Board(u - .178f, u + .178f, 1.98f, 2.18f, .203f, StoneLight, true);
                        for (int i = 0; i < 3; i++)
                        {
                            float t = i * PI / 6, f = t + PI / 6;
                            Vector3 P(float angle, float radius) => V(x + radius * Sin(angle), 2.15f + .56f * radius * Cos(angle), .19f);
                            var v = P(t, .644f); var u1 = P(t, .94f); var v1 = P(f, .644f); var u2 = P(f, .94f);
                            if (r < 0) { v.x = 2 * x - v.x; v1.x = 2 * x - v1.x; u1.x = 2 * x - u1.x; u2.x = 2 * x - u2.x; }
                            if (r > 0) k.Quad(v, v1, u2, u1, StonePale); else k.Quad(v, u1, u2, v1, StonePale);
                        }
                    }
                    Board(x - .107f, x + .107f, 2.47f, 2.728f, .22f, StoneLight, true);
                    Face(x - .635f, x + .635f, 2.373f, 2.522f, .081f, frame);
                }
                if (Pick(7, 3) != 0 && !farm && type != 'H')
                {
                    bool lowEaves = s.Storeys == 1 && "ACEF".IndexOf(type) >= 0;
                    float z = lowEaves ? .42f : Jetty(type, Min(1, s.Storeys - 1));
                    float pole = x + hand * .93f;
                    k.Box(pole, 2.81f, (z + .665f) / 2, .083f, .082f, z + .705f, Iron);
                    foreach (float q in new[] { z + .25f, z + .46f })
                        k.Box(pole, 2.694f, q, .042f, .205f, .042f, Iron);
                    using (k.In(V(pole, 2.46f, z + .37f), 90))
                    {
                        k.Box(0, 0, 0, .54f, .32f, .079f, type == 'G' ? Green : type == 'C' ? Brown : type == 'E' ? Soot : type == 'F' ? Navy : Red);
                        foreach (int sign in Signs)
                            using (k.In(V(0, 0, .04f * sign), sign == 1 ? 0 : 180))
                            {
                                if (type == 'E')
                                {
                                    Face(-.167f, .167f, .027f, .111f, .023f, Silver);
                                    Slant(-.093f, -.132f, .053f, .04f, .058f, .047f, Oak);
                                    continue;
                                }
                                if (type == 'F')
                                {
                                    foreach (int r in Signs)
                                    {
                                        Slant(.095f * r, -.117f, .123f * r, .114f, .066f, .023f, Gold);
                                        Slant(.002f * r, -.14f, .095f * r, -.087f, .06f, .023f, Gold);
                                    }
                                    continue;
                                }
                                if (type == 'G')
                                {
                                    Slant(-.11f, -.13f, .097f, .112f, .034f, .024f, Gold);
                                    k.Tri(V(-.056f, -.044f, .044f), V(-.045f, .082f, .044f), V(-.156f, .077f, .044f), Cream);
                                    k.Tri(V(.017f, .011f, .044f), V(.131f, -.045f, .044f), V(.186f, .031f, .044f), Cream);
                                    continue;
                                }
                                if (type == 'C')
                                {
                                    Face(-.198f, .198f, -.084f, .019f, .022f, Straw);
                                    k.Quad(V(-.198f, .019f, .022f), V(.198f, .019f, .022f), V(.114f, .1f, .022f), V(-.114f, .1f, .022f), Straw);
                                    foreach (int r in Signs) Slant(r * .065f - .017f, .003f, r * .065f + .022f, .10f, .024f, .044f, Wood);
                                    continue;
                                }
                                Face(-.224f, .224f, -.023f, .023f, .022f, Oak);
                                Face(-.124f, .124f, -.097f, .097f, .042f, Cream);
                            }
                    }
                }
            }

            void Shuttle(float x)
            {
                using (k.In(V(x, 2.565f, 0)))
                {
                    Vector3[] p = { V(-.79f,0,0),V(-.45f,-.154f,0),V(.45f,-.154f,0),
                        V(.79f,0,0),V(.45f,.154f,0),V(-.45f,.154f,0) };
                    var t = V(0, 0, .075f);
                    for (int i = 0; i < 6; i++)
                    {
                        var a = p[i]; var b = p[(i + 1) % 6];
                        k.Quad(a, b, b + t, a + t, Rust);
                        k.Tri(t, a + t, b + t, Red);
                    }
                    Board(-.49f, .49f, -.041f, .041f, .126f, Oak, true, .07f);
                    Board(-.31f, .31f, -.103f, .103f, .14f, Timber, true, .07f);
                    Board(-.26f, .26f, -.078f, .078f, .178f, Cream, true, .13f);
                }
            }

            void Jar(float h, float radius, int c)
            {
                Vector3 Point(int i, float y, float r) => V(Sin(i * PI / 4) * radius * r, y * h, Cos(i * PI / 4) * radius * r);
                void Ring(float y, float r, float top, float end, int colour)
                {
                    for (int i = 0; i < 8; i++)
                        k.Quad(Point(i, y, r), Point(i + 1, y, r), Point(i + 1, top, end), Point(i, top, end), colour);
                }
                Ring(-.07f, .65f, .59f, 1, c);
                Ring(.59f, 1, .89f, .62f, c);
                Ring(.89f, .62f, .93f, .74f, Rust);
                Ring(.93f, .74f, 1, .74f, c);
                Ring(1, .74f, 1, .54f, c);
                for (int i = 0; i < 8; i++) k.Tri(Point(i, 1, .54f), Point(i + 1, 1, .54f), V(0, h * .82f, 0), Dark);
            }

            void Brackets(float jolt, int n)
            {
                int count = 3 + Pick(3, 3);
                float previous = -w - 1;
                for (int i = 0; i < count; i++)
                {
                    float x = (w - .23f) * (2f * i / (count - 1) - 1);
                    if (n == 0 && Abs(x - s.DoorX) < 1f)
                    {
                        x = s.DoorX - hand * 1.18f;
                        if (i > 1 && Abs(x - (w - .23f) * (2f * (i - 1) / (count - 1) - 1)) < .49f) continue;
                    }
                    if (x - previous < .44f) continue;
                    previous = x;
                    k.Box(x, H - .279f, jolt * .5f + .06f, .306f, .206f, jolt + .19f, frame);
                    bool clear = true;
                    foreach (var g in gaps)
                        if (Abs(g.X - x) < g.Wide / 2 + .27f) clear = false;
                    if (clear)
                        k.Beam(V(x, H - .85f, 0), V(x, H - .304f, jolt + .047f), .226f, frame, .18f);
                    else
                        k.Box(x, H - .426f, jolt * .36f, .206f, .095f, jolt * .82f, frame);
                }
            }

            void Roofline()
            {
                bool across = "ACEFabegih".IndexOf(type) >= 0;
                int pitch = type switch
                {
                    'A' => 42,
                    'C' => 43,
                    'E' => 44,
                    'F' => 41,
                    'D' => 52,
                    'G' => 48,
                    'H' => 48,
                    _ => 49
                };
                if (farm) pitch = thatch ? (type == 'g' ? 41 : 37) : type == 'f' ? 42 : type == 'b' ? 33 : 36;
                float slope = Tan((pitch + Pick(4, type == 'B' ? 5 : 4)) * Deg2Rad);
                float span = across ? d + j / 2 : w;
                float top = e + span * slope;
                float over = type == 'D' ? .35f : type == 'A' ? .35f : type == 'H' ? 0 : type == 'E' ? .30f : .43f;
                if (farm) over = thatch ? .78f : .557f;
                float front = across ? w + (right ? .32f : 0) : d + j + over;
                float back = across ? -w - (left ? .32f : 0) : -d - .32f;
                if (farm)
                {
                    if (across) { front = w + over; back = -w - over; }
                    else back = -d - over;
                }
                float hip = type == 'G' ? 1.57f : type == 'd' ? 1.38f : 0;
                using (k.In(V(0, e, across ? j / 2 : 0), across ? 90 : 0))
                {
                    float rise = span * slope;
                    foreach (int r in Signs)
                    {
                        float dr = across ? (r < 0 ? over : .36f) : ((r < 0 ? left : right) ? .34f : 0);
                        if (farm) dr = over;
                        float a = r * (span + dr);
                        float edge = rise - Abs(a) * slope;
                        var t = V(0, thatch ? .511f : .30f, 0);
                        var A = V(0, rise, back); var B = V(0, rise, front - hip);
                        var C = V(a, edge, front); var D = V(a, edge, back);
                        var cut = V(r * hip, rise - hip * slope, front);
                        if (r < 0) { (A, B) = (B, A); (C, D) = (D, C); }
                        k.Quad(A + t, B + t, C + t, D + t, roof);
                        k.Quad(A, D, C, B, frame);
                        if (hip > 0)
                        {
                            var peak = r > 0 ? B : A; var toe = r > 0 ? C : D;
                            if (r > 0) { k.Tri(peak + t, cut + t, toe + t, roof); k.Tri(peak, toe, cut, frame); }
                            else { k.Tri(peak + t, toe + t, cut + t, roof); k.Tri(peak, cut, toe, frame); }
                            if (r > 0) k.Quad(cut, C, C + t, cut + t, roof);
                            else k.Quad(D, cut, cut + t, D + t, roof);
                        }
                        if (r < 0 || hip == 0)
                            k.Quad(B, C, C + t, B + t, roof);
                        if (r > 0 || hip == 0) k.Quad(D, A, A + t, D + t, roof);
                        if (!thatch || far) k.Quad(C, D, D + t, C + t, thatch ? Oak : roof);
                        if (thatch && !far)
                        {
                            // The bound edge of the thatch kicks out beyond the rafters.
                            var p = V(Sign(a) * .154f, -.093f, 0);
                            var u = V(0, .299f, 0);
                            k.Quad(C, D, D + p, C + p, Wood);
                            k.Quad(C + p, D + p, D + p + u, C + p + u, Oak);
                            k.Quad(C + p + u, D + p + u, D + t, C + t, roof);
                            k.Quad(C, C + p, C + p + u, C + t, Oak);
                            k.Quad(D + p, D, D + t, D + p + u, Oak);
                            float m = (front + back) / 2;
                            if (r > 0) k.Box(0, rise + .48f, m, .489f, .259f, front - back + .077f, Oak, null, .64f);

                        }
                        float z = across ? r * w : r > 0 ? d + j : -d;
                        bool decorate = !across || (r > 0 ? right : left);
                        using (k.In(V(0, 0, z), r > 0 ? 0 : 180))
                        {
                            if (type == 'H' && r > 0) { Steps(rise); continue; }
                            float clip = r > 0 ? Max(0, hip - over) : 0;
                            int gable = type == 'B' && r > 0 ? roof : wall;
                            if (clip > 0)
                                k.Quad(V(-span, 0, 0), V(span, 0, 0), V(clip, rise - clip * slope, 0), V(-clip, rise - clip * slope, 0), gable);
                            else k.Tri(V(-span, 0, 0), V(span, 0, 0), V(0, rise, 0), gable);
                            if (!far && decorate)
                            {
                                foreach (int q in Signs)
                                    k.Beam(V(q * (span - .12f), 0, .068f), V(q * clip, rise - clip * slope - .12f, .068f), .14f, frame, .182f);
                                if (farm)
                                {
                                    if (rise > 1.82f) Hatch(.29f);
                                    if (rise - clip * slope > 1.72f) Board(-.09f, .09f, 1.37f, rise - clip * slope - .11f, .066f, frame);
                                }
                                else if (type == 'B') Hatch(.97f + Pick(5, 4) * .23f);
                                else Loft(span, rise, clip, slope, r > 0);
                            }
                        }
                    }
                    if (hip > 0)
                    {
                        var a = V(-hip, rise - hip * slope, front); var b = V(hip, a.y, front);
                        var c = V(0, rise, front - hip); var t = V(0, .3f, 0);
                        k.Tri(a + t, b + t, c + t, roof); k.Tri(a, c, b, frame);
                        k.Quad(a, b, b + t, a + t, roof);
                    }
                }
                if (across && !far)
                {
                    // Exposed rafter tails continue the rhythms of the posts under
                    // the low eaves, especially on houses with no projecting floor.
                    int count = 7 + Pick(49, 3);
                    for (int i = 0; i < count; i++)
                    {
                        float x = (w - .194f) * (2f * i / (count - 1) - 1);
                        if (s.Storeys == 1 && Abs(x - s.DoorX) < 1.19f) continue;
                        float run = over * .89f;
                        k.Beam(V(x, e - .07f, d + j - .037f), V(x, e - slope * run - .081f, d + j + run), .167f, frame, .132f);
                    }
                }
                if (across && (!farm || type == 'h' || type == 'e' || type == 'i'))
                {
                    int count = type == 'i' ? 1 : type == 'F' ? 1 + Pick(16, 2) : Pick(16, type == 'A' ? 2 : 3);
                    for (int i = 0; i < count; i++)
                        using (k.In(V(count == 1 ? hand * .65f : (i == 0 ? -1 : 1) * w * .46f, e + (thatch ? .22f : 0), d + j - .58f)))
                            Dormer(slope);
                }
                float cx = -s.Side * (w - .61f), cz = farm ? d - 1.28f : d * .1f;
                float high = across ? top - Abs(cz - j / 2) * slope + 1.34f : top - .36f;
                if (farm) high = e + (span - Abs(across ? cz : cx)) * slope + 1.77f;
                float size = type == 'E' ? 1 : type == 'C' ? .88f : .71f;
                if (far)
                {
                    // The base is inside the roof. Four sides and the chimney mouth.
                    float a = cx - size / 2, b = cx + size / 2, l = cz - size / 2, h = cz + size / 2;
                    Face(a, b, e, high, h, farm ? Stone : Brick);
                    Face(b, a, e, high, l, farm ? Stone : Brick);
                    foreach (int r in Signs)
                        using (k.In(V(cx + r * size / 2, 0, cz), 90 * r))
                            Face(-size / 2, size / 2, e, high, 0, farm ? Stone : Brick);
                    k.Quad(V(a, high, l), V(a, high, h), V(b, high, h), V(b, high, l), Dark);
                }
                else k.Box(cx, (e + high) / 2, cz, size, high - e, size, farm ? Stone : Brick);
                if (!far)
                {
                    k.Box(cx, high - .142f, cz, size + .08f, .134f, size + .08f, Dark);
                    k.Box(cx, high, cz, size + .16f, .204f, size + .16f, StonePale);
                }
            }

            void Dormer(float slope)
            {
                float baseY = .58f * slope + .3f, spring = baseY + 1.24f;
                if (far)
                {
                    // A single folded cap meets the cheeks and the main roof.
                    var peak = V(0, spring + .983f, 0);
                    foreach (int r in Signs)
                    {
                        var a = V(r * .69f, spring + .145f, 0);
                        var b = V(a.x, a.y, -1.385f / slope);
                        var c = V(a.x, baseY, 0);
                        var tip = V(0, peak.y, -2.223f / slope);
                        if (r > 0) { k.Tri(c, b, a, wall); k.Quad(peak, a, b, tip, roof); }
                        else { k.Tri(c, a, b, wall); k.Quad(peak, tip, b, a, roof); }
                    }
                    Face(-.69f, .69f, baseY, spring + .145f, 0, wall);
                    k.Tri(V(-.69f, spring + .145f, 0), V(.69f, spring + .145f, 0), peak, wall);
                    if (!smallRow) Face(-.305f, .305f, baseY + .19f, spring - .15f, .031f, Glass);
                    return;
                }
                Face(-.67f, .67f, baseY - .08f, spring, 0, wall);
                k.Tri(V(-.67f, spring, 0), V(.67f, spring, 0), V(0, spring + .81f, 0), wall);
                foreach (int r in Signs)
                {
                    var a = V(r * .67f, baseY - .09f, 0);
                    var b = V(a.x, spring, 0);
                    var c = V(a.x, spring, -1.32f / slope);
                    if (r > 0) k.Tri(a, c, b, wall); else k.Tri(a, b, c, wall);
                    var u = V(0, spring + .81f, .18f);
                    var v = V(r * .81f, spring - .17f, .18f);
                    var h = V(0, .173f, 0);
                    if (r < 0) (u, v) = (v, u);
                    var p = u + V(0, 0, -2.55f / slope); var q = v + V(0, 0, -2.55f / slope);
                    k.Quad(u + h, v + h, q + h, p + h, roof);
                    k.Quad(u, p, q, v, frame);
                    k.Quad(u, v, v + h, u + h, roof);
                    if (r > 0) k.Quad(v, q, q + h, v + h, roof);
                    else k.Quad(p, u, u + h, p + h, roof);
                }
                Face(-.305f, .305f, baseY + .19f, spring - .15f, .031f, Glass);
                foreach (int r in Signs)
                {
                    float x = r * .35f;
                    Board(x - .052f, x + .052f, baseY + .13f, spring - .1f, .083f, frame);
                }
                Board(-.45f, .45f, spring - .15f, spring - .037f, .12f, frame, true);
                Face(-.03f, .03f, baseY + .19f, spring - .15f, .062f, frame);
                Face(-.31f, .31f, baseY + .65f, baseY + .714f, .083f, frame);
            }

            void Loft(float span, float rise, float clip, float slope, bool front)
            {
                float y = Min(2.24f, rise - clip * slope - .14f);
                float run = span - y / slope;
                Board(-run, run, y - .172f, y, .097f, frame, true);
                foreach (int r in Signs)
                {
                    float x = r * Min(1.25f, run - .22f);
                    Board(x - .084f, x + .084f, 0, y, .07f, frame);
                    Slant(r * (span - .28f), 0, x, y - .16f, .218f, .043f, frame);
                }
                if (clip == 0) Board(-.093f, .093f, y, rise - .15f, .069f, frame);
                if (type == 'D' && front)
                {
                    Board(-.83f, .83f, .08f, 2.01f, .083f, frame, true);
                    Board(-.72f, .72f, .16f, 1.89f, .113f, Oak, true, .08f);
                    Face(-.026f, .026f, .16f, 1.89f, .141f, frame);
                    foreach (float h in new[] { .34f, 1.58f })
                        Face(-.72f, .72f, h, h + .108f, .141f, Iron);
                    k.Box(0, 2.25f, .184f, .19f, .21f, .51f, frame);
                    k.Beam(V(0, 2.83f, 0), V(0, 2.27f, .355f), .13f, frame);
                    k.Tube(0, 2.08f, .325f, .114f, .125f, Iron, 8, -1, Quaternion.Euler(0, 0, 90));
                    k.Box(0, 1.43f, .325f, .053f, 1.21f, .053f, Straw);
                }
                else Hatch(.47f + Pick(5, 3) * .14f);
            }

            void Hatch(float y)
            {
                Board(-.4f, .4f, y, y + 1, .069f, frame, true);
                Board(-.35f, .35f, y + .05f, y + .93f, .101f, Brown, true, .061f);
                Face(-.012f, .012f, y + .05f, y + .93f, .122f, frame);
                if (type == 'B' && Pick(54, 3) != 1)
                {
                    float r = Pick(54, 3) == 2 ? -1 : 1;
                    Slant(.289f * r, y + .073f, -.289f * r, y + .907f, .119f, .127f, frame);
                    Board(-.446f, .446f, y - .044f, y + .043f, .126f, frame, true);
                }
                Board(-.46f, .46f, y + .94f, y + 1.07f, .141f, frame, true);
                foreach (float h in new[] { y + .18f, y + .68f })
                    Board(-.5f, -.21f, h, h + .102f, .153f, frame, true);
            }
        }
    }
}

