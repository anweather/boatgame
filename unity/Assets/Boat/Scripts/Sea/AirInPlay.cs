using UnityEngine;

// The one writer of the air into the drawing (B166, unity/docs/sky-and-light.md "The air"): late in each frame, after the sky has made the air where the camera is (Sky.AirHere) and the water has said whether the eye is under it (Underwater), the air goes into the scene's fog (URP's density and colour, for the shaders' MixFog and the sail's Lit), the far air (_FarAir, FarAir.hlsl), the fog's look (_FogLook) and the storm's murk (_StormMurk, the skybox's and the shaders'). Sky adds it to its own object.
[ExecuteAlways]
[DefaultExecutionOrder(1000)]
public class AirInPlay : MonoBehaviour
{
    public static readonly int FarAirId = Shader.PropertyToID("_FarAir"), FogLookId = Shader.PropertyToID("_FogLook"), StormMurkId = Shader.PropertyToID("_StormMurk");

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
        Shader.SetGlobalVector(FarAirId, Vector4.zero);
    }

    static void Write(Air air, Material skybox)
    {
        Written = air;
        RenderSettings.fogDensity = air.Density;
        RenderSettings.fogColor = air.Seen;
        Shader.SetGlobalVector(FarAirId, air.FarAir);
        Shader.SetGlobalVector(FogLookId, air.FogLook);
        Shader.SetGlobalFloat(StormMurkId, air.murk);
        if (skybox != null) skybox.SetFloat(StormMurkId, air.murk);
    }
}
