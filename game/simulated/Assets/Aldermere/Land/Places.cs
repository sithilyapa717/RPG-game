using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    // Lets the living town follow you to any settlement. The nearest one gets full bodies, doors and conversation; others in sight show their people from a distance.
    public sealed partial class LivingTown
    {
        readonly Dictionary<string, Routine> routines = new Dictionary<string, Routine>(); readonly Dictionary<string, (string look, GameObject model)> cityBuilt = new Dictionary<string, (string, GameObject)>(); readonly Dictionary<string, TownBuilding> cityAll = new Dictionary<string, TownBuilding>();
        readonly Crowd crowdArt = new Crowd(); readonly List<string> beside = new List<string>(); float nextPlace; int cityVersion = -1, sceneVersion = -1; bool arrived;
        public int DistantPeople => crowdArt.Drawn;
        /// <summary>The map's own record of the settlement you are in.</summary>
        public LandPlace Here => world.Map != null && world.Map.Places.TryGetValue(Area, out var p) ? p : null;

        Routine RoutineOf(string area)
        {
            if (routines.TryGetValue(area, out var r)) return r; var shared = Session.Town.EstateRegion.Everyday?.Town(area); if (shared != null) return routines[area] = shared; var plan = area == LandSession.City ? CityPlan : EstatePlans.Get(area); r = new Routine(plan, Session.Town.EstateRegion); routines[area] = r; return r;
        }
        void Settle(Vector3 at, bool city)
        {
            nextPlace -= Time.unscaledDeltaTime; if (nextPlace > 0 && (!city || InCity)) { Near = InCity ? city : arrived; return; } nextPlace = .3f; string best = city ? LandSession.City : null; float near = 260; beside.Clear();
            foreach (var p in world.Map.Places.Values)
            {
                float d = new Vector2(at.x - p.At.x, at.z - p.At.z).magnitude - p.Radius * 1.5f; if (d > 1100 || p.Id == LandSession.City) continue; if (!EstatePlans.Walkable(p.Id)) continue; beside.Add(p.Id); if (!city && d < near) { near = d; best = p.Id; }
            }
            if (best == null) { arrived = false; Near = false; }
            else { if (best != Area) Move(best); arrived = true; Near = true; }
            beside.Remove(Area); if (!Near) beside.Clear(); foreach (var gone in routines.Keys.Where(k => k != Area && k != LandSession.City && !beside.Contains(k)).ToList()) routines.Remove(gone);
        }
        void Move(string area)
        {
            ClearHomes(); if (folks.TryGetValue(Area, out var left)) foreach (var w in left.All) Undress(w); foreach (var f in citizens.Values.ToList()) Release(f); citizens.Clear(); if (Chosen != null && Chosen.Citizen != null) Choose(null);
            Area = area; Plan = area == LandSession.City ? CityPlan : EstatePlans.Get(area); Routine = RoutineOf(area); sites = area == LandSession.City ? citySites : Settlement.Open.TryGetValue(area, out var s) ? s.Sites : new Dictionary<string, TownBuilding>(); sceneVersion = Settlement.Changes; daysReady = false;
        }
        /// <summary>Hides one of the twelve or their children while you are somewhere else. Their lives go on in the rules.</summary>
        void Away(Figure f) { f.Hidden = true; Active(f, false); if (f.Cart) f.Cart.SetActive(false); }

        // Houses of Aldermere that have been rebuilt, and the free plots around it.
        void CityHouses()
        {
            if (sceneVersion != Settlement.Changes) { sceneVersion = Settlement.Changes; cityVersion = -1; if (!InCity) sites = Settlement.Open.TryGetValue(Area, out var here) ? here.Sites : new Dictionary<string, TownBuilding>(); }
            var r = Rules.EstateRegion; if (!InCity || cityVersion == r.HousingVersion) return; cityVersion = r.HousingVersion; cityAll.Clear(); foreach (var b in citySites) if (b.Key.StartsWith("house:", System.StringComparison.Ordinal)) cityAll[b.Key] = b.Value;
            Settlement.Dress(LandSession.City, cityAll, cityBuilt, r);
        }
        Vector3[] Lamps()
        {
            if (InCity) return lamps; if (!Settlement.Open.TryGetValue(Area, out var s)) return System.Array.Empty<Vector3>(); if (lampsOf != s) { lampsOf = s; far = s.lamps; } var by = transform.InverseTransformPoint(s.transform.position); return far.Select(p => p + by).ToArray();
        }
        Settlement lampsOf; Vector3[] far;

        // ---------- getting about ----------
        /// <summary>Puts the player on a street of this settlement, a little way in from the edge.</summary>
        public void Visit(string area, bool look = true)
        {
            if (area == LandSession.City) { Enter(); return; } if (!world.Map.Places.TryGetValue(area, out var place)) return; var plan = EstatePlans.Get(area); Vector3 at = place.At, to = place.At + Vector3.forward;
            if (plan != null && plan.Nodes.Count > 0)
            {
                float want = place.Kind == "farm" ? 26 : place.Radius * .42f; var n = plan.Nodes.Values.Where(x => !plan.NearWater(x.E, x.N, 4)).OrderBy(x => Mathf.Abs(TownPlan.Gap(x.E, x.N, 0, 0) - want)).First(); at = new Vector3(place.At.x + n.E, 0, place.At.z + n.N); to = place.At;
                if (place.Kind == "farm") { var h = plan.Sites.Values.FirstOrDefault(s => s.Role == "home"); if (h != null) to = new Vector3(place.At.x + h.E, 0, place.At.z + h.N); }
            }
            Stand(at - world.Origin, to - world.Origin);
        }
        void Elsewhere()
        {
            var r = Rules.EstateRegion; var at = world.True(view.At); string next = null; float near = float.MaxValue; foreach (var h in r.Houses.Values) { if (h.Task.Length == 0 || h.Area == Area || !world.Map.Places.TryGetValue(h.Area, out var p)) continue; float d = (p.At - at).sqrMagnitude * (h.Task == "New" || h.Task == "Clear" ? 1 : 9); if (d < near) { near = d; next = h.Area; } }
            if (next == null) { Message = "Nobody is building anywhere yet. The first builders start within a day or two."; return; } Visit(next); Message = "The nearest building work is in " + world.Map.Places[next].Name + ". Press the button again when you arrive.";
        }
        void Stand(Vector3 p, Vector3 to) { p.y = world.Footing(p) + view.clearance; view.flying = false; var d = to - p; d.y = 0; view.Put(p, Quaternion.Euler(12, d.sqrMagnitude > .1f ? Quaternion.LookRotation(d).eulerAngles.y : 0, 0)); nextPlace = 0; Close(); }
        /// <summary>Takes you to the nearest house being built, mended or pulled down in this settlement.</summary>
        public void Building()
        {
            var r = Rules.EstateRegion; var eye = view.At; House best = null; float near = float.MaxValue; Vector3 there = default, street = default; foreach (var h in r.Street(Area))
            {
                if (h.Task.Length == 0 || !Plan.Sites.TryGetValue(h.Site, out var s)) continue; float d = (Place(s.E, s.N) - eye).sqrMagnitude; if (h.Task != "New" && h.Task != "Clear") d += 1e6f; if (d < near) { near = d; best = h; there = Place(s.E, s.N); var g = s.At(3, s.Hz + 9); street = Place(g.E, g.N); }
            }
            if (best == null) { Elsewhere(); return; } Stand(street, there); var head = r.Homes.TryGetValue(best.Client ?? "", out var family) ? family.Where(p => p.Death == 0).OrderByDescending(p => p.Age).FirstOrDefault() : null; string who = head != null ? "The family of " + head.Name : "The council";
            Message = who + (best.Task == "New" ? " is having a house built" : best.Task == "Clear" ? " is having the old house pulled down" : best.Task == "Extend" ? " is adding a room" : " is having the roof mended") + ". " + Mathf.Min(100, best.Done * 100 / Mathf.Max(1, best.Need)) + "% done, " + best.Crew.Count + (best.Crew.Count == 1 ? " builder." : " builders.");
        }
    }
}
