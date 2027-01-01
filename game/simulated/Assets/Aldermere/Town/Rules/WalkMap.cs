using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;

namespace Aldermere.Town
{
    // Everything solid at body height, on a grid of 25 centimetre squares. The editor stamps it from the real models of a settlement, so a stall, cart or wall
    // you add by hand is walked around too. Houses are not in the file: families build and pull them down, so the plan's own sites are stamped on top.
    public sealed class WalkMap
    {
        public const float Cell = .25f; const int Side = 64; // one tile is 16 metres
        readonly Dictionary<long, ulong[]> solid = new Dictionary<long, ulong[]>(); ulong[][] wide = new ulong[0][]; int left, low, across, up; // wide is a plain table, because it is asked millions of times
        public int Tiles => solid.Count;
        static long Key(int x, int z) => ((long)x << 32) ^ (uint)z;
        public static int At(float metres) => (int)Math.Floor(metres / Cell);
        static bool Get(Dictionary<long, ulong[]> map, int x, int z) => map.TryGetValue(Key(x >> 6, z >> 6), out var t) && (t[z & 63] >> (x & 63) & 1) != 0;
        static void Set(Dictionary<long, ulong[]> map, int x, int z)
        {
            long k = Key(x >> 6, z >> 6); if (!map.TryGetValue(k, out var t)) map[k] = t = new ulong[Side]; t[z & 63] |= 1ul << (x & 63);
        }
        public void Stamp(int x, int z) => Set(solid, x, z);
        public void Unstamp(int x, int z) { if (solid.TryGetValue(Key(x >> 6, z >> 6), out var t)) t[z & 63] &= ~(1ul << (x & 63)); }
        public bool Solid(float e, float n) => Get(solid, At(e), At(n));
        /// True when a body standing here touches nothing.
        public bool Clear(float e, float n) => !Shut((int)((e + 8192) * 4) - 32768, (int)((n + 8192) * 4) - 32768);
        bool Shut(int x, int z)
        {
            int i = (x >> 6) - left, j = (z >> 6) - low; if ((uint)i >= (uint)across || (uint)j >= (uint)up) return false; var t = wide[j * across + i]; return t != null && (t[z & 63] >> (x & 63) & 1) != 0;
        }

        public void Box(float e, float n, float turn, float hx, float hz)
        {
            float s = (float)Math.Sin(turn * Math.PI / 180), c = (float)Math.Cos(turn * Math.PI / 180), r = hx + hz;
            for (int x = At(e - r); x <= At(e + r); x++) for (int z = At(n - r); z <= At(n + r); z++)
            {
                float de = (x + .5f) * Cell - e, dn = (z + .5f) * Cell - n; if (Math.Abs(de * c - dn * s) <= hx && Math.Abs(de * s + dn * c) <= hz) Stamp(x, z);
            }
        }
        /// Widens everything by the width of a body. Call after stamping.
        public void Widen()
        {
            int right = int.MinValue, top = int.MinValue; left = low = int.MaxValue; foreach (var k in solid.Keys) { int x = (int)(k >> 32), z = (int)(uint)k; left = Math.Min(left, x - 1); right = Math.Max(right, x + 1); low = Math.Min(low, z - 1); top = Math.Max(top, z + 1); }
            across = solid.Count == 0 ? 0 : right - left + 1; up = solid.Count == 0 ? 0 : top - low + 1; wide = new ulong[across * up][];
            void Mark(int x, int z) { int k = ((z >> 6) - low) * across + (x >> 6) - left; var t = wide[k] ?? (wide[k] = new ulong[Side]); t[z & 63] |= 1ul << (x & 63); }
            foreach (var pair in solid)
            {
                int tx = (int)(pair.Key >> 32), tz = (int)(uint)pair.Key; for (int j = 0; j < Side; j++)
                {
                    ulong row = pair.Value[j]; if (row == 0) continue;
                    for (int i = 0; i < Side; i++) if ((row >> i & 1) != 0) for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) Mark(tx * Side + i + a, tz * Side + j + b);
                }
            }
        }

