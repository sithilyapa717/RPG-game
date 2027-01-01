using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>
    /// Washing, tools and goods that really are there. Clothes hang out only after somebody of that household washed them and carried them up, and are gone when they were taken in.
    /// The tool in the shed is gone while its owner works with it or the smith has it. What hangs in front of a smithy or a weaver's shop is the stock that was made and not yet sold.
    /// </summary>
    public sealed partial class LivingTown
    {
        const int Poles = 0, Racks = 4, Shirts = 8, ToolsAt = 14, Broken = 18, Shelves = 22, Yards = 23, Pieces = Yards + Yardwork.Count;
        static readonly Mesh[] pieces = new Mesh[Pieces]; readonly List<Matrix4x4>[] pieceBatch = new List<Matrix4x4>[Pieces]; readonly List<(int Piece, Matrix4x4 At)> chores = new List<(int, Matrix4x4)>();
        readonly List<(Transform Shed, string Worker, int Tool)> sheds = new List<(Transform, string, int)>(); float nextChores; int shedDay = -1; string choreArea;
        /// <summary>For tests: woodpiles, whole logs and dirty doorsteps around you.</summary>
        public (int Wood, int Logs, int Dirty) Woodwork => (chores.Count(c => c.Piece >= Yards && c.Piece <= Yards + Yardwork.Full), chores.Count(c => c.Piece == Yards + Yardwork.Log), chores.Count(c => c.Piece >= Yards + Yardwork.Dirt));
        /// <summary>For tests: lines of washing, tools in sheds and goods on show around you.</summary>
        public (int Washing, int Tools, int Goods) Housekeeping => (chores.Count(c => c.Piece < Shirts), chores.Count(c => c.Piece >= Broken - 4 && c.Piece < Shelves), chores.Count(c => c.Piece >= Shirts && c.Piece < ToolsAt));

        static readonly int[] cloths = { Kit.Cream, Kit.Rust, Kit.White, Kit.Teal, Kit.Sand, Kit.Plum, Kit.Sleeve, Kit.Green };
        static void Garment(Kit k, float x, float y, float z, int kind, int colour)
        {
            if (kind % 3 == 0) { k.Box(x, y - .34f, z, .4f, .62f, .035f, colour); foreach (int s in new[] { -1, 1 }) k.Box(x + s * .27f, y - .19f, z, .2f, .3f, .032f, colour, Quaternion.Euler(0, 0, s * 14)); }
            else if (kind % 3 == 1) { k.Box(x, y - .1f, z, .38f, .18f, .035f, colour); foreach (int s in new[] { -1, 1 }) k.Box(x + s * .1f, y - .5f, z, .15f, .66f, .032f, colour, Quaternion.Euler(0, 0, s * 3)); }
            else k.Box(x, y - .42f, z, .56f, .82f, .03f, colour);
        }
        static Mesh Piece(int i)
        {
            if (pieces[i] != null) return pieces[i]; if (i >= Yards) return pieces[i] = Yardwork.Shape(i - Yards).Bake("Yardwork " + (i - Yards)); var k = new Kit();
            if (i < Racks) // a pole out of the window, x across the street front, z away from the house
            {
                k.Beam(new Vector3(0, 0, -.5f), new Vector3(0, .22f, 2.1f), .045f, Kit.Wood); for (int n = 0; n < 4; n++) { float z = .42f + n * .43f; using (k.In(new Vector3(0, .1f + z * .08f, z), 90)) Garment(k, 0, 0, 0, i + n * 2, cloths[(i * 3 + n) % cloths.Length]); }
            }
            else if (i < Shirts)
            {
                foreach (int s in new[] { -1, 1 }) { k.Beam(new Vector3(s * .85f, 0, -.18f), new Vector3(s * .85f, 1.42f, 0), .05f, Kit.Wood); k.Beam(new Vector3(s * .85f, 0, .18f), new Vector3(s * .85f, 1.42f, 0), .05f, Kit.Wood); }
                k.Box(0, 1.42f, 0, 1.86f, .045f, .045f, Kit.Wood); for (int n = 0; n < 3; n++) Garment(k, -.56f + n * .56f, 1.42f, 0, i + n * 2, cloths[(i * 5 + n) % cloths.Length]);
            }
            else if (i < ToolsAt) { int n = i - Shirts; k.Box(0, -.05f, 0, .03f, .12f, .03f, Kit.Iron); Garment(k, 0, -.08f, 0, n % 3, new[] { Kit.Teal, Kit.Navy, Kit.Rust, Kit.Green, Kit.Plum, Kit.Gold }[n]); }
            else if (i < Shelves) Handle(k, (i - ToolsAt) % 4, i >= Broken); else { k.Box(0, 0, 0, 3.1f, .07f, .07f, Kit.Timber); foreach (int s in new[] { -1, 0, 1 }) k.Box(s * 1.45f, .02f, -.17f, .06f, .06f, .36f, Kit.Iron); }
            return pieces[i] = k.Bake("Housework " + i);
        }
        // Hoe, axe, pick and shovel, standing on their handle.
        static void Handle(Kit k, int kind, bool broken)
        {
            k.Box(0, broken ? .3f : .68f, 0, .045f, broken ? .6f : 1.36f, .045f, Kit.Plank, Quaternion.Euler(broken ? 9 : 0, 0, 0)); if (broken) k.Box(.2f, .05f, .12f, .045f, .045f, .7f, Kit.Plank, Quaternion.Euler(0, 24, 0)); float y = broken ? .06f : 1.34f, x = broken ? .32f : 0;
            using (k.In(new Vector3(x, y, broken ? .4f : 0)))
            {
                if (kind == 0) k.Box(0, 0, .12f, .2f, .05f, .24f, Kit.Steel, Quaternion.Euler(22, 0, 0)); else if (kind == 1) { k.Box(0, -.04f, .1f, .05f, .2f, .2f, Kit.Steel); k.Box(0, -.04f, -.04f, .08f, .12f, .1f, Kit.Iron); }
                else if (kind == 2) { k.Box(0, 0, .16f, .05f, .06f, .34f, Kit.Steel, Quaternion.Euler(14, 0, 0)); k.Box(0, 0, -.16f, .05f, .06f, .34f, Kit.Steel, Quaternion.Euler(-14, 0, 0)); } else k.Box(0, .12f, 0, .24f, .32f, .035f, Kit.Steel);
            }
        }
        static int ToolOf(string job) => job switch { "farmer" => 0, "woodworker" => 1, "miner" => 2, _ => 3 };
        Transform HouseOf(string id)
        {
            if (sites.TryGetValue(id, out var b) && b) return b.transform; return Settlement.Open.TryGetValue(Area, out var place) && place.Sites.TryGetValue(id, out b) && b ? b.transform : null;
        }
        void Shed()
        {
            sheds.Clear(); if (!InCity) return; var free = contents.GetComponentsInChildren<Transform>(true).Where(t => t.name.StartsWith("YardShed", System.StringComparison.Ordinal) && (t.parent == null || !t.parent.name.StartsWith("YardShed", System.StringComparison.Ordinal))).ToList();
            foreach (var c in Routine.People) if (c.Age >= 18 && Region.Toolwork(c.Job)) { var h = Routine.Home(c); var at = Place(h.E, h.N); Transform best = null; float near = 45 * 45; foreach (var t in free) { float d = Flat(t.position - at).sqrMagnitude; if (d < near) { near = d; best = t; } } if (best == null) continue; free.Remove(best); sheds.Add((best, c.Id, ToolOf(c.Job))); }
        }
        /// What there is to see is looked up twice a second. Drawing it is cheap.
        void Tidy()
        {
            chores.Clear(); var region = Rules.EstateRegion; if (shedDay != day || choreArea != Area) { shedDay = day; choreArea = Area; Shed(); }
            foreach (var h in region.Hanging)
            {
                if (!Routine.Flats.TryGetValue(h.Key, out var plan) || HouseOf(plan.House.Id) is not Transform house) continue; int look = (int)(Trait(h.Key, 13) & 3);
                if (plan.Top > 0) chores.Add((Poles + look, house.localToWorldMatrix * Matrix4x4.Translate(new Vector3(0, FlatPlan.Level(plan.Top) + 1.12f, plan.House.Hz)))); else { var spot = Routine.Airing(plan.House, h.Key); chores.Add((Racks + look, house.localToWorldMatrix * Matrix4x4.Translate(new Vector3(spot.E, .04f, plan.House.Hz + spot.N)))); }
            }
            if (folks.TryGetValue(Area, out var folk)) foreach (var s in sheds)
            {
                if (!s.Shed || !region.Residents.TryGetValue(s.Worker, out var c) || c.GearState == 2 || !folk.ById.TryGetValue(s.Worker, out var w)) continue; bool broken = c.GearState == 1; if (!broken && !(w.Known && w.Inside && w.Sight.Site == Routine.Home(c))) continue;
                chores.Add(((broken ? Broken : ToolsAt) + s.Tool, s.Shed.localToWorldMatrix * Matrix4x4.TRS(new Vector3(0, .02f, -.86f), Quaternion.Euler(broken ? 0 : -9, 0, 0), Vector3.one)));
            }
            Yardage(region);
            if (!region.Workshops.TryGetValue(Area, out var shop)) return; Show("weaver", shop.Clothes, Shirts, 6); Show("smith", shop.Tools, ToolsAt, 4);
            void Show(string role, int stock, int first, int kinds)
            {
                var all = Plan.Sites.Values.Where(s => s.Role == role).ToList(); for (int i = 0; i < all.Count; i++)
                {
                    if (HouseOf(all[i].Id) is not Transform house) continue; var rail = house.localToWorldMatrix * Matrix4x4.Translate(new Vector3(ShopRail(all[i]), 2.35f, all[i].Hz + .42f)); chores.Add((Shelves, rail)); int n = Mathf.Min(6, (stock + all.Count - 1 - i) / all.Count);
                    for (int j = 0; j < n; j++) chores.Add((first + (i + j) % kinds, rail * (first == ToolsAt ? Matrix4x4.TRS(new Vector3(-1.25f + j * .5f, -.02f, .02f), Quaternion.Euler(180, 0, 0), Vector3.one * .8f) : Matrix4x4.Translate(new Vector3(-1.25f + j * .5f, 0, 0)))));
                }
            }
        }
        // ---------- firewood and doorsteps ----------
        // Flat on the ground at this place before the house, tilted with the slope.
        Matrix4x4 Lying(Transform house, float x, float z, float tilt)
        {
            Vector3 At(float a, float b) { var p = house.TransformPoint(new Vector3(a, 0, b)); p.y = Surface(p); return p; }
            var at = At(x, z); if (tilt <= 0) return Matrix4x4.TRS(at, house.rotation, Vector3.one); Vector3 right = At(x + tilt, z) - At(x - tilt, z), ahead = At(x, z + tilt) - At(x, z - tilt), up = Vector3.Cross(ahead, right).normalized; return Matrix4x4.TRS(at, Quaternion.LookRotation(Vector3.ProjectOnPlane(house.forward, up), up), Vector3.one);
        }
        readonly HashSet<string> chopping = new HashSet<string>();
        void Yardage(Region region)
        {
            chopping.Clear(); if (folks.TryGetValue(Area, out var folk)) foreach (var w in folk.All) if (w.Known && w.Sight.Act == Act.Chop && !w.Sight.Moving && w.Sight.Site != null) chopping.Add(w.Sight.Site.Id);
            foreach (var s in Plan.Sites.Values)
            {
                bool home = s.Role == "home"; if (!home && s.Role != "temple" && s.Role != "baths" && s.Role != "tavern" && s.Role != "clinic" && s.Role != "school") continue; var far = Flat(Place(s.E, s.N) - eyeAt).sqrMagnitude; if (far > 150 * 150 || HouseOf(s.Id) is not Transform house || home && !HouseMaker.Known(s.Model)) continue;
                if (home && s.WoodSide != 0 && Routine.Buildings.TryGetValue(s.Id, out var flats) && flats.Count > 0)
                {
                    int stack = 0, logs = 0, loose = 0; foreach (var f in flats) if (region.Wood.TryGetValue(f.Family, out var w)) { stack += w.Stack; logs += w.Logs; loose += w.Loose; }
                    float wood = Frontage.Wood(s), block = Frontage.Block(s), to = Mathf.Sign(wood); bool busy = chopping.Contains(s.Id); chores.Add((Yards + Mathf.Min(Yardwork.Full, (stack + Yardwork.PerLevel - 1) / Yardwork.PerLevel), Lying(house, wood, s.Hz + .38f, 0))); if (far > 90 * 90) continue;
                    var stump = Lying(house, block, s.Hz + .4f, 0); chores.Add((Yards + Yardwork.Block, stump)); if (!busy) chores.Add((Yards + Yardwork.Axe, stump)); else if (logs > 0) chores.Add((Yards + Yardwork.Log, stump * Matrix4x4.TRS(new Vector3(0, .625f, 0), Quaternion.Euler(0, 0, 90), Vector3.one)));
                    int lie = busy ? logs - 1 : logs; for (int i = 0; i < Mathf.Min(lie, 2); i++) chores.Add((Yards + Yardwork.Log, Lying(house, block + to * (.55f + i * .5f), s.Hz + .74f, 0))); if (loose > 0) chores.Add((Yards + Yardwork.Loose, Lying(house, block - to * .12f, s.Hz + .82f, 0)));
                }
                if (far > 42 * 42) continue; float dust = region.Dust(Area, s.Id); int dirt = dust < .1f ? 0 : dust < .4f ? 1 : dust < .72f ? 2 : 3; if (dirt == 0) continue; int kind = (int)(Trait(s.Id, 17) & 3), first = Yards + Yardwork.Dirt + (dirt - 1) * Yardwork.Kinds;
                chores.Add((first + kind, Lying(house, s.DoorX, s.Hz + (home ? .86f : 1.1f), .4f))); if (home) chores.Add((first + (kind + 1) % Yardwork.Kinds, house.localToWorldMatrix * Matrix4x4.TRS(new Vector3(s.DoorX, .1f, s.Hz + .38f), Quaternion.identity, new Vector3(.85f, 1, .42f))));
            }
        }
        static float ShopRail(TownPlan.Site s) => (s.DoorX > 0 ? -1 : 1) * Mathf.Max(0, s.Hx - 2.3f);
        void Housework(Vector3 eye)
        {
            var art = EstateArt.Get; if (art == null || !daysReady || Plan == null) return; if (Time.unscaledTime > nextChores) { nextChores = Time.unscaledTime + .5f; Tidy(); }
            for (int i = 0; i < Pieces; i++) (pieceBatch[i] ??= new List<Matrix4x4>()).Clear();
            foreach (var c in chores) { Vector3 at = c.At.GetColumn(3); float reach = c.Piece < Shirts ? 170 : c.Piece >= Yards && c.Piece <= Yards + Yardwork.Full ? 150 : 75; if ((at - eye).sqrMagnitude < reach * reach && InView(at, 3)) pieceBatch[c.Piece].Add(c.At); }
            var how = new RenderParams(art.paint) { receiveShadows = true, shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On, camera = Camera.main };
            for (int i = 0; i < Pieces; i++) if (pieceBatch[i].Count > 0) Graphics.RenderMeshInstanced(how, Piece(i), 0, pieceBatch[i]);
        }
    }
}
