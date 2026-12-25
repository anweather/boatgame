using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The map of how high wild weather may stand (CloudWilds): wherever a column of cloud lies and however far the noise pulls each read of the weather map, no tower, storm, rain sheet or ice is drawn higher than the map says there, no damper air is met and no low deck goes unsaid; the pull it allows for is the noise's own; and the shader still reads the map as far off as the map was made for.
public class CloudWildsTests
{
    const int N = WeatherMapBake.Texels, Cells = CloudWilds.Cells;
    const float Map = WeatherCells.MapSize;

    static WeatherMapBake Baked(int seed, double time, Vector2 at)
    {
        var toward = WeatherCells.Steering(seed) * 8f;
        var drift = new Vector2((float)(toward.x * time), (float)(toward.y * time));
        var systems = new WeatherCells.Systems();
        WeatherCells.Now(seed, time, Pace.Settings, at, systems);
        var bake = new WeatherMapBake();
        float texel = Map / N;
        bake.Begin(seed, Mathf.Floor((at.x - Map * 0.5f) / texel) * texel, Mathf.Floor((at.y - Map * 0.5f) / texel) * texel, texel, drift, systems);
        bake.Rows(0, N);
        bake.Gathered();
        return bake;
    }

    static float[][] Mips(uint[] map, int channel)
    {
        var mips = new float[4][];
        mips[0] = map.Select(w => ((w >> (8 * channel)) & 255u) / 255f).ToArray();
        for (int m = 1, n = N / 2; m < 4; m++, n /= 2)
        {
            mips[m] = new float[n * n];
            for (int k = 0; k < n * n; k++)
            {
                int x = k % n * 2, y = k / n * 2, w = n * 2;
                mips[m][k] = Mathf.Round((mips[m - 1][y * w + x] + mips[m - 1][y * w + x + 1] + mips[m - 1][(y + 1) * w + x] + mips[m - 1][(y + 1) * w + x + 1]) / 4f * 255f) / 255f;
            }
        }
        return mips;
    }

    static float Read(float[][] mips, int mip, float x, float z)
    {
        int n = N >> mip;
        float u = x / Map * n - 0.5f, v = z / Map * n - 0.5f;
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        float At(int a, int b) => mips[mip][Math.Clamp(j + b, 0, n - 1) * n + Math.Clamp(i + a, 0, n - 1)];
        return Mathf.Lerp(Mathf.Lerp(At(0, 0), At(1, 0), u - i), Mathf.Lerp(At(0, 1), At(1, 1), u - i), v - j);
    }

    static float Rounded(float[] map, float x, float z)
    {
        float u = x / Map * N - 0.5f, v = z / Map * N - 0.5f, sum = 0f;
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        for (int b = -1; b <= 2; b++)
            for (int a = -1; a <= 2; a++) sum += Spline(u - i - a) * Spline(v - j - b) * map[Math.Clamp(j + b, 0, N - 1) * N + Math.Clamp(i + a, 0, N - 1)];
        return sum;
    }

    static float Spline(float x)
    {
        x = Mathf.Abs(x);
        return x < 1f ? (4f - 6f * x * x + 3f * x * x * x) / 6f : x < 2f ? (2f - x) * (2f - x) * (2f - x) / 6f : 0f;
    }

