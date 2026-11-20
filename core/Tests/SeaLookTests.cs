// The storm sea's look tool (core/SeaLook): at its default knobs it builds the game's own sea to the bit, its numbers are the
// same each run, the knobs move the sea the way their names say, and the bank it writes for the look bench is the game's; a
// storm's sea runs in long ridges (B157), folding and as steep within a quarter of the lumps it was, and the sea up to a gale is as it was.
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
        return knobs;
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
        var wide = Measure.Crests(StormSea.Build(SeaKnobs.Default), 24, 30f);
        var knobs = SeaKnobs.Default;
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
