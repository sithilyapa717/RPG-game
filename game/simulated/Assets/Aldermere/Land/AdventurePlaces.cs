using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    // Everything you can do at a place or with a person. Each choice only shows when it is really possible.
    public sealed partial class Adventure
    {
        Transform spot0; public sealed class Choice { public string Text; public Action Act; public Choice(string text, Action act) { Text = text; Act = act; } }
        string Area => LivingTown.Current != null ? LivingTown.Current.Area : LandSession.City;
        void Spend(int seconds) { Session.AdvanceSeconds(seconds); Time_.Sync(); }
        void Nearby()
        {
            spot = null; inner = null; way = null; var f = Feet; if (Inside != null) { inner = Inside.Spots.Where(s => Flat(Inside.World(s) - f).magnitude < s.Reach).OrderBy(s => (Inside.World(s) - f).sqrMagnitude).FirstOrDefault(); if (inner != null) Prompt = "E   " + Name(inner.Id); return; }
            float best = float.MaxValue; foreach (var s in StorySpot.All) { if (s.id == "clinic" && !Session.River.Safe) continue; float d = (s.transform.position - f).magnitude; if (d < s.reach && d < best) { best = d; spot = s; } } if (spot != null) { Prompt = "E   " + spot.label; return; }
            wayCheck -= Time.unscaledDeltaTime; if (wayCheck <= 0) { wayCheck = .5f; ways = FindObjectsByType<SealedWay>(FindObjectsInactive.Exclude); } foreach (var w in ways) if (w != null && Flat(w.transform.position - f).magnitude < 5.5f) { way = w; Prompt = "E   Go in   (" + Lore.Ruins[w.id].Trace + ")"; Session.State(w.id).Heard = true; return; }
        }
        SealedWay[] ways = new SealedWay[0]; float wayCheck;
        /// <summary>True when E belongs to something here, so it is not used to talk.</summary>
        public bool Claims => spot != null || way != null || Inside != null;
        string Name(string id) => id == "out" ? "Go back up" : id == "lever" ? Inside.State.Open ? "The wheel has been turned" : "Turn the wheel" : id == "prize" ? "Look at what lies here" : id == "gallery" ? "Look at the counterweight and its plate" : id == "hoist" ? "The western hoist" : id == "store" ? "Search the store" : "Open this drain";
        void Do()
        {
            if (inner != null) { Under(inner.Id); return; } if (way != null) { string id = way.id; if (id == "D001") { if (!Session.River.Flooded) Enter(id, "back"); else Enter(id, "lever"); } else Enter(id); return; } if (spot != null) At(spot);
        }
        void Under(string id)
        {
            var d = Inside.Ruin; switch (id)
            {
                case "out": Leave(); break;
                case "lever": if (Inside.State.Open) break; if (d.Id == "D001" && !Session.Knows("clue:weight") && !warned) { warned = true; Say("There is a gauge beside the wheel. You have not read what it measures. Press E again to turn it anyway."); break; } Inside.Open(); Session.Practise("Wheel Arrest", d.Id); Say("The wheel gives. A gate grinds open."); break;
                case "gallery": Tell("The counterweight", "It hangs in its shaft and creeps, a finger's width at a time.", Clues("gallery")); break;
                case "drainL": case "drainR": drains[id == "drainL" ? 0 : 1] = Time.time + 30; bool both = drains[0] > Time.time && drains[1] > Time.time; if (both) latched = Mathf.Min(drains[0], drains[1]) - Time.time; Say(both ? "Both drains roar. The Sexton's shell swings open." : "The lever latches. It will hold for half a minute. There is a second one."); break;
                case "store": if (Session.Search(d.Id, "store")) { You.Take("Dressing", 2); You.Take("Toll robbers' ledger"); Tell("The robbers' store", "Two clean dressings, and a ledger of forged tolls with real names in it. The watch would like to see this."); } else Say("Only empty sacks are left."); break;
                case "hoist": Hoist(); break;
                case "prize": Prize(d); break;
            }
        }
        readonly float[] drains = new float[2]; bool warned;
        void Prize(Lore.Ruin d)
        {
            string what = d.FindKind == "book" ? "A book on " + d.Find + "." + (Lore.Crafts.TryGetValue(d.Find, out var c) ? " " + c : Lore.Magic(d.Find) != null ? " " + Lore.Magic(d.Find).Effect : "") : d.FindKind == "legendary" ? d.Find + ". People tell stories about this." : d.FindKind == "artifact" ? "The " + d.Find + "." : "You find: " + d.Find + "."; Tell(d.Name, d.History + "\n\n" + what, new List<Choice> { new Choice(d.FindKind == "book" ? "Copy what matters and leave the book for others" : "Take a rubbing and leave it where it lies", () => Say(Session.Find(d.Id, true))), new Choice("Take it with you", () => { Say(Session.Find(d.Id, false)); Inside.Emptied(); }) });
        }
        void Hoist()
        {
            var r = Session.River; if (r.Safe || r.Lost) { Tell("The western loft", r.Safe ? "The cradle hangs empty above the blue line." : "Water stands above the blue line. The sling is still fitted."); return; } var list = Clues("loft"); if (Session.Knows("count")) list.Insert(0, new Choice("Work the hoist: " + Session.HoistLeft(helper) + " minutes" + (helper ? " with help" : " alone") + (Session.Knows("cutoff") ? ", " + Left() + " until the water" : ""), () => { work = .25f; Working = "Working the hoist"; }));
            Tell("The western loft", "A cradle hangs below a faded blue line. Somebody is down there in the dry pocket, behind a jammed brace. \"Is that you?\" says Tavia. \"Count it the way I taught you. Do not force the brake.\"", list, "Tavia");
        }
        string Left() { int m = LandSession.Discharge - Session.Town.Now; return m <= 0 ? "no time" : m >= 1440 ? m / 1440 + " days" : m / 60 + " h " + m % 60 + " min"; }
        void Hoisting(float dt)
        {
            work -= dt; if (work > 0) return; string end = Session.Hoist(helper); Time_.Sync(); if (end == null) { work = .25f; Working = "Working the hoist: " + Session.HoistLeft(helper) + " minutes left   (move to stop)"; Hero.rig.Swing(.2f, false); return; } Working = ""; work = 0; Tell(Session.River.Safe ? "She is out" : "The water", end + (Session.River.BySelf ? "\n\n\"You counted the spaces,\" she says. \"I knew somebody would. Give me your arm. I have things to say to the manor.\"" : ""));
            if (Session.River.Lost) { Hurt(30, "The water throws you against the stairs.", 2); if (You.Down == 0) Leave(); } else if (Session.River.BySelf) { var folk = Instantiate(EstateArt.Get.folk[4], Inside.transform); folk.name = "Tavia"; folk.transform.position = Inside.Centre(Inside.Plan.Named("loft")) + new Vector3(.9f, 0, 1.6f); folk.transform.rotation = Quaternion.LookRotation(Flat(Feet - folk.transform.position)); folk.GetComponent<PersonRig>().Take(Hold.Nothing); Session.Teach("Sounding", "Tavia"); Session.Gather("testimony"); }
        }

        // ---------- talking ----------
        public void Tell(string title, string text, List<Choice> more = null, string face = "") => Hud.Tell(title, text, more);
        List<Choice> Clues(params string[] where) { var list = new List<Choice>(); foreach (var c in LandSession.Clues) if (where.Contains(c.Where) && Session.Open(c)) { var q = c; list.Add(new Choice(q.Look, () => { Spend(60); Tell(q.Look, Session.Examine(q), Clues(where)); })); } return list; }
        public void Letter() { var c = LandSession.Clues[0]; Tell("The folded letter", Session.Open(c) ? Session.Examine(c) : c.Text); }
        void Answer(string title, Func<string> act) { string s = act(); Tell(title, s); }

        void At(StorySpot s)
        {
            var list = new List<Choice>(); var r = Session.River; string text = s.label; void Get(string what, string words) { if (!Session.Knows("evidence:" + what)) list.Add(new Choice(words, () => Answer(s.label, () => { Spend(180); return Session.Gather(what); }))); }
            switch (s.id)
            {
                case "board": Board(); return; case "yard": text = "A padded post on a spindle. It swings back."; if (Session.CanTry() == null) list.Add(new Choice("Take the test for grade " + Lore.Grades[You.Rank + 1], () => StartTrial(s))); else list.Add(new Choice("Practise on the post", () => { trialOnly = true; StartTrial(s); })); list.Add(new Choice(You.Has("Borrowed wand") > 0 ? "Hand back the borrowed wand" : "Borrow a plain wand and take a first lesson (deposit 12 copper)", () => Answer("Guild yard", Session.BorrowWand))); if (Session.CanTry() != null) text += "\n" + Session.CanTry(); break;
                case "steps": text = r.Flooded ? "The east steps end in still water. If there is another way down, it is higher up." : "Worn steps lead under the bridge. The air smells of iron and wet rope."; if (!r.Flooded) list.Add(new Choice("Go down", () => Enter("D001"))); break;
                case "gauge": text = "An old brass gauge, bolted to the rail beside the path. Two marks do not agree."; list.AddRange(Clues("gauge")); Get("rubbing", "Take a rubbing of the original chisel cut"); break; case "vents": text = "Three iron grates in the bank. Warm air comes up."; list.AddRange(Clues("vents")); break; case "registry": text = "Work sheets hang on nails. Public ones may be read by anybody."; list.AddRange(Clues("registry", "registry2")); break; case "mill": text = "\"Mind the wheel,\" says the miller on shift."; list.AddRange(Clues("miller")); break;
                case "watch": text = "The sergeant looks up from the shift book."; list.AddRange(Clues("guard")); if (!r.Safe && !r.Lost) list.Add(new Choice(Session.Knows("loft") ? "Report the trapped surveyor and ask for a crew" : "\"I heard something below the bridge\"", () => Answer("Watch house", Session.Dispatch_Crew))); if (You.Has("Toll robbers' ledger") > 0) list.Add(new Choice("Hand over the robbers' ledger", () => Answer("Watch house", Session.Ledger))); break;
                case "court": text = "Benches, a table and a very patient clerk. The Bridge Fair votes on the river on 18 Hay." + (r.Fair != "" ? "\nThe fair has voted: " + r.Fair + "." : ""); list.AddRange(Clues("court")); if (r.Fair == "") { list.Add(new Choice("File what you know about the river works", () => Answer("Court hall", Session.File_))); foreach (var side in new[] { "repair", "seal", "charter" }) { string q = side; list.Add(new Choice("Speak for the " + side + " at the fair", () => Answer("Court hall", () => Session.Back(q)))); } } break;
                case "bench": text = "Wand blanks, collars and a spare drum. Runa's people sell from the bench while the shop is open."; list.AddRange(Clues("smithy")); Get("pin", "Compare the old pin gauge on the wall"); list.AddRange(Shop("smith")); break; case "grate": text = r.Flooded ? "The lower grate has caught a season's branches." : "The lower grate is dry and empty."; list.AddRange(Clues("grate")); break;
                case "clinic": text = r.BySelf ? "\"Still counting?\" says Tavia. \"The two marks on that gauge were never the same. Tell the court I said so.\"" : "\"A crew got me out,\" says Tavia. \"They knew my count. Only one person could have told them.\""; Get("testimony", "Ask her to put it in writing"); if (!You.Can("Sounding")) list.Add(new Choice("Ask her to teach you Sounding", () => { Session.Teach("Sounding", "Tavia"); Tell("Tavia", "\"Tap, then listen. The gap tells you more than the blow.\""); })); break;
                case "ansel": text = "Lord Ansel Vey keeps you standing. \"The survey is my business.\"" + (r.AnselHeard ? r.Closed ? " The upper deck is closed." : " The upper deck stays open." : " On the twelfth, at noon, he decides whether the upper deck opens again."); if (Session.Knows("evidence:rubbing") && !r.AnselHeard && !r.Filed.Contains("rubbing")) list.Add(new Choice("Show him the rubbing", () => { r.Filed.Add("rubbing"); Session.Examine(LandSession.Clues.Find(c => c.Id == "sheet")); Tell("Lord Ansel", "He looks at it for a long time. \"Then my clerk copied the wrong board. The deck closes. Take the survey docket.\""); })); break;
                case "ysabet": text = "Ysabet Vey counts relief stores in front of two tenants. \"My father's clerk made a mistake. I would like it to be only a mistake.\""; Get("counterbook", "Ask her to open the public counterbook"); if (Session.Knows("loft") && !helper && !r.Safe && !r.Lost) list.Add(new Choice("Ask for a second pair of hands at the hoist", () => { helper = true; Tell("Ysabet Vey", "\"I know somebody who does not mind the dark. They will meet you at the loft.\""); })); break;
                case "oren": text = "Oren Vey owns the ox teams. \"Everything that crosses, crosses on my wagons.\""; Get("cart log", "Take his cart log, and promise him priority at the next crossing"); break; case "seal": text = "The ducal seal and the order it closed."; Get("ducal seal", "Copy the seal and its date"); break; case "reedgauge": text = "A gauge nobody from the manor ever touched."; Get("gauge", "Note down the water mark"); break;
            }
            Tell(s.label, text, list);
        }
        List<Choice> Shop(string trade) { var list = new List<Choice>(); foreach (var g in Session.Sold(trade)) { if (g.Name.StartsWith("Recharge") && You.Has("Empty ringstone") == 0) continue; var q = g; int left = You.Shelves[g.Name]; list.Add(new Choice(g.Name + "   " + g.Price + " copper   " + (left > 0 ? left + " left" : "sold out") + "   " + g.About, () => Answer("Shop", () => Session.Buy(q.Name, Area)))); } return list; }

        /// <summary>What you can say to anybody you meet. They answer from what they know.</summary>
        public void Talk(LivingTown.Figure f)
        {
            if (f == null || f.Hidden) return; var town = LivingTown.Current; town.Choose(f); town.Talk(f); string first = town.Message; if (f.Child != null || f.Citizen != null && f.Citizen.Age < 12) { Tell(f.Name, first, new List<Choice> { new Choice("Give a meal", () => town.Give(f)) }); return; } if (f.Person != null && (f.Person.Asleep || f.Person.Travelling)) return;
            string id = f.Id, name = f.Name, job = f.Citizen != null ? f.Citizen.Job : f.Person.Skill("smith") > 0 ? "smith" : f.Person.Skill("cook") > 0 ? "cook" : f.Person.Skill("trade") > 0 ? "trader" : f.Person.Skill("weave") > 0 ? "weaver" : ""; var list = new List<Choice>(); int roll = Lore.Hash(id, 9, 100); Session.Town.Rapport.TryGetValue(id, out int trust);
            if (f.Citizen != null) list.Add(new Choice("Tell me about yourself", () => Answer(name, () => { Spend(15); return "\"" + town.Words(f) + "\""; })));
            list.Add(new Choice("What is the news?", () => { Spend(15); Tell(name, "\"" + Session.News(id, name, Area) + "\"", null); }));
            if (Area == LandSession.City && (job == "porter" && roll < 40)) list.AddRange(Clues("porter", "porter2")); if (You.Board.Any(p => p.Yours && !p.Closed && !p.Ready && p.Kind == "Carry" && p.Target == Area)) list.Add(new Choice("Hand over the sealed packet", () => Answer(name, () => Session.HandOver(Area))));
            if (Lore.Teaches.TryGetValue(job, out var craft) && !You.Can(craft)) list.Add(new Choice("Will you show me " + craft + "?   " + (trust >= 16 ? "(as a friend)" : "6 copper, an hour"), () => Answer(name, () => { if (trust < 16) { if (Session.Purse < 6) return "\"My time is worth six copper.\""; Session.PayFor(id, 6); } Spend(3600); Session.Teach(craft, name); return "\"Like this. No, slower.\" You have the first steps of " + craft + ". " + (Lore.Crafts.TryGetValue(craft, out var c) ? c : Lore.Magic(craft).Effect); })));
            foreach (var g in Shop(job)) list.Add(g); if (job == "trader") foreach (var item in You.Bag.Keys.Where(k => k.StartsWith("Salvage") || k.StartsWith("Book: ") || Lore.Ruins.Values.Any(d => d.Find == k)).Take(6).ToList()) { string q = item; list.Add(new Choice("Sell: " + q, () => Answer(name, () => Session.Sell(q, Area)))); }
            if (Lore.Ruins.Values.Any(d => Session.State(d.Id).Taken && !Session.State(d.Id).Settled && d.Area == Session.Catchment(Area) && You.Has(d.FindKind == "book" ? "Book: " + d.Find : d.Find) > 0)) list.Add(new Choice("Give back what was found near here", () => Answer(name, () => Session.Return(Area)))); if (job == "clerk") list.Add(new Choice("Put a false story about me right (2 copper)", () => Answer(name, () => Session.Correct(Area)))); if (Settles(f.At)) list.Add(new Choice("Guild board", Board)); list.Add(new Choice("Give a meal", () => town.Give(f)));
            Tell(name + (job != "" ? ", " + job : ""), first, list);
        }
        bool Settles(Vector3 at) { var town = LivingTown.Current; if (town.Plan == null) return false; var t = World.True(at); return town.Plan.Sites.Values.Any(s => (s.Role == "tavern" || s.Id == "guild" || !town.InCity && s.Role == "well") && LandSession.Apart(s.E + town.Plan.CentreE, s.N + town.Plan.CentreN, t.x, t.z) < 22); }

        // ---------- the board ----------
        public void Board()
        {
            var list = new List<Choice>(); if (You.Rank < 0) list.Add(new Choice("Sign the members' book", () => { string s = Session.Join(); Tell("Clerk Perin", s, new List<Choice> { new Choice("Look at the board", Board) }); })); list.AddRange(Clues("guild")); if (You.Board.Any(p => p.Yours && !p.Closed)) list.Add(new Choice("Settle finished work", () => Answer("Guild board", () => ((Func<string>)Session.Collect)())));
            foreach (var p in You.Board.Where(p => !p.Closed).OrderByDescending(p => p.Yours).ThenBy(p => p.Rank).ThenBy(p => p.Id)) { var q = p; string who = p.Yours ? "yours" : p.Taker != "" ? "taken by " + Session.Town.EstateRegion.Residents[p.Taker].Name : "open"; list.Add(new Choice(Lore.Grades[p.Rank] + "   " + p.Title + "   " + (p.Pay - p.Fee) + " copper   (" + who + ")", () => Notice(q))); }
            Tell("Guild board", (You.Rank < 0 ? "Paid work for members. Anybody may read." : "Grade " + Lore.Grades[You.Rank] + ", service " + You.Service + ". " + (Session.CanTry() ?? "You may take the test in the yard.")) + "", list);
        }
        void Notice(Posting p) { var list = new List<Choice>(); if (p.Yours) list.Add(new Choice("Give it up", () => Answer("Guild board", () => Session.GiveUp(p)))); else if (p.Taker == "") list.Add(new Choice("Sign for it", () => Answer("Guild board", () => Session.Accept(p)))); list.Add(new Choice("Back to the board", Board)); Tell(p.Title, p.Why + "\n\nPaid by " + Session.Client(p) + ". " + p.Pay + " copper in custody, " + p.Fee + " for the guild. Until " + Town.World.Stamp(p.Until) + ".", list); }

        // ---------- the yard ----------
        bool trialOnly; void StartTrial(StorySpot s) { spot0 = s.transform; hits = dodged = 0; trialBeat = 2.4f; trialHit = false; trial = 26; You.Stamina = You.MostStamina(Session.Town.Now); Say("Hit the post. When the ring shows, be somewhere else."); }
        void Trial(float dt)
        {
            if (spot0 == null) { trial = 0; return; } trial -= dt; trialBeat -= dt; bool show = trialBeat < .8f; if (ring == null) { var k = new Kit(); k.Glow = true; for (int i = 0; i < 24; i++) { Vector3 P(int n, float r) => new Vector3(Mathf.Sin(n * Mathf.PI / 12) * r, 0, Mathf.Cos(n * Mathf.PI / 12) * r); k.Quad(P(i, 2.7f), P(i, 3), P(i + 1, 3), P(i + 1, 2.7f), Kit.Red); } ring = new GameObject("Practice ring"); ring.AddComponent<MeshFilter>().sharedMesh = k.Bake("ring"); ring.AddComponent<MeshRenderer>().sharedMaterials = new[] { EstateArt.Get.paint, CreatureMaker.Glow() }; }
            ring.SetActive(show && trial > 0); var at = spot0.position; at.y = World.Footing(at) + .12f; ring.transform.position = at; Working = Mathf.CeilToInt(trial) + " s   hits " + hits + "   dodged " + dodged; if (trialBeat <= 0) { trialBeat = 2.4f; if (safe > 0 || Flat(Feet - spot0.position).magnitude > 3) dodged++; else { Hero.Shove(Flat(Feet - spot0.position).normalized * 4); You.Stamina = Mathf.Max(0, You.Stamina - 15); } }
            if (trial > 0) return; ring.SetActive(false); Working = ""; int score = Mathf.Min(50, hits * 3) + Mathf.Min(40, dodged * 4) + Mathf.RoundToInt(10 * You.Stamina / 80); Session.Practise("Staff work", "yard " + Session.Day); string end = trialOnly ? "You score " + score + " out of 100." : Session.Tested(score); trialOnly = false; Tell("Guild yard", end);
        }
    }
}
