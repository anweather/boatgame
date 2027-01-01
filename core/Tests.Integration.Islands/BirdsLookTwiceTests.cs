// The birds round one place of the sailing world are made once: the look that comes every two seconds, with each pirate's look round its own home, finds the birds of the look before, wherever one stands, though the pirates live far apart.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "puts the made islands in place of the hand-made ones (IslandPlan.Source) and empties what the process knows of the birds")]
public class BirdsLookTwiceTests
{
    const float DrawnWithin = 1500f, Noon = 12f;

    [SetUp]
    public void Made()
    {
        MadeIslands.Use(true);
        Colony.Forget();
    }

    [TearDown]
    public void Stop()
    {
        Colony.Forget();
        MadeIslands.Stop();
    }

    static List<Colony> Looked(Vector2 eye)
    {
        List<Colony> all = new(), scratch = new();
        List<IslandPlan> islands = new(), others = new();
        Colony.Near(1, eye, DrawnWithin, all, islands);
        foreach (var c in all)
            if (c.kind.pirate) Colony.Robbed(1, c, Noon, 0.0, null, scratch, others);
        return all;
    }

    [TestCase(546f, 877f)]
    [TestCase(29806f, 36494f)]
    [TestCase(79040f, 27490f)]
    [TestCase(85115f, 29718f)]
    public void TheSecondLookFindsTheBirdsOfTheFirst(float x, float z)
    {
        var eye = new Vector2(x, z);
        IslandPlan.Focus = eye;
        var first = Looked(eye);
        var second = Looked(eye);
        TestContext.Out?.WriteLine($"{first.Count} colonies, {first.Count(c => c.kind.pirate)} of pirates, {Colony.KnownNow} islands known");
        CollectionAssert.AreEqual(first, second);
    }
}
