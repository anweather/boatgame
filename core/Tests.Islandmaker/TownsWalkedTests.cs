// A person walks all of it (core/Islands/TownWalked.cs): a body 0.30 m wide and 1.62 m tall sent over each town as it is drawn, its homes, stairs, ladders, bridges, ways, doors and windows; a place is not done until its line here passes. And a person's first quarter of an hour in a town (tools/kit-bench/walks/) followed step by step.
using System.IO;
using System.Linq;
using NUnit.Framework;

public class TownsWalkedTests
{
    const int WindowsLookedAcross = 21, WallsFaced = 11, PanesOnThatch = 8, ThroughTheSlope = 32;

    static void Walked(string key, int homes, int windows, int through = 0)
    {
        var town = new TownWalked(key);
        TestContext.Out?.WriteLine(TownWalkTool.Table(town));
        Assert.IsEmpty(town.faults.Where(f => f.kind is not ("window" or "furniture")).Select(f => f.ToString()));
        Assert.LessOrEqual(town.faults.Count(f => f.kind == "window"), windows, "windows with a stair, a loom or the eaves across them: fewer is better, more is not");
        Assert.LessOrEqual(town.faults.Count(f => f.kind == "furniture"), through, "things that come out through a wall: chimneys through a sloping roof are the ones known");
        Assert.AreEqual(homes, town.counted["home"].walked);
    }

    static TownWalked Walked(string key, int homes, params string[] knownElsewhere)
    {
        var town = new TownWalked(key);
        TestContext.Out?.WriteLine(TownWalkTool.Table(town));
        var faults = town.faults.Where(f => !knownElsewhere.Contains(f.who)).Select(f => f.ToString()).ToList();
        Assert.IsEmpty(faults, $"dotnet run --project core/Islands -c Release -- walked {key} <folder> draws each\n{string.Join("\n", faults)}");
        Assert.AreEqual(homes, town.counted["home"].walked);
        return town;
    }

    static void Followed(TownWalked town, string file)
    {
        var walk = TownRoute.Read(Path.Combine(IslandsKeptInTheCore.Root(), "tools", "kit-bench", "walks", file));
        Assert.AreEqual(town.key, walk.key);
        var route = new TownRoute(town, walk);
        TestContext.Out?.WriteLine($"{walk.name}: {route.Metres:0} m, {route.Minutes:0.0} minutes");
        Assert.IsEmpty(route.faults, $"dotnet run --project core/Islands -c Release -- route tools/kit-bench/walks/{file} prints each leg");
        Assert.That(route.Minutes, Is.InRange(12f, 24f), "a person's first quarter of an hour, with its stops");
        var highest = route.legs.OrderByDescending(l => l.at.y).First();
        Assert.That(highest.at.y, Is.GreaterThan(town.start.y + 12f), "it goes to a high place");
    }

    [Test]
    public void APersonWalksAllOfTheTownInTheCaps() => Walked(CapLanding.Key, 58);

    [Test, Ignore("#1681: three homes cannot be got into, their own baskets and walls stand in the way")]
    public void APersonWalksAllOfTheStiltCity() => Walked(StiltQuarter.Key, 55);

    [Test]
    public void APersonWalksAllOfTheTownOnTheCone() => Walked(ConeLanding.Key, 46);

    [Test]
    public void APersonWalksAllOfTheChalkCitysHarbour() => Walked(ChalkQuarter.Key, 47, WindowsLookedAcross);

    [Test]
    public void APersonWalksAllOfTheSaltCity() => Walked(SaltQuarter.Key, 45, WallsFaced);

    [Test]
    public void APersonWalksAllOfTheBoneCitysLanding() => Walked(BoneLanding.Key, 61, PanesOnThatch, ThroughTheSlope);

    [Test]
    public void APersonWalksAllOfTheFjordTown() => Walked(FjordTown.Key, 111, "cottage 8", "the south house's store");

    [Test, Ignore("#1682: nobody can climb the ladder to the watch")]
    public void APersonWalksAllOfTheLashedShipsAndTheirRoute() => Followed(Walked(HulkLanding.Key, 44), "ships.json");

    [Test, Ignore("#1683: two house ladders cannot be climbed to the top")]
    public void APersonWalksAllOfTheSleepingGiantAndItsRoute() => Followed(Walked(GiantLanding.Key, 39), "giant.json");

    [Test]
    public void APersonWalksAllOfTheBirdCliffsAndTheirRoute() => Followed(Walked(RookeryLanding.Key, 38), "cliffs.json");

    [Test]
    public void ABodyIsStoppedByALowBeamAndAStepTooHighAndClimbsAStair()
    {
        var box = new System.Collections.Generic.List<UnityEngine.Vector3>();
        void Box(float x0, float y0, float z0, float x1, float y1, float z1)
        {
            var m = new KitMesh();
            m.Add(new KitSolid(SolidShape.Box, CityLooks.Stone, -1, new UnityEngine.Vector3(x0 + x1, y0 + y1, z0 + z1) * 0.5f, new UnityEngine.Vector3(x1 - x0, y1 - y0, z1 - z0), UnityEngine.Quaternion.identity, 12), UnityEngine.Vector3.zero, UnityEngine.Quaternion.identity);
            foreach (var s in m.skins) box.AddRange(s.triangles.Select(i => s.vertices[i]));
        }
        for (int k = 0; k < 5; k++) Box(4f + 0.3f * k, 0f, 0f, 8f, 0.2f * (k + 1), 3f);
        Box(4f, 0f, 5f, 8f, 0.6f, 8f);
        Box(-6f, 1.4f, -8f, -4f, 1.6f, 16f);
        var walk = new TownWalk(new[] { (0, box) }, new[] { (new UnityEngine.Vector2(-10f, 0f), new UnityEngine.Vector2(10f, 8f)) }, (_, z) => z < -1f || z > 9f ? 5f : 0f, -5f);
        Assert.IsTrue(walk.SetDown(new UnityEngine.Vector3(0f, 0f, 4f), 0.2f, 0.1f));
        walk.Walk();
        Assert.IsTrue(walk.Been(new UnityEngine.Vector3(7f, 1f, 1.5f), 0.2f, 0.05f), "up the stair");
        Assert.IsFalse(walk.Been(new UnityEngine.Vector3(6f, 0.6f, 6.5f), 0.2f, 0.05f), "onto the block 0.6 m high");
        Assert.IsFalse(walk.Been(new UnityEngine.Vector3(-5f, 0f, 4f), 0.2f, 0.05f), "under the beam at 1.4 m");
        Assert.IsFalse(walk.Been(new UnityEngine.Vector3(-8f, 0f, 4f), 0.2f, 0.05f), "past the beam");
    }
}
