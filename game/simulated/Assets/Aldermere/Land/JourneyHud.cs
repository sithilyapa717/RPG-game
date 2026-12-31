using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Aldermere.Land
{
    /// <summary>Health, breath, mana and focus, a compass that only knows what you know, conversations, and the journal.</summary>
    [DefaultExecutionOrder(31)]
    public sealed class JourneyHud : MonoBehaviour
    {
        public Adventure game; public bool Showing => panel != null && panel.style.display == DisplayStyle.Flex;
        static readonly Color Ink = new Color(.09f, .1f, .13f, .94f), Paper = new Color(.95f, .92f, .85f), Soft = new Color(.76f, .73f, .66f), Gold = new Color(1, .79f, .4f), Idle = new Color(.24f, .25f, .3f), Lit = new Color(.72f, .45f, .16f);
        VisualElement root, top, strip, panel, choices, tabs, flash, layer, down; Label title, text, focus, spells, prompt, working, fall; VisualElement[] bars = new VisualElement[3]; Label[] amounts = new Label[3]; ScrollView scroll; readonly List<Label> marks = new List<Label>(); readonly List<(Label tag, VisualElement bar)> tags = new List<(Label, VisualElement)>(); readonly List<(Label l, Vector3 at, float until)> numbers = new List<(Label, Vector3, float)>(); float red, slow; string tab; List<Adventure.Choice> now = new List<Adventure.Choice>(); int opened;

        void Start()
        {
            var other = FindAnyObjectByType<TownHud>(); if (other == null) { enabled = false; return; } var doc = gameObject.AddComponent<UIDocument>(); doc.panelSettings = other.GetComponent<UIDocument>().panelSettings; doc.sortingOrder = 5; root = doc.rootVisualElement; root.pickingMode = PickingMode.Ignore; root.style.flexGrow = 1;
            layer = new VisualElement { pickingMode = PickingMode.Ignore }; layer.StretchToParentSize(); root.Add(layer); flash = new VisualElement { pickingMode = PickingMode.Ignore }; flash.StretchToParentSize(); flash.style.backgroundColor = new Color(.7f, .05f, .02f); flash.style.opacity = 0; root.Add(flash);
            top = new VisualElement { pickingMode = PickingMode.Ignore }; var s = top.style; s.position = Position.Absolute; s.left = s.right = 0; s.top = 58; s.alignItems = Align.Center; root.Add(top);
            strip = new VisualElement { pickingMode = PickingMode.Ignore }; strip.style.width = 420; strip.style.height = 24; strip.style.flexShrink = 0; strip.style.backgroundColor = new Color(.09f, .1f, .13f, .7f); strip.style.overflow = Overflow.Hidden; Round(strip.style, 6); top.Add(strip); var row = new VisualElement { pickingMode = PickingMode.Ignore }; row.style.flexDirection = FlexDirection.Row; row.style.marginTop = 5; top.Add(row); Color[] c = { new Color(.75f, .2f, .17f), new Color(.35f, .62f, .3f), new Color(.24f, .45f, .8f) };
            for (int i = 0; i < 3; i++) { var back = new VisualElement { pickingMode = PickingMode.Ignore }; back.style.width = 134; back.style.height = 17; back.style.marginRight = i < 2 ? 9 : 0; back.style.backgroundColor = Ink; Round(back.style, 5); back.style.overflow = Overflow.Hidden; var fill = new VisualElement { pickingMode = PickingMode.Ignore }; fill.style.position = Position.Absolute; fill.style.left = fill.style.top = fill.style.bottom = 0; fill.style.backgroundColor = c[i]; back.Add(fill); bars[i] = fill; var l = Text(back, 11, Paper); l.StretchToParentSize(); l.style.unityTextAlign = TextAnchor.MiddleCenter; amounts[i] = l; row.Add(back); }
            focus = Text(top, 12, Gold); spells = Text(top, 12, Soft); spells.style.maxWidth = 640; spells.style.unityTextAlign = TextAnchor.MiddleCenter; foreach (var l in new[] { focus, spells }) { l.style.backgroundColor = new Color(.09f, .1f, .13f, .6f); l.style.paddingLeft = l.style.paddingRight = 8; l.style.marginTop = 4; Round(l.style, 5); }
            var foot = new VisualElement { pickingMode = PickingMode.Ignore }; foot.style.position = Position.Absolute; foot.style.left = foot.style.right = 0; foot.style.bottom = 62; foot.style.alignItems = Align.Center; root.Add(foot); working = Pill(foot, 15, Paper); prompt = Pill(foot, 16, Gold);
            down = new VisualElement(); down.StretchToParentSize(); down.style.backgroundColor = new Color(.1f, .02f, .02f, .72f); down.style.alignItems = Align.Center; down.style.justifyContent = Justify.Center; fall = Text(down, 20, Paper); fall.style.unityTextAlign = TextAnchor.MiddleCenter; var b = Press(down, "Go back to the last safe moment", () => game.Back()); b.style.marginTop = 14; root.Add(down); down.style.display = DisplayStyle.None;
            panel = new VisualElement(); s = panel.style; s.position = Position.Absolute; s.left = Length.Percent(50); s.top = Length.Percent(50); s.translate = new Translate(Length.Percent(-50), Length.Percent(-50)); s.width = 680; s.maxHeight = Length.Percent(82); s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 20; s.paddingTop = s.paddingBottom = 16; Round(s, 10); title = Text(panel, 20, Gold); title.style.unityFontStyleAndWeight = FontStyle.Bold; tabs = new VisualElement(); tabs.style.flexDirection = FlexDirection.Row; tabs.style.flexWrap = Wrap.Wrap; panel.Add(tabs); scroll = new ScrollView(); scroll.style.flexShrink = 1; panel.Add(scroll); text = Text(scroll, 15, Paper); text.style.marginBottom = 8; choices = new VisualElement(); scroll.Add(choices); var last = Press(panel, "Esc   Close", Close); last.style.alignSelf = Align.FlexEnd; last.style.marginTop = 8; root.Add(panel); panel.style.display = DisplayStyle.None;
        }

        // ---------- talking and choosing ----------
        public void Tell(string head, string words, List<Adventure.Choice> more = null) { game.Calm(); tab = null; tabs.style.display = DisplayStyle.None; Fill(head, words, more); }
        void Fill(string head, string words, List<Adventure.Choice> more)
        {
            title.text = head; text.text = words; text.style.display = string.IsNullOrEmpty(words) ? DisplayStyle.None : DisplayStyle.Flex; choices.Clear(); now = more ?? new List<Adventure.Choice>(); for (int i = 0; i < now.Count; i++) { var c = now[i]; var b = Press(choices, (i < 9 && tab == null ? i + 1 + "   " : "") + c.Text, () => Pick(c)); b.style.unityTextAlign = TextAnchor.MiddleLeft; b.style.whiteSpace = WhiteSpace.Normal; b.style.marginBottom = 4; } panel.style.display = DisplayStyle.Flex; scroll.scrollOffset = Vector2.zero; opened = Time.frameCount;
        }
        void Pick(Adventure.Choice c) { int before = opened; panel.style.display = DisplayStyle.None; opened = -1; c.Act(); if (opened == -1) opened = before; }
        public void Close() { if (panel != null) panel.style.display = DisplayStyle.None; tab = null; }

        // ---------- the journal ----------
        static readonly string[] pages = { "Now", "People", "Changes", "Tales", "Skills", "Pack" };
        public void Journal(string page)
        {
            var y = game.You; if (y == null) return; var s = game.Session; tab = page; tabs.style.display = DisplayStyle.Flex; tabs.Clear(); foreach (var p in pages) { string q = p; var b = Press(tabs, p, () => Journal(q)); b.style.backgroundColor = p == page ? Lit : Idle; b.style.marginRight = 6; b.style.marginBottom = 8; } var list = new List<Adventure.Choice>(); string words = "";
            if (page == "Skills") { foreach (var t in y.Known.Values.OrderByDescending(t => t.Skill)) { var w = Lore.Magic(t.Name); words += t.Name + "   " + t.Skill + ", " + Journey.Word(t.Skill) + (w != null ? "   key " + (Lore.Workings.IndexOf(w) + 1) + ", " + w.Mana + " mana, " + w.Focus + " focus" + (w.Charge > 0 ? ", 1 charge" : "") : "") + "\n" + (w != null ? w.Effect : Lore.Crafts.TryGetValue(t.Name, out var c) ? c : "") + " From: " + t.Source + ".\n\n"; } words += "People with a trade can show you things. Books in old places can too. You learn from new situations, six points a day at most."; }
            else if (page == "Pack")
            {
                words = "In hand: " + y.Weapon + ".   Purse: " + s.Purse + " copper.   Meals: " + s.Town.Count("traveller", "meal") + "." + (y.Fed < 30 ? "   You are hungry." : "") + (s.Town.Now < y.WeakUntil ? "   You are still weak from your fall." : ""); list.Add(new Adventure.Choice("Eat a meal", () => { game.Say(s.Eat()); Journal("Pack"); })); foreach (var i in y.Bag.OrderBy(i => i.Key)) { string item = i.Key; string n = item + (i.Value > 1 ? " x" + i.Value : ""); if (item == "Folded letter") list.Add(new Adventure.Choice("Read: " + n, game.Letter)); else if (item == "Dressing") list.Add(new Adventure.Choice("Use: " + n, () => { game.Say(s.Dress()); Journal("Pack"); })); else if (LandSession.IsWeapon(item)) list.Add(new Adventure.Choice((item == y.Weapon ? "In hand: " : "Take in hand: ") + n, () => { game.Say(s.Wield(item)); Journal("Pack"); })); else if (Lore.Ruins.Values.Any(d => d.FindKind == "artifact" && d.Find == item)) list.Add(new Adventure.Choice("Wake: " + n + "   (1 charge)", () => game.Wake(item))); else words += "\n" + n; }
            }
            else
            {
                if (page == "Now") { foreach (var p in y.Board.Where(p => p.Yours && !p.Closed)) words += p.Title + (p.Ready ? "   done, settle at any inn" : "   until " + World.Stamp(p.Until)) + "\n" + p.Why + "\n\n"; foreach (var p in y.Board.Where(p => p.Yours && !p.Closed)) { string n = p.Title; list.Add(new Adventure.Choice((y.Pinned == n ? "Unpin: " : "Pin: ") + n, () => { y.Pinned = y.Pinned == n ? "" : n; Journal("Now"); })); } }
                foreach (var e in Enumerable.Reverse(y.Book).Where(e => e.Tab == page).Take(60)) words += World.Stamp(e.At) + "   " + e.Text + "\n" + (page == "Tales" ? "Told by " : "") + e.Source + "\n\n"; if (words == "") words = page == "Now" ? "Nothing presses. You could go anywhere." : page == "Tales" ? "Nobody has told you anything yet. Talk to people." : "Nothing yet.";
            }
            Fill("Journal, " + World.Date(s.Town.Now), words.TrimEnd(), list);
        }

        // ---------- every frame ----------
        void Update()
        {
            if (root == null || game.You == null) return; var k = Keyboard.current; bool riding = game.carriage.Road != null; root.style.display = riding ? DisplayStyle.None : DisplayStyle.Flex; if (riding) return; if (k != null)
            {
                if (Showing && Time.frameCount > opened) { if (k.escapeKey.wasPressedThisFrame || tab != null && k.jKey.wasPressedThisFrame || tab == "Pack" && k.kKey.wasPressedThisFrame) { Close(); return; } if (tab == null) for (int i = 0; i < Mathf.Min(9, now.Count); i++) if (k[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame) { Pick(now[i]); return; } }
                else if (!Showing && game.You.Down == 0) { if (k.jKey.wasPressedThisFrame) Journal("Now"); else if (k.kKey.wasPressedThisFrame) Journal("Pack"); }
            }
            var y = game.You; float[] have = { y.Health, y.Stamina, y.Mana }, most = { 100, y.MostStamina(game.Session.Town.Now), 60 }; string[] names = { "Health ", "Breath ", "Mana " }; for (int i = 0; i < 3; i++) { bars[i].style.width = Length.Percent(100 * Mathf.Clamp01(have[i] / most[i])); string s = names[i] + Mathf.RoundToInt(have[i]); if (amounts[i].text != s) amounts[i].text = s; }
            red = Mathf.MoveTowards(red, 0, Time.unscaledDeltaTime * 1.4f); dark = Mathf.MoveTowards(dark, 0, Time.unscaledDeltaTime * 1.6f); flash.style.backgroundColor = dark > 0 ? Color.black : new Color(.7f, .05f, .02f); flash.style.opacity = dark > 0 ? Mathf.Min(1, dark) : red; down.style.display = y.Down > 0 ? DisplayStyle.Flex : DisplayStyle.None; if (y.Down > 0) fall.text = "You are down.\n" + Mathf.CeilToInt(game.FallLeft) + " seconds. " + (game.Inside != null ? "Nobody can hear you down here." : "If anybody is near, they may come."); Pill(prompt, game.Prompt); Pill(working, game.Working);
            slow -= Time.unscaledDeltaTime; if (slow > 0) return; slow = .2f; int charges = y.Loaded + y.Has("Charged ringstone") * 3; focus.text = "Focus " + new string('●', y.Focus) + new string('○', 6 - y.Focus) + (charges > 0 ? "   Charges " + charges : "") + (y.Fed < 30 ? "   Hungry (K, eat)" : ""); var known = Lore.Workings.Where(w => y.Can(w.Name)).ToList(); spells.text = string.Join("   ", known.Select(w => Lore.Workings.IndexOf(w) + 1 + " " + w.Name)); spells.style.display = known.Count > 0 ? DisplayStyle.Flex : DisplayStyle.None;
        }
        void LateUpdate()
        {
            if (root == null || game.You == null || game.carriage.Road != null) return; Compass(); var cam = Camera.main; int used = 0; if (cam != null) foreach (var c in game.Creatures)
            {
                if (c == null || c.State == Creature.Mood.Down) continue; float d = (c.transform.position - cam.transform.position).magnitude; if (d > 45) continue; var at = c.transform.position + Vector3.up * (2.1f * c.Size + .35f); var v = cam.WorldToViewportPoint(at); if (v.z <= .3f || used >= 8) continue; if (used == tags.Count) { var l = Text(layer, 13, Paper); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); l.style.unityTextAlign = TextAnchor.LowerCenter; l.style.backgroundColor = new Color(.09f, .1f, .13f, .7f); l.style.paddingLeft = l.style.paddingRight = 7; l.style.paddingBottom = 6; Round(l.style, 5); var b = new VisualElement { pickingMode = PickingMode.Ignore }; b.style.position = Position.Absolute; b.style.left = 0; b.style.bottom = 0; b.style.height = 4; b.style.backgroundColor = new Color(.8f, .25f, .2f); l.Add(b); l.style.whiteSpace = WhiteSpace.NoWrap; tags.Add((l, b)); }
                var t = tags[used++]; t.tag.style.display = DisplayStyle.Flex; string s = c.Kind.Name + (c.Beast.Calm ? ", settled" : "  " + Lore.Grades[c.Kind.Rank]); if (t.tag.text != s) t.tag.text = s; t.tag.style.color = c == game.Facing ? Gold : Paper; t.bar.style.width = Length.Percent(100f * c.Beast.Health / c.Kind.Health); var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, at, cam); t.tag.style.left = p.x; t.tag.style.top = p.y;
            }
            for (; used < tags.Count; used++) tags[used].tag.style.display = DisplayStyle.None; for (int i = numbers.Count - 1; i >= 0; i--) { var n = numbers[i]; float left = n.until - Time.time; if (left <= 0 || cam == null) { n.l.RemoveFromHierarchy(); numbers.RemoveAt(i); continue; } var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, n.at + Vector3.up * (1 - left), cam); n.l.style.left = p.x; n.l.style.top = p.y; n.l.style.opacity = left; }
        }
        /// <summary>Letters for the four winds, and marks only for places you have heard of or found.</summary>
        void Compass()
        {
            int used = 0; float yaw = game.carriage.walker.enabled ? game.Hero.Here ? game.Hero.Yaw : game.carriage.walker.transform.eulerAngles.y : 0; void Mark(float turn, string what, Color c) { float a = Mathf.DeltaAngle(yaw, turn); if (Mathf.Abs(a) > 62) return; if (used == marks.Count) { var l = Text(strip, 12, Paper); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.top = 1; l.style.translate = new Translate(Length.Percent(-50), 0); l.style.whiteSpace = WhiteSpace.NoWrap; marks.Add(l); } var m = marks[used++]; m.style.display = DisplayStyle.Flex; if (m.text != what) m.text = what; m.style.color = c; m.style.left = 210 + a * 3.3f; }
            if (game.Inside == null)
            {
                string[] winds = { "N", "NE", "E", "SE", "S", "SW", "W", "NW" }; for (int i = 0; i < 8; i++) Mark(i * 45, winds[i], Soft); var at = game.World.True(game.carriage.walker.At); var y = game.You; void Place(float e, float n, string name, Color c, float most) { float dx = e - at.x, dz = n - at.z, d = Mathf.Sqrt(dx * dx + dz * dz); if (d < most) Mark(Mathf.Atan2(dx, dz) * Mathf.Rad2Deg, name + " " + (d < 1000 ? Mathf.RoundToInt(d / 10) * 10 + " m" : (d / 1000).ToString("0.0") + " km"), c); } float far = y.Can("Leaf Trace") ? 2600 : 1300, deep = y.Can("True Bearing") ? 5000 : 2500; int shown = 0;
                foreach (var p in y.Board) if (p.Yours && !p.Closed && !p.Ready) { if (p.Kind == "Remove") { var b = y.Beasts[p.Target]; Place(b.E, b.N, "◆", Gold, 1e6f); } else if (p.Kind == "Survey") { var d = Lore.Ruins[p.Target]; Place(d.E, d.N, "◆", Gold, 1e6f); } else if (game.World.Map.Places.TryGetValue(p.Target, out var q)) Place(q.At.x, q.At.z, "◆", Gold, 1e6f); }
                foreach (var b in y.Beasts.Values) if ((b.Heard || b.Seen) && b.Gone == 0 && !b.Calm && b.Ruin == "" && shown < 5 && LandSession.Apart(b.E, b.N, at.x, at.z) < far) { Place(b.E, b.N, "▲", new Color(1, .5f, .4f), far); shown++; } foreach (var r in y.Ruins.Values) if (r.Heard && !r.Taken) { var d = Lore.Ruins[r.Id]; Place(d.E, d.N, "■", new Color(.6f, .8f, 1), deep); }
            }
            for (; used < marks.Count; used++) marks[used].style.display = DisplayStyle.None;
        }
        public void Hit(Creature c, int n) { var l = Text(layer, 17, Gold); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.whiteSpace = WhiteSpace.NoWrap; l.text = n.ToString(); numbers.Add((l, c.Middle, Time.time + 1)); }
        public void Flash() => red = .38f; float dark; public void Dark() => dark = 1.25f; public void Glow(string name) { working.text = name; }

        static void Round(IStyle s, float r) { s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r; }
        static Label Text(VisualElement parent, int size, Color c) { var l = new Label(); l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; parent.Add(l); return l; }
        static Label Pill(VisualElement parent, int size, Color c) { var l = Text(parent, size, c); l.pickingMode = PickingMode.Ignore; var s = l.style; s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 14; s.paddingTop = s.paddingBottom = 7; s.marginTop = 6; s.maxWidth = 640; s.unityTextAlign = TextAnchor.MiddleCenter; Round(s, 7); return l; }
        static void Pill(Label l, string text) { l.style.display = string.IsNullOrEmpty(text) ? DisplayStyle.None : DisplayStyle.Flex; if (l.text != text) l.text = text; }
        static Button Press(VisualElement parent, string text, Action act) { var b = new Button(act) { text = text, focusable = false }; var s = b.style; s.color = Paper; s.backgroundColor = Idle; s.fontSize = 14; s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0; s.paddingLeft = s.paddingRight = 10; s.paddingTop = s.paddingBottom = 6; s.marginLeft = s.marginRight = s.marginTop = 0; Round(s, 5); parent.Add(b); return b; }
    }
}
