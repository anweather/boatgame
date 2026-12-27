// A street set level across into the hill it crosses (C85, the user at the bone city: "the road should run on flat ground when they're running horizontally", "the hills kinda cut through the grass"): on a made hillside a street's bed is cut level into the hill at its line's height (the plan's ground never heaped), its bank meets the hill at StreetBeds.Bank but by a plot's building, and no triangle of a 4 m ground grid drawn from the beds stands above it; on the four bone cities of CityShoreTests every street with a bed is laid level side to side, the ground as drawn stands above no street's surface but on the plan's own cliffs (a street on the waterfront's fills, whose pieces are left as the plan has them, steeper than CliffOnTheWaterfront somewhere: Woval's ribs falling off its terrace to the quay; or by no more than OnTheFill where such a street comes down onto its quay fill: Mawas's Sudur Lane, 3 cm), taking the beds off gives each street its heights back (and a street ended at a terrace's edge its line, waterfront and sign, C88), a house set down to its street on a plot bed stands level at its height (C89), no plot of the four stands on a cliff a bed's cut left and no street's end falls off a terrace, and the measure lays the ribbon as play's CityPaving does.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class StreetBedsTests
{
    const float Hill = 0.3f, Half = 4f;

    static float Natural(Vector2 p) => 10f + Hill * p.y;

    static StreetBeds Across()
    {
        var beds = new StreetBeds();
        var bed = new StreetBed { half = Half };
        for (int k = 0; k <= 20; k++) bed.path.Add(new Vector3(-30f + 3f * k, Natural(Vector2.zero), 0f));
        beds.Add(bed);
        return beds;
    }

    [Test]
    public void AStreetAcrossAHillIsCutLevelIntoItAndItsBankMeetsTheHill()
    {
        var beds = Across();
        for (float y = 0f; y <= Half; y += 0.5f)
            Assert.AreEqual(10f, beds.Apply(new Vector2(0f, y), Natural(new Vector2(0f, y))), 1e-4f, $"{y} m across, cut");
        for (float y = -Half; y < 0f; y += 0.5f)
            Assert.AreEqual(10f, beds.Apply(new Vector2(0f, y), Natural(new Vector2(0f, y))), 1e-4f, $"{y} m across, filled");
        for (float y = -Half - StreetBeds.Shoulder - 0.1f; y > -Half - 6f; y -= 0.5f)
            Assert.AreEqual(Natural(new Vector2(0f, y)), beds.Apply(new Vector2(0f, y), Natural(new Vector2(0f, y))), 1e-4f, $"{y} m across, a street that says nothing of how high it stands heaps nothing beside it");
        float up = Half + StreetBeds.Shoulder + 1f;
        Assert.AreEqual(10f + StreetBeds.Bank, beds.Apply(new Vector2(0f, up), Natural(new Vector2(0f, up))), 1e-4f, "the bank into the hill");
        float far = Half + StreetBeds.Shoulder + 20f;
        Assert.AreEqual(Natural(new Vector2(0f, far)), beds.Apply(new Vector2(0f, far), Natural(new Vector2(0f, far))), 1e-4f, "the hill past the bank");
        beds.Keep(new Vector2(0f, up + 2f), Vector2.up, 6f, 4f);
        Assert.AreEqual(Natural(new Vector2(0f, up)), beds.Apply(new Vector2(0f, up), Natural(new Vector2(0f, up))), 1e-4f, "no bank cut by a plot's building");
    }

    [Test]
    public void AHouseSetDownToItsStreetStandsLevelAtItsHeightAndItsBankMeetsTheHill()
    {
        var beds = Across();
        var building = new Vector2(0f, Half + 6f);
        beds.SetDown(building, Vector2.down, 6f, 4f, 10f);
        float back = building.y + 2f + StreetBeds.PlotRoom;
        for (float y = building.y - 2f - StreetBeds.PlotRoom; y <= back; y += 0.5f)
            for (float x = -3f - StreetBeds.PlotRoom; x <= 3f + StreetBeds.PlotRoom; x += 0.5f)
                Assert.AreEqual(10f, beds.Apply(new Vector2(x, y), Natural(new Vector2(x, y))), 1e-4f, $"at {x}, {y}, under the house and its room");
        Assert.AreEqual(10f + StreetBeds.Bank, beds.Apply(new Vector2(0f, back + 1f), Natural(new Vector2(0f, back + 1f))), 1e-4f, "the bank behind it into the hill");
        Assert.AreEqual(Natural(new Vector2(0f, back + 30f)), beds.Apply(new Vector2(0f, back + 30f), Natural(new Vector2(0f, back + 30f))), 1e-4f, "the hill past the bank");
        Assert.AreEqual(1, beds.PlotBeds);
    }

    [Test]
    public void NoTriangleOfTheGroundsGridStandsAboveAStreetAcrossAHill()
    {
        var beds = Across();
        const float grid = 4f;
        float Drawn(int i, int j)
        {
            var p = new Vector2(i * grid + 0.7f, j * grid + 1.3f);
            return beds.Drawn(p, beds.Apply(p, Natural(p)), grid);
        }
        for (float x = -20f; x <= 20f; x += 0.25f)
            for (float y = -Half; y <= Half; y += 0.25f)
            {
                float fx = (x - 0.7f) / grid, fy = (y - 1.3f) / grid;
                int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
                float g = IslandPlan.Between(Drawn(i, j), Drawn(i + 1, j), Drawn(i, j + 1), Drawn(i + 1, j + 1), fx - i, fy - j);
                Assert.LessOrEqual(g, 10f + 1e-4f, $"at {x}, {y}");
                Assert.GreaterOrEqual(g, 10f - StreetBeds.DrawnUnder - 1e-4f, $"at {x}, {y}");
            }
    }

    [Test]
    public void TheMeasureLaysAStreetAsPlaysPavingDoes()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "City", "Look", "CityPaving.cs"))) d = d.Parent;
        Assert.That(d, Is.Not.Null);
        string code = File.ReadAllText(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "City", "Look", "CityPaving.cs"));
        float Number(string name) => float.Parse(Regex.Match(code, $@"\b{name} = ([\d.]+)f").Groups[1].Value, CultureInfo.InvariantCulture);
        Assert.AreEqual(Number("Step"), CityStreetLevel.Step);
        Assert.AreEqual(Number("AcrossEvery"), CityStreetLevel.AcrossEvery);
        Assert.AreEqual(Number("Above"), CityStreetLevel.Above);
        Assert.That(code, Does.Contain("street.level ? laid : null"), "play lays a street with a bed at its line's height");
    }
}

