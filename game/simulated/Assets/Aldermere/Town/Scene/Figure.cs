using UnityEngine;

namespace Aldermere.Town.Scene
{
    /// Draws one resident. Position and activity come from the rules. Nothing here makes a decision.
    public sealed class Figure : MonoBehaviour
    {
        public string id;
        public Transform body, armL, armR, legL, legR;
        public GameObject held;
        public Person Person { get; set; }
        float stride, work;

        public void Show(Neighbourhood town, float minute, float speed)
        {
            var p = Person; bool away = p.At == "road" && !p.Travelling;
            if (body.gameObject.activeSelf == away) body.gameObject.SetActive(!away);
            if (away) return;
            Thing at = p.Station; bool lying = p.Asleep && at != null, sitting = !lying && at != null && at.Can.Contains("sit");
            Vector3 target = town.Spot(p, minute, out Vector3 look);
            Vector3 way = town.Around(transform.position, target); // through the doorway, never through the wall
            float reach = Mathf.Max(2.2f, World.MetresPerMinute * speed * 1.7f) * Time.deltaTime;
            Vector3 old = transform.position; bool far = (target - old).sqrMagnitude > 22 * 22;
            transform.position = far ? target : Vector3.MoveTowards(old, way, reach);
            Vector3 step = transform.position - old; step.y = 0; bool moving = !far && step.magnitude > 0.004f;
            Vector3 face = moving ? step : look - transform.position; face.y = 0;
            if (face.sqrMagnitude > 0.0004f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(face), Time.deltaTime * 12);

            bool there = (transform.position - target).sqrMagnitude < 0.04f; lying &= there; sitting &= there;
            stride = moving ? stride + Time.deltaTime * Mathf.Clamp(speed * 40, 7, 16) : 0; float swing = Mathf.Sin(stride) * 32;
            bool busy = there && p.Working && !p.Waiting; work = busy && speed > 0 ? work + Time.deltaTime * 7 : 0;
            float hit = busy ? at != null && at.Can.Contains("shape") ? -25 - 95 * Mathf.Abs(Mathf.Sin(work * 0.7f)) : -62 + 16 * Mathf.Sin(work) : 0;
            body.localPosition = lying ? new Vector3(0, 0.62f, -0.75f) : new Vector3(0, sitting ? -0.32f : Mathf.Abs(Mathf.Sin(stride)) * 0.05f, 0);
            body.localRotation = lying ? Quaternion.Euler(-90, 0, 0) : Quaternion.identity;
            legL.localRotation = Quaternion.Euler(sitting ? -82 : swing, 0, 0); legR.localRotation = Quaternion.Euler(sitting ? -82 : -swing, 0, 0);
            held.SetActive(p.Travelling && Carrying(p));
            armL.localRotation = Quaternion.Euler(held.activeSelf ? -70 : busy ? -50 : -swing, 0, 0); armR.localRotation = Quaternion.Euler(held.activeSelf ? -70 : busy ? hit : swing, 0, 0);
        }
        static bool Carrying(Person p)
        {
            if (p.Doing == null || p.Fetching) return false;
            switch (p.Doing.Verb) { case "deliver": case "unload": case "gift": case "offer": case "peddle": case "sell": case "barter": case "handover": case "giveback": case "putback": return true; default: return false; }
        }
    }
}
