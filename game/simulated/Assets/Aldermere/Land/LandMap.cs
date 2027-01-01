using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Aldermere.Land
{
    public sealed class LandPath { public string Id, To; public float Width; public bool River; public Vector3[] Points; public float[] Along; /// <summary>How many of the points lie outside the city. The rest follow its streets, which are paved already.</summary>
        public int Drawn; public float DrawnLength => Along[Drawn - 1]; public Rect Box; public float Length => Along[Along.Length - 1]; }
    public sealed class LandPlace { public string Id, Name, Kind; public float Radius; public Vector3 At; }

    /// <summary>Where everything is on the full-size estate. Positions are true metres from Old Ford: x is east, z is north.</summary>
    public sealed class LandMap
    {
        public const int Across = 30, Down = 25, FarStep = 128;
        public const float Piece = 4000, Width = Across * Piece, Height = Down * Piece, Tallest = 6400;
        const int FarX = Across * FarStep + 1, FarZ = Down * FarStep + 1;
        public readonly List<LandPath> Paths = new List<LandPath>();
        public readonly Dictionary<string, LandPath> Roads = new Dictionary<string, LandPath>();
        public readonly Dictionary<string, LandPlace> Places = new Dictionary<string, LandPlace>();
        readonly ushort[] far = new ushort[FarX * FarZ];

        public LandMap(TextAsset heights, TextAsset paths)
        {
            System.Buffer.BlockCopy(heights.bytes, 0, far, 0, far.Length * 2);
            foreach (var line in paths.text.Split('\n'))
            {
                var f = line.TrimEnd('\r').Split(','); if (f.Length < 5) continue;
                if (f[0] == "place") { Places[f[1]] = new LandPlace { Id = f[1], Name = f[2], Radius = Num(f[3]), Kind = f[4], At = Points(f[5])[0] }; continue; }
                var p = new LandPath { River = f[0] == "river", Id = f[1], To = f[2], Width = Num(f[3]), Points = Points(f[4]) }; p.Drawn = f.Length > 5 ? int.Parse(f[5], CultureInfo.InvariantCulture) : p.Points.Length;
                p.Along = new float[p.Points.Length]; Vector3 lo = p.Points[0], hi = lo;
                for (int i = 1; i < p.Points.Length; i++) { Vector3 a = p.Points[i - 1], b = p.Points[i]; lo = Vector3.Min(lo, b); hi = Vector3.Max(hi, b); a.y = b.y = 0; p.Along[i] = p.Along[i - 1] + Vector3.Distance(a, b); }
                p.Box = Rect.MinMaxRect(lo.x, lo.z, hi.x, hi.z); Paths.Add(p); if (!p.River) Roads[p.Id] = p;
            }
        }
        static float Num(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        static Vector3[] Points(string s)
        {
            var a = s.Split(' '); var r = new Vector3[a.Length];
            for (int i = 0; i < a.Length; i++) { var q = a[i].Split(':'); r[i] = new Vector3(Num(q[0]), Num(q[1]), Num(q[2])); }
            return r;
        }

        public float Far(int x, int z) => far[Mathf.Clamp(z, 0, FarZ - 1) * FarX + Mathf.Clamp(x, 0, FarX - 1)] * (Tallest / 65535f);
        public void SetFar(int x, int z, float height) => far[z * FarX + x] = (ushort)Mathf.RoundToInt(Mathf.Clamp01(height / Tallest) * 65535);
        public byte[] FarBytes() { var b = new byte[far.Length * 2]; System.Buffer.BlockCopy(far, 0, b, 0, b.Length); return b; }

        /// <summary>Approximate ground height anywhere on the estate, even where the detailed land is not loaded.</summary>
        public float Ground(Vector3 at)
        {
            float x = (at.x + Width / 2) / Piece * FarStep, z = (at.z + Height / 2) / Piece * FarStep; int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
            return Mathf.Lerp(Mathf.Lerp(Far(i, j), Far(i + 1, j), x - i), Mathf.Lerp(Far(i, j + 1), Far(i + 1, j + 1), x - i), z - j);
        }
        public LandPlace PlaceAt(Vector3 at, float reach)
        {
            LandPlace best = null; float near = float.MaxValue;
            foreach (var p in Places.Values) { float d = new Vector2(at.x - p.At.x, at.z - p.At.z).magnitude - p.Radius * reach; if (d < 0 && d < near) { near = d; best = p; } }
            return best;
        }
        /// <summary>The whole road between two places. Roads join towns like the branches of a tree, so there is exactly one way.</summary>
        public LandPath Route(string from, string to)
        {
            var up = new List<string> { from }; while (Roads.TryGetValue(up[up.Count - 1], out var r)) up.Add(r.To);
            var down = new List<string>(); string at = to; while (!up.Contains(at)) { if (!Roads.TryGetValue(at, out var r)) return null; down.Add(at); at = r.To; }
            var points = new List<Vector3>();
            void Add(LandPath r, bool back) { for (int i = 0; i < r.Points.Length; i++) { var p = r.Points[back ? r.Points.Length - 1 - i : i]; if (points.Count == 0 || (points[points.Count - 1] - p).sqrMagnitude > 1) points.Add(p); } }
            for (int i = 0; up[i] != at; i++) Add(Roads[up[i]], false);
            for (int i = down.Count - 1; i >= 0; i--) Add(Roads[down[i]], true);
            if (points.Count < 2) return null;
            var path = new LandPath { Id = from, To = to, Points = points.ToArray(), Drawn = points.Count, Along = new float[points.Count] };
            for (int i = 1; i < points.Count; i++) { Vector3 a = points[i - 1], b = points[i]; a.y = b.y = 0; path.Along[i] = path.Along[i - 1] + Vector3.Distance(a, b); }
            return path;
        }
        public static Vector3 On(LandPath p, float along)
        {
            int i = System.Array.BinarySearch(p.Along, along); if (i < 0) i = ~i; i = Mathf.Clamp(i, 1, p.Points.Length - 1);
            return Vector3.Lerp(p.Points[i - 1], p.Points[i], Mathf.InverseLerp(p.Along[i - 1], p.Along[i], along));
        }
    }
}
