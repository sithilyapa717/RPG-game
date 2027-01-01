using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Aldermere.Land;
using UnityEngine;

namespace Aldermere.Town.Editing
{
    // The buildings of the city, made by the workshop: every public method Name(Place p) in the folder City becomes a model called Name. Houses come from Fronts.
    public static partial class TownModels
    {
        /// <summary>Models whose old namesakes stand in villages with another size. The city's own ones have City in front of their name.</summary>
        static readonly HashSet<string> twice = new HashSet<string> { "GuildHall", "ShopHouse", "Clinic", "Granary", "Statue" };
        public static string InCity(string model) => twice.Contains(model) ? "City" + model : model;
        /// <summary>Everything made in the workshop.</summary>
        public static readonly HashSet<string> Workshop = new HashSet<string>();
        /// <summary>Every kind of house people can live in or build.</summary>
        public static readonly List<string> Homes = new List<string>();
        static void City()
        {
            foreach (var m in typeof(TownModels).Assembly.GetTypes().Where(t => t.Namespace == "Aldermere.Town.Editing.Models").SelectMany(t => t.GetMethods(BindingFlags.Public | BindingFlags.Static)).Where(m => m.GetParameters().Length == 1 && m.GetParameters()[0].ParameterType == typeof(Place)))
            {
                var draw = (Action<Place>)Delegate.CreateDelegate(typeof(Action<Place>), m); string name = m.DeclaringType.Name.StartsWith("Village") ? m.Name : InCity(m.Name); Workshop.Add(name); All[name] = () => { var p = new Place(); draw(p); p.K.Lay(); return new Model { Kit = p.K, Place = p, Lamps = p.Lamps }; };
            }
            foreach (var kind in House.Sizes.Keys) for (int c = 0; c <= 9; c++)
            {
                string name = kind + (c == 0 ? "" : c.ToString()); if (c == 0 && House.Joined(kind) || c > 3 && !House.Joined(kind)) continue; bool country = !House.Joined(kind); int storeys = House.Usual(name);
                if (!Homes.Contains(name)) Homes.Add(name); All[name] = () => { var m = new Model { House = name }; var size = House.Sizes[House.Kind(name)]; Fronts.Draw(m.Kit, new Fronts.Spec { Kind = HouseMaker.Letter(name), District = HouseMaker.District(name), Hx = size[0] / 100f, Hz = size[1] / 100f, Side = 1, Storeys = storeys, LeftEnd = true, RightEnd = true }); return m; }; if (country && !EstateNames.Contains(name)) EstateNames.Add(name);
            }
        }
        // Small things for a street or a square have places for people too, but nobody walks into them. The windmill is closed: the miller goes in by the door and is out of sight.
        static bool Rooms(string name, Place p) => p != null && p.Stations.Count > 0 && Mathf.Min(p.Hx, p.Hz) >= 2.4f && !name.StartsWith("Stall") && name != "Fountain" && name != "Windmill" && name != "Example";
        /// <summary>Writes down where people sit, work and pray in every building with real rooms. The rules read this file.</summary>
        public static int WriteStations(string folder)
        {
            string F(float f) => f.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture); var rows = new List<string> { "model,use,x,z,turn" }; foreach (var name in Workshop.OrderBy(n => n, StringComparer.Ordinal)) { var p = All[name]().Place; if (Rooms(name, p)) rows.AddRange(p.Stations.Select(s => name + "," + s.Use + "," + F(s.X) + "," + F(s.Z) + "," + F(Mathf.Repeat(s.Turn, 360)))); }
            File.WriteAllLines(System.IO.Path.Combine(folder, "stations.csv"), rows); return rows.Count - 1;
        }
    }
}
