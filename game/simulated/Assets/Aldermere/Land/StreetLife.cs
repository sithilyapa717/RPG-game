using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// Smoke, hens, dogs, cats and pigeons around the place you are in. Scenery: the rules know nothing about it and no meal comes from these hens. Smoke is the exception, it rises where somebody lives and at the hours they cook.
    /// </summary>
    public sealed partial class LivingTown
    {
        enum Kind { Hen, White, Dog, Cat, Pigeon }
        sealed class Beast { public Kind Kind; public float E, N, Y, HomeE, HomeN, GoalE, GoalN, Yaw, Wait, Reach, Pace, Size, Beat, Flight, FromE, FromN, FromY, GoalY; public bool Idle = true, Flying; public int Mood; }
        sealed class Stack { public Vector3 Top; public string Site; public float Lit, Phase; public int Shift; public bool Work, Home; }
        readonly List<Beast> beasts = new List<Beast>(); readonly List<Stack> stacks = new List<Stack>(); readonly Dictionary<Mesh, Vector3?> tops = new Dictionary<Mesh, Vector3?>();
        List<Matrix4x4>[] lifeBatch; readonly Matrix4x4[] lifeBuffer = new Matrix4x4[400]; string lifeArea; TownPlan lifePlan; float nextStacks, lifeTime; readonly System.Random chance = new System.Random(7);
        /// <summary>For tests: animals, smoking chimneys and washing lines around you.</summary>
        public (int Animals, int Smoking, int Lines) StreetLife => (beasts.Count, stacks.Count(s => s.Lit > .05f), Housekeeping.Washing);
        float Any(float from, float to) => from + (float)chance.NextDouble() * (to - from);

        void Lively(Vector3 eye)
        {
            var art = EstateArt.Get; if (art == null || art.life == null || art.life.Length < 18 || !daysReady || Plan == null) return; lifeBatch ??= art.life.Select(_ => new List<Matrix4x4>()).ToArray(); foreach (var b in lifeBatch) b.Clear();
            if (lifeArea != Area || lifePlan != Plan) { lifeArea = Area; lifePlan = Plan; Settle(); nextStacks = 0; } if (Time.time > nextStacks) { nextStacks = Time.time + 6; Chimneys(); }
            float step = time.running ? Time.deltaTime * Mathf.Min(3, time.speedUp) : 0; lifeTime += step; var origin = world.Origin; var centre = new Vector3(Plan.CentreE, 0, Plan.CentreN); var here = eye + origin - centre;
            Smoke(origin, eye);
            foreach (var b in beasts) { float d = (b.E - here.x) * (b.E - here.x) + (b.N - here.z) * (b.N - here.z); if (d > 150 * 150) continue; Live(b, step, here, centre - origin); Show(b, centre - origin); }
            var how = new RenderParams(art.paint) { receiveShadows = true, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, camera = Camera.main }; for (int i = 0; i < lifeBatch.Length; i++) { how.shadowCastingMode = i == 0 ? UnityEngine.Rendering.ShadowCastingMode.Off : UnityEngine.Rendering.ShadowCastingMode.On; var list = lifeBatch[i]; for (int o = 0; o < list.Count; o += lifeBuffer.Length) { int n = Mathf.Min(lifeBuffer.Length, list.Count - o); list.CopyTo(o, lifeBuffer, 0, n); Graphics.RenderMeshInstanced(how, art.life[i], 0, lifeBuffer, n); } }
        }

        // ---------- smoke ----------
        // The chimney is the narrow thing that sticks out above everything else of a house.
        Vector3? Top(Mesh m)
        {
            if (tops.TryGetValue(m, out var known)) return known; Vector3? found = null; if (m.isReadable) { var v = m.vertices; float top = float.MinValue; foreach (var p in v) if (p.y > top) top = p.y; float x0 = 1e9f, x1 = -1e9f, z0 = 1e9f, z1 = -1e9f; foreach (var p in v) if (p.y > top - .06f) { x0 = Mathf.Min(x0, p.x); x1 = Mathf.Max(x1, p.x); z0 = Mathf.Min(z0, p.z); z1 = Mathf.Max(z1, p.z); } if (x1 - x0 < 1.3f && z1 - z0 < 1.3f && x1 - x0 > .15f && z1 - z0 > .15f) found = new Vector3((x0 + x1) / 2, top, (z0 + z1) / 2); }
            return tops[m] = found;
        }
        void Chimneys()
        {
            var old = stacks.ToDictionary(s => s.Site, s => s.Lit); stacks.Clear(); var origin = world.Origin; var built = Settlement.Open.TryGetValue(Area, out var place) ? place.Built : null; var region = Rules.EstateRegion;
            foreach (var site in Plan.Sites.Values)
            {
                bool home = site.Role == "home", work = site.Model == "OpenForge" || site.Role == "smithy" || site.Role == "forge" || site.Role == "tavern" || site.Role == "bakery" || site.Model == "Brewery"; if (!home && !work || !sites.TryGetValue(site.Id, out var b) || b == null || !b.gameObject.activeInHierarchy) continue;
                MeshFilter best = null; float high = 0; void Look(GameObject g) { if (g == null) return; foreach (var f in g.GetComponentsInChildren<MeshFilter>()) if (f.sharedMesh != null && f.sharedMesh.bounds.size.y > high && f.name != "Far") { high = f.sharedMesh.bounds.size.y; best = f; } } if (built != null && built.TryGetValue(site.Id, out var now) && now.model != null) Look(now.model); if (best == null) Look(b.gameObject);
                if (best == null || Top(best.sharedMesh) is not Vector3 top) continue; if (home && region.Homes.TryGetValue(site.Id, out var family) && family.Count == 0) continue; int h = (int)(Trait(site.Id, 9) & 0xffff); stacks.Add(new Stack { Site = site.Id, Top = best.transform.TransformPoint(top) + origin, Home = home, Work = work, Shift = h % 90 - 45, Phase = h % 100 / 100f, Lit = old.TryGetValue(site.Id, out float lit) ? lit : -1 });
            }
        }
        bool Cooking(Stack s)
        {
            int clock = Rules.Clock + s.Shift, cold = Rules.EstateRegion.Days % 365; if (s.Work && clock > 390 && clock < 1290) return true; if (!s.Home) return false; if (clock > 340 && clock < 480 || clock > 1000 && clock < 1230) return true; return (cold > 270 || s.Phase < .22f) && clock > 480 && clock < 1320;
        }
        void Smoke(Vector3 origin, Vector3 eye)
        {
            foreach (var s in stacks)
            {
                float goal = Cooking(s) ? 1 : 0; s.Lit = s.Lit < 0 ? goal : Mathf.MoveTowards(s.Lit, goal, Time.deltaTime * Mathf.Min(6, time.speedUp) * .05f); if (s.Lit < .04f) continue; var at = s.Top - origin; if ((at - eye).sqrMagnitude > 420 * 420) continue;
                for (int i = 0; i < 11; i++) { float age = Mathf.Repeat(lifeTime * .06f + s.Phase + i / 11f, 1), size = Mathf.Min(1, age * 7) * Mathf.Min(1, (1 - age) * 2.2f) * (.55f + age * 1.25f) * s.Lit * (.85f + (i * 5 % 4) * .1f), wave = Mathf.Sin(lifeTime * .5f + s.Phase * 30 + i * 2.1f) * age; if (size < .03f) continue; lifeBatch[0].Add(Matrix4x4.TRS(at + new Vector3(age * age * 3.2f + wave * .4f, age * 4.2f, age * 1.2f + wave * .3f), Quaternion.Euler(i * 40, i * 67 + age * 50, 0), Vector3.one * size)); }
            }
        }

        // ---------- animals ----------
        void Settle()
        {
            beasts.Clear(); int houses = Plan.Sites.Values.Count(s => s.Role == "home"); bool town = houses > 90; foreach (var s in Plan.Sites.Values)
            {
                int h = (int)(Trait(s.Id, 11) & 0xffffff); if (s.Role == "home")
                {
                    if (h / 1000 % (town ? 11 : 4) == 0) Put(Kind.Dog, s.At(1, s.Hz + 2), 13, 1.5f); if (h / 5000 % (town ? 8 : 5) == 0) Put(Kind.Cat, s.At(-1, s.Hz + 1.6f), 7, .8f);
                }
                // Hens are kept on farms, behind the barn. Nobody lets them walk about in the streets.
                else if (s.Role == "barn" && houses < 6) for (int i = 0, n = 5 + h / 100 % 4; i < n; i++) Put((h / 7 + i) % 3 == 0 ? Kind.White : Kind.Hen, s.At(s.Hx + 3, -s.Hz * .3f), 2.6f, .5f);
                else if (s.Role == "green" || s.Role == "well" || s.Role == "temple") for (int i = 0, n = town ? 11 : 6; i < n; i++) Put(Kind.Pigeon, s.Role == "temple" ? s.At(0, s.Hz + 4) : s.At(0, s.Role == "well" ? 4 : 0), 6.5f, .45f);
            }
        }
        void Put(Kind kind, TownPlan.Spot home, float reach, float pace) { var b = new Beast { Kind = kind, HomeE = home.E, HomeN = home.N, Reach = reach, Pace = pace, Size = Any(.9f, 1.12f), Wait = Any(0, 5), Yaw = Any(0, 360), Beat = Any(0, 9), Mood = chance.Next(4) }; if (!Room(b, false, out b.E, out b.N)) return; b.GoalE = b.E; b.GoalN = b.N; b.Y = float.NaN; beasts.Add(b); }
        bool Room(Beast b, bool walk, out float e, out float n)
        {
            var map = Routine.Streets.Map; for (int i = 0; i < 8; i++) { float a = Any(0, 6.283f), r = b.Reach * Mathf.Sqrt(Any(0, 1)); e = b.HomeE + Mathf.Sin(a) * r; n = b.HomeN + Mathf.Cos(a) * r; if (map.Clear(e, n) && !Plan.NearWater(e, n, .6f) && (!walk || map.Line(b.E, b.N, e, n))) return true; } e = b.E; n = b.N; return false;
        }
        void Live(Beast b, float dt, Vector3 here, Vector3 shift)
        {
            float Ground(float e, float n) => Surface(new Vector3(e, 0, n) + shift); if (float.IsNaN(b.Y)) b.Y = Ground(b.E, b.N); if (dt <= 0) return; b.Beat += dt;
            if (b.Flying)
            {
                b.Flight += dt / 2.6f; float t = Mathf.Min(1, b.Flight), way = t * t * (3 - 2 * t); b.E = Mathf.Lerp(b.FromE, b.GoalE, way); b.N = Mathf.Lerp(b.FromN, b.GoalN, way); b.Y = Mathf.Lerp(b.FromY, b.GoalY, way) + Mathf.Sin(t * Mathf.PI) * (3.5f + b.Size * 2); if (t >= 1) { b.Flying = false; b.Y = b.GoalY; b.Idle = true; b.Wait = Any(1, 5); } return;
            }
            // Anybody who comes too close, you or a passer-by, sends the pigeons up.
            float close = view.flying || view.hero == null ? 1e9f : (b.E - here.x) * (b.E - here.x) + (b.N - here.z) * (b.N - here.z); if (view.hero != null && !view.flying) { var h = view.hero.transform.position - shift; close = (b.E - h.x) * (b.E - h.x) + (b.N - h.z) * (b.N - h.z); }
            if (b.Kind == Kind.Pigeon && close < 9 && Room(b, false, out float fe, out float fn)) { b.Flying = true; b.Flight = -Any(0, .12f); b.FromE = b.E; b.FromN = b.N; b.FromY = b.Y; b.GoalE = fe; b.GoalN = fn; b.GoalY = Ground(fe, fn); b.Yaw = Mathf.Atan2(fe - b.E, fn - b.N) * Mathf.Rad2Deg; return; }
            if (b.Idle) { b.Wait -= dt; if (close < 2.2f && b.Kind != Kind.Dog) b.Wait = 0; if (b.Kind == Kind.Dog && close < 20) b.Yaw = Mathf.MoveTowardsAngle(b.Yaw, Mathf.Atan2(view.hero.transform.position.x - shift.x - b.E, view.hero.transform.position.z - shift.z - b.N) * Mathf.Rad2Deg, dt * 120); if (b.Wait > 0) return; if (!Room(b, true, out b.GoalE, out b.GoalN)) { b.Wait = 2; return; } b.Idle = false; }
            float x = b.GoalE - b.E, z = b.GoalN - b.N, d = Mathf.Sqrt(x * x + z * z), go = b.Pace * (close < 2.2f ? 2.4f : 1) * dt; if (d <= go) { b.E = b.GoalE; b.N = b.GoalN; b.Idle = true; b.Mood = chance.Next(4); b.Wait = b.Kind == Kind.Dog || b.Kind == Kind.Cat ? Any(4, 22) : Any(1, 6); } else { b.E += x / d * go; b.N += z / d * go; b.Yaw = Mathf.MoveTowardsAngle(b.Yaw, Mathf.Atan2(x, z) * Mathf.Rad2Deg, dt * 300); } b.Y = Mathf.Lerp(b.Y, Ground(b.E, b.N), Mathf.Min(1, dt * 12));
        }
        void Show(Beast b, Vector3 shift)
        {
            if (float.IsNaN(b.Y)) return; bool odd = Mathf.Repeat(b.Beat * (b.Kind == Kind.Dog ? 3.4f : 4.5f), 1) > .5f, peck = b.Idle && Mathf.Repeat(b.Beat * .9f, 3) < 1.6f && Mathf.Repeat(b.Beat * 2.7f, 1) > .4f; int m = b.Kind switch { Kind.Hen => peck ? 2 : 1, Kind.White => peck ? 4 : 3, Kind.Dog => b.Idle ? b.Mood == 0 ? 5 : 7 : odd ? 6 : 5, Kind.Cat => b.Idle ? b.Mood == 0 ? 8 : 10 : odd ? 9 : 8, _ => b.Flying ? Mathf.Repeat(b.Beat * 7, 1) > .5f ? 13 : 14 : peck ? 12 : 11 };
            float hop = b.Idle || b.Flying ? 0 : odd ? .012f : 0; lifeBatch[m].Add(Matrix4x4.TRS(new Vector3(b.E, 0, b.N) + shift + Vector3.up * (b.Y + hop), Quaternion.Euler(b.Flying ? -8 : 0, b.Yaw, 0), Vector3.one * b.Size));
        }
    }
}
