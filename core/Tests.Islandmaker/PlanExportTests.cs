// The paper map's export of bone's island (C131, world/cities/bone/plan/): its heights before the city is laid and as laid today are the core's at 100 sampled cells, its rules file's numbers are the core's own, and its quay is the layout's quay square where there is a layout.
using System.IO;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

public class PlanExportTests
{
    const int Seed = 13, Samples = 100;
    const string City = "bone";

    static string Folder => Path.Combine(IslandsKeptInTheCore.Root(), "world", "cities", City, "plan");

    static JsonElement Read(string file) => JsonDocument.Parse(File.ReadAllText(Path.Combine(Folder, file))).RootElement;

    static float Num(JsonElement e, params string[] path)
    {
        foreach (var p in path) e = e.GetProperty(p);
        return e.GetSingle();
    }

    [Test]
    public void TheHeightsAreTheCoresAtAHundredCells() => HeldAtAHundredCells(PlanExport.Heights, PlanExport.Bare(PlanExport.Island(Seed, City, out _)));

    [Test, Category("Long")]
    public void TodaysHeightsAreTheLaidCitysAtAHundredCells()
    {
        var island = PlanExport.Island(Seed, City, out var ws);
        HeldAtAHundredCells(PlanExport.HeightsToday, IslandsKeptInTheCore.Settled(Seed, island, SiteGrant.City, ws.OrderOf(island)).shape);
    }

    static void HeldAtAHundredCells(string file, IslandShape shape)
    {
        var island = Read(PlanExport.IslandFile);
        var g = island.GetProperty("grid");
        var grid = new PlanExport.Grid { x0 = Num(g, "x0"), z0 = Num(g, "z0"), cell = Num(g, "cell"), width = g.GetProperty("width").GetInt32(), height = g.GetProperty("height").GetInt32() };
        Assert.AreEqual(PlanExport.HeightLowest, Num(island, "heights", "lowest"));
        Assert.AreEqual(PlanExport.HeightStep, Num(island, "heights", "step"), 1e-6f);
        var values = PlanExport.ReadGrey16(Path.Combine(Folder, file), out int width, out int height);
        Assert.AreEqual(grid.width, width);
        Assert.AreEqual(grid.height, height);
        int land = 0;
        for (int k = 0; k < Samples; k++)
        {
            int i = (int)(Seeded.Unit(Seed, k, 1) * width), j = (int)(Seeded.Unit(Seed, k, 2) * height);
            var p = grid.At(i, j);
            float core = Mathf.Clamp(shape.Height(p), PlanExport.HeightLowest, PlanExport.Decode(ushort.MaxValue));
            float exported = PlanExport.Decode(values[j * width + i]);
            Assert.AreEqual(core, exported, PlanExport.HeightStep * 0.5f + 1e-4f, $"cell {i},{j} at {p.x:0},{p.y:0}");
            if (core > 0f) land++;
        }
        Assert.Greater(land, Samples / 5, "a fair share of the samples on land");
    }

    [Test]
    public void TheRulesAreTheCores()
    {
        var r = Read(PlanExport.RulesFile);
        var rules = CityPlanRules.Of(CityLayout.SpineAndRibs);
        Assert.AreEqual(rules.layout.ToString(), r.GetProperty("layout").GetString());
        foreach (var (kind, rank) in new[] { ("main", RoadRank.Major), ("street", RoadRank.Minor), ("lane", RoadRank.Lane) })
        {
            Assert.AreEqual(rules.HalfOf(rank) * 2f, Num(r, "kinds", kind, "width"), 0.005f, kind);
            Assert.AreEqual(CityLayouts.GradeOf(rank), Num(r, "kinds", kind, "grade"), 0.005f, kind);
        }
        Assert.AreEqual(HillPath.Walkable, Num(r, "walkable"), 0.005f);
        Assert.AreEqual(CityLayouts.GradeOf(RoadRank.Lane), Num(r, "streetSteepest"), 0.005f);
        Assert.AreEqual(CityPlans.CliffSlope, Num(r, "cliff"), 0.005f);
        Assert.AreEqual(WayFinder.MostCut, Num(r, "cut"), 0.005f);
        Assert.AreEqual(WayFinder.MostFill, Num(r, "fill"), 0.005f);
        Assert.AreEqual(TerraceStairFit.Riser, Num(r, "stair", "riser"), 0.005f);
        Assert.AreEqual(TerraceStairFit.Tread, Num(r, "stair", "tread"), 0.005f);
        Assert.AreEqual(TerraceStairFit.Riser / TerraceStairFit.Tread, Num(r, "stair", "pitch"), 0.0001f);
        Assert.AreEqual(TerraceStairFit.Wide, Num(r, "stair", "wide"), 0.005f);
        Assert.AreEqual(TerraceStairFit.MostSteps, r.GetProperty("stair").GetProperty("mostSteps").GetInt32());
        Assert.AreEqual(TerraceStairFit.MostSteps * TerraceStairFit.Riser, Num(r, "stair", "flightRise"), 0.005f);
        Assert.AreEqual(TerraceStairFit.FootOffMost, Num(r, "stair", "footOffMost"), 0.005f);
        Assert.AreEqual(CityPlans.MarketRadius, Num(r, "squares", "market"), 0.005f);
        Assert.AreEqual(CityMeetings.MostRadius, Num(r, "squares", "placeMost"), 0.005f);
        Assert.AreEqual(CityJoins.JointMost, Num(r, "squares", "jointMost"), 0.005f);
        Assert.AreEqual(CityPlaces.GateYard, Num(r, "squares", "gateYard"), 0.005f);
        Assert.AreEqual(rules.terrace, Num(r, "terrace"), 0.005f);
        Assert.AreEqual(CityPlans.StreetLowest, Num(r, "streetLowest"), 0.005f);
        Assert.AreEqual(CityHousing.PlotFront, Num(r, "plot", "front"), 0.005f);
        Assert.AreEqual(CityPatterns.PlotDeep, Num(r, "plot", "deep"), 0.005f);
    }

    [Test]
    public void TheQuayIsTheLayoutsQuaySquareWhereTheFolderHoldsALayout()
    {
        var quay = PlanExport.LayoutQuay(Folder);
        Assert.AreEqual(new Vector2(-440f, 226f), quay);
        var island = Read(PlanExport.IslandFile);
        Assert.AreEqual(PlanExport.Layout, island.GetProperty("quayFrom").GetString());
        Assert.AreEqual(quay.Value.x, island.GetProperty("quay")[0].GetSingle(), 0.005f);
        Assert.AreEqual(quay.Value.y, island.GetProperty("quay")[1].GetSingle(), 0.005f);
        Assert.IsNull(PlanExport.LayoutQuay(Path.Combine(Folder, "no such folder")));
    }
}
