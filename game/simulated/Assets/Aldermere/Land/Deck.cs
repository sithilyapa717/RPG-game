using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>A bridge people, carts and carriages can cross.</summary>
    [ExecuteAlways]
    public sealed class Deck : MonoBehaviour
    {
        public float length = 26, width = 5, rise = .5f; [Tooltip("Height of a flat deck such as a pier, with steps at both ends. Leave 0 for a bridge.")] public float flat; public static readonly List<Deck> All = new List<Deck>();
        void OnEnable() => All.Add(this); void OnDisable() => All.Remove(this);
        /// <summary>The bridge under this point, or the ground when there is none.</summary>
        public static float Under(Vector3 at, float ground)
        {
            foreach (var d in All)
            {
                var p = d.transform.InverseTransformPoint(at); if (Mathf.Abs(p.z) > d.length / 2 || Mathf.Abs(p.x) > d.width / 2) continue;
                float end = d.length / 2 - Mathf.Abs(p.z); p.x = 0; p.y = d.flat > 0 ? d.flat * Mathf.Clamp01(end / .9f + .15f) : .32f + d.rise * (1 - 4 * p.z * p.z / (d.length * d.length)); ground = Mathf.Max(ground, d.transform.TransformPoint(p).y);
            }
            return Floors.Under(at, ground);
        }
    }
}
