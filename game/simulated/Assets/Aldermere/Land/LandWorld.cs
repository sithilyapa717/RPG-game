using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Aldermere.Land
{
    /// <summary>
    /// Holds the full 120 x 100 km estate together. Detailed land loads around the camera, the rest is drawn roughly in the distance,
    /// and the clock runs at the speed that suits the place.
    /// </summary>
    [ExecuteAlways, DefaultExecutionOrder(-50)]
    public sealed class LandWorld : MonoBehaviour
    {
        public const string Folder = "Assets/Aldermere/Land/Pieces/";
        public TextAsset farHeights, paths; public Material farMaterial; public DayCycle time;
        [Header("Loading")]
        [Tooltip("Detailed land is loaded this far around the camera, in metres.")] public float loadWithin = 3000;
        [Tooltip("It is dropped again beyond this distance.")] public float dropBeyond = 5200;
        [Header("Clock: world seconds per real second")]
        [Tooltip("Off: the clock keeps whatever Minutes Per Day says on Time of day.")] public bool clockFollowsPlace = true;
        public float inSettlements = 6, inOpenCountry = 1;
        [Header("Lines in the Scene view")] public bool showRoads = true; public bool showRivers = true, showNames = true;

        public static LandWorld Current { get; private set; }
        /// <summary>True position = transform position + Origin. Far from Old Ford the whole land slides back so numbers stay small and exact.</summary>
        public Vector3 Origin { get; private set; }
        public LandMap Map { get; private set; }
        public Carriage Riding { get; set; }
        public static string PieceName(int x, int z) => "Land_" + x + "_" + z;
        public static string ScenePath(int x, int z) => Folder + PieceName(x, z) + ".unity";
        public Vector3 True(Vector3 at) => at + Origin;

        readonly MeshRenderer[] far = new MeshRenderer[LandMap.Across * LandMap.Down]; Transform farRoot;
        readonly HashSet<int> busy = new HashSet<int>(); Vector3 last, motion; float check;

        void OnEnable()
        {
            Current = this; Origin = Vector3.zero; if (farHeights == null || paths == null) return;
            Map = new LandMap(farHeights, paths); BuildFar(); if (Application.isPlaying) { Application.backgroundLoadingPriority = ThreadPriority.Low; SceneManager.sceneLoaded += Arrived; }
        }
        void OnDisable() { SceneManager.sceneLoaded -= Arrived; if (Current == this) Current = null; ClearFar(); }

        // ---------- the rough distant land ----------
        void ClearFar() { if (farRoot == null) return; foreach (var f in farRoot.GetComponentsInChildren<MeshFilter>(true)) Kill(f.sharedMesh); Kill(farRoot.gameObject); farRoot = null; }
        static void Kill(Object o) { if (Application.isPlaying) Destroy(o); else DestroyImmediate(o); }
        readonly int[] roughness = new int[LandMap.Across * LandMap.Down], level = new int[LandMap.Across * LandMap.Down];
        readonly Dictionary<int, (int[] index, List<int> rim, Vector3[] v, Vector3[] m)> grids = new Dictionary<int, (int[], List<int>, Vector3[], Vector3[])>();
        readonly System.Diagnostics.Stopwatch watch = new System.Diagnostics.Stopwatch();
        public void BuildFar()
        {
            ClearFar(); farRoot = new GameObject("Distant land").transform; farRoot.gameObject.hideFlags = HideFlags.HideAndDontSave; farRoot.position = -Origin; var eye = Eye();
            for (int tz = 0; tz < LandMap.Down; tz++) for (int tx = 0; tx < LandMap.Across; tx++)
            {
                const int full = LandMap.FarStep; int k = LandTile.Key(tx, tz); float lo = float.MaxValue, hi = 0;
                for (int z = 0; z <= full; z += 8) for (int x = 0; x <= full; x += 8) { float h = Map.Far(tx * full + x, tz * full + z); if (h < lo) lo = h; if (h > hi) hi = h; }
                roughness[k] = hi - lo > 260 ? 0 : hi - lo > 70 ? 1 : 2; level[k] = Wanted(k, tx, tz, eye, 1);
                var g = new GameObject("Distant " + tx + " " + tz) { hideFlags = HideFlags.HideAndDontSave }; g.transform.SetParent(farRoot, false); g.transform.localPosition = new Vector3(tx * LandMap.Piece - LandMap.Width / 2, 0, tz * LandMap.Piece - LandMap.Height / 2);
                g.AddComponent<MeshFilter>().sharedMesh = FarMesh(tx, tz, level[k]); var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = farMaterial; r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; far[k] = r;
            }
        }
        /// <summary>Where the land is being looked at from, as a true position.</summary>
        Vector3 Eye()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) { var view = UnityEditor.SceneView.lastActiveSceneView; if (view != null && view.camera != null) return True(view.camera.transform.position); }
#endif
            return Camera.main != null ? True(Camera.main.transform.position) : Origin;
        }
        // Mountains near you keep every point so their ridges stay sharp. Each step further away, or flatter, uses a quarter of the points.
        int Wanted(int k, int x, int z, Vector3 eye, float slack) { float d = Away(x, z, eye) * slack; return Mathf.Min(3, roughness[k] + (d > 13000 ? 1 : 0) + (d > 34000 ? 1 : 0)); }
        /// <summary>Swaps distant pieces for sharper or lighter ones as you travel, a little each frame.</summary>
        void Refine()
        {
            var eye = Eye(); watch.Restart();
            for (int z = 0; z < LandMap.Down; z++) for (int x = 0; x < LandMap.Across; x++)
            {
                int k = LandTile.Key(x, z), want = Wanted(k, x, z, eye, 1); if (want == level[k] || far[k] == null) continue;
                if (want > level[k] && Wanted(k, x, z, eye, .88f) == level[k]) continue;      // no flicker on the boundary
                var f = far[k].GetComponent<MeshFilter>(); Kill(f.sharedMesh); f.sharedMesh = FarMesh(x, z, level[k] = want); if (watch.Elapsed.TotalMilliseconds > 2) return;
            }
        }
        Mesh FarMesh(int tx, int tz, int detail)
        {
            const int full = LandMap.FarStep; int skip = 1 << detail, n = full / skip, row = n + 1; if (!grids.TryGetValue(skip, out var sh)) grids[skip] = sh = Grid(n);
            float s = LandMap.Piece / n; var v = sh.v; var m = sh.m; var rim = sh.rim;
            for (int z = 0, k = 0; z <= n; z++) for (int x = 0; x <= n; x++, k++)
            {
                int gx = tx * full + x * skip, gz = tz * full + z * skip; v[k] = new Vector3(x * s, Map.Far(gx, gz), z * s);
                m[k] = new Vector3(Map.Far(gx - 1, gz) - Map.Far(gx + 1, gz), 2 * LandMap.Piece / full, Map.Far(gx, gz - 1) - Map.Far(gx, gz + 1)).normalized;
            }
            for (int i = 0; i < rim.Count; i++) { v[row * row + i] = v[rim[i]] + Vector3.down * 90; m[row * row + i] = m[rim[i]]; }
            var mesh = new Mesh { name = "Distant " + tx + " " + tz, hideFlags = HideFlags.HideAndDontSave }; mesh.SetVertices(v); mesh.SetNormals(m); mesh.SetTriangles(sh.index, 0); mesh.UploadMeshData(true); return mesh;
        }
        static (int[], List<int>, Vector3[], Vector3[]) Grid(int n)
        {
            int row = n + 1; var tri = new List<int>(n * n * 6 + n * 24);
            for (int z = 0; z < n; z++) for (int x = 0; x < n; x++) { int a = z * row + x; tri.Add(a); tri.Add(a + row); tri.Add(a + 1); tri.Add(a + 1); tri.Add(a + row); tri.Add(a + row + 1); }
            // a short wall under every edge hides the crack between rough and detailed land
            var rim = new List<int>(); for (int i = 0; i < n; i++) rim.Add(i); for (int i = 0; i < n; i++) rim.Add(i * row + n); for (int i = n; i > 0; i--) rim.Add(n * row + i); for (int i = n; i > 0; i--) rim.Add(i * row);
            for (int i = 0; i < rim.Count; i++) { int j = (i + 1) % rim.Count, a = rim[i], b = rim[j], c = row * row + i, d = row * row + j; tri.Add(a); tri.Add(b); tri.Add(c); tri.Add(b); tri.Add(d); tri.Add(c); }
            int count = row * row + rim.Count; return (tri.ToArray(), rim, new Vector3[count], new Vector3[count]);
        }
        public void HideCovered() { for (int i = 0; i < far.Length; i++) if (far[i] != null) { bool show = !LandTile.Open.ContainsKey(i); if (far[i].enabled != show) far[i].enabled = show; } }

        // ---------- loading ----------
        void Update()
        {
            if (Map == null) return;
            HideCovered(); Refine();
            if (!Application.isPlaying || Camera.main == null) return;
            var cam = Camera.main.transform; Vector3 flat = cam.position; flat.y = 0;
            if (Mathf.Max(Mathf.Abs(flat.x), Mathf.Abs(flat.z)) > 3000) { Slide(new Vector3(Mathf.Round(flat.x / 1000) * 1000, 0, Mathf.Round(flat.z / 1000) * 1000)); }
            var at = True(cam.position); if (Time.deltaTime > 0) motion = Vector3.Lerp(motion, (at - last) / Time.deltaTime, .05f); last = at;
            if (time != null && clockFollowsPlace && Riding == null) time.Rate = Map.PlaceAt(at, 1.4f) != null ? inSettlements : inOpenCountry;
            check -= Time.unscaledDeltaTime; if (check > 0) return; check = .15f;
            var ahead = at + Vector3.ClampMagnitude(new Vector3(motion.x, 0, motion.z) * 12, 2000); int bx = -1, bz = -1; float best = loadWithin;
            for (int z = 0; z < LandMap.Down; z++) for (int x = 0; x < LandMap.Across; x++)
            {
                int k = LandTile.Key(x, z); bool open = LandTile.Open.ContainsKey(k); float d = Mathf.Min(Away(x, z, at), Away(x, z, ahead) + 300);
                if (!open && !busy.Contains(k) && d < best) { best = d; bx = x; bz = z; }
                if (open && !busy.Contains(k) && d > dropBeyond) { busy.Add(k); var gone = SceneManager.UnloadSceneAsync(LandTile.Open[k].gameObject.scene); if (gone == null) busy.Remove(k); else gone.completed += _ => busy.Remove(k); }
            }
            if (bx >= 0 && busy.Count < 2) Load(bx, bz);
        }
        static float Away(int x, int z, Vector3 at)
        {
            float px = at.x + LandMap.Width / 2 - x * LandMap.Piece, pz = at.z + LandMap.Height / 2 - z * LandMap.Piece;
            return new Vector2(Mathf.Max(0, -px, px - LandMap.Piece), Mathf.Max(0, -pz, pz - LandMap.Piece)).magnitude;
        }
        void Load(int x, int z)
        {
            int k = LandTile.Key(x, z); var how = new LoadSceneParameters(LoadSceneMode.Additive); AsyncOperation go;
#if UNITY_EDITOR
            go = UnityEditor.SceneManagement.EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath(x, z), how);
