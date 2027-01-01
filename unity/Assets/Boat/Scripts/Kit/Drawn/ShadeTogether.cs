using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// The shade and the depth of all of a mesh's looks in one draw (691, ShadeRuns): each look is painted in a copy of its material that is asked for its colour alone, and one part more, over the very corners and in the kit's own shader, is asked for everything but colour. So a thing of twelve looks is thirteen draws in the picture where it was twenty-four, and one in each shadow square where it was twelve; the shader, its words and its corners are what they were, so the picture is too.
public static class ShadeTogether
{
    public const string Kit = "Boat/Kit", Colour = "UniversalForward", Depth = "DepthNormals", DepthAlone = "DepthOnly", Shade = "ShadowCaster";

    static readonly int CullId = Shader.PropertyToID("_Cull");
    static readonly string[] Words = { "_ALPHATEST_ON", "_SURFACE_TYPE_TRANSPARENT", "_NORMALMAP", "_PARALLAXMAP", "_DETAIL_MULX2", "_DETAIL_SCALED" };
    static readonly Dictionary<Material, Material> painted = new();
    static readonly Dictionary<int, Material> shades = new();

    public static int Sides(Material look)
    {
        if (look == null || look.shader.name != Kit || look.renderQueue >= (int)RenderQueue.AlphaTest) return ShadeRuns.Own;
        foreach (string word in Words)
            if (look.IsKeywordEnabled(word)) return ShadeRuns.Own;
        return (int)look.GetFloat(CullId);
    }

    public static Material ColourAlone(Material look)
    {
        if (painted.TryGetValue(look, out var known) && known != null) return known;
        return painted[look] = Painted(look);
    }

    public static Material Painted(Material look)
    {
        var own = new Material(look) { name = look.name + ", its colour", hideFlags = HideFlags.DontSave };
        foreach (string pass in new[] { Depth, DepthAlone, Shade }) own.SetShaderPassEnabled(pass, false);
        return own;
    }

    public static Material AllButColour(Material of, int sides)
    {
        if (shades.TryGetValue(sides, out var known) && known != null) return known;
        var own = new Material(of) { name = "Shade and depth of all looks", hideFlags = HideFlags.DontSave };
        own.SetShaderPassEnabled(Colour, false);
        return shades[sides] = own;
    }

    public static List<ShadeRuns.Run> Runs(IReadOnlyList<Material> looks, System.Func<int, (int from, int count)> part)
    {
        var parts = new List<(int, int, int)>(looks.Count);
        for (int k = 0; k < looks.Count; k++) parts.Add((part(k).from, part(k).count, Sides(looks[k])));
        return ShadeRuns.Of(parts);
    }
}
