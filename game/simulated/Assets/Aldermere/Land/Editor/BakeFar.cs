using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Land;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aldermere.Town.Editing
{
    // Makes the simple version of a settlement that is seen from far away: a box and a roof for every building, in the building's own colours. Runs by itself whenever you save a settlement.
    [InitializeOnLoad]
    public static class BakeFar
    {
        const string Folder = "Assets/Aldermere/Land/Resources/Far/";
        static BakeFar() { EditorSceneManager.sceneSaved += Saved; }
        static void Saved(UnityEngine.SceneManagement.Scene s)
        {
            if (BakeWalk.Quiet || EditorApplication.isPlayingOrWillChangePlaymode || !s.isLoaded) return; if (s.name == "Land") { City(); Again(); } else if (s.path.StartsWith(LandWorld.PlaceFolder)) { One(s); Again(); }
        }
        static void Again() { if (LandWorld.Current != null && LandWorld.Current.Map != null) LandWorld.Current.BuildFar(); }

        struct Simple { public bool Any, Roofed, AlongX; public Bounds Walls, Tower; public float Eaves, Top; public int Wall, Roof, Spire; public bool HasTower; }
        static readonly Dictionary<Mesh, Simple> known = new Dictionary<Mesh, Simple>();
        static int Colour(Vector2 uv) => Mathf.Clamp((int)((1 - uv.y) * 8), 0, 7) * 10 + Mathf.Clamp((int)(uv.x * 8), 0, 7);
        static int Most(Dictionary<int, float> d) => d.Count == 0 ? -1 : d.OrderByDescending(x => x.Value).First().Key;
        static void Count(Dictionary<int, float> d, int c, float area) => d[c] = (d.TryGetValue(c, out float a) ? a : 0) + area;
        static Simple Look(Mesh mesh)
        {
            if (known.TryGetValue(mesh, out var s)) return s; s = new Simple(); var b = mesh.bounds; float side = Mathf.Max(b.size.x, b.size.z);
            if (b.size.y > 1.9f && side > 1.8f)
            {
                s.Any = true; var v = mesh.vertices; var uv = mesh.uv; var t = mesh.GetTriangles(0); var walls = new Dictionary<int, float>(); var roofs = new Dictionary<int, float>(); float roofed = 0;
                for (int i = 0; i < t.Length; i += 3)
                {
                    Vector3 p = v[t[i]], q = v[t[i + 1]], r = v[t[i + 2]], n = Vector3.Cross(q - p, r - p); float area = n.magnitude / 2, y = (p.y + q.y + r.y) / 3; if (area < .0001f) continue; n.Normalize(); int c = uv.Length > 0 ? Colour(uv[t[i]]) : Kit.Stone;
                    if (n.y > .3f && n.y < .97f && y > b.min.y + b.size.y * .3f) { Count(roofs, c, area); roofed += area * n.y; } else if (Mathf.Abs(n.y) < .3f) Count(walls, c, area);
                }
                s.Wall = Most(walls); s.Roof = Most(roofs); if (s.Wall < 0) s.Wall = Kit.Stone; float top = float.MinValue, eaves = float.MaxValue; var plan = new Bounds(); bool any = false;
                if (s.Roof >= 0 && roofed > b.size.x * b.size.z * .28f)
                {
                    for (int i = 0; i < t.Length; i += 3) { Vector3 p = v[t[i]], q = v[t[i + 1]], r = v[t[i + 2]], n = Vector3.Cross(q - p, r - p).normalized; if (n.y < .3f || n.y > .97f || Colour(uv[t[i]]) != s.Roof || (q - p).magnitude + (r - q).magnitude < 2.4f) continue; foreach (var x in new[] { p, q, r }) { if (x.y < b.min.y + b.size.y * .25f) continue; top = Mathf.Max(top, x.y); eaves = Mathf.Min(eaves, x.y); if (any) plan.Encapsulate(x); else { plan = new Bounds(x, Vector3.zero); any = true; } } }
                    if (any && top - eaves > .5f)
                    {
                        s.Roofed = true; s.Eaves = eaves; s.Top = top; float wx = 0, wz = 0; foreach (var x in v) if (x.y > top - .25f && plan.Contains(new Vector3(x.x, plan.center.y, x.z))) { wx = Mathf.Max(wx, Mathf.Abs(x.x - plan.center.x)); wz = Mathf.Max(wz, Mathf.Abs(x.z - plan.center.z)); } s.AlongX = wx > wz; s.Walls = plan;
                    }
                }
                if (!s.Roofed) { s.Walls = b; s.Eaves = s.Top = b.max.y; }
                else if (b.max.y > top + 2.2f)
                {
                    bool first = true; var over = new Dictionary<int, float>(); for (int i = 0; i < t.Length; i += 3) { bool high = true; for (int k = 0; k < 3; k++) if (v[t[i + k]].y < top + .3f) high = false; if (!high) continue; Count(over, Colour(uv[t[i]]), Vector3.Cross(v[t[i + 1]] - v[t[i]], v[t[i + 2]] - v[t[i]]).magnitude); for (int k = 0; k < 3; k++) if (first) { s.Tower = new Bounds(v[t[i + k]], Vector3.zero); first = false; } else s.Tower.Encapsulate(v[t[i + k]]); }
                    s.HasTower = !first && Mathf.Max(s.Tower.size.x, s.Tower.size.z) > 1.2f; s.Spire = Most(over); if (s.Spire < 0) s.HasTower = false;
                }
            }
            return known[mesh] = s;
        }
        // Houses are drawn with the storeys their families need when the story begins, the same as close by.
        static Region start;
        static Mesh Tall(MeshFilter f, TownPlan streets)
        {
            var b = f.GetComponent<TownBuilding>(); if (b == null || string.IsNullOrEmpty(b.site)) return f.sharedMesh; string area = streets != null ? streets.Area : LandSession.City; var place = f.GetComponentInParent<Settlement>(); if (place != null) area = place.area;
            if (start == null) { var trip = Object.FindAnyObjectByType<Carriage>(); start = new LandSession(System.IO.Path.Combine(Application.streamingAssetsPath, "Town"), trip != null ? trip.estateSeed : 1459).Town.EstateRegion; }
            var h = start.HouseAt(area, b.site); return h != null && h.Stage == 5 && HouseMaker.Known(h.Style) && streets != null && streets.Sites.TryGetValue(b.site, out var site) ? HouseMaker.Plain(site, h.Style, h.Storeys, Routine.StairSide(h.Site)) : f.sharedMesh;
        }
        static void Face(Kit k, Vector3 centre, int colour, params Vector3[] p) { if (Vector3.Dot(Vector3.Cross(p[1] - p[0], p[2] - p[0]), (p[0] + p[1] + p[2]) / 3 - centre) < 0) System.Array.Reverse(p); k.Tri(p[0], p[1], p[2], colour); if (p.Length > 3) k.Tri(p[0], p[2], p[3], colour); }
        static void Block(Kit k, float x0, float x1, float y0, float y1, float z0, float z1, int colour, bool lid)
        {
            var c = new Vector3((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2); foreach (float x in new[] { x0, x1 }) Face(k, c, colour, new Vector3(x, y0, z0), new Vector3(x, y1, z0), new Vector3(x, y1, z1), new Vector3(x, y0, z1)); foreach (float z in new[] { z0, z1 }) Face(k, c, colour, new Vector3(x0, y0, z), new Vector3(x1, y0, z), new Vector3(x1, y1, z), new Vector3(x0, y1, z));
            if (lid) Face(k, c, colour, new Vector3(x0, y1, z0), new Vector3(x1, y1, z0), new Vector3(x1, y1, z1), new Vector3(x0, y1, z1));
        }
        const float Root = 9; // walls reach into the ground, because distant land is drawn roughly
        static void Draw(Kit k, Simple s)
        {
            var w = s.Walls; float x0 = w.min.x, x1 = w.max.x, z0 = w.min.z, z1 = w.max.z; if (!s.Roofed) { Block(k, x0, x1, -Root, s.Top, z0, z1, s.Wall, true); return; } const float over = .4f; Block(k, x0 + over, x1 - over, -Root, s.Eaves + .3f, z0 + over, z1 - over, s.Wall, false);
            float cx = (x0 + x1) / 2, cz = (z0 + z1) / 2; var c = new Vector3(cx, s.Eaves - 1, cz); Vector3 A(float x, float z) => new Vector3(x, s.Eaves, z); Vector3 a, b; if (s.AlongX) { a = new Vector3(x0, s.Top, cz); b = new Vector3(x1, s.Top, cz); } else { a = new Vector3(cx, s.Top, z0); b = new Vector3(cx, s.Top, z1); }
            if (s.AlongX) { Face(k, c, s.Roof, A(x0, z0), A(x1, z0), b, a); Face(k, c, s.Roof, A(x0, z1), A(x1, z1), b, a); Face(k, c, s.Wall, A(x0, z0), A(x0, z1), a); Face(k, c, s.Wall, A(x1, z0), A(x1, z1), b); }
            else { Face(k, c, s.Roof, A(x0, z0), A(x0, z1), b, a); Face(k, c, s.Roof, A(x1, z0), A(x1, z1), b, a); Face(k, c, s.Wall, A(x0, z0), A(x1, z0), a); Face(k, c, s.Wall, A(x0, z1), A(x1, z1), b); }
            if (s.HasTower) Block(k, s.Tower.min.x, s.Tower.max.x, s.Eaves, s.Tower.max.y, s.Tower.min.z, s.Tower.max.z, s.Spire, true);
        }
        // A castle or an academy is many buildings in one model. One box would be wrong, so its own large outside surfaces are kept.
        static bool Many(Mesh m, Simple s) => s.HasTower || !s.Roofed && m.bounds.size.y > 4 || Mathf.Max(m.bounds.size.x, m.bounds.size.z) > 15 && m.bounds.size.y > 4;
        static void Great(Kit k, Mesh m)
        {
            bool deep = m.bounds.min.y < -2.5f; /* a bridge: its road lies at zero */ var v = m.vertices; var uv = m.uv; var t = m.GetTriangles(0); for (int i = 0; i < t.Length; i += 3)
            {
                Vector3 p = v[t[i]], q = v[t[i + 1]], r = v[t[i + 2]], n = Vector3.Cross(q - p, r - p); if (n.magnitude < (m.bounds.size.x > 24 ? 3.2f : 1.6f) || n.y < -.3f * n.magnitude) continue; if (!deep) { if (Mathf.Max(p.y, q.y, r.y) < .6f) continue; if (p.y < .6f) p.y = -Root; if (q.y < .6f) q.y = -Root; if (r.y < .6f) r.y = -Root; } k.Tri(p, q, r, uv.Length > 0 ? Colour(uv[t[i]]) : Kit.Stone);
            }
        }
        static int Field(Crop c) => c == Crop.Wheat ? Kit.Gold : c == Crop.Rye ? Kit.Sand : c == Crop.Barley || c == Crop.Hay ? Kit.Straw : c == Crop.Fallow ? Kit.Brown : Kit.Green;
        static string Bake(string name, Vector3 centre, IEnumerable<GameObject> roots, TownPlan streets)
        {
            var map = LandWorld.Current != null ? LandWorld.Current.Map : null; if (map == null) return "The land is not open."; var k = new Kit(); int buildings = 0, fields = 0, missing = 0; Vector3 On(Vector3 at, float up) { at.y = map.Ground(at) + up; return at - centre; }
            foreach (var root in roots)
            {
                foreach (var f in root.GetComponentsInChildren<MeshFilter>()) { if (f.sharedMesh == null && f.GetComponent<TownBuilding>() == null || f.name == "Far" || f.name.StartsWith("Door ") || f.name == "Lock" || f.name == "Streets" || f.GetComponent<Draped>() != null || f.sharedMesh != null && !AssetDatabase.Contains(f.sharedMesh) && f.GetComponent<TownBuilding>() == null) continue; var form = Tall(f, streets); if (form == null) { missing++; continue; } var s = Look(form); if (!s.Any) continue; using (k.In(Matrix4x4.Translate(-centre) * f.transform.localToWorldMatrix)) { if (Many(form, s) && form == f.sharedMesh) Great(k, form); else Draw(k, s); } buildings++; }
                foreach (var f in root.GetComponentsInChildren<DrapedField>()) { var t = f.transform; Vector3 P(float x, float z) => On(t.TransformPoint(new Vector3(x * f.half.x, 0, z * f.half.y)), 1.1f); for (int i = 0; i < 2; i++) k.Quad(P(-1, i - 1), P(-1, i), P(1, i), P(1, i - 1), Field(f.crop)); fields++; }
            }
            if (streets != null) foreach (var l in streets.Links)
            {
                var a = centre + new Vector3(l.A.E, 0, l.A.N); var b = centre + new Vector3(l.B.E, 0, l.B.N); if (streets.NearWater((l.A.E + l.B.E) / 2, (l.A.N + l.B.N) / 2, 0)) continue; var side = new Vector3(b.z - a.z, 0, a.x - b.x).normalized * Mathf.Max(1.2f, l.Width / 2); int n = Mathf.Max(1, Mathf.CeilToInt(l.Length / 40));
                for (int i = 0; i < n; i++) { Vector3 p = Vector3.Lerp(a, b, (float)i / n), q = Vector3.Lerp(a, b, (i + 1f) / n); k.Quad(On(p - side, .6f), On(q - side, .6f), On(q + side, .6f), On(p + side, .6f), Kit.Straw); }
            }
            Directory.CreateDirectory(Folder); string path = Folder + name + ".asset"; var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (k.Vertices == 0) { if (old != null) old.Clear(); return name + " empty"; } var mesh = k.Bake(name); if (old != null) { EditorUtility.CopySerialized(mesh, old); BuildTown.Redraw(old); Object.DestroyImmediate(mesh); EditorUtility.SetDirty(old); } else AssetDatabase.CreateAsset(mesh, path);
            return name + " " + buildings + " buildings " + fields + " fields " + k.Vertices + (missing > 0 ? " MISSING " + missing : "");
        }
        public static string City() { var town = Object.FindAnyObjectByType<LivingTown>(); return town == null ? "no town" : Bake(FarPlaces.Town, Vector3.zero, new[] { town.contents.gameObject }, town.CityPlan ?? TownPlan.Load("Assets/StreamingAssets/Town", false)); }
        static string One(UnityEngine.SceneManagement.Scene scene)
        {
            var spot = AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Aldermere/Land/Resources/EstateScenes.txt").text.Split('\n').Select(l => l.Trim().Split(',')).FirstOrDefault(l => l[0] == scene.name); if (spot == null) return scene.name + " is not on the list"; var plain = System.Globalization.CultureInfo.InvariantCulture; var centre = new Vector3(float.Parse(spot[1], plain), 0, float.Parse(spot[2], plain));
            var roots = scene.GetRootGameObjects(); string area = roots.Select(g => g.GetComponent<Settlement>()).FirstOrDefault(s => s != null)?.area; return Bake(scene.name, centre, roots, area == null || area == LandSession.City ? null : EstatePlans.Get(area));
        }
        /// <summary>Bakes several scenes in one go.</summary>
        public static string Batch(int from, int count)
        {
            var files = Directory.GetFiles(LandWorld.PlaceFolder, "*.unity").Select(f => f.Replace('\\', '/')).OrderBy(f => f, System.StringComparer.Ordinal).Skip(from).Take(count).ToList(); string last = "";
            foreach (var path in files) { var scene = SceneManager.GetSceneByPath(path); bool shut = !scene.isLoaded; if (shut) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); last = One(scene); if (shut) EditorSceneManager.CloseScene(scene, true); }
            AssetDatabase.SaveAssets(); return files.Count + " done, " + last;
        }
        [MenuItem("Aldermere/Settlements/Refresh how every place looks from far away", priority = 45)]
        static void All() { try { Debug.Log(City()); for (int i = 0; i < 400; i += 10) { EditorUtility.DisplayProgressBar("Far away", "Drawing every settlement", i / 320f); if (Batch(i, 10).StartsWith("0 ")) break; } Again(); } finally { EditorUtility.ClearProgressBar(); } }
    }
}
