// What is seen of the three cities nobody has seen before anybody is there (ThreeSeen), on the game's own ball of a world: the curve that sinks the peak, the clouds, the hour, the wind and the anchor.
using NUnit.Framework;
using UnityEngine;

public class ThreeSeenTests
{
    const float Beach = 1.7f;
    static readonly ThreeCurve Ball = Of(WorldShapes.Of(WorldShapes.NewGameKm));

    static ThreeCurve Of(IWorldShape shape) => new() { horizon = shape.Horizon, drop = away => shape.Drop(away, 0f) };

    static ThreeSite At(float x) => new() { at = new Vector2(x, 0f), reach = 600f };

    [Test]
    public void TheCurveOfTheWorldSinksWhatIsFar()
    {
        Assert.AreEqual(2.1f, Ball.Degrees(ThreeNumbers.PeakTop, 53500f, Beach), 0.1f);
        Assert.Less(Ball.Degrees(ThreeNumbers.PeakTop, 112000f, Beach), 0f);
        Assert.AreEqual(105000f, Ball.SeenTo(ThreeNumbers.PeakTop, 2.5f), 700f);
        Assert.AreEqual(0f, Of(WorldShapes.Flat).Hidden(53000f, Beach), "a flat world hides nothing");
    }

    [Test]
    public void TheTopStandsAtDawnAndInFairAirIsLostByNoon()
    {
        var dawn = new ThreeSky { hour = 6.3f, sunHigh = 3f, air = 40000f };
        Assert.AreEqual(PeakAs.Top, ThreeSeen.Peak(At(53000f), Vector2.zero, Beach, Ball, dawn));
        Assert.AreEqual(PeakAs.Nothing, ThreeSeen.Peak(At(53000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 12f, sunHigh = 70f, air = 40000f }));
        Assert.AreEqual(PeakAs.Nothing, ThreeSeen.Peak(At(53000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 6.3f, sunHigh = 3f, cloudsHalfWay = 0.6f }));
        Assert.AreEqual(PeakAs.Nothing, ThreeSeen.Peak(At(53000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 6.3f, sunHigh = 3f, air = 18000f }));
        Assert.AreEqual(PeakAs.Star, ThreeSeen.Peak(At(53000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 1f, sunHigh = -60f }));
        Assert.AreEqual(PeakAs.Nothing, ThreeSeen.Peak(At(112000f), Vector2.zero, Beach, Ball, dawn));
        Assert.AreEqual(PeakAs.Foot, ThreeSeen.Peak(At(8000f), Vector2.zero, Beach, Ball, new ThreeSky { cloudsHere = 0.9f }), "under a grey sky a foot with no head");
    }

    [Test]
    public void WhatIsNotDrawnIsNotSeen()
    {
        Assert.AreEqual(Reach.TallSeenTo, ThreeNumbers.PeakDrawnTo, "as far as the game draws a tall island");
        Assert.AreEqual(PeakAs.Nothing, ThreeSeen.Peak(At(61000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 6.3f, sunHigh = 3f }));
    }

    [Test]
    public void TheSmokeStandsOnAStillDayOnly()
    {
        Assert.IsTrue(ThreeSeen.Smoke(At(4000f), Vector2.zero, Beach, Ball, new ThreeSky()));
        Assert.IsFalse(ThreeSeen.Smoke(At(4000f), Vector2.zero, Beach, Ball, new ThreeSky { wind = 1.8f }));
        Assert.IsFalse(ThreeSeen.Smoke(At(4000f), Vector2.zero, Beach, Ball, new ThreeSky { hour = 0f, sunHigh = -50f }));
        Assert.IsFalse(ThreeSeen.Smoke(At(12000f), Vector2.zero, Beach, Ball, new ThreeSky()));
    }

    [Test]
    public void ByNightOverTheBankTheLampsKeepUpAndOneStopsAtAnAnchor()
    {
        var night = new ThreeSky { hour = 23f, sunHigh = -50f };
        Assert.AreEqual(LampsAs.OneStops, ThreeSeen.Lamps(At(500f), Vector2.zero, 0f, night));
        Assert.AreEqual(LampsAs.KeepUp, ThreeSeen.Lamps(At(500f), Vector2.zero, 3f, night));
        Assert.AreEqual(LampsAs.None, ThreeSeen.Lamps(At(5000f), Vector2.zero, 0f, night));
        Assert.AreEqual(LampsAs.None, ThreeSeen.Lamps(At(500f), Vector2.zero, 0f, new ThreeSky()));
        Assert.AreEqual(LampsAs.None, ThreeSeen.Lamps(At(500f), Vector2.zero, 0f, new ThreeSky { hour = 23f, sunHigh = -50f, sea = 4f }));
    }
}
