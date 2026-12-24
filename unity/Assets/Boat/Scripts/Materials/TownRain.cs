using System.Collections.Generic;
using UnityEngine;

// The one writer of what a town's rain is drawn from (#1110; Shaders/KitWetField.hlsl reads it), called only while RainyTowns.On: Lay hands over what stands still (where the ground holds and runs water, WetGround's picture and its square; the depth seen from the rain's side, drawn once by whoever lays the town, and the way into it), Lamps the lamps nearest the eye, Now the weather's state (WetWeather) with the game's clock and the sky's colours, and Stuff gives a material how porous its stuff is and how smooth when wet, in URP's clear coat slots, which the kit draws nothing with. Hide leaves the town dry as before.
public static class TownRain
{
    public const int MostLamps = 24;
    public const float ClockWraps = 3600f;

    static readonly int OnId = Shader.PropertyToID("_KitWetOn"), RoofId = Shader.PropertyToID("_KitRainRoof"), RoofFromId = Shader.PropertyToID("_KitRainRoofFrom"), FallId = Shader.PropertyToID("_KitRainFall");
    static readonly int GroundId = Shader.PropertyToID("_KitWetGround"), RectId = Shader.PropertyToID("_KitWetGroundRect"), WetId = Shader.PropertyToID("_KitWet"), NowId = Shader.PropertyToID("_KitWetNow");
    static readonly int LampAtId = Shader.PropertyToID("_KitWetLampAt"), LampColourId = Shader.PropertyToID("_KitWetLampColour"), LampCountId = Shader.PropertyToID("_KitWetLampCount");
    static readonly int HighId = Shader.PropertyToID("_KitWetSkyHigh"), LowId = Shader.PropertyToID("_KitWetSkyLow"), UnderId = Shader.PropertyToID("_KitWetUnder"), MistId = Shader.PropertyToID("_KitWetMist");
    static readonly int PorousId = Shader.PropertyToID("_ClearCoatMask"), ShineId = Shader.PropertyToID("_ClearCoatSmoothness");
    static readonly Vector4[] lampAt = new Vector4[MostLamps], lampColour = new Vector4[MostLamps];

    public static Texture2D Picture(float[] water, int size)
    {
        var t = new Texture2D(size, size, TextureFormat.RGBAFloat, false, true) { name = "Wet ground", wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave };
        t.SetPixelData(water, 0);
        t.Apply(false, true);
        return t;
    }

    public static void Lay(Texture water, Vector2 from, float across, Texture roof, Matrix4x4 intoRoof, Vector3 fall)
    {
        Shader.SetGlobalTexture(GroundId, water);
        Shader.SetGlobalVector(RectId, new Vector4(from.x, from.y, 1f / across, 1f / across));
        Shader.SetGlobalTexture(RoofId, roof);
        Shader.SetGlobalMatrix(RoofFromId, intoRoof);
        Shader.SetGlobalVector(FallId, fall.normalized);
    }

    public static void Lamps(IReadOnlyList<(Vector3 at, float size, Color light)> nearest)
    {
        int n = Mathf.Min(nearest.Count, MostLamps);
        for (int i = 0; i < n; i++)
        {
            var (at, size, light) = nearest[i];
            lampAt[i] = new Vector4(at.x, at.y, at.z, size);
            lampColour[i] = light;
        }
        Shader.SetGlobalVectorArray(LampAtId, lampAt);
        Shader.SetGlobalVectorArray(LampColourId, lampColour);
        Shader.SetGlobalFloat(LampCountId, n);
    }

    public static void Now(WetWeather wet, double clock, float lamps, Color high, Color low, Color under, float mist)
    {
        Shader.SetGlobalVector(WetId, new Vector4(wet.spots, wet.soak, wet.film, wet.pool));
        Shader.SetGlobalVector(NowId, new Vector4(wet.rain, (float)(clock % ClockWraps), wet.Drying ? 1f : 0f, lamps));
        Shader.SetGlobalVector(HighId, high);
        Shader.SetGlobalVector(LowId, low);
        Shader.SetGlobalVector(UnderId, under);
        Shader.SetGlobalFloat(MistId, mist);
        Shader.SetGlobalFloat(OnId, Shows(wet, mist) ? 1f : 0f);
    }

    public static bool Shows(WetWeather wet, float mist) => !wet.Dry || mist > 0f;

    public static void Hide() => Shader.SetGlobalFloat(OnId, 0f);

    public static void Stuff(Material m, WetStuff stuff) => Stuff(m, stuff.porous, stuff.shine);

    public static void Stuff(Material m, float porous, float shine)
    {
        m.SetFloat(PorousId, porous);
        m.SetFloat(ShineId, shine);
    }
}
