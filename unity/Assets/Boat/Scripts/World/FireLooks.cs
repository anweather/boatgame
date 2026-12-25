using UnityEngine;

// The fire's looks as any module may ask for them (I26b): the flame's and the smoke's shaders, which the land keeps (the village's) and hands in as it is enabled, so a module that draws a fire without using the land (the valley isle's chemistry) finds them here; null until then. Far is the one great fire away from the village (the ship's, the valley isle's) that lights the sea as the village's fire does (Sea.shader's _FireAt, its last place: where it is and how big, 0 when none; X32). Ramp is the fire's colour by its heat (X36, FireHeat), handed to every shader as _FireRamp once a scene is loaded.
public static class FireLooks
{
    public static Shader Flame { get; set; }

    public static Shader Smoke { get; set; }

    public static Vector4 Far { get; set; }

    static readonly int RampId = Shader.PropertyToID("_FireRamp");

    static Texture2D ramp;

    public static Texture2D Ramp
    {
        get
        {
            if (ramp != null) return ramp;
            ramp = new Texture2D(FireHeat.RampTexels, 1, TextureFormat.RGBAHalf, false, true) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave, name = "Fire ramp" };
            ramp.SetPixels(FireHeat.LightRamp());
            ramp.Apply(false, true);
            return ramp;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    public static void ShareRamp() => Shader.SetGlobalTexture(RampId, Ramp);
}
