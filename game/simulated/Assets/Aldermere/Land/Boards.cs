using System.Collections.Generic;
using UnityEngine;

namespace Aldermere.Town.Editing
{
    /// <summary>
    /// Wooden floors made of real boards. Draw a floor as one flat piece of Wood, Oak, Plank or Light, and Lay turns it into boards of many lengths and widths with narrow gaps, nails and a few cracks.
    /// Boards run along the longer side of the room. Every floor is different, and a floor looks the same each time it is made. From afar (Plain) a floor stays one piece.
    /// </summary>
    public sealed partial class Kit
    {
        static readonly Dictionary<int, int[]> tones = new Dictionary<int, int[]>
        {
            [Wood] = new[] { Wood, Wood, Oak, Wood, Brown, Wood, Oak, Wood }, [Oak] = new[] { Oak, Oak, Wood, Oak, Oak, Plank, Oak, Wood }, [Plank] = new[] { Plank, Plank, Oak, Plank, Plank, Light, Plank, Oak }, [Light] = new[] { Light, Light, Plank, Light }
        };
        /// A number from 0 to 1 that is always the same for the same floor, row and board.
        static float Dice(int a, int b, int c) { uint h = (uint)(a * 374761393 + b * 668265263 + c * 2147483647 + 144665); h = (h ^ h >> 13) * 1274126177; h ^= h >> 16; h *= 2654435761; return (h ^ h >> 15) % 65521 / 65521f; }
        bool Carries(Vector3 p)
        {
            foreach (var c in Colliders) { if (Mathf.Abs(c.at.x - p.x) > c.size.x + c.size.z || Mathf.Abs(c.at.z - p.z) > c.size.x + c.size.z) continue; var q = Quaternion.Inverse(c.turn) * (p - c.at); if (Mathf.Abs(q.x) <= c.size.x / 2 + .01f && Mathf.Abs(q.z) <= c.size.z / 2 + .01f && q.y > c.size.y / 2 - .03f && q.y < c.size.y / 2 + .12f) return true; } return false;
        }
        /// <summary>Turns the wooden floors drawn so far into boards. Only large level pieces that carry somebody count, so tables and roofs stay as they are. Returns how many floors it found.</summary>
        public int Lay(float least = 3.2f)
        {
            if (Plain) return 0; var wood = new Dictionary<int, int>(); foreach (var t in tones.Keys) wood[Key(Swatch(t))] = t; var floors = new List<int>(); for (int i = 0; i + 5 < solid.Count; i += 3)
            {
                int a = solid[i]; if (n[a].y < .9999f || solid[i + 1] != a + 1 || solid[i + 2] != a + 2 || solid[i + 3] != a || solid[i + 4] != a + 2 || solid[i + 5] != a + 3 || !wood.ContainsKey(Key(uv[a]))) continue;
                Vector3 p = v[a], u = v[a + 1] - p, w = v[a + 3] - p; if ((v[a + 2] - p - u - w).sqrMagnitude > 1e-5f || Mathf.Abs(Vector3.Dot(u.normalized, w.normalized)) > .001f) continue; float l = u.magnitude, d = w.magnitude; if (l * d < least || Mathf.Min(l, d) < .95f) continue;
                int held = 0; foreach (float s in new[] { .12f, .5f, .88f }) foreach (float t in new[] { .12f, .5f, .88f }) if (Carries(p + u * s + w * t)) held++; if (held < 6) continue; floors.Add(i); i += 3;
            }
            foreach (int i in floors) { int a = solid[i]; One(v[a], v[a + 1] - v[a], v[a + 3] - v[a], wood[Key(uv[a])]); }
            if (floors.Count == 0) return 0; var keep = new List<int>(solid.Count); int at = 0; for (int i = 0; i < solid.Count; i += 3) { if (at < floors.Count && i == floors[at]) { at++; i += 3; continue; } keep.Add(solid[i]); keep.Add(solid[i + 1]); keep.Add(solid[i + 2]); } solid.Clear(); solid.AddRange(keep); return floors.Count;
        }
        /// <summary>A floor of boards right away, where no collider lies under it. X and z are its middle.</summary>
        public void Planks(float x, float y, float z, float wide, float deep, int colour)
        {
            if (Plain) { Quad(new Vector3(x - wide / 2, y, z - deep / 2), new Vector3(x - wide / 2, y, z + deep / 2), new Vector3(x + wide / 2, y, z + deep / 2), new Vector3(x + wide / 2, y, z - deep / 2), colour); return; }
            One(M.MultiplyPoint3x4(new Vector3(x - wide / 2, y, z - deep / 2)), M.MultiplyVector(new Vector3(0, 0, deep)), M.MultiplyVector(new Vector3(wide, 0, 0)), colour);
        }
        static int Key(Vector2 q) => (int)(q.x * 8) + 8 * (int)(q.y * 8);
        // Straight into the mesh: these corners are already where they belong, so the drawing matrix is not used again.
        void Flat(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour) { int i = v.Count; v.Add(a); v.Add(b); v.Add(c); v.Add(d); var q = Swatch(colour); for (int k = 0; k < 4; k++) { n.Add(Vector3.up); uv.Add(q); } solid.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        void Chip(Vector3 a, Vector3 b, Vector3 c, int colour) { if (Vector3.Cross(b - a, c - a).y < 0) { var t = b; b = c; c = t; } int i = v.Count; v.Add(a); v.Add(b); v.Add(c); var q = Swatch(colour); for (int k = 0; k < 3; k++) { n.Add(Vector3.up); uv.Add(q); } solid.AddRange(new[] { i, i + 1, i + 2 }); }
        void One(Vector3 p, Vector3 u, Vector3 w, int colour)
        {
            // along: the way the boards run. Corners go round clockwise as seen from above, like the piece they replace.
            if (u.magnitude < w.magnitude) { p += u; var t = u; u = w; w = -t; } float length = u.magnitude, wide = w.magnitude; Vector3 along = u / length, over = w / wide; int seed = (int)(Mathf.Round(p.x * 20) * 73 + Mathf.Round(p.z * 20) * 179 + Mathf.Round(p.y * 20) * 283), dark = colour == Light ? Brown : Bark; var tone = tones[colour]; float big = Mathf.Clamp(Mathf.Sqrt(length * wide / 60), 1, 1.5f); const float gap = .004f;
            Vector3 P(float x, float y, float up) => p + along * x + over * y + Vector3.up * up; Flat(P(0, 0, -.008f), P(length, 0, -.008f), P(length, wide, -.008f), P(0, wide, -.008f), dark);
            var before = new List<float>(); int row = 0; for (float y = 0; y < wide - .001f; row++)
            {
                float broad = Mathf.Lerp(.17f, .31f, Dice(seed, row, 1)) * big; if (wide - y - broad < .13f) broad = wide - y; var joints = new List<float>(); float x = 0, next = Mathf.Lerp(.5f, 3.4f, Dice(seed, row, 2)) * big; for (int i = 0; x < length - .001f; i++)
                {
                    foreach (float j in before) if (Mathf.Abs(next - j) < .28f) next = j + .28f + .2f * Dice(seed, row, i + 90); if (length - next < .5f) next = length; joints.Add(next); int q = row * 97 + i; float a = x + (x > 0 ? gap : 0), b = next - (next < length ? gap : 0), c = y + (y > 0 ? gap : 0), d = y + broad - (y + broad < wide - .001f ? gap : 0);
                    Flat(P(a, c, 0), P(b, c, 0), P(b, d, 0), P(a, d, 0), tone[(int)(Dice(seed, q, 3) * tone.Length)]);
                    foreach (float e in new[] { a + .05f, b - .05f }) foreach (float f in new[] { .26f, .74f }) { float h = Mathf.Lerp(c, d, f) + .012f * (Dice(seed, q, 7) - .5f), s = .0095f; Chip(P(e - s, h - s * .6f, .0015f), P(e + s, h - s * .6f, .0015f), P(e, h + s, .0015f), Ink); }
                    float crack = Dice(seed, q, 4); if (crack < .3f) { float from = crack < .15f ? a : Mathf.Lerp(a, b, .2f + crack), reach = Mathf.Min((b - a) * .5f, .25f + 2.4f * Dice(seed, q, 5) * crack), h = Mathf.Lerp(c, d, .25f + .5f * Dice(seed, q, 6)); Chip(P(from, h - .004f, .001f), P(from, h + .004f, .001f), P(from + reach, h + .02f * (Dice(seed, q, 8) - .5f), .001f), dark); }
                    x = next; next = x + Mathf.Lerp(1.5f, 3.9f, Dice(seed, q, 9)) * big;
                }
                before = joints; y += broad;
            }
        }
    }
}