        /// Closed shapes such as a tower or a plinth are only an outline on this map. Fills every pocket smaller than this many square metres that nobody can walk into, unless somebody has a place there.
        public int Fill(float largest, List<float[]> used)
        {
            Widen(); if (across == 0) return 0; int w = across * Side, h = up * Side, x0 = left * Side, z0 = low * Side, filled = 0; var seen = new bool[w * h]; var next = new Stack<int>(); var found = new List<int>();
            var keep = new HashSet<int>(); foreach (var p in used) for (int a = -4; a <= 4; a++) for (int b = -4; b <= 4; b++) { int x = At(p[0]) + a - x0, z = At(p[1]) + b - z0; if (x >= 0 && z >= 0 && x < w && z < h) keep.Add(z * w + x); }
            for (int start = 0; start < seen.Length; start++)
            {
                if (seen[start] || Shut(x0 + start % w, z0 + start / w)) continue; found.Clear(); bool open = false; seen[start] = true; next.Push(start);
                while (next.Count > 0)
                {
                    int i = next.Pop(), x = i % w, z = i / w; if (found.Count * Cell * Cell > largest || x == 0 || z == 0 || x == w - 1 || z == h - 1 || keep.Contains(i)) open = true; else found.Add(i);
                    if (x > 0) Reach(i - 1); if (x < w - 1) Reach(i + 1); if (z > 0) Reach(i - w); if (z < h - 1) Reach(i + w);
                }
                if (open) continue; filled++; foreach (int i in found) Stamp(x0 + i % w, z0 + i / w);
            }
            return filled;
            void Reach(int i) { if (seen[i] || Shut(x0 + i % w, z0 + i / w)) return; seen[i] = true; next.Push(i); }
        }

        // ---------- files ----------
        public void Save(string path)
        {
            using (var f = File.Create(path)) using (var z = new DeflateStream(f, CompressionMode.Compress)) using (var w = new BinaryWriter(z))
            {
                var keys = new List<long>(solid.Keys); keys.Sort(); w.Write(keys.Count); foreach (var k in keys) { w.Write(k); foreach (var row in solid[k]) w.Write(row); }
            }
        }
        public static WalkMap Load(string path)
        {
            var m = new WalkMap(); if (!File.Exists(path)) return m;
            using (var f = File.OpenRead(path)) using (var z = new DeflateStream(f, CompressionMode.Decompress)) using (var r = new BinaryReader(z))
                for (int n = r.ReadInt32(); n > 0; n--) { long k = r.ReadInt64(); var t = new ulong[Side]; for (int i = 0; i < Side; i++) t[i] = r.ReadUInt64(); m.solid[k] = t; }
            return m;
        }
        public WalkMap Copy() { var m = new WalkMap(); foreach (var p in solid) m.solid[p.Key] = (ulong[])p.Value.Clone(); return m; }

        // ---------- finding a way ----------
        // Steps through exactly the squares a straight line touches, so part of an open line is always open too.
        struct Ray
        {
            readonly float e, n, de, dn; readonly int sx, sz; readonly double ax, az; double nx, nz; int left; public int X, Z; public float T0, T1; bool begun;
            public Ray(float e, float n, float e2, float n2)
            {
                this.e = e; this.n = n; de = e2 - e; dn = n2 - n; X = At(e); Z = At(n); int bx = At(e2), bz = At(n2); left = Math.Abs(bx - X) + Math.Abs(bz - Z); sx = bx > X ? 1 : -1; sz = bz > Z ? 1 : -1;
                ax = bx == X ? 1e9 : Math.Abs(Cell / (double)de); az = bz == Z ? 1e9 : Math.Abs(Cell / (double)dn);
                nx = bx == X ? 1e9 : ((X + (sx > 0 ? 1 : 0)) * (double)Cell - e) / de; nz = bz == Z ? 1e9 : ((Z + (sz > 0 ? 1 : 0)) * (double)Cell - n) / dn; T0 = T1 = 0; begun = false;
            }
            public bool Next()
            {
                if (!begun) { begun = true; T1 = left == 0 ? 1 : (float)Math.Min(1, Math.Min(nx, nz)); return true; }
                if (left-- <= 0) return false; T0 = T1; if (nx < nz) { nx += ax; X += sx; } else { nz += az; Z += sz; } T1 = left == 0 ? 1 : (float)Math.Min(1, Math.Min(nx, nz)); return true;
            }
            public float E => e + de * (T0 + T1) / 2; public float N => n + dn * (T0 + T1) / 2;
        }
        public bool Line(float e, float n, float e2, float n2) { var ray = new Ray(e, n, e2, n2); while (ray.Next()) if (Shut(ray.X, ray.Z)) return false; return true; }
        /// The nearest place to stand, or false when there is none within reach. Behind, when given, prefers one direction.
        public bool Nearest(ref float e, ref float n, float reach, float behindE = 0, float behindN = 0)
        {
            if (Clear(e, n)) return true; int cx = At(e), cz = At(n), r = (int)(reach / Cell); float best = float.MaxValue, be = 0, bn = 0;
            for (int x = -r; x <= r; x++) for (int z = -r; z <= r; z++)
            {
                if (x * x + z * z > r * r || Shut(cx + x, cz + z)) continue; float a = (cx + x + .5f) * Cell, b = (cz + z + .5f) * Cell, d = TownPlan.Gap(a, b, e, n) - .6f * ((a - e) * behindE + (b - n) * behindN); if (d < best) { best = d; be = a; bn = b; }
            }
            if (best == float.MaxValue) return false; e = be; n = bn; return true;
        }

