using System;
using System.Collections.Generic;
using System.Linq;

namespace Aldermere.Town
{
    /// <summary>What is happening under the bridge, whether or not the player ever hears of it.</summary>
    public sealed class Rescue
    {
        public int Pawl, Sling, Raise; // minutes of work already done on the hoist: 12, 8 and 10 are needed
        public bool Safe, Lost, Flooded, Closed, Settled, TongueWhole = true, BySelf; public int CrewDue; public List<string> Crew = new List<string>(); public string Fair = "", Backed = ""; public int SafeAt;
        public HashSet<string> Filed = new HashSet<string>(); public bool OxenPromised, AnselHeard;
        public int Work => Pawl + Sling + Raise;
    }

    public sealed partial class LandSession
    {
        /// <summary>06:00 on 18 Reaping. Fixed when the world begins, never moved and never explained to somebody who has not found out.</summary>
        public const int Discharge = 8 * World.Day, AnselDecides = 2 * World.Day + 360, FairDay = 313 * World.Day + 360;
        public Rescue River => You.River;
        IEnumerable<int> RiverMoments() { yield return AnselDecides; yield return Discharge; if (River.CrewDue > 0) yield return River.CrewDue; yield return FairDay; }

        public sealed class Clue { public string Id, Fact, Where, Look, Text; public bool After; }
        static Clue C(string id, string fact, string where, string look, string text, bool after = false) => new Clue { Id = id, Fact = fact, Where = where, Look = look, Text = text, After = after };
        /// <summary>Several separate ways to learn each thing. Any one is enough.</summary>
        public static readonly List<Clue> Clues = new List<Clue>
        {
            C("letter", "", "pack", "Read the folded letter", "\"They gave me the wrong half again. Listen between the blows. This time I shall answer from below.\" An oily crease runs through the signature: three hatch marks and a loop."),
            C("gauge", "survey", "gauge", "Match your half token to the old gauge", "The broken edge fits the brass plate. Whoever carried the other half worked on this river."),
            C("porter", "survey", "porter", "Ask about a visiting surveyor", "\"A woman with a brass case? I carried it over myself. She paid properly. She went down the east steps and I did not see her come up.\""),
            C("sheet", "survey", "registry", "Read the river work sheet", "Survey of the pressure works, delivered to the ford. The client's name is shortened to A.V."),
            C("tapping", "", "vents", "Listen at the vents", "Between the hammer blows from the smithy there is a second sound. Slower. It stops when the machinery starts."),
            C("vent", "loft", "vents", "Tap back at each vent in turn", "The western vent answers with the changed rhythm. The others only echo. Somebody is in the western loft, above the rope gallery."),
            C("sling", "loft", "porter2", "Ask who saw the sling go up", "\"The last load went to the west bay. The dry one with the blue line on the wall. Nothing came down after.\""),
            C("plan", "loft", "registry", "Compare the final load sheet", "The last load is marked for the west cradle. The passenger mark is the same as on your token."),
            C("weight", "cutoff", "gallery", "Read the calibration plate", "Each notch is an hour. The weight creeps toward a blue mark: it lets go at first bell on 18 Reaping."),
            C("miller", "cutoff", "miller", "Ask about the old counterweight", "\"It drops by itself at first bell on the eighteenth, inspection or no inspection. Clear of the low galleries by then, or you do not come out.\""),
            C("notice", "cutoff", "guild", "Read the posted closure", "\"Clear low galleries before first bell, 18 Reaping.\""),
            C("spaces", "count", "loft", "Count the spaces between the taps", "She used to cover your eyes and make you wait through the quiet part. Counting the blows gives nonsense. Counting the gaps gives the two pins of this brake."),
            C("watchman", "count", "guard", "Ask what the night watch heard", "The guard taps it on the rail for you. The gaps, not the knocks. You know this exercise: it is hers."),
            C("marks", "count", "registry2", "Read the timekeeper's marks", "Short marks with one odd gap. Read as gaps, they are the setting of a two-pin brake."),
            C("case", "opened", "grate", "Open the waxed case in the grate", "The last line reads: \"Five strokes past the hour. The air is good. The sling would still take me.\"", true),
            C("drum", "drum", "smithy", "Try the recovered pawl on the spare drum", "You tap the exercise she taught you. The brake opens, without any magic. You knew how all along.", true),
            C("inquest", "window", "court", "Hear the inquest", "The crew's log is read out: thirty minutes alone, twenty-two with a second pair of hands. Starting at 05:29 on the eighteenth would have been in time. 05:30 would not.", true),
        };
        public bool Open(Clue c) => !You.Facts.Contains("clue:" + c.Id) && (c.After ? River.Lost && Town.Now > Discharge + 600 : c.Id == "letter" || !River.Safe && !River.Lost) && (c.Id != "vent" || Knows("clue:tapping")) && (c.Id != "sling" && c.Id != "plan" || Knows("survey")) && (c.Id != "spaces" && c.Id != "watchman" && c.Id != "marks" || Knows("loft"));
        public string Examine(Clue c)
        {
            Learn("clue:" + c.Id); if (c.Fact != "") Learn(c.Fact); Write("People", c.Text, c.Look); if (c.Id == "letter") You.Pinned = "";
            if (Knows("loft") && !Knows("tavia")) { Learn("tavia"); Write("Now", "Somebody is alive in the western loft under the bridge. It has to be Tavia.", "You worked it out"); }
            if (Knows("cutoff")) Write("Now", "The low galleries flood at 06:00 on 18 Reaping.", c.Look); if (Knows("count") && Knows("loft")) Write("Now", "You know the setting of the brake on the western hoist. Thirty minutes of work alone.", c.Look);
            if (Knows("opened") && Knows("drum") && Knows("window")) Write("Changes", "The spare drum turned on the count she taught me. The last tally was written while the loft was still dry.", "You put it together"); return c.Text;
        }
        /// <summary>One minute of work on the hoist by the player, who may have a second pair of hands. Null while it goes on, otherwise what happened.</summary>
        public string Hoist(bool helper)
        {
            var r = River; if (r.Lost) return "The western loft is under water."; if (r.Safe) return "The cradle is up and empty."; if (!Knows("count")) return "The brake has two movable pins, set to somebody's private count. Forcing it would drop the cradle.";
            AdvanceMicros(60000000); if (r.Lost) return "The weight lets go. Water takes the gallery."; if (r.Safe) return "The crew got here first."; if (r.Pawl < 12) { r.Pawl++; if (helper && r.Sling < 8) r.Sling++; return null; } if (r.Sling < 8) { r.Sling++; return null; } r.Raise++; if (r.Raise < 10) return null; r.BySelf = true; Saved("you"); return "The cradle clears the blue line. Tavia climbs out, blinking.";
        }
        public int HoistLeft(bool helper) => (helper ? Math.Max(12 - River.Pawl, 8 - River.Sling) : 12 - River.Pawl + 8 - River.Sling) + 10 - River.Raise;
        /// <summary>Gives the watch the place and the count. A real crew has to be free, walk there and do the same work.</summary>
        public string Dispatch_Crew()
        {
            var r = River; if (r.Lost || r.Safe) return "That is over."; if (r.CrewDue > 0) return "The crew has left already."; if (!Knows("loft")) return "\"Something under the bridge? I'll write it down. Which gallery? Come back when you know.\""; if (!Knows("count")) return "\"We can find the loft. But force that brake and the cradle drops. Somebody has to know the setting.\"";
            var region = Town.EstateRegion; var crew = region.Areas[City].Where(c => c.Job == "guard" && region.Available(c) && c.Health > 60).OrderByDescending(c => c.Health).ThenBy(c => c.Id, StringComparer.Ordinal).Take(2).ToList(); if (crew.Count < 2) return "\"I have nobody to send. The hoist takes one, if that one is you.\"";
            r.Crew = crew.Select(c => c.Id).ToList(); r.CrewDue = Town.Now + 45 + 22; Write("People", crew[0].Name + " and " + crew[1].Name + " set out for the western loft with your count.", "The watch house"); return "\"" + crew[0].Name + " and " + crew[1].Name + ". West loft, gaps not knocks. They leave now.\"" + (r.CrewDue >= Discharge ? " You both look at the clock. It is too late for that." : "");
        }
        void Saved(string by)
        {
            River.Safe = true; River.SafeAt = Town.Now; Learn("tavia"); string who = by == "you" ? "A traveller" : by; Did(who + " got a surveyor out from under the bridge alive.", by == "you" ? "The bridge watch pulled a surveyor out of the works." : null, City); You.Book.RemoveAll(e => e.Tab == "Now" && (e.Text.Contains("Tavia") || e.Text.Contains("gallery") || e.Text.Contains("galleries") || e.Text.Contains("hoist"))); Write("Now", "Tavia is resting at the clinic on Remedy Row.", by == "you" ? "You brought her there" : by);
        }
        void RiverTick()
        {
            var r = River; int now = Town.Now; var region = Town.EstateRegion;
            if (now >= AnselDecides && !r.AnselHeard)
            {
                r.AnselHeard = true; r.Closed = r.Filed.Contains("rubbing"); if (r.Closed) { foreach (var c in region.Areas[City].Where(c => c.Job == "porter" && c.Coins > 1).Take(24)) c.Coins--; region.Publish("The manor closed the upper work deck. Porters lose two shifts."); } else region.Publish("The manor reopened the upper work deck."); Post(r.Closed ? "The upper work deck is closed by order of the manor." : "The upper work deck is open again.");
            }
            if (now >= Discharge && !r.Lost && !r.Flooded)
            {
                // At equal times the water comes first.
                r.Flooded = true; if (!r.Safe) { r.Lost = true; r.CrewDue = 0; } Post("Water stands in the east steps under the bridge."); region.Publish("The old works under the bridge let go at first bell. The east steps are under water.");
                if (You.Facts.Contains("cutoff")) Write("Changes", "First bell on the eighteenth. The low galleries are flooded.", "You knew it was coming"); You.Book.RemoveAll(e => e.Tab == "Now" && (e.Text.Contains("western") || e.Text.Contains("galleries")));
            }
            if (r.CrewDue > 0 && now >= r.CrewDue && !r.Safe && !r.Lost) { r.CrewDue = 0; Saved(string.Join(" and ", r.Crew.Select(id => region.Residents[id].Name))); }
            if (r.Lost && now >= Discharge + 2 * World.Day && !r.Settled) { r.Settled = true; region.Publish("A visiting surveyor from Bellcourt is reported missing."); }
            if (now >= FairDay && r.Fair == "") Vote();
        }

