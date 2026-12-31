using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>One building of the town. Those the twelve residents use are open inside, and their lock lives in the rules.</summary>
    public sealed class TownBuilding : MonoBehaviour
    {
        [Tooltip("Matches the first column of buildings.csv.")] public string site;
        [Tooltip("The rules' own name for this place, for example forge. Empty when nobody can go inside.")] public string place = "";
        [Tooltip("Half the inside size, in metres. The front door faces the blue arrow.")] public Vector2 half; public float floor = 0.2f;
        public Transform[] doors = new Transform[0]; public float[] swing = new float[0]; public GameObject bar;
        float open;
        public bool Enterable => half.x > 0;
        public float FloorY => transform.position.y + floor;
        public Vector3 Doorway(float ahead) => transform.TransformPoint(new Vector3(0, floor, half.y + ahead));
        public bool Holds(Vector3 at) { var d = transform.InverseTransformPoint(at); return Enterable && Mathf.Abs(d.x) < half.x && Mathf.Abs(d.z) < half.y - 0.05f && Mathf.Abs(d.y) < 5; }
        public void Show(Place truth, bool somebody, bool leaving)
        {
            float want = somebody && (!truth.Locked || leaving) ? 1 : truth.Forced ? 0.2f : 0; open = Mathf.MoveTowards(open, want, Time.deltaTime * 3.2f);
            for (int i = 0; i < doors.Length; i++) doors[i].localRotation = Quaternion.Euler(0, open * swing[i], 0);
            if (bar != null && bar.activeSelf != truth.Locked) bar.SetActive(truth.Locked);
        }
    }
}
