// What a crew can steer by in a great city (C122, #940): the sums of sight (CitySights) on plain ground and plain solids, every kit's great building as high as the rule asks (CityLandmarks.GreatLeast), and, long, laid cities of the kinds whose rules name a second landmark: each keeps its great building, few of its streets see no landmark, and each second landmark stands on dry level ground beside a street, across no street, house or square.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityLandmarksTests
{
    static KitSolid Solid(SolidShape shape, Vector3 at, Vector3 size, float turn = 0f) => new KitSolid(shape, null, 0, at, size, Quaternion.Euler(0f, turn, 0f), 0);

    [Test]
    public void ALineOfSightIsStoppedByWhatStandsInItAndPassesOverAndBeside()
    {
        var box = Solid(SolidShape.Box, new Vector3(0f, 5f, 0f), new Vector3(4f, 10f, 4f));
        Assert.IsTrue(CitySights.Hits(box, new Vector3(-20f, 2f, 0f), new Vector3(20f, 2f, 0f)));
        Assert.IsFalse(CitySights.Hits(box, new Vector3(-20f, 11f, 0f), new Vector3(20f, 11f, 0f)), "over it");
        Assert.IsFalse(CitySights.Hits(box, new Vector3(-20f, 2f, 3f), new Vector3(20f, 2f, 3f)), "beside it");
        Assert.IsFalse(CitySights.Hits(box, new Vector3(-20f, 2f, 0f), new Vector3(-5f, 2f, 0f)), "short of it");
        var turned = Solid(SolidShape.Box, new Vector3(0f, 5f, 0f), new Vector3(20f, 10f, 1f), 90f);
        Assert.IsTrue(CitySights.Hits(turned, new Vector3(-20f, 2f, 8f), new Vector3(20f, 2f, 8f)), "a long wall turned across the line");
        var roof = Solid(SolidShape.Prism, new Vector3(0f, 5f, 0f), new Vector3(10f, 10f, 10f));
        Assert.IsTrue(CitySights.Hits(roof, new Vector3(-0.5f, 8f, -20f), new Vector3(-0.5f, 8f, 20f)), "under the ridge");
        Assert.IsFalse(CitySights.Hits(roof, new Vector3(-4f, 8f, -20f), new Vector3(-4f, 8f, 20f)), "over the eaves");
    }

    [Test]
    public void AThingFartherOffMustShowMoreOfItselfToBeInSight()
    {
        Assert.AreEqual(CitySights.SeenLeast, CitySights.Need(10f), 1e-4f);
        Assert.Greater(CitySights.Need(600f), CitySights.Need(300f));
        Assert.AreEqual(600f * Mathf.Tan(CitySights.SeenDegrees * Mathf.PI / 180f), CitySights.Need(600f), 1e-3f);
    }

    [Test]
    public void EveryCitysGreatBuildingStandsHighEnoughToSteerBy()
    {
        foreach (var theme in CityThemes.All)
        {
            var great = theme.Of(BuildingRole.Great);
            float least = theme.afloat ? CityLandmarks.GreatAfloat : CityLandmarks.GreatLeast;
            for (int v = 0; v < KitVariant.Count; v++)
            {
                float high = KitBuildings.Make(great.kitCity, great.kit, great.width, great.depth, 1, v).near.Max(s => { s.Bounds(out _, out var hi); return hi.y; });
                Assert.GreaterOrEqual(high + 0.05f, least, $"{theme.id}: the {great.name}, {new KitVariant(v)}");
            }
        }
    }

    [Test]
    public void EveryLandmarkTheRulesNameIsABuildingOfThatCitysKit()
    {
        foreach (var theme in CityThemes.All)
        {
            var kit = CityThemes.KitOf(theme);
            foreach (var name in theme.Rules.landmarks) Assert.IsNotNull(kit.Type(name), $"{theme.id}: {name}");
            if (theme.Rules.second == null) continue;
            Assert.Contains(theme.Rules.second, theme.Rules.landmarks, theme.id);
            var second = CityThemes.Second(theme);
            Assert.AreEqual(theme.Rules.second, second.name, theme.id);
            Assert.AreEqual(kit.id, KitBuildings.City(second.kitCity).id, theme.id);
        }
    }

    [Category("Long")]
    [TestCase(2, "cone", 0.15f)]
    [TestCase(5, "cone", 0.25f)]
    [TestCase(9, "grid", 0.15f)]
    [TestCase(10, "grid", 0.15f)]
    [TestCase(26, "stilt", 0.15f)]
    [TestCase(3, "caps", 0.15f)]
    [TestCase(1, "cliff", 0.15f)]
    [TestCase(2, "cliff", 0.15f)]
    [TestCase(4, "cliff", 0.3f)]
    [TestCase(13, "bone", 0.15f)]
    public void FewStreetsSeeNoLandmarkAndTheOnesLaidStandClear(int seed, string which, float blindMost)
    {
        var (shape, sites) = CityPlanTests.Lay(seed, which);
        var plan = sites.city;
        string what = $"seed {seed} {which} {plan.name}";
        Assert.IsNotNull(plan.great, $"{what}: its great building");
        Assert.Contains(plan.great, plan.plots, what);
        Assert.IsTrue(CityFronting.FrontsRank(plan, plan.great, RoadRank.Major), $"{what}: the great building on a major road");
        var sights = CitySights.Of(shape, plan);
        Assert.IsTrue(sights.views.Exists(v => v.spot == CitySights.Spot.Market && v.Any), $"{what}: a landmark from the market");
        Assert.LessOrEqual(sights.Share(v => !v.Any), blindMost, $"{what}: streets that see no landmark");
        foreach (var p in Seconds(plan))
        {
            string where = $"{what}: the {p.type.name} at {p.at}";
            Assert.IsTrue(CityFronting.Fronts(plan, p), $"{where} fronts no street");
            Assert.IsFalse(CityPlotRules.Across(plan, p), $"{where} stands across a street");
            foreach (var q in p.Points(CityPlans.Cell, true))
            {
                Assert.GreaterOrEqual(p.floor + 1e-3f, shape.Height(q), $"{where}: the ground over its floor");
                Assert.AreNotEqual(IslandGround.Cliff, shape.GroundAt(q), $"{where} on a cliff");
                Assert.IsFalse(plan.plots.Exists(o => o != p && Holds(o, q)), $"{where} on another building");
                Assert.IsFalse(plan.open.Exists(o => Holds(o, q)), $"{where} on an open plot still kept");
            }
        }
    }

    static IEnumerable<CityPlot> Seconds(CityPlan plan) => plan.plots.Where(p => p.type.name == plan.Rules.second);

    static bool Holds(CityPlot p, Vector2 q) => Mathf.Abs(Vector2.Dot(q - p.Building, p.Side)) < p.BuildingWidth * 0.5f && Mathf.Abs(Vector2.Dot(q - p.Building, p.front)) < p.BuildingDepth * 0.5f;
}
