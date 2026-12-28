using NUnit.Framework;
using UnityEngine;

// The cave of a sleeping hill nobody lives in (brief 407): every middle and small hill has one, joined from the sea to the hole in the turf, dry and high enough to walk, with rock over it all the way, and none in the greatest beside the city's.
public class HillCaveTests
{
    static HillCave Of(int seed, HillSize size) => HillCave.Of(new SleepingHill(seed, size));

    [Test]
    public void EveryOtherHillHasOneAndTheCitysHasNoneBeside([Values(1, 2, 3, 4, 5, 6)] int seed, [Values(HillSize.Middle, HillSize.Small)] HillSize size)
    {
        var cave = Of(seed, size);
        Assert.IsNotNull(cave);
        Assert.Greater(cave.hole.y, cave.hall.y + cave.hallHigh + HillCave.LeastOver);
        Assert.Less(cave.hill.Height(cave.mouth - cave.inland * 30f), -4f, "a boat comes to its mouth");
        var rock = new PassageRock(cave.net);
        foreach (var p in cave.net.Named("the way").points)
        {
            Assert.Greater(rock.Air(p.at.x, p.at.y + 1.1f, p.at.z), 0.3f, $"one stands at {p.at}");
            Assert.Greater(cave.hill.Height(new Vector2(p.at.x, p.at.z)) - p.at.y - p.high, 1.5f, $"rock over {p.at}");
        }
        for (float y = cave.hall.y + 1.5f; y < cave.hole.y + 0.5f; y += 0.5f) Assert.Greater(rock.Air(cave.hall.x, y, cave.hall.z), 0f, $"the shaft is open {y} m up of {cave.hole.y}");
    }

    [Test]
    public void TheGreatestHoldsTheCityAlone() => Assert.IsNull(Of(1, HillSize.Great));
}
