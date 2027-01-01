using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Aldermere.Land;
using UnityEditor;
using UnityEngine;

namespace Aldermere.Town.Editing
{
    // Plans every settlement outside the city: the estate's real roads become its streets, lanes are added until each household has a house,
    // and every place gets the work and landmarks its own notes describe. Positions are metres from the settlement's centre. The land is only read.
    public static class EstateLayout
    {
        public sealed class Lot { public string Id, Model, Role, Label; public float E, N, Turn, Hx, Hz, Wide, Deep; }
        public sealed class Node { public string Id; public float E, N; }
        public sealed class Way { public Node A, B; public float W; public bool Out; }
        public sealed class Area
        {
            public string Id, Name, Kind, Role; public float R, E, N; public int Homes; public Dictionary<string, int> Jobs = new Dictionary<string, int>();
            public List<Lot> Lots = new List<Lot>(); internal List<Node> Nodes = new List<Node>(); internal List<Way> Ways = new List<Way>(); public List<float[]> Water = new List<float[]>(); public string Parent = "C01", Burial = "Burial ground";
            internal int Count(string job) => Jobs.TryGetValue(job, out int n) ? n : 0;
        }
        // half width and half depth of everything that can be placed
        public static readonly Dictionary<string, float[]> Size = new Dictionary<string, float[]>
        {
            ["VillageHall"] = new[] { 6.6f, 4.9f }, ["Chapel"] = new[] { 4.6f, 8f }, ["Inn"] = new[] { 5f, 5 }, ["Windmill"] = new[] { 3.4f, 3.4f }, ["Mill"] = new[] { 5f, 6 }, ["ThreshingFloor"] = new[] { 5.2f, 5 }, ["Granary"] = new[] { 4f, 3.6f },
            ["SheepFold"] = new[] { 8f, 6 }, ["HayBarn"] = new[] { 6.2f, 4.2f }, ["Haystack"] = new[] { 1.8f, 1.8f }, ["Dairy"] = new[] { 4.6f, 3.8f }, ["PressHouse"] = new[] { 5f, 4 }, ["Brewery"] = new[] { 5.6f, 4.6f }, ["CharcoalKiln"] = new[] { 2.6f, 2.6f },
            ["SawYard"] = new[] { 6f, 4.6f }, ["MasonYard"] = new[] { 6f, 4.6f }, ["MineHead"] = new[] { 5f, 5 }, ["AssayYard"] = new[] { 7f, 5.2f }, ["Smelter"] = new[] { 4.6f, 4.6f }, ["CustomsHall"] = new[] { 8f, 6 }, ["SaltPans"] = new[] { 10f, 7 },
            ["Pier"] = new[] { 2.6f, 10 }, ["BoatShed"] = new[] { 5f, 6 }, ["DryingRacks"] = new[] { 4.2f, 2.4f }, ["FishWeir"] = new[] { 6f, 5 }, ["Watchtower"] = new[] { 2.6f, 2.6f }, ["Beacon"] = new[] { 2.4f, 2.4f }, ["BridgePost"] = new[] { 3.4f, 1.2f },
            ["Hospice"] = new[] { 8f, 6 }, ["FloodRefuge"] = new[] { 7f, 5 }, ["BurialGround"] = new[] { 9f, 7 }, ["StoneCourt"] = new[] { 8f, 8 }, ["Shrine"] = new[] { 1.8f, 1.8f }, ["WashPool"] = new[] { 5f, 4 }, ["BellPool"] = new[] { 5f, 4 },
            ["DyeYard"] = new[] { 5f, 4 }, ["Pens"] = new[] { 9f, 7 }, ["DeepWell"] = new[] { 2.6f, 2.6f }, ["Barn"] = new[] { 7.5f, 5 }, ["Warehouse"] = new[] { 8f, 6 }, ["Stable"] = new[] { 6.5f, 4 }, ["Guardhouse"] = new[] { 3f, 3.2f }, ["OpenForge"] = new[] { 5f, 4 },
            ["WeavingShed"] = new[] { 6f, 4 }, ["Bakery"] = new[] { 4.5f, 4.5f }, ["School"] = new[] { 7f, 5 }, ["ShopHouse"] = new[] { 4f, 4.2f }, ["Clinic"] = new[] { 5f, 4.5f }, ["CourtHall"] = new[] { 10f, 7.5f }, ["LanternHouse"] = new[] { 7f, 6.5f }, ["GuildHall"] = new[] { 7f, 5.5f },
            ["Temple"] = new[] { 8f, 15 }, ["Well"] = new[] { 1.4f, 1.4f }, ["Cross"] = new[] { 7f, 7 }, ["Statue"] = new[] { 7f, 7 }, ["Bench"] = new[] { .9f, .3f }, ["StallA"] = new[] { 1.9f, 1.3f }, ["Workshop"] = new[] { 5f, 4 }
        };
        static readonly HashSet<string> Flat = new HashSet<string> { "Cross", "Statue", "StoneCourt", "BurialGround", "SaltPans", "Pens", "SheepFold" };
        static readonly CultureInfo Plain = CultureInfo.InvariantCulture; static string F(float f) => f.ToString("0.###", Plain);
        const string Out = "Assets/StreamingAssets/Estate", Town = "Assets/StreamingAssets/Town", Notes = "../../research_notes/Aldermere world design/";

        // ---------- the land, read one piece at a time ----------
        static readonly Dictionary<int, TerrainData> shapes = new Dictionary<int, TerrainData>();
        public static float Height(float e, float n)
        {
            int x = Mathf.Clamp((int)((e + LandMap.Width / 2) / LandMap.Piece), 0, LandMap.Across - 1), z = Mathf.Clamp((int)((n + LandMap.Height / 2) / LandMap.Piece), 0, LandMap.Down - 1), k = z * LandMap.Across + x;
            if (!shapes.TryGetValue(k, out var d) || d == null) shapes[k] = d = AssetDatabase.LoadAssetAtPath<TerrainData>("Assets/Aldermere/Land/Shapes/Land_" + x + "_" + z + ".asset");
            return d.GetInterpolatedHeight((e + LandMap.Width / 2 - x * LandMap.Piece) / LandMap.Piece, (n + LandMap.Height / 2 - z * LandMap.Piece) / LandMap.Piece);
        }
        public static void Forget() { shapes.Clear(); EditorUtility.UnloadUnusedAssetsImmediate(); }

        // ---------- one settlement at a time ----------
        static Area a; static uint seed; static HashSet<Way> track;
        static float H(float e, float n) => Height(a.E + e, a.N + n);
        static float Rnd() { seed = seed * 1664525u + 1013904223u; return (seed >> 8 & 0xffff) / 65536f; }
        static float Rnd(float lo, float hi) => lo + (hi - lo) * Rnd();
        static float Gap(float e, float n, float e2, float n2) => Mathf.Sqrt((e - e2) * (e - e2) + (n - n2) * (n - n2));

        static bool Wet(float e, float n, float bank) { foreach (var w in a.Water) if (ToLine(e, n, w[0], w[1], w[2], w[3]) < w[4] + bank) return true; return false; }
        static float ToLine(float e, float n, float x0, float z0, float x1, float z1) { float x = x1 - x0, z = z1 - z0, l = x * x + z * z, t = l < .01f ? 0 : Mathf.Clamp01(((e - x0) * x + (n - z0) * z) / l); return Gap(e, n, x0 + x * t, z0 + z * t); }