        // ---------- the river dispute ----------
        /// <summary>Independent things that bear on who may use the water. Two that agree support the shared repair.</summary>
        public static readonly Dictionary<string, string> Evidence = new Dictionary<string, string>
        {
            { "rubbing", "a rubbing of the original chisel cut" }, { "counterbook", "Ysabet's public counterbook" }, { "cart log", "Oren's cart log" }, { "ducal seal", "the ducal seal in Ironhold" }, { "gauge", "the independent gauge at Reedwater" }, { "pin", "Enna Pike's pin gauge" }, { "testimony", "Tavia's own testimony" }, { "tally", "Tavia's last tally" },
        };
        public string Gather(string what)
        {
            if (!Learn("evidence:" + what)) return "You have that already."; if (what == "cart log") { River.OxenPromised = true; } Write("People", "You have " + Evidence[what] + ".", "The river dispute"); return "You now have " + Evidence[what] + ". The court hall files evidence.";
        }
        public string File_()
        {
            if (Knows("clue:case")) Learn("evidence:tally"); int n = 0; foreach (var e in Evidence.Keys) if (Knows("evidence:" + e) && River.Filed.Add(e)) n++; if (n == 0) return River.Filed.Count == 0 ? "You have no evidence about the river to file." : River.Filed.Count + " pieces are on record."; Write("Changes", "The court holds " + River.Filed.Count + (River.Filed.Count == 1 ? " piece" : " pieces") + " of evidence about the river works.", "Court hall"); return n + (n == 1 ? " piece" : " pieces") + " filed. " + (River.Filed.Count >= 2 ? "Two sources that agree can carry a motion at the Bridge Fair, 18 Hay." : "One source suggests. Two would settle it.");
        }
        public string Back(string side) { if (River.Fair != "") return "The fair has voted."; if (side == "repair" && River.Filed.Count < 2) return "Without two independent pieces of evidence nobody will pay for a repair."; River.Backed = side; Write("Now", "You will speak for the " + side + " at the Bridge Fair on 18 Hay.", "You decided"); return "Your name goes on the list for the Bridge Fair, for the " + side + "."; }
        void Vote()
        {
            var r = River; var region = Town.EstateRegion; int repair = r.Filed.Count * 18 + (r.Backed == "repair" ? 30 : 0) + (r.TongueWhole ? 10 : 0) + (r.Safe ? 10 : 0), seal = 34 + (r.Lost ? 12 : 0) + (r.Backed == "seal" ? 30 : 0), charter = 40 + (r.OxenPromised ? 12 : 0) + (r.Backed == "charter" ? 30 : 0);
            r.Fair = r.Filed.Count >= 2 && repair >= seal && repair >= charter ? "repair" : r.Backed == "" && region.Roll("fair", 418, 100) < 25 ? "none" : seal >= charter ? "seal" : "charter"; var city = region.Areas[City].Where(c => c.Death == 0 && c.Age >= 18).ToList();
            if (r.Fair == "repair") { int cost = r.TongueWhole ? 60 : 180, got = 0; foreach (var c in city.OrderByDescending(c => c.Coins)) { if (got >= cost) break; if (c.Coins > 10) { c.Coins -= 2; got += 2; } } region.Treasury += got; }
            else if (r.Fair == "charter") foreach (var c in city.Where(c => (c.Job == "trader" || c.Job == "porter") && c.Coins > 2)) { c.Coins--; region.Treasury++; } if (r.Fair == "none" || r.Fair == "seal" && !r.TongueWhole) foreach (var b in You.Beasts.Values) if (b.Kind == "M005" || r.Fair == "none" && b.Kind == "M006") b.Asleep = false;
            string text = r.Fair == "repair" ? "The Bridge Fair voted to repair the river works together." : r.Fair == "seal" ? "The Bridge Fair voted to seal the river works. An upstream district loses its water." : r.Fair == "charter" ? "The Bridge Fair gave the river to a private charter. Tolls go up." : "The Bridge Fair could not agree. The river works stay as they are."; Post(text); region.Publish(text); Write("Changes", text, "Everybody heard it");
        }
    }
}
