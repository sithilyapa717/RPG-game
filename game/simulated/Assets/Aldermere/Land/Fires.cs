using UnityEngine;
using K = Aldermere.Town.Editing.Kit;

namespace Aldermere.Town.Editing
{
    /// <summary>
    /// Every fire in the game: the hearth at home, the smith's forge, torches, candles, campfires and beacons. They are all made of the same few pieces.
    /// A lick is one curved tongue of flame. A spark flies up and goes out. Smoke rises and thins. Coal glows and dims.
    /// The shape is fixed in the model and the material moves it (Fire.shader), so a hundred fires cost no more than a hundred chairs. If you change the movement there, change Moved here too: the tests use it.
    /// </summary>
    public static class Fires
    {
        static Material skin; public static Material Skin => skin != null ? skin : skin = Resources.Load<Material>("Fire");
        const float Lick = 0, Spark = 1, Smoke = 2, Coal = 3;
        // colours from the foot of a flame to its tip
        static readonly int[] tall = { K.Lit, K.Orange, K.Fire, K.Red }, low = { K.Orange, K.Lit, K.Lit, K.Orange }, lively = { K.Lit, K.Orange, K.Orange, K.Fire }, deep = { K.Orange, K.Fire, K.Fire, K.Red }, wick = { K.Orange, K.Lit, K.Flare, K.Lit };
        static readonly float[] level = { 0, .17f, .42f, .71f, 1 }, belly = { .36f, 1, .82f, .42f, 0 };
        static Vector3 V(float x, float y, float z) => new Vector3(x, y, z);
        /// Always the same number for the same place, so that a fire looks the same each time it is made.
        static float Any(int a, int b = 0) { uint h = (uint)(a * 374761393 + b * 668265263 + 1274126177); h = (h ^ h >> 13) * 1274126177; return (h ^ h >> 16) % 10007 / 10007f; }

