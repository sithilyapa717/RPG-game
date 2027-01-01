using System.Collections.Generic;
using System.Threading.Tasks;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>The models that can appear while playing: every style of house, houses being built, carts and animals. Swap a prefab here and it changes everywhere.</summary>
    public sealed class EstateArt : ScriptableObject
    {
        public GameObject[] models = new GameObject[0]; public GameObject[] folk = new GameObject[0]; public Material paint, street, glass, clear; public Mesh[] life = new Mesh[0];
        Dictionary<string, GameObject> byName; static EstateArt art;
        public static EstateArt Get => art != null ? art : art = Resources.Load<EstateArt>("EstateArt");
        public GameObject Find(string name)
        {
            if (byName == null) { byName = new Dictionary<string, GameObject>(); foreach (var m in models) if (m != null) byName[m.name] = m; }
            return byName.TryGetValue(name, out var g) ? g : null;
        }
    }

    /// <summary>The plans of all the settlements, read once in the background.</summary>
    public static class EstatePlans
    {
        static Task<Dictionary<string, TownPlan>> reading; static readonly Dictionary<string, Dictionary<string, string>> first = new Dictionary<string, Dictionary<string, string>>(); static readonly Dictionary<string, Task> measuring = new Dictionary<string, Task>();
        public static void Begin()
        {
            if (reading != null) return; string root = Application.streamingAssetsPath; reading = Task.Run(() =>
            {
                string estate = System.IO.Path.Combine(root, "Estate"); if (!System.IO.File.Exists(System.IO.Path.Combine(estate, "areas.csv"))) return new Dictionary<string, TownPlan>();
                return TownPlan.LoadEstate(estate);
            });
        }
        public static void Forget() { reading = null; first.Clear(); measuring.Clear(); }
        public static bool Ready { get { Begin(); return reading.IsCompleted; } }
        public static IEnumerable<TownPlan> All { get { Begin(); return reading.Result.Values; } }
        /// <summary>True once every settlement can be walked through, wherever you are.</summary>
        public static bool Everywhere { get { if (!Ready) return false; bool all = true; foreach (var id in reading.Result.Keys) all &= Walkable(id); return all; } }
        public static TownPlan Get(string area) { Begin(); return reading.Result.TryGetValue(area, out var p) ? p : null; }
        /// <summary>Works out the shortest ways through a settlement without holding up the picture. True when done.</summary>
        public static bool Walkable(string area)
        {
            if (!Ready) return false; var p = Get(area); if (p == null) return false; if (!measuring.TryGetValue(area, out var t)) { Remember(p); measuring[area] = t = p.Measured ? Task.CompletedTask : Task.Run(p.Measure); } return t.IsCompleted;
        }
        /// <summary>Notes which model each house had in the plan, before anybody rebuilds.</summary>
        public static void Remember(TownPlan p) { if (first.ContainsKey(p.Area)) return; var d = first[p.Area] = new Dictionary<string, string>(); foreach (var s in p.Sites.Values) d[s.Id] = s.Role == "lot" ? "Lot" : s.Model; }
        public static string Original(string area, string site) => first.TryGetValue(area, out var d) && d.TryGetValue(site, out var m) ? m : null;
#if UNITY_EDITOR
        [UnityEditor.InitializeOnEnterPlayMode] static void Fresh() => Forget();
#endif
    }
}
