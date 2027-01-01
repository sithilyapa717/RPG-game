using System.Collections.Generic;
using UnityEngine;

namespace Aldermere.Land
{
    /// <summary>Marks one 4 km piece of land. While it is open, the rough distant version of the same ground is hidden, and brushes carry across to its open neighbours.</summary>
    [ExecuteAlways, RequireComponent(typeof(Terrain))]
    public sealed class LandTile : MonoBehaviour
    {
        public int x, z;
        public static readonly Dictionary<int, LandTile> Open = new Dictionary<int, LandTile>();
        public static readonly Color Plain = new Color(.56f, .56f, .54f);
        public static int Key(int x, int z) => z * LandMap.Across + x;
        public Terrain Terrain { get; private set; }
        static Texture2D plain; bool bare;

        void OnEnable() { Terrain = GetComponent<Terrain>(); Terrain.allowAutoConnect = false; if (Application.isPlaying) Terrain.heightmapPixelError = 1.5f; /* coarser ground pokes through the roads that lie on it */ Open[Key(x, z)] = this; Join(); bare = false; Look(); }
        void OnDisable() { if (Open.TryGetValue(Key(x, z), out var t) && t == this) Open.Remove(Key(x, z)); Join(); }
        void Update() { if (!Application.isPlaying) Look(); }

        static Terrain At(int x, int z) => x >= 0 && x < LandMap.Across && Open.TryGetValue(Key(x, z), out var t) && t != null ? t.Terrain : null;
        static void Join(int x, int z) { var t = At(x, z); if (t != null) t.SetNeighbors(At(x - 1, z), At(x, z + 1), At(x + 1, z), At(x, z - 1)); }
        // Pieces can have different height ceilings, which Unity's own automatic joining refuses, so it is done here.
        void Join() { Join(x, z); Join(x - 1, z); Join(x + 1, z); Join(x, z - 1); Join(x, z + 1); }

        // Land without textures would show Unity's checkerboard. Show one plain colour until the first texture is painted.
        void Look()
        {
            var d = Terrain.terrainData; bool none = d == null || d.alphamapLayers == 0; if (none == bare) return; bare = none;
            if (!none) { Terrain.SetSplatMaterialPropertyBlock(null); return; }
            if (plain == null) { plain = new Texture2D(1, 1, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave }; var c = Plain; c.a = 0; plain.SetPixel(0, 0, c); plain.Apply(); }
            var block = new MaterialPropertyBlock(); foreach (var n in new[] { "_Splat0", "_MainTex", "_TerrainBaseMap" }) block.SetTexture(n, plain); Terrain.SetSplatMaterialPropertyBlock(block);
        }
    }
}
