// The village's huts (B234, HutPlan): on twenty seeds every hut is as big as the user asked (6.5 to 8 m across, the wall 2.3 to 2.6 m, the eaves 2.1 m or more, the peak 5 to 6 m), its inner edge where the smaller huts' was, no two roofs touching, the doorway tall enough to walk in, inside is within the wall and under the roof, on raised ground too, and the hill path leaves the clearing between two huts (HillPath), never through one.
using NUnit.Framework;
using UnityEngine;

public class HutTests
{
    [Test]
    public void TheHutsAreAsBigAsAsked()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var huts = new HutPlan.Hut[HutPlan.Huts];
            for (int i = 0; i < HutPlan.Huts; i++)
            {
                var h = huts[i] = HutPlan.Of(seed, Vector3.zero, 30f, i);
                if (seed == 1) TestContext.Out?.WriteLine($"hut {i}: {h.Across:0.00} m across, wall {h.wall:0.00}, eaves {h.eaves:0.00}, peak {h.peak:0.00}, its middle {h.middle.magnitude:0.00} m from the fire");
                Assert.That(h.Across, Is.InRange(6.5f, 8f));
                Assert.That(h.wall, Is.InRange(2.3f, 2.6f));
                Assert.That(h.eaves, Is.GreaterThanOrEqualTo(2.1f));
                Assert.That(h.peak, Is.InRange(5f, 6f));
                float wasInner = HutPlan.RingWas + HutPlan.Hash(seed, i + 20) * 1.2f - Mathf.Lerp(2.1f, 2.7f, HutPlan.Hash(seed, i));
                Assert.AreEqual(wasInner, h.middle.magnitude - h.r, 1e-4f, "the clearing as it was");
            }
            for (int i = 0; i + 1 < HutPlan.Huts; i++)
                Assert.That((huts[i].middle - huts[i + 1].middle).magnitude, Is.GreaterThan(huts[i].RoofReach + huts[i + 1].RoofReach), $"seed {seed}: roofs {i} and {i + 1} apart");
        }
        Assert.That(HutPlan.DoorHigh, Is.GreaterThanOrEqualTo(1.85f));
    }

    [Test]
    public void InsideIsWithinTheWall()
    {
        var h = HutPlan.Of(1, new Vector3(100f, 3f, 300f), 0f, 2);
        Assert.IsTrue(HutPlan.Inside(h, h.middle + Vector3.up * 1.6f));
        Assert.IsTrue(HutPlan.Inside(h, Vector3.Lerp(h.middle, h.Door, 0.8f) + Vector3.up * 1.6f));
        Assert.IsFalse(HutPlan.Inside(h, h.Door + (h.Door - h.middle).normalized * 0.5f + Vector3.up * 1.6f));
        Assert.IsFalse(HutPlan.Inside(h, h.middle + Vector3.up * 7f));
        Assert.IsTrue(HutPlan.Inside(h, h.middle + Vector3.up * (h.peak - 0.2f)), "under the peak of a hut on raised ground");
        Assert.IsFalse(HutPlan.Inside(h, h.middle + Vector3.up * (h.peak + 0.2f)), "over its peak");
        Assert.That(HutPlan.Panels(h.r), Is.GreaterThan(12));
    }

    [Test]
    public void TheHillPathLeavesTheClearingBetweenTwoHuts()
    {
        int paths = 0;
        for (int seed = 1; seed <= 12; seed++)
        {
            var plan = IslandPlan.Home(seed);
            if (plan.path == null) continue;
            paths++;
            var middle = new Vector3(plan.village.x, 0f, plan.village.y);
            float facing = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg;
            for (int i = 0; i < HutPlan.Huts; i++)
            {
                var h = HutPlan.Of(seed, middle, facing, i);
                float nearest = float.MaxValue;
                foreach (var p in plan.path.points) nearest = Mathf.Min(nearest, new Vector2(p.x - h.middle.x, p.z - h.middle.z).magnitude);
                Assert.That(nearest, Is.GreaterThan(h.r + HutPlan.WallSolid), $"seed {seed}: the hill path {nearest:0.0} m from hut {i}'s middle");
            }
        }
        Assert.That(paths, Is.GreaterThan(3));
    }
}