#else
            go = SceneManager.LoadSceneAsync(ScenePath(x, z), how);
#endif
            if (go == null) return; busy.Add(k); go.completed += _ => busy.Remove(k);
        }
        void Arrived(Scene scene, LoadSceneMode mode)
        {
            if (!scene.name.StartsWith("Land_") || Origin == Vector3.zero) return;
            foreach (var g in scene.GetRootGameObjects()) g.transform.position -= Origin;
        }
        void Slide(Vector3 by)
        {
            Origin += by; for (int i = 0; i < SceneManager.sceneCount; i++) { var s = SceneManager.GetSceneAt(i); if (!s.isLoaded) continue; foreach (var g in s.GetRootGameObjects()) if (g != gameObject) g.transform.position -= by; }
            farRoot.position = -Origin; Physics.SyncTransforms();
        }
        /// <summary>Ground height under a transform position: the detailed land when it is loaded, otherwise the rough map.</summary>
        public float Ground(Vector3 at)
        {
            var t = True(at); int x = Mathf.FloorToInt((t.x + LandMap.Width / 2) / LandMap.Piece), z = Mathf.FloorToInt((t.z + LandMap.Height / 2) / LandMap.Piece);
            return LandTile.Open.TryGetValue(LandTile.Key(x, z), out var tile) && x >= 0 && x < LandMap.Across ? tile.Terrain.SampleHeight(at) + tile.transform.position.y : Map.Ground(t);
        }
        public bool Detailed(Vector3 at) { var t = True(at); return LandTile.Open.ContainsKey(LandTile.Key(Mathf.FloorToInt((t.x + LandMap.Width / 2) / LandMap.Piece), Mathf.FloorToInt((t.z + LandMap.Height / 2) / LandMap.Piece))); }

