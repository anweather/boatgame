// A village's free-standing walls laid stone by stone (C145): a dry-stone wall is two battered faces in courses with a cope along its whole top in varied runs (upright tall and short, slanted, flat caps), no stone in the air over the ground, its courses following a slope; a hedge bank is lower and wider with turf tufts on top and no cope; the five villages' walls stay within a stone budget; a house stands on an underbuild down to the ground where it falls away and is reached by a threshold and steps; a boarded shed has a wide door.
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
            Assert.IsTrue(s.stones.Any(t => Mathf.Abs(t.at.x - x) < 0.35f && Top(t) - foot > FieldWalls.High + 0.04f), $"a cope at {x}");
            Assert.IsTrue(s.stones.Any(t => Mathf.Abs(t.at.x - x) < 0.4f && Bottom(t) < foot + 0.02f), $"a foot at {x}");
        }
    }

    [Test]
    public void ACopeIsNotARowOfLikeTeeth()
    {
        var s = Laid(VillageBound.DryStone);
        var cope = s.stones.Where(t => t.at.y - t.size * t.flat * 0.35f > FieldWalls.Foot(Slope, new Vector2(t.at.x, 0f), Vector2.up, FieldWalls.FootHalf) + FieldWalls.High - 0.02f).ToList();
        Assert.Greater(cope.Count, 12 * 3);
        Assert.Greater(cope.Count(t => Mathf.Abs(t.tilt) > 15f), cope.Count / 8, "slanted runs");
        Assert.Greater(cope.Count(t => t.flat < 0.5f), 2, "flat caps");
        var upright = cope.Where(t => Mathf.Abs(t.tilt) < 10f && t.flat > 1f).Select(t => t.size * t.flat).ToList();
        Assert.Greater(upright.Max() - upright.Min(), 0.12f, "tall and short");
        Assert.IsTrue(s.stones.All(t => t.laid), "every stone laid");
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
        var plans = new List<(string, SettlementPlan)>
        {
            ("fjord", TestGroundVillages.Plan(FjordVillage.Key)),
            ("coastal", TestGroundVillages.Plan(CoastalVillage.Key)),
            ("mountain", TestGroundVillages.Plan(MountainVillage.Key)),
            ("field", TestGroundVillages.Plan(FieldVillage.Key)),
            ("forest", TestGroundVillages.Plan(ForestVillage.Key)),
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
    public void AHouseStandsOnAnUnderbuildDownToTheGroundAndIsReachedByAStep()
    {
        var v = TestGroundVillages.Plan(FjordVillage.Key);
        var h = v.buildings.First(x => x.chimney && x.walling == VillageWalling.Limewash);
        float Falling(float x, float z) => h.floor - 0.9f - 0.15f * Vector2.Dot(new Vector2(x, z) - h.at, h.front);
        var s = new TestGroundScatter();
        CottageDress.Scatter(s, new[] { h }, Falling);
        Assert.Greater(s.stones.Count(t => t.laid), s.stones.Count * 0.8f, "the faces laid, the trodden steps not");
        float lowest = s.stones.Min(t => t.at.y - t.size * t.flat * 0.85f);
        Assert.Less(lowest, h.floor - 0.9f, "an underbuild down to the ground");
        Assert.Less(s.stones.Max(t => t.at.y), h.floor + 0.6f, "a washed house's plinth only");
        var door = CottageDress.Corner(h) + h.Across * (CottageDress.DoorAt(h) + CottageDress.DoorWide * 0.5f);
        var steps = s.stones.Where(t => Vector2.Distance(new Vector2(t.at.x, t.at.z), door) < 2.2f && t.size > CottageDress.DoorWide).ToList();
        Assert.GreaterOrEqual(steps.Count, 3, "a threshold and steps down");
        Assert.AreEqual(h.floor + 0.02f, steps.Max(t => t.at.y - t.size * t.flat * 0.35f + t.size * t.flat * 0.5f), 0.03f, "the threshold at the floor");
    }

    [Test]
    public void ABoardedShedHasAWideDoor()
    {
        var v = TestGroundVillages.Plan(FjordVillage.Key);
        var shed = v.buildings.First(x => !x.chimney && CottageDress.Boards(x.walling) && x.wide > CottageDress.BigDoorFrom);
        var door = CottageDress.Openings(shed, CottageDress.DoorAt(shed)).First(p => p.o.IsDoor);
        Assert.Greater(door.o.wide, 1.9f);
        Assert.AreEqual(0, door.side);
    }

    [Test]
    public void ARubbleHouseIsFacedInStonesWithItsOpeningsLeftOpen()
    {
        var v = TestGroundVillages.Plan(FjordVillage.Key);
        var s = new TestGroundScatter();
        CottageDress.Scatter(s, v.buildings);
        int rubble = v.buildings.Count(h => h.walling == VillageWalling.Rubble);
        TestContext.Out?.WriteLine($"{v.buildings.Count} houses, {rubble} of rubble: {s.stones.Count} stones, {s.tufts.Count} tufts");
        Assert.Greater(rubble, 3);
        Assert.Less(s.stones.Count, rubble * 2500);
        var h0 = v.buildings.First(h => h.walling == VillageWalling.Rubble);
        float doorAt = CottageDress.DoorAt(h0);
        var door = CottageDress.Corner(h0) + h0.Across * (doorAt + CottageDress.DoorWide * 0.5f);
        Assert.IsFalse(s.stones.Any(t => Vector2.Distance(new Vector2(t.at.x, t.at.z), door) < 0.25f && t.at.y > h0.floor + 0.3f && t.at.y < h0.floor + 1.5f), "the door is open");
    }
}
