using System.Collections.Generic;
using UnityEngine;

// A cave breathes and drips by the clock (brief 320). Its air: a hollow of so many cubic metres takes air in when the weather outside grows heavier and gives it out when it lightens, beside a steady draught to the hole in its roof; through a narrow place that is a wind, louder and higher the faster it goes and the tighter it is, and each breath begins on the side it comes from and passes the ear. Its drops: each its own place, its own beat that never changes, on stone or into water, so that whoever has heard one can find it again. No roll: the same second, the same breath and the same drops.
public struct CaveDrop
{
    public float x, y, z, every, first, falls;
    public bool water;
}

public struct CaveDripped
{
    public int drop;
    public long k;
    public float at, loud;
}

public static class CaveAir
{
    public const float BreathSeconds = 11f, Uneven = 0.35f, SteadyShare = 0.55f, HeardFrom = 0.6f, FullAt = 6f, PassesMetres = 7f;
    public const float Pressure = 101300f;

    public static float Flow(float hollowCubic, float pascalsASecond) => hollowCubic * pascalsASecond / Pressure;

    public static float Fast(float cubicASecond, float squareMetres) => cubicASecond / Mathf.Max(0.02f, squareMetres);

    public static float Breath(float clock)
    {
        float turn = clock / BreathSeconds;
        float swell = 0.5f - 0.5f * Mathf.Cos(2f * Mathf.PI * (turn + 0.12f * Mathf.Sin(turn * 1.7f)));
        return SteadyShare * (1f - Uneven) + (1f - SteadyShare) * swell + Uneven * SteadyShare * (0.5f + 0.5f * Mathf.Sin(turn * 2.31f + 1f));
    }

    public static float Loud(float fast)
    {
        float v = Mathf.Clamp01((Mathf.Abs(fast) - HeardFrom) / (FullAt - HeardFrom));
        return v * v;
    }

    public static float Hz(float fast, float wide) => Mathf.Clamp(260f + 0.2f * Mathf.Abs(fast) * 70f / Mathf.Max(0.1f, wide), 260f, 1100f);

    public static float Along(float clock) => (Mathf.Repeat(clock / BreathSeconds, 1f) * 2f - 1f) * PassesMetres;

    public static float ShowsAlong(float clock)
    {
        float at = Mathf.Repeat(clock / BreathSeconds, 1f);
        return Mathf.Pow(Mathf.Sin(Mathf.PI * at), 1.5f);
    }

    public static List<CaveDripped> Drips(CaveDrop[] drops, float from, float to)
    {
        var all = new List<CaveDripped>();
        for (int i = 0; i < drops.Length; i++)
        {
            var d = drops[i];
            for (long k = (long)Mathf.Max(0f, Mathf.Floor((from - d.first) / d.every)); d.first + k * d.every < to; k++)
            {
                float at = d.first + k * d.every;
                if (at < from) continue;
                all.Add(new CaveDripped { drop = i, k = k, at = at, loud = Struck(d.falls) * (0.85f + 0.15f * CaveEcho.Luck(i, (int)k, 21)) });
            }
        }
        return all;
    }

    public static float Struck(float falls) => Mathf.Clamp(0.35f + 0.1f * Mathf.Sqrt(Mathf.Max(0f, falls)), 0.35f, 1f);

    public static float Falls(float metres) => Mathf.Sqrt(2f * metres / 9.81f);

    public static float HeardAfter(float metres) => Falls(metres) + metres / CaveEcho.Speed;
}
