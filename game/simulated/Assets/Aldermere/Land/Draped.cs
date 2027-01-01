using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>Something thin laid over the land. It follows the ground by itself, also after you sculpt, move or resize it, and nothing is stored in the scene.</summary>
    [ExecuteAlways]
    public abstract class Draped : MonoBehaviour
    {
        public Material paint; Mesh mesh; MeshFilter filter; bool exact; Vector3 at; Quaternion turned; Vector3 size; static int built = -1; float check;
        protected abstract void Shape(Kit k, LandWorld world);
        protected virtual bool Shadows => false;
        /// <summary>Lays it out again on the next free frame.</summary>
        public void Again() => at = new Vector3(float.NaN, 0, 0);
        protected virtual void OnEnable() => Again();
        protected virtual void OnDisable() { if (mesh != null) { if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh); } mesh = null; }
#if UNITY_EDITOR
        void OnValidate() => Again();
#endif
        protected virtual void Update()
        {
            var world = LandWorld.Current; if (world == null || world.Map == null || built == Time.frameCount && Application.isPlaying) return;
            bool fresh = mesh == null || float.IsNaN(at.x) || (world.True(transform.position) - at).sqrMagnitude > .001f || transform.rotation != turned || transform.lossyScale != size; if (!fresh) { check -= Time.unscaledDeltaTime; if (exact || check > 0) return; check = .5f; if (!world.Detailed(transform.position)) return; }
            built = Time.frameCount; exact = world.Detailed(transform.position); at = world.True(transform.position); turned = transform.rotation; size = transform.lossyScale;
            var k = new Kit(); Shape(k, world); if (mesh != null) { if (Application.isPlaying) Destroy(mesh); else DestroyImmediate(mesh); } mesh = k.Bake(name); mesh.hideFlags = HideFlags.HideAndDontSave;
            if (filter == null && !TryGetComponent(out filter)) filter = gameObject.AddComponent<MeshFilter>(); filter.sharedMesh = mesh; if (!TryGetComponent<MeshRenderer>(out var r)) r = gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial = paint; r.shadowCastingMode = Shadows ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; filter.hideFlags = r.hideFlags = HideFlags.DontSave;
        }
        /// <summary>A point on the ground, in this object's own coordinates.</summary>
        protected Vector3 On(LandWorld world, float x, float z, float lift) { var p = transform.TransformPoint(new Vector3(x, 0, z)); p.y = world.Ground(p) + lift; return transform.InverseTransformPoint(p); }
        protected static void Ribbon(Kit k, System.Func<float, float, float, Vector3> on, Vector2 a, Vector2 b, float width, int colour, float lift = .045f)
        {
            float l = (b - a).magnitude; if (l < .05f) return; int steps = Mathf.Max(1, Mathf.CeilToInt(l / 1.9f)), across = Mathf.Max(2, Mathf.CeilToInt(width / 1.6f)); var d = (b - a) / l;
            var last = new Vector3[across + 1]; var next = new Vector3[across + 1]; for (int i = 0; i <= steps; i++) { float t = l * i / steps; for (int j = 0; j <= across; j++) { float s = -width / 2 + width * j / across; next[j] = on(a.x + d.x * t + d.y * s, a.y + d.y * t - d.x * s, j == 0 || j == across ? .015f : lift); } if (i > 0) for (int j = 0; j < across; j++) k.Quad(last[j], next[j], next[j + 1], last[j + 1], colour); (last, next) = (next, last); }
        }
        protected static void Round(Kit k, System.Func<float, float, float, Vector3> on, Vector2 c, float r, int colour, float lift = .05f) { for (int i = 0; i < 12; i++) { float p = i * Mathf.PI / 6, q = (i + 1) * Mathf.PI / 6; k.Tri(on(c.x, c.y, lift), on(c.x + Mathf.Sin(p) * r, c.y + Mathf.Cos(p) * r, lift - .01f), on(c.x + Mathf.Sin(q) * r, c.y + Mathf.Cos(q) * r, lift - .01f), colour); } }
    }

    public enum Crop { Wheat, Rye, Barley, Greens, Hay, Fallow, Herbs, Orchard, Hops, Grass }

    /// <summary>One stretch of a country road.</summary>
    public sealed class DrapedRoad : Draped
    {
        public LandPath road; public float from, to;
        protected override void Shape(Kit k, LandWorld world)
        {
            var o = world.True(transform.position); Vector3 P(float x, float z, float lift) => On(world, x, z, lift); bool Wet(Vector2 p) { var t = new Vector3(p.x + o.x, 0, p.y + o.z); foreach (var d in Deck.All) { var q = d.transform.InverseTransformPoint(t - world.Origin); if (Mathf.Abs(q.z) < d.length / 2 - 1 && Mathf.Abs(q.x) < d.width) return true; } return false; }
            var last = Vector2.zero; bool any = false; for (float t = from; ; t = Mathf.Min(to, t + 9)) { var p = LandMap.On(road, t) - o; var q = new Vector2(p.x, p.z); if (any && !Wet((last + q) / 2)) { Ribbon(k, P, last, q, road.Width, Kit.Straw, .055f); Round(k, P, q, road.Width / 2, Kit.Straw, .06f); } last = q; any = true; if (t >= to) break; }
        }
    }

    /// <summary>Shows the country roads around you as beaten earth.</summary>
    public sealed class RoadRibbons : MonoBehaviour
    {
        const float Piece = 144, Near = 760, Gone = 1000; readonly Dictionary<(LandPath, int), DrapedRoad> shown = new Dictionary<(LandPath, int), DrapedRoad>(); float check;
        void Update()
        {
            check -= Time.unscaledDeltaTime; var world = LandWorld.Current; if (check > 0 || world == null || world.Map == null || Camera.main == null || EstateArt.Get == null) return; check = .12f; var eye = world.True(Camera.main.transform.position); int made = 0;
            foreach (var gone in new List<(LandPath, int)>(shown.Keys)) { var g = shown[gone]; var d = world.True(g.transform.position) - eye; d.y = 0; if (d.magnitude > Gone) { Destroy(g.gameObject); shown.Remove(gone); } }
            foreach (var p in world.Map.Paths)
            {
                if (p.River || eye.x < p.Box.xMin - Near || eye.x > p.Box.xMax + Near || eye.z < p.Box.yMin - Near || eye.z > p.Box.yMax + Near) continue;
                for (int i = 0; i * Piece < p.DrawnLength; i++)
                {
                    if (shown.ContainsKey((p, i))) continue; float a = i * Piece, b = Mathf.Min(p.DrawnLength, a + Piece); var m = LandMap.On(p, (a + b) / 2); var d = m - eye; d.y = 0; if (d.magnitude > Near || !world.Detailed(m - world.Origin)) continue;
                    var g = new GameObject("Road " + p.Id + " " + i); g.transform.SetParent(transform, false); m.y = 0; g.transform.position = m - world.Origin; var r = g.AddComponent<DrapedRoad>(); r.paint = EstateArt.Get.street; r.road = p; r.from = a; r.to = b; shown[(p, i)] = r; if (++made > 3) return;
                }
            }
        }
    }
}
