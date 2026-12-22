using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Where a shore stands steep out of deep water (B160): the forest island's weather cliffs are found all along that side, each facing out to sea, and none on the home village's beach.
public class SeaCliffsTests
{
    const int Seed = 1;

    [Test]
    public void TheForestIslandsWeatherSideIsCliffAllAlong()
    {
        var forest = IslandPlan.Forest(Seed);
        var feet = SeaCliffs.Of(new IslandSeen(forest));
        var weather = feet.Where(f => forest.tall.OnTheWeatherSide(f.at)).ToArray();
        Assert.That(weather.Length, Is.GreaterThan(60), $"{weather.Length} cliff feet on the weather side of {feet.Length}");
        foreach (var f in weather)
        {
            Assert.That(Vector2.Dot(f.facing, (f.at - forest.centre).normalized), Is.GreaterThan(0f), $"a foot at {f.at} faces {f.facing}, back toward the island");
            Assert.That(forest.Height(f.at), Is.LessThan(0f), $"a foot at {f.at} is not in the water");
            Assert.That(f.high, Is.GreaterThan(SeaCliffs.RisesAtLeast));
        }
    }

    [Test]
    public void TheVillagesBeachHasNoCliff()
    {
        var home = IslandPlan.Home(Seed);
        var feet = SeaCliffs.Of(new IslandSeen(home));
        var near = feet.Where(f => (f.at - home.DockHead).magnitude < 120f).ToArray();
        Assert.That(near.Length, Is.EqualTo(0), near.Length > 0 ? $"a cliff foot at {near[0].at}, {(near[0].at - home.DockHead).magnitude:0} m from the dock" : "");
    }

    [Test]
    public void TheSameIslandGivesTheSameFeet()
    {
        var a = SeaCliffs.Of(new IslandSeen(IslandPlan.Forest(Seed)));
        var b = SeaCliffs.Of(new IslandSeen(IslandPlan.Forest(Seed)));
        Assert.That(b.Length, Is.EqualTo(a.Length));
        for (int i = 0; i < a.Length; i++) Assert.That(b[i].at, Is.EqualTo(a[i].at));
    }
}
