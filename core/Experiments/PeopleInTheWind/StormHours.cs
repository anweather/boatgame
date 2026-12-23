using System;
using UnityEngine;

// The great storm's wind over the home village through its hours, from the game's own weather (WeatherAhead.At: the wind's level, its way and its gusts), second by second from the moment it is overhead. Two things the game does not have can be laid on it for the study: a top strength (the game's own is 37 m/s, level 6) and a still eye in its middle, the wind coming back from the other side. The storm crosses at its own speed, so a place downwind of the village has the same hour later (Later).
public struct StormMoment
{
    public Vector2 way;
    public float speed, gusts, storm;

    public readonly float Gust => WindGusts.Peak(gusts);

    public readonly float Lull => 1f - WindGusts.Capped(gusts);
}

public sealed class StormHours
{
    public const float From = -4200f, To = 3000f, Every = 5f, EyeEdge = 20f, WetFrom = 60f, OurStrongest = 37f;

    public readonly int seed;
    public readonly float strongest, eye;
    public readonly Vector2 stormWay, village;
    public readonly PaceSettings pace;
    readonly StormMoment[] at;

    public StormHours(int seed, float strongest = OurStrongest, float eye = 0f)
    {
        this.seed = seed;
        this.strongest = strongest;
        this.eye = eye;
        pace = RuiningStorm.Begin(PaceSettings.Default, 50000.0);
        village = RuiningStorm.Village(seed);
        stormWay = RuiningStorm.Way(seed);
        var s = new WeatherCells.Systems();
        at = new StormMoment[(int)((To - From) / Every) + 1];
        for (int k = 0; k < at.Length; k++)
        {
            double world = RuiningStorm.OverheadAt(pace) + From + k * Every;
            var m = WeatherAhead.At(seed, village, world, pace, 0f, 15f, s);
            var felt = WeatherHere.Felt(SeaWeather.Default, m.wind, m.local, m.still, seed, pace.Weather(world), pace);
            at[k] = new StormMoment { way = felt.windToward.normalized, speed = felt.FeltSpeed, gusts = felt.gusts, storm = m.storm };
        }
    }

    public float Over => RuiningStorm.Over;

    public float EyeFrom => Over * 0.5f - eye * 0.5f;

    public float EyeTo => Over * 0.5f + eye * 0.5f;

    public float Later(Vector2 place) => Vector2.Dot(place - village, stormWay) / RuiningStorm.Speed;

    public double Weather(float since) => pace.Weather(RuiningStorm.OverheadAt(pace) + since);

    public bool Back(float since) => eye > 0f && since > Over * 0.5f;

    public bool Wet(float since) => since > WetFrom;

    public StormMoment At(float since)
    {
        float k = Mathf.Clamp((since - From) / Every, 0f, at.Length - 1.001f);
        int i = (int)k;
        StormMoment a = at[i], b = at[i + 1];
        var m = new StormMoment { speed = Mathf.Lerp(a.speed, b.speed, k - i), gusts = Mathf.Lerp(a.gusts, b.gusts, k - i), storm = Mathf.Lerp(a.storm, b.storm, k - i), way = Vector2.Lerp(a.way, b.way, k - i).normalized };
        m.speed *= 1f + (strongest / OurStrongest - 1f) * m.storm;
        if (eye <= 0f) return m;
        float still = Mathf.SmoothStep(0f, 1f, Mathf.Min((since - EyeFrom) / EyeEdge, (EyeTo - since) / EyeEdge));
        m.speed = Mathf.Lerp(m.speed, 1f, still);
        m.gusts = Mathf.Lerp(m.gusts, 0f, still);
        if (Back(since) && m.storm > 0f) m.way = -m.way;
        return m;
    }

    public StormMoment At(float since, Vector2 place) => At(since - Later(place));
}
