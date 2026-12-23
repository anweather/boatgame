using NUnit.Framework;
using UnityEngine;

// A person's hand closed on what it holds (#149): the hands are the two sailors' own, measured from their models. Every finger ends on the thing and none goes into it, the thumb closes from the other side, and the knuckles lie along a bar.
public class FingerSumsTests
{
    static readonly Vector3[][] Joints =
    {
        new Vector3[] { new(-0.0489f, -0.0047f, 0.0318f), new(-0.0634f, -0.0320f, 0.0574f), new(-0.0962f, -0.0556f, 0.0824f), new(-0.1348f, -0.0062f, 0.0339f), new(-0.1669f, -0.0155f, 0.0387f), new(-0.1934f, -0.0298f, 0.0415f),
            new(-0.1340f, 0f, 0f), new(-0.1749f, -0.0149f, -0.0059f), new(-0.2071f, -0.0306f, -0.0085f), new(-0.1262f, 0.0004f, -0.0253f), new(-0.1613f, -0.0113f, -0.0371f), new(-0.1898f, -0.0249f, -0.0441f),
            new(-0.1136f, -0.0062f, -0.0494f), new(-0.1369f, -0.0165f, -0.0606f), new(-0.1528f, -0.0272f, -0.0673f) },
        new Vector3[] { new(-0.0400f, -0.0040f, 0.0264f), new(-0.0521f, -0.0267f, 0.0479f), new(-0.0791f, -0.0463f, 0.0684f), new(-0.1120f, -0.0049f, 0.0283f), new(-0.1386f, -0.0126f, 0.0324f), new(-0.1605f, -0.0245f, 0.0347f),
            new(-0.1107f, 0f, 0f), new(-0.1451f, -0.0124f, -0.0047f), new(-0.1722f, -0.0256f, -0.0068f), new(-0.1047f, 0.0001f, -0.0210f), new(-0.1341f, -0.0095f, -0.0306f), new(-0.1577f, -0.0212f, -0.0366f),
            new(-0.0947f, -0.0049f, -0.0409f), new(-0.1139f, -0.0138f, -0.0503f), new(-0.1273f, -0.0227f, -0.0558f) },
    };

    static FingerSums.Hand Hand(int person, int side)
    {
        var at = new Vector3[FingerSums.Fingers, FingerSums.Joints + 1];
        for (int f = 0; f < FingerSums.Fingers; f++)
        {
            for (int j = 0; j < FingerSums.Joints; j++)
            {
                var p = Joints[person][f * 3 + j];
                at[f, j] = side == 0 ? p : new Vector3(-p.x, p.y, p.z);
            }
            at[f, 3] = FingerSums.Tip(at[f, 1], at[f, 2]);
        }
        return new FingerSums.Hand(at, side);
    }

    static float FromBar(Vector3 p, Vector3 centre, Vector3 bar)
    {
        var v = p - centre;
        return (v - bar * Vector3.Dot(v, bar)).magnitude;
    }

    [Test]
    public void TheVillagesPeopleGoByTheSameSwitchAsThePlayers() => Assert.AreEqual(PlayerFigures.Flag, PeoplePicked.Flag);

    [Test]
    public void TheFingersCloseOnABarAndNoneGoesIntoIt([Values(0, 1)] int person, [Values(0, 1)] int side, [Values(0.012f, 0.024f, 0.045f)] float round)
    {
        var h = Hand(person, side);
        var s = FingerSums.Close(h, round);
        var bar = Vector3.Cross(h.fingers, h.palm).normalized;
        for (int f = 1; f < FingerSums.Fingers; f++)
        {
            float tip = FromBar(s.at[f, 3], s.centre, bar) - round;
            TestContext.Out?.WriteLine($"person {person} hand {side} round {round * 1000f:0} mm, finger {f}: its end {tip * 1000f:0.0} mm off the bar");
            Assert.That(tip, Is.InRange(0.004f, 0.03f), $"finger {f}'s end is on the bar");
            for (int j = 0; j < 3; j++)
                for (float t = 0f; t <= 1f; t += 0.25f)
                    Assert.That(FromBar(Vector3.Lerp(s.at[f, j], s.at[f, j + 1], t), s.centre, bar), Is.GreaterThan(round), $"finger {f}, bone {j}, is outside the bar");
        }
    }

