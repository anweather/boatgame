// The people who go with the Light while there is a chair to carry (brief 373): nobody there before the hall's noon or after it, they come by the street and are at the spot when the Light is, go on with it, let a chair through and stand apart from it, turn to the wall at the end and go home; a frame's length changes little; and one hand at the chair tells of itself once.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ChairCrowdTests
{
    static readonly ChairOne[] nobody = { };

    static ChairCrowd At(float seconds, out ChairKeeping k, float dt = 1f / 30f)
    {
        var c = new ChairCrowd();
        k = new ChairKeeping(0);
        for (float t = 0f; t < seconds; t += dt) c.Step(dt, t, k, nobody);
        return c;
    }

    static Vector2 Spot(float seconds)
    {
        var s = HollowSun.Spot(HollowChair.Minutes(seconds), HollowChair.Floor);
        return new Vector2(s.x, s.z);
    }

    [Test]
    public void NobodyIsThereOutsideTheHallsNoon()
    {
        var c = At(30f, out var k);
        Assert.That(c.all.Count(o => o.here), Is.GreaterThan(5));
        c.Step(0.1f, -5f, k, nobody);
        Assert.AreEqual(0, c.all.Count(o => o.here));
        c = At(ChairHour.Whole - 1f, out k);
        Assert.AreEqual(0, c.all.Count(o => o.here), "gone home before it ends: " + string.Join(" ", c.all.Where(o => o.here).Select(o => $"{o.number} {o.at}")));
    }

    [Test]
    public void TheyComeByTheStreetAndAreNotSeenToAppear()
    {
        var c = new ChairCrowd();
        var k = new ChairKeeping(0);
        var was = new bool[c.all.Count];
        for (float t = 0f; t < 120f; t += 0.1f)
        {
            c.Step(0.1f, t, k, nobody);
            foreach (var o in c.all)
            {
                if (o.here && !was[o.number] && o.number > 0) Assert.Greater((o.at - new Vector2(ChairKeeping.QuayX, ChairKeeping.QuayZ)).magnitude, 50f, $"{o.number} at {o.at}, {t} s");
                was[o.number] = o.here;
            }
        }
    }

    [Test]
    public void TheyAreRoundTheSpotAndGoOnWithIt([Values(170f, 215f, 250f)] float seconds)
    {
        var c = At(seconds, out _);
        Assert.Greater(c.all.Count(o => o.here && (o.at - Spot(seconds)).magnitude < 13f), 25);
    }

    [Test]
    public void SomebodyWhoComesInTheMiddleFindsThemThere()
    {
        var c = new ChairCrowd();
        c.Step(0.03f, 215f, new ChairKeeping(0), nobody);
        Assert.Greater(c.all.Count(o => o.here && (o.at - Spot(215f)).magnitude < 13f), 25);
    }

    [Test]
    public void TheyLetAChairThrough()
    {
        var c = At(190f, out var k);
        var spot = Spot(190f);
        var one = new ChairOne { who = 0, at = new Vector3(spot.x - 12f, 3f, 22.1f), yaw = Mathf.PI / 2f };
        k.chair.old = ChairOld.Stands;
        (k.chair.x, k.chair.z, k.chair.oldX, k.chair.oldZ) = (one.at.x + 1f, one.at.z, one.at.x + 0.6f, one.at.z - 0.8f);
        Assert.AreEqual(ChairHand.Chair, k.Closes(one));
        int met = 0, steps = 0;
        for (float t = 190f; one.at.x < spot.x + 12f; t += 1f / 30f, steps++)
        {
            one.at.x += HollowChair.CarryPace / 30f;
            k.Step(1f / 30f, 0, t, new[] { one });
            c.Step(1f / 30f, t, k, new[] { one });
            if (c.all.Any(o => o.here && new Vector2(o.at.x - k.chair.x, o.at.y - k.chair.z).magnitude < 0.45f)) met++;
        }
        Assert.Less(met, steps / 50, $"{met} of {steps} moments with somebody in the chair's way");
    }

    [Test]
    public void AtTheEndTheyStandBackFromTheWallAndLookAtIt()
    {
        var c = At(HollowChair.Before + HollowChair.Lasts - 5f, out _);
        var stand = c.all.Where(o => o.here && !o.child && !o.goes).ToArray();
        Assert.GreaterOrEqual(stand.Length, 18);
        var seat = new Vector2(HollowChair.SeatX, HollowChair.SeatZ);
        foreach (var o in stand)
        {
            Assert.Greater((o.at - seat).magnitude, 2f);
            Assert.Less(Mathf.Abs(HollowChair.Turn(o.yaw, Mathf.Atan2(seat.x - o.at.x, seat.y - o.at.y))), 0.7f, $"{o.number} at {o.at} looks {o.yaw}");
        }
    }

    [Test]
    public void StandingTogetherNobodyStandsInAnother([Values(170f, 215f, 305f)] float seconds)
    {
        var c = At(seconds, out _);
        var stand = c.all.Where(o => o.here && !o.child && !o.goes).ToArray();
        int close = 0;
        for (int i = 0; i < stand.Length; i++)
            for (int j = 0; j < i; j++)
                if ((stand[i].at - stand[j].at).magnitude < 0.36f) close++;
        Assert.LessOrEqual(close, 1, $"{close} pairs of {stand.Length}");
    }

    [Test]
    public void AHandTellsOnceThatItClosesAndOnceThatItOpens()
    {
        var h = new ChairHands();
        Assert.AreEqual((false, false), h.Step(false, true, true));
        Assert.AreEqual((true, false), h.Step(true, true, true));
        Assert.AreEqual((false, false), h.Step(true, true, false));
        Assert.AreEqual((false, true), h.Step(false, true, false));
        Assert.AreEqual((false, false), h.Step(false, true, false));
        Assert.AreEqual((false, false), h.Step(true, true, false), "closed on nothing");
        Assert.AreEqual((false, false), h.Step(true, true, true), "and brought to the chair afterwards takes nothing");
        h.Step(false, true, false);
        h.Step(true, true, true);
        Assert.AreEqual((false, true), h.Step(true, false, false), "whoever swims has let go");
        Assert.IsFalse(h.On);
    }
}
