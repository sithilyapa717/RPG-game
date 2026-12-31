using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>A place in the world you can do something at: the guild board, the vents, the old gauge. Move it anywhere, the story follows it.</summary>
    public sealed class StorySpot : MonoBehaviour
    {
        [Tooltip("What happens here. The names are listed in Adventure.cs.")] public string id; public string label = ""; public float reach = 2.6f;
        [Tooltip("A person who stands here. Leave empty for a thing.")] public PersonRig person;
        void OnEnable() { All.Add(this); if (person != null) person.Take(Hold.Nothing); } void OnDisable() => All.Remove(this);
        void Update() { if (person == null) return; if (id == "clinic") { bool here = Adventure.Current != null && Adventure.Current.Session != null && Adventure.Current.Session.River.Safe; if (person.gameObject.activeSelf != here) person.gameObject.SetActive(here); if (!here) return; } person.Pose(Town.Act.Talk, 0, false, false, Time.deltaTime); }
        public static readonly System.Collections.Generic.List<StorySpot> All = new System.Collections.Generic.List<StorySpot>();
#if UNITY_EDITOR
        [UnityEditor.InitializeOnEnterPlayMode] static void Fresh() => All.Clear();
        void OnDrawGizmosSelected() { Gizmos.color = Color.yellow; Gizmos.DrawWireSphere(transform.position, reach); }
#endif
    }
}
