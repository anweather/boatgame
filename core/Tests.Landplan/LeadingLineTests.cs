// Two marks in line (#1782): in line anywhere on the line out to sea and nowhere behind them, the way to steer brings a raft onto it from either side, a hand's step aside at the gap is told by the eye, a stone and a pole find each other and never two at once, and a pair finds its place behind a gap where a raft can come in and none where it cannot.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class LeadingLineTests
{
    static readonly LeadingLine Line = new(new Vector2(0f, 0f), new Vector2(0f, -60f));

    [TestCase(20f)]
    [TestCase(150f)]
    [TestCase(900f)]
    public void OnTheLineTheyStandOneOverTheOther(float out_) => Assert.IsTrue(Line.InLine(new Vector2(0f, out_)));

    [Test]
    public void BehindThemThereIsNoWayIn()
    {
        Assert.IsFalse(Line.InLine(new Vector2(0f, -30f)));
        Assert.AreEqual(0, Line.Steer(new Vector2(5f, -30f)));
    }

    [TestCase(40f)]
    [TestCase(-40f)]
    public void SteeringAsTheyTellBringsARaftOntoTheLine(float aside)
    {
        var at = new Vector2(aside, 500f);
        for (int i = 0; i < 400 && at.y > 100f; i++)
        {
            var right = new Vector2(-1f, 0f);
            at += new Vector2(0f, -1f) + right * (0.5f * Line.Steer(at));
        }
        Assert.Less(Mathf.Abs(Line.Aside(at)), 1.5f);
    }

    [TestCase(30f)]
    [TestCase(-30f)]
    public void TheOneWhoCarriesTheFarMarkIsSentTheRightWay(float stands)
    {
        var eye = new Vector2(0f, 200f);
        var far = new Vector2(stands, -60f);
        for (int i = 0; i < 200; i++) far += new Vector2(-1f, 0f) * (0.4f * new LeadingLine(Vector2.zero, far).Carry(eye));
        Assert.IsTrue(new LeadingLine(Vector2.zero, far).InLine(eye), far.ToString());
    }

    [Test]
    public void AnEyeTellsAStepAsideAtTheGap()
    {
        Assert.Less(Line.AsideAsSeen(120f, LeadingLine.InLineWithin), 1f);
        Assert.IsFalse(Line.InLine(new Vector2(1f, 120f)));
        Assert.Greater(new LeadingLine(Vector2.zero, new Vector2(0f, -6f)).AsideAsSeen(120f, LeadingLine.InLineWithin), 3f, "marks close together tell less");
    }

    [Test]
    public void EachMarkBelongsToOneLine()
    {
        var pairs = LeadingLine.Pairs(new[] { new Vector2(0f, 0f), new Vector2(500f, 0f), new Vector2(3f, 0f) }, new[] { new Vector2(0f, -50f), new Vector2(500f, -40f) });
        Assert.AreEqual(2, pairs.Count);
        Assert.IsEmpty(LeadingLine.Pairs(new[] { Vector2.zero }, new[] { new Vector2(0f, -3f) }), "side by side they lead nowhere");
        Assert.IsEmpty(LeadingLine.Pairs(new[] { Vector2.zero }, new[] { new Vector2(0f, -400f) }));
    }

    static float Beach(Vector2 p, float gapAt, float wide)
    {
        float land = Mathf.Clamp(-p.y * 0.08f, -4f, 6f);
        bool reef = Mathf.Abs(p.y - 110f) < 10f && Mathf.Abs(p.x - gapAt) > wide * 0.5f;
        return reef ? -0.4f : land;
    }

    [TestCase(0f)]
    [TestCase(25f)]
    public void APairFindsItsPlaceBehindAGap(float gapAt)
    {
        var place = LeadingPlace.Behind(p => Beach(p, gapAt, 14f), new Vector2(gapAt, 110f), new Vector2(0f, -1f));
        Assert.IsNotNull(place);
        Assert.Less(Mathf.Abs(place.line.Aside(new Vector2(gapAt, 110f))), 0.5f, "the line runs through the gap");
        Assert.Greater(Beach(place.line.near, gapAt, 14f), 0.5f);
        Assert.Greater(Beach(place.line.far, gapAt, 14f), Beach(place.line.near, gapAt, 14f));
    }

    [Test]
    public void NoGapNoMarks() => Assert.IsNull(LeadingPlace.Behind(p => Beach(p, 900f, 14f), new Vector2(0f, 110f), new Vector2(0f, -1f)));
}
