// A village's free-standing walls laid stone by stone (C145): a dry-stone wall is two battered faces in courses with a cope along its whole top, no stone in the air over the ground, its courses following a slope; a hedge bank is lower and wider with turf tufts on top and no cope; the five villages' walls stay within a stone budget.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FieldWallsTests
{
    static float Slope(float x, float z) => 0.12f * x + 0.05f * Mathf.Sin(z);

    static TestGroundScatter Laid(VillageBound kind) => FieldWalls.Scatter(new[] { (new[] { new Vector2(0f, 0f), new Vector2(12f, 0f) }, kind) }, Slope);

    static float Bottom(TestStone s) => s.at.y - s.size * s.flat * 0.85f;

    static float Top(TestStone s) => s.at.y + s.size * s.flat * 0.15f;

    [Test]
    public void ADryStoneWallHasTwoFacesACopeAndNothingInTheAir()
    {
        var s = Laid(VillageBound.DryStone);
        TestContext.Out?.WriteLine($"{s.stones.Count} stones on 12 m");
        Assert.Greater(s.stones.Count, 12 * 25);
        Assert.Less(s.stones.Count, 12 * 70);
        Assert.Greater(s.stones.Count(t => t.at.z > 0.12f), 100, "one face");
        Assert.Greater(s.stones.Count(t => t.at.z < -0.12f), 100, "the other");
        foreach (var t in s.stones)
        {
            float foot = FieldWalls.Foot(Slope, new Vector2(t.at.x, 0f), Vector2.up, FieldWalls.FootHalf);
            Assert.Less(Bottom(t) - foot, FieldWalls.High + 0.1f, $"{t.at}");
            Assert.Less(Top(t) - foot, FieldWalls.High + FieldWalls.CopeHigh + 0.12f, $"{t.at}");
        }
        for (float x = 0.3f; x < 11.7f; x += 0.25f)
        {
            float foot = FieldWalls.Foot(Slope, new Vector2(x, 0f), Vector2.up, FieldWalls.FootHalf);
            Assert.IsTrue(s.stones.Any(t => Mathf.Abs(t.at.x - x) < 0.2f && Top(t) - foot > FieldWalls.High + FieldWalls.CopeLow * 0.7f), $"a cope at {x}");
            Assert.IsTrue(s.stones.Any(t => Mathf.Abs(t.at.x - x) < 0.4f && Bottom(t) < foot + 0.02f), $"a foot at {x}");
        }
    }

    [Test]
    public void AHedgeBankIsLowerWiderAndTurfed()
    {
        var s = Laid(VillageBound.HedgeBank);
        Assert.Greater(s.tufts.Count, 12 * 3);
        float highest = s.stones.Max(t => Top(t) - FieldWalls.Foot(Slope, new Vector2(t.at.x, 0f), Vector2.up, FieldWalls.BankFootHalf));
        Assert.Less(highest, FieldWalls.BankHigh + 0.1f, "no cope");
        Assert.Greater(s.stones.Max(t => Mathf.Abs(t.at.z)), FieldWalls.BankFootHalf - 0.2f);
    }

    [Test]
    public void TheFiveVillagesWallsStayWithinTheStoneBudget()
    {
        var plans = new List<(string, VillageDrawing)>
        {
            ("fjord", FjordVillageDrawn.Of(FjordVillage.Plan)),
            ("coastal", CoastalVillageDrawn.Of(CoastalVillage.Plan())),
            ("mountain", MountainVillageDrawn.Of()),
            ("field", FieldVillageDrawn.Of(FieldVillage.Make())),
            ("forest", ForestVillageDrawn.Of()),
        };
        foreach (var (name, v) in plans)
        {
            float metres = 0f;
            foreach (var (line, kind) in v.bounds)
                if (FieldWalls.Laid(kind))
                    for (int i = 1; i < line.Length; i++) metres += Vector2.Distance(line[i - 1], line[i]);
            var s = FieldWalls.Scatter(v.bounds, (x, z) => 0f);
            TestContext.Out?.WriteLine($"{name}: {metres:0} m of wall, {s.stones.Count} stones, {s.tufts.Count} tufts");
            Assert.Less(s.stones.Count, 400000, name);
        }
    }

    [Test]
    public void ARubbleHouseIsFacedInStonesWithItsOpeningsLeftOpen()
    {
        var v = FjordVillageDrawn.Of(FjordVillage.Plan);
        var s = new TestGroundScatter();
        CottageDress.Scatter(s, v.houses);
        int rubble = v.houses.Count(h => h.walling == VillageWalling.Rubble);
        TestContext.Out?.WriteLine($"{v.houses.Count} houses, {rubble} of rubble: {s.stones.Count} stones, {s.tufts.Count} tufts");
        Assert.Greater(rubble, 3);
        Assert.Less(s.stones.Count, rubble * 2500);
        var h0 = v.houses.First(h => h.walling == VillageWalling.Rubble);
        float doorAt = CottageDress.DoorAt(h0);
        var door = CottageDress.Corner(h0) + h0.Across * (doorAt + CottageDress.DoorWide * 0.5f);
        Assert.IsFalse(s.stones.Any(t => Vector2.Distance(new Vector2(t.at.x, t.at.z), door) < 0.25f && t.at.y > h0.floor + 0.3f && t.at.y < h0.floor + 1.5f), "the door is open");
    }
}
