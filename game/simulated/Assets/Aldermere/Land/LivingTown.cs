using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Aldermere.Town;
using Aldermere.Town.Scene;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// Shows Aldermere exactly as the rules describe it. The twelve residents and their children are drawn where their own decisions put them.
    /// The other households of the central ward walk a day worked out from their simulated job, hunger, health, debts and errands (Rules/Routine.cs).
    /// Nothing here decides anything. Buildings and objects are ordinary scene objects, so they can be moved, replaced or deleted.
    /// </summary>
    [DefaultExecutionOrder(10)]
    public sealed partial class LivingTown : MonoBehaviour
    {
        public static LivingTown Current { get; private set; }
        public LandWorld world; public DayCycle time; public FlyCamera view;
        [Tooltip("Hidden while you are far away.")] public GameObject contents;
        [Tooltip("Placed so that its local x and z are the rules' own coordinates for the smithy quarter.")] public Transform quarter;
        public Transform bridge; public GameObject[] folk; public GameObject barrier; public Material lampGlass;
        public Vector3[] lamps = new Vector3[0];
        [Tooltip("Most ordinary residents drawn at once.")] public int crowd = 80; public float sight = 70;

        public sealed class Figure
        {
            public GameObject Cart; public int Cargo;
            public Walker Walker; public List<float[]> Way; public Vector2 Goal; public int Step; public Vector3 Anchor; public float Blocked,Detour; public string Response; public Vector3 Gaze; public double Until,Again;
            public string Id, Name; public PersonRig Rig; public Person Person; public Citizen Citizen; public Child Child; public Routine.Sight Sight;
            public Vector3 At; public float Yaw, Distance, Sidestep, SideSpeed, Taken, Keep; public Vector3 Offset; public bool Fresh = true, Hidden, Lying, Seated, Talking; public int Look; public Figure Partner; public Vector3 Beside; public double Hailed;
            public Transform T => Rig.transform;
        }
        public readonly List<Figure> Figures = new List<Figure>();
        public LandSession Session { get; private set; }
        public World Rules => Session?.Town;
        /// <summary>The settlement you are in or next to. Its people move by exactly the same code as those of Aldermere.</summary>
        public string Area { get; private set; } = LandSession.City;
        public bool InCity => Area == LandSession.City;
        public TownPlan CityPlan { get; private set; }
        public TownPlan Plan { get; private set; }
        public Routine Routine { get; private set; }
        public Figure Chosen { get; private set; }
        public bool Looking => ahead != null;
        public string Message { get => message; private set { message = value; until = Time.unscaledTime + 12; } }
        public bool Near { get; private set; }

        readonly Dictionary<string, Figure> citizens = new Dictionary<string, Figure>(); readonly List<Figure> main = new List<Figure>(), young = new List<Figure>();
        readonly Dictionary<int, Stack<PersonRig>> spare = new Dictionary<int, Stack<PersonRig>>();
        readonly List<Interactable> objects = new List<Interactable>(); readonly Dictionary<string, TownBuilding> rooms = new Dictionary<string, TownBuilding>(), citySites = new Dictionary<string, TownBuilding>(); Dictionary<string, TownBuilding> sites = new Dictionary<string, TownBuilding>();
        readonly Dictionary<string, GameObject> barriers = new Dictionary<string, GameObject>(); readonly Dictionary<string, List<float[]>> farRoads = new Dictionary<string, List<float[]>>();
        readonly List<Light> lights = new List<Light>(); readonly Dictionary<Light, float> glow = new Dictionary<Light, float>(); 
        string folder, message = "", arrival, chosen; float until, lampCheck; int day = -1, things; Task<LandSession> ahead; Color glass;

        void Awake()
        {
            Current = this; folder = System.IO.Path.Combine(Application.streamingAssetsPath, "Town"); Plan = CityPlan = TownPlan.Load(folder); EstatePlans.Remember(Plan); EstatePlans.Begin();
            objects.AddRange(GetComponentsInChildren<Interactable>(true)); foreach (var b in GetComponentsInChildren<TownBuilding>(true)) { citySites[b.site] = b; if (b.place.Length > 0) rooms[b.place] = b; } sites = citySites;
            for (int i = 0; i < 36; i++) { var l = new GameObject("Lamp light").AddComponent<Light>(); l.transform.SetParent(transform, false); l.type = LightType.Point; l.range = 13; l.intensity = 9; l.color = new Color(1, .72f, .4f); l.shadows = LightShadows.None; l.enabled = false; lights.Add(l); }
            if (lampGlass != null) { glass = lampGlass.GetColor("_EmissionColor"); lampGlass.EnableKeyword("_EMISSION"); }
        }
        void OnDestroy() { ClearHomes(); crowdArt.Release(); foreach(var f in main) HouseMaker.Release(f.Cart); if (Current == this) Current = null; if (lampGlass != null) lampGlass.SetColor("_EmissionColor", glass); if (EstateArt.Get != null && EstateArt.Get.clear != null) EstateArt.Get.clear.SetColor("_EmissionColor", glass); }

        // ---------- where things are ----------
        Vector3 Place(float east, float north) => new Vector3(Plan.CentreE + east, 0, Plan.CentreN + north) - world.Origin;
        /// Whether the city's own buildings are drawn. When not, its far picture stands in (FarPlaces), so it is never missing.
        public bool CityDrawn => contents != null && contents.activeInHierarchy;
        Vector3 CityPlace(float east, float north) => new Vector3(east, 0, north) - world.Origin;
        Vector3 InQuarter(float x, float z) => CityPlace(TownPlan.QuarterEast(x, z), TownPlan.QuarterNorth(x, z));
        Vector3 Centre(Place p) => p.Far > 0 && CityPlan.Nodes.TryGetValue(p.Id, out var n) ? CityPlace(n.E, n.N) : InQuarter(p.X, p.Z);
        /// <summary>The surface people stand on: a floor, the bridge deck or the ground.</summary>
        public float Surface(Vector3 at)
        {
            foreach (var b in rooms.Values) if (b.Holds(at)) return b.FloorY;
            float ground = world.Footing(at); if (bridge == null || !InCity) return ground; var d = bridge.InverseTransformPoint(at); if (Mathf.Abs(d.x) > 3.6f || Mathf.Abs(d.z) > 30.2f) return ground;
            d.x = 0; d.y = 0.14f + 1.1f * Mathf.Max(0, 1 - d.z * d.z / 900); return Mathf.Max(ground, bridge.TransformPoint(d).y);
        }
        public TownBuilding Room(string place) => rooms.TryGetValue(place, out var b) ? b : null;
        /// <summary>The rules' place the player is standing at, or nothing.</summary>
        public string Standing(Vector3 at)
        {
            if (!InCity) return null;
            foreach (var b in rooms.Values) if (b.Holds(at)) return b.place;
            string best = null; float near = 9; if (Rules != null) foreach (var p in Rules.Places.Values) if (p.Named) { var d = Centre(p) - at; d.y = 0; if (d.magnitude < near) { near = d.magnitude; best = p.Id; } }
            return best;
        }
        /// <summary>Puts the player on the main street, just outside the smithy.</summary>
        public void Enter()
        {
            var p = InQuarter(-41, -1.5f); p.y = world.Ground(p) + view.clearance; view.flying = false; var look = InQuarter(-20, 2.5f) - p; look.y = 0; view.Put(p, Quaternion.Euler(10, Quaternion.LookRotation(look).eulerAngles.y, 0)); Close();
        }
        /// <summary>Carriages stop outside the South Gate.</summary>
        public void Arrive() { var inn = CityPlan.Sites["inn:gate"]; var p = CityPlace(inn.At(4, inn.Hz + 4).E, inn.At(4, inn.Hz + 4).N); p.y = world.Ground(p) + view.clearance; view.flying = false; view.Put(p, Quaternion.Euler(6, inn.Turn + 180, 0)); Close(); }

        // ---------- joining the rules ----------
        /// <summary>Objects tagged in the scene decide what exists. A new tagged model is usable at once, a moved one moves and a deleted one is gone.</summary>
        public void Furnish(World w)
        {
            w.Things.RemoveAll(t => !objects.Exists(o => o.id == t.Id));
            foreach (var o in objects.OrderBy(o => o.id, StringComparer.Ordinal))
            {
                if (o.place.Length == 0) o.place = w.Places.Values.Where(p => p.Named).OrderBy(p => (Centre(p) - o.transform.position).sqrMagnitude).First().Id;
                var place = w.Places[o.place]; var t = w.Things.Find(x => x.Id == o.id); if (t == null) w.Things.Add(t = new Thing { Id = o.id, X = float.NaN });
                var d = quarter.InverseTransformPoint(o.transform.position) - new Vector3(place.X, 0, place.Z); if (place.Far > 0) d = quarter.InverseTransformVector(o.transform.position - Centre(place));
                t.Kind = o.kind; t.Can = o.can.ToList(); t.Slots = o.slots; t.Place = o.place; t.Broken = o.broken; if (!(Mathf.Abs(t.X - d.x) + Mathf.Abs(t.Z - d.z) < 0.1f)) { t.X = d.x; t.Z = d.z; }
                t.Owner = o.owner.Length > 0 && w.ById.TryGetValue(o.owner, out var owner) ? owner : null;
            }
        }
        void Bind(LandSession s)
        {
            if (Session != null && Session != s) Session.Town.EstateRegion.Everyday?.Close(); ClearHomes(); Session = s; var w = s.Town; Speech.Place = id => LandWorld.Current != null && LandWorld.Current.Map.Places.TryGetValue(id, out var named) ? named.Name : id; Speech.Past = Yet; Speech.Forget(); things = w.Things.Count; routines.Clear(); foreach (var a in folks.Keys.ToList()) Leave(a); Area = LandSession.City; Plan = CityPlan; sites = citySites; Routine = RoutineOf(Area); cityVersion = -1; day = -1; Curtain = true;
            foreach (var t in w.Things) // things bought during play get a copy of the matching model
            {
                var o = objects.Find(x => x.id == t.Id);
                if (o == null)
                {
                    var like = objects.Find(x => x.kind == t.Kind); if (like == null) continue; var c = w.Places[t.Place];
                    o = Instantiate(like, like.transform.parent); o.id = o.name = t.Id; o.place = t.Place; var at = Centre(c) + quarter.TransformVector(new Vector3(t.X, 0, t.Z)); at.y = Surface(at); o.transform.position = at; objects.Add(o);
                }
                o.Thing = t;
            }
            foreach (var o in objects) o.gameObject.SetActive(w.Things.Contains(o.Thing));
            foreach (var f in main.Concat(young).Concat(citizens.Values)) Release(f); main.Clear(); young.Clear(); citizens.Clear(); Figures.Clear();
            for (int i = 0; i < w.People.Count; i++) { var f = New(w.People[i].Id, w.People[i].Name, i % folk.Length, 1); f.Person = w.People[i]; main.Add(f); }
            Children(); Refer();
        }
        /// <summary>From here on all sixteen thousand people live every hour of their day, near you or not. What you see is only a look at it.</summary>
        void Awaken()
        {
            if (Session.Town.EstateRegion.Everyday != null || !EstatePlans.Everywhere) return; Routine.Cores = Mathf.Max(2, Environment.ProcessorCount / 2); Session.Wake(EstatePlans.All.Append(CityPlan).ToList()); Session.Town.EstateRegion.Everyday.Hurry(Area);
            foreach (var a in folks.Keys.ToList()) Leave(a); ClearHomes(); routines.Clear(); Routine = RoutineOf(Area); day = -1; Curtain = true;
        }
        void Children()
        {
            foreach (var c in Rules.Children) if (!young.Exists(f => f.Child == c)) { var f = New(c.Id, c.Name, Look(c.Id), Build(c.Id, c.Age)); f.Child = c; young.Add(f); }
        }
        // What somebody has done so far today, for the stories they tell.
        List<string> Yet(Citizen c)
        {
            var r = Routine; int today = Rules.Now / World.Day; if (r == null || !r.Planned(c, today)) return null; float now = Rules.Now % World.Day; var list = new List<string>(); foreach (var s in r.For(c, today).Stops) { if (s.From > now) break; if (s.Doing != null && !list.Contains(s.Doing)) list.Add(s.Doing); } return list;
        }
        void Refer() { Chosen = chosen == null ? null : main.Concat(young).Concat(citizens.Values).FirstOrDefault(f => f.Id == chosen); }
        static uint Trait(string id, int salt) { uint h = unchecked(2166136261u + (uint)salt * 7919u); foreach (char c in id) h = unchecked((h ^ c) * 16777619); h ^= h >> 15; h = unchecked(h * 2246822519u); return h ^ h >> 13; }
        static readonly int[] plain = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 29, 30, 31 };
        int Look(string id) => plain[Trait(id, 1) % (uint)plain.Length] % folk.Length;
        /// <summary>Clothes tell a trade and an age. Not everybody wears them, or a street of farmers would look like a parade. The numbers are places in the folk list.</summary>
        int Look(Citizen c)
        {
            if (folk.Length < 32 || c.Age < 16) return Look(c.Id); uint h = Trait(c.Id, 2); if (c.Age >= 63 && h % 100 < 85) return 24 + (int)(h / 100 % 2); int two = (int)(h / 100 % 2), worn = 80, look;
            switch (c.Job) { case "smith": case "farrier": look = 12 + two; break; case "farmer": case "herder": case "labourer": look = 14 + two; worn = 48; break; case "guard": case "watch": case "warden": look = 16 + two; worn = 100; break; case "healer": look = 18; worn = 100; break; case "cook": case "innkeeper": case "miller": look = 19; worn = 60; break; case "clerk": look = 20 + two; break; case "trader": case "merchant": look = 22 + two; worn = 60; break; case "miner": look = 26; break; case "porter": case "carter": case "courier": look = 27 + two; worn = 70; break; default: return Look(c.Id); }
            return h / 200 % 100 < worn ? look : Look(c.Id);
        }
        /// <summary>Nobody is exactly as tall as the next.</summary>
        static float Build(string id, int age) => Size(age) * (.945f + Trait(id, 3) % 100 * .0011f);
        static float Size(int age) => age >= 17 ? 1 : Mathf.Lerp(.42f, .97f, age / 17f);
        Figure New(string id, string name, int look, float size)
        {
            if (!spare.TryGetValue(look, out var pool)) spare[look] = pool = new Stack<PersonRig>(); var rig = pool.Count > 0 ? pool.Pop() : Instantiate(folk[look], transform).GetComponent<PersonRig>();
            rig.name = name; rig.transform.localScale = Vector3.one * size; rig.Height = 1.76f * size; rig.gameObject.SetActive(true); rig.Become(id, size); rig.Take(Hold.Nothing); var f = new Figure { Id = id, Name = name, Rig = rig, Look = look }; Figures.Add(f); return f;
        }
        void Release(Figure f) { HouseMaker.Release(f.Cart); if (f.Rig == null) return; f.Rig.gameObject.SetActive(false); spare[f.Look].Push(f.Rig); f.Rig = null; Figures.Remove(f); }

        // ---------- every frame ----------
        // Seen in the Profiler window, to find what a slow frame is spent on.
        static Unity.Profiling.ProfilerMarker Mark(string name) => new Unity.Profiling.ProfilerMarker(Unity.Profiling.ProfilerCategory.Scripts, "Town." + name);
        static readonly Unity.Profiling.ProfilerMarker everybodyMark = Mark("Everybody"), dressMark = Mark("Dress"), housesMark = Mark("Houses"), mainMark = Mark("Twelve"), talkMark = Mark("Talk"), ordinaryMark = Mark("Walkers"), separateMark = Mark("Separate"), doorsMark = Mark("Doors"), nightMark = Mark("Night"), drawMark = Mark("Crowd"), livelyMark = Mark("Lively"), choresMark = Mark("Housework");
        void Update()
        {
            if (ahead != null && ahead.IsCompleted)
            {
                if (ahead.Exception != null) { Debug.LogException(ahead.Exception); Message = "Something went wrong while looking ahead."; } else if (ahead.Result == null) Message = "Nothing like that happens in the next 60 days."; else { time.Bind(ahead.Result); Message = arrival; }
                ahead = null;
            }
            if (ahead != null) Message = "Looking ahead: everybody lives on until " + (lookedAhead < 1440 ? "later today" : lookedAhead / 1440 + " day" + (lookedAhead < 2880 ? "" : "s") + " from now") + "...";
            else if (time.speedUp > 1 && time.running && Waking) { Message = MorningWait; } else if (Message == MorningWait) Message = "";
            if (time.Session == null || world.Map == null) return; if (time.Session != Session) Bind(time.Session); Awaken();
            if (message.Length > 0 && ahead == null && Time.unscaledTime > until) message = "";
            var eye = view.At; var middle = CityPlace(-150, 90); float far_ = new Vector2(eye.x - middle.x, eye.z - middle.z).magnitude; bool city = far_ < 900; if (contents.activeSelf != far_ < 1700) contents.SetActive(far_ < 1700);
            Look(); Settle(world.True(eye), city); crowdArt.Clear();
            float minute = Rules.Now % World.Day + (float)Session.Second / 60;
            if (!Near) { Everybody(eye, minute); foreach (var f in Figures) { f.Hidden = true; if (f.Rig.gameObject.activeSelf) f.Rig.gameObject.SetActive(false); } Curtain = false; Night(eye, false); crowdArt.Draw(); return; }
            CityHouses();
            if (Rules.Things.Count != things || Rules.People.Count != main.Count) Bind(Session); if (Rules.Children.Count != young.Count) Children();
            int estateDay = Rules.Now / World.Day; if (estateDay != day) { day = estateDay; if (Rules.EstateRegion.Everyday == null) foreach (var r in routines) r.Value.Refresh(); }
            float pace = World.MetresPerMinute * (time.running ? time.Rate * time.speedUp / 60 : 0);
            var focus = Watch != null ? Watch.position : eye; using (everybodyMark.Auto()) Everybody(focus, minute); if (Curtain && daysReady && world.PlacesReady(world.True(eye), 60) && Time.unscaledTime > curtainUntil) Curtain = false;
            using (housesMark.Auto()) Houses(focus,minute);
            using (mainMark.Auto()) if (InCity) { foreach (var f in main) { Main(f, pace); Haul(f); } foreach (var f in young) Young(f, pace); } else { foreach (var f in main) Away(f); foreach (var f in young) Away(f); }
            using (talkMark.Auto()) Converse(minute); using (ordinaryMark.Auto()) foreach (var f in citizens.Values) Ordinary(f, minute);
            using (separateMark.Auto()) Separate();
            foreach (var f in Figures) { var d = f.At - focus; f.Distance = d.magnitude; if (!f.Hidden) f.Rig.Shade(f.Distance); }
            using (doorsMark.Auto()) if (InCity) { Gates(); foreach (var o in objects) if (o.gameObject.activeSelf && o.Thing != null) o.Show(); Doors(eye); Barriers(); } using (nightMark.Auto()) Night(eye, true); using (drawMark.Auto()) crowdArt.Draw(); using (livelyMark.Auto()) Lively(eye); using (choresMark.Auto()) { Housework(eye); Cells(eye); }
        }
        Transform Watch => view.hero != null ? view.hero.Watching : null;

        /// <summary>Drawn over the picture while a place you jumped to is still waking up, so you never watch it being put together.</summary>
        public bool Curtain { get; private set; } = true; float curtainUntil;
        void Close() { Curtain = true; curtainUntil = Time.unscaledTime + .35f; nextPlace = 0; }
        static bool Unseen(Routine.Sight s) => s.Behind || s.Indoors && (s.Site == null || !TownPlan.OpenSided(s.Site.Model) && !TownPlan.Real(s.Site));

        void Ordinary(Figure f, float minute)
        {
            var s = f.Sight = f.Walker.Sight; bool room = InFlat(f, out var unit); f.Hidden = !f.Walker.Shown && !room; if (Active(f, !f.Hidden)) return;
            if (room && !f.Walker.Shown) { InRoom(f, unit, minute); return; }
            var to = Place(s.E, s.N);
            YieldRoom(f,s,ref to);
            to.y = f.Fresh ? Level(s,to) : f.At.y;
            f.At = to;
        }
        readonly List<Figure> bodies = new List<Figure>();
        static readonly Comparison<Figure> ByEast = (a,b)=>a.At.x.CompareTo(b.At.x);
        static float Mobility(Figure f)
        {
            if(f.Citizen==null || f.Sight.Above>0 || f.Sight.Act==Act.Sit || !f.Sight.Moving && (f.Sight.Act==Act.Wash || f.Sight.Act==Act.Hang || f.Sight.Act==Act.Chop) || f.Sight.Seated || f.Sight.Lying || f.Sight.Indoors && !(f.Sight.Moving && f.Walker.Shown)) return 0;
            return f.Sight.Moving ? 1 : .25f;
        }
        // Resolve the whole frame together. A pair shares the correction instead
        // of the second pedestrian reacting to an already displaced neighbour.
        void Separate()
        {
            const float gap=.56f;
            bodies.Clear();
            foreach(var f in Figures) if(!f.Hidden) bodies.Add(f);
            for(int pass=0;pass<6;pass++)
            {
                bodies.Sort(ByEast);
                bool again=false;
                for(int i=0;i<bodies.Count;i++)
                {
                    var a=bodies[i];
                    float first=Mobility(a);
                    for(int j=i+1;j<bodies.Count;j++)
                    {
                        var b=bodies[j];
                        var delta=b.At-a.At;
                        if(delta.x>gap) break;
                        if(Mathf.Abs(delta.y)>.85f) continue;
                        delta.y=0;
                        if(delta.sqrMagnitude>=gap*gap) continue;
                        float second=Mobility(b),total=first+second;
                        if(total==0) continue;
                        float d=delta.magnitude;
                        if(pass==0) Encounter(a,b,delta,d);
                        var push=(d>.0001f?delta/d:Vector3.right)*((gap-d)/total);
                        a.At-=push*first;
                        b.At+=push*second;
                        if(d<gap-.005f) again=true;
                    }
                }
                if(!again) break;
            }
            foreach(var f in bodies) if(f.Citizen!=null && f.Walker.Shown) { if(Mobility(f)>0) Hem(f); Finish(f); }
        }
        static Hold Carries(Goods g) => g switch { Goods.None => Hold.Nothing, Goods.Water => Hold.Bucket, Goods.Crate => Hold.Crate, Goods.Log => Hold.Log, Goods.Firewood => Hold.Firewood, _ => (Hold)((int)Hold.Sack + (g < Goods.Water ? (int)g - (int)Goods.Sack : (int)g - (int)Goods.Sack - 1)) };
        void Finish(Figure f)
        {
            var s=f.Sight;
            f.Offset=Flat(f.At-Place(s.E,s.N));
            var displacement=Flat(f.At-f.T.position);
            float moved=f.Fresh?0:displacement.magnitude;
            // The land under somebody standing still can also change, when its detailed piece arrives or you sculpt it.
            if(f.Fresh || moved>.001f || (Time.frameCount+f.Look*7)%31==0 || s.Above>0) f.At.y=Level(s,f.At);
            if(s.Seated || s.Lying) { }
            else if(f.Until>Rules.Now+Session.Second/60)
            {
                var gaze=f.Gaze-f.At;
                s.FaceE=gaze.x; s.FaceN=gaze.z; s.Act=Act.Talk;
            }
            else if(f.Partner!=null && !s.Moving && moved<.004f)
            {
                var to=f.Partner.At-f.At; if(s.Act!=Act.Sit && s.Act!=Act.Play && to.x*to.x+to.z*to.z>.01f) { s.FaceE=to.x; s.FaceN=to.z; }
            }
            else if(moved>.003f && (s.Moving || moved>.006f))
            {
                s.FaceE=displacement.x; s.FaceN=displacement.z;
            }
            f.Yaw=Turn(f,Mathf.Atan2(s.FaceE,s.FaceN)*Mathf.Rad2Deg);
            f.Rig.WorkAt(Bench(s, f.Partner != null));
            f.Rig.Take(s.Goods != Goods.None ? Carries(s.Goods) : s.Moving ? Hold.Nothing : InHand(s) is Hold h && h != Hold.Nothing ? h : s.Act == Act.Hammer ? Hold.Hammer : s.Act == Act.Chop ? Hold.Axe : s.Act == Act.Train ? Hold.Staff : s.Act == Act.Sweep ? Hold.Broom : s.Act == Act.Guard ? Hold.Spear : s.Act == Act.Water ? Hold.Bucket : s.Act == Act.Carry ? Hold.Crate : Hold.Nothing);
            bool seat = !s.Moving && (s.Seated || s.Act == Act.Sit && s.Site != null && s.Site.Role == "bench"); if (f.Partner != null && s.Act != Act.Serve && s.Act != Act.Sit && s.Act != Act.Play && !s.Seated) s.Act = Act.Talk; f.Lying = s.Lying && !s.Moving; Draw(f, s.Act, moved, f.Lying, seat); if (f.Lying) f.T.rotation = Quaternion.Euler(0, Mathf.Atan2(s.FaceE, s.FaceN) * Mathf.Rad2Deg + 180, 0);
        }
        /// What stands in front of somebody at work outside.
        static int Bench(Routine.Sight s, bool company)
        {
            if (s.Moving) return 0; if (s.Act == Act.Wash && !s.Indoors) return s.Doing == "dyeing cloth" ? 4 : 3; if (s.Act == Act.Chop) return s.Site != null && s.Site.Role == "home" && s.Site.WoodSide != 0 ? 0 : 6; if (s.Indoors || company && s.Act != Act.Hammer && s.Act != Act.Weave || !Told(s, "on the doorstep") && !Told(s, "spinning wool") && !Told(s, "forging") && !Told(s, "mending a broken") && !Told(s, "making nails") && !Told(s, "working metal")) return 0; return s.Act == Act.Hammer ? 1 : s.Act == Act.Weave ? 2 : 0;
        }
        static bool Told(Routine.Sight s, string what) => s.Doing != null && s.Doing.IndexOf(what, StringComparison.Ordinal) >= 0;
        /// The small thing that goes with a deed: whoever reads has a book, whoever cooks a ladle.
        static Hold InHand(Routine.Sight s)
        {
            if (s.Act == Act.Hang || s.Act == Act.Weave && !s.Moving && Told(s, "sewing")) return Hold.Garment; if (s.Act == Act.Cook) return Hold.Ladle; if (s.Act != Act.Study) return Hold.Nothing; var d = s.Doing; bool Has(string w) => d.IndexOf(w, StringComparison.Ordinal) >= 0;
            if (Has("letters")) return Hold.Letters; return Has("read") || Has("lesson") || Has("school") || Has("records") || Has("accounts") || Has("prices") || Has("stock") || Has("class") || Has("rolls") || Has("boarding") || Has("report") ? Hold.Book : Hold.Nothing;
        }
        readonly List<Footpaths.Passer> meet=new List<Footpaths.Passer>();
        void YieldRoom(Figure f,Routine.Sight sight,ref Vector3 at)
        {
            if(sight.Piece>=0 || sight.Above>0) { f.Offset=Vector3.zero; f.Sidestep=0; return; } // a narrow stair and a walk between two walls: no room to dodge
            // Detect a clock skip from route positions, never from accumulated
            // crowd displacement. Otherwise a blocked walker snaps through a queue.
            if(f.Fresh || Flat(at-f.At+f.Offset).sqrMagnitude>16) { f.Offset=Vector3.zero; f.Sidestep=0; return; }
            float step=time.running?Time.deltaTime*Mathf.Min(3,time.speedUp):0;
            if(step<=0) { at+=f.Offset; return; }
            if(f.Until>Rules.Now+Session.Second/60)
            {
                at=f.At;
                return;
            }
            var forward=new Vector3(sight.FaceE,0,sight.FaceN);
            var right=new Vector3(forward.z,0,-forward.x);
            float shift=0;
            if(!sight.Moving || Flat(f.At-f.Anchor).sqrMagnitude>.035f)
            {
                f.Anchor=f.At;
                f.Blocked=0;
            }
            else if(Flat(f.At-at).sqrMagnitude>.2f) f.Blocked+=step;
            if(f.Blocked>1.3f)
            {
                // Commit to one clear shoulder for a short time, even if a
                // neighbour changes direction halfway through passing.
                f.Detour=f.Sidestep<0?-.72f:.72f;
                f.Blocked=0;
            }
            float hurry=9;
            if(sight.Moving)
            {
                // Everything is measured from the line somebody means to walk, not from where a dodge has taken them. So they come back to it only once the way is free.
                float mine=World.MetresPerMinute*time.Rate*Mathf.Min(3,time.speedUp)/60; var line=f.At-f.Offset+Vector3.zero; line.y=f.At.y;
                meet.Clear();
                void Mind(Vector3 where,Vector3 going,bool walking)
                {
                    var d=Flat(where-line); if(d.sqrMagnitude>90) return; var closing=forward*mine-going;
                    meet.Add(new Footpaths.Passer{Ahead=Vector3.Dot(forward,d),Across=Vector3.Dot(right,d),Closing=Vector3.Dot(forward,closing),Drift=-Vector3.Dot(right,closing),Moving=walking});
                }
                foreach(var other in Figures)
                {
                    if(other==f || other.Hidden || other.Fresh || Mathf.Abs(other.At.y-f.At.y)>1.3f) continue;
                    bool walks=other.Citizen!=null && other.Sight.Moving && !(other.Until>Rules.Now+Session.Second/60);
                    Mind(other.At,walks?new Vector3(other.Sight.FaceE,0,other.Sight.FaceN)*mine:Vector3.zero,walks);
                }
                if(!view.flying && Mathf.Abs(view.At.y-view.clearance-f.At.y)<1.3f) Mind(view.At,Vector3.zero,false);
                var walls=Routine.Streets.Map; var probe=line+forward*.7f; shift=Footpaths.Choose(meet,f.Taken,x=>walls==null || walls.Clear(probe.x+right.x*x,probe.z+right.z*x),out hurry);
                // Keep to the gap until the others have really gone by, and only then drift back to the own line.
                if(hurry<3.4f) { f.Taken=shift; f.Keep=1.2f; } else if((f.Keep-=step)>0) shift=f.Taken; else f.Taken=0;
            }
            if(f.Detour!=0)
            {
                if(sight.Moving) f.Offset+=right*(Mathf.Sign(f.Detour)*step*.8f);
                f.Detour=Mathf.MoveTowards(f.Detour,0,step);
            }
            f.Sidestep=Footpaths.Ease(f.Sidestep,shift,ref f.SideSpeed,hurry,step);
            // When behind the timetable, step across the stream before
            // catching up instead of driving straight into the same neighbour.
            float lag=-Vector3.Dot(forward,f.Offset);
            if(sight.Moving && lag>.5f)
            {
                float lateral=Vector3.Dot(right,f.Offset);
                float side=Mathf.Abs(lateral)>.12f?Mathf.Sign(lateral):Mathf.Sign(f.Sidestep);
                f.Offset+=right*(side*step*Mathf.Clamp01(1.45f-Mathf.Abs(lateral)));
            }
            f.Offset=Vector3.MoveTowards(f.Offset,sight.Moving?right*f.Sidestep:Stepped(f,at),step*(sight.Moving?1.1f:1.15f));
            at+=f.Offset;
        }

        // How high each piece of the city wall stands, in the order of walls.csv.
        float[] wallFoot; float OnWall(Routine.Sight s)
        {
            if (wallFoot == null) { wallFoot = new float[CityPlan.Walls.Pieces.Count]; for (int i = 0; i < wallFoot.Length; i++) wallFoot[i] = float.NaN; foreach (var t in contents.GetComponentsInChildren<Transform>(true)) { int gap = t.name.LastIndexOf(' '); if (gap > 0 && t.name.StartsWith("Wa", StringComparison.Ordinal) && int.TryParse(t.name.Substring(gap + 1), out int n) && n > 0 && n <= wallFoot.Length && t.name.Substring(0, gap) == CityPlan.Walls.Pieces[n - 1].Model) wallFoot[n - 1] = t.position.y + world.Origin.y; } }
            return wallFoot[s.Piece] - world.Origin.y + s.Rise;
        }
        float Level(Routine.Sight s, Vector3 at)
        {
            if (s.Piece >= 0) return OnWall(s);
            if (s.Above > 0 && s.Site != null && HouseOf(s.Site.Id) is Transform vaulted) return Above(vaulted, s);
            if (s.Site != null && sites.TryGetValue(s.Site.Id, out var b) && TownPlan.OpenSided(s.Site.Model)) { var d = b.transform.InverseTransformPoint(at); if (Mathf.Abs(d.x) < s.Site.Hx && Mathf.Abs(d.z) < s.Site.Hz + 0.1f) return b.transform.position.y + 0.13f; }
            return Surface(at);
        }

        void Main(Figure f, float pace)
        {
            var p = f.Person; bool gone = !(p.Travelling && p.Route != null) && !Rules.Places.ContainsKey(p.At); /* out on the estate's roads */ f.Hidden = Slip(f, gone); if (Active(f, !f.Hidden)) return;
            Vector3 look, target; if (gone) { target = Outward(); look = target + Vector3.forward; } else target = Spot(p, out look); Walk(f, target, look, pace, out bool there, out float moved); var at = p.Station; bool sleeping = there && p.Asleep && at != null && at.Can.Contains("sleep"), sitting = there && !p.Asleep && at != null && at.Can.Contains("sit"), busy = there && p.Working && !p.Waiting;
            var act = Act.Idle; if (busy && at != null) act = at.Can.Contains("shape") || p.Doing?.Recipe?.Id=="dig" ? Act.Hammer : at.Can.Contains("weave") ? Act.Weave : at.Can.Contains("write") ? Act.Study : at.Can.Contains("watch") ? Act.Guard : at.Can.Contains("heat") ? Act.Water : at.Can.Contains("cook") ? Act.Cook : Act.Serve; else if (busy) act = p.Doing?.Recipe?.Id is "dig" ? Act.Hammer : p.Doing?.Recipe?.Id is "forage" or "shear" or "herd" ? Act.Search : p.Doing?.Recipe?.Id is "carry" ? Act.Carry : Act.Serve; else if (there && !p.Asleep && p.Doing?.With != null && p.Doing.With.At == p.At && !p.Doing.With.Travelling) act = Act.Talk;
            f.Rig.Take(p.Travelling && Carrying(p) && Rules.CartLoad(p)==0 ? Hold.Crate : act == Act.Hammer ? Hold.Hammer : act == Act.Guard ? Hold.Spear : act == Act.Cook ? Hold.Ladle : act == Act.Study ? Hold.Letters : act == Act.Carry ? Hold.Sack : Hold.Nothing); Draw(f, act, moved, sleeping, sitting);
        }
        /// <summary>Hides or shows one of the twelve only when you are not looking, or when the picture is only just being put together.</summary>
        bool Slip(Figure f, bool hide) { if (hide == f.Hidden || Curtain || f.At == Vector3.zero) return hide; return Unnoticed(f.At) ? hide : f.Hidden; }
        // Whoever leaves town keeps walking down the road from the South Gate.
        Vector3 Outward() => CityPlace(CityPlan.Nodes["south2"].E, CityPlan.Nodes["south2"].N);
        static bool Carrying(Person p)
        {
            if (p.Doing == null || p.Fetching) return false;
            switch (p.Doing.Verb) { case "deliver": case "unload": case "gift": case "offer": case "peddle": case "sell": case "barter": case "handover": case "giveback": case "putback": return true; default: return false; }
        }
        Vector3 Spot(Person p, out Vector3 look)
        {
            var places = Rules.Places; float now = Rules.Now + (float)Session.Second / 60;
            if (p.Travelling && p.Route != null)
            {
                Place a = places[p.Route[p.Leg]], b = places[p.Route[p.Leg + 1]]; float t = Mathf.InverseLerp(p.LegStart, p.Until, now), side = 0.45f + 0.14f * (Rules.People.IndexOf(p) % 5);
                if (a.Far + b.Far > 0) // the long walk to the pasture or the quarry follows the real streets
                {
                    string key = a.Id + "~" + b.Id; if (!farRoads.TryGetValue(key, out var road)) { var x = Plan.Nodes[a.Id]; var y = Plan.Nodes[b.Id]; farRoads[key] = road = Plan.Route(new TownPlan.Spot { E = x.E, N = x.N }, new TownPlan.Spot { E = y.E, N = y.N }); }
                    TownPlan.Sample(road, t * TownPlan.Length(road), out float e, out float n, out float de, out float dn); look = Place(e + dn * side + de, n - de * side + dn); return Place(e + dn * side, n - de * side);
                }
                Vector3 from = Centre(a), to = Centre(b), right = Vector3.Cross(Vector3.up, (to - from).normalized) * side; look = to + right; return Vector3.Lerp(from, to, t) + right * Mathf.Clamp01(Mathf.Min(t, 1 - t) * 6);
            }
            var home = Centre(places[p.At]);
            if (p.Station != null && p.Station.Place == p.At)
            {
                var thing = home + quarter.TransformVector(new Vector3(p.Station.X, 0, p.Station.Z)); if (p.Station.Can.Contains("sleep") && p.Asleep) { look = thing - quarter.forward * 2; return thing; }
                if (p.Station.Can.Contains("sit")) { look = home; return thing; } look = thing; float to = p.Station.Z >= 0 ? -1 : 1; return thing + quarter.TransformVector(new Vector3(p.Station.Users.IndexOf(p) * 0.9f, 0, to * 0.95f));
            }
            int turn = 0; foreach (var q in Rules.People) { if (q == p) break; if (q.At == p.At && !q.Travelling && q.Station == null) turn++; }
            float angle = turn * 1.1f + 0.4f; look = home; if (p.Doing?.With != null && p.Doing.With.At == p.At) { var f = main.Find(x => x.Person == p.Doing.With); if (f != null) look = f.At; }
            if(!places[p.At].Door && Plan.Nodes.ContainsKey(p.At))
            {
                // Wait beside the street instead of at the junction centre.
                var stop=new TownPlan.Spot{E=home.x+world.Origin.x,N=home.z+world.Origin.z};
                Routine.MoveAside(stop,p.Id);
                return Place(stop.E,stop.N);
            }
            return home + quarter.TransformVector(new Vector3(Mathf.Sin(angle), 0, Mathf.Cos(angle) * 0.7f) * (places[p.At].Door ? 1.6f : 2.4f));
        }

        void Young(Figure f, float pace)
        {
            var c = f.Child; bool lost = !Rules.Places.TryGetValue("home:" + c.Home, out var home); f.Hidden = lost || Slip(f, c.Died != 0 || c.Campus != ""); if (Active(f, !f.Hidden)) return; int i = young.IndexOf(f); home = Rules.Places["home:" + c.Home];
            var escort = c.Minder == null ? null : main.Find(x => x.Id == c.Minder); var around = Quaternion.Euler(0, i * 137, 0) * Vector3.forward; Vector3 target, look; bool out_ = c.Activity == "Playing" || c.Activity == "Free time" || c.Activity == "Seeking help";
            if (escort != null && !escort.Hidden && !c.Activity.StartsWith("Sleep")) { target = escort.At + Side(f, escort.At, around * .9f); look = escort.At; }
            else if (out_) { target = InQuarter(home.X, home.Z + (home.Z > 0 ? -5.4f : 5.4f)) + around * 1.5f; look = target + around; } else { target = InQuarter(home.X, home.Z) + quarter.TransformVector(new Vector3((i % 3 - 1) * 1.3f, 0, i % 2 * 1.2f - .6f)); look = InQuarter(home.X, home.Z); if (!c.Activity.StartsWith("Sleep")) target = Nook((c.Id, c.Home), target, look); else target = InQuarter(home.X, home.Z) + quarter.TransformVector(Bedroll(c, home.Z > 0)); }
            Walk(f, target, look, pace, out bool there, out float moved); bool asleep = there && c.Activity == "Sleeping" && moved < .004f; f.Lying = asleep; f.Rig.WorkAt(asleep ? 5 : 0); f.Rig.Take(there && c.Activity == "Chores" ? Hold.Broom : there && c.Activity == "Studying" ? Hold.Book : Hold.Nothing);
            Draw(f, c.Activity == "Playing" ? Act.Play : c.Activity == "Studying" || c.Activity.StartsWith("Learning") ? Act.Study : c.Activity == "Chores" ? Act.Sweep : Act.Idle, moved, asleep, false); if (asleep) f.T.position = f.At + Vector3.down * PersonRig.Roll;
        }
        /// Where a child of the twelve unrolls its bed at night: along the side walls in the half of the room without the big beds, clear of the door and the chair.
        Vector3 Bedroll(Child c, bool north)
        {
            int n = 0; foreach (var o in Rules.Children) { if (o == c) break; if (o.Home == c.Home && o.Died == 0) n++; } return PersonRig.BedrollAt(n, north);
        }

        readonly Dictionary<(string Child, string Home), Vector3> nooks = new Dictionary<(string Child, string Home), Vector3>(); static readonly Collider[] touching = new Collider[16];
        readonly Dictionary<string, (Vector3 At, Vector3 Off)> sides = new Dictionary<string, (Vector3 At, Vector3 Off)>();
        static bool Open(Vector3 at, float floor)
        {
            int n = Physics.OverlapCapsuleNonAlloc(new Vector3(at.x, floor + .55f, at.z), new Vector3(at.x, floor + 1.2f, at.z), .25f, touching, ~0, QueryTriggerInteraction.Ignore); for (int k = 0; k < n; k++) if (!(touching[k] is TerrainCollider || touching[k] is CharacterController) && touching[k].GetComponentInParent<PersonRig>() == null) return false; return true;
        }
        /// The side of a grown-up on which a small child keeps: the usual one, or the next one round that no bed, table or wall takes.
        Vector3 Side(Figure f, Vector3 by, Vector3 usual)
        {
            if (!Near) return usual; if (sides.TryGetValue(f.Id, out var kept) && (kept.At - by).sqrMagnitude < .25f) return kept.Off; var best = usual;
            for (int k = 0; k < 16; k++) { var off = Quaternion.Euler(0, (k % 2 == 0 ? 1 : -1) * (k + 1) / 2 * 45, 0) * usual * (k < 8 ? 1 : .7f); if (Open(by + off, by.y)) { best = off; break; } }
            sides[f.Id] = (by, best); return best;
        }
        /// Where a child spends the day at home: its usual corner, or the nearest free piece of floor when a bed or a table stands there.
        Vector3 Nook((string Child, string Home) who, Vector3 usual, Vector3 middle)
        {
            if (nooks.TryGetValue(who, out var kept)) return middle + kept; if (!Near) return usual; Vector3 best = usual; float least = float.MaxValue;
            for (int a = -5; a <= 5; a++) for (int b = -4; b <= 4; b++)
            {
                var at = middle + quarter.TransformVector(new Vector3(a * .4f, 0, b * .4f)); float d = (at - usual).sqrMagnitude; foreach (var other in nooks) if ((middle + other.Value - at).sqrMagnitude < .6f && other.Key.Home == who.Home) d += 9; if (d >= least) continue;
                float floor = world.Ground(at); int n = Physics.OverlapCapsuleNonAlloc(new Vector3(at.x, floor + .55f, at.z), new Vector3(at.x, floor + 1.2f, at.z), .27f, touching, ~0, QueryTriggerInteraction.Ignore); bool free = true;
                for (int k = 0; k < n && free; k++) free = touching[k] is TerrainCollider || touching[k] is CharacterController || touching[k].GetComponentInParent<PersonRig>() != null; if (free) { least = d; best = at; }
            }
            nooks[who] = best - middle; return best;
        }

        // ---------- moving bodies ----------
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        float Turn(Figure f, float want) => f.Fresh ? want : Mathf.MoveTowardsAngle(f.Yaw, want, 420 * Time.deltaTime);
        bool Active(Figure f, bool on) { if (f.Rig.gameObject.activeSelf != on) f.Rig.gameObject.SetActive(on); if (!on) f.Fresh = true; return !on; }
        void Walk(Figure f, Vector3 target, Vector3 look, float pace, out bool there, out float moved)
        {
            var from = f.Fresh ? target : f.At; bool jump = f.Fresh || Flat(target - from).sqrMagnitude > 90 * 90 || Flat(target - from).sqrMagnitude > 24 * 24 && Unnoticed(from) && Unnoticed(target); var way = jump ? target : Next(f, from, target); float reach = Mathf.Max(pace > 0 ? 2.2f : 0, pace * 1.7f) * Time.deltaTime;
            var next = jump ? target : from + Vector3.ClampMagnitude(Flat(way - from), reach); if (jump) f.Way = null; moved = jump ? 0 : Flat(next - from).magnitude; var face = moved > 0.004f ? next - from : look - next; face.y = 0;
            next.y = Surface(new Vector3(next.x, f.At.y != 0 && !jump ? f.At.y : world.Ground(next), next.z)); f.At = next; if (face.sqrMagnitude > 0.0004f) f.Yaw = Turn(f, Quaternion.LookRotation(face).eulerAngles.y); there = Flat(target - next).sqrMagnitude < 0.05f;
        }
        const float Seat = .46f; // short people sit as high as everybody else, and their feet hang
        void Draw(Figure f, Act act, float moved, bool lying, bool seated)
        {
            f.Fresh = false; f.T.SetPositionAndRotation(seated ? f.At + Vector3.up * (Seat * Mathf.Max(0, 1 - f.Rig.Height / 1.76f)) : f.At, Quaternion.Euler(0, lying ? quarter.eulerAngles.y + 180 : f.Yaw, 0)); float dt = time.running && time.speedUp > 0 ? Time.deltaTime : 0; f.Rig.Pose(act, moved, lying, seated, dt);
        }
        /// <summary>A small push so the player does not stand inside people.</summary>
        public Vector3 Crowding(Vector3 at)
        {
            var push = Vector3.zero; foreach (var f in Figures) { if (f.Hidden || Mathf.Abs(f.At.y-at.y)>1.45f) continue; var d = Flat(at - f.At); float m = d.magnitude; if (m < 0.55f && m > 0.001f) push += d / m * (0.55f - m) * 6; } return push;
        }

        void Doors(Vector3 eye)
        {
            var feet = eye - Vector3.up * view.clearance; foreach (var b in rooms.Values)
            {
                var door = b.Doorway(0); bool inside = b.Holds(feet), here = Flat(door - feet).sqrMagnitude < 6.5f, someone = here, leaving = here && inside; if (!someone) foreach (var f in Figures) if (!f.Hidden && f.Citizen == null && Flat(door - f.At).sqrMagnitude < 3.6f || f.Citizen != null && !f.Hidden && f.Sight.Moving && Flat(door - f.At).sqrMagnitude < 2) { someone = true; break; }
                // Workplaces keep their doors open while somebody is in, so you can watch the work from the street.
                if (!someone && !b.place.StartsWith("home:", StringComparison.Ordinal)) foreach (var f in main) if (!f.Hidden && !f.Person.Asleep && f.Person.At == b.place && b.Holds(f.At)) { someone = true; break; }
                b.Show(Rules.Places[b.place], someone, leaving);
            }
        }
        void Barriers()
        {
            foreach (var x in Rules.Paths)
            {
                if (x.Closed && !barriers.ContainsKey(x.Key)) { Vector3 a = Centre(Rules.Places[x.A]), b = Centre(Rules.Places[x.B]), m = (a + b) / 2; m.y = world.Ground(m); var g = Instantiate(barrier, m, Quaternion.LookRotation(b - a), contents.transform); g.SetActive(true); barriers[x.Key] = g; }
                if (!x.Closed && barriers.TryGetValue(x.Key, out var old)) { Destroy(old); barriers.Remove(x.Key); }
            }
        }
        float shelter, roofCheck; bool roofed;
        void Night(Vector3 eye, bool near)
        {
            NightGlass.Hour(time.hour); float dark = Mathf.Clamp01(Mathf.Max(Mathf.InverseLerp(17.2f, 18.4f, time.hour), Mathf.InverseLerp(6.8f, 5.8f, time.hour)));
            // Under a roof the lamps burn by day as well, and the sun stands in the windows.
            if (Time.time > roofCheck) { roofCheck = Time.time + .3f; roofed = near && Physics.Raycast(eye, Vector3.up, 18, ~(1 << 2), QueryTriggerInteraction.Ignore); } shelter = Mathf.MoveTowards(shelter, roofed ? .75f : 0, Time.unscaledDeltaTime * 1.4f); if (EstateArt.Get.clear != null) EstateArt.Get.clear.SetColor("_EmissionColor", Color.white * Mathf.Lerp(.035f, 2.4f, dark)); dark = Mathf.Max(dark, shelter);
            if (lampGlass != null) lampGlass.SetColor("_EmissionColor", Color.white * Mathf.Lerp(0.035f, 2.4f, dark));
            foreach (var l in lights) { bool on = near && dark > 0.02f && l.range > 0; if (l.enabled != on) l.enabled = on; l.intensity = Mathf.MoveTowards(l.intensity, glow.TryGetValue(l, out float full) ? full * dark : 0, Time.unscaledDeltaTime * 14); } if (!near || dark < 0.02f) return; lampCheck -= Time.unscaledDeltaTime; if (lampCheck > 0) return; lampCheck = 0.4f;
            var at = transform.InverseTransformPoint(eye); var lamps = Lamps(); var best = lamps.OrderBy(p => (p - at).sqrMagnitude).Take(lights.Count).ToArray(); if (best.Length == 0) { foreach (var l in lights) { l.range = 0; glow[l] = 0; } return; }
            // The lamps furthest away shine weakest, so none is ever switched on or off before your eyes. A light keeps its lamp as long as that lamp is one of the nearest.
            float reach = (best[best.Length - 1] - at).magnitude; var free = new List<Vector3>(best); var idle = new List<Light>(); foreach (var l in lights) { int k = l.range > 0 ? free.FindIndex(p => (p - l.transform.localPosition).sqrMagnitude < .01f) : -1; if (k >= 0) { glow[l] = Strength(free[k]); free.RemoveAt(k); } else idle.Add(l); }
            foreach (var l in idle) { if (free.Count == 0) { l.range = 0; glow[l] = 0; continue; } l.range = 13; l.transform.localPosition = free[0]; l.intensity = 0; glow[l] = Strength(free[0]); free.RemoveAt(0); }
            float Strength(Vector3 p) => best.Length < lights.Count ? 9 : 9 * Mathf.Clamp01((reach - (p - at).magnitude) / 9);
        }

        // ---------- the player and the town ----------
        public void Choose(Figure f) { Chosen = f; chosen = f?.Id; }
        public void Say(string text) => Message = text;
        public Figure Find(string id) => Figures.Find(f => f.Id == id);
        public void Talk(Figure f)
        {
            if (f == null) return; Choose(f); if (f.Person != null) { Rules.Stop = f.Person.At == "road" || !Rules.Places.ContainsKey(f.Person.At) ? "gate" : f.Person.At; Message = f.Person.Travelling ? f.Person.First + " is on the way somewhere: " + TownPanel.Doing(f.Person) + "." : f.Person.Asleep ? f.Person.First + " is asleep." : Rules.Meet(f.Person, false); }
            else if (f.Child != null) Message = f.Name + ": " + (f.Child.Full < 40 ? "\"I am hungry.\"" : f.Child.Distress > 30 ? "\"I miss my family.\"" : "\"I am " + f.Child.Activity.ToLowerInvariant() + ".\""); else Message = f.Name + ": \"" + Words(f) + "\"";
        }
        readonly Dictionary<string, int> asked = new Dictionary<string, int>();
        /// <summary>What somebody of the estate tells you. Ask again and they tell you something else.</summary>
        public string Words(Figure f)
        {
            asked.TryGetValue(f.Id, out int turn); asked[f.Id] = turn + 1; string said = Speech.ToTraveller(Rules.EstateRegion, f.Citizen, f.Sight.Doing, turn, Rules.Rapport.ContainsKey(f.Id)); Attend(f, 2 + said.Length * .05f); return said;
        }
        /// <summary>Turns somebody towards you while they speak.</summary>
        void Attend(Figure f, float seconds)
        {
            if (f.Rig == null || view.hero == null) return; f.Gaze = view.hero.transform.position; if (!f.Sight.Indoors) f.Until = Rules.Now + Session.Second / 60 + seconds / 60 * time.Rate; f.Rig.Watch(f.Gaze + Vector3.up * 1.5f, seconds); f.Rig.Speak(Tone.Plain, seconds);
        }
        public void Give(Figure f) { if(f==null || f.Hidden || f.Rig==null) return;
            if(f.Citizen!=null) { Message=Rules.OfferMeal(f.Citizen); return; }
            if(f.Child!=null) { Message=Rules.OfferMeal(f.Child); return; }
             Rules.Stop = Rules.Places.ContainsKey(f.Person.At) ? f.Person.At : "gate"; Message = Rules.Meet(f.Person, true); }
        public void Buy() { string at = Standing(view.At - Vector3.up * view.clearance); if (at == null) { Message = "Nobody sells food here. Try the food shop, the inn or the marketplace."; return; } Rules.Stop = at; Message = Rules.BuyMeal(); }
        public void Records() { string at = Standing(view.At - Vector3.up * view.clearance); if (at == null) { Message = "Records are kept at the letter office, the smithy and the gate."; return; } Rules.Stop = at; Message = Rules.Investigate(); }

        // ---------- experiments: each changes one physical fact and tells nobody how to react ----------
        public void Lock()
        {
            var w = Rules; var p = w.Places["forge"]; bool give = p.Locked && !w.People.Exists(q => q.Keys.Contains(p.Id)); p.Locked = !give; p.Forced = false; foreach (var q in w.People) if (!give) q.Keys.Remove(p.Id); else if (q.Usual == p.Id) q.Keys.Add(p.Id);
            Message = give ? "The smithy is open and the smiths have their keys back." : "The smithy is locked and nobody has a key.";
        }
        public void Road() { var x = Rules.Between("a", "b"); Rules.Block("a", "b", !x.Closed); Message = x.Closed ? "The street by the smithy is blocked. The twelve find out when they reach it." : "The street is open again."; }
        public void Anvil() { var t = Rules.Things.Find(x => x.Place == "forge" && x.Can.Contains("shape")); if (t == null) return; t.Broken = !t.Broken; Message = t.Broken ? "The anvil is broken." : "The anvil works again."; }
        public void Steal()
        {
            if (!InCity) { Message = "That can only be tried in Aldermere."; return; } var owner = Rules.Things.Find(x => x.Place == "forge" && x.Can.Contains("shape"))?.Owner; var thief = Chosen?.Person; if (owner == null || thief == null || thief == owner) { Message = "Choose one of the other eleven first. They will be the thief."; return; }
            Message = Rules.Take(thief, owner, "tool", 1) ? thief.First + " has " + owner.First + "'s tool. " + owner.First + " does not know yet." : "There is no tool in the chest to steal.";
        }
        const string MorningWait = "A new day: everybody is deciding what to do. The clock goes on in a moment...";
        volatile int lookedAhead;
        /// <summary>Runs a copy of the estate forward to find when this person next works on somebody's order, then opens the same story shortly before it.</summary>
        public void NextWork(string first)
        {
            if (ahead != null) return; string file = System.IO.Path.Combine(Application.temporaryCachePath, "looking-ahead-land.save"); Session.Save(file); string id = Rules.People.Find(p => p.First == first).Id; arrival = first + " is about to work on an order."; Message = "Looking ahead..."; string root = Application.streamingAssetsPath;
            lookedAhead = 0; ahead = Task.Run(() =>
            {
                // A copy of the whole estate lives on ahead, with streets of its own, and you step into it when the moment has come. Today is lived to its end, the days between pass in one step each.
                string estate = System.IO.Path.Combine(root, "Estate"); List<TownPlan> Streets() { var l = TownPlan.LoadEstate(estate).Values.ToList(); l.Add(TownPlan.Load(System.IO.Path.Combine(root, "Town"))); return l; }
                var s = LandSession.Load(file); s.Waits = true; s.Wake(Streets()); int start = s.Town.Now, moment = -1; var estate_ = s.Town.EstateRegion; while (s.Town.Now < start + 60 * World.Day && moment < 0) { s.AdvanceMicros(60000000); if (estate_.Everyday != null && s.Town.Now % World.Day == World.Day - 1) { estate_.Everyday.Finish(); estate_.Everyday.Close(); } var p = s.Town.ById[id]; var o = p.Working && p.Station != null && p.Doing != null && p.Doing.Verb == "make" ? p.Doing.Promise : null; if (o != null && o.Kind == "goods" && o.To != null && s.Town.Now > start + 5 && p.LegStart >= s.Town.Now - 1 && p.Phase == 0) moment = s.Town.Now; lookedAhead = s.Town.Now - start; }
                if (estate_.Everyday != null) estate_.Everyday.Close(); else estate_.Lived = World.Day; s.Waits = false; return moment < 0 ? null : s;
            });
        }
    }
}
