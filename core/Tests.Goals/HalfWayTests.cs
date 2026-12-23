// What is met half way to a shore not walked (HalfWay): the shore's own sign first, then six small things in the order the seed gives, none twice, the same from either end, and nothing on a short hop.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class HalfWayTests
{
    static readonly string[] Cone = { "a plume over the horizon", "pumice rafts" };

    static List<string> MetInTurn(int seed, int from, int to, int crossings)
    {
        var met = new List<string>();
        for (int k = 0; k < crossings; k++)
            if (HalfWay.Meets(seed, from, to, 12f, Cone, met) is { } thing) met.Add(thing);
        return met;
    }

    [Test]
    public void TheShoresOwnSignsComeFirst() => CollectionAssert.AreEqual(Cone, MetInTurn(3, 7, 9, 2));

    [Test]
    public void ThenTheSixSmallThingsEachOnceAndThenOnlyTheSea()
    {
        var met = MetInTurn(3, 7, 9, 20);
        CollectionAssert.AllItemsAreUnique(met);
        CollectionAssert.AreEquivalent(Cone.Concat(HalfWay.Things), met);
    }

    [Test]
    public void ItIsTheSameFromEitherEnd()
    {
        for (int seed = 1; seed <= 20; seed++) CollectionAssert.AreEqual(MetInTurn(seed, 7, 9, 8), MetInTurn(seed, 9, 7, 8));
    }

    [Test]
    public void EveryThingComesFirstSomewhere()
    {
        var first = Enumerable.Range(1, 200).Select(to => HalfWay.Meets(1, 500, to, 12f, Cone, Cone)).ToHashSet();
        CollectionAssert.AreEquivalent(HalfWay.Things, first);
    }

    [Test]
    public void AShortHopMeetsNothing() => Assert.IsNull(HalfWay.Meets(3, 7, 9, HalfWay.LeastKm - 0.1f, Cone, new List<string>()));

    [Test]
    public void TheSignTellsOfTheNextNotMet()
    {
        Assert.AreEqual(Cone[0], HalfWay.SignOf(Cone, new List<string>()));
        Assert.AreEqual(Cone[1], HalfWay.SignOf(Cone, new List<string> { Cone[0] }));
        Assert.AreEqual(Cone[0], HalfWay.SignOf(Cone, Cone));
        Assert.IsNull(HalfWay.SignOf(new string[0], Cone));
    }
}
