using NUnit.Framework;
using UnityEngine;

// The far view's keys (B443): a skyline beside a far shape meets it whatever round of the world the island was handed in, while far shapes in two rounds stay apart.
public class FarKeysTests
{
    static readonly Vector2[] NearTheSeam = { new Vector2(World.West + 2500f, 4200f), new Vector2(World.East - 3100f, -8700f), new Vector2(0f, 300f), new Vector2(World.West + 0.4f, 0f) };

    [Test]
    public void ACentreAndTheSameCentreARoundAwayHaveOneBesideKey()
    {
        foreach (var c in NearTheSeam)
        {
            long key = FarKeys.Beside(c);
            Assert.AreEqual(key, FarKeys.Beside(c + new Vector2(World.Around, 0f)), $"{c} a round east");
            Assert.AreEqual(key, FarKeys.Beside(c - new Vector2(World.Around, 0f)), $"{c} a round west");
            Assert.AreEqual(key, FarKeys.Beside(c + new Vector2(2f * World.Around, 0f)), $"{c} two rounds east");
        }
    }

    [Test]
    public void AnIslandPlanMovedARoundMeetsItsSkyline()
    {
        var plans = new System.Collections.Generic.List<IslandPlan>();
        IslandPlan.Near(1, World.HomeCentre, 30000f, plans);
        Assert.That(plans.Count, Is.GreaterThan(0));
        foreach (var p in plans)
        {
            long skyline = FarKeys.Beside(p.centre);
            Assert.AreEqual(skyline, FarKeys.Beside(p.Moved(World.Around).centre), $"{p.kind} at {p.centre} moved east");
            Assert.AreEqual(skyline, FarKeys.Beside(p.Moved(-World.Around).centre), $"{p.kind} at {p.centre} moved west");
        }
    }

    [Test]
    public void FarShapesInTwoRoundsKeepTheirOwnKeys()
    {
        foreach (var c in NearTheSeam)
            Assert.AreNotEqual(FarKeys.Of(c), FarKeys.Of(c + new Vector2(World.Around, 0f)), $"{c}");
    }

    [Test]
    public void TwoIslandsDoNotShareABesideKey()
    {
        for (int i = 0; i < NearTheSeam.Length; i++)
            for (int j = i + 1; j < NearTheSeam.Length; j++)
                Assert.AreNotEqual(FarKeys.Beside(NearTheSeam[i]), FarKeys.Beside(NearTheSeam[j]));
    }
}