        static Node NodeAt(float e, float n, float near = 5)
        {
            Node best = null; float d = near; foreach (var q in a.Nodes) { float g = Gap(e, n, q.E, q.N); if (g < d) { d = g; best = q; } } if (best != null) return best;
            best = new Node { Id = "n" + a.Nodes.Count, E = e, N = n }; a.Nodes.Add(best); return best;
        }
        static void Link(Node p, Node q, float w, bool outer = false) { if (p == q || a.Ways.Any(x => x.A == p && x.B == q || x.A == q && x.B == p)) return; a.Ways.Add(new Way { A = p, B = q, W = w, Out = outer }); }
        // The closest point on any street, made into a corner there so a new lane can start from it.
        static Node Junction(float e, float n, float reach)
        {
            Way best = null; float d = reach, at = 0; foreach (var w in a.Ways) { float g = ToLine(e, n, w.A.E, w.A.N, w.B.E, w.B.N); if (g < d) { d = g; best = w; } } if (best == null) return null;
            float x = best.B.E - best.A.E, z = best.B.N - best.A.N, l = Mathf.Sqrt(x * x + z * z); at = Mathf.Clamp01(((e - best.A.E) * x + (n - best.A.N) * z) / (l * l)); if (at * l < 5) return best.A; if ((1 - at) * l < 5) return best.B;
            var mid = new Node { Id = "n" + a.Nodes.Count, E = best.A.E + x * at, N = best.A.N + z * at }; a.Nodes.Add(mid); var end = best.B; best.B = mid; a.Ways.Add(new Way { A = mid, B = end, W = best.W, Out = best.Out }); return mid;
        }
        static bool Crosses(float e0, float n0, float e1, float n1, float bank) { float l = Gap(e0, n0, e1, n1); int k = Mathf.CeilToInt(l / 4) + 1; for (int i = 0; i <= k; i++) if (Wet(Mathf.Lerp(e0, e1, (float)i / k), Mathf.Lerp(n0, n1, (float)i / k), bank)) return true; return false; }
        static bool Steep(float e0, float n0, float e1, float n1, float most) { float l = Gap(e0, n0, e1, n1); int k = Mathf.CeilToInt(l / 6) + 1; float last = H(e0, n0); for (int i = 1; i <= k; i++) { float h = H(Mathf.Lerp(e0, e1, (float)i / k), Mathf.Lerp(n0, n1, (float)i / k)); if (Mathf.Abs(h - last) > most * l / k + .15f) return true; last = h; } return false; }

        // The long roads of the estate, from the square outwards. Roads that run together become one street.
        static void Roads(LandMap map)
        {
            var square = NodeAt(0, 0);
            foreach (var r in map.Roads.Values.Where(r => r.Id == a.Id || r.To == a.Id).OrderByDescending(r => r.Width).ThenBy(r => r.Id))
            {
                var pts = r.Points.Select(p => new Vector2(p.x - a.E, p.z - a.N)).ToList(); if (pts[0].sqrMagnitude > pts[pts.Count - 1].sqrMagnitude) pts.Reverse();
                var last = square; float gone = 0, since = 0, step = a.Kind == "farm" ? 11 : 16; Vector2 at = pts[0]; float reach = a.R * (a.Kind == "farm" ? 3.4f : a.Kind == "city" || a.Kind == "town" ? 1.7f : a.Kind == "village" ? 2.3f : 2.7f);
                for (int i = 1; i < pts.Count && gone < reach; i++)
                {
                    float d = (pts[i] - pts[i - 1]).magnitude; int cut = Mathf.Max(1, Mathf.CeilToInt(d / 4)); for (int c = 1; c <= cut; c++)
                    {
                        var p = Vector2.Lerp(pts[i - 1], pts[i], (float)c / cut); float s = (p - at).magnitude; at = p; gone += s; since += s; if (since < step || p.magnitude < 9) continue; since = 0;
                        var join = Junction(p.x, p.y, 11) ?? NodeAt(p.x, p.y, 6); if (Gap(join.E, join.N, last.E, last.N) > 60) { last = join; continue; } Link(last, join, Mathf.Clamp(r.Width, 3, 6), p.magnitude > a.R * 1.05f); last = join;
                    }
                }
            }
        }
        static bool Lane(float e0, float n0, float e1, float n1, float w)
        {
            if (Crosses(e0, n0, e1, n1, 5) || Steep(e0, n0, e1, n1, .22f)) return false; foreach (var x in a.Ways) if (Meets(e0, n0, e1, n1, x)) return false; return true;
        }
        static bool Meets(float e0, float n0, float e1, float n1, Way w)
        {
            float rx = e1 - e0, rz = n1 - n0, qx = w.B.E - w.A.E, qz = w.B.N - w.A.N, den = rx * qz - rz * qx; if (Mathf.Abs(den) < 1e-5f) return false; float u = ((w.A.E - e0) * qz - (w.A.N - n0) * qx) / den, v = ((w.A.E - e0) * rz - (w.A.N - n0) * rx) / den; return u > .02f && u < .98f && v > .02f && v < .98f;
        }
        // A lane round the settlement, broken where water, a slope or a street gets in the way.
        static void Ring(float r, float squash, float lean, float w)
        {
            int n = Mathf.Max(8, Mathf.RoundToInt(2 * Mathf.PI * r / 26)); Node last = null, first = null; float wob = Rnd(0, 6);
            for (int i = 0; i <= n; i++)
            {
                float t = i % n * 2 * Mathf.PI / n, rr = r * (1 + .07f * Mathf.Sin(t * 3 + wob)), x = Mathf.Sin(t) * rr, z = Mathf.Cos(t) * rr * squash, e = x * Mathf.Cos(lean) + z * Mathf.Sin(lean), k = -x * Mathf.Sin(lean) + z * Mathf.Cos(lean);
                if (Wet(e, k, 8) || Blocked(e, k, w)) { last = null; continue; } var p = i == n && first != null ? first : Junction(e, k, 12) ?? NodeAt(e, k); if (i == 0) first = p; if (last != null && last != p && Gap(last.E, last.N, p.E, p.N) < 55 && Lane(last.E, last.N, p.E, p.N, w)) Link(last, p, w); last = p;
            }
        }
        static bool Blocked(float e, float n, float w) { foreach (var l in a.Lots) if (Gap(e, n, l.E, l.N) < Mathf.Max(l.Hx, l.Hz) + w) return true; return false; }
        static void Spoke(float angle, float from, float to, float w)
        {
            Node last = null; for (float r = from; r <= to; r += 22) { float t = angle + .12f * Mathf.Sin(r * .03f + angle * 5), e = Mathf.Sin(t) * r, n = Mathf.Cos(t) * r; if (Wet(e, n, 8) || Blocked(e, n, w)) return; var p = Junction(e, n, 10) ?? NodeAt(e, n); if (last == null && a.Ways.All(x => x.A != p && x.B != p)) { var j = Junction(e, n, 60); if (j == null || !Lane(j.E, j.N, e, n, w)) return; Link(j, p, w); } if (last != null && last != p) { if (!Lane(last.E, last.N, p.E, p.N, w)) return; Link(last, p, w); } last = p; }
        }
        // Drop scraps of lane that nobody can reach from the square.
        static void Connect()
        {
            var seen = new HashSet<Node> { a.Nodes[0] }; bool more = true; while (more) { more = false; foreach (var w in a.Ways) if (seen.Contains(w.A) != seen.Contains(w.B)) { seen.Add(w.A); seen.Add(w.B); more = true; } }
            a.Ways.RemoveAll(w => !seen.Contains(w.A)); a.Nodes.RemoveAll(n => !seen.Contains(n));
        }