    [Test]
    public void TheThumbClosesFromTheOtherSide([Values(0, 1)] int person, [Values(0.012f, 0.024f)] float round)
    {
        var h = Hand(person, 0);
        var s = FingerSums.Close(h, round);
        var bar = Vector3.Cross(h.fingers, h.palm).normalized;
        float off = FromBar(s.at[0, 3], s.centre, bar) - round;
        TestContext.Out?.WriteLine($"person {person}, round {round * 1000f:0} mm: the thumb's end {off * 1000f:0.0} mm off the bar");
        Assert.That(off, Is.InRange(0f, 0.03f));
        Assert.That(FromBar(s.at[0, 2], s.centre, bar), Is.GreaterThan(round));
    }

    [Test]
    public void ARoundThingFillsTheHand([Values(0.03f, 0.05f, 0.08f)] float round)
    {
        var h = Hand(0, 1);
        var s = FingerSums.Close(h, round, true);
        for (int f = 1; f < FingerSums.Fingers; f++) Assert.That((s.at[f, 3] - s.centre).magnitude - round, Is.InRange(0.002f, 0.035f), $"finger {f} at {round}");
        Assert.That(Vector3.Dot(s.centre - h.knuckles, h.palm), Is.GreaterThan(round), "it lies against the palm, not in it");
    }

    [Test]
    public void AHandOnABarLaysItsKnucklesAlongItWithThePalmTheWayAsked([Values(0, 1)] int side)
    {
        var h = Hand(0, side);
        var bars = new[] { Vector3.right, Vector3.up, new Vector3(0.6f, 0.3f, 0.74f).normalized };
        var forearm = new Vector3(0.1f, -0.4f, 0.9f).normalized;
        foreach (var bar in bars)
            foreach (var toward in new[] { Vector3.down, Vector3.forward })
            {
                var turn = FingerSums.OnBar(h, forearm, bar, toward);
                var fingers = turn * h.fingers;
                var palm = turn * h.palm;
                Assert.That(Vector3.Dot(fingers, bar), Is.EqualTo(0f).Within(1e-3f), "the fingers go over the bar");
                Assert.That(Vector3.Dot(palm, bar), Is.EqualTo(0f).Within(1e-3f));
                Assert.That(Vector3.Dot(palm, toward), Is.GreaterThanOrEqualTo(-1e-3f), "the palm is the way asked");
                Assert.That(Vector3.Dot(fingers, forearm), Is.GreaterThan(0f), "the hand goes on from the forearm");
            }
        var along = FingerSums.OnBar(h, Vector3.forward, Vector3.forward, Vector3.down) * h.fingers;
        Assert.That(Vector3.Dot(along, Vector3.forward), Is.EqualTo(0f).Within(1e-3f), "a bar the forearm lies along is still held across the hand");
    }

    [Test]
    public void EachModelHasItsOwnMeasuresAndTheFingersCloseInATenthOfASecond()
    {
        Assert.That(PlayerFigures.Measures.Length, Is.EqualTo(16));
        Assert.That(PlayerFigures.Eyes("man"), Is.EqualTo(1.648f).Within(0.002f));
        Assert.That(PlayerFigures.Eyes("woman"), Is.EqualTo(1.539f).Within(0.002f));
        Assert.That(PlayerFigures.NameAfter(new[] { "game", "-people" }), Is.Null);
        Assert.That(PlayerFigures.NameAfter(new[] { "game", "-people", "-quiet" }), Is.Null);
        Assert.That(PlayerFigures.NameAfter(new[] { "game", "-people", "Ice-cutter" }), Is.EqualTo("Ice cutter"));
        float closed = 0f;
        for (int n = 0; n < 8; n++) closed = PlayerFigures.Closing(closed, true, 1f / 60f);
        Assert.That(closed, Is.EqualTo(1f));
        Assert.That(PlayerFigures.Closing(1f, false, 1f), Is.EqualTo(0f));
        Assert.That(Grasp.Bar(Vector3.zero, 0.02f).kind, Is.EqualTo(Grasp.Kind.Round), "a bar with no way to it is a thing in the palm");
        Assert.That(default(Grasp).Holds, Is.False);
    }
}
