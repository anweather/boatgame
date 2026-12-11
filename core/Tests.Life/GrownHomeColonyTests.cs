// The birds of the grown home island (C154): their roosts are looked for over the whole island, not a disc of today's size round its middle, every roost stands on its ground and the hunter takes the ridge's height; today's home's birds are as they were; a perched bird sits on the island's ground at its spot, read once and kept (C158).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GrownHomeColonyTests
{
    [Test]
    public void TheColonyRoostsOnTheWholeIslandAndTheHunterOnTheRidge()
    {
        var p = IslandPlan.MakeGrownHome(1);
        var colonies = new List<Colony>();
        Colony.Of(p, colonies);
        Assert.IsNotEmpty(colonies);
        float highest = 0f;
        foreach (var c in colonies)
        {
            var at = new Vector2(c.roost.x, c.roost.z);
            TestContext.Out?.WriteLine($"COLONY {c.kind.name}: {c.count} roost at {c.roost} ({p.Extent.Local(at).magnitude:0} of {p.Extent.radius:0} m out)");
            Assert.GreaterOrEqual(p.Height(at), 0f, $"{c.kind.name}: roosts on the island");
            Assert.Less(p.Extent.Local(at).magnitude, p.Extent.radius * 1.3f, $"{c.kind.name}: within the island's reach");
            if (c.kind.hunter) highest = Mathf.Max(highest, c.roost.y);
        }
        if (highest > 0f) Assert.Greater(highest, p.Extent.peak * 0.6f, "the hunter on the ridge");
        var today = new List<Colony>();
        Colony.Of(IslandPlan.MakeHome(1), today);
        foreach (var c in today) Assert.Less(new Vector2(c.roost.x - World.HomeCentre.x, c.roost.z - World.HomeCentre.y).magnitude, 118f * 1.3f + 1f, "today's home's birds as they were");
    }

    [TestCase(false), TestCase(true)]
    public void APerchedBirdSitsOnTheGroundAtItsSpotEachTimeItIsAsked(bool grown)
    {
        var p = grown ? IslandPlan.MakeGrownHome(1) : IslandPlan.MakeHome(1);
        var colonies = new List<Colony>();
        Colony.Of(p, colonies);
        int perched = 0;
        foreach (var c in colonies)
            for (int bird = 0; bird < c.count; bird++)
            {
                var first = c.At(bird, 2f, 0.0, 0f);
                if (!first.perched || first.doing == BirdDoing.Alarmed) continue;
                perched++;
                Assert.AreEqual(Mathf.Max(p.Height(new Vector2(first.at.x, first.at.z)), 0.4f) + 0.12f, first.at.y, 1e-4f, $"{c.kind.name} {bird}: on the ground");
                Assert.AreEqual(first.at, c.At(bird, 2.5f, 1800.0, 0f).at, $"{c.kind.name} {bird}: the same spot later in the night");
            }
        Assert.Greater(perched, 10);
    }
}
