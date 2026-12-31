using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>
    /// The character you play. WASD walks, Shift runs, Space jumps, hold right mouse to look around and use the wheel to zoom.
    /// The camera follows behind. F lifts the camera off to fly freely; F again sets the character down below it.
    /// </summary>
    [RequireComponent(typeof(CharacterController)), DefaultExecutionOrder(20)]
    public sealed class Hero : MonoBehaviour
    {
        public FlyCamera view; public PersonRig rig;
        [Tooltip("Metres per second.")] public float walk = 2.1f; public float run = 6, jump = 5.2f;
        [Tooltip("How far the camera stays behind.")] public float distance = 4.8f; public float shoulder = 1.55f;
        public float Yaw { get; private set; } public float Pitch { get; private set; } = 12;
        /// <summary>Set while the camera watches somebody else.</summary>
        public Transform Watching { get; set; }
        public bool Here => view != null && view.enabled && !view.flying;
        /// <summary>Set while a conversation is open or you are down: the keys do not move you.</summary>
        public static bool Held; public float Slow { get; set; } = 1;
        /// <summary>The floor you stand on below ground, or not a number in the open.</summary>
        public float Deep { get; set; } = float.NaN; public bool Under => !float.IsNaN(Deep);
        Vector3 push; float dashing, dashSpeed; Vector3 dashWay;
        public void Dash(float speed, float seconds) { var k = Keyboard.current; var way = Vector3.zero; if (k != null) { if (k.wKey.isPressed) way.z++; if (k.sKey.isPressed) way.z--; if (k.dKey.isPressed) way.x++; if (k.aKey.isPressed) way.x--; } if (way == Vector3.zero) way.z = -1; dashWay = Quaternion.Euler(0, Yaw, 0) * way.normalized; dashSpeed = speed; dashing = seconds; }
        public void Shove(Vector3 by) => push = by;
        public void Face(float yaw) => transform.rotation = Quaternion.Euler(0, yaw, 0);
        bool eyes; CharacterController body; float fall, shown; Vector3 last; Renderer[] looks; bool visible = true;

        void Awake() { body = GetComponent<CharacterController>(); looks = rig.GetComponentsInChildren<Renderer>(true); shown = distance; last = transform.position; rig.Take(Hold.Nothing); }
        public void Put(Vector3 feet, float yaw, float pitch)
        {
            if (body == null) Awake(); body.enabled = false; transform.SetPositionAndRotation(feet, Quaternion.Euler(0, yaw, 0)); body.enabled = true; fall = 0; last = feet; Yaw = yaw; Pitch = Mathf.Clamp(pitch, -35, 75); Watching = null; Follow(true);
        }
        // Whatever you carry comes and goes with you.
        void Show(bool on) { if (visible == on && (on || Time.frameCount % 20 != 0)) return; visible = on; foreach (var r in rig.GetComponentsInChildren<Renderer>(true)) r.enabled = on; }

        void Update()
        {
            var world = LandWorld.Current; if (world == null || world.Map == null) return;
            if (!Here) { body.enabled = false; if (view != null && !view.enabled) Show(false); return; }
            if (!body.enabled) { body.enabled = true; last = transform.position; }
            var k = Keyboard.current; var m = Mouse.current; float dt = Mathf.Min(Time.deltaTime, 0.05f); var go = Vector3.zero;
            if (m != null && !Held)
            {
                if (m.rightButton.isPressed) { var d = m.delta.ReadValue() * .12f; Yaw += d.x; Pitch = Mathf.Clamp(Pitch - d.y, -35, 75); }
                float wheel = m.scroll.ReadValue().y; if (wheel != 0 && !TownHud.Over) distance = Mathf.Clamp(distance * (wheel > 0 ? .88f : 1.14f), 1.6f, 16);
            }
            if (Held) { if (Adventure.Current != null && Adventure.Current.You != null && Adventure.Current.You.Down > 0) return; k = null; }
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) go.z++; if (k.sKey.isPressed || k.downArrowKey.isPressed) go.z--; if (k.dKey.isPressed || k.rightArrowKey.isPressed) go.x++; if (k.aKey.isPressed || k.leftArrowKey.isPressed) go.x--;
                if (go != Vector3.zero) Watching = null;
            }
            Move(world, Quaternion.Euler(0, Yaw, 0) * Vector3.ClampMagnitude(go, 1) * (k != null && k.leftShiftKey.isPressed ? run : walk) * Slow, k != null && k.spaceKey.wasPressedThisFrame, dt);
        }

        public void Move(LandWorld world, Vector3 pace, bool leap, float dt)
        {
            if (dashing > 0) { dashing -= dt; pace = dashWay * dashSpeed; } if (push != Vector3.zero) { pace += push; push = Vector3.MoveTowards(push, Vector3.zero, dt * 16); }
            float ground = Under ? Deep : world.Ground(transform.position); bool solid = Under || world.Detailed(transform.position);
            // Until the detailed ground has loaded, stand on the known height instead of falling through.
            if (!solid) { var p = transform.position + pace * dt; p.y = world.Ground(p); body.enabled = false; transform.position = p; body.enabled = true; fall = 0; }
            else
            {
                fall = body.isGrounded && fall < 0 ? -2 : fall - 14 * dt; if (leap && body.isGrounded) fall = jump;
                body.Move((pace + Vector3.up * fall) * dt); if (transform.position.y < ground - 0.4f) { var p = transform.position; p.y = ground + 0.05f; body.enabled = false; transform.position = p; body.enabled = true; fall = 0; }
            }
            if (LivingTown.Current != null) { var push = LivingTown.Current.Crowding(transform.position); if (push != Vector3.zero) body.Move(push * dt * 3); }
            if (pace.sqrMagnitude > 0.01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(pace), 1 - Mathf.Exp(-14 * dt));
            var step = transform.position - last; step.y = 0; last = transform.position; rig.Pose(Town.Act.Idle, step.magnitude < 3 ? step.magnitude : 0, false, false, dt);
        }

        void LateUpdate() { if (Here) Follow(false); }
        void Follow(bool now)
        {
            if (view == null) return; Vector3 from = (Watching != null ? Watching.position : transform.position) + Vector3.up * shoulder; var look = Quaternion.Euler(Pitch, Yaw, 0); float room = distance;
            if (Physics.SphereCast(from, 0.22f, look * Vector3.back, out var hit, distance, ~(1 << 2), QueryTriggerInteraction.Ignore)) room = Mathf.Max(0.05f, hit.distance);
            // In a small room there is no space behind you, so you see it with your own eyes.
            if (Watching == null) { eyes = room < (eyes ? 1.9f : 1.45f); if (eyes) room = 0.05f; } else eyes = false;
            shown = now || room < shown ? room : Mathf.Lerp(shown, room, 1 - Mathf.Exp(-6 * Time.unscaledDeltaTime));
            var at = from + look * Vector3.back * shown; var world = LandWorld.Current; if (world != null && world.Map != null) at.y = Mathf.Max(at.y, (Under ? Deep : world.Ground(at)) + 0.25f);
            view.transform.SetPositionAndRotation(at, look); Show(Watching != null || shown > 0.75f);
        }
    }
}
