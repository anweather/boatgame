using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;

// The sky's light at one moment for the sky experiments (#1178, #1347, #1289, #1290): Sky.cs's NightSky, Air and Apply worked out without the engine for an hour, a latitude, a day of the month and a veil held over the whole sky, and the same numbers written out for the real shader to be drawn with (tools/sky-bench).
public sealed class SkyLit
{
    public const float SunIntensity = 1.25f, Exposure = 14f, MonthDays = 8f, SmallMoonDays = 2.6f, MoonBright = 0.02f, MoonRadius = 1.1f, Eye = 1.7f;
    static readonly Color SunBase = new(1f, 0.95f, 0.86f), MoonTint = new(0.62f, 0.74f, 1f), NightGlow = new(0.010f, 0.014f, 0.026f);
    static readonly Vector3 MoonColour = V(new Color(1f, 0.98f, 0.92f));

    public float hour, latitude, high, mid, cirrus;
    public double days;
    public Vector3 sun, moon, small, light, sunColor, horizon, top, moonLight, nightGlow;
    public float night, moonLit, adapt, exposure, deepWhite, starsShown, moonSize, smallSize, sunDisc, elongation;
    public Vector2 deep;
    public int seed = 1;
    public NightStars.Figure figure;

    static Vector3 V(Color c) => new(c.r, c.g, c.b);

