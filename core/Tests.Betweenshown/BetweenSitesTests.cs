using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Where the coal's beach and the mast's grove are found on the home island: dry, off the village, the grove's way clear between trunks on both sides, and the same every time.
public class BetweenSitesTests
{
    [Test]
    public void HomeHasABeachForTheCoalAndAGroveForTheMast([NUnit.Framework.Values(1, 2, 3)] int seed)
    {
        var plan = IslandPlan.Home(seed);
        var s = HomeSites.AtHome(seed);
        TestContext.Out?.WriteLine($"seed {seed}: village {plan.village}, coal {s.coal} {s.fire} to {s.beacon}; grove {s.grove} {s.mast} to {s.crutches}, {s.palms.Count} palms");
        Assert.That((s.coal, s.grove), Is.EqualTo((true, true)));
        Assert.That(new Vector2(s.beacon.x - s.fire.x, s.beacon.z - s.fire.z).magnitude, Is.EqualTo(BetweenSites.CoalWay).Within(0.01f));
        Assert.That(s.palms.Count, Is.EqualTo(s.nuts.Count).And.InRange(BetweenSites.FewestPalms, BetweenSites.MostPalms));
        foreach (var p in s.palms) Assert.That(LongCarry.Nearest(s.mast, s.crutches, p).off.magnitude, Is.GreaterThan(BetweenSites.Clear * 0.99f).And.LessThan(BetweenSites.Close));
        foreach (var k in HomeSites.TrunksOf(plan, seed)) Assert.That(k.foot.y, Is.EqualTo(plan.Height(new Vector2(k.foot.x, k.foot.z))).Within(0.5f), "a trunk stands on the ground, not off the shore");
        for (float t = 0f; t <= 1f; t += 0.05f)
            foreach (var p in new[] { Vector3.Lerp(s.fire, s.beacon, t), Vector3.Lerp(s.mast, s.crutches, t) })
            {
                var xz = new Vector2(p.x, p.z);
                Assert.That(plan.Height(xz), Is.GreaterThan(0.5f));
                Assert.That(PalmGroves.InTheWay(plan, xz), Is.False);
            }
        var again = HomeSites.AtHome(seed);
        Assert.That((again.fire, again.mast, again.crutches), Is.EqualTo((s.fire, s.mast, s.crutches)));
    }

    [Test]
    public void ItIsOffUntilAskedFor() => Assert.That(BetweenSwitch.On, Is.False);

    [Test]
    public void ABareRockHasNeither()
    {
        var s = BetweenSites.On(Vector2.zero, _ => 30f, _ => false, new List<BetweenSites.Trunk>());
        Assert.That((s.coal, s.grove, s.palms.Count), Is.EqualTo((false, false, 0)));
    }
}
