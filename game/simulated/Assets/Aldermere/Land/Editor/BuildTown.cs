using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Land;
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
        static Material paint, glow; static readonly Dictionary<string, GameObject> made = new Dictionary<string, GameObject>(); static readonly Dictionary<string, TownModels.Model> drawn = new Dictionary<string, TownModels.Model>();
        static TownPlan plan; static Transform root, contents; static List<Vector3> lamps; static List<Mesh> meshes;

        [MenuItem("Aldermere/Town/Rebuild Aldermere from its plan...", priority = 40)]
        static void Ask()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            if (EditorUtility.DisplayDialog("Rebuild Aldermere?", "This replaces the town in Land.unity and its placeholder models. Anything you moved or changed inside the Aldermere object will be lost. The land is not touched.", "Rebuild", "Cancel")) Debug.Log(Run());
        }
        [MenuItem("Aldermere/Town/Set the town on the ground again", priority = 41)]
        static void Settle()
        {
            var town = Object.FindAnyObjectByType<LivingTown>(); if (town == null || EditorApplication.isPlayingOrWillChangePlaymode) return; plan = TownPlan.Load(Data, false); contents = town.contents.transform; paint = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Town.mat");
            foreach (var g in contents.GetComponentsInChildren<Grounded>()) { var t = g.transform; Undo.RecordObject(t, "Set the town on the ground"); var p = t.position; p.y = Rest(p.x, p.z, t.rotation, g.half) + g.lift; t.position = p; }
            var old = contents.Find("Streets"); if (old != null) { var mesh = Streets(); var f = old.GetComponent<MeshFilter>(); EditorUtility.CopySerialized(mesh, f.sharedMesh); Object.DestroyImmediate(mesh); } EditorSceneManager.MarkSceneDirty(town.gameObject.scene);
        }

        public static string Run(bool newPlan = true, bool newModels = true)
        {
            string note = newPlan ? TownLayout.Write(Data) : "plan kept"; AssetDatabase.Refresh(); if (SceneManager.GetActiveScene().path != Scene) EditorSceneManager.OpenScene(Scene, OpenSceneMode.Single);
            plan = TownPlan.Load(Data, false); made.Clear(); drawn.Clear(); lamps = new List<Vector3>(); meshes = new List<Mesh>(); if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/Aldermere/Town", "Models");
            var world = Object.FindAnyObjectByType<LandWorld>(); Pieces(); Materials();
            foreach (var name in new[] { "Aldermere", "Hero", "Town panel" }) { var old = GameObject.Find("/" + name); if (old != null) Object.DestroyImmediate(old); }
            if (newModels) { foreach (var m in TownModels.All) Model(m.Key, m.Value()); Folk(); AssetDatabase.SaveAssets(); }
            foreach (var n in TownModels.All.Keys) made[n] = AssetDatabase.LoadAssetAtPath<GameObject>(PathOf(n));

            root = new GameObject("Aldermere").transform; contents = Group("Town", root); var town = root.gameObject.AddComponent<LivingTown>(); town.contents = contents.gameObject; town.world = world; town.time = world.time; town.view = Object.FindAnyObjectByType<FlyCamera>();
            var quarter = Group("Smithy quarter (rules coordinates)", contents); quarter.SetPositionAndRotation(new Vector3(TownPlan.QuarterEast(0, 0), 0, TownPlan.QuarterNorth(0, 0)), Quaternion.Euler(0, TownPlan.QuarterTurn, 0)); town.quarter = quarter;
            Buildings(quarter); Objects(quarter); Edges(town); Decorate(); var streets = new GameObject("Streets"); streets.transform.SetParent(contents, false); var mesh = Streets(); AssetDatabase.CreateAsset(mesh, Fresh(Folder + "/Streets.asset")); streets.AddComponent<MeshFilter>().sharedMesh = mesh; streets.AddComponent<MeshRenderer>().sharedMaterial = paint; GameObjectUtility.SetStaticEditorFlags(streets, StaticEditorFlags.OccludeeStatic);
            town.lamps = lamps.ToArray(); town.lampGlass = glow; town.barrier = made["Barrier"]; town.folk = Enumerable.Range(1, 12).Select(i => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/Person" + i + ".prefab")).ToArray();
            Player(town); EditorSceneManager.MarkSceneDirty(root.gameObject.scene); EditorSceneManager.SaveScene(root.gameObject.scene); return note + ", " + contents.GetComponentsInChildren<Transform>().Length + " objects, " + lamps.Count + " lamps";
        }

        // ---------- ground ----------
        internal static void Pieces()
        {
            foreach (int x in new[] { -400, 300 }) foreach (int z in new[] { -500, 300 })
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
            string name = mesh.name; EditorUtility.CopySerialized(mesh, old); old.name = name; EditorUtility.SetDirty(old); Object.DestroyImmediate(mesh); mesh = old;
        }
        static string Fresh(string path) { AssetDatabase.DeleteAsset(path); return path; }
        static void Materials()
        {
            var palette = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Aldermere/Land/Resources/TownArt/Palette.png") ?? Resources.Load<Texture2D>("TownArt/Palette"); var lit = Shader.Find("Universal Render Pipeline/Lit");
            Material Make(string name) { string path = Folder + "/" + name + ".mat"; var m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) AssetDatabase.CreateAsset(m = new Material(lit), path); m.shader = lit; m.SetTexture("_BaseMap", palette); m.SetFloat("_Smoothness", .08f); m.enableInstancing = true; return m; }
            paint = Make("Town"); glow = Make("LampGlass"); glow.EnableKeyword("_EMISSION"); glow.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; glow.SetTexture("_EmissionMap", palette); glow.SetColor("_EmissionColor", Color.white * .12f); EditorUtility.SetDirty(glow); EditorUtility.SetDirty(paint);
        }
        static void Model(string name, TownModels.Model m)
        {
            drawn[name] = m; var g = new GameObject(name.Replace(':', '_')); var mesh = m.Kit.Bake(g.name); Keep(ref mesh, Folder + "/" + g.name + ".asset"); var near = Skin(g, mesh, m.Kit.Shines);
            if (mesh.vertexCount > 1500) // a plainer version for the distance
            {
                Kit.Plain = true; TownModels.Model far; try { far = TownModels.All[name](); } finally { Kit.Plain = false; } var small = far.Kit.Bake(g.name + " far"); AssetDatabase.AddObjectToAsset(small, mesh); var d = new GameObject("Far"); d.transform.SetParent(g.transform, false); var r = Skin(d, small, far.Kit.Shines);
                var lod = g.AddComponent<LODGroup>(); lod.SetLODs(new[] { new LOD(.085f, new Renderer[] { near }), new LOD(.004f, new Renderer[] { r }) }); lod.RecalculateBounds();
            }
            int i = 0; foreach (var c in m.Kit.Colliders)
            {
                bool square = Quaternion.Angle(c.turn, Quaternion.identity) < 0.5f; var at = g; if (!square) { at = new GameObject("Collider " + ++i); at.transform.SetParent(g.transform, false); at.transform.localPosition = c.at; at.transform.localRotation = c.turn; } var b = at.AddComponent<BoxCollider>(); b.size = c.size; b.center = square ? c.at : Vector3.zero;
            }
            if (m.Doors.Count > 0)
            {
                var b = g.AddComponent<TownBuilding>(); b.half = m.Room; b.floor = m.Floor + 0.03f; b.swing = m.Doors.Select(x => x.Swing).ToArray(); b.doors = new Transform[m.Doors.Count];
                for (int d = 0; d < m.Doors.Count; d++)
                {
                    var leaf = m.Doors[d]; var k = new Kit(); float w = Mathf.Abs(leaf.Wide), s = Mathf.Sign(leaf.Wide); k.Box(s * w / 2, leaf.High / 2, 0, w, leaf.High, .09f, leaf.Colour); foreach (int f in new[] { -1, 1 }) { for (int p = 1; p < 4; p++) k.Box(s * w * p / 4, leaf.High / 2, f * .05f, .025f, leaf.High - .08f, .02f, Kit.Timber); foreach (float y in new[] { .35f, leaf.High - .4f }) k.Box(s * w / 2, y, f * .055f, w * .92f, .08f, .03f, Kit.Iron); k.Ball(s * w * .86f, leaf.High * .48f, f * .09f, .09f, .09f, .09f, Kit.Brass, 6, 4); }
                    var door = new GameObject("Door " + (d + 1)); door.transform.SetParent(g.transform, false); door.transform.localPosition = leaf.Hinge; var dm = k.Bake(g.name + " door " + (d + 1)); AssetDatabase.AddObjectToAsset(dm, mesh); Skin(door, dm, false); var c = door.AddComponent<BoxCollider>(); c.center = new Vector3(s * w / 2, leaf.High / 2, 0); c.size = new Vector3(w, leaf.High, .1f); b.doors[d] = door.transform;
                }
                var bk = new Kit(); float wide = Mathf.Abs(m.Doors[0].Wide) * m.Doors.Count; bk.Box(0, 1.05f, 0, wide + .3f, .16f, .1f, Kit.Iron); bk.Box(0, 1.05f, .08f, .22f, .28f, .08f, Kit.Brass); var bar = new GameObject("Lock"); bar.transform.SetParent(g.transform, false); bar.transform.localPosition = new Vector3(0, .1f, m.Room.y + .06f); var bm = bk.Bake(g.name + " lock"); AssetDatabase.AddObjectToAsset(bm, mesh); Skin(bar, bm, false); bar.SetActive(false); b.bar = bar;
            }
            if (name.StartsWith("carry:") || name.StartsWith("used:")) foreach (var c in g.GetComponentsInChildren<Collider>()) Object.DestroyImmediate(c);
            if (name == "Pier") { var deck = g.AddComponent<Deck>(); deck.length = 21.8f; deck.width = 4.2f; deck.flat = .695f; }
            made[name] = PrefabUtility.SaveAsPrefabAsset(g, PathOf(name)); Object.DestroyImmediate(g);
        }
        /// <summary>Bakes just these models into prefabs and leaves every other prefab alone.</summary>
        public static int Make(IEnumerable<string> names) { Materials(); int n = 0; foreach (var name in names) { Model(name, TownModels.All[name]()); n++; } AssetDatabase.SaveAssets(); return n; }
        static MeshRenderer Skin(GameObject g, Mesh mesh, bool shines) { g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = shines ? new[] { paint, glow } : new[] { paint }; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return r; }

        // Cuts the three first villager models into a body, two arms and two legs, and dresses them in twelve ways.
        static void Folk()
        {
            var clothes = new[] { new[] { 14, 15, 16 }, new[] { 31, 32, 21 }, new[] { 30, 46, 22 }, new[] { 20, 33, 23 }, new[] { 10, 72, 12 }, new[] { 47, 30, 60 }, new[] { 55, 54, 24 } }; var skins = new[] { 34, 35, 36, 34 }; var hairs = new[] { 37, 24, 60, 53, 71, 27 }; string[] source = { "Villager", "VillagerB", "VillagerC" };
            for (int i = 0; i < 12; i++) Person("Person" + (i + 1), source[i % 3], clothes[(i * 3 + i / 3) % 7], skins[i % 4], hairs[(i * 5 + 1) % 6], false); Person("HeroModel", "Villager", new[] { 12, 10, 32 }, 34, 24, true);
        }
        static readonly HashSet<int> Skins = new HashSet<int> { 34, 35, 36 };
        static void Person(string name, string source, int[] cloth, int skin, int hair, bool hero)
        {
            var from = Resources.Load<GameObject>("TownArt/" + source); var filter = from.GetComponentInChildren<MeshFilter>(); var parts = new Dictionary<string, Kit>(); foreach (var p in new[] { "Body", "ArmL", "ArmR", "LegL", "LegR" }) parts[p] = new Kit(); Vector3 shoulder = new Vector3(.22f, 1.27f, 0), hip = new Vector3(.11f, .88f, 0);
            using (var data = MeshUtility.AcquireReadOnlyMeshData(filter.sharedMesh))
            {
                var d = data[0]; var v = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(v); var uv = new Unity.Collections.NativeArray<Vector2>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetUVs(0, uv); var ix = new Unity.Collections.NativeArray<int>(d.GetSubMesh(0).indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(ix, 0);
                var fit = from.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix; var at = v.Select(x => fit.MultiplyPoint3x4(x)).ToArray(); var weld = new Dictionary<Vector3Int, int>(); var id = new int[at.Length]; for (int i = 0; i < at.Length; i++) { var key = Vector3Int.RoundToInt(at[i] * 5000); if (!weld.TryGetValue(key, out var q)) weld[key] = q = weld.Count; id[i] = q; }
                var up = Enumerable.Range(0, weld.Count).ToArray(); int Top(int x) { while (up[x] != x) x = up[x] = up[up[x]]; return x; } for (int i = 0; i < ix.Length; i += 3) { up[Top(id[ix[i]])] = Top(id[ix[i + 1]]); up[Top(id[ix[i]])] = Top(id[ix[i + 2]]); }
                var middle = new Dictionary<int, Bounds>(); for (int i = 0; i < at.Length; i++) { int g = Top(id[i]); if (middle.TryGetValue(g, out var b)) { b.Encapsulate(at[i]); middle[g] = b; } else middle[g] = new Bounds(at[i], Vector3.zero); }
                bool flip = fit.determinant < 0; for (int i = 0; i < ix.Length; i += 3)
                {
                    var b = middle[Top(id[ix[i]])]; float x = Mathf.Abs(b.center.x), y = b.center.y; string side = b.center.x < 0 ? "L" : "R", part = x > .17f && y > .7f && y < 1.25f && b.size.x < .25f ? "Arm" + side : x > .05f && y < .62f && b.size.x < .3f ? "Leg" + side : "Body";
                    var pivot = part == "Body" ? Vector3.zero : Vector3.Scale(part[0] == 'A' ? shoulder : hip, new Vector3(side == "L" ? -1 : 1, 1, 1)); var t = uv[ix[i]]; int col = Mathf.Clamp((int)(t.x * 8), 0, 7), row = Mathf.Clamp((int)((1 - t.y) * 8), 0, 7), c = row * 10 + col;
                    if (Skins.Contains(c)) c = skin; else if (y > 1.45f && b.center.z < .1f && c / 10 != 5) c = hair; else if (c == 14 || c == 11 || c == 13) c = cloth[0]; else if (c == 15) c = cloth[1]; else if (c == 16) c = cloth[2]; var A = at[ix[i]] - pivot; var B = at[ix[i + 1]] - pivot; var C = at[ix[i + 2]] - pivot; if (flip) parts[part].Tri(A, C, B, c); else parts[part].Tri(A, B, C, c);
                }
            }
            if (hero) // a cloak, a pack and a sword, so you can always find yourself in a crowd
            {
                var k = parts["Body"]; k.Box(0, 1.02f, -.2f, .52f, .86f, .05f, Kit.Red, Quaternion.Euler(7, 0, 0), .8f); k.Box(0, 1.44f, -.05f, .46f, .1f, .34f, Kit.Red); k.Ball(0, 1.42f, .15f, .08f, .08f, .06f, Kit.Gold, 8, 5); k.Box(0, .92f, 0, .4f, .08f, .3f, Kit.Bark); k.Box(.24f, .72f, -.05f, .05f, .62f, .1f, Kit.Bark, Quaternion.Euler(18, 0, 0)); k.Box(.24f, 1.05f, .05f, .05f, .18f, .05f, Kit.Brass, Quaternion.Euler(18, 0, 0)); k.Box(.24f, .97f, .025f, .06f, .04f, .22f, Kit.Silver, Quaternion.Euler(18, 0, 0));
            }
            var man = new GameObject(name); var pose = new GameObject("Pose").transform; pose.SetParent(man.transform, false); var rig = man.AddComponent<PersonRig>(); Mesh first = null; Transform Limb(string n, Vector3 at) { var g = new GameObject(n); g.transform.SetParent(pose, false); g.transform.localPosition = at; var m = parts[n].Bake(name + " " + n); if (first == null) { first = m; AssetDatabase.CreateAsset(m, Fresh(Folder + "/" + name + ".asset")); } else AssetDatabase.AddObjectToAsset(m, first); Skin(g, m, false); return g.transform; }
            rig.body = Limb("Body", Vector3.zero); rig.armL = Limb("ArmL", new Vector3(-shoulder.x, shoulder.y, 0)); rig.armR = Limb("ArmR", shoulder); rig.legL = Limb("LegL", new Vector3(-hip.x, hip.y, 0)); rig.legR = Limb("LegR", hip);
            rig.held = new[] { "crate", "hammer", "broom", "spear", "bucket", "shield" }.Select((h, i) => { var g = new GameObject(h); g.transform.SetParent(i == 0 ? pose : rig.armR, false); g.transform.localPosition = i == 0 ? new Vector3(0, 1.12f, .46f) : new Vector3(.03f, -.5f, .03f); if (i == 3) g.transform.localRotation = Quaternion.Euler(28, 0, 0); else if (i == 1) g.transform.localRotation = Quaternion.Euler(-10, 0, 0); else if (i == 2) g.transform.localRotation = Quaternion.Euler(38, 0, 0); var m = TownModels.All["carry:" + h]().Kit.Bake(name + " " + h); AssetDatabase.AddObjectToAsset(m, first); Skin(g, m, false); g.SetActive(false); return g; }).ToArray();
            PrefabUtility.SaveAsPrefabAsset(man, Fresh(Folder + "/" + name + ".prefab")); Object.DestroyImmediate(man);
        }

        // ---------- putting it all down ----------
        static Transform Group(string name, Transform parent) { var g = new GameObject(name).transform; g.SetParent(parent, false); return g; }
        static GameObject Put(string model, string name, Transform parent, float e, float n, float turn, Vector2 half, float lift = 0)
        {
            var g = (GameObject)PrefabUtility.InstantiatePrefab(made[model], parent); g.name = name; var q = Quaternion.Euler(0, turn, 0); g.transform.SetPositionAndRotation(new Vector3(e, Rest(e, n, q, half) + lift, n), q); var b = g.AddComponent<Grounded>(); b.half = half; b.lift = lift; if (!drawn.TryGetValue(model, out var shape)) drawn[model] = shape = TownModels.All[model](); foreach (var l in shape.Lamps) lamps.Add(g.transform.TransformPoint(l)); return g;
        }
        static void Buildings(Transform quarter)
        {
            var groups = new Dictionary<string, Transform>(); int home = 0; foreach (var s in plan.Sites.Values)
            {
                bool rules = s.Id.StartsWith("place:") || s.Id.StartsWith("home:"); string group = rules ? "The twelve's buildings" : s.Role == "home" ? "Houses" : s.Role == "stall" || s.Role == "bench" || s.Role == "green" || s.Role == "well" ? "Market and squares" : s.Role == "gate" ? "Gates" : s.Role == "pasture" ? "Pasture" : "Landmarks and workshops"; if (!groups.TryGetValue(group, out var parent)) groups[group] = parent = Group(group, contents);
                string model = s.Model == "SmallHome" ? "SmallHome" + (home++ % 3 + 1) : s.Model; if (s.Role == "pasture") { Pasture(s, parent); continue; } var g = Put(model, s.Label + (s.Role == "home" ? " " + s.Id.Substring(s.Id.IndexOf(':') + 1) : ""), parent, s.E, s.N, s.Turn, s.Role == "gate" || s.Role == "green" ? new Vector2(1, 1) : new Vector2(s.Hx, s.Hz));
                var b = g.GetComponent<TownBuilding>(); if (b == null) b = g.AddComponent<TownBuilding>(); b.site = s.Id; if (rules) b.place = s.Id.StartsWith("place:") ? s.Id.Substring(6) : s.Id;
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
            var parent = Group("Walls, bridge and wharf", contents); void Wall(float u, float v, float u2, float v2, params float[][] gaps)
            {
                float length = Mathf.Max(Mathf.Abs(u2 - u), Mathf.Abs(v2 - v)); bool across = Mathf.Abs(u2 - u) > 1; float lo = 0; foreach (var g in gaps.Append(new[] { length + 1000, 0f }).OrderBy(g => g[0])) { float hi = Mathf.Min(length, g[0] - g[1]); int n = Mathf.Max(1, Mathf.RoundToInt((hi - lo) / 8)); for (int i = 0; i < n; i++) { float t = lo + (i + .5f) * (hi - lo) / n, pu = across ? u + t : u, pv = across ? v : v + t; var w = Put("WallPiece", "Wall", parent, TownPlan.East(pu, pv), TownPlan.North(pu, pv), across ? v < 0 ? 205.283f : 25.283f : 295.283f, new Vector2(4, .5f)); w.transform.localScale = new Vector3((hi - lo) / n / 8, 1, 1); if (i % 8 == 4) Put("WallTower", "Tower", parent, TownPlan.East(pu, pv), TownPlan.North(pu, pv), 25.283f, Vector2.one); } lo = g[0] + g[1]; }
            }
            Wall(-316, -72, -30, -72, new[] { 244f, 6.1f }, new[] { 268f, 2.2f }); Wall(-316, 185, -30, 185, new[] { 244f, 6.1f }); Wall(-316, -72, -316, 185, new[] { 92f, 6.1f }); foreach (var c in new[] { new[] { -316f, -72 }, new[] { -316f, 185 }, new[] { -29f, -72 }, new[] { -29f, 185 } }) Put("WallTower", "Corner tower", parent, TownPlan.East(c[0], c[1]), TownPlan.North(c[0], c[1]), 25.283f, Vector2.one);
            Vector3 a = new Vector3(TownPlan.East(-29, 20), 0, TownPlan.North(-29, 20)), b = new Vector3(TownPlan.East(31, 20), 0, TownPlan.North(31, 20)); a.y = Ground(a.x, a.z); b.y = Ground(b.x, b.z); var bridge = (GameObject)PrefabUtility.InstantiatePrefab(made["Bridge"], parent); bridge.name = "Old Ford bridge"; bridge.transform.SetPositionAndRotation((a + b) / 2, Quaternion.LookRotation(b - a)); town.bridge = bridge.transform;
            Put("Wharf", "Lower wharf landing", parent, TownPlan.East(31, -14), TownPlan.North(31, -14), 115.283f, new Vector2(8, 1)); var q = plan.Nodes["quarry"]; Put("QuarryRock", "Quarry", parent, q.E, q.N, 60, Vector2.one * 3);
        }
        static bool Free(float e, float n, float r) => plan.Sites.Values.All(s => { float de = e - s.E, dn = n - s.N, x = Mathf.Abs(de * s.FaceN - dn * s.FaceE), z = Mathf.Abs(de * s.FaceE + dn * s.FaceN); return x > s.Hx + r || z > s.Hz + r; });
        static bool OffStreet(float e, float n, float r) { foreach (var l in plan.Links) { float de = l.B.E - l.A.E, dn = l.B.N - l.A.N, t = Mathf.Clamp01(((e - l.A.E) * de + (n - l.A.N) * dn) / (l.Length * l.Length)); if (TownPlan.Gap(e, n, l.A.E + de * t, l.A.N + dn * t) < l.Width / 2 + r) return false; } return true; }
        static void Decorate()
        {
            var parent = Group("Street lamps and goods", contents); var posts = new List<Vector2>(); int k = 0;
            foreach (var l in plan.Links.Where(l => l.Width >= 4 && l.B.Id != "west2" && l.B.Id != "southwest" && !l.B.Id.StartsWith("north2") && l.B.Id != "northwest" && l.B.Id != "south2" && l.B.Id != "eastout"))
                for (float t = 5; t < l.Length - 3; t += 4)
                {
                    float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length; int side = k % 2 == 0 ? 1 : -1; float off = l.Width / 2 + .45f, e = l.A.E + de * t + dn * side * off, n = l.A.N + dn * t - de * side * off; if (posts.Any(p => (p - new Vector2(e, n)).sqrMagnitude < 23 * 23) || !Free(e, n, .35f) || !OffStreet(e, n, .2f) || l.A.Id == "bridgeW") continue;
                    posts.Add(new Vector2(e, n)); k++; Put("LampPost", "Lamp", parent, e, n, Mathf.Atan2(-dn * side, de * side) * Mathf.Rad2Deg, Vector2.one * .1f);
                }
            void Near(string model, float u, float v, float turn) { float e = TownPlan.East(u, v), n = TownPlan.North(u, v); if (Free(e, n, .9f) && OffStreet(e, n, .7f)) Put(model, model, parent, e, n, turn, Vector2.one * .5f); }
            Near("Cart", -65, -29, 70); Near("Cart", 59, -22, 20); Near("Cart", 58, -90, 100); Near("Cart", -64, 66, 160); Near("Cart", -65, -100, 25); Near("Cart", -196 + 12, -33, 200); Near("Crates", 61, -40, 115); Near("Crates", -49, 104, 25); Near("Crates", -46, 34, 115); Near("Crates", -64, -8, 25); Near("Crates", 49, 6, 60); Near("Crates", -132, -11, 25);
        }

        // Streets are thin ribbons laid over the land.
        static Mesh Streets()
        {
            var k = new Kit(); void Patch(Vector3 a, Vector3 b, Vector3 c, Vector3 d, int col) => k.Quad(a, b, c, d, col); Vector3 On(float e, float n, float lift) => new Vector3(e, Ground(e, n) + lift, n);
            foreach (var l in plan.Links)
            {
                if (l.A.Id == "bridgeW" && l.B.Id == "bridgeE") continue; int steps = Mathf.Max(1, Mathf.CeilToInt(l.Length / 1.6f)), across = Mathf.Max(2, Mathf.CeilToInt(l.Width / 1.5f)); float de = (l.B.E - l.A.E) / l.Length, dn = (l.B.N - l.A.N) / l.Length;
                Vector3 P(int i, int j) { float t = l.Length * i / steps, s = -l.Width / 2 + l.Width * j / across; return On(l.A.E + de * t + dn * s, l.A.N + dn * t - de * s, j == 0 || j == across ? .015f : .07f); } for (int i = 0; i < steps; i++) for (int j = 0; j < across; j++) Patch(P(i, j), P(i + 1, j), P(i + 1, j + 1), P(i, j + 1), Kit.Straw);
            }
            foreach (var n in plan.Nodes.Values) { var ls = plan.Links.Where(l => l.A == n || l.B == n).ToList(); if (ls.Count == 0) continue; float r = ls.Max(l => l.Width) / 2; if (r < 1.2f || n.Id == "bridgeW" || n.Id == "bridgeE") continue; for (int i = 0; i < 12; i++) { float p = i * Mathf.PI / 6, q = (i + 1) * Mathf.PI / 6; k.Tri(On(n.E, n.N, .075f), On(n.E + Mathf.Sin(p) * r, n.N + Mathf.Cos(p) * r, .06f), On(n.E + Mathf.Sin(q) * r, n.N + Mathf.Cos(q) * r, .06f), Kit.Straw); } }
            void Square(float u, float v, float hu, float hv) { int nu = Mathf.CeilToInt(hu * 2 / 1.5f), nv = Mathf.CeilToInt(hv * 2 / 1.5f); Vector3 P(int i, int j) { float x = u - hu + hu * 2 * i / nu, y = v - hv + hv * 2 * j / nv; return On(TownPlan.East(x, y), TownPlan.North(x, y), i == 0 || j == 0 || i == nu || j == nv ? .02f : .1f); } for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) Patch(P(i, j), P(i, j + 1), P(i + 1, j + 1), P(i + 1, j), (i + j) % 2 == 0 ? Kit.StoneLight : Kit.StonePale); }
            Square(-59, -18, 9, 11); Square(-55.5f, 45, 10.5f, 13); Square(-118, 122, 7, 8); Square(80, 1, 8, 7); Square(-227, 52, 8, 8); return k.Bake("Streets");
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
