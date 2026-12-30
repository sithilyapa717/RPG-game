using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Minds
{
    // The same trouble under different circumstances. Only the opening data changes, never a rule.
    static class Trials
    {
        public static Person Named(World w, string first) => w.People.First(p => p.First == first);
        public static void Set(World w, string first, string item, int n) => w.Open(Named(w, first).Id, item, n);
        public static void NoMetal(World w)
        {
            Set(w, "Runa", "rivet", 0); Set(w, "Runa", "scrap", 0); Set(w, "Antony", "iron", 0); Set(w, "Frida", "iron", 0);
            foreach (var o in w.Offers.Where(o => o.Item == "rivet")) o.Daily = o.Left = 0;
            foreach (var b in w.Calendar.Where(b => b.Item == "iron").ToList()) w.Calendar.Remove(b);
            Named(w, "Frida").Skills.Clear();
        }
        // The herder stops, travellers bring no food and the riverbank is bare.
        public static void Shortage(World w)
        {
            Named(w, "Afon").Skills.Clear(); foreach (var o in w.Offers.Where(o => o.Item == "provision")) o.Daily = o.Left = 0;
            w.Recipes.RemoveAll(r => r.Id == "forage");
        }
        public static void FallOut(World w, string a, string b)
        {
            foreach (var pair in new[] { new[] { a, b }, new[] { b, a } })
            { var x = Named(w, pair[0]).Toward(Named(w, pair[1])); x.Trust = 12; x.Warmth = 8; x.Why = "an old quarrel"; }
        }
        public static readonly KeyValuePair<string, Action<World>>[] Cases =
        {
            Case("Ordinary week", w => { }),
            Case("Forge has no rivets", w => Set(w, "Runa", "rivet", 0)),
            Case("No metal in town", NoMetal),
            Case("No metal, Cadel and Denna fell out", w => { NoMetal(w); FallOut(w, "Cadel", "Denna"); }),
            Case("No metal, fell out, Cadel is reckless", w => { NoMetal(w); FallOut(w, "Cadel", "Denna"); Named(w, "Cadel").Careful = 0; }),
            Case("No metal, no cloth, nobody armed", w => { NoMetal(w); Set(w, "Martin", "cloth", 0); Set(w, "Afon", "fleece", 0); Named(w, "Afon").Skills.Clear(); Named(w, "Denna").Skills.Clear(); w.Gears.RemoveAll(g => g.Owner.First == "Denna"); }),
            Case("Cadel has two copper", w => Set(w, "Cadel", World.Copper, 2)),
            Case("Nobody carries for a living", w => Named(w, "Cadel").Skills.Clear()),
            Case("Food shortage", Shortage),
            Case("Runa and Martin swap crafts", w =>
            {
                var a = Named(w, "Runa"); var b = Named(w, "Martin"); int n = a.Skills["smith"], m = b.Skills["weave"]; a.Skills.Clear(); b.Skills.Clear(); a.Skills["weave"] = m; b.Skills["smith"] = n;
                var t = a.Usual; a.Usual = b.Usual; b.Usual = t;
            }),
        };
        static KeyValuePair<string, Action<World>> Case(string name, Action<World> change) => new KeyValuePair<string, Action<World>>(name, change);

        // How each trip was made and how each rivet or shield problem was solved, in the order first tried.
        public static List<string> Ways(World w, params string[] verbs)
        {
            var done = w.Decisions.Where(d => d.Result == "done" || d.Result == "agreed" && d.Chosen.Verb != "escorthire").Where(d => verbs.Contains(d.Chosen.Verb));
            return done.GroupBy(d => d.Who.First + ": " + d.Chosen.Way).Select(g => g.Key + (g.Count() > 1 ? " x" + g.Count() : "")).ToList();
        }
        public static List<string> Rivets(World w) => w.Decisions.Where(d => d.Result == "done" && d.Chosen.Item == "rivet" && d.Chosen.Verb != "import" && d.Chosen.Verb != "inquire" && d.Who.Skill("smith") > 0)
            .GroupBy(d => d.Who.First + ": " + d.Chosen.Way).Select(g => g.Key + (g.Count() > 1 ? " x" + g.Count() : "")).ToList();
        public static void Compare()
        {
            foreach (var c in Cases)
            {
                var w = Program.Run(10, c.Value); Console.WriteLine("== " + c.Key);
                Console.WriteLine("   road     " + string.Join(", ", Ways(w, "haul", "borrow")));
                Console.WriteLine("   shield   " + string.Join(", ", Ways(w, "mendorder")));
                Console.WriteLine("   rivets   " + string.Join(", ", Rivets(w)));
                Console.WriteLine("   refusals " + string.Join(", ", w.Decisions.Where(d => d.Result.StartsWith("failed: ") && !d.Result.EndsWith("away") && (d.Chosen.Goal == "word" || d.Chosen.Goal == "gear")).GroupBy(d => d.Who.First + ", " + d.Chosen.Way + ": " + d.Result.Substring(8)).Select(g => g.Key + (g.Count() > 1 ? " x" + g.Count() : "")).Take(5)));
                Console.WriteLine("   result   " + string.Join(", ", w.Counts.Where(x => x.Key.StartsWith("promise") || x.Key.StartsWith("guests") || x.Key == "robbery").Select(x => x.Key + " " + x.Value)));
            }
        }
    }
}
