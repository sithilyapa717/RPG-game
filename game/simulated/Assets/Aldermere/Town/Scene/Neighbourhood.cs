using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Town.Scene
{
    /// Runs the rules and shows exactly what they say. The rules own every position, owner, lock and coin.
    public sealed class Neighbourhood : MonoBehaviour
    {
        public int seed = 1459;
        [Tooltip("First name of the resident initially selected in the panel.")] public string openOnOrderFor = "Runa";
        [Tooltip("Estate minutes per real second. 0.1 is the game's normal pace.")] public float speed = 0.1f;
        public Light sun;
        public GameObject barrier;
        public World World { get; private set; }
        public Person Selected { get; set; }
        public Place SelectedPlace { get; set; }
        public bool Paused { get; set; }
        public string Message { get => message; private set { message = value; until = Time.unscaledTime + 14; } }
        public bool Looking => ahead != null;
        public float Minute => World.Now + part;
        public IReadOnlyList<Figure> Figures => figures;
        public string SaveFile => System.IO.Path.Combine(Application.persistentDataPath, "estate-v7.save");

        readonly List<Figure> figures = new List<Figure>();
        readonly List<Interactable> objects = new List<Interactable>();
        readonly Dictionary<string, Building> buildings = new Dictionary<string, Building>();
        readonly Dictionary<string, GameObject> barriers = new Dictionary<string, GameObject>();
        TownCamera view; string message = ""; float until; Task<World> ahead; string arrival; float part;

        void Start()
        {
            view = FindAnyObjectByType<TownCamera>(); objects.AddRange(FindObjectsByType<Interactable>());
            foreach (var b in FindObjectsByType<Building>()) buildings.Add(b.place, b);
            figures.AddRange(FindObjectsByType<Figure>().OrderBy(f => f.id, StringComparer.Ordinal));
            var folder=System.IO.Path.Combine(Application.streamingAssetsPath,"Town");
            var initial=new World(folder,seed,Furnish);
            initial.StartEstate(folder,seed);
            Use(initial);
            gameObject.AddComponent<Traveller>().town=this;
            Selected = World.People.Find(p => p.First == openOnOrderFor);
            // Begin at the gate. The panel can still jump to an order.
        }

        // Objects tagged in the scene decide what exists. A new tagged model is usable at once and a deleted one is gone.
        void Furnish(World w)
        {
            w.Things.RemoveAll(t => !objects.Exists(o => o.id == t.Id));
            foreach (var o in objects.OrderBy(o => o.id, StringComparer.Ordinal))
            {
                var t = w.Things.Find(x => x.Id == o.id); if (t == null) w.Things.Add(t = new Thing { Id = o.id });
                if (o.place.Length == 0) o.place = w.Places.Values.Where(p => p.Named).OrderBy(p => (At(p) - o.transform.position).sqrMagnitude).First().Id;
                var d = o.transform.position - At(w.Places[o.place]);
                t.Kind = o.kind; t.Can = o.can.ToList(); t.Slots = o.slots; t.Place = o.place; t.Broken = o.broken; t.X = d.x; t.Z = d.z;
                t.Owner = o.owner.Length > 0 && w.ById.TryGetValue(o.owner, out var owner) ? owner : null;
            }
        }
        void Use(World w)
        {
            string chosen = Selected?.Id; World = w; part = 0;
            foreach (var t in w.Things) // things bought during play get a copy of the matching model
            {
                var o = objects.Find(x => x.id == t.Id);
                if (o == null)
                {
                    var like = objects.Find(x => x.kind == t.Kind); if (like == null) continue;
                    o = Instantiate(like, At(w.Places[t.Place]) + new Vector3(t.X, 0, t.Z), Quaternion.identity, transform); o.id = o.name = t.Id; objects.Add(o);
                }
                o.Thing = t;
            }
            foreach (var o in objects) o.gameObject.SetActive(w.Things.Contains(o.Thing));
            foreach (var f in figures) { f.Person = w.ById[f.id]; f.transform.position = Spot(f.Person, w.Now, out _); }
            Selected = chosen != null ? w.ById[chosen] : null; if (SelectedPlace != null) SelectedPlace = w.Places[SelectedPlace.Id];
        }

        // ---- time ----
        void Update()
        {
            if (ahead != null && ahead.IsCompleted)
            {
                if (ahead.Exception != null) { Debug.LogException(ahead.Exception); Message = "Something went wrong while looking ahead."; }
                else if (ahead.Result == null) Message = "Nothing like that happens in the next 40 days."; else { Use(ahead.Result); Message = arrival; }
                ahead = null;
            }
            if (!Paused && ahead == null)
            {
                part += Time.deltaTime * speed; float started = Time.realtimeSinceStartup; int count = World.Things.Count;
                while (part >= 1 && Time.realtimeSinceStartup - started < 0.02f) { World.Advance(1); part--; }
                if (part > 1) part = 1; // a slow computer runs later, never differently
                if (World.Things.Count != count) { float keep = part; Use(World); part = keep; }
            }
            if (message.Length > 0 && ahead == null && Time.unscaledTime > until) message = "";
            Pick(); Draw();
        }

        // Runs a copy forward to find a moment, then opens that same story shortly before it.
        void Look(Func<World, int> found, string text)
        {
            if (ahead != null) return;
            string file = System.IO.Path.Combine(Application.temporaryCachePath, "looking-ahead.save"); World.Save(file); arrival = text; Message = "Looking ahead...";
            ahead = Task.Run(() =>
            {
                var w = World.Load(file); int start = w.Now, end = start + 40 * World.Day, moment; do { w.Advance(1); moment = found(w); } while (w.Now < end && moment < 0);
                if (moment < 0) return null;
                int stop = Math.Max(start, moment); w = World.Load(file); w.Advance(stop - start); return w;
            });
        }
        public void NextOrder(Person maker)
        {
            string id = maker.Id; int known = World.Promises.Count;
            Look(w => { for (int i = known; i < w.Promises.Count; i++) { var p = w.Promises[i]; if (p.Kind == "goods" && p.By.Id == id && w.Decisions.Any(d => d.Who == p.To && d.Chosen.Verb == "order" && d.Minute > w.Now - 240)) return w.Now - 12; } known = w.Promises.Count; return -1; },
                "Somebody is about to order something from " + maker.First + ".");
        }
        static Promise OnOrder(Person p) => p.Working && p.Station != null && p.Doing != null && p.Doing.Verb == "make" && p.Doing.Promise != null && p.Doing.Promise.Kind == "goods" ? p.Doing.Promise : null;
        // The first order this person goes on to make with their own hands on the same day.
        void Open(Person maker)
        {
            string id = maker.Id; Look(w => { var o = OnOrder(w.ById[id]); return o != null && o.To != null && w.Now - o.Made < 240 ? Math.Max(0, o.Made - 12) : -1; }, "Somebody is about to order something from " + maker.First + ".");
        }
        public void NextWork(Person maker)
        {
            string id = maker.Id; int now = World.Now;
            Look(w => { var o = OnOrder(w.ById[id]); return o != null && w.Now > now + 5 && w.ById[id].LegStart >= w.Now - 1 && w.ById[id].Phase == 0 ? w.Now - 5 : -1; },
                maker.First + " is about to work on an order.");
        }

        public void Save() { World.Save(SaveFile); Message = "Saved."; }
        public void Load()
        {
            if (!File.Exists(SaveFile)) { Message = "There is no saved game yet."; return; }
            try { Use(World.Load(SaveFile)); Message = "Loaded " + World.Stamp(World.Now) + "."; } catch (InvalidDataException e) { Message = e.Message; }
        }
        public void Say(string text) => Message = text;

        // ---- positions ----
        static Vector3 At(Place p) => new Vector3(p.X, 0, p.Z);
        public Vector3 Spot(Person p, float minute, out Vector3 look)
        {
            var places = World.Places;
            if (p.Travelling && p.Route != null)
            {
                Place a = places[p.Route[p.Leg]], b = places[p.Route[p.Leg + 1]]; Vector3 from = At(a), to = At(b); float length = Vector3.Distance(from, to), walk = Mathf.Max(0.1f, length / World.MetresPerMinute);
                // Legs beyond the visible town are walked at normal pace here. The rest of the time passes out of sight.
                float t = a.Far + b.Far == 0 ? Mathf.InverseLerp(p.LegStart, p.Until, minute) : a.Far > 0 ? 1 - Mathf.Clamp01((p.Until - minute) / walk) : Mathf.Clamp01((minute - p.LegStart) / walk);
                Vector3 side = Vector3.Cross(Vector3.up, (to - from).normalized) * (0.35f + 0.12f * (World.People.IndexOf(p) % 5)); look = to + side; return Vector3.Lerp(from, to, t) + side * Mathf.Clamp01(Mathf.Min(t, 1 - t) * 6);
            }
            if (p.At == "road") { look = Vector3.zero; return At(places["gate"]) + Vector3.left * 6; }
            Vector3 home = At(places[p.At]);
            if (p.Station != null && p.Station.Place == p.At)
            {
                Vector3 thing = home + new Vector3(p.Station.X, 0, p.Station.Z);
                if (p.Station.Can.Contains("sleep") && p.Asleep) { look = thing + Vector3.back * 2; return thing; }
                if (p.Station.Can.Contains("sit")) { look = home; return thing; }
                look = thing; float to = thing.z >= home.z ? -1 : 1; return thing + new Vector3((p.Station.Users.IndexOf(p)) * 0.9f, 0, to * 0.95f);
            }
            int place = 0; foreach (var q in World.People) { if (q == p) break; if (q.At == p.At && !q.Travelling && q.Station == null) place++; }
            float angle = place * 1.1f + 0.4f; look = home; if (p.Doing != null && p.Doing.With != null && p.Doing.With.At == p.At) { var f = figures.Find(x => x.id == p.Doing.With.Id); if (f != null) look = f.transform.position; }
            return home + new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle) * 0.7f) * (places[p.At].Door ? 1.5f : 2.4f);
        }
        public Vector3 Around(Vector3 from, Vector3 to)
        {
            foreach (var b in buildings.Values)
            {
                bool inside = b.Holds(from); if (inside == b.Holds(to)) continue;
                Vector3 door = b.Doorway + new Vector3(0, 0, b.Front * (inside ? 0.6f : -0.6f)), gap = b.Doorway - from; gap.y = 0;
                if (Mathf.Abs(gap.x) < 0.55f) return inside ? door : (Mathf.Abs(gap.z) < 1.5f ? door : b.Doorway + new Vector3(0, 0, b.Front * 0.7f));
                return b.Doorway + new Vector3(0, 0, b.Front * (inside ? -0.7f : 0.7f));
            }
            return to;
        }

        // ---- drawing ----
        void Draw()
        {
            float shown = Paused || Looking ? 0 : speed; foreach (var f in figures) f.Show(this, Minute, shown);
            foreach (var o in objects) if (o.gameObject.activeSelf) o.Show();
            float hour = (World.Clock + part) / 60f; bool night = hour < 5.5f || hour > 19.5f;
            foreach (var b in buildings.Values) b.Show(World.Places[b.place], figures.Exists(f => (f.transform.position - b.Doorway).sqrMagnitude < 3.2f), night);
            foreach (var x in World.Paths)
            {
                if (x.Closed && !barriers.ContainsKey(x.Key)) { Vector3 a = At(World.Places[x.A]), b = At(World.Places[x.B]); barriers[x.Key] = Instantiate(barrier, (a + b) / 2, Quaternion.LookRotation(b - a), transform); barriers[x.Key].SetActive(true); }
                if (!x.Closed && barriers.TryGetValue(x.Key, out var old)) { Destroy(old); barriers.Remove(x.Key); }
            }
            float day = Mathf.Clamp01(Mathf.Sin((hour - 5) / 15 * Mathf.PI) * 2.2f), low = Mathf.Clamp01(1 - Mathf.Abs(day - 0.45f) * 2.2f); if (hour < 5 || hour > 20) day = low = 0;
            sun.transform.rotation = Quaternion.Euler(day > 0 ? Mathf.Lerp(14, 58, day) : 48, Mathf.Lerp(-70, 55, Mathf.InverseLerp(5, 20, hour)), 0);
            sun.intensity = Mathf.Lerp(0.22f, 1.35f, day); sun.color = Color.Lerp(Color.Lerp(new Color(0.55f, 0.66f, 1), new Color(1, 0.95f, 0.86f), day), new Color(1, 0.72f, 0.46f), low * 0.6f);
            RenderSettings.ambientLight = Color.Lerp(new Color(0.17f, 0.21f, 0.34f), new Color(0.52f, 0.56f, 0.6f), day);
            view.GetComponent<Camera>().backgroundColor = RenderSettings.fogColor = Color.Lerp(new Color(0.07f, 0.09f, 0.17f), new Color(0.66f, 0.79f, 0.86f), day);
        }

        void Pick()
        {
            var m = Mouse.current; if (m == null || view.OverPanel || !m.leftButton.wasPressedThisFrame) return;
            if (!Physics.Raycast(view.GetComponent<Camera>().ScreenPointToRay(m.position.ReadValue()), out var hit, 300)) return;
            var f = hit.collider.GetComponentInParent<Figure>(); if (f != null) { Selected = f.Person; view.Follow = f.transform; return; }
            var o = hit.collider.GetComponentInParent<Interactable>(); if (o != null) { SelectedPlace = World.Places[o.place]; Say(o.kind + ": can " + string.Join(", ", o.can) + (o.Thing.Owner != null ? ". Belongs to " + o.Thing.Owner.First : ". Anyone may use it") + (o.Thing.Users.Count > 0 ? ". In use by " + string.Join(", ", o.Thing.Users.Select(u => u.First)) : ". Free") + (o.Thing.Broken ? ". Broken." : ".")); return; }
            var b = hit.collider.GetComponentInParent<Building>(); if (b != null) { SelectedPlace = World.Places[b.place]; Say(SelectedPlace.Label + (SelectedPlace.Locked ? ": locked." : ": open.")); }
        }
        public void ToggleRoofs() { foreach (var b in buildings.Values) if (b.roof != null) b.roof.SetActive(!b.roof.activeSelf); }
    }
}
