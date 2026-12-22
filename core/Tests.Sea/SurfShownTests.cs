// The surf as it is drawn (F45): it comes in across an island's hand-over from its far shape and over time, never in a frame, and a nearer island's bed is taken only once the drawn surf has gone out.
using NUnit.Framework;
using UnityEngine;

public class SurfShownTests
{
    const float Frame = 1f / 60f;

    [Test, Category("Smoke")]
    public void TheSurfComesInOverTimeNotInAFrame()
    {
        var shown = new SurfShown();
        Assert.IsTrue(shown.Step(false, 1f, Frame), "nothing drawn: the first bed is taken at once");
        float last = shown.Share;
        int frames = 0;
        while (shown.Share < 1f && frames < 1000)
        {
            shown.Step(true, 1f, Frame);
            Assert.That(shown.Share - last, Is.LessThanOrEqualTo(Frame / SurfShown.FadeSeconds + 1e-6f));
            last = shown.Share;
            frames++;
        }
        Assert.That(frames, Is.InRange(55, 65));
    }

    [Test]
    public void AnotherBedIsTakenOnlyOnceTheDrawnSurfHasGoneOut()
    {
        var shown = new SurfShown();
        shown.Snap(1f);
        int frames = 0;
        while (!shown.Step(false, 1f, Frame) && frames < 1000)
        {
            Assert.That(shown.Share, Is.GreaterThan(0f));
            frames++;
        }
        Assert.AreEqual(0f, shown.Share);
        Assert.That(frames, Is.InRange(55, 65));
    }

    [Test]
    public void TheSurfFollowsTheIslandsHandOverFromItsFarShape()
    {
        var plan = new IslandSeen(IslandPlan.Home(1));
        float near = Reach.NearWithin(plan), from = Reach.ShownFrom(plan);
        Assert.AreEqual(1f, SurfShown.ByDistance(plan, near * 0.5f));
        Assert.AreEqual(1f, SurfShown.ByDistance(plan, near));
        Assert.AreEqual(0.5f, SurfShown.ByDistance(plan, (near + from) * 0.5f), 1e-4f);
        Assert.AreEqual(0f, SurfShown.ByDistance(plan, from));
        Assert.AreEqual(0f, SurfShown.ByDistance(plan, from * 2f));
    }

    [Test]
    public void ANearerIslandTakesTheBedOnlyWhenClearlyNearer()
    {
        Assert.IsFalse(SurfShown.Takes(300f, 300f));
        Assert.IsFalse(SurfShown.Takes(300f, 300f - SurfShown.NearerBy * 0.5f));
        Assert.IsTrue(SurfShown.Takes(300f, 300f - SurfShown.NearerBy * 2f));
    }

    [Test]
    public void SailingFromOneIslandToTheNextTheSurfNeverJumps()
    {
        var shown = new SurfShown();
        string drawn = null;
        float last = 0f;
        int taken = 0;
        for (float x = 0f; x <= 800f; x += 5f * Frame)
        {
            float awayA = x, awayB = 800f - x;
            string nearest = awayA <= awayB ? "a" : "b";
            float nearestAway = Mathf.Min(awayA, awayB);
            string wanted = drawn != null && !SurfShown.Takes(drawn == "a" ? awayA : awayB, nearestAway) ? drawn : nearest;
            if (shown.Step(wanted == drawn, 1f, Frame) && wanted != drawn)
            {
                Assert.AreEqual(0f, shown.Share, "a bed is swapped only with no surf drawn");
                drawn = wanted;
                taken++;
            }
            Assert.That(Mathf.Abs(shown.Share - last), Is.LessThanOrEqualTo(Frame / SurfShown.FadeSeconds + 1e-6f));
            last = shown.Share;
        }
        Assert.AreEqual("b", drawn);
        Assert.AreEqual(2, taken);
        Assert.AreEqual(1f, shown.Share);
    }
}
