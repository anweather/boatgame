// How often a raft on home's calm lane meets a trade ship (#1558): seeds 1 to 5 there and back, printed; the loop prototype's mark is one every 25 to 90 minutes of play, held for the middle seed of the five, and every seed meets some.
using System.Linq;
using NUnit.Framework;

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
}
