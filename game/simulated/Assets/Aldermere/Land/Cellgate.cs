using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>The barred gates of the sixty cells under the castle. They stand open along the passage, and shut behind whoever is kept inside.</summary>
    public static class Cellgate
    {
        public const float Wide = 1.74f, High = 2.56f, Hinge = -.87f, Ahead = .21f, Open = 178;
        /// One leaf, hung at its left edge, as it stands when it is shut.
        public static void Shape(Kit k)
        {
            foreach (float y in new[] { .07f, 1.02f, High - .05f }) k.Box(Wide / 2, y, 0, Wide, .09f, .05f, Kit.Iron);
            for (int i = 0; i < 9; i++) k.Box(.03f + i * (Wide - .06f) / 8, High / 2, 0, i == 0 || i == 8 ? .06f : .036f, High - .04f, i == 0 || i == 8 ? .055f : .036f, Kit.Iron);
            k.Box(Wide - .17f, 1.02f, .01f, .24f, .26f, .075f, Kit.Steel); k.Box(Wide - .17f, 1.0f, .05f, .05f, .09f, .01f, Kit.Iron);
        }
    }
}
