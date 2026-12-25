// The bone city's landing quarter as a town (docs/design/studies/city-from-ground/quarters/bone/town.md): water and a green near every home, most people working away from their own door, a lamp in reach, something tall to steer by, no lane busier than the main way, a way out by every gate, no two homes furnished alike. That a person can walk all of it is TownsWalkedTests'.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BoneTownTests
{
    [Test]
    public void ItWorksAsATown()
    {
        var plan = TestGroundVillages.Plan(BoneLanding.Key);
        foreach (var h in BoneTownSums.Homes)
        {
            Assert.LessOrEqual(h.water, 100f, $"{h.house.name}: its walk to water");
            if (h.home.children > 0) Assert.LessOrEqual(h.green, 150f, $"{h.house.name}: its children's walk to a green");
        }
        Assert.Less(BoneTownSums.Homes.Count(h => h.work < 0.1f), BoneTownSums.Homes.Length / 2);
        Assert.Greater(BoneTownSums.Lit(plan, w => w.kind is BoneWayKind.Spine or BoneWayKind.Stair, 7.5f), 0.95f, "a lamp in reach on the main way");
        Assert.Greater(BoneTownSums.Lit(plan, _ => true, 12.5f), 0.8f, "a lamp in reach on all the ways");
        Assert.Greater(BoneTownSums.Seen(), 0.8f, "something tall to steer by");
        foreach (BoneHour hour in Enum.GetValues(typeof(BoneHour)))
        {
            int main = Mathf.Max(BoneTownSums.Busiest(hour, BoneLandingWays.Spine), BoneTownSums.Busiest(hour, BoneLandingWays.Stair));
            foreach (var w in BoneLandingWays.All.Where(w => w.kind is BoneWayKind.Lane or BoneWayKind.Path)) Assert.LessOrEqual(BoneTownSums.Busiest(hour, w.name), main, $"{w.name} is busier than the main way at {hour}");
        }
        foreach (var (_, name) in BoneTownGround.WallGates)
        {
            var gate = plan.pieces.Single(p => p.recipe.type == name);
            Assert.IsTrue(BoneLandingWays.All.Any(w => w.Off(new Vector2(gate.corner.x, gate.corner.z), out _, out _) < 1f), $"no way goes out by {name}");
        }
    }

    [Test]
    public void NoTwoHomesAreFurnishedAlike()
    {
        var told = BoneHomes.All.GroupBy(h => h.Told).Where(g => g.Count() > 1).Select(g => string.Join(" and ", g.Select(h => h.name))).ToList();
        Assert.IsEmpty(told, string.Join("; ", told));
        foreach (var h in BoneLanding.Houses.Where(h => h.lived)) Assert.IsNotNull(BoneHomes.Of(h.name));
    }
}
