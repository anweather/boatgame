// The birds of the grown home island (C154): their roosts are looked for over the whole island, not a disc of today's size round its middle, every roost stands on its ground and the hunter takes the ridge's height; today's home's birds are as they were.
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
}
