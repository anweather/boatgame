// The water in the valley isle's grass by the hour and the weather (#1621), without Unity: wettest at dawn and driest in the late afternoon on a clear day, fog holding the dew into the morning, an hour's rain back under the mean about an hour and a half after it stops, the clear day's mean adding nothing, and the same however often it is asked (a shower's edge to 5 minutes); then the isle's grass itself: today's cell for cell at the mean, made again a chunk a tick when the hour moves, a waking chunk made for its hour, burning cells left to burn, a tick in parts the tick whole, and the same meadow fire at 16:00 on a dry day against 06:00 after fog.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Chem;
using NUnit.Framework;
using UnityEngine;

public class GrassWaterTests
{
    const float Dawn = 6f, Afternoon = 16f, FogFrom = 3f, RainFrom = 12f, RainTo = 13f;
    static readonly (int x, int y) Meadow = ValleyChemistryTests.BroadMeadow;

    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, path);
        return Path.Combine(dir.FullName, path);
    }

    static readonly Lazy<ValleyCells> cells = new Lazy<ValleyCells>(() => ValleyCells.Read(Find("unity", "Assets", "StreamingAssets", "ValleyIsle")));

    static ValleyChemistry Make(float hour) =>
        new ValleyChemistry(ValleyChemistry.ReadRules(Find("unity", "Assets", "StreamingAssets", "Chemistry")), cells.Value) { HomeHour = hour };

    static GrassWater Water() => new GrassWater(IslandPlan.ValleyCentre);

    static Func<float, (float fog, float rain)> Between(float now, float from, float to, bool fog) => ago =>
    {
        float hour = Mathf.Repeat(now - ago, 24f);
        bool on = hour >= from && hour < to;
        return (on && fog ? 1f : 0f, on && !fog ? 1f : 0f);
    };

    static float WaterAt(float hour, float from, float to, bool fog)
    {
        var w = Water();
        w.At(hour, Between(hour, from, to, fog));
        return w.Water;
    }

    [Test, Category("Smoke")]
    public void AClearDayIsWettestAtDawnAndDriestInTheLateAfternoon()
    {
        var w = Water();
        var byHour = Enumerable.Range(0, 24).Select(h => w.ClearAt(h)).ToArray();
        TestContext.Out?.WriteLine($"GRASS WATER clear, by the hour: {string.Join(", ", byHour.Select((v, h) => $"{h}:00 {v:0.0}"))}; mean {w.Mean:0.0}; adds {w.WetnessOf(w.ClearAt(Dawn))} at 06:00, {w.WetnessOf(w.ClearAt(Afternoon))} at 16:00");
        Assert.That(Array.IndexOf(byHour, byHour.Max()), Is.InRange(4, 8), "wettest about dawn");
        Assert.That(Array.IndexOf(byHour, byHour.Min()), Is.InRange(14, 18), "driest in the late afternoon");
        Assert.That(w.WetnessOf(w.Mean), Is.Zero, "the mean adds nothing");
        Assert.That(w.WetnessOf(w.Mean + 10f), Is.EqualTo(10 * GrassWater.PerPoint));
        Assert.That(w.ClearAt(ValleyChemistryTests.MeanHour()), Is.EqualTo(w.Mean).Within(0.5f));
    }

    [Test, Category("Smoke")]
    public void FogHoldsTheDewIntoTheMorning()
    {
        float foggy = WaterAt(8f, FogFrom, 8f, true), clear = Water().ClearAt(8f);
        TestContext.Out?.WriteLine($"GRASS WATER at 08:00: {foggy:0.0} after fog since 03:00, {clear:0.0} clear");
        Assert.That(foggy, Is.GreaterThan(clear + 3f));
        Assert.That(foggy, Is.LessThanOrEqualTo(GrassWater.Dew));
    }

    [Test, Category("Smoke")]
    public void AnHoursRainIsBackUnderTheMeanAboutAnHourAndAHalfAfterItStops()
    {
        float mean = Water().Mean, soaked = WaterAt(RainTo, RainFrom, RainTo, false), back = float.NaN;
        for (float after = 0f; after < 5f && float.IsNaN(back); after += 0.05f)
            if (WaterAt(RainTo + after, RainFrom, RainTo, false) < mean) back = after;
        TestContext.Out?.WriteLine($"GRASS WATER an hour's rain from noon: {soaked:0.0} as it stops, under the mean {mean:0.0} again {back:0.00} h after, {WaterAt(17f, RainFrom, RainTo, false):0.0} at 17:00 ({Water().ClearAt(17f):0.0} clear)");
        Assert.That(soaked, Is.GreaterThan(33f), "soaked");
        Assert.That(back, Is.InRange(1.1f, 1.9f));
    }

    [Test, Category("Smoke")]
    public void TheWaterIsTheSameHoweverOftenItIsAsked()
    {
        var often = Water();
        var seldom = Water();
        for (int i = 0; i <= 4 * 3600; i += 2)
        {
            float hour = 11f + i / 3600f;
            often.At(hour, Between(hour, RainFrom, RainTo, false));
            if (i % 300 == 0) seldom.At(hour, Between(hour, RainFrom, RainTo, false));
        }
        Assert.That(seldom.Water, Is.EqualTo(often.Water).Within(0.25f), "asked each 5 minutes, but for when the rain began and stopped between");
        float held = often.Water;
        often.At(15f, null);
        often.At(14.95f, null);
        Assert.That(often.Water, Is.EqualTo(held), "a clock put back a few minutes changes nothing");
        var clear = Water();
        clear.At(9f, null);
        Assert.That(clear.Water, Is.EqualTo(clear.ClearAt(9f)).Within(0.01f), "a clear sky since, the clear day's");
        clear.At(3f, null);
        Assert.That(clear.Water, Is.EqualTo(clear.ClearAt(3f)).Within(0.01f), "the hour set far off, settled again");
    }

    static int Astray(ValleyChemistry v, Func<int, int, string> want)
    {
        int n = 0;
        foreach (var (cx, cy) in v.world.ActiveChunks)
            for (int i = 0; i < Chunks.Area; i++)
            {
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                var c = v.world.At(x, y);
                if (ValleyCells.IsGrass(c.T) && c.Fire == 0 && c.T != want(x, y)) n++;
            }
        return n;
    }

    [Test]
    public void AtTheMeanTheGrassIsTodaysAndMovesWithTheHourAChunkATick()
    {
        var plain = cells.Value;
        var v = Make(ValleyChemistryTests.MeanHour());
        var here = new[] { v.MetresOf(Meadow.x, Meadow.y) };
        string Now(int x, int y) => v.cells.GrassAt(v.cells.ground.LookOf(x, y), x, y);
        string Today(int x, int y) => plain.GrassAt(plain.ground.LookOf(x, y), x, y);
        v.Step(here);
        Assert.That(v.cells.HourWetness, Is.Zero);
        Assert.That(plain.HourWetness, Is.Zero);
        Assert.That(Astray(v, Today), Is.Zero, "the clear day's mean is today's grass, cell for cell");
        Assert.That(v.Hourly.Remade, Is.Zero, "nothing made twice");
        v.HomeHour = Afternoon;
        v.Step(here);
        Assert.That(v.cells.HourWetness, Is.LessThan(0), "drier");
        Assert.That(v.Hourly.Remade, Is.EqualTo(1), "a chunk a tick");
        int behind = Astray(v, Now);
        Assert.That(behind, Is.GreaterThan(0));
        for (int t = 1; t < v.Awake; t++) v.Step(here);
        Assert.That(v.Hourly.Remade, Is.EqualTo(v.Awake), "each awake chunk once");
        Assert.That(Astray(v, Now), Is.Zero, "every awake chunk's grass is the hour's");
        int changed = Astray(v, Today);
        v.Step(here);
        Assert.That(v.Hourly.Remade, Is.EqualTo(v.Awake), "and none again while it holds");
        var on = new[] { here[0] + new Vector2(5 * Chunks.Size * v.CellMetres, 0f) };
        v.HomeHour = Dawn;
        v.Step(on);
        var woken = v.world.ActiveChunks.Where(c => c.cx > Chunks.ChunkOf(Meadow.x) + ValleyChemistry.WakeChunks).ToList();
        Assert.That(woken, Is.Not.Empty);
        foreach (var (cx, cy) in woken)
            for (int i = 0; i < Chunks.Area; i++)
            {
                int x = (cx << Chunks.Shift) + (i & Chunks.Mask), y = (cy << Chunks.Shift) + (i >> Chunks.Shift);
                string t = v.world.At(x, y).T;
                if (ValleyCells.IsGrass(t)) Assert.That(t, Is.EqualTo(Now(x, y)), $"a chunk that wakes is made for its hour, cell {x},{y}");
            }
        TestContext.Out?.WriteLine($"GRASS WATER from the mean to 16:00: {changed} cells of {v.Awake} chunks another kind; {woken.Count} chunks woken at 06:00 made for it");
    }

    static ValleyChemistry Burning(bool cut, int ticks, float hoursATick)
    {
        var v = Make(Dawn);
        var here = new[] { v.MetresOf(Meadow.x, Meadow.y) };
        v.Wind = new Vector2(8f, 0f);
        v.Step(here);
        v.Light(Meadow.x, Meadow.y);
        for (int t = 0; t < ticks; t++)
        {
            v.HomeHour = Dawn + t * hoursATick;
            v.WeatherAgo = Between(v.HomeHour, 8f, 8.5f, false);
            if (!cut) v.Step(here);
            else while (!v.StepOne(here)) { }
        }
        return v;
    }

    [Test]
    public void AFireThroughAMorningAPartAtATimeIsTheSameAsWhole()
    {
        ValleyChemistry whole = null, cut = null;
        Parallel.Invoke(() => whole = Burning(false, 200, 0.03f), () => cut = Burning(true, 200, 0.03f));
        TestContext.Out?.WriteLine($"GRASS WATER 200 ticks of fire from 06:00 to 12:00 with rain at 08:00: {whole.Hourly.Remade} chunks made again, {whole.Uphill.Lit} cells lit uphill; hash {whole.Hash()}, a part at a time {cut.Hash()}");
        Assert.That(whole.Hourly.Remade, Is.GreaterThan(100));
        Assert.That(whole.Uphill.Lit, Is.GreaterThan(0));
        Assert.That(cut.Hash(), Is.EqualTo(whole.Hash()));
        Assert.That(cut.Hourly.Remade, Is.EqualTo(whole.Hourly.Remade));
        Assert.That(whole.Rng, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        Assert.That(cut.Rng, Is.EqualTo(ValleyChemistry.Seed));
    }

    const int TwoMinutes = 720, Seen = 200;

    static int Burnt(float hour, float fogFrom, Vector2 wind)
    {
        var v = Make(hour);
        var here = new[] { v.MetresOf(Meadow.x, Meadow.y) };
        v.Wind = wind;
        if (fogFrom < hour) v.WeatherAgo = Between(hour, fogFrom, hour + 1f, true);
        v.Step(here);
        v.Light(Meadow.x, Meadow.y);
        for (int t = 1; t < TwoMinutes; t++) v.Step(here);
        Assert.That(v.Rng, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        var made = new Cell();
        int n = 0;
        for (int y = Meadow.y - Seen; y <= Meadow.y + Seen; y++)
            for (int x = Meadow.x - Seen; x <= Meadow.x + Seen; x++)
            {
                v.cells.Make(x, y, made);
                var c = v.world.At(x, y);
                if (c.Fire > 0 || c.T != made.T) n++;
            }
        return n;
    }

    [Test, Category("Long")]
    public void TheSameMeadowFireBurnsTwoToThreeTimesTheGroundInADryAfternoonAsAtDawnAfterFog()
    {
        Assert.That(cells.Value.W, Is.GreaterThan(0));
        var burnt = new int[4];
        Parallel.For(0, 4, i => burnt[i] = i % 2 == 0 ? Burnt(Dawn, FogFrom, i < 2 ? Vector2.zero : new Vector2(4f, 0f)) : Burnt(Afternoon, 24f, i < 2 ? Vector2.zero : new Vector2(4f, 0f)));
        TestContext.Out?.WriteLine($"GRASS WATER two minutes of fire on the broad meadow, still: {burnt[1]} cells at 16:00 dry, {burnt[0]} at 06:00 after fog, {burnt[1] / (double)burnt[0]:0.00} times; in 4 m/s: {burnt[3]} and {burnt[2]}, {burnt[3] / (double)burnt[2]:0.00} times");
        Assert.That(burnt[1] / (double)burnt[0], Is.InRange(2.0, 3.0), "still");
        Assert.That(burnt[3], Is.GreaterThan(1.3 * burnt[2]), "in a light wind too");
    }
}
