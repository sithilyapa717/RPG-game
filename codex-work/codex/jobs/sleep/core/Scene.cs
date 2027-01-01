// Just enough of Unity's scene for the furniture, the city models and the people to run outside it. Same conventions as UnityStub.cs.
using System; using System.Collections.Generic; using System.Linq;
namespace UnityEngine.Rendering { public enum ShadowCastingMode { On, Off } }
namespace UnityEngine
{
    public static partial class Mathf
    {
        public static float MoveTowards(float a, float b, float d) => MathF.Abs(b - a) <= d ? b : a + MathF.Sign(b - a) * d;
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = t * t * (3 - 2 * t); return a + (b - a) * t; }
        public static float PingPong(float t, float l) { t = t - MathF.Floor(t / (l * 2)) * l * 2; return l - MathF.Abs(t - l); }
        public static float PerlinNoise(float x, float y) => .5f + .5f * MathF.Sin(x * 1.7f + y * 2.3f) * MathF.Cos(y * 1.1f - x * .6f);
        public static float Exp(float a) => MathF.Exp(a);
    }
    [AttributeUsage(AttributeTargets.All)] public class TooltipAttribute : Attribute { public TooltipAttribute(string s) { } }
    public class Object { public string name = ""; public static void Destroy(Object o) { } public static implicit operator bool(Object o) => o != null; }
    public class Material : Object { }
    public struct Bounds { public Vector3 min, max; public Bounds(Vector3 c, Vector3 size) { min = c - size / 2; max = c + size / 2; } public void Encapsulate(Vector3 p) { min = Vector3.Min(min, p); max = Vector3.Max(max, p); } public void Expand(float by) { min -= Vector3.one * (by / 2); max += Vector3.one * (by / 2); } }
    public static class Resources { public static T Load<T>(string name) where T : class => null; }
    public class Component : Object { public GameObject gameObject; public Transform transform => gameObject.transform; public T GetComponent<T>() where T : class => gameObject.GetComponent<T>(); public T[] GetComponentsInChildren<T>(bool all = false) where T : class => gameObject.GetComponentsInChildren<T>(all); }
    public class MonoBehaviour : Component { public bool enabled = true; }
    public class Transform : Component
    {
        public Transform parent; public readonly List<Transform> kids = new List<Transform>(); public Vector3 localPosition, localScale = Vector3.one; public Quaternion localRotation = Quaternion.identity;
        public Transform GetChild(int i) => kids[i]; public int childCount => kids.Count; public Transform Find(string n) => kids.Find(k => k.gameObject.name == n);
        public void SetParent(Transform p, bool stay = true) { parent?.kids.Remove(this); parent = p; p?.kids.Add(this); }
        public Vector3 TransformPoint(Vector3 v) { v = localPosition + localRotation * Vector3.Scale(localScale, v); return parent == null ? v : parent.TransformPoint(v); }
        public Vector3 InverseTransformPoint(Vector3 v) { if (parent != null) v = parent.InverseTransformPoint(v); v = Quaternion.Inverse(localRotation) * (v - localPosition); return new Vector3(v.x / localScale.x, v.y / localScale.y, v.z / localScale.z); }
        public Vector3 position { get => TransformPoint(Vector3.zero); set => localPosition = parent == null ? value : parent.InverseTransformPoint(value); }
        public Quaternion rotation { get => parent == null ? localRotation : parent.rotation * localRotation; set => localRotation = parent == null ? value : Quaternion.Inverse(parent.rotation) * value; }
    }
    public class MeshFilter : Component { public Mesh sharedMesh; }
    public class Renderer : Component { public bool enabled = true; }
    public class MeshRenderer : Renderer { public Material sharedMaterial; public Material[] sharedMaterials; public Rendering.ShadowCastingMode shadowCastingMode; }
    public class BoxCollider : Component { public Vector3 center, size; }
    public class LODGroup : Component { }
    public class GameObject : Object
    {
        readonly List<Component> parts = new List<Component>(); public new Transform transform; public int layer; public bool activeSelf = true;
        public GameObject(string n = "", params Type[] with) { name = n; transform = new Transform { gameObject = this }; parts.Add(transform); foreach (var t in with) { var c = (Component)Activator.CreateInstance(t); c.gameObject = this; parts.Add(c); } }
        public T AddComponent<T>() where T : Component, new() { var c = new T { gameObject = this }; parts.Add(c); return c; }
        public T GetComponent<T>() where T : class => parts.OfType<T>().FirstOrDefault(); public T[] GetComponents<T>() where T : class => parts.OfType<T>().ToArray();
        public T[] GetComponentsInChildren<T>(bool all = false) where T : class => parts.OfType<T>().Concat(transform.kids.SelectMany(k => k.gameObject.GetComponentsInChildren<T>(all))).ToArray();
        public void SetActive(bool on) => activeSelf = on;
    }
}
namespace Aldermere.Land
{
    public class EstateArt : UnityEngine.Object { public static EstateArt Get; public UnityEngine.Material paint, glass, clear; }
    public static class NightGlass { public static int Kind(int i) => 0; }
    public class HouseSkin : UnityEngine.MonoBehaviour { public void Set(Aldermere.Town.TownPlan.Site s, string m, int n, float side) { } }
}
