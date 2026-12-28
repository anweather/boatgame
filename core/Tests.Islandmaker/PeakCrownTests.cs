// The crown of the peak as its plan (PeakCrown) and its pieces (PeakWorks) say it: its pinnacles stand apart with air between, its bridges are no steeper than a hanging bridge can be, no house stands in another or in a way, the bowl is brimful and forty metres across, and everything said to stir is a piece of the plan. That a body can walk all of it is held on what is drawn (tools/walk-page/crown.test.mjs).
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PeakCrownTests
{
    static CrownPlan Plan => PeakCrown.Plan;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    [Test]
    public void ItIsATownOfThePlannedSizeWithItsBowlOnTheHighestRock()
    {
        Assert.That(Plan.houses.Count, Is.InRange(25, 40));
        Assert.AreEqual(Plan.houses.Count, Plan.houses.Select(h => h.name).Distinct().Count());
        Assert.AreEqual(PeakCrown.Crown, Plan.stacks.OrderByDescending(s => s.terraces.Max(t => t.level)).First().name);
        Assert.AreEqual(20f, Plan.basinRound);
        Assert.AreEqual(2600f, Plan.basin.y - PeakCrown.SeaLevel, 0.5f);
    }

    [Test]
    public void OnlyAirLiesUnderEveryBridgeAndNoneIsTooSteepOrTooLong()
    {
        foreach (var b in Plan.bridges)
        {
            Assert.That(b.Long, Is.LessThan(90f), b.name);
            Assert.That(Mathf.Abs(b.to.y - b.from.y) / b.Long, Is.LessThan(0.32f), b.name);
            for (float u = 0.25f; u < 0.76f; u += 0.05f) Assert.That(PeakCrown.TopAt(Plan, Flat(b.At(u))), Is.LessThan(b.At(u).y - 20f), $"{b.name} at {u:0.00}");
        }
        Assert.That(Plan.bridges.Max(b => b.Long), Is.GreaterThan(70f));
    }

    [Test]
    public void NoHouseStandsInAnotherOrInAWay()
    {
        foreach (var h in Plan.houses)
        {
            float round = Mathf.Min(h.wide, h.deep) * 0.5f;
            foreach (var o in Plan.houses.Where(o => o != h && Mathf.Abs(o.floor - h.floor) < 6f)) Assert.That(Vector2.Distance(h.at, o.at), Is.GreaterThan(round + Mathf.Min(o.wide, o.deep) * 0.5f - 0.1f), $"{h.name} and {o.name}");
            foreach (var w in Plan.ways.Where(w => !w.door))
                for (int i = 1; i < w.line.Length; i++)
                    for (float t = 0f; t <= 1f; t += 0.1f)
                    {
                        var p = Vector3.Lerp(w.line[i - 1], w.line[i], t);
                        if (Mathf.Abs(p.y - h.floor) < 5f) Assert.That(Vector2.Distance(Flat(p), h.at), Is.GreaterThan(round), $"{w.name} goes through {h.name}");
                    }
        }
    }

    [Test]
    public void NoWayIsSteeperThanAStair()
    {
        foreach (var w in Plan.ways)
            for (int i = 1; i < w.line.Length; i++)
            {
                float run = Vector2.Distance(Flat(w.line[i - 1]), Flat(w.line[i])), rise = Mathf.Abs(w.line[i].y - w.line[i - 1].y);
                if (rise > 0.45f) Assert.That(rise / run, Is.LessThan(0.8f), $"{w.name}, part {i}");
            }
    }

    [Test]
    public void EverythingThatStirsIsOnePieceOfThePlan()
    {
        var place = PlaceList.Find(PeakCrown.Key);
        var pieces = place.Plan.pieces.Select(p => p.recipe.type).ToList();
        var stirs = place.stirs().ToList();
        foreach (var s in stirs) Assert.AreEqual(1, pieces.Count(p => p == s.piece), s.piece);
        foreach (string p in pieces.Where(p => p.StartsWith(PeakWorks.Stirs))) Assert.IsTrue(stirs.Any(s => s.piece == p), $"{p} is not said to move");
        CollectionAssert.IsSubsetOf(stirs.Select(s => s.kind).Distinct(), new[] { "bridge", "net", "cloth", "kite", "span", "chair" });
    }

    [Test]
    public void AHouseThatHangsHasAirUnderItAndItsDoorOnRock()
    {
        foreach (var h in Plan.houses.Where(h => h.hangs))
        {
            Assert.That(PeakCrown.TopAt(Plan, h.at - h.front * (h.deep * 0.45f)), Is.LessThan(h.floor - 20f), $"{h.name} hangs over nothing");
            Assert.That(PeakCrown.TopAt(Plan, h.Door + h.front * 0.8f), Is.EqualTo(h.floor).Within(0.35f), $"{h.name}'s door");
        }
    }
}
