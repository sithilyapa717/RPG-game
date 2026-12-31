using System.Collections.Generic;
using Aldermere.Town;
using Aldermere.Town.Editing;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>Marks the sealed way into an old ruin. What is behind it is not built yet, and its name stays off the map until somebody learns it.</summary>
    public sealed class SealedWay : MonoBehaviour { [Tooltip("Row in dungeons.csv.")] public string id; }
}
