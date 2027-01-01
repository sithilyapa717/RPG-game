using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town.Editing;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

namespace Aldermere.Land.Editing
{
    /// <summary>Takes the three villager models apart at the neck, waist, elbows and knees, and dresses them for the trades of the estate. Placeholders: swap any prefab for a model of your own.</summary>
    public static class BuildPeople
    {
        const string Folder = "Assets/Aldermere/Town/Models"; static Material paint;
        static readonly Vector3 Waist = new Vector3(0, .9f, 0), Neck = new Vector3(0, 1.37f, 0), Shoulder = new Vector3(.2f, 1.24f, 0), Elbow = new Vector3(.265f, 1.03f, 0), Hip = new Vector3(.105f, .9f, 0), Knee = new Vector3(.105f, .47f, 0);
        static readonly HashSet<int> Skins = new HashSet<int> { 34, 35, 36 };
        static readonly int[][] Clothes = { new[] { 14, 15, 16 }, new[] { 31, 32, 21 }, new[] { 30, 46, 22 }, new[] { 20, 33, 23 }, new[] { 10, 72, 12 }, new[] { 47, 30, 60 }, new[] { 55, 54, 24 } };
        static readonly int[] Skin = { 34, 35, 36, 34 }, Hair = { 37, 24, 60, 53, 71, 27 };

