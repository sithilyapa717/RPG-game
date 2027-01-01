using System.Collections.Generic;
using Aldermere.Town.Editing;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace Aldermere.Land
{
    /// <summary>
    /// Shows every town, village, farm and road of the estate from any distance, in the Scene view as well as in Play. These are simple shapes baked from the real settlements;
    /// each one steps aside as soon as its own scene is open.
    /// </summary>
    public sealed class FarPlaces
    {
        sealed class Place { public string Name; public Vector3 At; public GameObject Body; public MeshRenderer Skin; public int Level = -2; }
        readonly List<Place> all = new List<Place>(); readonly LandWorld world; readonly Transform root; readonly Material paint, street; readonly bool[] near = new bool[LandMap.Across * LandMap.Down]; readonly List<(LandPath road, int from, int to)>[] runs = new List<(LandPath, int, int)>[LandMap.Across * LandMap.Down]; float wait;
        public const string Town = "Town"; // Aldermere itself, which stands in the main scene
        public int Shown { get { int n = 0; foreach (var p in all) if (p.Skin.enabled) n++; return n; } }
        public int Count => all.Count;

        public FarPlaces(LandWorld world, Transform root)
        {
            this.world = world; this.root = root; street = Resources.Load<Material>("Street"); var art = EstateArt.Get; paint = art != null && art.paint != null ? art.paint : street; var list = Resources.Load<TextAsset>("EstateScenes"); if (list == null) return; var plain = System.Globalization.CultureInfo.InvariantCulture; Add(Town, Vector3.zero);
            foreach (var line in list.text.Split('\n')) { var f = line.Trim().Split(','); if (f.Length == 4) Add(f[0], new Vector3(float.Parse(f[1], plain), 0, float.Parse(f[2], plain))); }
            foreach (var p in world.Map.Paths)
            {
                if (p.River) continue; int from = 0, key = Tile(p.Points[0]); for (int i = 1; i < p.Drawn; i++) { int k = Tile(p.Points[i]); if (k == key && i < p.Drawn - 1) continue; if (key >= 0) (runs[key] ??= new List<(LandPath, int, int)>()).Add((p, from, i)); from = i; key = k; }
            }
        }
        static int Tile(Vector3 at) { int x = Mathf.FloorToInt((at.x + LandMap.Width / 2) / LandMap.Piece), z = Mathf.FloorToInt((at.z + LandMap.Height / 2) / LandMap.Piece); return x < 0 || z < 0 || x >= LandMap.Across || z >= LandMap.Down ? -1 : LandTile.Key(x, z); }
        void Add(string name, Vector3 at)
        {
            var mesh = Resources.Load<Mesh>("Far/" + name); if (mesh == null) return; var p = new Place { Name = name, At = at, Body = Thing("Far " + name, mesh) }; p.Skin = p.Body.GetComponent<MeshRenderer>(); p.Skin.enabled = false; all.Add(p);
        }
        GameObject Thing(string name, Mesh mesh, Material skin = null)
        {
            var g = new GameObject(name) { hideFlags = HideFlags.HideAndDontSave }; g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = skin != null ? skin : paint; r.shadowCastingMode = ShadowCastingMode.Off; r.lightProbeUsage = LightProbeUsage.Off; r.reflectionProbeUsage = ReflectionProbeUsage.Off; return g;
        }
        const float Stretch = 280, Ribbons = 640; // the finely laid road of RoadRibbons takes over this close
        sealed class Strip { public GameObject Body; public Vector3 At; }
        readonly List<Strip>[] strips = new List<Strip>[LandMap.Across * LandMap.Down];
        static void Drop(Strip s) { if (s.Body == null) return; LandWorld.Kill(s.Body.GetComponent<MeshFilter>().sharedMesh); LandWorld.Kill(s.Body); }
        /// <summary>The land under these roads changed its detail, so they are laid again.</summary>
        public void Relaid(int tile)
        {
            if (runs[tile] == null) return; if (strips[tile] != null) foreach (var s in strips[tile]) Drop(s); strips[tile] = new List<Strip>(); bool open = near[tile] = LandTile.Open.ContainsKey(tile); Kit k = null; Vector3 mid = default; int parts = 0;
            void Close() { if (k != null && k.Vertices > 0) { var g = Thing("Far roads " + tile, k.Bake("Far roads " + tile), street); g.GetComponent<MeshFilter>().sharedMesh.hideFlags = HideFlags.HideAndDontSave; strips[tile].Add(new Strip { Body = g, At = mid / Mathf.Max(1, parts) }); } k = null; mid = default; parts = 0; }
            foreach (var (road, from, to) in runs[tile])
            {
                float half = Mathf.Max(2.2f, road.Width / 2), since = 0; Vector3 l = default, r = default; bool any = false; int step = Mathf.Max(1, Mathf.RoundToInt((open ? 10 : 30) / Mathf.Max(1, road.Length / (road.Points.Length - 1))));
                for (int i = from; ; i = Mathf.Min(to, i + step))
                {
                    var p = road.Points[i]; var way = road.Points[Mathf.Min(i + 1, road.Points.Length - 1)] - road.Points[Mathf.Max(0, i - 1)]; way.y = 0; var side = new Vector3(way.z, 0, -way.x).normalized * half; Vector3 a = p - side, b = p + side;
                    float y = open ? Mathf.Max(world.Ground(a - world.Origin), world.Ground(b - world.Origin)) + .25f : Mathf.Max(world.Surface(a), world.Surface(b)) + .8f; a.y = b.y = y; k ??= new Kit();
                    if (any) { k.Quad(l, a, b, r, Kit.Sand); mid += p; parts++; since += (a - l).magnitude; } l = a; r = b; any = true; if (open && since > Stretch) { Close(); since = 0; } if (i >= to) break;
                }
                if (open) Close();
            }
            Close();
        }
        public void Update(Vector3 eye, bool now = false)
        {
            wait -= Time.unscaledDeltaTime; if (wait > 0 && Application.isPlaying && !now) return; wait = .2f;
            foreach (var p in all)
            {
                bool own = p.Name == Town ? LivingTown.Current != null ? LivingTown.Current.CityDrawn : new Vector2(eye.x, eye.z).magnitude < 2900 : SceneManager.GetSceneByName(p.Name).isLoaded; if (p.Skin.enabled == own) p.Skin.enabled = !own; if (own) continue;
                int tile = Tile(p.At), level = tile < 0 ? -1 : LandTile.Open.ContainsKey(tile) ? -1 : world.Detail(tile); if (level == p.Level) continue; p.Level = level;
                float lift = 0; if (level >= 0) { for (int i = 0; i < 9; i++) { var at = p.At + new Vector3(i % 3 - 1, 0, i / 3 - 1) * 90; lift += (world.Surface(at) - world.Map.Ground(at)) / 9; } } p.Body.transform.localPosition = p.At + Vector3.up * lift;
            }
            for (int i = 0; i < strips.Length; i++)
            {
                if (strips[i] == null) continue; bool open = LandTile.Open.ContainsKey(i); if (open != near[i]) { Relaid(i); if (Application.isPlaying) { Hide(i, open, eye); return; } } Hide(i, open, eye);
            }
        }
        void Hide(int tile, bool open, Vector3 eye) { foreach (var s in strips[tile]) { bool show = !open || !Application.isPlaying || new Vector2(s.At.x - eye.x, s.At.z - eye.z).sqrMagnitude > Ribbons * Ribbons; if (s.Body.activeSelf != show) s.Body.SetActive(show); } }
    }
}
