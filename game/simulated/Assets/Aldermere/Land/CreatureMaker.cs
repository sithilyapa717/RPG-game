using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    public enum Shape { Beast, Shell, Snake, Bird, Swimmer, Armour, Plant, Spirit, Insect }

    /// <summary>
    /// Builds a placeholder body for every kind of creature from a few simple parts, so all 210 can be met before anybody models them.
    /// To use your own model for one, put a prefab with the creature's id (for example M001) into a Resources/Creatures folder.
    /// </summary>
    public static class CreatureMaker
    {
        static readonly Dictionary<string, GameObject> made = new Dictionary<string, GameObject>(); static Transform shelf;
        static bool Any(string name, string words) { var own = name.ToLowerInvariant().Split(' ', '\''); foreach (var w in words.Split(' ')) foreach (var o in own) if (o == w) return true; return false; }
        static readonly (Shape shape, string words)[] shapes =
        {
            (Shape.Insect, "beetle webber widow spinner mantis stitcher moth flea fly tick imp"), (Shape.Snake, "viper adder eel worm coil serpent millipede tunneler loom lizard gecko"), (Shape.Shell, "glassback snail slug crab toad barnacle nautilus vault chimney"),
            (Shape.Beast, "wolf hind lynx crooktail ape stag badger ram grazer sow bruin yak hare fleece colt stoat cat boar leaper bear ox hounds seal doe bull lamb fox lion hound dog rat hart otter thief dragon knockjaw winter bellied"), (Shape.Bird, "rook kite falcon hen heron crow goose swan bittern catcher kingfisher stilts"),
            (Shape.Swimmer, "ray skate shark carp pike squid shoal angler eater biter drake deceiver fisher"), (Shape.Plant, "oak vine lily orchard levee raft mantle maw mouth cradle matron rasp grandmother marrow"), (Shape.Spirit, "lantern lanterns taper echo choir ghost wind veil noon mist smoke swarm drifter sail candle harp breath flute mask mirror light")
        };
        public static Shape Of(Lore.Kind k) { if (k.Id == "M003" || k.Id == "M004" || k.Id == "M005" || k.Id == "M006") return Shape.Armour; foreach (var s in shapes) if (Any(k.Name, s.words)) return s.shape; return Shape.Armour; }
        public static float Size(Lore.Kind k) => new[] { .55f, .75f, .95f, 1.2f, 1.7f, 2.6f, 3.4f }[k.Rank];

        public static GameObject Make(Lore.Kind k, Transform parent)
        {
            if (!made.TryGetValue(k.Id, out var proto) || proto == null)
            {
                if (shelf == null) { shelf = new GameObject("Creature shapes").transform; shelf.gameObject.SetActive(false); Object.DontDestroyOnLoad(shelf.gameObject); }
                var own = Resources.Load<GameObject>("Creatures/" + k.Id); made[k.Id] = proto = own != null ? Object.Instantiate(own, shelf) : Build(k); proto.name = k.Name;
            }
            var g = Object.Instantiate(proto, parent); g.name = k.Name; return g;
        }
        static GameObject Part(Transform under, string name, Vector3 at, System.Action<Kit> draw)
        {
            var k = new Kit(); draw(k); var g = new GameObject(name); g.transform.SetParent(under, false); g.transform.localPosition = at; g.AddComponent<MeshFilter>().sharedMesh = k.Bake(name); var r = g.AddComponent<MeshRenderer>(); var paint = EstateArt.Get.paint; r.sharedMaterials = k.Shines ? new[] { paint, Glow() } : new[] { paint }; return g;
        }
        static Material glow; public static Material Glow() { if (glow == null) { glow = new Material(EstateArt.Get.paint) { name = "Creature glow" }; glow.EnableKeyword("_EMISSION"); glow.SetTexture("_EmissionMap", glow.mainTexture); glow.SetColor("_EmissionColor", Color.white * 1.6f); } return glow; }

        static GameObject Build(Lore.Kind kind)
        {
            var root = new GameObject(kind.Name); root.transform.SetParent(shelf, false); var body = new GameObject("Body").transform; body.SetParent(root.transform, false); int h = Lore.Hash(kind.Id, 1, 1000); int[] furs = { Kit.Brown, Kit.Bark, Kit.StoneDark, Kit.Sand, Kit.Rust, Kit.Stone, Kit.Dark, Kit.Straw, Kit.Slate, Kit.Pale }, odd = { Kit.Teal, Kit.Ice, Kit.Gold, Kit.Lit, Kit.Red, Kit.Mint }; int main = furs[h % furs.Length], second = furs[(h / 10 + 3) % furs.Length], mark = odd[h / 7 % odd.Length]; float slim = .8f + h % 5 * .1f; var shape = Of(kind);
            void Legs(int pairs, float wide, float front, float back, float high, float thick, int colour) { for (int i = 0; i < pairs; i++) foreach (int s in new[] { -1, 1 }) Part(body, "Leg" + i + (s < 0 ? "L" : "R"), new Vector3(s * wide, high, pairs == 1 ? 0 : Mathf.Lerp(front, back, i / (float)(pairs - 1))), k => { k.Box(0, -high * .5f, 0, thick, high, thick * 1.1f, colour, null, .75f); k.Box(0, -high + .04f, .04f, thick * 1.2f, .08f, thick * 1.6f, Kit.Dark); }); }
            void Eyes(Kit k, float x, float y, float z, float size) { k.Glow = true; foreach (int s in new[] { -1, 1 }) k.Ball(s * x, y, z, size, size, size, mark, 6, 4); k.Glow = false; }
            switch (shape)
            {
                case Shape.Beast:
                    Part(body, "Trunk", new Vector3(0, .78f, 0), k => { k.Ball(0, 0, .3f, .62f * slim, .66f, .8f, main); k.Ball(0, .02f, -.35f, .56f * slim, .58f, .85f, main); k.Ball(0, .16f, .05f, .4f * slim, .42f, 1.1f, second); k.Beam(new Vector3(0, .1f, -.7f), new Vector3(0, .25f - h % 3 * .15f, -1.1f), .1f, second); if (h % 4 == 0) for (int i = 0; i < 5; i++) k.Box(0, .36f, .4f - i * .22f, .06f, .22f, .1f, mark, Quaternion.Euler(-20, 0, 0)); });
                    Part(body, "Head", new Vector3(0, 1.02f, .72f), k => { k.Ball(0, 0, .08f, .36f, .36f, .44f, main); k.Box(0, -.07f, .34f, .2f, .17f, .34f, second, null, .8f); foreach (int s in new[] { -1, 1 }) { if (Any(kind.Name, "hind stag ram yak ox bull hart")) { k.Beam(new Vector3(s * .1f, .14f, 0), new Vector3(s * .32f, .5f, -.1f), .06f, Kit.Cream); k.Beam(new Vector3(s * .32f, .5f, -.1f), new Vector3(s * .24f, .74f, .1f), .045f, Kit.Cream); } else k.Box(s * .13f, .2f, 0, .1f, .2f, .06f, second, Quaternion.Euler(0, 0, s * -14), .4f); } Eyes(k, .13f, .05f, .24f, .06f); });
                    Legs(2, .2f * slim, .42f, -.55f, .72f, .14f, main); break;
                case Shape.Shell:
                    Part(body, "Trunk", new Vector3(0, .5f, 0), k => { k.Ball(0, 0, 0, 1.15f, .5f, 1, second, 9, 5); k.Glow = kind.Id == "M001"; k.Ball(0, .18f, -.03f, 1, .62f, .88f, kind.Id == "M001" ? Kit.Ice : main, 7, 4); k.Glow = false; for (int i = 0; i < 4; i++) k.Tube(-.33f + i * .22f, .5f, -.05f + i % 2 * .15f, .07f, .16f, mark, 5, .01f); });
                    Part(body, "Head", new Vector3(0, .5f, .5f), k => { foreach (int s in new[] { -1, 1 }) { k.Beam(new Vector3(s * .12f, .05f, 0), new Vector3(s * .16f, .3f, .1f), .04f, second); k.Beam(new Vector3(s * .4f, -.05f, 0), new Vector3(s * .5f, -.05f, .38f), .13f, main); k.Box(s * .44f, -.03f, .55f, .24f, .18f, .34f, second, Quaternion.Euler(0, s * -18, 0), .6f); } Eyes(k, .16f, .34f, .1f, .08f); }); Legs(3, .55f, .3f, -.35f, .42f, .09f, second); break;
                case Shape.Snake:
                    for (int i = 0; i < 7; i++) { float t = i / 6f; int n = i; Part(body, "Link" + i, new Vector3(0, .2f + (i == 0 ? .28f : i == 1 ? .1f : 0), .8f - i * .34f), k => { float w = Mathf.Lerp(.34f, .1f, t) * slim; k.Ball(0, 0, 0, w, w, .46f, n % 2 == 0 ? main : second, 7, 4); if (n == 0) { k.Box(0, -.03f, .26f, .2f, .08f, .2f, second); Eyes(k, .1f, .06f, .16f, .055f); } }); } break;
                case Shape.Bird:
                    Part(body, "Trunk", new Vector3(0, .75f, 0), k => { k.Ball(0, 0, 0, .42f, .46f, .8f, main); k.Box(0, .02f, -.55f, .3f, .05f, .5f, second, Quaternion.Euler(12, 0, 0), .6f); }); Part(body, "Head", new Vector3(0, 1.08f, .38f), k => { k.Beam(new Vector3(0, -.28f, -.1f), Vector3.zero, .13f, main); k.Ball(0, 0, .04f, .24f, .24f, .28f, second); k.Box(0, -.02f, .28f, .07f, .07f, .3f, Kit.Gold, null, .3f); Eyes(k, .1f, .04f, .1f, .05f); });
                    foreach (int s in new[] { -1, 1 }) Part(body, s < 0 ? "WingL" : "WingR", new Vector3(s * .18f, .86f, 0), k => { k.Box(s * .5f, 0, -.05f, 1, .05f, .5f, main, null, .9f); k.Box(s * 1.05f, 0, -.12f, .4f, .04f, .36f, second); }); Legs(1, .12f, 0, 0, .55f, .05f, Kit.Gold); break;
                case Shape.Swimmer:
                    Part(body, "Trunk", new Vector3(0, .55f, 0), k => { k.Ball(0, 0, 0, .55f * slim, .62f, 1.35f, main, 8, 5); k.Ball(0, -.12f, .1f, .5f * slim, .4f, 1.1f, Kit.Pale, 8, 4); k.Box(0, .4f, -.1f, .06f, .36f, .5f, second, Quaternion.Euler(-18, 0, 0), .4f); Eyes(k, .24f * slim, .1f, .45f, .09f); }); Part(body, "Tail", new Vector3(0, .55f, -.62f), k => k.Box(0, 0, -.25f, .07f, .7f, .45f, second, null, .6f));
                    bool arms = Any(kind.Name, "squid angler"); if (arms) for (int i = 0; i < 6; i++) { float w = i * Mathf.PI / 3; Part(body, "Arm" + i, new Vector3(Mathf.Cos(w) * .2f, .5f + Mathf.Sin(w) * .18f, .55f), k => k.Beam(Vector3.zero, new Vector3(Mathf.Cos(w) * .35f, Mathf.Sin(w) * .2f - .2f, .8f), .08f, main)); } else Legs(1, .34f, .1f, 0, .4f, .12f, second); break;
                case Shape.Armour:
                    bool bell = kind.Id == "M004" || kind.Id == "M006"; Part(body, "Trunk", new Vector3(0, 1.25f, 0), k => { if (bell) { k.Tube(0, 0, 0, .62f, .9f, Kit.Brass, 10, .36f); k.Tube(0, -.46f, 0, .68f, .12f, Kit.Gold, 10); } else { k.Box(0, .1f, 0, .72f * slim, .7f, .42f, kind.Id == "M003" ? Kit.Iron : main, null, 1.12f); k.Box(0, -.32f, 0, .5f * slim, .3f, .34f, second); foreach (int s in new[] { -1, 1 }) k.Ball(s * .42f * slim, .42f, 0, .3f, .26f, .34f, kind.Id == "M003" ? Kit.Brass : second, 7, 4); } k.Glow = true; k.Tube(0, .1f, bell ? .52f : .22f, .1f, .06f, mark, 8, -1, Quaternion.Euler(90, 0, 0)); });
                    Part(body, "Head", new Vector3(0, 1.88f, 0), k => { k.Tube(0, 0, 0, .19f, .34f, bell ? Kit.Brass : main, 8, .13f); k.Box(0, .02f, .14f, .26f, .07f, .1f, Kit.Ink); Eyes(k, .06f, .02f, .2f, .05f); }); foreach (int s in new[] { -1, 1 }) Part(body, s < 0 ? "ArmL" : "ArmR", new Vector3(s * .5f * slim, 1.6f, 0), k => { k.Box(0, -.3f, 0, .17f, .6f, .18f, main); k.Box(0, -.75f, .05f, .21f, .4f, .24f, second); if (s > 0 && h % 3 != 0) k.Beam(new Vector3(0, -.85f, .1f), new Vector3(0, -.85f, 1.1f), .07f, Kit.Iron); }); Legs(1, .19f, 0, 0, .85f, .2f, second); break;
                case Shape.Plant:
                    Part(body, "Trunk", Vector3.zero, k => { k.Tube(0, .7f, 0, .3f * slim, 1.4f, Kit.Bark, 7, .2f); for (int i = 0; i < 6; i++) { float w = i * 1.05f; k.Beam(new Vector3(Mathf.Cos(w) * .2f, .12f, Mathf.Sin(w) * .2f), new Vector3(Mathf.Cos(w) * .85f, .03f, Mathf.Sin(w) * .85f), .12f, Kit.Bark); } k.Ball(0, 1.5f, 0, 1.1f, .8f, 1.1f, Kit.Green, 8, 5); k.Ball(.25f, 1.85f, .1f, .7f, .5f, .7f, Kit.Mint, 7, 4); Eyes(k, .12f, .95f, .24f, .08f); }); for (int i = 0; i < 4; i++) { float w = i * Mathf.PI / 2 + .6f; Part(body, "Arm" + i, new Vector3(Mathf.Cos(w) * .2f, 1, Mathf.Sin(w) * .2f), k => { k.Beam(Vector3.zero, new Vector3(Mathf.Cos(w) * .8f, .15f, Mathf.Sin(w) * .8f), .08f, Kit.Bark); k.Beam(new Vector3(Mathf.Cos(w) * .8f, .15f, Mathf.Sin(w) * .8f), new Vector3(Mathf.Cos(w) * 1.15f, -.25f, Mathf.Sin(w) * 1.15f), .06f, mark); }); } break;
                case Shape.Spirit:
                    Part(body, "Trunk", new Vector3(0, 1.1f, 0), k => { k.Tube(0, -.35f, 0, .1f, 1, second, 8, .34f); k.Ball(0, .25f, 0, .7f * slim, .5f, .55f, main, 8, 5); k.Glow = true; k.Ball(0, .25f, .12f, .36f, .3f, .4f, mark, 8, 5); }); for (int i = 0; i < 5; i++) { float w = i * 1.257f; Part(body, "Mote" + i, new Vector3(Mathf.Cos(w) * .75f, 1.15f + i % 2 * .3f, Mathf.Sin(w) * .75f), k => { k.Glow = true; k.Ball(0, 0, 0, .13f, .13f, .13f, mark, 6, 4); }); } break;
                default:
                    Part(body, "Trunk", new Vector3(0, .6f, 0), k => { k.Ball(0, .08f, -.4f, .72f * slim, .6f, .9f, main); k.Ball(0, 0, .2f, .42f, .36f, .5f, second); k.Box(0, .3f, -.45f, .16f, .14f, .5f, mark); }); Part(body, "Head", new Vector3(0, .62f, .5f), k => { k.Ball(0, 0, 0, .3f, .28f, .3f, second); foreach (int s in new[] { -1, 1 }) k.Beam(new Vector3(s * .08f, -.08f, .1f), new Vector3(s * .05f, -.2f, .3f), .05f, Kit.Dark); Eyes(k, .1f, .07f, .1f, .07f); }); Legs(4, .42f, .4f, -.35f, .6f, .06f, second); break;
            }
            body.localScale = Vector3.one * Size(kind); return root;
        }

        /// <summary>Moves the parts: walking, waiting, winding up and lying still.</summary>
        public static void Move(Transform root, Dictionary<string, Quaternion> rest, float stride, float tense, float beat, bool down)
        {
            var body = root.GetChild(0); body.localRotation = Quaternion.Euler(down ? 0 : tense * -14, down ? 0 : Mathf.Sin(beat * 30) * tense * 3, down ? 86 : 0); foreach (Transform p in body)
            {
                string n = p.name; if (n[0] == 'L' && n[1] == 'e') { int i = n[3] - '0'; p.localRotation = Quaternion.Euler(Mathf.Sin(stride + (i % 2 == 0 ? 0 : Mathf.PI) + (n[4] == 'L' ? 0 : Mathf.PI)) * 28, 0, 0); }
                else if (n.StartsWith("Wing")) p.localRotation = Quaternion.Euler(0, 0, (n[4] == 'L' ? -1 : 1) * (Mathf.Sin(beat * (stride > 0 ? 9 : 2)) * 32 + 8)); else if (n.StartsWith("Link")) { var at = p.localPosition; at.x = Mathf.Sin(beat * 4 - (n[4] - '0') * .8f) * .16f; p.localPosition = at; }
                else if (n.StartsWith("Arm")) p.localRotation = Quaternion.Euler(-tense * 95 + Mathf.Sin(beat * 1.7f + n[3]) * 6, 0, 0); else if (n.StartsWith("Mote")) { float w = beat * 1.4f + (n[4] - '0') * 1.257f; p.localPosition = new Vector3(Mathf.Cos(w) * .75f, 1.15f + Mathf.Sin(w * 2) * .2f, Mathf.Sin(w) * .75f); } else if (n == "Tail") p.localRotation = Quaternion.Euler(0, Mathf.Sin(beat * 6) * 22, 0); else if (n == "Head") p.localRotation = Quaternion.Euler(tense * 18, Mathf.Sin(beat * .7f) * 16 * (1 - tense), 0);
            }
        }
    }
}
