using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;

namespace Aldermere.Town
{
    // The streets and buildings of Aldermere in true map metres (east, north). No Unity types, so the fast test runner checks the same town.
    public sealed class TownPlan
    {
        public sealed class Node { public string Id; public float E, N; public int Index; }
        public sealed class Link { public Node A, B; public float Width, Length; }
        // Turn is the compass direction the front door faces, in degrees.
        public sealed class Site
        {
            public string Id, Model, Role, Label;
            public float E, N, Turn, Hx, Hz;
            public float FaceE => (float)Math.Sin(Turn * Math.PI / 180);
            public float FaceN => (float)Math.Cos(Turn * Math.PI / 180);
            // right and ahead are measured from the centre, looking out through the door
            public Spot At(float right, float ahead, bool indoors = false) =>
                new Spot { Site = this, E = E + FaceE * ahead + FaceN * right, N = N + FaceN * ahead - FaceE * right, Turn = Turn, Indoors = indoors };
            public Spot Door => At(0, Hz + 1.1f);
        }
        public sealed class Spot { public Site Site; public float E, N, Turn; public bool Indoors; public Link Link; public float Along; }

        // The town is square to the river, which runs 25 degrees off north here. u points across the water to the east bank, v points upstream.
        const double Lean = 25.283 * Math.PI / 180;
        static readonly float C = (float)Math.Cos(Lean), S = (float)Math.Sin(Lean);
        public const float RiverE = -29, SmithyU = -72, SmithyV = -20;
        public static float East(float u, float v) => RiverE + C * u + S * v;
        public static float North(float u, float v) => -S * u + C * v;
        // The twelve residents' own quarter keeps the exact distances their simulation uses.
        public static float QuarterEast(float x, float z) => East(SmithyU - z, SmithyV + x);
        public static float QuarterNorth(float x, float z) => North(SmithyU - z, SmithyV + x);
        public const float QuarterTurn = -64.717f; // compass direction of the quarter's own z axis

        public readonly Dictionary<string, Node> Nodes = new Dictionary<string, Node>();
        public readonly List<Link> Links = new List<Link>();
        public readonly Dictionary<string, Site> Sites = new Dictionary<string, Site>();
        float[,] far; int[,] via;

        static float Num(string s) => float.Parse(s, CultureInfo.InvariantCulture);
        public static TownPlan Load(string folder)
        {
            var t = new TownPlan();
            foreach (var r in Table.Rows(folder, "streets")) t.Nodes.Add(r[0], new Node { Id = r[0], E = Num(r[1]), N = Num(r[2]), Index = t.Nodes.Count });
            foreach (var r in Table.Rows(folder, "links")) t.Join(r[0], r[1], Num(r[2]));
            foreach (var r in Table.Rows(folder, "buildings"))
                t.Sites.Add(r[0], new Site { Id = r[0], Model = r[1], Role = r[2], Label = r[3], E = Num(r[4]), N = Num(r[5]), Turn = Num(r[6]), Hx = Num(r[7]), Hz = Num(r[8]) });
            t.Measure(); return t;
        }
        public void Join(string a, string b, float width)
        {
            var x = Nodes[a]; var y = Nodes[b]; Links.Add(new Link { A = x, B = y, Width = width, Length = Gap(x.E, x.N, y.E, y.N) });
        }
        public static float Gap(float e, float n, float e2, float n2) => (float)Math.Sqrt((e - e2) * (e - e2) + (n - n2) * (n - n2));

        public void Measure() // shortest way between every pair of corners
        {
            int n = Nodes.Count; far = new float[n, n]; via = new int[n, n];
            for (int i = 0; i < n; i++) for (int j = 0; j < n; j++) { far[i, j] = i == j ? 0 : 1e9f; via[i, j] = -1; }
            foreach (var l in Links) far[l.A.Index, l.B.Index] = far[l.B.Index, l.A.Index] = l.Length;
            for (int k = 0; k < n; k++) for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
                if (far[i, k] + far[k, j] < far[i, j] - 0.001f) { far[i, j] = far[i, k] + far[k, j]; via[i, j] = k; }
            order = Nodes.Values.OrderBy(x => x.Index).ToArray();
        }
        Node[] order;
        public float Distance(string a, string b) => far[Nodes[a].Index, Nodes[b].Index];
        void Corners(int a, int b, List<Node> into) { int k = via[a, b]; if (k < 0) { into.Add(order[b]); return; } Corners(a, k, into); Corners(k, b, into); }

