using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The eyes' tilt over every way on and off a boat (#466): flown off, stepped or fallen off, the oar let go and stood up, from one deck to another and back aboard, no frame turns the view more than the one ease allows, and it ends as level, or as tilted, as what one is then on.
public class ViewTiltTests
{
    const float Frame = 1f / 60f;
    const int Raft = 7, Canoe = -12;

    static readonly Quaternion Heeled = Quaternion.Euler(4f, 0f, 9f), Level = Quaternion.identity;

    static IEnumerable<TestCaseData> Ways()
    {
        int up = ViewTilt.Aboard(Raft, false), seated = ViewTilt.Aboard(Raft, true), off = ViewTilt.OffAllBoats;
        yield return new TestCaseData(up, Heeled, off, Level, 0f).SetArgDisplayNames("flown or stepped off");
        yield return new TestCaseData(seated, Heeled, off, Level, 0f).SetArgDisplayNames("off from the oar's seat");
        yield return new TestCaseData(up, Heeled, off, Level, 1.2f).SetArgDisplayNames("fallen into the sea");
        yield return new TestCaseData(up, Heeled, off, Level, -6f).SetArgDisplayNames("flown off into a turn");
        yield return new TestCaseData(seated, Quaternion.Euler(1f, 0f, 2f), up, Heeled, 0f).SetArgDisplayNames("the oar let go and stood up");
        yield return new TestCaseData(up, Heeled, ViewTilt.Aboard(Canoe, false), Quaternion.Euler(-6f, 0f, -8f), 0f).SetArgDisplayNames("to another deck");
        yield return new TestCaseData(off, Level, up, Heeled, 0f).SetArgDisplayNames("aboard");
    }

    [TestCaseSource(nameof(Ways))]
    public void NoFrameTurnsTheViewMoreThanTheEaseAllows(int from, Quaternion fromDeck, int to, Quaternion toDeck, float roll)
    {
        var look = Quaternion.Euler(12f, 70f, 0f);
        var tilt = new ViewTilt();
        var was = tilt.Turned(from, fromDeck, 0f, look, Frame);
        Assert.That(Between(was, fromDeck * look), Is.LessThan(0.01f), "at first the deck's own tilt");
        float rolled = 0f;
        for (int frame = 0; frame < 120; frame++)
        {
            float rollWas = rolled;
            rolled = SailorSums.RollSeen(rolled, roll, Frame);
            var now = tilt.Turned(to, toDeck, roll, look, Frame);
            Assert.That(Between(was, now), Is.LessThan(SailorSums.RollAtMost * Frame + Mathf.Abs(rolled - rollWas) + 0.01f), $"frame {frame}");
            was = now;
        }
        Assert.That(Between(was, toDeck * look * Quaternion.Euler(0f, 0f, roll)), Is.LessThan(0.02f));
    }

    [Test]
    public void AboardTheViewRidesTheDeckWithNoLag()
    {
        var look = Quaternion.Euler(5f, 200f, 0f);
        var tilt = new ViewTilt();
        for (int frame = 0; frame < 90; frame++)
        {
            var deck = Quaternion.Euler(3f * Mathf.Sin(frame * 0.1f), 0f, 5f * Mathf.Cos(frame * 0.07f));
            Assert.That(Between(tilt.Turned(ViewTilt.Aboard(Raft, false), deck, 0f, look, Frame), deck * look), Is.LessThan(0.01f));
        }
    }

    [Test]
    public void OneBoatStoodOnAndSatOnIsToldFromAnyOtherAndFromNone()
    {
        var all = new HashSet<int> { ViewTilt.OffAllBoats };
        foreach (int boat in new[] { Raft, Canoe, 8, -11 })
            foreach (bool seated in new[] { false, true }) Assert.That(all.Add(ViewTilt.Aboard(boat, seated)), Is.True);
    }

    static float Between(Quaternion a, Quaternion b) => ViewTilt.Degrees(a * Quaternion.Inverse(b));
}
