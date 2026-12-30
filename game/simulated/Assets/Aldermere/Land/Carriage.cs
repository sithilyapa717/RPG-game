using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>
    /// Ask a driver to take you somewhere. The carriage follows the real road for its whole length while the ride and the world clock both run faster.
    /// Nothing is skipped: every metre of road and every hour of the day still passes.
    /// </summary>
    public sealed class Carriage : MonoBehaviour
    {
        public LandWorld world; public DayCycle time; public FlyCamera walker;
        [Tooltip("A public carriage covers 6 km in an hour.")] public float kmPerHour = 6;
        [Tooltip("World seconds per real second while riding.")] public float rideRate = 60;
        [Tooltip("Used while the carriage waits for the night.")] public float nightRate = 600;
        public float hoursPerDay = 9, nightHours = 10, seatHeight = 2.6f;
        [Tooltip("Your own carriage model can go here later. It is moved along the road.")] public Transform model;

        public LandPath Road { get; private set; } public float Along { get; private set; }
        public LandPlace Bound { get; private set; } public bool Slow { get; set; }
        float driven, rest, yaw, pitch; bool menu, waiting; Vector2 scroll; LandPlace here; float look;

        void Update()
        {
            var k = Keyboard.current; if (world == null || world.Map == null || k == null) return;
            look -= Time.unscaledDeltaTime; if (look <= 0) { look = .3f; here = world.Map.PlaceAt(world.True(walker.transform.position), 1.4f); }
            if (k.tKey.wasPressedThisFrame && Road == null) time.Later(1);
            if (Road == null) { if (here == null) menu = false; else if (k.cKey.wasPressedThisFrame) menu = !menu; return; }
            if (k.cKey.wasPressedThisFrame) Slow = !Slow;
            if (k.xKey.wasPressedThisFrame) { GetOff(); return; }
            Ride(Time.deltaTime);
        }
        public bool Board(string from, string to)
        {
            var road = world.Map.Route(from, to); if (road == null) return false;
            Road = road; Along = driven = rest = yaw = 0; pitch = 4; Bound = world.Map.Places[to]; Slow = menu = false; walker.enabled = false; world.Riding = this; Place(); return true;
        }
        public void GetOff()
        {
            Road = null; world.Riding = null; time.running = true; var p = walker.transform.position; p.y = world.Ground(p) + 1.7f; walker.transform.position = p; walker.enabled = true;
        }
        void Ride(float dt)
        {
            // never drive onto land that is not there yet: the road and the clock both wait
            waiting = !world.Detailed(LandMap.On(Road, Mathf.Min(Road.Length, Along + 40)) - world.Origin); time.running = !waiting;
            float rate = Slow ? 1 : rest > 0 ? nightRate : rideRate; time.Rate = rate;
            if (!waiting)
            {
                float hours = dt * rate / 3600;
                if (rest > 0) { rest -= hours; if (rest <= 0) driven = 0; }
                else { Along += hours * kmPerHour * 1000; driven += hours; if (driven >= hoursPerDay && Along < Road.Length) rest = nightHours; }
            }
            var m = Mouse.current; if (m != null && m.rightButton.isPressed) { var d = m.delta.ReadValue() * .12f; yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, -80, 80); }
            Place(); if (Along >= Road.Length) GetOff();
        }
        void Place()
        {
            Along = Mathf.Min(Along, Road.Length); float reach = Slow ? 14 : 70;
            Vector3 a = LandMap.On(Road, Mathf.Max(0, Along - reach * .4f)), b = LandMap.On(Road, Mathf.Min(Road.Length, Along + reach)), at = LandMap.On(Road, Along); at.y = (a.y + b.y + at.y * 2) / 4;
            var way = b - a; way.y *= .6f; if (way.sqrMagnitude < 1) way = walker.transform.forward; var face = Quaternion.LookRotation(way); var local = at - world.Origin; float ground = world.Ground(local); if (ground > local.y) local.y = ground;
            if (model != null) model.SetPositionAndRotation(local, face);
            walker.transform.position = local + Vector3.up * seatHeight; var turn = Quaternion.Euler(pitch, face.eulerAngles.y + yaw, 0);
            walker.transform.rotation = Road != null && Along > 0 && !Slow ? Quaternion.Slerp(walker.transform.rotation, turn, 1 - Mathf.Exp(-5 * Time.deltaTime)) : turn;
        }

        static string Hours(float h) => Mathf.FloorToInt(h) + " h " + Mathf.FloorToInt(h % 1 * 60).ToString("00") + " min";
        void OnGUI()
        {
            if (world == null || world.Map == null) return; float s = Mathf.Max(1, Screen.height / 900f); GUI.matrix = Matrix4x4.Scale(new Vector3(s, s, 1)); float w = Screen.width / s, h = Screen.height / s;
            GUI.Box(new Rect(12, 12, 300, 64), ""); string place = here != null ? here.Name : "Open country";
            GUI.Label(new Rect(24, 18, 280, 24), "Day " + time.day + ", " + time.Clock + "     " + place);
            GUI.Label(new Rect(24, 42, 280, 24), "World clock runs " + (waiting ? "0" : time.Rate.ToString("0")) + "x");
            if (Road != null)
            {
                float left = (Road.Length - Along) / 1000; GUI.Box(new Rect(w / 2 - 230, h - 104, 460, 88), "");
                GUI.Label(new Rect(w / 2 - 215, h - 98, 430, 24), rest > 0 ? "The horses rest for the night. " + Hours(rest) + " until morning" : "Riding to " + Bound.Name + ": " + left.ToString("0.0") + " km left, about " + Hours(left / kmPerHour) + " on the road");
                GUI.HorizontalSlider(new Rect(w / 2 - 215, h - 72, 430, 16), Along, 0, Road.Length);
                if (GUI.Button(new Rect(w / 2 - 215, h - 50, 210, 28), Slow ? "Ride on (C)" : "Slow to normal time (C)")) Slow = !Slow;
                if (GUI.Button(new Rect(w / 2 + 5, h - 50, 210, 28), "Get off here (X)")) GetOff(); return;
            }
            if (here == null) return; if (!menu) { GUI.Box(new Rect(w / 2 - 150, h - 52, 300, 32), "C: ask for a carriage"); return; }
            var list = world.Map.Places.Values.Where(p => p != here && (p.Kind == "city" || p.Kind == "town" || p.Kind == "village")).OrderBy(p => (p.At - here.At).sqrMagnitude).ToList();
            GUI.Box(new Rect(w / 2 - 250, h / 2 - 220, 500, 440), "Where to?"); scroll = GUI.BeginScrollView(new Rect(w / 2 - 240, h / 2 - 190, 480, 400), scroll, new Rect(0, 0, 455, list.Count * 32));
            for (int i = 0; i < list.Count; i++)
            {
                float km = Length(list[i].Id) / 1000, drive = km / kmPerHour; int nights = Mathf.Max(0, Mathf.CeilToInt(drive / hoursPerDay) - 1); float real = drive * 60 / rideRate + nights * nightHours * 60 / nightRate;
                if (GUI.Button(new Rect(0, i * 32, 455, 28), list[i].Name + "     " + km.ToString("0") + " km     world time " + Hours(drive + nights * nightHours) + "     you wait " + real.ToString("0") + " min")) { Board(here.Id, list[i].Id); break; }
            }
            GUI.EndScrollView();
        }
        string measuredFrom; readonly System.Collections.Generic.Dictionary<string, float> lengths = new System.Collections.Generic.Dictionary<string, float>();
        float Length(string to) { if (measuredFrom != here.Id) { measuredFrom = here.Id; lengths.Clear(); } if (!lengths.TryGetValue(to, out float v)) lengths[to] = v = world.Map.Route(here.Id, to)?.Length ?? 0; return v; }
    }
}
