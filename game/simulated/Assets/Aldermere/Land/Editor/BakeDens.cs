using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Aldermere.Town;
using UnityEditor;
using UnityEngine;

namespace Aldermere.Land.Editing
{
    /// <summary>Chooses where each creature lives, by the kind of country it belongs to. Creatures keep away from houses and steep walls. Only tables are written, the land stays as it is.</summary>
    public static class BakeDens
    {
        static string Folder => Application.streamingAssetsPath + "/Estate/";
        static string F(float v) => v.ToString("0.0", CultureInfo.InvariantCulture);

        [MenuItem("Aldermere/Settlements/Choose again where creatures live", priority = 46)]
        static void Menu() => Debug.Log(Place());
        public static string Place()
        {
            var world = Object.FindAnyObjectByType<LandWorld>(); if (world == null || world.Map == null) return "Open the Land scene first."; var map = world.Map; var places = map.Places.Values.ToList(); var rivers = map.Paths.Where(p => p.River).ToList(); int seed = 41811; float Rnd(float a, float b) { seed = unchecked(seed * 1103515245 + 12345); return a + (b - a) * ((seed >> 8 & 0xffff) / 65536f); }
            float Slope(Vector3 p) { float h = map.Ground(p), most = 0; for (int i = 0; i < 4; i++) { var q = p + Quaternion.Euler(0, i * 90, 0) * Vector3.forward * 40; most = Mathf.Max(most, Mathf.Abs(map.Ground(q) - h) / 40); } return most; }
            bool Free(Vector3 p, float room) => Mathf.Abs(p.x) < LandMap.Width / 2 - 400 && Mathf.Abs(p.z) < LandMap.Height / 2 - 400 && !places.Any(q => new Vector2(q.At.x - p.x, q.At.z - p.z).magnitude < q.Radius + room);
            var used = new List<Vector2>(); var lines = new List<string> { "id,kind,east,north" }; int missed = 0; var kinds = Table.Rows(Folder, "creatures").Select(r => (id: r[0], home: r[3], grade: r[2], unique: r[8] == "unique")).ToList(); var south = map.Places["T02"].At;
            // Where a kind may live, as a random proposal and a test.
            Vector3 Near(System.Func<LandPlace, bool> which, float low, float high) { var l = places.Where(which).ToList(); var p = l[(int)Rnd(0, l.Count - .01f)]; float turn = Rnd(0, 360), far = p.Radius + Rnd(low, high); return p.At + Quaternion.Euler(0, turn, 0) * Vector3.forward * far; }
            Vector3 Bank(float beside, System.Func<Vector3, bool> where) { for (int i = 0; i < 60; i++) { var r = rivers[(int)Rnd(0, rivers.Count - .01f)]; int n = (int)Rnd(2, r.Points.Length - 3); if (!where(r.Points[n])) continue; var way = r.Points[n + 1] - r.Points[n]; var side = new Vector3(way.z, 0, -way.x).normalized * (Rnd(0, 1) < .5f ? -1 : 1); return r.Points[n] + side * (r.Width / 2 + beside + Rnd(0, 25)); } return Vector3.one * 1e6f; }
            foreach (var k in kinds)
            {
                if (k.id == "M003" || k.id == "M004" || k.home == "Cave" || k.home == "Arcane works") continue; // these live inside old works
                int rank = "FEDCBAS".IndexOf(k.grade), packs = k.unique ? 1 : k.id == "M001" || k.id == "M002" ? 6 : rank <= 2 ? 3 : 2; bool far = rank >= 4;
                for (int n = 0; n < packs; n++)
                {
                    bool done = false; for (int go = 0; go < 500 && !done; go++)
                    {
                        Vector3 p; float room = far ? 900 : 260, steep = .35f; switch (k.home)
                        {
                            case "Old Ford and Reedwater": p = k.id == "M001" ? Bank(1, q => new Vector2(q.x, q.z).magnitude < 2600 || (map.Places["V08"].At - q).magnitude < 3000) : k.id == "M002" ? Near(q => q.Id == "V08" || q.Id == "C01", 500, 2400) : Bank(8, q => new Vector2(q.x, q.z).magnitude < 9000); break;
                            case "River": p = Bank(2, q => true); break; case "Marsh": p = Bank(30, q => q.y < 260); break; case "Estuary and shelf": p = Bank(4, q => (q - south).magnitude < 16000); break;
                            case "Upland": p = Near(q => map.Ground(q.At) > 420, 700, 4200); steep = .6f; break; case "Woodland": p = Near(q => map.Ground(q.At) > 200, 600, 3200); steep = .45f; break;
                            case "Farmland": p = Near(q => q.Kind == "farm" || q.Kind == "hamlet", 300, 1200); break; case "Built ground": p = Near(q => q.Kind == "town" || q.Kind == "village" || q.Kind == "city", 260, 900); break; case "Burial grounds": p = Near(q => q.Kind == "village" || q.Kind == "town", 350, 1300); break;
                            default: p = new Vector3(Rnd(-LandMap.Width / 2, LandMap.Width / 2), 0, Rnd(-LandMap.Height / 2, LandMap.Height / 2)); room = 2200; steep = .5f; break;
                        }
                        if (go > 300) steep += .25f; if (!Free(p, room) || Slope(p) > steep || used.Any(u => (u - new Vector2(p.x, p.z)).magnitude < 90)) continue; done = true; used.Add(new Vector2(p.x, p.z)); int pack = k.id == "M002" ? 3 : rank <= 1 && !k.unique ? 2 : 1;
                        for (int i = 0; i < pack; i++) { var o = Quaternion.Euler(0, i * 120, 0) * Vector3.forward * (i == 0 ? 0 : 6); lines.Add(k.id + "." + n + (char)('a' + i) + "," + k.id + "," + F(p.x + o.x) + "," + F(p.z + o.z)); }
                    }
                    if (!done) missed++;
                }
            }
            File.WriteAllLines(Folder + "dens.csv", lines); return lines.Count - 1 + " creatures in " + used.Count + " places, " + missed + " without a home. " + Doors();
        }
        /// <summary>Notes where the entrance of every ruin stands in its scene.</summary>
        public static string Doors()
        {
            var all = new SortedDictionary<string, string>(System.StringComparer.Ordinal); foreach (var guid in AssetDatabase.FindAssets("Wild_ t:Scene", new[] { "Assets/Aldermere/Land/Settlements" }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid); var scene = UnityEngine.SceneManagement.SceneManager.GetSceneByPath(path); bool shut = !scene.isLoaded; if (shut) scene = UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path, UnityEditor.SceneManagement.OpenSceneMode.Additive);
                foreach (var g in scene.GetRootGameObjects()) foreach (var w in g.GetComponentsInChildren<SealedWay>(true)) all[w.id] = w.id + "," + F(w.transform.position.x) + "," + F(w.transform.position.z) + "," + F(w.transform.eulerAngles.y); if (shut) UnityEditor.SceneManagement.EditorSceneManager.CloseScene(scene, true);
            }
            File.WriteAllLines(Folder + "entrances.csv", new[] { "id,east,north,turn" }.Concat(all.Values)); return all.Count + " ruin doors.";
        }
    }
}
