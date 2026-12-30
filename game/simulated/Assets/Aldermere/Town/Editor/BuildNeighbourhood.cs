using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Aldermere.Town.Scene;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aldermere.Town.Editing
{
    /// Builds the placeholder neighbourhood from the same tables the rules use.
    public static class BuildNeighbourhood
    {
        const string ScenePath = "Assets/Scenes/Neighbourhood.unity", Art = "Assets/Aldermere/Town/Art";
        static readonly Dictionary<string, Material> paint = new Dictionary<string, Material>();
        static Mesh cone;

        [MenuItem("Aldermere/Rebuild the neighbourhood scene")]
        static void Menu()
        {
            if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Rebuild the neighbourhood?", "This replaces the Neighbourhood scene, including any models you placed in it.", "Rebuild", "Cancel")) return;
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) Build();
        }

        public static string Build()
        {
            Directory.CreateDirectory(Art); AssetDatabase.Refresh(); paint.Clear(); cone = Cone();
            string data = System.IO.Path.Combine(Application.streamingAssetsPath, "Town"); var world = new World(data);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var town = new GameObject("Neighbourhood").AddComponent<Neighbourhood>();
            Land(world); foreach (var p in world.Places.Values) if (p.Named) Site(p);
            var things = new GameObject("Objects").transform; foreach (var t in world.Things) Object(t, world, things);
            var people = new GameObject("People").transform; for (int i = 0; i < world.People.Count; i++) Person(world.People[i], i, people);

            var sun = new GameObject("Sun").AddComponent<Light>(); sun.type = LightType.Directional; sun.shadows = LightShadows.Soft; sun.intensity = 1.3f; sun.transform.rotation = Quaternion.Euler(50, -30, 0); town.sun = sun;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat; RenderSettings.ambientLight = new Color(0.52f, 0.56f, 0.6f); RenderSettings.fog = true; RenderSettings.fogMode = FogMode.Linear; RenderSettings.fogStartDistance = 60; RenderSettings.fogEndDistance = 190;
            town.barrier = Barrier();
            var eye = new GameObject("Camera") { tag = "MainCamera" }; var cam = eye.AddComponent<Camera>(); cam.clearFlags = CameraClearFlags.SolidColor; cam.fieldOfView = 42; cam.backgroundColor = new Color(0.66f, 0.79f, 0.86f); eye.AddComponent<AudioListener>(); var view = eye.AddComponent<TownCamera>(); view.Place();

            var panel = new GameObject("Panel"); var doc = panel.AddComponent<UIDocument>(); doc.panelSettings = Settings(); var ui = panel.AddComponent<TownPanel>(); ui.town = town; ui.view = view;
            EditorSceneManager.SaveScene(scene, ScenePath); AssetDatabase.SaveAssets();
            return world.Places.Values.Count(p => p.Named) + " places, " + world.Things.Count + " objects, " + world.People.Count + " people";
        }

        // ---- land ----
        static void Land(World w)
        {
            var land = new GameObject("Land").transform;
            Part(land, PrimitiveType.Cube, "Grass", new Vector3(0, -0.55f, 0), new Vector3(190, 1, 130), "grass");
            Part(land, PrimitiveType.Cube, "River", new Vector3(0, -0.04f, -50), new Vector3(190, 0.08f, 9), "water"); Part(land, PrimitiveType.Cube, "Bank", new Vector3(0, -0.045f, -44.8f), new Vector3(190, 0.08f, 2.4f), "sand");
            foreach (var x in w.Paths)
            {
                Place a = w.Places[x.A], b = w.Places[x.B]; Vector3 from = new Vector3(a.X, 0, a.Z), to = new Vector3(b.X, 0, b.Z); bool main = !a.Named && !b.Named && Mathf.Abs(a.Z) + Mathf.Abs(b.Z) < 0.1f || a.Id == "gate" || b.Id == "gate";
                float wide = main ? 3.6f : a.Named || b.Named ? 1.7f : 2.4f; var road = Part(land, PrimitiveType.Cube, "Path " + x.Key, (from + to) / 2 + Vector3.up * (main ? -0.028f : -0.034f), new Vector3(wide, 0.08f, Vector3.Distance(from, to) + wide), main ? "road" : "path"); road.rotation = Quaternion.LookRotation(to - from);
            }
            var random = new System.Random(7); int planted = 0;
            for (int i = 0; i < 900 && planted < 95; i++)
            {
                var at = new Vector3((float)random.NextDouble() * 170 - 85, 0, (float)random.NextDouble() * 100 - 44); if (Near(w, at) < 6.5f) continue; planted++; float size = 0.8f + (float)random.NextDouble() * 0.8f;
                var tree = new GameObject("Tree").transform; tree.SetParent(land); tree.position = at; tree.localScale = Vector3.one * size; tree.rotation = Quaternion.Euler(0, random.Next(360), 0);
                Part(tree, PrimitiveType.Cylinder, "Trunk", new Vector3(0, 0.5f, 0), new Vector3(0.28f, 0.5f, 0.28f), "wood"); string leaf = random.Next(3) == 0 ? "leafLight" : "leaf"; Shape(tree, cone, new Vector3(0, 0.8f, 0), new Vector3(1.5f, 2.1f, 1.5f), leaf); Shape(tree, cone, new Vector3(0, 1.9f, 0), new Vector3(1.1f, 1.8f, 1.1f), leaf);
            }
        }
        static float Near(World w, Vector3 p)
        {
            float best = 999; foreach (var q in w.Places.Values) best = Mathf.Min(best, Vector2.Distance(new Vector2(p.x, p.z), new Vector2(q.X, q.Z)) - (q.Named ? 2 : 0));
            foreach (var x in w.Paths) { Place a = w.Places[x.A], b = w.Places[x.B]; var from = new Vector2(a.X, a.Z); var line = new Vector2(b.X, b.Z) - from; var at = new Vector2(p.x, p.z); float t = Mathf.Clamp01(Vector2.Dot(at - from, line) / line.sqrMagnitude); best = Mathf.Min(best, Vector2.Distance(at, from + line * t) + 3); }
            return best;
        }

        // ---- places ----
        static void Site(Place p)
        {
            var root = new GameObject(p.Label).transform; root.position = new Vector3(p.X, 0, p.Z);
            if (!p.Door)
            {
                if (p.Id == "gate") { foreach (int s in new[] { -1, 1 }) { Part(root, PrimitiveType.Cube, "Tower", new Vector3(-2.5f, 2, s * 3.6f), new Vector3(1.8f, 4, 1.8f), "stone"); Part(root, PrimitiveType.Cube, "Wall", new Vector3(-2.5f, 1.2f, s * 14), new Vector3(0.9f, 2.4f, 19), "stone"); } Part(root, PrimitiveType.Cube, "Arch", new Vector3(-2.5f, 3.6f, 0), new Vector3(1.2f, 0.8f, 6), "stone"); }
                else if (p.Id == "square") { Part(root, PrimitiveType.Cylinder, "Paving", new Vector3(0, -0.02f, 0), new Vector3(11, 0.03f, 11), "paving"); Awning(root, new Vector3(-3.4f, 0, -2.2f), "clothRed"); Awning(root, new Vector3(3.3f, 0, 1.8f), "clothBlue"); Part(root, PrimitiveType.Cylinder, "Well", new Vector3(0, 0.4f, 0), new Vector3(1.5f, 0.4f, 1.5f), "stone"); Part(root, PrimitiveType.Cylinder, "Water", new Vector3(0, 0.79f, 0), new Vector3(1.15f, 0.02f, 1.15f), "water"); }
                else if (p.Id == "pasture") { for (int i = 0; i < 5; i++) { var sheep = new GameObject("Sheep").transform; sheep.SetParent(root, false); sheep.localPosition = new Vector3(5 + i % 3 * 2.3f, 0, i * 1.9f - 4); sheep.localRotation = Quaternion.Euler(0, i * 71, 0); Part(sheep, PrimitiveType.Sphere, "Wool", new Vector3(0, 0.6f, 0), new Vector3(0.75f, 0.65f, 1.1f), "cloth"); Part(sheep, PrimitiveType.Cube, "Head", new Vector3(0, 0.7f, 0.62f), new Vector3(0.28f, 0.3f, 0.35f), "dark"); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Part(sheep, PrimitiveType.Cube, "Leg", new Vector3(s * 0.2f, 0.17f, e * 0.3f), new Vector3(0.1f, 0.35f, 0.1f), "dark"); } }
                else if (p.Id == "quarry") for (int i = 0; i < 9; i++) Part(root, PrimitiveType.Cube, "Rock", new Vector3(-6 + i % 3 * 1.6f, 0.4f + i % 4 * 0.25f, i * 1.3f - 6), Vector3.one * (1.2f + i % 4 * 0.5f), "stone").rotation = Quaternion.Euler(i * 23, i * 41, i * 17);
                return;
            }
            bool home = p.Id.StartsWith("home:", StringComparison.Ordinal); float hx = home ? 3.2f : 4.2f, hz = home ? 2.9f : 3.5f, front = p.Z > 0 ? -1 : 1; string wall = home ? p.Z > 0 ? "plaster" : "plasterWarm" : p.Id == "forge" ? "stone" : "timber";
            var b = root.gameObject.AddComponent<Building>(); b.place = p.Id; b.half = new Vector2(hx, hz);
            var floor = Part(root, PrimitiveType.Cube, "Floor", new Vector3(0, -0.02f, 0), new Vector3(hx * 2, 0.08f, hz * 2), p.Id == "forge" ? "paving" : "floor"); floor.gameObject.AddComponent<BoxCollider>();
            // Cutaway: tall at the back and low at the front, so work inside stays visible.
            Part(root, PrimitiveType.Cube, "Back", new Vector3(0, 1.3f, -front * hz), new Vector3(hx * 2 + 0.25f, 2.6f, 0.22f), wall);
            foreach (int s in new[] { -1, 1 }) { Part(root, PrimitiveType.Cube, "Side", new Vector3(s * hx, 0.65f, 0), new Vector3(0.22f, 1.3f, hz * 2), wall); float w = hx - 0.8f; Part(root, PrimitiveType.Cube, "Front", new Vector3(s * (0.8f + w / 2), 0.4f, front * hz), new Vector3(w, 0.8f, 0.22f), wall); Part(root, PrimitiveType.Cube, "Door post", new Vector3(s * 0.88f, 1.1f, front * hz), new Vector3(0.16f, 2.2f, 0.26f), "wood"); }
            Part(root, PrimitiveType.Cube, "Lintel", new Vector3(0, 2.2f, front * hz), new Vector3(1.95f, 0.18f, 0.28f), "wood");
            b.hinge = new GameObject("Hinge").transform; b.hinge.SetParent(root, false); b.hinge.localPosition = new Vector3(-0.78f, 0, front * hz); Part(b.hinge, PrimitiveType.Cube, "Door", new Vector3(0.78f, 1, 0), new Vector3(1.5f, 2, 0.1f), "door");
            b.bar = Part(b.hinge, PrimitiveType.Cube, "Lock", new Vector3(0.78f, 1.05f, front * 0.08f), new Vector3(1.55f, 0.18f, 0.08f), "red").gameObject; b.bar.SetActive(false);
            var roof = new GameObject("Roof").transform; roof.SetParent(root, false); foreach (int s in new[] { -1, 1 }) Part(roof, PrimitiveType.Cube, "Slope", new Vector3(0, 3.35f, s * hz * 0.5f), new Vector3(hx * 2 + 0.8f, 0.16f, hz * 1.35f), home ? "thatch" : "slate").localRotation = Quaternion.Euler(s * 28, 0, 0); b.roof = roof.gameObject; roof.gameObject.SetActive(false);
            var lamp = new GameObject("Lamp").AddComponent<Light>(); lamp.transform.SetParent(root, false); lamp.transform.localPosition = new Vector3(0, 2.3f, 0); lamp.type = LightType.Point; lamp.range = 8; lamp.intensity = 7; lamp.color = new Color(1, 0.72f, 0.4f); b.lamp = lamp.gameObject; b.lamp.SetActive(false);
        }
        static void Awning(Transform root, Vector3 at, string cloth)
        {
            foreach (int x in new[] { -1, 1 }) foreach (int z in new[] { -1, 1 }) Part(root, PrimitiveType.Cube, "Pole", at + new Vector3(x * 1.6f, 1.1f, z * 1.2f), new Vector3(0.1f, 2.2f, 0.1f), "wood"); Part(root, PrimitiveType.Cube, "Awning", at + new Vector3(0, 2.3f, 0), new Vector3(3.6f, 0.08f, 2.9f), cloth).localRotation = Quaternion.Euler(9, 0, 0);
        }

        // ---- things people can use ----
        static void Object(Thing t, World w, Transform parent)
        {
            var place = w.Places[t.Place]; var root = new GameObject(t.Id).transform; root.SetParent(parent, false); root.position = new Vector3(place.X + t.X, 0, place.Z + t.Z);
            var tag = root.gameObject.AddComponent<Interactable>(); tag.id = t.Id; tag.kind = t.Kind; tag.can = t.Can.ToList(); tag.slots = t.Slots; tag.place = t.Place; tag.owner = t.Owner == null ? "" : t.Owner.Id;
            var used = new GameObject("When used").transform; used.SetParent(root, false); Vector3 size = new Vector3(1, 1, 1);
            Action<string, Vector3, Vector3, string> cube = (n, at, s, m) => Part(root, PrimitiveType.Cube, n, at, s, m);
            switch (t.Kind)
            {
                case "forge":
                    size = new Vector3(1.9f, 2.4f, 1.3f); cube("Hearth", new Vector3(0, 0.45f, 0), new Vector3(1.9f, 0.9f, 1.2f), "darkStone"); cube("Coals", new Vector3(0, 0.92f, -0.1f), new Vector3(1.2f, 0.08f, 0.7f), "coal"); cube("Hood", new Vector3(0, 2, 0.35f), new Vector3(1.6f, 0.5f, 0.7f), "darkStone"); cube("Chimney", new Vector3(0, 3, 0.45f), new Vector3(0.7f, 1.8f, 0.6f), "darkStone");
                    Part(used, PrimitiveType.Cube, "Fire", new Vector3(0, 0.99f, -0.1f), new Vector3(1.05f, 0.12f, 0.6f), "fire"); Shape(used, cone, new Vector3(0, 1, -0.1f), new Vector3(0.3f, 0.6f, 0.3f), "fire"); Shape(used, cone, new Vector3(0.28f, 1, 0), new Vector3(0.2f, 0.4f, 0.2f), "fire"); var fire = new GameObject("Firelight").AddComponent<Light>(); fire.transform.SetParent(used, false); fire.transform.localPosition = new Vector3(0, 1.6f, -0.8f); fire.type = LightType.Point; fire.color = new Color(1, 0.5f, 0.2f); fire.range = 7; fire.intensity = 14; break;
                case "anvil":
                    size = new Vector3(1, 1, 0.6f); Part(root, PrimitiveType.Cylinder, "Stump", new Vector3(0, 0.3f, 0), new Vector3(0.65f, 0.3f, 0.65f), "wood"); cube("Foot", new Vector3(0, 0.66f, 0), new Vector3(0.5f, 0.12f, 0.34f), "iron"); cube("Face", new Vector3(0, 0.82f, 0), new Vector3(0.95f, 0.2f, 0.32f), "iron"); Part(used, PrimitiveType.Cube, "Hot metal", new Vector3(0.1f, 0.95f, 0), new Vector3(0.5f, 0.06f, 0.1f), "fire"); break;
                case "workbench": case "desk":
                    size = new Vector3(1.8f, 1, 0.8f); Table(root, 1.8f, 0.8f); if (t.Kind == "desk") Part(used, PrimitiveType.Cube, "Letter", new Vector3(0, 0.93f, 0), new Vector3(0.4f, 0.02f, 0.5f), "cloth"); else { Part(used, PrimitiveType.Cube, "Handle", new Vector3(0, 0.95f, 0), new Vector3(0.6f, 0.07f, 0.07f), "wood"); Part(used, PrimitiveType.Cube, "Head", new Vector3(0.3f, 0.98f, 0), new Vector3(0.12f, 0.14f, 0.32f), "iron"); } break;
                case "counter": size = new Vector3(2.6f, 1, 0.7f); cube("Counter", new Vector3(0, 0.48f, 0), new Vector3(2.5f, 0.95f, 0.6f), "wood"); cube("Top", new Vector3(0, 0.98f, 0), new Vector3(2.7f, 0.08f, 0.75f), "floor"); for (int i = 0; i < 3; i++) Part(root, PrimitiveType.Sphere, "Goods", new Vector3(-0.8f + i * 0.35f, 1.1f, 0.05f), Vector3.one * 0.22f, i == 1 ? "clothRed" : "sand"); break;
                case "chest": size = new Vector3(0.9f, 0.7f, 0.6f); cube("Box", new Vector3(0, 0.26f, 0), new Vector3(0.9f, 0.5f, 0.55f), "door"); cube("Lid", new Vector3(0, 0.57f, 0), new Vector3(0.95f, 0.14f, 0.6f), "wood"); cube("Band", new Vector3(0, 0.4f, 0), new Vector3(0.12f, 0.52f, 0.62f), "iron"); break;
                case "pot": size = new Vector3(0.9f, 1, 0.9f); Part(root, PrimitiveType.Cylinder, "Stones", new Vector3(0, 0.08f, 0), new Vector3(0.95f, 0.08f, 0.95f), "darkStone"); Part(root, PrimitiveType.Sphere, "Pot", new Vector3(0, 0.55f, 0), new Vector3(0.75f, 0.65f, 0.75f), "iron"); Part(used, PrimitiveType.Cylinder, "Embers", new Vector3(0, 0.17f, 0), new Vector3(0.7f, 0.02f, 0.7f), "fire"); Part(used, PrimitiveType.Cylinder, "Stew", new Vector3(0, 0.82f, 0), new Vector3(0.5f, 0.02f, 0.5f), "sand"); break;
                case "loom": size = new Vector3(1.8f, 2, 0.7f); foreach (int s in new[] { -1, 1 }) cube("Post", new Vector3(s * 0.85f, 0.95f, 0), new Vector3(0.14f, 1.9f, 0.5f), "wood"); cube("Beam", new Vector3(0, 1.85f, 0), new Vector3(1.85f, 0.14f, 0.2f), "wood"); cube("Threads", new Vector3(0, 1.2f, 0), new Vector3(1.4f, 1.2f, 0.04f), "cloth"); Part(used, PrimitiveType.Cube, "Weft", new Vector3(0, 0.9f, -0.04f), new Vector3(1.4f, 0.5f, 0.04f), "clothBlue"); break;
                case "bed": size = new Vector3(1.1f, 0.7f, 2.1f); cube("Frame", new Vector3(0, 0.22f, 0), new Vector3(1.1f, 0.28f, 2.1f), "wood"); cube("Blanket", new Vector3(0, 0.42f, -0.2f), new Vector3(1, 0.16f, 1.6f), "clothBlue"); cube("Pillow", new Vector3(0, 0.46f, 0.78f), new Vector3(0.75f, 0.16f, 0.4f), "cloth"); break;
                case "chair": size = new Vector3(0.6f, 1, 0.6f); Part(root, PrimitiveType.Cylinder, "Stool", new Vector3(0, 0.24f, 0), new Vector3(0.52f, 0.24f, 0.52f), "wood"); break;
                default: size = new Vector3(0.6f, 1.6f, 0.6f); Part(root, PrimitiveType.Cylinder, "Post", new Vector3(0, 0.8f, 0), new Vector3(0.18f, 0.8f, 0.18f), "wood"); cube("Banner", new Vector3(0.3f, 1.35f, 0), new Vector3(0.6f, 0.4f, 0.04f), "clothRed"); break;
            }
            if (used.childCount == 0) UnityEngine.Object.DestroyImmediate(used.gameObject); else { tag.whenUsed = used.gameObject; used.gameObject.SetActive(false); }
            var c = root.gameObject.AddComponent<BoxCollider>(); c.size = size; c.center = new Vector3(0, size.y / 2, 0);
        }
        static void Table(Transform root, float x, float z) { Part(root, PrimitiveType.Cube, "Top", new Vector3(0, 0.86f, 0), new Vector3(x, 0.1f, z), "wood"); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) Part(root, PrimitiveType.Cube, "Leg", new Vector3(s * (x / 2 - 0.1f), 0.4f, e * (z / 2 - 0.1f)), new Vector3(0.1f, 0.8f, 0.1f), "wood"); }

        // ---- people ----
        static void Person(Person p, int n, Transform parent)
        {
            string[] shirts = { "clothBlue", "clothRed", "leaf", "mustard", "plum", "teal" }, hairs = { "hairDark", "hairRed", "hairFair", "hairGrey" }, skins = { "skinA", "skinB", "skinC" };
            string shirt = shirts[n % 6], hair = hairs[(n * 7 + 1) % 4], skin = skins[(n * 5) % 3]; var root = new GameObject(p.Name).transform; root.SetParent(parent, false); var f = root.gameObject.AddComponent<Figure>(); f.id = p.Id;
            var body = new GameObject("Body").transform; body.SetParent(root, false); f.body = body;
            Part(body, PrimitiveType.Cube, "Torso", new Vector3(0, 1.02f, 0), new Vector3(0.44f, 0.62f, 0.26f), shirt); Part(body, PrimitiveType.Cube, "Belt", new Vector3(0, 0.76f, 0), new Vector3(0.46f, 0.08f, 0.28f), "dark"); Part(body, PrimitiveType.Cube, "Head", new Vector3(0, 1.52f, 0), new Vector3(0.3f, 0.32f, 0.3f), skin); Part(body, PrimitiveType.Cube, "Hair", new Vector3(0, 1.69f, -0.03f), new Vector3(0.34f, 0.12f, 0.34f), hair); Part(body, PrimitiveType.Cube, "Hair back", new Vector3(0, 1.55f, -0.16f), new Vector3(0.34f, 0.3f, 0.06f), hair);
            foreach (int s in new[] { -1, 1 }) Part(body, PrimitiveType.Cube, "Eye", new Vector3(s * 0.075f, 1.55f, 0.152f), new Vector3(0.045f, 0.06f, 0.01f), "dark");
            if (p.Skill("smith") + p.Skill("cook") + p.Skill("host") > 0) Part(body, PrimitiveType.Cube, "Apron", new Vector3(0, 0.86f, 0.15f), new Vector3(0.36f, 0.72f, 0.03f), p.Skill("smith") > 0 ? "door" : "cloth"); if (p.Skill("arms") > 0) Part(body, PrimitiveType.Cube, "Helm", new Vector3(0, 1.74f, 0), new Vector3(0.36f, 0.1f, 0.36f), "iron");
            f.armL = Limb(body, "Left arm", new Vector3(-0.29f, 1.28f, 0), new Vector3(0.12f, 0.55f, 0.14f), shirt, skin); f.armR = Limb(body, "Right arm", new Vector3(0.29f, 1.28f, 0), new Vector3(0.12f, 0.55f, 0.14f), shirt, skin); f.legL = Limb(body, "Left leg", new Vector3(-0.12f, 0.72f, 0), new Vector3(0.17f, 0.72f, 0.18f), "dark", "door"); f.legR = Limb(body, "Right leg", new Vector3(0.12f, 0.72f, 0), new Vector3(0.17f, 0.72f, 0.18f), "dark", "door");
            f.held = Part(body, PrimitiveType.Cube, "Goods", new Vector3(0, 1.05f, 0.45f), new Vector3(0.4f, 0.28f, 0.3f), "sand").gameObject; f.held.SetActive(false);
            var c = root.gameObject.AddComponent<CapsuleCollider>(); c.height = 1.9f; c.radius = 0.4f; c.center = new Vector3(0, 0.95f, 0);
        }
        static Transform Limb(Transform body, string name, Vector3 joint, Vector3 size, string upper, string end)
        {
            var j = new GameObject(name).transform; j.SetParent(body, false); j.localPosition = joint; Part(j, PrimitiveType.Cube, "Limb", new Vector3(0, -size.y * 0.42f, 0), new Vector3(size.x, size.y * 0.84f, size.z), upper); Part(j, PrimitiveType.Cube, "End", new Vector3(0, -size.y * 0.91f, 0.02f), new Vector3(size.x * 1.05f, size.y * 0.18f, size.z * 1.15f), end); return j;
        }
        static GameObject Barrier()
        {
            var b = new GameObject("Road barrier").transform; for (int i = 0; i < 5; i++) Part(b, PrimitiveType.Cube, "Board", new Vector3(-1.6f + i * 0.8f, 0.9f, 0), new Vector3(0.8f, 0.3f, 0.12f), i % 2 == 0 ? "red" : "cloth"); foreach (int s in new[] { -1, 1 }) Part(b, PrimitiveType.Cube, "Post", new Vector3(s * 1.7f, 0.55f, 0), new Vector3(0.14f, 1.1f, 0.14f), "wood"); b.gameObject.SetActive(false); return b.gameObject;
        }

        // ---- parts and paint ----
        static Transform Part(Transform parent, PrimitiveType type, string name, Vector3 at, Vector3 size, string colour)
        {
            var g = GameObject.CreatePrimitive(type); g.name = name; UnityEngine.Object.DestroyImmediate(g.GetComponent<Collider>()); g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size; g.GetComponent<Renderer>().sharedMaterial = Paint(colour); return g.transform;
        }
        static void Shape(Transform parent, Mesh mesh, Vector3 at, Vector3 size, string colour) { var g = new GameObject("Shape", typeof(MeshFilter), typeof(MeshRenderer)); g.transform.SetParent(parent, false); g.transform.localPosition = at; g.transform.localScale = size; g.GetComponent<MeshFilter>().sharedMesh = mesh; g.GetComponent<Renderer>().sharedMaterial = Paint(colour); }
        static readonly Dictionary<string, string> colours = new Dictionary<string, string>
        {
            ["grass"] = "6E8F55", ["water"] = "4F8FA8", ["sand"] = "D9BE86", ["road"] = "B79A6E", ["path"] = "C2A97C", ["paving"] = "A8A294", ["stone"] = "9A958A", ["darkStone"] = "5C5852", ["timber"] = "A9835A", ["plaster"] = "E4D7BB", ["plasterWarm"] = "D9B894", ["wood"] = "7A5535", ["door"] = "5E3F28", ["floor"] = "B08A5E", ["thatch"] = "B89B55", ["slate"] = "5F6B78",
            ["iron"] = "4B5058", ["coal"] = "2B2726", ["fire"] = "FF7A22", ["red"] = "C23B2E", ["cloth"] = "EDE6D6", ["clothRed"] = "B8483C", ["clothBlue"] = "476C98", ["leaf"] = "4F7A45", ["leafLight"] = "7C9C4B", ["mustard"] = "C79A3A", ["plum"] = "7A4A6D", ["teal"] = "3E7F7A", ["dark"] = "3A322E", ["hairDark"] = "2E2320", ["hairRed"] = "8E4526", ["hairFair"] = "C9A35B", ["hairGrey"] = "9B9790", ["skinA"] = "E8BE98", ["skinB"] = "B98156", ["skinC"] = "8A5A3C"
        };
        static Material Paint(string name)
        {
            if (paint.TryGetValue(name, out var m)) return m;
            string path = Art + "/" + name + ".mat"; m = AssetDatabase.LoadAssetAtPath<Material>(path); if (m == null) AssetDatabase.CreateAsset(m = new Material(Shader.Find("Universal Render Pipeline/Lit")), path);
            ColorUtility.TryParseHtmlString("#" + colours[name], out var c); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", name == "water" ? 0.75f : name == "iron" ? 0.45f : 0.05f); m.enableInstancing = true; if (name == "fire") { m.EnableKeyword("_EMISSION"); m.globalIlluminationFlags = MaterialGlobalIlluminationFlags.None; m.SetColor("_EmissionColor", new Color(1, 0.35f, 0.06f) * 3); }
            EditorUtility.SetDirty(m); return paint[name] = m;
        }
        static Mesh Cone()
        {
            string path = Art + "/Cone.asset"; var m = AssetDatabase.LoadAssetAtPath<Mesh>(path); if (m != null) return m;
            const int n = 7; var v = new List<Vector3>(); for (int i = 0; i < n; i++) { float a = i * Mathf.PI * 2 / n, b = (i + 1) * Mathf.PI * 2 / n; Vector3 p = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)), q = new Vector3(Mathf.Cos(b), 0, Mathf.Sin(b)); v.AddRange(new[] { p, Vector3.up, q, p, q, Vector3.zero }); }
            m = new Mesh { name = "Cone", vertices = v.ToArray(), triangles = Enumerable.Range(0, v.Count).ToArray() }; m.RecalculateNormals(); m.RecalculateBounds(); AssetDatabase.CreateAsset(m, path); return m;
        }
        static PanelSettings Settings()
        {
            string theme = Art + "/TownTheme.tss", path = Art + "/TownPanel.asset"; if (!File.Exists(theme)) { File.WriteAllText(theme, "@import url(\"unity-theme://default\");\n"); AssetDatabase.ImportAsset(theme); }
            var s = AssetDatabase.LoadAssetAtPath<PanelSettings>(path); if (s == null) AssetDatabase.CreateAsset(s = ScriptableObject.CreateInstance<PanelSettings>(), path);
            s.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(theme); s.scaleMode = PanelScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2Int(1600, 900); s.match = 0.5f; EditorUtility.SetDirty(s); return s;
        }
    }
}
