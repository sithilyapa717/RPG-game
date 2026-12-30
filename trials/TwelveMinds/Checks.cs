using System;
using System.IO;
using System.Linq;

namespace Aldermere.Minds
{
    // No test package needed. Pass the source folder so the rules themselves can be inspected.
    static class Checks
    {
        static int failed;
        static void Expect(bool ok, string what) { Console.WriteLine((ok ? "PASS  " : "FAIL  ") + what); if (!ok) failed++; }
        static string Story(World w) => string.Join("\n", w.Decisions.Select(d => d.Minute + d.Who.Id + d.Chosen.Way + d.Chosen.Score + d.Result)) + string.Join("\n", w.Log);
        static World Fresh(Action<World> change = null) => Program.Run(0, change);
        static void Until(World w, Func<bool> ready) { for (int i = 0; i < 960 && !ready(); i++) w.Advance(World.Tick); if (!ready()) throw new InvalidOperationException("The situation under test never arose"); }
        static int Best(World w, Person p, Func<Option, bool> which) => w.Weigh(p).Where(which).Select(o => o.Score).DefaultIfEmpty(int.MinValue).Max();

        public static void Verify(string source)
        {
            var normal = Program.Run(60);
            Expect(normal.People.Count == 12, "still exactly twelve people");

            string[] rules = { "Model.cs", "World.cs", "Mind.cs", "Social.cs" };
            string code = string.Join("\n", rules.Select(f => File.ReadAllText(Path.Combine(source, f))));
            Expect(!normal.People.Any(p => code.Contains(p.First) || code.Contains(p.Id)), "no rule mentions a resident by name or ID");

            foreach (int seed in new[] { 1459, 1, 2, 3, 4, 5 }) // coins and goods are audited every quarter hour inside the run
            {
                var w = seed == 1459 ? normal : Program.Run(60, null, seed); w.Counts.TryGetValue("guests turned away", out var away);
                Expect(w.People.All(p => p.HungryTicks < 40 && p.Meals >= 90), "seed " + seed + ": sixty days, everyone fed, nothing lost or invented (guests turned away " + away + ")");
            }

            var whole = Story(Program.Run(12)); var steps = Fresh();
            for (int i = 0; steps.Now < 12 * World.Day; i++) steps.Advance(Math.Min(12 * World.Day - steps.Now, World.Tick * (1 + i % 7)));
            Expect(Story(steps) == whole, "skipping time in any size of step gives the identical story");

            // Same person, same minute. Only one thing differs.
            Func<int, World> starving = full => { var w = Program.Run(1); w.Advance(120); Trials.Named(w, "Cadel").Full = full; return w; };
            var hungry = starving(5); var fed = starving(150); // 11 Reaping, 08:00, with a delivery owed
            Expect(hungry.Weigh(Trials.Named(hungry, "Cadel"))[0].Goal == "hunger" && fed.Weigh(Trials.Named(fed, "Cadel"))[0].Goal != "hunger", "hunger outranks work only when it is serious");

            Func<int, int, World> road = (warmth, careful) =>
            {
                var w = Program.Run(1, x => { Trials.NoMetal(x); Trials.Set(x, "Martin", "cloth", 0); });
                Until(w, () => w.Promises.Any(p => p.Open && p.Kind == "haul" && p.By.First == "Cadel" && p.Place != "road") && w.Clock > 420 && w.Clock < 840);
                var c = Trials.Named(w, "Cadel"); var d = Trials.Named(w, "Denna"); c.Careful = careful; c.Toward(d).Warmth = c.Toward(d).Trust = warmth; c.Refused.Clear(); return w;
            };
            Func<World, string, int> odds = (w, verb) => Best(w, Trials.Named(w, "Cadel"), o => o.Goal == "word" && o.Verb == verb && o.With == null == (verb == "haul") && o.Gear == null == (verb == "haul"));
            var friends = road(80, 55); var enemies = road(5, 55); var bold = road(80, 0); var timid = road(80, 100);
            Console.WriteLine("      borrow score " + odds(friends, "borrow") + " with a friend, " + odds(enemies, "borrow") + " after a quarrel; travel alone " + odds(bold, "haul") + " if bold, " + odds(timid, "haul") + " if timid");
            Expect(odds(friends, "borrow") > odds(enemies, "borrow") + 40, "a relationship changes what somebody is willing to try");
            Expect(odds(bold, "haul") > odds(timid, "haul") + 100, "temperament changes the same choice");

            var cases = Trials.Cases.Select(c => Program.Run(10, c.Value)).ToList();
            var road10 = cases.SelectMany(w => w.Decisions).Where(d => d.Chosen.Verb == "haul" && d.Result == "done").Select(d => d.Chosen.Way.Split('(')[0].Trim()).Distinct().ToList();
            Expect(road10.Count >= 4, "one delivery problem, " + road10.Count + " kinds of answer: " + string.Join(", ", road10));
            var rivet = cases.SelectMany(w => w.Decisions).Where(d => d.Chosen.Item == "rivet" && d.Result == "done" && d.Chosen.Verb != "inquire" && d.Who.Skill("smith") > 0).Select(d => d.Chosen.Verb + (d.Chosen.Recipe == null ? "" : " " + d.Chosen.Recipe.Id)).Distinct().ToList();
            Expect(rivet.Count >= 3, "missing rivets, " + rivet.Count + " kinds of answer: " + string.Join(", ", rivet));
            Expect(!cases[3].Decisions.Any(d => d.Chosen.Verb == "borrow" && d.Who.First == "Cadel" && d.Result == "done"), "a quarrel closes the borrowing route");
            Expect(cases[9].Promises.Any(p => p.Kind == "mend" && p.WorkDone && p.By.First == "Martin" && p.Recipe.Mends == 2) && cases[9].Promises.Any(p => p.Kind == "mend" && p.WorkDone && p.By.First == "Runa" && p.Recipe.Mends == 1), "swapping two crafts in the data swaps who does the work");
            Expect(!cases.Concat(new[] { normal }).Any(w => w.Promises.Any(a => a.Kind == "goods" && w.Promises.Any(b => b.Kind == "goods" && a.By == b.To && a.To == b.By && a.Item == b.Item && a.Made <= b.Made && b.Made < a.Due))), "nobody orders the same goods from each other in a circle");

            var all = cases.Concat(new[] { normal }).SelectMany(w => w.People).SelectMany(p => p.Facts.Values.Select(f => new { p, f })).ToList();
            Expect(all.All(x => x.f.HeardFrom == null ? x.f.Hops <= 1 : x.f.HeardFrom != x.p), "every belief was seen first hand or came from a named person");
            // A host who has not heard about a stranded cart relaxes. One who has heard acts.
            var inn = Program.Run(3, x => { Trials.Named(x, "Cadel").Skills.Clear(); Trials.Named(x, "Denna").Skills.Clear(); Trials.Set(x, "Cadel", "meal", 3); });
            inn.Advance(120); var host = Trials.Named(inn, "Jarl"); var cart = inn.Promises.Last(p => p.Kind == "haul" && p.To == host && p.Parent == null);
            var supper = inn.Promises.Last(p => p.Kind == "supper"); supper.Qty = inn.Has(host, "meal") + 4;
            host.Facts.Remove("late:" + cart.Id); int calm = Best(inn, host, o => o.Goal == "word");
            host.Facts["late:" + cart.Id] = new Fact { Key = "late:" + cart.Id, Kind = "late", Promise = cart, About = cart.By, SeenAt = inn.Now }; int warned = Best(inn, host, o => o.Goal == "word");
            Console.WriteLine("      host's urge to find other food " + calm + " before the news, " + warned + " after"); Expect(cart.Open && warned > calm + 40, "news changes a plan");

            var lean = Program.Run(21, Trials.Shortage); int strain = lean.People.Sum(p => p.HungryTicks); lean.Counts.TryGetValue("guests turned away", out var turned);
            Console.WriteLine("      shortage: " + strain + " starving quarter hours, " + turned + " guests turned away, " + string.Join(", ", lean.Counts.Where(c => c.Key.StartsWith("promise") || c.Key.StartsWith("favour") || c.Key.StartsWith("setback: no") || c.Key.StartsWith("setback: ref")).Select(c => c.Key + " " + c.Value)));
            Expect(strain + turned > 0, "a real food shortage hurts, so survival is not guaranteed");

            double choices = normal.Decisions.Where(d => d.Minute % World.Day < 780).Average(d => d.Rejected.Count);
            Expect(choices > 1.5, "average waking decision beat " + choices.ToString("F1") + " recorded alternatives");
            Console.WriteLine(failed == 0 ? "ALL PASSED" : failed + " FAILED"); if (failed > 0) Environment.Exit(1);
        }
    }
}
