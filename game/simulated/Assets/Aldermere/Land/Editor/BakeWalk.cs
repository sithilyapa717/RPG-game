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
    // Turns the real shapes of a settlement into the map people walk by. Runs by itself whenever you save a settlement or the main scene, so people walk around what you add.
    [InitializeOnLoad]
    public static class BakeWalk
    {
        const string Folder = "Assets/StreamingAssets/Estate/walk/"; const float Low = .32f, High = 1.75f;
        static BakeWalk() { EditorSceneManager.sceneSaved += Saved; }
        public static bool Quiet;
        static void Saved(UnityEngine.SceneManagement.Scene s)
        {
            if (Quiet || EditorApplication.isPlayingOrWillChangePlaymode || !s.isLoaded) return; if (s.name == "Land") { City(); return; }
            if (s.path.StartsWith(LandWorld.PlaceFolder)) foreach (var g in s.GetRootGameObjects()) if (g.TryGetComponent<Settlement>(out var place)) { if (place.area == LandSession.City) City(); else Place(place); }
        }
        static readonly List<Vector3> points = new List<Vector3>(); static readonly Dictionary<Mesh, (Vector3[] v, int[] t)> shapes = new Dictionary<Mesh, (Vector3[], int[])>();

        static bool Skip(Transform t, Transform root)
        {
            for (var p = t; p != null && p != root; p = p.parent)
            {
                if (p.name == "Far" || p.name.StartsWith("Door ") || p.name == "Lock" || p.name.StartsWith("Steps of") || p.name.StartsWith("Stone base") || p.name == "Chicken") return true;
                if (p.GetComponent<Draped>() != null || p.TryGetComponent<Deck>(out var deck) && deck.flat <= 0 || p.GetComponent<Herd>() != null) return true;
                if (p.TryGetComponent<TownBuilding>(out var b) && (b.site.StartsWith("house:") || b.site.StartsWith("home:") || b.site.StartsWith("lot"))) return true;
            }
            return false;
        }
        /// <summary>Stamps every solid shape between knee and head height.</summary>
        static void Stamp(WalkMap map, Transform root, Vector3 centre, Transform bridge)
        {
            foreach (var f in root.GetComponentsInChildren<MeshFilter>())
            {
                if (f.sharedMesh == null || Skip(f.transform, root) || bridge != null && f.transform.IsChildOf(bridge)) continue; if (f.TryGetComponent<MeshRenderer>(out var r) && !r.enabled) continue;
                if (!shapes.TryGetValue(f.sharedMesh, out var m)) { var tri = new List<int>(); for (int i = 0; i < f.sharedMesh.subMeshCount; i++) tri.AddRange(f.sharedMesh.GetTriangles(i)); shapes[f.sharedMesh] = m = (f.sharedMesh.vertices, tri.ToArray()); }
                var to = f.transform.localToWorldMatrix; var raised = f.GetComponentInParent<Floors>(); if (raised != null && raised.pieces.Length == 0) raised = null; float floor = f.transform.position.y; if (f.TryGetComponent<TownBuilding>(out var room) && room.Enterable) floor += room.floor;
                // People walk on top of a pier, between its two long edges.
                if (f.GetComponentInParent<Deck>() is Deck pier && pier.flat > 0) { floor = pier.transform.position.y + pier.flat; for (int side = -1; side <= 1; side += 2) for (float z = -pier.length / 2 + 1.3f; z <= pier.length / 2 - 1.3f; z += .1f) { var edge = pier.transform.TransformPoint(new Vector3(side * pier.width / 2, 0, z)) - centre; map.Stamp(WalkMap.At(edge.x), WalkMap.At(edge.z)); } }
                for (int i = 0; i < m.t.Length; i += 3) Triangle(map, to.MultiplyPoint3x4(m.v[m.t[i]]) - centre, to.MultiplyPoint3x4(m.v[m.t[i + 1]]) - centre, to.MultiplyPoint3x4(m.v[m.t[i + 2]]) - centre, floor - centre.y, raised, centre);
            }
        }
        static readonly List<Vector3> cut = new List<Vector3>(), next = new List<Vector3>();
        static void Clip(float at, float sign) { next.Clear(); for (int i = 0; i < cut.Count; i++) { Vector3 a = cut[i], b = cut[(i + 1) % cut.Count]; float p = (a.y - at) * sign, q = (b.y - at) * sign; if (p >= 0) next.Add(a); if (p >= 0 != q >= 0) next.Add(Vector3.Lerp(a, b, p / (p - q))); } cut.Clear(); cut.AddRange(next); }
        static void Triangle(WalkMap map, Vector3 a, Vector3 b, Vector3 c, float floor, Floors raised, Vector3 centre)
        {
            float lo = Mathf.Min(a.y, Mathf.Min(b.y, c.y)) - floor, hi = Mathf.Max(a.y, Mathf.Max(b.y, c.y)) - floor, top = High; if (raised != null) foreach (var p in raised.pieces) top = Mathf.Max(top, Mathf.Max(p.back, p.front) + High); if (hi < Low || lo > top) return; cut.Clear(); cut.Add(a); cut.Add(b); cut.Add(c); Clip(floor + Low, 1); if (cut.Count > 2) Clip(floor + top, -1); if (cut.Count < 3) return;
            for (int k = 1; k + 1 < cut.Count; k++)
            {
                Vector3 p = cut[0], u = cut[k] - p, v = cut[k + 1] - p; float uy = u.y, vy = v.y; u.y = v.y = 0; int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(u.magnitude, Mathf.Max(v.magnitude, (u - v).magnitude)) / .11f));
                for (int i = 0; i <= n; i++) for (int j = 0; j <= n - i; j++) { var at = p + u * i / n + v * j / n; if (raised != null) { var d = raised.transform.InverseTransformPoint(at + centre); float body = p.y + uy * i / n + vy * j / n - floor - raised.Height(d.x, d.z); if (body < Low || body > High) continue; } map.Stamp(WalkMap.At(at.x), WalkMap.At(at.z)); }
            }
        }
        static string Write(WalkMap map, string area)
        {
            // A counter or a watch room may be closed off all round, so the places where people work stay as they are.
            var used = new List<float[]>(); var home = TownPlan.Load("Assets/StreamingAssets/Town", false); var plan = area == LandSession.City ? home : EstatePlans.Get(area);
            if (plan != null) foreach (var s in plan.Sites.Values) { if (TownPlan.Rooms.TryGetValue(s.Model, out var rooms)) foreach (var kind in rooms.Values) foreach (var p in kind) { var at = s.At(p.X, p.Z); used.Add(new[] { at.E, at.N }); } if (s.Id.StartsWith("place:") || s.Id.StartsWith("home:")) used.Add(new[] { s.E, s.N }); }
            map.Fill(60, used); Directory.CreateDirectory(Folder); map.Save(Folder + area + ".bytes"); return area + " " + map.Tiles;
        }
        public static string Place(Settlement s) { var map = new WalkMap(); Stamp(map, s.transform, new Vector3(s.transform.position.x, 0, s.transform.position.z), null); return Write(map, s.area); }
        /// <summary>Aldermere is the main scene's town together with the fields and yards round it.</summary>
        public static string City()
        {
            var town = Object.FindAnyObjectByType<LivingTown>(); if (town == null) return "no town open"; var map = new WalkMap(); Stamp(map, town.contents.transform, Vector3.zero, town.bridge);
            string path = LandWorld.PlaceFolder + LandSession.City + ".unity"; var around = SceneManager.GetSceneByPath(path); bool shut = !around.isLoaded; if (shut && File.Exists(path)) around = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive);
            if (around.isLoaded) foreach (var g in around.GetRootGameObjects()) Stamp(map, g.transform, Vector3.zero, null); if (shut && around.isLoaded) EditorSceneManager.CloseScene(around, true); return Write(map, LandSession.City);
        }
        /// <summary>Bakes several settlements in one go.</summary>
        public static string Batch(int from, int count)
        {
            var files = Directory.GetFiles(LandWorld.PlaceFolder, "*.unity").Select(f => f.Replace('\\', '/')).Where(f => !f.Contains("Wild_") && !f.EndsWith("/" + LandSession.City + ".unity")).OrderBy(f => f, System.StringComparer.Ordinal).Skip(from).Take(count).ToList(); int tiles = 0;
            foreach (var path in files)
            {
                var scene = SceneManager.GetSceneByPath(path); bool shut = !scene.isLoaded; if (shut) scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Additive); foreach (var g in scene.GetRootGameObjects()) if (g.TryGetComponent<Settlement>(out var s)) tiles += int.Parse(Place(s).Split(' ')[1]); if (shut) EditorSceneManager.CloseScene(scene, true);
            }
            shapes.Clear(); return files.Count + " settlements, " + tiles + " tiles";
        }
        [MenuItem("Aldermere/Settlements/Teach people the way around everything", priority = 44)]
        static void All() { try { Debug.Log(City()); for (int i = 0; i < 200; i += 10) { EditorUtility.DisplayProgressBar("Walking map", "Looking at every settlement", i / 200f); Batch(i, 10); } } finally { EditorUtility.ClearProgressBar(); } }
    }
}
