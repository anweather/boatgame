// Home's beach with the leading marks and the things between two both asked for (#1782, -leading-marks with -between-two): nobody carries the coal or the mast through the marks or the pair that lies by them, no beacon stands before them, each still has its place, and with the marks off the coal and the mast stand where they stood.
using NUnit.Framework;
using UnityEngine;

public class HomeBeachSharedTests
{
    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static float Nearest(LeadingLine line, (Vector2 stone, Vector2 butt, Vector2 head) spares, Vector3 from, Vector3 to)
    {
        float least = float.MaxValue;
        for (float t = 0f; t <= 1f; t += 0.01f)
        {
            var p = Flat(Vector3.Lerp(from, to, t));
            for (float along = 0f; along <= line.Between; along += 1f) least = Mathf.Min(least, (line.near - line.Seaward * along - p).magnitude);
            foreach (var at in new[] { spares.stone, spares.butt, spares.head }) least = Mathf.Min(least, (at - p).magnitude);
        }
        return least;
    }

    [Test]
    public void TheCoalAndTheMastKeepClearOfTheMarks([Values(1, 2, 5, 6, 7, 16)] int seed)
    {
        var home = IslandPlan.Home(seed);
        var line = LeadingMarks.AtHome(home).line;
        var spares = LeadingMarks.SparesBy(line, home.Height);
        var s = HomeSites.AtHome(seed, LeadingMarks.TakenAtHome(home));
        Assert.AreEqual((true, true), (s.coal, s.grove));
        float coal = Nearest(line, spares, s.fire, s.beacon), mast = Nearest(line, spares, s.mast, s.crutches);
        TestContext.Out?.WriteLine($"world {seed}: the coal's way {coal:0.0} m from the marks, the mast's {mast:0.0} m; fire {s.fire}, beacon {s.beacon}, mast {s.mast} to {s.crutches}");
        Assert.Greater(coal, LeadingMarks.RoomAbout - 1.2f);
        Assert.Greater(mast, LeadingMarks.RoomAbout - 1.2f);
    }

    [Test]
    public void WithNothingElseTakenTheyStandWhereTheyStood()
    {
        var (alone, given) = (HomeSites.AtHome(1), HomeSites.AtHome(1, _ => false));
        Assert.AreEqual((alone.fire, alone.beacon, alone.mast, alone.crutches), (given.fire, given.beacon, given.mast, given.crutches));
    }
}
