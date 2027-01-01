using System; using System.Collections.Generic; using System.IO; using System.IO.Compression; using System.Threading.Tasks; using UnityEngine; using Aldermere.Town.Editing;
// A plain software renderer: sun with shadows, sky light, edges smoothed by drawing at twice the size.
sealed class Scene
{
    public readonly List<Vector3> P = new List<Vector3>(); public readonly List<Vector3> N = new List<Vector3>(); public readonly List<int> C = new List<int>();
    public bool Dark;
    public static int Colour(int c) => Swatches.Rgb[c / 10 * 8 + c % 10];
    public void Add(Mesh m, Vector3 at, float turn, float clip = 1e9f)
    {
        var q = Quaternion.Euler(0, turn, 0); foreach (var t in m.T.Values) for (int i = 0; i < t.Count; i += 3) { if (m.V[t[i]].y > clip || m.V[t[i + 1]].y > clip || m.V[t[i + 2]].y > clip) { Cut(m, t[i], t[i + 1], t[i + 2], at, q, clip); continue; } var u = m.U[t[i]]; int col = Colour((int)(u.x * 8) + 10 * (int)((1 - u.y) * 8)); for (int k = 0; k < 3; k++) P.Add(at + q * m.V[t[i + k]]); N.Add(q * m.N[t[i]]); C.Add(col); }
    }
    void Cut(Mesh m, int a, int b, int c, Vector3 at, Quaternion q, float clip)
    {
        var inp = new[] { m.V[a], m.V[b], m.V[c] }; var o = new List<Vector3>(); for (int i = 0; i < 3; i++) { var p = inp[i]; var r = inp[(i + 1) % 3]; if (p.y <= clip) o.Add(p); if (p.y <= clip != r.y <= clip) o.Add(p + (r - p) * ((clip - p.y) / (r.y - p.y))); }
        var u = m.U[a]; int col = Colour((int)(u.x * 8) + 10 * (int)((1 - u.y) * 8)); for (int i = 1; i + 1 < o.Count; i++) { P.Add(at + q * o[0]); P.Add(at + q * o[i]); P.Add(at + q * o[i + 1]); N.Add(q * m.N[a]); C.Add(col); }
    }
    public void Tri(Vector3 a, Vector3 b, Vector3 c, int rgb) { P.Add(a); P.Add(b); P.Add(c); N.Add(Vector3.Cross(b - a, c - a).normalized); C.Add(rgb); }
    public void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int rgb) { Tri(a, b, c, rgb); Tri(a, c, d, rgb); }

    static readonly Vector3 sun = new Vector3(-.52f, .68f, .52f).normalized; float[] shade; Vector3 sx, sy, sc; float ss; const int SN = 2600;
    public void Shadows()
    {
        sx = Vector3.Cross(Vector3.up, sun).normalized; sy = Vector3.Cross(sun, sx); Vector3 lo = new Vector3(1e9f, 1e9f, 1e9f), hi = -lo; foreach (var p in P) { if (MathF.Abs(p.x) > 900) continue; var q = new Vector3(Vector3.Dot(p, sx), Vector3.Dot(p, sy), 0); lo = Vector3.Min(lo, q); hi = Vector3.Max(hi, q); } sc = (lo + hi) / 2; ss = MathF.Max(hi.x - lo.x, hi.y - lo.y) / 2 + 1; shade = new float[SN * SN]; Array.Fill(shade, -1e9f);
        for (int i = 0; i < P.Count; i += 3) { Vector3 a = S(P[i]), b = S(P[i + 1]), c = S(P[i + 2]); Fill(a, b, c, SN, SN, 0, SN, (x, y, z) => { int k = y * SN + x; if (z > shade[k]) shade[k] = z; }); }
    }
    Vector3 S(Vector3 p) => new Vector3((Vector3.Dot(p, sx) - sc.x) / ss * SN / 2 + SN / 2, (Vector3.Dot(p, sy) - sc.y) / ss * SN / 2 + SN / 2, Vector3.Dot(p, sun));
    static void Fill(Vector3 a, Vector3 b, Vector3 c, int w, int h, int from, int to, Action<int, int, float> put)
    {
        float area = (b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x); if (MathF.Abs(area) < 1e-6f) return; int x0 = Math.Max(0, (int)MathF.Min(a.x, MathF.Min(b.x, c.x))), x1 = Math.Min(w - 1, (int)MathF.Max(a.x, MathF.Max(b.x, c.x)) + 1), y0 = Math.Max(from, (int)MathF.Min(a.y, MathF.Min(b.y, c.y))), y1 = Math.Min(to - 1, (int)MathF.Max(a.y, MathF.Max(b.y, c.y)) + 1);
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float px = x + .5f, py = y + .5f, u = ((b.x - px) * (c.y - py) - (b.y - py) * (c.x - px)) / area, v = ((c.x - px) * (a.y - py) - (c.y - py) * (a.x - px)) / area, t = 1 - u - v; if (u < 0 || v < 0 || t < 0) continue; put(x, y, u * a.z + v * b.z + t * c.z); }
    }
    bool Lit(Vector3 p, Vector3 n) { var s = S(p + n * (.05f + ss * .0008f)); int hit = 0; for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++) { int x = (int)s.x + i, y = (int)s.y + j; if (x < 0 || y < 0 || x >= SN || y >= SN || shade[y * SN + x] <= s.z + .04f + ss * .0012f) hit++; } return hit > 4; }
    public byte[] Render(Vector3 eye, Vector3 at, float fov, int w, int h, float ortho = 0)
    {
        int W = w * 2, H = h * 2; var f = (at - eye).normalized; var r = Vector3.Cross(MathF.Abs(f.y) > .999f ? Vector3.forward : Vector3.up, f).normalized; var u = Vector3.Cross(f, r); float k = H / 2f / MathF.Tan(fov * Mathf.Deg2Rad / 2); var z = new float[W * H]; Array.Fill(z, 1e9f); var id = new int[W * H]; Array.Fill(id, -1); var cam = new Vector3[P.Count]; const float near = .08f;
        for (int i = 0; i < P.Count; i++) { var d = P[i] - eye; cam[i] = new Vector3(Vector3.Dot(d, r), Vector3.Dot(d, u), Vector3.Dot(d, f)); }
        Vector3 Scr(Vector3 c) => ortho > 0 ? new Vector3(W / 2f + c.x / ortho * H / 2, H / 2f - c.y / ortho * H / 2, c.z) : new Vector3(W / 2f + c.x / c.z * k, H / 2f - c.y / c.z * k, 1 / c.z); int bands = Math.Max(2, Environment.ProcessorCount / 2);
        Parallel.For(0, bands, new ParallelOptions { MaxDegreeOfParallelism = bands }, band =>
        {
            int from = H * band / bands, to = H * (band + 1) / bands; var poly = new List<Vector3>(); for (int i = 0; i < P.Count; i += 3)
            {
                if (Vector3.Dot(N[i / 3], ortho > 0 ? -f : eye - P[i]) <= 0) continue; poly.Clear(); for (int e = 0; e < 3; e++) { var a = cam[i + e]; var b = cam[i + (e + 1) % 3]; if (ortho > 0 || a.z > near) poly.Add(a); if (ortho <= 0 && a.z > near != b.z > near) poly.Add(a + (b - a) * ((near - a.z) / (b.z - a.z))); }
                for (int e = 1; e + 1 < poly.Count; e++) { int tri = i / 3; Fill(Scr(poly[0]), Scr(poly[e]), Scr(poly[e + 1]), W, H, from, to, (x, y, d) => { float depth = ortho > 0 ? d : 1 / d; int q = y * W + x; if (depth < z[q]) { z[q] = depth; id[q] = tri; } }); }
            }
        });
        var big = new float[W * H * 3]; Parallel.For(0, H, y =>
        {
            for (int x = 0; x < W; x++)
            {
                int q = y * W + x; float cr, cg, cb; if (id[q] < 0) { float t = (float)y / H; cr = .52f + .25f * t; cg = .72f + .14f * t; cb = .93f; }
                else
                {
                    int t = id[q]; float cx = (x + .5f - W / 2f) / k, cy = (H / 2f - y - .5f) / k; var p = ortho > 0 ? eye + r * ((x + .5f - W / 2f) * ortho * 2 / H) + u * ((H / 2f - y - .5f) * ortho * 2 / H) + f * z[q] : eye + (r * cx + u * cy + f) * z[q]; var n = N[t]; float day = MathF.Max(0, Vector3.Dot(n, sun)); if (day > 0 && !Lit(p, n)) day = 0; float sky = .5f + .5f * n.y, l = .38f + .2f * sky; if (Dark) { l *= .42f; day *= .1f; } if (C[t] >> 24 != 0) { l = (.9f + .1f * n.y + .12f * n.x) * 1.15f; day = 0; } float R = l * .96f + day * .72f, G = l + day * .68f, B = l * 1.1f + day * .58f; int c = C[t]; cr = (c >> 16 & 255) / 255f * R; cg = (c >> 8 & 255) / 255f * G; cb = (c & 255) / 255f * B; float mist = ortho > 0 ? 0 : MathF.Min(.35f, z[q] / 1400); cr += (.75f - cr) * mist; cg += (.84f - cg) * mist; cb += (.95f - cb) * mist;
                }
                big[q * 3] = cr; big[q * 3 + 1] = cg; big[q * 3 + 2] = cb;
            }
        });
        var px = new byte[w * h * 3]; for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int c = 0; c < 3; c++) { int q = (y * 2 * W + x * 2) * 3 + c; px[(y * w + x) * 3 + c] = (byte)Math.Clamp((big[q] + big[q + 3] + big[q + W * 3] + big[q + W * 3 + 3]) / 4 * 255, 0, 255); }
        return px;
    }
    public static void Png(string path, byte[] rgb, int w, int h)
    {
        using var f = File.Create(path); f.Write(new byte[] { 137, 80, 78, 71, 13, 10, 26, 10 }); byte[] B(int v) => new[] { (byte)(v >> 24), (byte)(v >> 16), (byte)(v >> 8), (byte)v }; void Chunk(string t, byte[] d) { f.Write(B(d.Length)); var all = new byte[d.Length + 4]; for (int i = 0; i < 4; i++) all[i] = (byte)t[i]; d.CopyTo(all, 4); f.Write(all); uint c = 0xffffffff; foreach (var x in all) { c ^= x; for (int i = 0; i < 8; i++) c = (c & 1) != 0 ? c >> 1 ^ 0xedb88320 : c >> 1; } f.Write(B((int)~c)); }
        var head = new byte[13]; B(w).CopyTo(head, 0); B(h).CopyTo(head, 4); head[8] = 8; head[9] = 2; Chunk("IHDR", head); var m = new MemoryStream(); using (var z = new ZLibStream(m, CompressionLevel.Fastest, true)) for (int y = 0; y < h; y++) { z.WriteByte(0); z.Write(rgb, y * w * 3, w * 3); } Chunk("IDAT", m.ToArray()); Chunk("IEND", new byte[0]);
    }
}
