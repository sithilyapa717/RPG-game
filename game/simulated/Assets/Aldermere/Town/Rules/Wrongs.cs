using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // Taking what is not yours, and everything that can follow. The truth is stored once and nobody can read it.
    public sealed partial class World
    {
        // Honesty, affection and fear hold people back. Need, poverty and an unwatched chest pull the other way.
        void Tempted(Person p, string goal, Person q, Bond b, string item, int qty, int urgency)
        {
            if (q.Household == p.Household || !p.Facts.TryGetValue("stock:" + q.Id + ":" + item, out var f) || f.Value < 1 || f.Hops > 1) return; // a thief takes even the last one
            string thought = Whereabouts(p, q); bool alone = p.At == q.Usual ? !People.Any(w => w != p && w.At == p.At && !w.Travelling && !w.Asleep) : thought != q.Usual || Clock >= 1290 || Clock < 330;
            int conscience = p.Honest * 4 + b.Warmth + Math.Max(0, b.Owed) * 5, fear = p.Careful * (alone ? 1 : 4);
            int anger = p.Facts.Values.Any(x => x.Kind == "theft" && x.About == q && x.Crime.Victim == p) ? 60 : 0, poor = Has(p, Copper) < Price[item] ? 60 : 0;
            Add(p, goal, "steal " + item + " from " + q.First, "steal", q.Usual, 4, urgency + poor + anger - conscience - fear, alone ? 85 : 40, 0, q, item, Math.Min(qty, f.Value));
        }

        string Steal(Person p, Option o)
        {
            var q = o.With; if (p.At != q.Usual) return "away";
            if (People.Any(w => w != p && w.At == p.At && !w.Travelling && !w.Asleep)) return "being watched";
            return Take(p, q, o.Item, o.Qty) ? null : "nothing there";
        }
        // The physical act. A player will use this same door into the rules.
        public bool Take(Person p, Person q, string item, int qty)
        {
            int n = Math.Min(qty, Count(q.Box, item)); if (n < 1) return false;
            Move(q.Box, p.Id, item, n); p.Lacks.Remove(item);
            var c = new Crime { Id = Crimes.Count + 1, Thief = p, Victim = q, Item = item, Qty = n, Place = q.Usual, At = Now }; Crimes.Add(c);
            Note(p.First + " secretly took " + n + " " + item + " from " + q.First + "'s chest"); Tally("theft");
            foreach (var w in Near(q.Usual)) if (w != p && Roll(100, w, "glance") < 35) Learn(w, Saw(w, c)); // seen from the street
            return true;
        }
        Fact Saw(Person w, Crime c) => new Fact { Key = "theft:" + c.Id, Kind = "theft", About = c.Thief, Crime = c, Item = c.Item, Value = -25, SeenAt = Now, Witness = w, Text = w.First + " saw " + c.Thief.First + " take " + c.Item };

        // An owner notices only on returning to the chest.
        void Discover(Person p)
        {
            if (p.At != p.Usual || p.Asleep) return;
            foreach (var c in Crimes)
            {
                if (c.Victim != p || c.Settled || c.At == Now || p.Wrongs.Any(g => g.Crime == c)) continue;
                p.Wrongs.Add(new Grievance { Crime = c, FoundAt = Now }); p.Wary = true; p.Lacks[c.Item] = Now;
                Note(p.First + " found " + c.Qty + " " + c.Item + " missing"); Tally("theft discovered");
            }
        }

        // What the victim does about it: ask, suspect, confront, report or let it go.
        void Wronged(Person p)
        {
            foreach (var g in p.Wrongs)
            {
                if (g.Closed) continue; if (g.Crime.Settled || Now - g.FoundAt > 12 * Day) { g.Closed = true; continue; }
                var f = p.Facts.TryGetValue("theft:" + g.Crime.Id, out var told) ? told : null;
                if (f != null) { g.Suspect = f.About; g.Certainty = f.HeardFrom == null ? 100 : 60 + p.Toward(f.HeardFrom).Trust / 3; }
                else if (g.Suspect == null && Now - g.FoundAt > Day) // no witness, so prejudice fills the gap and may be wrong
                {
                    Person worst = null; foreach (var q in People) if (q != p && q.Household != p.Household && !g.Cleared.Contains(q.Id) && p.Toward(q).Trust < 42 && (worst == null || p.Toward(q).Trust < p.Toward(worst).Trust)) worst = q;
                    if (worst != null) { g.Suspect = worst; g.Certainty = 35; }
                }
                int hurt = 60 + g.Crime.Qty * Price[g.Crime.Item] * 4 + p.Proud / 2;
                if (g.Suspect == null || g.Certainty < 50)
                    foreach (var q in People)
                        if (q != p && q != g.Suspect && !g.Asked.Contains(q.Id) && (p.Toward(q).Trust >= 50 || q.Usual == g.Crime.Place))
                            Add(p, "justice", "ask " + q.First + " who took the " + g.Crime.Item, "askwitness", Whereabouts(p, q), 8, hurt, 70, 0, q, "theft" + g.Crime.Id).Wrong = g;
                if (g.Suspect == null) continue;
                var s = g.Suspect;
                Add(p, "justice", "confront " + s.First + " about the " + g.Crime.Item, "confront", Whereabouts(p, s), 10, hurt + g.Certainty / 2 - 30 - p.Careful / 2, g.Certainty, 0, s, "theft" + g.Crime.Id).Wrong = g;
                if (g.Certainty >= 60 && !g.Reported) foreach (var q in People) if (q.Skill("arms") > 0 && q != p && q != s)
                    Add(p, "justice", "report " + s.First + " to " + q.First, "report", Whereabouts(p, q), 8, hurt + 10 + p.Honest / 3 - p.Toward(s).Warmth / 2, 80, 0, q, "theft" + g.Crime.Id).Wrong = g;
                if (g.Certainty >= 60 && p.Toward(s).Warmth >= 60) Add(p, "justice", "forgive " + s.First + " quietly", "forgive", Whereabouts(p, s), 5, p.Generous + p.Toward(s).Warmth, 90, 0, s, "theft" + g.Crime.Id).Wrong = g;
            }
        }

        // What the thief does afterwards.
        void Guilt(Person p)
        {
            foreach (var c in Crimes)
            {
                if (c.Thief != p || c.Settled || Now - c.At < 360 || Now - c.At > 10 * Day) continue;
                int shame = p.Honest * 2 + p.Toward(c.Victim).Warmth - 110;
                if (Spare(p, c.Item) >= c.Qty + (Food[c.Item] > 0 ? 2 : 0)) Add(p, "guilt", "secretly return " + c.Item + " to " + c.Victim.First, "putback", c.Victim.Usual, 3, shame, 80, 0, null, c.Item, c.Qty).Fact = Saw(p, c);
                if (Has(p, Copper) >= c.Qty * Price[c.Item] + 3) Add(p, "guilt", "confess to " + c.Victim.First + " and pay", "confess", Whereabouts(p, c.Victim), 8, shame - p.Proud, 85, 0, c.Victim, "theft" + c.Id).Fact = Saw(p, c);
            }
            if (p.Skill("arms") > 0) // a guard acts only on a named complaint
                foreach (var f in p.Facts.Values)
                    if (f.Kind == "theft" && !f.Crime.Settled && f.About != p && f.Text == "complaint") Add(p, "word", "make " + f.About.First + " answer for theft", "enforce", Whereabouts(p, f.About), 10, 90 + p.Diligent, 85, 0, f.About, f.Key).Fact = f;
        }

        string PutBack(Person p, Option o)
        {
            var c = o.Fact.Crime; if (Count(p.Id, c.Item) + (p.At == p.Usual ? Count(p.Box, c.Item) : 0) < c.Qty) return "no " + c.Item;
            Give(p, c.Victim.Box, c.Item, c.Qty); c.Settled = true; Note(p.First + " slipped " + c.Qty + " " + c.Item + " back into " + c.Victim.First + "'s chest"); Tally("theft quietly returned"); return null;
        }
        // Restitution: the goods if they still exist, otherwise coins, otherwise a debt.
        void Repay(Crime c, int fine)
        {
            int worth = c.Qty * Price[c.Item] + fine; var t = c.Thief; c.Settled = true;
            if (Reach(t, c.Item) >= c.Qty) { Give(t, c.Victim.Id, c.Item, c.Qty); worth = fine; }
            int paid = Math.Min(worth, Has(t, Copper)); Move(t.Id, c.Victim.Id, Copper, paid);
            if (worth > paid) Promise("repay", t, c.Victim, Copper, worth - paid, worth - paid, 6 * Day);
        }

        string AnswerWrong(Person p, Person q, Bond mine, Bond theirs, Option o)
        {
            var g = o.Wrong; var c = g != null ? g.Crime : o.Fact.Crime;
            switch (o.Verb)
            {
                case "askwitness":
                    g.Asked.Add(q.Id);
                    if (!q.Facts.TryGetValue("theft:" + c.Id, out var f) || q == c.Thief) return "saw nothing";
                    if (q.Toward(f.About).Warmth > theirs.Warmth + 30 && q.Honest < 75) { Tally("witness covered for a friend"); return "saw nothing"; } // a lie
                    Learn(p, f.Told(q)); Note(q.First + " told " + p.First + " who took the " + c.Item); return null;
                case "confront":
                    if (q == c.Thief)
                    {
                        bool owns = q.Honest + theirs.Warmth / 2 + (g.Certainty >= 90 ? 40 : 0) > 95; mine.Shift(owns ? -12 : -30, owns ? -8 : -25);
                        if (owns) { Repay(c, 0); g.Closed = true; Note(q.First + " admitted taking the " + c.Item + " and made it good to " + p.First); Tally("thief admitted it"); return null; }
                        theirs.Shift(-8, -12); g.Certainty = Math.Min(g.Certainty, 90); Note(q.First + " denied taking " + p.First + "'s " + c.Item); Tally("thief denied it"); return "denied";
                    }
                    theirs.Shift(-15, -20); g.Cleared.Add(q.Id); g.Suspect = null; g.Certainty = 0; mine.Regret = true; // an innocent person was accused
                    Note(p.First + " wrongly accused " + q.First + " of taking the " + c.Item); Tally("false accusation"); return "denied";
                case "report":
                    g.Reported = true; if (q == c.Thief) return "refused";
                    if (g.Suspect != c.Thief) return "no proof";
                    Learn(q, new Fact { Key = "theft:" + c.Id, Kind = "theft", About = g.Suspect, Crime = c, Item = c.Item, Value = -25, SeenAt = Now, Witness = p, Text = "complaint", HeardFrom = p, Hops = 1 }); q.Facts["theft:" + c.Id].Text = "complaint";
                    Note(p.First + " reported " + g.Suspect.First + " to " + q.First); Tally("theft reported"); return null;
                case "forgive": c.Settled = true; g.Closed = true; mine.Shift(-5, 0); theirs.Owed -= 2; theirs.Shift(6, 10); Note(p.First + " forgave " + q.First + " for the " + c.Item); Tally("thief forgiven"); return null;
                case "confess": Repay(c, 0); theirs.Shift(-6, -4); Note(p.First + " confessed to " + q.First + " and paid for the " + c.Item); Tally("thief confessed"); return null;
                case "enforce":
                    Repay(c, 4); theirs.Shift(-4, -10); q.Rest = Math.Max(0, q.Rest - 40); Note(p.First + " made " + q.First + " pay for the stolen " + c.Item); Tally("thief punished");
                    foreach (var w in People) if (w != p && w != q && w.At == p.At && !w.Travelling && !w.Asleep) Learn(w, new Fact { Key = "theft:" + c.Id, Kind = "theft", About = q, Crime = c, Item = c.Item, Value = -15, SeenAt = Now, Witness = w });
                    return null;
            }
            throw new InvalidOperationException("Unknown action " + o.Verb);
        }
    }
}