    public static float Lum(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    public static Vector3 Times(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

    public static SkyLit At(float hour, double days, float latitude = NightStars.HomeLatitude, float high = 0f, float mid = 0f, Vector3? sunAt = null, Vector3? moonAt = null)
    {
        var s = new SkyLit { hour = hour, days = days, latitude = latitude, high = high, mid = mid };
        s.sun = sunAt ?? Sky.SunDirection(hour, latitude);
        float month = (float)(days / MonthDays % 1.0);
        s.moon = moonAt ?? Sky.SunDirection(hour - 12f - month * 24f, latitude + 14f * Mathf.Sin(month * 2f * Mathf.PI * 1.07f + 1f));
        s.elongation = Vector3.Angle(s.moon, s.sun);
        s.moonLit = 0.5f * (1f - Vector3.Dot(s.moon, s.sun));
        s.night = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.04f, -0.2f, s.sun.y));
        float round = (float)(days / SmallMoonDays % 1.0) * 2f * Mathf.PI, r = MoonRadius * Mathf.Deg2Rad;
        var side = Vector3.Cross(s.moon, Vector3.up).normalized;
        var up = Vector3.Cross(side, s.moon);
        s.small = (s.moon + (side * Mathf.Cos(round) + up * (0.35f * Mathf.Sin(round))) * (r * 4.2f)).normalized;
        s.moonSize = r;
        s.smallSize = r * 0.27f * (Mathf.Sin(round) < 0f ? -1f : 1f);
        s.starsShown = 1f - 0.5f * s.moonLit * Mathf.Clamp01(s.moon.y * 4f);
        s.nightGlow = V(NightGlow) * (1f + 2f * s.moonLit * Mathf.Clamp01(s.moon.y * 3f));
        s.moonLight = MoonColour * Mathf.Lerp(0.3f, 1.1f, s.night);
        s.figure = NightStars.Plan(s.seed);

        float byMoon = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.17f, -0.27f, s.sun.y)) * Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(-0.03f, 0.1f, s.moon.y));
        bool moonlit = s.sun.y < -0.17f && byMoon > 0f;
        s.sunDisc = moonlit ? 0f : 1f;
        s.light = moonlit ? s.moon : s.sun;
        var lightNow = moonlit ? V(MoonTint) * (MoonBright * s.moonLit * byMoon * SunIntensity) : V(SunBase.linear) * SunIntensity;
        s.Air(lightNow);
        return s;
    }

    static float noonHorizon = -1f;

    void Air(Vector3 lightNow)
    {
        Vector3 horizonSum = Vector3.zero, topSum = Vector3.zero;
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            horizonSum += Atmosphere.Sky(new Vector3(Mathf.Cos(a), 0.035f, Mathf.Sin(a)).normalized, light);
        }
        var mean = horizonSum / 8f;
        deep = SkyDeep.Powers(1f, light.y);
        for (int i = 0; i < 8; i++)
        {
            float a = i * Mathf.PI / 4f;
            foreach (float up in new[] { 0.35f, 0.7f, 1.8f })
                topSum += SkyDeep.Deepened(Atmosphere.Sky(new Vector3(Mathf.Cos(a), up, Mathf.Sin(a)).normalized, light), mean, deep);
        }
        if (noonHorizon < 0f) noonHorizon = Lum(Atmosphere.Sky(new Vector3(1f, 0.035f, 0f).normalized, Sky.SunDirection(12f, Sky.DefaultLatitude)));
        adapt = Mathf.Clamp(Mathf.Sqrt(noonHorizon / Mathf.Max(Lum(mean), 1e-6f)), 1f, 8f);
        var s = lightNow * adapt;
        var glow = nightGlow * night;
        horizon = Times(mean * Exposure, s) + glow;
        top = Times(topSum / 24f * (Exposure * adapt) * 1.6f, s) + glow * 0.8f;
        sunColor = s;
        exposure = Exposure * adapt;
        deepWhite = Lum(Times(mean, s)) * exposure;
    }

    static void Put(SortedDictionary<string, float[]> g, string name, params float[] v) => g[name] = v;

    static void Put(SortedDictionary<string, float[]> g, string name, Vector3 v) => g[name] = new[] { v.x, v.y, v.z };

    static void Put(SortedDictionary<string, float[]> g, string name, Vector3 v, float w) => g[name] = new[] { v.x, v.y, v.z, w };

    public void Write(string path, float yaw, float pitch, float fov, string trial = "", string size = "", string map = "")
    {
        var g = new SortedDictionary<string, float[]>();
        Put(g, "_SunDirection", light);
        Put(g, "_TrueSun", sun);
        Put(g, "_SunDisc", sunDisc);
        Put(g, "_SunColor", sunColor);
        Put(g, "_SkyExposure", exposure);
        Put(g, "_SkyDeep", deep.x, deep.y, deepWhite, 0f);
        Put(g, "_HorizonColor", horizon);
        Put(g, "unity_FogColor", horizon, 1f);
        Put(g, "_FarHaze", Enumerable.Range(0, 256).SelectMany(_ => new[] { horizon.x, horizon.y, horizon.z, 1f }).ToArray());
        Put(g, "_AmbientTop", top);
        Put(g, "_AmbientBottom", top * 0.4f);
        Put(g, "_SunDim", Mathf.Lerp(1f, 0.85f, high) * Mathf.Lerp(1f, 0.35f, mid));
        Put(g, "_SkyHere", 0f, 0f, 0f, 0f);
        Put(g, "_CirrusCover", cirrus);
        Put(g, "_Night", night, starsShown, seed, 0f);
        Put(g, "_NightGlow", nightGlow);
        Put(g, "_MoonDir", moon, moonSize);
        Put(g, "_MoonSmall", small, smallSize);
        Put(g, "_MoonLight", moonLight);
        var pole = NightStars.Pole(NightStars.HomeLatitude);
        var rows = new[] { Vector3.right, Vector3.up, Vector3.forward }.Select(axis => NightStars.ToWorld(axis, hour, latitude)).ToArray();
        Put(g, "_StarTurnX", rows[0]);
        Put(g, "_StarTurnY", rows[1]);
        Put(g, "_StarTurnZ", rows[2]);
        Put(g, "_PoleStar", figure.pole.place, figure.pole.peak);
        for (int i = 0; i < figure.pointers.Length; i++) Put(g, "_StarPointer" + i, figure.pointers[i].place, figure.pointers[i].peak);
        Put(g, "_WorldSpaceCameraPos", 0f, Eye, 0f);
        Put(g, "_SkyTableEye", Eye);
        string F(float v) => v.ToString("R", CultureInfo.InvariantCulture);
        var text = "{\n  \"yaw\": " + F(yaw) + ", \"pitch\": " + F(pitch) + ", \"fov\": " + F(fov) + ", \"high\": " + F(high) + ", \"mid\": " + F(mid)
            + ", \"trial\": \"" + trial + "\", \"size\": \"" + size + "\", \"map\": \"" + map + "\",\n  \"globals\": {\n"
            + string.Join(",\n", g.Select(p => "    \"" + p.Key + "\": [" + string.Join(", ", p.Value.Select(F)) + "]")) + "\n  }\n}\n";
        Directory.CreateDirectory(Path.GetDirectoryName(Path.GetFullPath(path)));
        File.WriteAllText(path, text);
    }
}
