using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Scene;
using UnityEngine;

namespace Aldermere.Land
{
    // Freight carts on the country roads, and the small record you can open for anybody near you.
    public sealed class EstateView : MonoBehaviour
    {
        public Carriage carriage;
        sealed class Cart { public Transform Body; public Vector3 At; public float Yaw; public bool Seen, Fresh = true; }
        readonly Dictionary<Convoy, Cart> carts = new Dictionary<Convoy, Cart>(); readonly List<Convoy> gone = new List<Convoy>();
        LivingTown.Figure nearest; string inspected; LandSession inspecting;

        void Update()
        {
            var key = UnityEngine.InputSystem.Keyboard.current; if (key == null || !carriage || carriage.Road != null) return;
            if (inspecting != carriage.time.Session) { inspected = null; inspecting = carriage.time.Session; }
            if (key.iKey.wasPressedThisFrame) inspected = inspected == null ? nearest?.Id : null;
        }
        void OnDestroy() { foreach (var c in carts.Values) if (c.Body) Destroy(c.Body.gameObject); }

        // Where the cart is along its whole journey, in true metres.
        Vector3 On(Convoy c, float extra, LandSession session)
        {
            var map = carriage.world.Map; float length = 0; foreach (var key in c.Legs) length += map.Roads[key].Length;
            float offset = Mathf.Clamp(length * c.Progress(session.Town.Now, session.Second) + extra, 0, length); string current = c.From;
            foreach (var key in c.Legs)
            {
                var path = map.Roads[key]; bool reverse = current != key; if (offset <= path.Length) return LandMap.On(path, reverse ? path.Length - offset : offset);
                offset -= path.Length; current = reverse ? key : path.To;
            }
            return map.Places[c.To].At;
        }
        void LateUpdate()
        {
            if (!carriage || carriage.time.Session == null || carriage.world.Map == null || EstateArt.Get == null) return; var world = carriage.world; var session = carriage.time.Session; var eye = world.True(Camera.main != null ? Camera.main.transform.position : carriage.walker.At);
            foreach (var c in carts.Values) c.Seen = false;
            foreach (var c in session.Carts)
            {
                if (session.Town.EstateRegion.Residents[c.Driver].Death != 0) continue; var at = On(c, 0, session); float dx = at.x - eye.x, dz = at.z - eye.z; if (dx * dx + dz * dz > 520 * 520) continue;
                if (!carts.TryGetValue(c, out var cart)) carts[c] = cart = new Cart { Body = Build() }; cart.Seen = true; var ahead = On(c, c.Returning ? -3 : 3, session); var way = ahead - at; way.y = 0; if (way.sqrMagnitude > .01f) { float want = Quaternion.LookRotation(way).eulerAngles.y; cart.Yaw = cart.Fresh ? want : Mathf.MoveTowardsAngle(cart.Yaw, want, 60 * Time.deltaTime * Mathf.Max(1, carriage.time.speedUp)); }
                var turn = Quaternion.Euler(0, cart.Yaw, 0); var p = at - world.Origin + turn * Vector3.right * .9f; Vector3 front = p + turn * Vector3.forward * 1.6f, back = p - turn * Vector3.forward * 1.6f; front.y = world.Footing(front); back.y = world.Footing(back); p.y = (front.y + back.y) / 2 + .08f;
                cart.Body.SetPositionAndRotation(p, Quaternion.LookRotation(front - back)); cart.Fresh = false;
            }
            gone.Clear(); foreach (var c in carts) if (!c.Value.Seen) gone.Add(c.Key); foreach (var c in gone) { if (carts[c].Body) Destroy(carts[c].Body.gameObject); carts.Remove(c); }
            Look();
        }
        Transform Build()
        {
            var art = EstateArt.Get; var t = new GameObject("Freight cart").transform; t.SetParent(transform, false); var model = art.Find("HorseCart"); if (model != null) Instantiate(model, t);
            if (art.folk.Length > 0) { var man = Instantiate(art.folk[carts.Count % art.folk.Length], t); man.transform.localPosition = new Vector3(0, .95f, -.35f); man.transform.localRotation = Quaternion.identity; var rig = man.GetComponent<PersonRig>(); rig.Take(Hold.Nothing); rig.Pose(Act.Idle, 0, false, true, 0); }
            return t;
        }
        void Look()
        {
            nearest = null; var town = LivingTown.Current; var cam = Camera.main; if (town == null || cam == null || !town.Near) return; float best = float.MaxValue;
            foreach (var f in town.Figures)
            {
                if (f.Hidden || f.Rig == null || f.Distance > 15) continue; var s = cam.WorldToViewportPoint(f.At + Vector3.up); if (s.z <= 0 || s.x < .02f || s.x > .98f || s.y < 0 || s.y > 1) continue;
                float score = Mathf.Abs(s.x - .5f) + Mathf.Abs(s.y - .5f) * .3f + f.Distance * .02f; if (score < best) { best = score; nearest = f; }
            }
        }
        void OnGUI()
        {
            if (!carriage || carriage.Road != null || carriage.time.Session == null || inspected == null) return;
            var town = carriage.time.Session.Town; var r = town.EstateRegion; float width = Mathf.Min(344, Screen.width - 18); GUI.Box(new Rect(Screen.width - width - 9, 9, width, 250), "Resident     I to close"); GUILayout.BeginArea(new Rect(Screen.width - width + 3, 36, width - 24, 216));
            if (r.Residents.TryGetValue(inspected, out var c))
            {
                GUILayout.Label($"{c.Name}    {c.Age}    {c.Job}"); GUILayout.Label($"Health {c.Health}    Hunger {c.Hunger}    Food {c.Food}"); GUILayout.Label($"Copper {c.Coins}    Savings {c.Savings}    Debt {c.Debt}"); GUILayout.Label($"Household {c.Home}    {r.Homes[c.Home].FindAll(p => p.Death == 0).Count} living");
                var house = r.HouseOf(c.Home); if (house != null && house.Style != null) GUILayout.Label($"{House.Kind(house.Style.Split('>')[0])}, {house.Condition}% sound{(house.Task.Length > 0 ? ", builders at work" : "")}");
                GUILayout.Label(c.Death != 0 ? "Died from " + c.Cause : c.Intention ?? c.Purpose ?? c.Job); for (int i = c.Diary.Count - 1; i >= Mathf.Max(0, c.Diary.Count - 3); i--) GUILayout.Label(c.Diary[i]);
            }
            else if (town.ById.TryGetValue(inspected, out var p)) { GUILayout.Label(p.Name + "    " + p.Household); GUILayout.Label(town.Lives[p.Id].Activity ?? p.At); GUILayout.Label($"Health {town.Lives[p.Id].Health}    Fullness {p.Full}    Rest {p.Rest}"); }
            else { var child = town.Children.Find(k => k.Id == inspected); if (child != null) GUILayout.Label($"{child.Name}    {child.Age}    {child.Activity}    Health {child.Health}"); }
            GUILayout.EndArea();
        }
    }
}
