using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Threading.Tasks;
using Aldermere.Town; using Place = Aldermere.Town.Editing.Place; using Aldermere.Town.Editing; using Aldermere.Land; using UnityEngine;

// Lays everybody down with the game's own code, on the furniture the game itself draws, and looks at what is under them.
static class Program
{
    static readonly Dictionary<string, int> bad = new Dictionary<string, int>(); static readonly Dictionary<string, string> example = new Dictionary<string, string>();
    static void Bad(string what, string where) { lock (bad) { bad[what] = bad.GetValueOrDefault(what) + 1; example.TryAdd(what, where); } }
    static float Size(int age) => age >= 17 ? 1 : Mathf.Lerp(.42f, .97f, age / 17f);                       // LivingTown.Size
    const float Back = .12f;                                                                                // from the middle of the body to its back

    // ---------- a body ----------
    static PersonRig Body(float size)
    {
        var man = new GameObject("man"); var rig = man.AddComponent<PersonRig>(); var pose = new GameObject("Pose").transform; pose.SetParent(man.transform, false);
        Transform Part(Vector3 at, Transform on) { var t = new GameObject("part").transform; t.SetParent(on, false); t.localPosition = at; return t; }
        rig.body = Part(new Vector3(0, .9f, 0), pose); rig.head = Part(new Vector3(0, .47f, 0), rig.body); rig.armL = Part(new Vector3(-.2f, .34f, 0), rig.body); rig.armR = Part(new Vector3(.2f, .34f, 0), rig.body); rig.legL = Part(new Vector3(-.105f, .9f, 0), pose); rig.legR = Part(new Vector3(.105f, .9f, 0), pose);
        man.transform.localScale = Vector3.one * size; rig.Height = 1.76f * size; return rig;
    }
    // ---------- what is drawn ----------
    public sealed class Picture
    {
        readonly List<(Vector3 A, Vector3 B, Vector3 C, bool White)> faces = new List<(Vector3, Vector3, Vector3, bool)>();
        public Picture(Kit k, int colour = Kit.White) : this(k.Bake("x"), colour) { }
        public Picture(Mesh m, int colour = Kit.White) { var pillow = new[] { Kit.Swatch(colour) }; foreach (var t in m.T.Values) for (int i = 0; i + 2 < t.Count; i += 3) { var u = m.U[t[i]]; faces.Add((m.V[t[i]], m.V[t[i + 1]], m.V[t[i + 2]], pillow.Any(c => Math.Abs(u.x - c.x) + Math.Abs(u.y - c.y) < .01f))); } }
        /// The highest thing under this point that is not above it.
        public float Under(Vector3 p, out bool white)
        {
            float best = float.NegativeInfinity; white = false; foreach (var f in faces)
            {
                float d = (f.B.z - f.C.z) * (f.A.x - f.C.x) + (f.C.x - f.B.x) * (f.A.z - f.C.z); if (Math.Abs(d) < 1e-7f) continue; float a = ((f.B.z - f.C.z) * (p.x - f.C.x) + (f.C.x - f.B.x) * (p.z - f.C.z)) / d, b = ((f.C.z - f.A.z) * (p.x - f.C.x) + (f.A.x - f.C.x) * (p.z - f.C.z)) / d, c = 1 - a - b;
                if (a < -.001f || b < -.001f || c < -.001f) continue; float y = a * f.A.y + b * f.B.y + c * f.C.y; if (y <= p.y + .02f && y > best) { best = y; white = f.White; }
            }
            return best;
        }
    }
    /// At: where the game puts this person. Yaw: how the game turns them when they lie.
    static void Lie(string kind, string who, Picture room, Vector3 at, float yaw, float size)
    {
        var rig = Body(size); rig.transform.localPosition = at; rig.transform.localRotation = Quaternion.Euler(0, yaw, 0); rig.Pose(Act.Rest, 0, true, false, .02f); var pose = rig.transform.GetChild(0);
        if ((pose.TransformPoint(new Vector3(0, 1, 1)) - pose.TransformPoint(new Vector3(0, 1, 0))).y <= 0) Bad(kind + ": lies on the face", who);
        foreach (var (part, y) in new[] { ("head", 1.56f), ("chest", 1.2f), ("hips", .9f), ("knees", .47f), ("feet", .12f) })
        {
            var p = pose.TransformPoint(new Vector3(0, y, 0)); float under = room.Under(part == "head" ? p + Vector3.up * .07f : p, out bool white), gap = p.y - Back * size - under;
            if (part == "head" && !white) { Bad(kind + ": head is not on the pillow", who + $" head at {p.x:0.00},{p.y:0.00},{p.z:0.00}"); }
            if (gap > (part == "head" ? .2f : .16f)) Bad(kind + ": " + part + " not on the bed", who + $" {gap:0.00} m of air, at {p.x:0.00},{p.y:0.00},{p.z:0.00}"); else if (part != "head" && gap < -.14f) Bad(kind + ": " + part + " sunk into the bed", who + $" {-gap:0.00} m");
        }
    }
    static void Main(string[] args)
    {
        if (args[0] == "picture") { Show(args[1]); return; }
        string data = args[0] + "/Assets/StreamingAssets"; int part = args.Length > 1 ? int.Parse(args[1]) : 0, parts = args.Length > 2 ? int.Parse(args[2]) : 1;
        if (part == 0) { Civic(); Twelve(data); Crowded(); }
        var plans = TownPlan.LoadEstate(data + "/Estate"); plans["C01"] = TownPlan.Load(data + "/Town"); var mine = plans.Values.OrderBy(p => p.Area == "C01" ? 0 : 1).ThenBy(p => p.Area, StringComparer.Ordinal).Where((p, i) => i % parts == part).ToList(); Parallel.ForEach(mine, p => { if (!p.Measured) p.Measure(); });
        var r = new Region(); r.Init(data + "/Town", 1459); int homes = 0, sleepers = 0, crowded = 0, most = 0; var places = new SortedDictionary<string, int>(); Routine.Cores = 3;
        foreach (var plan in mine)
        {
            var t = new Routine(plan, r); while (!t.PlanAll(0)) System.Threading.Thread.Sleep(2);
            Parallel.ForEach(t.Buildings.Values.Where(b => b[0].House.Id.StartsWith("house:") && HouseMaker.Known(b[0].House.Model)), new ParallelOptions { MaxDegreeOfParallelism = 3 }, flats =>
            {
                System.Threading.Interlocked.Increment(ref homes); var rooms = new Dictionary<int, Picture>(); var beds = new List<(Vector3 At, string Who)>();
                foreach (var f in flats)
                {
                    lock (places) { most = Math.Max(most, f.Members.Count); if (f.Members.Count > f.Beds) crowded++; }
                    for (int n = 0; n < f.Members.Count; n++)
                    {
                        var c = f.Members[n]; Routine.Indoor at = default; bool asleep = false; foreach (float m in new[] { 1100f, 1300, 1020, 2, 20, 1430 }) if (t.AtHome(c, 0, m, out at) && at.Sleeping && !at.Moving) { asleep = true; break; } if (!asleep) continue;
                        string kind = n < f.Columns ? "lower bunk" : n < f.Beds ? "upper bunk" : n == f.Beds ? "pallet in the aisle" : "pallet by the hearth"; lock (places) { sleepers++; string k = kind + (f.Top > f.Floor ? ", floors above" : "") + (f.Deep ? ", city house" : ""); places[k] = places.GetValueOrDefault(k) + 1; }
                        if (!rooms.TryGetValue(at.Floor, out var room)) { var on = flats.Find(x => x.Floor <= at.Floor && x.Top >= at.Floor); rooms[at.Floor] = room = new Picture(HouseMaker.Rooms(on, at.Floor)); }
                        var p = new Vector3(at.X, at.Y, at.Z); string who = $"{plan.Area} {c.Id} {f.House.Model} floor {at.Floor} age {c.Age} place {n} of {f.Members.Count}"; Lie(kind, who, room, p, 180, Size(c.Age)); // InRoom turns the sleeper to site.Turn+180
                        foreach (var o in beds) if ((o.At - p).magnitude < .6f) Bad("two people in one bed", who + " / " + o.Who); beds.Add((p, who));
                    }
                }
            });
        }
        Console.WriteLine($"part {part}: {mine.Count} places, {homes} homes, {sleepers} sleepers, {crowded} households with more people than beds, largest {most}"); foreach (var x in places) Console.WriteLine("  " + x.Key + " " + x.Value); Report("homes");
    }
    // Families the town does not have yet: every kind of house, height, stair side and family size up to thirteen, each on every floor it could get.
    static void Crowded()
    {
        int n = 0; foreach (var size in Aldermere.Town.House.Sizes) for (int storeys = 1; storeys <= 5; storeys++) for (int floor = 0; floor < storeys; floor++) for (int top = floor; top < storeys; top++) foreach (float side in new[] { -1f, 1 }) for (int people = 1; people <= 13; people += people < 5 ? 4 : 1)
        {
            float hx = size.Value[0] / 100f, hz = size.Value[1] / 100f; if (storeys > 1 && !FlatPlan.Roomy(hz)) continue; var f = new FlatPlan(new TownPlan.Site { Id = "house:x", Model = size.Key, Hx = hx, Hz = hz }, "x", floor, people, storeys, side) { Top = top };
            for (int i = 0; i < people; i++) f.Members.Add(new Citizen { Id = "c" + i, Name = "x", Job = "", Age = new[] { 40, 1, 8, 70, 14 }[i % 5] });
            var rooms = Enumerable.Range(floor, top - floor + 1).ToDictionary(x => x, x => new Picture(HouseMaker.Rooms(f, x))); var beds = new List<(int I, Vector3 At)>();
            for (int i = 0; i < Math.Min(people, f.Places); i++)
            {
                n++; string who = $"{size.Key} storeys {storeys} floors {floor}-{top} side {side} place {i} of {people}"; int on = f.BedFloor(i); var at = new Vector3(f.BedX(i), FlatPlan.Level(on) + f.BedY(i) - .46f, f.BedAt(i)); Lie(i < f.Beds ? "bunk" : "pallet", who, rooms[on], at, 180, Size(f.Members[i].Age));
                foreach (var o in beds) if ((o.At - at).magnitude < .6f) Bad("crowded: two in one place", who + " / " + o.I); beds.Add((i, at));
                if (i >= f.Beds) { if (Math.Abs(at.x) + .4f > hx - .2f || at.z + .9f > hz - .2f || at.z - .9f < -hz + .2f) Bad("pallet goes through a wall", who); foreach (var s in f.Solids(on)) if (Math.Abs(s.X - at.x) < s.Hx + .38f && Math.Abs(s.Z - at.z) < s.Hz + .88f) Bad("pallet runs into the " + s.What + " in " + size.Key, who); }
            }
        }
        Console.WriteLine(n + " places in made-up families"); Report("crowded homes");
    }
    /// One bedroom before and after, drawn with the real furniture and a plain body in the pose the game gives.
    static void Show(string file)
    {
        const int w = 900, h = 760; var both = new byte[w * 2 * h * 3]; for (int side = 0; side < 2; side++)
        {
            var f = new FlatPlan(new TownPlan.Site { Id = "house:x", Model = "RowB", Hx = 3.5f, Hz = 5 }, "x", 0, 2, 1, 1); foreach (int age in new[] { 40, 38, 9, 5, 2 }) f.Members.Add(new Citizen { Id = "c" + age, Name = "x", Job = "", Age = age });
            var scene = new Scene(); scene.Add(HouseMaker.Rooms(f, 0).Bake("room"), Vector3.zero, 0, 2.3f); var k = new Kit(); k.Box(0, .12f, 0, 7, .1f, 10, Kit.Plank); k.Box(0, 1.2f, -4.95f, 7, 2.4f, .1f, Kit.Plaster); scene.Add(k.Bake("floor"), Vector3.zero, 0);
            for (int i = 0; i < 5; i++)
            {
                float size = Size(f.Members[i].Age); var rig = Body(size); rig.transform.localPosition = new Vector3(f.BedX(i), FlatPlan.Level(0) + f.BedY(i) - .46f, f.BedAt(i)); rig.transform.localRotation = Quaternion.Euler(0, 180, 0); rig.Pose(Act.Rest, 0, true, false, .02f); var pose = rig.transform.GetChild(0); if (side == 0) { pose.localPosition = new Vector3(0, .66f / size, -.85f); pose.localRotation = Quaternion.Euler(-90, 0, 0); }
                var b = new Kit(); int shirt = new[] { Kit.Navy, Kit.Plum, Kit.Teal, Kit.Gold, Kit.Red }[i]; float big = Mathf.Lerp(1.42f, 1, Mathf.InverseLerp(.4f, 1, size)); b.Box(0, 1.1f, 0, .4f, .5f, .24f, shirt); b.Ball(0, 1.56f, 0, .24f * big, .28f * big, .24f * big, Kit.SkinA); b.Ball(0, 1.62f, -.04f, .26f * big, .24f * big, .24f * big, Kit.Hair); foreach (int s in new[] { -1, 1 }) { b.Box(s * .1f, .45f, 0, .16f, .9f, .17f, Kit.Brown); b.Box(s * .27f, 1.03f, 0, .11f, .56f, .13f, shirt); }
                var m = b.Bake("body"); for (int v = 0; v < m.V.Count; v++) { var at = m.V[v]; m.N[v] = (pose.TransformPoint(at + m.N[v]) - pose.TransformPoint(at)).normalized; m.V[v] = pose.TransformPoint(at); } scene.Add(m, Vector3.zero, 0);
            }
            scene.Shadows(); var px = scene.Render(new Vector3(1.2f, 7.2f, 2.6f), new Vector3(0, .6f, -2.7f), 42, w, h); for (int y = 0; y < h; y++) Array.Copy(px, y * w * 3, both, (y * 2 * w + side * w) * 3, w * 3);
        }
        Scene.Png(file, both, w * 2, h);
    }
    static void Report(string what) { foreach (var x in bad.OrderByDescending(x => x.Value)) Console.WriteLine($"BAD {x.Key} x{x.Value}: {example[x.Key]}"); Console.WriteLine((bad.Count == 0 ? "ok  " : "BAD ") + what); if (bad.Count > 0) Environment.ExitCode = 1; bad.Clear(); example.Clear(); }

