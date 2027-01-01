using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    // One lasting record for every resident of the settlements around you. Nobody is thrown away and made again: a person near you wears a full body, the same person
    // further off is drawn by the crowd in exactly the same spot. People come into view and leave it only through a door, or where you cannot see it happen.
    public sealed partial class LivingTown
    {
        public sealed class Walker
        {
            public Citizen Who; public int Look; public float Size, Pace; public Routine.Sight Sight; public Figure Body;
            /// <summary>Out: the plan says this person can be seen. Shown: they are.</summary>
            public bool Known, Out, Shown, Inside; public float Due = -1; public Vector3 At; public Vector3 Offset; public bool Grounded, Off; public Vector3 Trod; // At is a true position, Trod the last spot whose height was looked up
        }
        public sealed class Folk
        {
            public string Area; public Routine Routine; public readonly List<Walker> All = new List<Walker>(); public readonly Dictionary<string, Walker> ById = new Dictionary<string, Walker>();
            public int Day = -1; public bool Ready; internal float Last = -1; internal Citizen[] Census;
        }
        readonly Dictionary<string, Folk> folks = new Dictionary<string, Folk>(); readonly List<Walker> close = new List<Walker>(); readonly HashSet<Walker> chosenClose = new HashSet<Walker>(); float nextBodies; int beat; Plane[] frame = new Plane[6]; Vector3 eyeAt, eyeWay;
        /// <summary>Everybody the crowd or a full body is showing right now.</summary>
        public IEnumerable<Folk> Folks => folks.Values;
        /// <summary>False while the people of the place you are in are still being woken up.</summary>
        public bool Woken => Session != null && (!Near || folks.TryGetValue(Area, out var f) && f.Ready);

        Folk FolkOf(string area)
        {
            var r = RoutineOf(area); if (folks.TryGetValue(area, out var f) && f.Routine == r) return f; if (f != null) Leave(area); folks[area] = f = new Folk { Area = area, Routine = r }; return f;
        }
        void Leave(string area) { if (!folks.TryGetValue(area, out var f)) return; foreach (var w in f.All) Undress(w); folks.Remove(area); }
        void Undress(Walker w)
        {
            if (w.Body == null) return; var left = Flat(w.Body.At - (w.At - world.Origin)); // the plain figure takes over on the very spot
            w.Offset = !w.Sight.Indoors && !w.Body.Fresh && left.sqrMagnitude < 6 ? left : w.Body.Offset; citizens.Remove(w.Body.Id); if (Chosen == w.Body) { Chosen = null; } Release(w.Body); w.Body = null;
        }
        void Roll(Folk f, int today)
        {
            f.Day = today; f.Ready = false; var alive = new HashSet<string>(); foreach (var c in f.Routine.People)
            {
                alive.Add(c.Id); if (!f.ById.TryGetValue(c.Id, out var w)) { f.ById[c.Id] = w = new Walker { Look = Look(c) }; f.All.Add(w); } w.Who = c; w.Size = Build(c.Id, c.Age); if (w.Body == null) w.Look = Look(c); w.Pace = (Hash01(c.Id) * 7) % 1; w.Due = -1;
            }
            for (int i = f.All.Count - 1; i >= 0; i--) if (!alive.Contains(f.All[i].Who.Id)) { Undress(f.All[i]); f.ById.Remove(f.All[i].Who.Id); f.All.RemoveAt(i); }
        }
        static float Hash01(string id) { uint h = 2166136261; foreach (char c in id) h = unchecked((h ^ c) * 16777619); return (h ^ h >> 15) % 1000 / 1000f; }

        /// <summary>True when the camera could see somebody standing here.</summary>
        bool InView(Vector3 at, float margin = 1.5f)
        {
            at.y += 1; for (int i = 0; i < 4; i++) if (frame[i].GetDistanceToPoint(at) < -margin) return false; return true;
        }
        void Look()
        {
            var cam = Camera.main; if (cam == null) return; eyeAt = cam.transform.position; eyeWay = cam.transform.forward; GeometryUtility.CalculateFrustumPlanes(cam, frame); beat++;
        }
        /// <summary>Whether somebody may appear or disappear at this spot without it being seen.</summary>
        bool Unnoticed(Vector3 at) { float d = (at - eyeAt).sqrMagnitude; return d > 420 * 420 || d > 9 && !InView(at, 3); }

        /// <summary>Moves everybody of one settlement to where they are at this minute.</summary>
        void Live(Folk f, float minute, bool here)
        {
            int today = Rules.Now / World.Day; if (f.Day != today) Roll(f, today);
            // Plans for the day are made a few at a time, early risers first. While the picture waits for you behind the curtain there is no need to be gentle.
            bool first = f.Last < 0; if (!f.Ready) { Routine.Cores = Curtain ? System.Environment.ProcessorCount - 1 : System.Environment.ProcessorCount / 2; f.Ready = f.Routine.PlanAll(today); }
            if (first && !f.Ready) return;
            // After a skip in time everybody is simply where the new hour finds them.
            float gap = minute - f.Last; bool jump = first || f.Last > minute + 1 && f.Last < World.Day - 30 || gap > Mathf.Max(3, Time.deltaTime * (time.running ? time.Rate * time.speedUp / 60 : 0) * 4 + 1); f.Last = minute;
            var centre = new Vector3(f.Routine.Plan.CentreE, 0, f.Routine.Plan.CentreN); var origin = world.Origin; bool known = here ? true : Settlement.Open.ContainsKey(f.Area);
            var plan = f.Routine; int stretch = time.speedUp > 3 ? 1 : 3; float edge = 4 + Mathf.Min(30, .5f * time.speedUp); int count = f.All.Count; for (int i = 0; i < count; i++)
            {
                var w = f.All[i]; bool still = w.Known && !jump && w.Due > minute; var at = w.At - origin; bool watched = w.Body != null || w.Known && InView(at, edge);
                // Whoever walks far away moves less than a pixel in a frame, so their next step is worked out every second to eighth picture.
                int every = 1; if (watched && w.Body == null && !jump && w.Sight.Moving) { float off = (at - eyeAt).sqrMagnitude; every = off < 65 * 65 ? 1 : off < 150 * 150 ? Mathf.Min(2, stretch) : off < 330 * 330 ? Mathf.Min(4, stretch + 1) : stretch * 2; }
                if (every == 1 || (i + beat) % 13 == 0) if (!w.Known || jump || (i + beat) % 13 == 0) w.Off = Gone(w.Who);
                if (!still && (i + beat) % every == 0)
                {
                    // Behind your back and far away nobody needs every single step.
                    if (w.Known && !jump && !watched && (i + beat) % 9 != 0) continue; if (!plan.Planned(w.Who, today)) { if (jump) w.Shown = false; continue; }
                    w.Sight = plan.See(w.Who, today, minute); float until = plan.Settled(w.Who, today, minute); w.Due = until < 0 ? -1 : until; bool was = w.Inside, lost = !w.Known || jump || !watched; w.Inside = Unseen(w.Sight); w.Known = true;
                    // Whoever is off the screen still needs the height of the ground there, or nobody would notice them coming back into view.
                    var to = centre + new Vector3(w.Sight.E, 0, w.Sight.N); to.y = lost ? world.Ground(to - origin) + origin.y : w.At.y; w.At = to; at = to - origin; float gone = (to.x - w.Trod.x) * (to.x - w.Trod.x) + (to.z - w.Trod.z) * (to.z - w.Trod.z); if (lost || gone > (every == 1 ? .04f : 1)) w.Grounded = false; bool through = was != w.Inside; w.Out = !w.Inside;
                    if (through && w.Out == !w.Shown && !w.Off) w.Shown = w.Out;      // through the door
                }
                bool want = w.Out && !w.Off; if (jump) w.Shown = want; else if (want != w.Shown && (w.Inside || Unnoticed(at))) w.Shown = want && !w.Inside;
                if (!w.Shown) continue;
                // Far off too, whoever is talking stands with the one they talk to.
                Walker mate = null; if (w.Body == null && !w.Sight.Moving && !w.Sight.Indoors && !w.Sight.Seated && Rules.EstateRegion.Talking(w.Who, minute) && f.ById.TryGetValue(w.Who.TalkWith, out mate) && (mate.Sight.Moving || mate.Sight.Indoors || !mate.Known || (mate.At - w.At).sqrMagnitude > 81)) mate = null;
                if (mate != null && !Fixed(w.Sight.Act)) { var apart = Flat(mate.At - w.At); float d = apart.magnitude; if (d > 1.15f) { w.Offset = Vector3.MoveTowards(w.Offset, apart / d * ((d - 1.15f) * (Fixed(mate.Sight.Act) ? 1 : .5f)), Time.deltaTime); w.Grounded = false; } }
                else if (w.Body == null && w.Offset != Vector3.zero) { w.Offset = Vector3.MoveTowards(w.Offset, Vector3.zero, Time.deltaTime * .35f); w.Grounded = false; }
                if (w.Body != null || !InView(at, 2)) continue;
                var spot = at + w.Offset; if (!w.Grounded || (i + beat) % 47 == 0) { w.At.y = (here ? Level(w.Sight, spot) : Far(f, w.Sight, spot, known)) + origin.y; w.Grounded = true; w.Trod = w.At; } spot.y = w.At.y - origin.y;
                float far = (spot - eyeAt).sqrMagnitude; if (far > 900 * 900 || w.Sight.Lying && !w.Sight.Moving) continue;
                float e = w.Sight.FaceE, n = w.Sight.FaceN; var act = w.Sight.Act; if (mate != null && act != Act.Sit && act != Act.Play) { var to = Flat(mate.At + mate.Offset - w.At - w.Offset); float d = to.magnitude; if (d > .1f) { e = to.x / d; n = to.z / d; } if (act != Act.Serve) act = Act.Talk; }
                crowdArt.Add(far > 60 * 60, w.Look, spot, e, n, w.Size, w.Sight.Moving, w.Sight.Moving ? minute * World.MetresPerMinute + w.Pace : w.Pace * 13 + (int)(minute * (mate != null ? 2.5f : .4f) + w.Pace * 9), w.Sight.Seated && !w.Sight.Moving ? Act.Sit : act);
            }
        }
        /// <summary>True while a fast clock has to wait, because the new day of the people around you, or of too much of the estate, is still being worked out.</summary>
        public bool Waking
        {
            get
            {
                var everyday = Session?.Town.EstateRegion.Everyday; if (everyday == null || Session != time.Session) return false; int now = Rules.Now % World.Day;
                return Near && !daysReady || !everyday.Ready && now - Rules.EstateRegion.Lived > 45;
            }
        }
        bool Gone(Citizen c) => !Rules.EstateRegion.About(c) || Session.Away(c.Id);
        float Far(Folk f, Routine.Sight s, Vector3 at, bool known)
        {
            if (s.Piece >= 0) return OnWall(s); if (s.Above > 0 && s.Site != null && Settlement.Open.TryGetValue(f.Area, out var near) && near.Sites.TryGetValue(s.Site.Id, out var vaulted) && vaulted != null) return Above(vaulted.transform, s); float y = world.Footing(at); if (known && s.Site != null && TownPlan.OpenSided(s.Site.Model) && Settlement.Open.TryGetValue(f.Area, out var place) && place.Sites.TryGetValue(s.Site.Id, out var b) && b != null) { var d = b.transform.InverseTransformPoint(at); if (Mathf.Abs(d.x) < s.Site.Hx && Mathf.Abs(d.z) < s.Site.Hz + .1f) y = b.transform.position.y + .13f; } return y;
        }

        /// <summary>Gives the nearest people full bodies. They step into them exactly where they already were.</summary>
        void Dress(Folk f, Vector3 centre)
        {
            nextBodies -= Time.unscaledDeltaTime; if (nextBodies > 0) return; nextBodies = .12f; close.Clear(); float reach = sight * sight; var origin = world.Origin;
            foreach (var w in f.All)
            {
                bool room = w.Known && w.Inside && w.Sight.Site != null && lodgings.ContainsKey(w.Sight.Site.Id) && f.Routine.Home(w.Who) == w.Sight.Site && !Gone(w.Who); if (!w.Shown && !room && !(w.Body != null && w.Body.Id == chosen)) { if (w.Body != null) Undress(w); continue; }
                float d = Flat(w.At - origin - centre).sqrMagnitude; if (w.Body != null) d *= .8f; if (d < reach || w.Body != null && w.Body.Id == chosen) close.Add(w);
            }
            if (close.Count > crowd) { close.Sort((a, b) => Flat(a.At - origin - centre).sqrMagnitude.CompareTo(Flat(b.At - origin - centre).sqrMagnitude)); for (int i = crowd; i < close.Count; i++) if (close[i].Body != null && close[i].Body.Id != chosen) Undress(close[i]); close.RemoveRange(crowd, close.Count - crowd); }
            chosenClose.Clear(); foreach (var w in close) chosenClose.Add(w); foreach (var w in f.All) if (w.Body != null && !chosenClose.Contains(w) && w.Body.Id != chosen) { float d = Flat(w.At - origin - centre).sqrMagnitude; if (d > reach * 1.3f) Undress(w); }
            foreach (var w in close)
            {
                if (w.Body != null) continue; var body = New(w.Who.Id, w.Who.Name, w.Look, w.Size); body.Citizen = w.Who; body.Walker = w; body.Sight = w.Sight; w.Body = body; citizens[w.Who.Id] = body;
                if (w.Inside) continue; body.Offset = w.Offset; body.At = w.At - origin + w.Offset; if (!w.Grounded) body.At.y = Level(w.Sight, body.At); body.Yaw = Mathf.Atan2(w.Sight.FaceE, w.Sight.FaceN) * Mathf.Rad2Deg; body.T.SetPositionAndRotation(body.At, Quaternion.Euler(0, body.Yaw, 0)); body.Fresh = false;
            }
            Refer();
        }
        /// <summary>Everybody nearby, in the settlement you are in and in those you can see from it.</summary>
        void Everybody(Vector3 focus, float minute)
        {
            if (!crowdArt.Ready(folk)) return; Rules.EstateRegion.Everyday?.Hurry(Area); if (Near) { var f = FolkOf(Area); Live(f, minute, true); using (dressMark.Auto()) if (f.Last >= 0) Dress(f, focus); daysReady = f.Ready; }
            int waking = 0; foreach (var id in beside) { if (!folks.ContainsKey(id) && waking++ > 0) continue; Live(FolkOf(id), minute, false); }
            foreach (var gone in folks.Keys.Where(k => k != Area && !beside.Contains(k)).ToList()) Leave(gone);
        }

        // ---------- keeping bodies out of solid things ----------
        /// <summary>Lets a body leave its route only as far as there is room.</summary>
        void Hem(Figure f)
        {
            var map = Routine.Streets.Map; var c = world.True(Vector3.zero) - new Vector3(Plan.CentreE, 0, Plan.CentreN); float e = f.At.x + c.x, n = f.At.z + c.z; if (map.Clear(e, n)) return; var s = f.Sight; if (Footpaths.Doorway(s.Site, e, n, false)) return;
            float de = e - s.E, dn = n - s.N, reach = Mathf.Sqrt(de * de + dn * dn); if (reach < .02f) return; float good = 0; for (float t = .1f; t < reach; t += .1f) { if (!map.Clear(s.E + de * t / reach, s.N + dn * t / reach)) break; good = t; }
            f.At.x = s.E + de * good / reach - c.x; f.At.z = s.N + dn * good / reach - c.z;
        }
        /// <summary>The next point to walk to on the way to a target, round furniture, stalls and walls.</summary>
        Vector3 Next(Figure f, Vector3 from, Vector3 target)
        {
            if (!InCity) return target; var map = Routine.Streets.Map; var o = world.Origin; float e = from.x + o.x, n = from.z + o.z, te = target.x + o.x, tn = target.z + o.z; if (map.Line(e, n, te, tn)) { f.Way = null; return target; }
            if (f.Way == null || (f.Goal - new Vector2(te, tn)).sqrMagnitude > .5f * .5f)
            {
                f.Goal = new Vector2(te, tn); bool Free(float x, float z) => TownPlan.Gap(x, z, te, tn) < .95f || TownPlan.Gap(x, z, e, n) < .8f; f.Way = map.Find(e, n, te, tn, (x, z) => Plan.NearWater(x, z, .5f) && !OnBridge(x, z), Free) ?? new List<float[]>(); f.Step = 0;
            }
            while (f.Step < f.Way.Count && TownPlan.Gap(e, n, f.Way[f.Step][0], f.Way[f.Step][1]) < .16f) f.Step++;
            while (f.Step + 1 < f.Way.Count && map.Line(e, n, f.Way[f.Step + 1][0], f.Way[f.Step + 1][1])) f.Step++;
            return f.Step < f.Way.Count ? new Vector3(f.Way[f.Step][0] - o.x, 0, f.Way[f.Step][1] - o.z) : target;
        }
        bool OnBridge(float e, float n) { if (bridge == null) return false; var d = bridge.InverseTransformPoint(new Vector3(e, 0, n) - world.Origin); return Mathf.Abs(d.x) < 3 && Mathf.Abs(d.z) < 31; }
    }
}
