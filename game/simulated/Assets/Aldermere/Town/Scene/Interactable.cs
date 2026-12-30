using System.Collections.Generic;
using UnityEngine;

namespace Aldermere.Town.Scene
{
    /// Tag any model with this and residents can use it. They only care what it can do, who owns it and whether it is free.
    public sealed class Interactable : MonoBehaviour
    {
        [Tooltip("Unique name of this object, for example anvil-2.")] public string id;
        [Tooltip("What people call it. The rules never read this.")] public string kind;
        [Tooltip("heat, shape, bind, weave, write, cook, sleep, sit, store, trade or watch.")] public List<string> can = new List<string>();
        [Tooltip("Place it belongs to, for example forge. Empty means the nearest one.")] public string place;
        [Tooltip("Person ID of the owner. Empty means anyone may use it.")] public string owner;
        [Min(1)] public int slots = 1;
        public bool broken;
        [Tooltip("Shown only while somebody uses it, such as fire or a glowing workpiece.")] public GameObject whenUsed;
        public Thing Thing { get; set; }

        public void Show()
        {
            if (Thing == null) return;
            broken = Thing.Broken; bool used = false;
            foreach (var p in Thing.Users) used |= p.Working || p.Asleep;
            if (whenUsed != null && whenUsed.activeSelf != used) whenUsed.SetActive(used);
            transform.localRotation = Quaternion.Euler(Thing.Broken ? 14 : 0, transform.localEulerAngles.y, 0);
        }
    }
}