        [MenuItem("Aldermere/Town/Rebuild the people", priority = 42)]
        public static void All() { Kit.Cloth = true; try { Everyone(); } finally { Kit.Cloth = false; } }
        static void Everyone()
        {
            paint = AssetDatabase.LoadAssetAtPath<Material>(Folder + "/Town.mat"); var held = Tools(); string[] source = { "Villager", "VillagerB", "VillagerC" };
            for (int i = 0; i < 12; i++) Person(i + 1, source[i % 3], Clothes[(i * 3 + i / 3) % 7], Skin[i % 4], Hair[(i * 5 + 1) % 6], null, held);
            const int grey = Kit.StonePale; int n = 12; void Add(string from, int a, int b, int c, int skin, int hair, Action<Kit, Kit> extra) => Person(++n, from, new[] { a, b, c }, Skin[skin], hair, extra, held);
            Add("VillagerC", Kit.Dark, Kit.Clay, Kit.Bark, 1, 27, (b, h) => { Apron(b, Kit.Bark); Beard(h, 27); });                     // 12 smith
            Add("VillagerC", Kit.Slate, Kit.Cream, Kit.Dark, 0, 60, (b, h) => { Apron(b, Kit.Brown); Scarf(h, Kit.Red, false); });     // 13 smith
            Add("VillagerC", Kit.Sand, Kit.Cream, Kit.Green, 1, 24, (b, h) => Straw(h));                                              // 14 farmer
            Add("VillagerB", Kit.Green, Kit.Cream, Kit.Straw, 0, 53, (b, h) => { Apron(b, Kit.Cream); Scarf(h, Kit.Cream, true); });   // 15 farmer
            Add("VillagerC", Kit.Red, Kit.Iron, Kit.Iron, 0, 37, (b, h) => { Tabard(b); Helmet(h); });                                // 16 guard
            Add("VillagerC", Kit.Red, Kit.Steel, Kit.Iron, 2, 27, (b, h) => { Tabard(b); Helmet(h); Beard(h, 27); });                 // 17 guard
            Add("VillagerB", Kit.White, Kit.Ice, Kit.Teal, 1, 24, (b, h) => { Apron(b, Kit.White); Scarf(h, Kit.White, true); });      // 18 healer
            Add("VillagerC", Kit.Cream, Kit.White, Kit.Brick, 0, 53, (b, h) => { Apron(b, Kit.White); h.Tube(0, 1.74f, 0, .16f, .17f, Kit.White, 8, .2f); }); // 19 cook
            Add("VillagerB", Kit.Navy, Kit.Navy, Kit.Gold, 2, 27, (b, h) => Stole(b, Kit.Gold));                                       // 20 temple
            Add("VillagerB", Kit.Plum, Kit.Slate, Kit.Pale, 0, 37, (b, h) => { h.Tube(0, 1.71f, 0, .19f, .06f, Kit.Plum, 6, .17f); });  // 21 clerk
            Add("VillagerC", Kit.Plum, Kit.Gold, Kit.White, 1, 27, (b, h) => { Chain(b); h.Tube(0, 1.71f, -.02f, .22f, .08f, Kit.Plum, 8, .2f); h.Box(.18f, 1.8f, -.05f, .03f, .2f, .07f, Kit.White, Quaternion.Euler(-18, 0, -12)); }); // 22 merchant
            Add("VillagerB", Kit.Teal, Kit.Gold, Kit.White, 0, 21, (b, h) => { Chain(b); Bun(h, 21); });                                // 23 merchant
            Add("VillagerC", Kit.Brown, Kit.Sand, Kit.Cream, 0, grey, (b, h) => { Beard(h, grey); h.Box(0, 1.33f, .15f, .14f, .16f, .06f, grey, null, .8f); }); // 24 elder
            Add("VillagerB", Kit.Slate, Kit.Plum, Kit.Pale, 1, grey, (b, h) => { Bun(h, grey); b.Box(0, 1.2f, 0, .52f, .2f, .42f, Kit.Plum, null, .72f); });    // 25 elder with a shawl
            Add("VillagerC", Kit.Soot, Kit.Dark, Kit.Dark, 2, 27, (b, h) => { h.Tube(0, 1.7f, 0, .19f, .1f, Kit.Bark, 8, .16f); h.Ball(0, 1.72f, .18f, .08f, .08f, .06f, Kit.Straw, 6, 4); }); // 26 miner
            Add("VillagerC", Kit.Clay, Kit.SkinB, Kit.Bark, 1, 24, (b, h) => { b.Box(.17f, 1.32f, 0, .2f, .07f, .3f, Kit.Brown); Scarf(h, Kit.Tile, false); }); // 27 porter
            Add("VillagerC", Kit.Teal, Kit.Cream, Kit.Bark, 2, 60, (b, h) => b.Box(-.17f, 1.32f, 0, .2f, .07f, .3f, Kit.Bark));          // 28 porter
            Add("VillagerB", Kit.Brick, Kit.Cream, Kit.Orange, 0, 53, (b, h) => Bun(h, 53));                                           // 29 to 31 townspeople
            Add("VillagerB", Kit.Gold, Kit.Rust, Kit.Brown, 2, 27, (b, h) => Scarf(h, Kit.Rust, true));
            Add("VillagerB", Kit.Teal, Kit.Cream, Kit.Cream, 1, 21, (b, h) => { Apron(b, Kit.Cream); Bun(h, 21); });
            Person(0, "Villager", new[] { 12, 10, 32 }, 34, 24, (k, h) => // a cloak, a pack and a sword, so you can always find yourself in a crowd
            {
                k.Box(0, 1.02f, -.2f, .52f, .86f, .05f, Kit.Red, Quaternion.Euler(7, 0, 0), .8f); k.Box(0, 1.4f, -.06f, .44f, .1f, .32f, Kit.Red); k.Ball(0, 1.38f, .14f, .08f, .08f, .06f, Kit.Gold, 8, 5); k.Box(0, .92f, 0, .4f, .08f, .32f, Kit.Bark); k.Box(.24f, .72f, -.05f, .05f, .62f, .1f, Kit.Bark, Quaternion.Euler(18, 0, 0)); k.Box(.24f, 1.05f, .05f, .05f, .18f, .05f, Kit.Brass, Quaternion.Euler(18, 0, 0)); k.Box(.24f, .97f, .025f, .06f, .04f, .22f, Kit.Silver, Quaternion.Euler(18, 0, 0));
            }, held);
            var art = AssetDatabase.LoadAssetAtPath<EstateArt>("Assets/Aldermere/Land/Resources/EstateArt.asset"); if (art != null) { art.folk = Folk(); EditorUtility.SetDirty(art); } AssetDatabase.SaveAssets();
        }
        public static GameObject[] Folk() => Enumerable.Range(1, 32).Select(i => AssetDatabase.LoadAssetAtPath<GameObject>(Folder + "/Person" + i + ".prefab")).ToArray();

