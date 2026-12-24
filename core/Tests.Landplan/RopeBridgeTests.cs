// The rope bridge's rule (#203): it hangs, gives under a walker, swings by their leaning and a friend's, stays up under two and tips with three, comes to rest again; the same people on it make the same bridge on two machines to the last bit, and one that heard of them late comes to it as the swing dies; and one stands on every plank but the missing ones.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RopeBridgeTests
{
    static RopeBridge Made() => new(new Vector3(0f, 65f, 0f), new Vector3(27f, 64f, 9f), 7);

    static List<BridgeLoad> On(params BridgeLoad[] loads) => new(loads);

    static BridgeLoad At(RopeBridge b, float share, float side = 0f, float sideways = 0f) => new() { along = b.length * share, side = side, sideways = sideways };

    static float Run(RopeBridge b, System.Func<double, List<BridgeLoad>> on, double from, double to, float wind = 0f)
    {
        float most = 0f;
        for (double t = from; t < to; t += 0.05)
        {
            b.Until(t, on(t), wind);
            most = Mathf.Max(most, Mathf.Abs(b.Pose.swing1));
        }
        return most;
    }

    [Test]
    public void ItSagsAndGivesUnderAWalkerAndComesToRest()
    {
        var b = Made();
        float rest = b.Place(b.length * 0.5f, 0f, 0f).y;
        Assert.AreEqual(64.5f - RopeBridge.Sag, rest, 0.01f);
        Run(b, _ => On(At(b, 0.5f)), 0.0, 8.0);
        float under = b.Place(b.length * 0.5f, 0f, 0f).y;
        Assert.That(rest - under, Is.InRange(0.1f, 0.6f));
        Run(b, _ => On(), 8.0, 50.0);
        Assert.AreEqual(rest, b.Place(b.length * 0.5f, 0f, 0f).y, 0.01f);
    }

    [Test]
    public void AFriendCanMakeItSwingAndTwoDoNotTipIt()
    {
        var b = Made();
        float walking = Run(b, t => On(At(b, 0.3f + 0.02f * (float)t)), 0.0, 14.0);
        var c = Made();
        float swung = Run(c, t => On(At(c, 0.5f), At(c, 0.45f, 0.35f * Mathf.Sin(2.35f * (float)t), 0.82f * Mathf.Cos(2.35f * (float)t))), 0.0, 14.0);
        TestContext.Out?.WriteLine($"a walker swings it {walking:0.00} m, a friend who means it {swung:0.00}");
        Assert.That(walking, Is.InRange(0.02f, 0.35f));
        Assert.Greater(swung, 0.45f);
        Assert.Greater(swung, 2f * walking);
        Assert.IsFalse(c.Tipped(c.length * 0.5f));
    }

    [Test]
    public void AThirdTipsIt()
    {
        var b = Made();
        bool tipped = false;
        for (double t = 0.0; t < 12.0 && !tipped; t += 0.05)
        {
            b.Until(t, On(At(b, 0.4f, 0.1f), At(b, 0.5f), At(b, 0.6f)), 3f);
            tipped = b.Tipped(b.length * 0.5f);
        }
        Assert.IsTrue(tipped);
    }

    [Test]
    public void TwoMachinesHaveTheSameBridge()
    {
        RopeBridge one = Made(), other = Made(), late = Made();
        List<BridgeLoad> Who(double t) => On(At(one, 0.2f + 0.03f * (float)t, 0.2f * Mathf.Sin((float)t)));
        for (long k = 0; k < 20 * 60; k++)
        {
            double t = k * RopeBridge.Tick;
            one.Until(t + 0.001, Who(t), 5f);
            other.Until(t + 0.001, Who(t), 5f);
            late.Until(t + 0.001, t < 5.0 ? On() : Who(t), 5f);
        }
        Assert.AreEqual(one.Pose, other.Pose);
        Assert.Less((one.Place(one.length * 0.5f, 0f, 0f) - late.Place(one.length * 0.5f, 0f, 0f)).magnitude, 0.08f);
    }

    [Test]
    public void OneStandsOnEveryPlankButTheMissing()
    {
        var b = Made();
        b.Until(0.0, On(), 0f);
        int holes = 0;
        for (int k = 0; k < b.planks; k++)
            if (!b.Holds((k + 0.5f) * RopeBridge.PlankEvery, 0f)) holes++;
        Assert.AreEqual(2, holes);
        Assert.IsFalse(b.Holds(b.length * 0.3f, 1f));
        Assert.IsTrue(b.Over(b.Place(b.length * 0.3f, 0.2f, 0.1f), out float along, out float side));
        Assert.AreEqual(b.length * 0.3f, along, 0.05f);
        Assert.AreEqual(0.2f, side, 0.03f);
    }

    [Test]
    public void ALeapIsToldFromTheFeet()
    {
        var b = Made();
        b.Until(0.0, On(), 0f);
        var crew = new BridgeCrew();
        bool landed = false;
        foreach (float high in new[] { 0f, 0.3f, 0.6f, 0.7f, 0.5f, 0.2f, 0f })
        {
            crew.Begin();
            crew.Take(b, 1, b.Place(b.length * 0.5f, 0f, high), 0.05f);
            crew.End();
            landed |= crew.loads.Count == 1 && crew.loads[0].lands;
        }
        Assert.IsTrue(landed);
    }
}
