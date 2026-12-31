using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>Animals that drift about their pasture while you are near.</summary>
    public sealed class Herd : MonoBehaviour
    {
        public Vector2 half = new Vector2(12, 9); public Transform[] animals = new Transform[0]; Vector3[] goal; float[] wait; float check; bool near;
        void Start() { goal = new Vector3[animals.Length]; wait = new float[animals.Length]; for (int i = 0; i < animals.Length; i++) { if (animals[i] != null) goal[i] = animals[i].localPosition; wait[i] = 2 + i * 3.7f % 11; } }
        void Update()
        {
            check -= Time.deltaTime; var cam = Camera.main; if (check <= 0) { check = .5f; near = cam != null && (cam.transform.position - transform.position).sqrMagnitude < 170 * 170; } var world = LandWorld.Current; if (!near || world == null || world.time == null || !world.time.running) return;
            for (int i = 0; i < animals.Length; i++)
            {
                var t = animals[i]; if (t == null) continue; if (wait[i] > 0) { wait[i] -= Time.deltaTime; if (wait[i] <= 0) goal[i] = new Vector3(Random.Range(-half.x, half.x) * .8f, 0, Random.Range(-half.y, half.y) * .75f); continue; }
                var p = t.localPosition; var to = goal[i] - p; to.y = 0; if (to.magnitude < .3f) { wait[i] = Random.Range(5, 22); continue; }
                t.localRotation = Quaternion.RotateTowards(t.localRotation, Quaternion.LookRotation(to), 70 * Time.deltaTime); var at = t.position + t.forward * (.55f * Time.deltaTime); at.y = world.Ground(at); t.position = at;
            }
        }
    }
}
