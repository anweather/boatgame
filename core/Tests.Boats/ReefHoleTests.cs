// A reef or rock strike on the ship breaks her hull's patches nearest where she struck (B495, #1267), as the iceberg does: so the hole is drawn and leaks where it is, and a harder strike breaks more.
using NUnit.Framework;
using UnityEngine;

public class ReefHoleTests
{
    [Test]
    public void AStrikeBreaksTheHullPatchesNearestTheContactAndLeaksThere()
    {
        var set = BoatPatches.Ship();
        var hull = BoatFire.HullOf(set);
        var contact = new Vector3(ShipPlan.Lines.beam * 0.5f, ShipPlan.Waterline - 0.8f, ShipPlan.Lines.length * 0.3f);
        int broken = BoatPatches.Holed(set, contact, Bilge.HoledBy(6.5f));
        Assert.AreEqual(3, broken);
        float farthestBroken = 0f, nearestWhole = float.MaxValue;
        foreach (int i in hull)
        {
            float d = (set.PlaceOf(i) - contact).magnitude;
            if (set.Broken(i)) farthestBroken = Mathf.Max(farthestBroken, d);
            else nearestWhole = Mathf.Min(nearestWhole, d);
        }
        TestContext.Out?.WriteLine($"broken {broken}, the farthest {farthestBroken:0.00} m from the contact, the nearest whole {nearestWhole:0.00} m");
        Assert.LessOrEqual(farthestBroken, nearestWhole);
        var (_, leaks, litres) = BoatFire.Leak(set, hull, set.Broken, p => ShipPlan.Waterline);
        Assert.AreEqual(3, leaks, "all three under her waterline leak");
        float one = Bilge.HoledBy(BoatFire.HoleIsABlowOf);
        Assert.That(litres, Is.InRange(2.5f * one, 3f * one + 0.01f), "three patches' holes, less where one is near her waterline");
    }

    [Test]
    public void AScrapeBreaksNothingAndAHarderStrikeBreaksMore()
    {
        var contact = new Vector3(ShipPlan.Lines.beam * 0.5f, ShipPlan.Waterline - 0.8f, 0f);
        Assert.AreEqual(0, BoatPatches.Holed(BoatPatches.Ship(), contact, Bilge.HoledBy(2.5f)));
        Assert.Less(BoatPatches.Holed(BoatPatches.Ship(), contact, Bilge.HoledBy(5f)), BoatPatches.Holed(BoatPatches.Ship(), contact, Bilge.HoledBy(8f)));
    }

    [Test]
    public void TheShareIsTheBergsOwn()
    {
        foreach (float by in new[] { 3f, 5f, 6.5f, 8f })
            Assert.AreEqual(Iceberg.BrokenPatches(Bilge.HoledBy(by), Bilge.HoledBy(BoatFire.HoleIsABlowOf)), BoatPatches.BrokenBy(Bilge.HoledBy(by)), $"at {by} m/s");
    }
}
