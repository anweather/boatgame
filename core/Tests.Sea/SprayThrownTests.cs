// The spray, the spray clouds and the wind lines as plain sums (R47, SprayFlecks, SprayCloudsThrown, WindLinesFlight, out of Spray, SprayClouds and WindLines): every speck from a fixed scatter, none off the crests in a calm and torn streaks in a gale, rain owed by the second, a cloud of spray off each crest breaking hard enough, the wind lines launched by the wind and dying with age.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SprayThrownTests
{
    sealed class FlatSea : ISprayedSea
    {
        public float height, breaking;
        public float Gust(Vector3 at) => 1f;
        public float UndrawnHeight(Vector3 at) => 0f;

        public void SampleMany(Vector3[] places, int n, float[] h, Vector3[] velocity)
        {
            for (int i = 0; i < n; i++) { h[i] = height; velocity[i] = Vector3.zero; }
        }

        public void BreakingMany(Vector3[] at, int n, float[] into)
        {
            for (int i = 0; i < n; i++) into[i] = breaking;
        }
    }

    sealed class Drawn : ISprayDrawn
    {
        public readonly List<(int system, Vector3 at, float rotation)> specks = new();
        public readonly List<(int system, float life, float size, float alpha)> looks = new();
        public void Emit(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation)
        {
            specks.Add((system, at, rotation));
            looks.Add((system, life, size, alpha));
        }

        public int Of(int system) => specks.FindAll(s => s.system == system).Count;
    }

    [Test]
    public void TheScatterIsFixedAndNeverZero()
    {
        var a = new SprayScatter(SprayScatter.StillScatter(2400.0, new Vector3(1f, 2f, 3f)));
        var b = new SprayScatter(SprayScatter.StillScatter(2400.0, new Vector3(1f, 2f, 3f)));
        for (int i = 0; i < 100; i++)
        {
            float x = a.Next();
            Assert.That(b.Next(), Is.EqualTo(x));
            Assert.That(x, Is.InRange(0f, 1f));
        }
        Assert.That(SprayScatter.StillScatter(0.0, Vector3.zero), Is.Not.EqualTo(0u));
    }

    [Test]
    public void ACalmThrowsNothingOffTheCrestsAndAGaleTearsIt()
    {
        var sea = new FlatSea { height = 5f };
        var calm = new Drawn();
        var flecks = new SprayFlecks();
        flecks.Crests(sea, calm, 0f, Vector3.zero, Vector3.zero, 1f, 1f, 1f / 60f);
        Assert.That(calm.specks, Is.Empty);
        var gale = new Drawn();
        for (int i = 0; i < 30; i++) flecks.Crests(sea, gale, 0f, Vector3.zero, new Vector3(20f, 0f, 0f), 5.5f, 4f, 1f / 60f);
        Assert.That(gale.Of(SprayFlecks.Torn), Is.GreaterThan(0), "a gale tears its spray");
        Assert.That(gale.Of(SprayFlecks.Drift), Is.GreaterThan(0), "and blows spindrift");
        Assert.That(gale.Of(SprayFlecks.Mist), Is.GreaterThan(0), "and a mist far off");
    }

    [Test]
    public void TornSprayIsSmallDropsAndThinRagsSoonGone()
    {
        var sea = new FlatSea { height = 5f };
        var torn = new Drawn();
        var flecks = new SprayFlecks { tornNear = true };
        for (int i = 0; i < 60; i++) flecks.Crests(sea, torn, 0f, Vector3.zero, new Vector3(12f, 0f, 0f), 3.4f, 1.3f, 1f / 60f);
        Assert.That(torn.Of(SprayFlecks.Torn), Is.GreaterThan(0), "drops off the crests near the eye");
        Assert.That(torn.Of(SprayFlecks.Mist), Is.GreaterThan(0), "rags blown off the ones farther off");
        foreach (var (system, life, size, _) in torn.looks)
        {
            Assert.That(life, Is.LessThanOrEqualTo(1.1f));
            Assert.That(size, Is.LessThan(system == SprayFlecks.Torn ? 0.04f : system == SprayFlecks.Spray ? 0.51f : 0.91f));
        }
    }

    [Test]
    public void ABowsSprayIsTornTooOnlyWhenAsked()
    {
        var plain = new Drawn();
        new SprayFlecks().Thrown(plain, Vector3.zero, Vector3.up, 1f, 0.5f, 0.5f);
        Assert.That(plain.looks, Is.EqualTo(new[] { (SprayFlecks.Spray, 1f, 0.5f, 0.5f) }));
        var torn = new Drawn();
        new SprayFlecks { tornNear = true }.Thrown(torn, Vector3.zero, Vector3.up, 1f, 0.5f, 0.5f);
        Assert.That(torn.Of(SprayFlecks.Torn), Is.GreaterThanOrEqualTo(SprayTorn.DropsLeast));
    }

    [Test]
    public void RainIsOwedBySecondAndASheetPastAHeavyFall()
    {
        var drawn = new Drawn();
        var flecks = new SprayFlecks();
        var fall = SprayFlecks.RainFall(Vector3.zero, 0f);
        Assert.That(fall, Is.EqualTo(Vector3.down * 11f));
        flecks.Rain(drawn, Vector3.zero, fall, 1f, 3000f, 0.1f);
        Assert.That(drawn.Of(SprayFlecks.Drops), Is.EqualTo(300));
        Assert.That(drawn.Of(SprayFlecks.Sheets), Is.EqualTo(4));
        Assert.That(SprayFlecks.Falling(1f, 1f), Is.EqualTo(1f));
        Assert.That(SprayFlecks.Falling(1f, 3f), Is.EqualTo(2.2f));
    }

    [Test]
    public void ACrestBreakingHardEnoughThrowsACloud()
    {
        var thrown = new SprayCloudsThrown();
        var quiet = new Drawn();
        thrown.Crests(new FlatSea { breaking = 0.1f }, quiet, Vector3.zero, Vector3.right * 20f, 6f, 5f, 1f / 60f);
        Assert.That(quiet.specks, Is.Empty);
        var breaking = new Drawn();
        thrown.Crests(new FlatSea { breaking = 0.8f }, breaking, Vector3.zero, Vector3.right * 20f, 6f, 5f, 1f / 60f);
        Assert.That(breaking.Of(SprayCloudsThrown.Clouds), Is.GreaterThan(0));
        Assert.That(breaking.specks.TrueForAll(s => s.rotation >= 0f && s.rotation < 360f));
        Assert.That(SprayCloudsThrown.Gale(4.5f, 3.5f, 5.5f), Is.EqualTo(0.5f));
        Assert.That(SprayCloudsThrown.PlumeHeight(2f, 30f), Is.EqualTo(22f));
        thrown.Cliffs(new FlatSea(), breaking, 0f, Vector3.zero, Vector3.zero, 0.5f, 0.0);
    }

    [Test]
    public void TheWindLaunchesLinesAndAgeEndsThem()
    {
        var flight = new WindLinesFlight();
        flight.NewLines(30);
        float calm = flight.Launches(Vector3.zero, new Vector3(1f, 0f, 0f), 10f, 30, 1.5f, 16f, 45f);
        Assert.That(calm, Is.EqualTo(0f));
        Assert.That(flight.Living, Is.EqualTo(0));
        float share = flight.Launches(Vector3.zero, new Vector3(16f, 0f, 0f), 10f, 30, 1.5f, 16f, 45f);
        Assert.That(share, Is.EqualTo(1f));
        Assert.That(flight.Living, Is.EqualTo(30));
        flight.Places(Vector3.zero);
        var line = flight.lines[0];
        float fade = WindLinesFlight.Fly(line, new Vector3(16f, 3f, 0f), 0f, 0.5f, Vector3.zero, 0.7f, 0.45f, 45f);
        Assert.That(fade, Is.InRange(0f, 1f));
        Assert.That(line.laid, Is.EqualTo(1));
        Assert.That(line.trail[0].y, Is.GreaterThan(0f));
        Assert.That(WindLinesFlight.Dies(line, Vector3.zero, 10f, 45f), Is.True);
        Assert.That(line.alive, Is.False);
        flight.LayFrom(5u);
        Assert.That(flight.Living, Is.EqualTo(0));
    }
}
