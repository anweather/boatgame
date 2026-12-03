// The storm sea's look tool (core/SeaLook): at its default knobs it builds the game's own sea to the bit, its numbers are the
// same each run, the knobs move the sea the way their names say, and the bank it writes for the look bench is the game's; a
// storm's sea runs in long ridges (B157), folding and as steep within a quarter of the lumps it was, and the sea up to a gale is as it was;
// a storm's waves come in sets of 5 to 8 with lulls between (B158), its drawn waves no steeper and as many, and up to a gale no sets at all.
using NUnit.Framework;
using UnityEngine;

[Category("Unit")]
public class SeaLookTests
{
    [TestCase(1.5f)]
    [TestCase(3f)]
    [TestCase(4.2f)]
    [TestCase(5.05f)]
    [TestCase(6f)]
    public void TheDefaultKnobsAreTheGamesSea(float wind)
    {
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        var game = new SeaWaves();
        game.Build(knobs.seed, knobs.Weather);
        var look = StormSea.Build(knobs);
        Assert.AreEqual(game.drawn, look.drawn);
        Assert.AreEqual(game.count, look.count);
        Assert.AreEqual(game.SignificantHeight, look.SignificantHeight);
        for (int i = 0; i < game.drawn; i++)
        {
            Assert.AreEqual(game.waves[i].dir, look.waves[i].dir, $"wave {i}");
            Assert.AreEqual(game.waves[i].k, look.waves[i].k, $"wave {i}");
            Assert.AreEqual(game.waves[i].a, look.waves[i].a, $"wave {i}");
            Assert.AreEqual(game.waves[i].q, look.waves[i].q, $"wave {i}");
            Assert.AreEqual(game.waves[i].phase0, look.waves[i].phase0, $"wave {i}");
        }
    }

    static SeaKnobs Lumps(float wind)
    {
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        knobs.spread = 1f / SeaWaves.WaysNarrowing(wind);
        knobs.qScale = 1f / SeaWaves.CrestSharpness(wind);
        knobs.sets = 0f;
        return knobs;
    }

    static SeaKnobs NoSets(float wind)
    {
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        knobs.sets = 0f;
        return knobs;
    }

    static SeaWaves Game(float wind)
    {
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        var game = new SeaWaves();
        game.Build(knobs.seed, knobs.Weather);
        return game;
    }

    [TestCase(0.5f)]
    [TestCase(2f)]
    [TestCase(3.5f)]
    [TestCase(4f)]
    public void UpToAGaleThereAreNoSets(float wind)
    {
        Assert.AreEqual(0f, SeaWaves.SetsShare(wind));
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        var game = new SeaWaves();
        game.Bank(knobs.seed);
        var energy = new float[SeaWaves.BankSize];
        game.WindSea(knobs.Weather, energy);
        for (int i = SeaWaves.OpenWaves; i < SeaWaves.BankSize; i++) Assert.AreEqual(0f, energy[i], $"set wave {i}");
        game.Set(energy, knobs.Weather);
        var none = StormSea.Build(NoSets(wind));
        Assert.AreEqual(none.drawn, game.drawn);
        for (int i = 0; i < game.drawn; i++)
        {
            Assert.AreEqual(none.waves[i].a, game.waves[i].a, $"wave {i}");
            Assert.AreEqual(none.waves[i].k, game.waves[i].k, $"wave {i}");
            Assert.AreEqual(none.waves[i].q, game.waves[i].q, $"wave {i}");
        }
    }

    [TestCase(5.05f, 5f)]
    [TestCase(5.83f, 4f)]
    public void AStormsWavesComeInSets(float wind, float fewest)
    {
        var now = Measure.Buoy(Game(wind), 1000.0);
        var was = Measure.Buoy(StormSea.Build(NoSets(wind)), 1000.0);
        TestContext.Out?.WriteLine($"wind {wind}: waves a set {was.setWaves:0.0} before, {now.setWaves:0.0} now; lulls {was.lullWaves:0.0} waves ({was.lullSeconds:0} s) before, {now.lullWaves:0.0} waves ({now.lullSeconds:0} s) now; over the highest third {was.setRun:0.00} in a row before, {now.setRun:0.00} now; highest third {was.third:0.0} m before, {now.third:0.0} m now; highest {was.most:0.0} m before, {now.most:0.0} m now; steepest H/L {was.steepest:0.000} before, {now.steepest:0.000} now");
        Assert.Less(was.setWaves, 3f, "no sets before");
        Assert.That(now.setWaves, Is.InRange(fewest, 8f), "sets of 5 to 8");
        Assert.GreaterOrEqual(now.lullWaves, 4f, "lulls between");
        Assert.GreaterOrEqual(now.lullSeconds, 2f * was.lullSeconds, "lulls twice as long");
        Assert.AreEqual(was.third, now.third, 0.1f * was.third, "the highest third as high");
    }

