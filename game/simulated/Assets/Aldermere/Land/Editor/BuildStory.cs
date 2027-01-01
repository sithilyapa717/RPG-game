using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Aldermere.Land.Editing
{
    /// <summary>
    /// Puts the places of the story into the world: the guild board and yard, the old gauge, the vents, the east steps, and the people who wait there.
    /// They are ordinary objects afterwards. Move them, or put your own models under them, and the story still works.
    /// </summary>
    public static class BuildStory
    {
        const string Shapes = "Assets/Aldermere/Land/Story";
        [MenuItem("Aldermere/Town/Put the story places in", priority = 47)] static void Menu() { if (EditorUtility.DisplayDialog("Story places", "This makes the story places again. Changes you made to them by hand are lost. Nothing else is touched.", "Make them", "Cancel")) Debug.Log(Go()); }

        static void Draw(Kit k, string shape)
        {
            switch (shape)
            {
                case "board": foreach (int s in new[] { -1, 1 }) k.Wall(s * .9f, 1.1f, 0, .14f, 2.2f, .14f, Kit.Oak); k.Wall(0, 1.35f, 0, 1.7f, 1.1f, .08f, Kit.Plank); k.Box(0, 2.2f, 0, 2.2f, .1f, .5f, Kit.Tile); for (int i = 0; i < 8; i++) k.Box(-.6f + i % 4 * .4f, 1.6f - i / 4 * .5f, .06f, .28f, .36f, .02f, i % 3 == 0 ? Kit.Cream : Kit.Pale, Quaternion.Euler(0, 0, i * 37 % 9 - 4)); break;
                case "post": k.Wall(0, .1f, 0, .9f, .2f, .9f, Kit.StoneDark); k.Wall(0, 1, 0, .34f, 1.8f, .34f, Kit.Straw); k.Box(0, 1.35f, 0, 1.5f, .12f, .12f, Kit.Oak); k.Box(0, 1.98f, 0, .3f, .26f, .3f, Kit.Sand); foreach (float y in new[] { .6f, 1.1f, 1.6f }) k.Box(0, y, 0, .38f, .07f, .38f, Kit.Bark); break;
                case "gauge": k.Wall(0, .7f, 0, .5f, 1.4f, .4f, Kit.StoneLight); k.Box(0, 1.35f, .22f, .36f, .8f, .05f, Kit.Brass); k.Box(.03f, 1.5f, .26f, .2f, .03f, .02f, Kit.Ink); k.Box(-.03f, 1.38f, .26f, .2f, .03f, .02f, Kit.Red); k.Tube(0, 1.85f, 0, .14f, .2f, Kit.Brass, 8, .06f); break;
                case "vents": for (int i = -1; i <= 1; i++) { k.Wall(i * 1.8f, .3f, 0, 1.3f, .6f, .9f, Kit.Stone); k.Box(i * 1.8f, .62f, 0, 1, .05f, .65f, Kit.Ink); for (int j = -2; j <= 2; j++) k.Box(i * 1.8f + j * .2f, .66f, 0, .06f, .06f, .7f, Kit.Iron); } break;
                case "steps": foreach (int s in new[] { -1, 1 }) k.Wall(s * 1.5f, .55f, 0, .4f, 1.1f, 3.4f, Kit.Stone); k.Wall(0, 1.1f, -1.7f, 3.4f, 2.2f, .5f, Kit.StoneDark); k.Box(0, .9f, -1.42f, 1.6f, 1.7f, .1f, Kit.Ink); for (int i = 0; i < 5; i++) k.Box(0, .05f + i * .02f, 1.3f - i * .5f, 2.6f, .1f, .44f, i % 2 == 0 ? Kit.StoneLight : Kit.StonePale); k.Tube(1.5f, 1.14f, 1.4f, .15f, .08f, Kit.Iron, 8, .2f); Fires.Torch(k, 1.5f, 1.2f, 1.4f, 1.2f); break;
                case "sheets": k.Wall(0, .45f, 0, 1.4f, .9f, .5f, Kit.Oak); k.Box(0, 1.4f, -.2f, 1.4f, .9f, .06f, Kit.Plank); for (int i = 0; i < 6; i++) k.Box(-.45f + i % 3 * .45f, 1.6f - i / 3 * .4f, -.15f, .3f, .32f, .02f, Kit.Cream); break;
                case "bench": k.Wall(0, .45f, 0, 1.7f, .9f, .7f, Kit.Oak); k.Tube(-.45f, 1.15f, 0, .22f, .5f, Kit.Iron, 9, -1, Quaternion.Euler(0, 0, 90)); for (int i = 0; i < 4; i++) k.Beam(new Vector3(.2f + i * .14f, .95f, -.25f), new Vector3(.25f + i * .14f, .95f, .3f), .04f, i % 2 == 0 ? Kit.Light : Kit.Brass); break;
                case "grate": foreach (int s in new[] { -1, 1 }) k.Wall(s * 1.2f, .6f, 0, .4f, 1.2f, .6f, Kit.Stone); k.Wall(0, 1.25f, 0, 2.8f, .2f, .6f, Kit.StoneDark); for (int i = -4; i <= 4; i++) k.Wall(i * .22f, .6f, 0, .06f, 1.1f, .06f, Kit.Iron); break;
                case "desk": k.Wall(0, .4f, 0, 1.5f, .8f, .6f, Kit.Oak); k.Box(-.3f, .84f, 0, .4f, .06f, .3f, Kit.Cream); k.Box(.4f, .88f, 0, .3f, .14f, .24f, Kit.Red); break;
                case "seal": k.Wall(0, .6f, 0, .9f, 1.2f, .5f, Kit.StonePale); k.Box(0, 1.4f, 0, .6f, .5f, .08f, Kit.Cream); k.Tube(0, 1.28f, .06f, .1f, .04f, Kit.Red, 10, -1, Quaternion.Euler(90, 0, 0)); break;
            }
        }
        static readonly HashSet<string> saved = new HashSet<string>(); static string note;
        static Mesh Shape(string shape, out Kit k)
        {
            k = new Kit(); Draw(k, shape); string file = Shapes + "/Story_" + shape + ".asset"; var fresh = k.Bake(shape); var old = AssetDatabase.LoadAssetAtPath<Mesh>(file); if (old == null) { AssetDatabase.CreateAsset(fresh, file); return fresh; } if (saved.Add(shape)) { EditorUtility.CopySerialized(fresh, old); BuildTown.Redraw(old); old.name = "Story_" + shape; EditorUtility.SetDirty(old); } Object.DestroyImmediate(fresh); return old;
        }
        static float Height(float e, float n) { int x = Mathf.FloorToInt((e + LandMap.Width / 2) / LandMap.Piece), z = Mathf.FloorToInt((n + LandMap.Height / 2) / LandMap.Piece); return LandTile.Open.ContainsKey(LandTile.Key(x, z)) ? BuildTown.Ground(e, n) : Object.FindAnyObjectByType<LandWorld>().Map.Ground(new Vector3(e, 0, n)); }
        static bool Free(Vector3 at, float turn, Vector3 half) => !Physics.CheckBox(at + Vector3.up * (half.y + .45f), half, Quaternion.Euler(0, turn, 0), ~0, QueryTriggerInteraction.Ignore);
        /// <summary>A thing, a person, or a person behind a thing. Takes the first of several spots that is empty.</summary>
        static StorySpot Put(Transform root, string id, string label, string shape, int person, float reach, params (float e, float n, float turn)[] tries)
        {
            var half = person >= 0 ? new Vector3(.8f, .6f, .9f) : shape == "post" ? new Vector3(3.3f, .6f, 3.3f) : shape == "vents" ? new Vector3(2.5f, .5f, .6f) : shape == "steps" ? new Vector3(1.8f, .8f, 1.9f) : new Vector3(1, .6f, .45f); var best = tries[0]; bool found = false; Vector3 at = default;
            foreach (var t in tries) { at = new Vector3(t.e, Height(t.e, t.n), t.n); if (Free(at, t.turn, half)) { best = t; found = true; break; } }
            at = new Vector3(best.e, Height(best.e, best.n), best.n); if (!found) note += id + " had no empty spot; "; var g = new GameObject("Story " + id); g.transform.SetParent(root, false); g.transform.SetPositionAndRotation(at, Quaternion.Euler(0, best.turn, 0)); var s = g.AddComponent<StorySpot>(); s.id = id; s.label = label; s.reach = reach;
            if (shape != "")
            {
                g.AddComponent<MeshFilter>().sharedMesh = Shape(shape, out var k); var paint = EstateArt.Get.paint; g.AddComponent<MeshRenderer>().sharedMaterials = k.Skins(paint, AssetDatabase.LoadAssetAtPath<Material>("Assets/Aldermere/Town/Models/LampGlass.mat") ?? paint, null);
                foreach (var b in k.Colliders) { var c = g.AddComponent<BoxCollider>(); c.center = b.at; c.size = b.size; }
            }
            if (person >= 0)
            {
                var folk = EstateArt.Get.folk[person % 12]; var body = (GameObject)PrefabUtility.InstantiatePrefab(folk, g.transform); body.name = label; body.transform.localPosition = new Vector3(0, 0, shape != "" ? -.75f : 0); s.person = body.GetComponent<PersonRig>(); var c = body.AddComponent<CapsuleCollider>(); c.height = 1.7f; c.radius = .3f; c.center = Vector3.up * .85f;
            }
            return s;
        }
        // Spots along the front wall of a building, first beside the door, then further out.
        static (float, float, float)[] Front(TownPlan.Site s, float ahead)
        {
            var list = new List<(float, float, float)>(); foreach (float extra in new[] { 0f, 1.2f, 2.6f, 4.4f }) foreach (float r in new[] { 2.4f, -2.4f, 3.4f, -3.4f, 4.6f, -4.6f, 6, -6 }) { var p = s.At(r, s.Hz + ahead + extra); list.Add((p.E, p.N, s.Turn)); } return list.ToArray();
        }
        static (float, float, float)[] Round(float e, float n, float turn, float far = 9) { var list = new List<(float, float, float)> { (e, n, turn) }; for (float r = 2; r <= far; r += 1.8f) for (int i = 0; i < 8; i++) list.Add((e + Mathf.Sin(i * .785f) * r, n + Mathf.Cos(i * .785f) * r, turn)); return list.ToArray(); }

        public static string Go()
        {
            note = ""; saved.Clear(); var town = Object.FindAnyObjectByType<LivingTown>(); if (town == null) return "Open the Land scene first."; Directory.CreateDirectory(Shapes); AssetDatabase.Refresh(); BuildTown.Pieces(); var root = town.contents.transform.Find("Story places"); if (root != null) Object.DestroyImmediate(root.gameObject); root = new GameObject("Story places").transform; root.SetParent(town.contents.transform, false); Physics.SyncTransforms();
            var plan = TownPlan.Load(System.IO.Path.Combine(Application.streamingAssetsPath, "Town")); TownPlan.Site S(string id) => plan.Sites[id]; int n = 0; void P(string id, string label, string shape, int person, float reach, params (float, float, float)[] tries) { Put(root, id, label, shape, person, reach, tries); Physics.SyncTransforms(); n++; }
            P("board", "Guild board at the Gate Inn", "board", -1, 3, Front(S("inn:gate"), .7f)); P("board", "Guild desk, Clerk Perin", "desk", 3, 3, Front(S("guild"), 1.3f)); P("board", "Notice board at the tavern", "board", -1, 3, Front(S("place:inn"), .7f));
            var yard = S("guild"); var yardAt = yard.At(0, -yard.Hz - 6); P("yard", "Guild yard, practice post", "post", -1, 4, Round(yardAt.E, yardAt.N, yard.Turn, 40)); P("registry", "Town registry, work sheets", "sheets", -1, 2.8f, Front(S("registry"), .6f)); P("court", "Court hall clerk", "desk", 7, 3, Front(S("court"), 1.3f)); P("watch", "Watch sergeant", "", 5, 3, Front(S("lodge"), 1.2f)); P("bench", "Smithy bench", "bench", -1, 2.8f, Front(S("place:forge"), .8f)); P("mill", "Miller at the old mill", "", 9, 3, Front(S("mill"), 1.2f));
            P("clinic", "Tavia", "", 4, 3, Front(S("clinic"), 1.2f)); P("ansel", "Lord Ansel Vey", "", 1, 3, Front(S("manor"), 1.6f)); P("ysabet", "Ysabet Vey", "", 6, 3, Front(S("granary"), 1.2f)); P("oren", "Oren Vey", "", 8, 3, Front(S("customs"), 1.2f));
            // Along the river, beside the bridge.
            float E(float u, float v) => TownPlan.East(u, v); float N(float u, float v) => TownPlan.North(u, v); float bank = town.bridge.eulerAngles.y;
            P("steps", "East steps under the bridge", "steps", -1, 3.2f, Round(E(32, -10), N(32, -10), bank)); P("gauge", "The old brass gauge", "gauge", -1, 2.6f, Round(E(-34, -6), N(-34, -6), bank)); P("vents", "Iron vents in the bank", "vents", -1, 3.4f, Round(E(-40, -20), N(-40, -20), bank)); P("grate", "The lower grate", "grate", -1, 2.8f, Round(E(-26, -44), N(-26, -44), bank));
            EditorSceneManager.MarkSceneDirty(town.gameObject.scene); AssetDatabase.SaveAssets(); EditorSceneManager.SaveScene(town.gameObject.scene);
            // Two pieces of evidence lie in other places.
            foreach (var (area, id, label, shape, role) in new[] { ("T01", "seal", "Ducal seal and closing order", "seal", "office"), ("V08", "reedgauge", "The Reedwater gauge", "gauge", "well") })
            {
                string file = LandWorld.PlaceFolder + area + ".unity"; if (!File.Exists(file)) file = LandWorld.PlaceFolder + "/" + area + ".unity"; var scene = EditorSceneManager.OpenScene(file, OpenSceneMode.Additive); var place = scene.GetRootGameObjects().Select(g => g.GetComponent<Settlement>()).First(s => s != null); var old = place.transform.Find("Story places"); if (old != null) Object.DestroyImmediate(old.gameObject); var r = new GameObject("Story places").transform; r.SetParent(place.transform, false); Physics.SyncTransforms();
                var plans = TownPlan.LoadEstate(System.IO.Path.Combine(Application.streamingAssetsPath, "Estate")); var there = plans[area]; var site = there.Sites.Values.FirstOrDefault(s => s.Role == role) ?? there.Sites.Values.First(); float ce = place.transform.position.x, cn = place.transform.position.z; note += area + " at " + site.Label + "; "; Put(r, id, label, shape, -1, 3, Front(site, .8f).Select(t => (t.Item1 + ce, t.Item2 + cn, t.Item3)).ToArray()); n++; EditorSceneManager.MarkSceneDirty(scene); EditorSceneManager.SaveScene(scene); EditorSceneManager.CloseScene(scene, true);
            }
            AssetDatabase.SaveAssets(); return n + " story places. " + note;
        }
    }
}
