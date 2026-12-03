// The bone city nearest the start (C67, the owner's answer "Put a bone city near the start"): on the game's own seed the great city nearest home, not the giant's or the hulks', is the bone city, trading kinds with any city that held bone, so Rik is bone and the other four keep their kinds; on every other seed each city keeps the kind the fit gives it; Rik's plan is laid as Mawas's is: its rib wall with a gate on the land side and a tower at both flanks, its play greens and open plots, its works, its people one or two a household.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GameSeedCityTests
{
    static List<(int key, IslandRecipe recipe, float fromHome)> Themed(List<PlacedIsland> placed, WorldSites ws) =>
        placed.Where(p => ws.cityKeys.Contains(p.key)).Select(p => (p.key, p.recipe, World.Distance(p.centre, World.HomeCentre))).ToList();

    [Test]
    public void TheNearestTakesTheKindAndTradesWithTheCityThatHeldIt()
    {
        var given = new Dictionary<int, CityTheme> { [1] = CityThemes.Find("chalk"), [2] = CityThemes.Find(CityThemes.Bone), [3] = CityThemes.Find(CityThemes.Giant) };
        var cities = new List<(int, IslandRecipe, float)> { (1, null, 5000f), (2, null, 50000f), (3, null, 1000f) };
        CityThemes.NearestTakes(given, cities, 3, CityThemes.Bone);
        Assert.AreEqual(CityThemes.Bone, given[1].id);
        Assert.AreEqual("chalk", given[2].id);
        Assert.AreEqual(CityThemes.Giant, given[3].id, "the giant's city is never moved");
    }

    [Test]
    public void TheHulksCityIsPassedOverAndANearestAlreadyBoneChangesNothing()
    {
        var given = new Dictionary<int, CityTheme> { [1] = CityThemes.Find(CityThemes.Hulks), [2] = CityThemes.Find("cone"), [3] = CityThemes.Find(CityThemes.Bone) };
        var cities = new List<(int, IslandRecipe, float)> { (1, null, 1000f), (2, null, 5000f), (3, null, 9000f) };
        CityThemes.NearestTakes(given, cities, -1, CityThemes.Bone);
        Assert.AreEqual(CityThemes.Hulks, given[1].id, "the hulks keep the ground that fits them");
        Assert.AreEqual(CityThemes.Bone, given[2].id);
        Assert.AreEqual("cone", given[3].id);
        CityThemes.NearestTakes(given, cities, -1, CityThemes.Bone);
        Assert.AreEqual(new[] { CityThemes.Hulks, CityThemes.Bone, "cone" }, new[] { given[1].id, given[2].id, given[3].id });
    }

    [Test]
    public void OnTheGamesOwnSeedTheCityNearestHomeIsTheBoneCityRikAndTheOtherFourKeepTheirKinds()
    {
        Assert.AreEqual(1, WorldSites.GameSeed);
        var (placed, ws) = CityThemesTests.World1(WorldSites.GameSeed);
        var themed = Themed(placed, ws);
        int nearest = themed.Where(c => c.key != ws.giantKey && ws.ThemeOf(c.key).id != CityThemes.Hulks).OrderBy(c => c.fromHome).First().key;
        Assert.AreEqual(CityThemes.Bone, ws.ThemeOf(nearest).id);
        Assert.AreEqual("Rik", ws.NameOf(nearest), "the name is the world's, by the island's key, whatever its kind");
        Assert.AreEqual(nearest, themed.OrderBy(c => c.fromHome).First().key, "Rik is the nearest of all five");
        var fit = CityThemes.Assign(themed, ws.giantKey);
        Assert.AreEqual("chalk", fit[nearest].id, "by the fit alone Rik was chalk");
        foreach (var c in themed.Where(c => c.key != nearest)) Assert.AreEqual(fit[c.key].id, ws.ThemeOf(c.key).id, ws.NameOf(c.key));
        Assert.AreEqual("Per giant, Niras cone, Rik bone, Magoth hulks, Fan cliff", string.Join(", ", ws.cityKeys.Select(k => $"{ws.NameOf(k)} {ws.ThemeOf(k).id}")));
    }

    [Test, Category("Long")]
    public void OnEveryOtherSeedEachCityKeepsTheKindTheFitGivesIt()
    {
        for (int seed = 2; seed <= 20; seed++)
        {
            var (placed, ws) = CityThemesTests.World1(seed);
            var fit = CityThemes.Assign(Themed(placed, ws), ws.giantKey);
            foreach (var k in ws.cityKeys) Assert.AreEqual(fit[k].id, ws.ThemeOf(k).id, $"seed {seed} {ws.NameOf(k)}");
        }
    }

    [Test, Category("Long")]
    public void RiksPlanIsLaidAsMawassIs()
    {
        var (shape, sites) = CityPlanTests.Settle(WorldSites.GameSeed, CityThemes.Bone);
        var plan = sites.city;
        Assert.AreEqual("Rik", plan.name);
        Assert.AreEqual(CityThemes.Bone, plan.theme.id);
        Assert.AreSame(CityWalls.Bone, plan.wall.style, "the rib wall");
        Assert.IsTrue(plan.wall.Stands);
        Assert.That(plan.wall.gates.Count, Is.GreaterThanOrEqualTo(1));
        Assert.AreEqual(2, plan.wall.towers.Count, "a tower at both flanks");
        Assert.That(plan.areas.Count(a => a.kind == CityOpen.Green), Is.GreaterThan(0), "play greens");
        Assert.That(plan.open.Count, Is.GreaterThan(0), "open plots");
        Assert.IsEmpty(plan.absent, "every works of the bone city laid");
        var homes = plan.plots.Where(p => p.households != null && p.households.Length > 0).ToList();
        Assert.That(homes.Count, Is.GreaterThanOrEqualTo(CityPlans.LeastHouseholds));
        Assert.IsTrue(homes.SelectMany(p => p.households).All(h => h >= 1 && h <= 3), "one to three a household");
        Assert.AreEqual(homes.Sum(p => p.dwellers), plan.people);
        var mawas = CityPlanTests.Settle(13, CityThemes.Bone).sites.city;
        Assert.AreEqual(mawas.theme, plan.theme);
        Assert.AreEqual(mawas.wall.style, plan.wall.style);
        Assert.AreEqual(mawas.theme.kit, plan.theme.kit, "its buildings raised from the bone kit's recipes");
        TestContext.Out?.WriteLine($"Rik: {plan.people} people in {homes.Count} homes, wall {plan.wall.runs.Count} runs, {plan.wall.gates.Count} gates, {plan.wall.towers.Count} towers, {plan.areas.Count(a => a.kind == CityOpen.Green)} greens, {plan.open.Count} open plots; Mawas {mawas.people}");
    }
}