        // ---------- finding room ----------
        static bool Overlap(float e, float n, float turn, float hx, float hz, Lot l, float gap)
        {
            float reach = Mathf.Sqrt(hx * hx + hz * hz) + Mathf.Sqrt(l.Wide * l.Wide + l.Deep * l.Deep) + gap, de = l.E - e, dn = l.N - n; if (de * de + dn * dn > reach * reach) return false;
            float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad), s2 = Mathf.Sin(l.Turn * Mathf.Deg2Rad), c2 = Mathf.Cos(l.Turn * Mathf.Deg2Rad), cc = Mathf.Abs(c * c2 + s * s2), ss = Mathf.Abs(s * c2 - c * s2);
            return Mathf.Abs(de * c - dn * s) < hx + gap + l.Wide * cc + l.Deep * ss && Mathf.Abs(de * s + dn * c) < hz + gap + l.Wide * ss + l.Deep * cc && Mathf.Abs(de * c2 - dn * s2) < l.Wide + gap + hx * cc + hz * ss && Mathf.Abs(de * s2 + dn * c2) < l.Deep + gap + hx * ss + hz * cc;
        }
        static System.Func<float, float, bool> banned;
        static bool Fits(float e, float n, float turn, float hx, float hz, float gap, float drop, float bank, Way front = null)
        {
            foreach (var l in a.Lots) if (Overlap(e, n, turn, hx, hz, l, gap)) return false;
            float s = Mathf.Sin(turn * Mathf.Deg2Rad), c = Mathf.Cos(turn * Mathf.Deg2Rad), far = Mathf.Sqrt(hx * hx + hz * hz);
            foreach (var w in a.Ways)
            {
                if (ToLine(e, n, w.A.E, w.A.N, w.B.E, w.B.N) > far + w.W) continue; int k = Mathf.CeilToInt(Gap(w.A.E, w.A.N, w.B.E, w.B.N) / 1.5f);
                for (int i = 0; i <= k; i++) { float x = Mathf.Lerp(w.A.E, w.B.E, (float)i / k) - e, z = Mathf.Lerp(w.A.N, w.B.N, (float)i / k) - n; if (Mathf.Abs(x * c - z * s) < hx + w.W / 2 + .5f && Mathf.Abs(x * s + z * c) < hz + w.W / 2 + .5f) return false; }
            }
            float lo = float.MaxValue, hi = float.MinValue; for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) { float x = hx * i / 2, z = hz * j / 2, p = e + x * c + z * s, q = n - x * s + z * c; if (Wet(p, q, bank) || banned != null && banned(p, q)) return false; float h = H(p, q); lo = Mathf.Min(lo, h); hi = Mathf.Max(hi, h); }
            return hi - lo <= drop;
        }
        // Every place along a street where a front of this size could go, closest to the wanted spot first.
        static Lot Front(string id, string model, string role, string label, float hx, float hz, float e, float n, float back = 1.4f, float drop = 1.8f, bool outer = false, float limit = 9999, float bank = 3)
        {
            Lot best = null; float score = limit;
            foreach (var w in a.Ways)
            {
                if (w.Out && !outer) continue; float l = Gap(w.A.E, w.A.N, w.B.E, w.B.N), x = (w.B.E - w.A.E) / l, z = (w.B.N - w.A.N) / l; if (ToLine(e, n, w.A.E, w.A.N, w.B.E, w.B.N) > score + hz + 8) continue;
                for (float t = 0; t <= l; t += 3) foreach (int side in new[] { 1, -1 })
                {
                    float off = w.W / 2 + back + hz, pe = w.A.E + x * t + z * side * off, pn = w.A.N + z * t - x * side * off, d = Gap(pe, pn, e, n); if (d >= score) continue;
                    float turn = Mathf.Atan2(-z * side, x * side) * Mathf.Rad2Deg; if (!Fits(pe, pn, turn, hx, hz, .8f, drop, bank)) continue; score = d; best = new Lot { Id = id, Model = model, Role = role, Label = label, E = pe, N = pn, Turn = turn, Hx = hx, Hz = hz, Wide = hx, Deep = hz };
                }
            }
            if (best != null) a.Lots.Add(best); return best;
        }
        static readonly List<string> missing = new List<string>();
        static Lot Mark(string model, string role, string label, float e, float n, string id = null, bool outer = false)
        {
            var s = Size[model]; id = id ?? role + ":" + a.Lots.Count(l => l.Role == role); var lot = Front(id, model, role, label, s[0], s[1], e, n, 1.6f, Flat.Contains(model) ? 1.6f : 2.2f, outer) ?? Front(id, model, role, label, s[0], s[1], e, n, 1.6f, 4.5f, true); if (lot == null) missing.Add(a.Id + " " + model); return lot;
        }
        static Vector2 Round(float r) { float t = Rnd(0, 6.283f); return new Vector2(Mathf.Sin(t) * r, Mathf.Cos(t) * r); }
        static Lot Mark(string model, string role, string label, float r, bool outer = false) { var p = Round(a.R * r); return Mark(model, role, label, p.x, p.y, null, outer); }
        static void Many(int count, string model, string role, string label, float r, bool outer = false) { for (int i = 0; i < count; i++) Mark(model, role, label, r, outer); }
        // Something that belongs on the river: its own track runs from the streets to the bank, and it faces the water.
        static Lot Bank(string model, string role, string label, int turn, float slide)
        {
            if (a.Water.Count == 0) return null; var s = Size[model]; var points = new List<Vector4>(); var dirs = new List<Vector2>(); int near = 0; float best = float.MaxValue;
            foreach (var w in a.Water) { float l = Gap(w[0], w[1], w[2], w[3]); int cut = Mathf.Max(1, Mathf.CeilToInt(l / 4)); for (int i = 0; i < cut; i++) { float e = Mathf.Lerp(w[0], w[2], (float)i / cut), n = Mathf.Lerp(w[1], w[3], (float)i / cut), d = e * e + n * n; if (d < best) { best = d; near = points.Count; } points.Add(new Vector4(e, n, w[4], 0)); dirs.Add(new Vector2(w[2] - w[0], w[3] - w[1]).normalized); } }
            bool pier = model == "Pier" || model == "FishWeir"; for (int k = 0; k < 24; k++)
            {
                int q = near + Mathf.RoundToInt(slide / 4) + (k % 2 == 0 ? 1 : -1) * k * 2; if (q < 0 || q >= points.Count) continue; var foot = new Vector2(points[q].x, points[q].y); var land = new Vector2(dirs[q].y, -dirs[q].x); if (Vector2.Dot(land, -foot) < 0) land = -land;
                var at = foot + land * (points[q].z + (pier ? 1 : s[1] + 9)); float face = Mathf.Atan2(-land.x, -land.y) * Mathf.Rad2Deg + turn; if (a.Lots.Any(l => Overlap(at.x, at.y, face, s[0], s[1], l, 2)) || a.Ways.Any(w => ToLine(at.x, at.y, w.A.E, w.A.N, w.B.E, w.B.N) < Mathf.Max(s[0], s[1]) + w.W / 2 + 1)) continue;
                var gate = at + land * (s[1] + 5); if (Crosses(gate.x, gate.y, gate.x + land.x * 4, gate.y + land.y * 4, 2)) continue; var j = Junction(gate.x, gate.y, 700); if (j == null) return null; if (Crosses(j.E, j.N, gate.x, gate.y, 1) || a.Lots.Any(l => ToLine(l.E, l.N, j.E, j.N, gate.x, gate.y) < Mathf.Max(l.Hx, l.Hz) + 2.5f)) continue;
                a.Lots.Add(new Lot { Id = role + ":" + a.Lots.Count(l => l.Role == role), Model = model, Role = role, Label = label, E = at.x, N = at.y, Turn = face, Hx = s[0], Hz = s[1], Wide = s[0], Deep = s[1] }); var end = NodeAt(gate.x, gate.y, 1); int parts = Mathf.Max(1, Mathf.CeilToInt(Gap(j.E, j.N, end.E, end.N) / 28)); var p = j;
                for (int c = 1; c <= parts; c++) { var z = c == parts ? end : NodeAt(Mathf.Lerp(j.E, end.E, (float)c / parts), Mathf.Lerp(j.N, end.N, (float)c / parts), 2); Link(p, z, 3.5f, true); p = z; } return a.Lots.Last();
            }
            return null;
        }
        // Grassy cart tracks out between the fields, so the farmland spreads wide of the main roads.
        static void Tracks(int count, float length)
        {
            for (int made = 0, go = 0; made < count && go < count * 14; go++)
            {
                var from = a.Ways.Where(w => w.Out && Gap(0, 0, w.A.E, w.A.N) < a.R * (a.Kind == "farm" ? 3 : 1.9f)).ToList(); if (from.Count == 0) return; var w0 = from[(int)(Rnd() * from.Count)]; float x = w0.B.E - w0.A.E, z = w0.B.N - w0.A.N, l = Mathf.Sqrt(x * x + z * z); int side = Rnd() < .5f ? 1 : -1; float lean = Rnd(-.25f, .25f), dx = z / l * side + x / l * lean, dz = -x / l * side + z / l * lean;
                Node last = w0.A; int steps = Mathf.CeilToInt(length / 24); var made_ = new List<Vector2>(); for (int i = 1; i <= steps; i++) { float e = w0.A.E + dx * i * 24, n = w0.A.N + dz * i * 24; float pe = i == 1 ? w0.A.E : made_[i - 2].x, pn = i == 1 ? w0.A.N : made_[i - 2].y; if (Wet(e, n, 9) || Blocked(e, n, 2) || Gap(0, 0, e, n) < a.R * .95f && a.Kind != "farm" || !Lane(pe, pn, e, n, 2.5f) || a.Ways.Any(w => w.A != w0.A && w.B != w0.A && ToLine(e, n, w.A.E, w.A.N, w.B.E, w.B.N) < 34)) break; made_.Add(new Vector2(e, n)); }
                if (made_.Count < 2) continue; foreach (var p in made_) { var q = NodeAt(p.x, p.y, 1); Link(last, q, 2.5f, true); last = q; } made++;
            }
        }
        static void Square(string model, string label, int stalls, int benches)
        {
            Mark(model, "green", label, Rnd(-6, 6), Rnd(-6, 6)); var g = a.Lots.Last(); for (int i = 0; i < stalls; i++) { var s = Front("stall:" + i, "Stall" + "ABCD"[i % 4], "stall", "Market stall", 1.9f, 1.3f, g.E, g.N, 1.9f, 1.2f); if (s == null) break; }
            for (int i = 0; i < benches; i++) Front("bench:" + i, "Bench", "bench", "Bench", .9f, .3f, i % 2 == 0 ? g.E : Rnd(-a.R, a.R) * .5f, i % 2 == 0 ? g.N : Rnd(-a.R, a.R) * .5f, .8f, .8f);
            Mark("Well", "well", "Well", 12, 12); if (a.Homes > 40) Mark("Well", "well", "Far well", .5f);
        }
        static void Fields(int count, float hx, float hz, params string[] crops)
        {
            for (int i = 0; i < count; i++) { Lot f = null; for (float k = 1; k > .45f && f == null; k -= .18f) { var p = Round(a.R * (a.Kind == "farm" ? 1.6f : 1.5f)); f = Front("field:" + i, "Field" + crops[i % crops.Length], "field", crops[i % crops.Length] + " field", hx * k * Rnd(.85f, 1.1f), hz * k, p.x, p.y, 1.2f, 14 * k, true, 9999, 5); } if (f == null) break; }
        }
        static void Pasture(string beast, float hx, float hz) { var p = Round(a.R * 1.25f); if (Front("pasture:" + a.Lots.Count(l => l.Role == "pasture"), "Pasture" + beast, "pasture", "Pasture", hx, hz, p.x, p.y, 1.2f, 6, true) == null) Front("pasture:" + a.Lots.Count(l => l.Role == "pasture"), "Pasture" + beast, "pasture", "Pasture", hx * .55f, hz * .55f, p.x, p.y, 1.2f, 8, true); }

        static int House(int want, bool lots)
        {
            // Mountain places build in stone, farms in long houses, the rest in timber.
            bool hill = a.Id == "T01" || a.Id == "V01" || a.Id == "V05" || a.Id == "V07" || a.Id == "O01" || a.Id == "O05" || a.Id == "O07" || a.R < 100 && H(0, 0) > 260; bool town = a.Kind == "town"; int have = a.Lots.Count(l => l.Role == (lots ? "lot" : "home"));
            string[] kinds = town ? hill ? new[] { "StoneCottage", "HouseA", "HouseD", "StoneCottage", "HouseB", "HouseF" } : new[] { "HouseA", "HouseB", "HouseC", "HouseD", "HouseE", "HouseF" } : hill ? new[] { "StoneCottage", "Cottage", "StoneCottage", "HouseE", "StoneCottage", "HouseA" } : a.Kind == "village" ? new[] { "Cottage", "HouseE", "HouseA", "Cottage", "HouseC", "HouseF", "HouseB" } : new[] { "Cottage", "HouseE", "Farmhouse", "Cottage", "HouseA" };
            foreach (var w in a.Ways.Where(w => !w.Out).OrderBy(w => w.A.E * w.A.E + w.A.N * w.A.N + w.B.E * w.B.E + w.B.N * w.B.N).ToList())
            {
                float l = Gap(w.A.E, w.A.N, w.B.E, w.B.N), x = (w.B.E - w.A.E) / l, z = (w.B.N - w.A.N) / l;
                foreach (int side in new[] { 1, -1 }) for (float t = -2; t <= l + 2;)
                {
                    if (have >= want) return have; string kind = lots ? "Lot" : a.Kind == "farm" ? "Farmhouse" : kinds[(int)(Rnd() * kinds.Length)]; var d = lots ? new[] { 460, 430 } : Aldermere.Town.House.Sizes[kind]; float hx = d[0] / 100f, hz = d[1] / 100f, wide = Mathf.Max(hx, lots ? 0 : 3.8f), deep = Mathf.Max(hz, lots ? 0 : 4.1f), back = w.W / 2 + Rnd(1.3f, 2.6f) + deep;
                    float e = w.A.E + x * t + z * side * back, n = w.A.N + z * t - x * side * back, turn = Mathf.Atan2(-z * side, x * side) * Mathf.Rad2Deg; if (!Fits(e, n, turn, wide, deep, .55f, a.Kind == "farm" ? 5.5f : a.R < 100 ? 2.6f : 2.2f, 5)) { t += 1.4f; continue; }
                    a.Lots.Add(new Lot { Id = (lots ? "lot:" : "house:") + have, Model = lots ? "Lot" : kind == "Farmhouse" ? kind : kind + (1 + (int)(Rnd() * 3)), Role = lots ? "lot" : "home", Label = lots ? "Building plot" : "House", E = e, N = n, Turn = turn, Hx = hx, Hz = hz, Wide = wide, Deep = deep }); have++; t += wide * 2 + Rnd(.6f, 3.2f);
                }
            }
            return have;
        }
        static void Homes(int houses, int plots)
        {
            int free = plots; float r = a.R * .55f; for (int go = 0; House(houses, false) < houses && go < 26; go++) { if (go % 2 == 0) Spoke(Rnd(0, 6.283f), a.R * .18f, a.R * 1.02f, 4); else Ring(Mathf.Min(a.R * 1.02f, r += a.R * .13f), Rnd(.8f, 1), Rnd(0, 3), 4); Connect(); }
            int short_ = houses - a.Lots.Count(l => l.Role == "home"); if (short_ > 0) { foreach (var w in a.Ways) if (Gap(0, 0, w.A.E, w.A.N) < a.R * 2.2f) w.Out = false; House(houses, false); short_ = houses - a.Lots.Count(l => l.Role == "home"); if (short_ > 0) missing.Add(a.Id + " " + short_ + " houses"); }
            for (int go = 0; House(plots, true) < plots && go < 12; go++) { Spoke(Rnd(0, 6.283f), a.R * .4f, a.R * 1.12f, 4); Connect(); } if (a.Lots.All(l => l.Role != "lot")) { foreach (var w in a.Ways) w.Out = false; House(plots, true); }
        }

        static void Village()
        {
            string id = a.Id; float turn = Rnd(0, 3); int form = int.Parse(id.Substring(1)) % 3; if (form == 0) Ring(62, Rnd(.6f, .8f), turn, 5); else if (form == 1) { Ring(95, .85f, turn, 4); } else { Spoke(turn, 20, 185, 4); Spoke(turn + 3.1f, 20, 185, 4); Ring(120, .55f, turn, 4); } Connect();
            Square(form == 1 ? "Statue" : "Cross", a.Name + (form == 1 ? " green" : " cross"), 5, 6); Mark("VillageHall", "hall", a.Name + " hall", .15f); Mark("Chapel", "temple", "Chapel of the Dawn", .3f); Mark("Inn", "tavern", new[] { "Plough", "Wheatsheaf", "Three Bells", "Drover's Rest", "Green Man", "Old Ford Arms" }[int.Parse(id.Substring(1)) % 6], .2f);
            Mark("OpenForge", "smith", "Village smithy", .4f); Mark("SawYard", "carpenter", "Carpenter's yard", .6f); Mark("Bakery", "cook", "Bakehouse", .3f); Mark("ShopHouse", "clinic", "Herb woman's house", .4f); Mark("School", "school", "Village school", .5f); Mark("Guardhouse", "lodge", "Watch house", .5f); Mark("Barn", "barn", "Tithe barn", .7f); Mark("Granary", "barn", "Granary", .7f); Mark("Warehouse", "store", "Village store", .5f); Mark("BurialGround", "burial", a.Burial, 1, true);
            string[] crops = { "Wheat", "Fallow", "Greens", "Hay", "Barley", "Rye" };
            switch (id)
            {
                case "V01": Many(2, "SawYard", "carpenter", "Pine timber yard", .8f); Many(2, "Watchtower", "gate", "Mountain road watch", 1); Mark("MasonYard", "carpenter", "Stone yard", .8f); crops = new[] { "Rye", "Hay", "Fallow", "Greens" }; break;
                case "V02": Many(3, "ThreshingFloor", "barn", "Threshing floor", .9f); Many(2, "Granary", "barn", "Granary", .8f); Many(2, "Windmill", "mill", "Goldenfields windmill", 1, true); crops = new[] { "Wheat", "Wheat", "Barley", "Fallow", "Wheat" }; break;
                case "V03": if (Bank("Mill", "mill", "Millbrook mill", 180, 0) == null) Mark("Mill", "mill", "Millbrook mill", .9f); Many(3, "Pens", "pasture", "Livestock fair", 1, true); break;
                case "V04": Many(4, "WeavingShed", "weaver", "Eastmere looms", .6f); Many(2, "DyeYard", "weaver", "Enchanted dye yard", .7f); crops = new[] { "Hay", "Greens", "Rye", "Fallow" }; break;
                case "V05": Many(2, "ShopHouse", "clinic", "Rainbough herb house", .6f); Many(4, "DryingRacks", "store", "Herb racks", .7f); Many(2, "Shrine", "shrine", "Forest path shrine", 1, true); crops = new[] { "Greens", "Herbs", "Hay", "Herbs" }; break;
                case "V06": Many(2, "PressHouse", "store", "Cider press", .6f); Many(2, "Brewery", "tavern", "Greenhill brewery", .5f); crops = new[] { "Orchard", "Barley", "Orchard", "Hops", "Hay" }; break;
                case "V07": Many(6, "CharcoalKiln", "store", "Charcoal kiln", 1, true); Many(2, "SawYard", "carpenter", "Coppice yard", .8f); crops = new[] { "Rye", "Hay", "Fallow", "Greens" }; break;
                case "V08": Many(4, "BellPool", "store", "Bellfish pool", .9f, true); Many(2, "BoatShed", "store", "Reed boat shed", .8f); Many(2, "DryingRacks", "store", "Reed racks", .7f); break;
                case "V09": Many(3, "Warehouse", "store", "Cart exchange", .6f); Many(2, "Stable", "store", "Carters' stable", .7f); Mark("Windmill", "mill", "Westwick windmill", 1, true); crops = new[] { "Rye", "Rye", "Hay", "Greens", "Fallow" }; break;
                case "V10": Mark("DeepWell", "well", "The Deep Well", 14, 0); Many(4, "Pens", "pasture", "Sheep market", .9f, true); Many(2, "SheepFold", "pasture", "Sheep fold", 1, true); crops = new[] { "Hay", "Rye", "Greens", "Fallow" }; break;
                case "V11": Many(4, "Stable", "store", "Ducal remounts", .7f); Many(2, "ThreshingFloor", "barn", "Barley floor", .9f); Mark("Windmill", "mill", "Barleycross windmill", 1, true); crops = new[] { "Barley", "Barley", "Hay", "Fallow", "Greens" }; break;
                case "V12": for (int i = 0; i < 3; i++) Bank("FishWeir", "store", "Fish weir", 0, -30 + i * 30); Many(3, "DryingRacks", "store", "Fish racks", .8f); Many(2, "HayBarn", "barn", "Meadow hay barn", .9f); crops = new[] { "Hay", "Hay", "Greens", "Rye" }; break;
            }
            if (a.Lots.All(l => l.Role != "mill") && a.Count("miller") > 3) Mark("Windmill", "mill", a.Name + " windmill", 1, true); if (a.Count("weaver") > 12 && a.Lots.All(l => l.Role != "weaver")) Many(2, "WeavingShed", "weaver", "Weavers' shed", .6f);
            Homes(a.Homes, Mathf.Max(7, a.Homes / 9)); Many(3, "Haystack", "ground", "Haystack", 1.05f, true); Pasture("Cow", 17, 13); Pasture("Sheep", 17, 13); if (id == "V11") Pasture("Horse", 22, 15); Tracks(4, 170); Fields(28, 26, 17, crops);
        }
        static void BigTown()
        {
            bool iron = a.Id == "T01"; Ring(95, .8f, 1, 5); Ring(180, .85f, .4f, 5); for (int i = 0; i < 4; i++) Spoke(i * 1.571f + .5f, 25, 300, 5); Connect();
            Square("Cross", iron ? "Ironhold ore cross" : "Southport salt cross", 14, 10); Mark("Statue", "green", iron ? "Miners' memorial" : "Pilots' green", .5f); Mark("StoneCourt", "green", iron ? "Assay Yard ringstones" : "Customs ringstones", .3f); Mark("CourtHall", "court", iron ? "Ironhold court" : "Southport court", .15f); Mark("Temple", "temple", "Temple of the Dawn", .35f); Mark("LanternHouse", "alms", "Lantern House", .3f);
            Mark("GuildHall", "office", "Adventurers' guild", .2f); Mark("Clinic", "clinic", "Town clinic", .3f); Mark("ShopHouse", "clinic", "Apothecary", .35f); Mark("School", "school", "Town school", .5f); Many(3, "Inn", "tavern", iron ? "Hammer Inn" : "Anchor Inn", .35f); Mark("Guardhouse", "lodge", "Watch lodge", .3f, false); Many(2, "Bakery", "cook", "Bakehouse", .4f); Many(2, "ShopHouse", "office", iron ? "Ore factor" : "Salt factor", .2f);
            Many(2, "SawYard", "carpenter", "Builder's yard", .7f); Mark("MasonYard", "carpenter", "Stone yard", .8f); Many(2, "Barn", "barn", "Town granary", .8f); Many(2, "Stable", "store", "Carters' stable", .7f); Many(3, "Well", "well", "Ward well", .6f);
            if (iron) { Mark("AssayYard", "office", "Assay Yard", .2f); Many(3, "Smelter", "smith", "Smelting house", .85f); Many(4, "OpenForge", "smith", "Iron forge", .6f); Many(3, "Warehouse", "store", "Ore store", .7f); Many(4, "MineHead", "mine", "Pit head", 1.05f, true); Many(2, "WeavingShed", "weaver", "Rope and sacking shed", .7f); }
            else { Mark("CustomsHall", "office", "Customs Hall", .4f); for (int i = 0; i < 3; i++) Bank("Pier", "store", "Salt pier", 0, -40 + i * 40); Bank("BoatShed", "store", "Boat shed", 180, 95); Bank("BoatShed", "store", "Pilots' boat shed", 180, -95); Many(5, "Warehouse", "store", "Salt warehouse", .75f); Many(4, "SaltPans", "ground", "Salt pans", 1.1f, true); Many(3, "OpenForge", "smith", "Anchor forge", .6f); Many(3, "WeavingShed", "weaver", "Sail loft", .6f); Many(3, "DryingRacks", "store", "Net racks", .8f); }
            foreach (var w in a.Ways.Where(w => w.Out && Gap(0, 0, w.A.E, w.A.N) < a.R * 1.12f).Take(3).ToList()) { float t = Mathf.Atan2(w.B.E - w.A.E, w.B.N - w.A.N) * Mathf.Rad2Deg; a.Lots.Add(new Lot { Id = "gate:" + a.Lots.Count(l => l.Role == "gate"), Model = "BridgePost", Role = "gate", Label = "Town gate", E = (w.A.E + w.B.E) / 2, N = (w.A.N + w.B.N) / 2, Turn = t, Hx = 3.4f, Hz = 1.2f, Wide = 5, Deep = 1.2f }); }
            Mark("BurialGround", "burial", a.Burial, 1.1f, true); Homes(Mathf.CeilToInt(a.Homes / 1.65f), 24); Pasture("Horse", 18, 13); Pasture("Sheep", 16, 12); Tracks(3, 150); Fields(16, 24, 16, iron ? new[] { "Rye", "Hay", "Greens", "Fallow" } : new[] { "Greens", "Wheat", "Hay", "Barley" });
        }
        static void Hamlet()
        {
            int k = int.Parse(a.Id.Substring(1)); if (k % 2 == 0) Ring(38, .75f, Rnd(0, 3), 3.5f); else Spoke(Rnd(0, 6), 12, 80, 3.5f); Connect(); Mark("Well", "well", "Hamlet well", 6, 6); Mark("Barn", "barn", "Shared barn", .4f); Mark("Shrine", "shrine", "Wayside shrine", .35f); if (a.Count("woodworker") > 0) Mark("SawYard", "carpenter", "Woodworkers' yard", .6f); Front("bench:0", "Bench", "bench", "Bench", .9f, .3f, 0, 0, .8f, .8f); Front("bench:1", "Bench", "bench", "Bench", .9f, .3f, 10, 5, .8f, .8f);
            string[] crops = { "Rye", "Hay", "Greens", "Fallow" }; string beast = "Sheep";
            if (a.Role == "Sheep fold") Many(2, "SheepFold", "pasture", "Sheep fold", .9f, true); else if (a.Role == "Tenant grain") { Mark("ThreshingFloor", "barn", "Threshing floor", .7f); Mark("Granary", "barn", "Granary", .5f); crops = new[] { "Wheat", "Wheat", "Barley", "Fallow" }; beast = "Cow"; }
            else if (a.Role == "Wool washing") { Many(2, "WashPool", "store", "Wool washing pool", .7f, true); Mark("WeavingShed", "weaver", "Fleece shed", .6f); Mark("DryingRacks", "store", "Fleece racks", .6f); } else if (a.Role == "Winter fodder") { Many(2, "HayBarn", "barn", "Fodder barn", .7f); Many(5, "Haystack", "ground", "Haystack", .9f, true); crops = new[] { "Hay", "Hay", "Greens", "Rye" }; beast = "Cow"; }
            else if (a.Role == "Dairy pasture") { Mark("Dairy", "store", "Dairy", .4f); Mark("HayBarn", "barn", "Cow byre", .7f); Pasture("Cow", 15, 12); beast = "Cow"; crops = new[] { "Hay", "Greens", "Hay", "Barley" }; } else if (a.Role == "Orchard rents") { Mark("PressHouse", "store", "Cider press", .5f); crops = new[] { "Orchard", "Orchard", "Greens", "Hay" }; beast = "Goat"; } else { Mark("HayBarn", "barn", "Tenants' barn", .7f); crops = new[] { "Wheat", "Greens", "Hay", "Rye" }; }
            Homes(a.Homes, 3); Many(2, "Haystack", "ground", "Haystack", 1.1f, true); Pasture(beast, 14, 11); Tracks(2, 110); Fields(12, 21, 14, crops);
        }
        static void Outpost()
        {
            Spoke(Rnd(0, 6), 12, 66, 3.5f); Ring(36, .7f, Rnd(0, 3), 3.5f); Connect(); Mark("Well", "well", "Well", 5, 5); Mark("Guardhouse", "lodge", "Watch house", .2f); Mark("Barn", "store", "Stores", .4f); Front("bench:0", "Bench", "bench", "Bench", .9f, .3f, 0, 0, .8f, .8f);
            switch (a.Id)
            {
                case "O01": Many(2, "Stable", "store", "Mule relay", .5f); Mark("Inn", "tavern", "Tor Gate halt", .3f); Mark("Watchtower", "gate", "Pass watch", .7f); break; case "O02": Many(2, "BridgePost", "gate", "West Bar toll", .8f, true); Mark("CustomsHall", "office", "Toll hall", .3f); Mark("Warehouse", "store", "Toll store", .5f); break; case "O03": Mark("Stable", "store", "Courier stable", .4f); Mark("ShopHouse", "office", "Ducal courier post", .3f); Mark("Inn", "tavern", "Post house", .4f); break;
                case "O04": if (Bank("Pier", "store", "Pilots' pier", 0, 0) == null) missing.Add("O04 pier"); Bank("BoatShed", "store", "Pilot boats", 180, 30); Mark("Watchtower", "gate", "River lookout", .7f); break; case "O05": Mark("Beacon", "gate", "Cold Beacon", .4f); Mark("Watchtower", "gate", "Beacon watch", .6f); break; case "O06": Many(2, "FloodRefuge", "hall", "Flood refuge", .4f); Mark("Granary", "barn", "Refuge granary", .4f); break; case "O07": Mark("Hospice", "alms", "Rill Hospice", .3f); Mark("Chapel", "temple", "Pilgrims' chapel", .4f); Mark("StoneCourt", "ground", "Pilgrim stones", .7f); break;
            }
            Mark("SawYard", "carpenter", "Repair yard", .7f); Homes(a.Homes, 2); Pasture(a.Id == "O01" || a.Id == "O03" ? "Horse" : "Goat", 12, 10); Tracks(1, 72); Fields(4, 16, 11, "Greens", "Hay", "Rye");
        }
        static void Farm()
        {
            int k = int.Parse(a.Id.Substring(1)); foreach (var w in a.Ways) w.Out = Gap(0, 0, w.A.E, w.A.N) > 70; Mark("Well", "well", "Farm well", 4, 4); House(1, false); Mark(k % 3 == 0 ? "HayBarn" : "Barn", "barn", "Farm barn", 14, 0); if (k % 4 == 1) Mark("Granary", "barn", "Corn store", .4f); if (k % 4 == 2) Mark("SheepFold", "pasture", "Sheep fold", .8f, true); if (k % 4 == 3) Mark("Dairy", "store", "Farm dairy", .5f); if (k % 4 == 0) Mark("Workshop", "store", "Cart shed", .5f);
            House(1, true); Many(2, "Haystack", "ground", "Haystack", .8f, true); if (a.Lots.All(l => l.Role != "pasture")) Pasture(new[] { "Cow", "Goat", "Sheep" }[k % 3], 12, 9); Tracks(1, 96); Fields(6, 19, 13, k % 2 == 0 ? new[] { "Wheat", "Greens", "Fallow", "Hay" } : new[] { "Rye", "Barley", "Hay", "Greens" });
            if (a.Lots.All(l => l.Role != "home")) missing.Add(a.Id + " farmhouse");
        }

        public static List<Area> Areas(LandMap map)
        {
            var jobs = new Dictionary<string, Dictionary<string, int>>(); var homes = new Dictionary<string, HashSet<string>>(); foreach (var r in Table.Rows(Town, "Residents")) { if (!homes.TryGetValue(r[1], out var h)) { homes[r[1]] = h = new HashSet<string>(); jobs[r[1]] = new Dictionary<string, int>(); } h.Add(r[2]); jobs[r[1]].TryGetValue(r[6], out int n); jobs[r[1]][r[6]] = n + 1; }
            var role = new Dictionary<string, string>(); var head = File.ReadLines(Notes + "settlements.csv").First().TrimStart('\uFEFF').Split(','); int ri = Array.IndexOf(head, "role"); foreach (var r in Table.Rows(Notes, "settlements")) role[r[0]] = r[ri]; var grave = new Dictionary<string, string>(); foreach (var line in File.ReadLines(Notes + "burial.csv").Skip(1)) { var f = line.Split(line.Contains(';') ? ';' : ','); if (f[4] == f[0]) grave[f[0]] = f[5]; }
            var list = new List<Area>(); foreach (var p in map.Places.Values.OrderBy(p => p.Id, StringComparer.Ordinal))
            {
                if (p.Id == "C01") continue; var x = new Area { Id = p.Id, Name = p.Name, Kind = p.Kind, R = p.Radius, E = Mathf.Round(p.At.x), N = Mathf.Round(p.At.z), Homes = homes[p.Id].Count, Jobs = jobs[p.Id], Role = role.TryGetValue(p.Id, out var ro) ? ro : "" }; if (map.Roads.TryGetValue(p.Id, out var road)) x.Parent = road.To; if (grave.TryGetValue(p.Id, out var g)) x.Burial = g;
                foreach (var river in map.Paths.Where(q => q.River)) for (int i = 1; i < river.Points.Length; i++) { var u = river.Points[i - 1]; var v = river.Points[i]; if (Mathf.Min(Gap(u.x, u.z, x.E, x.N), Gap(v.x, v.z, x.E, x.N)) < Mathf.Max(x.R * 3.4f + 60, x.Id == "O04" ? 700 : 0)) x.Water.Add(new[] { u.x - x.E, u.z - x.N, v.x - x.E, v.z - x.N, river.Width / 2 }); }
                list.Add(x);
            }
            return list;
        }
        public static void Plan(Area area, LandMap map)
        {
            a = area; seed = 2166136261u; foreach (char c in a.Id) seed = (seed ^ c) * 16777619u; Rnd(); Rnd(); Roads(map);
            if (a.Ways.Count == 0) { var p = NodeAt(0, 0); Link(p, NodeAt(0, 20), 3); Link(p, NodeAt(18, -10), 3); }
            if (a.Kind == "town") BigTown(); else if (a.Kind == "village") Village(); else if (a.Kind == "hamlet") Hamlet(); else if (a.Kind == "outpost") Outpost(); else Farm(); Connect();
        }
        /// <summary>Finds room around Aldermere for free building plots, farmland, builders' yards, a burial ground and the stone court, without moving anything that is there.</summary>
        public static string City()
        {
            var plan = TownPlan.Load(Town, false); missing.Clear(); a = new Area { Id = "C01", Kind = "city", R = 300, Burial = "Dawn Yards" }; seed = 90210; track = new HashSet<Way>(); var at = new Dictionary<string, Node>();
            foreach (var n in plan.Nodes.Values) { var q = new Node { Id = n.Id, E = n.E, N = n.N }; at[n.Id] = q; a.Nodes.Add(q); } foreach (var l in plan.Links) if (l.A.Id != "bridgeW" || l.B.Id != "bridgeE") a.Ways.Add(new Way { A = at[l.A.Id], B = at[l.B.Id], W = l.Width, Out = l.Width < 3 });
            for (int i = -9; i < 9; i++) a.Water.Add(new[] { TownPlan.RiverE + .427f * i * 80, .904f * i * 80, TownPlan.RiverE + .427f * (i + 1) * 80, .904f * (i + 1) * 80, 28 });
            foreach (var s in plan.Sites.Values) a.Lots.Add(new Lot { Id = s.Id, Model = s.Model, Role = s.Role + " old", Label = s.Label, E = s.E, N = s.N, Turn = s.Turn, Hx = s.Hx, Hz = s.Hz }); int old = a.Lots.Count;
            // Whatever stands in the scene counts too: walls, wharf, quarry and anything placed by hand.
            Physics.SyncTransforms(); var town = UnityEngine.Object.FindAnyObjectByType<LivingTown>(); if (town != null) foreach (var c in town.GetComponentsInChildren<Collider>()) { var b = c.bounds; if (b.extents.x > 40 || b.extents.z > 40) continue; a.Lots.Add(new Lot { Id = "scene", Role = "scene", Model = "", E = b.center.x, N = b.center.z, Hx = b.extents.x, Hz = b.extents.z }); } int taken = a.Lots.Count;
            // Everything here belongs outside the wall: farmland, yards, the burial ground and plots for new houses.
            float E(float u, float v) => TownPlan.East(u, v); float N(float u, float v) => TownPlan.North(u, v); var ring = TownLayout.Ring.Select(p => new Vector2(E(p[0], p[1]), N(p[0], p[1]))).ToArray();
            banned = (e, n) => { bool inside = false; for (int i = 0, j = ring.Length - 1; i < ring.Length; j = i++) { if (ToLine(e, n, ring[i].x, ring[i].y, ring[j].x, ring[j].y) < 7) return true; if (ring[i].y > n != ring[j].y > n && e < (ring[j].x - ring[i].x) * (n - ring[i].y) / (ring[j].y - ring[i].y) + ring[i].x) inside = !inside; } return inside; };
            void Out_(string model, string role, string label, float u, float v) => Mark(model, role, label, E(u, v), N(u, v), null, true);
            Out_("SawYard", "carpenter", "Aldermere sawyard", 212, -60); Out_("SawYard", "carpenter", "North timber yard", -335, 325); Out_("MasonYard", "carpenter", "Stone yard", -60, -330); Out_("BurialGround", "burial", a.Burial, -400, 330); Out_("StoneCourt", "ground", "The Stone Court", -790, 180); Out_("Barn", "barn", "South tithe barn", -305, -300); Out_("Granary", "barn", "East granary", 205, 60); Out_("Hospice", "clinic", "Travellers' hospice", -268, -225); Out_("Windmill", "mill", "Hill windmill", -735, 120);
            foreach (var p in new[] { new Vector2(-600, -240), new Vector2(-240, 330), new Vector2(206, 150) }) Front("pasture:" + a.Lots.Count(l => l.Role == "pasture"), "Pasture" + new[] { "Cow", "Sheep", "Horse" }[a.Lots.Count(l => l.Role == "pasture")], "pasture", "Common pasture", 15, 11, E(p.x, p.y), N(p.x, p.y), 1.4f, 7, true);
            int free = 0; foreach (var (u, v, many) in new[] { (-286f, -245f, 9), (-606f, 30f, 6), (-318f, 300f, 7), (206f, 40f, 8) }) for (int i = 0; i < many; i++) { bool wide = i % 3 == 0; if (Front("lot:" + free, "Lot", "lot", "Free plot", wide ? 4.8f : 3.9f, wide ? 4.2f : 4.4f, E(u, v), N(u, v), 1.4f, 2.4f, true, 190) != null) free++; }
            string[] crops = { "Wheat", "Barley", "Greens", "Fallow", "Rye", "Hay" }; var ends = new[] { new Vector2(-180, -300), new Vector2(-440, -300), new Vector2(-780, -40), new Vector2(-490, 360), new Vector2(-200, 365), new Vector2(210, 150) };
            for (int i = 0; i < 24; i++) { Lot f = null; var p = ends[i % ends.Length]; for (float k = 1; k > .45f && f == null; k -= .18f) f = Front("field:" + i, "Field" + crops[(i / 6 * 5 + i) % 6], "field", crops[(i / 6 * 5 + i) % 6] + " field", 24 * k, 15 * k, E(p.x, p.y), N(p.x, p.y), 1.4f, 14 * k, true, 420, 5); }
            banned = null;
            var made = a.Lots.Skip(taken).ToList(); File.WriteAllLines(Out + "/city.csv", new[] { "area,id,model,role,label,east,north,turn,half_width,half_depth,plot_width,plot_depth" }.Concat(made.Select(l => "C01," + l.Id.Replace("pasture:", "common:").Replace("carpenter:", "yard:") + "," + l.Model + "," + l.Role + "," + l.Label + "," + F(l.E) + "," + F(l.N) + "," + F(l.Turn) + "," + F(l.Hx) + "," + F(l.Hz) + "," + F(l.Wide) + "," + F(l.Deep)))); Forget();
            return made.Count + " added around Aldermere: " + string.Join(", ", made.GroupBy(l => l.Role).Select(g => g.Key + " " + g.Count())) + ". Missing: " + string.Join("; ", missing);
        }
        public static string Write(string only = "")
        {
            missing.Clear(); var world = UnityEngine.Object.FindAnyObjectByType<LandWorld>(); var map = world.Map; var list = Areas(map).Where(x => only == "" || only.Split(' ').Contains(x.Id)).ToList(); int n = 0; foreach (var x in list) { Plan(x, map); if (++n % 12 == 0) Forget(); } Forget();
            string folder = only == "" ? Out : "Temp/Estate"; Directory.CreateDirectory(folder);
            File.WriteAllLines(folder + "/areas.csv", new[] { "area,east,north,radius,kind,parent,name" }.Concat(list.Select(x => x.Id + "," + F(x.E) + "," + F(x.N) + "," + F(x.R) + "," + x.Kind + "," + x.Parent + "," + x.Name)));
            File.WriteAllLines(folder + "/waters.csv", new[] { "area,east,north,to_east,to_north,half_width" }.Concat(list.SelectMany(x => x.Water.Select(w => x.Id + "," + string.Join(",", w.Select(F))))));
            File.WriteAllLines(folder + "/streets.csv", new[] { "area,id,east,north" }.Concat(list.SelectMany(x => x.Nodes.Select(q => x.Id + "," + q.Id + "," + F(q.E) + "," + F(q.N)))));
            File.WriteAllLines(folder + "/links.csv", new[] { "area,from,to,width" }.Concat(list.SelectMany(x => x.Ways.Select(w => x.Id + "," + w.A.Id + "," + w.B.Id + "," + F(w.W)))));
            File.WriteAllLines(folder + "/buildings.csv", new[] { "area,id,model,role,label,east,north,turn,half_width,half_depth,plot_width,plot_depth" }.Concat(list.SelectMany(x => x.Lots.Select(l => x.Id + "," + l.Id + "," + l.Model + "," + l.Role + "," + l.Label + "," + F(l.E) + "," + F(l.N) + "," + F(l.Turn) + "," + F(l.Hx) + "," + F(l.Hz) + "," + F(l.Wide) + "," + F(l.Deep)))));
            return list.Count + " places, " + list.Sum(x => x.Lots.Count) + " sites, " + list.Sum(x => x.Lots.Count(l => l.Role == "home")) + " houses, " + list.Sum(x => x.Lots.Count(l => l.Role == "lot")) + " plots, " + list.Sum(x => x.Lots.Count(l => l.Role == "field")) + " fields. Missing: " + missing.Count + " " + string.Join("; ", missing.Take(40));
        }
    }
}