        /// One tongue of flame, standing on y. Lean moves its tip sideways.
        static void Tongue(Kit k, float x, float y, float z, float wide, float high, int[] colour, int seed, float leanX = 0, float leanZ = 0, int sides = 5)
        {
            float turn = Any(seed, 1) * 6.28f, start = Any(seed, 2), curl = (Any(seed, 3) < .5f ? -1 : 1) * wide * (.2f + .16f * Any(seed, 4)), flat = .72f + .2f * Any(seed, 5); var from = new Vector4(x, y, z, start); var how = new Vector4(0, wide, 0, Lick);
            Vector3 P(int r, int i) { float h = level[r], a = turn + r * .42f + i * 6.2832f / sides, w = belly[r] * wide / 2, bend = Mathf.Sin(h * 4.4f) * curl; return V(x + leanX * h * h + Mathf.Cos(turn) * bend + Mathf.Sin(a) * w, y + h * high, z + leanZ * h * h + Mathf.Sin(turn) * bend + Mathf.Cos(a) * w * flat); }
            for (int r = 0; r < 4; r++) for (int i = 0; i < sides; i++)
            {
                Vector3 a = P(r, i), b = P(r, i + 1), c = P(r + 1, i + 1), d = P(r + 1, i); if (r == 3) k.Burn(b, d, a, colour[r], from, how, level[r], 1, level[r]); else { k.Burn(b, c, d, colour[r], from, how, level[r], level[r + 1], level[r + 1]); k.Burn(b, d, a, colour[r], from, how, level[r], level[r + 1], level[r]); }
            }
        }
        /// A small lump with six corners: a spark, a puff of smoke or a glowing coal.
        static void Lump(Kit k, float x, float y, float z, float size, float tall, int colour, Vector4 from, Vector4 how, float turn)
        {
            Vector3 s = V(Mathf.Sin(turn), 0, Mathf.Cos(turn)) * size, t = V(s.z, 0, -s.x), u = V(0, size * tall, 0), c = V(x, y, z); var ring = new[] { c + s, c + t, c - s, c - t };
            for (int i = 0; i < 4; i++) { k.Burn(c + u, ring[i], ring[(i + 1) % 4], colour, from, how); k.Burn(c - u, ring[(i + 1) % 4], ring[i], colour, from, how); }
        }
        static void Sparks(Kit k, float x, float y, float z, float wide, float deep, float rise, int count, int seed, float size = .011f) { for (int i = 0; i < count; i++) { float px = x + (Any(seed, i * 3) - .5f) * wide, pz = z + (Any(seed, i * 3 + 1) - .5f) * deep; Lump(k, px, y, pz, size, 1.5f, i % 3 == 0 ? K.Flare : i % 3 == 1 ? K.Lit : K.Orange, new Vector4(px, y, pz, (i + Any(seed, i)) / count), new Vector4(.42f + .2f * Any(seed, i + 40), size, rise * (.75f + .4f * Any(seed, i + 60)), Spark), i); } }
        /// Flames that come loose above the fire and are gone a moment later.
        static void Wisps(Kit k, float x, float y, float z, float wide, float deep, float rise, int count, int seed, float size) { for (int i = 0; i < count; i++) { float px = x + (Any(seed, i * 5) - .5f) * wide, pz = z + (Any(seed, i * 5 + 1) - .5f) * deep; Lump(k, px, y, pz, size, 2.1f, i % 2 == 0 ? K.Fire : K.Orange, new Vector4(px, y, pz, (i + .5f) / count), new Vector4(.9f, size, rise, Spark), i + .4f); } }
/// Smoke: round puffs that swell while they rise and are gone before they look like balls.
        static void Puffs(Kit k, float x, float y, float z, float rise, int count, int seed, float size)
        {
            for (int i = 0; i < count; i++)
            {
                float s = size * (.8f + .4f * Any(seed, i)); var from = new Vector4(x, y, z, (i + .3f) / count); var how = new Vector4(.2f, size, rise, Smoke); int c = i % 2 == 0 ? K.Stone : K.StoneLight; Vector3 P(int r, int j) { float a = r * 1.0472f, b = j * 1.2566f + r * .6f + i; return V(x + Mathf.Sin(a) * Mathf.Sin(b) * s, y + Mathf.Cos(a) * s * .8f, z + Mathf.Sin(a) * Mathf.Cos(b) * s); }
                for (int j = 0; j < 5; j++) { k.Burn(P(0, 0), P(1, j), P(1, j + 1), c, from, how); k.Burn(P(1, j), P(2, j), P(1, j + 1), c, from, how); k.Burn(P(1, j + 1), P(2, j), P(2, j + 1), c, from, how); k.Burn(P(2, j), P(3, 0), P(2, j + 1), c, from, how); }
            }
        }
        static void Coals(Kit k, float x, float y, float z, float wide, float deep, int count, int seed, float size)
        {
            for (int i = 0; i < count; i++) { float a = i * 2.4f, r = Mathf.Sqrt((i + .5f) / count), px = x + Mathf.Sin(a) * r * wide / 2, pz = z + Mathf.Cos(a) * r * deep / 2, s = size * (.75f + .5f * Any(seed, i)); if (i % 4 == 3) k.Ball(px, y, pz, s * 2, s * 1.3f, s * 1.8f, K.Soot, 5, 3); else Lump(k, px, y, pz, s, .65f, i % 3 == 0 ? K.Orange : K.Fire, new Vector4(px, y, pz, Any(seed, i + 9)), new Vector4(0, s, 0, Coal), a); }
        }
        /// A log that burns from one end: charred bark, and the cut end glows.
        static void Log(Kit k, Vector3 a, Vector3 b, float thick, int seed)
        {
            var way = b - a; var turn = Quaternion.FromToRotation(Vector3.up, way.normalized); var mid = (a + b) / 2; float l = way.magnitude; k.Tube(mid.x, mid.y, mid.z, thick, l, K.Bark, 6, thick * .88f, turn); var hot = a + way * .5f; k.Tube(hot.x, hot.y, hot.z, thick * 1.05f, l * .42f, K.Soot, 6, thick, turn);
            foreach (var end in new[] { a, b }) { var o = end + (end - mid).normalized * .004f; Vector3 u = turn * Vector3.forward * thick * .62f, r = turn * Vector3.right * thick * .62f; var from = new Vector4(o.x, o.y, o.z, Any(seed, 7)); var how = new Vector4(0, thick, 0, Coal); var ring = new[] { o + u, o + r, o - u, o - r }; if (end == a) System.Array.Reverse(ring); k.Burn(ring[0], ring[1], ring[2], end == a ? K.Fire : K.Sand, from, how); k.Burn(ring[0], ring[2], ring[3], end == a ? K.Fire : K.Sand, from, how); }
        }

