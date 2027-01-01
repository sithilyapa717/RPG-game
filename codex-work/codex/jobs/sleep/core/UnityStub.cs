// The few pieces of UnityEngine that Kit needs, so models can be drawn and checked without Unity. Same conventions: left-handed, y up, degrees.
using System; using System.Collections.Generic;
namespace UnityEngine.Rendering { public enum IndexFormat { UInt16, UInt32 } }
namespace UnityEngine
{
    public struct Vector2 { public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } public static Vector2 operator +(Vector2 a, Vector2 b) => new Vector2(a.x + b.x, a.y + b.y); public static Vector2 operator -(Vector2 a, Vector2 b) => new Vector2(a.x - b.x, a.y - b.y); public static Vector2 operator *(Vector2 a, float s) => new Vector2(a.x * s, a.y * s); public float magnitude => MathF.Sqrt(x * x + y * y); }
    public struct Vector4 { public static Vector4 zero => default; public float x, y, z, w; public Vector4(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } }
    public struct Vector3
    {
        public float x, y, z; public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; } public Vector3(float x, float y) { this.x = x; this.y = y; z = 0; }
        public static readonly Vector3 zero = new Vector3(0, 0, 0), one = new Vector3(1, 1, 1), up = new Vector3(0, 1, 0), down = new Vector3(0, -1, 0), right = new Vector3(1, 0, 0), left = new Vector3(-1, 0, 0), forward = new Vector3(0, 0, 1), back = new Vector3(0, 0, -1);
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); public static Vector3 operator -(Vector3 a, Vector3 b) => new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); public static Vector3 operator -(Vector3 a) => new Vector3(-a.x, -a.y, -a.z);
        public static Vector3 operator *(Vector3 a, float s) => new Vector3(a.x * s, a.y * s, a.z * s); public static Vector3 operator *(float s, Vector3 a) => a * s; public static Vector3 operator /(Vector3 a, float s) => a * (1 / s);
        public static bool operator ==(Vector3 a, Vector3 b) => (a - b).sqrMagnitude < 1e-10f; public static bool operator !=(Vector3 a, Vector3 b) => !(a == b);
        public float sqrMagnitude => x * x + y * y + z * z; public float magnitude => MathF.Sqrt(sqrMagnitude); public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this / m : zero; } }
        public static float Dot(Vector3 a, Vector3 b) => a.x * b.x + a.y * b.y + a.z * b.z; public static Vector3 Cross(Vector3 a, Vector3 b) => new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x);
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b - a) * Mathf.Clamp01(t); public static float Distance(Vector3 a, Vector3 b) => (a - b).magnitude; public static Vector3 Scale(Vector3 a, Vector3 b) => new Vector3(a.x * b.x, a.y * b.y, a.z * b.z); public static Vector3 Min(Vector3 a, Vector3 b) => new Vector3(MathF.Min(a.x, b.x), MathF.Min(a.y, b.y), MathF.Min(a.z, b.z)); public static Vector3 Max(Vector3 a, Vector3 b) => new Vector3(MathF.Max(a.x, b.x), MathF.Max(a.y, b.y), MathF.Max(a.z, b.z));
    }
    public static partial class Mathf
    {
        public const float PI = MathF.PI, Rad2Deg = 180 / MathF.PI, Deg2Rad = MathF.PI / 180, Epsilon = 1e-38f, Infinity = float.PositiveInfinity;
        public static float Sin(float a) => MathF.Sin(a); public static float Cos(float a) => MathF.Cos(a); public static float Tan(float a) => MathF.Tan(a); public static float Atan2(float a, float b) => MathF.Atan2(a, b); public static float Atan(float a) => MathF.Atan(a); public static float Asin(float a) => MathF.Asin(a); public static float Acos(float a) => MathF.Acos(a); public static float Sqrt(float a) => MathF.Sqrt(a); public static float Abs(float a) => MathF.Abs(a); public static int Abs(int a) => Math.Abs(a); public static float Pow(float a, float b) => MathF.Pow(a, b);
        public static float Max(float a, float b) => a > b ? a : b; public static float Min(float a, float b) => a < b ? a : b; public static int Max(int a, int b) => a > b ? a : b; public static int Min(int a, int b) => a < b ? a : b; public static float Max(params float[] a) { float m = a[0]; foreach (var f in a) m = Max(m, f); return m; } public static float Min(params float[] a) { float m = a[0]; foreach (var f in a) m = Min(m, f); return m; }
        public static float Sign(float a) => a >= 0 ? 1 : -1; public static float Floor(float a) => MathF.Floor(a); public static float Ceil(float a) => MathF.Ceiling(a); public static float Round(float a) => MathF.Round(a); public static int RoundToInt(float a) => (int)MathF.Round(a); public static int FloorToInt(float a) => (int)MathF.Floor(a); public static int CeilToInt(float a) => (int)MathF.Ceiling(a); public static float Clamp(float a, float l, float h) => a < l ? l : a > h ? h : a; public static int Clamp(int a, int l, int h) => a < l ? l : a > h ? h : a; public static float Clamp01(float a) => Clamp(a, 0, 1); public static float Lerp(float a, float b, float t) => a + (b - a) * Clamp01(t); public static float InverseLerp(float a, float b, float v) => a == b ? 0 : Clamp01((v - a) / (b - a)); public static float Repeat(float t, float l) => Clamp(t - Floor(t / l) * l, 0, l);
    }
    public struct Quaternion
    {
        public float x, y, z, w; public Quaternion(float x, float y, float z, float w) { this.x = x; this.y = y; this.z = z; this.w = w; } public static readonly Quaternion identity = new Quaternion(0, 0, 0, 1);
        public static Quaternion FromToRotation(Vector3 a, Vector3 b) { a = a.normalized; b = b.normalized; float d = Vector3.Dot(a, b); if (d < -.9999f) return AngleAxis(180, Vector3.Cross(a, MathF.Abs(a.x) > .7f ? Vector3.up : Vector3.right)); var c = Vector3.Cross(a, b); float n = MathF.Sqrt(c.sqrMagnitude + (1 + d) * (1 + d)); return new Quaternion(c.x / n, c.y / n, c.z / n, (1 + d) / n); }
        public static Quaternion AngleAxis(float deg, Vector3 a) { a = a.normalized; float h = deg * Mathf.Deg2Rad / 2, s = MathF.Sin(h); return new Quaternion(a.x * s, a.y * s, a.z * s, MathF.Cos(h)); }
        public static Quaternion Euler(float x, float y, float z) => AngleAxis(y, Vector3.up) * AngleAxis(x, Vector3.right) * AngleAxis(z, Vector3.forward); public static Quaternion Euler(Vector3 e) => Euler(e.x, e.y, e.z);
        public static Quaternion operator *(Quaternion a, Quaternion b) => new Quaternion(a.w * b.x + a.x * b.w + a.y * b.z - a.z * b.y, a.w * b.y + a.y * b.w + a.z * b.x - a.x * b.z, a.w * b.z + a.z * b.w + a.x * b.y - a.y * b.x, a.w * b.w - a.x * b.x - a.y * b.y - a.z * b.z);
        public static Vector3 operator *(Quaternion q, Vector3 v) { var u = new Vector3(q.x, q.y, q.z); var t = Vector3.Cross(u, v) * 2; return v + t * q.w + Vector3.Cross(u, t); }
        public Vector3 eulerAngles { get { var f = this * Vector3.forward; float X = MathF.Asin(Mathf.Clamp(-f.y, -1, 1)) * Mathf.Rad2Deg, Y = MathF.Atan2(f.x, f.z) * Mathf.Rad2Deg; var r = Inverse(Euler(X, Y, 0)) * this; float Z = 2 * MathF.Atan2(r.z, r.w) * Mathf.Rad2Deg; return new Vector3(Mathf.Repeat(X, 360), Mathf.Repeat(Y, 360), Mathf.Repeat(Z, 360)); } }
        public static Quaternion Inverse(Quaternion q) => new Quaternion(-q.x, -q.y, -q.z, q.w);
        public static Quaternion LookRotation(Vector3 f) => LookRotation(f, Vector3.up);
        public static Quaternion LookRotation(Vector3 f, Vector3 up)
        {
            f = f.normalized; var r = Vector3.Cross(up, f).normalized; if (r.sqrMagnitude < 1e-6f) r = Vector3.right; var u = Vector3.Cross(f, r); float m00 = r.x, m01 = u.x, m02 = f.x, m10 = r.y, m11 = u.y, m12 = f.y, m20 = r.z, m21 = u.z, m22 = f.z, t = m00 + m11 + m22;
            if (t > 0) { float s = MathF.Sqrt(t + 1) * 2; return new Quaternion((m21 - m12) / s, (m02 - m20) / s, (m10 - m01) / s, s / 4); }
            if (m00 > m11 && m00 > m22) { float s = MathF.Sqrt(1 + m00 - m11 - m22) * 2; return new Quaternion(s / 4, (m01 + m10) / s, (m02 + m20) / s, (m21 - m12) / s); }
            if (m11 > m22) { float s = MathF.Sqrt(1 + m11 - m00 - m22) * 2; return new Quaternion((m01 + m10) / s, s / 4, (m12 + m21) / s, (m02 - m20) / s); }
            { float s = MathF.Sqrt(1 + m22 - m00 - m11) * 2; return new Quaternion((m02 + m20) / s, (m12 + m21) / s, s / 4, (m10 - m01) / s); }
        }
    }
    public struct Matrix4x4
    {
        Vector3 a, b, c, d; public static readonly Matrix4x4 identity = new Matrix4x4 { a = Vector3.right, b = Vector3.up, c = Vector3.forward };
        public static Matrix4x4 TRS(Vector3 t, Quaternion q, Vector3 s) => new Matrix4x4 { a = q * Vector3.right * s.x, b = q * Vector3.up * s.y, c = q * Vector3.forward * s.z, d = t };
        public Vector3 MultiplyVector(Vector3 v) => a * v.x + b * v.y + c * v.z; public Vector3 MultiplyPoint3x4(Vector3 v) => MultiplyVector(v) + d;
        public static Matrix4x4 operator *(Matrix4x4 m, Matrix4x4 n) => new Matrix4x4 { a = m.MultiplyVector(n.a), b = m.MultiplyVector(n.b), c = m.MultiplyVector(n.c), d = m.MultiplyPoint3x4(n.d) };
        public Quaternion rotation => Quaternion.LookRotation(c.normalized, b.normalized); public Vector3 lossyScale => new Vector3(a.magnitude, b.magnitude, c.magnitude);
        public Vector4 GetColumn(int i) { var v = i == 0 ? a : i == 1 ? b : i == 2 ? c : d; return new Vector4(v.x, v.y, v.z, i == 3 ? 1 : 0); }
    }
    public class Mesh : Object { public Rendering.IndexFormat indexFormat; public int subMeshCount; public List<Vector3> V, N; public Vector3[] vertices => V.ToArray(); public List<Vector2> U; public readonly Dictionary<int, List<int>> T = new Dictionary<int, List<int>>(); public void SetVertices(List<Vector3> v) => V = v; public void SetNormals(List<Vector3> n) => N = n; public List<Vector4> From, How; public void SetUVs(int c, List<Vector2> u) => U = u; public void SetUVs(int c, List<Vector4> u) { if (c == 1) From = u; else How = u; } public void SetTriangles(List<int> t, int s) => T[s] = t; public void RecalculateBounds() { } }
}
