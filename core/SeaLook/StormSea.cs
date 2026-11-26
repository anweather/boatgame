using UnityEngine;

// The game's wind sea (SeaWaves.WindSea and Set) with the look's knobs on it: how much narrower the spread of ways than the game's, how peaked the
// spectrum, how high and long, how sharp the crests, how much of the storm's sea is gathered into sets. At the default knobs it is the game's sea to the bit (SeaLookTests).
public struct SeaKnobs
{
    public int seed;
    public float wind, swellHeight, swellLength, swellTurn;
    public float spread, width, hsScale, lengthScale, qScale, qMax, sets;

    public static SeaKnobs Default => new SeaKnobs
    {
        seed = 1,
        wind = 5.05f,
        swellHeight = 1.2f,
        swellLength = 100f,
        swellTurn = 30f,
        spread = 1f,
        width = 0.09f,
        hsScale = 1f,
        lengthScale = 1f,
        qScale = 1f,
        qMax = 4f,
        sets = 1f,
    };

    public bool IsGame => spread == 1f && width == 0.09f && hsScale == 1f && lengthScale == 1f && qScale == 1f && qMax == 4f && sets == 1f;

    public SeaWeather Weather
    {
        get
        {
            float r = swellTurn * Mathf.Deg2Rad;
            return new SeaWeather
            {
                windStrength = wind,
                windToward = new Vector2(1f, 0f),
                swellHeight = swellHeight,
                swellLength = swellLength,
                swellToward = new Vector2(Mathf.Cos(r), Mathf.Sin(r)),
            };
        }
    }

    public string Line =>
        $"wind {wind:0.##}  swell {swellHeight:0.##} m x {swellLength:0} m  spread x{spread:0.##}  width {width:0.###}  hs x{hsScale:0.##}  length x{lengthScale:0.##}  q x{qScale:0.##} (most {qMax:0.##})  sets x{sets:0.##}  seed {seed}";
}

public static class StormSea
{
    public static readonly float[] SeaHs = { 0.08f, 0.35f, 0.9f, 1.9f, 3.6f, 7.5f, 13f }, SeaLength = { 6f, 13f, 26f, 48f, 80f, 140f, 220f },
        SeaChop = { 0.25f, 0.4f, 0.55f, 0.68f, 0.78f, 0.84f, 0.88f };

    public static SeaWaves Build(SeaKnobs knobs)
    {
        var sea = new SeaWaves();
        sea.Bank(knobs.seed);
        var weather = knobs.Weather;
        var energy = new float[SeaWaves.BankSize];
        Energies(sea, weather, knobs, energy);
        sea.Set(energy, weather);
        Sharpen(sea, knobs);
        return sea;
    }

    public static void Energies(SeaWaves sea, SeaWeather weather, SeaKnobs knobs, float[] energy)
    {
        float hs = SeaWeather.Table(SeaHs, weather.SeaStrength) * knobs.hsScale;
        float lp = SeaWeather.Table(SeaLength, weather.SeaStrength) * knobs.lengthScale;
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
            float shape = x <= 1f ? Mathf.Pow(x, 2.2f) : Mathf.Exp(-(x - 1f) * (x - 1f) / knobs.width);
            float off = Mathf.Abs(Mathf.DeltaAngle(windAngle, angle));
            float e = off < 90f ? shape * Mathf.Pow(Mathf.Cos(off * Mathf.Deg2Rad), Mathf.Lerp(2f, 6f, Mathf.Clamp01(x)) * narrow) : 0f;
            if (narrow != 1f && thin[SeaWaves.Band(i)] > 0f) e *= wide[SeaWaves.Band(i)] / thin[SeaWaves.Band(i)];
            energy[i] = e;
        }
        if (sets > 0f) sea.GatherSets(energy, lp, sets);
        float sum = 0f;
        for (int i = 0; i < SeaWaves.BankSize; i++) sum += energy[i];
        float scale = sum > 1e-9f ? hs * hs / (8f * sum) : 0f;
        for (int i = 0; i < SeaWaves.BankSize; i++) energy[i] *= scale;
    }

    public static void Sharpen(SeaWaves sea, SeaKnobs knobs)
    {
        float steep = 0f;
        for (int i = 0; i < sea.drawn; i++)
        {
            float ak = sea.waves[i].a * sea.waves[i].k;
            steep += ak * ak;
        }
        float usual = Mathf.Sqrt(steep * 0.5f);
        float q = usual > 1e-6f ? Mathf.Min(knobs.qScale * SeaWaves.CrestSharpness(knobs.Weather.SeaStrength) * Chop(sea.SignificantHeight) / (3f * usual), knobs.qMax) : 0f;
        for (int i = 0; i < sea.drawn; i++) sea.waves[i].q = q;
    }

    public static float Chop(float hs)
    {
        if (hs <= SeaHs[0]) return SeaChop[0];
        for (int i = 1; i < SeaHs.Length; i++)
            if (hs <= SeaHs[i]) return Mathf.Lerp(SeaChop[i - 1], SeaChop[i], (hs - SeaHs[i - 1]) / (SeaHs[i] - SeaHs[i - 1]));
        return SeaChop[SeaHs.Length - 1];
    }

    public static float PeakLength(SeaKnobs knobs) => SeaWeather.Table(SeaLength, knobs.Weather.SeaStrength) * knobs.lengthScale;
}
