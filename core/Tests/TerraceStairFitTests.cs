// A plan's terrace stair comes down to land or a quay, never onto a sea cliff (C100, the user: "Fix the plan"): by C91's fit rules a stair down a low sheer face onto land fits, and so does one down a high slope that falls with it; one down a face higher than ProudMost, onto the sea, or across a building does not; and every plan stair of the five bone cities fits the ground as laid, a rib with no such place ending cut back at its terrace's edge, each said with the homes.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TerraceStairFitTests
{
    const float Top = 20f;

    static CityStair Edge(float foot)
    {
        var street = new CityStreet { name = "Test Rib", way = new Way { halfWidth = 3f } };
        street.way.points.Add(new Vector3(-30f, Top, 0f));
        street.way.points.Add(new Vector3(0f, Top, 0f));
        return new CityStair { street = street, top = new Vector3(0f, Top, 0f), foot = new Vector3(3f, foot, 0f) };
    }

    static CityPlan Plan(CityStair t)
    {
        var plan = new CityPlan();
        plan.streets.Add(t.street);
        plan.stairs.Add(t);
        return plan;
    }

    [Test]
    public void AStairDownALowSheerFaceOntoLandFits()
    {
        var t = Edge(Top - 5f);
        Assert.IsNull(TerraceStairFit.Why(Plan(t), t, p => p.x < 0.5f ? Top : Top - 5f));
    }

    [Test]
    public void AStairDownASheerFaceHigherThanItsMostOverTheGroundDoesNotFit()
    {
        var t = Edge(Top - 9f);
        StringAssert.Contains("over the ground", TerraceStairFit.Why(Plan(t), t, p => p.x < 0.5f ? Top : Top - 9f));
    }

    [Test]
    public void AHighStairFitsWhereTheGroundFallsWithIt()
    {
        var t = Edge(Top - 12f);
        Assert.IsNull(TerraceStairFit.Why(Plan(t), t, p => p.x < 0.5f ? Top : Mathf.Max(Top - 12f, Top - 0.5f * (p.x - 0.5f))));
    }

    [Test]
    public void AStairOntoASeaCliffDoesNotFit()
    {
        var t = Edge(1.5f);
        Assert.IsFalse(TerraceStairFit.Fits(Plan(t), t, p => p.x < 0.5f ? Top : -5f));
    }

    [Test]
    public void AStairWithABuildingWhereItWouldStandDoesNotFit()
    {
        var t = Edge(Top - 5f);
        var plan = Plan(t);
        var house = CityThemes.All.First(th => th.id == CityThemes.Bone).Of(BuildingRole.House);
        for (float x = 2f; x <= 40f; x += 3f)
            for (float y = -40f; y <= 40f; y += 3f)
                plan.plots.Add(new CityPlot { type = house, at = new Vector2(x, y), front = Vector2.right, width = house.width, depth = house.depth });
        StringAssert.Contains("in its way", TerraceStairFit.Why(plan, t, p => p.x < 0.5f ? Top : Top - 5f) ?? "fits");
    }
}

[Category("Long")]
public class TerraceStairFitCityTests
{
    [Test]
    public void EveryPlanStairComesDownToLandOrAQuay([ValueSource(typeof(CityIslandsTests), nameof(CityIslandsTests.BoneCities))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        int homes = plan.plots.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse);
        TestContext.Out?.WriteLine($"{plan.name}: {plan.stairs.Count} terrace stairs ({string.Join(", ", plan.stairs.Select(t => $"{t.street.name} {t.top.y:0.0} to {t.foot.y:0.0} m"))}), {plan.cutBack.Count} ribs cut back with none ({string.Join(", ", plan.cutBack.Select(t => $"{t.street.name}: {TerraceStairFit.Why(plan, t, shape.Height)}"))}); {homes} homes");
        foreach (var t in plan.stairs) Assert.IsNull(TerraceStairFit.Why(plan, t, shape.Height), $"{plan.name}'s {t.street.name}");
        foreach (var t in plan.stairs.Concat(plan.cutBack))
        {
            var end = t.street.way.points[t.street.way.points.Count - 1];
            Assert.Less(new Vector2(end.x - t.top.x, end.z - t.top.z).magnitude, 1e-3f, $"{plan.name}'s {t.street.name} ends at its terrace's edge");
            Assert.Greater(t.top.y, t.foot.y, t.street.name);
        }
        Assert.IsEmpty(plan.stairs.Intersect(plan.cutBack));
    }
}
