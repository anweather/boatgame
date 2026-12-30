using System;
using NUnit.Framework;

// The effects' clock (X49, experiment #1164): wrapped in double before it becomes a float, its frame's step as even after three days as in the first minute; every rate the shaders run at made a whole number of turns, frames or cells over the loop, moved little from the rate asked, so a sine, the flipbook and a noise tiled along time meet themselves at the wrap.
public class EffectClockTests
{
    static readonly double[] Hours = { 0, 1, 8, 24, 72, 1000 };
    static readonly double[] Rates = { 0.7, 0.83 * 2 * Math.PI / 6.0, 2 * Math.PI / 8.5, 1.1, 1.7, 2.3, 4.3, 10.7, 23.1, 37.0 };
    static readonly double[] Cells = { 0.08, 0.096, 0.12, 0.13, 0.18, 0.3, 0.6, 1.1, 2.9, 5.0, 14.5, 18.56, 20.9 };

    [Test]
    public void AFramesStepIsAsEvenAfterDaysAsAtTheStart()
    {
        foreach (var h in Hours)
        {
            double worst = 0;
            double start = h * 3600.0 + EffectClock.Loop - 20.0 - (h * 3600.0) % EffectClock.Loop;
            for (int i = 1; i < 1200; i++)
            {
                double a = start + (i - 1) / 60.0, b = start + i / 60.0;
                double step = EffectClock.Wrapped(b) - (double)EffectClock.Wrapped(a);
                if (step < 0) step += EffectClock.Loop;
                worst = Math.Max(worst, Math.Abs(step - 1.0 / 60.0));
            }
            double lastDigit = MathF.BitIncrement((float)EffectClock.Loop) - (float)EffectClock.Loop;
            TestContext.Out?.WriteLine($"{h} h: a frame's step off by at most {worst * 1e6:0.0} us (a float's last digit at the loop's end {lastDigit * 1e6:0.0} us)");
            Assert.That(worst, Is.LessThanOrEqualTo(lastDigit), $"{h} h");
        }
    }

    [Test]
    public void ItWrapsIntoItsLoopFromAnyClock()
    {
        foreach (var t in new[] { 0.0, 599.999, 600.0, 3600.25, -0.5, -1234.0, 3e6 })
        {
            float w = EffectClock.Wrapped(t);
            Assert.That(w, Is.GreaterThanOrEqualTo(0f).And.LessThanOrEqualTo((float)EffectClock.Loop), $"{t}");
            double back = t - Math.Floor(t / EffectClock.Loop) * EffectClock.Loop;
            Assert.That(w, Is.EqualTo(back).Within(1e-3), $"{t}");
        }
    }

    [Test]
    public void ASineMeetsItselfAtTheWrap()
    {
        foreach (var w in Rates)
        {
            double whole = EffectClock.Turns(w);
            Assert.That(Math.Abs(whole - w) / w, Is.LessThan(0.01), $"{w} rad/s moved to {whole}");
            double before = Math.Sin(EffectClock.Wrapped(EffectClock.Loop - 1e-3) * whole + 0.4), after = Math.Sin(EffectClock.Wrapped(EffectClock.Loop + 1e-3) * whole + 0.4);
            Assert.That(after - before, Is.EqualTo(0.0).Within(2e-3 * whole + 1e-4), $"{w} rad/s at the wrap");
        }
    }

    [Test]
    public void TheFlipbookPlaysWholeLoopsOverTheClocksLoop()
    {
        foreach (var fps in new[] { 16.0, 25.6, 51.2, 69.12 })
        {
            double whole = EffectClock.Frames(fps, 64.0);
            double loops = whole * EffectClock.Loop / 64.0;
            Assert.That(loops, Is.EqualTo(Math.Round(loops)).Within(1e-9), $"{fps}");
            Assert.That(Math.Abs(whole - fps) / fps, Is.LessThan(0.01), $"{fps} frames a second moved to {whole}");
        }
    }

    [Test]
    public void ANoiseAlongTimeTilesOverTheLoop()
    {
        foreach (var rate in Cells)
        {
            double whole = EffectClock.Whole(rate);
            double cells = Math.Abs(Math.Round(rate * EffectClock.Loop));
            Assert.That(cells, Is.GreaterThanOrEqualTo(40), $"{rate} cells/s");
            Assert.That(Math.Abs(whole - rate) / rate, Is.LessThan(0.011), $"{rate} cells/s moved to {whole}");
            double Tiled(double cell) => cell - cells * Math.Floor(cell / cells);
            foreach (var at in new[] { 0.3, 17.8, -4.6 })
            {
                double before = at + EffectClock.Wrapped(EffectClock.Loop - 0.01) * whole, after = at + EffectClock.Wrapped(EffectClock.Loop + 0.01) * whole;
                Assert.That(before - cells, Is.EqualTo(after - 0.02 * whole).Within(1e-3 * cells), $"{rate} cells/s from {at}: a whole loop of cells across the wrap");
                Assert.AreEqual(Tiled(Math.Floor(before - cells)), Tiled(Math.Floor(before)), $"{rate} cells/s from {at}: the tiled cell the same a loop on");
            }
        }
    }

    static string Shader(string path, [System.Runtime.CompilerServices.CallerFilePath] string here = "") => System.IO.File.ReadAllText(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(here), "../../unity/Assets/Boat/Scripts", path));

    [TestCase("Land/Shaders/SeaThrown.hlsl", @"\d\)? \* time\b|\btime \* [\d(]")]
    [TestCase("Life/Shaders/Whale.shader", @"\d\)? \* time\b|\btime \* [\d(]")]
    [TestCase("Legend/Drawn/Shaders/BeastHide.hlsl", @"sin\([^()]*_EffectTime \* [0-9]")]
    [TestCase("City/Game/Shaders/DeepBellWater.shader", @"_EffectTime \* (?!EffectRate)")]
    public void WhatTheseMoveByTheClockMeetsItselfAtTheWrap(string file, string jumps)
    {
        var found = System.Text.RegularExpressions.Regex.Match(Shader(file), jumps);
        Assert.That(found.Success, Is.False, $"{file}: {found.Value}");
    }
}
