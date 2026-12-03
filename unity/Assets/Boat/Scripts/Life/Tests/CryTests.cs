using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// Whose cries are heard where (B63): the ears look for colonies on the islands within WorldSound.ColoniesWithin (2.5 km) of them, so every bird must stay within that of its own island for its cries to be heard wherever it flies. Each colony's furthest bird by day, over a day and a half of the clock, is checked against it.
public class CryTests
{
    const float Searched = 2500f;

    [Test]
    public void EveryBirdIsHeardWhereverItFlies()
    {
        var all = new List<Colony>();
        var islands = new List<IslandPlan>();
        Colony.Near(1, Vector2.zero, 6000f, all, islands);
        Assert.Greater(all.Count, 5);
        float furthest = 0f;
        foreach (var c in all)
        {
            var roost = new Vector2(c.roost.x, c.roost.z);
            var far = roost;
            for (double clock = 3600.0; clock < 3600.0 * 36; clock += 97.0)
                for (int i = 0; i < Mathf.Min(c.count, 10); i++)
                {
                    var b = c.At(i, 8f + (float)(clock / 3600.0 % 8.0), clock, 0f);
                    var xz = new Vector2(b.at.x, b.at.z);
                    if ((xz - roost).sqrMagnitude > (far - roost).sqrMagnitude) far = xz;
                }
            furthest = Mathf.Max(furthest, (far - roost).magnitude);
            IslandPlan.Near(1, far, Searched, islands);
            Assert.IsTrue(islands.Exists(p => p.seed == c.island.seed && p.centre == c.island.centre), $"a {c.kind.name} {(far - roost).magnitude:0} m from its roost, at ({far.x:0}, {far.y:0})");
        }
        TestContext.Out?.WriteLine($"the furthest bird from its roost: {furthest:0} m");
    }
}
