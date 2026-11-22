using UnityEngine;

// The one writer of the air into the drawing (B166, unity/docs/sky-and-light.md "The air"): late in each frame, after the sky has made the air where the camera is (Sky.AirHere) and the water has said whether the eye is under it (Underwater), the air goes into the scene's fog (the colour every shader greys toward, and URP's density for the Lit things, matched to the air), the air every shader draws by (_Air, Air.hlsl), the world's shape (_WorldShape, the pace's radius dial, B175), the fog's look (_FogLook) and the storm's murk (_StormMurk, the skybox's and the shaders'). Sky adds it to its own object.
[ExecuteAlways]
[DefaultExecutionOrder(1000)]
public class AirInPlay : MonoBehaviour
{
    public static readonly int AirId = Shader.PropertyToID("_Air"), FogLookId = Shader.PropertyToID("_FogLook"), StormMurkId = Shader.PropertyToID("_StormMurk"), WorldShapeId = Shader.PropertyToID("_WorldShape"), FarHazeId = Shader.PropertyToID("_FarHaze");

    static readonly FarHaze still = new();

    public static Air Written { get; private set; }

    void LateUpdate()
    {
        using var cost = Cost.Of("AirInPlay.LateUpdate");
        var sky = Sky.Instance;
        if (sky == null) return;
        var air = sky.AirHere;
        var water = Underwater.Instance;
        if (water != null && water.Showing) air = air.Under(water.Level, water.Density);
        Write(air, sky.material);
    }

    void OnDisable()
    {
        RenderSettings.fogDensity = Air.Clear;
        Shader.SetGlobalVector(AirId, Vector4.zero);
    }

    static FarHaze Ring(Air air)
    {
        if (!air.under && air.far != null) return air.far;
        var haze = air.Haze.linear;
        still.Fill(new Vector3(haze.r, haze.g, haze.b));
        return still;
    }

    static void Write(Air air, Material skybox)
    {
        Written = air;
        RenderSettings.fogDensity = air.Density;
        RenderSettings.fogColor = air.Haze;
        Shader.SetGlobalVector(AirId, air.Shaders);
        Shader.SetGlobalVector(FogLookId, air.FogLook);
        Shader.SetGlobalFloat(StormMurkId, air.murk);
        Shader.SetGlobalVector(WorldShapeId, WorldShapes.Now.ForShaders);
        Shader.SetGlobalVectorArray(FarHazeId, Ring(air).ring);
        if (skybox != null) skybox.SetFloat(StormMurkId, air.murk);
    }
}
