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
        [Tooltip("Most ordinary residents drawn at once.")] public int crowd = 120; public float sight = 120;

        public sealed class Figure
        {
            public GameObject Cart; public int Cargo;
            public Vector3 Anchor; public float Blocked,Detour; public string Response; public Vector3 Gaze; public double Until,Again;
            public string Id, Name; public PersonRig Rig; public Person Person; public Citizen Citizen; public Child Child; public Routine.Sight Sight;
            public Vector3 At; public float Yaw, Distance, Sidestep; public Vector3 Offset; public bool Fresh = true, Hidden; public int Look;
            public Transform T => Rig.transform;
        }
        public readonly List<Figure> Figures = new List<Figure>();
        public LandSession Session { get; private set; }
        public World Rules => Session?.Town;
        public TownPlan Plan { get; private set; }
        public Routine Routine { get; private set; }
        public Figure Chosen { get; private set; }
        public bool Looking => ahead != null;
        public string Message { get => message; private set { message = value; until = Time.unscaledTime + 12; } }
        public bool Near { get; private set; }

        readonly Dictionary<string, Figure> citizens = new Dictionary<string, Figure>(); readonly List<Figure> main = new List<Figure>(), young = new List<Figure>();
        readonly Dictionary<int, Stack<PersonRig>> spare = new Dictionary<int, Stack<PersonRig>>();
        readonly List<Interactable> objects = new List<Interactable>(); readonly Dictionary<string, TownBuilding> rooms = new Dictionary<string, TownBuilding>(), sites = new Dictionary<string, TownBuilding>();
        readonly Dictionary<string, GameObject> barriers = new Dictionary<string, GameObject>(); readonly Dictionary<string, List<float[]>> farRoads = new Dictionary<string, List<float[]>>();
        readonly List<Light> lights = new List<Light>(); readonly List<(float far, Citizen who)> nearest = new List<(float, Citizen)>(); static readonly HashSet<string> open = new HashSet<string> { "OpenForge", "WeavingShed", "Workshop", "Stable" };
        string folder, message = "", arrival, chosen; float until, lampCheck; int scan, day = -1, things; Task<LandSession> ahead; Color glass;

        void Awake()
        {
            Current = this; folder = System.IO.Path.Combine(Application.streamingAssetsPath, "Town"); Plan = TownPlan.Load(folder);
            objects.AddRange(GetComponentsInChildren<Interactable>(true)); foreach (var b in GetComponentsInChildren<TownBuilding>(true)) { sites[b.site] = b; if (b.place.Length > 0) rooms[b.place] = b; }
            for (int i = 0; i < 12; i++) { var l = new GameObject("Lamp light").AddComponent<Light>(); l.transform.SetParent(transform, false); l.type = LightType.Point; l.range = 13; l.intensity = 9; l.color = new Color(1, .72f, .4f); l.shadows = LightShadows.None; l.enabled = false; lights.Add(l); }
            if (lampGlass != null) glass = lampGlass.GetColor("_EmissionColor");
        }
        void OnDestroy() { ClearHomes(); foreach(var f in main) HouseMaker.Release(f.Cart); if (Current == this) Current = null; if (lampGlass != null) lampGlass.SetColor("_EmissionColor", glass); }

        // ---------- where things are ----------
        Vector3 Place(float east, float north) => new Vector3(east, 0, north) - world.Origin;
        Vector3 InQuarter(float x, float z) => Place(TownPlan.QuarterEast(x, z), TownPlan.QuarterNorth(x, z));
        Vector3 Centre(Place p) => p.Far > 0 && Plan.Nodes.TryGetValue(p.Id, out var n) ? Place(n.E, n.N) : InQuarter(p.X, p.Z);
        /// <summary>The surface people stand on: a floor, the bridge deck or the ground.</summary>
        public float Surface(Vector3 at)
        {
            foreach (var b in rooms.Values) if (b.Holds(at)) return b.FloorY;
            float ground = world.Ground(at); if (bridge == null) return ground; var d = bridge.InverseTransformPoint(at); if (Mathf.Abs(d.x) > 3.6f || Mathf.Abs(d.z) > 30.2f) return ground;
            d.x = 0; d.y = 0.14f + 1.1f * Mathf.Max(0, 1 - d.z * d.z / 900); return Mathf.Max(ground, bridge.TransformPoint(d).y);
        }
        public TownBuilding Room(string place) => rooms.TryGetValue(place, out var b) ? b : null;
        /// <summary>The rules' place the player is standing at, or nothing.</summary>
        public string Standing(Vector3 at)
        {
            foreach (var b in rooms.Values) if (b.Holds(at)) return b.place;
            string best = null; float near = 9; if (Rules != null) foreach (var p in Rules.Places.Values) if (p.Named) { var d = Centre(p) - at; d.y = 0; if (d.magnitude < near) { near = d.magnitude; best = p.Id; } }
            return best;
        }
        /// <summary>Puts the player on the main street, just outside the smithy.</summary>
        public void Enter()
        {
            var p = InQuarter(-41, -1.5f); p.y = world.Ground(p) + view.clearance; view.flying = false; var look = InQuarter(-20, 2.5f) - p; look.y = 0; view.Put(p, Quaternion.Euler(10, Quaternion.LookRotation(look).eulerAngles.y, 0));
        }
        /// <summary>Carriages stop outside the South Gate.</summary>
        public void Arrive() { var p = Place(TownPlan.East(-72, -98), TownPlan.North(-72, -98)); p.y = world.Ground(p) + view.clearance; view.flying = false; view.Put(p, Quaternion.Euler(10, 25.3f, 0)); }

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
            Session = s; var w = s.Town; things = w.Things.Count; Routine = new Routine(Plan, w.EstateRegion); day = -1; ResetScan();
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
        void Children()
        {
            foreach (var c in Rules.Children) if (!young.Exists(f => f.Child == c)) { var f = New(c.Id, c.Name, Look(c.Id), Size(c.Age)); f.Child = c; young.Add(f); }
        }
        void Refer() { Chosen = chosen == null ? null : main.Concat(young).Concat(citizens.Values).FirstOrDefault(f => f.Id == chosen); }
        int Look(string id) { uint h = 2166136261; foreach (char c in id) h = unchecked((h ^ c) * 16777619); return (int)((h ^ h >> 15) % (uint)folk.Length); }
        static float Size(int age) => age >= 17 ? 1 : Mathf.Lerp(.42f, .97f, age / 17f);
        Figure New(string id, string name, int look, float size)
        {
            if (!spare.TryGetValue(look, out var pool)) spare[look] = pool = new Stack<PersonRig>(); var rig = pool.Count > 0 ? pool.Pop() : Instantiate(folk[look], transform).GetComponent<PersonRig>();
            rig.name = name; rig.transform.localScale = Vector3.one * size; rig.Height = 1.76f * size; rig.gameObject.SetActive(true); rig.Take(Hold.Nothing); var f = new Figure { Id = id, Name = name, Rig = rig, Look = look }; Figures.Add(f); return f;
        }
        void Release(Figure f) { HouseMaker.Release(f.Cart); if (f.Rig == null) return; f.Rig.gameObject.SetActive(false); spare[f.Look].Push(f.Rig); f.Rig = null; Figures.Remove(f); }

        // ---------- every frame ----------
        void Update()
        {
            if (ahead != null && ahead.IsCompleted)
            {
                if (ahead.Exception != null) { Debug.LogException(ahead.Exception); Message = "Something went wrong while looking ahead."; } else if (ahead.Result == null) Message = "Nothing like that happens in the next 20 days."; else { time.Bind(ahead.Result); Message = arrival; }
                ahead = null;
            }
            if (time.Session == null || world.Map == null) return; if (time.Session != Session) Bind(time.Session);
            if (message.Length > 0 && ahead == null && Time.unscaledTime > until) message = "";
            var eye = view.At; var middle = Place(-150, 90); Near = new Vector2(eye.x - middle.x, eye.z - middle.z).magnitude < 900;
            if (contents.activeSelf != Near) contents.SetActive(Near); if (!Near) { foreach (var f in Figures) if (f.Rig.gameObject.activeSelf) f.Rig.gameObject.SetActive(false); Night(eye, false); return; }
            if (Rules.Things.Count != things || Rules.People.Count != main.Count) Bind(Session); if (Rules.Children.Count != young.Count) Children();
            int estateDay = Rules.Now / World.Day; if (estateDay != day) { day = estateDay; ClearHomes(); Routine.Refresh(); ResetScan(); }
            float minute = Rules.Now % World.Day + (float)Session.Second / 60, pace = World.MetresPerMinute * (time.running ? time.Rate * time.speedUp / 60 : 0);
            Scan(eye, minute); var focus = Watch != null ? Watch.position : eye;
            Houses(focus,minute);
            foreach (var f in main) { Main(f, pace); Haul(f); } foreach (var f in young) Young(f, pace); foreach (var f in citizens.Values) Ordinary(f, minute);
            Separate();
            foreach (var f in Figures) { var d = f.At - focus; f.Distance = d.magnitude; }
            foreach (var o in objects) if (o.gameObject.activeSelf && o.Thing != null) o.Show(); Doors(eye); Barriers(); Night(eye, true);
        }
        Transform Watch => view.hero != null ? view.hero.Watching : null;

        // One record per visible pedestrian. Only the closest need animated rigs and interaction.
        public struct Background
        {
            public string Id; public Vector3 True; public float Yaw,Size;
        }
        readonly List<Background> pending=new List<Background>();
        public readonly List<Background> Distant=new List<Background>();
        public int Revision {get;private set;}
        void ResetScan()
        {
            daysReady=false; scan=0; nearest.Clear(); pending.Clear(); Distant.Clear(); Revision++;
        }
        void Scan(Vector3 eye, float minute)
        {
            var all=Routine.People;
            int part=Mathf.Max(24,all.Count/12+1);
            var centre=Watch!=null?Watch.position:eye;
            double deadline=Time.realtimeSinceStartupAsDouble+.004;
            for (int i = 0; i < part && scan < all.Count; i++, scan++)
            {
                // Cold schedules can be expensive. Fill the first set of rigs progressively.
                if(i>=12 && i%6==0 && Time.realtimeSinceStartupAsDouble>deadline) break;
                var c = all[scan]; if (Session.Away(c.Id) || c.Death != 0) continue; var s = Routine.See(c, day, minute); bool interior=s.Indoors && s.Site!=null && lodgings.ContainsKey(s.Site.Id) && Routine.Home(c)==s.Site;
                if (Unseen(s) && !interior) continue;
                if(!interior) pending.Add(new Background{Id=c.Id,True=new Vector3(s.E,0,s.N),Size=Size(c.Age),Yaw=Mathf.Atan2(s.FaceE,s.FaceN)*Mathf.Rad2Deg});
                var p = Place(s.E, s.N); float dx = p.x - centre.x, dz = p.z - centre.z, far = dx * dx + dz * dz; if (far < sight * sight) nearest.Add((citizens.ContainsKey(c.Id) ? far * 0.85f : far, c));
            }
            if(scan<all.Count)
            {
                if(citizens.Count<Mathf.Min(crowd,36))
                    foreach(var candidate in nearest)
                    {
                        if(citizens.Count>=Mathf.Min(crowd,36)) break;
                        var person=candidate.who;
                        if(citizens.ContainsKey(person.Id)) continue;
                        var figure=New(person.Id,person.Name,Look(person.Id),Size(person.Age));
                        figure.Citizen=person; citizens[person.Id]=figure;
                    }
                return;
            }
            daysReady=true; scan=0; nearest.Sort((a, b) => a.far.CompareTo(b.far)); if (nearest.Count > crowd) nearest.RemoveRange(crowd, nearest.Count - crowd);
            var keep = new HashSet<string>(nearest.Select(n => n.who.Id)); foreach (var id in citizens.Keys.Where(id => !keep.Contains(id) && id != chosen).ToList()) { Release(citizens[id]); citizens.Remove(id); }
            foreach (var n in nearest) if (!citizens.ContainsKey(n.who.Id)) { var f = New(n.who.Id, n.who.Name, Look(n.who.Id), Size(n.who.Age)); f.Citizen = n.who; citizens[n.who.Id] = f; }
            nearest.Clear();
            Distant.Clear();
            foreach(var p in pending) if(!citizens.ContainsKey(p.Id) && !Session.Away(p.Id)) Distant.Add(p);
            pending.Clear(); Revision++;
        }
        static bool Unseen(Routine.Sight s) => s.Indoors && (s.Site == null || !open.Contains(s.Site.Model) && !s.Site.Id.StartsWith("place:", StringComparison.Ordinal));

        void Ordinary(Figure f, float minute)
        {
            var s = f.Sight = Routine.See(f.Citizen, day, minute); f.Hidden = (Unseen(s) && !InFlat(f,out _)) || f.Citizen.Death != 0 || Session.Away(f.Id); if (Active(f, !f.Hidden)) return;
            if(InFlat(f,out var unit)){ InRoom(f,unit); return; }
            var to = Place(s.E, s.N);
            YieldRoom(f,s,ref to);
            to.y = f.Fresh ? Level(s,to) : f.At.y;
            f.At = to;
        }
        readonly List<Figure> bodies = new List<Figure>();
        static readonly Comparison<Figure> ByEast = (a,b)=>a.At.x.CompareTo(b.At.x);
        static float Mobility(Figure f)
        {
            if(f.Citizen==null || f.Sight.Indoors || f.Sight.Act==Act.Sit) return 0;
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
                foreach(var f in bodies)
                {
                    if(Mobility(f)==0) continue;
                    var p=world.True(f.At);
                    float x=p.x,z=p.z;
                    Routine.Streets.Outside(ref x,ref z,f.Sight.Moving?f.Sight.Site:null);
                    if(Mathf.Abs(x-p.x)+Mathf.Abs(z-p.z)>.001f) again=true;
                    f.At.x+=x-p.x; f.At.z+=z-p.z;
                }
                if(!again) break;
            }
            foreach(var f in bodies) if(f.Citizen!=null && !InFlat(f,out _)) Finish(f);
        }
        void Finish(Figure f)
        {
            var s=f.Sight;
            f.Offset=Flat(f.At-Place(s.E,s.N));
            var displacement=Flat(f.At-f.T.position);
            float moved=f.Fresh?0:displacement.magnitude;
            if(f.Fresh || moved>.001f) f.At.y=Level(s,f.At);
            if(f.Until>Rules.Now+Session.Second/60)
            {
                var gaze=f.Gaze-f.At;
                s.FaceE=gaze.x; s.FaceN=gaze.z; s.Act=Act.Talk;
            }
            else if(moved>.003f && s.Moving)
            {
                s.FaceE=displacement.x; s.FaceN=displacement.z;
            }
            f.Yaw=Turn(f,Mathf.Atan2(s.FaceE,s.FaceN)*Mathf.Rad2Deg);
            f.Rig.Take(s.Load ? Hold.Crate : s.Moving ? s.Act == Act.Water ? Hold.Bucket : Hold.Nothing : s.Act == Act.Hammer ? Hold.Hammer : s.Act == Act.Sweep ? Hold.Broom : s.Act == Act.Guard ? Hold.Spear : s.Act == Act.Water ? Hold.Bucket : s.Act == Act.Carry ? Hold.Crate : Hold.Nothing);
            bool seat = !s.Moving && s.Act == Act.Sit && s.Site != null && s.Site.Role == "bench"; Draw(f, s.Act, moved, false, seat);
        }
        void YieldRoom(Figure f,Routine.Sight sight,ref Vector3 at)
        {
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
            if(f.Blocked>.68f)
            {
                // Commit to one clear shoulder for a short time, even if a
                // neighbour changes direction halfway through passing.
                f.Detour=f.Sidestep<0?-.72f:.72f;
                f.Blocked=0;
            }
            if(sight.Moving)
            {
                foreach(var other in Figures)
                {
                    if(other==f || other.Hidden || other.Fresh || Mathf.Abs(other.At.y-f.At.y)>1.3f) continue;
                    // The route point has no elevation yet. Comparing its Y to
                    // the height of the street used to reject every neighbour.
                    var d=Flat(other.At-f.At);
                    if(d.sqrMagnitude>5) continue;
                    float need=Footpaths.Pass(Vector3.Dot(forward,d),Vector3.Dot(right,d),f.Sidestep);
                    if(Mathf.Abs(need)>Mathf.Abs(shift)) shift=need;
                }
                if(!view.flying && Mathf.Abs(view.At.y-view.clearance-f.At.y)<1.3f)
                {
                    var player=view.At-at;
                    float need=Footpaths.Pass(Vector3.Dot(forward,player),Vector3.Dot(right,player),f.Sidestep);
                    if(Mathf.Abs(need)>Mathf.Abs(shift)) shift=need;
                }
            }
            if(f.Detour!=0)
            {
                if(sight.Moving) f.Offset+=right*(Mathf.Sign(f.Detour)*step*1.45f);
                f.Detour=Mathf.MoveTowards(f.Detour,0,step);
            }
            f.Sidestep=Mathf.Clamp(shift,-.57f,.57f);
            // When behind the timetable, step across the stream before
            // catching up instead of driving straight into the same neighbour.
            float lag=-Vector3.Dot(forward,f.Offset);
            if(sight.Moving && lag>.5f)
            {
                float lateral=Vector3.Dot(right,f.Offset);
                float side=Mathf.Abs(lateral)>.12f?Mathf.Sign(lateral):Mathf.Sign(f.Sidestep);
                f.Offset+=right*(side*step*Mathf.Clamp01(1.45f-Mathf.Abs(lateral)));
            }
            f.Offset=Vector3.MoveTowards(f.Offset,right*f.Sidestep,step*.92f);
            at+=f.Offset;
        }

        float Level(Routine.Sight s, Vector3 at)
        {
            if (s.Site != null && sites.TryGetValue(s.Site.Id, out var b) && open.Contains(s.Site.Model)) { var d = b.transform.InverseTransformPoint(at); if (Mathf.Abs(d.x) < s.Site.Hx && Mathf.Abs(d.z) < s.Site.Hz + 0.1f) return b.transform.position.y + 0.13f; }
            return Surface(at);
        }

        void Main(Figure f, float pace)
        {
            var p = f.Person; f.Hidden = p.At == "road" && !p.Travelling; if (Active(f, !f.Hidden)) return;
            var target = Spot(p, out var look); Walk(f, target, look, pace, out bool there, out float moved); var at = p.Station; bool sleeping = there && p.Asleep && at != null && at.Can.Contains("sleep"), sitting = there && !p.Asleep && at != null && at.Can.Contains("sit"), busy = there && p.Working && !p.Waiting;
            var act = Act.Idle; if (busy && at != null) act = at.Can.Contains("shape") || p.Doing?.Recipe?.Id=="dig" ? Act.Hammer : at.Can.Contains("weave") ? Act.Weave : at.Can.Contains("write") ? Act.Study : at.Can.Contains("watch") ? Act.Guard : at.Can.Contains("heat") ? Act.Water : Act.Serve; else if (busy) act = Act.Serve; else if (there && !p.Asleep && p.Doing?.With != null && p.Doing.With.At == p.At && !p.Doing.With.Travelling) act = Act.Talk;
            f.Rig.Take(p.Travelling && Carrying(p) && Rules.CartLoad(p)==0 ? Hold.Crate : act == Act.Hammer ? Hold.Hammer : act == Act.Guard ? Hold.Spear : Hold.Nothing); Draw(f, act, moved, sleeping, sitting);
        }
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
            var c = f.Child; f.Hidden = c.Died != 0 || c.Campus != "" || !Rules.Places.TryGetValue("home:" + c.Home, out var home); if (Active(f, !f.Hidden)) return; int i = young.IndexOf(f); home = Rules.Places["home:" + c.Home];
            var escort = c.Minder == null ? null : main.Find(x => x.Id == c.Minder); var around = Quaternion.Euler(0, i * 137, 0) * Vector3.forward; Vector3 target, look; bool out_ = c.Activity == "Playing" || c.Activity == "Free time" || c.Activity == "Seeking help";
            if (escort != null && !escort.Hidden && !c.Activity.StartsWith("Sleep")) { target = escort.At + around * .9f; look = escort.At; }
            else if (out_) { target = InQuarter(home.X, home.Z + (home.Z > 0 ? -5.4f : 5.4f)) + around * 1.5f; look = target + around; } else { target = InQuarter(home.X, home.Z) + quarter.TransformVector(new Vector3((i % 3 - 1) * 1.3f, 0, i % 2 * 1.2f - .6f)); look = InQuarter(home.X, home.Z); }
            Walk(f, target, look, pace, out bool there, out float moved); bool asleep = there && c.Activity == "Sleeping"; f.Rig.Take(there && c.Activity == "Chores" ? Hold.Broom : Hold.Nothing);
            Draw(f, c.Activity == "Playing" ? Act.Play : c.Activity == "Studying" || c.Activity.StartsWith("Learning") ? Act.Study : c.Activity == "Chores" ? Act.Sweep : Act.Idle, moved, false, asleep);
        }

        // ---------- moving bodies ----------
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        float Turn(Figure f, float want) => f.Fresh ? want : Mathf.MoveTowardsAngle(f.Yaw, want, 420 * Time.deltaTime);
        bool Active(Figure f, bool on) { if (f.Rig.gameObject.activeSelf != on) f.Rig.gameObject.SetActive(on); if (!on) f.Fresh = true; return !on; }
        void Walk(Figure f, Vector3 target, Vector3 look, float pace, out bool there, out float moved)
        {
            var from = f.Fresh ? target : f.At; bool jump = f.Fresh || Flat(target - from).sqrMagnitude > 24 * 24; var way = jump ? target : Around(from, target); float reach = Mathf.Max(pace > 0 ? 2.2f : 0, pace * 1.7f) * Time.deltaTime;
            var next = jump ? target : from + Vector3.ClampMagnitude(Flat(way - from), reach); if (!jump) next = Aside(from, next, target); moved = jump ? 0 : Flat(next - from).magnitude; var face = moved > 0.004f ? next - from : look - next; face.y = 0;
            next.y = Surface(new Vector3(next.x, f.At.y != 0 && !jump ? f.At.y : world.Ground(next), next.z)); f.At = next; if (face.sqrMagnitude > 0.0004f) f.Yaw = Turn(f, Quaternion.LookRotation(face).eulerAngles.y); there = Flat(target - next).sqrMagnitude < 0.05f;
        }
        // Through the doorway, never through the wall.
        Vector3 Around(Vector3 from, Vector3 to)
        {
            foreach (var b in rooms.Values)
            {
                if (Flat(b.transform.position - from).sqrMagnitude > 900) continue; bool inside = b.Holds(new Vector3(from.x, b.FloorY, from.z)); if (inside == b.Holds(new Vector3(to.x, b.FloorY, to.z))) continue;
                var d = b.transform.InverseTransformPoint(from); if (Mathf.Abs(d.x) < 0.5f) return inside ? b.Doorway(1.2f) : Mathf.Abs(d.z - b.half.y) < 1.6f ? b.Doorway(-0.7f) : b.Doorway(0.9f); return b.Doorway(inside ? -0.8f : 0.9f);
            }
            return to;
        }
        // Steps round furniture instead of through it.
        Vector3 Aside(Vector3 from, Vector3 next, Vector3 target)
        {
            foreach (var o in objects)
            {
                if (!o.gameObject.activeSelf) continue; var d = Flat(next - o.transform.position); float r = 0.62f; if (d.sqrMagnitude > r * r || Flat(target - o.transform.position).sqrMagnitude < r * r) continue;
                var ahead_ = Flat(target - from).normalized; var side = Vector3.Cross(Vector3.up, ahead_); if (Vector3.Dot(side, d) < 0) side = -side; float step = Flat(next - from).magnitude; return from + (side * 0.85f + ahead_ * 0.35f).normalized * step;
            }
            return next;
        }
        void Draw(Figure f, Act act, float moved, bool lying, bool seated)
        {
            f.Fresh = false; f.T.SetPositionAndRotation(f.At, Quaternion.Euler(0, lying ? quarter.eulerAngles.y + 180 : f.Yaw, 0)); float dt = time.running && time.speedUp > 0 ? Time.deltaTime : 0; f.Rig.Pose(act, moved, lying, seated, dt);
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
        void Night(Vector3 eye, bool near)
        {
            float dark = Mathf.Clamp01(Mathf.Max(Mathf.InverseLerp(17.2f, 18.4f, time.hour), Mathf.InverseLerp(6.8f, 5.8f, time.hour))); if (lampGlass != null) lampGlass.SetColor("_EmissionColor", Color.white * Mathf.Lerp(0.12f, 2.4f, dark));
            foreach (var l in lights) { bool on = near && dark > 0.02f && l.range > 0; if (l.enabled != on) l.enabled = on; l.intensity = 9 * dark; } if (!near || dark < 0.02f) return; lampCheck -= Time.unscaledDeltaTime; if (lampCheck > 0) return; lampCheck = 0.4f;
            var at = transform.InverseTransformPoint(eye); var best = lamps.OrderBy(p => (p - at).sqrMagnitude).Take(lights.Count).ToArray(); for (int i = 0; i < lights.Count; i++) { bool use = i < best.Length; lights[i].range = use ? 13 : 0; if (use) lights[i].transform.localPosition = best[i]; }
        }

        // ---------- the player and the town ----------
        public void Choose(Figure f) { Chosen = f; chosen = f?.Id; }
        public void Say(string text) => Message = text;
        public Figure Find(string id) => Figures.Find(f => f.Id == id);
        public void Talk(Figure f)
        {
            if (f == null) return; Choose(f); if (f.Person != null) { Rules.Stop = f.Person.At == "road" || !Rules.Places.ContainsKey(f.Person.At) ? "gate" : f.Person.At; Message = f.Person.Travelling ? f.Person.First + " is on the way somewhere: " + TownPanel.Doing(f.Person) + "." : f.Person.Asleep ? f.Person.First + " is asleep." : Rules.Meet(f.Person, false); }
            else if (f.Child != null) Message = f.Name + ": " + (f.Child.Full < 40 ? "\"I am hungry.\"" : f.Child.Distress > 30 ? "\"I miss my family.\"" : "\"I am " + f.Child.Activity.ToLowerInvariant() + ".\""); else Message = f.Name + ": \"" + Words(f.Citizen, f.Sight) + "\"";
        }
        string Words(Citizen c, Routine.Sight s)
        {
            if(c.Hunger==0 && Rules.Rapport.ContainsKey(c.Id)) return "Thank you for the food. I remember you.";
            if (c.Hunger > 0) return "We have no food left at home. I have " + c.Coins + " copper."; if (c.Health < 50) return "I am not well."; if (c.GriefUntil > Rules.EstateRegion.Days) return "Somebody I loved died. Leave me be."; if (c.Age < 12) return "I am " + s.Doing + "!"; if (c.Debt > 0) return "I still owe " + c.Debt + " copper. I am " + s.Doing + "."; if (!string.IsNullOrEmpty(c.Purpose) && c.Agenda.Count > 0) return "I mean to " + c.Purpose.ToLowerInvariant() + ". Next: " + c.Agenda[0] + "."; return "Good day. I am " + s.Doing + ".";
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
            var owner = Rules.Things.Find(x => x.Place == "forge" && x.Can.Contains("shape"))?.Owner; var thief = Chosen?.Person; if (owner == null || thief == null || thief == owner) { Message = "Choose one of the other eleven first. They will be the thief."; return; }
            Message = Rules.Take(thief, owner, "tool", 1) ? thief.First + " has " + owner.First + "'s tool. " + owner.First + " does not know yet." : "There is no tool in the chest to steal.";
        }
        /// <summary>Runs a copy of the estate forward to find when this person next works on somebody's order, then opens the same story shortly before it.</summary>
        public void NextWork(string first)
        {
            if (ahead != null) return; string file = System.IO.Path.Combine(Application.temporaryCachePath, "looking-ahead-land.save"); Session.Save(file); string id = Rules.People.Find(p => p.First == first).Id; arrival = first + " is about to work on an order."; Message = "Looking ahead...";
            ahead = Task.Run(() =>
            {
                var s = LandSession.Load(file); int start = s.Town.Now, moment = -1; while (s.Town.Now < start + 20 * World.Day && moment < 0) { s.AdvanceMicros(60000000); var p = s.Town.ById[id]; var o = p.Working && p.Station != null && p.Doing != null && p.Doing.Verb == "make" ? p.Doing.Promise : null; if (o != null && o.Kind == "goods" && o.To != null && s.Town.Now > start + 5 && p.LegStart >= s.Town.Now - 1 && p.Phase == 0) moment = s.Town.Now - 4; }
                if (moment < 0) return null; s = LandSession.Load(file); s.AdvanceMicros(60000000L * (moment - start)); return s;
            });
        }
    }
}