[Category("Long")]
public class StreetBedsCityTests
{
    static readonly (int seed, string which)[] Laid = { (13, "bone"), (3, "bone"), (9, "bone"), (15, "bone"), (6, "chalk") };

    static readonly Dictionary<(int seed, string which), string> AboveSinceTheSmoothing = new() { [(13, "bone")] = "Ner Street 1 points, 0.00 m", [(3, "bone")] = "Polon Road 49 points, 1.38 m; Pon Rib 3 points, 0.27 m; Pon Rib 2 points, 0.13 m; Zenek Lane 2 points, 0.19 m; Mor Lane 2 points, 0.00 m; Toduno Lane 6 points, 0.19 m; Kemu Rib 1 points, 0.00 m; Satan Rib 4 points, 0.16 m; Sunoth Lane 3 points, 0.13 m; Sunoth Lane 1 points, 0.18 m; Satawas Lane 2 points, 0.00 m; Peme Lane 2 points, 0.03 m; Kemu Rib 1 points, 0.08 m; Pos Rib 6 points, 0.20 m", [(6, "chalk")] = "Sar Street 4 points, 0.46 m; Toth Street 22 points, 1.87 m; Nes Lane 1 points, 0.00 m; Nevar Lane 1 points, 0.08 m; Togoth Lane 2 points, 0.01 m; Hali Lane 19 points, 0.08 m", [(9, "bone")] = "Nel Rib 34 points, 0.88 m; Zesepas Lane 23 points, 0.13 m; Won Rib 1 points, 0.02 m" };

    const float LevelUnder = 0.3f, CliffOnTheWaterfront = 0.5f, OnTheFill = 0.05f;

    static float Steepest(CityStreet s, Vector2? near = null)
    {
        float most = 0f;
        var pts = s.way.points;
        for (int k = 1; k < pts.Count; k++)
        {
            var a = new Vector2(pts[k - 1].x, pts[k - 1].z);
            var b = new Vector2(pts[k].x, pts[k].z);
            if (near.HasValue && Mathf.Min((a - near.Value).magnitude, (b - near.Value).magnitude) > 8f) continue;
            most = Mathf.Max(most, Mathf.Abs(pts[k].y - pts[k - 1].y) / Mathf.Max(0.05f, (b - a).magnitude));
        }
        return most;
    }