#if UNITY_EDITOR
        void OnDrawGizmos()
        {
            if (Map == null || Camera.current == null) return; var eye = True(Camera.current.transform.position); float reach = Mathf.Max(9000, eye.y * 6);
            var view = new Rect(eye.x - reach, eye.z - reach, reach * 2, reach * 2); int skip = Mathf.Clamp((int)(eye.y / 1500), 1, 12); var up = Vector3.up * Mathf.Max(.6f, eye.y * .002f);
            foreach (var p in Map.Paths)
            {
                if (!(p.River ? showRivers : showRoads) || !p.Box.Overlaps(view)) continue; Gizmos.color = p.River ? new Color(.25f, .65f, 1) : p.Width > 5 ? new Color(1, .75f, .2f) : new Color(.85f, .6f, .35f);
                for (int i = 0; i + 1 < p.Points.Length; i += skip) { Vector3 a = p.Points[i], b = p.Points[Mathf.Min(i + skip, p.Points.Length - 1)]; if (view.Contains(new Vector2(a.x, a.z))) Gizmos.DrawLine(a + up - Origin, b + up - Origin); }
            }
            if (!showNames) return; foreach (var p in Map.Places.Values)
            {
                bool big = p.Kind == "city" || p.Kind == "town" || p.Kind == "village"; if (!view.Contains(new Vector2(p.At.x, p.At.z)) || !big && (eye - p.At).magnitude > 7000) continue;
                var at = p.At; at.y = Map.Ground(at); UnityEditor.Handles.color = new Color(1, .9f, .4f, .8f); UnityEditor.Handles.DrawWireDisc(at + up * 2 - Origin, Vector3.up, p.Radius); UnityEditor.Handles.Label(at + Vector3.up * 30 - Origin, p.Name, UnityEditor.EditorStyles.whiteLargeLabel);
            }
        }
#endif
    }
}
