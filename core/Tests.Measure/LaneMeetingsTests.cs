// How often a raft on home's calm lane meets a trade ship (#1558): seeds 1 to 5 there and back, printed; the loop prototype's mark is one every 25 to 90 minutes of play, held for the middle seed of the five, and every seed meets some; and over seeds 1 to 20 a ship lies near enough to the way from home to be met.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LaneMeetingsTests
{
    [Test]
    public void ARaftSailingHomesCalmLaneMeetsShips()
    {
        var met = Enumerable.Range(1, 5).AsParallel().AsOrdered().Select(seed => LaneMeetings.OnTheCalmLane(seed)).ToList();
        foreach (var m in met)
        {
            TestContext.Out?.WriteLine(m.Line());
            Assert.Greater(m.meetings, 0, $"seed {m.seed}");
        }
        double middle = met.Select(m => m.MinutesAMeeting).OrderBy(x => x).ElementAt(2);
        Assert.That(middle, Is.InRange(25.0, 90.0));
    }

    [Test]
    public void AShipLiesOffHomesSideOfTheNearestCity([NUnit.Framework.Range(1, 20)] int seed)
    {
        var (_, sites) = Passage.WorldOf(seed);
        var home = World.HomeCentre;
        int port = sites.cityKeys.OrderBy(k => World.Distance(sites.CentreOf(k), home)).First();
        var city = World.Offset(home, sites.CentreOf(port));
        float nearest = float.MaxValue;
        foreach (var lane in sites.lanes.Where(l => l.fromKey == port || l.toKey == port))
        {
            var lies = World.Offset(home, lane.way.At(lane.fromKey == port ? 0f : lane.way.length, out _));
            float along = Mathf.Clamp01(Vector2.Dot(lies, city) / city.sqrMagnitude);
            nearest = Mathf.Min(nearest, (lies - city * along).magnitude);
        }
        Assert.Less(nearest, LaneMeetings.Meets, "in sight of a crew on the way there");
    }
}