        /// <summary>A wood fire on a hearth. Wide goes along x, deep along z, and everything stays inside high. It may be looked at from any side, best from the front (+z).</summary>
        public static void Hearth(Kit k, float x, float y, float z, float wide, float deep, float high, int seed = 1)
        {
            float s = Mathf.Min(wide / 1.1f, high / .9f), thick = Mathf.Min(.075f * s, deep * .16f); if (K.Plain) { if (high > .9f) Tongue(k, x, y, z, wide * .5f, high * .7f, deepest, seed); return; }
            k.Box(x, y + .012f * s, z, wide, .024f * s, deep, K.StoneDark); k.Box(x + wide * .05f, y + .026f * s, z, wide * .7f, .02f * s, deep * .74f, K.Soot, Quaternion.Euler(0, 6, 0)); Coals(k, x, y + .05f * s, z, wide * .7f, deep * .7f, 13, seed, .038f * s);
            float l = wide * .44f; Log(k, V(x - l, y + thick, z - deep * .2f), V(x + l * .9f, y + thick * 1.15f, z - deep * .13f), thick, seed); Log(k, V(x + l, y + thick, z + deep * .2f), V(x - l * .86f, y + thick * 1.1f, z + deep * .25f), thick * .9f, seed + 1); Log(k, V(x - l * .72f, y + thick * 2.6f, z + deep * .27f), V(x + l * .62f, y + thick * 3.1f, z - deep * .25f), thick * .85f, seed + 2);
            int n = Mathf.Clamp(Mathf.RoundToInt(wide / (high * .24f)), 3, 7); float step = wide * .68f / n;
            for (int i = 0; i < n; i++) { float u = (i - (n - 1) / 2f) * step, side = n == 1 ? 0 : Mathf.Abs(i - (n - 1) / 2f) / ((n - 1) / 2f), h = high * (.8f - side * .32f) * (.82f + .24f * Any(seed, i + 20)); Tongue(k, x + u, y + thick * 1.4f, z - deep * .1f + (i % 2 - .5f) * deep * .16f, Mathf.Min(step * 1.9f, h * .46f), h, i % 3 == 2 ? deepest : tall, seed * 31 + i, -u * .28f, 0); }
            for (int i = 0; i <= n; i++) { float u = (i - n / 2f) * step * .9f + (Any(seed, i + 70) - .5f) * step * .5f, h = high * (.2f + .3f * Any(seed, i + 30)) * (1.1f - Mathf.Abs(u) / wide); Tongue(k, x + u, y + .03f * s + thick * (.3f + 1.4f * Any(seed, i + 80)), z + deep * (.06f + .14f * Any(seed, i + 90)), h * (.34f + .14f * Any(seed, i + 95)), h, i % 2 == 0 ? low : lively, seed * 47 + i, -u * .22f, 0); }
            Wisps(k, x, y + high * .5f, z - deep * .08f, wide * .3f, deep * .2f, high * .3f, 2, seed, .02f * s); Sparks(k, x, y + high * .3f, z, wide * .5f, deep * .3f, high * .6f, 5, seed, .009f * Mathf.Max(1, s));
        }
        static int[] deepest => deep;
        /// <summary>The coals of a forge: a wide bed that glows through and through, with short flames running over it. Cold leaves only the coal.</summary>
        public static void Forge(Kit k, float x, float y, float z, float wide, float deep, int seed = 3, bool flames = true)
        {
            if (K.Plain) return; float s = Mathf.Min(wide, deep) / .7f; k.Box(x, y + .02f, z, wide, .04f, deep, K.Soot); for (int i = 0; i < 12; i++) { float a = i * .5236f; k.Ball(x + Mathf.Sin(a) * wide * .43f, y + .05f, z + Mathf.Cos(a) * deep * .4f, .13f * s, .09f * s, .12f * s, K.Soot, 5, 3); }
            Coals(k, x, y + .065f, z, wide * .8f, deep * .76f, 34, seed, .062f * s); Coals(k, x, y + .11f, z, wide * .46f, deep * .42f, 12, seed + 1, .055f * s); if (!flames) return;
            for (int i = 0; i < 9; i++) { float a = i * 2.4f, r = Mathf.Sqrt(i / 9f) * .27f, h = (.42f - r * .95f) * s * (.7f + .5f * Any(seed, i + 50)), ox = Mathf.Sin(a) * r * wide, oz = Mathf.Cos(a) * r * deep; Tongue(k, x + ox, y + .07f, z + oz, h * .44f, h, i % 3 == 0 ? tall : i % 3 == 1 ? lively : low, seed * 17 + i, -ox * .35f, -oz * .35f); }
            Sparks(k, x, y + .12f, z, wide * .5f, deep * .4f, .75f * s, 7, seed, .01f);
        }
        /// <summary>The burning head of a torch. Y is the top of the wood it is bound to.</summary>
        public static void Torch(Kit k, float x, float y, float z, float size = 1, int seed = 5, bool smoke = true)
        {
            if (K.Plain) return; k.Tube(x, y + .03f * size, z, .05f * size, .15f * size, K.Bark, 7, .062f * size); k.Tube(x, y + .105f * size, z, .064f * size, .05f * size, K.Soot, 7, .04f * size); for (int i = 0; i < 4; i++) { float a = i * 1.57f + .4f; Tongue(k, x + Mathf.Sin(a) * .034f * size, y + .07f * size, z + Mathf.Cos(a) * .034f * size, .085f * size, (.18f + .09f * Any(seed, i)) * size, i % 2 == 0 ? low : lively, seed * 13 + i, -Mathf.Sin(a) * .02f * size, -Mathf.Cos(a) * .02f * size); }
            Tongue(k, x, y + .08f * size, z, .125f * size, .42f * size, tall, seed * 13 + 9); Tongue(k, x + .025f * size, y + .08f * size, z - .03f * size, .1f * size, .32f * size, deepest, seed * 13 + 10); Wisps(k, x, y + .34f * size, z, .04f * size, .04f * size, .16f * size, 1, seed, .016f * size); Sparks(k, x, y + .2f * size, z, .06f * size, .06f * size, .5f * size, 3, seed, .007f * size); if (smoke) Puffs(k, x, y + .44f * size, z, .6f * size, 2, seed, .05f * size);
        }
        /// <summary>The flame of a candle, a lamp or a taper. Y is the top of the wax.</summary>
        public static void Candle(Kit k, float x, float y, float z, float size = 1, int seed = 7)
        {
            if (K.Plain) return; k.Box(x, y + .008f * size, z, .006f * size, .02f * size, .006f * size, K.Soot); Tongue(k, x, y + .01f * size, z, .027f * size, .075f * size, wick, seed + (int)(x * 53 + z * 97));
        }
        /// <summary>Glowing coal seen through the slit of a stove. It faces +z.</summary>
        public static void Slit(Kit k, float x, float y, float z, float wide, float high, int seed = 1)
        {
            var from = new Vector4(x, y, z, Any(seed)); var how = new Vector4(0, wide, 0, Coal); float a = wide / 2, b = high / 2; Vector3 p = V(x + a, y - b, z), q = V(x + a, y + b, z), r = V(x - a, y + b, z), s = V(x - a, y - b, z), m = V(x + a, y + b * .1f, z), n = V(x - a, y - b * .2f, z); k.Burn(p, m, n, K.Lit, from, how); k.Burn(p, n, s, K.Lit, from, how); k.Burn(m, q, r, K.Fire, from, how); k.Burn(m, r, n, K.Fire, from, how);
        }
        /// <summary>Fire that shoots out of the ground, without wood.</summary>
        public static void Jet(Kit k, float x, float y, float z, float high, int seed)
        {
            if (K.Plain) return; Tongue(k, x, y, z, high * .36f, high, tall, seed * 7); for (int i = 0; i < 3; i++) { float a = i * 2.1f + seed, h = high * (.4f + .25f * Any(seed, i)); Tongue(k, x + Mathf.Sin(a) * high * .13f, y, z + Mathf.Cos(a) * high * .13f, h * .4f, h, i == 0 ? low : lively, seed * 7 + i + 1, Mathf.Sin(a) * h * .15f, Mathf.Cos(a) * h * .15f); } Sparks(k, x, y + high * .3f, z, high * .3f, high * .3f, high * .9f, 3, seed);
        }
        /// <summary>A fire in the open with a ring of stones, good from every side.</summary>
        public static void Camp(Kit k, float x, float y, float z, float size = 1, bool stones = true, int seed = 11, bool smoke = true)
        {
            using (k.In(V(x, y, z), 0, size))
            {
                if (K.Plain) { Tongue(k, 0, .05f, 0, .5f, .9f, tall, seed); return; }
                if (stones) for (int i = 0; i < 9; i++) { float a = i * .698f; k.Box(Mathf.Sin(a) * .5f, .07f, Mathf.Cos(a) * .5f, .2f + .06f * Any(seed, i), .16f + .05f * Any(seed, i + 9), .17f, i % 3 == 0 ? K.StoneDark : i % 3 == 1 ? K.Stone : K.StoneLight, Quaternion.Euler(Any(seed, i + 3) * 16 - 8, a * 57.3f, Any(seed, i + 5) * 14 - 7), .78f); }
                k.Tube(0, .02f, 0, .43f, .04f, K.Soot, 9, .36f); Coals(k, 0, .055f, 0, .62f, .62f, 15, seed, .042f); for (int i = 0; i < 5; i++) { float a = i * 1.2566f + .3f; Log(k, V(Mathf.Sin(a) * .36f, .05f, Mathf.Cos(a) * .36f), V(-Mathf.Sin(a + .35f) * .07f, .36f + .03f * i, -Mathf.Cos(a + .35f) * .07f), .045f, seed + i); }
                for (int i = 0; i < 6; i++) { float a = i * 1.0472f, h = .3f + .14f * Any(seed, i + 20); Tongue(k, Mathf.Sin(a) * .2f, .05f, Mathf.Cos(a) * .2f, .18f, h, i % 2 == 0 ? low : lively, seed * 19 + i, -Mathf.Sin(a) * .07f, -Mathf.Cos(a) * .07f); }
                for (int i = 0; i < 4; i++) { float a = i * 1.5708f + .5f, h = .6f + .22f * Any(seed, i + 30); Tongue(k, Mathf.Sin(a) * .1f, .12f, Mathf.Cos(a) * .1f, .24f, h, i % 2 == 0 ? tall : deepest, seed * 23 + i, -Mathf.Sin(a) * .06f, -Mathf.Cos(a) * .06f); }
                Tongue(k, 0, .14f, 0, .27f, .95f, tall, seed * 29); Wisps(k, 0, .75f, 0, .18f, .18f, .4f, 3, seed, .03f); Sparks(k, 0, .5f, 0, .3f, .3f, 1.3f, 9, seed, .012f); if (smoke) Puffs(k, 0, 1.05f, 0, 1.5f, 4, seed, .11f);
            }
        }

