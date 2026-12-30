using UnityEngine;

// The green rim and the green flash of the setting sun (experiment #1176, on since X48; -no-green-flash turns it off): a soft emerald tint along the top of the sinking disc as it nears the sea's line, and the last sliver's top turning green and held over the line for HoldSeconds of play after the disc is gone, as bright as Bright of the disc's core at most (the experiment's numbers, fixed since R44); both as clear as the air (Clear: dry, no veils, no fog), never a roll. SkyCommon.hlsl GreenFlashed draws it.
public static class GreenFlash
{
    public const string Flag = "-no-green-flash";
    public const float HoldSeconds = 1f, Bright = 0.12f, DryFrom = 0.35f, WetBy = 0.75f, HighVeilKeeps = 0.5f;

    public static readonly bool On = !CommandLine.Has(Flag);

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
        return SlowSun.Now.Pace(hour) * Mathf.Max(now - then, 0f) / Mathf.Max(hourSeconds * minute, 1e-4f);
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
}
