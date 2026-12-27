using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The smoke and the birds as the far view has them (#1672, FarSights): the smoke on the land where the signs of land put it, as high as they say, the birds over the top; the smoke rising, then lying over downwind, dark by night with a fire at its foot; the birds on their rings by day and down by night; no speck jumping between two looks; the same time and wind the same specks; and off without its switch.
[NonParallelizable]
public class FarSightsTests
{
    static ForestFar.Shape Hill(float top)
    {
        const int n = 41;
        const float half = 400f, step = 20f;
        var s = new ForestFar.Shape { n = n, step = step, verts = new Vector3[n * n], highest = top };
        for (int k = 0; k < n * n; k++)
        {
            float x = -half + k % n * step, z = -half + k / n * step;
            s.verts[k] = new Vector3(x, Mathf.Max(ForestFar.Under, top * (1f - new Vector2(x - 100f, z).magnitude / 300f)), z);
        }
        return s;
    }

    static List<FarSpeck> At(FarSight s, double time, Vector2 wind, float day)
    {
        var specks = new List<FarSpeck>();
        FarSights.At(s, time, wind, day, specks);
        Assert.That(specks.Count, Is.LessThanOrEqualTo(FarSights.Most(s)));
        return specks;
    }

    [Test]
    public void TheWheelOfBirdsIsAsDarkInAGrainOfTrueBirds()
    {
        var birds = FarSights.Birds(Hill(200f), 300f, 3);
        float Dark(List<FarSpeck> specks) => specks.Sum(p => p.radius * p.radius * p.opacity);
        var was = At(birds, 500.0, Vector2.right, 1f);
        TrueSize.On = true;
        try
        {
            var now = At(birds, 500.0, Vector2.right, 1f);
            TestContext.Out.WriteLine($"{was.Count} specks before, {now.Count} now; dark {Dark(was):0} before, {Dark(now):0} now");
            Assert.AreEqual(was.Count + FarSights.Singles, now.Count);
            Assert.That(Dark(now) / Dark(was), Is.InRange(0.8f, 1.3f));
            Assert.IsTrue(now.All(p => p.opacity < 0.1f || p.radius < 0.5f), "nothing dark is larger than a bird");
        }
        finally
        {
            TrueSize.On = false;
        }
    }

    [Test]
    public void OffWithoutItsSwitch() => Assert.That(FarSights.On, Is.False);

    static FarSight Cone() => FarSights.Smoke(new FarSmoke { at = new Vector2(100f, 0f), foot = 100f, top = 1100f, wide = 260f, stormHides = 0.45f, burns = true }, Hill(200f), 400f, 3);

    static FarSight Village() => FarSights.Smoke(new FarSmoke { at = new Vector2(100f, 0f), foot = 20f, top = 260f, wide = 90f, stormHides = 0.45f }, Hill(40f), 400f, 3);

    [Test]
    public void EachStandsOnTheLandWithinItsOwnHeightAndReach()
    {
        FarSight cone = Cone(), village = Village(), birds = FarSights.Birds(Hill(200f), 300f, 3);
        foreach (var s in new[] { cone, village, birds }) Assert.That((new Vector2(s.at.x, s.at.z) - new Vector2(100f, 0f)).magnitude, Is.LessThan(15f), "over the summit");
        Assert.That(cone.at.y + cone.high, Is.EqualTo(1100f).Within(1f), "as tall as the sign says");
        Assert.That(village.at.y + village.high, Is.EqualTo(260f).Within(1f));
        var wind = new Vector2(8f, 0f);
        foreach (var s in new[] { cone, village, birds })
            foreach (var p in At(s, 500.0, wind, 1f))
            {
                Assert.That(p.at.y, Is.InRange(s.at.y - s.wide, FarSights.Top(s) + s.wide));
                Assert.That(new Vector2(p.at.x - s.at.x, p.at.z - s.at.z).magnitude, Is.LessThanOrEqualTo(FarSights.Reaches(s, wind)));
            }
    }

    [Test]
    public void AVillagesSmokeRisesFromItsOwnHearth()
    {
        var hearth = FarSights.Smoke(new FarSmoke { at = new Vector2(103f, 7f), foot = 5.4f, atHearth = true, top = 260f, wide = 90f, crown = new Vector4(94f, -6f, 20f, 11f) }, Hill(40f), 400f, 3);
        Assert.That(hearth.at, Is.EqualTo(new Vector3(103f, 5.4f, 7f)), "and not from the far shape's nearest corner");
        Assert.That(hearth.crown.z, Is.EqualTo(20f));
        var specks = new List<FarSpeck>();
        FarSights.At(hearth, 500.0, new Vector2(4f, 0f), 1f, specks, 350f);
        foreach (var p in specks)
            if (p.at.y < hearth.at.y + 0.5f) Assert.That(p.opacity, Is.LessThan(0.08f), "its foot is soft");
    }

    [Test]
    public void NoSmokeOverTheSeaAndNoneWithoutASign()
    {
        var asked = new FarSmoke { at = new Vector2(-390f, 390f), foot = 20f, top = 260f, wide = 90f };
        Assert.That(FarSights.Smoke(asked, Hill(40f), 400f, 3).at.y, Is.GreaterThanOrEqualTo(IslandFar.DryFrom), "a sign over water stands on the nearest land");
        Assert.That(FarSights.Smoke(default, Hill(40f), 400f, 3).kind, Is.EqualTo(FarSightKind.None));
    }

    [Test]
    public void AStormHidesThemAndAVillagesFiresAreOutByNight()
    {
        Assert.That(FarSights.LeftByStorm(Village(), 0f), Is.EqualTo(1f));
        Assert.That(FarSights.LeftByStorm(Village(), 0.5f), Is.EqualTo(0f));
        Assert.That(At(Village(), 500.0, Vector2.right, 1f).Max(p => p.opacity), Is.GreaterThan(0.2f));
        Assert.That(At(Village(), 500.0, Vector2.right, 0f).Sum(p => p.opacity + p.glow), Is.EqualTo(0f));
        Assert.That(At(Cone(), 500.0, Vector2.right, 0f).Max(p => p.opacity), Is.GreaterThan(0.3f));
    }

    [Test]
    public void TheSmokeLiesOverDownwind()
    {
        var s = Cone();
        var east = At(s, 500.0, new Vector2(8f, 0f), 1f);
        var north = At(s, 500.0, new Vector2(0f, 8f), 1f);
        Assert.That(east.Max(p => p.at.x) - s.at.x, Is.GreaterThan(500f));
        Assert.That(east.Min(p => p.at.x) - s.at.x, Is.GreaterThan(-s.wide));
        Assert.That(north.Max(p => p.at.z) - s.at.z, Is.GreaterThan(500f));
        Assert.That(At(s, 500.0, Vector2.zero, 1f).Max(p => p.at.y), Is.GreaterThan(s.at.y + s.high * 0.8f), "in a calm it still rises");
    }

    [Test]
    public void ByNightTheFootGlowsAndTheBirdsAreDown()
    {
        var smoke = Cone();
        Assert.That(At(smoke, 500.0, Vector2.right, 1f).Max(p => p.glow), Is.EqualTo(0f));
        var night = At(smoke, 500.0, Vector2.right, 0f);
        Assert.That(night.Max(p => p.glow), Is.GreaterThan(0.8f));
        foreach (var p in night)
            if (p.at.y > smoke.at.y + smoke.high * 0.5f) Assert.That(p.glow, Is.EqualTo(0f), "only the foot");
        var birds = FarSights.Birds(Hill(200f), 300f, 3);
        Assert.That(At(birds, 500.0, Vector2.right, 1f).Count, Is.GreaterThanOrEqualTo(FarSights.FewestKnots));
        Assert.That(At(birds, 500.0, Vector2.right, FarSights.DayAt(1f)), Is.Empty);
        Assert.That(FarSights.DayAt(12f), Is.EqualTo(1f));
        Assert.That(FarSights.DayAt(6.2f), Is.InRange(0.2f, 0.8f));
    }

    [Test]
    public void NothingJumpsBetweenTwoLooks()
    {
        var birds = FarSights.Birds(Hill(200f), 300f, 3);
        for (double t = 100000.0; t < 100060.0; t += 0.1)
        {
            List<FarSpeck> a = At(birds, t, Vector2.right, 1f), b = At(birds, t + 0.1, Vector2.right, 1f);
            for (int k = 0; k < a.Count; k++) Assert.That((a[k].at - b[k].at).magnitude, Is.LessThan(12f));
        }
        var smoke = Cone();
        double every = FarSights.Lives(smoke) / FarSights.Puffs, born = every * 1000.0;
        List<FarSpeck> before = At(smoke, born - 0.01, new Vector2(8f, 0f), 1f), after = At(smoke, born + 0.01, new Vector2(8f, 0f), 1f);
        Assert.That(before[0].opacity, Is.LessThan(0.02f), "the oldest puff is gone before it is dropped");
        Assert.That(after[FarSights.Puffs - 1].opacity, Is.LessThan(0.02f), "the newest is not yet there");
        for (int k = 1; k < FarSights.Puffs; k++) Assert.That((before[k].at - after[k - 1].at).magnitude, Is.LessThan(1f));
    }

    [Test]
    public void TheSameTimeAndWindTheSameSpecks()
    {
        var s = Cone();
        Assert.That(At(s, 12345.6, new Vector2(3f, 5f), 0.5f), Is.EqualTo(At(s, 12345.6, new Vector2(3f, 5f), 0.5f)));
    }

    [Test]
    public void ToANearEyeAVillagesSmokeIsCookingSmokeAndNeverGrowsAsOneSailsOut()
    {
        var wind = new Vector2(1f, 0f);
        var specks = new List<FarSpeck>();
        FarSights.At(Village(), 1000.0, wind, 1f, specks, 350f);
        Assert.That(specks, Is.Not.Empty);
        foreach (var p in specks)
        {
            if (p.opacity < 0.01f) continue;
            Assert.That(p.at.y + p.radius, Is.LessThan(Village().at.y + 70f), "gone within some 60 m");
            Assert.That(p.colour.b, Is.GreaterThan(p.colour.r), "blue-grey, never brown");
            Assert.That(p.frays, Is.GreaterThan(0f));
            Assert.That(p.radius, Is.LessThan(p.at.y - Village().at.y < 5f ? 3f : 14f), "thin where it leaves the roofs");
        }
        float before = float.MaxValue;
        for (float away = 400f; away < 30000f; away *= 1.2f)
        {
            FarSights.At(Village(), 1000.0, wind, 1f, specks, away);
            float top = 0f;
            foreach (var p in specks) if (p.opacity > 0.01f) top = Mathf.Max(top, p.at.y + p.radius - Village().at.y);
            Assert.That(top / away, Is.LessThanOrEqualTo(before * 1.001f), $"never larger to the eye as one sails out ({away:0} m)");
            before = top / away;
        }
        FarSights.At(Village(), 1000.0, wind, 1f, specks, 20000f);
        Assert.That(specks.Exists(p => p.at.y - Village().at.y > 100f && p.opacity > 0.02f), "a sign of land far out");
        FarSights.At(Village(), 1000.0, wind, 1f, specks, 20f);
        Assert.That(specks.Exists(p => p.opacity > 0f), Is.False, "under it the village's own smoke is enough");
    }

    [Test]
    public void AMountainThatBurnsSmokesTheSameNearAndFar()
    {
        var near = new List<FarSpeck>();
        var far = new List<FarSpeck>();
        FarSights.At(Cone(), 1000.0, Vector2.right * 5f, 1f, near, 350f);
        FarSights.At(Cone(), 1000.0, Vector2.right * 5f, 1f, far, 20000f);
        Assert.That(near, Is.EqualTo(far));
        Assert.That(near.Count, Is.LessThanOrEqualTo(FarSights.Most(Cone())));
    }
}
