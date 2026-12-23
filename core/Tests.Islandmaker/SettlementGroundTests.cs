// The ground a settlement's maker is handed (D56, C162): no maker of a village or a quarter names a ground's type, the fjord village laid on a made island's shape with the fjord ground stamped in at a turn is the very plan it lays on its test ground, the same maker on the island's own ground lays another, and the home island and a made island fill the face from their own heights.
using System;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

public class SettlementGroundTests
{
    static readonly string[] Allowed = { nameof(ISettlementGround), nameof(GroundWorks), nameof(PathGround) };

    static DirectoryInfo Repo()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "Scripts", "IslandMaker", "City", "Villages"))) d = d.Parent;
        Assert.IsNotNull(d, "the repository's root");
        return d;
    }

    static string[] GroundTypes() =>
        typeof(FjordGround).Assembly.GetTypes()
            .Where(t => !t.IsNested && (t.Name.Contains("Ground") || typeof(ITestGround).IsAssignableFrom(t)))
            .Select(t => Regex.Replace(t.Name, "`.*", ""))
            .Where(n => !Allowed.Contains(n))
            .Distinct().ToArray();

    [Test]
    public void NoMakerOfAVillageOrAQuarterNamesAGroundsType()
    {
        var grounds = GroundTypes();
        Assert.That(grounds, Does.Contain(nameof(FjordGround)).And.Contain(nameof(TestGround)).And.Contain(nameof(TestGroundVillages)).And.Contain(nameof(SettlementGrounds)));
        var folder = Path.Combine(Repo().FullName, "unity", "Assets", "Boat", "Scripts", "IslandMaker", "City", "Villages");
        var files = Directory.GetFiles(folder, "*.cs");
        Assert.That(files.Select(Path.GetFileName), Does.Contain("FjordVillage.cs").And.Contain("FishingQuarter.cs"));
        var named = (from f in files
                     let code = File.ReadAllText(f)
                     from g in grounds
                     where Regex.IsMatch(code, $@"\b{g}\b")
                     select $"{Path.GetFileName(f)} names {g}").ToList();
        Assert.IsEmpty(named, string.Join("; ", named));
    }

    static readonly Vector2 KeptMin = new(FjordIsland.KeptWest, FjordIsland.KeptSouth), KeptMax = new(FjordIsland.KeptEast, FjordIsland.KeptNorth);

    static IslandShape MadeIsland() => new(IslandRecipe.Of(Biomes.Find("downs"), 5150));

    static SiteGround Stamped(float turn) => new(FjordGround.Height, KeptMin, KeptMax, FjordIsland.KeptCorner, FjordIsland.Blend, new Vector2(-310f, 140f), turn);

    [Test]
    public void TheFjordVillageLaidOnAMadeIslandWithTheFjordGroundStampedInIsTheSamePlan()
    {
        var shape = MadeIsland();
        foreach (float turn in new[] { 0f, 37f, -128.5f })
        {
            var site = Stamped(turn);
            var ground = new ShapedSettlementGround(shape, 5150, new SettlementBounds(KeptMin, KeptMax), site);
            var plan = FjordVillage.Make(ground);
            foreach (var b in plan.buildings) Assert.Less(site.Outside(b.pad.centre), 0f, $"{b.name} stands in the kept ground");
            var outside = KeptMax + new Vector2(FjordIsland.Blend + 30f, 0f);
            Assert.AreEqual(shape.Height(site.ToIsland(outside)), ground.Height(outside.x, outside.y), 1e-4f, "past the blend the ground is the island's own");
            Assert.AreEqual(PlanDigest.Of(TestGroundVillages.Fjord), PlanDigest.Of(plan), $"turned {turn} degrees");
            Assert.AreEqual(PlanDigest.Of(TestGroundVillages.Plan(FjordVillage.Key)), PlanDigest.Of(FjordVillage.Settlement(plan)), $"its settlement plan, turned {turn} degrees");
        }
    }

    [Test]
    public void TheSameMakerOnTheIslandsOwnGroundLaysAnotherPlan()
    {
        var shape = MadeIsland();
        var own = new ShapedSettlementGround(shape, 5150, new SettlementBounds(KeptMin, KeptMax));
        var plan = FjordVillage.Make(own);
        Assert.AreEqual(TestGroundVillages.Fjord.buildings.Count, plan.buildings.Count, "the same buildings by its fixed data");
        Assert.AreNotEqual(PlanDigest.Of(TestGroundVillages.Fjord), PlanDigest.Of(plan), "their floors are chosen from the ground it is handed");
        var b = plan.buildings[0];
        Assert.That(b.pad.floor, Is.InRange(b.pad.low - 0.01f, b.pad.high + 0.6f), "a floor chosen from the island's heights");
        Assert.AreEqual(shape.Height(b.pad.centre), own.Height(b.pad.centre.x, b.pad.centre.y));
    }

    [Test]
    public void TheHomeIslandAndAMadeIslandFillTheFaceFromTheirOwnGround()
    {
        var home = IslandPlan.Home(1);
        var planned = new PlannedSettlementGround(home);
        Assert.AreEqual(home.seed, planned.Seed);
        Assert.IsTrue(planned.Bounds.Holds(home.village), "the village within the island's bounds");
        Assert.AreEqual(home.Height(home.village), planned.Height(home.village.x, home.village.y));
        Assert.AreEqual(home.village, planned.Marks.PointOf("village"));
        Assert.IsFalse(planned.Wet(home.village.x, home.village.y), "the village stands dry");
        var sea = home.centre + new Vector2(home.half * 0.98f, 0f);
        Assert.Less(planned.Height(sea.x, sea.y), 0f, "the island's edge is under the sea");
        Assert.IsTrue(planned.Wet(sea.x, sea.y));
        Assert.Greater(planned.Look(sea.x, sea.y).bed, 0.5f);

        var shape = MadeIsland();
        var made = new ShapedSettlementGround(shape, 5150, new SettlementBounds(-Vector2.one * 500f, Vector2.one * 500f));
        Assert.AreEqual(shape.Height(Vector2.zero), made.Height(0f, 0f));
        Assert.Greater(made.Height(0f, 0f), 0f, "the island's middle is land");
        Assert.IsFalse(made.Wet(0f, 0f));
        Assert.AreEqual(SettlementLooks.Of(shape.GroundAt(Vector2.zero)).lush, made.Look(0f, 0f).lush);
        Assert.Throws<System.Collections.Generic.KeyNotFoundException>(() => made.Marks.LineOf("lane"), "a made island has no site marks of its own yet");
    }
}
