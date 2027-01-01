using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// The outside of one house. Every house has its own carpenter's choices, worked out from its plot, so no street repeats itself.
    /// Close by it wears its full front, further off a plain one of the same shape. Works in the Scene view as well as in Play.
    /// </summary>
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class HouseSkin : MonoBehaviour
    {
        [Tooltip("The kind of house, for example RowB3: kind B in the colours of district 3.")] public string style = ""; public int storeys = 2;
        [Tooltip("Left and right side: true where no neighbour touches the house.")] public bool leftFree = true, rightFree = true; public float doorX; public float side = 1; public int seed;
        const float Near = 95, Away = 118, Forget = 230;
        static readonly List<HouseSkin> all = new List<HouseSkin>(); static int turn;
        Mesh near, far; string worn = ""; bool close; MeshFilter shape; MeshRenderer skin; Material pane;

        public Fronts.Spec Spec(bool open) { var size = House.Sizes[House.Kind(style)]; return new Fronts.Spec { Kind = HouseMaker.Letter(style), District = HouseMaker.District(style), Hx = size[0] / 100f, Hz = size[1] / 100f, DoorX = doorX, Side = side, Storeys = storeys, Seed = seed, Open = open, LeftEnd = leftFree, RightEnd = rightFree }; }
        void OnEnable() { all.Add(this); shape = GetComponent<MeshFilter>(); skin = GetComponent<MeshRenderer>(); worn = ""; }
        void OnDisable() { all.Remove(this); Drop(ref near); Drop(ref far); worn = ""; }
        static void Drop(ref Mesh m) { if (m != null) { if (Application.isPlaying) Destroy(m); else DestroyImmediate(m); } m = null; }
        /// <summary>Takes over what the rules say about this house now.</summary>
        public void Set(TownPlan.Site site, string model, int floors, float stairs)
        {
            style = model; storeys = Mathf.Clamp(floors, 1, 5); side = stairs; seed = HouseMaker.Seed(site.Id); doorX = House.DoorAt(model, site.Id); leftFree = (site.Ends & 1) != 0; rightFree = (site.Ends & 2) != 0; if (isActiveAndEnabled) Fit();
        }
        string Now => style + storeys + side + doorX + seed + leftFree + rightFree;
        // A new shape is worn at once, so that nothing is ever missing from the street.
        void Fit()
        {
            if (shape == null || skin == null || !HouseMaker.Known(style) || worn == Now) return; worn = Now; Drop(ref near); Drop(ref far); far = Make(false); if (close) near = Make(true); Wear();
        }
        Mesh Make(bool full) { var k = new Kit(); bool was = Kit.Plain; Kit.Plain = !full; try { Fronts.Draw(k, Spec(false)); } finally { Kit.Plain = was; } var m = k.Bake((full ? "House " : "Far house ") + style); m.hideFlags = HideFlags.HideAndDontSave; if (Application.isPlaying) m.UploadMeshData(true); return m; }
        void Wear()
        {
            var m = close && near != null ? near : far; if (m == null) return; shape.sharedMesh = m; var art = EstateArt.Get; if (art == null || art.paint == null) return; if (pane == null) pane = NightGlass.For(seed + (int)(doorX * 20));
            skin.sharedMaterials = m.subMeshCount > 1 ? new[] { art.paint, pane } : new[] { art.paint };
        }
        /// <summary>Dresses houses near the eye and undresses those far from it, a few in every frame.</summary>
        public static void Step(Vector3 eye, float milliseconds)
        {
            if (all.Count == 0) return; float start = Time.realtimeSinceStartup; HouseSkin best = null; float nearest = Near * Near; int part = Application.isPlaying ? 3 : 1; turn = (turn + 1) % part;
            for (int round = 0; round < 40; round++)
            {
                best = null; nearest = Near * Near; for (int i = round == 0 ? turn : 0; i < all.Count; i += round == 0 ? part : 1)
                {
                    var h = all[i]; if (h.worn.Length == 0) { h.Fit(); if ((Time.realtimeSinceStartup - start) * 1000 > milliseconds * 4) return; } float d = (h.transform.position - eye).sqrMagnitude;
                    if (h.close && d > Away * Away) { h.close = false; h.Wear(); } if (h.near != null && d > Forget * Forget) Drop(ref h.near); if (h.close && h.near != null || d >= nearest) continue; if (h.near != null) { h.close = true; h.Wear(); continue; } nearest = d; best = h;
                }
                if (best == null) return; best.close = true; best.near = best.Make(true); best.Wear(); if ((Time.realtimeSinceStartup - start) * 1000 > milliseconds) return;
            }
        }
    }

    /// <summary>The lit windows of the town. Some households blow out the candle early, some sit up late.</summary>
    public static class NightGlass
    {
        static Material[] kinds, clears; static Material from; static readonly float[] level = new float[3]; static readonly int shine = Shader.PropertyToID("_EmissionMap");
        static void Ready() { var art = EstateArt.Get; if (art == null || art.glass == null || kinds != null && kinds[0] != null && from == art.glass && kinds[0].GetTexture(shine) == from.GetTexture(shine)) return; from = art.glass; kinds = new Material[3]; for (int i = 0; i < 3; i++) { kinds[i] = new Material(from) { name = "Window glass " + i, hideFlags = HideFlags.HideAndDontSave }; kinds[i].EnableKeyword("_EMISSION"); } clears = new Material[3]; if (art.clear != null) for (int i = 0; i < 3; i++) clears[i] = new Material(art.clear) { name = "Clear glass " + i, hideFlags = HideFlags.HideAndDontSave }; Hour(12); }
        public static int Kind(int seed) => (int)((uint)(seed * 7919) % 5) switch { 0 => 0, 1 => 0, 2 => 1, 3 => 1, _ => 2 };
        public static Material For(int seed) { Ready(); return kinds == null ? null : kinds[Kind(seed)]; }
        /// <summary>The same glass for a house whose rooms you can look into.</summary>
        public static Material Clear(int kind) { Ready(); return clears == null ? null : clears[kind]; }
        /// <summary>How brightly the candles of such a household burn now, from 0 to 1.</summary>
        public static float Level(int kind) => level[kind];
        static readonly float[] lit = { 17.4f, 17.7f, 18.1f }, dark = { 21.2f, 22.4f, 24.2f }; static readonly int emission = Shader.PropertyToID("_EmissionColor");
        /// <summary>How bright windows are now: they are lit at dusk, go dark one household after the other, and early risers light them again before dawn.</summary>
        public static void Hour(float hour)
        {
            if (kinds == null || kinds[0] == null) return; for (int i = 0; i < 3; i++) { float h = hour < 5 ? hour + 24 : hour, evening = Mathf.Clamp01((h - lit[i]) / .7f) * (1 - Mathf.Clamp01((h - dark[i]) / .4f)), morning = i == 1 ? 0 : Mathf.Clamp01((hour - 5.1f - i * .2f) / .4f) * (1 - Mathf.Clamp01((hour - 6.6f) / .7f)); level[i] = Mathf.Max(evening, morning); var c = new Color(1, .93f, .8f) * Mathf.Lerp(.03f, 1.75f + i * .2f, level[i]); kinds[i].SetColor(emission, c); if (clears != null && clears[i] != null) clears[i].SetColor(emission, c); }
        }
    }
}
