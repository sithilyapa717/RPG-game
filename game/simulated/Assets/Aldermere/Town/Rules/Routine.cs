using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    public enum Act { Rest, Idle, Hammer, Weave, Serve, Carry, Sweep, Guard, Sit, Talk, Play, Study, Shop, Water, Search }

    // Where the wider town's residents are at every minute. The estate rules decide each person's work, hunger, health, schooling and arrests once a day.
    // This only turns those facts into a day on foot. It never changes them, and the twelve detailed residents do not use it.
    public sealed class Routine
    {
        public sealed class Stop { public TownPlan.Spot Spot; public float From, To; public Act Act; public string Doing; public List<float[]> Way; public float Length; public bool Load; }
        public sealed class Day { public int Number; public List<Stop> Stops; public string Mood; }
        public struct Sight { public float E, N, FaceE, FaceN; public bool Moving, Indoors, Load; public Act Act; public string Doing; public TownPlan.Site Site; }
        const float Pace = World.MetresPerMinute;

        public readonly TownPlan Plan;
        readonly Region region;
        readonly Dictionary<string, TownPlan.Site> homes = new Dictionary<string, TownPlan.Site>();
        readonly Dictionary<string, Day> days = new Dictionary<string, Day>();
        readonly Dictionary<string, List<TownPlan.Site>> roles = new Dictionary<string, List<TownPlan.Site>>();
        public readonly List<Citizen> People = new List<Citizen>();

        public Routine(TownPlan plan, Region region)
        {
            Plan = plan; this.region = region;
            foreach (var g in plan.Sites.Values.GroupBy(s => s.Role)) roles[g.Key] = g.OrderBy(s => s.Id, StringComparer.Ordinal).ToList();
            var free = roles["home"].Where(s => !s.Id.StartsWith("home:", StringComparison.Ordinal)).ToList();
            var families = region.Areas["C01"].Select(c => c.Home).Distinct().OrderBy(h => h, StringComparer.Ordinal).ToList();
            foreach (var f in families) if (plan.Sites.TryGetValue("home:" + f, out var own)) homes[f] = own;
            // The central ward's own 250 households. The outer wards are simulated but have no streets yet.
            // A household keeps the same address in every saved game.
            int stride = 97; while (free.Count % stride == 0 || Common(stride, free.Count) != 1) stride++;
            foreach (var f in families) if (!homes.ContainsKey(f) && Number(f) <= Central) homes[f] = free[Number(f) * stride % free.Count];
            Refresh();
        }
        static int Common(int a, int b) { while (b != 0) { int t = a % b; a = b; b = t; } return a; }
        public const int Central = 250;
        static int Number(string household) => int.TryParse(household.Substring(household.IndexOf('-') + 1), out var n) ? n : int.MaxValue;
        public void Refresh() { People.Clear(); foreach (var c in region.Areas["C01"]) if (c.Death == 0 && c.School == null && homes.ContainsKey(c.Home)) People.Add(c); }
        public TownPlan.Site Home(Citizen c) => homes[c.Home];
        public int Households => homes.Count;

        static uint Hash(string s, int salt) { uint h = unchecked(2166136261u ^ (uint)(salt * 7919)); foreach (char c in s) h = unchecked((h ^ c) * 16777619u); h ^= h >> 15; h = unchecked(h * 2246822519u); return h ^ (h >> 13); }

        // Minutes are counted from 06:00, when the estate's own day begins.
        public Day For(Citizen c, int day)
        {
            if (days.TryGetValue(c.Id, out var d) && d.Number == day) return d;
            return days[c.Id] = Make(c, day);
        }

        Day Make(Citizen c, int day)
        {
            int salt = day * 64; int Roll(int k, int sides) => (int)(Hash(c.Id, salt + k) % (uint)sides);
            int Always(int k, int sides) => (int)(Hash(c.Id, -k) % (uint)sides); // the same every day
            var home = homes[c.Home]; var stops = new List<Stop>();
            var bed = Inside(home, c.Id); float now = 5 + Roll(1, 95);
            stops.Add(new Stop { Spot = bed, From = 0, To = now, Act = Act.Rest, Doing = "at home" });

            void Go(TownPlan.Spot to, float minutes, Act act, string doing, bool load = false)
            {
                var last = stops[stops.Count - 1]; var way = Plan.Route(last.Spot, to); float length = TownPlan.Length(way), arrive = last.To + length / Pace;
                stops.Add(new Stop { Spot = to, From = arrive, To = arrive + minutes, Act = act, Doing = doing, Way = way, Length = length, Load = load }); now = arrive + minutes;
            }
            TownPlan.Site Pick(string role, int k) { var list = roles[role]; return list[(int)(Hash(c.Id, k) % (uint)list.Count)]; }
            TownPlan.Site Near(string role, int choices, int k) => roles[role].OrderBy(s => TownPlan.Gap(s.E, s.N, home.E, home.N)).Take(choices).ElementAt(Roll(k, Math.Min(choices, roles[role].Count)));
            // Trading, meeting and drawing water happen outdoors where you can see them.
            TownPlan.Spot Front(TownPlan.Site s, int k) => s.At((Hash(c.Id, k) % 100 / 100f - 0.5f) * Math.Max(1.5f, s.Hx * 1.5f), s.Hz + 0.9f + Hash(c.Id, k + 1) % 100 / 70f);
            TownPlan.Spot Yard(TownPlan.Site s, int k) => s.At((Always(k, 2) == 0 ? 1 : -1) * (1.6f + Always(k + 1, 100) / 100f * Math.Max(0.3f, s.Hx - 2)), s.Hz + 1.3f);
            TownPlan.Spot Ring(TownPlan.Site s, int k, float reach) { double a = Hash(c.Id, k) % 628 / 100.0; float r = Math.Max(s.Hx, 1) * reach * (s.Hx < 2 ? 1 : 0.4f + Hash(c.Id, k + 5) % 100 / 160f); var p = s.At((float)Math.Sin(a) * r, (float)Math.Cos(a) * r); p.Turn = (float)(Math.Atan2(s.E - p.E, s.N - p.N) * 180 / Math.PI); return p; }
            void Leisure(int k)
            {
                switch (Roll(k, 6))
                {
                    case 0: Go(Ring(Near("green", 2, k + 1), salt + k, 0.75f), 25 + Roll(k + 2, 40), Act.Talk, "talking with neighbours"); break;
                    case 1: Go(Inside(Pick("tavern", salt + k), c.Id), 35 + Roll(k + 2, 60), Act.Sit, "at the inn"); break;
                    case 2: Go(Front(Near("stall", 6, k + 1), salt + k), 10 + Roll(k + 2, 20), Act.Shop, "buying food"); break;
                    case 3: Go(Ring(Near("well", 2, k + 1), salt + k, 1.5f), 8 + Roll(k + 2, 10), Act.Water, "drawing water"); break;
                    case 4: Go(Bench(Near("bench", 5, k + 1), c.Id), 25 + Roll(k + 2, 45), Act.Sit, "resting on a bench"); break;
                    default: Go(Front(Near("home", 6, k + 1), salt + k), 20 + Roll(k + 2, 35), Act.Talk, "visiting a neighbour"); break;
                }
            }

            bool hungry = c.Hunger > 0, ill = c.Health < 50; string mood = hungry ? "hungry" : ill ? "unwell" : c.GriefUntil > region.Days ? "grieving" : c.Debt > 0 ? "worried about debt" : "";
            if (c.Jail > region.Days) { stops.Clear(); stops.Add(new Stop { Spot = Inside(roles["court"][0], c.Id), From = 0, To = 1440, Act = Act.Sit, Doing = "held in the court cells" }); return new Day { Number = day, Stops = stops, Mood = "under arrest" }; }
            if (c.Age < 4) { stops[0].To = 1440; return new Day { Number = day, Stops = stops, Mood = mood }; }
            Errand();
            if (ill) { Go(Inside(Pick("clinic", 3), c.Id), 60 + Roll(3, 60), Act.Sit, "seeing the healer"); }
            else if (hungry)
            {
                Go(Front(Near("stall", 8, 5), salt + 4), 30 + Roll(5, 30), Act.Search, "looking for food");
                if (Roll(6, 2) == 0) Go(Front(roles["alms"][0], salt + 6), 45, Act.Search, "queueing for a free meal");
            }
            if (!ill)
            {
                if (c.Age < 10) for (int k = 10; now < 660; k += 4)
                    switch (Roll(k, 4))
                    {
                        case 0: Go(Ring(Near("green", 3, k + 2), salt + k, 0.9f), 35 + Roll(k + 1, 60), Act.Play, "playing on the green"); break;
                        case 1: Go(Inside(home, c.Id), 50 + Roll(k + 1, 60), Act.Rest, "at home"); break;
                        default: Go(Front(Roll(k + 3, 2) == 0 ? home : Near("home", 5, k + 2), salt + k), 30 + Roll(k + 1, 50), Act.Play, "playing in the street"); break;
                    }
                else if (c.Age < 18)
                {
                    var teacher = c.Mentor != null && region.Residents.TryGetValue(c.Mentor, out var m) && m.Death == 0 ? m : null;
                    if (teacher != null && Always(7, 2) == 0) Work(teacher.Job, 330, "learning to be a " + teacher.Job);
                    else Go(Inside(roles["school"][0], c.Id), 210, Act.Study, "at the temple school");
                    for (int k = 30; now < 620; k += 4) if (Roll(k, 3) == 0) Go(Front(home, salt + k), 30 + Roll(k + 1, 30), Act.Sweep, "doing chores"); else Go(Ring(Near("green", 3, k), salt + k, 0.9f), 30 + Roll(k + 1, 50), Act.Play, "with friends");
                }
                else if (c.Age >= 70 || c.Job == "retired") for (int k = 50; now < 600; k += 4) Leisure(k);
                else { int end = 610 + Roll(8, 110); Work(c.Job, end, null); }
                if (c.Age >= 14 && now < 800) for (int k = 80; k < 80 + 4 * Roll(9, 3); k += 4) Leisure(k);
            }
            Go(Inside(home, c.Id), 0, Act.Rest, "at home"); stops[stops.Count - 1].To = Math.Max(1440, stops[stops.Count - 1].From + 1);
            return new Day { Number = day, Stops = stops, Mood = mood };

            // The step this person really took in the estate rules today, acted out on foot.
            void Errand()
            {
                if (c.Age < 18 || c.LastPlanDay != region.Days || c.Diary.Count == 0) return;
                string last = c.Diary[c.Diary.Count - 1]; bool Did(string step) => last.EndsWith("Completed " + step, StringComparison.Ordinal) || last.EndsWith("Failed " + step, StringComparison.Ordinal);
                if (Did("carry goods")) { Go(Front(Pick("store", 60), salt + 60), 10, Act.Idle, "fetching goods to carry"); Go(Front(Near("stall", 5, 61), salt + 61), 10, Act.Idle, "carrying goods for a day's pay", true); }
                else if (Did("withdraw savings")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "withdrawing savings");
                else if (Did("repay loan")) Go(Front(Pick("office", 62), salt + 62), 25, Act.Talk, "paying back a debt");
                else if (Did("buy food")) Go(Front(Near("stall", 7, 63), salt + 63), 15, Act.Shop, "buying food for the household");
                else if (Did("petition for relief")) Go(Front(roles["alms"][0], salt + 64), 40, Act.Talk, "asking for relief food");
                else if (Did("ask friend")) { var friend = c.Friend != null && region.Residents.TryGetValue(c.Friend, out var x) && homes.TryGetValue(x.Home, out var h) ? h : Near("home", 5, 65); Go(Front(friend, salt + 65), 25, Act.Talk, "asking a friend for food"); }
                else if (Did("seek forest food") && Plan.Nodes.TryGetValue("northwest", out var wild)) Go(new TownPlan.Spot { E = wild.E, N = wild.N }, 120, Act.Search, "searching the hills for food");
                else if (Did("feed household")) Go(Inside(home, c.Id), 30, Act.Rest, "feeding the family");
                else if (Did("learn from mentor") || Did("practice alone")) { string role = c.Job == "smith" || c.Job == "weaver" || c.Job == "cook" ? c.Job : null; if (role != null) Go(Inside(Pick(role, 21), c.Id), 60, role == "smith" ? Act.Hammer : role == "weaver" ? Act.Weave : Act.Serve, "practising a craft"); }
            }

            void Work(string job, float until, string learning)
            {
                for (int k = 100, turn = 0; now < until && turn < 40; k += 5, turn++)
                {
                    float left = Math.Max(10, until - now); string Say(string s) => learning ?? s;
                    if (turn > 0 && now > 330 && now < 400 && Roll(11, 2) == 0 && stops.All(s => s.Doing != "eating at midday")) { Go(Bench(Near("bench", 4, 12), c.Id), 25, Act.Sit, "eating at midday"); continue; }
                    switch (job)
                    {
                        // A yard has room for a few people. The others work inside the same building.
                        case "smith": if (Always(38, 5) < 3) Go(Inside(Pick("smith", 21), c.Id), Math.Min(left, 100 + Roll(k, 70)), Act.Hammer, Say("working metal")); else Go(Yard(Pick("smith", 21), 22), Math.Min(left, 80 + Roll(k, 70)), Act.Hammer, Say("working metal")); break;
                        case "weaver": if (Always(38, 5) < 3) Go(Inside(Pick("weaver", 23), c.Id), Math.Min(left, 100 + Roll(k, 90)), Act.Weave, Say("weaving cloth")); else Go(Yard(Pick("weaver", 23), 24), Math.Min(left, 80 + Roll(k, 90)), Act.Weave, Say("weaving cloth")); break;
                        case "cook":
                            if (Always(25, 3) == 0) Go(Inside(Pick("cook", 26), c.Id), Math.Min(left, 120), Act.Serve, Say("cooking"));
                            else { var s = Pick("stall", 27); Go(s.At(((Always(28, 3)) - 1) * 0.8f, -0.75f), Math.Min(left, 120 + Roll(k, 60)), Act.Serve, Say("selling food")); }
                            break;
                        case "trader": { var s = Pick("stall", 29); if (turn % 4 == 3) Go(Front(Pick("store", salt + k), salt + k), 12, Act.Talk, Say("collecting stock"), true); else Go(s.At((Always(28, 3) - 1) * 0.8f, -0.75f), Math.Min(left, 100 + Roll(k, 60)), Act.Serve, Say("selling at a stall")); break; }
                        case "porter": { bool out_ = turn % 2 == 0; var s = out_ ? Pick("store", salt + k) : Pick(Roll(k + 1, 2) == 0 ? "stall" : "store", salt + k + 2); Go(Front(s, salt + k), 6 + Roll(k + 2, 12), Act.Idle, Say(out_ ? "loading goods" : "delivering goods"), !out_); break; }
                        case "guard": { bool post = Always(31, 3) != 0; var s = post ? Pick("gate", 32) : roles["gate"][(turn + Always(33, 9)) % roles["gate"].Count]; Go(Yard(s, 34), Math.Min(left, post ? 150 : 18), Act.Guard, Say(post ? "on watch" : "on patrol")); break; }
                        case "domestic":
                            switch (turn % 4) { case 0: Go(Ring(Near("well", 2, k), salt + k, 1.5f), 8, Act.Water, Say("drawing water")); break; case 1: Go(Front(home, salt + k), 45 + Roll(k, 40), Act.Sweep, Say("sweeping the step")); break; case 2: Go(Front(Near("stall", 7, k), salt + k), 15, Act.Shop, Say("buying food")); break; default: Go(Inside(home, c.Id), Math.Min(left, 70 + Roll(k, 50)), Act.Rest, Say("keeping house")); break; }
                            break;
                        case "clerk": if (turn % 3 == 2) Go(Front(Pick("store", salt + k), salt + k), 15, Act.Study, Say("counting stock")); else Go(Inside(Pick("office", 35), c.Id), Math.Min(left, 110 + Roll(k, 40)), Act.Study, Say("keeping records")); break;
                        case "farmer": case "herder": Go(Ring(roles["pasture"][0], 36, 0.8f), Math.Min(left, 180), Act.Idle, Say("tending animals")); break;
                        default: Go(Front(Pick("store", 37), salt + k), Math.Min(left, 60 + Roll(k, 50)), Act.Carry, Say("doing day work")); break;
                    }
                }
            }
        }
        TownPlan.Spot Inside(TownPlan.Site s, string id) => s.At((Hash(id, 40) % 100 / 50f - 1) * (s.Hx - 1.2f), (Hash(id, 41) % 100 / 50f - 1) * 0.5f * (s.Hz - 1) + 0.4f, true);
        TownPlan.Spot Bench(TownPlan.Site s, string id) => s.At((Hash(id, 42) % 3 - 1f) * 0.62f, 0.05f);

        public Sight See(Citizen c, int day, float minute)
        {
            var d = For(c, day); var stops = d.Stops; int i = stops.Count - 1; while (i > 0 && stops[i].From - stops[i].Length / Pace > minute) i--;
            var s = stops[i]; var r = new Sight { E = s.Spot.E, N = s.Spot.N, Act = s.Act, Doing = s.Doing, Site = s.Spot.Site, Indoors = s.Spot.Indoors, FaceE = (float)Math.Sin(s.Spot.Turn * Math.PI / 180), FaceN = (float)Math.Cos(s.Spot.Turn * Math.PI / 180) };
            if (minute >= s.From || s.Way == null) return r;
            float metres = s.Length - (s.From - minute) * Pace; TownPlan.Sample(s.Way, metres, out r.E, out r.N, out r.FaceE, out r.FaceN);
            // Keep to the right of the street, but not at the door itself.
            float side = Math.Min(1, Math.Min(metres, s.Length - metres) / 5) * (0.5f + Hash(c.Id, 43) % 100 / 90f); r.E += r.FaceN * side; r.N -= r.FaceE * side;
            r.Moving = true; r.Indoors = false; r.Load = s.Load; r.Act = Act.Idle; r.Doing = s.Doing == "at home" ? "walking home" : "on the way: " + s.Doing; return r;
        }
    }
}
