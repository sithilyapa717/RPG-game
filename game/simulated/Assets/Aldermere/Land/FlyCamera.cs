using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>
    /// The camera. With a Hero it follows that character, and F lifts it off to fly freely over the land.
    /// Without one it walks at eye height by itself. When flying, WASD moves, Q and E go down and up, the wheel changes speed and Shift is five times faster.
    /// </summary>
    public sealed class FlyCamera : MonoBehaviour
    {
        [Tooltip("The character this camera follows. Leave empty to walk around as a bare camera.")] public Hero hero;
        [Tooltip("Metres per second. A normal walk is about 1.1 to 1.4.")] public float walk = 1.25f; public float run = 5;
        public bool flying; public float flySpeed = 60;
        [Tooltip("Eye height above the ground.")] public float clearance = 1.7f;
        float yaw, pitch;

        /// <summary>Where the player is, at eye height. While flying or riding this is the camera itself.</summary>
        public Vector3 At => hero != null && enabled && !flying ? hero.transform.position + Vector3.up * clearance : transform.position;
        public Quaternion Look => hero != null && enabled && !flying ? Quaternion.Euler(hero.Pitch, hero.Yaw, 0) : transform.rotation;
        /// <summary>Moves the player. The position is at eye height.</summary>
        public void Put(Vector3 at, Quaternion look)
        {
            transform.SetPositionAndRotation(at, look); yaw = look.eulerAngles.y; pitch = Mathf.DeltaAngle(0, look.eulerAngles.x);
            if (hero != null) hero.Put(at - Vector3.up * clearance, yaw, pitch);
        }
        public void Fly(bool on)
        {
            if (flying == on) return; if (on) { yaw = transform.eulerAngles.y; pitch = Mathf.DeltaAngle(0, transform.eulerAngles.x); flying = true; return; }
            flying = false; var world = LandWorld.Current; if (hero == null || world == null || world.Map == null) return; var p = transform.position; p.y = world.Ground(p) + clearance; Put(p, Quaternion.Euler(12, yaw, 0));
        }

        void OnEnable() { yaw = transform.eulerAngles.y; pitch = Mathf.DeltaAngle(0, transform.eulerAngles.x); }
        void Update()
        {
            var k = Keyboard.current; var m = Mouse.current; if (k == null || m == null) return;
            if (k.fKey.wasPressedThisFrame && !Hero.Held && (hero == null || !hero.Under)) Fly(!flying);
            if (hero != null && !flying) return;
            if (m.rightButton.isPressed) { var d = m.delta.ReadValue() * .12f; yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, -89, 89); }
            float wheel = m.scroll.ReadValue().y; if (flying && wheel != 0 && !TownHud.Over) flySpeed = Mathf.Clamp(flySpeed * (wheel > 0 ? 1.25f : .8f), 2, 1500);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0); Vector3 v = default; bool fast = k.leftShiftKey.isPressed;
            if (k.wKey.isPressed) v.z++; if (k.sKey.isPressed) v.z--; if (k.dKey.isPressed) v.x++; if (k.aKey.isPressed) v.x--;
            v = (flying ? transform.rotation : Quaternion.Euler(0, yaw, 0)) * v; if (flying) { if (k.eKey.isPressed) v.y++; if (k.qKey.isPressed) v.y--; }
            var p = transform.position + Vector3.ClampMagnitude(v, 1) * ((flying ? flySpeed * (fast ? 5 : 1) : fast ? run : walk) * Time.unscaledDeltaTime);
            var world = LandWorld.Current; if (world != null && world.Map != null) { float ground = world.Ground(p) + clearance; p.y = flying ? Mathf.Max(p.y, ground) : ground; }
            transform.position = p;
        }
    }
}
