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
        VisualElement root, layer, card, tests, news, foot; Label clock, purse, who, doing, why, more, message, prompt, feed; bool names = true, panels = true; float slow; LivingTown.Figure near;

        void OnEnable() => Shown = true;
        void OnDisable() { Shown = false; Over = false; }
        void Start()
        {
            root = GetComponent<UIDocument>().rootVisualElement; root.pickingMode = PickingMode.Ignore; root.style.flexGrow = 1; layer = new VisualElement { pickingMode = PickingMode.Ignore }; layer.StretchToParentSize(); root.Add(layer);
            var top = Box(12, float.NaN, 12, float.NaN); top.style.flexDirection = FlexDirection.Row; top.style.alignItems = Align.Center; clock = Text(top, 17, Paper); clock.style.unityFontStyleAndWeight = FontStyle.Bold; clock.style.marginRight = 12; string[] labels = { "Pause", "Normal", "10x", "60x" };
            for (int i = 0; i < labels.Length; i++) { float rate = Rates[i]; speeds.Add(Press(top, labels[i], () => Speed(rate))); } purse = Text(top, 13, Soft); purse.style.marginLeft = 8;

            card = Box(float.NaN, 12, 12, float.NaN); card.style.width = 330; who = Text(card, 17, Gold); who.style.unityFontStyleAndWeight = FontStyle.Bold; doing = Text(card, 14, Paper); why = Text(card, 13, Paper); more = Text(card, 13, Soft);
            var row = Row(card); Press(row, "Follow", Follow); Press(row, "Close", () => { town.Choose(null); if (town.view.hero != null) town.view.hero.Watching = null; });

            news = Box(float.NaN, 12, float.NaN, 12); news.style.width = 330; Text(news, 14, Gold).text = "Around the smithy quarter"; feed = Text(news, 12, Paper);

            tests = Box(12, float.NaN, float.NaN, 12); tests.style.width = 440; Text(tests, 14, Gold).text = "Try something"; row = Row(tests); row.style.flexWrap = Wrap.Wrap;
            Press(row, "Watch Runa make an order", () => { town.NextWork("Runa"); Pick("Runa"); }); Press(row, "Lock the smithy, take the keys", town.Lock); Press(row, "Block the street", town.Road); Press(row, "Break the anvil", town.Anvil); Press(row, "Chosen person steals Runa's tool", town.Steal);
            Text(tests, 13, Gold).text = "Find one of the twelve"; row = Row(tests); row.style.flexWrap = Wrap.Wrap; foreach (var n in new[] { "Runa", "Isabel", "Tenn", "Cadel", "Bryn", "Afon", "Frida", "Antony", "Denna", "Jarl", "Emmet", "Martin" }) { string first = n; Press(row, n, () => { Pick(first); Follow(); }); }
            Text(tests, 12, Soft).text = "WASD walk   Shift run   Space jump   Right mouse look   Wheel zoom   F fly\nE talk   G give a meal   B buy a meal   R read records   M smithy   C carriage\nN names   Tab hide this   T +1 hour   F5 save   F9 load   J estate journal";

            foot = new VisualElement { pickingMode = PickingMode.Ignore }; foot.style.position = Position.Absolute; foot.style.left = foot.style.right = 0; foot.style.bottom = 150; foot.style.alignItems = Align.Center; root.Add(foot); message = Pill(foot, 15, Paper); prompt = Pill(foot, 15, Gold);
        }
        void Speed(float rate) { town.time.running = rate > 0; if (rate > 0) town.time.speedUp = rate; }
        void Pick(string first) { var f = town.Figures.Find(x => x.Person != null && x.Person.First == first); if (f != null) town.Choose(f); else town.Say(first + " is not in town."); }
        void Follow() { var h = town.view.hero; var f = town.Chosen; if (h == null || f == null) return; if (f.Hidden || f.Rig == null) { town.Say(f.Name + " is out of town at the moment."); return; } town.view.Fly(false); h.Watching = h.Watching == f.T ? null : f.T; }

        void Update()
        {
            if (clock == null || town.Rules == null) return; bool riding = carriage != null && carriage.Road != null; root.style.display = riding ? DisplayStyle.None : DisplayStyle.Flex; if (riding) { Over = false; return; }
            var k = Keyboard.current; var hero = town.view.hero; near = null;
            if (town.Near && !town.view.flying)
            {
                float best = 3.2f; foreach (var f in town.Figures) { if (f.Hidden) continue; float d = (f.At - (hero != null ? hero.transform.position : town.view.At)).magnitude; if (d < best) { best = d; near = f; } }
                if (k != null) { if (k.eKey.wasPressedThisFrame && near != null) town.Talk(near); if (k.gKey.wasPressedThisFrame && near != null) town.Give(near); if (k.bKey.wasPressedThisFrame) town.Buy(); if (k.rKey.wasPressedThisFrame) town.Records(); }
            }
            if (k != null) { if (k.nKey.wasPressedThisFrame) names = !names; if (k.tabKey.wasPressedThisFrame) panels = !panels; }
            tests.style.display = news.style.display = panels && town.Near ? DisplayStyle.Flex : DisplayStyle.None;
            for (int i = 0; i < speeds.Count; i++) speeds[i].style.backgroundColor = (town.time.running ? town.time.speedUp : 0) == Rates[i] ? Lit : Idle;
            string note = town.Message.Length > 0 ? town.Message : carriage != null ? carriage.Notice : ""; Fill(message, note);
            Fill(prompt, near != null && !near.Hidden ? "E  Talk to " + near.Name + "     G  Give a meal" : town.view.flying ? "Flying.  F  Land here" : hero != null && hero.Watching != null ? "Watching " + town.Chosen?.Name + ".  Walk to return to your character" : "");
            var m = Mouse.current; if (m != null)
            {
                var s = m.position.ReadValue(); Over = root.panel != null && root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(s.x, Screen.height - s.y))) != null; if (!Over && m.leftButton.wasPressedThisFrame && town.Near) Click(s);
            }
            slow -= Time.unscaledDeltaTime; if (slow > 0) return; slow = 0.15f; var w = town.Rules;
            clock.text = World.Stamp(w.Now); purse.text = w.Count("traveller", World.Copper) + " copper   " + w.Count("traveller", "meal") + " meals"; Card();
            var log = w.Log; feed.text = string.Join("\n", log.Skip(Mathf.Max(0, log.Count - 7)).Reverse().Select(l => l.Length > 11 ? l.Substring(11) : l));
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
                more.text = "Health " + c.Health + ", food " + c.Food + (c.Hunger > 0 ? ", hungry" : "") + "\nCoins " + c.Coins + ", savings " + c.Savings + (c.Debt > 0 ? ", debt " + c.Debt : "") + "\nHousehold of " + w.EstateRegion.Homes[c.Home].Count(p => p.Death == 0) + " / " + town.Routine.Flats[c.Home].Address;
            }
        }

        void LateUpdate()
        {
            if (clock == null || town.Rules == null) return; var cam = Camera.main; int used = 0; if (cam != null && town.Near && (carriage == null || carriage.Road == null))
                foreach (var f in town.Figures)
                {
                    if (f.Hidden || f.Rig == null) continue; float d = (f.At - cam.transform.position).magnitude; bool chosen = f == town.Chosen, main = f.Person != null; if (!chosen && (!names || d > (main ? 45 : f.Child != null ? 16 : 11))) continue;
                    var at = f.At + Vector3.up * (f.Rig.Height + .3f); var v = cam.WorldToViewportPoint(at); if (v.z <= 0.3f || v.x < -.02f || v.x > 1.02f || v.y < 0 || v.y > 1.05f || used >= 28) continue; if (used == tags.Count) tags.Add(Tag()); var t = tags[used++];
                    t.style.display = DisplayStyle.Flex; string text = main ? d < 18 ? f.Person.First + "\n" + TownPanel.Doing(f.Person) : f.Person.First : d < 6 || chosen ? f.Name + "\n" + (f.Child != null ? f.Child.Activity : f.Sight.Doing) : f.Name; if (t.text != text) t.text = text; t.style.color = chosen ? Gold : main ? Paper : Soft; t.style.fontSize = main ? 13 : 11;
                    var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, at, cam); t.style.left = p.x; t.style.top = p.y;
                }
            for (; used < tags.Count; used++) tags[used].style.display = DisplayStyle.None;
        }

        // ---------- small building blocks ----------
        static void Round(IStyle s, float r) { s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = r; }
        Label Tag() { var l = Text(layer, 12, Paper); l.pickingMode = PickingMode.Ignore; var s = l.style; s.position = Position.Absolute; s.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); s.unityTextAlign = TextAnchor.LowerCenter; s.maxWidth = 220; s.backgroundColor = new Color(0.09f, 0.1f, 0.13f, 0.66f); s.paddingLeft = s.paddingRight = 6; s.paddingTop = s.paddingBottom = 2; Round(s, 4); return l; }
        static Label Pill(VisualElement parent, int size, Color c) { var l = Text(parent, size, c); l.pickingMode = PickingMode.Ignore; var s = l.style; s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 14; s.paddingTop = s.paddingBottom = 7; s.marginTop = 6; s.maxWidth = 620; s.unityTextAlign = TextAnchor.MiddleCenter; Round(s, 6); s.display = DisplayStyle.None; return l; }
        VisualElement Box(float left, float right, float top, float bottom) { var b = new VisualElement(); var s = b.style; s.position = Position.Absolute; if (!float.IsNaN(left)) s.left = left; if (!float.IsNaN(right)) s.right = right; if (!float.IsNaN(top)) s.top = top; if (!float.IsNaN(bottom)) s.bottom = bottom; s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 12; s.paddingTop = s.paddingBottom = 8; Round(s, 6); root.Add(b); return b; }
        static VisualElement Row(VisualElement parent) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.marginTop = 4; parent.Add(r); return r; }
        static Label Text(VisualElement parent, int size, Color c) { var l = new Label(); l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 2; parent.Add(l); return l; }
        static Button Press(VisualElement parent, string text, System.Action act) { var b = new Button(act) { text = text, focusable = false }; var s = b.style; s.color = Paper; s.backgroundColor = Idle; s.fontSize = 13; s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0; s.paddingLeft = s.paddingRight = 9; s.paddingTop = s.paddingBottom = 5; s.marginLeft = 0; s.marginRight = 5; s.marginBottom = 4; parent.Add(b); return b; }
    }
}
