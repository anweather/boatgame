using UnityEngine;

// How open the ground is to the sky (experiment #1536, off by default; -sky-openness turns it on): each island's sky openness map made with its ground on the worker (SkyOpenness), kept with the island as a texture and handed to its ground, its rocks and its grass, whose shaders (Land.shader, Grass.shader, SkyOpen.hlsl) take the sky's light by it; off, it is not one of the raising steps at all, so nothing is made, nothing drawn changes and an island is ready on the same frame.
public sealed class SkyOpenStep : RaisingStep
{
    public const string Flag = "-sky-openness";

    public static bool On { get; } = CommandLine.Has(Flag);

    public sealed class Made
    {
        public SkyOpenness.Map map;
        public Texture2D open;
        public Vector4 rect;
    }

    static readonly int OpenId = Shader.PropertyToID("_SkyOpen"), RectId = Shader.PropertyToID("_SkyOpenRect");

    public override bool Taken => On;
    public override int MakeOrder => 80;
    public override int RaiseOrder => 45;

    public override void Make(RaisedIsland island)
    {
        if (!On || island.heights == null) return;
        island.Of<Made>().map = SkyOpenness.Make(island.heights, island.n, island.step, island.plan.half);
    }

    public override void Raise(RaisedIsland island)
    {
        if (!On) return;
        var g = island.Of<Made>();
        var map = g.map;
        if (map == null) return;
        g.map = null;
        g.open = RaisedIsland.Map("Sky openness", map.width, map.height, TextureFormat.R8);
        g.open.SetPixelData(map.open, 0);
        g.open.Apply(false, true);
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