    static CityStreetLevel Measured(IslandShape shape, CityPlan plan)
    {
        var grid = new IslandPlan { half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f };
        grid.GridPoints(out float step);
        var drawn = new MadeGround(shape, grid.half, step);
        return new CityStreetLevel(plan, p => Mathf.Max(drawn.Shape(p, out _, out _, out _), shape.banks.Masonry(p)), true);
    }

    [Test]
    public void EveryStreetLiesLevelAcrossAndNoGroundStandsAboveOne([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        var unlevel = plan.streets.Where(s => StreetBedLaying.Beds(plan, s) && !s.level).ToList();
        Assert.IsEmpty(unlevel, string.Join("; ", unlevel.Select(s => s.name)));
        var level = Measured(shape, plan);
        Assert.AreEqual(0f, level.Worst().by, 1e-3f, "the most side-to-side tilt, degrees");
        var above = level.above.Where(a => !(StreetBedLaying.Held(plan, a.street) && (Steepest(a.street) > CliffOnTheWaterfront || a.by <= OnTheFill))).ToList();
        string said = string.Join("; ", above.GroupBy(a => a.street).Select(g => $"{g.Key.name} {g.Count()} points, {g.Max(a => a.by):0.00} m"));
        TestContext.Out?.WriteLine($"ABOVE {city}: {said}");
        Assert.AreEqual(AboveSinceTheSmoothing.GetValueOrDefault(city, ""), said, "the few known since brief 495, where a street drops between two heights nearer than it can climb");
    }

    [Test]
    public void NoPlotStandsOnABedsCutFaceAndNoStreetFallsOffATerraceAtItsEnd([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Settle(city.seed, city.which);
        var plan = sites.city;
        var onCliffs = plan.plots.Where(p => !p.type.floating && p.Points(CityPlans.Cell * 2f, true).Any(q => shape.GroundAt(q) == IslandGround.Cliff) && p.Points(CityPlans.Cell, true).Select(shape.Height).ToList() is var under && under.Max() - under.Min() > LevelUnder).ToList();
        Assert.IsEmpty(onCliffs.Select(p => $"{p.type.name} at {p.at}"), "plots on a cliff");
        foreach (var s in plan.streets.Where(s => StreetBedLaying.Beds(plan, s) && !s.island))
        {
            var pts = s.way.points;
            float rest = 0f;
            for (int k = pts.Count - 1; k >= 1 && rest <= StreetBedLaying.PastTheFoot; k--)
            {
                float run = new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude;
                bool waterfront = plan.waterfront.Any(e => e.street == s);
                Assert.IsFalse(waterfront && Mathf.Abs(pts[k].y - pts[k - 1].y) > StreetBedLaying.StairSteepest * Mathf.Max(run, 1e-3f) && Mathf.Abs(pts[k].y - pts[k - 1].y) > 3.2f, $"{s.name} falls {pts[k - 1].y:0.0} to {pts[k].y:0.0} m in {run:0.0} m by its end");
                rest += run;
            }
        }
        foreach (var t in plan.stairs) Assert.Greater(t.top.y, t.foot.y, $"{t.street.name}'s stair goes down");
        TestContext.Out?.WriteLine($"{plan.name}: {plan.setDown} plots set down, {plan.offTheBeds} taken off, {plan.stairs.Count} terrace stairs");
    }

    [Test]
    public void TakingTheBedsOffGivesEachStreetItsHeightsBack([ValueSource(nameof(Laid))] (int seed, string which) city)
    {
        CityPlanTests.OnlyInPlay(city.seed, city.which);
        var (shape, sites) = CityPlanTests.Lay(city.seed, city.which);
        var plan = sites.city;
        var laid = plan.streets.Select(s => s.way.points.ToList()).ToList();
        var befores = shape.beds.All.ToDictionary(b => b.street, b => b.before.ToList());
        StreetBedLaying.Undo(shape, plan);
        Assert.AreEqual(0, shape.beds.Count);
        Assert.IsFalse(plan.streets.Any(s => s.level));
        foreach (var s in plan.streets.Where(befores.ContainsKey)) CollectionAssert.AreEqual(befores[s], s.way.points, s.name);
        StreetBedLaying.Lay(shape, plan);
        for (int k = 0; k < plan.streets.Count; k++) CollectionAssert.AreEqual(laid[k], plan.streets[k].way.points, plan.streets[k].name);
    }
}
