using UnityEngine;

// The green rim and the green flash of the setting sun (experiment #1176, on since X48; -no-green-flash turns it off): a soft emerald tint along the top of the sinking disc as it nears the sea's line, and the last sliver's top turning green and held over the line for -green-flash-hold seconds of play (1 by default) after the disc is gone; both as clear as the air (Clear: dry, no veils, no fog), never a roll. SkyCommon.hlsl GreenFlashed draws it.
public static class GreenFlash
{
    public const string Flag = "-no-green-flash", HoldFlag = "-green-flash-hold", BrightFlag = "-green-flash-bright";
    public const float HoldByDefault = 1f, BrightByDefault = 0.12f, DryFrom = 0.35f, WetBy = 0.75f, HighVeilKeeps = 0.5f;

    public static bool On = System.Array.IndexOf(System.Environment.GetCommandLineArgs(), Flag) < 0;
    public static float HoldSeconds = ArgAfter(HoldFlag, HoldByDefault);
    public static float Bright = ArgAfter(BrightFlag, BrightByDefault);

    static readonly int Id = Shader.PropertyToID("_GreenFlash");

    public static float Clear(WeatherCells.Local here, float fog)
    {
        float dry = 1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(DryFrom, WetBy, here.humidity));
        float veiled = (1f - here.overcast) * (1f - here.mid) * (1f - here.rainSheet) * (1f - here.stratus) * (1f - HighVeilKeeps * here.high);
        return Mathf.Clamp01(dry * veiled * (1f - Mathf.Clamp01(fog)));
    }

    public static float SinkingPerSecond(float hour, float latitude, float hourSeconds)
    {
        const float minute = 1f / 60f;
        float now = Mathf.Asin(Mathf.Clamp(Sky.SunDirection(hour, latitude).y, -1f, 1f));
        float then = Mathf.Asin(Mathf.Clamp(Sky.SunDirection(hour + minute, latitude).y, -1f, 1f));
        return Mathf.Max(now - then, 0f) / Mathf.Max(hourSeconds * minute, 1e-4f);
    }

    public static void Set(WeatherCells.Local here, float fog, float hour, float latitude, float hourSeconds)
    {
        if (!On)
        {
            Shader.SetGlobalVector(Id, Vector4.zero);
            return;
        }
        Shader.SetGlobalVector(Id, new Vector4(Clear(here, fog), HoldSeconds * SinkingPerSecond(hour, latitude, hourSeconds), Bright, 0f));
    }

    static float ArgAfter(string flag, float otherwise)
    {
        var args = System.Environment.GetCommandLineArgs();
        int i = System.Array.IndexOf(args, flag);
        return i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float v) ? v : otherwise;
    }
}
