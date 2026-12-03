// The winds-and-currents studies' model (W14, W15; no part of play): the belts lie in turn trade and return with a slack at each edge and go whole times round the world; the streams of neighbouring belts run opposite ways; a channel current runs through a near gap, faster the narrower, and none through a wide one; the hurry's top eases from eight to four as land closes; a boat makes less good straight into the wind than across it, and the table of way made good agrees with the sum it is made from.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class PassageStudyTests
{
    static readonly float[] Levels = { 1f, 2f, 3f };
    static readonly float[] Offs = { 40f, 45f, 50f, 60f, 75f, 90f, 135f, 180f };

    static float[,] Knots()
    {
        var k = new float[3, 8];
        for (int l = 0; l < 3; l++)
            for (int o = 0; o < 8; o++) k[l, o] = (l + 1) * (1f + o * 0.25f);
        return k;
    }

    [Test]
    public void TheBeltsTakeTurnsTradeAndReturnWithASlackAtEachEdgeAndGoWholeTimesRound()
    {
        var b = new WindBelts(1);
        Assert.That(b.width, Is.InRange(WindBelts.WidthKm.byDefault * 1000f - WindBelts.WidthEitherWay, WindBelts.WidthKm.byDefault * 1000f + WindBelts.WidthEitherWay));
        var x = 1234f;
        float edge = b.offset + b.Edge(x);
        var south = new Vector2(x, edge - b.width * 0.5f);
        var north = new Vector2(x, edge + b.width * 0.5f);
        Assert.AreNotEqual(b.Trade(south), b.Trade(north));
        var trade = b.Trade(south) ? south : north;
        var back = b.Trade(south) ? north : south;
        Assert.AreEqual(WindBelts.TradeFrom, WindsFrom(b.Wind(trade)), 0.5f);
        Assert.AreEqual(WindBelts.ReturnFrom, WindsFrom(b.Wind(back)), 0.5f);
        Assert.AreEqual(WindBelts.TradeLevel.byDefault, WeatherCells.Strength(b.Wind(trade).magnitude), 0.05f);
        float atEdge = WeatherCells.Strength(b.Wind(new Vector2(x, edge + 1f)).magnitude);
        Assert.Less(atEdge, 1f);
        Assert.AreEqual(b.Edge(x), b.Edge(x + World.Around), 1f);
        Assert.AreEqual(new WindBelts(1).width, b.width);
        Assert.AreNotEqual(new WindBelts(2).offset, b.offset);
    }

    static float WindsFrom(Vector2 toward)
    {
        float a = Mathf.Atan2(-toward.x, -toward.y) * Mathf.Rad2Deg;
        return a < 0f ? a + 360f : a;
    }

    static (Vector2, float) Island(Vector2 at, float radius) => (at, radius);

    [Test]
    public void NeighbouringBeltsStreamsRunOppositeWays()
    {
        var b = new WindBelts(1);
        var c = new SeaCurrents(b, new List<(Vector2, float)>());
        float x = 0f, first = b.offset + b.Edge(x);
        var one = c.Stream(new Vector2(x, first + b.width * 0.5f));
        var two = c.Stream(new Vector2(x, first + b.width * 1.5f));
        Assert.AreEqual(SeaCurrents.StreamSpeed, one.magnitude, 0.01f);
        Assert.AreEqual(SeaCurrents.StreamSpeed, two.magnitude, 0.01f);
        Assert.Less(Vector2.Dot(one, two), -0.5f);
        Assert.Less(c.Stream(new Vector2(x, first + 10f)).magnitude, 0.01f);
    }

    [Test]
    public void AChannelRunsThroughANearGapFasterTheNarrowerAndNoneThroughAWideOne()
    {
        var b = new WindBelts(1);
        float mid = b.offset + b.Edge(0f) + b.width * 0.25f;
        var narrow = new SeaCurrents(b, new[] { Island(new Vector2(-1100f, mid), 500f), Island(new Vector2(1100f, mid), 500f) });
        var wide = new SeaCurrents(b, new[] { Island(new Vector2(-2200f, mid), 500f), Island(new Vector2(2200f, mid), 500f) });
        var far = new SeaCurrents(b, new[] { Island(new Vector2(-5000f, mid), 500f), Island(new Vector2(5000f, mid), 500f) });
        Assert.AreEqual(1, narrow.channels.Count);
        Assert.AreEqual(1, wide.channels.Count);
        Assert.AreEqual(0, far.channels.Count);
        var gap = new Vector2(0f, mid);
        var flow = narrow.At(gap) - narrow.Stream(gap);
        Assert.Less(Mathf.Abs(flow.x), 0.01f);
        Assert.Greater(Mathf.Abs(flow.y), 1f);
        Assert.Greater(flow.magnitude, (wide.At(gap) - wide.Stream(gap)).magnitude);
        Assert.Less((narrow.At(new Vector2(0f, mid + 3000f)) - narrow.Stream(new Vector2(0f, mid + 3000f))).magnitude, 0.01f);
    }

    [Test]
    public void TheHurrysTopEasesFromEightToFourAsLandCloses()
    {
        float v = 2f;
        Assert.AreEqual(PassageStudy.OpenSea, PassageStudy.TopFor(PassageStudy.OpenFrom(v) + 1f, v));
        Assert.AreEqual(PassageStudy.Near, PassageStudy.TopFor(PassageStudy.NearFrom(v) - 1f, v));
        float between = PassageStudy.TopFor((PassageStudy.OpenFrom(v) + PassageStudy.NearFrom(v)) * 0.5f, v);
        Assert.AreEqual(6f, between, 0.01f);
    }

    [Test]
    public void ABoatMakesLessGoodIntoTheWindThanAcrossItAndTheTableAgreesWithTheSum()
    {
        var speed = PassageStudy.SpeedOf(Levels, Offs, Knots());
        var table = PassageStudy.MadeGoodTabled(speed);
        Assert.AreEqual(0f, speed(2f, 30f));
        Assert.Less(table(2f, 0f), table(2f, 90f));
        Assert.Greater(table(2f, 0f), 0f);
        foreach (var (level, off) in new[] { (0.5f, 20f), (1.5f, 70f), (2.5f, 135f), (3f, 180f) })
            Assert.AreEqual(PassageStudy.MadeGood(o => speed(level, o), off), table(level, off), 0.03f, $"{level} {off}");
    }
}