    [TestCase(4.5f)]
    [TestCase(5.05f)]
    [TestCase(6f)]
    public void TheDrawnWavesAreNoSteeperAndAsMany(float wind)
    {
        var now = Game(wind);
        var was = StormSea.Build(NoSets(wind));
        float steepNow = Steepest(now), steepWas = Steepest(was);
        TestContext.Out?.WriteLine($"wind {wind}: waves drawn {was.drawn} before, {now.drawn} now; the steepest drawn wave's a k {steepWas:0.000} before, {steepNow:0.000} now; Hs {was.SignificantHeight:0.00} m before, {now.SignificantHeight:0.00} m now");
        Assert.AreEqual(SeaWaves.MaxDrawn, now.drawn);
        Assert.LessOrEqual(steepNow, 1.1f * steepWas);
        Assert.AreEqual(was.SignificantHeight, now.SignificantHeight, 0.02f);
    }

    static float Steepest(SeaWaves sea)
    {
        float most = 0f;
        for (int i = 0; i < sea.drawn; i++) most = Mathf.Max(most, sea.waves[i].a * sea.waves[i].k);
        return most;
    }

    [TestCase(0.5f)]
    [TestCase(1.5f)]
    [TestCase(3f)]
    [TestCase(4f)]
    public void UpToAGaleTheSeaIsAsItWas(float wind)
    {
        Assert.AreEqual(1f, SeaWaves.WaysNarrowing(wind));
        Assert.AreEqual(1f, SeaWaves.CrestSharpness(wind));
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        var game = new SeaWaves();
        game.Build(knobs.seed, knobs.Weather);
        var was = StormSea.Build(Lumps(wind));
        Assert.AreEqual(game.drawn, was.drawn);
        for (int i = 0; i < game.drawn; i++)
        {
            Assert.AreEqual(game.waves[i].a, was.waves[i].a, $"wave {i}");
            Assert.AreEqual(game.waves[i].q, was.waves[i].q, $"wave {i}");
        }
    }

    [TestCase(5.05f)]
    [TestCase(5.83f)]
    public void AStormsCrestsRunInLongRidges(float wind)
    {
        var knobs = SeaKnobs.Default;
        knobs.wind = wind;
        var game = new SeaWaves();
        game.Build(knobs.seed, knobs.Weather);
        var now = Measure.Field(game, 1000.0);
        var was = Measure.Field(StormSea.Build(Lumps(wind)), 1000.0);
        float runNow = now.crestRun / now.waveLength, runWas = was.crestRun / was.waveLength;
        TestContext.Out?.WriteLine($"wind {wind}: crests run {runWas:0.00} wavelengths before, {runNow:0.00} now; folding {was.foldShare:P2} before, {now.foldShare:P2} now; over 30 deg {was.over30:P2} before, {now.over30:P2} now; slope 99% {was.slope99:0.0} deg before, {now.slope99:0.0} now; Hs {was.hs:0.00} m before, {now.hs:0.00} m now; Q {was.q:0.00} before, {now.q:0.00} now");
        Assert.Less(runWas, 1f, "the lumps it was");
        Assert.GreaterOrEqual(runNow, 2f, "crests two wavelengths or more across");
        Assert.That(now.foldShare, Is.InRange(0.75f * was.foldShare, 1.25f * was.foldShare), "folding within a quarter of before");
        Assert.That(now.slope99, Is.LessThanOrEqualTo(1.25f * was.slope99), "the steepest of the surface within a quarter of before");
        Assert.AreEqual(was.hs, now.hs, 0.05f, "the sea as high");
    }

    [Test]
    public void TheNumbersAreTheSameEachRun()
    {
        var a = Measure.Field(StormSea.Build(SeaKnobs.Default), 1000.0, 128f, 2f);
        var b = Measure.Field(StormSea.Build(SeaKnobs.Default), 1000.0, 128f, 2f);
        Assert.AreEqual(a.over30, b.over30);
        Assert.AreEqual(a.foldShare, b.foldShare);
        Assert.AreEqual(a.crestRun, b.crestRun);
    }

    [Test]
    public void ANarrowerSpreadRunsTheCrestsFurther()
    {
        var wide = Measure.Crests(StormSea.Build(NoSets(5.05f)), 24, 30f);
        var knobs = NoSets(5.05f);
        knobs.spread = 3f;
        var narrow = Measure.Crests(StormSea.Build(knobs), 24, 30f);
        Assert.Greater(narrow.run / narrow.length, 1.4f * wide.run / wide.length);
    }

    [Test]
    public void SharperCrestsFoldMoreAndKeepTheirHeight()
    {
        var plain = StormSea.Build(SeaKnobs.Default);
        var knobs = SeaKnobs.Default;
        knobs.qScale = 1.6f;
        var sharp = StormSea.Build(knobs);
        Assert.AreEqual(plain.SignificantHeight, sharp.SignificantHeight);
        Assert.Greater(Measure.Field(sharp, 1000.0, 128f, 2f).foldShare, 2f * Measure.Field(plain, 1000.0, 128f, 2f).foldShare);
    }

    [Test]
    public void TheBenchsBankIsTheGames()
    {
        var text = SeaLookTool.Export(SeaKnobs.Default);
        var sea = new SeaWaves();
        sea.Bank(1);
        var first = sea.BankWave(0);
        Assert.That(text, Does.Contain($"[{first.dir.x.ToString("R")}, {first.dir.y.ToString("R")}, {first.k.ToString("R")}, {first.phase0.ToString("R")}]"));
        Assert.That(text, Does.Contain("window.SEA_CORE"));
    }
}
