// The surf's stream held to what #1686's answer says of it: no water made up, nothing under half a metre of sea, nobody taken past two widths of the surf, and what it does and does not do to a raft and a swimmer.
using NUnit.Framework;
using UnityEngine;

public class RipFlowTests
{
    const float RaftOutFresh = 2.21f, RaftOutStrong = 1.81f;
    static readonly SeaThere Fresh = new(2f), Strong = new(3f);

    static RipBeach Gap => new(RipBed.Strip, 15f, 0f);

    [Test]
    public void TheSeaIsTheBenchsOwn()
    {
        Assert.That(Fresh.high, Is.EqualTo(1.24f).Within(0.01f));
        Assert.That(Strong.high, Is.EqualTo(2.08f).Within(0.01f));
    }

    [Test]
    public void WhatGoesInComesOut()
    {
        var flow = new RipFlow(Gap, Strong);
        foreach (var (left, right, near, far) in new[] { (-20f, 20f, 10f, 60f), (0f, 90f, 5f, 90f), (-60f, 3f, 30f, 140f) })
        {
            float sum = 0f, gross = 0f;
            void Through(Vector2 at, Vector2 outward)
            {
                float f = Vector2.Dot(flow.Flux(at), outward) * 0.25f;
                sum += f;
                gross += Mathf.Abs(f);
            }
            for (float a = left + 0.125f; a < right; a += 0.25f)
            {
                Through(new Vector2(a, -near), Vector2.up);
                Through(new Vector2(a, -far), -Vector2.up);
            }
            for (float o = near + 0.125f; o < far; o += 0.25f)
            {
                Through(new Vector2(left, -o), -Vector2.right);
                Through(new Vector2(right, -o), Vector2.right);
            }
            Assert.That(gross, Is.GreaterThan(1f));
            Assert.That(Mathf.Abs(sum), Is.LessThan(0.01f * gross));
        }
    }

    [Test]
    public void ItRunsOutThroughTheGapAndInBesideIt()
    {
        var flow = new RipFlow(Gap, Fresh);
        float edge = flow.beach.Edge(0f), beside = flow.beach.Edge(40f);
        Assert.That(-flow.Steady(new Vector2(0f, edge - flow.surfWide), 100.0).y, Is.EqualTo(flow.speed).Within(0.05f));
        Assert.That(flow.Steady(new Vector2(40f, beside - flow.surfWide * 0.7f), 100.0).y, Is.GreaterThan(0.05f));
    }

    [Test]
    public void NothingRunsUnderHalfAMetreOrWithNoGapOrPastTwoWidthsOfTheSurf()
    {
        Assert.That(RipFlow.SpeedIn(0.49f), Is.Zero);
        Assert.That(RipFlow.SpeedIn(0.5f), Is.GreaterThan(0.5f));
        Assert.That(new RipFlow(new RipBeach(RipBed.Plain, 0f, 0f), Strong).through, Is.Zero);
        var flow = new RipFlow(Gap, Strong);
        Assert.That(flow.Steady(new Vector2(0f, flow.beach.Edge(0f) - 2f * flow.surfWide), 100.0).magnitude, Is.Zero);
    }

    [Test]
    public void ASetOfBigWavesDoublesItForHalfAMinute()
    {
        Assert.That(RipFlow.SetAt(15.0), Is.EqualTo(2f).Within(1e-4f));
        Assert.That(RipFlow.SetAt(31.0), Is.EqualTo(1f).Within(1e-4f));
        Assert.That(RipFlow.SetAt(RipFlow.SetEvery + 15.0), Is.EqualTo(2f).Within(1e-4f));
    }

    [Test]
    public void InAStrongWindGoingAsideBeatsGoingStraightBackUnlessOneSwimsHard()
    {
        var flow = new RipFlow(Gap, Strong);
        float aside = Tracks.AsideFirst(flow, 40.0, 900f).time;
        Assert.That(aside, Is.InRange(60f, 100f));
        Assert.That(Tracks.StraightIn(flow, 40.0, 900f).time, Is.GreaterThan(200f));
        Assert.That(Tracks.StraightIn(flow, 40.0, 900f, 0f, Tracks.SwimsHard).time, Is.LessThan(aside + 15f));
    }

    [Test]
    public void AFloaterIsNotBroughtAshoreButNeverPastTwoWidthsOfTheSurf()
    {
        var flow = new RipFlow(Gap, Strong);
        var floats = Tracks.Floating(flow, 40.0, 900f, 2f);
        Assert.That(floats.there, Is.False);
        Assert.That(floats.furthest, Is.LessThan(2f * flow.surfWide));
    }

    [TestCase(2f, RaftOutFresh, 0.85f)]
    [TestCase(3f, RaftOutStrong, 0.7f)]
    public void AtTheRaftsOwnPaceTheGapNeverHalvesTheWayOut(float wind, float rows, float least)
    {
        var sea = new SeaThere(wind);
        float gap = Tracks.Out(new RipFlow(Gap, sea), 40.0, rows, 0f, 300f).time, today = Tracks.Out(new RipFlow(new RipBeach(RipBed.Plain, 0f, 0f), sea), 40.0, rows, 0f, 300f).time;
        Assert.That(gap / today, Is.GreaterThan(least));
    }

    [Test]
    public void TheRaftIsRowedOutAtThePaceTheTracksTake()
    {
        Assert.That(QuickRun.RowedStraightIntoTheWind(QuickRun.Oared.Raft, 2f).knots / 1.94384f, Is.EqualTo(RaftOutFresh).Within(0.05f));
        Assert.That(QuickRun.RowedStraightIntoTheWind(QuickRun.Oared.Raft, 3f).knots / 1.94384f, Is.EqualTo(RaftOutStrong).Within(0.05f));
    }
}
