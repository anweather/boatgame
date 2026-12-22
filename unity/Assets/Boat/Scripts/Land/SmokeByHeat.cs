using UnityEngine;

// The village's smoke rising by its heat against the air's (experiment #1470, off by default; -smoke-by-heat turns it on): the air's layers read from the hour, the sky and the wind (a lid of cool still air a few tens of metres up at a calm clear dawn, a deep layer stirred by the sun's thermals on a fair afternoon, a low lid and a heavy damp air under a front's grey veil), and a puff that leaves the fire hot, cools toward the air around it, rises by its heat over the air's and sinks by its weight; Village draws the village fire's and the smokehouse's smoke from its speeds.
public static class SmokeByHeat
{
    public const string Flag = "-smoke-by-heat";
    public static bool On = CommandLine.Has(Flag);

    public const float Lasts = 30f, Step = 0.05f, StartSpeed = 3f, StartHeat = 40f, Buoyancy = 9.81f / 290f, Drag = 0.25f;
    public const float FairLid = 900f, GreyLid = 250f, DawnLid = 45f, FrontLid = 12f, LidThick = 4f;
    public const float LidJump = 15f, PlainJump = 1f, AboveLid = 0.004f;
    public const float FairBelow = -0.03f, GreyBelow = 0.002f, DawnBelow = 0.05f;
    public const float Mixes = 0.08f, MixesByWind = 0.015f, MixesByFront = 0.25f, Weight = 0.03f, FrontWeight = 0.3f, Stirred = 1.5f;
    public const float CalmFrom = 3f, CalmGone = 7f, ThermalsTorn = 4f, ThermalsGone = 10f, Stopped = 0.3f, MostSpread = 3f;
    public const int Samples = 8;

    public struct Air
    {
        public float dawn, sun, front, wind;
        public float lid, jump, below, above, mixes, weight;

        public readonly float Lift(float high) => Stirred * sun * (1f - Mathf.InverseLerp(ThermalsTorn, ThermalsGone, wind)) * Mathf.SmoothStep(0f, 1f, 1f - high / lid);

        public readonly float Heat(float high)
        {
            float under = below * Mathf.Min(high, lid);
            float over = Mathf.Max(high - lid, 0f) * above;
            return under + over + jump * Mathf.SmoothStep(0f, 1f, (high - lid) / LidThick + 0.5f);
        }
    }

    public struct Rise
    {
        public float[] speed;
        public float top, last, fastest, spread;
    }

    public static float DawnHours(float hour) =>
        hour < 12f ? 1f - Mathf.InverseLerp(7f, 10f, hour) : Mathf.InverseLerp(18f, 21f, hour);

    public static float SunHours(float hour) => Mathf.InverseLerp(9f, 13f, hour) * Mathf.InverseLerp(18.5f, 15.5f, hour);

    public static float Cover(WeatherCells.Local sky) => Mathf.Clamp01(Mathf.Max(Mathf.Max(sky.overcast, sky.mid * 0.8f), sky.stratus));

    public static float FrontNear(WeatherCells.Local sky) =>
        Mathf.Clamp01(Mathf.Max(Mathf.Max(sky.mid * 1.25f, sky.high * 0.5f), Mathf.Max(Mathf.Max(sky.rainSheet, sky.storm) * 2f, sky.spreadDeck)));

    public static Air From(float hour, WeatherCells.Local sky, float wind)
    {
        var seen = sky.Seen;
        float clear = 1f - Cover(seen), calm = 1f - Mathf.InverseLerp(CalmFrom, CalmGone, wind);
        var a = new Air
        {
            dawn = DawnHours(hour) * clear * calm,
            sun = SunHours(hour) * Mathf.Lerp(0.35f, 1f, clear),
            front = FrontNear(seen),
            wind = wind,
        };
        return Layers(a);
    }

    public static Air Layers(Air a)
    {
        a.lid = Mathf.Lerp(Mathf.Lerp(Mathf.Lerp(GreyLid, FairLid, a.sun), DawnLid, a.dawn), FrontLid, a.front);
        a.jump = Mathf.Lerp(PlainJump, LidJump, Mathf.Max(a.dawn, a.front));
        a.below = Mathf.Lerp(Mathf.Lerp(GreyBelow, FairBelow, a.sun), DawnBelow, Mathf.Max(a.dawn, a.front));
        a.above = AboveLid;
        a.mixes = Mixes + MixesByWind * a.wind + MixesByFront * a.front;
        a.weight = Mathf.Lerp(Weight, FrontWeight, a.front);
        return a;
    }

    public static Rise Puff(Air air)
    {
        var r = new Rise { speed = new float[Samples] };
        float high = 0f, w = StartSpeed, heat = StartHeat, stopped = 0f;
        int steps = Mathf.RoundToInt(Lasts / Step), every = steps / (Samples - 1);
        for (int i = 0; i <= steps; i++)
        {
            float up = w + air.Lift(high);
            if (i % every == 0 && i / every < Samples) r.speed[i / every] = up;
            r.fastest = Mathf.Max(r.fastest, Mathf.Abs(up));
            if (Mathf.Abs(high - air.lid) < LidThick * 2f && Mathf.Abs(w) < Stopped) stopped += Step;
            float over = heat - air.Heat(high);
            heat -= over * air.mixes * Step;
            w += (Buoyancy * over - air.weight - Drag * w) * Step;
            high += up * Step;
            if (high < 0f)
            {
                high = 0f;
                w = Mathf.Max(w, 0f);
            }
            r.top = Mathf.Max(r.top, high);
        }
        r.last = high;
        r.spread = 1f + MostSpread * stopped / Lasts;
        return r;
    }

    public static bool Same(Air a, Air b) =>
        Mathf.Round(a.dawn * 20f) == Mathf.Round(b.dawn * 20f) && Mathf.Round(a.sun * 20f) == Mathf.Round(b.sun * 20f) &&
        Mathf.Round(a.front * 20f) == Mathf.Round(b.front * 20f) && Mathf.Round(a.wind) == Mathf.Round(b.wind);
}
