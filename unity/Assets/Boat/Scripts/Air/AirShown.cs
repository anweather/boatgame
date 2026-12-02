using UnityEngine;

// The air handed to the drawing (R15, unity/docs/sky-and-light.md "The air"): the one writer of the scene's fog, the air every shader draws by (_Air, Air.hlsl), the world's shape (_WorldShape), the fog's look (_FogLook), the storm's murk (_StormMurk) and the far haze's ring (_FarHaze); AirInPlay hands it the air each frame.
public static class AirShown
{
    public static readonly int AirId = Shader.PropertyToID("_Air"), FogLookId = Shader.PropertyToID("_FogLook"), StormMurkId = Shader.PropertyToID("_StormMurk"), WorldShapeId = Shader.PropertyToID("_WorldShape"), FarHazeId = Shader.PropertyToID("_FarHaze");

    static readonly FarHaze still = new();

    static FarHaze Ring(Air air)
    {
        if (!air.under && air.far != null) return air.far;
        var haze = air.Haze.linear;
        still.Fill(new Vector3(haze.r, haze.g, haze.b));
        return still;
    }

    public static void Write(Air air, Vector4 worldShape, Material skybox)
    {
        RenderSettings.fogDensity = air.Density;
        RenderSettings.fogColor = air.Haze;
        Shader.SetGlobalVector(AirId, air.Shaders);
        Shader.SetGlobalVector(FogLookId, air.FogLook);
        Shader.SetGlobalFloat(StormMurkId, air.murk);
        Shader.SetGlobalVector(WorldShapeId, worldShape);
        Shader.SetGlobalVectorArray(FarHazeId, Ring(air).ring);
        if (skybox != null) skybox.SetFloat(StormMurkId, air.murk);
    }

    public static void Off()
    {
        RenderSettings.fogDensity = Air.Clear;
        Shader.SetGlobalVector(AirId, Vector4.zero);
    }
}
