using System;
using UnityEngine;

// The water in the valley isle's fine dead grass, in percent, by the hour and the weather (#1621, from experiment #1427): a 1-hour fuel, whose water follows the air's balance (Simard's, from the air's warmth by the hour, Warmth.Air, and a humidity from a dew point at the night's coldest) an hour behind; dew and fog wet it toward Dew, rain toward Soaked in a quarter of an hour. Stepped a minute of the world's day at a time, the weather asked for once in WeatherEvery of them at least, so how often it is asked changes nothing but a shower's edge; a gap longer than SettleMinutes, and the first asking, start from the clear day's water that long ago. Wetness is that water above or below the clear day's mean as every grass cell's Wetness counts it, in whole steps of a point, 0 at the mean. The fog and rain are asked for by how many hours ago, 0 to 1 each; none given is a clear sky. A sum of the clock and the weather: no draw (D2).
public sealed class GrassWater
{
    public const float Dew = 30f, Soaked = 35f, LagHours = 1f, RainLagHours = 0.25f, DewFromHumidity = 97f;
    public const float FogWets = 0.3f, RainSoaks = 0.1f;
    public const int PerPoint = 300;
    public const int MinutesAnHour = 60, DayMinutes = 24 * MinutesAnHour, SettleMinutes = 8 * MinutesAnHour, WeatherEvery = 5, JitterMinutes = 10;
    const int DaysToRepeat = 3;
    const float FirstWater = 12f;

    static readonly float Lag = Mathf.Exp(-1f / (MinutesAnHour * LagHours)), RainLag = Mathf.Exp(-1f / (MinutesAnHour * RainLagHours));

    readonly float[] target = new float[DayMinutes], clear = new float[DayMinutes];
    int minute = -1;

    public GrassWater(Vector2 place)
    {
        var air = new float[DayMinutes];
        float dewPoint = float.MaxValue;
        for (int i = 0; i < DayMinutes; i++)
        {
            air[i] = Warmth.Air(place, i / (float)MinutesAnHour, Warmth.Ground.Island);
            dewPoint = Mathf.Min(dewPoint, air[i]);
        }
        for (int i = 0; i < DayMinutes; i++)
        {
            float humidity = Humidity(air[i], dewPoint);
            target[i] = humidity >= DewFromHumidity ? Dew : Balance(air[i], humidity);
        }
        float water = FirstWater;
        for (int i = 0; i < DaysToRepeat * DayMinutes; i++)
            clear[i % DayMinutes] = water = Toward(water, target[i % DayMinutes], Lag);
        double sum = 0;
        foreach (float w in clear) sum += w;
        Mean = (float)(sum / DayMinutes);
    }

    public float Mean { get; }

    public float Water { get; private set; }

    public int Wetness => WetnessOf(Water);

    public float ClearAt(float hour) => clear[MinuteOf(hour)];

    public int WetnessOf(float water) => Mathf.RoundToInt(water - Mean) * PerPoint;

    public static float Humidity(float celsius, float dewPoint) =>
        Mathf.Min(100f, 100f * Mathf.Exp(17.62f * dewPoint / (243.12f + dewPoint) - 17.62f * celsius / (243.12f + celsius)));

    public static float Balance(float celsius, float humidity)
    {
        float f = celsius * 9f / 5f + 32f, h = humidity;
        if (h < 10f) return 0.03229f + 0.281073f * h - 0.000578f * h * f;
        if (h < 50f) return 2.22749f + 0.160107f * h - 0.01478f * f;
        return 21.0606f + 0.005565f * h * h - 0.00035f * h * f - 0.483199f * h;
    }

    static float Toward(float water, float target, float lag) => target + (water - target) * lag;

    static int MinuteOf(float hour) => Mathf.FloorToInt(Mathf.Repeat(hour, 24f) * MinutesAnHour) % DayMinutes;

    public void At(float hour, Func<float, (float fog, float rain)> weatherAgo)
    {
        int now = MinuteOf(hour), gone = minute < 0 ? DayMinutes : (now - minute + DayMinutes) % DayMinutes;
        if (gone >= DayMinutes - JitterMinutes && minute >= 0) return;
        if (gone > SettleMinutes)
        {
            gone = SettleMinutes;
            Water = clear[(now - gone + DayMinutes) % DayMinutes];
        }
        minute = now;
        (float fog, float rain) sky = default;
        for (int ago = gone - 1, k = 0; ago >= 0; ago--, k++)
        {
            if (weatherAgo != null && k % WeatherEvery == 0) sky = weatherAgo(ago / (float)MinutesAnHour);
            bool rains = sky.rain >= RainSoaks;
            float toward = rains ? Soaked : sky.fog >= FogWets ? Dew : target[(now - ago + DayMinutes) % DayMinutes];
            Water = Toward(Water, toward, rains ? RainLag : Lag);
        }
    }
}
