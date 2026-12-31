using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace Aldermere.Town.Editing
{
    // A tiny modelling kit. Every shape takes its colour from one swatch of the shared palette picture, like the older town models.
    public sealed class Kit
    {
        // row and column in the 8 x 8 palette
        public const int Slate = 10, Pale = 11, Navy = 12, Mint = 13, Tunic = 14, Sleeve = 15, Collar = 16, Gold = 20, Rust = 21, Bark = 22, Brown = 23, Timber = 24, Tile = 25, Cream = 26, Ink = 27,
            Green = 30, Red = 31, Plum = 32, Orange = 33, SkinA = 34, SkinB = 35, SkinC = 36, Hair = 37, Lit = 40, Glass = 42, Teal = 43, Ice = 44, Fire = 45,
            Plaster = 50, White = 51, Sand = 52, Straw = 53, Clay = 54, Brick = 55, Dark = 56, Soot = 57, Wood = 60, Plank = 61, Light = 62, Oak = 63, StoneDark = 64, Stone = 65, StoneLight = 66, StonePale = 67, Iron = 71, Steel = 72, Silver = 73, Brass = 74;
        readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Vector2> uv = new List<Vector2>(); readonly List<int> solid = new List<int>(), glow = new List<int>();
        public Matrix4x4 M = Matrix4x4.identity; public bool Glow; public static bool Plain;
        public readonly List<(Vector3 at, Vector3 size, Quaternion turn)> Colliders = new List<(Vector3, Vector3, Quaternion)>();
        public int Vertices => v.Count;
        public static Vector2 Swatch(int c) => new Vector2((c % 10 + 0.5f) / 8f, 1 - (c / 10 + 0.5f) / 8f);

        public IDisposable In(Vector3 at, float turn = 0, float scale = 1) => In(Matrix4x4.TRS(at, Quaternion.Euler(0, turn, 0), Vector3.one * scale));
        public IDisposable In(Matrix4x4 m) { var old = M; M = M * m; return new Undo(() => M = old); }
        sealed class Undo : IDisposable { readonly Action a; public Undo(Action a) { this.a = a; } public void Dispose() => a(); }

        public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int colour) { Tri(a, b, c, colour); Tri(a, c, d, colour); }
        public void Tri(Vector3 a, Vector3 b, Vector3 c, int colour)
        {
            a = M.MultiplyPoint3x4(a); b = M.MultiplyPoint3x4(b); c = M.MultiplyPoint3x4(c); var normal = Vector3.Cross(b - a, c - a).normalized; if (normal == Vector3.zero) return;
            int i = v.Count; v.Add(a); v.Add(b); v.Add(c); for (int k = 0; k < 3; k++) { n.Add(normal); uv.Add(Swatch(colour)); } (Glow ? glow : solid).AddRange(new[] { i, i + 1, i + 2 });
        }
        public void Box(float x, float y, float z, float sx, float sy, float sz, int colour, Quaternion? turn = null, float taper = 1)
        {
            if (Plain && Mathf.Max(Mathf.Min(sx, sy), Mathf.Min(Mathf.Max(sx, sy), sz)) < 0.3f) return;
            using (In(Matrix4x4.TRS(new Vector3(x, y, z), turn ?? Quaternion.identity, Vector3.one)))
            {
                float a = sx / 2, b = sy / 2, c = sz / 2, t = taper; Vector3 P(int i, int j, int k) => new Vector3(i * a * (j > 0 ? t : 1), j * b, k * c * (j > 0 ? t : 1));
                Quad(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), colour); Quad(P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1), colour);
                Quad(P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1), colour); Quad(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), colour);
                Quad(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), colour); Quad(P(-1, -1, 1), P(-1, -1, -1), P(1, -1, -1), P(1, -1, 1), colour);
            }
        }
        // A box that also stops people and the camera.
        public void Wall(float x, float y, float z, float sx, float sy, float sz, int colour, Quaternion? turn = null) { Box(x, y, z, sx, sy, sz, colour, turn); Solid(x, y, z, sx, sy, sz, turn); }
        public void Solid(float x, float y, float z, float sx, float sy, float sz, Quaternion? turn = null) { var q = M.rotation * (turn ?? Quaternion.identity); Colliders.Add((M.MultiplyPoint3x4(new Vector3(x, y, z)), Vector3.Scale(new Vector3(sx, sy, sz), M.lossyScale), q)); }
        public void Tube(float x, float y, float z, float radius, float height, int colour, int sides = 8, float top = -1, Quaternion? turn = null)
        {
            if (top < 0) top = radius; if (Plain && radius < 0.3f) return;
            using (In(Matrix4x4.TRS(new Vector3(x, y, z), turn ?? Quaternion.identity, Vector3.one)))
                for (int i = 0; i < sides; i++)
                {
                    float p = i * Mathf.PI * 2 / sides, q = (i + 1) * Mathf.PI * 2 / sides; Vector3 a = new Vector3(Mathf.Sin(p), 0, Mathf.Cos(p)), b = new Vector3(Mathf.Sin(q), 0, Mathf.Cos(q)), up = Vector3.up * height / 2;
                    Quad(b * radius - up, b * top + up, a * top + up, a * radius - up, colour); if (top > 0) Tri(up, a * top + up, b * top + up, colour); Tri(-up, b * radius - up, a * radius - up, colour);
                }
        }
        public void Ball(float x, float y, float z, float sx, float sy, float sz, int colour, int sides = 8, int rings = 5)
        {
            if (Plain && sx < 0.5f) return;
            Vector3 P(int r, int i) { float a = Mathf.PI * r / rings, b = i * Mathf.PI * 2 / sides; return new Vector3(x + Mathf.Sin(a) * Mathf.Sin(b) * sx / 2, y + Mathf.Cos(a) * sy / 2, z + Mathf.Sin(a) * Mathf.Cos(b) * sz / 2); }
            for (int r = 0; r < rings; r++) for (int i = 0; i < sides; i++) { if (r > 0) Tri(P(r, i), P(r + 1, i + 1), P(r, i + 1), colour); Tri(P(r, i), P(r + 1, i), P(r + 1, i + 1), colour); }
        }
        public void Beam(Vector3 a, Vector3 b, float w, int colour, float d = -1) { var dir = b - a; Box((a.x + b.x) / 2, (a.y + b.y) / 2, (a.z + b.z) / 2, w, d < 0 ? w : d, dir.magnitude, colour, Quaternion.LookRotation(dir, Mathf.Abs(dir.normalized.y) > 0.99f ? Vector3.forward : Vector3.up)); }

        public Mesh Bake(string name)
        {
            var m = new Mesh { name = name, indexFormat = v.Count > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16 }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, uv);
            m.subMeshCount = glow.Count > 0 ? 2 : 1; m.SetTriangles(solid, 0); if (glow.Count > 0) m.SetTriangles(glow, 1); m.RecalculateBounds(); return m;
        }
        public bool Shines => glow.Count > 0;
        // Stamps everything drawn so far into another model.
        public void CopyTo(Kit to, Vector3 at, float turn, float scale = 1)
        {
            using (to.In(at, turn, scale))
            {
                int start = to.v.Count; for (int i = 0; i < v.Count; i++) { to.v.Add(to.M.MultiplyPoint3x4(v[i])); to.n.Add(to.M.MultiplyVector(n[i]).normalized); to.uv.Add(uv[i]); } foreach (int i in solid) to.solid.Add(start + i); foreach (int i in glow) to.glow.Add(start + i);
            }
        }

        // ---------- parts of buildings ----------
        // Walls stand on y = 0 with the front door towards +z.
        public struct Gap { public float X, Low, High, Wide; public Gap(float x, float low, float high, float wide) { X = x; Low = low; High = high; Wide = wide; } }
        public void Side(float length, float height, float thick, int colour, params Gap[] gaps)
        {
            float x = -length / 2; foreach (var g in gaps.OrderBy(g => g.X))
            {
                float a = g.X - g.Wide / 2, b = g.X + g.Wide / 2; if (a > x + 0.01f) Wall((x + a) / 2, height / 2, 0, a - x, height, thick, colour);
                if (g.Low > 0.01f) Wall(g.X, g.Low / 2, 0, g.Wide, g.Low, thick, colour); if (g.High < height - 0.01f) Wall(g.X, (g.High + height) / 2, 0, g.Wide, height - g.High, thick, colour); x = b;
            }
            if (x < length / 2 - 0.01f) Wall((x + length / 2) / 2, height / 2, 0, length / 2 - x, height, thick, colour);
        }
        // Timber on the outside of a wall whose face is at z = 0.
        public void Frame(float length, float low, float high, int colour, float spacing = 1.7f, bool brace = true, params Gap[] gaps)
        {
            bool Clear(float x, float w) => gaps.All(g => Mathf.Abs(x - g.X) > g.Wide / 2 + w);
            Box(0, low + 0.09f, 0.03f, length + 0.1f, 0.18f, 0.12f, colour); Box(0, high - 0.09f, 0.03f, length + 0.1f, 0.18f, 0.12f, colour);
            foreach (int s in new[] { -1, 1 }) Box(s * (length / 2 - 0.04f), (low + high) / 2, 0.03f, 0.2f, high - low, 0.13f, colour);
            int count = Mathf.Max(1, Mathf.RoundToInt(length / spacing)); for (int i = 1; i < count; i++) { float x = -length / 2 + length * i / count; if (Clear(x, 0.12f)) Box(x, (low + high) / 2, 0.025f, 0.14f, high - low, 0.1f, colour); }
            if (!brace) return; float reach = Mathf.Min(0.9f, length / 4); foreach (int s in new[] { -1, 1 }) if (Clear(s * (length / 2 - reach / 2), reach / 2)) Beam(new Vector3(s * (length / 2 - 0.1f), low + 0.2f, 0.02f), new Vector3(s * (length / 2 - reach), high - 0.2f, 0.02f), 0.12f, colour, 0.08f);
        }
        public void Window(float x, float y, float z, float w, float h, int frame = Timber, int shutter = Teal)
        {
            using (In(new Vector3(x, y, z)))
            {
                Box(0, 0, 0.01f, w + 0.16f, h + 0.16f, 0.08f, frame); Glow = true; Box(0, 0, 0.035f, w, h, 0.06f, Lit); Glow = false;
                Box(0, 0, 0.07f, 0.05f, h, 0.03f, frame); Box(0, 0, 0.07f, w, 0.05f, 0.03f, frame); Box(0, -h / 2 - 0.1f, 0.08f, w + 0.3f, 0.07f, 0.2f, frame);
                if (shutter >= 0) foreach (int s in new[] { -1, 1 }) { Box(s * (w * 0.75f + 0.09f), 0, 0.05f, w * 0.46f, h + 0.08f, 0.06f, shutter); Box(s * (w * 0.75f + 0.09f), h * 0.22f, 0.085f, w * 0.34f, 0.05f, 0.02f, frame); Box(s * (w * 0.75f + 0.09f), -h * 0.22f, 0.085f, w * 0.34f, 0.05f, 0.02f, frame); }
            }
        }
        public void Door(float x, float z, float w, float h, int colour = Brown, int frame = Timber)
        {
            Box(x, h / 2, z, w, h, 0.1f, colour); for (int i = 1; i < 4; i++) Box(x - w / 2 + w * i / 4, h / 2, z + 0.055f, 0.025f, h - 0.1f, 0.02f, frame);
            foreach (float y in new[] { 0.35f, h - 0.4f }) Box(x, y, z + 0.06f, w * 0.9f, 0.08f, 0.03f, Iron); Ball(x + w * 0.36f, h * 0.48f, z + 0.1f, 0.09f, 0.09f, 0.09f, Brass, 6, 4);
            foreach (int s in new[] { -1, 1 }) Box(x + s * (w / 2 + 0.08f), h / 2 + 0.05f, z, 0.16f, h + 0.1f, 0.18f, frame); Box(x, h + 0.09f, z, w + 0.36f, 0.18f, 0.2f, frame);
        }
        // Gabled roof, ridge along x, with overlapping courses and boarded ends.
        public void Roof(float hx, float hz, float eave, float rise, int colour, int gable, int trim = Timber, float over = 0.45f, int shade = -1, bool solid = true)
        {
            if (shade < 0) shade = colour; float slope = Mathf.Atan2(rise, hz) * Mathf.Rad2Deg, long_ = Mathf.Sqrt(rise * rise + hz * hz), run = long_ + over; const int rows = 5;
            foreach (int s in new[] { -1, 1 })
            {
                var q = Quaternion.Euler(s * slope, 0, 0); var down = q * new Vector3(0, 0, s); var up = q * Vector3.up; var top = new Vector3(0, eave + rise, 0);
                for (int i = 0; i < rows; i++) { var c = top + down * (run * (i + 0.5f) / rows) + up * (0.1f + i * 0.004f); Box(c.x, c.y, c.z, (hx + 0.35f) * 2, 0.1f, run / rows + 0.1f, i % 2 == 0 ? colour : shade, q * Quaternion.Euler(s * 3, 0, 0)); }
                if (solid) { var c = top + down * (run / 2) + up * 0.05f; Solid(c.x, c.y, c.z, (hx + 0.35f) * 2, 0.15f, run, q); }
                foreach (int e in new[] { -1, 1 }) { var a = top + new Vector3(e * (hx + 0.36f), -0.02f, 0); var b = a + down * run; Beam(a, b, 0.1f, trim, 0.24f); }
            }
            Box(0, eave + rise + 0.16f, 0, (hx + 0.4f) * 2, 0.16f, 0.26f, trim);
            foreach (int e in new[] { -1, 1 })
            {
                Vector3 a = new Vector3(e * hx, eave, -hz), b = new Vector3(e * hx, eave + rise, 0), c = new Vector3(e * hx, eave, hz); if (e > 0) Tri(a, b, c, gable); else Tri(c, b, a, gable);
                var o = Vector3.right * e * 0.03f; Box(e * (hx + 0.03f), eave + 0.06f, 0, 0.12f, 0.16f, hz * 2, trim); Beam(new Vector3(e * hx, eave, 0) + o, b + o, 0.13f, trim, 0.1f); if (rise > 1.5f) Beam(new Vector3(e * hx, eave + rise * 0.45f, -hz * 0.55f) + o, new Vector3(e * hx, eave + rise * 0.45f, hz * 0.55f) + o, 0.12f, trim, 0.1f);
                Vector3 i1 = a, i2 = b, i3 = c; if (e > 0) Tri(i3, i2, i1, gable); else Tri(i1, i2, i3, gable); // seen from inside too
            }
        }
        public void Chimney(float x, float z, float low, float high, int colour = Brick) { Box(x, (low + high) / 2, z, 0.7f, high - low, 0.7f, colour); Box(x, high, z, 0.9f, 0.16f, 0.9f, StoneDark); Box(x, high + 0.16f, z, 0.36f, 0.26f, 0.36f, Clay); for (float y = low + 0.5f; y < high - 0.2f; y += 0.62f) Box(x, y, z, 0.74f, 0.07f, 0.74f, Rust); }
        public void Plinth(float hx, float hz, float top = 0.16f, int colour = Stone) { Box(0, top / 2 - 0.6f, 0, hx * 2 + 0.3f, top + 1.2f, hz * 2 + 0.3f, colour); int m = Mathf.RoundToInt(hx * 1.6f); for (int i = 0; i < m; i++) foreach (int s in new[] { -1, 1 }) Box(-hx + (i + 0.5f) * hx * 2 / m, top - 0.13f, s * (hz + 0.16f), hx * 1.7f / m, 0.2f, 0.06f, (i + s) % 3 == 0 ? StoneDark : StoneLight); Solid(0, top / 2 - 0.6f, 0, hx * 2 + 0.3f, top + 1.2f, hz * 2 + 0.3f); }
        /// <summary>Where the doorsteps are: position of the outer edge, and width.</summary>
        public readonly List<Vector4> Steps = new List<Vector4>();
        public void Step(float x, float z, float w) { var edge = M.MultiplyPoint3x4(new Vector3(x, 0, z + 0.65f)); var way = M.MultiplyVector(Vector3.forward); if (way.z > .9f) Steps.Add(new Vector4(edge.x, edge.y, edge.z, w)); Wall(x, 0, z + 0.3f, w, 0.2f, 0.7f, StoneLight); }
        public void Sign(float x, float y, float z, int board, Action<Kit> mark) { Beam(new Vector3(x, y, z), new Vector3(x, y, z + 1), 0.07f, Iron); foreach (float d in new[] { 0.25f, 0.85f }) Beam(new Vector3(x, y, z + d), new Vector3(x, y - 0.22f, z + d), 0.025f, Iron); Box(x, y - 0.55f, z + 0.55f, 0.07f, 0.66f, 0.8f, board); Box(x, y - 0.2f, z + 0.55f, 0.1f, 0.06f, 0.86f, Timber); Box(x, y - 0.9f, z + 0.55f, 0.1f, 0.06f, 0.86f, Timber); foreach (int s in new[] { -1, 1 }) using (In(new Vector3(x + s * 0.05f, y - 0.55f, z + 0.55f), 90 * s)) mark(this); }
        public void Crate(float x, float y, float z, float s, int c = Plank) { Box(x, y + s / 2, z, s, s, s, c); foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) { Box(x + a * s * 0.46f, y + s / 2, z + b * s * 0.46f, s * 0.14f, s * 1.04f, s * 0.14f, Wood); Box(x, y + s / 2 + a * s * 0.46f, z + b * s * 0.47f, s, s * 0.12f, s * 0.12f, Wood); } }
        public void Barrel(float x, float y, float z, float r = 0.34f, float h = 0.95f) { Tube(x, y + h * 0.25f, z, r * 0.84f, h / 2, Oak, 9, r); Tube(x, y + h * 0.75f, z, r, h / 2, Oak, 9, r * 0.84f); foreach (float t in new[] { 0.16f, 0.84f }) Tube(x, y + h * t, z, r * 0.96f, 0.07f, Iron, 9); Tube(x, y + h + 0.01f, z, r * 0.76f, 0.02f, Plank, 9); }
        public void Sack(float x, float y, float z, int c = Sand) { Ball(x, y + 0.3f, z, 0.55f, 0.66f, 0.45f, c, 7, 5); Tube(x, y + 0.66f, z, 0.08f, 0.14f, c, 6, 0.14f); }
    }
}