    // The clinic, the watch house and the house for travellers.
    static void Civic()
    {
        int n = 0; foreach (var name in new[] { "CityClinic", "LanternHouse", "WatchHouse" })
        {
            var (kit, stations, floor) = City(name); var room = new Picture(kit, name == "WatchHouse" ? Kit.Cream : Kit.White); foreach (var s in stations.Where(s => s.Use == "sleep")) foreach (int age in new[] { 2, 7, 12, 40 }) { n++; Lie(name, name + $" bed at {s.X:0.00},{s.Z:0.00} age {age}", room, new Vector3(s.X, floor(s.X, s.Z), s.Z), s.Turn + 180, Size(age)); }
        }
        Console.WriteLine(n + " ways to lie in the public beds"); Report("public beds");
    }
    static (Kit, List<Place.Station>, Func<float, float, float>) City(string name) { var p = TownModels.All[name]().Place; return (p.K, p.Stations, p.Height); }

    // The beds of the twelve, and whether each of them gets one.
    static void Twelve(string data)
    {
        var bed = new Picture(TownModels.All["thing:bed"]().Kit); foreach (int age in new[] { 2, 7, 12, 40 }) Lie("bed of the twelve", "age " + age, bed, Vector3.zero, 180, Size(age)); 
        var things = Table.Rows(data + "/Town", "things").Where(r => r[2].StartsWith("home:")).ToList(); foreach (bool north in new[] { true, false }) for (int i = 0; i < 4; i++)
        {
            var q = PersonRig.BedrollAt(i, north); var roll = new Picture(PersonRig.Pallet()); foreach (int age in new[] { 1, 5, 9, 15 }) { var rig = Size(age); Lie("bedroll", "age " + age, roll, Vector3.down * PersonRig.Roll, 0, rig); }
            if (Math.Abs(q.x) + .41f > 3.1f || Math.Abs(q.z) + .9f > 2.8f || Math.Abs(q.x) - .41f < .7f) Bad("bedroll in a wall or the doorway", q.x + "," + q.z);
            foreach (var t in things) if (t[2].Contains("C01") == north) { float x = Table.Metres(t[4]), z = Table.Metres(t[5]), hx = t[1] == "bed" ? .58f : .3f, hz = t[1] == "bed" ? 1.1f : .3f; if (Math.Abs(x - q.x) < hx + .41f && Math.Abs(z - q.z) < hz + .9f) Bad("bedroll runs into the " + t[1], t[0]); }
        }
        Report("beds of the twelve and their children");
        foreach (int seed in new[] { 1459, 7, 2024 })
        {
            var w = new World(data + "/Town", seed); w.SetUpHomes(data + "/Town"); long asleep = 0, without = 0, kids = 0; var who = new SortedDictionary<string, int>();
            for (int m = 0; m < 20 * 1440; m++) { w.Advance(1); if (m % 10 != 0) continue; foreach (var p in w.People) if (p.Asleep) { asleep++; if (p.Station == null || !p.Station.Can.Contains("sleep")) { without++; string k = p.First + " at " + p.At; who[k] = who.GetValueOrDefault(k) + 1; } } kids += w.Children.Count(c => c.Activity == "Sleeping" && c.Campus == "" && c.Died == 0); }
            Console.WriteLine($"seed {seed}: the twelve asleep {asleep} looks, without a bed {without} ({string.Join(", ", who.Select(x => x.Key + " " + x.Value))}); their children asleep at home {kids} looks, {w.Children.Count} children, at most {w.Children.GroupBy(c => c.Home).Max(g => g.Count())} in one house");
        }
    }
}
