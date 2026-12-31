using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>The streets and lanes of one settlement, drawn from its plan.</summary>
    public sealed class DrapedStreets : Draped
    {
        public string area;
        protected override void Shape(Kit k, LandWorld world)
        {
            var plan = EstatePlans.Get(area); if (plan == null) return; Vector3 P(float e, float n, float lift) => On(world, e, n, lift);
            foreach (var l in plan.Links) if (!plan.NearWater((l.A.E + l.B.E) / 2, (l.A.N + l.B.N) / 2, 0)) Ribbon(k, P, new Vector2(l.A.E, l.A.N), new Vector2(l.B.E, l.B.N), l.Width, l.Width < 3 ? Kit.Sand : Kit.Straw);
            var wide = new Dictionary<TownPlan.Node, float>(); foreach (var l in plan.Links) foreach (var n in new[] { l.A, l.B }) wide[n] = Mathf.Max(l.Width, wide.TryGetValue(n, out float w) ? w : 0);
            foreach (var n in wide) if (!plan.NearWater(n.Key.E, n.Key.N, 0)) Round(k, P, new Vector2(n.Key.E, n.Key.N), n.Value / 2, n.Value < 3 ? Kit.Sand : Kit.Straw);
        }
    }
}
