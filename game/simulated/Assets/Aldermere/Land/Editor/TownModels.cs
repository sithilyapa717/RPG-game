using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using K = Aldermere.Town.Editing.Kit;
using Gap = Aldermere.Town.Editing.Kit.Gap;

namespace Aldermere.Town.Editing
{
    // Placeholder models for the town, drawn in the same style as the first market models. Front doors face +z.
    public static partial class TownModels
    {
        public sealed class Leaf { public Vector3 Hinge; public float Wide, High, Swing; public int Colour; } // one swinging door
        public sealed class Model { public Kit Kit = new Kit(); public List<Leaf> Doors = new List<Leaf>(); public Vector2 Room; public float Floor; public Place Place; public string House; public List<Vector3> Lamps = new List<Vector3>(); }
        static readonly int[] Walls = { K.Plaster, K.Cream, K.Sand }, Roofs = { K.Clay, K.Slate, K.Oak }, Shutters = { K.Teal, K.Rust, K.Green };

        public static readonly Dictionary<string, Func<Model>> All = new Dictionary<string, Func<Model>>();
        static void Add(string name, Action<Model, Kit> draw) => All[name] = () => { var m = new Model(); draw(m, m.Kit); return m; };

        /// <summary>Everything drawn for the places outside the city.</summary>
        public static readonly List<string> EstateNames = new List<string>();
        static TownModels()
        {
            // ---------- ordinary homes: six shapes in three colour schemes ----------
            for (int i = 0; i < 3; i++)
            {
                int c = i; string n = (i + 1).ToString();
                Add("HouseA" + n, (m, k) => { Closed(k, 3.1f, 3.2f, 2.7f, 2.3f, Walls[c], Roofs[c], Shutters[c]); k.Chimney(1.7f, -1, 3, 5.7f); k.Barrel(-2.6f, 0, 3.7f); });
                Add("HouseB" + n, (m, k) => { Closed(k, 2.9f, 3.3f, 2.6f, 2.4f, Walls[(c + 1) % 3], Roofs[(c + 2) % 3], Shutters[c], 2.4f); k.Chimney(-1.6f, -1.2f, 5, 8.4f); });
                Add("HouseC" + n, (m, k) => { Closed(k, 4.1f, 2.9f, 2.5f, 2.1f, Walls[c], Roofs[(c + 1) % 3], Shutters[(c + 1) % 3]); k.Chimney(-2.6f, -0.6f, 3, 5.4f); k.Crate(3.4f, 0, 3.35f, 0.6f); k.Sack(2.7f, 0, 3.4f); });
                Add("HouseD" + n, (m, k) => { Turned(k, 2.4f, 3.9f, 2.7f, 2.3f, Walls[(c + 2) % 3], Roofs[c], Shutters[c], 2.4f); });
                Add("HouseE" + n, (m, k) => { Closed(k, 2.8f, 2.8f, 2.4f, 2, Walls[(c + 1) % 3], K.Straw, Shutters[(c + 2) % 3]); k.Chimney(1.5f, 0.2f, 2.6f, 5.1f, K.Stone); k.Box(2.2f, 0.35f, 3.35f, 1, 0.7f, 0.5f, K.Oak); });
                Add("HouseF" + n, (m, k) => { Turned(k, 3.2f, 3.3f, 2.6f, 2.6f, Walls[c], Roofs[(c + 2) % 3], Shutters[c]); k.Chimney(2.2f, -1.4f, 2.6f, 5.6f); k.Barrel(-2.7f, 0, 3.75f); k.Barrel(-2, 0, 3.8f, 0.28f, 0.75f); });
            }
            Add("ShopHouse", (m, k) => { Closed(k, 3.6f, 3.5f, 2.8f, 2.4f, K.Cream, K.Slate, K.Green, 2.4f); k.Sign(1.6f, 3.1f, 3.6f, K.Green, s => { s.Tube(0, 0, 0.02f, 0.16f, 0.04f, K.White, 8, -1, Quaternion.Euler(90, 0, 0)); s.Box(0, 0.18f, 0.02f, 0.12f, 0.1f, 0.05f, K.White); }); });

            // ---------- buildings the twelve residents live and work in: open inside ----------
            for (int i = 0; i < 3; i++) { int c = i; Add("SmallHome" + (i + 1), (m, k) => { Open(m, 3.3f, 3, 2.6f, 2.2f, Walls[c], Roofs[(c + 1) % 3], Shutters[c], 1.4f, 0); k.Chimney(0, -2.6f, 2.4f, 5.6f); k.Barrel(2.8f, 0, 3.55f, 0.28f, 0.75f); }); }
            Add("Smithy", (m, k) =>
            {
                Open(m, 4.4f, 3.7f, 3, 2.5f, K.StoneLight, K.Slate, -1, 3.6f, 0, false, true); Hearth(k, 2.6f, -2.9f);
                k.Sign(-3.2f, 3, 3.8f, K.Dark, s => { s.Box(0, 0.02f, 0.02f, 0.4f, 0.12f, 0.06f, K.Silver); s.Box(0, -0.12f, 0.02f, 0.14f, 0.2f, 0.06f, K.Silver); });
                k.Barrel(3.9f, 0, 4.4f); k.Box(-3.8f, 0.5f, 4.35f, 0.9f, 0.1f, 0.6f, K.Oak); foreach (int s in new[] { -1, 1 }) k.Box(-3.8f + s * 0.35f, 0.25f, 4.35f, 0.1f, 0.5f, 0.5f, K.Wood); for (int i = 0; i < 4; i++) k.Box(-4.05f + i * 0.17f, 0.58f, 4.35f, 0.06f, 0.06f, 0.7f, K.Iron);
            });
            Add("Storehouse", (m, k) => { Open(m, 4.4f, 3.7f, 3.1f, 2.3f, K.Oak, K.Clay, -1, 2.6f, 0); for (int i = 0; i < 3; i++) k.Crate(3.2f - i * 0.85f, 0, 4.4f, 0.7f); k.Crate(2.8f, 0.7f, 4.4f, 0.6f, K.Light); k.Sack(-3.4f, 0, 4.3f); k.Sack(-2.9f, 0, 4.45f, K.Straw); });
            Add("FoodShop", (m, k) => { Open(m, 4.4f, 3.7f, 2.9f, 2.4f, K.Plaster, K.Clay, K.Green, 1.6f, 2.2f); Awning(k, 2.75f, 2.35f, 3.7f, 2.5f, K.Red); k.Crate(3.6f, 0, 4.5f, 0.6f); Goods(k, 3.6f, 0.62f, 4.5f, K.Red); k.Crate(2.9f, 0, 4.5f, 0.6f); Goods(k, 2.9f, 0.62f, 4.5f, K.Orange); k.Sign(-3.3f, 3, 3.8f, K.Gold, s => s.Ball(0, 0, 0.03f, 0.42f, 0.26f, 0.12f, K.Oak)); });
            Add("Tavern", (m, k) =>
            {
                Open(m, 4.4f, 3.7f, 2.9f, 2.6f, K.Plaster, K.Tile, K.Teal, 1.7f, 1.6f, true); k.Chimney(-3, -2.2f, 5, 9.3f);
                k.Sign(-3.3f, 3.1f, 4.1f, K.Rust, s => { s.Tube(0, -0.02f, 0.04f, 0.13f, 0.28f, K.Gold, 8); s.Box(0.17f, -0.02f, 0.04f, 0.05f, 0.18f, 0.05f, K.Gold); s.Tube(0, 0.15f, 0.04f, 0.15f, 0.06f, K.White, 8); });
                k.Box(-3.2f, 0.45f, 4.8f, 1.7f, 0.1f, 0.42f, K.Oak); foreach (int s in new[] { -1, 1 }) k.Box(-3.2f + s * 0.65f, 0.22f, 4.8f, 0.1f, 0.44f, 0.36f, K.Wood); k.Barrel(3.8f, 0, 4.5f); k.Barrel(3.1f, 0, 4.55f);
            });
            Add("WeaverShop", (m, k) => { Open(m, 4.4f, 3.7f, 2.9f, 2.3f, K.Cream, K.Slate, K.Plum, 1.6f, 2.2f); k.Box(-3.3f, 1.8f, 4.9f, 0.09f, 0.09f, 2, K.Wood); foreach (int s in new[] { 0, 1 }) k.Box(-3.3f, 0.9f, 4 + s * 1.8f, 0.09f, 1.8f, 0.09f, K.Wood); k.Box(-3.3f, 1.25f, 4.6f, 0.04f, 1.1f, 0.7f, K.Navy); k.Box(-3.3f, 1.3f, 5.3f, 0.04f, 1, 0.6f, K.Red); });
            Add("LetterOffice", (m, k) => { Open(m, 4.4f, 3.7f, 2.9f, 2.4f, K.White, K.Slate, K.Slate, 1.5f, 1.6f); k.Sign(-3.2f, 3, 3.8f, K.Navy, s => { s.Box(0, 0, 0.02f, 0.44f, 0.28f, 0.04f, K.White); s.Box(0, 0, 0.05f, 0.1f, 0.1f, 0.03f, K.Red); }); k.Box(3.6f, 0.6f, 4.05f, 0.5f, 1.2f, 0.4f, K.Slate); k.Box(3.6f, 0.95f, 4.27f, 0.32f, 0.06f, 0.02f, K.Ink); });

            // ---------- workshops with an open front yard ----------
            Add("OpenForge", (m, k) => { Yard(k, 5, 4, K.StoneLight, K.Slate); Hearth(k, 1.6f, -2.6f); k.Glow = true; k.Box(1.6f, 1.02f, -2.2f, 1.1f, 0.1f, 0.6f, K.Fire); k.Glow = false; foreach (float x in new[] { -3.4f, 3.4f, 0.2f }) { k.Tube(x, 0.4f, 4.3f, 0.32f, 0.8f, K.Wood, 8); k.Box(x, 0.9f, 4.3f, 0.75f, 0.2f, 0.28f, K.Iron); k.Solid(x, 0.5f, 4.3f, 0.7f, 1, 0.5f); } k.Barrel(-4.4f, 0, 2.6f); });
            Add("WeavingShed", (m, k) => { Yard(k, 6, 4, K.Cream, K.Oak); foreach (float x in new[] { -4.2f, -1.6f, 1.6f, 4.2f }) using (k.In(new Vector3(x, 0, 4.1f))) { foreach (int s in new[] { -1, 1 }) k.Box(s * 0.7f, 0.9f, 0, 0.1f, 1.8f, 0.4f, K.Wood); k.Box(0, 1.75f, 0, 1.5f, 0.1f, 0.12f, K.Wood); k.Box(0, 1.15f, 0, 1.2f, 1.1f, 0.03f, x < 0 ? K.Slate : K.Gold); k.Solid(0, 0.9f, 0, 1.5f, 1.8f, 0.3f); } });
            Add("Workshop", (m, k) => { Yard(k, 5, 4, K.Oak, K.Straw); using (k.In(new Vector3(-2.6f, 0, 4.4f))) { k.Box(0, 0.8f, 0, 2.2f, 0.1f, 0.8f, K.Plank); foreach (int s in new[] { -1, 1 }) k.Box(s * 0.95f, 0.4f, 0, 0.1f, 0.8f, 0.7f, K.Wood); } for (int i = 0; i < 5; i++) k.Box(2.6f, 0.12f + i * 0.13f, 4.4f, 2.6f - i * 0.2f, 0.11f, 0.5f, i % 2 == 0 ? K.Plank : K.Light); });

            // ---------- landmarks ----------
            Add("CourtHall", (m, k) =>
            {
                Closed(k, 9, 5.6f, 4.6f, 3, K.StonePale, K.Slate, -1, 0, K.StoneDark, 2.2f); for (int i = 0; i < 5; i++) if (i != 2) { float x = -6.4f + i * 3.2f; k.Tube(x, 2.4f, 6.9f, 0.34f, 4.6f, K.StonePale, 10, 0.28f); k.Solid(x, 2.4f, 6.9f, 0.6f, 4.6f, 0.6f); k.Box(x, 4.7f, 6.9f, 0.85f, 0.22f, 0.85f, K.StoneLight); }
                k.Box(0, 5, 6.6f, 14.4f, 0.5f, 1.4f, K.StoneLight); for (int i = 0; i < 3; i++) k.Wall(0, 0.06f + i * 0.1f, 7.3f - i * 0.3f, 14.4f, 0.13f + i * 0.2f, 0.9f, K.StoneLight); k.Box(0, 5.9f, 5.8f, 2, 1.3f, 0.2f, K.Navy); k.Tube(0, 5.95f, 5.93f, 0.42f, 0.06f, K.Brass, 12, -1, Quaternion.Euler(90, 0, 0));
            });
            Add("LanternHouse", (m, k) =>
            {
                Closed(k, 6, 5.4f, 3, 2.8f, K.Cream, K.Tile, K.Gold, 2.6f); k.Chimney(-3.4f, -2, 5.6f, 9.3f); foreach (int s in new[] { -1, 1 }) { k.Box(s * 1.7f, 1.6f, 6.1f, 0.16f, 3.2f, 0.16f, K.Timber); k.Box(s * 1.7f, 2.5f, 6.35f, 0.3f, 0.45f, 0.3f, K.Iron); k.Glow = true; k.Box(s * 1.7f, 2.5f, 6.35f, 0.22f, 0.35f, 0.34f, K.Lit); k.Glow = false; m.Lamps.Add(new Vector3(s * 1.7f, 2.5f, 6.6f)); }
                k.Box(0, 3.2f, 6, 4, 0.16f, 1.6f, K.Tile, Quaternion.Euler(12, 0, 0)); k.Tube(0, 9.6f, 0, 0.5f, 1.1f, K.Brass, 6); k.Glow = true; k.Tube(0, 9.65f, 0, 0.55f, 0.75f, K.Lit, 6); k.Glow = false; k.Tube(0, 10.5f, 0, 0.75f, 0.7f, K.Slate, 6, 0); k.Box(4, 0.45f, 6.2f, 2.4f, 0.1f, 0.4f, K.Oak); foreach (int s in new[] { -1, 1 }) k.Box(4 + s, 0.22f, 6.2f, 0.1f, 0.44f, 0.36f, K.Wood);
            });
            Add("Inn", (m, k) => { Closed(k, 4.7f, 4.6f, 3, 2.9f, K.Plaster, K.Oak, K.Rust, 2.7f); k.Chimney(-3, -1.8f, 5.6f, 9.7f); k.Sign(2.4f, 3, 4.7f, K.Rust, s => { s.Tube(0, -0.02f, 0.04f, 0.13f, 0.28f, K.Gold, 8); s.Tube(0, 0.15f, 0.04f, 0.15f, 0.06f, K.White, 8); }); k.Barrel(3.9f, 0, 5.1f); k.Barrel(3.2f, 0, 5.15f); });
            Add("GuildHall", (m, k) => { Closed(k, 6.2f, 4.8f, 3.2f, 3, K.Plaster, K.Rust, K.Navy, 2.7f); k.Chimney(4, -1.8f, 5.8f, 9.8f, K.Stone); foreach (int s in new[] { -1, 1 }) { k.Box(s * 4.4f, 4.4f, 5.4f, 1.1f, 2.4f, 0.05f, K.Red); k.Box(s * 4.4f, 5.65f, 5.4f, 1.3f, 0.08f, 0.1f, K.Brass); k.Box(s * 4.4f, 4.6f, 5.45f, 0.5f, 0.5f, 0.03f, K.Gold, Quaternion.Euler(0, 0, 45)); } Board(k, 2.8f, 5.6f); });
            Add("Temple", (m, k) =>
            {
                using (k.In(new Vector3(0, 0, -2))) Turned(k, 6.4f, 12, 6.2f, 4.6f, K.White, K.Slate, -1, 0, K.StoneDark, 2.4f);
                using (k.In(new Vector3(0, 0, 11.6f)))
                {
                    k.Plinth(2.6f, 2.6f, 0.3f); foreach (int s in new[] { -1, 1 }) { k.Wall(s * 1.9f, 2, 0, 1.4f, 4, 5.2f, K.White); k.Box(s * 2.3f, 6, 2.62f, 0.6f, 12, 0.16f, K.StoneLight); } k.Wall(0, 8.4f, 0, 5.2f, 8.8f, 5.2f, K.White); k.Door(0, 0.6f, 2.3f, 3.2f, K.Oak, K.StoneDark); foreach (float y in new[] { 4.1f, 8.6f, 12.7f }) k.Box(0, y, 0, 5.6f, 0.3f, 5.6f, K.StoneLight);
                    foreach (int s in new[] { -1, 1 }) foreach (int t in new[] { -1, 1 }) k.Wall(s * 2.2f, 14.2f, t * 2.2f, 0.7f, 2.8f, 0.7f, K.White); k.Ball(0, 13.9f, 0, 1.5f, 1.5f, 1.5f, K.Brass, 10, 6); k.Box(0, 15.7f, 0, 5.7f, 0.3f, 5.7f, K.StoneLight); k.Tube(0, 18.6f, 0, 3.9f, 5.6f, K.Slate, 4, 0, Quaternion.Euler(0, 45, 0)); k.Tube(0, 21.8f, 0, 0.09f, 1.5f, K.Brass, 6); k.Ball(0, 22.7f, 0, 0.6f, 0.6f, 0.6f, K.Gold, 8, 6);
                    k.Glow = true; k.Tube(0, 6.6f, 2.66f, 0.95f, 0.1f, K.Lit, 12, -1, Quaternion.Euler(90, 0, 0)); k.Glow = false; for (int i = 0; i < 6; i++) k.Box(0, 6.6f, 2.72f, 0.07f, 1.9f, 0.05f, K.Brass, Quaternion.Euler(0, 0, i * 30));
                }
            });
            Add("School", (m, k) => { Closed(k, 6.3f, 4.2f, 3, 2.4f, K.White, K.Clay, K.Slate, 0, K.StoneDark, 1.8f); k.Box(0, 5.9f, 0, 1.1f, 1.1f, 1.1f, K.White); k.Tube(0, 7, 0, 0.95f, 1.1f, K.Slate, 4, 0, Quaternion.Euler(0, 45, 0)); k.Ball(0, 6, 0.6f, 0.4f, 0.45f, 0.2f, K.Brass); });
            Add("Clinic", (m, k) => { Closed(k, 4.4f, 3.9f, 2.8f, 2.3f, K.White, K.Green, K.Green, 0); k.Sign(1.9f, 3, 4, K.White, s => { s.Box(0, 0, 0.02f, 0.12f, 0.4f, 0.04f, K.Red); s.Box(0, 0, 0.02f, 0.4f, 0.12f, 0.04f, K.Red); }); });
            Add("Bakery", (m, k) => { Closed(k, 3.9f, 3.8f, 2.7f, 2.2f, K.Sand, K.Clay, K.Orange, 0); k.Tube(-3.9f, 1, -1.4f, 1.5f, 2, K.Brick, 9, 0.8f); k.Chimney(-3.9f, -1.4f, 1.6f, 4.8f); k.Crate(2.9f, 0, 4.4f, 0.6f); Goods(k, 2.9f, 0.62f, 4.4f, K.Straw); });
            Add("Mill", (m, k) =>
            {
                Closed(k, 4.2f, 4.6f, 3.2f, 2.8f, K.StoneLight, K.Oak, K.Brown, 2.6f); k.Chimney(-2.4f, -2, 5.6f, 9.2f); // the wheel hangs over the river bank
                using (k.In(Matrix4x4.TRS(new Vector3(-5.1f, 1.1f, 0), Quaternion.Euler(0, 0, 90), Vector3.one))) { k.Tube(0, 0, 0, 0.22f, 2, K.Wood, 8); for (int i = 0; i < 12; i++) { var q = Quaternion.Euler(0, i * 30, 0); var o = q * Vector3.forward; k.Box(o.x * 1.3f, -0.45f, o.z * 1.3f, 0.12f, 0.1f, 2.7f, K.Wood, q); k.Box(o.x * 1.3f, 0.45f, o.z * 1.3f, 0.12f, 0.1f, 2.7f, K.Wood, q); k.Box(o.x * 2.6f, 0, o.z * 2.6f, 1.45f, 1.05f, 0.1f, K.Oak, q); } }
            });
            Add("Barn", (m, k) => { Closed(k, 6.8f, 4.4f, 3.6f, 3.2f, K.Oak, K.Straw, -1, 0, K.Wood, 3.2f); for (int i = 0; i < 3; i++) k.Sack(4.6f + i * 0.6f, 0, 4.9f, i == 1 ? K.Straw : K.Sand); });
            Add("Warehouse", (m, k) => { Closed(k, 7.4f, 5.4f, 3.8f, 2.8f, K.Oak, K.Slate, -1, 0, K.Wood, 3); k.Beam(new Vector3(0, 5.6f, 4.6f), new Vector3(0, 5.6f, 7), 0.2f, K.Wood); k.Beam(new Vector3(0, 5.5f, 6.8f), new Vector3(0, 3.8f, 6.8f), 0.04f, K.Sand); k.Crate(0, 3, 6.8f, 0.8f); for (int i = 0; i < 4; i++) k.Crate(-6 + i * 0.95f, 0, 6.1f, 0.8f, i % 2 == 0 ? K.Plank : K.Light); k.Crate(-5.5f, 0.8f, 6.1f, 0.7f); for (int i = 0; i < 3; i++) k.Barrel(4.4f + i * 0.75f, 0, 6.1f); });
            Add("Guardhouse", (m, k) => { Closed(k, 2.6f, 2.8f, 2.8f, 1.8f, K.Stone, K.Slate, K.Red, 0, K.StoneDark); foreach (float x in new[] { 1.5f, 1.9f, 2.3f }) { k.Beam(new Vector3(x, 0, 3.3f), new Vector3(x, 2.2f, 3.05f), 0.05f, K.Wood); k.Tube(x, 2.35f, 3.03f, 0.07f, 0.3f, K.Silver, 4, 0); } });
            Add("Stable", (m, k) => { Yard(k, 6.5f, 4, K.Oak, K.Straw); foreach (float x in new[] { -4.3f, 0, 4.3f }) Horse(k, x, 0.6f, x == 0 ? K.Brown : K.Bark, x > 0 ? 200 : 170); foreach (float x in new[] { -2.1f, 2.1f }) k.Wall(x, 0.8f, -0.4f, 0.12f, 1.6f, 6, K.Wood); });
            Add("Manor", (m, k) =>
            {
                using (k.In(new Vector3(0, 0, -4.5f))) Closed(k, 9, 5.4f, 4, 3.8f, K.StonePale, K.Navy, K.Slate, 3.6f, K.StoneDark, 2.4f); foreach (int s in new[] { -1, 1 }) { using (k.In(new Vector3(s * 12.4f, 0, -0.5f))) Turned(k, 3.6f, 8.6f, 3.8f, 3.2f, K.StonePale, K.Navy, K.Slate, 0, K.StoneDark, 1.5f, false); using (k.In(new Vector3(s * 9.4f, 0, 1.6f))) { k.Tube(0, 5, 0, 1.7f, 10, K.StoneLight, 10); k.Solid(0, 5, 0, 3, 10, 3); k.Tube(0, 11.6f, 0, 2.2f, 3.4f, K.Navy, 10, 0); k.Box(0, 13.9f, 0, 0.06f, 1.4f, 0.06f, K.Brass); k.Box(0.45f, 14.3f, 0, 0.9f, 0.5f, 0.04f, K.Red); } }
                for (int i = 0; i < 3; i++) k.Wall(0, i * 0.1f, 1.9f - i * 0.4f, 4.4f, 0.2f + i * 0.14f, 1, K.StoneLight); k.Chimney(-5.4f, -6, 7, 13.2f, K.Stone); k.Chimney(5.4f, -6, 7, 13.2f, K.Stone);
            });

            // ---------- walls, gate, bridge ----------
            Add("Gatehouse", (m, k) =>
            {
                foreach (int s in new[] { -1, 1 }) { k.Wall(s * 4.6f, 3.2f, 0, 3, 7.6f, 3.4f, K.Stone); for (int i = 0; i < 4; i++) foreach (int t in new[] { -1, 1 }) k.Box(s * 4.6f - 1.2f + i * 0.8f, 7.35f, t * 1.6f, 0.45f, 0.7f, 0.3f, K.StoneLight); k.Box(s * 4.6f, 6.7f, 0, 3.3f, 0.3f, 3.7f, K.StoneDark); k.Box(s * 4.6f, 4.6f, 1.75f, 0.4f, 1.2f, 0.06f, K.Ink); k.Box(s * 4.6f, 2.7f, 1.78f, 1, 1.7f, 0.05f, K.Red); k.Box(s * 4.6f, 2.8f, 1.82f, 0.4f, 0.4f, 0.03f, K.Gold, Quaternion.Euler(0, 0, 45)); k.Glow = true; k.Box(s * 2.95f, 2.6f, 1.9f, 0.24f, 0.36f, 0.24f, K.Lit); k.Glow = false; m.Lamps.Add(new Vector3(s * 2.8f, 2.7f, 2.3f)); using (k.In(new Vector3(s * 3, 0, 0.6f), s * -8)) { k.Wall(0, 1.9f, 1.4f, 0.16f, 3.7f, 2.7f, K.Oak); foreach (float y in new[] { 0.7f, 2, 3.2f }) k.Box(0, y, 1.4f, 0.2f, 0.16f, 2.75f, K.Iron); } }
                k.Wall(0, 5.4f, 0, 6.4f, 1.7f, 2.6f, K.Stone); k.Box(0, 4.6f, 0, 6.6f, 0.24f, 2.8f, K.StoneDark); for (int i = 0; i < 6; i++) foreach (int t in new[] { -1, 1 }) k.Box(-2.5f + i, 6.55f, t * 1.15f, 0.55f, 0.6f, 0.3f, K.StoneLight); foreach (int s in new[] { -1, 1 }) k.Beam(new Vector3(s * 3.05f, 3.4f, 0), new Vector3(s * 2, 4.55f, 0), 0.5f, K.StoneDark, 2.6f);
            });
            Add("WallPiece", (m, k) => { k.Wall(0, 1.5f, 0, 8.04f, 4.4f, 1, K.Stone); k.Box(0, 3.75f, 0, 8.04f, 0.16f, 1.24f, K.StoneDark); for (int i = 0; i < 6; i++) k.Box(-3.35f + i * 1.34f, 4.1f, 0.35f, 0.72f, 0.6f, 0.3f, K.StoneLight); for (int i = 0; i < 9; i++) foreach (int t in new[] { -1, 1 }) k.Box(-3.4f + i * 0.85f, 0.6f + i * 37 % 5 * 0.6f, t * 0.51f, 0.6f, 0.26f, 0.03f, i % 2 == 0 ? K.StoneLight : K.StoneDark); });
            Add("WallTower", (m, k) => { k.Tube(0, 2.6f, 0, 2, 7.2f, K.Stone, 10, 1.85f); k.Solid(0, 2.6f, 0, 3.4f, 7.2f, 3.4f); k.Tube(0, 6.3f, 0, 2.2f, 0.4f, K.StoneDark, 10); for (int i = 0; i < 8; i++) { var q = Quaternion.Euler(0, i * 45, 0); var o = q * Vector3.forward * 1.95f; k.Box(o.x, 6.8f, o.z, 0.7f, 0.7f, 0.3f, K.StoneLight, q); } });
            Add("BridgePost", (m, k) => { foreach (int s in new[] { -1, 1 }) { k.Wall(s * 4.2f, 1.2f, 0, 0.9f, 2.4f, 0.9f, K.Stone); k.Box(s * 4.2f, 2.5f, 0, 1.1f, 0.2f, 1.1f, K.StoneLight); k.Glow = true; k.Box(s * 4.2f, 2.85f, 0, 0.3f, 0.45f, 0.3f, K.Lit); k.Glow = false; k.Box(s * 4.2f, 3.15f, 0, 0.5f, 0.12f, 0.5f, K.Iron); m.Lamps.Add(new Vector3(s * 4.2f, 3, 0.4f)); } });
            Add("Bridge", (m, k) =>
            {
                // 60 m long, square to the river; the deck rises gently to the middle
                const int n = 30; float Deck(float z) => 0.12f + 1.1f * (1 - z * z / 900); for (int i = 0; i < n; i++)
                {
                    float a = -30 + i * 2, b = a + 2, y = Deck(a), y2 = Deck(b), t = Mathf.Atan2(y - y2, 2) * Mathf.Rad2Deg; var q = Quaternion.Euler(t, 0, 0); float mid = (y + y2) / 2;
                    k.Wall(0, mid - 0.35f, a + 1, 7, 0.7f, 2.03f, i % 2 == 0 ? K.StoneLight : K.Stone, q); foreach (int s in new[] { -1, 1 }) { k.Wall(s * 3.3f, mid + 0.45f, a + 1, 0.42f, 0.95f, 2.03f, i % 2 == 0 ? K.Stone : K.StoneLight, q); k.Box(s * 3.3f, mid + 0.97f, a + 1, 0.56f, 0.12f, 2.05f, K.StoneDark, q); }
                }
                foreach (float z in new[] { -20f, -10, 0, 10, 20 }) { float d = Mathf.Abs(z) > 15 ? 5 : 7.4f; k.Wall(0, Deck(z) - 0.6f - d / 2, z, 7.2f, d, 2.2f, K.Stone); foreach (int s in new[] { -1, 1 }) k.Tube(s * 3.6f, Deck(z) - 0.8f - d / 2, z, 1.25f, d, K.StoneDark, 6); }
                foreach (float z in new[] { -15f, -5, 5, 15 }) for (int i = 0; i < 8; i++) { float a = (i + 0.5f) / 8 * Mathf.PI, r = 3.95f; k.Box(0, Deck(z) - 4 + Mathf.Sin(a) * 3.3f, z + Mathf.Cos(a) * r, 6.8f, 0.9f, 1.75f, i % 2 == 0 ? K.Stone : K.StoneDark, Quaternion.Euler(-(a * Mathf.Rad2Deg - 90) * 0.9f, 0, 0)); }
            });
            Add("Wharf", (m, k) => { k.Wall(0, 0, 0, 22, 0.3f, 6, K.Plank); for (int i = 0; i < 22; i++) k.Box(-10.5f + i, 0.16f, 0, 0.94f, 0.04f, 6, i % 3 == 0 ? K.Oak : K.Plank); for (int i = 0; i < 6; i++) { k.Tube(-10 + i * 4, -2.6f, -2.6f, 0.2f, 5.6f, K.Wood, 6); k.Tube(-10 + i * 4, 0.5f, -2.8f, 0.16f, 0.9f, K.Wood, 6); } k.Wall(6, 1.8f, -0.8f, 0.4f, 3.6f, 0.4f, K.Wood); k.Beam(new Vector3(6, 3.4f, 0.6f), new Vector3(6, 4.6f, -4.4f), 0.26f, K.Wood); k.Beam(new Vector3(6, 4.4f, -4.2f), new Vector3(6, 1.2f, -4.2f), 0.05f, K.Sand); k.Crate(6, 0.4f, -4.2f, 0.8f); for (int i = 0; i < 4; i++) k.Crate(-7 + i * 1.1f, 0.18f, 1.4f, 0.8f, i % 2 == 0 ? K.Plank : K.Light); for (int i = 0; i < 3; i++) k.Barrel(0.4f + i * 0.8f, 0.18f, 1.6f); });

            // ---------- street furniture ----------
            int[] cloths = { K.Red, K.Navy, K.Gold, K.Green }; for (int i = 0; i < 4; i++) { int c = i; Add("Stall" + "ABCD"[i], (m, k) => { Awning(k, 0, 2.45f, -0.9f, 3.8f, cloths[c], 2); foreach (int s in new[] { -1, 1 }) foreach (float z in new[] { -0.9f, 1.05f }) k.Box(s * 1.8f, 1.2f, z, 0.12f, 2.4f, 0.12f, K.Wood); k.Wall(0, 0.45f, 0.25f, 3.4f, 0.9f, 0.7f, K.Oak); k.Box(0, 0.93f, 0.25f, 3.6f, 0.07f, 0.85f, K.Plank); for (int j = 0; j < 4; j++) { k.Box(-1.25f + j * 0.83f, 1.02f, 0.3f, 0.75f, 0.12f, 0.6f, K.Wood); Goods(k, -1.25f + j * 0.83f, 1.06f, 0.3f, new[] { K.Red, K.Orange, K.Green, K.Straw, K.Plum, K.Clay }[(j + c) % 6]); } k.Crate(2.3f, 0, -0.5f, 0.55f); k.Barrel(-2.35f, 0, -0.4f, 0.28f, 0.8f); }); }
            Add("Well", (m, k) => { for (int i = 0; i < 10; i++) { var q = Quaternion.Euler(0, i * 36, 0); var o = q * Vector3.forward; k.Box(o.x, 0.42f, o.z, 0.7f, 0.9f, 0.3f, i % 2 == 0 ? K.Stone : K.StoneLight, q); } k.Solid(0, 0.45f, 0, 2, 0.9f, 2); k.Tube(0, 0.3f, 0, 0.9f, 0.1f, K.Slate, 10); foreach (int s in new[] { -1, 1 }) k.Box(s * 1.05f, 1.3f, 0, 0.14f, 2.6f, 0.14f, K.Wood); k.Tube(0, 1.9f, 0, 0.09f, 2, K.Oak, 7, -1, Quaternion.Euler(0, 0, 90)); k.Box(0, 1.45f, 0, 0.03f, 0.9f, 0.03f, K.Sand); k.Tube(0, 0.98f, 0, 0.16f, 0.3f, K.Oak, 8, 0.2f); k.Roof(1.2f, 0.9f, 2.45f, 0.7f, K.Clay, K.Oak, K.Wood, 0.2f, -1, false); });
            Add("Cross", (m, k) => { for (int i = 0; i < 3; i++) k.Wall(0, i * 0.18f, 0, 4 - i, 0.36f, 4 - i, i % 2 == 0 ? K.Stone : K.StoneLight); k.Tube(0, 2.4f, 0, 0.3f, 4, K.StonePale, 8, 0.2f); k.Solid(0, 2, 0, 0.6f, 4, 0.6f); k.Box(0, 4.7f, 0, 0.35f, 1.5f, 0.35f, K.StonePale); k.Box(0, 4.8f, 0, 1.3f, 0.32f, 0.32f, K.StonePale); k.Box(0.8f, 0.75f, 0.9f, 0.5f, 0.4f, 0.5f, K.Brass); });
            Add("Statue", (m, k) => { k.Wall(0, 0.5f, 0, 1.8f, 1.2f, 1.8f, K.Stone); k.Box(0, 1.15f, 0, 2.1f, 0.2f, 2.1f, K.StoneLight); k.Tube(0, 2.1f, 0, 0.45f, 1.8f, K.StonePale, 8, 0.3f); k.Ball(0, 3.25f, 0, 0.5f, 0.6f, 0.5f, K.StonePale); k.Beam(new Vector3(0.2f, 2.8f, 0), new Vector3(0.75f, 3.7f, 0.1f), 0.16f, K.StonePale); k.Glow = true; k.Ball(0.8f, 3.9f, 0.1f, 0.36f, 0.36f, 0.36f, K.Lit); k.Glow = false; });
            Add("Bench", (m, k) => { k.Box(0, 0.44f, 0, 1.9f, 0.09f, 0.42f, K.Plank); k.Box(0, 0.8f, -0.24f, 1.9f, 0.3f, 0.07f, K.Plank); foreach (int s in new[] { -1, 1 }) { k.Box(s * 0.75f, 0.21f, 0, 0.12f, 0.42f, 0.38f, K.Wood); k.Box(s * 0.75f, 0.6f, -0.24f, 0.1f, 0.75f, 0.08f, K.Wood); } });
            Add("LampPost", (m, k) => { k.Tube(0, 0.15f, 0, 0.2f, 0.3f, K.StoneDark, 6); k.Box(0, 1.5f, 0, 0.12f, 2.8f, 0.12f, K.Wood); k.Beam(new Vector3(0, 2.7f, 0), new Vector3(0, 2.8f, 0.6f), 0.08f, K.Wood); k.Box(0, 2.62f, 0.5f, 0.26f, 0.06f, 0.26f, K.Iron); k.Glow = true; k.Box(0, 2.4f, 0.5f, 0.2f, 0.34f, 0.2f, K.Lit); k.Glow = false; k.Box(0, 2.2f, 0.5f, 0.26f, 0.06f, 0.26f, K.Iron); k.Solid(0, 1.4f, 0, 0.2f, 2.8f, 0.2f); m.Lamps.Add(new Vector3(0, 2.35f, 0.55f)); });
            Add("Cart", (m, k) => { k.Box(0, 0.85f, 0, 1.4f, 0.12f, 2.4f, K.Plank); foreach (int s in new[] { -1, 1 }) { k.Box(s * 0.7f, 1.1f, 0, 0.08f, 0.45f, 2.4f, K.Oak); using (k.In(Matrix4x4.TRS(new Vector3(s * 0.88f, 0.6f, -0.2f), Quaternion.Euler(0, 0, 90), Vector3.one))) { k.Tube(0, 0, 0, 0.6f, 0.1f, K.Wood, 12); k.Tube(0, 0, 0, 0.14f, 0.2f, K.Iron, 8); } k.Beam(new Vector3(s * 0.5f, 0.8f, 1.1f), new Vector3(s * 0.4f, 0.55f, 3), 0.09f, K.Wood); } k.Sack(-0.3f, 0.9f, -0.5f); k.Sack(0.35f, 0.9f, -0.3f, K.Straw); k.Crate(0, 0.9f, 0.6f, 0.6f); k.Solid(0, 0.8f, 0, 1.6f, 1.2f, 2.4f); });
            Add("Crates", (m, k) => { k.Crate(0, 0, 0, 0.8f); k.Crate(0.9f, 0, 0.1f, 0.7f, K.Light); k.Crate(0.35f, 0.8f, 0, 0.6f); k.Barrel(-0.8f, 0, 0.2f); k.Solid(0.2f, 0.6f, 0, 2.2f, 1.2f, 0.9f); });
            Add("Fence", (m, k) => { foreach (int s in new[] { -1, 0, 1 }) k.Box(s * 1.45f, 0.55f, 0, 0.13f, 1.3f, 0.13f, K.Wood); foreach (float y in new[] { 0.5f, 0.95f }) k.Box(0, y, 0, 3, 0.12f, 0.07f, K.Oak); k.Solid(0, 0.6f, 0, 3, 1.2f, 0.15f); });
            Add("Pasture", (m, k) => { });
            Add("Sheep", (m, k) => { k.Ball(0, 0.62f, 0, 0.75f, 0.68f, 1.1f, K.White, 8, 5); k.Box(0, 0.75f, 0.62f, 0.28f, 0.32f, 0.38f, K.Dark); foreach (int s in new[] { -1, 1 }) { k.Box(s * 0.2f, 0.86f, 0.56f, 0.18f, 0.07f, 0.1f, K.Dark); foreach (int e in new[] { -1, 1 }) k.Box(s * 0.2f, 0.18f, e * 0.3f, 0.1f, 0.36f, 0.1f, K.Dark); } });
            Add("QuarryRock", (m, k) => { for (int i = 0; i < 16; i++) { float a = i * 2.4f, r = 1 + i * 0.42f; float s = 1.3f + i * 7 % 5 * 0.45f; k.Wall(Mathf.Sin(a) * r, s * 0.3f, -4 - Mathf.Abs(Mathf.Cos(a)) * r * 0.6f, s, s, s * 1.1f, i % 3 == 0 ? K.StoneDark : i % 3 == 1 ? K.Stone : K.StoneLight, Quaternion.Euler(i * 23 % 30, i * 41, i * 17 % 25)); } });
            Add("Barrier", (m, k) => { for (int i = 0; i < 5; i++) k.Box(-2 + i, 0.95f, 0, 1, 0.3f, 0.12f, i % 2 == 0 ? K.Red : K.White); foreach (int s in new[] { -1, 1 }) k.Box(s * 2.1f, 0.6f, 0, 0.16f, 1.2f, 0.16f, K.Wood); k.Solid(0, 0.7f, 0, 5, 1.4f, 0.4f); });

            // ---------- things people use ----------
            Add("thing:forge", (m, k) => { k.Wall(0, 0.45f, 0, 1.9f, 0.9f, 1.2f, K.StoneDark); k.Box(0, 0.93f, 0.05f, 1.3f, 0.08f, 0.8f, K.Soot); k.Box(0, 2.05f, -0.35f, 1.7f, 0.6f, 0.9f, K.Stone, null, 0.6f); k.Box(0, 3.4f, -0.45f, 0.7f, 2.4f, 0.6f, K.StoneDark); k.Box(1.25f, 0.6f, 0, 0.5f, 0.6f, 0.9f, K.Brown); });
            Add("thing:anvil", (m, k) => { k.Tube(0, 0.28f, 0, 0.34f, 0.56f, K.Wood, 9, 0.3f); k.Box(0, 0.62f, 0, 0.44f, 0.12f, 0.32f, K.Iron); k.Box(0, 0.72f, 0, 0.26f, 0.12f, 0.22f, K.Iron); k.Box(0, 0.86f, 0, 0.72f, 0.17f, 0.3f, K.Steel); k.Tube(0.5f, 0.87f, 0, 0.12f, 0.34f, K.Steel, 7, 0.02f, Quaternion.Euler(0, 0, -90)); k.Solid(0, 0.45f, 0, 0.7f, 0.9f, 0.5f); });
            Add("thing:workbench", (m, k) => { Bench2(k, 1.8f, 0.8f); k.Box(-0.6f, 0.98f, 0, 0.24f, 0.18f, 0.24f, K.Iron); k.Box(0.55f, 0.94f, 0.1f, 0.36f, 0.06f, 0.06f, K.Wood); });
            Add("thing:desk", (m, k) => { Bench2(k, 1.6f, 0.8f); k.Box(0.1f, 0.94f, 0, 0.4f, 0.03f, 0.5f, K.White); k.Box(-0.5f, 1, 0.1f, 0.3f, 0.16f, 0.4f, K.Rust); k.Tube(0.6f, 0.99f, 0.2f, 0.06f, 0.14f, K.Ink, 6); });
            Add("thing:chest", (m, k) => { k.Wall(0, 0.27f, 0, 0.95f, 0.54f, 0.58f, K.Brown); k.Box(0, 0.6f, 0, 1, 0.14f, 0.62f, K.Oak); foreach (int s in new[] { -1, 1 }) k.Box(s * 0.32f, 0.36f, 0, 0.08f, 0.66f, 0.64f, K.Iron); k.Box(0, 0.5f, 0.3f, 0.14f, 0.18f, 0.05f, K.Brass); });
            Add("thing:counter", (m, k) => { k.Wall(0, 0.48f, 0, 2.5f, 0.96f, 0.6f, K.Oak); k.Box(0, 1, 0, 2.7f, 0.08f, 0.76f, K.Plank); for (int i = 0; i < 3; i++) Goods(k, -0.8f + i * 0.45f, 1.05f, 0, i == 1 ? K.Red : i == 0 ? K.Straw : K.Green, 2); });
            Add("thing:pot", (m, k) => { for (int i = 0; i < 8; i++) { var q = Quaternion.Euler(0, i * 45, 0); var o = q * Vector3.forward * 0.46f; k.Box(o.x, 0.1f, o.z, 0.3f, 0.2f, 0.2f, K.Stone, q); } k.Ball(0, 0.6f, 0, 0.72f, 0.62f, 0.72f, K.Iron, 10, 6); k.Tube(0, 0.86f, 0, 0.34f, 0.06f, K.Soot, 10); foreach (int s in new[] { -1, 1 }) k.Beam(new Vector3(s * 0.62f, 0, 0), new Vector3(0, 1.6f, 0), 0.06f, K.Iron); k.Box(0, 1.2f, 0, 0.03f, 0.75f, 0.03f, K.Iron); k.Solid(0, 0.5f, 0, 0.8f, 1, 0.8f); });
            Add("thing:loom", (m, k) => { foreach (int s in new[] { -1, 1 }) { k.Box(s * 0.85f, 0.95f, 0, 0.14f, 1.9f, 0.6f, K.Wood); k.Box(s * 0.85f, 0.1f, 0, 0.16f, 0.2f, 1, K.Wood); } foreach (float y in new[] { 0.6f, 1.85f }) k.Tube(0, y, 0, 0.09f, 1.7f, K.Oak, 7, -1, Quaternion.Euler(0, 0, 90)); k.Box(0, 1.45f, 0, 1.4f, 0.8f, 0.03f, K.White); k.Box(0, 0.85f, 0, 1.4f, 0.45f, 0.04f, K.Slate); k.Solid(0, 0.95f, 0, 1.8f, 1.9f, 0.6f); });
            Add("thing:bed", (m, k) => { k.Box(0, 0.24f, 0, 1.1f, 0.24f, 2.1f, K.Oak); k.Box(0, 0.6f, -1.05f, 1.15f, 0.9f, 0.1f, K.Wood); k.Box(0, 0.4f, 1.05f, 1.15f, 0.5f, 0.1f, K.Wood); k.Box(0, 0.42f, 0, 1, 0.16f, 2, K.White); k.Box(0, 0.47f, 0.3f, 1.06f, 0.14f, 1.4f, K.Slate); k.Box(0, 0.54f, -0.75f, 0.7f, 0.14f, 0.4f, K.White); k.Solid(0, 0.25f, 0, 1.1f, 0.5f, 2.1f); });
            Add("thing:chair", (m, k) => { k.Box(0, 0.45f, 0, 0.5f, 0.07f, 0.5f, K.Plank); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) k.Box(s * 0.2f, 0.22f, e * 0.2f, 0.06f, 0.44f, 0.06f, K.Wood); });
            Add("thing:post", (m, k) => { k.Box(0, 1.2f, 0, 0.12f, 2.4f, 0.12f, K.Wood); k.Box(0.42f, 1.95f, 0, 0.75f, 0.6f, 0.04f, K.Red); k.Box(0, 0.1f, 0, 0.4f, 0.2f, 0.4f, K.Stone); });
            Add("used:forge", (m, k) => { k.Glow = true; k.Box(0, 0.99f, 0.05f, 1.15f, 0.1f, 0.65f, K.Fire); foreach (var f in new[] { new Vector3(-0.3f, 0.5f, 0), new Vector3(0.05f, 0.75f, -0.1f), new Vector3(0.35f, 0.45f, 0.1f) }) k.Tube(f.x, 1 + f.y / 2, f.z, 0.17f, f.y, f.y > 0.6f ? K.Lit : K.Fire, 5, 0); });
            Add("used:anvil", (m, k) => { k.Glow = true; k.Box(0.05f, 0.97f, 0, 0.5f, 0.06f, 0.1f, K.Fire); });
            Add("used:pot", (m, k) => { k.Glow = true; k.Tube(0, 0.17f, 0, 0.36f, 0.05f, K.Fire, 8); foreach (int s in new[] { -1, 1 }) k.Tube(s * 0.15f, 0.3f, 0.1f, 0.1f, 0.26f, K.Fire, 5, 0); });

