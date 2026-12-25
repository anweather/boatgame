using System;
using UnityEngine;

// The trial of #1427: the isle's fine dead grass as a 1-hour fuel. Its water follows the air's balance (Simard's equilibrium from the air's warmth by the hour, Warmth.Air, and a humidity from a dew point at the night's coldest) with a lag of an hour, dew and fog wetting it toward Dew, rain toward Soaked in a quarter of that; the water above or below the clear day's mean is added to every grass cell's Wetness (PerPoint 65536ths a point, found by the experiment) before DryBelow and LushFrom are read. Everything is a sum of the clock and the weather: no draw (D2).
public static class DrynessTrial
{
    public const float Dew = 30f, Soaked = 35f, LagHours = 1f, RainLagHours = 0.25f, DewFromHumidity = 97f;
    public static int PerPoint = 1000;

    public sealed class Weather
    {
        public string name;
        public Func<float, bool> fog = h => false, rain = h => false;
    }

    public static float AirAt(float hour) => Warmth.Air(IslandPlan.ValleyCentre, hour, Warmth.Ground.Island);

    public static float DewPoint => AirAt(Warmth.Coldest);

    public static float Humidity(float hour, Weather w)
    {
        if (w.fog(hour) || w.rain(hour)) return 100f;
        float t = AirAt(hour), d = DewPoint;
        return Mathf.Min(100f, 100f * Mathf.Exp(17.62f * d / (243.12f + d) - 17.62f * t / (243.12f + t)));
    }

    public static float Balance(float celsius, float humidity)
    {
        float f = celsius * 9f / 5f + 32f, h = humidity;
        if (h < 10f) return 0.03229f + 0.281073f * h - 0.000578f * h * f;
        if (h < 50f) return 2.22749f + 0.160107f * h - 0.01478f * f;
        return 21.0606f + 0.005565f * h * h - 0.00035f * h * f - 0.483199f * h;
    }

    public static float Target(float hour, Weather w)
    {
        if (w.rain(hour)) return Soaked;
        float h = Humidity(hour, w);
        return h >= DewFromHumidity ? Dew : Balance(AirAt(hour), h);
    }

    public static float[] Day(Weather w, int stepsAnHour = 60)
    {
        int n = 24 * stepsAnHour;
        var m = new float[n];
        float water = 12f;
        for (int day = 0; day < 3; day++)
            for (int i = 0; i < n; i++)
            {
                float hour = i / (float)stepsAnHour;
                float lag = w.rain(hour) ? RainLagHours : LagHours;
                float target = Target(hour, w);
                water = target + (water - target) * Mathf.Exp(-1f / (stepsAnHour * lag));
                m[i] = water;
            }
        return m;
    }

    public static int Offset(float water, float mean) => Mathf.RoundToInt((water - mean) * PerPoint);

    public static string GrassAt(ValleyCells v, MadeLook look, int x, int y, int offset)
    {
        int wet = v.Wetness(x, y) + ValleyCells.WetnessOfLook(look) + offset;
        return wet < ValleyCells.DryBelow ? ValleyCells.DryGrass : wet >= ValleyCells.LushFrom ? ValleyCells.LushGrass : ValleyCells.Grass;
    }
}
