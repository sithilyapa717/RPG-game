using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    // Two people meet. The one who is asked decides from their own needs, temper and memory.
    public sealed partial class World
    {
        int Asking(Person seller, Person buyer, string item, int n)
        {
            var b = seller.Toward(buyer); int rate = 100;
            if (Spare(seller, item) - n < 1) rate += 50;
            if (b.Trust < 25) rate += 50;
            if (b.Warmth >= 70) rate -= 25;
            return Math.Max(n, (Price[item] * n * rate + 99) / 100);
        }
        // Keep what is promised, and two portions of food, unless the other person is close and starving.
        int ForOthers(Person q, Person asker, string item)
        {
            int keep = Committed(q, item);
            if (Food[item] > 0) keep += asker.Full < 30 && q.Toward(asker).Warmth >= 60 ? 0 : asker.Household == q.Household ? 1 : 2;
            return Math.Min(Reach(q, item), Has(q, item) - keep); // out of the shop, only what is in their pocket
        }
        int Kindness(Person q, Person asker) => q.Toward(asker).Warmth / 2 + q.Generous / 2 - q.Toward(asker).Owed * 9 + (asker.Household == q.Household ? 25 : 0) + (asker.Full < 30 ? 20 : 0);
        // Nobody honest accepts work without the materials or a believable place to get them.
        bool SeesAWay(Person q, Person asker, Recipe r, int depth = 0)
        {
            foreach (var i in r.Inputs)
            {
                if (Spare(q, i.Key) >= i.Value) continue;
                bool lead = q.Facts.Values.Any(f => f.Kind == "stock" && f.Item == i.Key && f.Value > 0 && f.About != asker && Now - f.SeenAt < 3 * Day)
                    || Offers.Any(o => !o.Buys && o.Item == i.Key && o.Daily > 0 && q.Skill(o.Skill) > 0)
                    || People.Any(m => m != asker && Recipes.Any(x => x.Inputs.Count == 0 && x.Skill.Length > 0 && m.Skill(x.Skill) >= x.Level && x.Outputs.Any(y => y.Key == i.Key)))
                    || depth < 2 && Recipes.Any(x => x.Outputs.Any(y => y.Key == i.Key) && q.Skill(x.Skill) >= Math.Max(1, x.Level) && SeesAWay(q, asker, x, depth + 1));
                if (!lead) return false;
            }
            return true;
        }
        int Load(Person q) => Promises.Count(x => x.Open && x.By == q && (x.Kind == "goods" || x.Kind == "mend" || x.Kind == "haul"));

        string Meet(Person p, Option o)
        {
            var q = o.With; var mine = p.Toward(q); var theirs = q.Toward(p); var pr = o.Promise;
            if (q.At != p.At || q.Travelling || q.Asleep) return "away"; // they left before it was finished
            string answer = Answer(p, q, mine, theirs, o, pr);
            if ((answer == "refused" || answer == "no credit") && o.Verb != "talk") mine.Shift(0, -1);
            Chat(p, q, o.Verb == "talk" ? 3 : 1);
            return answer;
        }

        string Answer(Person p, Person q, Bond mine, Bond theirs, Option o, Promise pr)
        {
            switch (o.Verb)
            {
                case "buy":
                case "credit":
                {
                    int n = Math.Min(o.Qty, ForOthers(q, p, o.Item)); See(p, q, o.Item);
                    if (n < 1) return "nothing to spare";
                    int cost = Asking(q, p, o.Item, n);
                    if (o.Verb == "buy")
                    {
                        while (n > 0 && Asking(q, p, o.Item, n) > Has(p, Copper)) n--;
                        if (n < 1) return "too dear";
                        Move(p.Id, q.Id, Copper, Asking(q, p, o.Item, n));
                    }
                    else
                    {
                        if (theirs.Trust + q.Generous / 3 < 70 || Promises.Any(x => x.Open && x.By == p && x.To == q && x.Kind == "repay")) return "no credit";
                        Promise("repay", p, q, Copper, cost, cost, 4 * Day); Tally("credit given");
                    }
                    Hand(q, p, o.Item, n); mine.Shift(0, 1); return null;
                }
                case "ask":
                {
                    int n = Math.Min(o.Qty, ForOthers(q, p, o.Item)); See(p, q, o.Item);
                    if (n < 1) return "nothing to spare";
                    if (Kindness(q, p) < 52) return "refused";
                    Hand(q, p, o.Item, n); theirs.Owed++; mine.Owed--; mine.Shift(2, 5); Tally("favour given"); return null;
                }
                case "gift":
                case "offer":
                {
                    int n = Math.Min(o.Qty, ForOthers(p, q, o.Item)); if (n < 1) return "nothing to spare";
                    int cost = Asking(p, q, o.Item, n);
                    if (o.Verb == "offer" && !q.Lacks.ContainsKey(o.Item)) return "not needed";
                    if (o.Verb == "offer" && Has(q, Copper) >= cost + 2) Move(q.Id, p.Id, Copper, cost);
                    else { mine.Owed++; theirs.Owed--; theirs.Shift(3, 6); Tally("help offered freely"); }
                    Hand(p, q, o.Item, n); p.Facts.Remove("hungry:" + q.Id); p.Facts.Remove("needs:" + q.Id + ":" + o.Item); return null;
                }
                case "order":
                {
                    int cost = Price[o.Item] * o.Qty + 2;
                    if (theirs.Trust < 25) return "refused";
                    if (Load(q) >= 2 + q.Diligent / 60) return "not now";
                    if (!SeesAWay(q, p, o.Recipe)) return "cannot get materials";
                    if (Has(p, Copper) < cost) return "too dear";
                    var x = Promise("goods", q, p, o.Item, o.Qty, cost, 30 * 60); x.Recipe = o.Recipe; x.Deposit = cost;
                    Move(p.Id, x.Purse, Copper, cost); Tally("order placed"); Note(p.First + " ordered " + o.Qty + " " + o.Item + " from " + q.First + " for " + cost + " copper"); return null;
                }
                case "mendorder":
                {
                    int fee = Fee(o.Recipe), down = theirs.Trust >= 65 ? fee / 6 : fee / 3;
                    if (theirs.Trust < 25) return "refused";
                    if (Load(q) >= 2 + q.Diligent / 60) return "not now";
                    if (!SeesAWay(q, p, o.Recipe)) return "cannot get materials";
                    if (Has(p, Copper) < down) return "too dear";
                    var x = Promise("mend", q, p, o.Gear.Id, 1, fee, o.Recipe.Cure > 0 ? 3 * Day : Day); x.Gear = o.Gear; x.Recipe = o.Recipe; x.Deposit = down;
                    Move(p.Id, x.Purse, Copper, down); o.Gear.Holder = q; Note(q.First + " took in the " + o.Gear.Id + " to mend (" + o.Recipe.Id + ")"); Tally("mending: " + o.Recipe.Id); return null;
                }
                case "handover":
                {
                    var owner = pr.To; var maker = pr.By; int rest = pr.Pay - pr.Deposit;
                    if (Has(owner, Copper) >= rest) Move(owner.Id, pr.Purse, Copper, rest);
                    else if (maker.Toward(owner).Trust >= 55) { Promise("repay", owner, maker, Copper, rest, rest, 5 * Day); Tally("credit given"); }
                    else return "cannot pay";
                    pr.Gear.Holder = owner; Note(maker.First + " returned the " + pr.Gear.Id + " to " + owner.First); Settle(pr, true); return null;
                }
                case "deliver":
                    if (Reach(p, pr.Item) < pr.Qty) return "no " + pr.Item;
                    Hand(p, q, pr.Item, pr.Qty); Settle(pr, true); return null;
                case "repay":
                    if (Has(p, Copper) < pr.Pay) return "no copper";
                    Move(p.Id, q.Id, Copper, pr.Pay); Settle(pr, true); return null;
                case "giveback":
                    pr.Gear.Holder = pr.Gear.Owner; Settle(pr, true); return null;
                case "hire":
                {
                    if (pr.Child != null) return "already settled";
                    int pay = pr.Pay * 7 / 10;
                    if (Load(q) >= 2) return "not now";
                    if (theirs.Trust / 2 + pay * CoinValue(q) / 2 + q.Diligent / 4 < 55) return "refused";
                    var x = Promise("haul", q, p, pr.Item, pr.Qty, pay, Math.Max(180, pr.Due - Now)); x.Parent = pr; x.Place = pr.Place; pr.Child = x;
                    Move(pr.Purse, x.Purse, Copper, pay); Note(q.First + " agreed to fetch goods for " + pr.To.First + ", asked by " + p.First); return null;
                }
                case "escorthire":
                {
                    if (q.Rest < 250 || q.Full < 45 || q.Asleep || Load(q) > 1 || q.Doing != null && q.Doing.Verb == "escort") return "not now";
                    int fee = theirs.Warmth >= 75 ? 5 : 8;
                    if (Has(p, Copper) < fee) return "too dear";
                    // Walking someone down a dangerous road must beat whatever they are already doing.
                    int busy = q.Working && q.Current != null ? q.Current.Chosen.Score : 0;
                    if (theirs.Warmth + fee * CoinValue(q) - q.Careful / 2 < 40 + busy / 2) return busy > 0 ? "not now" : "refused";
                    Move(p.Id, q.Id, Copper, fee); Tally("escort hired");
                    // The escort leaves present work, so that work is lost.
                    if (q.Current != null && q.Doing != null) q.Current.Result = "left for escort duty";
                    Rest(q);
                    q.Doing = new Option { Goal = "word", Way = "join " + p.First, Verb = "wait", Place = pr.Place, Minutes = 60 };
                    q.Current = new Decision { Minute = Now, Who = q, Chosen = q.Doing, Rejected = new List<Option>() }; Decisions.Add(q.Current); Go(q, pr.Place);
                    p.Current.Result = "agreed";
                    var go = new Option { Goal = "word", Way = "with an escort (" + q.First + ")", Verb = "haul", Place = pr.Place, Minutes = p.Skill("haul") > 0 ? 120 : 180, With = q, Promise = pr, Item = pr.Item, Qty = pr.Qty };
                    p.Current = new Decision { Minute = Now, Who = p, Chosen = go, Rejected = new List<Option>() }; Decisions.Add(p.Current);
                    Start(p, go); return null;
                }
                case "borrow":
                {
                    if (o.Gear.Holder != q || o.Gear.Strength(Now) < 2) { p.Facts.Remove("gear:" + o.Gear.Id); return "nothing to spare"; }
                    if (o.Gear.Owner != q || Promises.Any(x => x.Open && x.By == q && x.Kind == "haul")) return "not now";
                    if ((theirs.Trust + theirs.Warmth) / 2 + q.Generous / 4 - theirs.Owed * 6 < 62) return "refused";
                    var x = Promise("loan", p, q, o.Gear.Id, 1, 0, 2 * Day); x.Gear = o.Gear; o.Gear.Holder = p;
                    theirs.Owed++; mine.Owed--; mine.Shift(2, 5); Note(p.First + " borrowed the " + o.Gear.Id); Tally("gear lent"); return null;
                }
                case "postpone":
                    if (pr.Extended >= 3) return "refused";
                    if (theirs.Trust + theirs.Warmth / 2 - pr.Extended * 15 - q.Careful / 4 >= 45)
                    { pr.Due = Math.Max(pr.Due, Now) + Day; pr.Extended++; theirs.Shift(-2, 0); Learn(q, Late(pr, p)); Tally("more time agreed"); return null; }
                    pr.Extended++; theirs.Shift(-5, -2); Learn(q, Late(pr, p)); Tally("more time refused"); return "refused";
                case "talk":
                    p.Company = Math.Min(100, p.Company + 30); q.Company = Math.Min(100, q.Company + 30);
                    if (mine.LastTalkDay != Today)
                    {
                        // Different values and a bad day can turn a chat into an argument.
                        int gap = Math.Abs(p.Generous - q.Generous) + Math.Abs(p.Careful - q.Careful) + Math.Abs(p.Diligent - q.Diligent);
                        int strain = DiscussPolicy(p,q) + gap / 2 + (p.Proud + q.Proud) / 5 + (p.Full < 50 ? 12 : 0) + (q.Full < 50 ? 12 : 0) + (p.Rest < 200 ? 10 : 0) - (mine.Warmth + theirs.Warmth) / 6;
                        if (Roll(100, p, "talk" + q.Id) < strain) { mine.Shift(0, -4); theirs.Shift(0, -4); Tally("argument"); }
                        else { mine.Shift(0, 2); theirs.Shift(0, 2); Tally("friendly talk"); }
                    }
                    mine.LastTalkDay = theirs.LastTalkDay = Today; return null;
                case "inquire":
                    bool found = false;
                    foreach (var f in q.Facts.Values.ToList()) if (f.Kind == "stock" && f.Item == o.Item && f.Value > 0 && f.About != p && Now - f.SeenAt < 4 * Day) { Learn(p, f.Told(q)); found = true; }
                    if (Reach(q, o.Item) > 0) { See(p, q, o.Item); found = true; }
                    return found ? null : "does not know";
                case "peddle":
                {
                    int n = Math.Min(o.Qty, Math.Min(Math.Min(Reach(p, o.Item), Spare(p, o.Item)), (Has(q, Copper) - 4) / Price[o.Item]));
                    if (!Uses(q, o.Item) || Has(q, o.Item) >= 10) return "not needed";
                    if (n < 1) return "too dear"; if (theirs.Trust < 20) return "refused";
                    Hand(p, q, o.Item, n); Move(q.Id, p.Id, Copper, n * Price[o.Item]); theirs.Shift(1, 1); Tally("goods sold round the neighbourhood"); return null;
                }
                case "barter":
                {
                    See(p, q, o.Item); if (ForOthers(q, p, o.Item) < 1) return "nothing to spare";
                    if (Reach(p, o.Swap) < 1) return "no " + o.Swap;
                    bool wants = q.Lacks.ContainsKey(o.Swap) || q.Skill("trade") > 0 || Recipes.Any(r => r.Skill.Length > 0 && q.Skill(r.Skill) >= r.Level && r.Inputs.Any(i => i.Key == o.Swap));
                    if (!wants && Price[o.Swap] < Price[o.Item] * 2) return "not needed";
                    Hand(q, p, o.Item, 1); Hand(p, q, o.Swap, 1); Tally("goods bartered"); return null;
                }
                case "chore":
                {
                    int n = Math.Min(o.Qty, ForOthers(q, p, o.Item)); See(p, q, o.Item); if (n < 1) return "nothing to spare";
                    if (theirs.Trust < 30) return "refused";
                    Hand(q, p, o.Item, n); theirs.Shift(2, 3); Tally("worked in return for goods"); return null;
                }
                case "lesson":
                    if (theirs.Warmth + q.Generous / 2 < 60) return "refused";
                    if (q.Full < 40 || q.Rest < 150) return "not now";
                    p.LessonDay = Today; p.Practice.TryGetValue(o.Item, out var learnt); p.Practice[o.Item] = learnt + 3; mine.Shift(1, 3); theirs.Shift(1, 2); Tally("lesson given"); return null;
                case "getkey":
                    if (!q.Keys.Contains(o.Block.Place)) return "does not have it";
                    if (p.Usual != o.Block.Place && p.Home != o.Block.Place && theirs.Trust < 60) return "refused";
                    p.Keys.Add(o.Block.Place); p.Borrowed.Add(o.Block.Place); Note(p.First + " borrowed the " + Places[o.Block.Place].Label + " key from " + q.First); Clear(p, o.Block); Tally("key borrowed"); return null;
                case "apologise":
                    mine.Regret = false; theirs.Shift(theirs.Warmth > 20 ? 6 : 2, 8); Tally("apology"); return null;
                case "askwitness": case "confront": case "report": case "forgive": case "confess": case "enforce": return AnswerWrong(p, q, mine, theirs, o);
                case "tell":
                    Tell(p, q, o.Fact);
                    if (o.Fact.Kind == "needs") foreach (var f in p.Facts.Values.ToList()) if (f.Kind == "stock" && f.Item == o.Fact.Item && f.Value > 0 && f.About != q) Learn(q, f.Told(p));
                    Tally("news passed on"); return null;
            }
            throw new InvalidOperationException("Unknown action " + o.Verb);
        }

        void Hand(Person from, Person to, string item, int n) { Give(from, to.Id, item, n); to.Lacks.Remove(item); See(to, from, item); }
        void See(Person p, Person q, string item) => Learn(p, new Fact { Key = "stock:" + q.Id + ":" + item, Kind = "stock", About = q, Item = item, Value = Math.Max(0, ForOthers(q, p, item)), SeenAt = Now, Witness = p });
        Fact Late(Promise pr, Person witness) => new Fact { Key = "late:" + pr.Id, Kind = "late", About = pr.By, Promise = pr, Item = pr.Item, Value = 1, SeenAt = Now, Witness = witness };

        // Beliefs come from being present or being told. Nothing here reads another person's mind.
        void Notice(Person p)
        {
            if (p.At == "road" || !Places[p.At].Named) return; // travellers cannot be visited
            foreach (var q in People)
            {
                if (q == p || q.At != p.At || q.Travelling) continue;
                Learn(p, new Fact { Key = "where:" + q.Id, Kind = "where", About = q, Text = p.At, SeenAt = Now, Witness = p });
                if (q.Asleep) continue;
                if (q.At == q.Usual || q.Household == p.Household)
                    foreach (var item in Price.Keys) if (Has(q, item) > 0 || Believed(p, q, item) > 0) See(p, q, item);
                if (q.Full < 28) Learn(p, new Fact { Key = "hungry:" + q.Id, Kind = "hungry", About = q, SeenAt = Now, Witness = p });
                foreach (var l in q.Lacks) if (Now - l.Value < 240) Learn(p, new Fact { Key = "needs:" + q.Id + ":" + l.Key, Kind = "needs", About = q, Item = l.Key, SeenAt = Now, Witness = p });
                foreach (var g in Gears) if (g.Holder == q && g.Owner == q) Learn(p, new Fact { Key = "gear:" + g.Id, Kind = "gear", About = q, Item = g.Id, Value = g.Strength(Now), SeenAt = Now, Witness = p });
            }
            foreach (var q in People) // goods left in a chest can be seen even while the owner is out
                if (q != p && q.Usual == p.At && (q.At != p.At || q.Travelling || q.Asleep))
                    foreach (var item in Price.Keys) { int n = Count(q.Box, item); if (n > 0 || Believed(p, q, item) > 0) Learn(p, new Fact { Key = "stock:" + q.Id + ":" + item, Kind = "stock", About = q, Item = item, Value = n, SeenAt = Now, Witness = p }); }
            foreach (var o in Offers) if (Visiting(o) && o.Place == p.At) Learn(p, Merchant(p, o));
            foreach (var pr in Promises) // a labelled crate still standing here long after it should have left
                if (pr.Open && pr.Kind == "haul" && pr.Parent == null && pr.Place == p.At && Now - pr.Made >= 240 && Now > pr.Due - 7 * 60)
                { if (!pr.LateSeen) { pr.LateSeen = true; Note(p.First + " noticed " + pr.To.First + "'s goods had still not been fetched"); } Learn(p, Late(pr, p)); }
        }

        // Finding a closed door, a sensible person asks whoever is standing nearby.
        void AskAround(Person p, Person missing)
        {
            Fact best = null;
            foreach (var w in People)
                if (w != p && w != missing && w.At == p.At && !w.Travelling && !w.Asleep && w.Facts.TryGetValue("where:" + missing.Id, out var f) && f.Text != p.At
                    && Now - f.SeenAt < 180 && (best == null || f.SeenAt > best.SeenAt)) best = f.Told(w);
            if (best != null) p.Facts["where:" + missing.Id] = best;
        }

        void Learn(Person p, Fact f)
        {
            if (p.Facts.TryGetValue(f.Key, out var old) && old.SeenAt > f.SeenAt) return;
            if (f.Kind == "stock")
            {
                if (f.About == p) return;
                if (f.Value > (old == null ? 0 : old.Value)) // terms changed, so a past refusal no longer settles it
                    foreach (var verb in new[] { "buy", "ask", "credit", "barter", "chore", "steal" }) p.Refused.Remove(verb + "|" + f.About.Id + "|" + f.Item + "|0");
            }
            if (f.Kind == "word")
            {
                if (f.About == p || !p.Judged.Add(f.Key)) return; // five retellings still count once
                int weight = f.HeardFrom == null ? 100 : p.Toward(f.HeardFrom).Trust / 2;
                // Praise at second hand means little. A warning from a trusted friend means more.
                int change = f.HeardFrom != null && f.Value > 0 ? (p.Toward(f.About).Trust < 55 ? 1 : 0) : f.Value * weight / 100;
                p.Toward(f.About).Shift(change, f.Value < -10 ? f.Value * weight / 300 : 0);
                if (f.HeardFrom != null && change != 0) Tally("opinion changed by gossip");
            }
            if (f.Kind == "theft" && f.About != p && p.Judged.Add(f.Key))
            {
                int weight = f.HeardFrom == null ? 100 : p.Toward(f.HeardFrom).Trust * 2 / 3;
                p.Toward(f.About).Shift(f.Value * weight / 100, f.Value * weight / 200);
            }
            p.Facts[f.Key] = f;
        }

        void Tell(Person p, Person q, Fact f)
        {
            p.Told.Add(q.Id + f.Key); bool fresh = !q.Facts.ContainsKey(f.Key); Learn(q, f.Told(p));
            if (f.Kind == "late" && fresh) { Note(p.First + " warned " + q.First + " that " + f.Item + " had still not been fetched"); p.Toward(q); q.Toward(p).Shift(2, 2); }
        }

        void Chat(Person a, Person b, int n)
        {
            foreach (var pair in new[] { new[] { a, b }, new[] { b, a } })
            {
                Person p = pair[0], q = pair[1]; int left = n;
                foreach (var f in p.Facts.Values.Where(f => f.About != q && !(f.Kind == "theft" && f.About == p) && f.Kind != "where" && f.Kind != "gear" && Now - f.SeenAt < 3 * Day && !p.Told.Contains(q.Id + f.Key))
                    .OrderByDescending(f => f.Kind == "late" && f.Promise.To == q || f.Kind == "theft" || f.Kind == "closed" ? 3 : f.Kind == "stock" && f.Value > 0 && q.Lacks.ContainsKey(f.Item) ? 2 : f.Kind == "word" ? 1 : 0).ThenByDescending(f => f.SeenAt).ThenBy(f => f.Key, StringComparer.Ordinal).ToList())
                { if (left-- <= 0) break; Tell(p, q, f); }
            }
        }
    }
}