            // ---------- things people carry ----------
            // what people carry, seen from the hand, the chest or the shoulder it hangs on
            Add("carry:sack", (m, k) => { using (k.In(Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(24, 0, 0), Vector3.one))) { k.Ball(0, 0, 0, .46f, .66f, .4f, K.Sand, 8, 6); k.Tube(0, .37f, 0, .07f, .16f, K.Sand, 6, .13f); k.Tube(0, .32f, 0, .085f, .04f, K.Brown, 6); } });
            Add("carry:basket", (m, k) => { k.Tube(0, -.2f, 0, .13f, .2f, K.Straw, 8, .19f); k.Tube(0, -.1f, 0, .2f, .035f, K.Gold, 8); for (int i = 0; i < 6; i++) { float p = i * Mathf.PI / 6, q = (i + 1) * Mathf.PI / 6; k.Beam(new Vector3(0, -.1f + Mathf.Sin(p) * .17f, Mathf.Cos(p) * .18f), new Vector3(0, -.1f + Mathf.Sin(q) * .17f, Mathf.Cos(q) * .18f), .025f, K.Gold); } k.Ball(.07f, -.06f, .06f, .13f, .13f, .13f, K.Red, 7, 5); k.Ball(-.06f, -.06f, .07f, .12f, .12f, .12f, K.Green, 7, 5); k.Ball(0, -.04f, -.08f, .26f, .12f, .12f, K.Straw, 8, 5); });
            Add("carry:timber", (m, k) => { k.Box(0, 0, .1f, .13f, .1f, 2.3f, K.Plank); k.Box(.1f, .03f, .02f, .07f, .14f, 2.1f, K.Light); k.Box(.02f, .09f, -.05f, .16f, .05f, 1.9f, K.Oak); });
            Add("carry:ore", (m, k) => { k.Tube(0, -.08f, 0, .17f, .26f, K.Bark, 8, .24f); k.Tube(0, .05f, 0, .25f, .04f, K.Brown, 8); foreach (var p in new[] { new Vector3(-.08f, .08f, .05f), new Vector3(.09f, .09f, .02f), new Vector3(0, .11f, -.09f), new Vector3(.02f, .1f, .12f) }) k.Ball(p.x, p.y, p.z, .17f, .14f, .16f, p.x > 0 ? K.StoneDark : K.Rust, 5, 4); });
            Add("carry:sheaf", (m, k) => { using (k.In(Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(0, 0, 78), Vector3.one))) { k.Tube(0, -.22f, 0, .2f, .44f, K.Straw, 7, .1f); k.Tube(0, .24f, 0, .1f, .48f, K.Gold, 7, .26f); k.Tube(0, 0, 0, .115f, .07f, K.Brown, 7); } });
            Add("carry:cloth", (m, k) => { int[] c = { K.Teal, K.Rust, K.Cream }; for (int i = 0; i < 3; i++) k.Tube(0, i == 2 ? .09f : -.06f, i == 2 ? 0 : (i - .5f) * .18f, .09f, .62f, c[i], 8, -1, Quaternion.Euler(0, 0, 90)); });
            Add("carry:bread", (m, k) => { k.Box(0, -.06f, 0, .62f, .035f, .4f, K.Plank); foreach (int s in new[] { -1, 1 }) k.Box(0, -.03f, s * .2f, .62f, .06f, .025f, K.Wood); for (int i = 0; i < 5; i++) k.Ball(-.2f + i % 3 * .2f + i / 3 * .1f, .03f + i / 3 * .02f, -.09f + i / 3 * .18f, .19f, .13f, .16f, i % 2 == 0 ? K.Straw : K.Clay, 8, 5); });
            Add("carry:tools", (m, k) => { k.Box(0, -.2f, 0, .18f, .14f, .42f, K.Oak); k.Beam(new Vector3(0, -.13f, -.19f), new Vector3(0, .02f, -.1f), .025f, K.Wood); k.Beam(new Vector3(0, -.13f, .19f), new Vector3(0, .02f, .1f), .025f, K.Wood); k.Box(0, .02f, 0, .035f, .035f, .24f, K.Wood); k.Box(.04f, -.07f, .06f, .03f, .16f, .03f, K.Wood); k.Box(.04f, .01f, .06f, .05f, .05f, .13f, K.Iron); k.Box(-.05f, -.1f, -.06f, .02f, .12f, .2f, K.Silver); });
            Add("carry:parcel", (m, k) => { k.Box(0, -.04f, 0, .44f, .26f, .32f, K.Sand); k.Box(0, -.04f, 0, .05f, .27f, .33f, K.Rust); k.Box(0, -.04f, 0, .45f, .27f, .045f, K.Rust); k.Ball(0, .11f, 0, .1f, .06f, .07f, K.Rust, 6, 4); });
            Add("carry:letters", (m, k) => { k.Box(0, 0, 0, .13f, .26f, .32f, K.Brown); k.Box(.02f, .06f, 0, .13f, .16f, .33f, K.Bark); k.Box(.09f, .02f, 0, .02f, .05f, .05f, K.Brass); k.Box(-.02f, .16f, .03f, .03f, .1f, .2f, K.White); });
            Add("carry:charcoal", (m, k) => { using (k.In(Matrix4x4.TRS(Vector3.zero, Quaternion.Euler(24, 0, 0), Vector3.one))) { k.Ball(0, 0, 0, .44f, .6f, .38f, K.Bark, 8, 6); k.Tube(0, .3f, 0, .12f, .08f, K.Bark, 7, .16f); k.Ball(0, .33f, 0, .2f, .1f, .18f, K.Soot, 6, 4); } });
            Add("carry:crate", (m, k) => k.Crate(0, -0.2f, 0, 0.42f)); Add("carry:hammer", (m, k) => { k.Box(0, 0, 0.16f, 0.04f, 0.04f, 0.46f, K.Wood); k.Box(0, 0, 0.38f, 0.1f, 0.24f, 0.1f, K.Iron); }); Add("carry:broom", (m, k) => { k.Box(0, -0.1f, 0.05f, 0.035f, 1.5f, 0.035f, K.Wood); k.Box(0, -0.88f, 0.05f, 0.28f, 0.26f, 0.1f, K.Straw, null, 0.5f); });
            Add("carry:staff", (m, k) => { k.Box(0, 0, .3f, .045f, .045f, 1.5f, K.Light); k.Box(0, 0, -.12f, .055f, .055f, .3f, K.Brown); });
            Add("carry:spear", (m, k) => { k.Box(0, 0.25f, 0, 0.04f, 2.1f, 0.04f, K.Wood); k.Tube(0, 1.42f, 0, 0.06f, 0.3f, K.Silver, 4, 0); }); Add("carry:bucket", (m, k) => { k.Tube(0, -0.26f, 0, 0.12f, 0.26f, K.Oak, 8, 0.16f); k.Box(0, -0.06f, 0, 0.02f, 0.16f, 0.02f, K.Iron); }); Add("carry:shield", (m, k) => { k.Tube(0, 0, 0, 0.36f, 0.06f, K.Oak, 10, -1, Quaternion.Euler(90, 0, 0)); k.Tube(0, 0, 0, 0.38f, 0.03f, K.Iron, 10, -1, Quaternion.Euler(90, 0, 0)); k.Ball(0, 0, 0.05f, 0.18f, 0.18f, 0.12f, K.Steel); });
            var before = new HashSet<string>(All.Keys); Estate(); foreach (var n in All.Keys) if (!before.Contains(n)) EstateNames.Add(n); City();
        }

        // ---------- shared shapes ----------
        static void Goods(Kit k, float x, float y, float z, int c, int n = 5) { for (int i = 0; i < n; i++) k.Ball(x + (i % 3 - 1) * 0.17f, y + 0.07f + i / 3 * 0.09f, z + (i % 2 - 0.5f) * 0.2f, 0.18f, 0.17f, 0.18f, c, 6, 4); }
        static void Bench2(Kit k, float x, float z) { k.Box(0, 0.86f, 0, x, 0.1f, z, K.Plank); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) k.Box(s * (x / 2 - 0.1f), 0.4f, e * (z / 2 - 0.1f), 0.1f, 0.8f, 0.1f, K.Wood); k.Box(0, 0.25f, 0, x - 0.2f, 0.06f, z - 0.2f, K.Oak); k.Solid(0, 0.45f, 0, x, 0.9f, z); }
        static void Awning(Kit k, float x, float y, float z, float w, int c, float deep = 1.5f) { int n = Mathf.RoundToInt(w / 0.45f); for (int i = 0; i < n; i++) { float p = x - w / 2 + (i + 0.5f) * w / n; int s = i % 2 == 0 ? c : K.White; k.Box(p, y - 0.02f, z + deep / 2, w / n, 0.06f, deep + 0.1f, s, Quaternion.Euler(12, 0, 0)); k.Box(p, y - 0.3f, z + deep, w / n, 0.24f, 0.05f, s); } }
        static void Board(Kit k, float x, float z) { foreach (int s in new[] { -1, 1 }) k.Box(x + s * 0.8f, 0.9f, z, 0.1f, 1.8f, 0.1f, K.Wood); k.Box(x, 1.3f, z, 1.7f, 0.95f, 0.07f, K.Plank); for (int i = 0; i < 5; i++) k.Box(x - 0.55f + i % 3 * 0.5f, 1.48f - i / 3 * 0.42f, z + 0.045f, 0.34f, 0.32f, 0.02f, K.White, Quaternion.Euler(0, 0, i * 7 - 14)); }
        static void Hearth(Kit k, float x, float z) { k.Box(x, 5.2f, z, 0.9f, 3.6f, 0.9f, K.StoneDark); k.Box(x, 7.05f, z, 1.1f, 0.2f, 1.1f, K.Stone); }
        static void Horse(Kit k, float x, float z, int c, float turn) { using (k.In(new Vector3(x, 0.1f, z), turn)) { k.Box(0, 1.15f, 0, 0.55f, 0.65f, 1.5f, c); k.Box(0, 1.65f, 0.85f, 0.3f, 0.85f, 0.4f, c, Quaternion.Euler(28, 0, 0)); k.Box(0, 2, 1.2f, 0.26f, 0.3f, 0.65f, c, Quaternion.Euler(20, 0, 0)); k.Box(0, 1.75f, 0.62f, 0.08f, 0.7f, 0.2f, K.Ink, Quaternion.Euler(28, 0, 0)); foreach (int s in new[] { -1, 1 }) foreach (int e in new[] { -1, 1 }) k.Box(s * 0.18f, 0.45f, e * 0.58f, 0.15f, 0.9f, 0.17f, c); k.Box(0, 1, -0.8f, 0.12f, 0.7f, 0.12f, K.Ink); k.Solid(0, 1, 0, 0.7f, 2, 1.9f); } }

        // A house nobody can enter yet: ridge along the street.
        static void Closed(Kit k, float hx, float hz, float height, float rise, int wall, int roof, int shutter, float upper = 0, int frame = K.Timber, float door = 1.05f)
        {
            k.Plinth(hx, hz); float top = height; k.Wall(0, height / 2 + 0.1f, 0, hx * 2, height, hz * 2, wall); const float dx = 0; // people walk in through the middle
            var hole = new Gap(dx, 0, 2.4f, door + 0.5f); using (k.In(new Vector3(0, 0, hz))) k.Frame(hx * 2, 0.16f, height + 0.1f, frame, 1.7f, true, hole); using (k.In(new Vector3(0, 0, -hz), 180)) k.Frame(hx * 2, 0.16f, height + 0.1f, frame); foreach (int s in new[] { -1, 1 }) using (k.In(new Vector3(s * hx, 0, 0), 90 * s)) { k.Frame(hz * 2, 0.16f, height + 0.1f, frame); k.Window(hz * 0.4f, 1.55f, 0.02f, 0.7f, 0.85f, frame, -1); }
            k.Door(dx, hz + 0.04f, door, Mathf.Min(height - 0.4f, door > 1.6f ? 2.7f : 2.05f), shutter < 0 ? K.Brown : shutter, frame); k.Step(dx, hz + 0.1f, door + 0.7f); if (door <= 1.6f) foreach (int s in new[] { -1, 1 }) k.Window(s * hx * 0.6f, 1.55f, hz + 0.02f, hx < 3 ? 0.7f : 0.9f, 0.95f, frame, hx < 3.4f ? -1 : shutter); else foreach (int s in new[] { -1, 1 }) k.Window(s * hx * 0.62f, 1.75f, hz + 0.02f, 1, 1.2f, frame, shutter);
            float ox = hx, oz = hz; if (upper > 0)
            {
                ox += 0.22f; oz += 0.32f; k.Wall(0, height + 0.1f + upper / 2, 0, ox * 2, upper, oz * 2, wall); for (int i = 0; i < 6; i++) k.Box(-hx + hx * 2 * (i + 0.5f) / 6, height + 0.02f, hz + 0.2f, 0.16f, 0.16f, 0.5f, frame);
                using (k.In(new Vector3(0, 0, oz))) { k.Frame(ox * 2, height + 0.1f, height + upper + 0.1f, frame); foreach (int s in hx > 5 ? new[] { -1, 0, 1 } : new[] { -1, 1 }) k.Window(s * hx * (hx > 5 ? 0.62f : 0.48f), height + upper * 0.55f, 0.02f, 0.75f, 0.9f, frame, shutter); }
                using (k.In(new Vector3(0, 0, -oz), 180)) k.Frame(ox * 2, height + 0.1f, height + upper + 0.1f, frame); foreach (int s in new[] { -1, 1 }) using (k.In(new Vector3(s * ox, 0, 0), 90 * s)) { k.Frame(oz * 2, height + 0.1f, height + upper + 0.1f, frame); k.Window(0, height + upper * 0.55f, 0.02f, 0.7f, 0.85f, frame, -1); }
                top += upper;
            }
            k.Roof(ox, oz, top + 0.1f, rise, roof, wall, frame, 0.45f, roof == K.Clay ? K.Tile : roof == K.Slate ? K.Navy : roof == K.Oak ? K.Wood : roof == K.Straw ? K.Gold : -1);
        }
        // The same house with its gable end to the street.
        static void Turned(Kit k, float hx, float hz, float height, float rise, int wall, int roof, int shutter, float upper = 0, int frame = K.Timber, float door = 1.05f, bool entrance = true)
        {
            k.Plinth(hx, hz); float full = height + upper; k.Wall(0, full / 2 + 0.1f, 0, hx * 2, full, hz * 2, wall); foreach (int s in new[] { 0, 1 }) using (k.In(new Vector3(0, 0, s == 0 ? hz : -hz), s * 180)) { k.Frame(hx * 2, 0.16f, height + 0.1f, frame, 1.7f, true, new Gap(0, 0, 2.4f, 1.5f)); if (upper > 0) k.Frame(hx * 2, height + 0.1f, full + 0.1f, frame); }
            foreach (int s in new[] { -1, 1 }) using (k.In(new Vector3(s * hx, 0, 0), 90 * s)) { k.Frame(hz * 2, 0.16f, height + 0.1f, frame, 2); if (upper > 0) k.Frame(hz * 2, height + 0.1f, full + 0.1f, frame, 2); int n = Mathf.Max(1, Mathf.RoundToInt(hz / 2)); for (int i = 0; i < n; i++) { float x = (i + 0.5f) / n * hz * 2 - hz; k.Window(x, height > 5 ? 3.2f : 1.55f, 0.02f, height > 5 ? 0.9f : 0.7f, height > 5 ? 2.6f : 0.85f, frame, -1); if (upper > 0) k.Window(x, height + upper * 0.55f, 0.02f, 0.65f, 0.8f, frame, -1); } }
            if (entrance) { k.Door(0, hz + 0.04f, door, Mathf.Min(height - 0.4f, 2.05f), shutter < 0 ? K.Brown : shutter, frame); k.Step(0, hz + 0.1f, door + 0.7f); }
            foreach (int s in new[] { -1, 1 }) k.Window(s * hx * 0.63f, 1.55f, hz + 0.02f, hx < 3 ? 0.65f : 0.8f, 0.95f, frame, hx < 3.6f ? -1 : shutter); if (upper > 0) k.Window(0, height + upper * 0.55f, hz + 0.02f, 0.95f, 0.95f, frame, shutter); if (rise > 2.2f) k.Window(0, full + rise * 0.3f, hz + 0.06f, 0.55f, 0.6f, frame, -1);
            using (k.In(Vector3.zero, 90)) k.Roof(hz, hx, full + 0.1f, rise, roof, wall, frame, 0.45f, roof == K.Clay ? K.Tile : roof == K.Slate ? K.Navy : roof == K.Oak ? K.Wood : roof == K.Navy ? K.Slate : -1);
        }
        // A real room: doorway, floor, thick walls and usually a shop window you can look through.
        static void Open(Model m, float hx, float hz, float height, float rise, int wall, int roof, int shutter, float door, float shop, bool upper = false, bool wide = false)
        {
            var k = m.Kit; m.Room = new Vector2(hx, hz); m.Floor = 0.16f; k.Plinth(hx, hz); int inner = K.Cream; for (int i = 0; i < 12; i++) k.Box(-hx + (i + 0.5f) * hx / 6, 0.17f, 0, hx / 6 - 0.02f, 0.03f, hz * 2 - 0.3f, wide ? i % 2 == 0 ? K.StoneDark : K.Stone : i % 3 == 0 ? K.Oak : K.Plank);
            float high = 2.25f, dh = wide ? 2.6f : high; var gaps = new List<Gap> { new Gap(0, 0, dh, door) }; if (shop > 0) gaps.Add(new Gap(hx - shop / 2 - 0.5f, 1, 2.1f, shop)); else if (!wide && hx > 4) gaps.Add(new Gap(hx - 1.4f, 1, 2, 1.1f)); if (hx < 4) gaps.Add(new Gap(hx - 1, 1, 1.95f, 0.9f));
            using (k.In(new Vector3(0, 0, hz - 0.11f))) k.Side(hx * 2, height, 0.22f, wall, gaps.ToArray()); using (k.In(new Vector3(0, 0, hz))) k.Frame(hx * 2, 0.16f, height, K.Timber, 1.7f, true, gaps.ToArray());
            foreach (var g in gaps) { using (k.In(new Vector3(g.X, 0, hz))) { foreach (int s in new[] { -1, 1 }) k.Box(s * (g.Wide / 2 + 0.06f), (g.Low + g.High) / 2, -0.08f, 0.14f, g.High - g.Low + 0.2f, 0.36f, K.Timber); k.Box(0, g.High + 0.07f, -0.08f, g.Wide + 0.4f, 0.16f, 0.38f, K.Timber); if (g.Low > 0) { k.Box(0, g.Low - 0.04f, 0.04f, g.Wide + 0.3f, 0.1f, 0.5f, K.Plank); if (shutter >= 0) foreach (int s in new[] { -1, 1 }) k.Box(s * (g.Wide / 2 + 0.36f), (g.Low + g.High) / 2, 0.06f, 0.48f, g.High - g.Low, 0.06f, shutter); } } }
            using (k.In(new Vector3(0, 0, -hz + 0.11f))) k.Side(hx * 2, height, 0.22f, wall); using (k.In(new Vector3(0, 0, -hz), 180)) k.Frame(hx * 2, 0.16f, height, K.Timber);
            foreach (int s in new[] { -1, 1 }) { var w = new Gap(-0.5f * s, 1, 1.95f, 1.1f); using (k.In(new Vector3(s * (hx - 0.11f), 0, 0), 90 * s)) k.Side(hz * 2 - 0.44f, height, 0.22f, wall, w); using (k.In(new Vector3(s * hx, 0, 0), 90 * s)) { k.Frame(hz * 2, 0.16f, height, K.Timber, 1.7f, true, w); k.Box(w.X, 0.96f, 0.03f, 1.3f, 0.1f, 0.4f, K.Plank); foreach (int e in new[] { -1, 1 }) k.Box(w.X + e * 0.6f, 1.48f, -0.08f, 0.12f, 1.1f, 0.34f, K.Timber); k.Box(w.X, 2.01f, -0.08f, 1.4f, 0.12f, 0.36f, K.Timber); } }
            for (int i = -1; i <= 1; i++) k.Box(i * hx * 0.6f, height - 0.08f, 0, 0.18f, 0.2f, hz * 2 - 0.2f, K.Timber);
            float top = height; float ox = hx, oz = hz; if (upper)
            {
                k.Box(0, height + 0.05f, 0, hx * 2, 0.12f, hz * 2, K.Oak); ox += 0.2f; oz += 0.3f; k.Wall(0, height + 1.35f, 0, ox * 2, 2.5f, oz * 2, wall); using (k.In(new Vector3(0, 0, oz))) { k.Frame(ox * 2, height + 0.1f, height + 2.6f, K.Timber); foreach (int s in new[] { -1, 0, 1 }) k.Window(s * hx * 0.62f, height + 1.45f, 0.02f, 0.75f, 0.95f, K.Timber, shutter); }
                using (k.In(new Vector3(0, 0, -oz), 180)) k.Frame(ox * 2, height + 0.1f, height + 2.6f, K.Timber); foreach (int s in new[] { -1, 1 }) using (k.In(new Vector3(s * ox, 0, 0), 90 * s)) { k.Frame(oz * 2, height + 0.1f, height + 2.6f, K.Timber); k.Window(0, height + 1.45f, 0.02f, 0.75f, 0.95f, K.Timber, -1); } top += 2.6f;
            }
            k.Roof(ox, oz, top, rise, roof, wall, K.Timber, 0.5f, roof == K.Clay || roof == K.Tile ? K.Brick : roof == K.Slate ? K.Navy : roof == K.Oak ? K.Wood : -1); k.Step(0, hz + 0.1f, door + 0.6f);
            if (wide) foreach (int s in new[] { -1, 1 }) m.Doors.Add(new Leaf { Hinge = new Vector3(s * door / 2, 0.18f, hz - 0.1f), Wide = -s * (door / 2 - 0.02f), High = 2.4f, Swing = s * 105, Colour = K.Oak }); else m.Doors.Add(new Leaf { Hinge = new Vector3(-door / 2, 0.18f, hz - 0.1f), Wide = door - 0.04f, High = 2.05f, Swing = 100, Colour = shutter >= 0 ? shutter : K.Brown });
            m.Lamps.Add(new Vector3(0, height - 0.55f, 0)); k.Box(0, height - 0.3f, 0, 0.03f, 0.4f, 0.03f, K.Iron); k.Glow = true; k.Box(0, height - 0.55f, 0, 0.2f, 0.26f, 0.2f, K.Lit); k.Glow = false; if (inner == wall) return;
        }
        // Three walls, posts at the front and a roof over the work.
        static void Yard(Kit k, float hx, float hz, int wall, int roof)
        {
            k.Plinth(hx, hz, 0.12f, K.StoneDark); k.Wall(0, 1.5f, -hz + 0.12f, hx * 2, 3, 0.24f, wall); foreach (int s in new[] { -1, 1 }) { k.Wall(s * (hx - 0.12f), 1.5f, -hz * 0.35f, 0.24f, 3, hz * 1.3f, wall); k.Wall(s * (hx - 0.15f), 1.5f, hz - 0.2f, 0.26f, 3, 0.26f, K.Timber); using (k.In(new Vector3(s * hx, 0, -hz * 0.35f), 90 * s)) k.Frame(hz * 1.3f, 0.16f, 3, K.Timber); } k.Wall(0, 1.5f, hz - 0.2f, 0.26f, 3, 0.26f, K.Timber); k.Box(0, 2.95f, hz - 0.2f, hx * 2, 0.26f, 0.26f, K.Timber); using (k.In(new Vector3(0, 0, -hz), 180)) k.Frame(hx * 2, 0.16f, 3, K.Timber);
            k.Roof(hx, hz, 3.05f, hz * 0.55f, roof, wall, K.Timber, 0.5f, roof == K.Slate ? K.Navy : roof == K.Oak ? K.Wood : K.Gold);
        }
    }
}
