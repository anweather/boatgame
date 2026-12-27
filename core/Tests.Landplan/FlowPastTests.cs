using System;
using NUnit.Framework;
using UnityEngine;

// Home's waterfall is as full for a friend who has just come as for one who has stood there (FlowPast, #1748): the mean of the last four minutes by the world's clock, never a jump.
public class FlowPastTests
{
    static float Asked(double t) => t % 1700.0 < 600.0 ? 1f : 0.3f;

    [Test]
    public void WhoJoinsSeesTheSameFall()
    {
        var there = new FlowPast();
        for (double t = 20000.0; t < 24000.0; t += 0.5)
        {
            float one = there.At(t, Asked);
            if (t % 37.0 < 0.5) Assert.That(new FlowPast().At(t, Asked), Is.EqualTo(one), $"{t}");
        }
    }

    [Test]
    public void ItFillsOverFourMinutesWithNoJump()
    {
        var past = new FlowPast();
        float was = past.At(9999.0, t => t < 10000.0 ? 0.25f : 1f), at = was;
        Assert.That(was, Is.EqualTo(0.25f).Within(1e-4f));
        for (double t = 9999.5; t < 10300.0; t += 0.5)
        {
            at = past.At(t, x => x < 10000.0 ? 0.25f : 1f);
            Assert.That(at - was, Is.InRange(-1e-4f, 0.75f / 240f));
            was = at;
        }
        Assert.That(at, Is.EqualTo(1f).Within(1e-4f));
    }
}