        // Where the nearest street passes this spot.
        public void Attach(Spot s)
        {
            float best = float.MaxValue;
            foreach (var l in Links)
            {
                float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Math.Max(0, Math.Min(1, ((s.E - l.A.E) * de + (s.N - l.A.N) * dn) / (l.Length * l.Length)));
                float d = Gap(s.E, s.N, l.A.E + de * t, l.A.N + dn * t); if (d >= best) continue; best = d; s.Link = l; s.Along = t * l.Length;
            }
        }
        static float[] On(Link l, float along) { float t = along / l.Length; return new[] { l.A.E + (l.B.E - l.A.E) * t, l.A.N + (l.B.N - l.A.N) * t }; }

        // A walk along the streets from one spot to another, as corner points.
        public List<float[]> Route(Spot a, Spot b)
        {
            if(a.Indoors && b.Indoors && a.Site==b.Site) return new List<float[]>{new[]{a.E,a.N},new[]{b.E,b.N}};
            var exit=a.Indoors?a.Site.Door:a; var entry=b.Indoors?b.Site.Door:b;
            if (exit.Link == null) Attach(exit); if (entry.Link == null) Attach(entry);
            a.Link=exit.Link; a.Along=exit.Along; b.Link=entry.Link; b.Along=entry.Along;
            var r = new List<float[]> { new[] { a.E, a.N } };
            if (a.Indoors)
            {
                var inner=a.Site.At(0,a.Site.Hz-.8f);
                r.Add(new[]{inner.E,inner.N});
                r.Add(new[]{exit.E,exit.N});
            }
            bool same = a.Site != null && a.Site == b.Site;
            if (!same)
            {
                r.Add(On(a.Link, a.Along));
                if (a.Link != b.Link)
                {
                    float best = float.MaxValue; Node from = null, to = null;
                    foreach (var x in new[] { a.Link.A, a.Link.B }) foreach (var y in new[] { b.Link.A, b.Link.B })
                    {
                        float d = (x == a.Link.A ? a.Along : a.Link.Length - a.Along) + far[x.Index, y.Index] + (y == b.Link.A ? b.Along : b.Link.Length - b.Along);
                        if (d < best) { best = d; from = x; to = y; }
                    }
                    r.Add(new[] { from.E, from.N });
                    if (from != to) { var c = new List<Node>(); Corners(from.Index, to.Index, c); foreach (var n in c) r.Add(new[] { n.E, n.N }); }
                }
                r.Add(On(b.Link, b.Along));
            }
            if (b.Indoors)
            {
                var inner=b.Site.At(0,b.Site.Hz-.8f);
                r.Add(new[]{entry.E,entry.N});
                r.Add(new[]{inner.E,inner.N});
            }
            r.Add(new[] { b.E, b.N });
            RoundCounter(r,a,true);
            RoundCounter(r,b,false);
            for (int i = r.Count - 1; i > 0; i--) if (Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]) < 0.05f) r.RemoveAt(i);
            return r;
        }
        // A market lane can lie behind the counter. Approach the shopper's
        // side around the nearest end. Leave space for corner smoothing.
        static void RoundCounter(List<float[]> route,Spot stop,bool leaving)
        {
            var s=stop.Site;
            if(s?.Role!="stall" || route.Count<3) return;
            float u=s.FaceE,v=s.FaceN;
            float front=(stop.E-s.E)*u+(stop.N-s.N)*v;
            if(front<s.Hz) return; // staff station
            int index=leaving?1:route.Count-1;
            var road=route[leaving?1:index-1];
            float x=road[0]-s.E,z=road[1]-s.N;
            float depth=x*u+z*v;
            if(depth>=s.Hz+.35f) return;
            float side=(stop.E-s.E+x)*v-(stop.N-s.N+z)*u;
            float end=(side<0?-1:1)*(s.Hx+1.15f);
            var near=s.At(end,s.Hz+1.05f);
            var far=s.At(end,Math.Min(depth,-s.Hz-.95f));
            route.Insert(index,new[]{near.E,near.N});
            route.Insert(leaving?index+1:index,new[]{far.E,far.N});
        }
        public static float Length(List<float[]> r) { float d = 0; for (int i = 1; i < r.Count; i++) d += Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]); return d; }
        public static void Sample(List<float[]> r, float metres, out float e, out float n, out float de, out float dn)
        {
            de = 0; dn = 1; e = r[0][0]; n = r[0][1];
            for (int i = 1; i < r.Count; i++)
            {
                float d = Gap(r[i][0], r[i][1], r[i - 1][0], r[i - 1][1]); if (d < 0.0001f) continue;
                de = (r[i][0] - r[i - 1][0]) / d; dn = (r[i][1] - r[i - 1][1]) / d;
                if (metres <= d || i == r.Count - 1) { float m = Math.Max(0, Math.Min(d, metres)); e = r[i - 1][0] + de * m; n = r[i - 1][1] + dn * m; return; }
                metres -= d;
            }
        }
    }
}
