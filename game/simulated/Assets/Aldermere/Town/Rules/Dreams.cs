using System;
using System.Linq;

namespace Aldermere.Town
{
    // Ambitions last for weeks. They nudge daily choices, survive setbacks and change the person or the place when reached.
    public sealed partial class World
    {
        void Credit(Person p, int n) { var d = p.Dream; if (d != null && d.Kind == "repute" && d.DoneAt < 0) d.Progress = Math.Max(0, d.Progress + n); }

        void Strive(Person p)
        {
            var d = p.Dream; if (d == null) return;
            if (d.DoneAt >= 0) { if (Now - d.DoneAt > Day) Next(p); return; }
            int will = 45 + p.Diligent / 2; bool day = Clock >= 420 && Clock < 1200;
            switch (d.Kind)
            {
                case "save": d.Progress = Has(p, Copper); break;
                case "own": d.Progress = Has(p, Copper); if (day && d.Progress >= d.Target + 6) Add(p, "dream", "send for a " + d.Item, "acquire", "square", 20, will + 80, 100, 0, null, d.Item); break;
                case "learn":
                    p.Practice.TryGetValue(d.Item, out var done); d.Progress = done;
                    if (day && p.LessonDay != Today && p.Rest > 250) Add(p, "dream", "take a lesson from " + d.With.First, "lesson", Whereabouts(p, d.With), 45, will + 25, 40 + p.Toward(d.With).Warmth / 2, 0, d.With, d.Item);
                    break;
                case "befriend":
                    d.Progress = Math.Min(p.Toward(d.With).Warmth, d.With.Toward(p).Warmth); if (!day) break; // what they can feel from how they are received
                    if (p.Toward(d.With).LastTalkDay != Today) Add(p, "dream", "visit " + d.With.First, "talk", Whereabouts(p, d.With), 20, will + 10, 75, 0, d.With);
                    if (Spare(p, "meal") >= 3 && p.LessonDay != Today) Add(p, "dream", "bring " + d.With.First + " a meal", "gift", Whereabouts(p, d.With), 8, will - 15, 75, 0, d.With, "meal", 1);
                    break;
            }
            int goal = d.Kind == "learn" ? 55 : d.Target;
            if (d.Kind != "own" && d.Progress >= goal) Reached(p);
        }

        void Reached(Person p)
        {
            var d = p.Dream; d.DoneAt = Now; if (d.Kind == "learn") p.Skills[d.Item] = d.Target;
            Note(p.First + " reached a long-held goal: " + d.Why); Tally("goal reached: " + d.Kind);
        }
        string Acquire(Person p, Option o)
        {
            var d = p.Dream; if (Has(p, Copper) < d.Target) return "too dear";
            var like = Things.First(t => t.Kind == d.Item); int n = Things.Count(t => t.Place == p.Usual);
            Move(p.Id, Outside, Copper, d.Target);
            Things.Add(new Thing { Id = d.Item + "-" + (Things.Count(t => t.Kind == d.Item) + 1), Kind = d.Item, Place = p.Usual, Owner = p, Can = like.Can.ToList(), Slots = like.Slots, X = 1.5f - n % 3 * 1.5f, Z = -0.9f });
            Reached(p); return null;
        }
        // A finished dream leaves room for another that suits the person.
        void Next(Person p)
        {
            Person distant = null; foreach (var q in People) if (q != p && p.Toward(q).Warmth < 65 && (distant == null || p.Toward(q).Warmth > p.Toward(distant).Warmth)) distant = q;
            bool people = p.Ambitions.Count % 2 == 1 && distant != null;
            p.Ambitions.Add(people ? new Ambition { Kind = "befriend", Target = 80, With = distant, Since = Now, Why = "to be closer to " + distant.First }
                : new Ambition { Kind = "save", Item = Copper, Target = Has(p, Copper) + 60, Since = Now, Why = "to put more by" });
            Note(p.First + " has a new goal: " + p.Dream.Why);
        }
    }
}
