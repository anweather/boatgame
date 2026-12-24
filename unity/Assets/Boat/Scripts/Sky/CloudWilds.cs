using System;
using UnityEngine;

// How high the weather map lets anything but a fair heap stand over each square of it (#1647, the fluffy heaps): the towers, storms, their ice and rain sheets that the clouds' sums can pull there (HeapsDensity.hlsl: each read of the map as far off as the noise and the wind can carry it, and as wide as that read is), whether a low deck may lie there, and how damp the air may be. ClearAir.hlsl strides over what stands clear of all three, where before one storm within 11 km had every step ask for the whole cloud. Four numbers a square: one more than the height as a share of the clouds' layer (0: not known, look), the deck's own height, the damp, and whether a storm's ice may lie in its band high up. Held to the shader's numbers by core/Tests.Sky/CloudWildsTests.cs.
public sealed class CloudWilds
{
    public const int Cells = 64;
    public const float DeckTop = 0.27f;

    public const float WarpLeast = -0.46f, WarpMost = 0.15f;
    public const float FairOvercast = 0.345f, StormLeast = 0.03f, Rounded = 0.004f;

    const int Texels = WeatherMapBake.Texels, Half = Texels / 2, Quarter = Texels / 4;

    readonly float[] damp = new float[Texels * Texels], over = new float[Texels * Texels], storm = new float[Texels * Texels], rain = new float[Texels * Texels];
    readonly float[] towers = new float[Half * Half], wideTowers = new float[Quarter * Quarter], wideStorm = new float[Quarter * Quarter], across = new float[Cells * Texels];
    readonly float[] dampest = new float[Cells * Cells], thickest = new float[Cells * Cells], stormiest = new float[Cells * Cells], wettest = new float[Cells * Cells], tallest = new float[Cells * Cells];
    readonly float[] stormyWide = new float[Cells * Cells], icedTowers = new float[Cells * Cells], icedStorm = new float[Cells * Cells];

    public void Fill(uint[] weather, uint[] sheets, float mapSize, float[] into, bool andWhatIsThere = false)
    {
        Array.Clear(towers, 0, towers.Length);
        Array.Clear(wideTowers, 0, wideTowers.Length);
        Array.Clear(wideStorm, 0, wideStorm.Length);
        for (int j = 0; j < Texels; j++)
            for (int i = 0; i < Texels; i++)
            {
                int k = j * Texels + i, half = j / 2 * Half + i / 2, quarter = j / 4 * Quarter + i / 4;
                uint w = weather[k];
                float tower = ((w >> 8) & 255u) / 255f, dark = ((w >> 16) & 255u) / 255f;
                damp[k] = (w & 255u) / 255f;
                over[k] = (w >> 24) / 255f;
                storm[k] = dark;
                rain[k] = ((sheets[k] >> 16) & 255u) / 255f;
                towers[half] += tower / 4f;
                wideTowers[quarter] += tower / 16f;
                wideStorm[quarter] += dark / 16f;
            }
        float texel = mapSize / Texels;
        Reached(damp, Texels, mapSize, 9000f * WarpLeast, 9000f * WarpMost, 2f * texel, dampest);
        Reached(over, Texels, mapSize, 9000f * WarpLeast, 9000f * WarpMost, 2f * texel, thickest);
        Reached(storm, Texels, mapSize, 9000f * WarpLeast, 9000f * WarpMost, 2f * texel, stormiest);
        Reached(rain, Texels, mapSize, 7000f * WarpLeast - 1500f, 7000f * WarpMost + 1500f, texel, wettest);
        Reached(towers, Half, mapSize, 900f * WarpLeast - 850f, 900f * WarpMost + 850f, 2f * texel, tallest);
        Reached(wideStorm, Quarter, mapSize, 0f, 0f, 4f * texel, stormyWide);
        Reached(wideStorm, Quarter, mapSize, 900f * WarpLeast - 2500f, 900f * WarpMost + 2500f, 4f * texel, icedStorm);
        Reached(wideTowers, Quarter, mapSize, 900f * WarpLeast - 2500f, 900f * WarpMost + 2500f, 4f * texel, icedTowers);
        for (int k = 0; k < Cells * Cells; k++)
        {
            float top = Top(tallest[k], Mathf.Max(stormiest[k], stormyWide[k]), wettest[k]), ice = Iced(icedTowers[k], icedStorm[k]) ? 1f : 0f;
            float deck = thickest[k] > FairOvercast || wettest[k] > 0f ? DeckTop : 0f, air = Mathf.Min(1f, Mathf.Max(dampest[k] * WeatherMapBake.CloudCoverage, thickest[k] * 1.4f));
            if (andWhatIsThere) (top, deck, air, ice) = (Mathf.Max(into[4 * k] - 1f, top), Mathf.Max(into[4 * k + 1], deck), Mathf.Max(into[4 * k + 2], air), Mathf.Max(into[4 * k + 3], ice));
            (into[4 * k], into[4 * k + 1], into[4 * k + 2], into[4 * k + 3]) = (1f + top, deck, air, ice);
        }
    }

    public static float Top(float tower, float storm, float rain)
    {
        float tall = tower > 0f ? Mathf.Min(1f, (tower + Rounded) * WeatherMapBake.TowersBroad) : 0f, top = 0.6f * Rise(tall / 0.8f);
        if (storm > StormLeast - Rounded) top = Mathf.Max(top, Mathf.Max(0.1f, Mathf.Lerp(0.08f, Mathf.Lerp(0.62f, 0.92f, (storm + Rounded - 0.45f) / 0.5f), Rise(tall / 0.3f))));
        if (rain > 0f) top = Mathf.Max(top, 0.2f + 0.3f * Rise(rain / 0.6f));
        return top;
    }

    public static bool Iced(float tower, float storm) => Rise((tower + Rounded - 0.02f) / 0.2f) * Rise((storm + Rounded - 0.05f) / 0.25f) >= 0.05f;

    void Reached(float[] from, int n, float mapSize, float least, float most, float wide, float[] into)
    {
        float each = mapSize / n, square = mapSize / Cells, mean = 0f;
        foreach (float v in from) mean += v;
        mean /= from.Length;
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
