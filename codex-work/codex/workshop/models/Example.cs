using UnityEngine;
namespace Aldermere.Town.Editing.Models
{
    /// Shows how the workshop is used. Not part of the city.
    public static class Example
    {
        public static void ToolShed(Place p)
        {
            var k = p.K; p.Size(3, 2.5f); k.Plinth(3, 2.5f, .16f); p.Floor(0, 0, 3, 2.5f, .16f);
            using (k.In(new Vector3(0, .16f, 2.4f))) k.Side(6, 2.7f, .2f, Kit.Plaster, new Kit.Gap(0, 0, 2.3f, 1.6f)); using (k.In(new Vector3(0, .16f, -2.4f), 180)) k.Side(6, 2.7f, .2f, Kit.Plaster);
            foreach (int s in new[] { -1, 1 }) using (k.In(new Vector3(s * 2.9f, .16f, 0), 90 * s)) k.Side(4.6f, 2.7f, .2f, Kit.Plaster, new Kit.Gap(0, 1, 2, 1)); k.Roof(3, 2.5f, 2.86f, 2, Kit.Clay, Kit.Plaster); k.Step(0, 2.5f, 1.8f);
            k.Wall(0, .6f, -1.2f, 2.4f, .9f, .7f, Kit.Oak); p.Stand("work", 0, -.4f, 180); p.Lamp(0, 2.2f, 2.9f);
        }
    }
}
