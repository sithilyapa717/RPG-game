using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Minds
{
    // One mind for everyone. Needs, promises, money, friends and news compete on one scale.
    // Skills, temperament, belongings, beliefs and bonds make two people choose differently.
    public sealed partial class World
    {
        List<Option> options;

        public void Think(Person p)
        {
            var best = Weigh(p);
            var d = new Decision
            {
                Minute = Now, Who = p, Chosen = best[0],
                Rejected = best.Skip(1).Where(x => x.Way != best[0].Way).GroupBy(x => x.Way).Select(g => g.First()).Take(4).ToList()
            };
            p.Current = d; Decisions.Add(d); Start(p, best[0]);
        }

        // Every feasible choice, best first. Safe to call for an explanation panel. Changes nothing physical.
        public List<Option> Weigh(Person p)
        {
            options = new List<Option>();
            foreach (var k in p.Lacks.Where(x => x.Value < Now - Day).Select(x => x.Key).ToList()) p.Lacks.Remove(k);
            Hunger(p); Sleep(p); Word(p); Living(p); Larder(p); GearCare(p); Company(p); Care(p); News(p);
            bool work = Clock >= 420 && Clock < 1080;
            Add(p, "rest", work ? "keep shop" : "spend time at home", "wait", work ? p.Usual : p.Home, 30, 12, 100, 0);
            return options.Select((o, i) => new { o, i }).OrderByDescending(x => x.o.Score).ThenBy(x => x.i).Select(x => x.o).ToList();
        }

        // ---- scoring ----
        int CoinValue(Person p) => 2 + 90 / (Has(p, Copper) + 6); // a coin matters more to an empty purse

        Option Add(Person p, string goal, string way, string verb, string place, int minutes, int urgency, int chance, int coins,
            Person with = null, string item = null, int qty = 0, Recipe recipe = null, Promise promise = null)
        {
            int time = Travel(p.At, place) + minutes;
            int cost = time / Tick * 3 + coins * CoinValue(p);
            if (recipe != null && recipe.Heavy) cost += Math.Max(0, 300 - p.Rest) / 5 + (p.Full < 30 ? 150 : 0);
            if (verb != "sleep" && verb != "eat" && verb != "wait" && (Clock >= 1260 || Clock < 330)) cost += 150;
            var o = new Option
            {
                Goal = goal, Way = way, Verb = verb, Place = place, Minutes = minutes, With = with, Item = item, Qty = qty,
                Recipe = recipe, Promise = promise, Score = urgency * Math.Max(5, Math.Min(100, chance)) / 100 - cost
            };
            // A failed offer is not repeated until time passes or better news arrives.
            if (p.Refused.TryGetValue(Key(o), out var until) && until > Now) return o;
            options.Add(o); return o;
        }

        // ---- what a person thinks is true ----
        string Whereabouts(Person p, Person q)
        {
            if (p.At == q.At && !q.Travelling && !q.Asleep) return p.At;
            if (p.Facts.TryGetValue("where:" + q.Id, out var f) && Now - f.SeenAt < 120) return f.Text;
            return Clock >= 420 && Clock < 1140 ? q.Usual : q.Home;
        }
        // What somebody makes for a living is common knowledge. Whether they have any today is not.
        bool Makes(Person q, string item) => Recipes.Any(r => r.Skill.Length > 0 && q.Skill(r.Skill) >= r.Level && r.Outputs.Any(x => x.Key == item));
        int Believed(Person p, Person q, string item)
        {
            if (p.Facts.TryGetValue("stock:" + q.Id + ":" + item, out var f) && Now - f.SeenAt < (f.Value > 0 ? 5 : 1) * Day) return f.Value;
            return Makes(q, item) ? 2 : 0;
        }
        int Confidence(Person p, Person q, string item)
        {
            if (!p.Facts.TryGetValue("stock:" + q.Id + ":" + item, out var f) || f.Value == 0) return 45;
            return Math.Max(25, 92 - (Now - f.SeenAt) * 14 / Day - f.Hops * 8);
        }
        bool ThinksLate(Person p, Promise pr) => p.Facts.ContainsKey("late:" + pr.Id) || Now > pr.Due;

        // Goods already promised to somebody.
        public int Committed(Person p, string item)
        {
            int n = 0;
            foreach (var pr in Promises)
            {
                if (!pr.Open || pr.By != p) continue;
                if ((pr.Kind == "goods" || pr.Kind == "supper" || pr.Kind == "loan") && pr.Item == item && pr.Gear == null) n += pr.Qty;
                if (pr.Kind == "mend" && !pr.WorkDone && pr.Recipe != null) foreach (var i in pr.Recipe.Inputs) if (i.Key == item) n += i.Value;
            }
            return n;
        }
        int Spare(Person p, string item) => Has(p, item) - Committed(p, item);

        // ---- many ways to get one thing ----
        void Get(Person p, string goal, string item, int qty, int urgency, int depth = 0, Promise promise = null)
        {
            if (urgency < 15) return;
            if (urgency >= 140) p.Lacks[item] = Now;
            foreach (var pr in Promises) if (pr.Open && pr.To == p && pr.Kind == "goods" && pr.Item == item && !ThinksLate(p, pr)) { urgency = urgency * 35 / 100; break; }

            foreach (var r in Recipes) // make it
            {
                int made = 0; foreach (var x in r.Outputs) if (x.Key == item) made = x.Value;
                if (made == 0 || p.Skill(r.Skill) < Math.Max(1, r.Level)) continue;
                string place = r.Place == "home" ? p.Home : r.Place;
                if (r.Place != "home" && (Clock < 330 || Clock + r.Minutes > 1260)) continue;
                var missing = r.Inputs.Where(i => (goal == "living" ? Spare(p, i.Key) : Has(p, i.Key)) < i.Value).ToList();
                if (missing.Count == 0) Add(p, goal, "make " + item + " (" + r.Id + ")", "make", place, r.Minutes, urgency, 95, 0, null, item, made, r, promise);
                else if (depth < 2)
                {
                    var m = missing[0]; int batches = Math.Max(1, Math.Min(3, qty / made));
                    Get(p, goal, m.Key, m.Value * batches - Math.Max(0, Spare(p, m.Key)), urgency - 15 - r.Minutes / Tick * 3, depth + 1, promise);
                }
            }

            bool lead = false;
            foreach (var q in People) // buy it, ask a friend for it, or commission it
            {
                if (q == p) continue;
                var b = p.Toward(q); int seen = Believed(p, q, item); string where = Whereabouts(p, q);
                if (seen > 0)
                {
                    lead = true; int sure = Confidence(p, q, item) * (70 + b.Trust / 2) / 100;
                    int n = Math.Min(qty, Math.Min(seen, Has(p, Copper) / Price[item]));
                    if (n > 0) Add(p, goal, "buy " + item + " from " + q.First, "buy", where, 15, urgency, sure, n * Price[item], q, item, n);
                    else if (b.Trust >= 50) Add(p, goal, "buy " + item + " on credit from " + q.First, "credit", where, 15, urgency - p.Proud / 2, sure * 70 / 100, 0, q, item, Math.Min(qty, 2));
                    if (b.Warmth >= 50) Add(p, goal, "ask " + q.First + " for " + item, "ask", where, 15, urgency - p.Proud * 2 / 3 + b.Owed * 12, sure * b.Warmth / 100, 0, q, item, Math.Min(qty, 2));
                }
                else if (Food[item] == 0 && !Promises.Any(x => x.Open && x.To == p && x.Item == item && x.Kind == "goods"))
                {
                    var r = Recipes.FirstOrDefault(x => x.Skill.Length > 0 && q.Skill(x.Skill) >= Math.Max(1, x.Level) && x.Outputs.Any(y => y.Key == item));
                    if (r != null && Has(p, Copper) >= Price[item] * qty + 2)
                        Add(p, goal, "order " + item + " from " + q.First, "order", where, 15, urgency - 40, 40 + b.Trust / 3, Price[item] * qty + 2, q, item, qty, r);
                }
            }
            foreach (var x in Offers) // import it
                if (!x.Buys && x.Item == item && p.Skill(x.Skill) > 0 && x.Left > 0 && Has(p, Copper) >= x.Price && Clock >= 420 && Clock < 1080)
                { Add(p, goal, "import " + item, "import", x.Place, 30, urgency, 95, x.Price * qty, null, item, qty).Offer = x; lead = true; }
            if (!lead) // nobody known has it, so ask people who might know
                foreach (var q in People.Where(q => q != p).OrderByDescending(q => p.Toward(q).Trust + p.Toward(q).Warmth + q.Skill("trade") * 40).Take(3))
                    Add(p, goal, "ask " + q.First + " where to find " + item, "inquire", Whereabouts(p, q), 15, urgency * 55 / 100, 40 + p.Toward(q).Trust / 2, 0, q, item);
        }

        // ---- competing needs ----
        void Hunger(Person p)
        {
            if (p.Full >= 110) return;
            int u = p.Full < 30 ? 760 - p.Full * 5 : (110 - p.Full) * 6;
            foreach (var food in new[] { "meal", "provision" })
            {
                int worth = u * (40 + Food[food] * 60 / 80) / 100;
                if (Has(p, food) > 0) Add(p, "hunger", "eat own " + food, "eat", p.At, 15, worth - (Spare(p, food) < 1 && p.Full >= 30 ? 220 : 0), 100, 0, null, food, 1);
            }
            if (Has(p, "meal") == 0) { Get(p, "hunger", "meal", 1, u); if (Has(p, "provision") == 0) Get(p, "hunger", "provision", 2, u * 55 / 100, 1); }
        }

        void Sleep(Person p)
        {
            bool night = Clock >= 1290 || Clock < 300;
            int u = night ? 330 + (800 - p.Rest) / 2 : Clock >= 1200 ? 60 + (500 - p.Rest) / 2 : Clock < 420 ? 560 - p.Rest : (240 - p.Rest) * 2;
            if (u > 0) Add(p, "rest", "sleep", "sleep", p.Home, 60, u, 100, 0);
        }

        void Word(Person p)
        {
            foreach (var pr in Promises)
            {
                if (!pr.Open || pr.Place == "road") continue;
                if (pr.To == p && pr.Kind == "mend" && pr.WorkDone && Now >= pr.Gear.CuredAt)
                    Add(p, "gear", "collect the " + pr.Gear.Id, "handover", Whereabouts(p, pr.By), 15, 170, 90, pr.Pay - pr.Deposit, pr.By, pr.Item, 0, null, pr);
                if (pr.By != p) continue;
                int hours = (pr.Due - Now) / 60, press = hours > 24 ? 120 : Math.Min(340, 120 + (24 - hours) * 9);
                int care = pr.To == null ? 55 : (p.Toward(pr.To).Trust + p.Toward(pr.To).Warmth) / 2;
                int u = press * (50 + p.Diligent) / 120 + care / 2, before = options.Count; bool stuck = true;
                string at = pr.To == null ? null : Whereabouts(p, pr.To);
                switch (pr.Kind)
                {
                    case "goods":
                        if (Has(p, pr.Item) >= pr.Qty) { stuck = false; Add(p, "word", "deliver " + pr.Item + " to " + pr.To.First, "deliver", at, 15, u + 40, 90, 0, pr.To, pr.Item, pr.Qty, null, pr); }
                        else Get(p, "word", pr.Item, pr.Qty - Has(p, pr.Item), u, 0, pr);
                        break;
                    case "mend":
                        if (!pr.WorkDone) Mend(p, pr.Gear, u, pr);
                        else if (Now >= pr.Gear.CuredAt) { stuck = false; Add(p, "word", "return the " + pr.Gear.Id, "handover", at, 15, u, 85, 0, pr.To, pr.Item, 0, null, pr); }
                        break;
                    case "haul": if (pr.Child == null) Haul(p, pr, u); else stuck = false; break;
                    case "supper":
                        int have = Has(p, pr.Item), short_ = pr.Qty - have; stuck = false;
                        if (short_ <= 0 || hours > 11) break;
                        // Food on the way lets a host relax, but only while they still believe it is coming.
                        foreach (var x in Promises) if (x.Open && x.Kind == "haul" && x.To == p && Food[x.Item] > 0 && x.Due <= pr.Due && !ThinksLate(p, x) && p.Toward(x.By).Trust >= 40) { u = u * 30 / 100; break; }
                        Get(p, "word", pr.Item, short_, u, 0, pr); break;
                    case "loan":
                        bool busy = Promises.Any(x => x.Open && x.By == p && x.Kind == "haul" && x.Child == null) && Now < pr.Due + 360; stuck = false;
                        if (pr.Gear != null && !busy) Add(p, "word", "give back the " + pr.Gear.Id, "giveback", at, 15, u, 90, 0, pr.To, pr.Item, 0, null, pr);
                        break;
                    case "repay":
                        if (Has(p, Copper) >= pr.Pay + 2) { stuck = false; Add(p, "word", "repay " + pr.To.First, "repay", at, 15, u, 90, 0, pr.To, Copper, pr.Pay, null, pr); }
                        break;
                }
                if (stuck && pr.To != null && hours < 7 && pr.Extended < 3)
                    Add(p, "word", "ask " + pr.To.First + " for more time", "postpone", at, 15, u * 75 / 100 + p.Careful / 2 - p.Proud / 3, 40 + p.Toward(pr.To).Trust / 2, 0, pr.To, pr.Item, 0, null, pr);
            }
        }

        // Getting goods along a dangerous road. Protection, company, delegation and nerve are all answers.
        void Haul(Person p, Promise pr, int u)
        {
            bool able = p.Skill("haul") > 0;
            foreach (var q in People)
                if (q != p && !able && q.Skill("haul") > 0)
                    Add(p, "word", "hire " + q.First + " to carry it", "hire", Whereabouts(p, q), 15, u + 30, 45 + p.Toward(q).Trust / 2, 0, q, pr.Item, pr.Qty, null, pr);
            int minutes = (able ? 120 : 180) + Distance[pr.Recipient.Usual];
            if (!able) u = u * 60 / 100;
            u += pr.Pay * CoinValue(p) / 2;
            int fear = 20 + p.Careful;
            bool light = Clock >= 330 && Clock + minutes <= 1200, held = false;
            foreach (var g in Gears)
            {
                int s = g.Strength(Now);
                if (g.Holder == p && s > 0 && !Promises.Any(x => x.Open && x.Kind == "mend" && x.Gear == g))
                {
                    if (s == 2) held = true;
                    if (light) Add(p, "word", (s == 2 ? "shielded" : "with a patched shield") + " (" + g.Id + ")", "haul", pr.Place, minutes, u - Risk(s, false) * fear / 11, 100, 0, null, pr.Item, pr.Qty, null, pr).Gear = g;
                }
                else if (g.Holder != p && p.Facts.TryGetValue("gear:" + g.Id, out var f) && f.Value == 2 && f.About == g.Holder)
                    Add(p, "word", "borrow the " + g.Id, "borrow", Whereabouts(p, g.Holder), 15, u - 45 - p.Proud / 3, (p.Toward(g.Holder).Trust + p.Toward(g.Holder).Warmth) / 2 + 10, 0, g.Holder, g.Id, 1, null, pr).Gear = g;
            }
            if (light) Add(p, "word", "alone and unprotected", "haul", pr.Place, minutes, u - Risk(0, false) * fear / 11, 100, 0, null, pr.Item, pr.Qty, null, pr);
            if (held) return;
            if (light) foreach (var q in People)
                if (q != p && q.Skill("arms") > 0 && Has(p, Copper) >= 8)
                    Add(p, "word", "with an escort (" + q.First + ")", "escorthire", Whereabouts(p, q), 15, u - 20, 35 + p.Toward(q).Warmth / 2, 8, q, pr.Item, pr.Qty, null, pr);
            foreach (var g in Gears) if (g.Owner == p && g.Holder == p && g.Strength(Now) < 2 && Now >= g.CuredAt) Mend(p, g, u - 20, null);
        }

        void Mend(Person p, Gear g, int u, Promise pr)
        {
            foreach (var r in Recipes)
            {
                if (r.Mends == 0 || r.Mends == 1 && g.Patch == 1 && g.Strength(Now) > 0) continue;
                if (pr != null && pr.Recipe != r) continue;
                if (p.Skill(r.Skill) >= r.Level)
                {
                    var missing = r.Inputs.Where(i => Has(p, i.Key) < i.Value).ToList();
                    if (missing.Count > 0) Get(p, pr == null ? "gear" : "word", missing[0].Key, missing[0].Value - Has(p, missing[0].Key), u, 0, pr);
                    else if (Clock >= 330 && Clock + r.Minutes <= 1260) Add(p, pr == null ? "gear" : "word", "mend the " + g.Id + " (" + r.Id + ")", "mend", r.Place, r.Minutes, u + 30, 100, 0, null, g.Id, 1, r, pr).Gear = g;
                }
                if (pr != null) continue;
                foreach (var q in People)
                    if (q != p && q.Skill(r.Skill) >= r.Level && Has(p, Copper) >= Fee(r) / 3)
                        Add(p, "gear", "have " + q.First + " mend the " + g.Id + " (" + r.Id + ")", "mendorder", Whereabouts(p, q), 15,
                            u + (r.Mends == 2 ? 35 : 0) - r.Cure / 60, 40 + p.Toward(q).Trust / 2, Fee(r) / 2, q, g.Id, 1, r).Gear = g;
            }
        }
        static int Fee(Recipe r) => r.Mends == 2 ? 18 : 11;

        void GearCare(Person p)
        {
            foreach (var g in Gears)
                if (g.Owner == p && g.Holder == p && g.Strength(Now) < 2 && Now >= g.CuredAt) Mend(p, g, ((p.Skill("haul") > 0 ? 150 : 80) + p.Careful / 4) * (g.Strength(Now) == 1 ? 45 : 100) / 100, null);
        }

        void Living(Person p)
        {
            if (Clock < 390 || Clock >= 1110) return;
            int purse = Has(p, Copper), cv = CoinValue(p);
            int u = Math.Max(0, Math.Min(240, (45 - purse) * 5)) / 2 + p.Diligent * (Clock >= 420 && Clock < 1020 ? 80 : 30) / 100;
            foreach (var x in Offers)
            {
                int spare = Spare(p, x.Item) - (Food[x.Item] > 0 ? 3 : 0);
                if (x.Buys && x.Left > 0 && spare > 0)
                    Add(p, "living", "sell " + x.Item, "sell", x.Place, 15, u / 2 + Math.Min(spare, x.Left) * x.Price * cv, 100, 0, null, x.Item, spare).Offer = x;
                if (!x.Buys && x.Left > 0 && p.Skill(x.Skill) > 0 && Has(p, x.Item) < 6 && purse >= x.Price * 4)
                    Add(p, "living", "restock " + x.Item, "import", x.Place, 30, u, 95, x.Price * 2, null, x.Item, 4).Offer = x;
            }
            foreach (var r in Recipes)
            {
                if (r.Outputs.Count == 0 || p.Skill(r.Skill) < Math.Max(1, r.Level) || Clock + r.Minutes > 1260) continue;
                var made = r.Outputs[0]; int value = 0;
                foreach (var x in Offers) if (x.Buys && x.Item == made.Key) value = Math.Max(0, Math.Min(made.Value, x.Left - Spare(p, x.Item))) * x.Price;
                // Local trade: only people with the craft keep goods ready for neighbours.
                if (value == 0 && r.Skill.Length > 0 && Spare(p, made.Key) < made.Value * 2) value = made.Value * Price[made.Key] * 7 / 10;
                if (value == 0) continue;
                int gain = u + value * cv; var missing = r.Inputs.Where(i => Spare(p, i.Key) < i.Value).ToList();
                if (missing.Count == 0) Add(p, "living", "make " + made.Key + " (" + r.Id + ")", "make", r.Place == "home" ? p.Home : r.Place, r.Minutes, gain, 95, 0, null, made.Key, made.Value, r);
                else Get(p, "living", missing[0].Key, missing[0].Value * 2 - Math.Max(0, Spare(p, missing[0].Key)), gain - r.Minutes / Tick * 3 - 15, 1);
            }
        }

        void Larder(Person p)
        {
            int food = Spare(p, "meal") + Math.Max(0, Spare(p, "provision")) / 2;
            if (food >= 2 || Clock < 390 || Clock >= 1200) return;
            Get(p, "larder", "meal", 4 - Math.Max(0, food), (food <= 0 ? 125 : 70) + p.Careful / 3);
        }

        void Company(Person p)
        {
            int u = (75 - p.Company) * 2 * (40 + p.Social) / 100 + (Clock >= 1050 && Clock < 1260 ? 45 : 0);
            if (u < 10 || Clock < 390) return;
            foreach (var q in People)
            {
                var b = p.Toward(q); if (q == p || b.LastTalkDay == Today || b.Warmth < 30) continue;
                Add(p, "company", "talk with " + q.First, "talk", Whereabouts(p, q), 30, u + b.Warmth / 2, 60 + b.Warmth / 3, 0, q);
            }
        }

        void Care(Person p)
        {
            foreach (var f in p.Facts.Values.ToList())
            {
                if (Now - f.SeenAt > 480 || f.About == null || f.About == p) continue;
                var q = f.About; int kind = (p.Toward(q).Warmth + p.Generous) / 2;
                if (f.Kind == "hungry" && Spare(p, "meal") >= 2) Add(p, "friend", "bring food to " + q.First, "gift", Whereabouts(p, q), 15, (kind - 40) * 6, 85, 0, q, "meal", 1);
                if (f.Kind == "needs" && Spare(p, f.Item) - (Food[f.Item] > 0 ? 3 : 0) >= 1) Add(p, "friend", "offer " + f.Item + " to " + q.First, "offer", Whereabouts(p, q), 15, (kind - 35) * 4, 80, 0, q, f.Item, 2);
            }
        }

        void News(Person p)
        {
            foreach (var f in p.Facts.Values.ToList())
            {
                Person q = null; string about = null;
                if (f.Kind == "late" && f.Promise.Open && f.Promise.To != p) { q = f.Promise.To; about = "a late delivery"; }
                if (f.Kind == "needs" && Now - f.SeenAt < Day && f.About != p)
                    foreach (var o in People) if (o != f.About && o != p && Believed(p, o, f.Item) > 0) { q = f.About; about = "who has " + f.Item; break; }
                if (q == null || p.Told.Contains(q.Id + f.Key)) continue;
                int u = (p.Toward(q).Warmth + p.Social) * 3 / 2 - 40;
                Add(p, "news", "tell " + q.First + " about " + about, "tell", Whereabouts(p, q), 15, u, 85, 0, q, f.Key).Fact = f;
            }
        }
    }
}
