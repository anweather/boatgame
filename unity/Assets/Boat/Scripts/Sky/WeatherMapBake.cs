// A bake of the weather map round the view (B488): the regional weather and its sheets, a texel each of WeatherCells.At on the bake's own copy of the weather's systems, the storms the sea reads, the same map as the sky draws it (a shower with a dark base and its rain under it, in place of a front's wide sheet), and the tops, storms, rain, overcast and damp of each of the clouds' ceiling cells, so it can be worked out on a worker and come out the same as on the frame's thread.
using System;
using System.Threading.Tasks;
using UnityEngine;

public sealed class WeatherMapBake
{
    public const int Texels = 128, CeilingCells = 32, CeilingReach = 3, TexelsACeiling = Texels / CeilingCells, TexelsAStep = 8;
    public const float TowersBroad = 1.6f;

    public readonly uint[] weather = new uint[Texels * Texels], drawn = new uint[Texels * Texels], sheets = new uint[Texels * Texels];
    public readonly byte[] storms = new byte[Texels * Texels];
    public readonly byte[] tops = new byte[CeilingCells * CeilingCells], storm = new byte[CeilingCells * CeilingCells], rain = new byte[CeilingCells * CeilingCells], overcast = new byte[CeilingCells * CeilingCells];
    public readonly float[] damp = new float[CeilingCells * CeilingCells], wilds = new float[CloudWilds.Cells * CloudWilds.Cells * 4];
    public readonly CloudWilds wild = new();
    public readonly WeatherCells.Systems systems = new();
    int seed;
    float x0, z0, texel;
    Vector2 drift;
    bool plain;
    WeatherCells.Local? forced;
    Func<WeatherCells.Local, Vector2, int, WeatherCells.Local> forcedAt;
    Task working;

    public static float Corner(float eye, float texel) => Mathf.Round((eye / texel - Texels / 2) / TexelsAStep) * TexelsAStep * texel;

    public bool Busy => working != null && !working.IsCompleted;

    public void Begin(int seed, float x0, float z0, float texel, Vector2 drift, WeatherCells.Systems from, bool plain = false, WeatherCells.Local? forced = null, Func<WeatherCells.Local, Vector2, int, WeatherCells.Local> forcedAt = null)
    {
        this.seed = seed;
        this.x0 = x0;
        this.z0 = z0;
        this.texel = texel;
        this.drift = drift;
        this.plain = plain;
        this.forced = forced;
        this.forcedAt = forcedAt;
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
        Rows(0, Texels);
        Gathered();
    }

    public void Rows(int from, int to)
    {
        for (int j = from; j < to; j++) Row(j);
    }

    public void RowsAtOnce(int from, int to) => Parallel.For(from, to, Row);

    void Row(int j)
    {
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
        Array.Clear(overcast, 0, overcast.Length);
        GatherOvercast(drawn, overcast);
        Damp(drawn, sheets, plain, damp);
        if (plain) return;
        wild.Fill(drawn, sheets, texel * Texels);
        wild.Into(wilds);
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
    const int DampReach = 9, DampBlocks = DampReach / TexelsACeiling, WildBlocks = StormsReach / TexelsACeiling;
    static readonly float[] Shares = SharesOf();

    static float[] SharesOf()
    {
        var shares = new float[256];
        for (int i = 0; i < shares.Length; i++) shares[i] = i / 255f;
        return shares;
    }

    public static void Damp(uint[] weather, uint[] sheets, bool plain, float[] into)
    {
        const int n = CeilingCells, w = Texels, per = TexelsACeiling;
        Span<byte> damp = stackalloc byte[w], over = stackalloc byte[w], dampBlock = stackalloc byte[n], overBlock = stackalloc byte[n];
        Span<bool> wildBlock = stackalloc bool[n];
        Span<byte> dampRow = stackalloc byte[w * n], overRow = stackalloc byte[w * n];
        Span<bool> wildRows = stackalloc bool[n * n];
        wildRows.Clear();
        float dampMean = 0f, overcastMean = 0f;
        bool wildAnywhere = false;
        for (int j = 0; j < w; j++)
        {
            dampBlock.Clear();
            overBlock.Clear();
            wildBlock.Clear();
            for (int i = 0; i < w; i++)
            {
                uint at = weather[j * w + i];
                byte humid = (byte)at, overcast = (byte)(at >> 24);
                dampMean += Shares[humid];
                overcastMean += Shares[overcast];
                damp[i] = humid;
                over[i] = overcast;
                int block = i / per;
                if (humid > dampBlock[block]) dampBlock[block] = humid;
                if (overcast > overBlock[block]) overBlock[block] = overcast;
                if (Wild(at, sheets[j * w + i])) wildBlock[block] = wildAnywhere = true;
            }
            for (int ci = 0; ci < n; ci++)
            {
                dampRow[j * n + ci] = MostNear(damp, dampBlock, ci);
                overRow[j * n + ci] = MostNear(over, overBlock, ci);
                bool any = false;
                for (int b = Math.Max(0, ci - WildBlocks); b <= Math.Min(n - 1, ci + WildBlocks); b++) any |= wildBlock[b];
                if (any) wildRows[j / per * n + ci] = true;
            }
        }
        float mean = Mathf.Max(dampMean / (w * w) * CloudCoverage, overcastMean / (w * w) * 1.4f) + 0.01f;
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                byte dampest = 0, most = 0;
                for (int j = Math.Max(0, cj * per - DampReach); j < Math.Min(w, (cj + 1) * per + DampReach); j++)
                {
                    dampest = Math.Max(dampest, dampRow[j * n + ci]);
                    most = Math.Max(most, overRow[j * n + ci]);
                }
                bool any = false;
                for (int b = Math.Max(0, cj - WildBlocks); b <= Math.Min(n - 1, cj + WildBlocks); b++) any |= wildRows[b * n + ci];
                float s = Mathf.Max(Shares[dampest] * CloudCoverage, Shares[most] * 1.4f);
                bool atEdge = ci < CeilingReach || cj < CeilingReach || ci >= n - CeilingReach || cj >= n - CeilingReach;
                if (atEdge) (s, any) = (Mathf.Max(s, mean), any || wildAnywhere);
                into[cj * n + ci] = plain && any ? DampAnywhere : Mathf.Min(s, 1f);
            }
    }

    static byte MostNear(Span<byte> texels, Span<byte> blocks, int ci)
    {
        int before = ci * TexelsACeiling - DampReach, after = (ci + 1) * TexelsACeiling + DampReach - 1;
        byte most = Math.Max(before >= 0 ? texels[before] : (byte)0, after < Texels ? texels[after] : (byte)0);
        for (int b = Math.Max(0, ci - DampBlocks); b <= Math.Min(CeilingCells - 1, ci + DampBlocks); b++) most = Math.Max(most, blocks[b]);
        return most;
    }

    const int StormsReach = CeilingReach * TexelsACeiling;

    static bool Wild(uint weather, uint sheets) => (weather & 0x00FFFF00u) != 0u || (sheets & 0x00FF0000u) != 0u;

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
