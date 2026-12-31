using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    public enum Hold { Nothing, Crate, Hammer, Broom, Spear, Bucket, Shield }

    /// <summary>A placeholder body made of five parts. Swings them for walking, working, sitting and sleeping. Swap the meshes for your own model later.</summary>
    public sealed class PersonRig : MonoBehaviour
    {
        public Transform body, armL, armR, legL, legR;
        [Tooltip("In the order crate, hammer, broom, spear, bucket, shield.")] public GameObject[] held = new GameObject[0];
        float stride, beat; Hold holding = Hold.Nothing; bool fresh = true;
        public float Height { get; set; } = 1.76f;

        float swingFor, swingLong; bool swingBig;
        /// <summary>One blow with whatever is in the right hand.</summary>
        public void Swing(float seconds, bool big) { swingFor = swingLong = seconds; swingBig = big; }
        public void Take(Hold h)
        {
            if (h == holding && !fresh) return; holding = h; fresh = false;
            for (int i = 0; i < held.Length; i++) if (held[i] != null) held[i].SetActive(i + 1 == (int)h);
        }

        /// <param name="moved">Metres walked since the last frame.</param>
        public void Pose(Act act, float moved, bool lying, bool seated, float seconds)
        {
            bool walking = moved > 0.002f; float size = Mathf.Max(0.3f, transform.localScale.y);
            stride = walking ? stride + Mathf.Min(moved * 2.6f / size, 0.9f) : Mathf.MoveTowards(Mathf.Repeat(stride, Mathf.PI), 0, seconds * 6); beat += seconds;
            float swing = Mathf.Sin(stride) * (walking ? 30 : 12) * (walking ? 1 : 0), l = -swing * 0.8f, r = swing * 0.8f, lean = walking ? 3 : 0, bob = walking ? Mathf.Abs(Mathf.Cos(stride)) * 0.04f : 0, turn = 0, tiltL = 0, tiltR = 0;
            float legA = swing, legB = -swing;
            if (holding == Hold.Crate) l = r = -72; else if (holding == Hold.Spear) r = -28; else if (holding == Hold.Bucket || holding == Hold.Shield) r = walking ? 4 : 0;
            if (!walking && !lying) switch (act)
            {
                case Act.Hammer: { float h = Mathf.Repeat(beat * 1.1f, 1); r = h < 0.6f ? Mathf.Lerp(-55, -150, Mathf.SmoothStep(0, 1, h / 0.6f)) : Mathf.Lerp(-150, -48, (h - 0.6f) / 0.16f); l = -48; lean = h < 0.6f ? 6 : 13; break; }
                case Act.Weave: l = -68 + Mathf.Sin(beat * 3) * 14; r = -68 - Mathf.Sin(beat * 3) * 14; lean = 7; break;
                case Act.Serve: l = -42 + Mathf.Sin(beat * 1.3f) * 10; r = -50 + Mathf.Sin(beat * 1.9f) * 22; lean = 5; turn = Mathf.Sin(beat * 0.5f) * 14; break;
                case Act.Sweep: l = -48; r = -46; turn = Mathf.Sin(beat * 2.4f) * 26; lean = 10; break;
                case Act.Talk: r = -30 + Mathf.Sin(beat * 2.1f) * 24; l = -8 + Mathf.Sin(beat * 1.1f) * 8; turn = Mathf.Sin(beat * 0.6f) * 9; break;
                case Act.Shop: r = -52 + Mathf.Sin(beat * 1.2f) * 14; lean = 7; break;
                case Act.Water: l = r = -56 + Mathf.Sin(beat * 2) * 20; lean = 14; break;
                case Act.Study: l = r = -55; lean = 10; break;
                case Act.Search: turn = Mathf.Sin(beat * 0.9f) * 34; r = -10; lean = 7; break;
                case Act.Play: bob = Mathf.Abs(Mathf.Sin(beat * 5)) * 0.18f; l = -120 + Mathf.Sin(beat * 7) * 30; r = -120 - Mathf.Sin(beat * 7) * 30; turn = Mathf.Sin(beat * 1.5f) * 40; break;
                case Act.Guard: turn = Mathf.Sin(beat * 0.35f) * 22; break;
                default: turn = Mathf.Sin(beat * 0.4f) * 8; l = r = Mathf.Sin(beat * 1.4f) * 2; break;
            }
            if (seated) { legA = legB = -84; bob = -0.42f; lean = 0; if (act != Act.Serve && act != Act.Weave) { l = -28; r = -34 + Mathf.Sin(beat * 0.8f) * 10; } }
            if (lying) { legA = legB = l = r = 0; tiltL = -4; tiltR = 4; }
            if (swingFor > 0 && !lying) { swingFor -= seconds; float t = 1 - Mathf.Clamp01(swingFor / swingLong), cut = t < .4f ? Mathf.SmoothStep(0, 1, t / .4f) : 1 - (t - .4f) / .6f; r = t < .4f ? Mathf.Lerp(-30, swingBig ? -185 : -130, cut) : Mathf.Lerp(-25, swingBig ? -185 : -130, cut * cut); if (swingBig) l = r * .8f; turn = Mathf.Lerp(-24, 26, t); lean = swingBig ? 14 : 7; }
            // Limbs hang from the body, so leaning and turning carries them along.
            var pose = lying ? Quaternion.Euler(-90, 0, 0) : Quaternion.Euler(lean, turn, 0);
            transform.GetChild(0).localPosition = lying ? new Vector3(0, 0.66f / size, -0.85f) : new Vector3(0, bob, 0);
            transform.GetChild(0).localRotation = lying ? pose : Quaternion.Euler(0, turn, 0); body.localRotation = lying ? Quaternion.identity : Quaternion.Euler(lean, 0, 0);
            armL.localRotation = Quaternion.Euler(l + lean, 0, tiltL); armR.localRotation = Quaternion.Euler(r + lean, 0, tiltR); legL.localRotation = Quaternion.Euler(legA, 0, 0); legR.localRotation = Quaternion.Euler(legB, 0, 0);
        }
    }
}
