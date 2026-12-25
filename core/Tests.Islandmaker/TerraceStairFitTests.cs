// A plan's terrace stair comes down to land or a quay, never onto a sea cliff (C100, the user: "Fix the plan"): by C91's fit rules a stair down a low sheer face onto land fits, and so does one down a high slope that falls with it; one down a face higher than ProudMost, onto the sea, or across a building does not; a street cut back over the sea is carried along its terrace to where a stair fits onto land, but never across a house ("Yes, search the edge"); and every plan stair of the five bone cities fits the ground as laid, a rib with no such place ending cut back at its terrace's edge with no quay landing left on its end (moved to the nearest point of the quay apart from the others, or taken off where there is none: "Move to nearest quay"), each said with the homes.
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
        var house = CityThemes.All.First(th => th.id == "bone").Of(BuildingRole.House);
        for (float x = 2f; x <= 40f; x += 3f)
            for (float y = -40f; y <= 40f; y += 3f)
                plan.plots.Add(new CityPlot { type = house, at = new Vector2(x, y), front = Vector2.right, width = house.width, depth = house.depth });
        StringAssert.Contains("in its way", TerraceStairFit.Why(plan, t, p => p.x < 0.5f ? Top : Top - 5f) ?? "fits");
    }
}

public class TerraceAlongTests
{
    const float Top = 6f, Low = 2f, Shore = 10f;

    static float Cliff(Vector2 p) => p.x < 0.5f ? Top : p.y >= Shore ? Low : -5f;

    static CityStair CutOverTheSea()
    {
        var street = new CityStreet { name = "Test Rib", way = new Way { halfWidth = 1.5f, grade = 0.2f } };
        street.way.points.Add(new Vector3(-30f, Top, 0f));
        street.way.points.Add(new Vector3(0f, Top, 0f));
        return new CityStair { street = street, top = new Vector3(0f, Top, 0f), foot = new Vector3(3f, 1.5f, 0f) };
    }

    static CityPlan Plan(CityStair t)
    {
        var plan = new CityPlan();
        plan.streets.Add(t.street);
        return plan;
    }

    [Test]
    public void AStreetCutBackOverTheSeaIsCarriedAlongItsTerraceToWhereAStairFitsOntoLand()
    {
        var t = CutOverTheSea();
        var plan = Plan(t);
        Assert.IsFalse(TerraceStairFit.Fits(plan, t, Cliff), "the stair where it was cut");
        var c = TerraceAlong.Search(plan, t, Cliff, out string why);
        Assert.IsNotNull(c, why);
        Assert.IsTrue(TerraceStairFit.Fits(plan, c.stair, Cliff));
        Assert.GreaterOrEqual(c.stair.foot.z, Shore, "its foot on the land");
        Assert.AreEqual(Low, c.stair.foot.y, 1e-3f);
        Assert.LessOrEqual(c.along, TerraceAlong.AlongMost);
        foreach (var q in c.line) Assert.AreEqual(Top, q.y, 1e-3f, "along the terrace at its height");
        var end = c.line[c.line.Count - 1];
        Assert.AreEqual(c.stair.top, end, "the street ends at the stair's head");
        Assert.AreEqual(0f, end.x, TerraceAlong.EdgeSearch, "on the terrace's edge");
    }

    [Test]
    public void AStreetIsNeverCarriedAcrossAHouse()
    {
        var t = CutOverTheSea();
        var plan = Plan(t);
        var house = CityThemes.All.First(th => th.id == "bone").Of(BuildingRole.House);
        plan.plots.Add(new CityPlot { type = house, at = new Vector2(-4f, 5f), front = Vector2.right, width = house.width, depth = house.depth });
        Assert.IsNull(TerraceAlong.Search(plan, t, Cliff, out string why));
        StringAssert.Contains(house.name, why);
    }
}

[Category("Long")]
public class TerraceStairFitCityTests
{
    static readonly (int seed, string which)[] Laid = CityIslandsTests.BoneCities.Append((6, "chalk")).ToArray();

