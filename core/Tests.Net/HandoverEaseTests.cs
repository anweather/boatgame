using NUnit.Framework;
using UnityEngine;

// A boat handed to another machine eased, not jumped (B229, D19): the copy's stream comes in from behind her, and the machine that gave her up shows her going on as she went, the gap dying away.
public class HandoverEaseTests
{
    const float Frame = 1f / 60f;

    static float Worst(HandoverEase ease, System.Func<float, Vector3> raw, Vector3 going, float seconds, out Vector3 last, out Vector3 lastRaw)
    {
        float worst = 0f;
        var before = ease.Step(raw(0f), Frame);
        last = before;
        lastRaw = raw(0f);
        for (float t = Frame; t < seconds; t += Frame)
        {
            lastRaw = raw(t);
            var shown = ease.Step(lastRaw, Frame);
            var past = shown - before - going * Frame;
            worst = Mathf.Max(worst, new Vector2(past.x, past.z).magnitude);
            before = shown;
        }
        last = before;
        return worst;
    }

    [Test]
    public void AStreamHalfAMetreBehindHerIsTakenUpWithoutAFrameOverTwoCentimetres()
    {
        var going = new Vector3(1.6f, 0f, 0f);
        var ease = new HandoverEase();
        ease.Begin(Vector3.zero, going);
        System.Func<float, Vector3> raw = t => t < 0.3f ? Vector3.zero : going * t - new Vector3(0.5f, 0f, 0f);
        float worst = Worst(ease, raw, going, 6f, out var last, out var stream);
        Assert.Less(worst, 0.02f, "the largest move of a frame past her going");
        Assert.AreEqual(stream.x, last.x, 0.01f, "she is where the stream has her once it is taken up");
        Assert.IsFalse(ease.Easing);
    }

    [Test]
    public void WithoutTheEaseAStreamAMetreBehindJumpsHerHalfAMetre()
    {
        var ease = new HandoverEase();
        var going = new Vector3(1.6f, 0f, 0f);
        System.Func<float, Vector3> raw = t => t < 0.3f ? Vector3.zero : going * t - new Vector3(1f, 0f, 0f);
        Assert.Greater(Worst(ease, raw, going, 2f, out _, out _), 0.4f);
    }

    [Test]
    public void ABoatLaidFarAwayIsNeverEased()
    {
        var ease = new HandoverEase();
        ease.Begin(Vector3.zero, Vector3.zero);
        ease.Step(Vector3.zero, Frame);
        var shown = ease.Step(new Vector3(300f, 0f, 0f), Frame);
        Assert.AreEqual(300f, shown.x, 1e-4f);
        Assert.IsFalse(ease.Easing);
    }

    [Test]
    public void HerHeaveIsLeftToTheStream()
    {
        var ease = new HandoverEase();
        ease.Begin(Vector3.zero, Vector3.zero);
        ease.Step(Vector3.zero, Frame);
        var shown = ease.Step(new Vector3(0f, 0.4f, 0f), Frame);
        Assert.AreEqual(0.4f, shown.y, 1e-5f);
    }
}
