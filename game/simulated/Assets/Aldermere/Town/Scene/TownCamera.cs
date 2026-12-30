using UnityEngine;
using UnityEngine.InputSystem;

namespace Aldermere.Town.Scene
{
    public sealed class TownCamera : MonoBehaviour
    {
        public Vector3 focus = new Vector3(-28, 1, 7);
        public float yaw = 12, pitch = 34, distance = 15;
        public Transform Follow { get; set; }
        public bool OverPanel { get; set; }

        void LateUpdate()
        {
            var k = Keyboard.current; var m = Mouse.current; Vector2 move = Vector2.zero;
            if (k != null)
            {
                if (k.wKey.isPressed || k.upArrowKey.isPressed) move.y++; if (k.sKey.isPressed || k.downArrowKey.isPressed) move.y--;
                if (k.dKey.isPressed || k.rightArrowKey.isPressed) move.x++; if (k.aKey.isPressed || k.leftArrowKey.isPressed) move.x--;
                if (k.qKey.isPressed) yaw += 80 * Time.unscaledDeltaTime; if (k.eKey.isPressed) yaw -= 80 * Time.unscaledDeltaTime;
            }
            if (m != null && !OverPanel)
            {
                if (m.rightButton.isPressed) { var d = m.delta.ReadValue(); yaw += d.x * 0.2f; pitch = Mathf.Clamp(pitch - d.y * 0.15f, 12, 82); }
                distance = Mathf.Clamp(distance * (1 - Mathf.Clamp(m.scroll.ReadValue().y, -1, 1) * 0.12f), 5, 95);
            }
            if (move != Vector2.zero) { Follow = null; focus += Quaternion.Euler(0, yaw, 0) * new Vector3(move.x, 0, move.y) * distance * 0.9f * Time.unscaledDeltaTime; }
            if (Follow != null) focus = Vector3.Lerp(focus, Follow.position + Vector3.up, Time.unscaledDeltaTime * 5);
            Place();
        }
        public void Place() { var r = Quaternion.Euler(pitch, yaw, 0); transform.SetPositionAndRotation(focus - r * Vector3.forward * distance, r); }
    }
}
