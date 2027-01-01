using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Aldermere.Town.Scene
{
    /// Time controls, name labels, the reasons behind a choice, recent news and a few experiments.
    [RequireComponent(typeof(UIDocument))]
    public sealed class TownPanel : MonoBehaviour
    {
        public Neighbourhood town;
        public TownCamera view;
        static readonly Color Ink = new Color(0.09f, 0.1f, 0.13f, 0.94f), Paper = new Color(0.95f, 0.92f, 0.85f), Soft = new Color(0.76f, 0.73f, 0.66f), Gold = new Color(1, 0.79f, 0.4f);
        readonly List<Label> names = new List<Label>(); readonly Dictionary<Building, Label> signs = new Dictionary<Building, Label>(); readonly List<Button> speeds = new List<Button>();
        static readonly float[] Rates = { 0, 0.1f, 1, 8 };
        readonly List<Transform> young=new List<Transform>();
        readonly List<Label> childTags=new List<Label>();
        Label status,details;
        Traveller traveller;
        Label clock, message, who, doing, why, goal, news; VisualElement root, layer; Camera eye; bool showNames = true;

        void Start()
        {
            eye = view.GetComponent<Camera>(); root = GetComponent<UIDocument>().rootVisualElement; root.pickingMode = PickingMode.Ignore; root.style.flexGrow = 1;
            layer = new VisualElement { pickingMode = PickingMode.Ignore }; layer.StretchToParentSize(); root.Add(layer);

            var top = Box(root, 12, float.NaN, 12, float.NaN); top.style.flexDirection = FlexDirection.Row; top.style.alignItems = Align.Center;
            clock = Text(top, 17, Paper); clock.style.unityFontStyleAndWeight = FontStyle.Bold; clock.style.marginRight = 12;
            string[] labels = { "Pause", "Normal", "10x", "80x" };
            for (int i = 0; i < labels.Length; i++) { float rate = Rates[i]; speeds.Add(Press(top, labels[i], () => { town.Paused = rate == 0; if (rate > 0) town.speed = rate; })); }
            Press(top, "Save", town.Save); Press(top, "Load", town.Load); Press(top, "Names", () => showNames = !showNames); Press(top, "Roofs", town.ToggleRoofs);

            var card = Box(root, 12, float.NaN, 66, float.NaN); card.style.width = 350;
            who = Text(card, 18, Gold); doing = Text(card, 14, Paper); why = Text(card, 13, Soft); goal = Text(card, 13, Paper);
            var row = Row(card); Press(row, "Next order", () => { if (town.Selected != null) town.NextOrder(town.Selected); }); Press(row, "Next work on an order", () => { if (town.Selected != null) town.NextWork(town.Selected); });

            var side = Box(root, float.NaN, 12, 12, float.NaN); side.style.width = 390; Text(side, 14, Gold).text = "What just happened"; news = Text(side, 13, Paper);

            var tests = Box(root, 12, 12, float.NaN, 12);
            status=Text(tests,14,Gold);
            details=Text(tests,12,Paper);
            row=Row(tests); row.style.flexWrap=Wrap.Wrap;
            Text(row,14,Gold).text="Try something  ";
            Press(row, "Lock the smithy, take the keys", Lock); Press(row, "Block the main road", Road); Press(row, "Break the anvil", Anvil); Press(row, "Selected person steals the smith's tool", Steal);
            message = Text(tests, 13, Paper); Text(tests, 12, Soft).text = "Click a person, object or building.  WASD move, Q/E or right-drag turn, wheel zoom.";

            foreach (var b in FindObjectsByType<Building>()) signs.Add(b, Tag(14, Gold));
        }

        // Each experiment changes one physical fact. Nobody is told how to react.
        void Lock()
        {
            var p = town.World.Places["forge"]; bool give = p.Locked && !town.World.People.Exists(q => q.Keys.Contains(p.Id));
            p.Locked = !give; p.Forced = false; foreach (var q in town.World.People) if (!give) q.Keys.Remove(p.Id); else if (q.Usual == p.Id) q.Keys.Add(p.Id);
            town.Say(give ? "The smithy is open and the smiths have their keys back." : "The smithy is locked and nobody has a key.");
        }
        void Road() { var x = town.World.Between("a", "b"); town.World.Block("a", "b", !x.Closed); town.Say(x.Closed ? "The road by the smithy is blocked. People find out when they reach it." : "The road is open again."); }
        void Anvil() { var t = town.World.Things.Find(x => x.Place == "forge" && x.Can.Contains("shape")); if (t == null) return; t.Broken = !t.Broken; town.Say(t.Broken ? "The anvil is broken." : "The anvil works again."); }
        void Steal()
        {
            var w = town.World; var owner = w.Things.Find(x => x.Place == "forge" && x.Can.Contains("shape"))?.Owner; var thief = town.Selected;
            if (owner == null || thief == null || thief == owner) { town.Say("Click somebody else first. They will be the thief."); return; }
            town.Say(w.Take(thief, owner, "tool", 1) ? thief.First + " has " + owner.First + "'s tool. " + owner.First + " does not know yet." : "There is no tool in the chest to steal.");
        }

        void Update()
        {
            if (town.World == null || clock == null) return;
            clock.text = World.Stamp(town.World.Now); message.text = town.Message;
            if(traveller==null) traveller=town.GetComponent<Traveller>();
            var state=town.World;
            if(traveller!=null && state.EstateRegion!=null)
            {
                var region=state.EstateRegion;
                int live=region.List.Count-region.Deaths+state.People.Count+state.Children.Count-state.LocalDeaths;
                status.text=$"Traveller • {state.Stop} • {state.Count("traveller","meal")} meals • {state.Count("traveller",World.Copper)}c • {live:N0} residents   |   Arrows walk · T talk · G give · B buy · I investigate · J notes · N council";
                details.text=traveller.Details();
            }
            for (int i = 0; i < speeds.Count; i++) speeds[i].style.backgroundColor = (town.Paused ? 0 : town.speed) == Rates[i] ? new Color(0.72f, 0.45f, 0.16f) : new Color(0.24f, 0.25f, 0.3f);
            var p = town.Selected;
            if (p != null)
            {
                who.text = p.Name + (p.Skills.Count > 0 ? "  (" + string.Join(", ", p.Skills.Select(s => s.Key + " " + s.Value)) + ")" : ""); doing.text = Doing(p);
                var d = p.Current; why.text = d == null ? "" : "Because: " + Reason(d.Chosen.Goal) + (d.Rejected.Count > 0 ? "\nInstead of: " + string.Join("; ", d.Rejected.Take(3).Select(r => r.Way)) : "");
                goal.text = (p.Dream != null ? "Long-term goal: " + p.Dream.Why : "") + "\nCoins " + town.World.Has(p, World.Copper) + ", food " + (town.World.Has(p, "meal") + town.World.Has(p, "provision")) + (p.Full < 60 ? ", hungry" : "") + (p.Rest < 200 ? ", tired" : "");
            }
            var log = town.World.Log; news.text = string.Join("\n", log.Skip(Mathf.Max(0, log.Count - 9)).Reverse().Select(l => l.Substring(Mathf.Max(0, l.IndexOf(':') - 2))));
            var mouse = UnityEngine.InputSystem.Mouse.current;
            if (mouse != null) { var s = mouse.position.ReadValue(); var at = RuntimePanelUtils.ScreenToPanel(root.panel, new Vector2(s.x, Screen.height - s.y)); view.OverPanel = root.panel.Pick(at) != null; }
        }
        void LateUpdate()
        {
            if (town.World == null) return;
            ShowChildren();
            while (names.Count < town.Figures.Count) names.Add(Tag(13, Paper));
            for (int i = 0; i < names.Count; i++)
            {
                var f = town.Figures[i]; bool near = f.body.gameObject.activeSelf && (showNames || f.Person == town.Selected);
                int crowd = 0; for (int j = 0; j < i; j++) if ((town.Figures[j].transform.position - f.transform.position).sqrMagnitude < 5) crowd++; // stack labels in a group
                Pin(names[i], f.transform.position + Vector3.up * (2.25f + crowd * 0.75f), near, 48); if (names[i].style.display == DisplayStyle.None) continue;
                names[i].text = (eye.transform.position - f.transform.position).magnitude < 30 ? f.Person.First + "\n" + Doing(f.Person) : f.Person.First; names[i].style.color = f.Person == town.Selected ? Gold : Paper;
            }
            foreach (var s in signs) { var place = town.World.Places[s.Key.place]; s.Value.text = place.Label + (place.Locked ? " (locked)" : ""); Pin(s.Value, s.Key.transform.position + new Vector3(0, 3.4f, -s.Key.Front * 2.5f), showNames, 70); }
        }

        void ShowChildren()
        {
            var w=town.World;
            if(town.Figures.Count==0) return;
            for(int i=0;i<w.Children.Count;i++)
            {
                var child=w.Children[i];
                bool fresh=i>=young.Count;
                if(fresh)
                {
                    var template=town.Figures[i%town.Figures.Count];
                    var body=Instantiate(template.body,transform);
                    body.name=child.Name;
                    foreach(Transform part in body)
                        if(part.name=="Goods" || part.name=="Helm" || part.name=="Apron") part.gameObject.SetActive(false);
                    body.localScale=Vector3.one*Mathf.Lerp(.36f,.96f,child.Age/18f);
                    young.Add(body); childTags.Add(Tag(12,Gold));
                }
                var model=young[i];
                var label=childTags[i];
                var home=w.Places["home:"+child.Home];
                var centre=new Vector3(home.X,0,home.Z);
                bool visible=child.Died==0 && child.Campus=="";
                model.gameObject.SetActive(visible);
                if(!visible){label.style.display=DisplayStyle.None;continue;}
                var escort=child.Minder==null?null:town.Figures.FirstOrDefault(f=>f.id==child.Minder);
                Vector3 offset=Quaternion.Euler(0,i*137,0)*Vector3.forward;
                var target=escort!=null?escort.transform.position+offset*.85f:centre+offset*1.4f;
                if(escort==null && child.Activity=="Playing") target+=Vector3.forward*(home.Z>0?-4:4);
                if(fresh || (model.position-target).sqrMagnitude>100) model.position=target;
                else if(!town.Paused && !town.Looking) model.position=Vector3.MoveTowards(model.position,target,Time.deltaTime*5);
                model.rotation=escort!=null?escort.transform.rotation:Quaternion.Euler(0,home.Z>0?180:0,0);
                label.text=child.Name+" • "+child.Activity;
                Pin(label,model.position+Vector3.up*(2*model.localScale.y),showNames,32);
            }
        }

        public static string Doing(Person p)
        {
            var o = p.Doing; if (o == null) return "thinking";
            if (p.Travelling) return p.Fetching ? "fetching things from the chest" : o.Verb == "wait" ? "walking to " + (o.Place == p.Home ? "their house" : "work") : "going to " + o.Way;
            if (p.Asleep) return "asleep"; if (p.Waiting) return "waiting for a turn"; if (o.Verb == "wait") return Now(o.Way);
            if (p.Working && p.Station != null && o.Recipe != null && o.Recipe.Needs.Count > 0)
            {
                string work = Work(o.Recipe.Needs[p.Phase]); if (o.Verb == "mend") return work + ", mending the " + o.Gear.Id;
                return (o.Recipe.Needs[p.Phase] == "cook" ? work : work + ": " + o.Recipe.Outputs[0].Key) + (o.Promise != null && o.Promise.To != null && o.Promise.Kind == "goods" ? " for " + o.Promise.To.First : "");
            }
            if (o.Verb == "make" && o.Recipe != null && o.Recipe.Label.Length > 0) return Now(o.Recipe.Label); // "searching the riverbank for food" says more than "making provision"
            return Now(o.Way);
        }
        static string Now(string way) // "make rivets" becomes "making rivets"
        {
            int cut = way.IndexOf(' '); string first = cut < 0 ? way : way.Substring(0, cut), rest = cut < 0 ? "" : way.Substring(cut);
            if (first == "alone" || first == "with" || first == "shielded" || first == "secretly") return way;
            return (first == "get" || first == "beg" || first == "dig" ? first + first[2] : first.EndsWith("e") ? first.Substring(0, first.Length - 1) : first) + "ing" + rest;
        }
        static string Work(string can)
        {
            switch (can) { case "heat": return "heating metal"; case "shape": return "hammering"; case "bind": return "fitting and binding"; case "weave": return "weaving"; case "cook": return "cooking a meal"; case "write": return "writing"; case "watch": return "keeping watch"; case "trade": return "serving at the counter"; default: return can; }
        }
        public static string Reason(string goal)
        {
            switch (goal) { case "word": return "they made a promise"; case "living": return "they need to earn a living"; case "hunger": return "they are hungry"; case "larder": return "food at home is running low"; case "rest": return "nothing is more pressing"; case "company": return "they want company"; case "friend": return "they care about somebody"; case "news": return "somebody should hear this"; case "dream": return "it serves a long-term goal"; case "justice": return "they were wronged"; case "guilt": return "their conscience troubles them"; case "gear": return "their gear needs care"; default: return goal; }
        }

        // ---- small building blocks ----
        void Pin(Label l, Vector3 at, bool wanted, float range)
        {
            Vector3 v = eye.WorldToViewportPoint(at); bool on = wanted && v.z > 0 && v.z < range && v.x > -0.05f && v.x < 1.05f && v.y > -0.05f && v.y < 1.05f; l.style.display = on ? DisplayStyle.Flex : DisplayStyle.None; if (!on) return;
            var p = RuntimePanelUtils.CameraTransformWorldToPanel(root.panel, at, eye); l.style.left = p.x; l.style.top = p.y;
        }
        Label Tag(int size, Color c)
        {
            var l = Text(layer, size, c); l.pickingMode = PickingMode.Ignore; l.style.position = Position.Absolute; l.style.translate = new Translate(Length.Percent(-50), Length.Percent(-100)); l.style.unityTextAlign = TextAnchor.LowerCenter; l.style.maxWidth = 230;
            l.style.backgroundColor = new Color(0.09f, 0.1f, 0.13f, 0.72f); l.style.paddingLeft = l.style.paddingRight = 6; l.style.paddingTop = l.style.paddingBottom = 2; l.style.borderTopLeftRadius = l.style.borderTopRightRadius = l.style.borderBottomLeftRadius = l.style.borderBottomRightRadius = 4; return l;
        }
        static VisualElement Box(VisualElement parent, float left, float right, float top, float bottom)
        {
            var b = new VisualElement(); var s = b.style; s.position = Position.Absolute; if (!float.IsNaN(left)) s.left = left; if (!float.IsNaN(right)) s.right = right; if (!float.IsNaN(top)) s.top = top; if (!float.IsNaN(bottom)) s.bottom = bottom;
            s.backgroundColor = Ink; s.paddingLeft = s.paddingRight = 12; s.paddingTop = s.paddingBottom = 8; s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 6; parent.Add(b); return b;
        }
        static VisualElement Row(VisualElement parent) { var r = new VisualElement(); r.style.flexDirection = FlexDirection.Row; r.style.marginTop = 4; parent.Add(r); return r; }
        static Label Text(VisualElement parent, int size, Color c) { var l = new Label(); l.style.fontSize = size; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginBottom = 2; parent.Add(l); return l; }
        static Button Press(VisualElement parent, string text, System.Action act)
        {
            var b = new Button(act) { text = text, focusable = false }; var s = b.style; s.color = Paper; s.backgroundColor = new Color(0.24f, 0.25f, 0.3f); s.fontSize = 13; s.borderTopWidth = s.borderBottomWidth = s.borderLeftWidth = s.borderRightWidth = 0; s.paddingLeft = s.paddingRight = 9; s.paddingTop = s.paddingBottom = 5; s.marginLeft = 0; s.marginRight = 5; parent.Add(b); return b;
        }
    }
}
