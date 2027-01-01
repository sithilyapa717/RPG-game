using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    public enum Hold { Nothing, Crate, Hammer, Broom, Spear, Bucket, Shield, Sack, Basket, Timber, Ore, Sheaf, Cloth, Bread, Tools, Parcel, Letters, Charcoal, Staff, Book, Garment, Ladle, Axe, Log, Firewood }

    /// <summary>
    /// A placeholder body with a neck, elbows, a waist and knees. It walks, works, sits, sleeps, talks with its hands and looks at whoever it listens to.
    /// Every body has habits of its own, so two people doing the same thing never move alike. Swap the meshes for your own model later.
    /// </summary>
    public sealed class PersonRig : MonoBehaviour
    {
        [Tooltip("Shorter, quicker steps, so no leg comes through the dress.")] public bool skirt;
        public Transform body, head, armL, armR, foreL, foreR, legL, legR, shinL, shinR;
        [Tooltip("In the order of Hold: crate, hammer, broom, spear, bucket, shield, sack, basket, timber, ore, sheaf, cloth, bread, tools, parcel, letters, charcoal.")] public GameObject[] held = new GameObject[0];
        /// <summary>Radians of a stride for every metre walked.</summary>
        public const float Cadence = 3.05f;
        const float Hip = .9f;
        // What the joints are doing now and where they are heading, in degrees.
        enum J { Lean, Twist, Side, Nod, Turn, Tilt, ArmL, OutL, ElbowL, InL, ArmR, OutR, ElbowR, InR, LegL, KneeL, LegR, KneeR, Drop, Count }
        readonly float[] now = new float[(int)J.Count], to = new float[(int)J.Count];
        float stride, beat, tempo = 1, walk; int habit; Hold holding = Hold.Nothing; bool fresh = true, started; Transform root;
        public float Height { get; set; } = 1.76f;
        /// <summary>For pictures of a single moment: no easing between poses.</summary>
        public bool Stiff { get; set; }

        float swingFor, swingLong; bool swingBig;
        /// <summary>One blow with whatever is in the right hand.</summary>
        public void Swing(float seconds, bool big) { swingFor = swingLong = seconds; swingBig = big; }

        Vector3 watch; float watching; Tone tone; float toneFor, toneLong; bool listening;
        /// <summary>Turns the head, and a little of the chest, towards something for a while.</summary>
        public void Watch(Vector3 at, float seconds = .5f) { watch = at; watching = seconds; }
        /// <summary>Says something with the hands and the head for as long as the words last.</summary>
        public void Speak(Tone how, float seconds) { tone = how; toneFor = toneLong = Mathf.Max(.4f, seconds); }
        public bool Speaking => toneFor > 0;
        /// <summary>Listeners nod now and then.</summary>
        public void Listen(bool on) => listening = on;

        /// <summary>Gives this body its own habits: how it stands, how fast it moves its hands, when it shifts its weight. Children have larger heads.</summary>
        public void Become(string id, float size)
        {
            uint h = 2166136261; foreach (char c in id) h = unchecked((h ^ c) * 16777619); h ^= h >> 15; habit = (int)(h % 1000); tempo = .82f + habit % 37 / 100f; beat = habit * .37f; stride = 0; walk = 0; started = false; toneFor = watching = 0; listening = false; if (head != null) head.localScale = Vector3.one * Mathf.Lerp(1.42f, 1, Mathf.InverseLerp(.4f, 1, size));
        }
        MeshRenderer[] skins; bool shaded = true;
        /// <summary>Shadows of people further off are not worth their price.</summary>
        public void Shade(float distance)
        {
            bool want = distance < (shaded ? 30 : 26); if (want == shaded) return; shaded = want; skins ??= GetComponentsInChildren<MeshRenderer>(true); foreach (var r in skins) r.shadowCastingMode = want ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off;
        }
        public void Take(Hold h)
        {
            if (h == holding && !fresh) return; holding = h; fresh = false;
            for (int i = 0; i < held.Length; i++) if (held[i] != null) held[i].SetActive(i + 1 == (int)h);
            if (small != null) small.SetActive(false); if (h >= Hold.Book) InHand((int)h - (int)Hold.Book);
        }

        // Small things that are made when somebody first needs them: an open book, a wet shirt, a ladle.
        static readonly Mesh[] smalls = new Mesh[6]; GameObject small;
        void InHand(int kind)
        {
            var art = EstateArt.Get; if (art == null || art.paint == null || foreR == null) return; if (small == null) { small = new GameObject("In hand", typeof(MeshFilter), typeof(MeshRenderer)); small.GetComponent<MeshRenderer>().sharedMaterial = art.paint; }
            if (smalls[kind] == null)
            {
                var k = new Kit(); if (kind == 0) foreach (int s in new[] { -1, 1 }) { var q = Quaternion.Euler(0, 0, s * 14); k.Box(s * .085f, .012f, 0, .17f, .014f, .24f, Kit.Brick, q); k.Box(s * .08f, .028f, 0, .15f, .02f, .215f, Kit.White, q); for (int i = 0; i < 4; i++) k.Box(s * .08f, .041f, .07f - i * .045f, .11f, .004f, .012f, Kit.Dark, q); }
                else if (kind == 1) { k.Box(0, -.3f, 0, .46f, .56f, .05f, Kit.Cream); foreach (int s in new[] { -1, 1 }) k.Box(s * .3f, -.14f, 0, .22f, .16f, .045f, Kit.Cream, Quaternion.Euler(0, 0, s * -28)); }
                else if (kind == 3) Yardwork.AxeShape(k, Vector3.zero, Quaternion.identity); else if (kind == 4) Yardwork.Round(k, Vector3.zero, 0);
                else if (kind == 5) Yardwork.Bundle(k);
                else { k.Box(0, -.12f, 0, .03f, .5f, .03f, Kit.Plank); k.Ball(0, -.38f, .02f, .11f, .07f, .11f, Kit.Oak, 7, 4); } smalls[kind] = k.Bake("In hand " + kind);
            }
            small.GetComponent<MeshFilter>().sharedMesh = smalls[kind]; var t = small.transform; if (kind == 3) { t.SetParent(foreR, false); t.localPosition = new Vector3(0, -.27f, .05f); t.localRotation = Quaternion.Euler(52, 0, 0); } else if (kind > 3) { t.SetParent(body, false); t.localPosition = new Vector3(0, .25f, .4f); t.localRotation = Quaternion.identity; }
            else if (kind == 2) { t.SetParent(foreR, false); t.localPosition = new Vector3(.02f, -.27f, .06f); t.localRotation = Quaternion.Euler(60, 0, 0); }
            else { t.SetParent(body, false); t.localPosition = kind == 0 ? new Vector3(0, .2f, .37f) : new Vector3(0, .62f, .46f); t.localRotation = kind == 0 ? Quaternion.Euler(-32, 0, 0) : Quaternion.identity; } small.SetActive(true);
        }

        // ---------- what somebody works at in front of the own door ----------
        static readonly Mesh[] stands = new Mesh[6]; GameObject stand; int standing;
        /// 0 nothing, 1 a little bench with a vice, 2 a spinning wheel, 3 a tub with the washing, 4 a vat of dye, 5 a straw bed rolled out for the night. It is carried out together with the work and taken in again.
        public void WorkAt(int kind)
        {
            if (kind == standing) return; standing = kind; if (kind == 0) { if (stand != null) stand.SetActive(false); return; }
            var art = EstateArt.Get; if (art == null || art.paint == null) return; if (stand == null) { stand = new GameObject("Work at the door", typeof(MeshFilter), typeof(MeshRenderer)); stand.transform.SetParent(transform, false); stand.GetComponent<MeshRenderer>().sharedMaterial = art.paint; }
            if (stands[kind - 1] == null) stands[kind - 1] = kind == 1 ? Trestle() : kind == 2 ? Wheel() : kind == 5 ? Pallet() : kind == 6 ? Chopping() : Tub(kind == 4); stand.GetComponent<MeshFilter>().sharedMesh = stands[kind - 1]; float size = Mathf.Max(.3f, transform.localScale.y); stand.transform.localScale = Vector3.one * (kind == 5 ? 1 / size : 1); stand.transform.localPosition = kind == 5 ? new Vector3(0, Roll / size, 0) : new Vector3(0, 0, kind == 1 ? .56f : kind == 2 ? .6f : .58f); stand.SetActive(true);
        }
        /// How far a body is let down when it lies on a bedroll on the floor and not in a bed.
        public const float Roll = .37f;
        /// Places for up to four bedrolls in a house of the twelve, in metres from its middle.
        public static Vector3 BedrollAt(int n, bool north) => new Vector3(new[] { -2.55f, -1.65f, 2.55f, 1.65f }[n % 4], 0, north ? -1.8f : 1.8f);
        public static Mesh Pallet()
        {
            var k = new Kit(); k.Box(0, .08f, 0, .8f, .14f, 1.8f, Kit.Straw); k.Box(0, .17f, -.2f, .82f, .05f, 1.3f, Kit.Rust); k.Box(0, .2f, .65f, .5f, .1f, .32f, Kit.White); return k.Bake("Bedroll");
        }
        /// The block at the wood store with a log on it, and what was split so far.
        static Mesh Chopping() { var k = Yardwork.Shape(Yardwork.Block); using (k.In(new Vector3(0, .49f, 0))) k.Tube(0, 0, 0, .075f, .2f, Kit.Bark, 9); k.Tube(0, .594f, 0, .066f, .008f, Kit.Plank, 9); using (k.In(new Vector3(.52f, 0, .05f), 70)) Yardwork.Shape(Yardwork.Loose).CopyTo(k, Vector3.zero, 0); return k.Bake("Chopping block"); }
        static Mesh Tub(bool dye)
        {
            var k = new Kit(); k.Tube(0, .3f, 0, .34f, .6f, Kit.Plank, 12, .4f); foreach (float y in new[] { .14f, .46f }) k.Tube(0, y, 0, .355f + y * .1f, .04f, Kit.Iron, 12, .36f + y * .1f); k.Tube(0, .595f, 0, .35f, .02f, dye ? Kit.Navy : Kit.Ice, 12);
            if (dye) { k.Box(.05f, .64f, .05f, .5f, .07f, .3f, Kit.Teal, Quaternion.Euler(8, 20, 6)); k.Beam(new Vector3(-.3f, .55f, .1f), new Vector3(.25f, 1.05f, -.1f), .035f, Kit.Wood); }
            else { k.Box(0, .72f, .16f, .34f, .44f, .03f, Kit.Oak, Quaternion.Euler(28, 0, 0)); for (int i = -2; i <= 2; i++) k.Box(0, .73f + i * .07f, .135f + i * .035f, .3f, .02f, .02f, Kit.Wood, Quaternion.Euler(28, 0, 0)); k.Box(-.14f, .64f, -.08f, .3f, .09f, .22f, Kit.Cream, Quaternion.Euler(0, 24, 8)); k.Box(.16f, .63f, -.12f, .22f, .08f, .2f, Kit.Rust, Quaternion.Euler(6, -18, 0)); k.Tube(.62f, .16f, .1f, .24f, .3f, Kit.Straw, 9, .28f); k.Ball(.62f, .33f, .1f, .44f, .22f, .42f, Kit.Sand, 8, 4); }
            return k.Bake(dye ? "Dye vat" : "Wash tub");
        }
        static Mesh Trestle()
        {
            var k = new Kit(); k.Box(0, .87f, 0, .92f, .08f, .42f, Kit.Plank); foreach (int s in new[] { -1, 1 }) { k.Beam(new Vector3(s * .36f, .84f, 0), new Vector3(s * .4f, 0, -.2f), .07f, Kit.Wood); k.Beam(new Vector3(s * .36f, .84f, 0), new Vector3(s * .4f, 0, .2f), .07f, Kit.Wood); } k.Box(0, .4f, 0, .76f, .06f, .08f, Kit.Wood);
            k.Box(.02f, .95f, 0, .2f, .09f, .15f, Kit.Iron); k.Box(.02f, 1.02f, 0, .3f, .045f, .07f, Kit.Silver); k.Box(-.32f, .93f, .06f, .1f, .04f, .22f, Kit.Iron); k.Box(.35f, .94f, -.04f, .16f, .07f, .16f, Kit.Oak); return k.Bake("Work bench");
        }
        static Mesh Wheel()
        {
            var k = new Kit(); k.Box(0, .42f, 0, .78f, .07f, .2f, Kit.Oak); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) k.Beam(new Vector3(s * .3f, .42f, e * .05f), new Vector3(s * .36f, 0, e * .17f), .05f, Kit.Wood);
            foreach (int e in new[] { -1, 1 }) k.Beam(new Vector3(.2f, .44f, e * .07f), new Vector3(.2f, .86f, e * .07f), .045f, Kit.Wood); var hub = new Vector3(.2f, .84f, 0); Vector3 R(int i) => hub + new Vector3(Mathf.Sin(i * Mathf.PI / 5), Mathf.Cos(i * Mathf.PI / 5), 0) * .32f;
            for (int i = 0; i < 10; i++) { k.Beam(R(i), R(i + 1), .045f, Kit.Oak); if (i % 2 == 0) k.Beam(hub, R(i), .025f, Kit.Wood); } k.Beam(new Vector3(-.3f, .44f, 0), new Vector3(-.3f, 1.02f, 0), .045f, Kit.Wood); k.Ball(-.3f, 1.08f, 0, .15f, .24f, .15f, Kit.Cream, 7, 4); return k.Bake("Spinning wheel");
        }

        void Set(J j, float v) => to[(int)j] = v;
        void Arms(float l, float el, float r, float er, float outL = 5, float outR = 5, float inL = 0, float inR = 0) { Set(J.ArmL, l); Set(J.ElbowL, el); Set(J.ArmR, r); Set(J.ElbowR, er); Set(J.OutL, outL); Set(J.OutR, outR); Set(J.InL, inL); Set(J.InR, inR); }
        static float Wave(float t) => Mathf.Sin(t);

        /// <param name="moved">Metres walked since the last frame.</param>
        public void Pose(Act act, float moved, bool lying, bool seated, float seconds)
        {
            if (root == null) root = transform.GetChild(0); bool walking = moved > .002f; float size = Mathf.Max(.3f, transform.localScale.y); beat += seconds * tempo; walk = Mathf.MoveTowards(walk, walking ? 1 : 0, Stiff ? 1 : seconds * 5);
            if (walking) stride = Mathf.Repeat(stride + Mathf.Min(moved * Cadence * (skirt ? 1.35f : 1) / size, .9f), Mathf.PI * 2);
            for (int i = 0; i < to.Length; i++) to[i] = 0; float quick = 9;

            if (lying) { Set(J.OutL, 5); Set(J.OutR, 5); }
            else if (walking) { Walking(); quick = 22; }
            else { Standing(act); if (seated) Sitting(act); }
            if (!lying && holding != Hold.Nothing) Carrying(walking, act);
            if (toneFor > 0) { toneFor -= seconds; if (!lying && (holding == Hold.Nothing || !walking)) Gesture(); quick = Mathf.Max(quick, 11); } else if (listening && !lying) { float n = Mathf.Repeat(beat * .31f + habit * .013f, 1); if (n < .16f) to[(int)J.Nod] += Mathf.Abs(Wave(n / .16f * Mathf.PI * 2)) * 11; }
            if (watching > 0 && !lying) { watching -= seconds; Glance(); }
            if (swingFor > 0 && !lying) { Blow(seconds); quick = 40; }

            float k = Stiff || !started ? 1 : 1 - Mathf.Exp(-quick * seconds); started = true; for (int i = 0; i < now.Length; i++) now[i] += (to[i] - now[i]) * k; Apply(lying, size);
        }
        void Walking()
        {
            float s = Mathf.Sin(stride), c = Mathf.Cos(stride), easy = habit % 5 - 2; // the arms swing against the legs, the knee folds while the foot is in the air
            float hip = skirt ? 17 : 29, knee = skirt ? 26 : 50; Set(J.LegL, -s * hip - 3); Set(J.KneeL, 7 + Mathf.Max(0, c) * knee); Set(J.LegR, s * hip - 3); Set(J.KneeR, 7 + Mathf.Max(0, -c) * knee);
            Arms(s * (23 + easy), -20 - Mathf.Max(0, -s) * 16, -s * (23 + easy), -20 - Mathf.Max(0, s) * 16, 6, 6); Set(J.Lean, 3 + easy * .5f); Set(J.Twist, -s * 5); Set(J.Side, c * 1.6f); Set(J.Turn, s * 4); Set(J.Drop, -Mathf.Abs(s) * .045f + .012f);
        }
        void Standing(Act act)
        {
            float b = beat; switch (act)
            {
                case Act.Hammer: { float h = Mathf.Repeat(b * .95f, 1), up = h < .62f ? Mathf.SmoothStep(0, 1, h / .62f) : 1 - Mathf.Clamp01((h - .62f) / .13f); Arms(-38, -48, Mathf.Lerp(-22, -112, up), Mathf.Lerp(-34, -88, up), 6, 9, 24, -6); Set(J.Lean, Mathf.Lerp(20, 5, up)); Set(J.Twist, Mathf.Lerp(-10, 14, up)); Set(J.Nod, 16); Set(J.KneeL, 12); Set(J.LegL, -14); Set(J.LegR, 6); Set(J.KneeR, 6); break; }
                case Act.Weave: Arms(-34 + Wave(b * 2.6f) * 10, -66, -34 - Wave(b * 2.6f) * 10, -66, 7, 7, 20, -20); Set(J.Lean, 9); Set(J.Nod, 15); Set(J.Turn, Wave(b * 1.3f) * 9); break;
                case Act.Serve: { float s = Mathf.Repeat(b * .17f, 1); Arms(-26 + Wave(b * 1.3f) * 7, -62, -30 + Wave(b * 1.9f) * 16, -52 + Wave(b * 2.3f) * 14, 7, 9, 18, -12); Set(J.Lean, 6); Set(J.Twist, Wave(b * .5f) * 13); Set(J.Nod, s < .6f ? 13 : 0); Set(J.Turn, s < .6f ? 0 : Wave(b * .6f) * 22); break; }
                case Act.Sweep: { float s = Wave(b * 2.1f); Arms(-30 + s * 9, -44, -24 - s * 7, -56, 8, 6, 34, -20); Set(J.Twist, s * 22); Set(J.Lean, 14); Set(J.Nod, 13); Set(J.LegL, -9 - s * 4); Set(J.KneeL, 10); Set(J.LegR, 6 + s * 4); Set(J.KneeR, 8); break; }
                case Act.Water: { float s = Mathf.Repeat(b * .22f, 1), down = Mathf.SmoothStep(0, 1, Mathf.PingPong(s * 2, 1)); Arms(-20 - down * 26, -30 + down * 12, -20 - down * 26, -30 + down * 12, 4, 4, 8, -8); Set(J.Lean, 8 + down * 30); Set(J.LegL, -8 - down * 20); Set(J.KneeL, 8 + down * 38); Set(J.LegR, -down * 16); Set(J.KneeR, 6 + down * 34); Set(J.Drop, -down * .09f); break; }
                case Act.Carry: { float s = Mathf.Repeat(b * .13f + habit * .001f, 1), down = Mathf.SmoothStep(0, 1, s < .22f ? s / .22f : s < .34f ? 1 : s < .56f ? 1 - (s - .34f) / .22f : 0); Arms(-34 + down * 8, -62 + down * 46, -34 + down * 8, -62 + down * 46, 7, 7, 10, -10); Set(J.Lean, 3 + down * 44); Set(J.LegL, -6 - down * 44); Set(J.KneeL, 6 + down * 70); Set(J.LegR, -down * 34); Set(J.KneeR, 5 + down * 66); Set(J.Drop, -down * .2f); Set(J.Twist, s > .6f ? Wave((s - .6f) / .4f * Mathf.PI) * 24 : 0); break; }
                case Act.Study: { bool ledger = habit % 3 != 0; Arms(-26, -78, ledger ? -26 + Wave(b * 5) * 2 : -26, -74 + (ledger ? Wave(b * 4.1f) * 5 : 0), 5, 5, 26, -26); Set(J.Lean, 5); Set(J.Nod, Mathf.Repeat(b * .08f, 1) < .78f ? 24 : 2); Set(J.Turn, Wave(b * .7f) * 6); break; }
                case Act.Wash: { float s = Wave(b * 5.2f), rest = Mathf.Repeat(b * .09f, 1) > .86f ? 1 : 0; Arms(-46 + s * 9 * (1 - rest), -30 - s * 12, -46 - s * 9 * (1 - rest), -30 + s * 12, 4, 4, 14, -14); Set(J.Lean, 30 - rest * 18); Set(J.Nod, 14); Set(J.Twist, s * 4); Set(J.LegL, -16); Set(J.KneeL, 22); Set(J.LegR, 4); Set(J.KneeR, 14); Set(J.Drop, -.05f); break; }
                case Act.Hang: { float s = Mathf.Repeat(b * .16f, 1), up = s < .3f ? Mathf.SmoothStep(0, 1, s / .3f) : s < .72f ? 1 : 1 - Mathf.SmoothStep(0, 1, (s - .72f) / .28f), peg = Wave(b * 5) * 6 * up; Arms(-22 - up * 128 + peg, -40 + up * 18, -22 - up * 128 - peg, -40 + up * 18, 8, 8, 10, -10); Set(J.Lean, 16 - up * 20); Set(J.Nod, 10 - up * 32); Set(J.Twist, Wave(b * .8f) * 8); break; }
                case Act.Cook: { float s = b * 2.6f; Arms(-20, -70, -44 + Wave(s) * 9, -46 + Mathf.Cos(s) * 9, 10, 8 + Mathf.Cos(s) * 5, 34, -10); Set(J.Lean, 13); Set(J.Nod, 18); Set(J.Twist, Wave(s * .5f) * 5); Set(J.Turn, Mathf.Repeat(b * .07f, 1) > .82f ? 34 : 0); break; }
                case Act.Chop:
                {
                    // Up over the shoulder, a short pause, and down with the whole back. Every few blows the wood is set up again.
                    float s = Mathf.Repeat(b * .42f, 1), up = s < .5f ? Mathf.SmoothStep(0, 1, s / .5f) : s < .6f ? 1 : s < .7f ? 1 - (s - .6f) / .1f : 0; if ((int)(b * .42f) % 4 == 3) { Arms(-58, -18, -30, -26, 6, 9, 18, -8); Set(J.Lean, 34); Set(J.Nod, 10); Set(J.LegL, -20); Set(J.KneeL, 30); Set(J.LegR, -8); Set(J.KneeR, 22); Set(J.Drop, -.05f); break; }
                    Arms(Mathf.Lerp(-56, -158, up), Mathf.Lerp(-16, -72, up), Mathf.Lerp(-52, -156, up), Mathf.Lerp(-14, -74, up), Mathf.Lerp(-19, -4, up), Mathf.Lerp(-15, -3, up), Mathf.Lerp(30, 62, up), Mathf.Lerp(-26, -56, up)); Set(J.Lean, Mathf.Lerp(33, -7, up)); Set(J.Nod, Mathf.Lerp(10, 16, up)); Set(J.LegL, Mathf.Lerp(-24, -10, up)); Set(J.KneeL, Mathf.Lerp(34, 9, up)); Set(J.LegR, Mathf.Lerp(2, 8, up)); Set(J.KneeR, Mathf.Lerp(20, 6, up)); Set(J.Drop, Mathf.Lerp(-.05f, 0, up)); break;
                }
                case Act.Search: { float s = Mathf.PerlinNoise(b * .13f, habit), low = Mathf.SmoothStep(0, 1, s * 1.7f - .55f); Arms(-18 - low * 24, -20, -24 - low * 30, -26, 8, 8); Set(J.Lean, 9 + low * 38); Set(J.LegL, -low * 36); Set(J.KneeL, 6 + low * 58); Set(J.LegR, -low * 20); Set(J.KneeR, 5 + low * 50); Set(J.Drop, -low * .15f); Set(J.Turn, Wave(b * .8f) * 28); break; }
                case Act.Shop: { float s = Mathf.Repeat(b * .14f, 1); if (s < .5f) { Arms(-12, -64, -44 + Wave(b * 1.4f) * 9, -38, 6, 6, 20, -4); Set(J.Lean, 13); Set(J.Nod, 15); } else { Arms(-14, -72, -10, -92, 6, 8, 26, -30); Set(J.Nod, 3); Set(J.Tilt, 9); } Set(J.Turn, Wave(b * .7f) * 14); break; }
                case Act.Guard: Habit(4 + habit % 2); Set(J.Turn, Mathf.Clamp(Wave(b * .33f) * 46, -34, 34)); Set(J.Twist, Wave(b * .33f) * 9); Set(J.Lean, -1); break;
                case Act.Pray: Arms(-40, -106, -40, -106, 3, 3, 34, -34); Set(J.Nod, 22 + Wave(b * .35f) * 5); Set(J.Lean, 7 + Wave(b * .9f)); break;
                case Act.Train: { float t = Mathf.Repeat(b * .55f + habit * .01f, 1), hit = t < .4f ? Mathf.SmoothStep(0, 1, t / .4f) : t < .52f ? 1 - (t - .4f) / .12f * 1.6f : Mathf.Lerp(-.6f, 0, (t - .52f) / .48f); Arms(-52 - hit * 46, -40 - hit * 42, -58 - hit * 50, -34 - hit * 48, 10, 10, 30, -12); Set(J.Twist, hit * 26); Set(J.Lean, 9 - hit * 9); Set(J.LegL, -24 + hit * 12); Set(J.KneeL, 26); Set(J.LegR, 18 - hit * 8); Set(J.KneeR, 14); Set(J.Drop, -.05f); Set(J.Turn, -hit * 18); break; }
                case Act.Play: { float hop = Mathf.Abs(Wave(b * 4.2f)), s = Wave(b * 3.1f + habit); Arms(-70 + s * 58, -40 - hop * 30, -70 - s * 58, -40 - hop * 30, 22, 22); Set(J.Drop, hop * .13f); Set(J.LegL, -hop * 18); Set(J.KneeL, hop * 34); Set(J.LegR, hop * 8); Set(J.KneeR, hop * 26); Set(J.Twist, Wave(b * 1.4f) * 26); Set(J.Turn, Wave(b * 1.1f) * 24); break; }
                default: Habit((int)(habit + beat / 17) % 6); break;
            }
        }
        // Six ways people really stand about. Everybody drifts from one to another in their own time.
        void Habit(int way)
        {
            float b = beat, breath = Wave(b * 1.5f), shift = Wave(b * .21f + habit); Set(J.Side, shift * 2.6f); Set(J.LegL, -Mathf.Max(0, shift) * 9); Set(J.KneeL, Mathf.Max(0, shift) * 15); Set(J.LegR, -Mathf.Max(0, -shift) * 9); Set(J.KneeR, Mathf.Max(0, -shift) * 15); Set(J.Lean, breath * .8f); Set(J.Twist, Wave(b * .27f) * 5);
            float around = Mathf.PerlinNoise(b * .16f, habit * .31f); Set(J.Turn, (around - .5f) * 74); Set(J.Nod, (Mathf.PerlinNoise(habit * .17f, b * .2f) - .4f) * 16);
            switch (way)
            {
                case 0: Arms(breath * 2, -12, -breath * 2, -12); break;                                 // easy, arms down
                case 1: Arms(4, -10, 20, -88, 5, 44, 0, -58); break;                                    // one hand on the hip
                case 2: Arms(-26 + breath, -98, -22 + breath, -102, 8, 8, 62, -58); break;              // arms folded
                case 3: Arms(-14 + breath, -58, -14 + breath, -58, 5, 5, 44, -44); break;               // hands clasped in front
                case 4: Arms(26, -34, 26, -34, 9, 9, 52, -52); Set(J.Lean, -2); break;                  // hands behind the back
                default: Arms(20, -88, 20, -88, 44, 44, 58, -58); break;                                // both hands on the hips
            }
        }
        void Sitting(Act act)
        {
            float b = beat; Set(J.LegL, -84); Set(J.KneeL, 82 + Wave(b * .3f) * 6); Set(J.LegR, -82); Set(J.KneeR, 78 - Wave(b * .24f) * 8); Set(J.Drop, -.42f); Set(J.Side, Wave(b * .2f) * 2); if (act == Act.Serve || act == Act.Weave || act == Act.Study || act == Act.Cook) return;
            float eat = Mathf.Repeat(b * .16f, 1); Set(J.Lean, 3 + Wave(b * .4f) * 2); Set(J.Turn, (Mathf.PerlinNoise(b * .18f, habit * .3f) - .5f) * 80); Set(J.Nod, 4); if (eat < .24f && habit % 2 == 0) Arms(-22, -48, -40, -118 + Mathf.Abs(eat - .12f) * 300, 5, 5, 16, -22); else Arms(-22, -48, -22, -48, 6, 6, 18, -18);
        }
        void Carrying(bool walking, Act act)
        {
            if (holding == Hold.Book) { Arms(-30, -76, -30, -76, 5, 5, 24, -24); if (Mathf.Repeat(beat * .07f + habit * .001f, 1) > .95f) { Set(J.ArmR, -40); Set(J.ElbowR, -92); } }
            else if (holding == Hold.Garment || holding == Hold.Ladle || holding == Hold.Axe) { } else if (holding == Hold.Log || holding == Hold.Firewood) { if (walking || act != Act.Carry) Arms(-34, -62, -34, -62, 8, 8, 12, -12); if (walking) Set(J.Lean, -4); }
            else if (holding == Hold.Crate) { if (walking || act != Act.Carry) Arms(-34, -62, -34, -62, 7, 7, 10, -10); if (walking) Set(J.Lean, -3); }
            else if (holding == Hold.Ore || holding == Hold.Sheaf || holding == Hold.Cloth || holding == Hold.Bread || holding == Hold.Parcel) { if (walking || act != Act.Carry) { float up = holding == Hold.Bread ? -14 : 0; Arms(-34 + up, -62 + up * .4f, -34 + up, -62 + up * .4f, 9, 9, 10, -10); } if (walking) Set(J.Lean, holding == Hold.Ore ? -6 : -3); }
            else if (holding == Hold.Sack || holding == Hold.Charcoal) { if (walking || act != Act.Carry) { Set(J.ArmR, -58); Set(J.ElbowR, -112); Set(J.OutR, 12); Set(J.InR, -8); Set(J.ArmL, 22); Set(J.ElbowL, -30); Set(J.Lean, 13); Set(J.Nod, -9); } }  // over the shoulder
            else if (holding == Hold.Timber) { if (walking || act != Act.Carry) { Set(J.ArmR, -76); Set(J.ElbowR, -88); Set(J.OutR, 16); Set(J.InR, -14); Set(J.Side, -3); } }
            else if (holding == Hold.Basket || holding == Hold.Tools) { if (walking || act != Act.Carry) { Set(J.ArmR, -8 + to[(int)J.ArmR] * .15f); Set(J.ElbowR, holding == Hold.Basket ? -74 : -10); Set(J.OutR, 13); Set(J.InR, 0); } }
            else if (holding == Hold.Letters || holding == Hold.Staff && !walking) { }
            else if (holding == Hold.Spear || holding == Hold.Staff) { Set(J.ArmR, -12); Set(J.ElbowR, -62); Set(J.OutR, 12); Set(J.InR, 0); }
            else if (holding == Hold.Bucket) { if (walking || act != Act.Water) { Set(J.ArmR, to[(int)J.ArmR] * .25f); Set(J.ElbowR, -4); Set(J.OutR, 11); Set(J.InR, 0); Set(J.Side, 4); } }
            else if (holding == Hold.Shield && walking) { Set(J.ArmR, -18); Set(J.ElbowR, -60); }
        }
        // Hands and head follow the feeling of the words. The strength swells and dies away with the sentence.
        void Gesture()
        {
            float t = toneLong - Mathf.Max(0, toneFor), part = Mathf.Clamp01(t / toneLong), swell = Mathf.Clamp01(Mathf.Min(t * 4, toneFor * 3)), b = beat * 5.2f; bool left = habit % 3 == 0, busy = holding != Hold.Nothing;
            void Mix(J j, float v, float w = 1) => to[(int)j] = Mathf.Lerp(to[(int)j], v, swell * w);
            void Hand(bool l, float arm, float elbow, float outward, float inward) { if (busy && !l) return; Mix(l ? J.ArmL : J.ArmR, arm); Mix(l ? J.ElbowL : J.ElbowR, elbow); Mix(l ? J.OutL : J.OutR, outward); Mix(l ? J.InL : J.InR, l ? -inward : inward); }
            Mix(J.Nod, Wave(b * .9f) * 4 + 1); Mix(J.Tilt, Wave(b * .33f) * 5);
            switch (tone)
            {
                case Tone.Ask: Hand(left, -26, -74 + Wave(b * .6f) * 8, 16, 26); Mix(J.Tilt, left ? 11 : -11); Mix(J.Lean, 6); Mix(J.Nod, -4); break;
                case Tone.Laugh: { float shake = Mathf.Abs(Wave(b * 2.4f)); Hand(true, -20, -82, 8, -44); Hand(false, -16, -50, 16, 0); Mix(J.Lean, -5 + shake * 6); Mix(J.Nod, -13 + shake * 5); Mix(J.Drop, to[(int)J.Drop] - shake * .02f); break; }
                case Tone.Sad: Hand(true, -12, -52, 3, -40); Hand(false, -12, -52, 3, -40); Mix(J.Nod, 21); Mix(J.Lean, 8); Mix(J.Turn, Wave(b * .3f) * 8, .6f); break;
                case Tone.Angry: { float jab = Mathf.Max(0, Wave(b * 1.4f)); Hand(left, -40 - jab * 24, -66 + jab * 34, 7, -8); Hand(!left, 10, -80, 38, -50); Mix(J.Lean, 7 + jab * 5); Mix(J.Nod, 5 + jab * 6); break; }
                case Tone.Point: Hand(left, part < .7f ? -72 : -22, part < .7f ? -12 : -52, part < .7f ? 30 : 8, 0); Mix(J.Turn, (left ? -1 : 1) * (part < .45f ? 34 : 0), .8f); break;
                case Tone.Shrug: { float up = Mathf.Sin(Mathf.Clamp01(part * 1.4f) * Mathf.PI); Hand(true, -12 - up * 10, -78, 14 + up * 18, 40 * up); Hand(false, -12 - up * 10, -78, 14 + up * 18, 40 * up); Mix(J.Tilt, up * 10); Mix(J.Drop, to[(int)J.Drop] + up * .015f); break; }
                case Tone.Agree: Mix(J.Nod, 6 + Mathf.Abs(Wave(b * 1.1f)) * 14); Hand(left, -18, -58, 7, 0); break;
                case Tone.Refuse: Mix(J.Turn, to[(int)J.Turn] + Wave(b * 1.5f) * 20); Hand(left, -28, -84, 10, 30 + Wave(b * 1.5f) * 20); Mix(J.Lean, -4); break;
                case Tone.Greet: Hand(left, -96, -72, 24, 14 + Wave(b * 2.2f) * 22); Mix(J.Nod, 6); break;
                case Tone.Whisper: Hand(left, -34, -112, 16, -30); Mix(J.Lean, 14); Mix(J.Nod, 5); break;
                case Tone.Thank: Hand(left, -22, -98, 6, -44); Mix(J.Lean, 9); Mix(J.Nod, 13); break;
                default: { float s = Wave(b * .8f), q = Wave(b * .53f + habit); Hand(left, -26 + s * 9, -72 + q * 16, 11, 14 + s * 16); if (habit % 4 > 1) Hand(!left, -20 - q * 8, -62 + s * 12, 10, 10 - q * 14); break; }
            }
        }
        void Glance()
        {
            var d = transform.InverseTransformPoint(watch) - new Vector3(0, 1.5f, 0); float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; if (Mathf.Abs(yaw) > 125) return; yaw = Mathf.Clamp(yaw, -88, 88); float w = Mathf.Clamp01(watching * 4 + .3f), chest = holding == Hold.Nothing ? .22f : .1f;
            to[(int)J.Turn] = Mathf.Lerp(to[(int)J.Turn], Mathf.Clamp(yaw * (1 - chest), -70, 70) + (toneFor > 0 ? to[(int)J.Turn] * .3f : 0), w); to[(int)J.Twist] = Mathf.Lerp(to[(int)J.Twist], yaw * chest, w * .8f); to[(int)J.Nod] += Mathf.Clamp(-Mathf.Atan2(d.y, Mathf.Max(.3f, new Vector2(d.x, d.z).magnitude)) * Mathf.Rad2Deg, -25, 35) * w * .7f;
        }
        void Blow(float seconds)
        {
            swingFor -= seconds; float t = 1 - Mathf.Clamp01(swingFor / swingLong), cut = t < .4f ? Mathf.SmoothStep(0, 1, t / .4f) : 1 - (t - .4f) / .6f; float r = t < .4f ? Mathf.Lerp(-20, swingBig ? -160 : -110, cut) : Mathf.Lerp(-30, swingBig ? -160 : -110, cut * cut);
            Set(J.ArmR, r); Set(J.ElbowR, t < .4f ? -70 * cut : -14); Set(J.OutR, 10); Set(J.InR, 0); if (swingBig) { Set(J.ArmL, r * .85f); Set(J.ElbowL, t < .4f ? -70 * cut : -30); Set(J.InL, 34); } Set(J.Twist, Mathf.Lerp(-24, 26, t)); Set(J.Lean, swingBig ? 14 : 7);
        }
        void Apply(bool lying, float size)
        {
            float N(J j) => now[(int)j]; if (lying)
            {
                // On the back, the top of the head towards this body's own front, which is where the pillow is for everybody the town turns round in bed. Whoever is short lies on the same pillow and the same mattress.
                root.localPosition = new Vector3(0, .57f / size + .12f, .84f / size - 1.76f); root.localRotation = Quaternion.Euler(-90, 180, 0);
            }
            else { root.localPosition = new Vector3(0, N(J.Drop), 0); root.localRotation = Quaternion.identity; }
            if (body != null) body.localRotation = Quaternion.Euler(N(J.Lean), N(J.Twist), N(J.Side)); if (head != null) head.localRotation = Quaternion.Euler(N(J.Nod) - N(J.Lean) * .6f, N(J.Turn), N(J.Tilt));
            armL.localRotation = Quaternion.Euler(N(J.ArmL), 0, -N(J.OutL)); armR.localRotation = Quaternion.Euler(N(J.ArmR), 0, N(J.OutR));
            if (foreL != null) { foreL.localRotation = Quaternion.Euler(0, N(J.InL), 0) * Quaternion.Euler(N(J.ElbowL), 0, 0); foreR.localRotation = Quaternion.Euler(0, N(J.InR), 0) * Quaternion.Euler(N(J.ElbowR), 0, 0); }
            legL.localRotation = Quaternion.Euler(N(J.LegL), 0, 0); legR.localRotation = Quaternion.Euler(N(J.LegR), 0, 0); if (shinL != null) { shinL.localRotation = Quaternion.Euler(N(J.KneeL), 0, 0); shinR.localRotation = Quaternion.Euler(N(J.KneeR), 0, 0); }
        }
    }
}
