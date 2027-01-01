using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    public sealed partial class LivingTown
    {
        sealed class Gate { public Transform Leaf; public BoxCollider Stop; public float Turn = Cellgate.Open, Want = Cellgate.Open; }
        readonly List<Gate> cellgates = new List<Gate>(); Transform vault; static Mesh gateShape; float nextGates; readonly bool[] kept = new bool[Gaol.Cells + 1], passing = new bool[Gaol.Cells + 1];
        /// <summary>For tests: how many cells are shut right now.</summary>
        public int ShutCells { get { int n = 0; foreach (var g in cellgates) if (g.Turn < 1) n++; return n; } }

        void Cells(Vector3 eye)
        {
            if (!InCity || !Plan.Sites.TryGetValue("manor", out var castle) || castle.Model != "Castle" || EstateArt.Get == null || HouseOf("manor") is not Transform house || Flat(house.position - eye).sqrMagnitude > 110 * 110) return;
            if (vault != house) Hang(house); bool first = nextGates == 0; if (Time.unscaledTime > nextGates) { nextGates = Time.unscaledTime + .15f; Count(castle, house, eye); }
            float step = Time.deltaTime * 130 * (time.running ? Mathf.Clamp(time.speedUp, 1, 8) : 1); foreach (var g in cellgates) if (g.Turn != g.Want) { g.Turn = first ? g.Want : Mathf.MoveTowards(g.Turn, g.Want, step); g.Leaf.localRotation = Swing(cellgates.IndexOf(g) + 1, g.Turn); }
        }
        static Quaternion Swing(int cell, float open) { Gaol.Door(cell, out _, out _, out float turn); return Quaternion.Euler(0, turn - open, 0); }
        void Hang(Transform house)
        {
            vault = house; cellgates.Clear(); nextGates = 0; if (gateShape == null) { var k = new Kit(); Cellgate.Shape(k); gateShape = k.Bake("Barred gate"); }
            for (int cell = 1; cell <= Gaol.Cells; cell++)
            {
                Gaol.Door(cell, out float x, out float z, out float turn); float s = turn == 0 ? 1 : -1; var g = new GameObject("Cell gate " + cell); g.transform.SetParent(house, false); g.transform.localPosition = new Vector3(x + s * Cellgate.Hinge, Gaol.Floor, z + s * Cellgate.Ahead); g.transform.localRotation = Swing(cell, Cellgate.Open);
                g.AddComponent<MeshFilter>().sharedMesh = gateShape; g.AddComponent<MeshRenderer>().sharedMaterial = EstateArt.Get.paint; var stop = g.AddComponent<BoxCollider>(); stop.center = new Vector3(Cellgate.Wide / 2, Cellgate.High / 2, 0); stop.size = new Vector3(Cellgate.Wide, Cellgate.High, .09f); cellgates.Add(new Gate { Leaf = g.transform, Stop = stop });
            }
        }
        // Who is in which cell, and who is just going through a door. Nobody shuts a gate on you.
        void Count(TownPlan.Site castle, Transform house, Vector3 eye)
        {
            System.Array.Clear(kept, 0, kept.Length); System.Array.Clear(passing, 0, passing.Length); var you = house.InverseTransformPoint(eye);
            if (folks.TryGetValue(Area, out var folk)) foreach (var w in folk.All)
            {
                int cell = w.Who.Cell; if (cell <= 0 || cell > Gaol.Cells || !w.Known || w.Sight.Above <= 0) continue; Gaol.Door(cell, out float x, out float z, out float turn); var at = house.InverseTransformPoint(Place(w.Sight.E, w.Sight.N)); float deep = (z - at.z) * (turn == 0 ? 1 : -1), side = Mathf.Abs(at.x - x);
                if (side < 2 && deep > .2f && deep < 5) kept[cell] = true; if (w.Sight.Moving && side < 1.6f && deep > -2.2f && deep < 1.1f) passing[cell] = true;
            }
            for (int cell = 1; cell <= Gaol.Cells; cell++) { Gaol.Door(cell, out float x, out float z, out float turn); float deep = (z - you.z) * (turn == 0 ? 1 : -1); bool yours = Mathf.Abs(you.x - x) < 2 && deep > -1.1f && deep < 5 && you.y > 0 && you.y < 5; cellgates[cell - 1].Want = kept[cell] && !passing[cell] && !yours ? 0 : Cellgate.Open; }
        }
        /// How high somebody stands who is not on the ground there, but on a floor of a building.
        static float Above(Transform house, Routine.Sight s) => house.position.y + s.Above;
    }
}
