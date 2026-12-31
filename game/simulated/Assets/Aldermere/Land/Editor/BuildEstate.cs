using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Land;
using Aldermere.Town.Scene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace Aldermere.Town.Editing
{
    // Puts every settlement, bridge and ruin of the plan into small scenes that load as you travel. The land is only read. Land.unity is not changed.
    public static class BuildEstate
    {
        const string Models = "Assets/Aldermere/Town/Models/", Out = LandWorld.PlaceFolder, List = "Assets/Aldermere/Land/Resources/EstateScenes.txt", Notes = "../../research_notes/Aldermere world design/";
        static readonly Dictionary<string, GameObject> prefabs = new Dictionary<string, GameObject>(); static readonly SortedSet<string> absent = new SortedSet<string>(); static Material paint; static TownPlan plan; static Transform root; static List<Vector3> lamps; static uint seed;
        static float Rnd(float lo, float hi) { seed = seed * 1664525u + 1013904223u; return lo + (hi - lo) * ((seed >> 8 & 0xffff) / 65536f); }
        static GameObject Prefab(string name) { if (!prefabs.TryGetValue(name, out var g) || g == null) prefabs[name] = g = AssetDatabase.LoadAssetAtPath<GameObject>(Models + name + ".prefab"); if (g == null) absent.Add(name); return g; }

        /// <summary>The list of models the game may need while playing.</summary>
        public static string Art()
        {
            const string path = "Assets/Aldermere/Land/Resources/EstateArt.asset"; var art = AssetDatabase.LoadAssetAtPath<EstateArt>(path); if (art == null) AssetDatabase.CreateAsset(art = ScriptableObject.CreateInstance<EstateArt>(), path);
            var names = new[] { "Cottage1", "Cottage2", "Cottage3", "StoneCottage1", "StoneCottage2", "StoneCottage3", "Farmhouse", "Lot", "Rubble", "Footings", "FrameHouse", "ShellHouse", "Scaffold", "HorseCart", "Carriage" }.Concat("ABCDEF".SelectMany(c => new[] { "House" + c, "House" + c + "1", "House" + c + "2", "House" + c + "3" })); art.models = names.Select(n => AssetDatabase.LoadAssetAtPath<GameObject>(Models + n + ".prefab")).Where(g => g != null).ToArray();
            art.folk = Enumerable.Range(1, 12).Select(i => AssetDatabase.LoadAssetAtPath<GameObject>(Models + "Person" + i + ".prefab")).ToArray(); art.paint = AssetDatabase.LoadAssetAtPath<Material>(Models + "Town.mat"); art.glass = AssetDatabase.LoadAssetAtPath<Material>(Models + "LampGlass.mat"); art.street = Street(); EditorUtility.SetDirty(art); AssetDatabase.SaveAssets(); return string.Join(" ", art.models.Select(m => m.name));
        }

        // The town's own paint on the shader for thin things on the ground.
        static Material Street()
        {
            const string path = "Assets/Aldermere/Land/Resources/Street.mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m != null) return m; m = new Material(AssetDatabase.LoadAssetAtPath<Material>(Models + "Town.mat")) { shader = Shader.Find("Aldermere/Draped Paint"), name = "Street" }; AssetDatabase.CreateAsset(m, path); return m;
        }

        static float H(float e, float n) => EstateLayout.Height(plan.CentreE + e, plan.CentreN + n);
        static Transform Group(string name) { var g = new GameObject(name); g.transform.SetParent(root, false); return g.transform; }
        static void Range(float e, float n, float turn, Vector2 half, out float low, out float high) { low = float.MaxValue; high = float.MinValue; var q = Quaternion.Euler(0, turn, 0); for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) { var d = q * new Vector3(half.x * i / 2, 0, half.y * j / 2); float h = H(e + d.x, n + d.z); low = Mathf.Min(low, h); high = Mathf.Max(high, h); } }
        static GameObject Put(string model, string name, Transform parent, float e, float n, float turn, Vector2 half, float lift = 0)
        {
            var p = Prefab(model); if (p == null) return null; Range(e, n, turn, half, out _, out float high); var g = (GameObject)PrefabUtility.InstantiatePrefab(p, parent); g.name = name; g.transform.SetLocalPositionAndRotation(new Vector3(e, high + lift, n), Quaternion.Euler(0, turn, 0)); var s = g.AddComponent<Grounded>(); s.half = half; s.lift = lift; return g;
        }
        static bool Free(float e, float n, float r) { foreach (var s in plan.Sites.Values) { float de = e - s.E, dn = n - s.N; if (Mathf.Abs(de * s.FaceN - dn * s.FaceE) < Mathf.Max(s.Hx, s.Wide) + r && Mathf.Abs(de * s.FaceE + dn * s.FaceN) < Mathf.Max(s.Hz, s.Deep) + r) return false; } return !plan.NearWater(e, n, 3); }
        static bool OffStreet(float e, float n, float r) { foreach (var l in plan.Links) { float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Mathf.Clamp01(((e - l.A.E) * de + (n - l.A.N) * dn) / Mathf.Max(.01f, l.Length * l.Length)); if (TownPlan.Gap(e, n, l.A.E + de * t, l.A.N + dn * t) < l.Width / 2 + r) return false; } return true; }

        static void Site(TownPlan.Site s, Transform houses, Transform work, Transform land)
        {
            string label = (s.Label.Length > 0 ? s.Label : s.Model) + " (" + s.Id + ")"; if (s.Role == "field" || s.Role == "pasture")
            {
                var g = new GameObject(label); g.transform.SetParent(land, false); g.transform.SetLocalPositionAndRotation(new Vector3(s.E, H(s.E, s.N), s.N), Quaternion.Euler(0, s.Turn, 0)); var f = g.AddComponent<DrapedField>(); f.paint = paint; f.half = new Vector2(s.Hx, s.Hz); f.fenced = s.Role == "pasture"; f.crop = f.fenced ? Crop.Grass : (Crop)System.Enum.Parse(typeof(Crop), s.Model.Substring(5)); if (!f.fenced) return;
                string kind = s.Model.StartsWith("Pasture") ? s.Model.Substring(7) : "Sheep"; if (kind == "Sheep" && s.Model != "PastureSheep") { f.fenced = false; var fold = Put(s.Model, label + " fences", land, s.E, s.N, s.Turn, new Vector2(s.Hx, s.Hz) * .6f); } var herd = g.AddComponent<Herd>(); herd.half = f.half; int count = Mathf.Clamp(Mathf.RoundToInt(s.Hx * s.Hz / (kind == "Sheep" || kind == "Goat" ? 20 : 30)), 3, 9); var all = new List<Transform>(); for (int i = 0; i < count; i++) { var at = s.At(Mathf.Sin(i * 2.4f + s.E) * s.Hx * .72f, Mathf.Cos(i * 1.7f + s.N) * s.Hz * .68f); var b = Put(kind == "Cow" && i % 2 == 1 ? "CowPied" : kind, kind, g.transform, 0, 0, Rnd(0, 360), Vector2.one * .2f); if (b == null) continue; b.transform.position = new Vector3(at.E, H(at.E, at.N), at.N); all.Add(b.transform); }
                herd.animals = all.ToArray(); var tr = s.At(-s.Hx * .6f, s.Hz - 1.4f); Put("Trough", "Trough", land, tr.E, tr.N, s.Turn, new Vector2(1, .3f)); return;
            }
            bool home = s.Role == "home" || s.Role == "lot"; bool flat = s.Model == "Pier" || s.Model == "FishWeir"; var half = new Vector2(s.Hx, s.Hz); Range(s.E, s.N, s.Turn, half, out float low, out float high);
            var o = Put(s.Model, label, home ? houses : work, s.E, s.N, s.Turn, half); if (o == null) return; if (flat) { var bank = s.At(0, -s.Hz); var p = o.transform.localPosition; p.y = H(bank.E, bank.N) - .35f; float a2 = H(s.At(0, s.Hz).E, s.At(0, s.Hz).N); p.y = Mathf.Max(p.y, a2 - .35f); o.transform.localPosition = p; Object.DestroyImmediate(o.GetComponent<Grounded>()); }
            if (!o.TryGetComponent<TownBuilding>(out var b2)) b2 = o.AddComponent<TownBuilding>(); b2.site = s.Id; if (flat || s.Role == "lot" || s.Model == "Bench" || s.Model.StartsWith("Stall")) return;
            // Houses on a slope stand on a stone base, with steps down to the street.
            if (high - low > .55f && !TownPlan.Ground(s.Role)) { var f = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("StoneBase"), home ? houses : work); f.name = "Stone base of " + s.Id; float deep = high - low + .5f; f.transform.SetLocalPositionAndRotation(new Vector3(s.E, high - deep + .06f, s.N), Quaternion.Euler(0, s.Turn, 0)); f.transform.localScale = new Vector3(s.Hx * 2 - .5f, deep, s.Hz * 2 - .5f); }
            if (!TownPlan.OpenSided(s.Model) && !TownPlan.Ground(s.Role)) foreach (var edge in Doorsteps(s.Model)) { var door = s.At(edge.x, edge.z + 1); float drop = high - H(door.E, door.N); if (drop < .3f) continue; door = s.At(edge.x, edge.z - .08f); drop += .12f; var f = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("FrontSteps"), home ? houses : work); f.name = "Steps of " + s.Id; f.transform.SetLocalPositionAndRotation(new Vector3(door.E, high + .12f - drop, door.N), Quaternion.Euler(0, s.Turn, 0)); f.transform.localScale = new Vector3(edge.w, drop, Mathf.Clamp(drop * 1.4f, .8f, 1.6f)); }
            for (int i = 0; i < 3 && (s.Model == "Farmhouse" || s.Role == "home" && plan.Sites.Count < 60 && i < 1); i++) { var at = s.At(Rnd(-s.Hx, s.Hx), s.Hz + Rnd(1, 2.2f)); if (Free(at.E, at.N, .1f)) Put("Chicken", "Chicken", land, at.E, at.N, Rnd(0, 360), Vector2.one * .1f); }
            if (s.Role == "barn") { var at = s.At(-s.Hx - 2.4f, 0); if (Free(at.E, at.N, 1.6f) && OffStreet(at.E, at.N, 1.6f)) Put("Haystack", "Haystack", land, at.E, at.N, 0, Vector2.one); }
            if (s.Role == "store" || s.Role == "barn" || s.Role == "mill") { var at = s.At(s.Hx + 1.8f, s.Hz - 2); if (Free(at.E, at.N, 1.2f) && OffStreet(at.E, at.N, 1)) Put("Cart", "Cart", land, at.E, at.N, s.Turn + 90, Vector2.one); }
        }
        static readonly Dictionary<string, List<Vector4>> steps = new Dictionary<string, List<Vector4>>();
        static List<Vector4> Doorsteps(string model) { if (!steps.TryGetValue(model, out var l)) steps[model] = l = TownModels.All.TryGetValue(model, out var draw) ? draw().Kit.Steps : new List<Vector4>(); return l; }
        static void Lights(string kind)
        {
            float gap = kind == "town" ? 30 : kind == "village" ? 36 : 48; int most = kind == "town" ? 70 : kind == "village" ? 26 : 5; if (kind == "farm" || kind == "city") return; var posts = new List<Vector2>(); var parent = Group("Street lamps");
            foreach (var l in plan.Links.Where(l => l.Width >= 3.4f).OrderBy(l => l.A.E * l.A.E + l.A.N * l.A.N)) for (float t = 3; t < l.Length - 1; t += 4)
            {
                float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length; int side = posts.Count % 2 == 0 ? 1 : -1; float off = l.Width / 2 + .5f, e = l.A.E + de * t + dn * side * off, n = l.A.N + dn * t - de * side * off; if (posts.Count >= most) return; if (posts.Any(p => (p - new Vector2(e, n)).sqrMagnitude < gap * gap) || !Free(e, n, .3f) || !OffStreet(e, n, .25f)) continue;
                posts.Add(new Vector2(e, n)); var g = Put("LampPost", "Lamp", parent, e, n, Mathf.Atan2(-dn * side, de * side) * Mathf.Rad2Deg, Vector2.one * .1f); if (g != null) lamps.Add(new Vector3(e, g.transform.localPosition.y + 2.7f, n) );
            }
        }
        static string Path(string id) => Out + id + ".unity";

        /// <summary>Makes the scenes of these places again from their plan. Hand changes inside those scenes are replaced.</summary>
        public static string Places(string only)
        {
            Prepare(); var plans = TownPlan.LoadEstate("Assets/StreamingAssets/Estate"); var kinds = Table.Rows("Assets/StreamingAssets/Estate", "areas").ToDictionary(r => r[0], r => (kind: r[4], name: r[6])); var ids = only.Split(' ').Where(x => x.Length > 0).ToList(); int objects = 0, n = 0; foreach (var id in ids)
            {
                bool city = id == LandSession.City; plan = city ? TownPlan.Load("Assets/StreamingAssets/Town") : plans[id]; string kind = city ? "city" : kinds[id].kind; seed = (uint)id.GetHashCode() | 1; seed = 2166136261; foreach (char c in id) seed = unchecked((seed ^ c) * 16777619); lamps = new List<Vector3>();
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive); var g = new GameObject(city ? "Around Aldermere" : kinds[id].name); SceneManager.MoveGameObjectToScene(g, scene); root = g.transform; Transform houses = Group("Houses and plots"), work = Group("Work, shops and landmarks"), land = Group("Fields, animals and goods");
                var own = city ? new HashSet<string>(Table.Rows("Assets/StreamingAssets/Estate", "city").Select(r => r[1])) : null; foreach (var s in plan.Sites.Values) if (own == null || own.Contains(s.Id)) Site(s, houses, work, land);
                if (!city) { var st = new GameObject("Streets"); st.transform.SetParent(root, false); var d = st.AddComponent<DrapedStreets>(); d.area = id; d.paint = paint; Lights(kind); foreach (var l in plan.Links.Where(l => l.Width >= 3 && Mathf.Abs(TownPlan.Gap(0, 0, l.A.E, l.A.N) - TownPlan.Gap(0, 0, l.B.E, l.B.N)) > 2).GroupBy(l => Mathf.RoundToInt(Mathf.Atan2(l.A.E, l.A.N) * 1.5f)).Select(x => x.OrderByDescending(l => l.A.E * l.A.E + l.A.N * l.A.N).First()).Take(4)) { float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length, off = l.Width / 2 + .8f, e = l.A.E + dn * off, m = l.A.N - de * off; if (Free(e, m, .3f) && OffStreet(e, m, .3f)) Put("Signpost", "Signpost", land, e, m, Mathf.Atan2(de, dn) * Mathf.Rad2Deg, Vector2.one * .1f); } }
                g.transform.position = new Vector3(plan.CentreE, 0, plan.CentreN); var place = g.AddComponent<Settlement>(); place.area = id; place.lamps = lamps.ToArray(); foreach (Transform t in root) if (t.childCount == 0 && t.name != "Streets") Object.DestroyImmediate(t.gameObject);
                objects += g.GetComponentsInChildren<Transform>().Length; EditorSceneManager.SaveScene(scene, Path(id)); EditorSceneManager.CloseScene(scene, true); if (++n % 10 == 0) EstateLayout.Forget();
            }
            EstateLayout.Forget(); return n + " places, " + objects + " objects" + (absent.Count > 0 ? ", no model for " + string.Join(" ", absent) : "");
        }
        static void Prepare() { prefabs.Clear(); absent.Clear(); paint = Street(); if (!AssetDatabase.IsValidFolder("Assets/Aldermere/Land/Settlements")) AssetDatabase.CreateFolder("Assets/Aldermere/Land", "Settlements"); }

        // ---------- bridges and old ruins ----------
        static bool Cross(Vector3 a, Vector3 b, Vector3 c, Vector3 d, out Vector3 at) { at = default; float x = (b.x - a.x) * (d.z - c.z) - (b.z - a.z) * (d.x - c.x); if (Mathf.Abs(x) < .001f) return false; float t = ((c.x - a.x) * (d.z - c.z) - (c.z - a.z) * (d.x - c.x)) / x, u = ((c.x - a.x) * (b.z - a.z) - (c.z - a.z) * (b.x - a.x)) / x; if (t < 0 || t > 1 || u < 0 || u > 1) return false; at = Vector3.Lerp(a, b, t); return true; }
        public static string Wild()
        {
            Prepare(); plan = new TownPlan { Area = "wild" }; var map = Object.FindAnyObjectByType<LandWorld>().Map; var rivers = map.Paths.Where(p => p.River).ToList(); var roads = map.Paths.Where(p => !p.River).ToList(); var spots = new Dictionary<string, List<System.Action<Transform>>>(); var where = new Dictionary<string, List<Vector2>>(); int bridges = 0, ruins = 0;
            void Later(Vector3 at, System.Action<Transform> make) { string key = "Wild_" + Mathf.FloorToInt((at.x + LandMap.Width / 2) / 2000) + "_" + Mathf.FloorToInt((at.z + LandMap.Height / 2) / 2000); if (!spots.TryGetValue(key, out var l)) { spots[key] = l = new List<System.Action<Transform>>(); where[key] = new List<Vector2>(); } l.Add(make); where[key].Add(new Vector2(at.x, at.z)); }
            var done = new List<Vector3> { new Vector3(-20, 0, 18) }; foreach (var r in rivers) foreach (var p in roads.OrderByDescending(p => p.Width)) { if (!r.Box.Overlaps(new Rect(p.Box.x - 50, p.Box.y - 50, p.Box.width + 100, p.Box.height + 100))) continue; for (int i = 0; i + 1 < p.Points.Length; i++) for (int j = 0; j + 1 < r.Points.Length; j++) if (Cross(p.Points[i], p.Points[i + 1], r.Points[j], r.Points[j + 1], out var at) && done.All(d => new Vector2(d.x - at.x, d.z - at.z).magnitude > 40))
            {
                done.Add(at); bool big = r.Width > 30; float length = big ? 64 : 26; Vector3 along = p.Points[i + 1] - p.Points[i]; along.y = 0; along.Normalize(); Vector3 flow = r.Points[j + 1] - r.Points[j]; flow.y = 0; float slant = Mathf.Abs(Vector3.Dot(along, new Vector3(flow.z, 0, -flow.x).normalized)); float stretch = Mathf.Clamp((r.Width / Mathf.Max(.45f, slant) + 12) / length, 1, 2.1f); float half = length * stretch / 2; bridges++;
                Later(at, parent => { var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab(big ? "BridgeLong" : "BridgeSmall"), parent); g.name = "Bridge on the road from " + p.Id + " to " + p.To; Vector3 a = at - along * half, b = at + along * half; a.y = H(a.x, a.z); b.y = H(b.x, b.z); g.transform.SetPositionAndRotation((a + b) / 2 + Vector3.down * .2f, Quaternion.LookRotation(b - a)); float wide = Mathf.Max(1, p.Width / 4.4f); g.transform.localScale = new Vector3(wide, 1, stretch); var d = g.AddComponent<Deck>(); d.length = length; d.width = 5; d.rise = .5f; });
            } }
            seed = 77171; int number = 0; foreach (var line in File.ReadAllLines(Notes + "dungeons.csv").Skip(1))
            {
                var f = line.Split(','); if (f.Length < 3 || !map.Places.TryGetValue(f[2], out var home)) continue; string id = f[0]; int look = number % 4 + 1; for (int go = 0; go < 400; go++)
                {
                    float turn = (number % 12 + Rnd(-.4f, .4f)) * Mathf.PI / 6, far = home.Radius + Rnd(450, 2300) + go * 4; var at = new Vector3(home.At.x + Mathf.Sin(turn) * far, 0, home.At.z + Mathf.Cos(turn) * far); if (Mathf.Abs(at.x) > LandMap.Width / 2 - 200 || Mathf.Abs(at.z) > LandMap.Height / 2 - 200) continue; if (map.Places.Values.Any(q => new Vector2(q.At.x - at.x, q.At.z - at.z).magnitude < q.Radius * 2.6f + 90)) continue;
                    Range(at.x, at.z, 0, Vector2.one * 4.5f, out float low, out float high); if (high - low > 2.2f || map.Paths.Any(q => at.x > q.Box.xMin - 90 && at.x < q.Box.xMax + 90 && at.z > q.Box.yMin - 90 && at.z < q.Box.yMax + 90 && q.Points.Any(z => new Vector2(z.x - at.x, z.z - at.z).magnitude < q.Width + 45))) continue; if (where.Values.Any(w => w.Any(v => (v - new Vector2(at.x, at.z)).magnitude < 160))) continue;
                    float face = Rnd(0, 360); float y = (low + high) / 2 - .1f; ruins++; Later(at, parent => { var g = (GameObject)PrefabUtility.InstantiatePrefab(Prefab("Ruin" + look), parent); g.name = "Old ruin"; g.transform.SetPositionAndRotation(new Vector3(at.x, y, at.z), Quaternion.Euler(0, face, 0)); g.AddComponent<SealedWay>().id = id; }); break;
                }
                if (++number % 24 == 0) EstateLayout.Forget();
            }
            foreach (var old in AssetDatabase.FindAssets("Wild_ t:Scene", new[] { "Assets/Aldermere/Land/Settlements" })) AssetDatabase.DeleteAsset(AssetDatabase.GUIDToAssetPath(old));
            var lines = new List<string>(); int n = 0; foreach (var s in spots) { var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive); var g = new GameObject("Bridges and ruins " + s.Key.Substring(5)); SceneManager.MoveGameObjectToScene(g, scene); foreach (var make in s.Value) make(g.transform); EditorSceneManager.SaveScene(scene, Path(s.Key)); EditorSceneManager.CloseScene(scene, true); var c = where[s.Key].Aggregate(Vector2.zero, (x, y) => x + y) / where[s.Key].Count; lines.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1:0},{2:0},{3:0}", s.Key, c.x, c.y, where[s.Key].Max(v => (v - c).magnitude) + 20)); if (++n % 12 == 0) EstateLayout.Forget(); }
            EstateLayout.Forget(); File.WriteAllLines("Temp/wild.txt", lines); return bridges + " bridges, " + ruins + " ruins in " + n + " scenes" + (absent.Count > 0 ? ", no model for " + string.Join(" ", absent) : "");
        }
        /// <summary>Writes the list the game reads to know which scene to load where.</summary>
        public static string Index()
        {
            var map = Object.FindAnyObjectByType<LandWorld>().Map; var lines = map.Places.Values.Where(p => File.Exists(Path(p.Id))).Select(p => string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0},{1:0},{2:0},{3:0}", p.Id, p.At.x, p.At.z, p.Radius)).ToList();
            var keep = File.Exists("Temp/wild.txt") ? File.ReadAllLines("Temp/wild.txt") : File.Exists(List) ? File.ReadAllLines(List).Where(l => l.StartsWith("Wild_")).ToArray() : new string[0]; lines.AddRange(keep); File.WriteAllLines(List, lines); AssetDatabase.ImportAsset(List); return lines.Count + " scenes listed";
        }

        // ---------- by hand ----------
        [MenuItem("Aldermere/Settlements/Set open settlements on the ground again", priority = 42)]
        static void Settle()
        {
            var world = Object.FindAnyObjectByType<LandWorld>(); if (world == null || world.Map == null || EditorApplication.isPlayingOrWillChangePlaymode) return;
            foreach (var place in Object.FindObjectsByType<Settlement>(FindObjectsInactive.Exclude))
            {
                foreach (var g in place.GetComponentsInChildren<Grounded>()) { var t = g.transform; float high = float.MinValue; for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) high = Mathf.Max(high, world.Ground(t.TransformPoint(new Vector3(g.half.x * i / 2, 0, g.half.y * j / 2)))); Undo.RecordObject(t, "Set on the ground"); var p = t.position; p.y = high + g.lift; t.position = p; }
                foreach (var d in place.GetComponentsInChildren<Draped>()) d.Again(); EditorSceneManager.MarkSceneDirty(place.gameObject.scene);
            }
        }
        [MenuItem("Aldermere/Settlements/Rebuild open settlements from their plan...", priority = 43)]
        static void Again()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return; var open = Object.FindObjectsByType<Settlement>(FindObjectsInactive.Exclude).Select(p => p.area).ToList(); if (open.Count == 0) { EditorUtility.DisplayDialog("No settlement is open", "Open one first from Aldermere > Land map.", "OK"); return; }
            if (!EditorUtility.DisplayDialog("Rebuild " + string.Join(", ", open) + "?", "Anything you moved or changed inside these settlements will be lost. The land is not touched.", "Rebuild", "Cancel")) return;
            foreach (var id in open) EditorSceneManager.CloseScene(SceneManager.GetSceneByPath(Path(id)), true); Debug.Log(Places(string.Join(" ", open))); foreach (var id in open) EditorSceneManager.OpenScene(Path(id), OpenSceneMode.Additive);
        }
    }
}
