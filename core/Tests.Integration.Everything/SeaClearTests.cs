using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What older rules lay at sea keeps off the places nobody tells of (the castles, the Valley Island, the spires), with everything on: what lies half way to a shore somebody told of, and the trade ships' lanes.
[NonParallelizable]
public class SeaClearTests
{
    static float Off(IReadOnlyList<Vector3> untold, Vector2 at) => untold.Min(u => World.Distance(at, new Vector2(u.x, u.y)) - u.z);

    [Test]
    public void NothingHalfWayLiesInAPlaceNobodyTellsOf([Values(1, 6)] int seed)
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var isles = new KnownIsles(seed, PaceSettings.Default);
        var untold = isles.Untold;
        var bad = new List<string>();
        int ways = 0;
        foreach (var from in isles.isles)
            foreach (var to in isles.isles)
            {
                float km = (World.Distance(from.centre, to.centre) - to.half) / 1000f;
                if (from.key >= to.key || km < HalfWay.LeastKm || km > 25f) continue;
                var way = isles.Way(new ShoreTold { from = from.key, to = to.key, at = from.centre, toward = to.centre }, new HashSet<string> { HalfWay.Whale }, false);
                if (way.thing == null) continue;
                ways++;
                if (Off(untold, way.at) < HalfWay.Clear) bad.Add($"{km:0.0} km: {way.thing} {Off(untold, way.at):0} m from its edge");
            }
        TestContext.Out.WriteLine($"world {seed}: {untold.Count} places, {ways} ways, {bad.Count} bad");
        Assert.That(bad, Is.Empty, string.Join("\n", bad.Take(12)));
    }

    [Test]
    public void NoTradeShipSailsThroughAPlaceNobodyTellsOf([Values(1, 2, 3, 4, 5, 6)] int seed)
    {
        IslandWorld.Use(EverythingOn.Tell(new IslandWorld { OldLand = true }));
        var isles = new KnownIsles(seed, PaceSettings.Default);
        float least = float.PositiveInfinity;
        foreach (var lane in isles.Lanes())
            for (float along = 0f; along <= lane.way.length; along += 50f) least = Mathf.Min(least, Off(isles.Untold, lane.way.At(along, out _)));
        TestContext.Out.WriteLine($"world {seed}: {isles.Lanes().Count} lanes, the nearest {least:0} m from a place's edge");
        Assert.Greater(least, 0f);
    }

    [Test]
    public void LayingTheLanesPlansNoCastle()
    {
        var world = new IslandWorld { OldLand = true };
        new CastleHanded(world, () => throw new AssertionException("a whole castle planned on the way to the first island")).HandIn();
        new CastleIslesHanded(world).HandIn();
        Assert.AreEqual(world.HandMade(5).Count + 2, world.KeptAtSea(5).Count);
    }
}
