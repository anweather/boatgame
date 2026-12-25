using System;
using UnityEngine;

// How high the weather map lets anything but a fair heap stand over each square of it (#1647, the fluffy heaps): the towers, storms, their ice and rain sheets that the clouds' sums can pull there (HeapsDensity.hlsl: each read of the map as far off as the noise and the wind can carry it, and as wide as that read is), whether a low deck may lie there, and how damp the air may be. ClearAir.hlsl strides over what stands clear of all three, where before one storm within 11 km had every step ask for the whole cloud. Four numbers a square: one more than the height as a share of the clouds' layer (0: not known, look), the deck's own height, the damp, and whether a storm's ice may lie in its band high up. While one map gives way to the next, what both reach is taken together (And), for a storm of one and a tower of the other stand higher than either. Held to the shader's numbers by core/Tests.Sky/CloudWildsTests.cs.
public sealed class CloudWilds
{
    public const int Cells = 64;
    public const float DeckTop = 0.27f;

    public const float WarpLeast = -0.46f, WarpMost = 0.15f;
    public const float FairOvercast = 0.345f, StormLeast = 0.03f, Rounded = 0.004f;

    const int Texels = WeatherMapBake.Texels, Half = Texels / 2, Quarter = Texels / 4;

    readonly float[] damp = new float[Half * Half], over = new float[Half * Half], storm = new float[Half * Half], rain = new float[Half * Half];
    readonly float[] towers = new float[Half * Half], wideTowers = new float[Quarter * Quarter], wideStorm = new float[Quarter * Quarter], across = new float[Cells * Half];
    readonly float[][] reached = Array.ConvertAll(new int[8], _ => new float[Cells * Cells]);

    float[] Dampest => reached[0];
    float[] Thickest => reached[1];
    float[] Stormiest => reached[2];
    float[] Wettest => reached[3];
    float[] Tallest => reached[4];
    float[] StormyWide => reached[5];
    float[] IcedStorm => reached[6];
    float[] IcedTowers => reached[7];

    public void Fill(uint[] weather, uint[] sheets, float mapSize)
    {
        var mean = Squares(weather, sheets);
        float texel = mapSize / Texels, warped = 9000f, least = WarpLeast, most = WarpMost;
        Reached(damp, Half, mapSize, warped * least, warped * most, 2.5f * texel, mean.damp, Dampest);
        Reached(over, Half, mapSize, warped * least, warped * most, 2.5f * texel, mean.over, Thickest);
        Reached(storm, Half, mapSize, warped * least, warped * most, 2.5f * texel, mean.storm, Stormiest);
        Reached(rain, Half, mapSize, 7000f * least - 1500f, 7000f * most + 1500f, 1.5f * texel, mean.rain, Wettest);
        Reached(towers, Half, mapSize, 900f * least - 850f, 900f * most + 850f, 2f * texel, mean.tower, Tallest);
        Reached(wideStorm, Quarter, mapSize, 0f, 0f, 4f * texel, mean.storm, StormyWide);
        Reached(wideStorm, Quarter, mapSize, 900f * least - 2500f, 900f * most + 2500f, 4f * texel, mean.storm, IcedStorm);
        Reached(wideTowers, Quarter, mapSize, 900f * least - 2500f, 900f * most + 2500f, 4f * texel, mean.tower, IcedTowers);
    }

    public void And(CloudWilds other)
    {
        for (int n = 0; n < reached.Length; n++)
        {
            float[] into = reached[n], from = other.reached[n];
            for (int k = 0; k < into.Length; k++) if (from[k] > into[k]) into[k] = from[k];
        }
    }

    public void Same(CloudWilds other)
    {
        for (int n = 0; n < reached.Length; n++) Array.Copy(other.reached[n], reached[n], reached[n].Length);
    }

    public void Into(float[] into)
    {
        for (int k = 0; k < Cells * Cells; k++)
        {
            float top = Top(Tallest[k], Mathf.Max(Stormiest[k], StormyWide[k]), Wettest[k]), ice = Iced(IcedTowers[k], IcedStorm[k]) ? 1f : 0f;
            float deck = Thickest[k] > FairOvercast || Wettest[k] > 0f ? DeckTop : 0f, air = Mathf.Min(1f, Mathf.Max(Dampest[k] * WeatherMapBake.CloudCoverage, Thickest[k] * 1.4f));
            (into[4 * k], into[4 * k + 1], into[4 * k + 2], into[4 * k + 3]) = (1f + top, deck, air, ice);
        }
    }

