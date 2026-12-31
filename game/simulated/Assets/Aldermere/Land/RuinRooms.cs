using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>The inside of one ruin, built from its floor plan when you go in: rooms, passages, traps, the gate and what lies at the end.</summary>
    public sealed class RuinRooms : MonoBehaviour
    {
        public const float High = 3.4f; public Lore.Ruin Ruin; public RuinPlan Plan; public RuinState State; public readonly List<Trap> Traps = new List<Trap>(); public readonly List<Spot> Spots = new List<Spot>(); public Transform Water; float level = -1;
        GameObject gate, prize; float opening; readonly List<Light> lamps = new List<Light>(); readonly List<(GameObject body, float at)> falling = new List<(GameObject, float)>(); Adventure game;
        public sealed class Trap { public RuinPlan.Way Way; public Rect Area; public string Kind; public float Phase; public bool Braced; public GameObject Show; public bool Live(float t) => !Braced && Mathf.Repeat(t + Phase, 4.2f) > 3.2f; public bool Soon(float t) => !Braced && Mathf.Repeat(t + Phase, 4.2f) > 2.2f; public float Hit; }
        public sealed class Spot { public string Id; public Vector3 At; public float Reach = 2; }
        public Vector3 Centre(RuinPlan.Room r) => transform.position + new Vector3(r.X, 0, r.Z);
        public Rect Inside(RuinPlan.Room r, float edge) { var c = Centre(r); return new Rect(c.x - r.Wide / 2 + edge, c.z - r.Deep / 2 + edge, r.Wide - edge * 2, r.Deep - edge * 2); }

        public static RuinRooms Build(Adventure game, Lore.Ruin d, RuinState s, Vector3 floor)
        {
            var g = new GameObject("Inside " + d.Name); g.transform.position = floor; var r = g.AddComponent<RuinRooms>(); r.game = game; r.Ruin = d; r.State = s; r.Plan = RuinPlan.Of(d); r.Raise(); return r;
        }
        /// <summary>Only what was made for this visit is thrown away. Shared models from the project stay.</summary>
        void OnDestroy() { foreach (var m in made) if (m != null) Destroy(m); }
        readonly List<Mesh> made = new List<Mesh>();
        GameObject Thing(string name, Kit k, Transform under = null) { var g = HouseMaker.Build(under != null ? under : transform, name, k, EstateArt.Get.paint); made.Add(g.GetComponent<MeshFilter>().sharedMesh); if (k.Shines) g.GetComponent<MeshRenderer>().sharedMaterials = new[] { EstateArt.Get.paint, CreatureMaker.Glow() }; return g; }

        void Raise()
        {
            int look = Lore.Hash(Ruin.Id, 21, 4); int wall = new[] { Kit.Stone, Kit.StoneDark, Kit.Brick, Kit.Sand }[look], floor = new[] { Kit.StoneDark, Kit.Dark, Kit.Stone, Kit.Brown }[look], roof = Kit.Soot; var k = new Kit(); const float pass = RuinPlan.Passage;
            foreach (var room in Plan.Rooms)
            {
                float w = room.Wide, d = room.Deep; using (k.In(new Vector3(room.X, 0, room.Z)))
                {
                    k.Wall(0, -.25f, 0, w + .8f, .5f, d + .8f, floor); k.Wall(0, High + .2f, 0, w + .8f, .4f, d + .8f, roof);
                    foreach (var (dx, dz) in new[] { (0, 1), (0, -1), (1, 0), (-1, 0) })
                    {
                        bool open = Plan.Ways.Any(q => q.A == room && q.B.Cx == room.Cx + dx && q.B.Cz == room.Cz + dz || q.B == room && q.A.Cx == room.Cx + dx && q.A.Cz == room.Cz + dz); float length = dx == 0 ? w + .8f : d + .8f, off = dx == 0 ? d / 2 + .2f : w / 2 + .2f;
                        using (k.In(new Vector3(dx * off, 0, dz * off), dx == 0 ? 0 : 90)) { if (open) k.Side(length, High, .4f, wall, new Kit.Gap(0, 0, 2.7f, pass)); else k.Side(length, High, .4f, wall); }
                        if (open) foreach (int s in new[] { -1, 1 }) k.Box(dx * (off - .28f) + (dx == 0 ? s * (pass / 2 + .15f) : 0), 1.4f, dz * (off - .28f) + (dz == 0 ? s * (pass / 2 + .15f) : 0), .3f, 2.8f, .3f, Kit.Timber);
                    }
                    int seed = Lore.Hash(Ruin.Id, 70 + room.Index, 1000); if (room.Use != "entry" && w > 9.5f) foreach (int a in new[] { -1, 1 }) foreach (int b in new[] { -1, 1 }) if ((seed >> (a + 1 + (b + 1) / 2)) % 3 != 0) { k.Wall(a * w * .32f, High / 2, b * d * .32f, .7f, High, .7f, wall); k.Box(a * w * .32f, .2f, b * d * .32f, .95f, .4f, .95f, Kit.StoneDark); }
                    for (int i = 0; i < 5; i++) { float x = (Lore.Hash(Ruin.Id, seed + i, 100) / 50f - 1) * (w / 2 - .9f), z = (Lore.Hash(Ruin.Id, seed + i + 50, 100) / 50f - 1) * (d / 2 - .9f); if (Mathf.Abs(x) < 1.9f || Mathf.Abs(z) < 1.9f) continue; int what = (seed + i * 7) % 5; if (what == 0) k.Crate(x, 0, z, .7f); else if (what == 1) k.Barrel(x, 0, z); else if (what == 2) k.Box(x, .2f, z, .9f, .4f, .6f, wall, Quaternion.Euler(8, seed + i * 40, 14)); else if (what == 3) k.Beam(new Vector3(x - .7f, .15f, z), new Vector3(x + .7f, .5f, z + .4f), .18f, Kit.Oak); else k.Sack(x, 0, z); }
                    k.Beam(new Vector3(-w / 2 + .1f, 2.1f, 2.4f), new Vector3(-w / 2 + .5f, 2.4f, 2.4f), .08f, Kit.Iron); k.Glow = true; k.Ball(-w / 2 + .55f, 2.55f, 2.4f, .2f, .3f, .2f, Kit.Fire, 6, 4); k.Glow = false;
                }
                var l = new GameObject("Torch").AddComponent<Light>(); l.transform.SetParent(transform, false); l.transform.localPosition = new Vector3(room.X - w / 2 + 2.2f, 2.5f, room.Z + 2.2f); l.type = LightType.Point; l.range = 17; l.intensity = 6; l.color = new Color(1, .7f, .42f); l.shadows = LightShadows.None; lamps.Add(l);
            }
            foreach (var way in Plan.Ways)
            {
                var a = way.A; var b = way.B; bool along = a.Cx == b.Cx; if ((along ? a.Z : a.X) > (along ? b.Z : b.X)) { a = way.B; b = way.A; } float from = along ? a.Z + a.Deep / 2 + .4f : a.X + a.Wide / 2 + .4f, to = along ? b.Z - b.Deep / 2 - .4f : b.X - b.Wide / 2 - .4f, mid = (from + to) / 2, length = to - from; var at = along ? new Vector3(a.X, 0, mid) : new Vector3(mid, 0, a.Z);
                using (k.In(at, along ? 0 : 90)) { k.Wall(0, -.25f, 0, pass + .8f, .5f, length + .02f, floor); k.Wall(0, 2.9f, 0, pass + .8f, .4f, length, roof); foreach (int s in new[] { -1, 1 }) k.Wall(s * (pass / 2 + .2f), 1.35f, 0, .4f, 2.7f, length, wall); }
                if (way.Trap != "") { var t = new Trap { Way = way, Kind = way.Trap, Phase = way.A.Index }; var c = transform.position + at; float half = Mathf.Min(length / 2, 2.4f); t.Area = along ? new Rect(c.x - pass / 2, c.z - half, pass, half * 2) : new Rect(c.x - half, c.z - pass / 2, half * 2, pass); t.Show = Hazard(t, at, along ? 0 : 90, half); Traps.Add(t); }
                if (way.Gate && !State.Open) { var q = new Kit(); q.Wall(0, 1.35f, 0, pass, 2.7f, .25f, Kit.Oak); foreach (float y in new[] { .6f, 2 }) q.Box(0, y, 0, pass, .16f, .33f, Kit.Iron); for (int i = -2; i <= 2; i++) q.Box(i * .55f, 1.35f, 0, .08f, 2.6f, .3f, Kit.Iron); gate = Thing("Gate", q); gate.transform.localPosition = at; if (!along) { gate.transform.localRotation = Quaternion.Euler(0, 90, 0); } }
            }
            Thing("Rooms", k); Add("out", Plan.Entry, new Vector3(0, 0, -Plan.Entry.Deep / 2 + 1.1f), q => { for (int i = 0; i < 5; i++) q.Box(0, .15f + i * .3f, -.1f - i * .28f, 2.2f, .3f, .3f, Kit.StoneLight); q.Glow = true; q.Box(0, 1.9f, -1.05f, 1.6f, 1.5f, .05f, Kit.Pale); });
            if (Plan.Lever != null) Add("lever", Plan.Lever, new Vector3(0, 0, Plan.Lever.Cz > 1 && Ruin.Id == "D001" ? 0 : 1), q => { q.Tube(0, .5f, 0, .32f, 1, Kit.StoneDark, 8, .24f); q.Tube(0, 1.1f, 0, .55f, .1f, Kit.Iron, 10, -1, Quaternion.Euler(70, 0, 0)); q.Box(0, 1.1f, 0, .95f, .07f, .07f, Kit.Brass); });
            if (Ruin.Id == "D001") Works(); if (!State.Taken && Ruin.Id != "D001") prize = Add("prize", Plan.Prize, Vector3.zero, q => { q.Tube(0, .45f, 0, .75f, .9f, Kit.StoneLight, 8, .55f); q.Glow = true; if (Ruin.FindKind == "book") { q.Box(0, 1, 0, .5f, .1f, .38f, Kit.Gold); q.Box(0, 1.07f, 0, .44f, .04f, .32f, Kit.Lit); } else if (Ruin.FindKind == "legendary") { q.Beam(new Vector3(0, .9f, 0), new Vector3(0, 2.3f, 0), .08f, Kit.Ice); q.Box(0, 1.25f, 0, .4f, .07f, .09f, Kit.Gold); } else if (Ruin.FindKind == "artifact") q.Ball(0, 1.15f, 0, .34f, .34f, .34f, Kit.Teal); else q.Box(0, 1.02f, 0, .4f, .22f, .3f, Kit.Brass); });
            bool wet = Ruin.Id == "D001" || Plan.Hazard == "water"; if (wet) { var q = new Kit(); q.Glow = false; q.Quad(new Vector3(-40, 0, -14), new Vector3(-40, 0, 68), new Vector3(40, 0, 68), new Vector3(40, 0, -14), Kit.Teal); Water = Thing("Water", q).transform; Water.localPosition = Vector3.down; }
        }
        GameObject Add(string id, RuinPlan.Room room, Vector3 at, System.Action<Kit> draw) { var q = new Kit(); draw(q); var g = Thing(id, q); g.transform.localPosition = new Vector3(room.X, 0, room.Z) + at; Spots.Add(new Spot { Id = id, At = g.transform.localPosition, Reach = 2.4f }); return g; }
        /// <summary>The Old Ford works: rope gallery with its plate and vents, the hoist in the dry loft, the bandit store and the two drains on the bell floor.</summary>
        void Works()
        {
            Add("gallery", Plan.Named("gallery"), new Vector3(4.6f, 0, 3), q => { q.Tube(0, 1.6f, 0, .5f, 1.6f, Kit.Iron, 10); q.Beam(new Vector3(0, 2.4f, 0), new Vector3(0, 3.4f, 0), .09f, Kit.Brass); q.Box(.9f, 1.4f, 0, .7f, 1.1f, .06f, Kit.Brass); q.Box(.9f, 1.05f, -.05f, .7f, .05f, .02f, Kit.Navy); });
            var loft = Plan.Named("loft"); { var q = new Kit(); q.Box(-loft.Wide / 2 + .04f, 1.7f, 0, .05f, .1f, loft.Deep - 1, Kit.Ice); var g = Thing("Blue line", q); g.transform.localPosition = new Vector3(loft.X, 0, loft.Z); }
            Add("hoist", loft, new Vector3(-1.5f, 0, 0), q => { foreach (int s in new[] { -1, 1 }) q.Beam(new Vector3(s * 1.1f, 0, 0), new Vector3(s * .2f, 3.2f, 0), .16f, Kit.Oak); q.Tube(0, 1.1f, .3f, .3f, 1.3f, Kit.Iron, 9, -1, Quaternion.Euler(0, 0, 90)); q.Beam(new Vector3(0, 3.1f, 0), new Vector3(-1.9f, .9f, 0), .05f, Kit.Sand); q.Box(-1.9f, .5f, 0, 1.1f, .12f, 1, Kit.Plank); q.Box(.75f, 1.35f, .32f, .14f, .14f, .14f, Kit.Brass); q.Box(.75f, 1.05f, .32f, .14f, .14f, .14f, Kit.Brass); });
            Add("store", Plan.Named("store"), new Vector3(2.4f, 0, 0), q => { q.Crate(-.6f, 0, 0, .9f); q.Crate(.5f, 0, .3f, .8f); q.Box(0, 1, .1f, .5f, .1f, .36f, Kit.Red); q.Sack(1.3f, 0, -.4f); }); foreach (int s in new[] { -1, 1 }) Add(s < 0 ? "drainL" : "drainR", Plan.Prize, new Vector3(s * 5.4f, 0, 2.5f), q => { q.Tube(0, .6f, 0, .3f, 1.2f, Kit.StoneDark, 8); q.Beam(new Vector3(0, 1.2f, 0), new Vector3(0, 2, -.4f), .1f, Kit.Brass); q.Ball(0, 2.05f, -.42f, .2f, .2f, .2f, Kit.Red); });
        }
        GameObject Hazard(Trap t, Vector3 at, float turn, float half)
        {
            var k = new Kit(); switch (t.Kind)
            {
                case "fire": k.Glow = true; for (int i = 0; i < 7; i++) k.Tube(-1.2f + i % 3 * 1.2f, .5f, -half + .5f + i * half / 3.6f, .22f, 1, i % 2 == 0 ? Kit.Fire : Kit.Orange, 6, .02f); break;
                case "beam": k.Box(0, 1.1f, 0, 2.9f, .3f, .3f, Kit.Timber); k.Box(0, 1.1f, 0, .5f, .42f, .42f, Kit.Iron); k.Box(0, 1.1f, half * .7f, 2.9f, .3f, .3f, Kit.Timber); break;
                case "snare": for (int i = 0; i < 6; i++) k.Beam(new Vector3(-1.4f, .15f + i % 2 * .5f, -half + i * half / 3), new Vector3(1.4f, .35f + i % 3 * .3f, -half + .5f + i * half / 3), .09f, i % 2 == 0 ? Kit.Green : Kit.Bark); break;
                case "water": k.Box(0, .35f, 0, 2.9f, .7f, half * 1.8f, Kit.Teal); for (int i = 0; i < 5; i++) k.Box(-1 + i % 3, .75f, -half + .6f + i * half / 3, .7f, .12f, .3f, Kit.White); break;
                default: for (int i = 0; i < 7; i++) k.Box(-1 + i % 3, .3f + i % 2 * .3f, -half + .4f + i * half / 3.5f, .7f, .55f, .6f, i % 2 == 0 ? Kit.Stone : Kit.StoneDark, Quaternion.Euler(i * 31, i * 47, 0)); break;
            }
            var g = Thing("Trap", k); g.transform.localPosition = at; g.transform.localRotation = Quaternion.Euler(0, turn, 0); var sign = new Kit(); sign.Box(0, .02f, 0, 2.9f, .03f, half * 2, Kit.Rust); sign.Box(0, .03f, half, 2.9f, .04f, .16f, Kit.Gold); sign.Box(0, .03f, -half, 2.9f, .04f, .16f, Kit.Gold); var plate = Thing("Trap floor", sign); plate.transform.localPosition = at; plate.transform.localRotation = g.transform.localRotation; return g;
        }
        public void Open() { State.Open = true; opening = .01f; }
        public void Emptied() { if (prize != null) { var q = prize.GetComponent<MeshRenderer>(); q.sharedMaterials = new[] { EstateArt.Get.paint, EstateArt.Get.paint }; Destroy(prize); prize = null; } Spots.RemoveAll(s => s.Id == "prize"); }
        public Vector3 World(Spot s) => transform.position + s.At;
        void Update()
        {
            float t = Time.time; foreach (var l in lamps) l.intensity = 5.5f + Mathf.PerlinNoise(t * 4, l.transform.localPosition.x) * 2; if (opening > 0 && gate != null) { opening += Time.deltaTime; gate.transform.localPosition += Vector3.up * Time.deltaTime * 1.4f; if (opening > 2) { Destroy(gate); gate = null; } }
            foreach (var trap in Traps)
            {
                bool live = trap.Live(t), soon = trap.Soon(t); var p = trap.Show.transform.localPosition; float up = trap.Kind == "rocks" ? live ? 0 : soon ? 2.1f + Mathf.Sin(t * 40) * .05f : 2.6f : trap.Kind == "beam" ? live ? 0 : soon ? 1.5f + Mathf.Sin(t * 40) * .04f : 1.6f : live ? 0 : soon ? -.75f + Mathf.Sin(t * 30) * .06f : -1.3f; p.y = Mathf.MoveTowards(p.y, up, Time.deltaTime * (live ? 14 : 5)); trap.Show.transform.localPosition = p;
                if (live && !game.Stopped && trap.Area.Contains(new Vector2(game.Feet.x, game.Feet.z)) && t > trap.Hit) { trap.Hit = t + 1.2f; game.Hurt(trap.Kind == "snare" ? 6 : 14, trap.Kind == "rocks" ? "Loose stone comes down." : trap.Kind == "fire" ? "The floor burns." : trap.Kind == "beam" ? "A beam swings across." : trap.Kind == "snare" ? "Something catches your legs." : "A wave knocks you sideways.", trap.Kind == "snare" ? 2.2f : 0); }
            }
            if (Water != null) { float want = Ruin.Id == "D001" ? game.Session.River.Flooded ? 1.25f : -.6f : -.6f; level = Mathf.MoveTowards(level, want, Time.deltaTime * .5f); Water.localPosition = Vector3.up * level; }
        }
        public bool Wet(Vector3 at) => Water != null && Water.position.y > at.y + .9f;
    }
}
