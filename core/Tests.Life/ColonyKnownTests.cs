// The birds remember only the islands asked about last, for each remembers its whole island: of many flown past, no more than MostKnown stay, and one forgotten has the same birds again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[NonParallelizable, Property("Alone", "empties what the process knows of the birds' colonies")]
public class ColonyKnownTests
{
    [SetUp, TearDown]
    public void Forgotten() => Colony.Forget();

    static List<IslandPlan> Islands()
    {
        var plans = new List<IslandPlan>();
        for (int j = -8; j <= 8; j++)
            for (int i = -8; i <= 8; i++)
                if (IslandPlan.For(1, i, j) is { } plan) plans.Add(plan);
        return plans;
    }

    static string Told(List<Colony> all) => string.Join("; ", all.Select(c => $"{c.kind.name} {c.count} {c.crowd} {c.roost.x:R} {c.roost.y:R} {c.roost.z:R}"));

    [Test]
    public void OfManyIslandsFlownPastTheLastAskedStayAndAForgottenOneIsTheSameAgain()
    {
        var plans = Islands();
        Assert.Greater(plans.Count, Colony.MostKnown + 10);
        var first = new List<Colony>();
        Colony.Of(plans[0], first);
        foreach (var plan in plans.Skip(1)) Colony.Of(plan, new List<Colony>());
        Assert.AreEqual(Colony.MostKnown, Colony.KnownNow);
        var again = new List<Colony>();
        Colony.Of(plans[0], again);
        Assert.AreEqual(Told(first), Told(again));
        var kept = new List<Colony>();
        Colony.Of(plans[^1], kept);
        var asked = new List<Colony>();
        Colony.Of(plans[^1], asked);
        CollectionAssert.AreEqual(kept, asked);
        Assert.AreEqual(Colony.MostKnown, Colony.KnownNow);
    }
}
