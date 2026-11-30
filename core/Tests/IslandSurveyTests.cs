// The islands a survey films (T130): seed 1's thirteen stops, home, the forest island and the nearest city first, then ten crossings each to the nearest island not yet reached; each drift's eye 45 degrees down on the island, moving across it and in toward it; the arrival before it from 3 km out (T131); a made island framed to its drawn land (T131).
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

    [Test]
    public void TheArrivalComesInFromThreeKilometresOutToWhereTheDriftBegins()
    {
        foreach (var s in Stops())
        {
            var first = IslandSurvey.Arriving(s, 0f, 0f);
            var last = IslandSurvey.Arriving(s, 1f, 0f);
            Assert.AreEqual(0f, Vector3.Distance(last, IslandSurvey.Eye(s, 0f, 0f)), 0.01f, s.name);
            var ahead = World.Offset(s.from, s.centre).normalized;
            var flat = World.Offset(new Vector2(first.x, first.z), s.centre);
            Assert.AreEqual(IslandSurvey.ArriveFrom, Vector2.Dot(flat, ahead), 1f, s.name);
            Assert.AreEqual(45f, Mathf.Atan2(first.y, Vector2.Dot(flat, ahead)) * Mathf.Rad2Deg, 0.1f, s.name);
            Assert.Less(Vector3.Distance(IslandSurvey.Arriving(s, 0.6f, 0f), last), Vector3.Distance(IslandSurvey.Arriving(s, 0.3f, 0f), last), s.name);
        }
    }

    [Test]
    public void AMadeIslandIsFramedToTheFarthestLandOfItsDrawnShape()
    {
        foreach (var s in Stops())
        {
            if (s.recipe == null) continue;
            var shape = IslandMaker.Fitted(s.recipe, out _);
            var draft = new IslandDraft(shape, IslandSurvey.DraftCells);
            TestContext.Out?.WriteLine($"{s.name}: recipe {IslandSurvey.ReachOf(s.recipe):0} m, drawn {s.reach:0} m");
            for (int j = 0; j < draft.cells; j++)
                for (int i = 0; i < draft.cells; i++)
                    if (draft.heights[j * draft.cells + i] > 0f) Assert.LessOrEqual(draft.At(i, j).magnitude, s.reach, s.name);
        }
        var sus = Stops().Find(x => x.name == "crossing3-Sus");
        Assert.Greater(sus.reach, IslandSurvey.ReachOf(sus.recipe) * 1.5f);
    }
}