        // ---------- clothes, drawn on a standing body ----------
        static void Apron(Kit b, int c) { b.Box(0, .72f, .2f, .36f, .56f, .03f, c, null, .9f); b.Box(0, 1.1f, .185f, .25f, .24f, .03f, c); b.Box(0, .96f, 0, .47f, .05f, .39f, c); foreach (int s in new[] { -1, 1 }) b.Box(s * .1f, 1.25f, .14f, .035f, .1f, .08f, c); }
        static void Tabard(Kit b) { b.Box(0, .98f, .2f, .3f, .64f, .03f, Kit.Red); b.Box(0, 1.05f, .22f, .12f, .12f, .02f, Kit.Gold, Quaternion.Euler(0, 0, 45)); b.Box(0, .94f, 0, .47f, .06f, .4f, Kit.Bark); foreach (int s in new[] { -1, 1 }) b.Ball(s * .22f, 1.28f, 0, .2f, .14f, .24f, Kit.Iron, 8, 4); }
        static void Stole(Kit b, int c) { foreach (int s in new[] { -1, 1 }) b.Box(s * .1f, .98f, .195f, .07f, .7f, .025f, c); b.Tube(0, 1.33f, 0, .15f, .05f, c, 8); }
        static void Chain(Kit b) { foreach (int s in new[] { -1, 1 }) b.Box(s * .07f, 1.2f, .19f, .025f, .2f, .02f, Kit.Gold, Quaternion.Euler(0, 0, s * -32)); b.Ball(0, 1.1f, .2f, .08f, .08f, .04f, Kit.Gold, 8, 4); }
        static void Helmet(Kit h) { h.Ball(0, 1.63f, 0, .41f, .32f, .4f, Kit.Steel, 10, 6); h.Tube(0, 1.6f, 0, .24f, .025f, Kit.Iron, 10); h.Box(0, 1.79f, 0, .03f, .08f, .16f, Kit.Iron); }
        static void Straw(Kit h) { h.Tube(0, 1.65f, 0, .33f, .025f, Kit.Straw, 10, .3f); h.Tube(0, 1.73f, 0, .18f, .15f, Kit.Straw, 8, .12f); h.Tube(0, 1.68f, 0, .185f, .035f, Kit.Rust, 8); }
        static void Scarf(Kit h, int c, bool full) { if (full) { h.Ball(0, 1.58f, -.055f, .39f, .4f, .34f, c, 10, 6); h.Box(0, 1.4f, -.17f, .1f, .16f, .05f, c, Quaternion.Euler(12, 0, 0)); } else { h.Tube(0, 1.65f, 0, .185f, .06f, c, 10, .18f); h.Box(.05f, 1.6f, -.2f, .05f, .15f, .03f, c, Quaternion.Euler(10, 0, 14)); } }
        static void Beard(Kit h, int c) { h.Box(0, 1.41f, .125f, .22f, .13f, .1f, c, null, 1.1f); h.Box(0, 1.465f, .165f, .13f, .025f, .03f, c); }
        static void Bun(Kit h, int c) { h.Ball(0, 1.68f, -.17f, .18f, .17f, .17f, c, 8, 5); }

        static GameObject[] Tools()
        {
            Mesh first = null; string path = Folder + "/Tools.asset"; AssetDatabase.DeleteAsset(path); return System.Enum.GetNames(typeof(Hold)).Skip(1).Take((int)Hold.Book - 1).Select(n => n.ToLowerInvariant()).Select(h =>
            {
                var m = TownModels.All["carry:" + h]().Kit.Bake("Held " + h); if (first == null) AssetDatabase.CreateAsset(first = m, path); else AssetDatabase.AddObjectToAsset(m, first); var g = new GameObject(h); g.hideFlags = HideFlags.HideAndDontSave; Skinned(g, m); return g;
            }).ToArray();
        }
        static void Skinned(GameObject g, Mesh mesh) { g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = paint; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; }

