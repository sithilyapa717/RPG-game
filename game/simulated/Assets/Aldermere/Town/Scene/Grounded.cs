using UnityEngine;

namespace Aldermere.Town.Scene
{
    /// Remembers how a town object rests on the land. After sculpting, use Aldermere > Town > Set the town on the ground again.
    public sealed class Grounded : MonoBehaviour
    {
        [Tooltip("Half its size on the ground, in metres.")] public Vector2 half = Vector2.one;
        public float lift;
    }
}
