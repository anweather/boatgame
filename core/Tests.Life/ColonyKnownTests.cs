// The birds remember only the islands asked about last, for each remembers its whole island: of many flown past, no more than MostKnown stay, those far behind go sooner, and one forgotten has the same birds again.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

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

    [Test]
    public void AnIslandFarBehindIsForgottenAndTheOnesNearAreNot()
    {
        var here = Islands().OrderBy(p => p.centre.x).First().centre;
        var there = here + new Vector2(60000f, 0f);
        List<Colony> birds = new(), again = new();
        var islands = new List<IslandPlan>();
        Colony.Near(1, here, 1500f, birds, islands);
        int known = Colony.KnownNow;
        Assert.Greater(known, 0);
        string told = Told(birds);
        Colony.Near(1, here + new Vector2(300f, 0f), 1500f, again, islands);
        Assert.GreaterOrEqual(Colony.KnownNow, known);
        Colony.Near(1, here, 1500f, again, islands);
        CollectionAssert.AreEqual(birds, again, "asked again near by they are the same birds, not others like them");
        Colony.Near(1, there, 1500f, again, islands);
        foreach (var plan in islands) Assert.Less(World.Distance(plan.centre, there), Colony.FarBehind);
        Assert.LessOrEqual(Colony.KnownNow, islands.Count);
        Colony.Near(1, here, 1500f, again, islands);
        Assert.AreEqual(told, Told(again));
    }
}
