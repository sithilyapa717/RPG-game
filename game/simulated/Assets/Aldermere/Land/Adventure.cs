using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>
    /// You, in the world: fighting, workings, going into ruins and falling. The rules decide every result, this only shows it and listens to the keys.
    /// Left mouse strikes (hold for a heavy blow), Q dodges, 1 to 9 are workings, Z settles a creature, X wakes a legendary weapon, E does what the prompt says.
    /// </summary>
    [DefaultExecutionOrder(25)]
    public sealed partial class Adventure : MonoBehaviour
    {
        public static Adventure Current { get; private set; }
        public Carriage carriage; public LandWorld World => carriage.world; public DayCycle Time_ => carriage.time; public Hero Hero => carriage.walker.hero; public LandSession Session { get; private set; } public Journey You => Session?.You; public JourneyHud Hud { get; private set; }
        public Vector3 Feet => Hero.transform.position; public RuinRooms Inside { get; private set; } public Vector3 Outside { get; private set; } float outsideYaw;
        public readonly List<Creature> Creatures = new List<Creature>(); public bool Stopped => Hud == null || Hud.Showing || !Time_.running; public bool Fighting => Inside != null || threat > 0 || trial > 0;
        public Creature Facing { get; private set; } public string Prompt { get; private set; } = ""; public float FallLeft { get; private set; } public string Working { get; private set; } = "";
        Transform den; Vector3 origin; float look, threat, held, swing, breath, safe, guard, parry, slow, dodge, unseen, settle, work, trial, trialBeat; int hits, dodged; bool trialHit, helper, heavy; Transform weapon; string holding; Light mote; LivingTown.Figure rescuer; float rescue; StorySpot spot; RuinRooms.Spot inner; SealedWay way; float lastCheck = -999; GameObject ring;
        string Checkpoint => System.IO.Path.Combine(Application.persistentDataPath, "land-v5-checkpoint.save");

        void Awake() { Current = this; den = new GameObject("Creatures").transform; var l = new GameObject("Lantern mote"); mote = l.AddComponent<Light>(); mote.type = LightType.Point; mote.range = 16; mote.intensity = 7; mote.color = new Color(.75f, .9f, 1); mote.enabled = false; var h = new GameObject("Journey panel"); Hud = h.AddComponent<JourneyHud>(); Hud.game = this; }
        void OnDestroy() { if (Current == this) Current = null; Hero.Held = false; }
        public void Say(string text) { said = Time.unscaledTime; if (LivingTown.Current != null) LivingTown.Current.Say(text); } float said = -99;
        /// <summary>Small talk of the street waits while something concerns you.</summary>
        public static bool Busy => Current != null && Current.You != null && (Time.unscaledTime - Current.said < 7 || Current.Fighting || Current.Stopped);
        static readonly Key[] digits = { Key.Digit1, Key.Digit2, Key.Digit3, Key.Digit4, Key.Digit5, Key.Digit6, Key.Digit7, Key.Digit8, Key.Digit9 };

        void Join(LandSession s)
        {
            Session = s; foreach (var c in Creatures) if (c != null) Destroy(c.gameObject); Creatures.Clear(); if (Inside != null) Leave(false); if (World.Map != null) { LandSession.Survey(World.Map.Places.Values.ToDictionary(p => p.Id, p => new[] { p.At.x, p.At.z })); LandSession.Call(World.Map.Places.Values.ToDictionary(p => p.Id, p => p.Name)); } s.BeginJourney(System.IO.Path.Combine(Application.streamingAssetsPath, "Estate")); origin = World.Origin; threat = trial = work = 0; rescuer = null; FallLeft = 90; Hud.Close(); if (!System.IO.File.Exists(Checkpoint) || lastCheck < 0) Keep();
        }
        /// <summary>Tells the rules where every place lies. Must happen before a loaded game moves on.</summary>
        public static void Prepare(LandWorld world) { LandSession.Survey(world.Map.Places.Values.ToDictionary(p => p.Id, p => new[] { p.At.x, p.At.z })); LandSession.Call(world.Map.Places.Values.ToDictionary(p => p.Id, p => p.Name)); Lore.Load(System.IO.Path.Combine(Application.streamingAssetsPath, "Estate")); }

        void Update()
        {
            if (carriage == null || Time_.Session == null || World.Map == null || Hero == null) return; if (Session != Time_.Session) Join(Time_.Session); if (You == null) return; Prompt = "";
            if (World.Origin != origin) { var by = World.Origin - origin; origin = World.Origin; if (!den.gameObject.scene.isLoaded) return; foreach (var c in Creatures) if (c != null) c.Slid(by); }
            latched = Mathf.Min(drains[0], drains[1]) - Time.time;
            float dt = Mathf.Min(Time.deltaTime, .05f); Hero.Held = Hud.Showing || You.Down > 0; bool here = Hero.Here && carriage.Road == null; look -= Time.unscaledDeltaTime; if (look <= 0) { look = .4f; if (here || Inside != null) Around(); Session.Restore(); } Dressed(); Lights();
            if (!here) return; if (You.Down > 0) { Fallen(dt); return; } if (Stopped) return; Timers(dt); var k = Keyboard.current; var m = Mouse.current; if (k == null || m == null) return; Aimed();
            if (work > 0) { Hoisting(dt); if (k.wKey.isPressed || k.sKey.isPressed || k.aKey.isPressed || k.dKey.isPressed) { work = 0; Working = ""; Say("You let go. The work already done stays done."); } return; }
            if (k.qKey.wasPressedThisFrame && dodge <= 0 && Session.Exert(You.Can("Flail Check") ? 13 : 18)) { dodge = .38f; breath = 1; safe = Mathf.Max(safe, .36f); Hero.Dash(11, .3f); }
            if (Fighting || Facing != null) { if (m.leftButton.isPressed && !TownHud.Over) held += dt; if (m.leftButton.wasReleasedThisFrame && held > 0) { bool big = held > .35f; held = 0; if (swing <= 0) Strike(big); } if (!m.leftButton.isPressed) held = 0; }
            for (int i = 0; i < digits.Length; i++) if (k[digits[i]].wasPressedThisFrame) Cast(Lore.Workings[i].Name); if (k.xKey.wasPressedThisFrame) Special(); Settling(k.zKey.isPressed, dt); Nearby(); if (k.eKey.wasPressedThisFrame) Do();
        }
        void Timers(float dt)
        {
            breath -= dt; if (breath <= 0) Session.Breathe(dt); swing -= dt; safe -= dt; guard -= dt; parry -= dt; dodge -= dt; unseen -= dt; slow -= dt; threat -= dt; if (Creatures.Any(c => c != null && c.Threat)) threat = 4; bool wet = Inside != null && Inside.Wet(Feet); Hero.Slow = slow > 0 ? .4f : wet ? You.Can("Wring") ? .75f : .5f : 1; if (trial > 0) Trial(dt);
        }
        void Lights() { bool on = You.MoteUntil > Session.Town.Now; if (mote.enabled != on) mote.enabled = on; if (on) mote.transform.position = Feet + Vector3.up * 2.4f; }

        // ---------- creatures around you ----------
        void Around()
        {
            Creatures.RemoveAll(c => c == null); if (Inside != null) return; var at = World.True(Feet); foreach (var b in You.Beasts.Values)
            {
                if (b.Ruin != "" || b.Asleep) continue; float d = LandSession.Apart(b.E, b.N, at.x, at.z); var body = Creatures.Find(c => c.Beast == b); if (body != null) { if (d > 460) { Creatures.Remove(body); Destroy(body.gameObject); } else if (b.Gone != 0 && body.State != Creature.Mood.Down) body.Fall(); continue; } if (b.Gone != 0 || d > 340) continue;
                var p = new Vector3(b.E, 0, b.N) - World.Origin; p.y = World.Footing(p); Creatures.Add(Creature.Make(this, b, p, default, false)); Creatures[Creatures.Count - 1].transform.SetParent(den, true);
            }
        }
        public bool Reachable(Creature c) => Hero.Here && You.Down == 0 && unseen <= 0 && work >= 0 && (Inside == null || SameRoom(c)) && carriage.Road == null;
        bool SameRoom(Creature c) { var f = Feet; var r = c.Room; return r.width <= 0 || f.x > r.xMin - 1.2f && f.x < r.xMax + 1.2f && f.z > r.yMin - 1.2f && f.z < r.yMax + 1.2f; }
        public void Warn(Creature c)
        {
            if (Time_.speedUp > 1) Time_.speedUp = 1; Session.Disturb(); threat = 6; var k = c.Kind; Say("The " + k.Name.ToLowerInvariant() + ": " + k.Warning + ".   Hold Z to try: " + k.Response + ".");
        }
        /// <summary>The creature you are looking at, close enough to hit or calm.</summary>
        void Aimed()
        {
            Creature best = null; float score = float.MaxValue; var ahead = Quaternion.Euler(0, Hero.Yaw, 0) * Vector3.forward; foreach (var c in Creatures) { if (c == null || c.State == Creature.Mood.Down || c.Beast.Calm) continue; var d = c.transform.position - Feet; if (Mathf.Abs(d.y) > 4) continue; d.y = 0; float far = d.magnitude - c.Reach; if (far > 24) continue; float s = far + Vector3.Angle(ahead, d) * .08f; if (s < score) { score = s; best = c; } } Facing = best;
        }
        void Strike(bool big)
        {
            if (!Session.Exert(big ? 24 : 10)) { Say("You are out of breath."); return; } breath = 1; swing = big ? .75f : .42f; heavy = big; Hero.rig.Swing(big ? .6f : .36f, big); float reach = 2.3f, turn = Hero.Yaw; if (Facing != null) { var to = Flat(Facing.transform.position - Feet); if (to.magnitude < reach + Facing.Reach + 1.2f && to.sqrMagnitude > .01f) turn = Quaternion.LookRotation(to).eulerAngles.y; } var ahead = Quaternion.Euler(0, turn, 0) * Vector3.forward; Hero.Face(turn); if (trial > 0 && spot0 != null && (spot0.position - Feet).magnitude < 3) hits += big ? 2 : 1;
            foreach (var c in Creatures.ToList()) { if (c == null || c.State == Creature.Mood.Down) continue; var d = c.transform.position - Feet; if (Mathf.Abs(d.y) > 2.5f * c.Size) continue; d.y = 0; if (d.magnitude > reach + c.Reach || Vector3.Angle(ahead, d) > 62) continue; int n = Session.Strike(big); if (c.Beast.Id == "Sexton") n = latched > 0 ? n * 2 : n / 3; c.Take(n, big, d.normalized * (big ? .7f : .25f), "fought"); Hud.Hit(c, n); threat = 6; }
        }
        /// <summary>A creature's blow reached you.</summary>
        public void Struck(Creature c, int damage, Vector3 from)
        {
            if (safe > 0) return; var side = from - Feet; side.y = 0; bool front = Vector3.Angle(Quaternion.Euler(0, Hero.Yaw, 0) * Vector3.forward, side) < 75; if (guard > 0 && front) { guard = 0; Say("The guard turns the blow."); return; } if (parry > 0 && front) { parry = 0; c.Take(15, true, -side.normalized * -1, "outfought"); Say("Iron rings. The blow goes back where it came from."); return; } Hurt(damage, "The " + c.Kind.Name.ToLowerInvariant() + " hits you.", 0); if (side.sqrMagnitude > .01f) Hero.Shove(-side.normalized * 4);
        }
        public void Hurt(int amount, string text, float slowed)
        {
            if (safe > 0 || You.Down > 0) return; int n = Session.Harm(amount); safe = .5f; slow = Mathf.Max(slow, slowed); settle = Mathf.Max(0, settle - 1.2f); if (work > 0) { work = 0; Working = ""; } Hud.Flash(); if (n > 0) Say(text + " " + n + " damage."); if (You.Down > 0) { FallLeft = 90; rescuer = null; rescue = 0; trial = 0; Hero.rig.Swing(0, false); foreach (var c in Creatures) if (c != null && c.State != Creature.Mood.Down) c.Scare(20); }
        }
        void Settling(bool on, float dt)
        {
            var c = Facing; if (!on || c == null || (c.transform.position - Feet).magnitude > 8 + c.Reach) { settle = Mathf.Max(0, settle - dt); if (Working.StartsWith("Trying")) Working = ""; return; } if (c.Beast.Id == "Sexton" && latched <= 0) { Say("Both drains have to be open before the tongue comes free."); settle = 0; return; }
            settle += dt; float need = 2.5f + c.Kind.Rank * .8f; if (You.Can("Horse Calm")) need *= .7f; Working = "Trying: " + c.Kind.Response + "   " + Mathf.RoundToInt(Mathf.Clamp01(settle / need) * 100) + "%"; if (settle < need) return; settle = 0; Working = ""; Say(Session.Settle(c.Beast)); c.Settled(); if (c.Beast.Id == "Sexton") Hud.Tell("The bell is quiet", "You lift the command tongue out of its cradle. The Sexton folds its arms and stands like any other machine. A whole tongue makes a shared repair cheap, if anybody asks for one.");
        }

        // ---------- workings ----------
        void Cast(string name)
        {
            string place = Inside != null ? Inside.Ruin.Id : LivingTown.Current != null ? LivingTown.Current.Area : ""; string context = place + (threat > 0 ? " danger" : ""); var ahead = Quaternion.Euler(0, Hero.Yaw, 0) * Vector3.forward; float cone = 24 + Session.Aim(name);
            IEnumerable<Creature> Front(float reach, float half) => Creatures.Where(c => c != null && c.State != Creature.Mood.Down && (c.transform.position - Feet).magnitude < reach + c.Reach && Vector3.Angle(ahead, Flat(c.transform.position - Feet)) < half).OrderBy(c => (c.transform.position - Feet).sqrMagnitude).ToList();
            if (name == "Reedbind" && Inside != null) { Say("Stone gives the reeds nothing to hold."); return; } RuinRooms.Trap trap = Inside == null ? null : Inside.Traps.Where(t => !t.Braced && (name == "Timber brace" ? t.Kind == "rocks" || t.Kind == "beam" : t.Kind == "water")).OrderBy(t => (t.Area.center - new Vector2(Feet.x, Feet.z)).magnitude).FirstOrDefault(); if (name == "Timber brace" && (trap == null || (trap.Area.center - new Vector2(Feet.x, Feet.z)).magnitude > 8)) { if (Session.You.Can(name)) { Say("Nothing here needs bracing."); return; } }
            string no = Session.Cast(name, context); if (no != null) { Say(no); return; } Hero.rig.Swing(.45f, false); Hud.Glow(name); switch (name)
            {
                case "Lantern mote": Say("A small light wakes above you."); break;
                case "Hearthspark": { int n = 0; foreach (var c in Front(7, 50)) if (c.Kind.Pool == "vitality" && c.Kind.Rank < 4) { c.Scare(7); n++; } Say(n > 0 ? "The sparks drive it back." : "Sparks jump and die."); break; }
                case "Sounding": Sense(700); break;
                case "Gale stroke": foreach (var c in Front(7, cone)) { c.Take(4, true, ahead * 4.5f / Mathf.Max(1, c.Size), "blew over"); Hud.Hit(c, 4); } threat = 5; Say("The air leaps forward."); break;
                case "Reedbind": { var c = Front(12, Session.Aim(name) + 6).FirstOrDefault(); if (c != null) { c.Rooted = 2 + You.Skill(name) / 50f; Say("Reeds hold the " + c.Kind.Name.ToLowerInvariant() + "."); } else Say("The reeds close on nothing."); break; }
                case "Turning guard": guard = 8; Say("The clasp hums. It will turn one blow."); break; case "Iron echo": parry = .7f; break; case "Timber brace": trap.Braced = true; Say("The joint holds. It will hold until dawn."); break; case "Stillwater": if (trap != null) { trap.Braced = true; Say("The water lies down."); } else Say("The water here is only water."); break;
            }
        }
        static Vector3 Flat(Vector3 v) { v.y = 0; return v; }
        /// <summary>Feels for hollow ground, iron and warm bodies.</summary>
        void Sense(float reach)
        {
            if (Inside != null) { var r = Inside.Spots.Where(s => s.Id == "lever" && !Inside.State.Open || s.Id == "prize").OrderBy(s => (Inside.World(s) - Feet).sqrMagnitude).FirstOrDefault(); Say(r == null ? "Everything here rings dull." : "Something rings " + Way(Inside.World(r) - Feet) + "."); return; } var at = World.True(Feet); int n = 0; foreach (var b in You.Beasts.Values) if (b.Ruin == "" && b.Gone == 0 && !b.Heard && !b.Asleep && LandSession.Apart(b.E, b.N, at.x, at.z) < reach) { b.Heard = true; n++; } foreach (var d in Lore.Ruins.Values) if (!Session.State(d.Id).Heard && LandSession.Apart(d.E, d.N, at.x, at.z) < reach * 2) { Session.State(d.Id).Heard = true; n++; } Say(n == 0 ? "The ground rings solid." : "Something answers. Look at your compass.");
        }
        public string Way(Vector3 d) { float a = Mathf.DeltaAngle(Hero.Yaw, Quaternion.LookRotation(Flat(d) + Vector3.forward * .001f).eulerAngles.y); return Mathf.Abs(a) < 35 ? "ahead of you" : Mathf.Abs(a) > 145 ? "behind you" : a > 0 ? "to your right" : "to your left"; }
        void Special()
        {
            string w = You.Weapon; if (!Lore.Ruins.Values.Any(d => d.FindKind == "legendary" && d.Find == w)) return; string no = Session.Wake(w); if (no != null) { Say(no); return; } Hero.rig.Swing(.6f, true); Hud.Glow(w); var ahead = Quaternion.Euler(0, Hero.Yaw, 0) * Vector3.forward; List<Creature> Near(float r) => Creatures.Where(c => c != null && c.State != Creature.Mood.Down && (c.transform.position - Feet).magnitude < r + c.Reach).ToList();
            switch (w)
            {
                case "Answer": foreach (var c in Near(4.5f)) c.Take(22, true, Flat(c.transform.position - Feet).normalized * 1.5f, "outfought"); Say("The blow rings a second time."); break; case "Keel Singer": foreach (var c in Near(9)) c.Take(12, true, ahead * 5, "outfought"); Hero.Shove(-ahead * 5); Say("The spear pushes, and pushes back."); break;
                case "Winter Reed": foreach (var c in Near(6)) c.Rooted = 4; Say("Frost runs out from the blade."); break; case "Sunless Pike": foreach (var c in Near(14)) if (Vector3.Angle(ahead, Flat(c.transform.position - Feet)) < 12) c.Take(45, true, ahead, "outfought"); You.MoteUntil = Session.Town.Now + 5; Say("A bright line runs out ahead. Everybody can see where it came from."); break;
                case "Furrow": foreach (var c in Near(3.5f)) c.Take(8, true, -ahead, "outfought"); Say("The hook catches and holds."); break; case "Parting Blade": if (Inside != null) foreach (var t in Inside.Traps) t.Braced |= (t.Area.center - new Vector2(Feet.x, Feet.z)).magnitude < 10; Say("Whatever was bound here is not bound any more."); break;
                case "Crab Thorn": if (Inside != null || Time_.hour < 7 || Time_.hour > 17) Say("It needs direct sunlight."); else foreach (var c in Near(16)) if (Vector3.Angle(ahead, Flat(c.transform.position - Feet)) < 20) c.Rooted = 6; break; case "Salt Fang": if (Inside != null && !Inside.State.Open) { Inside.Open(); Say("Somewhere a rope parts. The gate moves."); } else Say("Nothing here is fouled."); break;
                case "Guest Right": safe = 6; Say("Nobody crosses the line you draw, for six heartbeats."); break;
            }
        }
        public void Wake(string item)
        {
            string no = Session.Wake(item); if (no != null) { Say(no); return; } Hud.Glow(item); switch (item)
            {
                case "Banked Coal": case "Drowned Wick": You.MoteUntil = Session.Town.Now + 60; Say("It gives light for an hour."); break; case "Gripstone": case "Long Step": You.Stamina = You.MostStamina(Session.Town.Now); safe = 2; Say("Your feet find their hold."); break;
                case "Frost Hem": case "Sleeping Bud": case "Dry Palm": if (Inside != null) foreach (var t in Inside.Traps) if (t.Kind == "water" || t.Kind == "fire") t.Braced = true; Say("The air goes still and cool."); break; case "Fog Shawl": case "Folded Vane": case "Breath Bell": unseen = 20; Say("For a little while nothing looks your way."); break; default: Sense(2500); break;
            }
        }
        void Dressed()
        {
            string w = You.Weapon; if (holding == w && weapon != null) return; holding = w; if (weapon != null) { Destroy(weapon.GetComponent<MeshFilter>().sharedMesh); Destroy(weapon.gameObject); } var k = new Kit(); bool blade = w.EndsWith("sword", StringComparison.Ordinal) || w == "Answer" || w == "Winter Reed" || w == "Parting Blade" || w == "Salt Fang"; int metal = Lore.Ruins.Values.Any(d => d.FindKind == "legendary" && d.Find == w) ? Kit.Ice : Kit.Steel;
            if (blade) { k.Beam(new Vector3(0, 0, -.12f), new Vector3(0, 0, .12f), .05f, Kit.Brown); k.Box(0, 0, .14f, .26f, .05f, .05f, Kit.Brass); k.Box(0, 0, .6f, .07f, .025f, .9f, metal, null, .7f); } else { k.Beam(new Vector3(0, 0, -.75f), new Vector3(0, 0, 1), .055f, Kit.Oak); k.Box(0, 0, 1, .08f, .08f, .16f, metal == Kit.Ice ? metal : Kit.Iron); k.Box(0, 0, -.75f, .08f, .08f, .1f, Kit.Iron); }
            var g = new GameObject("Weapon in hand"); g.AddComponent<MeshFilter>().sharedMesh = k.Bake("weapon"); g.AddComponent<MeshRenderer>().sharedMaterial = EstateArt.Get.paint; weapon = g.transform; weapon.SetParent(Hero.rig.armR, false); weapon.localPosition = new Vector3(.03f, -.52f, .04f); weapon.localRotation = Quaternion.Euler(blade ? 20 : -62, 0, 0);
        }

        // ---------- going under ----------
        public void Enter(string id, string room = "entry")
        {
            if (Time.unscaledTime - lastCheck > 20) Keep(); var d = Lore.Ruins[id]; var s = Session.EnterRuin(id); Outside = World.True(Feet); outsideYaw = Hero.Yaw; foreach (var c in Creatures) if (c != null) Destroy(c.gameObject); Creatures.Clear(); var floor = new Vector3(Feet.x, World.Ground(Feet) - 420, Feet.z); Inside = RuinRooms.Build(this, d, s, floor); var start = Inside.Plan.Named(room) ?? Inside.Plan.Entry; drains[0] = drains[1] = 0; int n = 0;
            foreach (var b in You.Beasts.Values.Where(b => b.Ruin == id && b.Gone == 0)) { RuinPlan.Room r = b.Id == "Sexton" ? Inside.Plan.Prize : b.Id == "D001.husk" ? Inside.Plan.Named("back") : Inside.Plan.Rooms.Where(q => q.Use == "guard").ElementAt(int.Parse(b.Id.Substring(b.Id.IndexOf('.') + 1))); var c = Creature.Make(this, b, Inside.Centre(r) + new Vector3(n++ % 2 * 1.2f, 0, 1.5f), Inside.Inside(r, .8f), true); c.transform.SetParent(Inside.transform, true); Creatures.Add(c); }
            if (LivingTown.Current != null) LivingTown.Current.Choose(null); Time_.Indoors = true; Hero.Deep = floor.y; var at = Inside.Centre(start) + (room == "entry" ? new Vector3(0, .1f, -start.Deep / 2 + 2.6f) : new Vector3(0, .1f, -1)); carriage.walker.Put(at + Vector3.up * carriage.walker.clearance, Quaternion.Euler(8, 0, 0)); Physics.SyncTransforms(); Hud.Dark(); Say(d.Name + ". " + d.History); lastRoom = room;
        }
        string lastRoom = "entry";
        public void Leave(bool walk = true)
        {
            if (Inside == null) return; foreach (var c in Creatures) if (c != null) Destroy(c.gameObject); Creatures.Clear(); Destroy(Inside.gameObject); Inside = null; Time_.Indoors = false; Hero.Deep = float.NaN; if (!walk) return; var p = Outside - World.Origin; p.y = World.Footing(p) + carriage.walker.clearance; carriage.walker.Put(p, Quaternion.Euler(10, outsideYaw + 180, 0)); look = 0; Hud.Dark();
        }
        public float latched; // seconds both drains stay open

        // ---------- falling ----------
        /// <summary>A safe copy of the whole world, taken before danger. Kept apart from your own F5 save.</summary>
        /// <summary>Called when a conversation opens: a good moment for a safety copy, nobody notices the pause.</summary>
        public void Calm() { if (Inside == null && threat <= 0 && trial <= 0 && You != null && You.Down == 0 && Time.unscaledTime - lastCheck > 240) Keep(); }
        void Keep() { lastCheck = Time.unscaledTime; try { carriage.Mark(Session); Session.Save(Checkpoint); } catch (Exception e) { Debug.LogException(e); } }
        public void Back() { if (!System.IO.File.Exists(Checkpoint)) { Session.Stabilise("A stranger", 0); return; } Leave(false); carriage.Restore(Checkpoint, "You are back at the last safe moment. Nothing after it has happened."); }
        void Fallen(float dt)
        {
            Hero.rig.Pose(Act.Idle, 0, true, false, dt); FallLeft -= dt; var town = LivingTown.Current; if (rescuer == null && Inside == null && town != null && town.Near) { rescuer = town.Figures.Where(f => !f.Hidden && f.Rig != null && f.Child == null && (f.Citizen == null || f.Citizen.Age >= 16) && (f.At - Feet).magnitude < 60).OrderBy(f => (f.At - Feet).sqrMagnitude).FirstOrDefault(); if (rescuer != null) { rescue = (rescuer.At - Feet).magnitude / 3.4f + 6; Say(rescuer.Name + " saw you fall and is calling for help."); } }
            if (rescuer != null) { rescue -= dt; if (rescue <= 0) { Session.Stabilise(rescuer.Name, 6); Say("You come round with your wounds bound. " + rescuer.Name + " fetched help in time. You will be weak for a day."); rescuer = null; return; } } if (FallLeft <= 0) Back();
        }
    }
}
