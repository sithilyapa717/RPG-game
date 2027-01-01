using UnityEngine;
using static Aldermere.Town.Editing.Kit;
using static UnityEngine.Mathf;

namespace Aldermere.Town.Editing.Models
{
    public static partial class GuildSquare
    {
        static void Saddle(Kit k, float length, float depth, float eave, float rise, int tile)
        {
            float pitch = Atan2(rise, depth), run = Sqrt(depth * depth + rise * rise);
            foreach (int s in Both)
            {
                var q = Quaternion.Euler(s * pitch * Rad2Deg, 0, 0);
                k.Box(0, eave + rise * .5f - .063f, s * (depth * .5f + .25f), length * 2 + 1.02f, .29f, run + .89f, tile, q);
                if (!Plain)
                {
                    k.Box(0, eave + rise * .5f - .34f, s * (depth * .5f + .19f), length * 2 + .88f, .22f, run + .72f, Timber, q);
                    foreach (int e in Both)
                        k.Box(e * (length + .49f), eave + rise * .5f - .16f, s * (depth * .5f + .23f), .22f, .42f, run + .82f, tile, q);
                }
            }
            k.Box(0, eave + rise + .16f, 0, length * 2 + 1.28f, .33f, .36f, Timber);
        }
    }
}
