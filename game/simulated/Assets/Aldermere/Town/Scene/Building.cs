using UnityEngine;

namespace Aldermere.Town.Scene
{
    /// The visible side of a place. Its lock lives in the rules.
    public sealed class Building : MonoBehaviour
    {
        public string place;
        public Vector2 half = new Vector2(4.2f, 3.5f); // inside, measured from the centre
        public Transform hinge;
        public GameObject bar, roof, lamp;
        float open;
        public float Front => transform.position.z > 0 ? -1 : 1; // every door faces its road
        public Vector3 Doorway => transform.position + new Vector3(0, 0, Front * half.y);
        public bool Holds(Vector3 p) { var d = p - transform.position; return Mathf.Abs(d.x) < half.x && Mathf.Abs(d.z) < half.y - 0.05f; }
        public void Show(Place truth, bool somebodyAtDoor, bool night)
        {
            open = Mathf.MoveTowards(open, somebodyAtDoor && !truth.Locked ? 1 : 0, Time.deltaTime * 4);
            if (hinge != null) hinge.localRotation = Quaternion.Euler(0, open * -100, truth.Forced ? 7 : 0);
            if (bar != null) bar.SetActive(truth.Locked);
            if (lamp != null) lamp.SetActive(night);
        }
    }
}
