using System.Collections.Generic;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// One place outside Aldermere: its buildings, fields and landmarks. It is an ordinary scene in Land/Settlements that loads when you come near, so you can open it and move, replace or delete anything.
    /// Houses that families build, extend or pull down while playing are shown on top of what the scene holds.
    /// </summary>
    public sealed class Settlement : MonoBehaviour
    {
        public string area; public Vector3[] lamps = new Vector3[0];
        public static readonly Dictionary<string, Settlement> Open = new Dictionary<string, Settlement>(); public static int Changes { get; private set; }
        public readonly Dictionary<string, TownBuilding> Sites = new Dictionary<string, TownBuilding>();
        void OnEnable() { Sites.Clear(); foreach (var b in GetComponentsInChildren<TownBuilding>(true)) Sites[b.site] = b; Open[area] = this; Changes++; }
        void OnDisable() { if (Open.TryGetValue(area, out var s) && s == this) { Open.Remove(area); Changes++; } }

        // ---------- what the builders have done ----------
        internal Dictionary<string, (string look, GameObject model)> Built => shown; readonly Dictionary<string, (string look, GameObject model)> shown = new Dictionary<string, (string, GameObject)>(); int version = -1; Region seen;
        void Update()
        {
            var s = LandWorld.Current != null && LandWorld.Current.time != null ? LandWorld.Current.time.Session : null; if (s == null || !EstatePlans.Ready) return; var r = s.Town.EstateRegion; if (r == seen && r.HousingVersion == version) return; seen = r; version = r.HousingVersion;
            Dress(area, Sites, shown, r);
        }
        // Every house shows as many storeys as it really has, also from far away.
        static void Tall(GameObject g, House h, TownPlan plan)
        {
            TownPlan.Site site = null; if (plan == null || !plan.Sites.TryGetValue(h.Site, out site)) return;
            if (g == null) return; if (!HouseMaker.Known(g.name) && g.GetComponent<MeshFilter>() == null) { foreach (Transform t in g.transform) if (HouseMaker.Known(t.name)) { HouseMaker.Cloak(t.gameObject, site, h.Style, h.Storeys, Routine.StairSide(h.Site)); return; } return; }
            HouseMaker.Cloak(g, site, h.Style, h.Storeys, Routine.StairSide(h.Site));
        }
        public static string Look(House h) => h.Stage == 5 ? (h.Task == "Clear" ? h.Style.Substring(0, h.Style.IndexOf('>')) : h.Style) + (h.Scaffold ? "+" : "") : h.Stage == 4 ? "ShellHouse" : h.Stage == 3 ? "FrameHouse" : h.Stage == 2 ? "Footings" : h.Stage == 1 ? "Rubble" : "Lot";
        /// <summary>Makes every plot of one place look the way the rules say it does now.</summary>
        public static void Dress(string area, Dictionary<string, TownBuilding> sites, Dictionary<string, (string look, GameObject model)> shown, Region r)
        {
            var art = EstateArt.Get; if (art == null) return; var plan = area == LandSession.City ? LivingTown.Current?.CityPlan : EstatePlans.Get(area); if (plan != null) EstatePlans.Remember(plan);
            foreach (var h in r.Street(area))
            {
                if (!sites.TryGetValue(h.Site, out var b) || b == null) continue; string was = EstatePlans.Original(area, h.Site), look = Look(h); string now = shown.TryGetValue(h.Site, out var x) ? x.look : was; var town = LivingTown.Current; bool inside = town != null && town.IsOpen(area, h.Site); if (look == now) { if (!inside && h.Stage == 5) Tall(b.gameObject.activeSelf ? b.gameObject : x.model, h, plan); continue; } if (inside) town.Shut(h.Site);
                if (x.model != null) Destroy(x.model); shown.Remove(h.Site); string style = look.TrimEnd('+'); bool same = style == was; if (b.gameObject.activeSelf != same) b.gameObject.SetActive(same); if (same && h.Stage == 5) Tall(b.gameObject, h, plan); if (look == was) continue;
                var holder = new GameObject(h.Site + " " + look); holder.transform.SetParent(b.transform.parent, false); holder.transform.SetPositionAndRotation(b.transform.position, b.transform.rotation);
                bool stage = h.Stage != 5; if (!same) { var made = art.Find(style); if (made != null) { var g = Instantiate(made, holder.transform); g.name = style; if (!stage) Tall(g, h, plan); if (stage && style != "Lot") g.transform.localScale = new Vector3(h.Hx / 3.3f, 1, h.Hz / 3.3f); } }
                if (h.Scaffold || h.Stage == 4) { var made = art.Find("Scaffold"); if (made != null) { var g = Instantiate(made, holder.transform); g.transform.localPosition = new Vector3(0, 0, h.Hz + .15f); g.transform.localScale = new Vector3(h.Hx / 3.4f, 1, 1); } }
                shown[h.Site] = (look, holder);
            }
        }
    }
}
