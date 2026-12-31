using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Aldermere.Land.Editing
{
    /// <summary>Click a square on the map to open that 4 km piece of land for sculpting, painting and building. Click again to close it.</summary>
    public sealed class LandMapWindow : EditorWindow
    {
        const string Data = "Assets/Aldermere/Land/Data/"; Texture2D picture; Vector2Int over = new Vector2Int(-1, -1);
        [MenuItem("Aldermere/Land map")] public static void Show_() => GetWindow<LandMapWindow>("Land map").minSize = new Vector2(420, 420);
        void OnEnable() { wantsMouseMove = true; picture = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Aldermere/Land/Editor/LandMapPicture.jpg"); }
        static LandWorld World => FindAnyObjectByType<LandWorld>();

        void OnGUI()
        {
            var world = World; if (world == null || world.Map == null) { EditorGUILayout.HelpBox("Open Assets/Scenes/Land.unity first.", MessageType.Info); return; }
            if (EditorApplication.isPlaying) { EditorGUILayout.HelpBox("The land loads by itself while playing. Stop Play to open pieces for editing.", MessageType.Info); return; }
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Open Old Ford")) { for (int z = 11; z <= 13; z++) for (int x = 14; x <= 15; x++) OpenPiece(x, z); Look(new Vector2(0, 0), 1500); }
                if (GUILayout.Button("Save everything")) { EditorSceneManager.SaveOpenScenes(); AssetDatabase.SaveAssets(); UpdateDistant(); }
                if (GUILayout.Button("Close all pieces")) CloseAll();
            }
            string name = over.x < 0 ? "Click a square to open or close it. Double-click to go there. Keep about 12 or fewer open." : "Piece " + over.x + ", " + over.y + (IsOpen(over.x, over.y) ? "  (open)" : ""); EditorGUILayout.LabelField(name);
            var area = GUILayoutUtility.GetRect(100, 4000, 100, 4000); float s = Mathf.Min(area.width / LandMap.Across, area.height / LandMap.Down); area = new Rect(area.x, area.y, s * LandMap.Across, s * LandMap.Down);
            if (picture != null) GUI.DrawTexture(area, picture, ScaleMode.StretchToFill);
            for (int z = 0; z < LandMap.Down; z++) for (int x = 0; x < LandMap.Across; x++) { bool open = IsOpen(x, z), hot = over.x == x && over.y == z; if (open || hot) { var r = new Rect(area.x + x * s, area.y + (LandMap.Down - 1 - z) * s, s, s); EditorGUI.DrawRect(r, open ? new Color(1, .8f, .2f, .45f) : new Color(1, 1, 1, .25f)); } }
            var e = Event.current; var at = new Vector2Int(-1, -1); if (area.Contains(e.mousePosition)) at = new Vector2Int(Mathf.Clamp((int)((e.mousePosition.x - area.x) / s), 0, LandMap.Across - 1), LandMap.Down - 1 - Mathf.Clamp((int)((e.mousePosition.y - area.y) / s), 0, LandMap.Down - 1));
            if (at != over) { over = at; Repaint(); }
            if (e.type == EventType.MouseDown && e.button == 0 && at.x >= 0)
            {
                if (e.clickCount == 2) { OpenPiece(at.x, at.y); Look(new Vector2((at.x + .5f) * LandMap.Piece - LandMap.Width / 2, (at.y + .5f) * LandMap.Piece - LandMap.Height / 2), 2200); }
                else if (IsOpen(at.x, at.y)) ClosePiece(at.x, at.y); else OpenPiece(at.x, at.y);
                e.Use(); GUIUtility.ExitGUI();
            }
        }
        public static bool IsOpen(int x, int z) => SceneManager.GetSceneByPath(LandWorld.ScenePath(x, z)).isLoaded;
        public static void OpenPiece(int x, int z) { if (!IsOpen(x, z) && File.Exists(LandWorld.ScenePath(x, z))) EditorSceneManager.OpenScene(LandWorld.ScenePath(x, z), OpenSceneMode.Additive); foreach (var p in Buildings(x, z)) if (!SceneManager.GetSceneByPath(p).isLoaded) EditorSceneManager.OpenScene(p, OpenSceneMode.Additive); }
        // The settlements, bridges and ruins standing on a piece.
        static System.Collections.Generic.IEnumerable<string> Buildings(int x, int z)
        {
            var list = Resources.Load<TextAsset>("EstateScenes"); if (list == null) yield break; var plain = System.Globalization.CultureInfo.InvariantCulture; foreach (var line in list.text.Split('\n')) { var f = line.Trim().Split(','); if (f.Length == 4 && Mathf.FloorToInt((float.Parse(f[1], plain) + LandMap.Width / 2) / LandMap.Piece) == x && Mathf.FloorToInt((float.Parse(f[2], plain) + LandMap.Height / 2) / LandMap.Piece) == z) yield return LandWorld.PlaceFolder + f[0] + ".unity"; }
        }
        public static void ClosePiece(int x, int z)
        {
            var s = SceneManager.GetSceneByPath(LandWorld.ScenePath(x, z)); if (!s.isLoaded || !EditorSceneManager.SaveModifiedScenesIfUserWantsTo(new[] { s })) return;
            var standing = new System.Collections.Generic.List<Scene>(); foreach (var p in Buildings(x, z)) { var b = SceneManager.GetSceneByPath(p); if (b.isLoaded) standing.Add(b); } if (standing.Count > 0 && !EditorSceneManager.SaveModifiedScenesIfUserWantsTo(standing.ToArray())) return;
            AssetDatabase.SaveAssets(); UpdateDistant(); EditorSceneManager.CloseScene(s, true); foreach (var b in standing) EditorSceneManager.CloseScene(b, true);
        }
        public static void CloseAll() { for (int z = 0; z < LandMap.Down; z++) for (int x = 0; x < LandMap.Across; x++) ClosePiece(x, z); }
        public static void Look(Vector2 at, float size) { var v = SceneView.lastActiveSceneView; var w = World; if (v == null || w == null) return; var p = new Vector3(at.x, 0, at.y); p.y = w.Map.Ground(p); v.LookAt(p, Quaternion.Euler(28, 0, 0), size, false, true); }
        /// <summary>Copies the shape of every open piece into the rough distant land, so hills you sculpt can be seen from far away.</summary>
        public static bool UpdateDistant()
        {
            var w = World; if (w == null || w.Map == null) return false; bool changed = false; const int n = LandMap.FarStep;
            foreach (var t in LandTile.Open.Values)
            {
                var d = t.Terrain.terrainData; int step = (d.heightmapResolution - 1) / n; if (step < 1) continue;
                for (int z = 0; z <= n; z++) for (int x = 0; x <= n; x++) { float h = d.GetHeight(x * step, z * step); int gx = t.x * n + x, gz = t.z * n + z; if (Mathf.Abs(w.Map.Far(gx, gz) - h) > .15f) { w.Map.SetFar(gx, gz, h); changed = true; } }
            }
            if (changed) { File.WriteAllBytes(Data + "LandFar.bytes", w.Map.FarBytes()); AssetDatabase.ImportAsset(Data + "LandFar.bytes"); w.BuildFar(); } return changed;
        }
        /// <summary>A finished game can only load scenes that are on Unity's build list.</summary>
        [MenuItem("Aldermere/Add all land to the build list")] public static void AddToBuild()
        {
            var list = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes); var have = new System.Collections.Generic.HashSet<string>(); foreach (var s in list) have.Add(s.path);
            void Add(string p) { if (File.Exists(p) && have.Add(p)) list.Add(new EditorBuildSettingsScene(p, true)); }
            Add("Assets/Scenes/Land.unity"); for (int z = 0; z < LandMap.Down; z++) for (int x = 0; x < LandMap.Across; x++) Add(LandWorld.ScenePath(x, z)); foreach (var p in Directory.GetFiles(LandWorld.PlaceFolder, "*.unity")) Add(p.Replace('\\', '/')); EditorBuildSettings.scenes = list.ToArray();
        }
    }
}
