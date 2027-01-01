using System.Collections.Generic;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>The raised floors of one building: halls, terraces, courtyards and ramps people walk on. The heights come from the model itself.</summary>
    [ExecuteAlways]
    public sealed class Floors : MonoBehaviour
    {
        /// <summary>One level piece or one ramp. Back is its height at the far end (-z), front at the near end (+z).</summary>
        [System.Serializable] public struct Piece { public float x, z, halfX, halfZ, back, front; }
        public Piece[] pieces = new Piece[0]; [Tooltip("Half width and half depth of the whole building.")] public Vector2 half;
        static readonly List<Floors> all = new List<Floors>(); static readonly Dictionary<long, List<Floors>> grid = new Dictionary<long, List<Floors>>(); static bool stale = true;
        void OnEnable() { all.Add(this); stale = true; } void OnDisable() { all.Remove(this); stale = true; }
        /// <summary>Call after a building has been moved by hand.</summary>
        public static void Moved() => stale = true;
        const float Cell = 32; static long Key(float e, float n) => ((long)Mathf.FloorToInt(e / Cell) << 32) ^ (uint)Mathf.FloorToInt(n / Cell);
        static Vector3 Origin => LandWorld.Current != null ? LandWorld.Current.Origin : Vector3.zero;
        static void Sort()
        {
            stale = false; grid.Clear(); var o = Origin; foreach (var f in all)
            {
                var at = f.transform.position + o; float r = f.half.magnitude + 1; for (float e = at.x - r; e < at.x + r + Cell; e += Cell) for (float n = at.z - r; n < at.z + r + Cell; n += Cell) { long k = Key(e, n); if (!grid.TryGetValue(k, out var list)) grid[k] = list = new List<Floors>(); if (!list.Contains(f)) list.Add(f); }
            }
        }
        /// <summary>Height of the floor at a spot measured from the middle of the building, or 0 for the bare ground.</summary>
        public float Height(float x, float z)
        {
            float h = 0; foreach (var p in pieces) if (Mathf.Abs(x - p.x) <= p.halfX && Mathf.Abs(z - p.z) <= p.halfZ) h = Mathf.Max(h, p.back + (p.front - p.back) * (z - p.z + p.halfZ) / (2 * p.halfZ)); return h;
        }
        /// <summary>The floor under this point, or the ground where there is none.</summary>
        public static float Under(Vector3 at, float ground)
        {
            if (all.Count == 0) return ground; if (stale) Sort(); var o = Origin; if (!grid.TryGetValue(Key(at.x + o.x, at.z + o.z), out var list)) return ground;
            foreach (var f in list)
            {
                if (f == null) continue; var d = f.transform.InverseTransformPoint(at); if (Mathf.Abs(d.x) > f.half.x + 1.7f || Mathf.Abs(d.z) > f.half.y + 1.7f) continue; float h = f.Height(d.x, d.z); if (h > 0) ground = Mathf.Max(ground, f.transform.position.y + h);
            }
            return ground;
        }
    }
}
