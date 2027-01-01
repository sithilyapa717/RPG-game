using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using Aldermere.Town.Scene;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Aldermere.Land
{
    /// <summary>The clock, name labels, the reasons behind a person's choice, town news and the test buttons.</summary>
    [RequireComponent(typeof(UIDocument)), DefaultExecutionOrder(30)]
    public sealed class TownHud : MonoBehaviour
    {
        public LivingTown town; public Carriage carriage;
        /// <summary>True while the mouse is over a panel.</summary>
        public static bool Over { get; private set; }
        public static bool Shown { get; private set; }
        static readonly Color Ink = new Color(0.09f, 0.1f, 0.13f, 0.92f), Paper = new Color(0.95f, 0.92f, 0.85f), Soft = new Color(0.76f, 0.73f, 0.66f), Gold = new Color(1, 0.79f, 0.4f), Idle = new Color(0.24f, 0.25f, 0.3f), Lit = new Color(0.72f, 0.45f, 0.16f);
        static readonly float[] Rates = { 0, 1, 10, 60 };
        readonly List<Label> tags = new List<Label>(); readonly List<Button> speeds = new List<Button>();
        VisualElement veil; Label waking; float dark = 1; VisualElement root, layer, card, tests, news, foot, travel; readonly List<(string id, Button button)> visits = new List<(string, Button)>(); int tour; bool named; Label place, facts, clock, purse, who, doing, why, more, message, prompt, feed; int names; bool panels = true; float slow; LivingTown.Figure near;

        void OnEnable() => Shown = true;
        void OnDisable() { Shown = false; Over = false; }
        void Start()
        {
            root = GetComponent<UIDocument>().rootVisualElement; root.pickingMode = PickingMode.Ignore; root.style.flexGrow = 1; layer = new VisualElement { pickingMode = PickingMode.Ignore }; layer.StretchToParentSize(); root.Add(layer);
            var top = Box(12, float.NaN, 12, float.NaN); top.style.flexDirection = FlexDirection.Row; top.style.alignItems = Align.Center; clock = Text(top, 17, Paper); clock.style.unityFontStyleAndWeight = FontStyle.Bold; clock.style.marginRight = 12; string[] labels = { "Pause", "Normal", "10x", "60x" };
            for (int i = 0; i < labels.Length; i++) { float rate = Rates[i]; speeds.Add(Press(top, labels[i], () => Speed(rate))); } purse = Text(top, 13, Soft); purse.style.marginLeft = 8;

            card = Box(float.NaN, 12, 12, float.NaN); card.style.width = 330; who = Text(card, 17, Gold); who.style.unityFontStyleAndWeight = FontStyle.Bold; doing = Text(card, 14, Paper); why = Text(card, 13, Paper); more = Text(card, 13, Soft);
            var row = Row(card); Press(row, "Follow", Follow); Press(row, "Close", () => { town.Choose(null); if (town.view.hero != null) town.view.hero.Watching = null; });

            news = Box(float.NaN, 12, float.NaN, 12); news.style.width = 330; place = Text(news, 14, Gold); facts = Text(news, 12, Soft); feed = Text(news, 12, Paper);

            travel = Box(12, float.NaN, 62, float.NaN); travel.style.width = 262; Text(travel, 14, Gold).text = "Visit a place"; var list = Row(travel); list.style.flexWrap = Wrap.Wrap;
            foreach (var q in new[] { "C01", "T01", "T02", "V01", "V02", "V03", "V04", "V05", "V06", "V07", "V08", "V09", "V10", "V11", "V12" }) { string id = q; visits.Add((id, Press(list, id, () => town.Visit(id)))); }
            Press(list, "A hamlet", () => Any("hamlet")); Press(list, "A farm", () => Any("farm")); Press(list, "An outpost", () => Any("outpost")); var work = Row(travel); Press(work, "Show me a building site", town.Building);

            tests = Box(12, float.NaN, float.NaN, 12); tests.style.width = 440; Text(tests, 14, Gold).text = "Try something"; row = Row(tests); row.style.flexWrap = Wrap.Wrap;
            Press(row, "Watch Runa make an order", () => { town.NextWork("Runa"); Pick("Runa"); }); Press(row, "Lock the smithy, take the keys", town.Lock); Press(row, "Block the street", town.Road); Press(row, "Break the anvil", town.Anvil); Press(row, "Chosen person steals Runa's tool", town.Steal);
            Text(tests, 13, Gold).text = "Find one of the twelve"; row = Row(tests); row.style.flexWrap = Wrap.Wrap; foreach (var n in new[] { "Runa", "Isabel", "Tenn", "Cadel", "Bryn", "Afon", "Frida", "Antony", "Denna", "Jarl", "Emmet", "Martin" }) { string first = n; Press(row, n, () => { Pick(first); Follow(); }); }
            Text(tests, 12, Soft).text = "WASD walk   Shift run   Space jump   Right mouse look   Wheel zoom   F fly\nE talk   G give a meal   B buy a meal   R read records   M smithy   C carriage\nN names: twelve, all, none   Tab hide this   T +1 hour   F5 save   F9 load   O estate records\nLeft mouse strike   Q dodge   1-9 magic   Z calm   J journal   K pack";

            foot = new VisualElement { pickingMode = PickingMode.Ignore }; foot.style.position = Position.Absolute; foot.style.left = foot.style.right = 0; foot.style.bottom = 150; foot.style.alignItems = Align.Center; root.Add(foot); message = Pill(foot, 15, Paper); prompt = Pill(foot, 15, Gold);
            veil = new VisualElement { pickingMode = PickingMode.Ignore }; veil.StretchToParentSize(); veil.style.backgroundColor = new Color(.07f, .08f, .1f); veil.style.alignItems = Align.Center; veil.style.justifyContent = Justify.Center; waking = Text(veil, 24, Paper); root.Add(veil);
        }
        /// <summary>A dark curtain while a place you jumped to is still being put together.</summary>
        void Veil()
        {
            bool shut = town.Curtain; dark = shut ? 1 : Mathf.MoveTowards(dark, 0, Time.unscaledDeltaTime * 2.2f); veil.style.display = dark > 0 ? DisplayStyle.Flex : DisplayStyle.None; veil.style.opacity = dark; if (shut) waking.text = (town.Here != null ? town.Here.Name : "Aldermere") + " is waking up...";
        }
        void Any(string kind) { var all = town.world.Map.Places.Values.Where(p => p.Kind == kind).OrderBy(p => p.Id, System.StringComparer.Ordinal).ToList(); if (all.Count > 0) town.Visit(all[tour++ * 7 % all.Count].Id); }
        // "12 Ida Seed called in the builders in H35" with the name of the place instead of its number.
        string Named(string line) { int i = line.LastIndexOf(" in ", System.StringComparison.Ordinal), day = line.IndexOf(' '); string text = i > 0 && town.world.Map.Places.TryGetValue(line.Substring(i + 4), out var p) ? line.Substring(0, i + 4) + p.Name : line; return "Day " + line.Substring(0, day) + ":" + text.Substring(day); }
        void Local(World w)
        {
            if (!named && town.world.Map != null) { named = true; foreach (var v in visits) v.button.text = town.world.Map.Places[v.id].Name; }
            var here = town.Here; if (here == null) return; var r = w.EstateRegion; place.text = here.Name + (here.Kind == "city" ? "" : ", " + here.Kind); var street = r.Street(town.Area); int homes = 0, plots = 0, work = 0; foreach (var h in street) { if (h.Stage == 5) homes++; else if (h.Stage == 0) plots++; if (h.Task.Length > 0) work++; }
            facts.text = town.Routine.People.Count + " people, " + homes + " houses, " + plots + " free plots, " + work + (work == 1 ? " building job" : " building jobs");
            if (town.InCity) { var log = w.Log; feed.text = string.Join("\n", log.Skip(Mathf.Max(0, log.Count - 6)).Reverse().Select(l => After(l))); }
            else { var said = r.HousingNews; string end = " in " + town.Area; var local = said.Where(x => x.EndsWith(end, System.StringComparison.Ordinal)).Reverse().Take(3).ToList(); feed.text = string.Join("\n", local.Concat(said.Where(x => !local.Contains(x)).Reverse().Take(5 - local.Count)).Select(Named)); }
        }
        static string After(string l) { int i = l.IndexOf(':'); return i > 2 ? l.Substring(i - 2) : l; }
        void Speed(float rate) { town.time.running = rate > 0; if (rate > 0) town.time.speedUp = rate; }
        void Pick(string first) { var f = town.Figures.Find(x => x.Person != null && x.Person.First == first); if (f != null) town.Choose(f); else town.Say(first + " is not in town."); }
        void Follow() { var h = town.view.hero; var f = town.Chosen; if (h == null || f == null) return; if (f.Hidden || f.Rig == null) { town.Say(f.Name + " is out of town at the moment."); return; } town.view.Fly(false); h.Watching = h.Watching == f.T ? null : f.T; }

        void Update()
        {
            if (clock == null || town.Rules == null) return; bool riding = carriage != null && carriage.Road != null; root.style.display = riding ? DisplayStyle.None : DisplayStyle.Flex; if (riding) { Over = false; return; } Veil();
            var k = Keyboard.current; var hero = town.view.hero; near = null;
            if (town.Near && !town.view.flying)
            {
                float best = 3.2f; foreach (var f in town.Figures) { if (f.Hidden) continue; float d = (f.At - (hero != null ? hero.transform.position : town.view.At)).magnitude; if (d < best) { best = d; near = f; } }
                if (k != null) { var game = Adventure.Current; if (Hero.Held || game != null && game.Inside != null) near = null; if (k.eKey.wasPressedThisFrame && near != null && (game == null || !game.Claims)) { if (game != null) game.Talk(near); else town.Talk(near); } if (Hero.Held) { } else if (k.gKey.wasPressedThisFrame && near != null) town.Give(near); if (k.bKey.wasPressedThisFrame) town.Buy(); if (k.rKey.wasPressedThisFrame) town.Records(); }
            }
            if (k != null) { if (k.nKey.wasPressedThisFrame) names = (names + 1) % 3; if (k.tabKey.wasPressedThisFrame) panels = !panels; }
            bool open = panels && (Adventure.Current == null || Adventure.Current.Inside == null); travel.style.display = open ? DisplayStyle.Flex : DisplayStyle.None; news.style.display = open && town.Near ? DisplayStyle.Flex : DisplayStyle.None; tests.style.display = open && town.Near && town.InCity ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < speeds.Count; i++) speeds[i].style.backgroundColor = (town.time.running ? town.time.speedUp : 0) == Rates[i] ? Lit : Idle;
            string note = town.Message.Length > 0 ? town.Message : carriage != null ? carriage.Notice : ""; Fill(message, note);
            Fill(prompt, Adventure.Current != null && Adventure.Current.Prompt.Length > 0 ? "" : near != null && !near.Hidden ? "E  Talk to " + near.Name + "     G  Give a meal" : town.view.flying ? "Flying.  F  Land here" : hero != null && hero.Watching != null ? "Watching " + town.Chosen?.Name + ".  Walk to return to your character" : "");
            var m = Mouse.current; if (m != null)
            {
                var s = m.position.ReadValue(); Over = root.panel != null && root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(s.x, Screen.height - s.y))) != null; if (!Over && m.leftButton.wasPressedThisFrame && town.Near && !Hero.Held && (Adventure.Current == null || !Adventure.Current.Fighting && Adventure.Current.Facing == null)) Click(s);
            }
            slow -= Time.unscaledDeltaTime; if (slow > 0) return; slow = 0.15f; var w = town.Rules;
            clock.text = World.Stamp(w.Now); purse.text = w.Count("traveller", World.Copper) + " copper   " + w.Count("traveller", "meal") + " meals"; Card(); Local(w);
        }
        void Fill(Label l, string text) { l.style.display = string.IsNullOrEmpty(text) ? DisplayStyle.None : DisplayStyle.Flex; if (l.text != text) l.text = text; }
        void Click(Vector2 at)
        {
            var cam = Camera.main; if (cam == null) return; LivingTown.Figure hit = null; float best = float.MaxValue;
            foreach (var f in town.Figures) { if (f.Hidden || f.Rig == null) continue; var p = cam.WorldToScreenPoint(f.At + Vector3.up * f.Rig.Height * .55f); if (p.z <= 0 || p.z > 70) continue; float tall = Mathf.Abs(cam.WorldToScreenPoint(f.At + Vector3.up * f.Rig.Height).y - cam.WorldToScreenPoint(f.At).y), dx = Mathf.Abs(p.x - at.x), dy = Mathf.Abs(p.y - at.y); if (dx < Mathf.Max(12, tall * .3f) && dy < Mathf.Max(16, tall * .6f) && p.z < best) { best = p.z; hit = f; } }
            if (hit != null) town.Choose(hit);
        }

        void Card()
        {
            var f = town.Chosen; bool on = f != null && (f.Person != null || f.Child != null || f.Citizen != null); card.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; if (!on) return; var w = town.Rules;
            if (f.Person != null)
            {
                var p = f.Person; var d = p.Current; var life = w.Lives.TryGetValue(p.Id, out var l) ? l : null; who.text = p.Name + (p.Skills.Count > 0 ? "  (" + string.Join(", ", p.Skills.Select(s => s.Key + " " + s.Value)) + ")" : ""); doing.text = f.Hidden ? "out of town" : TownPanel.Doing(p);
                why.text = d == null ? "" : "Because: " + TownPanel.Reason(d.Chosen.Goal) + (d.Rejected.Count > 0 ? "\nInstead of: " + string.Join("; ", d.Rejected.Take(3).Select(r => r.Way)) : "");
                more.text = (p.Dream != null ? "Long-term goal: " + p.Dream.Why + "\n" : "") + "Coins " + w.Has(p, World.Copper) + ", food " + (w.Has(p, "meal") + w.Has(p, "provision")) + (life != null ? ", health " + life.Health : "") + (p.Full < 60 ? ", hungry" : "") + (p.Rest < 200 ? ", tired" : "");
            }
            else if (f.Child != null) { var c = f.Child; who.text = c.Name + "  (" + c.Age + ")"; doing.text = c.Activity; why.text = "Parents: " + string.Join(", ", c.Parents.Select(p => p.Name)); more.text = "Health " + c.Health + ", fullness " + c.Full + (c.Distress > 30 ? ", upset" : ""); }
            else
            {
                var c = f.Citizen; who.text = c.Name + "  (" + c.Age + ", " + c.Job + ")"; doing.text = f.Rig == null ? "indoors" : f.Sight.Doing; why.text = (f.Response==null?"":f.Response+"\n") + (c.Purpose != null && c.Agenda.Count > 0 ? "Trying to: " + c.Purpose.ToLowerInvariant() + "\nNext: " + string.Join(", then ", c.Agenda) : "") + (c.Diary.Count > 0 ? "\nLately: " + string.Join("; ", c.Diary.Skip(Mathf.Max(0, c.Diary.Count - 2)).Select(x => "day " + x)) : "");
                more.text = "Health " + c.Health + ", food " + c.Food + (c.Hunger > 0 ? ", hungry" : "") + "\nCoins " + c.Coins + ", savings " + c.Savings + (c.Debt > 0 ? ", debt " + c.Debt : "") + "\nHousehold of " + w.EstateRegion.Homes[c.Home].Count(p => p.Death == 0) + " / " + (town.Routine.Flats.TryGetValue(c.Home, out var flat) ? flat.Address : c.Home);
            }
        }

        void LateUpdate()
        {
            if (clock == null || town.Rules == null) return; var cam = Camera.main; Bubbles(cam); int used = 0; if (cam != null && town.Near && (carriage == null || carriage.Road == null))
                foreach (var f in town.Figures)
                {
                    if (f.Hidden || f.Rig == null) continue; float d = (f.At - cam.transform.position).magnitude; bool chosen = f == town.Chosen, main = f.Person != null; if (!chosen && (d > (main ? 32 : f.Child != null ? 9 : 5.5f) || !(main ? names != 2 : names == 1)) || speaking.Contains(f)) continue;
                    var at = f.At + Vector3.up * (f.Rig.Height + .3f); var v = cam.WorldToViewportPoint(at); if (v.z <= 0.3f || v.x < -.02f || v.x > 1.02f || v.y < 0 || v.y > 1.05f || used >= 28) continue; if (used == tags.Count) tags.Add(Tag()); var t = tags[used++];
                    t.style.display = DisplayStyle.Flex; string text = main ? d < 18 ? f.Person.First + "\n" + Plainly(TownPanel.Doing(f.Person)) : f.Person.First : d < 6 || chosen ? f.Name + "\n" + (f.Child != null ? f.Child.Activity : f.Sight.Doing) : f.Name; if (t.text != text) t.text = text; t.style.color = chosen ? Gold : main ? Paper : Soft; t.style.fontSize = main ? 13 : 11;
                    var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, at, cam); t.style.left = p.x; t.style.top = p.y;
                }
            for (; used < tags.Count; used++) tags[used].style.display = DisplayStyle.None;
        }

        // ---------- what people say ----------
        readonly List<Label> bubbles = new List<Label>(); readonly HashSet<LivingTown.Figure> speaking = new HashSet<LivingTown.Figure>(); readonly List<Rect> taken = new List<Rect>(); static readonly Color Writing = new Color(.14f, .11f, .09f), Page = new Color(.97f, .94f, .86f, .96f);
        void Bubbles(Camera cam)
        {
            speaking.Clear(); taken.Clear(); int used = 0; bool quiet = cam == null || !town.Near || carriage != null && carriage.Road != null || Hero.Held; if (!quiet) foreach (var s in town.Said)
            {
                if (used >= 6) break; if (s.Who.Rig == null || !speaking.Add(s.Who)) continue; var at = s.Who.At + Vector3.up * ((s.Who.Seated ? 1.25f : s.Who.Rig.Height) + .22f); var v = cam.WorldToViewportPoint(at); if (v.z < .4f || v.x < -.04f || v.x > 1.04f || v.y < 0 || v.y > 1.12f) { speaking.Remove(s.Who); continue; }
                if (used == bubbles.Count) bubbles.Add(Bubble()); var b = bubbles[used++]; b.style.display = DisplayStyle.Flex; string text = s.Text; if (b.text != text) b.text = text; b.style.fontSize = s.Distance < 5 ? 15 : s.Distance < 9 ? 13 : 12; b.style.opacity = Mathf.Clamp01((13.5f - s.Distance) / 3);
                var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, at, cam); float w = b.resolvedStyle.width, h = b.resolvedStyle.height; if (float.IsNaN(w) || w < 1) { w = 200; h = 40; } var r = new Rect(Mathf.Clamp(p.x - w / 2, 6, Mathf.Max(6, root.resolvedStyle.width - w - 6)), Mathf.Max(56, p.y - h), w, h);
                // Words never hide behind a panel: they move beside it, and below the bars at the top.
                if (r.y < 98 && r.xMax > root.resolvedStyle.width * .36f && r.x < root.resolvedStyle.width * .64f) r.y = 98; foreach (var panel in new[] { travel, tests, news, card }) { if (panel == null || panel.resolvedStyle.display == DisplayStyle.None) continue; var hole = panel.worldBound; if (float.IsNaN(hole.width) || !r.Overlaps(hole)) continue; r.x = hole.center.x < root.resolvedStyle.width / 2 ? hole.xMax + 6 : hole.x - w - 6; }
                for (int i = 0; i < taken.Count; i++) if (r.Overlaps(taken[i])) { r.y = taken[i].y - h - 4; i = -1; if (r.y < 40) break; } if (r.y < 40) { b.style.display = DisplayStyle.None; continue; } taken.Add(r); b.style.left = r.x; b.style.top = r.y;
            }
            for (; used < bubbles.Count; used++) bubbles[used].style.display = DisplayStyle.None;
        }
        Label Bubble() { var l = Text(layer, 14, Writing); l.enableRichText = true; l.pickingMode = PickingMode.Ignore; var s = l.style; s.position = Position.Absolute; s.maxWidth = 270; s.whiteSpace = WhiteSpace.Normal; s.backgroundColor = Page; s.paddingLeft = s.paddingRight = 10; s.paddingTop = s.paddingBottom = 6; Round(s, 9); return l; }

        // ---------- small building blocks ----------
        static void Round(IStyle s, float r) { s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r; }
        static string Plainly(string doing) { int cut = doing.IndexOf(" ("); if (cut > 0) doing = doing.Substring(0, cut); return doing.Replace("going to make meal", "off to cook").Replace("make meal", "cook a meal").Replace("making meal", "cooking a meal"); }
        Label Tag() { var l = Text(layer, 12, Paper); l.pickingMode = PickingMode.Ignore; var s = l.style; s.position = Position.Absolute; s.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); s.unityTextAlign = TextAnchor.LowerCenter; s.maxWidth = 220; s.backgroundColor = new Color(0.09f, 0.1f, 0.13f, 0.66f); s.paddingLeft = s.paddingRight = 6; s.paddingTop = s.paddingBottom = 2; Round(s, 4); return l; }
        static Label Pill(VisualElement parent, int size, Color c) { var l = Text(parent, size, c); l.pickingMode = PickingMode.Ignore; var s = l.style; s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 14; s.paddingTop = s.paddingBottom = 7; s.marginTop = 6; s.maxWidth = 620; s.unityTextAlign = TextAnchor.MiddleCenter; Round(s, 6); s.display = DisplayStyle.None; return l; }
        VisualElement Box(float left, float right, float top, float bottom) { var b = new VisualElement(); var s = b.style; s.position = Position.Absolute; if (!float.IsNaN(left)) s.left = left; if (!float.IsNaN(right)) s.right = right; if (!float.IsNaN(top)) s.top = top; if (!float.IsNaN(bottom)) s.bottom = bottom; s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 12; s.paddingTop = s.paddingBottom = 8; Round(s, 6); root.Add(b); return b; }
        static VisualElement Row(VisualElement parent) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.marginTop = 4; parent.Add(r); return r; }
        static Label Text(VisualElement parent, int size, Color c) { var l = new Label(); l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 2; parent.Add(l); return l; }
        static Button Press(VisualElement parent, string text, System.Action act) { var b = new Button(act) { text = text, focusable = false }; var s = b.style; s.color = Paper; s.backgroundColor = Idle; s.fontSize = 13; s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0; s.paddingLeft = s.paddingRight = 9; s.paddingTop = s.paddingBottom = 5; s.marginLeft = 0; s.marginRight = 5; s.marginBottom = 4; parent.Add(b); return b; }
    }
}
