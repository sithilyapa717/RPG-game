using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>What lies in front of a home: the stack of firewood, the block and the axe, a log, chips, and the dirt that a broom takes away. Only the shapes. How much of it there is comes from the rules.</summary>
    public static class Yardwork
    {
        public const int Piles = 0, Full = 8, Log = 9, Loose = 10, Block = 11, Axe = 12, Dirt = 13, Levels = 3, Kinds = 4, Count = Dirt + Levels * Kinds;
        /// <summary>How many billets make the stack one step higher. Full is as much as fits under a window.</summary>
        public const int PerLevel = 5;
        static float R(int a, int b) { uint h = unchecked((uint)(a * 73856093 ^ b * 19349663)); h ^= h >> 13; h = unchecked(h * 1274126177u); h ^= h >> 16; return (h & 0xffff) / 65536f; }

        /// <summary>A split billet: a wedge with bark on its back, x is its length.</summary>
        static void Billet(Kit k, Vector3 at, float turn, float roll, float size, int n, float tip = 0)
        {
            float l = .17f + R(n, 1) * .025f; using (k.In(at, turn)) { var q = Quaternion.Euler(roll, 0, tip); k.Box(0, 0, 0, 2 * l, size * .62f, size * .8f, n % 3 == 0 ? Kit.Plank : Kit.Wood, q); k.Box(q * new Vector3(0, -size * .34f, 0), new Vector3(2 * l - .004f, size * .16f, size * .74f), Kit.Bark, q); }
        }
        static void Box(this Kit k, Vector3 at, Vector3 size, int colour, Quaternion q) => k.Box(at.x, at.y, at.z, size.x, size.y, size.z, colour, q);

        public static Kit Shape(int i)
        {
            var k = new Kit(); if (i <= Full) Stack(k, i); else if (i == Log) Round(k, new Vector3(0, .1f, 0), 0);
            else if (i == Loose) { for (int n = 0; n < 9; n++) { float a = n * 2.4f, r = .1f + .035f * n; Billet(k, new Vector3(Mathf.Sin(a) * r * 1.15f, n > 5 ? .15f : .05f, Mathf.Cos(a) * r * .55f), R(n, 5) * 180, R(n, 6) * 60 - 30, .1f, n, n > 5 ? 9 : 0); } for (int n = 0; n < 26; n++) Chip(k, n, .46f, .3f); }
            else if (i == Block) { k.Tube(0, .19f, 0, .17f, .38f, Kit.Bark, 11, .18f); k.Tube(0, .385f, 0, .155f, .014f, Kit.Plank, 11, .155f); k.Tube(0, .394f, 0, .08f, .006f, Kit.Wood, 9, .08f); for (int n = 0; n < 4; n++) k.Box(.05f - n * .035f, .394f, .02f * (n % 2), .012f, .012f, .2f, Kit.Brown, Quaternion.Euler(0, n * 47, 0)); for (int n = 0; n < 8; n++) Chip(k, n + 40, .3f, .22f); }
            else if (i == Axe) { using (k.In(new Vector3(0, .36f, 0))) AxeShape(k, Vector3.zero, Quaternion.Euler(0, 155, 0) * Quaternion.Euler(-38, 0, 0)); }
            else Mess(k, (i - Dirt) / Kinds + 1, (i - Dirt) % Kinds); return k;
        }
        static void Chip(Kit k, int n, float wide, float deep) { float x = (R(n, 11) * 2 - 1) * wide, z = (R(n, 12) * 2 - 1) * deep; k.Box(x, .012f, z, .05f + R(n, 13) * .04f, .012f, .02f + R(n, 14) * .02f, n % 2 == 0 ? Kit.Plank : Kit.Sand, Quaternion.Euler(R(n, 15) * 16 - 8, R(n, 16) * 180, 0)); }
        // A metre wide, two billets deep, on two runners so that it stays dry, between two posts.
        static void Stack(Kit k, int level)
        {
            foreach (int s in new[] { -1, 1 }) { k.Box(0, .035f, s * .11f, 1, .07f, .06f, Kit.Timber); foreach (int e in new[] { -1, 1 }) k.Box(s * .47f, .42f, e * .13f, .05f, .84f, .05f, Kit.Timber); k.Box(s * .47f, .8f, 0, .045f, .04f, .3f, Kit.Timber); }
            for (int row = 0; row < level; row++) for (int n = 0; n < 9; n++)
            {
                // The top row is never quite full.
                if (row == level - 1 && level < Full && n > 5 + (int)(R(row, 3) * 3)) continue; float x = -.38f + n * .095f + (row % 2) * .012f, y = .115f + row * .088f; float side = R(row * 9 + n, 21); using (k.In(new Vector3(x, y, (side - .5f) * .03f), 90)) Billet(k, Vector3.zero, 0, (n + row) % 2 == 0 ? side * 14 - 7 : 180 + side * 14, .098f, row * 9 + n);
            }
        }
        /// <summary>A piece of a trunk, as long as an arm.</summary>
        public static void Round(Kit k, Vector3 at, float tilt)
        {
            var q = Quaternion.Euler(tilt, 0, 90); k.Tube(at.x, at.y, at.z, .094f, .46f, Kit.Bark, 10, .088f, q); foreach (int s in new[] { -1, 1 }) { var e = at + q * new Vector3(0, s * .231f, 0); k.Tube(e.x, e.y, e.z, .083f, .01f, Kit.Plank, 10, .083f, q); e = at + q * new Vector3(0, s * .237f, 0); k.Tube(e.x, e.y, e.z, .045f, .008f, Kit.Wood, 8, .045f, q); }
        }
        /// <summary>An armful of split wood with two straw ropes round it.</summary>
        public static void Bundle(Kit k)
        {
            for (int i = 0; i < 7; i++) k.Box((i % 3 - 1) * .012f, (i / 3) * .085f - .085f, (i == 6 ? 0 : i % 3 - 1) * .088f, .36f + i % 2 * .03f, .07f, .075f, i % 2 == 0 ? Kit.Wood : Kit.Bark, Quaternion.Euler(i * 7 - 20, 0, i % 3 * 4 - 4));
            foreach (int s in new[] { -1, 1 }) { foreach (int e in new[] { -1, 1 }) { k.Box(s * .11f, e * .13f + .0f, 0, .016f, .014f, .28f, Kit.Straw); k.Box(s * .11f, 0, e * .14f, .016f, .27f, .014f, Kit.Straw); } }
        }
        /// <summary>The handle runs along z, the edge looks down.</summary>
        public static void AxeShape(Kit k, Vector3 at, Quaternion q)
        {
            void Part(float x, float y, float z, float a, float b, float c, int colour) => k.Box(at + q * new Vector3(x, y, z), new Vector3(a, b, c), colour, q);
            Part(0, 0, .26f, .032f, .042f, .74f, Kit.Plank); Part(0, -.006f, -.1f, .036f, .05f, .06f, Kit.Plank); Part(0, 0, .6f, .05f, .075f, .07f, Kit.Iron); Part(0, -.075f, .6f, .034f, .09f, .1f, Kit.Iron); Part(0, -.14f, .6f, .016f, .05f, .145f, Kit.Steel);
        }
        // Dust in flat grey patches, straw, leaves and crumbs of earth. Patches are thin enough that no shoe seems to sink into them.
        static void Mess(Kit k, int level, int kind)
        {
            int seed = level * 100 + kind * 1000; int patches = level * 2 + 1, bits = level * 11; for (int n = 0; n < patches; n++)
            {
                float a = R(seed + n, 31) * 6.28f, r = Mathf.Sqrt(R(seed + n, 32)), x = Mathf.Sin(a) * r * .62f, z = .1f + Mathf.Cos(a) * r * .34f, w = .09f + R(seed + n, 33) * .07f * level; k.Tube(x, .004f + n * .0012f, z, w, .004f, n % 3 == 0 ? Kit.StoneLight : Kit.Stone, 7, w * .8f);
            }
            for (int n = 0; n < bits; n++)
            {
                float a = R(seed + n, 41) * 6.28f, r = Mathf.Sqrt(R(seed + n, 42)), x = Mathf.Sin(a) * r * .8f, z = .1f + Mathf.Cos(a) * r * .46f; float turn = R(seed + n, 43) * 360; switch ((n + kind) % 4)
                {
                    case 0: k.Box(x, .012f, z, .012f, .01f, .09f + R(seed + n, 44) * .08f, Kit.Straw, Quaternion.Euler(R(seed + n, 45) * 8, turn, 0)); break;
                    case 1: k.Box(x, .014f, z, .045f, .006f, .06f, n % 3 == 0 ? Kit.Rust : Kit.Brown, Quaternion.Euler(12, turn, 9)); break; // a dry leaf
                    case 2: { float s = .018f + R(seed + n, 46) * .022f; k.Box(x, s * .4f, z, s * 1.3f, s, s, Kit.StoneDark, Quaternion.Euler(20, turn, 12)); break; }
                    default: { float s = .014f + R(seed + n, 47) * .016f; k.Box(x, s * .4f, z, s, s, s * 1.4f, Kit.Bark, Quaternion.Euler(0, turn, 20)); break; }
                }
            }
        }
    }
}
