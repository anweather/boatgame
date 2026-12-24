// A bake of the weather map round the view (B488): the regional weather and its sheets, a texel each of WeatherCells.At on the bake's own copy of the weather's systems, the storms the sea reads, the same map as the sky draws it (a shower with a dark base and its rain under it, in place of a front's wide sheet), and the tops, storms and rain of each of the clouds' ceiling cells, so it can be worked out on a worker and come out the same as on the frame's thread.
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class WeatherMapBake
{
    public const int Texels = 128, CeilingCells = 32, CeilingReach = 3, TexelsACeiling = Texels / CeilingCells;
    public const float TowersBroad = 1.6f;

    public readonly uint[] weather = new uint[Texels * Texels], drawn = new uint[Texels * Texels], sheets = new uint[Texels * Texels];
    public readonly byte[] storms = new byte[Texels * Texels];
    public readonly byte[] tops = new byte[CeilingCells * CeilingCells], storm = new byte[CeilingCells * CeilingCells], rain = new byte[CeilingCells * CeilingCells];
    public readonly WeatherCells.Systems systems = new();
    int seed;
    float x0, z0, texel;
    Vector2 drift;
    Task working;

    public bool Busy => working != null && !working.IsCompleted;

    public void Begin(int seed, float x0, float z0, float texel, Vector2 drift, WeatherCells.Systems from)
    {
        this.seed = seed;
        this.x0 = x0;
        this.z0 = z0;
        this.texel = texel;
        this.drift = drift;
        systems.CopyFrom(from);
    }

    public void BakeAway() => working = Task.Run(Bake);

    public void Finish()
    {
        var done = working;
        working = null;
        done?.Wait();
    }

    public void Bake()
    {
        Rows(0, Texels, null, null);
        Gathered();
    }

    public void Rows(int from, int to, WeatherCells.Local? forced, Func<WeatherCells.Local, Vector2, int, WeatherCells.Local> forcedAt)
    {
        for (int j = from; j < to; j++)
            for (int i = 0; i < Texels; i++)
            {
                var xz = new Vector2(x0 + (i + 0.5f) * texel, z0 + (j + 0.5f) * texel);
                var l = (forced is { } f ? forcedAt(f, xz, seed) : WeatherCells.At(seed, xz, drift, systems)).Seen;
                weather[j * Texels + i] = Weather(l);
                drawn[j * Texels + i] = Drawn(l);
                sheets[j * Texels + i] = Sheets(l);
            }
    }

    public void Gathered()
    {
        for (int i = 0; i < storms.Length; i++) storms[i] = (byte)((weather[i] >> 16) & 255u);
        Array.Clear(tops, 0, tops.Length);
        Array.Clear(storm, 0, storm.Length);
        Array.Clear(rain, 0, rain.Length);
        Gather(drawn, sheets, tops, storm, rain);
    }

    public static uint Weather(WeatherCells.Local seen) => Packed(B(seen.humidity), B(seen.tops), B(seen.Dark), B(seen.overcast));

    public static uint Drawn(WeatherCells.Local seen) => Packed(B(seen.humidity), B(seen.tops), B(Mathf.Max(seen.Dark, Showers.Darkness * seen.shower)), B(seen.overcast));

    public static uint Sheets(WeatherCells.Local seen) => Packed(B(seen.high), B(seen.mid), B(seen.rainSheet - Showers.Heavy * seen.shower), B(seen.stratus));

    public static byte B(float v) => (byte)(Mathf.Clamp01(v) * 255f);

    static uint Packed(byte r, byte g, byte b, byte a) => r | (uint)g << 8 | (uint)b << 16 | (uint)a << 24;

    public static void Gather(uint[] weather, uint[] sheets, byte[] tops, byte[] storm, byte[] rain)
    {
        for (int j = 0; j < Texels; j++)
        {
            int row = j / TexelsACeiling * CeilingCells;
            for (int i = 0; i < Texels; i++)
            {
                int k = j * Texels + i, c = row + i / TexelsACeiling;
                uint w = weather[k];
                tops[c] = Most(tops[c], (w >> 8) & 255u);
                storm[c] = Most(storm[c], (w >> 16) & 255u);
                rain[c] = Most(rain[c], (sheets[k] >> 16) & 255u);
            }
        }
    }

    static byte Most(byte a, uint b) => b > a ? (byte)b : a;

    public const byte PlainTopsMost = 3, PlainOvercastMost = 88;

    public static void GatherOvercast(uint[] weather, byte[] overcast)
    {
        for (int j = 0; j < Texels; j++)
            for (int i = 0; i < Texels; i++)
            {
                int c = j / TexelsACeiling * CeilingCells + i / TexelsACeiling;
                overcast[c] = Most(overcast[c], weather[j * Texels + i] >> 24);
            }
    }

    public static void Plain(byte[] tops, byte[] storm, byte[] rain, byte[] overcast, float[] here, float[] across, float[] into)
    {
        const int n = CeilingCells;
        for (int k = 0; k < n * n; k++) here[k] = tops[k] <= PlainTopsMost && storm[k] == 0 && rain[k] == 0 && overcast[k] <= PlainOvercastMost ? 1f : 0f;
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 1f;
                for (int i = Math.Max(0, ci - CeilingReach); i <= Math.Min(n - 1, ci + CeilingReach); i++) s = Mathf.Min(s, here[cj * n + i]);
                across[cj * n + ci] = s;
            }
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 1f;
                for (int j = Math.Max(0, cj - CeilingReach); j <= Math.Min(n - 1, cj + CeilingReach); j++) s = Mathf.Min(s, across[j * n + ci]);
                into[cj * n + ci] = s;
            }
    }

    public static void Ceilings(byte[] tops, byte[] storm, byte[] rain, float cloudBase, float cloudTop, float[] share, float[] across, float[] into, float least = 0.16f)
    {
        const int n = CeilingCells;
        for (int k = 0; k < n * n; k++)
        {
            float s = Mathf.Max(least, Mathf.Max(0.6f * Rise(Mathf.Min(1f, tops[k] / 255f * TowersBroad) / 0.8f), 0.85f * Rise((storm[k] / 255f - 0.03f) / 0.75f)));
            if (rain[k] > 0) s = Mathf.Max(s, 0.5f);
            if (storm[k] / 255f > 0.02f) s = 1f;
            share[k] = s;
        }
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                for (int i = Math.Max(0, ci - CeilingReach); i <= Math.Min(n - 1, ci + CeilingReach); i++) s = Mathf.Max(s, share[cj * n + i]);
                across[cj * n + ci] = s;
            }
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                for (int j = Math.Max(0, cj - CeilingReach); j <= Math.Min(n - 1, cj + CeilingReach); j++) s = Mathf.Max(s, across[j * n + ci]);
                into[cj * n + ci] = cloudBase + s * (cloudTop - cloudBase) + 100f;
            }
    }

    public const float CloudCoverage = 0.9f, DampAnywhere = 2f;
    const int DampReach = 9;

    public static void Damp(uint[] weather, uint[] sheets, bool plain, float[] into)
    {
        const int n = CeilingCells, w = Texels;
        var across = new float[n * w];
        var wild = new bool[n * w];
        float dampMean = 0f, overcastMean = 0f;
        bool wildAnywhere = false;
        for (int k = 0; k < w * w; k++)
        {
            dampMean += (weather[k] & 255u) / 255f;
            overcastMean += (weather[k] >> 24) / 255f;
            wildAnywhere |= Wild(weather[k], sheets[k]);
        }
        float mean = Mathf.Max(dampMean / (w * w) * CloudCoverage, overcastMean / (w * w) * 1.4f) + 0.01f;
        for (int j = 0; j < w; j++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                bool any = false;
                for (int i = Math.Max(0, ci * TexelsACeiling - StormsReach); i < Math.Min(w, (ci + 1) * TexelsACeiling + StormsReach); i++)
                {
                    int k = j * w + i;
                    any |= Wild(weather[k], sheets[k]);
                    if (i >= ci * TexelsACeiling - DampReach && i < (ci + 1) * TexelsACeiling + DampReach) s = Mathf.Max(s, Dampness(weather[k]));
                }
                across[j * n + ci] = s;
                wild[j * n + ci] = any;
            }
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                bool any = false;
                for (int j = Math.Max(0, cj * TexelsACeiling - StormsReach); j < Math.Min(w, (cj + 1) * TexelsACeiling + StormsReach); j++)
                {
                    any |= wild[j * n + ci];
                    if (j >= cj * TexelsACeiling - DampReach && j < (cj + 1) * TexelsACeiling + DampReach) s = Mathf.Max(s, across[j * n + ci]);
                }
                bool atEdge = ci < CeilingReach || cj < CeilingReach || ci >= n - CeilingReach || cj >= n - CeilingReach;
                if (atEdge) (s, any) = (Mathf.Max(s, mean), any || wildAnywhere);
                into[cj * n + ci] = plain && any ? DampAnywhere : Mathf.Min(s, 1f);
            }
    }

    const int StormsReach = CeilingReach * TexelsACeiling;

    static bool Wild(uint weather, uint sheets) => (weather & 0x00FFFF00u) != 0u || (sheets & 0x00FF0000u) != 0u;

    static float Dampness(uint weather) => Mathf.Max((weather & 255u) / 255f * CloudCoverage, (weather >> 24) / 255f * 1.4f);

    public static float Shown(float[] ceilings, float[] plain, float[] damp, float cloudBase, float cloudTop, float midLayerTop, float[] shown)
    {
        float highest = 0f;
        for (int k = 0; k < CeilingCells * CeilingCells; k++)
        {
            float low = ceilings[k], roof = Mathf.Max(low, midLayerTop + 100f);
            (shown[4 * k], shown[4 * k + 1], shown[4 * k + 2], shown[4 * k + 3]) = (roof, plain[k], low, damp[k]);
            highest = Mathf.Max(highest, roof);
        }
        return highest;
    }

    static float Rise(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }
}
