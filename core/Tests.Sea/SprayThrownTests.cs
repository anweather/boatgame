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
        public float UndrawnMost(Vector3 eye, float within) => 0f;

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
        public readonly List<(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation)> specks = new();
        public readonly List<(int system, float life, float size, float alpha)> looks = new();
        public void Emit(int system, Vector3 at, Vector3 velocity, float life, float size, float alpha, float rotation)
        {
            specks.Add((system, at, velocity, life, size, alpha, rotation));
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

    sealed class RoughSea : ISprayedSea
    {
        readonly SeaWaves waves = new();
        readonly OpenSea open;
        readonly bool boundKnown;
        public int summed;

        public RoughSea(float strength, bool boundKnown)
        {
            this.boundKnown = boundKnown;
            waves.Build(1, SeaWaves.WithFarSwell(new SeaWeather { windStrength = strength, windToward = new Vector2(0.6f, 0.8f) }, 1, 0.0, 1f));
            open = new OpenSea(waves);
        }

        public float Hs => waves.SignificantHeight;
        public void At(double time) => waves.Advance(time, 0.0, 0.0);
        static float SpacingOut(float r) => SeaRings.Spacing(r, 0.5f, 48f, 1.07f, 3f);
        public float Gust(Vector3 at) => 1f;

        public float UndrawnHeight(Vector3 at)
        {
            summed++;
            return SeaPublished.Undrawn(waves, SpacingOut(Mathf.Max(Mathf.Abs(at.x), Mathf.Abs(at.z))), at.x, at.z);
        }

        public float UndrawnMost(Vector3 eye, float within) =>
            boundKnown ? SeaPublished.UndrawnMost(waves, SpacingOut(Mathf.Max(Mathf.Abs(eye.x), Mathf.Abs(eye.z)) + within)) : float.PositiveInfinity;

        public void SampleMany(Vector3[] places, int n, float[] h, Vector3[] velocity) => open.SampleMany(places, n, h, velocity);
        public void BreakingMany(Vector3[] at, int n, float[] into) { }
    }

    [TestCase(4.6f), TestCase(5.2f), TestCase(6f)]
    public void EverySpeckIsAsItWasThoughFewSpotsSumTheSmallWaves(float strength)
    {
        RoughSea all = new(strength, false), few = new(strength, true);
        SprayFlecks was = new(), now = new();
        Drawn before = new(), after = new();
        var eye = new Vector3(4f, 3f, -7f);
        for (int frame = 0; frame < 300; frame++)
        {
            all.At(frame / 60.0);
            few.At(frame / 60.0);
            was.Crests(all, before, 0f, eye, new Vector3(18f, 0f, 9f), strength, all.Hs, 1f / 60f);
            now.Crests(few, after, 0f, eye, new Vector3(18f, 0f, 9f), strength, few.Hs, 1f / 60f);
        }
        TestContext.Out?.WriteLine($"strength {strength}: {before.specks.Count} specks, the same; the small waves summed at {few.summed} spots of {all.summed}");
        Assert.That(before.specks, Is.Not.Empty);
        Assert.That(after.specks, Is.EqualTo(before.specks));
        Assert.That(few.summed, Is.LessThan(all.summed));
    }

    static float ShareMoved(bool laid)
    {
        RoughSea one = new(4.6f, true), other = new(4.6002f, true);
        Drawn first = new(), second = new();
        foreach (var (sea, drawn, strength) in new[] { (one, first, 4.6f), (other, second, 4.6002f) })
        {
            var flecks = new SprayFlecks { tornNear = true };
            if (laid) flecks.LaidFrom(77u);
            sea.At(3.0);
            for (int step = 0; step < 60; step++) flecks.Crests(sea, drawn, 0f, new Vector3(4f, 3f, -7f), new Vector3(18f, 0f, 9f), strength, sea.Hs, 0.05f);
        }
        int near = 0;
        foreach (var a in first.specks) if (second.specks.Exists(b => (b.at - a.at).sqrMagnitude < 0.01f)) near++;
        Assert.That(first.specks.Count, Is.GreaterThan(200));
        return 1f - near / (float)first.specks.Count;
    }

    [Test]
    public void LaidStillASeaAHairOtherwiseMovesNoSpeckButThoseOnItsEdge()
    {
        float laid = ShareMoved(true), running = ShareMoved(false);
        TestContext.Out?.WriteLine($"of the specks {laid:P1} lie elsewhere in a sea a hair stronger when they are laid still, {running:P1} when they run on");
        Assert.That(laid, Is.LessThan(0.03f));
        Assert.That(running, Is.GreaterThan(0.2f), "one crest more or less moves every speck thrown after it");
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
    public void ACliffsSprayGrowsWithTheSeaAndIsWholeInAGale()
    {
        var thrown = new SprayCloudsThrown();
        Assert.That(SprayCloudsThrown.Rough(thrown.plumeSea, thrown.plumeSea), Is.Zero);
        Assert.That(SprayCloudsThrown.Rough(1.6f, thrown.plumeSea), Is.LessThan(0.2f), "a fair day's swell");
        Assert.That(SprayCloudsThrown.Rough(SprayCloudsThrown.PlumeWhole, thrown.plumeSea), Is.EqualTo(1f));
        Assert.That(SprayCloudsThrown.PlumeHeight(1.5f, 40f) * SprayCloudsThrown.FairHigh, Is.LessThan(4f), "no higher than a house on a fair day");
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

    [TestCase(3f), TestCase(6f), TestCase(9f), TestCase(14f)]
    public void NoWindLineIsDrawnAcrossTheSky(float blows)
    {
        const float Reach = 45f, Step = 1f / 60f;
        var flight = new WindLinesFlight();
        flight.NewLines(30);
        Vector3 eye = new(0f, 2.6f, 0f), wind = new(blows, 0f, 0f);
        int shown = 0;
        for (int k = 0; k < 60 * 60; k++)
        {
            flight.Launches(eye, wind, Step, 30, 1.5f, 16f, Reach);
            foreach (var l in flight.lines)
            {
                if (!l.alive || WindLinesFlight.Dies(l, eye, Step, Reach)) continue;
                float fade = WindLinesFlight.Fly(l, wind, 0f, Step, eye, 0.7f, 0.45f, Reach);
                if (l.laid < WindLinesFlight.Points || fade < 0.02f) continue;
                shown++;
                Assert.That(Vector3.Angle(l.trail[0] - eye, l.trail[l.laid - 1] - eye), Is.LessThan(WindLinesFlight.LongestSeen));
                foreach (var p in l.trail) Assert.That(90f - Vector3.Angle(Vector3.up, p - eye), Is.LessThan(WindLinesFlight.HighestSeen));
            }
        }
        TestContext.Out?.WriteLine($"WIND LINES at {blows} m/s: {shown / 3600f:0.0} seen at once, low over the water");
        Assert.That(shown, Is.GreaterThan(0), "the wind is still to be seen");
    }
}
