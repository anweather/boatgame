using UnityEngine;

// StormSea.Energies copied with one change, the shape of the wind sea's energy over wavelength: the game's hand-made one
// (x^2.2 below the peak, a bell of width 0.09 above it, x the length over the peak's) or JONSWAP's, at the same height, peak
// length and spread of ways. A bank wave stands for a slice of log wavelength, so its energy goes as omega S(omega): with
// omega over the peak's as x^-1/2 that is x^2 exp(-1.25 x^2) gamma^r, r = exp(-(x^-1/2 - 1)^2 / (2 sigma^2)), sigma 0.07 on the
// long side of the peak and 0.09 on the short, gamma 3.3.
public enum SeaShape
{
    Ours,
    Jonswap,
}

public static class StormSeaTrial
{
    public const float Gamma = 3.3f;

    public static float Shape(SeaShape shape, float x, float width, float gamma = Gamma)
    {
        if (shape == SeaShape.Ours) return x <= 1f ? Mathf.Pow(x, 2.2f) : Mathf.Exp(-(x - 1f) * (x - 1f) / width);
        float w = 1f / Mathf.Sqrt(x);
        float sigma = w <= 1f ? 0.07f : 0.09f;
        float r = Mathf.Exp(-(w - 1f) * (w - 1f) / (2f * sigma * sigma));
        return x * x * Mathf.Exp(-1.25f * x * x) * Mathf.Pow(gamma, r);
    }

    public static SeaWaves Build(SeaKnobs knobs, SeaShape shape, float gamma = Gamma)
    {
        var sea = new SeaWaves();
        sea.Bank(knobs.seed);
        var weather = knobs.Weather;
        var energy = new float[SeaWaves.BankSize];
        Energies(sea, weather, knobs, energy, shape, gamma);
        sea.Set(energy, weather);
        StormSea.Sharpen(sea, knobs);
        return sea;
    }

    public static void Energies(SeaWaves sea, SeaWeather weather, SeaKnobs knobs, float[] energy, SeaShape shape, float gamma = Gamma)
    {
        float hs = SeaWeather.Table(StormSea.SeaHs, weather.SeaStrength) * knobs.hsScale;
        float lp = SeaWeather.Table(StormSea.SeaLength, weather.SeaStrength) * knobs.lengthScale;
        float windAngle = Mathf.Atan2(weather.windToward.y, weather.windToward.x) * Mathf.Rad2Deg;
        float narrow = SeaWaves.WaysNarrowing(weather.SeaStrength) * knobs.spread, sets = Mathf.Clamp01(SeaWaves.SetsShare(weather.SeaStrength) * knobs.sets);
        var wide = new float[SeaWaves.Bands];
        var thin = new float[SeaWaves.Bands];
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            var w = sea.BankWave(i);
            float off = Mathf.Abs(Mathf.DeltaAngle(windAngle, Mathf.Atan2(w.dir.y, w.dir.x) * Mathf.Rad2Deg));
            if (off >= 90f) continue;
            float c = Mathf.Cos(off * Mathf.Deg2Rad), n = Mathf.Lerp(2f, 6f, Mathf.Clamp01(2f * Mathf.PI / w.k / lp));
            wide[SeaWaves.Band(i)] += Mathf.Pow(c, n);
            thin[SeaWaves.Band(i)] += Mathf.Pow(c, n * narrow);
        }
        for (int i = 0; i < SeaWaves.BankSize; i++)
        {
            if (sets <= 0f && i >= SeaWaves.OpenWaves)
            {
                energy[i] = 0f;
                continue;
            }
            var w = sea.BankWave(i);
            float length = 2f * Mathf.PI / w.k;
            float angle = Mathf.Atan2(w.dir.y, w.dir.x) * Mathf.Rad2Deg;
            float x = length / lp;
            float s = Shape(shape, x, knobs.width, gamma);
            float off = Mathf.Abs(Mathf.DeltaAngle(windAngle, angle));
            float e = off < 90f ? s * Mathf.Pow(Mathf.Cos(off * Mathf.Deg2Rad), Mathf.Lerp(2f, 6f, Mathf.Clamp01(x)) * narrow) : 0f;
            if (narrow != 1f && thin[SeaWaves.Band(i)] > 0f) e *= wide[SeaWaves.Band(i)] / thin[SeaWaves.Band(i)];
            energy[i] = e;
        }
        if (sets > 0f) sea.GatherSets(energy, lp, sets);
        float sum = 0f;
        for (int i = 0; i < SeaWaves.BankSize; i++) sum += energy[i];
        float scale = sum > 1e-9f ? hs * hs / (8f * sum) : 0f;
        for (int i = 0; i < SeaWaves.BankSize; i++) energy[i] *= scale;
    }
}