        // ---------- taking a model apart ----------
        static void Person(int number, string source, int[] cloth, int skin, int hair, Action<Kit, Kit> extra, GameObject[] held)
        {
            bool hero = number == 0, dress = source == "VillagerB"; string name = hero ? "HeroModel" : "Person" + number; var from = Resources.Load<GameObject>("TownArt/" + source); var filter = from.GetComponentInChildren<MeshFilter>(); var names = new[] { "Body", "Head", "ArmL", "ArmR", "ForeL", "ForeR", "LegL", "LegR", "ShinL", "ShinR" }; var parts = names.ToDictionary(p => p, p => new Kit());
            Vector3 Mirror(Vector3 v, string p) => p[p.Length - 1] == 'L' ? new Vector3(-v.x, v.y, v.z) : v; Vector3 Pivot(string p) => p == "Body" ? Waist : p == "Head" ? Neck : Mirror(p.StartsWith("Arm") ? Shoulder : p.StartsWith("Fore") ? Elbow : p.StartsWith("Leg") ? Hip : Knee, p);
            using (var data = MeshUtility.AcquireReadOnlyMeshData(filter.sharedMesh))
            {
                var d = data[0]; var v = new Unity.Collections.NativeArray<Vector3>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetVertices(v); var uv = new Unity.Collections.NativeArray<Vector2>(d.vertexCount, Unity.Collections.Allocator.Temp); d.GetUVs(0, uv); var ix = new Unity.Collections.NativeArray<int>(d.GetSubMesh(0).indexCount, Unity.Collections.Allocator.Temp); d.GetIndices(ix, 0);
                var fit = from.transform.worldToLocalMatrix * filter.transform.localToWorldMatrix; var at = v.Select(x => fit.MultiplyPoint3x4(x)).ToArray(); var weld = new Dictionary<Vector3Int, int>(); var id = new int[at.Length]; for (int i = 0; i < at.Length; i++) { var key = Vector3Int.RoundToInt(at[i] * 5000); if (!weld.TryGetValue(key, out var q)) weld[key] = q = weld.Count; id[i] = q; }
                var up = Enumerable.Range(0, weld.Count).ToArray(); int Top(int x) { while (up[x] != x) x = up[x] = up[up[x]]; return x; } for (int i = 0; i < ix.Length; i += 3) { up[Top(id[ix[i]])] = Top(id[ix[i + 1]]); up[Top(id[ix[i]])] = Top(id[ix[i + 2]]); }
                var piece = new Dictionary<int, Bounds>(); for (int i = 0; i < at.Length; i++) { int g = Top(id[i]); if (piece.TryGetValue(g, out var b)) { b.Encapsulate(at[i]); piece[g] = b; } else piece[g] = new Bounds(at[i], Vector3.zero); }
                bool flip = fit.determinant < 0; for (int i = 0; i < ix.Length; i += 3)
                {
                    var b = piece[Top(id[ix[i]])]; float x = Mathf.Abs(b.center.x), y = b.center.y; string side = b.center.x < 0 ? "L" : "R";
                    string part = b.min.y > 1.355f ? "Head" : dress && b.min.y > 1.1f && b.max.y > 1.5f && x > .1f ? "Head" : x > .17f && y > .7f && y < 1.25f && b.size.x < .25f ? (y > 1.07f ? "Arm" : "Fore") + side : x > .05f && y < .62f && b.size.x < .3f ? (b.max.y < .45f ? "Shin" : "Leg") + side : "Body";
                    var t = uv[ix[i]]; int col = Mathf.Clamp((int)(t.x * 8), 0, 7), row = Mathf.Clamp((int)((1 - t.y) * 8), 0, 7), c = row * 10 + col; if (Skins.Contains(c)) c = skin; else if (y > 1.45f && b.center.z < .1f && c / 10 != 5) c = hair; else if (c == 14 || c == 11 || c == 13) c = cloth[0]; else if (c == 15) c = cloth[1]; else if (c == 16) c = cloth[2];
                    Vector3 A = at[ix[i]], B = at[ix[i + (flip ? 2 : 1)]], C = at[ix[i + (flip ? 1 : 2)]]; if (part == "Body" && dress) { A = Flare(A); B = Flare(B); C = Flare(C); }
                    if (part.StartsWith("Leg") && b.size.y > .5f) { Cut(parts[part], A, B, C, c, Pivot(part), true); part = "Shin" + side; Cut(parts[part], A, B, C, c, Pivot(part), false); } else { var p = Pivot(part); parts[part].Tri(A - p, B - p, C - p, c); }
                }
            }
            foreach (string s in new[] { "L", "R" }) { int bare = cloth[1]; parts["Shin" + s].Ball(0, 0, 0, .17f, .17f, .165f, Kit.Slate, 8, 5); parts["Fore" + s].Ball(0, 0, 0, .15f, .15f, .15f, bare, 8, 5); parts["Arm" + s].Ball(0, 0, 0, .2f, .17f, .19f, cloth[0], 8, 5); }
            using (parts["Body"].In(-Waist)) using (parts["Head"].In(-Neck)) { parts["Body"].Tube(0, 1.33f, 0, .085f, .14f, skin, 8); extra?.Invoke(parts["Body"], parts["Head"]); }

            var man = new GameObject(name); var root = new GameObject("Pose").transform; root.SetParent(man.transform, false); var rig = man.AddComponent<PersonRig>(); rig.skirt = dress; Mesh first = null; string path = Folder + "/" + name + ".asset"; AssetDatabase.DeleteAsset(path);
            Transform Limb(string n, Transform parent, Vector3 above) { var g = new GameObject(n); g.transform.SetParent(parent, false); g.transform.localPosition = Pivot(n) - above; var m = parts[n].Bake(name + " " + n); if (first == null) AssetDatabase.CreateAsset(first = m, path); else AssetDatabase.AddObjectToAsset(m, first); Skinned(g, m); return g.transform; }
            rig.body = Limb("Body", root, Vector3.zero); rig.head = Limb("Head", rig.body, Waist); rig.armL = Limb("ArmL", rig.body, Waist); rig.armR = Limb("ArmR", rig.body, Waist); rig.foreL = Limb("ForeL", rig.armL, Pivot("ArmL")); rig.foreR = Limb("ForeR", rig.armR, Pivot("ArmR"));
            rig.legL = Limb("LegL", root, Vector3.zero); rig.legR = Limb("LegR", root, Vector3.zero); rig.shinL = Limb("ShinL", rig.legL, Pivot("LegL")); rig.shinR = Limb("ShinR", rig.legR, Pivot("LegR"));
            rig.held = held.Select((h, i) =>
            {
                var g = UnityEngine.Object.Instantiate(h); g.name = h.name; g.hideFlags = HideFlags.None; Hang(g.transform, (Hold)(i + 1), rig); g.SetActive(false); return g;
            }).ToArray();
            PrefabUtility.SaveAsPrefabAsset(man, Folder + "/" + name + ".prefab"); UnityEngine.Object.DestroyImmediate(man);
        }
        // Where on the body each thing is held.
        static void Hang(Transform t, Hold h, PersonRig rig)
        {
            var hand = new Vector3(.02f, -.27f, .06f); Transform on = rig.foreR; var at = hand; var turn = Quaternion.identity; switch (h)
            {
                case Hold.Crate: case Hold.Ore: case Hold.Parcel: on = rig.body; at = new Vector3(0, .25f, .46f); break;
                case Hold.Sheaf: case Hold.Cloth: on = rig.body; at = new Vector3(0, .24f, .4f); break;
                case Hold.Bread: on = rig.body; at = new Vector3(0, .36f, .47f); break;
                case Hold.Sack: case Hold.Charcoal: on = rig.body; at = new Vector3(.12f, .5f, -.27f); break;
                case Hold.Timber: on = rig.body; at = new Vector3(.24f, .52f, .05f); break;
                case Hold.Letters: on = rig.body; at = new Vector3(-.27f, .02f, .02f); break;
                case Hold.Basket: at = new Vector3(.02f, -.12f, .03f); turn = Quaternion.Euler(74, 0, 0); break;
                case Hold.Spear: case Hold.Staff: turn = Quaternion.Euler(74, 0, -11); break;
                case Hold.Broom: turn = Quaternion.Euler(62, 0, 0); break;
                case Hold.Hammer: turn = Quaternion.Euler(-8, 0, 0); break;
            }
            t.SetParent(on, false); t.localPosition = at; t.localRotation = turn;
        }
        // A long skirt needs room for the knees.
        static Vector3 Flare(Vector3 v) { float w = Mathf.InverseLerp(.85f, .3f, v.y) * .42f + 1; return new Vector3(v.x * w, v.y, v.z * w); }
        // Keeps the half of a triangle that is above, or below, the joint.
        static void Cut(Kit k, Vector3 a, Vector3 b, Vector3 c, int colour, Vector3 joint, bool above)
        {
            float level = Knee.y; var keep = new List<Vector3>(); var tri = new[] { a, b, c }; for (int i = 0; i < 3; i++) { Vector3 p = tri[i], q = tri[(i + 1) % 3]; bool inP = p.y >= level == above, inQ = q.y >= level == above; if (inP) keep.Add(p); if (inP != inQ) keep.Add(Vector3.Lerp(p, q, (level - p.y) / (q.y - p.y))); }
            for (int i = 2; i < keep.Count; i++) k.Tri(keep[0] - joint, keep[i - 1] - joint, keep[i] - joint, colour);
        }
    }
}
