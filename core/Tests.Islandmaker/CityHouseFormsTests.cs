// A city's house plots by the forms of its house (C47, the owner's four forms for the bone city's rib house): on four bone cities every rib house's plot is laid for a form and a hand, as wide as its form and deep enough for it; every form and both hands are laid; no two plots of one form and hand stand side by side; no form is more than a third of the houses laid along a street (CityPlot.street); and a city whose house gives no forms lays no plot for one. The picking order is every form and hand once.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CityHouseFormsTests
{
    static readonly int[] BoneSeeds = { 3, 9, 13, 15 };
    static readonly (int seed, string which)[] Others = { (1, "1"), (1, "2"), (6, "chalk"), (1, "4"), (1, "5"), (9, "grid"), (5, "stilt"), (4, "caps") };
    static List<(string what, CityPlan plan)> bones;

    static List<(string what, CityPlan plan)> Bones()
    {
        if (bones != null) return bones;
        bones = new List<(string, CityPlan)>();
        foreach (int seed in BoneSeeds)
        {
            var (_, sites) = CityPlanTests.Settle(seed, "bone");
            bones.Add(($"seed {seed} bone {sites.city.name}", sites.city));
        }
        return bones;
    }

    [Test]
    public void ThePickingOrderIsEveryFormAndHandOnce()
    {
        int laid = HouseForms.Laid(HouseForms.Bone);
        Assert.AreEqual(8, laid);
        for (int seed = 1; seed <= 20; seed++)
            for (int key = -50; key <= 50; key += 7)
            {
                var seen = new HashSet<int>();
                for (int k = 0; k < laid; k++) seen.Add(HouseForms.Order(seed, key, k, laid));
                Assert.AreEqual(laid, seen.Count, $"seed {seed} key {key}");
            }
        Assert.AreEqual(1, HouseForms.MostOfOne(1));
        Assert.AreEqual(1, HouseForms.MostOfOne(3));
        Assert.AreEqual(2, HouseForms.MostOfOne(4));
    }

    [Test]
    public void TheBoneCitysHouseHasItsFourForms()
    {
        var house = CityThemes.All.First(t => t.id == "bone").Of(BuildingRole.House);
        CollectionAssert.AreEqual(new[] { "low end-on", "loft", "side-on", "double" }, house.forms.Select(f => f.name).ToArray());
        CollectionAssert.AreEqual(new[] { 5f, 5f, 9f, 7.6f }, house.forms.Select(f => f.width).ToArray());
        CollectionAssert.AreEqual(new[] { 9f, 9f, 5f, 9f }, house.forms.Select(f => f.depth).ToArray());
        foreach (var t in CityThemes.All.Where(t => t.id != "bone")) Assert.IsNull(t.Of(BuildingRole.House).forms, t.id);
    }

    [Test]
    [Category("Long")]
    public void EveryRibHousesPlotIsLaidForAFormAndAHandAsWideAsItNeeds()
    {
        foreach (var (what, plan) in Bones())
        {
            var house = plan.theme.Of(BuildingRole.House);
            var houses = plan.plots.Where(p => p.type == house).ToList();
            Assert.Greater(houses.Count, 0, what);
            foreach (var p in houses)
            {
                Assert.That(p.form, Is.InRange(0, house.forms.Length - 1), $"{what}: a rib house at {p.at} laid for no form");
                var f = house.forms[p.form];
                Assert.AreEqual(f.width, p.width, 1e-4f, $"{what}: a {f.name} at {p.at}");
                Assert.GreaterOrEqual(p.depth, f.depth - 1e-4f, $"{what}: a {f.name} at {p.at}");
                Assert.AreEqual(f.width, p.BuildingWidth, 1e-4f, what);
                Assert.AreEqual(f.depth, p.BuildingDepth, 1e-4f, what);
            }
            var formed = plan.plots.Where(p => p.form >= 0).ToList();
            for (int f = 0; f < house.forms.Length; f++)
                foreach (bool mirrored in new[] { false, true })
                    Assert.IsTrue(formed.Any(p => p.form == f && p.mirrored == mirrored), $"{what}: no {house.forms[f].name}{(mirrored ? " mirrored" : "")}");
            TestContext.Out?.WriteLine($"{what}: {houses.Count} rib houses; " + string.Join(", ", Enumerable.Range(0, house.forms.Length).Select(f => $"{house.forms[f].name} {formed.Count(p => p.form == f)}")));
        }
    }

    [Test]
    [Category("Long")]
    public void NoTwoOfOneFormAndHandSideBySideAndNoFormMoreThanAThirdOfAStreet()
    {
        foreach (var (what, plan) in Bones())
        {
            var formed = plan.plots.Where(p => p.form >= 0).ToList();
            foreach (var a in formed)
                foreach (var b in formed)
                    if (a != b && a.form == b.form && a.mirrored == b.mirrored)
                        Assert.IsFalse(HouseForms.SideBySide(a, b), $"{what}: two {a.Form?.name ?? a.form.ToString()} of one hand side by side at {a.at} and {b.at}");
            var byStreet = new Dictionary<CityStreet, List<CityPlot>>();
            foreach (var p in formed)
            {
                var s = p.street;
                Assert.IsNotNull(s, $"{what}: a plot at {p.at} laid along no street");
                if (!byStreet.TryGetValue(s, out var list)) byStreet[s] = list = new List<CityPlot>();
                list.Add(p);
            }
            int most = 0;
            foreach (var (s, list) in byStreet)
                for (int f = 0; f < plan.theme.Of(BuildingRole.House).forms.Length; f++)
                {
                    int n = list.Count(p => p.form == f);
                    most = Mathf.Max(most, n);
                    Assert.LessOrEqual(n, HouseForms.MostOfOne(list.Count), $"{what}: {n} of {list.Count} houses on {s.name ?? s.kind.ToString()} are of one form: {string.Join(" ", list.Select(p => $"{p.form}{(p.mirrored ? "m" : "")}/{p.width:0.0}x{p.depth:0.0}"))}");
                }
            TestContext.Out?.WriteLine($"{what}: {formed.Count} plots by form on {byStreet.Count} streets, at most {most} of one form on a street");
        }
    }

    [Test]
    [Category("Long")]
    public void ACityWhoseHouseGivesNoFormsLaysNoPlotForOne()
    {
        foreach (var (seed, which) in CityPlanTests.InPlayOrLeftOut(Others))
        {
            var (_, sites) = CityPlanTests.Settle(seed, which);
            Assert.IsTrue(sites.city.plots.All(p => p.form < 0 && !p.mirrored), $"seed {seed} {which}");
        }
    }
}
