// No street of a great city is washed by the sea (C41): on four seeds of each of the nine themes, no street, market or door of a city lies under the height the sea reaches on its shore and its margin (the city of hulks floats, and has none), every stretch raised is a quay, an embankment or a boardwalk at the quay's height, a quay has its moorings, and the giant's back is raised only by boardwalks; the check finds the streets under the reach on a plan left unraised; and the reach is the surf's own run-up and the reef's own shelter, read from Surf.cs and ShoreField.cs.
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

[Category("Long")]
public class CityShoreTests
{
    public static readonly (int seed, string theme)[] FourSeedsACity =
    {
        (1, "giant"), (2, "giant"), (3, "giant"), (4, "giant"),
        (1, "cone"), (2, "cone"), (3, "cone"), (4, "cone"),
        (1, "chalk"), (2, "chalk"), (4, "chalk"), (5, "chalk"),
        (1, "hulks"), (2, "hulks"), (5, "hulks"), (6, "hulks"),
        (1, "cliff"), (2, "cliff"), (4, "cliff"), (8, "cliff"),
        (3, "grid"), (8, "grid"), (9, "grid"), (10, "grid"),
        (3, "bone"), (9, "bone"), (13, "bone"), (15, "bone"),
        (3, "caps"), (4, "caps"), (6, "caps"), (7, "caps"),
        (5, "stilt"), (7, "stilt"), (26, "stilt"), (46, "stilt"),
    };

    static List<(string what, IslandShape shape, CityPlan plan)> cities;

    static List<(string what, IslandShape shape, CityPlan plan)> Cities()
    {
        if (cities != null) return cities;
        cities = new List<(string, IslandShape, CityPlan)>();
        foreach (var (seed, theme) in FourSeedsACity)
        {
            var (shape, sites) = CityPlanTests.Settle(seed, theme);
            cities.Add(($"seed {seed} {theme} {sites.city.name}", shape, sites.city));
        }
        return cities;
    }

    [Test]
    public void FourSeedsOfEachOfTheNineThemes()
    {
        Assert.AreEqual(CityThemes.All.Length, FourSeedsACity.Select(x => x.theme).Distinct().Count());
        foreach (var t in CityThemes.All) Assert.AreEqual(4, FourSeedsACity.Count(x => x.theme == t.id), t.id);
        foreach (var (what, _, plan) in Cities()) Assert.AreEqual(what.Split(' ')[2], plan.theme.id, what);
    }

    [Test]
    public void NoStreetMarketOrDoorLiesUnderTheSeasReach()
    {
        foreach (var (what, shape, plan) in Cities())
        {
            if (CityShore.Floats(plan))
            {
                Assert.AreEqual(float.NegativeInfinity, plan.reach, $"{what}: it floats");
                Assert.IsEmpty(plan.waterfront, what);
                continue;
            }
            Assert.That(plan.reach, Is.InRange(CityShore.Tide, CityShore.Tide + CityShore.HighestRunUp), what);
            float line = CityShore.Line(shape, plan);
            var wet = CityShore.Wet(shape, plan, line);
            Assert.IsEmpty(wet.Select(w => $"{w.street.name} ({w.street.rank} {w.street.kind}) {w.from:0} to {w.to:0} m"), $"{what}: streets under {line:0.00} m");
            Assert.AreEqual(0, CityShore.MarketUnder(shape, plan, line), $"{what}: the market under {line:0.00} m");
            Assert.IsEmpty(CityShore.DoorsUnder(plan, line).Select(p => $"{p.type.name} at {p.at}"), $"{what}: doors under {line:0.00} m");
            TestContext.Out?.WriteLine($"{what}: the sea reaches {plan.reach:0.00} m; {CityShore.StreetMetres(plan):0} m of street, {plan.waterfront.Sum(e => e.Length):0} m raised ({string.Join(", ", plan.waterfront.GroupBy(e => e.kind).Select(g => $"{g.Key} {g.Sum(e => e.Length):0} m"))}), {plan.raisedDoors} doors raised");
        }
    }

