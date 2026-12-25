// The flight a film's camera takes (FilmWay): through its points at their speeds, without a jump, banked into its turns, looking where it is told, and the same every time.
using NUnit.Framework;
using UnityEngine;

public class FilmWayTests
{
    const string Round = "0 20 0 100 5\n500 20 0 100 5.5\n900 40 400 200 6 look=0:0:0\n500 60 800 100 6.5\n0 60 800 100 7  # home again\n";

    [Test]
    public void ItGoesThroughItsPointsAndStartsAndEndsAtTheirSpeedsAndHours()
    {
        var way = ViewList.Way(Round);
        foreach (var p in new[] { new Vector3(0f, 20f, 0f), new Vector3(500f, 20f, 0f), new Vector3(900f, 40f, 400f), new Vector3(500f, 60f, 800f) })
        {
            float nearest = float.MaxValue;
            for (int f = 0; f < way.Frames; f++) nearest = Mathf.Min(nearest, (way.At(f).at - p).magnitude);
            Assert.Less(nearest, 5f, $"near {p}");
        }
        Assert.AreEqual(100f, way.At(0).speed, 3f);
        Assert.AreEqual(5f, way.At(0).hour, 0.01f);
        Assert.AreEqual(7f, way.At(way.Frames).hour, 0.05f);
    }

    [Test]
    public void NothingJumps()
    {
        var way = ViewList.Way(Round);
        for (int f = 2; f < way.Frames; f++)
        {
            var (a, b, c) = (way.At(f - 2), way.At(f - 1), way.At(f));
            Assert.Less((c.at - 2f * b.at + a.at).magnitude * FilmWay.Rate, 6f, $"the speed at frame {f}");
            Assert.Less(Vector3.Angle(b.turn * new Vector3(1f, 1f, 1f), c.turn * new Vector3(1f, 1f, 1f)), 4f, $"the turn at frame {f}");
            Assert.GreaterOrEqual(c.hour, b.hour);
        }
    }

    [Test]
    public void ItLeansIntoATurnAndLooksWhereItIsTold()
    {
        var way = ViewList.Way("0 50 0 100 6\n400 50 0 100 6\n560 50 -160 100 6\n560 50 -600 100 6\n");
        float most = 0f;
        for (int f = 0; f < way.Frames; f++) most = Mathf.Min(most, (way.At(f).turn * Vector3.right).y);
        Assert.Less(most, -0.2f, "a turn to the right leans to the right");
        var looks = ViewList.Way(Round);
        float least = 180f;
        for (int f = 0; f < looks.Frames; f++) least = Mathf.Min(least, Vector3.Angle(looks.At(f).turn * Vector3.forward, -looks.At(f).at));
        Assert.Less(least, 12f);
    }

    [Test]
    public void WhatIsNotAWayIsRefused()
    {
        foreach (var bad in new[] { "0 0 0 1 1\n1 1 1 1 1", "0 0 0 0 1\n1 1 1 1 1\n2 2 2 2 2", "0 0 0 1\n1 1 1 1 1\n2 2 2 2 2", "0 0 0 1 1 wide=2\n1 1 1 1 1\n2 2 2 2 2" })
            Assert.Throws<System.FormatException>(() => ViewList.Way(bad));
    }
}
