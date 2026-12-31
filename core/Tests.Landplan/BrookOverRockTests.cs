// A brook laid down onto cut rock (brief 694, BrookOverRock): on a made-up slope that falls steeply in the middle and whose rock there is cut to a cliff it lies on the rock and not where the old hillside was, comes down over the edge by a fall, never climbs, loses no water between its parts, and is the very same brook where no rock is.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class BrookOverRockTests
{
    const float Long = 60f, Slope = 0.12f, From = 20f, To = 32f;

    static float Slopes(Vector2 p) => 12f - Slope * p.x + 0.05f * Mathf.Abs(p.y);

    static Func<Vector2, float> Hill(float falls) => p => Slopes(p) - falls * Mathf.Clamp01((p.x - From) / (To - From));

    static Func<Vector2, float> Cut(float falls) => p => Slopes(p) - (p.x >= From ? falls : 0f);

    static Func<Vector2, float> Pit(float deep) => p => Slopes(p) - (Rocks(p) ? deep : 0f);

    static bool Rocks(Vector2 p) => p.x >= From && p.x < To;

    static BrookLand Made(float falls = 0f)
    {
        var line = new List<BrookDot>();
        for (int k = 0; k <= Long; k++) line.Add(new BrookDot { at = new Vector2(k, 0f), area = 5000f });
        var brooks = Brook.Of(7, line, new Brook.Land { ground = Hill(falls), sand = _ => 0f, way = _ => false, shut = _ => false });
        return new BrookLand(7, brooks, Hill(falls));
    }

    static BrookLand Settled(float falls) => BrookOverRock.Settled(Made(falls), Rocks, Cut(falls));

    static IEnumerable<BrookStep> OnTheRock(BrookLand land) => land.brooks.SelectMany(b => b.steps).Where(s => Rocks(s.at));

    [Test]
    public void WhereNoRockIsItIsTheSameBrook()
    {
        var was = Made();
        Assert.That(BrookOverRock.Settled(was, _ => false, Hill(0f)), Is.SameAs(was));
    }

    [TestCase(1f)]
    [TestCase(5f)]
    public void ItLiesOnTheRock(float deep)
    {
        var cut = Cut(deep);
        var land = Settled(deep);
        Assert.That(OnTheRock(land).Count(), Is.GreaterThan(30));
        foreach (var s in OnTheRock(land)) Assert.That(s.level - cut(s.at), Is.InRange(-0.3f, BrookOverRock.PoolMost + 0.01f), $"at {s.at}");
        foreach (var s in OnTheRock(land)) Assert.That(land.At(s.at).ground, Is.EqualTo(cut(s.at)));
    }

    [Test]
    public void WhereTheTurfStillLiesItKeepsItsBed()
    {
        var land = Settled(0f);
        Assert.That(land.brooks[0], Is.EqualTo(Made().brooks[0]).Using<Brook>((a, b) => a.steps.SequenceEqual(b.steps)));
        foreach (var s in OnTheRock(land)) Assert.That(land.Notched(s.at, Slopes(s.at)), Is.LessThan(s.level), "and the bed is cut into it");
        Assert.That(land.Notched(new Vector2(25f, 3f), 5f), Is.EqualTo(5f), "but nowhere else");
    }

    [Test]
    public void OverAnEdgeItFalls()
    {
        var edge = Settled(2f).brooks.SelectMany(b => b.steps).Where(s => s.at.x > From - 1f && s.at.x < From + 1f).Max(s => s.drop);
        Assert.That(edge, Is.InRange(1.5f, 2.5f));
    }

    [Test]
    public void DownAHighFaceItGoesUnderTheStones()
    {
        var land = Settled(9f);
        Assert.That(land.brooks.SelectMany(b => b.steps).Max(s => s.drop), Is.LessThan(BrookOverRock.FallMost));
        Assert.That(land.brooks[0].goesUnder && land.brooks[1].fromUnder);
        Assert.That(land.brooks[0].steps[^1].at.x, Is.EqualTo(From).Within(2f));
        Assert.That(land.brooks[1].steps[0].at.x, Is.EqualTo(From).Within(2f));
    }

    [TestCase(4f)]
    [TestCase(5.5f)]
    public void OutOfAPitItComesNoHigherThanItWentIn(float deep)
    {
        var land = BrookOverRock.Settled(Made(), Rocks, Pit(deep));
        Assert.That(land.brooks.Count, Is.GreaterThan(1));
        for (int b = 1; b < land.brooks.Count; b++) Assert.That(land.brooks[b].steps[0].level, Is.LessThanOrEqualTo(land.brooks[b - 1].steps[^1].level + BrookOverRock.NoHigher + BrookOverRock.StepMost));
    }

    [TestCase(1f)]
    [TestCase(6f)]
    [TestCase(9f)]
    public void ItNeverClimbsAndNoneIsLost(float deep)
    {
        var land = Settled(deep);
        foreach (var b in land.brooks)
            for (int k = 1; k < b.steps.Length; k++)
            {
                Assert.That(b.steps[k].level, Is.LessThanOrEqualTo(b.steps[k - 1].level + 1e-4f));
                if (b.steps[k - 1].level - b.steps[k].level > BrookOverRock.Falls) Assert.That(b.steps[k - 1].drop, Is.EqualTo(b.steps[k - 1].level - b.steps[k].level).Within(0.011f));
            }
        for (int b = 1; b < land.brooks.Count; b++) Assert.That(land.brooks[b - 1].goesUnder && land.brooks[b].fromUnder, "it goes under the stones and comes out below");
        Assert.That(land.brooks[0].steps[0].at, Is.EqualTo(Made().brooks[0].steps[0].at));
        Assert.That(land.brooks[^1].steps[^1].at, Is.EqualTo(Made().brooks[^1].steps[^1].at));
    }

    [Test]
    public void FarAboveTheRockAndBelowItTheBrookIsAsItWas()
    {
        var was = Made(2f).brooks[0].steps.ToDictionary(s => s.at);
        foreach (var s in Settled(2f).brooks.SelectMany(b => b.steps).Where(s => s.at.x < From - 6f || s.at.x > To + 1f)) Assert.That(s, Is.EqualTo(was[s.at]));
    }
}
