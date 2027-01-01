using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;

namespace Aldermere.Land
{
    // The gate guards look at your papers too, and take a copper from whoever comes in. Once a day, and only when somebody is really standing there.
    public sealed partial class LivingTown
    {
        List<TownPlan.Site> cityGates; readonly Dictionary<TownPlan.Site, float> beforeGate = new Dictionary<TownPlan.Site, float>(); int tollDay = -1, leaveDay = -1;
        void Gates()
        {
            if (Area != LandSession.City || view == null || view.flying || Session == null) { beforeGate.Clear(); return; }
            cityGates ??= CityPlan.Sites.Values.Where(s => s.Role == "gate" && TownPlan.Places(s, "guard") > 0).ToList(); var me = view.At + world.Origin; int today = Rules.Now / World.Day;
            foreach (var g in cityGates)
            {
                float de = me.x - g.E, dn = me.z - g.N, out_ = de * g.FaceE + dn * g.FaceN, side = de * g.FaceN - dn * g.FaceE; if (Mathf.Abs(side) > g.Hx || Mathf.Abs(out_) > g.Hz + 6) { beforeGate.Remove(g); continue; }
                bool had = beforeGate.TryGetValue(g, out float was); beforeGate[g] = out_; if (!had || was > 0 == out_ > 0) continue;
                var guard = citizens.Values.Where(f => !f.Hidden && f.Citizen != null && f.Citizen.Job == "guard" && f.Sight.Piece < 0 && !f.Sight.Moving && Flat(f.At - view.At).sqrMagnitude < 15 * 15).OrderBy(f => Flat(f.At - view.At).sqrMagnitude).FirstOrDefault(); if (guard == null) continue;
                if (out_ < 0 && tollDay != today) { tollDay = today; Say(Session.PayToll() ? guard.Name + " looks over your papers. \u201cAll in order. One copper for the gate.\u201d You pay the toll." : guard.Name + " looks over your papers. \u201cNo coin? Go on in, then. Pay the next time.\u201d"); }
                else if (out_ > 0 && leaveDay != today) { leaveDay = today; Say(guard.Name + " glances at your papers and waves you through. \u201cSafe roads, traveller.\u201d"); }
            }
        }
    }
}
