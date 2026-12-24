// The wind at the edge of the tilted island and what lives by it (brief 441): it grows toward the lip, is still where one lies two steps behind it, and rises before the edge in a band as wide as the cliff is high, but only when it comes from the sea; the grass lies toward the land and the birds hang in one line; a leaf, a feather and a scrap of cloth thrown over come back over one's head into the meadow, a stone is counted into the water; a wing of sailcloth holds its height along the edge from a fresh wind on; loose turf sinks a hand before it goes; the ears tell which way the head is turned, and the surf is heard only over the edge.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class LipWindTests
{
    static readonly TiltIsle isle = new(441);
    static readonly LipWind wind = new(isle);
    static readonly LipHeard heard = new(isle, wind);

    static Vector2 OnShore(float speed) => new Vector2(1f, -isle.skew).normalized * speed;

    static Vector3 At(float behind, float over)
    {
        var p = isle.lip - isle.lipOut * behind;
        return new Vector3(p.x, (behind >= 0f ? isle.TopAt(p) : isle.lipHigh) + over, p.y);
    }

    static float Blows(Vector3 air) => new Vector2(air.x, air.z).magnitude;

    [Test]
    public void ItGrowsWithEveryStepTowardTheLip()
    {
        var open = OnShore(8f);
        float was = 0f;
        for (float behind = 400f; behind >= 10f; behind -= 30f)
        {
            float now = Blows(wind.At(At(behind, 1.7f), open));
            Assert.GreaterOrEqual(now, was - 0.05f, $"{behind} m behind the lip");
            was = now;
        }
        Assert.Greater(Blows(wind.At(At(0.3f, 1.7f), open)), 1.45f * 8f);
    }

    [Test]
    public void WhoLiesDownTwoStepsBehindTheLipLiesUnderIt()
    {
        var open = OnShore(10f);
        Assert.Less(Blows(wind.At(At(2f, 0.3f), open)), 3f);
        Assert.Greater(Blows(wind.At(At(2f, 1.7f), open)), 14f);
        Assert.Greater(Blows(wind.At(At(12f, 0.3f), open)), 10f);
    }

    [Test]
    public void ABandOfRisingAirStandsBeforeTheEdgeAsWideAsTheCliffIsHigh()
    {
        var open = OnShore(8f);
        float Up(float before, float over) => wind.At(At(-before, over), open).y;
        Assert.Greater(Up(20f, 5f), 0.6f * 8f);
        Assert.Greater(Up(0.4f * isle.lipHigh, 0f), 0.6f * 8f);
        Assert.Less(Up(1.1f * isle.lipHigh, 0f), 0.3f);
        Assert.Less(Up(40f, -isle.lipHigh + 0.5f), 0.3f, "it rises out of the water");
        Assert.Less(Up(40f, 1.4f * isle.lipHigh), 0.3f, "it never ends");
    }

    [Test]
    public void AWindFromTheLandOrAlongTheEdgeRisesNowhere()
    {
        foreach (var open in new[] { OnShore(-8f), new Vector2(-isle.lipOut.y, isle.lipOut.x) * 8f })
            Assert.AreEqual(new Vector3(open.x, 0f, open.y), wind.At(At(-20f, 5f), open));
    }

    [Test]
    public void TheGrassLiesFlatTowardTheLand()
    {
        var open = OnShore(9f);
        var on = isle.lip - isle.lipOut * 20f;
        Assert.Greater(Vector2.Dot(wind.GrassLies(on, open).normalized, open.normalized), 0.95f);
        Assert.Greater(wind.GrassFlat(on, open), 0.8f);
        Assert.Less(wind.GrassFlat(isle.landing, open * 0.4f), 0.2f);
    }

    [Test]
    public void BirdsHangInOneLineAlongTheEdgeWhileItBlowsAndNoneWithout()
    {
        var birds = new LipBirds(isle, wind);
        int Hang(Vector2 open) => Enumerable.Range(0, birds.Many).Count(k => birds.Hangs(k, open, 50.0, out _, out _));
        TestContext.Out?.WriteLine($"{Hang(OnShore(8f))} of {birds.Many} hang at 8 m/s");
        Assert.Greater(Hang(OnShore(8f)), 25);
        Assert.AreEqual(0, Hang(OnShore(1f)));
        Assert.AreEqual(0, Hang(OnShore(-8f)));
        Assert.IsTrue(birds.Hangs(birds.Many / 2, OnShore(8f), 50.0, out var near, out _));
        Assert.Less((near - new Vector3(isle.lip.x, isle.lipHigh + 0.4f, isle.lip.y)).magnitude, 3.4f, "none within an arm's length or two of the spot");
        Assert.IsTrue(birds.Hangs(birds.Many / 2, OnShore(8f), 53.0, out var later, out _));
        Assert.Less((near - later).magnitude, 0.4f, "it moves");
    }

    [Test]
    public void WhatIsLightFallsStopsAndComesBackOverOnesHead([Values(OverTheLip.Leaf, OverTheLip.Feather, OverTheLip.Cloth)] float falls, [Values(5f, 8f, 13f)] float speed)
    {
        var from = At(-0.8f, -0.5f);
        var flown = OverTheLip.Of(isle, wind, OnShore(speed), falls, from, new Vector3(isle.lipOut.x, -0.3f, isle.lipOut.y) * 3f);
        flown.lowest = flown.at.Where(p => isle.Behind(new Vector2(p.x, p.z)) < 0f).Min(p => p.y);
        float inland = isle.Behind(new Vector2(flown.End.x, flown.End.z));
        TestContext.Out?.WriteLine($"falls {falls} m/s in {speed}: {from.y - flown.lowest:0.0} m down, {flown.highest - from.y:0.0} m over the hand, lies {inland:0} m inland after {flown.seconds:0.0} s");
        Assert.IsTrue(flown.onLand, "it is gone");
        Assert.Greater(from.y - flown.lowest, 0.25f, "it never fell");
        Assert.Greater(flown.highest, isle.lipHigh + 1.8f, "not over one's head");
        Assert.That(inland, Is.InRange(3f, 380f));
    }

    [Test]
    public void AStoneFallsAndIsCountedToTheWater()
    {
        var flown = OverTheLip.Of(isle, wind, OnShore(8f), OverTheLip.Stone, At(-0.4f, 1.2f), new Vector3(isle.lipOut.x, 0.2f, isle.lipOut.y) * 9f);
        TestContext.Out?.WriteLine($"{flown.seconds:0.0} s from {isle.lipHigh:0} m");
        Assert.IsFalse(flown.onLand);
        Assert.That(flown.seconds, Is.InRange(6.5f, 9f));
    }

    [Test]
    public void WithNoWindALeafIsGone() => Assert.IsFalse(OverTheLip.Of(isle, wind, OnShore(0.5f), OverTheLip.Leaf, At(-3f, -0.5f), new Vector3(isle.lipOut.x, 0f, isle.lipOut.y) * 5f).onLand);

    static float HeldAfter(float speed, float seconds)
    {
        var open = OnShore(speed);
        float start = isle.lipHigh + 25f, z0 = isle.lip.y;
        var wing = new ClothWing(new Vector3(isle.West(z0) - 45f, start, z0), 0f) { stage = WingStage.Aloft, fast = 11f };
        float way = 1f;
        for (float t = 0f; t < seconds; t += 1f / 60f)
        {
            if (wing.at.z > z0 + 130f) way = -1f;
            if (wing.at.z < z0 - 130f) way = 1f;
            float off = isle.Behind(new Vector2(wing.at.x, wing.at.z)) + 60f, along = way > 0f ? 0f : Mathf.PI, turn = way > 0f ? 1f : -1f;
            float drifts = Mathf.Asin(Mathf.Clamp(speed * 1.1f / Mathf.Max(wing.fast, speed * 1.2f), 0f, 0.85f)), wants = along - turn * (drifts + Mathf.Clamp(off * 0.012f, -0.5f, 0.5f));
            float over = Mathf.DeltaAngle(wing.heading * Mathf.Rad2Deg, wants * Mathf.Rad2Deg);
            float lean = Mathf.Clamp((Mathf.Clamp(over * 0.02f, -0.5f, 0.5f) - wing.bank) * 2.2f, -1f, 1f);
            wing.Flies(1f / 60f, Mathf.Clamp01((speed - 5f) / 4f), lean, 0f, 2, wind.At(wing.at, open), 0f, 1f, 100f, wing.at.y);
            if (wing.at.y < 5f || isle.Rock(wing.at) > -1f) return -1000f;
        }
        return wing.at.y - start;
    }

    [Test]
    public void AWingOfSailclothHoldsItsHeightAlongTheEdgeFromAFreshWindOn()
    {
        float needs = ClothWing.SteadySink(ClothWing.Eased, ClothWing.Body, isle.lipHigh) / LipWind.Rises;
        var held = new[] { 2f, 3f, 4f, 5f, 6f, 7f, 8f }.Select(speed => (speed, over: HeldAfter(speed, 120f))).ToList();
        TestContext.Out?.WriteLine($"by its sums from {needs:0.0} m/s; flown for two minutes: {string.Join(", ", held.Select(h => $"{h.speed:0} m/s {h.over:0} m"))}");
        Assert.That(needs, Is.InRange(2f, 5f));
        Assert.Less(held[0].over, -20f, "it hangs in next to no wind");
        foreach (var h in held.Where(h => h.speed >= 4f)) Assert.Greater(h.over, 0f, $"it sinks in {h.speed} m/s");
    }

    [Test]
    public void LooseTurfSinksAHandBeforeItGoesAndTheRestHolds()
    {
        var o = isle.undercuts[0];
        var on = isle.LipAt(o.at) + new Vector2(0.8f, 0f);
        Assert.AreEqual(1f, TurfAtTheLip.Weighs(isle, on, false));
        Assert.Less(TurfAtTheLip.Weighs(isle, on, true), 0.5f);
        Assert.AreEqual(0f, TurfAtTheLip.Weighs(isle, on + new Vector2(5f, 0f), false));
        Assert.AreEqual(0f, TurfAtTheLip.Weighs(isle, isle.lip - isle.lipOut * 0.8f, false));
        Assert.AreEqual(0f, TurfAtTheLip.Sunk(0.3f));
        Assert.AreEqual(TurfAtTheLip.Sinks, TurfAtTheLip.Sunk(TurfAtTheLip.SunkBy), 1e-4f);
        Assert.IsFalse(TurfAtTheLip.Gone(TurfAtTheLip.SunkBy + 2f), "no time to step back");
        Assert.IsTrue(TurfAtTheLip.Gone(TurfAtTheLip.GoesAt));
    }

    [Test]
    public void TheEarsTellWhichWayTheHeadIsTurned()
    {
        var head = At(1f, 1.7f);
        var open = OnShore(9f);
        float into = IslandShape.Bearing(-open);
        var (left, right) = heard.Wind(head, into, open);
        Assert.AreEqual(left, right, 0.02f);
        (left, right) = heard.Wind(head, into + 70f, open);
        Assert.Greater(left, 2f * right);
        (left, right) = heard.Wind(head, into - 70f, open);
        Assert.Greater(right, 2f * left);
        var away = heard.Wind(head, into + 180f, open);
        Assert.Less(away.left, heard.Wind(head, into, open).left);
    }

    [Test]
    public void TheSurfIsHeardOnlyWhenTheHeadIsOverTheEdgeAndThenAllOfIt()
    {
        Assert.AreEqual(0f, heard.Surf(At(1f, 0.4f)));
        Assert.AreEqual(0f, heard.Surf(At(200f, 1.7f)));
        float over = heard.Surf(At(-0.3f, 0.3f));
        Assert.Greater(over, 0.35f);
        Assert.AreEqual(over, heard.Surf(At(-2f, 0.3f)), 0.01f);
    }
}