    [Test]
    public void EveryRaisedStretchIsAtTheQuaysHeightAndAQuayHasItsMoorings()
    {
        foreach (var (what, shape, plan) in Cities())
        {
            float line = CityShore.Floats(plan) ? 0f : CityShore.Line(shape, plan), top = CityShore.Top(line);
            foreach (var e in plan.waterfront)
            {
                Assert.AreEqual(top, e.top, 1e-3f, $"{what}: a {e.kind} on {e.street.name}");
                Assert.AreEqual(CityPlans.Freeboard, top, 1e-3f, what);
                Assert.Greater(e.Length, 0f, what);
                Assert.AreEqual(e.line.Count, e.heights.Count, what);
                if (e.kind == CityEdgeKind.Quay) Assert.IsNotEmpty(e.moorings, $"{what}: a quay on {e.street.name} where no boat lies");
                if (e.kind == CityEdgeKind.Embankment) Assert.IsEmpty(e.moorings, what);
                Assert.AreEqual(CityShore.Boards(plan), e.kind == CityEdgeKind.Boardwalk, $"{what}: a {e.kind}");
                for (int k = 1; k < e.heights.Count; k++)
                    Assert.LessOrEqual(Mathf.Abs(e.heights[k] - e.heights[k - 1]), CityShore.GradeFor(e.street) * (e.alongs[k] - e.alongs[k - 1]) + 1e-3f, $"{what}: a {e.kind} on {e.street.name} ramps within its grade");
            }
            if (plan.theme.uncut) Assert.IsTrue(shape.works.Count == 0 && shape.banks.Count == 0, $"{what}: nothing is cut into or heaped on the giant");
        }
    }

    [Test]
    public void TheCheckFindsTheStreetsUnderTheReachOnAPlanLeftUnraised()
    {
        foreach (var (seed, theme) in new[] { (13, "bone"), (1, "giant") })
        {
            var (shape, sites) = CityPlanTests.Settle(seed, theme);
            var plan = sites.city;
            float line = CityShore.Line(shape, plan);
            Assert.IsEmpty(CityShore.Wet(shape, plan, line), $"seed {seed} {theme}");
            CityShore.Undo(shape);
            plan.waterfront.Clear();
            var wet = CityShore.Wet(shape, plan, plan.reach);
            TestContext.Out?.WriteLine($"seed {seed} {theme} {plan.name} unraised: {CityShore.Metres(wet):0} m of street under the reach of {plan.reach:0.00} m, " + string.Join(", ", wet.Where(w => w.street.rank == RoadRank.Major).Select(w => $"{w.street.name} {w.Length:0} m").Take(6)));
            Assert.Greater(CityShore.Metres(wet), 200f, $"seed {seed} {theme}");
            if (theme == "bone") Assert.IsTrue(wet.Exists(w => w.street.kind == CityStreetKind.Main), "the bone city's main street by the water");
        }
    }

    static string Read(params string[] path)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !File.Exists(Path.Combine(new[] { d.FullName }.Concat(path).ToArray()))) d = d.Parent;
        Assert.That(d, Is.Not.Null, string.Join("/", path));
        return File.ReadAllText(Path.Combine(new[] { d.FullName }.Concat(path).ToArray()));
    }

    static float Number(string code, string name)
    {
        var m = Regex.Match(code, $@"\b{name} = ([\d.]+)f");
        Assert.That(m.Success, name);
        return float.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture);
    }

    [Test]
    public void TheReachIsTheSurfsOwnRunUpAndTheReefsOwnShelter()
    {
        var surf = Read("unity", "Assets", "Boat", "Scripts", "Sea", "Surf.cs");
        var field = Read("unity", "Assets", "Boat", "Scripts", "Sea", "ShoreField.cs");
        Assert.AreEqual(Number(surf, "HighestSea"), CityShore.HighestSea);
        Assert.AreEqual(Number(surf, "RunUpPerHeight"), CityShore.RunUpPerHeight);
        Assert.AreEqual(Number(surf, "HighestRunUp"), CityShore.HighestRunUp);
        Assert.AreEqual(Number(field, "LagoonShare"), CityShore.LagoonShare);
        Assert.AreEqual(Number(field, "GapFade"), CityShore.GapFade);
        Assert.AreEqual(CityShore.HighestRunUp, CityShore.RunUp(CityShore.HighestSea), 1e-5f);
        Assert.LessOrEqual(CityShore.Tide + CityShore.HighestRunUp + CityShore.Margin, CityPlans.Freeboard + 1e-5f, "the quay's height stands over the line");
    }
}
