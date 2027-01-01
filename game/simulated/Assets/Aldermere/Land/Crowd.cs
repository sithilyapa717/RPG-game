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
        // The second half of the lists is for people far away.
        const int Looks = 32, Steps = 8, Stand = 8, Stances = 4, Sit = 12, Work = 13, Talk = 15, Poses = 17; readonly Mesh[] mesh = new Mesh[Looks * Poses * 2]; readonly List<Matrix4x4>[] batch = new List<Matrix4x4>[Looks * Poses * 2]; readonly Matrix4x4[] buffer = new Matrix4x4[400]; Material paint; public int Drawn { get; private set; }
        GameObject[] folk; readonly List<CombineInstance> parts = new List<CombineInstance>();

        public bool Ready(GameObject[] people)
        {
            if (paint != null) return true; if (people == null || people.Length < Looks || !SystemInfo.supportsInstancing) return false;
            folk = people; for (int b = 0; b < batch.Length; b++) batch[b] = new List<Matrix4x4>(); paint = folk[0].GetComponentInChildren<MeshRenderer>(true).sharedMaterial; return true;
        }
        // A pose is put together the first time somebody far away takes it.
        Mesh Pose(int b)
        {
            if (mesh[b] != null) return mesh[b]; bool far = b >= Looks * Poses; int whole = b % (Looks * Poses), look = whole / Poses, p = whole % Poses; var g = Object.Instantiate(folk[look]); g.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity); g.transform.localScale = Vector3.one; var rig = g.GetComponent<PersonRig>(); rig.Become("", 1); rig.Stiff = true; rig.Take(Hold.Nothing);
            if (p < Steps) for (int i = 0; i <= p; i++) rig.Pose(Act.Idle, Mathf.PI * 2 / Steps / PersonRig.Cadence, false, false, 0); else if (p < Sit) { rig.Become("stand" + (p - Stand) * 7, 1); rig.Pose(Act.Idle, 0, false, false, p * 17.3f); } else if (p == Sit) rig.Pose(Act.Idle, 0, false, true, 5); else if (p < Talk) rig.Pose(Act.Sweep, 0, false, false, p == Work ? .5f : 1.9f); else { rig.Become("talk" + p, 1); rig.Speak(p == Talk ? Tone.Plain : Tone.Ask, 4); rig.Pose(Act.Talk, 0, false, false, 1.6f); }
            parts.Clear(); foreach (var f in g.GetComponentsInChildren<MeshFilter>()) parts.Add(new CombineInstance { mesh = f.sharedMesh, transform = f.transform.localToWorldMatrix }); var m = new Mesh { name = "Walker " + look + "." + p, hideFlags = HideFlags.HideAndDontSave }; m.CombineMeshes(parts.ToArray(), true, true); m = Plainer(m, far ? .085f : .03f); m.UploadMeshData(true); g.SetActive(false); Object.Destroy(g); return mesh[b] = m;
        }
        // Corners closer together than a few centimetres become one. Nobody can see the difference from here, and a crowd costs a fraction of it.
        static Mesh Plainer(Mesh m, float grid)
        {
            var v = m.vertices; var uv = m.uv; var t = m.triangles; var cell = new Dictionary<Vector3Int, (Vector3 Sum, int Count)>(); Vector3Int Key(Vector3 p) => Vector3Int.RoundToInt(p / grid); foreach (var p in v) { var k = Key(p); cell.TryGetValue(k, out var c); cell[k] = (c.Sum + p, c.Count + 1); }
            var at = new List<Vector3>(t.Length); var normal = new List<Vector3>(t.Length); var paint = new List<Vector2>(t.Length); var index = new List<int>(t.Length); for (int i = 0; i < t.Length; i += 3)
            {
                Vector3Int a = Key(v[t[i]]), b = Key(v[t[i + 1]]), c = Key(v[t[i + 2]]); if (a == b || b == c || a == c) continue; Vector3 A = cell[a].Sum / cell[a].Count, B = cell[b].Sum / cell[b].Count, C = cell[c].Sum / cell[c].Count; var n = Vector3.Cross(B - A, C - A); if (n.sqrMagnitude < 1e-10f) continue; n.Normalize();
                for (int j = 0; j < 3; j++) { index.Add(at.Count); at.Add(j == 0 ? A : j == 1 ? B : C); normal.Add(n); paint.Add(uv[t[i + j]]); }
            }
            string name = m.name; Object.Destroy(m); m = new Mesh { name = name, hideFlags = HideFlags.HideAndDontSave }; m.SetVertices(at); m.SetNormals(normal); m.SetUVs(0, paint); m.SetTriangles(index, 0); return m;
        }
        public void Clear() { if (paint == null) return; foreach (var b in batch) b.Clear(); Drawn = 0; }
        /// <param name="stride">How far this person has walked, in metres. Only the fraction of a step matters.</param>
        public void Add(bool far, int look, Vector3 at, float faceE, float faceN, float size, bool walking, float stride, Act act)
        {
            int pose = Stand + (int)stride % Stances; if (walking) pose = (int)(Mathf.Repeat(stride * PersonRig.Cadence / size / (Mathf.PI * 2), 1) * Steps) % Steps; else if (act == Act.Sit) pose = Sit; else if (act == Act.Talk || act == Act.Shop) pose = (int)stride % 3 == 0 ? pose : Talk + (int)stride % 2; else if (act == Act.Sweep || act == Act.Hammer || act == Act.Weave || act == Act.Serve || act == Act.Carry || act == Act.Search || act == Act.Wash || act == Act.Hang || act == Act.Cook || act == Act.Chop) pose = Work + (int)stride % 2;
            if (far) pose = pose < Steps ? pose & ~1 : pose < Sit ? Stand + (pose & 1) : pose; // a fine difference nobody sees from there
            float e = faceE * size, n = faceN * size; var m = default(Matrix4x4); m.m00 = n; m.m20 = -e; m.m11 = size; m.m02 = e; m.m22 = n; m.m03 = at.x; m.m13 = at.y + (pose == Sit && size < 1 ? .46f * (1 - size) : 0); m.m23 = at.z; m.m33 = 1; batch[(far ? Looks * Poses : 0) + look % Looks * Poses + pose].Add(m); Drawn++;
        }
        // Making a pose takes a few milliseconds. Only a few are made in one frame, until then this person holds the nearest pose there is.
        int made, frame; Mesh Now(int b)
        {
            if (mesh[b] != null) return mesh[b]; if (frame != Time.frameCount) { frame = Time.frameCount; made = 0; } if (made < 2) { made++; return Pose(b); } int first = b - b % Poses; for (int i = 1; i < Poses; i++) { if (b - i >= first && mesh[b - i] != null) return mesh[b - i]; if (b + i < first + Poses && mesh[b + i] != null) return mesh[b + i]; }
            int other = b >= Looks * Poses ? b - Looks * Poses : b + Looks * Poses; return mesh[other] != null ? mesh[other] : Pose(b);
        }
        public void Draw()
        {
            if (paint == null) return; var how = new RenderParams(paint) { receiveShadows = true, camera = Camera.main };
            for (int b = 0; b < batch.Length; b++) { var list = batch[b]; if (list.Count == 0) continue; var now = Now(b); how.shadowCastingMode = b >= Looks * Poses ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On; for (int o = 0; o < list.Count; o += buffer.Length) { int n = Mathf.Min(buffer.Length, list.Count - o); list.CopyTo(o, buffer, 0, n); Graphics.RenderMeshInstanced(how, now, 0, buffer, n); } }
        }
        public void Release() { foreach (var m in mesh) if (m != null) Object.Destroy(m); paint = null; }
    }
}
