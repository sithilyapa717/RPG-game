using System; using System.Collections.Generic; using UnityEngine;
namespace Aldermere.Town.Editing
{
    /// One building or yard: its model, the room people have in it, and what they do where. The game reads all of this, so people really stand at the counter that was drawn.
    /// Middle of the plot is (0,0,0), the main entrance looks towards +z, y is up, metres.
    public sealed class Place
    {
        public readonly Kit K = new Kit(); public float Hx, Hz;                       // half width and half depth of the plot the walls stand on
        public struct Station { public string Use; public float X, Z, Turn; }         // Turn 0 looks towards +z, 90 towards +x
        public struct Ground { public float X, Z, Hx, Hz, Back, Front; }              // a walkable surface higher than the street. Back is its height at z-Hz, Front at z+Hz
        public readonly List<Station> Stations = new List<Station>(); public readonly List<Ground> Grounds = new List<Ground>(); public readonly List<Vector3> Lamps = new List<Vector3>();
        public void Size(float hx, float hz) { Hx = hx; Hz = hz; }
        /// Use: work (staff), visit (somebody who came to ask or buy), sit (a seat 0.45 m high is under them), pray, learn, train, guard, sleep (a bed is under them).
        public void Stand(string use, float x, float z, float turn) { var p = K.M.MultiplyPoint3x4(new Vector3(x, 0, z)); var f = K.M.MultiplyVector(Quaternion.Euler(0, turn, 0) * Vector3.forward); Stations.Add(new Station { Use = use, X = p.x, Z = p.z, Turn = Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg }); }
        /// A floor, terrace or courtyard people walk on at this height. Ramps and wide stairs: give the heights of both ends, along z.
        public void Floor(float x, float z, float hx, float hz, float y) => Grounds.Add(new Ground { X = x, Z = z, Hx = hx, Hz = hz, Back = y, Front = y });
        public void Ramp(float x, float z, float hx, float hz, float back, float front) => Grounds.Add(new Ground { X = x, Z = z, Hx = hx, Hz = hz, Back = back, Front = front });
        public void Lamp(float x, float y, float z) => Lamps.Add(K.M.MultiplyPoint3x4(new Vector3(x, y, z)));
        public float Height(float x, float z) { float h = 0; foreach (var g in Grounds) if (Mathf.Abs(x - g.X) <= g.Hx && Mathf.Abs(z - g.Z) <= g.Hz) h = Mathf.Max(h, g.Back + (g.Front - g.Back) * (z - g.Z + g.Hz) / (2 * g.Hz)); return h; }
    }
}
