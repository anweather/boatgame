// The throw (G10): the wind-up's share fills over a second; the speed follows it, 14 m/s at most for a 1.5 kg thing; the same wind-up and look give the same landing to within 1 cm; too little wind-up is the drop.
using NUnit.Framework;
using UnityEngine;

public class ThrowTests
{
    static readonly Vector3 Hand = new(0f, 1.5f, 0f);
    static readonly Vector3 Look = new Vector3(0f, 0.5f, 1f).normalized;

    [Test]
    public void TheWindUpsShareFillsOverASecond()
    {
        Assert.AreEqual(0f, Throwing.Share(0.0));
        Assert.AreEqual(0.6f, Throwing.Share(0.6), 1e-6f);
        Assert.AreEqual(1f, Throwing.Share(3.0));
        Assert.IsFalse(Throwing.Throws(Throwing.Share(0.05)), "a quick let-go is the plain drop");
        Assert.IsTrue(Throwing.Throws(0.6f));
    }

    [Test]
    public void TheSpeedFollowsTheShareAlongTheLook()
    {
        Assert.AreEqual(14f, Throwing.Speed(1f, 1.5f), 1e-5f);
        Assert.AreEqual(7f, Throwing.Speed(0.5f, 1.5f), 1e-5f);
        Assert.Less(Throwing.Speed(1f, 4f), 14f, "a heavier thing goes slower");
        Assert.AreEqual(Throwing.Fastest, Throwing.Speed(1f, 0.01f), 1e-5f);
        var v = Throwing.Velocity(0.5f, 1.5f, Look * 3f);
        Assert.AreEqual(7f, v.magnitude, 1e-4f);
        Assert.AreEqual(0f, Vector3.Angle(v, Look), 0.01f);
    }

    [Test]
    public void TheSameWindUpAndLookGiveTheSameLanding()
    {
        Assert.IsTrue(Throwing.Lands(Throwing.From(Hand, Throwing.Share(0.6), 1.5f, Look), 0f, out var first));
        for (int i = 0; i < 3; i++)
        {
            Assert.IsTrue(Throwing.Lands(Throwing.From(Hand, Throwing.Share(0.6), 1.5f, Look), 0f, out var again));
            Assert.Less(Vector3.Distance(first.at, again.at), 0.01f);
        }
        TestContext.Out?.WriteLine($"a coconut at a 0.6 wind-up, looking 27 degrees up from 1.5 m, lands {first.at.z:0.00} m off after {first.flown:0.00} s");
        Assert.AreEqual(0f, first.at.y, 1e-4f);
        Assert.Greater(first.at.z, 6f);
        Assert.Less(first.at.z, 10f);
        Assert.IsTrue(Throwing.Lands(Throwing.From(Hand, 0.3f, 1.5f, Look), 0f, out var shorter));
        Assert.Less(shorter.at.z, first.at.z, "less wind-up, shorter");
        var half = Throwing.Fly(Throwing.From(Hand, 0.6f, 1.5f, Look), 0.5f);
        var halfAgain = Throwing.Fly(Throwing.From(Hand, 0.6f, 1.5f, Look), 0.5f);
        Assert.AreEqual(half.at, halfAgain.at);
    }
}