    static float Rise(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    [Test]
    public void NothingWildStandsHigherThanTheMapSays([Values(1, 7, 504, 13)] int seed)
    {
        var bake = Baked(seed, 2400.0 + seed * 9000.0, new Vector2(seed * 1300f, seed * -700f));
        float[][] damp = Mips(bake.drawn, 0), tops = Mips(bake.drawn, 1), storm = Mips(bake.drawn, 2), over = Mips(bake.drawn, 3), rain = Mips(bake.sheets, 2);
        int wild = 0;
        for (int k = 0; k < 60000; k++)
        {
            float U(int salt) => Seeded.Sky(seed + 40, k, salt);
            float W(int salt) => Mathf.Lerp(CloudWilds.WarpLeast, CloudWilds.WarpMost, Mathf.Round(U(salt) * 4f) / 4f);
            float x = U(1) * Map, z = U(2) * Map, wx = W(3), wz = W(4), turn = U(5) * 6.2831853f;
            float bx = Mathf.Cos(turn), bz = Mathf.Sin(turn), sx = U(6) * 2f - 1f, sz = U(7) * 2f - 1f;
            int c = 4 * (Math.Min(Cells - 1, (int)(z / Map * Cells)) * Cells + Math.Min(Cells - 1, (int)(x / Map * Cells)));
            float top = bake.wilds[c] - 1f + 1e-4f;

            float air = Mathf.Max(Rounded(damp[0], x + wx * 9000f, z + wz * 9000f) * 0.9f, Rounded(over[0], x + wx * 9000f, z + wz * 9000f) * 1.4f);
            Assert.That(Mathf.Min(1f, air), Is.LessThanOrEqualTo(bake.wilds[c + 2] + 1e-4f));
            float sheet = Read(rain, 0, x + wx * 7000f + sx * 1500f, z + wz * 7000f + sz * 1500f), cast = Rounded(over[0], x + wx * 9000f, z + wz * 9000f);
            if (cast > 0.35f || sheet > 0f) Assert.That(bake.wilds[c + 1], Is.EqualTo(CloudWilds.DeckTop));

            float wideStorm = Read(storm, 2, x, z), core = Rounded(storm[0], x + wx * 9000f, z + wz * 9000f), dark = Mathf.Max(wideStorm, core);
            float tower = Mathf.Min(1f, Read(tops, 1, x + wx * 900f + bx * 850f, z + wz * 900f + bz * 850f) * 1.6f);
            float stormy = Rise(Mathf.Max(core - 0.03f, wideStorm - 0.03f) / 0.75f / 0.2f), summit = Mathf.Lerp(0.62f, 0.92f, (dark - 0.45f) / 0.5f);
            float met = Mathf.Max(0.6f * Rise(tower / 0.8f) * (1f - stormy), stormy * Mathf.Lerp(0.08f, summit, Rise(tower / 0.3f)));
            if (core > 0.03f) met = Mathf.Max(met, 0.1f * Rise((core - 0.03f) / 0.75f));
            if (sheet > 0f) met = Mathf.Max(met, 0.2f * (1f - Rise((sheet - 0.12f) / 0.63f)) + 0.3f * Rise(sheet / 0.6f));
            Assert.That(met, Is.LessThanOrEqualTo(top), $"at {x}, {z}");
            if (met > 0.1f) wild++;

            float ix = x + wx * 900f + bx * 2500f, iz = z + wz * 900f + bz * 2500f;
            if (Rise((Read(tops, 2, ix, iz) - 0.02f) / 0.2f) * Rise((Read(storm, 2, ix, iz) - 0.05f) / 0.25f) >= 0.05f) Assert.That(bake.wilds[c + 3], Is.EqualTo(1f));
        }
        Assert.That(wild, Is.GreaterThan(300), "this weather has too little in it to say anything");
    }

    [Test]
    public void TheMapLeavesMuchOfAWildSkyFree()
    {
        var bake = Baked(1, 2400.0, Vector2.zero);
        int low = 0;
        for (int k = 0; k < Cells * Cells; k++) if (bake.wilds[4 * k] - 1f < 0.5f) low++;
        Assert.That(low / (float)(Cells * Cells), Is.GreaterThan(0.4f));
    }

    [Test]
    public void TheWarpPullsNoFartherThanTheMapAllows()
    {
        const int n = 64, step = 4;
        var shape = CloudNoise.Volume(CloudNoise.ShapeSize, CloudNoise.Shape);
        foreach (float slice in new[] { 0.21f, 0.71f })
        {
            var flat = new float[n * n];
            for (int k = 0; k < n * n; k++) flat[k] = CloudNeeds.Noise(shape, (k % n + 0.5f) / n * 24000f, (k / n + 0.5f) / n * 24000f, 24000f, slice);
            float least = 1f, most = -1f;
            for (int k = 0; k < n * n; k++)
            {
                float sum = 0f, all = 0f;
                for (int j = -4; j <= 4; j++)
                    for (int i = -4; i <= 4; i++)
                    {
                        float w = Mathf.Exp(-(i * i + j * j) / 6f);
                        sum += w * flat[((k / n + j * step) % n + n) % n * n + ((k % n + i * step) % n + n) % n];
                        all += w;
                    }
                least = Mathf.Min(least, sum / all - 0.5f);
                most = Mathf.Max(most, sum / all - 0.5f);
            }
            Assert.That(least, Is.GreaterThan(CloudWilds.WarpLeast));
            Assert.That(most, Is.LessThan(CloudWilds.WarpMost));
        }
    }

    [Test]
    public void WhileOneMapGivesWayToTheNextTheBoundsOfBothHold([Values(0.25f, 0.5f, 0.75f)] float share)
    {
        var one = Baked(1, 2400.0, Vector2.zero);
        var two = Baked(7, 65400.0, Vector2.zero);
        uint[] weather = new uint[N * N], sheets = new uint[N * N];
        for (int k = 0; k < N * N; k++)
        {
            weather[k] = WeatherMapBlend.Mix(one.drawn[k], two.drawn[k], (uint)(share * 256f));
            sheets[k] = WeatherMapBlend.Mix(one.sheets[k], two.sheets[k], (uint)(share * 256f));
        }
        float[] between = new float[one.wilds.Length], both = new float[one.wilds.Length];
        var mixed = new CloudWilds();
        mixed.Fill(weather, sheets, Map);
        mixed.Into(between);
        one.wild.And(two.wild);
        one.wild.Into(both);
        for (int k = 0; k < both.Length; k++) Assert.That(both[k], Is.GreaterThanOrEqualTo(between[k] - 1e-4f), $"square {k / 4 % Cells}, {k / 4 / Cells}, number {k % 4}");
    }

    [Test]
    public void TheShaderReadsTheWeatherAsFarOffAsTheMapWasMadeFor()
    {
        string folder = TestContext.CurrentContext.TestDirectory;
        while (folder != null && !Directory.Exists(Path.Combine(folder, "unity", "Assets"))) folder = Path.GetDirectoryName(folder);
        string shaders = Path.Combine(folder, "unity/Assets/Boat/Scripts/Sky/Shaders");
        string sky = string.Concat(new[] { "SkyCommon.hlsl", "HeapsDensity.hlsl", "ClearAir.hlsl" }.Select(f => File.ReadAllText(Path.Combine(shaders, f)))).Replace("\n", " ");
        while (sky.Contains("  ")) sky = sky.Replace("  ", " ");
        foreach (string line in new[]
        {
            "Region(p.xz - lean + warp * 9000.0)", "RegionWide(p.xz - lean)", "RegionAt(p.xz - lean + warp * StormWobble + bulge, 1.0)", "Region2(p.xz - lean + warp * 7000.0 + StrayOver(q.xz, 6000.0) * 3000.0)",
            "Anvil(q, layer, p.xz - lean + warp * StormWobble", "RegionWide(at - _CloudWindDir * AnvilDownwind)", "AnvilDownwind = 2500.0", "StormWobble = 900.0", "TallBulge = 1700.0", "TowersBroad = 1.6",
            "StormDeck = 0.1", "StormFoot = 0.08", "StormFull = 0.3", "smoothstep(0.0, 0.8, towers) * 0.6", "lerp(0.62, 0.92, StormSize(dark))", "sheetBase = 0.2 *", "(0.22 + 0.08 * cells.g)",
            "smoothstep(0.02, 0.22, wide.g) * smoothstep(0.05, 0.3, wide.b)", "WildCells = 64.0", "TowerThickens = 0.00028", "ThinHeapLifts = 0.19", "IceFrom = 0.51, IceTill = 0.96", "(1.0 - smoothstep(FairSheetFrom, FairSheetGone, over))",
        }) Assert.That(sky, Does.Contain(line));
    }
}
