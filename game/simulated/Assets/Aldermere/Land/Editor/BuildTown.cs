using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Land;
using Aldermere.Land.Editing;
using Aldermere.Town.Scene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using Object = UnityEngine.Object;

namespace Aldermere.Town.Editing
{
    // Builds Aldermere into Land.unity from the three plan files in StreamingAssets/Town. Every model becomes a prefab in Town/Models, so replacing one prefab replaces it all over town.
    // The land itself is only read, never changed.
    public static class BuildTown
    {
        const string Scene = "Assets/Scenes/Land.unity", Folder = "Assets/Aldermere/Town/Models", Data = "Assets/StreamingAssets/Town";
        static Material paint, glow, clear; static readonly Dictionary<string, GameObject> made = new Dictionary<string, GameObject>(); static readonly Dictionary<string, TownModels.Model> drawn = new Dictionary<string, TownModels.Model>();
        static TownPlan plan; static Transform root, contents; static List<Vector3> lamps; static List<Mesh> meshes;

        [MenuItem("Aldermere/Town/Rebuild Aldermere from its plan...", priority = 40)]
        static void Ask()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorUtility.DisplayDialog("Rebuild Aldermere?", "This replaces the town in Land.unity and its placeholder models. Anything you moved or changed inside the Aldermere object will be lost. The land is not touched.", "Rebuild", "Cancel")) Debug.Log(Whole());
        }
        /// The city, the story things in it, the ways people walk and the view from afar: one is not right without the others.
        public static string Whole()
        {
            string note = Run() + "\n" + BuildStory.Go() + "\n" + BuildEstate.Art() + "\n" + BakeWalk.City() + "\n" + BakeFar.City(); AssetDatabase.SaveAssets(); EditorSceneManager.SaveOpenScenes(); return note;
        }
        [MenuItem("Aldermere/Rebuild the whole land from its plans...", priority = 1)]
        static void AskLand()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorUtility.DisplayDialog("Rebuild the whole land?", "This makes Aldermere, every village, hamlet and farm, the ways people walk and the view from afar again. Anything you moved or changed by hand inside those places will be lost. The land itself is not touched. It takes a while.", "Rebuild", "Cancel")) Debug.Log(WholeLand());
        }
        /// Everything that is drawn from the plans, in the order it needs. The villages use the same models as the city, so they are laid out again after the models are made.
        public static string WholeLand()
        {
            bool quiet = BakeWalk.Quiet; BakeWalk.Quiet = true; var note = new System.Text.StringBuilder(); void Say(string what, float done) { EditorUtility.DisplayProgressBar("Rebuilding the land", what, done); }
            try
            {
                Say("The city and every model", .02f); note.AppendLine(Run()); note.AppendLine(BuildEstate.Art()); var names = System.IO.Directory.GetFiles(LandWorld.PlaceFolder, "*.unity").Select(System.IO.Path.GetFileNameWithoutExtension).Where(n => !n.StartsWith("Wild_")).OrderBy(n => n, System.StringComparer.Ordinal).ToList();
                foreach (var n in names) { var open = SceneManager.GetSceneByPath(LandWorld.PlaceFolder + n + ".unity"); if (open.isLoaded) EditorSceneManager.CloseScene(open, true); }
                for (int i = 0; i < names.Count; i += 10) { Say("Villages, hamlets and farms " + i + " of " + names.Count, .2f + .4f * i / names.Count); string made = BuildEstate.Places(string.Join(" ", names.Skip(i).Take(10))); if (made.Contains("no model")) note.AppendLine(made); }
                note.AppendLine(names.Count + " places laid out"); Say("Places of the story", .6f); note.AppendLine(BuildStory.Go()); EditorSceneManager.SaveOpenScenes();
                Say("The ways people walk in the city", .62f); note.AppendLine(BakeWalk.City()); for (int i = 0; i < names.Count; i += 10) { Say("The ways people walk " + i + " of " + names.Count, .65f + .15f * i / names.Count); BakeWalk.Batch(i, 10); }
                Say("The city from afar", .8f); note.AppendLine(BakeFar.City()); for (int i = 0; i < 400; i += 10) { Say("The land from afar", .82f + .17f * Mathf.Min(1, i / 320f)); if (BakeFar.Batch(i, 10).StartsWith("0 ")) break; }
                AssetDatabase.SaveAssets(); EditorSceneManager.SaveOpenScenes(); AssetDatabase.Refresh(); return note.ToString();
            }
            finally { BakeWalk.Quiet = quiet; EditorUtility.ClearProgressBar(); }
        }
        [MenuItem("Aldermere/Town/Set the town on the ground again", priority = 41)]
        static void Settle()
        {
            var town = Object.FindAnyObjectByType<LivingTown>(); if (town == null || EditorApplication.isPlayingOrWillChangePlaymode) return; plan = TownPlan.Load(Data, false); contents = town.contents.transform; paint = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Town.mat");
            foreach (var g in contents.GetComponentsInChildren<Grounded>()) { var t = g.transform; Undo.RecordObject(t, "Set the town on the ground"); var p = t.position; p.y = Rest(p.x, p.z, t.rotation, g.half) + g.lift; t.position = p; }
            var old = contents.Find("Streets"); if (old != null) { var mesh = Streets(); var f = old.GetComponent<MeshFilter>(); EditorUtility.CopySerialized(mesh, f.sharedMesh); Redraw(f.sharedMesh); Object.DestroyImmediate(mesh); } EditorSceneManager.MarkSceneDirty(town.gameObject.scene);
        }

        public static string Run(bool newPlan = true, bool newModels = true)
        {
            string kept = newPlan ? TownLayout.Write(Data) : "plan kept"; StandIns(); string note = kept + ", " + TownModels.WriteStations(Data) + " places in rooms"; AssetDatabase.Refresh(); if (SceneManager.GetActiveScene().path != Scene) EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
            plan = TownPlan.Load(Data, false); made.Clear(); drawn.Clear(); lamps = new List<Vector3>(); meshes = new List<Mesh>(); if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Aldermere/Town", "Models");
            var world = Object.FindAnyObjectByType<LandWorld>(); Pieces(); Materials();
            foreach (var name in new[] { "Aldermere", "Hero", "Town panel" }) { var old = GameObject.Find("/" + name); if (old != null) Object.DestroyImmediate(old); }
            if (newModels) { foreach (var m in TownModels.All.Keys.ToList()) Model(m, Draw(m)); BuildPeople.All(); AssetDatabase.SaveAssets(); }
            foreach (var n in TownModels.All.Keys) made[n] = AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(n));

            root = new GameObject("Aldermere").transform; contents = Group("Town", root); var town = root.gameObject.AddComponent<LivingTown>(); town.contents = contents.gameObject; town.world = world; town.time = world.time; town.view = Object.FindAnyObjectByType<FlyCamera>();
            var quarter = Group("Smithy quarter (rules coordinates)", contents); quarter.SetPositionAndRotation(new Vector3(TownPlan.QuarterEast(0, 0), 0, TownPlan.QuarterNorth(0, 0)), Quaternion.Euler(0, TownPlan.QuarterTurn, 0)); town.quarter = quarter;
            Buildings(quarter); Objects(quarter); Edges(town); Decorate(); var streets = new GameObject("Streets"); streets.transform.SetParent(contents, false); var mesh = Streets(); AssetDatabase.CreateAsset(mesh, Fresh(Folder + "/Streets.asset")); streets.AddComponent<MeshFilter>().sharedMesh = mesh; streets.AddComponent<MeshRenderer>().sharedMaterial = paint; GameObjectUtility.SetStaticEditorFlags(streets, StaticEditorFlags.OccludeeStatic);
            town.lamps = lamps.ToArray(); town.lampGlass = glow; town.barrier = made["Barrier"]; town.folk = BuildPeople.Folk();
            Player(town); EditorSceneManager.MarkSceneDirty(root.gameObject.scene); EditorSceneManager.SaveScene(root.gameObject.scene); return note + ", " + contents.GetComponentsInChildren<Transform>().Length + " objects, " + lamps.Count + " lamps";
        }

        /// Whatever the plan asks for that nobody has made a model of yet stands there as a plain block of the right size.
        static void StandIns()
        {
            void Stand(string name, float hx, float hz) { if (TownModels.All.ContainsKey(name)) return; TownModels.All[name] = () => { var m = new TownModels.Model(); float h = name.StartsWith("Yard") ? .4f : name.StartsWith("Stall") || name.EndsWith("Statue") ? 2 : 6; m.Kit.Wall(0, h / 2, 0, hx * 2, h, hz * 2, Kit.Cream); return m; }; }
            foreach (var line in System.IO.File.ReadAllLines(Data + "/buildings.csv").Skip(1)) { var l = line.Split(','); Stand(TownModels.InCity(l[1] == "SmallHome" ? "SmallHome1" : l[1]), float.Parse(l[7], System.Globalization.CultureInfo.InvariantCulture), float.Parse(l[8], System.Globalization.CultureInfo.InvariantCulture)); }
            foreach (var n in new[] { "YardLines", "YardShed", "YardBeds", "YardWood", "YardArbour" }) Stand(n, 1.6f, 1.2f);
        }

        // ---------- ground ----------
        internal static void Pieces()
        {
            foreach (int x in new[] { -760, 300 }) foreach (int z in new[] { -560, 560 })
            {
                int px = Mathf.FloorToInt((x + LandMap.Width / 2) / LandMap.Piece), pz = Mathf.FloorToInt((z + LandMap.Height / 2) / LandMap.Piece); if (!LandTile.Open.ContainsKey(LandTile.Key(px, pz))) EditorSceneManager.OpenScene(LandWorld.ScenePath(px, pz), OpenSceneMode.Additive);
            }
        }
        internal static float Ground(float e, float n)
        {
            int x = Mathf.FloorToInt((e + LandMap.Width / 2) / LandMap.Piece), z = Mathf.FloorToInt((n + LandMap.Height / 2) / LandMap.Piece); var tile = LandTile.Open[LandTile.Key(x, z)]; return tile.Terrain.SampleHeight(new Vector3(e, 0, n)) + tile.transform.position.y;
        }
        // A building rests on the highest ground under it, so the floor is never buried. Its stone base reaches down to the rest.
        static float Rest(float e, float n, Quaternion turn, Vector2 half)
        {
            float best = float.MinValue; for (int i = -2; i <= 2; i++) for (int j = -2; j <= 2; j++) { var d = turn * new Vector3(half.x * i / 2, 0, half.y * j / 2); best = Mathf.Max(best, Ground(e + d.x, n + d.z)); } return best;
        }

        // ---------- assets ----------
        static string PathOf(string model) => Folder + "/" + model.Replace(':', '_') + ".prefab";
        // Baking a model again keeps the same asset, so everything already placed with it, in this scene or any settlement, simply shows the new shape.
        static void Keep(ref Mesh mesh, string path)
        {
            var old = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (old == null) { AssetDatabase.CreateAsset(mesh, path); return; }
            foreach (var part in AssetDatabase.LoadAllAssetsAtPath(path)) if (part != old && part != null) { AssetDatabase.RemoveObjectFromAsset(part); Object.DestroyImmediate(part, true); }
            string name = mesh.name; EditorUtility.CopySerialized(mesh, old); old.name = name; Redraw(old); EditorUtility.SetDirty(old); Object.DestroyImmediate(mesh); mesh = old;
        }
        static string Fresh(string path) { AssetDatabase.DeleteAsset(path); return path; }
        static void Materials()
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Aldermere/Land/Resources/TownArt/Palette.png") ?? Resources.Load<Texture2D>("TownArt/Palette"); var lit = Shader.Find("Universal Render Pipeline/Lit");
            Material Make(string name) { string path = Folder + "/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) AssetDatabase.CreateAsset(m = new Material(lit), path); m.shader = lit; m.SetTexture("_BaseMap", palette); m.SetFloat("_Smoothness", .08f); m.enableInstancing = true; return m; }
            paint = Make("Town"); glow = Make("LampGlass"); /* with any other flag Unity quietly switches the shine off again */ glow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.RealtimeEmissive; glow.EnableKeyword("_EMISSION"); glow.SetTexture("_EmissionMap", Night(palette)); glow.SetColor("_EmissionColor", Color.white * .12f); EditorUtility.SetDirty(glow); EditorUtility.SetDirty(paint);
            string at = Folder + "/WindowGlass.mat"; var shader = Shader.Find("Aldermere/Window Glass"); clear = AssetDatabase.LoadAssetAtPath<Material>(at); if (clear == null) AssetDatabase.CreateAsset(clear = new Material(shader), at); clear.shader = shader; clear.SetTexture("_BaseMap", palette); clear.SetTexture("_EmissionMap", glow.GetTexture("_EmissionMap")); clear.SetColor("_EmissionColor", glow.GetColor("_EmissionColor")); clear.enableInstancing = true; EditorUtility.SetDirty(clear); var art = EstateArt.Get; if (art != null && art.clear != clear) { art.clear = clear; EditorUtility.SetDirty(art); }
        }
        /// The colours things shine in after dark. They are the same as by day, except that dark window glass shows the candles behind it.
        static Texture2D Night(Texture2D day)
        {
            string path = Folder + "/NightPalette.asset"; var t = AssetDatabase.LoadAssetAtPath<Texture2D>(path); bool made = t == null; if (made) t = new Texture2D(8, 8, TextureFormat.RGBA32, false) { name = "NightPalette", filterMode = FilterMode.Point, wrapMode = day.wrapMode };
            var small = RenderTexture.GetTemporary(day.width, day.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(day, small); var before = RenderTexture.active; RenderTexture.active = small; var copy = new Texture2D(day.width, day.height, TextureFormat.RGBA32, false); copy.ReadPixels(new Rect(0, 0, day.width, day.height), 0, 0); copy.Apply(); RenderTexture.active = before; RenderTexture.ReleaseTemporary(small);
            for (int x = 0; x < 8; x++) for (int y = 0; y < 8; y++) t.SetPixel(x, y, copy.GetPixel((int)((x + .5f) / 8 * day.width), (int)((y + .5f) / 8 * day.height))); var glass = Kit.Swatch(Kit.Glass); t.SetPixel((int)(glass.x * 8) % 8, (int)(glass.y * 8), new Color(.86f, .62f, .33f)); t.Apply(); Object.DestroyImmediate(copy);
            if (made) AssetDatabase.CreateAsset(t, path); else EditorUtility.SetDirty(t); return t;
        }
        static void Model(string name, TownModels.Model m)
        {
            drawn[name] = m; var g = new GameObject(name.Replace(':', '_')); var mesh = m.Kit.Bake(g.name); Keep(ref mesh, Folder + "/" + g.name + ".asset"); var near = Skin(g, mesh, m.Kit);
            if (m.House != null) { var skin = g.AddComponent<HouseSkin>(); skin.style = m.House; skin.storeys = House.Usual(m.House); }
            else if (mesh.vertexCount > 1100) // a plainer version for the distance
            {
                Kit.Plain = true; TownModels.Model far; try { far = TownModels.All[name](); } finally { Kit.Plain = false; } var small = far.Kit.Bake(g.name + " far"); AssetDatabase.AddObjectToAsset(small, mesh); var d = new GameObject("Far"); d.transform.SetParent(g.transform, false); var r = Skin(d, small, far.Kit);
                var lod = g.AddComponent<LODGroup>(); lod.SetLODs(new[] { new LOD(Mathf.Clamp(mesh.bounds.size.magnitude / 330, .085f, .3f), new Renderer[] { near }), new LOD(.004f, new Renderer[] { r }) }); lod.RecalculateBounds();
            }
            int i = 0; foreach (var c in m.Kit.Colliders)
            {
                bool square = Quaternion.Angle(c.turn, Quaternion.identity) < 0.5f; var at = g; if (!square) { at = new GameObject("Collider " + ++i); at.transform.SetParent(g.transform, false); at.transform.localPosition = c.at; at.transform.localRotation = c.turn; } var b = at.AddComponent<BoxCollider>(); b.size = c.size; b.center = square ? c.at : Vector3.zero;
            }
            if (m.Place != null && m.Place.Grounds.Count > 0)
            {
                var floors = g.AddComponent<Floors>(); floors.half = new Vector2(m.Place.Hx, m.Place.Hz); floors.pieces = m.Place.Grounds.Select(p => new Floors.Piece { x = p.X, z = p.Z, halfX = p.Hx, halfZ = p.Hz, back = p.Back, front = p.Front }).ToArray();
            }
            if (m.Doors.Count > 0)
            {
                var b = g.AddComponent<TownBuilding>(); b.half = m.Room; b.floor = m.Floor + 0.03f; b.swing = m.Doors.Select(x => x.Swing).ToArray(); b.doors = new Transform[m.Doors.Count];
                for (int d = 0; d < m.Doors.Count; d++)
                {
                    var leaf = m.Doors[d]; var k = new Kit(); float w = Mathf.Abs(leaf.Wide), s = Mathf.Sign(leaf.Wide); k.Box(s * w / 2, leaf.High / 2, 0, w, leaf.High, .09f, leaf.Colour); foreach (int f in new[] { -1, 1 }) { for (int p = 1; p < 4; p++) k.Box(s * w * p / 4, leaf.High / 2, f * .05f, .025f, leaf.High - .08f, .02f, Kit.Timber); foreach (float y in new[] { .35f, leaf.High - .4f }) k.Box(s * w / 2, y, f * .055f, w * .92f, .08f, .03f, Kit.Iron); k.Ball(s * w * .86f, leaf.High * .48f, f * .09f, .09f, .09f, .09f, Kit.Brass, 6, 4); }
                    var door = new GameObject("Door " + (d + 1)); door.transform.SetParent(g.transform, false); door.transform.localPosition = leaf.Hinge; var dm = k.Bake(g.name + " door " + (d + 1)); AssetDatabase.AddObjectToAsset(dm, mesh); Skin(door, dm, k); var c = door.AddComponent<BoxCollider>(); c.center = new Vector3(s * w / 2, leaf.High / 2, 0); c.size = new Vector3(w, leaf.High, .1f); b.doors[d] = door.transform;
                }
                var bk = new Kit(); float wide = Mathf.Abs(m.Doors[0].Wide) * m.Doors.Count; bk.Box(0, 1.05f, 0, wide + .3f, .16f, .1f, Kit.Iron); bk.Box(0, 1.05f, .08f, .22f, .28f, .08f, Kit.Brass); var bar = new GameObject("Lock"); bar.transform.SetParent(g.transform, false); bar.transform.localPosition = new Vector3(0, .1f, m.Room.y + .06f); var bm = bk.Bake(g.name + " lock"); AssetDatabase.AddObjectToAsset(bm, mesh); Skin(bar, bm, bk); bar.SetActive(false); b.bar = bar;
            }
            if (name.StartsWith("carry:") || name.StartsWith("used:")) foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            if (name == "Pier") { var deck = g.AddComponent<Deck>(); deck.length = 21.8f; deck.width = 4.2f; deck.flat = .695f; }
            made[name] = PrefabUtility.SaveAsPrefabAsset(g, PathOf(name)); Object.DestroyImmediate(g);
        }
        /// <summary>A mesh that was written over in place keeps its old shape on the graphics card until it is sent there again.</summary>
        public static void Redraw(Mesh m) { if (m.vertexCount == 0) return; m.vertices = m.vertices; m.MarkModified(); m.UploadMeshData(false); }
        /// <summary>Bakes just these models into prefabs and leaves every other prefab alone.</summary>
        public static int Make(IEnumerable<string> names) { Materials(); int n = 0; foreach (var name in names) { Model(name, Draw(name)); n++; } AssetDatabase.SaveAssets(); return n; }
        // Houses get their glass from HouseSkin. In every other building the windows are real openings.
        static TownModels.Model Draw(string name) { Kit.Clear = !HouseMaker.Known(name); try { return TownModels.All[name](); } finally { Kit.Clear = false; } }
        static MeshRenderer Skin(GameObject g, Mesh mesh, Kit kit) { g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = kit.Skins(paint, glow, clear); r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return r; }

        // ---------- putting it all down ----------
        static Transform Group(string name, Transform parent) { var g = new GameObject(name).transform; g.SetParent(parent, false); return g; }
        static GameObject Put(string model, string name, Transform parent, float e, float n, float turn, Vector2 half, float lift = 0)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(made[model], parent); g.name = name; var q = Quaternion.Euler(0, turn, 0); g.transform.SetPositionAndRotation(new Vector3(e, Rest(e, n, q, half) + lift, n), q); var b = g.AddComponent<Grounded>(); b.half = half; b.lift = lift; if (!drawn.TryGetValue(model, out var shape)) drawn[model] = shape = TownModels.All[model](); foreach (var l in shape.Lamps) lamps.Add(g.transform.TransformPoint(l)); return g;
        }
        static void Buildings(Transform quarter)
        {
            var groups = new Dictionary<string, Transform>(); int home = 0; var trip = Object.FindAnyObjectByType<Carriage>(); var region = new LandSession(System.IO.Path.GetFullPath(Data), trip != null ? trip.estateSeed : 1459).Town.EstateRegion; foreach (var s in plan.Sites.Values)
            {
                bool rules = s.Id.StartsWith("place:") || s.Id.StartsWith("home:"); string group = rules ? "The twelve's buildings" : s.Role == "home" ? "Houses" : s.Role == "stall" || s.Role == "bench" || s.Role == "green" || s.Role == "well" ? "Market and squares" : s.Role == "gate" ? "Gates" : s.Role == "pasture" ? "Pasture" : "Landmarks and workshops"; if (!groups.TryGetValue(group, out var parent)) groups[group] = parent = Group(group, contents);
                string model = s.Model == "SmallHome" ? "SmallHome" + (home++ % 3 + 1) : s.Model; if (s.Role == "pasture") { Pasture(s, parent); continue; } var g = Put(model, s.Label + (s.Role == "home" ? " " + s.Id.Substring(s.Id.IndexOf(':') + 1) : ""), parent, s.E, s.N, s.Turn, s.Role == "gate" || s.Role == "green" ? new Vector2(1, 1) : new Vector2(s.Hx, s.Hz));
                var b = g.GetComponent<TownBuilding>(); if (b == null) b = g.AddComponent<TownBuilding>(); b.site = s.Id; if (rules) b.place = s.Id.StartsWith("place:") ? s.Id.Substring(6) : s.Id;
                if (g.TryGetComponent<HouseSkin>(out var skin)) { var h = region.HouseAt(LandSession.City, s.Id); skin.Set(s, s.Model, h != null ? h.Storeys : House.Usual(s.Model), Routine.StairSide(s.Id)); g.name = s.Label + " " + s.Id.Substring(s.Id.IndexOf(':') + 1); EditorUtility.SetDirty(skin); }
            }
        }
        static void Objects(Transform quarter)
        {
            var parent = Group("Things people use", contents); var kinds = Table.Rows(Data, "kinds").ToDictionary(r => r[0]); var places = Table.Rows(Data, "places").ToDictionary(r => r[0]); var rooms = contents.GetComponentsInChildren<TownBuilding>().Where(b => b.place.Length > 0).ToDictionary(b => b.place);
            foreach (var r in Table.Rows(Data, "things"))
            {
                var p = places[r[2]]; float x = Table.Metres(r[4]), z = Table.Metres(r[5]); Vector3 at = quarter.TransformPoint(new Vector3(Table.Metres(p[2]) + x, 0, Table.Metres(p[3]) + z)); if (plan.Nodes.TryGetValue(r[2], out var far) && Table.Number(p[5]) > 0) at = new Vector3(far.E, 0, far.N) + quarter.TransformVector(new Vector3(x, 0, z));
                bool indoors = rooms.TryGetValue(r[2], out var room); float turn = TownPlan.QuarterTurn + (z > 0 ? 180 : 0); if (r[1] == "bed" || r[1] == "loom" && !indoors) turn = TownPlan.QuarterTurn; if (r[1] == "chair") turn = Quaternion.LookRotation(quarter.TransformVector(new Vector3(-x, 0, -z))).eulerAngles.y;
                var g = (GameObject)PrefabUtility.InstantiatePrefab(made["thing:" + r[1]], parent); g.name = r[0]; at.y = indoors ? room.FloorY : Ground(at.x, at.z); g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, turn, 0)); if (!indoors) g.AddComponent<Grounded>().half = Vector2.one * .2f;
                var o = g.AddComponent<Interactable>(); o.id = r[0]; o.kind = r[1]; o.place = r[2]; o.owner = r[3]; o.can = Table.Words(kinds[r[1]][1]); o.slots = int.Parse(kinds[r[1]][2]); if (made.ContainsKey("used:" + r[1])) { var u = (GameObject)PrefabUtility.InstantiatePrefab(made["used:" + r[1]], g.transform); u.SetActive(false); o.whenUsed = u; }
            }
        }
        static void Pasture(TownPlan.Site s, Transform parent)
        {
            for (int side = 0; side < 4; side++) { bool along = side % 2 == 0; float length = along ? s.Hx * 2 : s.Hz * 2, off = along ? s.Hz : s.Hx; int n = Mathf.RoundToInt(length / 3); for (int i = 0; i < n; i++) { float t = -length / 2 + (i + .5f) * length / n; if (side == 0 && Mathf.Abs(t) < 2) continue; var at = along ? s.At(t, side == 0 ? off : -off) : s.At(side == 1 ? off : -off, t); Put("Fence", "Fence", parent, at.E, at.N, s.Turn + (along ? 0 : 90), new Vector2(1.4f, .1f)); } }
            for (int i = 0; i < 9; i++) { var at = s.At(Mathf.Sin(i * 2.4f) * s.Hx * .75f, Mathf.Cos(i * 1.7f) * s.Hz * .7f); Put("Sheep", "Sheep", parent, at.E, at.N, i * 71, Vector2.one * .3f); }
        }
        static void Edges(LivingTown town)
        {
            var parent = Group("City wall, bridge and wharf", contents); var yards = Group("Yards and passages", contents); int number = 0;
            foreach (var row in System.IO.File.ReadAllLines(Data + "/walls.csv").Skip(1).Select(l => l.Split(',')))
            {
                float e = Metres(row[1]), n = Metres(row[2]), turn = Metres(row[3]), scale = Metres(row[4]); bool wall = row[0].StartsWith("Wall") || row[0] == "WatchTower", run = row[0] == "WallRun" || row[0] == "WallStair"; var half = run ? new Vector2(5 * scale, 1) : row[0] == "PassageArch" ? new Vector2(1.5f, 5) : wall ? Vector2.one * 2 : new Vector2(1.6f, 1.2f);
                var g = Put(row[0], row[0] + " " + ++number, wall ? parent : yards, e, n, turn, half); if (run) g.transform.localScale = new Vector3(scale, 1, 1);
            }
            if (made.TryGetValue("OldGate", out var arch) && arch != null) { var gate = plan.Nodes["gate"]; Put("OldGate", "The Old Gate", parent, gate.E, gate.N, 25.283f + 180, new Vector2(2, 1)); }
            Vector3 a = new Vector3(TownPlan.East(-29, 20), 0, TownPlan.North(-29, 20)), b = new Vector3(TownPlan.East(31, 20), 0, TownPlan.North(31, 20)); a.y = Ground(a.x, a.z); b.y = Ground(b.x, b.z); var bridge = (GameObject)PrefabUtility.InstantiatePrefab(made["Bridge"], parent); bridge.name = "Old Ford bridge"; bridge.transform.SetPositionAndRotation((a + b) / 2, Quaternion.LookRotation(b - a)); town.bridge = bridge.transform;
            Put("Wharf", "Lower wharf landing", parent, TownPlan.East(31, -14), TownPlan.North(31, -14), 115.283f, new Vector2(8, 1)); var q = plan.Nodes["quarry"]; Put("QuarryRock", "Quarry", parent, q.E, q.N, 60, Vector2.one * 3);
        }
        static bool Free(float e, float n, float r) => plan.Sites.Values.All(s => { float de = e - s.E, dn = n - s.N, x = Mathf.Abs(de * s.FaceN - dn * s.FaceE), z = Mathf.Abs(de * s.FaceE + dn * s.FaceN); return x > s.Hx + r || z > s.Hz + r; });
        static bool OffStreet(float e, float n, float r) { foreach (var l in plan.Links) { float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Mathf.Clamp01(((e - l.A.E) * de + (n - l.A.N) * dn) / (l.Length * l.Length)); if (TownPlan.Gap(e, n, l.A.E + de * t, l.A.N + dn * t) < l.Width / 2 + r) return false; } return true; }
        static void Decorate()
        {
            var parent = Group("Street lamps and goods", contents); var posts = new List<Vector2>(); int k = 0;
            foreach (var l in plan.Links.Where(l => l.Width >= 4 && !Country(l)))
                for (float t = 5; t < l.Length - 3; t += 3)
                {
                    float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length, apart = l.Width >= 7 ? 21 : 27; int side = k % 2 == 0 ? 1 : -1; bool put = false; for (int turn = 0; turn < 2 && !put; turn++, side = -side)
                    {
                        // Between a wall and the way people walk is little room, so a lamp stands right on the kerb.
                        float off = l.Width / 2 + .12f, e = l.A.E + de * t + dn * side * off, n = l.A.N + dn * t - de * side * off; if (posts.Any(p => (p - new Vector2(e, n)).sqrMagnitude < apart * apart)) break; if (!Free(e, n, .2f) || !OffStreet(e, n, -.02f) || l.A.Id == "bridgeW" || Doorway(e, n)) continue;
                        posts.Add(new Vector2(e, n)); k++; Put("LampPost", "Lamp", parent, e, n, Mathf.Atan2(-dn * side, de * side) * Mathf.Rad2Deg, Vector2.one * .1f); put = true;
                    }
                }
            // Goods and carts wait beside the buildings that need them, never in somebody's way.
            var stood = new List<Vector2>(); int c = 0; foreach (var s in plan.Sites.Values.Where(s => s.Role != "home" && s.Role != "bench" && s.Role != "well" && s.Hx > 3))
            {
                string[] things = s.Role == "store" || s.Role == "smith" || s.Role == "weaver" ? new[] { "Cart", "Crates" } : s.Role == "tavern" || s.Role == "cook" || s.Role == "gate" || s.Id == "market" ? new[] { "Crates" } : new string[0];
                foreach (var thing in things)
                {
                    float r = thing == "Cart" ? 1.5f : .8f; bool done = false; foreach (float far in new[] { 1.6f, 2.6f }) foreach (int side in new[] { 1, -1 }) foreach (bool beside in new[] { false, true })
                    {
                        if (done) continue; var at = beside ? s.At(side * (s.Hx + far), s.Hz - 2) : s.At(side * (s.Hx - 1.4f), s.Hz + far); if (!Free(at.E, at.N, r) || !OffStreet(at.E, at.N, r * .7f) || Doorway(at.E, at.N) || posts.Any(p => (p - new Vector2(at.E, at.N)).sqrMagnitude < 4) || stood.Any(p => (p - new Vector2(at.E, at.N)).sqrMagnitude < 8)) continue;
                        done = true; stood.Add(new Vector2(at.E, at.N)); Put(thing, thing, parent, at.E, at.N, s.Turn + (beside ? 0 : 90) + c++ % 3 * 7 - 7, Vector2.one * .5f);
                    }
                }
            }
            // Rubbish at the backs of the houses and in the alleys, never in anybody's way.
            var dump = Group("Rubbish in the alleys", contents); var kept = posts.Select(p => new[] { p.x, p.y, .35f }).Concat(stood.Select(p => new[] { p.x, p.y, 1.9f })).ToList(); foreach (var h in Models.Alleys.Places(plan, kept)) Put(h.Model, h.Flat ? "Litter" : "Rubbish", dump, h.E, h.N, h.Turn, new Vector2(h.Hx, h.Hz) * .5f);
        }
        /// <summary>The long roads of the estate end at the gates of the city and go on through its streets to the coaching inn, where carriages stop. Only the roads change, never the land.</summary>
        [MenuItem("Aldermere/Town/Lead the long roads through the gates")] public static string LinkRoads()
        {
            plan = plan ?? TownPlan.Load(Data); Pieces(); string file = "Assets/Aldermere/Land/Data/LandPaths.txt"; var lines = System.IO.File.ReadAllLines(file); string note = ""; string F(float f) => f.ToString("0.#", System.Globalization.CultureInfo.InvariantCulture);
            var gates = new Dictionary<string, string> { ["V01"] = "north2", ["V03"] = "south2", ["V09"] = "west4", ["V10"] = "eastout", ["V11"] = "eastout", ["V12"] = "eastout" }; var inn = plan.Sites["inn:gate"];
            for (int i = 0; i < lines.Length; i++)
            {
                var f = lines[i].Split(','); if (f[0] != "road" || f[2] != "C01") continue; if (!gates.TryGetValue(f[1], out var id)) throw new System.Exception("No gate for road " + f[1]); var gate = plan.Nodes[id];
                var pts = f[4].Split(' '); int keep = 0; float near = float.MaxValue; for (int k = 0; k < pts.Length; k++) { var q = pts[k].Split(':'); float d = TownPlan.Gap(Metres(q[0]), Metres(q[2]), gate.E, gate.N); if (d < near) { near = d; keep = k; } } if (near > 40) throw new System.Exception(f[1] + " passes " + near + " m from its gate");
                var line = pts.Take(keep).ToList(); string P(float e, float n) => F(e) + ":" + F(Ground(e, n)) + ":" + F(n); line.Add(P(gate.E, gate.N)); int drawn = line.Count; var street = plan.Route(new TownPlan.Spot { E = gate.E, N = gate.N }, inn.Door); Vector2 last = new Vector2(gate.E, gate.N);
                foreach (var c in street.Skip(1)) { var to = new Vector2(c[0], c[1]); float l = (to - last).magnitude; int cut = Mathf.CeilToInt(l / 12); if (l < .5f) continue; for (int k = 1; k <= cut; k++) { var q = Vector2.Lerp(last, to, (float)k / cut); line.Add(P(q.x, q.y)); } last = to; }
                lines[i] = string.Join(",", f.Take(4)) + "," + string.Join(" ", line) + "," + drawn; note += f[1] + " " + near.ToString("0") + "m ";
            }
            System.IO.File.WriteAllText(file, string.Join("\n", lines) + "\n"); AssetDatabase.ImportAsset(file); return note;
        }
        // The roads outside the wall and across the fields.
        static bool Country(TownPlan.Link l) { bool Out(string id) => id.StartsWith("south") || id.StartsWith("west") || id.StartsWith("north") || id.StartsWith("east") || id.StartsWith("river") && id != "riverbank" || id == "quarry" || id == "pasture" || id == "postern"; return Out(l.A.Id) || Out(l.B.Id); }
        static float Metres(string s) => float.Parse(s, System.Globalization.CultureInfo.InvariantCulture);
        static bool Doorway(float e, float n) => plan.Sites.Values.Any(s => s.Role != "bench" && s.Role != "well" && TownPlan.Gap(e, n, s.Door.E, s.Door.N) < 1.25f);

        // Streets are thin ribbons laid over the land: large setts in the main streets, small ones in the lanes, beaten earth outside the wall.
        static Mesh Streets()
        {
            var k = new Kit(); Vector3 On(float e, float n, float lift) => new Vector3(e, Ground(e, n) + lift, n); uint Mix(int a, int b) { uint h = unchecked((uint)(a * 73856093 ^ b * 19349663)); h ^= h >> 13; h = unchecked(h * 1274126177u); return h ^ h >> 16; }
            int number = 0; foreach (var l in plan.Links)
            {
                if (l.A.Id == "bridgeW" && l.B.Id == "bridgeE") continue; number++; bool field = Country(l), main = l.Width >= 6.9f; float wide = l.Width + (field ? 0 : .9f), step = field ? 1.8f : main ? 1.3f : 1.1f; int steps = Mathf.Max(1, Mathf.CeilToInt(l.Length / step)), across = Mathf.Max(3, Mathf.CeilToInt(wide / (field ? 1.8f : 1.25f))); float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length;
                Vector3 P(int i, int j) { float t = l.Length * i / steps, s = -wide / 2 + wide * j / across; return On(l.A.E + de * t + dn * s, l.A.N + dn * t - de * s, j == 0 || j == across ? .012f : .06f + number % 5 * .004f); }
                for (int i = 0; i < steps; i++) for (int j = 0; j < across; j++)
                {
                    uint m = Mix(i + number * 977, j); int col = field ? m % 7 == 0 ? Kit.Sand : Kit.Straw : j == 0 || j == across - 1 ? m % 3 == 0 ? Kit.Stone : Kit.StoneLight : main ? m % 5 == 0 ? Kit.StoneLight : Kit.StonePale : m % 4 == 0 ? Kit.Stone : m % 4 == 1 ? Kit.StonePale : Kit.StoneLight; k.Quad(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), col);
                }
            }
            foreach (var n in plan.Nodes.Values)
            {
                var ls = plan.Links.Where(l => l.A == n || l.B == n).ToList(); if (ls.Count == 0) continue; float r = ls.Max(l => l.Width) / 2 + .2f; if (r < 1.4f || n.Id == "bridgeW" || n.Id == "bridgeE") continue; bool field = ls.All(Country); int col = field ? Kit.Straw : r > 3.4f ? Kit.StonePale : Kit.StoneLight;
                for (int i = 0; i < 14; i++) { float p = i * Mathf.PI / 7, q = (i + 1) * Mathf.PI / 7; k.Tri(On(n.E, n.N, .088f), On(n.E + Mathf.Sin(p) * r, n.N + Mathf.Cos(p) * r, .082f), On(n.E + Mathf.Sin(q) * r, n.N + Mathf.Cos(q) * r, .082f), !field && i % 2 == 0 ? Kit.StoneLight : col); }
            }
            // A square has a kerb, a field of slabs and a darker cross of paths, each square in its own two colours.
            void Square(float u, float v, float hu, float hv, int one, int two, int band)
            {
                const float size = 1.5f; int nu = Mathf.CeilToInt(hu * 2 / size), nv = Mathf.CeilToInt(hv * 2 / size); Vector3 P(int i, int j) { float x = u - hu + hu * 2 * i / nu, y = v - hv + hv * 2 * j / nv; return On(TownPlan.East(x, y), TownPlan.North(x, y), i == 0 || j == 0 || i == nu || j == nv ? .03f : .1f); }
                for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { bool rim = i == 0 || j == 0 || i == nu - 1 || j == nv - 1, line = i % 6 == 0 || j % 6 == 0; k.Quad(P(i, j), P(i, j + 1), P(i + 1, j + 1), P(i + 1, j), rim || line ? band : Mix(i + (int)(u * 7), j) % 4 == 0 ? two : one); }
            }
            Square(-291, 39, 36, 11, Kit.StonePale, Kit.Cream, Kit.StoneLight); Square(-185, -73, 18, 14, Kit.StoneLight, Kit.StonePale, Kit.Stone); Square(-195, 103, 17, 12, Kit.StonePale, Kit.White, Kit.StoneLight); Square(-462, 130, 26, 7, Kit.StonePale, Kit.StoneLight, Kit.Stone);
            Square(-57, 46, 14, 13, Kit.StoneLight, Kit.StonePale, Kit.Stone); Square(80, 2, 10, 8, Kit.StoneLight, Kit.Sand, Kit.Stone); Square(-59, -18, 9, 11, Kit.StoneLight, Kit.StonePale, Kit.Stone); return k.Bake("Streets");
        }

        static void Player(LivingTown town)
        {
            var g = new GameObject("Hero") { layer = 2 }; var c = g.AddComponent<CharacterController>(); c.height = 1.7f; c.radius = .28f; c.center = new Vector3(0, .88f, 0); c.stepOffset = .38f; c.slopeLimit = 52; c.skinWidth = .03f; c.minMoveDistance = 0; var body = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/HeroModel.prefab"), g.transform);
            var h = g.AddComponent<Hero>(); h.rig = body.GetComponent<PersonRig>(); h.view = town.view; town.view.hero = h; town.view.flying = false; float e = TownPlan.QuarterEast(-41, -1.5f), n = TownPlan.QuarterNorth(-41, -1.5f); g.transform.SetPositionAndRotation(new Vector3(e, Ground(e, n) + .1f, n), Quaternion.Euler(0, 15, 0));
            var cam = town.view.transform; cam.SetPositionAndRotation(g.transform.position + Quaternion.Euler(12, 15, 0) * new Vector3(0, 0, -4.8f) + Vector3.up * 1.55f, Quaternion.Euler(12, 15, 0)); EditorUtility.SetDirty(town.view);
            var p = new GameObject("Town panel"); var doc = p.AddComponent<UIDocument>(); doc.panelSettings = AssetDatabase.LoadAssetAtPath<PanelSettings>("Assets/Aldermere/Town/Art/TownPanel.asset"); var hud = p.AddComponent<TownHud>(); hud.town = town; hud.carriage = Object.FindAnyObjectByType<Carriage>();
        }
    }
}
