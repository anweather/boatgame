using System;
using UnityEngine;

// The great storm's wind over the home village through its hours, from the game's own weather (WeatherAhead.At: the wind's level, its way and its gusts), second by second from the moment its wall strikes there, its still eye and the wind back from the other side with it (StormShape). One thing the game does not have can be laid on it for the study: a top strength (the game's own is 36 m/s, near level 6). The storm crosses at its own speed, so a place downwind of the village has the same hour later (Later).
public struct StormMoment
{
    public Vector2 way;
    public float speed, gusts, storm;

    public readonly float Gust => WindGusts.Peak(gusts);

    public readonly float Lull => 1f - WindGusts.Capped(gusts);
}

public sealed class HoursOfStorm
{
    public const float From = -4200f, To = 3600f, Every = 5f, WetFrom = 60f, OurStrongest = 37f, OurTop = 36.1f;

    public readonly int seed;
    public readonly float strongest;
    public readonly Vector2 stormWay, village;
    public readonly PaceSettings pace;
    public readonly StormShape shape;
    readonly StormMoment[] at;

    public HoursOfStorm(int seed, float strongest = OurStrongest)
    {
        this.seed = seed;
        this.strongest = strongest;
        pace = RuiningStorm.Begin(PaceSettings.Default, 50000.0);
        shape = RuiningStorm.ShapeOf(pace);
        village = RuiningStorm.Village(seed);
        stormWay = RuiningStorm.Way(seed);
        var s = new WeatherCells.Systems();
        at = new StormMoment[(int)((To - From) / Every) + 1];
        for (int k = 0; k < at.Length; k++)
        {
            float since = From + k * Every;
            double world = RuiningStorm.OverheadAt(pace) + since;
            var m = WeatherAhead.At(seed, village, world, pace, 0f, 15f, s);
            var felt = WeatherHere.Felt(SeaWeather.Default, m.wind, m.local, m.still, seed, pace.Weather(world), pace);
            at[k] = new StormMoment { way = shape.PartAt(since) == StormPart.Eye ? (Back(since) ? -stormWay : stormWay) : felt.windToward.normalized, speed = felt.FeltSpeed, gusts = felt.gusts, storm = m.storm };
        }
    }

    public float Over => shape.Over;

    public float EyeFrom => shape.EyeFrom;

    public float EyeTo => shape.EyeTo;

    public float Later(Vector2 place) => Vector2.Dot(place - village, stormWay) / RuiningStorm.Speed;

    public double Weather(float since) => pace.Weather(RuiningStorm.OverheadAt(pace) + since);

    public bool Back(float since) => shape.Back(since);

    public bool Wet(float since) => since > WetFrom;

    public StormMoment At(float since)
    {
        float k = Mathf.Clamp((since - From) / Every, 0f, at.Length - 1.001f);
        int i = (int)k;
        StormMoment a = at[i], b = at[i + 1];
        var m = new StormMoment { speed = Mathf.Lerp(a.speed, b.speed, k - i), gusts = Mathf.Lerp(a.gusts, b.gusts, k - i), storm = Mathf.Lerp(a.storm, b.storm, k - i), way = (k - i < 0.5f ? a : b).way };
        m.speed *= 1f + (strongest / OurStrongest - 1f) * m.storm;
        return m;
    }

    public StormMoment At(float since, Vector2 place) => At(since - Later(place));
}
