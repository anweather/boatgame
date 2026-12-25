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

    static (int host, int friend, float litres) StruckFarFromTheHost(float by)
    {
        Patches hosts = BoatPatches.Ship(), friends = BoatPatches.Ship();
        var host = new HostPatchShare(hosts, true);
        var friend = new HostPatchShare(friends, false);
        friend.Take(host.ForJoiner());
        var harm = new FireHarm(friends, null);
        var over = new SeaOverHoles(friends, BoatFire.HullOf(friends));
        var bilge = new Bilge(BoatDesign.Ship, BoatFireTests.WaterOf(BoatDesign.Ship));
        var contact = new Vector3(ShipPlan.Lines.beam * 0.5f, ShipPlan.Waterline - 0.8f, ShipPlan.Lines.length * 0.3f);
        BoatPatches.Holed(hosts, contact, Bilge.HoledBy(by));
        for (int i = 0; i < 60; i++)
        {
            hosts.Step(0);
            if (host.Due() is { } sent) friend.Take(sent);
        }
        over.Ask(0.0, harm.Harms, p => p, (at, n, into) => { for (int k = 0; k < n; k++) into[k] = ShipPlan.Waterline; });
        harm.Watch();
        harm.Seen(true, bilge, over);
        harm.Seen(true, bilge, over);
        return (Broken(hosts), Broken(friends), bilge.holed);
    }

    static int Broken(Patches set)
    {
        int broken = 0;
        foreach (int i in BoatFire.HullOf(set)) if (set.Broken(i)) broken++;
        return broken;
    }

    [Test]
    public void AFriendSailingHerFarOffFloodsAndEveryoneSeesTheHole()
    {
        var (host, friend, litres) = StruckFarFromTheHost(6.5f);
        TestContext.Out?.WriteLine($"struck at 6.5 m/s: broken {host} on the host's machine, {friend} on the friend's who runs her, {litres:0.00} L/s into her bilge there");
        Assert.AreEqual(3, host);
        Assert.AreEqual(3, friend);
        Assert.Greater(litres, 10f);
    }

    [Test]
    public void AMachineThatDoesNotRunHerPoursNothingIn()
    {
        var set = BoatPatches.Ship();
        BoatPatches.Holed(set, new Vector3(ShipPlan.Lines.beam * 0.5f, ShipPlan.Waterline - 0.8f, 0f), Bilge.HoledBy(6.5f));
        var harm = new FireHarm(set, null);
        var over = new SeaOverHoles(set, BoatFire.HullOf(set));
        over.Ask(0.0, harm.Harms, p => p, (at, n, into) => { for (int k = 0; k < n; k++) into[k] = ShipPlan.Waterline; });
        var bilge = new Bilge(BoatDesign.Ship, BoatFireTests.WaterOf(BoatDesign.Ship));
        harm.Seen(false, bilge, over);
        Assert.AreEqual(0f, bilge.holed);
    }
}
