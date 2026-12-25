using System.Collections;
using UnityEngine;

// How open the ground is to the sky (experiment #1536), the half Unity holds: each island's openness map kept as a texture and handed to its ground, its rocks and its grass, whose shaders (Land.shader, Grass.shader, SkyOpen.hlsl) take the sky's light by it; the switch and making the map are SkyOpenStepMade.cs.
public sealed partial class SkyOpenStep : RaisingStep
{
    public sealed partial class Made
    {
        public Texture2D open;
        public Vector4 rect;
    }

    static readonly int OpenId = Shader.PropertyToID("_SkyOpen"), RectId = Shader.PropertyToID("_SkyOpenRect");

    public override IEnumerable RaiseInParts(RaisedIsland island)
    {
        var turn = InParts.Turn();
        if (!On) yield break;
        var g = island.Of<Made>();
        var map = g.map;
        if (map == null) yield break;
        g.map = null;
        g.open = RaisedIsland.Map("Sky openness", map.width, map.height, TextureFormat.R8);
        foreach (var _ in InParts.Filled(g.open, map.open, turn)) yield return null;
        g.rect = map.Rect;
        Shade(island.Shading, g);
        var block = new MaterialPropertyBlock();
        foreach (var part in island.near) Shade(part, block, g);
        foreach (var part in island.far) Shade(part, block, g);
        island.Of<GrassStep.Made>().grass?.Shaded(shell => Shade(shell, g));
    }

    static void Shade(Renderer part, MaterialPropertyBlock block, Made g)
    {
        if (part == null) return;
        part.GetPropertyBlock(block);
        Shade(block, g);
        part.SetPropertyBlock(block);
    }

    static void Shade(MaterialPropertyBlock block, Made g)
    {
        block.SetTexture(OpenId, g.open);
        block.SetVector(RectId, g.rect);
    }

    public override void Drop(RaisedIsland island)
    {
        if (!On) return;
        var g = island.Of<Made>();
        RaisedIsland.Destroy(g.open);
        g.open = null;
        g.map = null;
    }
}
