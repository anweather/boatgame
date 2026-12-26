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
    public void TheFirstBakesRowsMadeByEveryWorkerAtOnceAreTheRowsMadeOneByOne()
    {
        var pace = PaceSettings.Default;
        foreach (var (seed, time, at) in Cases)
        {
            double now = pace.Weather(time);
            var systems = new WeatherCells.Systems();
            WeatherCells.Now(seed, now, pace, at, systems);
            WeatherMapBake one = new(), many = new();
            foreach (var bake in new[] { one, many }) bake.Begin(seed, at.x - 60000f, at.y - 60000f, WeatherCells.MapSize / N, Vector2.zero, systems);
            one.Rows(0, N);
            many.RowsAtOnce(0, N);
            Assert.That(many.weather, Is.EqualTo(one.weather));
            Assert.That(many.drawn, Is.EqualTo(one.drawn));
            Assert.That(many.sheets, Is.EqualTo(one.sheets));
        }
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

    const int DampReach = 9, StormsReach = WeatherMapBake.CeilingReach * WeatherMapBake.TexelsACeiling;

    static bool OldWild(uint weather, uint sheets) => (weather & 0x00FFFF00u) != 0u || (sheets & 0x00FF0000u) != 0u;

    static float OldDampness(uint weather) => Mathf.Max((weather & 255u) / 255f * WeatherMapBake.CloudCoverage, (weather >> 24) / 255f * 1.4f);

    static void OldDamp(uint[] weather, uint[] sheets, bool plain, float[] into)
    {
        const int n = WeatherMapBake.CeilingCells, w = WeatherMapBake.Texels;
        var across = new float[n * w];
        var wild = new bool[n * w];
        float dampMean = 0f, overcastMean = 0f;
        bool wildAnywhere = false;
        for (int k = 0; k < w * w; k++)
        {
            dampMean += (weather[k] & 255u) / 255f;
            overcastMean += (weather[k] >> 24) / 255f;
            wildAnywhere |= OldWild(weather[k], sheets[k]);
        }
        float mean = Mathf.Max(dampMean / (w * w) * WeatherMapBake.CloudCoverage, overcastMean / (w * w) * 1.4f) + 0.01f;
        for (int j = 0; j < w; j++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                bool any = false;
                for (int i = Math.Max(0, ci * WeatherMapBake.TexelsACeiling - StormsReach); i < Math.Min(w, (ci + 1) * WeatherMapBake.TexelsACeiling + StormsReach); i++)
                {
                    int k = j * w + i;
                    any |= OldWild(weather[k], sheets[k]);
                    if (i >= ci * WeatherMapBake.TexelsACeiling - DampReach && i < (ci + 1) * WeatherMapBake.TexelsACeiling + DampReach) s = Mathf.Max(s, OldDampness(weather[k]));
                }
                across[j * n + ci] = s;
                wild[j * n + ci] = any;
            }
        for (int cj = 0; cj < n; cj++)
            for (int ci = 0; ci < n; ci++)
            {
                float s = 0f;
                bool any = false;
                for (int j = Math.Max(0, cj * WeatherMapBake.TexelsACeiling - StormsReach); j < Math.Min(w, (cj + 1) * WeatherMapBake.TexelsACeiling + StormsReach); j++)
                {
                    any |= wild[j * n + ci];
                    if (j >= cj * WeatherMapBake.TexelsACeiling - DampReach && j < (cj + 1) * WeatherMapBake.TexelsACeiling + DampReach) s = Mathf.Max(s, across[j * n + ci]);
                }
                bool atEdge = ci < WeatherMapBake.CeilingReach || cj < WeatherMapBake.CeilingReach || ci >= n - WeatherMapBake.CeilingReach || cj >= n - WeatherMapBake.CeilingReach;
                if (atEdge) (s, any) = (Mathf.Max(s, mean), any || wildAnywhere);
                into[cj * n + ci] = plain && any ? WeatherMapBake.DampAnywhere : Mathf.Min(s, 1f);
            }
    }

    [Test]
    public void TheDampWorkedOutByBlocksIsTheDampLookedThroughTexelByTexel()
    {
        const int cells = WeatherMapBake.CeilingCells * WeatherMapBake.CeilingCells;
        var was = new float[cells];
        var now = new float[cells];
        uint next = 12345u;
        uint Bits()
        {
            next ^= next << 13;
            next ^= next >> 17;
            return next ^= next << 5;
        }
        for (int trial = 0; trial < 24; trial++)
        {
            var weather = new uint[N * N];
            var sheets = new uint[N * N];
            uint keep = trial % 4 == 0 ? 0u : (1u << (trial % 12)) - 1u;
            for (int k = 0; k < weather.Length; k++)
            {
                bool wild = (Bits() & keep) == keep && trial % 5 != 0 && Bits() % 97u == 0u;
                weather[k] = Bits() & (trial % 3 == 0 ? 0x3F00003Fu : 0xFF0000FFu) & (Bits() % 11u == 0u ? 0xFFFFFFFFu : 0x1F00001Fu);
                if (wild) weather[k] |= 0x00000100u << (int)(Bits() % 16u);
                sheets[k] = Bits() & 0xFF00FFFFu;
                if (wild && k % 2 == 0) sheets[k] |= 0x00010000u;
            }
            foreach (bool plain in new[] { false, true })
            {
                OldDamp(weather, sheets, plain, was);
                WeatherMapBake.Damp(weather, sheets, plain, now);
                Assert.That(now, Is.EqualTo(was), $"trial {trial}, plain {plain}");
            }
        }
    }

    [Test]
    public void TheWorkerHandsOverItsOwnDampAndOvercast()
    {
        const int cells = WeatherMapBake.CeilingCells * WeatherMapBake.CeilingCells;
        var pace = PaceSettings.Default;
        foreach (var (seed, time, at) in Cases)
            foreach (bool plain in new[] { false, true })
            {
                var systems = new WeatherCells.Systems();
                WeatherCells.Now(seed, pace.Weather(time), pace, at, systems);
                var bake = new WeatherMapBake();
                bake.Begin(seed, at.x, at.y, WeatherCells.MapSize / N, Vector2.zero, systems, plain);
                bake.BakeAway();
                bake.Finish();
                var damp = new float[cells];
                OldDamp(bake.drawn, bake.sheets, plain, damp);
                var overcast = new byte[cells];
                WeatherMapBake.GatherOvercast(bake.drawn, overcast);
                Assert.That(bake.damp, Is.EqualTo(damp));
                Assert.That(bake.overcast, Is.EqualTo(overcast));
            }
    }

    [Test]
    public void ASkyHeldByAToolIsBakedOnAWorkerAsOnTheFramesThread()
    {
        var held = new WeatherCells.Local { humidity = 0.7f, overcast = 0.5f, tops = 0.4f, stratus = 0.2f };
        WeatherCells.Local InPatches(WeatherCells.Local l, Vector2 xz, int seed) => WeatherHere.ForcedAt(l, xz, seed, Mathf.Repeat(xz.x * 0.00013f + xz.y * 0.00007f, 1f));
        WeatherMapBake Begun()
        {
            var bake = new WeatherMapBake();
            bake.Begin(3, -500f, 800f, WeatherCells.MapSize / N, Vector2.zero, new WeatherCells.Systems(), false, held, InPatches);
            return bake;
        }
        var away = Begun();
        away.BakeAway();
        away.Finish();
        var here = Begun();
        for (int row = 0; row < N; row += 4) here.Rows(row, row + 4);
        here.Gathered();
        Assert.That(away.weather, Is.EqualTo(here.weather));
        Assert.That(away.drawn, Is.EqualTo(here.drawn));
        Assert.That(away.sheets, Is.EqualTo(here.sheets));
        Assert.That(away.weather.Distinct().Count(), Is.GreaterThan(10), "the held sky lies in patches");
    }

    [Test]
    public void TheSystemsGatheredOnAWorkerAreThoseGatheredOnTheFramesThreadToTheBit()
    {
        var pace = PaceSettings.Default;
        var gathered = new WeatherGathered();
        foreach (var (seed, time, at) in Cases)
        {
            double now = pace.Weather(time);
            var here = new WeatherCells.Systems();
            WeatherCells.Now(seed, now, pace, at, here, hourShift: 0.25f);
            gathered.Begin(seed, now, pace, at, 0.25f);
            Assert.That(gathered.Gathers(seed, now + 0.1, pace, at + new Vector2(2f, 0f), 0.25f), Is.True, "a frame or two later it is still the one to land");
            Assert.That(gathered.Weather, Is.EqualTo(now), "the moment it is of, not the moment it lands");
            var away = new WeatherCells.Systems();
            gathered.Land(away);
            Assert.That(gathered.Begun, Is.False);
            Assert.That((away.lowCount, away.highCount, away.cellCount, away.showerCount, away.blowCount), Is.EqualTo((here.lowCount, here.highCount, here.cellCount, here.showerCount, here.blowCount)));
            for (int k = 0; k < 400; k++)
            {
                var xz = at + new Vector2((k % 20 - 10) * 4300f, (k / 20 - 10) * 4300f);
                Assert.That(WeatherCells.At(seed, xz, Vector2.zero, away), Is.EqualTo(WeatherCells.At(seed, xz, Vector2.zero, here)));
                Assert.That(WeatherCells.Wind(seed, xz, away, out _, out _), Is.EqualTo(WeatherCells.Wind(seed, xz, here, out _, out _)));
            }
        }
    }

    [Test]
    public void WhatWasGatheredForAnotherMomentPlaceOrPaceIsNotLanded()
    {
        var pace = PaceSettings.Default;
        var gathered = new WeatherGathered();
        var at = new Vector2(100f, 200f);
        Assert.That(gathered.Gathers(1, 5000.0, pace, at, 0f), Is.False, "nothing begun");
        gathered.Begin(1, 5000.0, pace, at, 0f);
        Assert.That(gathered.Gathers(1, 5000.0, pace, at, 0f), Is.True);
        Assert.That(gathered.Gathers(2, 5000.0, pace, at, 0f), Is.False);
        Assert.That(gathered.Gathers(1, 5000.0 + 2.0 * WeatherGathered.SecondsOff, pace, at, 0f), Is.False);
        Assert.That(gathered.Gathers(1, 5000.0, pace, at + new Vector2(0f, 2f * WeatherGathered.MetresOff), 0f), Is.False);
        Assert.That(gathered.Gathers(1, 5000.0, pace, at, 1f), Is.False);
        var other = pace;
        other[Storms.StormDays] = 5f;
        Assert.That(gathered.Gathers(1, 5000.0, other, at, 0f), Is.False);
    }

    [Test]
    public void AfterTheWorkerNoCalmOrFogIsLeftToPlanWhereTheViewIsNorALittleOnNorALittleLater()
    {
        var pace = PaceSettings.Default;
        var gathered = new WeatherGathered();
        var at = new Vector2(-31000f, 47000f);
        const int seed = 91;
        double now = pace.Weather(52000.0);
        gathered.Begin(seed, now, pace, at, 0f);
        var systems = new WeatherCells.Systems();
        gathered.Land(systems);
        int planned = Fog.PlansFoundOnThisThread, calms = Calm.PlansMade;
        foreach (double later in new[] { 0.0, WeatherGathered.PlansAheadSeconds * pace.weatherPace })
            foreach (var on in new[] { Vector2.zero, new Vector2(WeatherGathered.PlansWithin, 0f), new Vector2(0f, -WeatherGathered.PlansWithin) })
            {
                Calm.Regional(seed, at + on, now + later, pace);
                Fog.At(seed, at + on, now + later, pace);
            }
        WeatherCells.Wind(seed, at, systems, out _, out _);
        Assert.That(Fog.PlansFoundOnThisThread, Is.EqualTo(planned));
        Assert.That(Calm.PlansMade, Is.EqualTo(calms));
    }

    [Test]
    public void ACalmPlannedByManyAtOnceIsPlannedOnceAndIsThePlanMadeAlone()
    {
        var pace = PaceSettings.Default;
        var site = new Vector2(4321f, -8765f);
        int before = Calm.PlansMade;
        var plans = new Calm.Planned[16];
        Parallel.For(0, plans.Length, k => plans[k] = Calm.Plan(4711, 12, -5, 2, site, pace, 0f));
        var alone = Calm.PlanAlone(4711, 12, -5, 2, site, pace, 0f);
        foreach (var plan in plans) Assert.That((plan.start, plan.lasts), Is.EqualTo((alone.start, alone.lasts)));
        Assert.That(Calm.PlansMade - before, Is.EqualTo(1));
    }

    [Test]
    public void ACalmAskedForByTheSeasPastItsGlassOrAMountainsCapIsPlannedWhileTheWeatherIsGathered()
    {
        const int seed = 5;
        var pace = PaceSettings.Default;
        Vector2 cap = new(-30000f, 41000f);
        int more = 0;
        for (int i = 0; i < 12; i++)
        {
            var at = new Vector2(9000f * i, -7000f * i);
            double now = 90000.0 + 5000.0 * i;
            var gathered = new WeatherGathered();
            gathered.Begin(seed, now, pace, at, 0f, new[] { cap });
            gathered.Land(new WeatherCells.Systems());
            int planned = Calm.PlansMade;
            for (float back = -520f; back <= 320f; back += 20f) Calm.Regional(seed, at, now + back * pace.weatherPace, pace, 0f);
            Calm.Regional(seed, cap, now, pace, 0f);
            more += Calm.PlansMade - planned;
        }
        Assert.That(more, Is.EqualTo(0));
    }
}
