// The sea's memory of the wind and its textures as plain sums (R47, SeaMemory, SeaTextures, out of Sea): with the wind set by hand the waves' energy eases to the sea that wind raises over a few seconds in play and at once out of it; with the weather's pasts it lies between two remembered ticks; the lace and detail textures are the seed's alone.
using NUnit.Framework;
using UnityEngine;

public class SeaMemoryTests
{
    sealed class Pasts : SeaMemory.IPasts
    {
        public int asked;
        public double Ahead => 0.0;

        public void Remember(long tick, float[] into)
        {
            asked++;
            for (int i = 0; i < into.Length; i++) into[i] = tick;
        }
    }

    [Test]
    public void AWindSetByHandIsReachedAtOnceOutOfPlayAndEasedToInPlay()
    {
        var waves = new SeaWaves();
        var weather = SeaWeather.OfWind(3f);
        var target = new float[SeaWaves.BankSize];
        waves.Bank(1);
        waves.WindSea(weather, target);

        var cold = new SeaMemory();
        cold.Mix(waves, 1, weather, false, 10.0, double.NaN, false, null);
        Assert.That(cold.energy, Is.EqualTo(target));
        Assert.That(cold.settled, Is.True);

        var eased = new SeaMemory();
        eased.Mix(waves, 1, SeaWeather.OfWind(0f), false, 10.0, double.NaN, true, null);
        eased.Mix(waves, 1, weather, false, 10.5, 10.0, true, null);
        int big = 0;
        for (int i = 0; i < target.Length; i++)
            if (target[i] > 1e-6f)
            {
                Assert.That(eased.energy[i], Is.LessThan(target[i]), $"wave {i} eased, not reached");
                big++;
            }
        Assert.That(big, Is.GreaterThan(0));
    }

    [Test]
    public void ThePastsAreRememberedTwoTicksAtATimeAndMixedBetween()
    {
        var waves = new SeaWaves();
        var pasts = new Pasts();
        var memory = new SeaMemory();
        memory.Mix(waves, 1, SeaWeather.Default, true, 4.25, double.NaN, true, pasts);
        Assert.That(pasts.asked, Is.EqualTo(2));
        Assert.That(memory.energy[0], Is.EqualTo(4.25f).Within(1e-5f));
        memory.Mix(waves, 1, SeaWeather.Default, true, 5.5, 4.25, true, pasts);
        Assert.That(pasts.asked, Is.EqualTo(3), "the next tick is the one ahead, so one more is remembered");
        Assert.That(memory.energy[0], Is.EqualTo(5.5f).Within(1e-5f));
        Assert.That(SeaMemory.Same(SeaWeather.Default, SeaWeather.Default), Is.True);
        Assert.That(SeaMemory.Same(SeaWeather.Default, SeaWeather.OfWind(4f)), Is.False);
    }

    [Test]
    public void TheTexturesAreTheSeedsAlone()
    {
        var lace = SeaTextures.LacePixels(7);
        Assert.That(lace.Length, Is.EqualTo(SeaTextures.Side * SeaTextures.Side));
        Assert.That(SeaTextures.LacePixels(7)[1234], Is.EqualTo(lace[1234]));
        foreach (var c in lace) Assert.That(c.r, Is.InRange(0f, 1f));
        var detail = SeaTextures.DetailPixels(7, out var kept);
        Assert.That(kept.Length, Is.EqualTo(10));
        Assert.That(kept[0], Is.EqualTo(1f).Within(1e-3f), "the finest level keeps all the slope");
        Assert.That(kept[8], Is.LessThan(kept[1]));
        float low = 1f, high = 0f;
        foreach (var c in detail) { low = Mathf.Min(low, c.b); high = Mathf.Max(high, c.b); }
        Assert.That(low, Is.EqualTo(0f).Within(1e-6f));
        Assert.That(high, Is.EqualTo(1f).Within(1e-6f));
        Assert.That(SeaTextures.DetailPixels(8, out _)[999], Is.Not.EqualTo(detail[999]));
    }
}
