using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Land
{
    /// <summary>For looking around in Play. Hold right mouse to look, WASD to walk, Shift to run. F switches between walking and flying; when flying, Q and E go down and up and the wheel changes speed.</summary>
    public sealed class FlyCamera : MonoBehaviour
    {
        [Tooltip("Metres per second. A normal walk is about 1.1 to 1.4.")] public float walk = 1.25f; public float run = 5;
        public bool flying; public float flySpeed = 60;
        [Tooltip("Eye height above the ground.")] public float clearance = 1.7f;
        float yaw, pitch;

        void OnEnable() { yaw = transform.eulerAngles.y; pitch = Mathf.DeltaAngle(0, transform.eulerAngles.x); }
        void Update()
        {
            var k = Keyboard.current; var m = Mouse.current; if (k == null || m == null) return;
            if (k.fKey.wasPressedThisFrame) flying = !flying;
            if (m.rightButton.isPressed) { var d = m.delta.ReadValue() * .12f; yaw += d.x; pitch = Mathf.Clamp(pitch - d.y, -89, 89); }
            float wheel = m.scroll.ReadValue().y; if (flying && wheel != 0) flySpeed = Mathf.Clamp(flySpeed * (wheel > 0 ? 1.25f : .8f), 2, 1500);
            transform.rotation = Quaternion.Euler(pitch, yaw, 0); Vector3 v = default; bool fast = k.leftShiftKey.isPressed;
            if (k.wKey.isPressed) v.z++; if (k.sKey.isPressed) v.z--; if (k.dKey.isPressed) v.x++; if (k.aKey.isPressed) v.x--;
            v = (flying ? transform.rotation : Quaternion.Euler(0, yaw, 0)) * v; if (flying) { if (k.eKey.isPressed) v.y++; if (k.qKey.isPressed) v.y--; }
            var p = transform.position + Vector3.ClampMagnitude(v, 1) * ((flying ? flySpeed * (fast ? 5 : 1) : fast ? run : walk) * Time.unscaledDeltaTime);
            var world = LandWorld.Current; if (world != null && world.Map != null) { float ground = world.Ground(p) + clearance; p.y = flying ? Mathf.Max(p.y, ground) : ground; }
            if(!flying && world && world.TryGetComponent<TownMarket>(out var market) && market.Blocked(p) && !market.Blocked(transform.position)) return;
            transform.position = p;
        }
    }
}