        /// <summary>Where the material has moved a corner to at a given time. The same sums as in Fire.shader.</summary>
        public static Vector3 Moved(Vector3 at, Vector4 from, Vector4 how, float time)
        {
            float start = from.w * 6.2832f; var root = V(from.x, from.y, from.z); var q = at - root; if (how.w < .5f)
            {
                float h = how.x, beat = time * 6.1f + start; q.y *= 1 + h * (.13f * Mathf.Sin(beat) + .08f * Mathf.Sin(beat * 1.73f + 1.9f) - .04f); q.x += Mathf.Sin(beat * .9f - h * 4.2f) * how.y * .34f * h; q.z += Mathf.Sin(beat * 1.31f - h * 5 + 2.1f) * how.y * .26f * h; return root + q;
            }
            if (how.w > 2.5f) return at; float life = Mathf.Repeat(time * how.x + from.w, 1); if (how.w < 1.5f) { root += V(Mathf.Sin(life * 9 + from.w * 40) * .13f * how.z * life, how.z * life, Mathf.Cos(life * 7 + from.w * 23) * .13f * how.z * life); return root + q * (Mathf.Clamp01(life * 8) * (1 - life)); }
            root += V(Mathf.Sin(life * 3 + from.w * 31) * .12f * how.z * life, how.z * life, Mathf.Cos(life * 2.4f + from.w * 17) * .1f * how.z * life); return root + q * (Mathf.Sin(life * 3.1416f) * (.55f + .9f * life));
        }
    }
}
