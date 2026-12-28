using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What a cave gives back to an ear (CaveEcho, CaveAnswer, CaveWays, CaveAir, CaveRecipes), held on plain hollows whose answers one can work out by hand.
public class CaveHearingTests
{
    static CaveWall All(int kind) => (x, y, z, up) => kind;

    static CaveHollow Ball(float round) => (x, y, z) => round - Mathf.Sqrt(x * x + y * y + z * z);

    static CaveHollow Tunnel(float wide, float tall, float half) => (x, y, z) => Mathf.Min(Mathf.Min(wide * 0.5f - Mathf.Abs(x), tall * 0.5f - Mathf.Abs(y)), half - Mathf.Abs(z));

    static readonly float[] Middle = { 0f, 0f, 0f }, Ahead = { 0f, 0f, 1f };

    static CaveHeard At(CaveHollow rock, int kind, float seconds, float[] ear = null) => CaveEcho.Heard(rock, All(kind), ear ?? Middle, ear ?? Middle, Ahead, seconds, 420f, 1500);

    static float Db(float energy) => 10f * Mathf.Log10(energy + 1e-12f);

    [Test]
    public void AGreatRoundHallGivesAStepBackAfterItsWidth()
    {
        var heard = CaveEcho.Heard(Ball(257f), All(CaveWalls.Flowstone), new[] { 0f, 0f, 0f }, Middle, Ahead, 5f, 420f, 3000);
        var (at, stands) = heard.Answer(0.35f);
        Assert.That(at, Is.EqualTo(2f * 257f / CaveEcho.Speed).Within(0.03f));
        Assert.That(stands, Is.GreaterThan(20f));
        Assert.That(heard.Between(1, 2.95f, 3.05f), Is.GreaterThan(5f * heard.Between(1, 2.5f, 2.6f)), "and then again");
    }

    [Test]
    public void ACrawlIsDeadAndClose()
    {
        var crawl = At(Tunnel(0.8f, 0.6f, 8f), CaveWalls.Clay, 2f);
        var passage = At(Tunnel(3f, 4f, 20f), CaveWalls.Wet, 3f);
        Assert.That(crawl.Dies(1), Is.LessThan(0.12f));
        Assert.That(passage.Dies(1), Is.GreaterThan(0.6f));
        Assert.That(Db(crawl.Close) - Db(passage.Close), Is.GreaterThan(8f), "one's own breath comes back louder");
        Assert.That(Db(crawl.Late), Is.LessThan(Db(crawl.Close) - 35f));
    }

    [Test]
    public void ClayDrinksWhatWetRockGivesBackAndTheHighOfItFirst()
    {
        var clay = At(Ball(4f), CaveWalls.Clay, 3f);
        var wet = At(Ball(4f), CaveWalls.Wet, 3f);
        Assert.That(clay.Dies(1), Is.LessThan(wet.Dies(1) * 0.4f));
        Assert.That(wet.Dies(2), Is.LessThan(wet.Dies(0)));
    }

    [Test]
    public void ATallCrackSingsByItsWidthAndARoundCaveDoesNot()
    {
        var crack = At(Tunnel(0.8f, 12f, 15f), CaveWalls.Wet, 1f);
        Assert.That(crack.singsHz, Is.EqualTo(CaveEcho.Speed / 1.6f).Within(18f));
        Assert.That(crack.singsSeconds, Is.InRange(0.05f, 0.6f));
        Assert.That(At(Ball(0.7f), CaveWalls.Wet, 1f).singsHz, Is.Zero);
        Assert.That(At(Ball(9f), CaveWalls.Wet, 1f).singsHz, Is.Zero);
    }

    [Test]
    public void AWallOnTheRightIsHeardOnTheRight()
    {
        CaveHollow beside = (x, y, z) => Mathf.Min(2f - x, Mathf.Min(60f - Mathf.Abs(y), Mathf.Min(60f - Mathf.Abs(z), x + 60f)));
        var heard = CaveEcho.Heard(beside, (x, y, z, up) => x > 1.5f ? CaveWalls.Wet : CaveWalls.Open, Middle, Middle, Ahead, 0.3f, 420f, 1500);
        Assert.That(heard.right[1].Sum(), Is.GreaterThan(3f * heard.left[1].Sum()));
        var turned = CaveEcho.Heard(beside, (x, y, z, up) => x > 1.5f ? CaveWalls.Wet : CaveWalls.Open, Middle, Middle, new[] { 0f, 0f, -1f }, 0.3f, 420f, 1500);
        Assert.That(turned.left[1].Sum(), Is.GreaterThan(3f * turned.right[1].Sum()));
    }

    [Test]
    public void TheSameRockAlwaysAnswersTheSame()
    {
        CaveHeard one = At(Ball(5f), CaveWalls.Wet, 1f), two = At(Ball(5f), CaveWalls.Wet, 1f);
        CollectionAssert.AreEqual(one.left[1], two.left[1]);
        CollectionAssert.AreEqual(CaveAnswer.Samples(one, false, 22050), CaveAnswer.Samples(two, false, 22050));
    }

    [Test]
    public void TheSamplesCarryWhatTheRaysBrought()
    {
        var heard = At(Ball(3f), CaveWalls.Wet, 1.5f);
        double sum = 0;
        foreach (bool right in new[] { false, true })
            foreach (float v in CaveAnswer.Samples(heard, right, 32000))
            {
                Assert.That(float.IsFinite(v));
                sum += v * (double)v;
            }
        float share = 0f;
        for (int b = 0; b < CaveEcho.Bands; b++) share += new[] { 0.03f, 0.13f, 0.84f }[b] * heard.Between(b, 0f, 1.5f);
        Assert.That(Db((float)sum * 0.5f), Is.EqualTo(Db(share)).Within(4f));
    }

