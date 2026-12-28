// Fifty clumsy visitors through each of the three cities (brief 436, core/Islands/Visitors): along walls, backwards, hopping, off every edge, into corners, each by its own seed, on what the game's body meets there; red when one is held fast, goes through something or comes where there is no way on or back. And the three traps they found first, each by itself; and who is wedged where nothing was mended is set free by the one rule (People/SetFree).
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class VisitorsTests
{
    const int Fifty = 50;
    const float Near = 2f;

    static readonly string[] Wrong = { "stuck", Visitor.SetFreeKind, "no way back", "went through", "inside something", "out of the place", "in rock or a wall", "let go where there is no air", "the hand does not come to air" };

    static readonly Lazy<VisitorsCity> clouds = new(() => VisitorsCity.Of(VisitorsCity.Clouds)), cave = new(() => VisitorsCity.Of(VisitorsCity.Cave));

    static readonly Vector3[] Crevices = { new(146.5f, 101.4f, 131.4f), new(183.6f, 157.7f, 186.1f), new(132.7f, 98f, 113.4f), new(188.4f, 154.6f, 177.9f), new(181.1f, 141.8f, 164.2f), new(299.3f, 164.1f, 297.6f) };

    static readonly Vector3 SetFreeFrom = new(75.2f, 2.6f, -51.3f);

    static void Free(IEnumerable<VisitorFound> found, params Vector3[] known)
    {
        var all = found.ToList();
        foreach (var kind in all.GroupBy(f => f.kind)) TestContext.Out?.WriteLine($"{kind.Key}: {kind.Count()}");
        var held = all.Where(f => Wrong.Contains(f.kind) && !known.Any(k => (k - f.at).magnitude < Near)).ToList();
        Assert.IsEmpty(held.Select(f => f.ToString()), "dotnet run --project core/Islands -c Release -- visitors again <city> <folder> <seed> <second> goes there again");
    }

    [Test]
    public void FiftyVisitorsComeFreeThroughTheCityAboveTheClouds() => Free(VisitorsTool.Sent(clouds.Value, Fifty, 240f).SelectMany(v => v.found), Crevices);

    [Test]
    public void FiftyVisitorsComeFreeThroughTheCityInTheCave() => Free(VisitorsTool.Sent(cave.Value, Fifty, 400f).SelectMany(v => v.found), SetFreeFrom);

    [Test]
    public void FiftyVisitorsComeFreeThroughTheWaysIntoTheCave() => Free(VisitorsTool.InTheWays(Fifty, 90f).SelectMany(v => v.found));

    [Test]
    public void FiftyVisitorsComeFreeThroughTheCityUnderTheSea()
    {
        string file = Path.Combine(Path.GetTempPath(), $"deep-{Guid.NewGuid():N}.town");
        try
        {
            Free(VisitorsTool.Swam(VisitorsTool.Deep(file), Fifty, 900f).SelectMany(v => v.found));
        }
        finally
        {
            File.Delete(file);
        }
    }

    static void SetFree(VisitorsCity city, int seed, float second)
    {
        var v = new Visitor(city, seed) { setBackFrom = second - 10f };
        v.Goes(second + 12f);
        Assert.IsTrue(v.freedAfter.Any(), $"seed {seed} second {second}: {string.Join("; ", v.found.Where(f => f.second > second - 20f))}");
        TestContext.Out?.WriteLine(v.found.First(f => f.kind == Visitor.SetFreeKind).ToString());
        Assert.That(v.freedAfter[0], Is.InRange(HeldFast.TriesFor, 16f));
        Assert.IsFalse(v.found.Any(f => f.second > second && f.kind.StartsWith("stuck")));
    }

    [TestCase(197, 610f)]
    [TestCase(10, 796f)]
    [TestCase(15, 666f)]
    [TestCase(10, 1517f)]
    [TestCase(19, 1431f)]
    [TestCase(5, 1564f)]
    [TestCase(24, 2851f)]
    [TestCase(133, 2544f)]
    public void WhoIsWedgedAboveTheCloudsIsSetFree(int seed, float second) => SetFree(clouds.Value, seed, second);

    [TestCase(18, 1554f)]
    [TestCase(227, 494f)]
    [TestCase(85, 426f)]
    [TestCase(59, 1605f)]
    [TestCase(107, 1498f)]
    [TestCase(154, 2386f)]
    [TestCase(198, 2266f)]
    public void WhoIsWedgedInTheCaveIsSetFree(int seed, float second) => SetFree(cave.Value, seed, second);

    [Test]
    public void NobodyIsSetBackWhoCameHalfAMetreInTheLastTenSeconds()
    {
        foreach (var city in new[] { clouds.Value, cave.Value })
            foreach (var v in VisitorsTool.Sent(city, Fifty, 240f, 100))
                foreach (float after in v.freedAfter) Assert.GreaterOrEqual(after, HeldFast.TriesFor);
    }

    [Test]
    public void NobodyFallsBetweenTheHouseAndTheBoardsByTheLiftsHead()
    {
        var near = new VisitorSkin.Near(clouds.Value.skin);
        for (float x = 146.25f; x < 147.2f; x += 0.05f)
            for (float z = 88.55f; z < 90.9f; z += 0.05f)
            {
                float shut = new[] { near.Floor(new Vector3(x, 4.6f, z), 4f), near.Floor(new Vector3(x + 0.13f, 4.6f, z), 4f), near.Floor(new Vector3(x, 4.6f, z + 0.13f), 4f) }.Min();
                Assert.Less(shut, 0.9f, $"nothing to stand on at {x:0.00}, {z:0.00}, and the rock is two metres down");
            }
    }

    [Test]
    public void WhoFellToTheRocksUnderTheLedgeIsSetBackOnAWayAndNotOnTheRocks()
    {
        var ledge = HollowLaying.OnTheLedge;
        var footing = new HollowFooting(ledge);
        foreach (var rock in new[] { new Vector3(-119.5f, 0.5f, -44.9f), new Vector3(-107.8f, 0.3f, -53f), new Vector3(-115.3f, 0.2f, -74.3f) }) Assert.IsFalse(footing.SetsBack(rock, true), "dry on a rock");
        Assert.IsTrue(footing.SetsBack(new Vector3(-108f, -1f, -50f), false), "too deep");
        Assert.AreEqual(ledge, footing.Last);
        var street = new Vector3(-90f, 1.6f, 42.5f);
        footing.SetsBack(street, true);
        footing.SetsBack(new Vector3(-90f, 1.6f, 12f), false);
        Assert.AreEqual(street, footing.Last);
    }

    [Test]
    public void NoTwoKeysTogetherSwimFasterThanOne()
    {
        foreach (bool hurry in new[] { false, true })
            foreach (float ahead in new[] { -1f, 0f, 1f })
                foreach (float side in new[] { -1f, 0f, 1f })
                    foreach (float up in new[] { -1f, 0f, 1f })
                        for (float pitch = -80f; pitch <= 80f; pitch += 40f)
                            Assert.LessOrEqual(DeepSwim.Wished(new DeepWish { ahead = ahead, side = side, up = up, pitch = pitch, yaw = 30f, hurry = hurry }).magnitude, (hurry ? DeepSwim.Hurried : DeepSwim.Stroke) * 1.001f);
        Assert.AreEqual(0.4f * DeepSwim.Stroke, DeepSwim.Wished(new DeepWish { ahead = 0.4f }).magnitude, 1e-4f, "a stick half pushed");
    }
}