    (float damp, float tower, float storm, float over, float rain) Squares(uint[] weather, uint[] sheets)
    {
        Array.Clear(wideTowers, 0, wideTowers.Length);
        Array.Clear(wideStorm, 0, wideStorm.Length);
        const float each = 1f / 255f, all = each / (Texels * Texels);
        uint damps = 0, tall = 0, dark = 0, thick = 0, wet = 0;
        for (int j = 0; j < Half; j++)
            for (int i = 0; i < Half; i++)
            {
                int at = 2 * (j * Texels + i), k = j * Half + i, quarter = j / 2 * Quarter + i / 2;
                uint a = weather[at], b = weather[at + 1], c = weather[at + Texels], d = weather[at + Texels + 1];
                uint lowAll = (a & Pair) + (b & Pair) + (c & Pair) + (d & Pair), highAll = ((a >> 8) & Pair) + ((b >> 8) & Pair) + ((c >> 8) & Pair) + ((d >> 8) & Pair);
                uint tower = highAll & 0xFFFFu, storms = lowAll >> 16, wetAll = Byte2(sheets[at]) + Byte2(sheets[at + 1]) + Byte2(sheets[at + Texels]) + Byte2(sheets[at + Texels + 1]);
                damps += lowAll & 0xFFFFu;
                tall += tower;
                dark += storms;
                thick += highAll >> 16;
                wet += wetAll;
                damp[k] = Math.Max(Math.Max(a & 255u, b & 255u), Math.Max(c & 255u, d & 255u)) * each;
                over[k] = Math.Max(Math.Max(a >> 24, b >> 24), Math.Max(c >> 24, d >> 24)) * each;
                storm[k] = storms == 0 ? 0f : Math.Max(Math.Max(Byte2(a), Byte2(b)), Math.Max(Byte2(c), Byte2(d))) * each;
                rain[k] = wetAll == 0 ? 0f : Math.Max(Math.Max(Byte2(sheets[at]), Byte2(sheets[at + 1])), Math.Max(Byte2(sheets[at + Texels]), Byte2(sheets[at + Texels + 1]))) * each;
                towers[k] = tower * each / 4f;
                wideTowers[quarter] += tower * each / 16f;
                wideStorm[quarter] += storms * each / 16f;
            }
        return (damps * all, tall * all, dark * all, thick * all, wet * all);
    }

    const uint Pair = 0x00FF00FFu;

    static uint Byte2(uint w) => (w >> 16) & 255u;

    public static float Top(float tower, float storm, float rain)
    {
        float tall = tower > 0f ? Mathf.Min(1f, (tower + Rounded) * WeatherMapBake.TowersBroad) : 0f, top = 0.6f * Rise(tall / 0.8f);
        if (storm > StormLeast - Rounded) top = Mathf.Max(top, Mathf.Max(0.1f, Mathf.Lerp(0.08f, Mathf.Lerp(0.62f, 0.92f, (storm + Rounded - 0.45f) / 0.5f), Rise(tall / 0.3f))));
        if (rain > 0f) top = Mathf.Max(top, 0.2f + 0.3f * Rise(rain / 0.6f));
        return top;
    }

    public static bool Iced(float tower, float storm) => Rise((tower + Rounded - 0.02f) / 0.2f) * Rise((storm + Rounded - 0.05f) / 0.25f) >= 0.05f;

    void Reached(float[] from, int n, float mapSize, float least, float most, float wide, float mean, float[] into)
    {
        if (mean <= 0f)
        {
            Array.Clear(into, 0, into.Length);
            return;
        }
        float each = mapSize / n, square = mapSize / Cells;
        for (int c = 0; c < Cells; c++)
        {
            var (first, last) = Span(c, n, square, each, least - wide, most + wide);
            for (int j = 0; j < n; j++) across[j * Cells + c] = MostOf(from, j * n, 1, first, last, n, mean);
        }
        for (int c = 0; c < Cells; c++)
        {
            var (first, last) = Span(c, n, square, each, least - wide, most + wide);
            for (int i = 0; i < Cells; i++) into[c * Cells + i] = MostOf(across, i, Cells, first, last, n, mean);
        }
    }

    static float MostOf(float[] from, int at, int stride, int first, int last, int n, float mean)
    {
        float s = first < 0 || last >= n ? mean : 0f;
        for (int i = Math.Max(first, 0); i <= Math.Min(last, n - 1); i++)
            if (from[at + i * stride] > s) s = from[at + i * stride];
        return s;
    }

    static (int first, int last) Span(int square, int n, float wide, float each, float least, float most) =>
        (Mathf.CeilToInt((square * wide + least) / each - 0.5f - 0.001f), Mathf.FloorToInt(((square + 1) * wide + most) / each - 0.5f + 0.001f));

    static float Rise(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }
}
