using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>One creature in the world. It keeps to its own ground, gives a warning first, shows every attack before it lands and gives up when you leave.</summary>
    public sealed class Creature : MonoBehaviour
    {
        public enum Mood { Resting, Warning, Hunting, Winding, Striking, Tired, Leaving, Down }
        public Beast Beast; public Lore.Kind Kind; public Mood State { get; private set; } public Vector3 Home; public Rect Room; public bool Indoors; public float Size, Rooted, Fed;
        Adventure game; Vector3 aim, goal; float clock, stride, beat, tense, quiet, yaw; bool landed; int blow; Transform mark; Shape shape; readonly Dictionary<string, Quaternion> rest = new Dictionary<string, Quaternion>();
        public Vector3 Middle => transform.position + Vector3.up * Size * .8f; public bool Threat => State != Mood.Resting && State != Mood.Down && State != Mood.Leaving; public float Reach => .55f * Size + .35f;
        bool Sweeps => shape == Shape.Armour || shape == Shape.Plant; float Wide => Sweeps ? 1.6f + 1.5f * Size : .75f + .35f * Size; float Dash => shape == Shape.Snake ? 4 : 7;

        public static Creature Make(Adventure game, Beast b, Vector3 home, Rect room, bool indoors)
        {
            var g = new GameObject("Creature " + b.Id) { layer = 2 }; var c = g.AddComponent<Creature>(); c.game = game; c.Beast = b; c.Kind = Lore.Kinds[b.Kind]; c.Home = home; c.Room = room; c.Indoors = indoors; c.Size = CreatureMaker.Size(c.Kind); c.shape = CreatureMaker.Of(c.Kind); CreatureMaker.Make(c.Kind, g.transform); g.transform.position = home; c.yaw = Lore.Hash(b.Id, 3, 360); g.transform.rotation = Quaternion.Euler(0, c.yaw, 0); c.goal = home; c.beat = Lore.Hash(b.Id, 4, 100);
            var s = g.AddComponent<SphereCollider>(); s.radius = .5f * c.Size; s.center = Vector3.up * .7f * c.Size; s.isTrigger = true; return c;
        }
        void OnDestroy() { if (mark != null) { Destroy(mark.GetComponent<MeshFilter>().sharedMesh); Destroy(mark.gameObject); } }
        float Floor(Vector3 at) => Indoors ? Home.y : game.World.Footing(at);
        void Go(Mood m, float time) { State = m; clock = time; }
        public void Slid(Vector3 by) { Home -= by; goal -= by; aim -= by; }

        void Update()
        {
            float dt = Mathf.Min(Time.deltaTime, .05f); if (game.Stopped || dt <= 0) return; beat += dt; var me = transform.position; var you = game.Feet; var to = you - me; to.y = 0; float far = to.magnitude, moved = 0; Rooted -= dt; Fed -= dt; clock -= dt; bool seen = game.Reachable(this) && !Beast.Calm; float notice = (game.You.Can("Hushfelt") ? 10 : 15) + Size * 2; if (Indoors) notice = 40;
            float want = State == Mood.Winding ? 1 : State == Mood.Warning ? .45f + Mathf.Sin(beat * 18) * .2f : State == Mood.Striking ? .7f : 0; tense = Mathf.MoveTowards(tense, want, dt * 4);
            switch (State)
            {
                case Mood.Resting:
                    if (seen && far < notice && Fed <= 0 && (Kind.Rank > 0 || Beast.Hurt > 0)) { Beast.Seen = true; game.Warn(this); Go(Mood.Warning, Indoors ? 1.4f : 2.6f); break; }
                    quiet -= dt; if (quiet < 0) { quiet = 3 + Mathf.Repeat(beat * 7.3f, 6); float w = beat * 2.7f; goal = Home + new Vector3(Mathf.Cos(w), 0, Mathf.Sin(w)) * (Indoors ? 2.2f : 7); } if (shape != Shape.Plant) moved = Step(goal, .8f, dt); break;
                case Mood.Warning: Face(to, dt * 5); if (!seen || far > notice * 1.5f) { Go(Mood.Leaving, 3); break; } if (clock <= 0 || far < Reach + 2.4f) Go(Mood.Hunting, 0); break;
                case Mood.Hunting:
                    if (!seen || far > (Indoors ? 60 : 32) || !Indoors && (me - Home).magnitude > 48) { Go(Mood.Leaving, 4); break; } if (Kind.Pool == "vitality" && Beast.Health < Kind.Health / 5 && Kind.Rank < 4 && !Indoors) { game.Say("The " + Kind.Name.ToLowerInvariant() + " has had enough."); Fed = 60; Go(Mood.Leaving, 6); break; }
                    float close = Sweeps ? Wide * .7f : Dash * .7f; if (far > close) { if (shape == Shape.Plant && Rooted <= 0) moved = Step(you, 1.1f, dt); else moved = Step(you, Sweeps ? 2.3f : 3.6f, dt); } else { Face(to, dt * 6); if (clock <= 0) { aim = far > .1f ? to / far : transform.forward; landed = false; blow++; Go(Mood.Winding, Kind.Id == "M004" && blow % 3 == 0 ? 1.5f : .8f); Show(true); } } break;
                case Mood.Winding: Face(aim, dt * 8); if (clock <= 0) Go(Mood.Striking, Sweeps ? .22f : Dash / 12); break;
                case Mood.Striking:
                    if (!Sweeps && Rooted <= 0) { var next = Keep(me + aim * 12 * dt); next.y = Floor(next); moved = (next - me).magnitude; transform.position = next; } if (!landed && Hits(you)) { landed = true; game.Struck(this, Kind.Damage, transform.position); } if (clock <= 0) { Show(false); Go(Mood.Tired, Beast.Id == "Sexton" && game.latched > 0 ? 3.4f : 1.15f - Kind.Rank * .07f); } break;
                case Mood.Tired: if (clock <= 0) Go(Mood.Hunting, .25f + Mathf.Repeat(beat, .5f)); break;
                case Mood.Leaving: moved = Step(Home, 3, dt); if ((me - Home).magnitude < 2 || clock < -8) Go(Mood.Resting, 0); if (Fed <= 0 && seen && far < notice * .6f && clock < 0) Go(Mood.Warning, 1.2f); break;
            }
            stride = moved > .001f ? stride + moved * 4 / Size : 0; CreatureMaker.Move(transform.GetChild(0), rest, stride, tense, beat, State == Mood.Down); if (State == Mood.Down) { var p = transform.position; if (clock < -40) p.y -= dt * .15f; transform.position = p; if (clock < -52) Destroy(gameObject); }
        }
        void Face(Vector3 way, float speed) { if (way.sqrMagnitude < .001f) return; yaw = Mathf.LerpAngle(yaw, Quaternion.LookRotation(way).eulerAngles.y, Mathf.Clamp01(speed)); transform.rotation = Quaternion.Euler(0, yaw, 0); }
        Vector3 Keep(Vector3 p) { if (Room.width > 0) { p.x = Mathf.Clamp(p.x, Room.xMin, Room.xMax); p.z = Mathf.Clamp(p.z, Room.yMin, Room.yMax); } return p; }
        float Step(Vector3 to, float speed, float dt)
        {
            if (Rooted > 0) return 0; var me = transform.position; var d = to - me; d.y = 0; if (d.magnitude < .3f) return 0; Face(d, dt * 5); var way = d.normalized; if (!Indoors && Physics.SphereCast(me + Vector3.up * .8f, .35f, way, out var hit, 1.4f, ~(1 << 2), QueryTriggerInteraction.Ignore) && hit.normal.y < .5f) way = Vector3.ProjectOnPlane(way, hit.normal).normalized + hit.normal * .2f;
            var p = Keep(me + way * Mathf.Min(speed * dt, d.magnitude)); p.y = Floor(p); transform.position = p; return (p - me).magnitude;
        }
        bool Hits(Vector3 you) { var d = you - transform.position; if (Mathf.Abs(d.y) > 2.2f * Size) return false; d.y = 0; if (Sweeps) return d.magnitude < Wide + .25f; return d.magnitude < Wide + .3f; }
        /// <summary>The red shape on the ground is exactly where the blow will land.</summary>
        void Show(bool on)
        {
            if (!on) { if (mark != null) mark.gameObject.SetActive(false); return; } if (mark == null)
            {
                var k = new Kit(); k.Glow = true; if (Sweeps) for (int i = 0; i < 24; i++) { Vector3 P(int n, float r) => new Vector3(Mathf.Sin(n * Mathf.PI / 12) * r, 0, Mathf.Cos(n * Mathf.PI / 12) * r); k.Quad(P(i, Wide - .3f), P(i, Wide), P(i + 1, Wide), P(i + 1, Wide - .3f), Kit.Red); } else { foreach (int s in new[] { -1, 1 }) k.Quad(new Vector3(s * Wide - .08f, 0, 0), new Vector3(s * Wide - .08f, 0, Dash), new Vector3(s * Wide + .08f, 0, Dash), new Vector3(s * Wide + .08f, 0, 0), Kit.Red); k.Quad(new Vector3(-Wide, 0, Dash - .15f), new Vector3(-Wide, 0, Dash), new Vector3(Wide, 0, Dash), new Vector3(Wide, 0, Dash - .15f), Kit.Red); }
                var g = new GameObject("Warning mark"); g.AddComponent<MeshFilter>().sharedMesh = k.Bake("mark"); g.AddComponent<MeshRenderer>().sharedMaterials = new[] { EstateArt.Get.paint, CreatureMaker.Glow() }; mark = g.transform; mark.SetParent(transform.parent, false);
            }
            mark.gameObject.SetActive(true); var at = transform.position; var end = at + aim * Dash; end.y = Floor(end); var way = Sweeps ? aim : end - at; mark.SetPositionAndRotation(at + Vector3.up * .12f, Quaternion.LookRotation(way));
        }
        /// <summary>You hit it. Heavy blows and gusts break off an attack it was winding up.</summary>
        public void Take(int amount, bool stagger, Vector3 push, string how)
        {
            if (State == Mood.Down) return; if (amount > 0 && game.Session.Wound(Beast, amount, how)) { Fall(); return; } Fed = 0; var p = Keep(transform.position + push); p.y = Floor(p); transform.position = p; if (stagger && Kind.Rank < 5) { Show(false); Go(Mood.Tired, 1); } else if (State == Mood.Resting || State == Mood.Leaving) Go(Mood.Hunting, .3f);
        }
        public void Fall() { Show(false); Go(Mood.Down, 0); }
        public void Settled() { Show(false); Fed = 1e9f; Go(Mood.Leaving, 5); }
        public void Scare(float time) { Show(false); Fed = time; Go(Mood.Leaving, time); }
    }
}
