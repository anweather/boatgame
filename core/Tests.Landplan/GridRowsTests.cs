// An island's grid made across the cores (C158) is the same, point for point, as made on one thread, today's home island and the grown one.
using NUnit.Framework;
using UnityEngine;

public class GridRowsTests
{
    [Test]
    public void EveryRowIsMadeOnce()
    {
        foreach (int rows in new[] { 1, GridRows.FewestToSplit - 1, GridRows.FewestToSplit, 805 })
        {
            var seen = new int[rows];
            GridRows.Each(rows, j => System.Threading.Interlocked.Increment(ref seen[j]));
            foreach (int s in seen) Assert.AreEqual(1, s);
        }
    }

    [TestCase(false), TestCase(true)]
    public void TheHeightsAreTheSameAsOnOneThread(bool grown)
    {
        var plan = grown ? IslandPlan.MakeGrownHome(1) : IslandPlan.MakeHome(1);
        var split = BeachPlants.Heights(plan, out int n, out float step);
        for (int j = 0; j < n; j += 7)
            for (int i = 0; i < n; i++)
                Assert.AreEqual(plan.Height(plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step)), split[j * n + i], $"at row {j}, point {i}");
    }
}
