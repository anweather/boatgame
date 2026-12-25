// No major road of a great city lies inside another's width but where they meet (C47, the furniture's finding in C46): on four seeds of each of the nine themes no point of a major road's middle lies on another major road's paving away from where the two cross or join and from the market; and the measure finds a road laid inside another.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityMajorsTests
{
    [Test]
    [Category("Long")]
    public void NoMajorRoadLiesInsideAnothersWidthButWhereTheyMeet()
    {
        foreach (var (seed, theme) in CityShoreTests.InPlay)
        {
            var (_, sites) = CityPlanTests.Settle(seed, theme);
            var plan = sites.city;
            var inside = CityMajors.All(plan);
            float metres = CityMajors.Metres(plan);
            TestContext.Out?.WriteLine($"seed {seed} {theme} {plan.name}: {metres:0} m of major road inside another; {CityMajors.Of(plan).Count} major roads");
            Assert.AreEqual(0f, metres, $"seed {seed} {theme} {plan.name}: " + string.Join("; ", inside.Select(x => $"{x.road.name} in {x.within.name} {x.metres:0} m from {x.points[0]}")));
        }
    }

    static CityStreet Road(string name, Vector2 from, Vector2 to)
    {
        var way = new Way { kind = WayKind.MainStreet, halfWidth = CityPlanRules.Of(CityLayout.SpineAndRibs).majorHalf };
        for (int k = 0; k <= 50; k++)
        {
            var p = Vector2.Lerp(from, to, k / 50f);
            way.points.Add(new Vector3(p.x, 2f, p.y));
        }
        way.Seal();
        return new CityStreet { name = name, kind = CityStreetKind.Main, rank = RoadRank.Major, way = way };
    }

    [Test]
    public void TheMeasureFindsARoadLaidInsideAnotherAndNotOneThatCrossesOrJoins()
    {
        var plan = new CityPlan { market = new Vector2(-1000f, -1000f), marketRadius = 30f };
        plan.streets.Add(Road("along", new Vector2(0f, 0f), new Vector2(200f, 0f)));
        plan.streets.Add(Road("across", new Vector2(100f, -100f), new Vector2(100f, 100f)));
        plan.streets.Add(Road("from it", new Vector2(150f, 0f), new Vector2(150f, 100f)));
        Assert.AreEqual(0f, CityMajors.Metres(plan));
        plan.streets.Add(Road("beside", new Vector2(20f, CityPlanRules.Of(CityLayout.SpineAndRibs).majorHalf), new Vector2(80f, CityPlanRules.Of(CityLayout.SpineAndRibs).majorHalf)));
        var inside = CityMajors.All(plan);
        Assert.IsTrue(inside.Any(x => x.road.name == "beside" && x.within.name == "along"));
        Assert.Greater(CityMajors.Metres(plan), 0f);
    }
}
