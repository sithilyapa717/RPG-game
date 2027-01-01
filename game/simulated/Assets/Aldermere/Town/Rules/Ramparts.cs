using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// The city wall as the watch knows it: which tower leads up to which stretch of the walk. Read from walls.csv, the same table the scene is built from.
    public sealed class Ramparts
    {
        public const float Walk = 7.5f; const float Pace = World.MetresPerMinute * .82f, Middle = -.28f;
        public sealed class Piece { public string Model; public float E, N, Turn, Scale; }
        /// One step of a way: where, how high above the foot of which piece of wall.
        internal struct Step { public float E, N, Rise; public int Piece; }
        internal sealed class Way { public List<Step> Steps = new List<Step>(); public float[] At; public float Length => At[At.Length - 1]; public void Measure() { At = new float[Steps.Count]; for (int i = 1; i < At.Length; i++) { float r = Steps[i].Rise - Steps[i - 1].Rise, d = TownPlan.Gap(Steps[i].E, Steps[i].N, Steps[i - 1].E, Steps[i - 1].N); At[i] = At[i - 1] + (float)Math.Sqrt(d * d + r * r * 1.7f); } } }
        public sealed class Tower { public TownPlan.Spot Door; public int Number; internal Way Up; internal readonly List<Way> Sides = new List<Way>(); internal float OutE, OutN; public float Climb => Up.Length / Pace; public float Reach => Sides.Sum(s => s.Length); }

        public readonly List<Piece> Pieces = new List<Piece>(); public readonly List<Tower> Towers = new List<Tower>();

        public static Ramparts Load(string folder)
        {
            string file = System.IO.Path.Combine(folder, "walls.csv"); if (!System.IO.File.Exists(file)) return null; var w = new Ramparts();
            foreach (var r in System.IO.File.ReadAllLines(file).Skip(1).Select(l => l.Split(','))) w.Pieces.Add(new Piece { Model = r[0], E = TownPlan.Num(r[1]), N = TownPlan.Num(r[2]), Turn = TownPlan.Num(r[3]), Scale = TownPlan.Num(r[4]) });
            var runs = Enumerable.Range(0, w.Pieces.Count).Where(i => w.Pieces[i].Model == "WallRun" || w.Pieces[i].Model == "WallStair").ToList();
            for (int i = 0; i < w.Pieces.Count; i++) if (w.Pieces[i].Model.StartsWith("WallTower", StringComparison.Ordinal) || w.Pieces[i].Model == "WatchTower") w.Add(i, runs); return w;
        }
        static (float E, float N) Place(Piece p, float right, float ahead) { double a = p.Turn * Math.PI / 180; float fe = (float)Math.Sin(a), fn = (float)Math.Cos(a); return (p.E + fe * ahead + fn * right, p.N + fn * ahead - fe * right); }
        void Add(int number, List<int> runs)
        {
            var p = Pieces[number]; double turn = p.Turn * Math.PI / 180; var t = new Tower { Number = number, OutE = (float)Math.Sin(turn), OutN = (float)Math.Cos(turn) };
            Step Round(float r, float angle, float rise) { double a = angle * Math.PI / 180; var at = Place(p, r * (float)Math.Sin(a), r * (float)Math.Cos(a)); return new Step { E = at.E, N = at.N, Rise = rise, Piece = number }; }
            // The same stair as in CivicTowers.
            float from = 213, to = p.Model == "WallTowerC" ? 807 : 600; var up = t.Up = new Way(); var door = Round(5.1f, 180, 0); door.Piece = -1; up.Steps.Add(door); up.Steps.Add(Round(3.9f, 180, .02f)); up.Steps.Add(Round(2.75f, 183, .02f)); up.Steps.Add(Round(2.69f, 200, .02f));
            int n = (int)Math.Ceiling((to - from) / 12); for (int i = 0; i <= n; i++) up.Steps.Add(Round(2.69f, from + (to - from) * i / n, Walk * i / n)); up.Steps.Add(Round(2.6f, to + 14, Walk)); up.Steps.Add(Round(1.35f, to + 30, Walk)); up.Steps.Add(Round(1.45f, 0, Walk)); up.Measure();
            t.Door = new TownPlan.Spot { E = door.E, N = door.N, Turn = p.Turn + 180, Tower = t };
            foreach (int hand in new[] { 1, -1 })
            {
                var side = new Way(); float e = p.E, near = 3.7f; float north = p.N; bool Better(float a, float b) => a < b; var left = new HashSet<int>(runs);
                for (; ; )
                {
                    int best = -1, end = 0; float gap = near; foreach (int i in left) foreach (int s in new[] { -1, 1 }) { var q = Place(Pieces[i], s * 5 * Pieces[i].Scale, 0); float d = TownPlan.Gap(q.E, q.N, e, north); if (side.Steps.Count == 0) { double off = Math.Sin(turn), on = Math.Cos(turn); if (((q.E - p.E) * on - (q.N - p.N) * off) * hand <= 0) continue; } if (Better(d, gap)) { gap = d; best = i; end = s; } }
                    if (best < 0) break; var run = Pieces[best]; var a = Place(run, end * (5 * run.Scale - .15f), Middle); var b = Place(run, -end * (5 * run.Scale - .15f), Middle);
                    if (side.Steps.Count == 0) { side.Steps.Add(Round(1.45f, 0, Walk)); double angle = Math.Atan2((a.E - p.E) * Math.Cos(turn) - (a.N - p.N) * Math.Sin(turn), (a.E - p.E) * Math.Sin(turn) + (a.N - p.N) * Math.Cos(turn)) * 180 / Math.PI; side.Steps.Add(Round(2.5f, (float)angle, Walk)); side.Steps.Add(Round(3.1f, (float)angle, Walk)); }
                    side.Steps.Add(new Step { E = a.E, N = a.N, Rise = Walk, Piece = best }); side.Steps.Add(new Step { E = b.E, N = b.N, Rise = Walk, Piece = best }); left.Remove(best); var far = Place(run, -end * 5 * run.Scale, 0); e = far.E; north = far.N; near = .8f;
                }
                if (side.Steps.Count == 0) continue; side.Measure(); t.Sides.Add(side);
            }
            Towers.Add(t);
        }

        /// Where the watchman of this tower is, so many minutes after reaching its door: up the stair, along the walk to the next tower or gate and back, looking out in between, and down again in time.
        internal static void Patrol(Tower t, float minute, float whole, ref Routine.Sight s)
        {
            float climb = t.Climb, up = whole - 2 * climb; s.Rise = .02f; s.Piece = -1; if (up < 3) return;
            if (minute < climb) { Along(t.Up, minute * Pace, false, ref s); return; }
            if (minute > whole - climb) { Along(t.Up, (whole - minute) * Pace, true, ref s); return; }
            minute -= climb; float walk = 2 * t.Reach / Pace; int turns = walk < 1 ? 0 : Math.Max(up >= walk + 4 ? 1 : 0, (int)Math.Round(up / (walk + 16))); while (turns > 0 && turns * walk > up - 2) turns--;
            if (turns == 0) { Look(t, t.Up, (int)(minute / 6), ref s); return; }
            float round = up / turns, rest = (round - walk) / (2 * t.Sides.Count); int number = (int)(minute / round); minute -= number * round;
            for (int i = 0; i < t.Sides.Count; i++)
            {
                var side = t.Sides[i]; float go = side.Length / Pace; if (minute < rest) { Look(t, t.Up, number * 2 + i, ref s); return; } minute -= rest;
                if (minute < go) { Along(side, minute * Pace, false, ref s); return; } minute -= go; if (minute < rest) { Look(t, side, number + i, ref s); return; } minute -= rest;
                if (minute < go) { Along(side, side.Length - minute * Pace, true, ref s); return; } minute -= go;
            }
            Look(t, t.Up, number, ref s);
        }
        static void Along(Way w, float metres, bool back, ref Routine.Sight s)
        {
            int i = 1; while (i < w.At.Length - 1 && w.At[i] < metres) i++; var a = w.Steps[i - 1]; var b = w.Steps[i]; float d = w.At[i] - w.At[i - 1], f = d < .0001f ? 1 : Math.Max(0, Math.Min(1, (metres - w.At[i - 1]) / d));
            s.E = a.E + (b.E - a.E) * f; s.N = a.N + (b.N - a.N) * f; s.Rise = a.Rise + (b.Rise - a.Rise) * f; s.Piece = f < .5f ? a.Piece : b.Piece; if (s.Piece < 0) s.Rise = 0; float flat = TownPlan.Gap(a.E, a.N, b.E, b.N); if (flat > .001f) { float hand = back ? -1 : 1; s.FaceE = (b.E - a.E) / flat * hand; s.FaceN = (b.N - a.N) / flat * hand; } s.Moving = true;
        }
        static void Look(Tower t, Way w, int which, ref Routine.Sight s)
        {
            var p = w.Steps[w.Steps.Count - 1]; s.E = p.E; s.N = p.N; s.Rise = p.Rise; s.Piece = p.Piece; double a = ((which % 3) - 1) * .5; float c = (float)Math.Cos(a), n = (float)Math.Sin(a); s.FaceE = t.OutE * c + t.OutN * n; s.FaceN = t.OutN * c - t.OutE * n; s.Moving = false;
        }
    }
}
