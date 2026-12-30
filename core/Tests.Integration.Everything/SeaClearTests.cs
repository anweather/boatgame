using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What older rules lay at sea keeps off the places nobody tells of (the castles, the Valley Island, the spires), with everything on: what lies half way to a shore somebody told of.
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
}
