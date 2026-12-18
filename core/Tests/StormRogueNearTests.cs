// A great storm's rogue waves near a place (B163, StormRogues): Near lists exactly the rogues the seed puts within the reach and from the start of the time asked up to its end, no more and no fewer; how long a rogue is follows the sea's significant height between 60 and 260 m and its height 0.9 of it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

public class StormRogueNearTests
{
    [Test]
    public void NearListsExactlyTheRoguesWithinTheReachAndTheTime()
    {
        var found = new List<StormRogues.Rogue>();
        foreach (var (seed, x, z, reach, from, to) in new[] { (1, 0.0, 0.0, 3000.0, 0.0, 3600.0), (7, -4100.0, 2900.0, 1500.0, 900.0, 4500.0), (12, 10000.0, -10000.0, 600.0, 300.0, 1500.0) })
        {
            StormRogues.Near(seed, x, z, reach, from, to, found);
            var want = new List<(long, long, long)>();
            for (long n = (long)Math.Floor(from / StormRogues.Slot) - 1; n <= (long)Math.Floor(to / StormRogues.Slot) + 1; n++)
                for (long j = (long)Math.Floor((z - reach) / StormRogues.Cell) - 1; j <= (long)Math.Floor((z + reach) / StormRogues.Cell) + 1; j++)
                    for (long i = (long)Math.Floor((x - reach) / StormRogues.Cell) - 1; i <= (long)Math.Floor((x + reach) / StormRogues.Cell) + 1; i++)
                    {
                        if (!StormRogues.In(seed, i, j, n, out var r)) continue;
                        if (r.Time < from || r.Time >= to) continue;
                        if ((r.X - x) * (r.X - x) + (r.Z - z) * (r.Z - z) > reach * reach) continue;
                        want.Add((r.I, r.J, r.N));
                    }
            Assert.That(found.Select(r => (r.I, r.J, r.N)).OrderBy(k => k), Is.EqualTo(want.OrderBy(k => k)), $"seed {seed} round ({x}, {z})");
            Assert.That(found.Select(r => (r.I, r.J, r.N)).Distinct().Count(), Is.EqualTo(found.Count), "none twice");
        }
    }

    [Test]
    public void ItsLengthFollowsTheSeaBetweenItsLeastAndMost()
    {
        Assert.That(StormRogues.Length(1.0), Is.EqualTo(StormRogues.LeastLength));
        Assert.That(StormRogues.Length(40.0), Is.EqualTo(StormRogues.MostLength));
        Assert.That(StormRogues.Length(6.0), Is.EqualTo(96.0).Within(1e-9));
        Assert.That(StormRogues.Height(6.0), Is.EqualTo(5.4).Within(1e-9));
    }
}
