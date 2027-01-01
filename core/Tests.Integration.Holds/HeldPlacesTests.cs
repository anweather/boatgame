// The program that asks whether a place holds a player (brief 601, HeldPlaces), asked of small made-up places whose answer is known: a pit, a step, a hut with a door, a door too low, a gap one leaps, a quay with and without a ladder, a moat one cannot swim in and one cannot climb from, a hole in the floor; and the player's own body jumping as high as the program believes it does.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HeldPlacesTests
{
    static HeldPlaces Of(Func<float, float, float> ground, Action<HeldPlaces.Asked> more = null, float water = HeldPlaces.Dry)
    {
        var a = new HeldPlaces.Asked { name = "made up", lo = Vector2.one * -20f, hi = Vector2.one * 20f, ground = ground, water = (_, _) => water };
        more?.Invoke(a);
        return new HeldPlaces(a);
    }

    static float Pit(float x, float z, float deep) => Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) < 3f ? -deep : 0f;

    static void Box(HeldPlaces.Asked a, float x, float y, float z, float w, float h, float d)
    {
        var s = new HeldPlaces.Solid("box");
        s.Box(new Vector3(x, y, z), new Vector3(w, h, d), Quaternion.identity);
        a.solids.Add(s);
    }

    [TestCase(1f, 0)]
    [TestCase(1.5f, 1)]
    [TestCase(4f, 1)]
    public void APitHoldsWhenItIsDeeperThanOneJumps(float deep, int held) => Assert.That(Of((x, z) => Pit(x, z, deep)).Places().Count, Is.EqualTo(held));

    [Test]
    public void OnlyWhoeverStandsInThatVerySpotSaysWhetherItLetsOut()
    {
        var pit = Of((x, z) => Pit(x, z, 4f));
        var held = pit.Places().Single();
        Assert.That(pit.LetsOut(held), Is.False, "a pit lets nobody out of it, whoever walks by on its brink");
        Assert.That(Of((_, _) => -4f).LetsOut(held), Is.True, "level ground at the pit's floor does");
        Assert.That(Of((_, _) => 0f).LetsOut(held), Is.False, "ground four metres over it says nothing of it");
    }

    [TestCase(true, 0)]
    [TestCase(false, 1)]
    public void AHollowHullHoldsOnlyWhereItsDeckIsOpen(bool decked, int held) => Assert.That(Of((_, _) => -10f, a =>
    {
        foreach (int s in new[] { -1, 1 })
        {
            Box(a, s * 3f, -3.75f, 0f, 1f, 12.5f, 7f);
            Box(a, 0f, -3.75f, s * 3f, 7f, 12.5f, 1f);
        }
        Box(a, 5f, 0.6f, 0f, 3f, 1.6f, 3f);
        if (decked) Box(a, 0f, 2.47f, 0f, 7f, 0.06f, 7f);
    }, 0f).Places().Count, Is.EqualTo(held));

    [TestCase(0.2f, 0)]
    [TestCase(1f, 1)]
    public void ABodyDoesNotFallThroughACrackBetweenTwoBoards(float crack, int held) => Assert.That(Of((x, z) => Pit(x, z, 4f), a =>
    {
        a.town = (_, _) => true;
        foreach (int s in new[] { -1, 1 }) Box(a, 0.125f + s * (crack * 0.5f + 2f), -0.05f, 0f, 4f, 0.1f, 8f);
    }).Places().Count, Is.EqualTo(held));

    [Test]
    public void AStepOrALadderFreesAPit()
    {
        Assert.That(Of((x, z) => Pit(x, z, 2f), a => Box(a, 2f, -1.5f, 0f, 1f, 1f, 1f)).Places(), Is.Empty);
        Assert.That(Of((x, z) => Pit(x, z, 6f), a => a.climbs.Add((new Vector3(2.5f, -6f, 0f), new Vector3(3.5f, 0f, 0f)))).Places(), Is.Empty);
    }

    static void Hut(HeldPlaces.Asked a, float door)
    {
        Box(a, 0f, 1.5f, 3f, 6f, 3f, 0.3f);
        Box(a, 3f, 1.5f, 0f, 0.3f, 3f, 6f);
        Box(a, -3f, 1.5f, 0f, 0.3f, 3f, 6f);
        Box(a, -1.75f, 1.5f, -3f, 2.5f, 3f, 0.3f);
        Box(a, 1.75f, 1.5f, -3f, 2.5f, 3f, 0.3f);
        Box(a, 0f, (door + 3f) * 0.5f, -3f, 1f, 3f - door, 0.3f);
        Box(a, 0f, 3.1f, 0f, 6.3f, 0.2f, 6.3f);
        a.from.Add(Vector3.zero);
    }

    [Test]
    public void ADoorLetsOneOutAndADoorTooLowDoesNot()
    {
        Assert.That(Of((_, _) => 0f, a => Hut(a, 2.1f)).outOf.Count(o => !o), Is.LessThan(400));
        var low = Of((_, _) => 0f, a =>
        {
            Hut(a, 1.4f);
            a.free = p => p.x > 10f;
            a.from.Clear();
            a.comeTo = _ => true;
        });
        Assert.That(low.Column(0f, 0f), Does.Match("under 3.00 ground( in)?;"));
    }

    [Test]
    public void AGapIsLeaptAndAWallIsNot()
    {
        float Tower(float x, float z) => Mathf.Abs(x) < 2f && Mathf.Abs(z) < 2f ? 0f : 0.4f;
        Assert.That(Of(Tower).Places(), Is.Empty);
        Assert.That(Of((x, z) => Pit(x, z, 0f), a =>
        {
            Box(a, 0f, 2f, 3f, 6f, 4f, 0.3f);
            Box(a, 0f, 2f, -3f, 6f, 4f, 0.3f);
            Box(a, 3f, 2f, 0f, 0.3f, 4f, 6.3f);
            Box(a, -3f, 2f, 0f, 0.3f, 4f, 6.3f);
        }).Places().Count, Is.LessThanOrEqualTo(1));
    }

    [TestCase(false, 1)]
    [TestCase(true, 0)]
    public void NobodyHaulsHimselfUpThroughTheFloorOverHim(bool roofsStop, int held) => Assert.That(Of((_, _) => -0.6f, a =>
    {
        a.roofsStop = roofsStop;
        Box(a, 0f, 1.45f, 0f, 6f, 0.1f, 6f);
        foreach (int s in new[] { -1, 1 })
        {
            Box(a, s * 3f, 2.6f, 0f, 0.3f, 2.4f, 6.3f);
            Box(a, 0f, 2.6f, s * 3f, 6.3f, 2.4f, 0.3f);
        }
        Box(a, 1f, 1.47f, 1f, 1f, 0.1f, 1f);
    }, 0f).Places().Count, Is.EqualTo(held));

    static float Harbour(float x, float z) => Mathf.Abs(x) < 15f && Mathf.Abs(z) < 15f ? -4f : 3f;

    [Test]
    public void WaterBetweenHighQuaysHoldsUntilALadderHangs()
    {
        var none = Of(Harbour, null, 0f).Places();
        Assert.That(none.Count, Is.EqualTo(1));
        Assert.That(none[0].wet, Is.True);
        var one = Of(Harbour, a => a.climbs.Add((new Vector3(14.5f, 0f, 0f), new Vector3(15.5f, 3f, 0f))), 0f);
        Assert.That(one.Places(), Is.Empty);
        Assert.That(one.NoWayUp(20f).Count, Is.GreaterThan(0), "the far side lies more than 20 m from the ladder");
        Assert.That(one.NoWayUp(60f), Is.Empty);
    }

    [Test]
    public void WhoeverWadesTooDeepToJumpHaulsOutAsASwimmerDoes()
    {
        Assert.That(Of((x, z) => Pit(x, z, 1.5f), null, -0.7f).Places(), Is.Empty);
        Assert.That(Of((x, z) => Pit(x, z, 3.2f), null, -2.4f).Places().Count, Is.EqualTo(1));
    }

    [Test]
    public void TheBodysOwnRuleSaysWhatItHaulsOutOnto()
    {
        var n = new BodyNumbers();
        const float water = 0f, bed = -0.7f, afloat = -1.44f;
        Assert.That(TownStride.OutOfIt(n, 0.7f, water, bed, false), Is.True, "waist deep, onto a deck");
        Assert.That(TownStride.OutOfIt(n, -0.4f, water, bed, false), Is.False, "that is a step");
        Assert.That(TownStride.OutOfIt(n, HeldPlaces.Hauls + 0.05f, water, bed, false), Is.False, "too high to wade out onto");
        Assert.That(TownStride.OutOfIt(n, HeldPlaces.Hauls - 0.05f, water, afloat, true), Is.True, "swimming, onto a quay");
        Assert.That(TownStride.OutOfIt(n, 0.1f, water, afloat, true), Is.False, "awash");
    }

    [Test]
    public void ASwimmerStopsAtAWallAndNotAtALowEdge()
    {
        var n = new BodyNumbers();
        Assert.That(OwnSwim.Stops(n, true, -4f, 0f), Is.True, "a quay whose top is over one's head: only the sea's bed is seen past its face");
        Assert.That(OwnSwim.Stops(n, true, 1.2f, 0f), Is.False, "a low edge one gets out onto");
        Assert.That(OwnSwim.Stops(n, true, -0.8f, 0f), Is.False, "a bank one can stand on");
        Assert.That(OwnSwim.Stops(n, false, -4f, 0f), Is.False, "open water");
    }

    [Test]
    public void AHoleInTheFloorIsTold() => Assert.That(Of((x, z) => Mathf.Abs(x) < 2f && Mathf.Abs(z) < 2f ? float.NaN : 0f).through.Count, Is.GreaterThan(4));

    [TestCase(0.25f, false)]
    [TestCase(0.5f, true)]
    public void AHoleIsOneOnlyWhenABodyFitsThrough(float across, bool told) => Assert.That(Of((x, z) => Mathf.Abs(x) < 2f && z > 0f && z < across ? float.NaN : 0f).through.Count > 0, Is.EqualTo(told));

    [Test]
    public void TheBodyJumpsAsHighAsTheProgramBelieves()
    {
        var n = new BodyNumbers();
        const float dt = 1f / 60f;
        bool Up(float ledge)
        {
            var s = new BodyState { at = Vector3.zero };
            float Ground(float x) => x > 1f ? ledge : 0f;
            for (int k = 0; k < 90; k++)
            {
                float ground = Ground(s.at.x);
                var step = OwnWalk.Strides(n, s, new OwnWalk.Seen { heading = Vector3.right, hauls = 1f, going = 1f, crouches = 1f, depth = -5f, wearySlows = 1f }, dt);
                float then = OwnWalk.Goes(n, s, step, s.at + step, ground, Ground(s.at.x + step.x), false, Vector2.up, dt);
                OwnWalk.Falls(n, s, then, true, -5f, dt);
            }
            return s.at.x > 1.2f && s.at.y >= ledge - 0.1f;
        }
        Assert.That(Up(HeldPlaces.Jumps), Is.True);
        Assert.That(Up(1.5f), Is.False);
    }

    [TestCase(true, 1)]
    [TestCase(false, 0)]
    public void ALeaningWallIsJumpedUpInTheOpenAndNotInATown(bool town, int held) => Assert.That(Of((x, z) => Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) >= 4f ? 0f : x < 3.2f ? -5f : -5.4f + (x - 3.2f) * 6.25f, a =>
    {
        a.town = (_, _) => town;
        a.cell = 0.125f;
        var s = new HeldPlaces.Solid("leaning wall");
        s.Mesh(new[] { new Vector3(3.2f, -5f, -4f), new Vector3(4f, 0f, -4f), new Vector3(4f, 0f, 4f), new Vector3(3.2f, -5f, 4f) }, new[] { 0, 1, 2, 0, 2, 3 });
        a.solids.Add(s);
    }).Places().Count, Is.EqualTo(held));

    [TestCase(-0.2f, 1)]
    [TestCase(-1f, 0)]
    [TestCase(0.5f, 0)]
    public void ARaftIsShutInOnlyBehindABarASwellLiftsHerOver(float bar, int pools) => Assert.That(new HeldRaft(Of((x, z) => Mathf.Max(Mathf.Abs(x), Mathf.Abs(z)) is var off && off > 8f && off < 10f ? bar : -4f, water: 0f)).held.Count, Is.EqualTo(pools));
}