    [Test]
    public void OnlyAGreatHallsFarReturnsAreLifted()
    {
        Assert.That(CaveAnswer.Large(At(Ball(5f), CaveWalls.Wet, 0.5f)), Is.Zero);
        Assert.That(CaveAnswer.Large(At(Ball(120f), CaveWalls.Flowstone, 1f)), Is.EqualTo(1f));
        Assert.That(CaveAnswer.Lift(500f, 0f), Is.EqualTo(1f));
        Assert.That(CaveAnswer.Lift(480f, 1f), Is.EqualTo(Mathf.Pow(40f, 2f * CaveAnswer.Lifts)).Within(0.5f));
    }

    static float Bent(float x, float y, float z) => Mathf.Max(Box(x, y, z, 0f, 0f, 10f, 1.2f, 11.2f), Box(x, y, z, 10f, 0f, 20f, 11.2f, 1.2f));

    static float Box(float x, float y, float z, float mx, float my, float mz, float hx, float hz) => Mathf.Min(1.5f - Mathf.Abs(y - my), Mathf.Min(hx - Mathf.Abs(x - mx), hz - Mathf.Abs(z - mz)));

    [Test]
    public void AFriendRoundACornerIsMuffledAndOnTheWrongSide()
    {
        var ways = new CaveWays(Bent, new[] { new[] { 0f, 0f, 10f }, new[] { 0f, 0f, 20f }, new[] { 10f, 0f, 20f } }, 60f);
        float[] ear = { 0f, 0f, 1f };
        CaveCome round = ways.Comes(new[] { 18f, 0f, 20f }, ear), straight = ways.Comes(new[] { 0f, 0f, 18f }, ear);
        Assert.That(round.comes && straight.comes);
        Assert.That(round.corners, Is.EqualTo(1));
        Assert.That(straight.corners, Is.Zero);
        Assert.That(Mathf.Abs(round.x), Is.LessThan(0.5f), "straight down the passage, not off to the right where the friend is");
        Assert.That(round.metres, Is.EqualTo(37f).Within(1f));
        Assert.That(round.dull, Is.GreaterThan(straight.dull + 0.2f));
        Assert.That(round.loud, Is.LessThan(straight.loud * 0.6f));
    }

    [Test]
    public void WhatNoOpenWayLeadsToIsNotHeard()
    {
        CaveHollow two = (x, y, z) => Mathf.Max(Ball(3f)(x, y, z), Ball(3f)(x - 10f, y, z));
        var ways = new CaveWays(two, new[] { new[] { 1f, 0f, 0f }, new[] { 9f, 0f, 0f } }, 60f);
        Assert.That(ways.Comes(new[] { 10f, 0f, 0f }, Middle).comes, Is.False);
    }

    [Test]
    public void ABreathOfAirPassesFromOneSideToTheOther()
    {
        Assert.That(CaveAir.Along(0.1f), Is.LessThan(-6f));
        Assert.That(CaveAir.Along(CaveAir.BreathSeconds - 0.1f), Is.GreaterThan(6f));
        Assert.That(CaveAir.ShowsAlong(CaveAir.BreathSeconds * 0.5f), Is.EqualTo(1f).Within(0.01f));
        Assert.That(CaveAir.Loud(0.3f), Is.Zero);
        Assert.That(CaveAir.Loud(5f), Is.GreaterThan(CaveAir.Loud(3f)));
        Assert.That(CaveAir.Hz(4f, 0.5f), Is.GreaterThan(CaveAir.Hz(4f, 1.5f)));
        Assert.That(CaveAir.Flow(4000000f, 0.05f), Is.EqualTo(1.97f).Within(0.02f));
    }

    [Test]
    public void EachDropKeepsItsOwnBeatHoweverOneAsks()
    {
        var drops = new[] { new CaveDrop { every = 3.1f, first = 0.4f, falls = 2f }, new CaveDrop { every = 7.9f, first = 5f, falls = 20f } };
        var whole = CaveAir.Drips(drops, 0f, 60f).Select(d => (d.drop, d.k, d.at)).OrderBy(d => d).ToArray();
        var pieces = Enumerable.Range(0, 60).SelectMany(i => CaveAir.Drips(drops, i, i + 1f)).Select(d => (d.drop, d.k, d.at)).OrderBy(d => d).ToArray();
        CollectionAssert.AreEqual(whole, pieces);
        Assert.That(whole.Count(d => d.drop == 0), Is.EqualTo(20));
        Assert.That(CaveAir.HeardAfter(38f), Is.EqualTo(2.89f).Within(0.02f));
    }

    [Test]
    public void ADropIntoWaterKnocksAndNeverRings()
    {
        foreach (var take in CaveRecipes.IntoWater.Concat(CaveRecipes.Pebble).Concat(CaveRecipes.Pat))
        {
            var made = take.Once();
            int peak = Array.IndexOf(made, made.OrderByDescending(Mathf.Abs).First());
            float after = made.Skip(peak + (int)(0.12f * Noise.Rate)).Max(Mathf.Abs);
            Assert.That(after, Is.LessThan(0.03f * Mathf.Abs(made[peak])), take.name);
        }
    }
}
