// The weather map baked on a worker (B488, WeatherMapBake) comes out byte for byte as the sky's bake on the frame's thread did before it: the same texels from the bake's own copy of the weather's systems while the sky's own are worked out again for a later time, the same storms for the sea, and the same clouds' ceilings, a new map's and the one it blends from.
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class WeatherMapBakeTests
{
    const int N = WeatherMapBake.Texels;
    const float CloudBase = 1500f, CloudTop = 9000f, MidLayerTop = 5350f;

    static readonly (int seed, double time, Vector2 at)[] Cases =
    {
        (1, 2400.0, new Vector2(0f, 0f)),
        (1, 86400.0, new Vector2(12160f, 21115f)),
        (7, 30000.0, new Vector2(-40000f, 9000f)),
        (504, 111500.0, new Vector2(12160f, 21115f)),
        (13, 250000.0, new Vector2(60000f, -30000f)),
    };

    static byte B(float v) => (byte)(Mathf.Clamp01(v) * 255f);

    static (Color32[] px, Color32[] px2, float x0, float z0, Vector2 drift) OldBake(int seed, Vector2 at, double now, WeatherCells.Systems systems)
    {
        float texel = WeatherCells.MapSize / N;
        float x0 = Mathf.Floor((at.x - WeatherCells.MapSize * 0.5f) / texel) * texel, z0 = Mathf.Floor((at.y - WeatherCells.MapSize * 0.5f) / texel) * texel;
        var toward = WeatherCells.Steering(seed) * 8f;
        var drift = new Vector2((float)(toward.x * now), (float)(toward.y * now));
        var px = new Color32[N * N];
        var px2 = new Color32[N * N];
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                var xz = new Vector2(x0 + (i + 0.5f) * texel, z0 + (j + 0.5f) * texel);
                var l = WeatherCells.At(seed, xz, drift, systems).Seen;
                px2[j * N + i] = new Color32(B(l.high), B(l.mid), B(l.rainSheet), B(l.stratus));
                px[j * N + i] = new Color32(B(l.humidity), B(l.tops), B(l.Dark), B(l.overcast));
            }
        return (px, px2, x0, z0, drift);
    }

    static byte Most(byte a, byte b, uint c) => (byte)Math.Max(Math.Max(a, b), c);

    static float Rise(float x)
    {
        x = Mathf.Clamp01(x);
        return x * x * (3f - 2f * x);
    }

    static float[] OldCeilings(Color32[] px, Color32[] px2, uint[] fromWeather, uint[] fromSheets)
    {
        const int cells = WeatherMapBake.CeilingCells, reach = WeatherMapBake.CeilingReach;
        int per = N / cells;
        var ceilingShare = new float[cells * cells];
        var ceilingPx = new float[cells * cells];
        for (int cj = 0; cj < cells; cj++)
            for (int ci = 0; ci < cells; ci++)
            {
                byte tops = 0, storm = 0, rain = 0;
                for (int j = cj * per; j < (cj + 1) * per; j++)
                    for (int i = ci * per; i < (ci + 1) * per; i++)
                    {
                        int k = j * N + i;
                        uint was = fromWeather[k], wasSheets = fromSheets[k];
                        tops = Most(tops, px[k].g, (was >> 8) & 255u);
                        storm = Most(storm, px[k].b, (was >> 16) & 255u);
                        rain = Most(rain, px2[k].b, (wasSheets >> 16) & 255u);
                    }
                float share = Mathf.Max(0.16f, Mathf.Max(0.6f * Rise(Mathf.Min(1f, tops / 255f * WeatherMapBake.TowersBroad) / 0.8f), 0.85f * Rise((storm / 255f - 0.03f) / 0.75f)));
                if (rain > 0) share = Mathf.Max(share, 0.5f);
                if (storm / 255f > 0.02f) share = 1f;
                ceilingShare[cj * cells + ci] = share;
            }
        for (int cj = 0; cj < cells; cj++)
            for (int ci = 0; ci < cells; ci++)
            {
                float share = 0f;
                for (int j = Mathf.Max(0, cj - reach); j <= Mathf.Min(cells - 1, cj + reach); j++)
                    for (int i = Mathf.Max(0, ci - reach); i <= Mathf.Min(cells - 1, ci + reach); i++)
                        share = Mathf.Max(share, ceilingShare[j * cells + i]);
                ceilingPx[cj * cells + ci] = Mathf.Max(CloudBase + share * (CloudTop - CloudBase), MidLayerTop) + 100f;
            }
        return ceilingPx;
    }

    [Test]
    public void APlainPlaceHoldsNoStormTowerRainOrThickOvercastWithinReach()
    {
        const int cells = WeatherMapBake.CeilingCells, reach = WeatherMapBake.CeilingReach;
        int per = N / cells, plainPlaces = 0;
        foreach (var (seed, time, at) in Cases)
        {
            var systems = new WeatherCells.Systems();
            WeatherCells.Now(seed, time, at, systems);
            var (px, px2, _, _, _) = OldBake(seed, at, time, systems);
            var weather = MemoryMarshal.Cast<Color32, uint>(px).ToArray();
            byte[] tops = new byte[cells * cells], storm = new byte[cells * cells], rain = new byte[cells * cells], overcast = new byte[cells * cells];
            WeatherMapBake.Gather(weather, MemoryMarshal.Cast<Color32, uint>(px2).ToArray(), tops, storm, rain);
            WeatherMapBake.GatherOvercast(weather, overcast);
            var plain = new float[cells * cells];
            WeatherMapBake.Plain(tops, storm, rain, overcast, new float[cells * cells], new float[cells * cells], plain);
            for (int cj = 0; cj < cells; cj++)
                for (int ci = 0; ci < cells; ci++)
                {
                    bool clear = true;
                    for (int j = Math.Max(0, (cj - reach) * per); j < Math.Min(N, (cj + reach + 1) * per); j++)
                        for (int i = Math.Max(0, (ci - reach) * per); i < Math.Min(N, (ci + reach + 1) * per); i++)
                        {
                            var w = px[j * N + i];
                            clear &= w.g <= WeatherMapBake.PlainTopsMost && w.b == 0 && w.a <= WeatherMapBake.PlainOvercastMost && px2[j * N + i].b == 0;
                        }
                    Assert.That(plain[cj * cells + ci], Is.EqualTo(clear ? 1f : 0f), $"seed {seed}, cell {ci}, {cj}");
                    if (clear) plainPlaces++;
                }
        }
        Assert.That(plainPlaces, Is.GreaterThan(0), "no plain place in any of the cases");
    }

    static float[] NewCeilings(WeatherMapBake bake, uint[] fromWeather, uint[] fromSheets, bool fromShown)
    {
        const int cells = WeatherMapBake.CeilingCells * WeatherMapBake.CeilingCells;
        byte[] tops = (byte[])bake.tops.Clone(), storm = (byte[])bake.storm.Clone(), rain = (byte[])bake.rain.Clone();
        if (fromShown) WeatherMapBake.Gather(fromWeather, fromSheets, tops, storm, rain);
        var into = new float[cells];
        WeatherMapBake.Ceilings(tops, storm, rain, CloudBase, CloudTop, new float[cells], new float[cells], into);
        var shown = new float[cells * 4];
        float highest = WeatherMapBake.Shown(into, new float[cells], new float[cells], CloudBase, CloudTop, MidLayerTop, shown);
        for (int k = 0; k < cells; k++) into[k] = shown[4 * k];
        Assert.That(highest, Is.EqualTo(into.Max()));
        return into;
    }

    [Test]
    public void TheBakeOnAWorkerIsTheOldBakeByteForByte()
    {
        var pace = PaceSettings.Default;
        pace[Showers.Share] = 0f;
        int stormy = 0;
        foreach (var (seed, time, at) in Cases)
        {
            double now = pace.Weather(time);
            var systems = new WeatherCells.Systems();
            WeatherCells.Now(seed, now, pace, at, systems);
            var (px, px2, x0, z0, drift) = OldBake(seed, at, now, systems);

            var bake = new WeatherMapBake();
            bake.Begin(seed, x0, z0, WeatherCells.MapSize / N, drift, systems);
            bake.BakeAway();
            WeatherCells.Now(seed, now + 5000.0, pace, at + new Vector2(30000f, 0f), systems);
            bake.Finish();

            var weather = MemoryMarshal.Cast<Color32, uint>(px).ToArray();
            var sheets = MemoryMarshal.Cast<Color32, uint>(px2).ToArray();
            Assert.That(bake.weather, Is.EqualTo(weather), $"seed {seed} at {at} {time} s: the weather map");
            Assert.That(bake.drawn, Is.EqualTo(weather), $"seed {seed} at {at} {time} s: the sky's own map, with no shower about");
            Assert.That(bake.sheets, Is.EqualTo(sheets), $"seed {seed} at {at} {time} s: the sheets");
            for (int i = 0; i < px.Length; i++) Assert.That(bake.storms[i], Is.EqualTo(px[i].b), $"seed {seed}: the sea's storm at {i}");
            if (Array.Exists(bake.storms, s => s > 0)) stormy++;

            Assert.That(NewCeilings(bake, weather, sheets, false), Is.EqualTo(OldCeilings(px, px2, weather, sheets)), $"seed {seed}: the ceilings of a map shown at once");
            var shiftedWeather = new uint[N * N];
            var shiftedSheets = new uint[N * N];
            for (int k = 0; k < N * N; k++)
            {
                int from = (k + 37 * N + 11) % (N * N);
                shiftedWeather[k] = weather[from] ^ (k % 7 == 0 ? 0x00FF0000u : 0u);
                shiftedSheets[k] = sheets[from] | (k % 501 == 0 ? 0x00030000u : 0u);
            }
            Assert.That(NewCeilings(bake, shiftedWeather, shiftedSheets, true), Is.EqualTo(OldCeilings(px, px2, shiftedWeather, shiftedSheets)), $"seed {seed}: the ceilings of a map blended from another");
        }
        Assert.That(stormy, Is.GreaterThan(0), "at least one case holds a storm, so its bytes are proved");
    }

    [Test]
    public void BakesOnManyWorkersAtOnceAgree()
    {
        var pace = PaceSettings.Default;
        var (seed, time, at) = Cases[3];
        double now = pace.Weather(time);
        var systems = new WeatherCells.Systems();
        WeatherCells.Now(seed, now, pace, at, systems);
        var (px, _, x0, z0, drift) = OldBake(seed, at, now, systems);
        var weather = MemoryMarshal.Cast<Color32, uint>(px).ToArray();
        var bakes = new WeatherMapBake[4];
        for (int b = 0; b < bakes.Length; b++)
        {
            bakes[b] = new WeatherMapBake();
            bakes[b].Begin(seed, x0, z0, WeatherCells.MapSize / N, drift, systems);
        }
        Parallel.ForEach(bakes, b => b.Bake());
        foreach (var b in bakes) Assert.That(b.weather, Is.EqualTo(weather));
    }

    [Test]
    public void ACopyOfTheSystemsAnswersAsTheSystems()
    {
        var pace = PaceSettings.Default;
        foreach (var (seed, time, at) in Cases)
        {
            double now = pace.Weather(time);
            var systems = new WeatherCells.Systems();
            WeatherCells.Now(seed, now, pace, at, systems);
            var copy = new WeatherCells.Systems();
            copy.CopyFrom(systems);
            for (int k = 0; k < 64; k++)
            {
                var xz = at + new Vector2((k % 8 - 4) * 4000f, (k / 8 - 4) * 4000f);
                var a = WeatherCells.At(seed, xz, Vector2.zero, systems);
                var c = WeatherCells.At(seed, xz, Vector2.zero, copy);
                Assert.That(WeatherMapBake.Weather(c.Seen), Is.EqualTo(WeatherMapBake.Weather(a.Seen)));
                Assert.That(WeatherMapBake.Sheets(c.Seen), Is.EqualTo(WeatherMapBake.Sheets(a.Seen)));
                Assert.That(WeatherCells.Wind(seed, xz, copy, out _, out _), Is.EqualTo(WeatherCells.Wind(seed, xz, systems, out _, out _)));
            }
        }
    }
}