    [Test]
    public void EveryPlanStairComesDownToLandOrAQuay([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        int homes = plan.plots.Count(p => p.type.role == BuildingRole.House || p.type.role == BuildingRole.PoorHouse);
        TestContext.Out?.WriteLine($"{plan.name}: {plan.stairs.Count} terrace stairs ({string.Join(", ", plan.stairs.Select(t => $"{t.street.name} {t.top.y:0.0} to {t.foot.y:0.0} m"))}), {plan.cutBack.Count} ribs cut back with none ({string.Join(", ", plan.cutBack.Select(t => $"{t.street.name}: {TerraceStairFit.Why(plan, t, shape.Height)}"))}); {plan.stairs.Count(t => t.carriedFrom != null)} carried along their terrace; quay landings moved off a cut end to the quay {plan.toTheQuay.Count} ({string.Join(", ", plan.toTheQuay.Select(m => $"{(m.to - m.from).magnitude:0} m"))}), taken off {plan.landingsOff.Count} ({string.Join(", ", plan.landingsOff.Select(m => $"the nearest point of the quay {(m.nearest - m.from).magnitude:0} m off"))}); {homes} homes");
        foreach (var t in plan.stairs) Assert.IsNull(TerraceStairFit.Why(plan, t, shape.Height), $"{plan.name}'s {t.street.name}");
        foreach (var t in plan.stairs.Concat(plan.cutBack))
        {
            var end = t.street.way.points[t.street.way.points.Count - 1];
            var head = t.square != null ? t.foot : t.top;
            Assert.Less(new Vector2(end.x - head.x, end.z - head.z).magnitude, 1e-3f, $"{plan.name}'s {t.street.name} ends at {(t.square != null ? "its square's stair's foot" : "its terrace's edge")}");
            if (t.square != null) Assert.AreEqual(t.square.radius, (new Vector2(t.top.x, t.top.z) - t.square.at).magnitude, 1e-2f, $"{plan.name}'s {t.street.name}: its square's stair starts on the square's edge");
            Assert.Greater(t.top.y, t.foot.y, t.street.name);
        }
        Assert.IsEmpty(plan.stairs.Intersect(plan.cutBack));
        foreach (var t in plan.cutBack)
            Assert.IsFalse(plan.quayLandings.Any(l => (l - new Vector2(t.top.x, t.top.z)).magnitude < StreetBedLaying.LandingOn), $"{plan.name}'s {t.street.name}: a quay landing left on its cut end");
        foreach (var m in plan.toTheQuay) CollectionAssert.Contains(plan.quayLandings, m.to, $"{plan.name}: a landing moved to the quay");
        foreach (var m in plan.landingsOff)
            Assert.Less(plan.quayLandings.Select(l => (l - m.nearest).magnitude).Append((plan.quay - m.nearest).magnitude).Min(), CityLandings.LandingApart, $"{plan.name}: a landing taken off though the nearest point of the quay had none within {CityLandings.LandingApart} m");
        foreach (var t in plan.stairs.Where(t => t.carriedFrom != null))
        {
            var from = t.carriedFrom.Value;
            var pts = t.street.way.points;
            int k = pts.FindIndex(q => new Vector2(q.x - from.x, q.z - from.z).magnitude < 1e-3f);
            Assert.GreaterOrEqual(k, 0, $"{plan.name}'s {t.street.name} runs through where it was cut");
            for (int i = k + 1; i < pts.Count; i++)
            {
                var q = new Vector2(pts[i].x, pts[i].z);
                Assert.IsFalse(plan.plots.Any(b => !b.type.floating && Mathf.Abs(Vector2.Dot(q - b.Building, b.front.normalized)) <= b.BuildingDepth * 0.5f && Mathf.Abs(Vector2.Dot(q - b.Building, b.Side.normalized)) <= b.BuildingWidth * 0.5f), $"{plan.name}'s {t.street.name} carried across a building at {q}");
                Assert.IsFalse(plan.streets.Any(o => o != t.street && o.way.points.Count > 1 && o.way.Nearest(q, out _) < o.way.halfWidth), $"{plan.name}'s {t.street.name} carried across a street at {q}");
                Assert.IsNull(CityPlaces.PlaceAt(plan, q), $"{plan.name}'s {t.street.name} carried across a place at {q}");
            }
        }
    }
}
