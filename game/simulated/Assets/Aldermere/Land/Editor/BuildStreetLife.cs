using System;
using System.Collections.Generic;
using System.Linq;
using Aldermere.Town.Editing;
using UnityEditor;
using UnityEngine;

namespace Aldermere.Land.Editing
{
    /// <summary>Builds the small things that make a street feel lived in: smoke, washing and animals. The order of the list is what StreetLife.cs counts on.</summary>
    public static class BuildStreetLife
    {
        [MenuItem("Aldermere/Town/Rebuild smoke, washing and animals", priority = 43)]
        public static void All()
        {
            const string path = "Assets/Aldermere/Town/Models/StreetLife.asset"; AssetDatabase.DeleteAsset(path); var list = new List<Mesh>();
            void Add(string name, Action<Kit> make) { var k = new Kit(); make(k); var m = k.Bake(name); if (list.Count == 0) AssetDatabase.CreateAsset(m, path); else AssetDatabase.AddObjectToAsset(m, path); list.Add(m); }
            Add("Puff", k => k.Ball(0, 0, 0, 1, .86f, 1, Kit.StonePale, 8, 6));
            Add("Hen", k => Hen(k, Kit.Rust, false)); Add("Hen pecking", k => Hen(k, Kit.Rust, true)); Add("White hen", k => Hen(k, Kit.White, false)); Add("White hen pecking", k => Hen(k, Kit.White, true));
            Add("Dog", k => Dog(k, Kit.Brown, 0)); Add("Dog stepping", k => Dog(k, Kit.Brown, 1)); Add("Dog sitting", k => Dog(k, Kit.Brown, 2));
            Add("Cat", k => Cat(k, Kit.Orange, 0)); Add("Cat stepping", k => Cat(k, Kit.Orange, 1)); Add("Cat sitting", k => Cat(k, Kit.Orange, 2));
            Add("Pigeon", k => Pigeon(k, 0)); Add("Pigeon pecking", k => Pigeon(k, 1)); Add("Pigeon wings up", k => Pigeon(k, 2)); Add("Pigeon wings down", k => Pigeon(k, 3));
            Add("Washing A", k => Washing(k, Kit.White, Kit.Teal, Kit.Cream, Kit.Red)); Add("Washing B", k => Washing(k, Kit.Cream, Kit.Navy, Kit.White, Kit.Green)); Add("Washing C", k => Washing(k, Kit.Plum, Kit.White, Kit.Sand, Kit.White));
            var art = AssetDatabase.LoadAssetAtPath<EstateArt>("Assets/Aldermere/Land/Resources/EstateArt.asset"); art.life = list.ToArray(); EditorUtility.SetDirty(art); AssetDatabase.SaveAssets();
        }
        static void Hen(Kit k, int c, bool peck)
        {
            foreach (int s in new[] { -1, 1 }) { k.Box(s * .045f, .06f, 0, .02f, .12f, .02f, Kit.Gold); k.Box(s * .045f, .008f, .02f, .04f, .016f, .07f, Kit.Gold); }
            k.Ball(0, .2f, -.01f, .2f, .2f, .3f, c, 7, 5); k.Box(0, .3f, -.15f, .05f, .16f, .1f, c, Quaternion.Euler(-30, 0, 0), .6f); foreach (int s in new[] { -1, 1 }) k.Ball(s * .095f, .2f, -.02f, .05f, .13f, .2f, c == Kit.White ? Kit.Cream : Kit.Brown, 6, 4);
            using (k.In(peck ? Matrix4x4.TRS(new Vector3(0, .2f, .12f), Quaternion.Euler(125, 0, 0), Vector3.one) : Matrix4x4.TRS(new Vector3(0, .24f, .11f), Quaternion.Euler(12, 0, 0), Vector3.one))) { k.Tube(0, .06f, 0, .05f, .14f, c, 6, .035f); k.Ball(0, .15f, .01f, .09f, .09f, .1f, c, 6, 4); k.Box(0, .15f, .075f, .025f, .025f, .05f, Kit.Gold, null, .4f); k.Box(0, .205f, .01f, .02f, .05f, .07f, Kit.Red); k.Box(0, .11f, .055f, .02f, .035f, .02f, Kit.Red); }
        }
        static void Dog(Kit k, int c, int pose)
        {
            bool sit = pose == 2; using (k.In(Matrix4x4.TRS(new Vector3(0, sit ? .3f : .42f, 0), Quaternion.Euler(sit ? -42 : 0, 0, 0), Vector3.one))) { k.Box(0, 0, 0, .2f, .22f, .52f, c, null, .92f); k.Box(0, .02f, .2f, .23f, .25f, .2f, c); k.Beam(new Vector3(0, .06f, -.25f), new Vector3(0, .26f, -.42f), .05f, c); }
            var head = sit ? new Vector3(0, .66f, .2f) : new Vector3(0, .62f, .34f); k.Beam(sit ? new Vector3(0, .42f, .12f) : new Vector3(0, .46f, .24f), head, .13f, c); k.Box(head.x, head.y, head.z, .17f, .16f, .18f, c); k.Box(0, head.y - .035f, head.z + .14f, .09f, .08f, .14f, Kit.Cream); k.Box(0, head.y - .01f, head.z + .215f, .045f, .035f, .02f, Kit.Soot);
            foreach (int s in new[] { -1, 1 })
            {
                k.Box(s * .08f, head.y + .06f, head.z - .02f, .035f, .13f, .08f, Kit.Bark, Quaternion.Euler(0, 0, s * 12)); k.Box(s * .045f, head.y + .03f, head.z + .092f, .025f, .025f, .01f, Kit.Soot); float swing = pose == 1 ? s * .1f : 0;
                k.Beam(new Vector3(s * .075f, sit ? .4f : .36f, .2f), new Vector3(s * .075f, .02f, .2f + swing), .055f, c); if (sit) { k.Box(s * .1f, .1f, -.1f, .09f, .16f, .2f, c); k.Box(s * .1f, .025f, .03f, .06f, .05f, .16f, c); } else k.Beam(new Vector3(s * .075f, .36f, -.2f), new Vector3(s * .075f, .02f, -.2f - swing), .06f, c);
            }
        }
        static void Cat(Kit k, int c, int pose)
        {
            bool sit = pose == 2; if (sit) { k.Ball(0, .12f, -.04f, .17f, .24f, .22f, c, 7, 5); k.Ball(0, .22f, .02f, .13f, .2f, .14f, c, 7, 5); k.Beam(new Vector3(.08f, .03f, -.12f), new Vector3(.12f, .03f, .1f), .035f, c); } else { k.Ball(0, .2f, 0, .13f, .14f, .34f, c, 7, 5); k.Beam(new Vector3(0, .22f, -.15f), new Vector3(0, .38f, -.26f), .03f, c); }
            var h = sit ? new Vector3(0, .35f, .05f) : new Vector3(0, .28f, .18f); k.Ball(h.x, h.y, h.z, .12f, .11f, .11f, c, 7, 5); k.Box(0, h.y - .015f, h.z + .055f, .045f, .03f, .025f, Kit.White); foreach (int s in new[] { -1, 1 })
            {
                k.Box(s * .035f, h.y + .06f, h.z, .035f, .05f, .02f, c, Quaternion.Euler(0, 0, -s * 8), .2f); k.Box(s * .025f, h.y + .015f, h.z + .052f, .014f, .018f, .01f, Kit.Soot); float swing = pose == 1 ? s * .05f : 0; k.Beam(new Vector3(s * .04f, sit ? .2f : .17f, .1f), new Vector3(s * .04f, .01f, .1f + swing), .03f, c); if (!sit) k.Beam(new Vector3(s * .04f, .17f, -.1f), new Vector3(s * .04f, .01f, -.1f - swing), .03f, c);
            }
        }
        static void Pigeon(Kit k, int pose)
        {
            bool fly = pose > 1; if (!fly) foreach (int s in new[] { -1, 1 }) k.Box(s * .025f, .025f, 0, .012f, .05f, .02f, Kit.Orange); k.Ball(0, .1f, 0, .1f, .1f, .21f, Kit.Slate, 6, 4); k.Box(0, .095f, -.13f, .06f, .015f, .1f, Kit.StoneDark);
            var h = pose == 1 ? new Vector3(0, .05f, .13f) : new Vector3(0, .17f, .09f); k.Beam(new Vector3(0, .12f, .06f), h, .05f, Kit.Teal); k.Ball(h.x, h.y, h.z, .06f, .06f, .065f, Kit.Slate, 6, 4); k.Box(0, h.y - .005f, h.z + .04f, .015f, .015f, .03f, Kit.Brass);
            foreach (int s in new[] { -1, 1 }) if (fly) k.Box(s * .14f, .13f + (pose == 2 ? .07f : -.05f), 0, .24f, .015f, .11f, Kit.StoneLight, Quaternion.Euler(0, 0, s * (pose == 2 ? 38 : -28))); else k.Box(s * .05f, .11f, -.02f, .015f, .06f, .16f, Kit.StoneLight);
        }
        // A line on two arms along a wall. Zero is where the arms meet the wall, forward runs along it.
        static void Washing(Kit k, int a, int b, int c, int d)
        {
            foreach (int s in new[] { -1, 1 }) { k.Beam(new Vector3(0, 0, s * 1.5f), new Vector3(.5f, 0, s * 1.5f), .05f, Kit.Timber); k.Beam(new Vector3(0, -.3f, s * 1.5f), new Vector3(.36f, -.02f, s * 1.5f), .035f, Kit.Timber); } k.Box(.44f, .03f, 0, .015f, .015f, 3, Kit.Straw);
            void Cloth(float z, float w, float h, int colour) { k.Box(.44f, .03f - h / 2, z, .025f, h, w, colour); } Cloth(-1.1f, .5f, .75f, a); Cloth(-.45f, .5f, .5f, b); k.Box(.44f, -.05f, -.45f, .03f, .15f, .8f, b); Cloth(.2f, .34f, .62f, c); foreach (float z in new[] { .72f, .9f }) Cloth(z, .13f, .7f, d); k.Box(.44f, -.03f, .81f, .03f, .13f, .31f, d); Cloth(1.24f, .22f, .34f, c);
        }
    }
}