        const int Most = 400;
        // One workspace per thread is reused for every search.
        sealed class Work
        {
            public readonly float[] Cost = new float[Most * Most]; public readonly int[] From = new int[Most * Most], Mark = new int[Most * Most], Closed = new int[Most * Most]; public int Round; float[] ranks = new float[4096]; int[] cells = new int[4096]; public int Count; public string Note = "";
            public void Push(float rank, int cell)
            {
                if (Count == cells.Length) { Array.Resize(ref ranks, Count * 2); Array.Resize(ref cells, Count * 2); }
                int i = Count++; while (i > 0) { int p = (i - 1) >> 1; if (ranks[p] <= rank) break; ranks[i] = ranks[p]; cells[i] = cells[p]; i = p; } ranks[i] = rank; cells[i] = cell;
            }
            public int Pop()
            {
                int top = cells[0]; Count--; if (Count == 0) return top; float rank = ranks[Count]; int cell = cells[Count]; for (int i = 0; ;)
                { int a = 2 * i + 1; if (a >= Count) { ranks[i] = rank; cells[i] = cell; break; } if (a + 1 < Count && ranks[a + 1] < ranks[a]) a++; if (rank <= ranks[a]) { ranks[i] = rank; cells[i] = cell; break; } ranks[i] = ranks[a]; cells[i] = cells[a]; i = a; }
                return top;
            }
        }
        [ThreadStatic] static Work mine; static Work Mine => mine ??= new Work();
        /// Corner points of a short way round whatever stands between, without the two ends. Null when there is no way within about 45 metres.
        public List<float[]> Find(float e, float n, float e2, float n2, Func<float, float, bool> wet = null, Func<float, float, bool> free = null)
        {
for (int margin = 24; ; margin *= 3) { var way = Search(e, n, e2, n2, wet, free, margin, out bool whole); if (way != null || whole || margin > 60) return way; }
        }
        List<float[]> Search(float e, float n, float e2, float n2, Func<float, float, bool> wet, Func<float, float, bool> free, int margin, out bool whole)
        {
            int ax = At(e), az = At(n), bx = At(e2), bz = At(n2), x0 = Math.Min(ax, bx) - margin, z0 = Math.Min(az, bz) - margin, w = Math.Max(ax, bx) + margin - x0 + 1, h = Math.Max(az, bz) + margin - z0 + 1; whole = false;
            if (Math.Max(ax, bx) - Math.Min(ax, bx) >= Most - 8 || Math.Max(az, bz) - Math.Min(az, bz) >= Most - 8) { whole = true; return null; }
            if (w > Most) { x0 += (w - Most) / 2; w = Most; whole = true; } if (h > Most) { z0 += (h - Most) / 2; h = Most; whole = true; }
            var work = Mine; int round = ++work.Round; work.Count = 0; var cost = work.Cost; var from = work.From; var mark = work.Mark; var closed = work.Closed; int start = (az - z0) * Most + ax - x0, goal = (bz - z0) * Most + bx - x0; if (ax - x0 < 0 || az - z0 < 0 || bx - x0 < 0 || bz - z0 < 0) return null;
            bool Wall(int x, int z) => Shut(x, z) && (free == null || !free((x + .5f) * Cell, (z + .5f) * Cell));
            float Rank(int c) { int dx = Math.Abs(c % Most + x0 - bx), dz = Math.Abs(c / Most + z0 - bz); return Math.Max(dx, dz) + .414f * Math.Min(dx, dz); }
            mark[start] = round; cost[start] = 0; from[start] = -1; work.Push(Rank(start), start); bool found = false;
            while (work.Count > 0)
            {
                int c = work.Pop(); if (closed[c] == round) continue; closed[c] = round; if (c == goal) { found = true; break; } int cx = c % Most, cz = c / Most;
                for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++)
                {
                    if (a == 0 && b == 0) continue; int x = cx + a, z = cz + b; if (x < 0 || z < 0 || x >= w || z >= h) continue; int to = z * Most + x; if (closed[to] == round) continue;
                    if (to != goal && Wall(x + x0, z + z0)) continue; if (a != 0 && b != 0 && (Wall(cx + a + x0, cz + z0) || Wall(cx + x0, cz + b + z0))) continue;
                    if (wet != null && wet((x + x0 + .5f) * Cell, (z + z0 + .5f) * Cell)) continue;
                    // A little room to spare is worth a slightly longer way.
                    float step = a != 0 && b != 0 ? 1.414f : 1; if (Shut(x + x0 + 1, z + z0) || Shut(x + x0 - 1, z + z0) || Shut(x + x0, z + z0 + 1) || Shut(x + x0, z + z0 - 1)) step *= 1.35f;
                    float total = cost[c] + step; if (mark[to] == round && cost[to] <= total) continue; mark[to] = round; cost[to] = total; from[to] = c; work.Push(total + Rank(to), to);
                }
            }
            if (!found) return null; var cells = new List<float[]> { new[] { e2, n2 } }; for (int c = from[goal]; c >= 0 && c != start; c = from[c]) cells.Add(new[] { (c % Most + x0 + .5f) * Cell, (c / Most + z0 + .5f) * Cell }); cells.Add(new[] { e, n }); cells.Reverse();
            // Pull the string tight.
            var way = new List<float[]>(); int i = 0; while (i < cells.Count - 1) { int j = Math.Min(cells.Count - 1, i + 60); while (j > i + 1 && !Line(cells[i][0], cells[i][1], cells[j][0], cells[j][1])) j -= j - i > 12 ? 3 : 1; if (j <= i) j = i + 1; if (j < cells.Count - 1) way.Add(cells[j]); i = j; }
            return way;
        }

        /// Leads a finished walk around everything solid it crosses. Free says which stretches may pass, such as the walker's own doorway. False when there is no way.
        public static string Note { get => Mine.Note; private set => Mine.Note = value; } static string sn0(float e, float n) => e.ToString("0.0") + "," + n.ToString("0.0");
        public bool Clean(List<float[]> way, Func<float, float, bool> free, Func<float, float, bool> wet = null)
        {
            int seen = 0; for (int guard = 0; guard < 40; guard++) // everything before this corner is known to be open
            {
                // the first bad stretch: from the last open square before it to the first open one after it
                int si = -1, ei = -1; float se = 0, sn = 0, ee = 0, en = 0; bool bad = false; float ge = way[seen][0], gn = way[seen][1], we = 0, wn = 0; int gi = seen, wi = -1;
                for (int i = seen; i + 1 < way.Count && ei < 0; i++)
                {
                    float[] a = way[i], b = way[i + 1]; var ray = new Ray(a[0], a[1], b[0], b[1]); while (ray.Next())
                    {
                        if (Shut(ray.X, ray.Z) && !free((ray.X + .5f) * Cell, (ray.Z + .5f) * Cell)) { if (!bad) { bad = true; si = gi; se = ge; sn = gn; } }
                        else if (bad && wet != null && wet(ray.E, ray.N)) { if (wi < 0) { wi = i; we = ray.E; wn = ray.N; } } // open, but it is water: rejoin on dry ground
                        else { if (bad) { ei = i; ee = ray.E; en = ray.N; break; } ge = ray.E; gn = ray.N; gi = i; }
                    }
                }
                if (!bad) return true; if (ei < 0 && wi >= 0) { ei = wi; ee = we; en = wn; } if (ei < 0) { Note = "end blocked at " + sn0(se, sn); return false; }
                // Rejoin a little further on when that is open, so that nobody hugs the far corner.
                var round = Find(se, sn, ee, en, wet, free); if (round == null) { Note = "no way " + sn0(se, sn) + " to " + sn0(ee, en) + (wet != null && (wet(se, sn) || wet(ee, en)) ? " wet" : ""); return false; }
                way.RemoveRange(si + 1, ei - si); way.Insert(si + 1, new[] { ee, en }); way.InsertRange(si + 1, round); way.Insert(si + 1, new[] { se, sn });
                seen = si;
            }
            Note = "too many corners"; return false;
        }
    }
}
