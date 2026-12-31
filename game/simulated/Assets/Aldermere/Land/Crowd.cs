using System.Collections.Generic;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// Draws people too far away for a full body: the same models, frozen in eight steps of a walk, so distant people still swing their arms and legs.
    /// Their positions are worked out from the clock on every frame, which keeps them gliding instead of hopping.
    /// </summary>
    public sealed class Crowd
    {
        const int Looks = 6, Steps = 8, Stand = 8, Sit = 9, Work = 10, Poses = 11; readonly Mesh[] mesh = new Mesh[Looks * Poses]; readonly List<Matrix4x4>[] batch = new List<Matrix4x4>[Looks * Poses]; readonly Matrix4x4[] buffer = new Matrix4x4[400]; Material paint; public int Drawn { get; private set; }

        public bool Ready(GameObject[] folk)
        {
            if (paint != null) return true; if (folk == null || folk.Length < Looks || !SystemInfo.supportsInstancing) return false;
            for (int i = 0; i < Looks; i++)
            {
                var g = Object.Instantiate(folk[i]); g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); g.transform.localScale = Vector3.one; var rig = g.GetComponent<PersonRig>(); rig.Take(Hold.Nothing);
                for (int p = 0; p < Poses; p++)
                {
                    if (p < Steps) rig.Pose(Act.Idle, Mathf.PI * 2 / Steps / 2.6f, false, false, 0); else rig.Pose(p == Work ? Act.Sweep : Act.Idle, 0, false, p == Sit, p == Work ? .4f : 5);
                    var parts = new List<CombineInstance>(); foreach (var f in g.GetComponentsInChildren<MeshFilter>()) { parts.Add(new CombineInstance { mesh = f.sharedMesh, transform = f.transform.localToWorldMatrix }); if (paint == null) paint = f.GetComponent<MeshRenderer>().sharedMaterial; }
                    var m = new Mesh { name = "Walker " + i + "." + p, hideFlags = HideFlags.HideAndDontSave }; m.CombineMeshes(parts.ToArray(), true, true); mesh[i * Poses + p] = m; batch[i * Poses + p] = new List<Matrix4x4>();
                }
                g.SetActive(false); Object.Destroy(g);
            }
            return true;
        }
        public void Clear() { if (paint == null) return; foreach (var b in batch) b.Clear(); Drawn = 0; }
        /// <param name="stride">How far this person has walked, in metres. Only the fraction of a step matters.</param>
        public void Add(int look, Vector3 at, float faceE, float faceN, float size, bool walking, float stride, Act act)
        {
            int pose = Stand; if (walking) pose = (int)(Mathf.Repeat(stride * 2.6f / size / (Mathf.PI * 2), 1) * Steps) % Steps; else if (act == Act.Sit) pose = Sit; else if (act == Act.Sweep || act == Act.Hammer || act == Act.Weave || act == Act.Serve) pose = Work;
            float e = faceE * size, n = faceN * size; var m = default(Matrix4x4); m.m00 = n; m.m20 = -e; m.m11 = size; m.m02 = e; m.m22 = n; m.m03 = at.x; m.m13 = at.y; m.m23 = at.z; m.m33 = 1; batch[look % Looks * Poses + pose].Add(m); Drawn++;
        }
        public void Draw()
        {
            if (paint == null) return; var how = new RenderParams(paint) { receiveShadows = true, camera = Camera.main };
            for (int b = 0; b < batch.Length; b++) { var list = batch[b]; for (int o = 0; o < list.Count; o += buffer.Length) { int n = Mathf.Min(buffer.Length, list.Count - o); list.CopyTo(o, buffer, 0, n); Graphics.RenderMeshInstanced(how, mesh[b], 0, buffer, n); } }
        }
        public void Release() { foreach (var m in mesh) if (m != null) Object.Destroy(m); paint = null; }
    }
}
