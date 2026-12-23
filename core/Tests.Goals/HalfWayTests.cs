// What is met half way to a shore somebody told of (HalfWay): six small things in the order the seed gives, none twice, the same from either end, a whale only over a whale's road, nothing on a short hop, and each lying near the middle of the straight way in open water or not at all.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HalfWayTests
{
    static List<string> MetInTurn(int seed, long from, long to, int crossings, bool whales = true)
    {
        var met = new List<string>();
        for (int k = 0; k < crossings; k++)
            if (HalfWay.Meets(seed, from, to, 12f, whales, met) is { } thing) met.Add(thing);
        return met;
    }

    [Test]
    public void TheSixSmallThingsEachOnceAndThenOnlyTheSea() => CollectionAssert.AreEquivalent(HalfWay.Things, MetInTurn(3, 7, 9, 20));

    [Test]
    public void AWhaleOnlyWhereHerRoadIsCrossed() => CollectionAssert.AreEquivalent(HalfWay.Things.Where(t => t != HalfWay.Whale), MetInTurn(3, 7, 9, 20, false));

    [Test]
    public void ItIsTheSameFromEitherEnd()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            CollectionAssert.AreEqual(MetInTurn(seed, 7, 9, 8), MetInTurn(seed, 9, 7, 8));
            Vector2 a = new(0f, 0f), b = new(9000f, 4000f);
            Assert.IsTrue(HalfWay.Where(seed, 7, 9, a, b, _ => 9999f, out var out_));
            Assert.IsTrue(HalfWay.Where(seed, 9, 7, b, a, _ => 9999f, out var back));
            Assert.Less((out_ - back).magnitude, 0.1f);
        }
    }

    [Test]
    public void EveryThingComesFirstSomewhere()
    {
        var first = Enumerable.Range(1, 200).Select(to => HalfWay.Meets(1, 500, to, 12f, true, new List<string>())).ToHashSet();
        CollectionAssert.AreEquivalent(HalfWay.Things, first);
    }

    [Test]
    public void AShortHopMeetsNothing() => Assert.IsNull(HalfWay.Meets(3, 7, 9, HalfWay.LeastKm - 0.1f, true, new List<string>()));

    [Test]
    public void ItLiesByTheMiddleOfTheWayAndACrewMayPassItUnseen()
    {
        Vector2 a = Vector2.zero, b = new(0f, 10000f);
        for (int to = 1; to < 60; to++)
        {
            Assert.IsTrue(HalfWay.Where(1, 500, to, a, b, _ => 9999f, out var at));
            Assert.AreEqual(5000f, at.y, 1f);
            Assert.That(Mathf.Abs(at.x), Is.InRange(HalfWay.Aside * 0.44f, HalfWay.Aside));
        }
    }

    [Test]
    public void AnIslandInTheMiddleMovesItAlongAndAFullSeaLeavesItOut()
    {
        Vector2 a = Vector2.zero, b = new(0f, 10000f), isle = new(0f, 5000f);
        Assert.IsTrue(HalfWay.Where(1, 500, 7, a, b, p => (p - isle).magnitude - 300f, out var at));
        Assert.GreaterOrEqual((at - isle).magnitude, HalfWay.Clear + 300f);
        Assert.IsFalse(HalfWay.Where(1, 500, 7, a, b, _ => 0f, out _));
    }

    [Test]
    public void TheSignTellsOfTheNextNotMet()
    {
        var cone = new[] { "a plume over the horizon", "pumice rafts" };
        Assert.AreEqual(cone[0], HalfWay.SignOf(cone, new List<string>()));
        Assert.AreEqual(cone[1], HalfWay.SignOf(cone, new List<string> { cone[0] }));
        Assert.IsNull(HalfWay.SignOf(new string[0], cone));
    }
}
