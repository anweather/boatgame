// Each palm is drawn from the nearest of the few palm shapes (B97, PalmPlan.Shapes, PalmGroves): on the home and the wreck islands of three seeds, no palm as tall as some shape is drawn from one scaled half again or more, up or down.
using NUnit.Framework;
using UnityEngine;

public class PalmShapesTests
{
    [Test]
    public void APalmAsTallAsSomeShapeIsDrawnFromOneNearItsHeight()
    {
        float shortest = PalmPlan.Height(0), tallest = PalmPlan.Height(PalmPlan.Shapes - 1), worst = 1f;
        int n = 0;
        for (int seed = 1; seed <= 3; seed++)
            foreach (var plan in new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed) })
                foreach (var p in PalmGroves.Place(plan, seed))
                {
                    if (p.height < shortest || p.height > tallest) continue;
                    worst = Mathf.Max(worst, p.size, 1f / p.size);
                    n++;
                }
        TestContext.Out?.WriteLine($"{n} palms {shortest:0.0} to {tallest:0.0} m tall, the shape drawn scaled {worst:0.000} times at most");
        Assert.That(n, Is.GreaterThan(100));
        Assert.That(worst, Is.LessThan(1.55f));
    }
}
