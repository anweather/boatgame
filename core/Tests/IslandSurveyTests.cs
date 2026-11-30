// The islands a survey films (T130): seed 1's thirteen stops, home, the forest island and the nearest city first, then ten crossings each to the nearest island not yet reached; each drift's eye 45 degrees down on the island, moving across it and in toward it.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IslandSurveyTests
{
    static List<SurveyStop> stops;

    static List<SurveyStop> Stops() => stops ??= IslandSurvey.Stops(1);

    [Test]
    public void SeedOnesStopsAreHomeTheForestTheCityAndTenCrossings()
    {
        var s = Stops();
        foreach (var x in s) TestContext.Out?.WriteLine($"{x.name} at {x.centre.x:0},{x.centre.y:0}, reach {x.reach:0} m, {World.Distance(x.centre, s[0].centre) / 1000f:0.0} km from home");
        Assert.AreEqual(IslandSurvey.Count, s.Count);
        Assert.AreEqual("home", s[0].name);
        Assert.AreEqual("forest", s[1].name);
        StringAssert.StartsWith("city-", s[2].name);
        var names = new HashSet<string>();
        foreach (var x in s) Assert.IsTrue(names.Add(x.name), x.name);
        for (int n = 3; n < s.Count; n++)
        {
            StringAssert.StartsWith($"crossing{n - 2}-", s[n].name);
            Assert.AreEqual(n == 3 ? s[0].centre : s[n - 1].centre, s[n].from);
        }
    }

    [Test]
    public void EachCrossingGoesToTheNearestIslandNotYetReached()
    {
        var s = Stops();
        var second = IslandSurvey.Stops(1, 2);
        Assert.AreEqual(s[3].centre, second[3].centre);
        Assert.AreEqual(s[4].centre, second[4].centre);
        Assert.LessOrEqual(World.Distance(s[3].from, s[3].centre), World.Distance(s[3].from, s[4].centre));
    }

    [Test]
    public void TheEyeLooksFortyFiveDegreesDownAndDriftsAcrossAndIn()
    {
        foreach (var s in Stops())
        {
            var start = IslandSurvey.Eye(s, 0f, 0f);
            var end = IslandSurvey.Eye(s, 1f, 0f);
            var middle = IslandSurvey.Eye(s, 0.5f, 0f);
            var flat = World.Offset(new Vector2(middle.x, middle.z), s.centre).magnitude;
            Assert.AreEqual(45f, Mathf.Atan2(middle.y, flat) * Mathf.Rad2Deg, 0.1f, s.name);
            Assert.Less(end.y, start.y, s.name);
            float across = (new Vector2(end.x, end.z) - new Vector2(start.x, start.z)).magnitude;
            Assert.Greater(across, IslandSurvey.Distance(s) * IslandSurvey.Across * 0.9f, s.name);
            float yaw = IslandSurvey.Yaw(s) * Mathf.Deg2Rad;
            var look = new Vector2(Mathf.Sin(yaw), Mathf.Cos(yaw));
            Assert.Greater(Vector2.Dot(look, World.Offset(new Vector2(middle.x, middle.z), s.centre).normalized), 0.99f, s.name);
        }
    }
}
