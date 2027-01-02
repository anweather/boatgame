// A river's bank gives way to rock cut from under it (RiversOffTheRock, brief 716): a river runs north over flat ground whose rock is cut six metres down in the eastern half. The squares of its banks over the cut are left to the rock, but not one the water lies in or beside, nor any in the west, nor any at all where the rock lies close under the turf.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RiversOffTheRockTests
{
    const float Step = 4f, Half = 80f, RiverAt = -0.5f, Level = -0.4f, Wide = 1.5f;
    const int N = 41;

    static RiverGround River()
    {
        var course = new RiverCourse("made up", 716, new[] { new RiverAsked(RiverAt, -60f, Level + 0.6f, Wide, 0f), new RiverAsked(RiverAt, 0f, Level + 0.3f, Wide, 0f), new RiverAsked(RiverAt, 60f, Level, Wide, 0f) });
        return new RiverGround(null, new RiverLand(716, _ => 0f, new List<RiverCourse> { course }, new List<RiverStill>()));
    }

    static List<Vector2> Left(float deep, out RiverGround river)
    {
        river = River();
        var squares = RiversOffTheRock.Hanging(river, river.Fine(Vector2.zero), new SkinOffTheRockTests.CutInTheEast(Half, deep), _ => 0f, N, Step, Half, Vector2.zero);
        return squares.Select(c => new Vector2(c % N + 0.5f, c / N + 0.5f) * Step - Vector2.one * Half).ToList();
    }

    [Test]
    public void TheBankOverTheCutIsTheRocks()
    {
        var left = Left(6f, out _);
        Assert.That(left.Count, Is.GreaterThan(10));
        Assert.That(left.All(p => p.x > 0f), "only where the rock was cut");
    }

    [Test]
    public void WhereTheWaterLiesTheGroundStays()
    {
        foreach (var p in Left(6f, out var river))
            for (int k = 0; k < 25; k++) Assert.That(river.land.WaterNear(p + new Vector2(k % 5 - 2, k / 5 - 2) * (Step / 4f), 0f, 0f), Is.False, $"water in the square at {p}");
    }

    [Test]
    public void OverRockCloseUnderItNothingGivesWay() => Assert.That(Left(0.8f, out _), Is.Empty);
}
