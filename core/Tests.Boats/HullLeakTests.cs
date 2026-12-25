// A broken hull patch leaks by itself (B373): the ship's patch nearest 1 m under her waterline leaks a whole patch's hole, the one nearest 1 m over it nothing until her heel puts it under, and the leak given to her bilge is taken back when the sea leaves it.
using NUnit.Framework;
using UnityEngine;

public class HullLeakTests
{
    static int Nearest(Patches set, int[] hull, float y)
    {
        int best = -1;
        float d = float.MaxValue;
        foreach (int i in hull)
        {
            var p = set.PlaceOf(i);
            float e = Mathf.Abs(p.y - y) + Mathf.Abs(p.z) * 0.01f;
            if (e < d && p.x > 0f)
            {
                d = e;
                best = i;
            }
        }
        return best;
    }

    [Test]
    public void ADeckedHullTakesBelowNoMoreThanItsHatchPassesAndAnOpenOneTakesItAll()
    {
        TestContext.Out?.WriteLine($"the hatch's coaming {Bilge.HatchRim:0.00} m, below at most {Bilge.HatchTakesMost:0.00} m3/s");
        Assert.That(Bilge.HatchTakesMost, Is.InRange(3f, 10f));
        Assert.That(Bilge.Below(1f, true), Is.EqualTo(1f));
        Assert.That(Bilge.Below(40f, true), Is.EqualTo(Bilge.HatchTakesMost));
        Assert.That(Bilge.Below(40f, false), Is.EqualTo(40f));
    }

    [Test]
    public void APatchBrokenUnderHerWaterlineLeaksAndOneOverItOnlyWhenHeeledUnder()
    {
        var set = BoatPatches.Ship();
        var hull = BoatFire.HullOf(set);
        var bilge = new Bilge(BoatDesign.Ship, BoatFireTests.WaterOf(BoatDesign.Ship));
        float waterline = ShipPlan.Waterline;
        int below = Nearest(set, hull, waterline - 1f), above = Nearest(set, hull, waterline + 1f);
        System.Func<Vector3, float> level = p => waterline;

        set.Break(below);
        var (_, leaksBelow, litresBelow) = BoatFire.Leak(set, hull, set.Broken, level);
        BoatFire.Give(bilge, litresBelow);
        TestContext.Out?.WriteLine($"broken {set.PlaceOf(below).y - waterline:+0.00;-0.00} m from her waterline: {leaksBelow} leaking, {litresBelow:0.00} L/s, her bilge holed {bilge.holed:0.00} L/s");
        Assert.AreEqual(1, leaksBelow);
        Assert.That(litresBelow, Is.EqualTo(Bilge.HoledBy(BoatFire.HoleIsABlowOf)).Within(0.01f), "a whole patch under the sea leaks a whole patch's hole");
        Assert.That(bilge.holed, Is.EqualTo(litresBelow).Within(1e-4f));

        set.Break(above);
        var (holes, leaks, litres) = BoatFire.Leak(set, hull, set.Broken, level);
        BoatFire.Give(bilge, litres);
        TestContext.Out?.WriteLine($"and broken {set.PlaceOf(above).y - waterline:+0.00;-0.00} m from it: {holes} broken, {leaks} leaking, {litres:0.00} L/s");
        Assert.AreEqual(2, holes);
        Assert.AreEqual(1, leaks, "the patch over the sea does not leak upright");
        Assert.That(litres, Is.EqualTo(litresBelow).Within(1e-4f));

        var heeled = BoatFire.StillSea(waterline, 25f);
        var (_, leaksHeeled, litresHeeled) = BoatFire.Leak(set, hull, set.Broken, heeled);
        BoatFire.Give(bilge, litresHeeled);
        TestContext.Out?.WriteLine($"heeled 25 degrees onto them: {leaksHeeled} leaking, {litresHeeled:0.00} L/s, her bilge holed {bilge.holed:0.00} L/s");
        Assert.AreEqual(2, leaksHeeled, "heeled onto it the patch over her waterline goes under and leaks");
        Assert.That(litresHeeled, Is.GreaterThan(litres));

        BoatFire.Give(bilge, 0f);
        Assert.That(bilge.holed, Is.EqualTo(0f).Within(1e-4f), "out of the sea again it gives back what it gave");
    }
}
