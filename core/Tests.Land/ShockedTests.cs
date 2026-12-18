// A sailor struck by a lightning charm (X24, Shocked): a jolt opens the hands for a moment and leaves them standing; a knock-down lays them limp, hands open, until they come to once; a second strike never shortens the first; helped up, they are themselves at once.
using NUnit.Framework;

public class ShockedTests
{
    [Test]
    public void AJoltOpensTheHandsForAMomentButLeavesThemStanding()
    {
        var s = new Shocked();
        Assert.IsFalse(s.HandsOpen);
        s.Jolt(0.5f);
        Assert.IsTrue(s.HandsOpen);
        Assert.IsFalse(s.Down, "a jolt is no knock-down");
        Assert.IsFalse(s.Step(0.3f), "a jolt is never a coming to");
        Assert.IsTrue(s.HandsOpen);
        Assert.IsFalse(s.Step(0.3f));
        Assert.IsFalse(s.HandsOpen, "the hands close again after the moment");
        Assert.AreEqual(1, s.Jolts);
        Assert.AreEqual(0, s.Knocks);
    }

    [Test]
    public void KnockedDownTheyLieLimpUntilTheyComeToOnce()
    {
        var s = new Shocked();
        s.Knock(Shocked.DownFor);
        Assert.IsTrue(s.Down);
        Assert.IsTrue(s.HandsOpen, "the hands are useless while down");
        int cameTo = 0;
        float t = 0f;
        while (t < Shocked.DownFor + 5f)
        {
            if (s.Step(0.1f)) cameTo++;
            t += 0.1f;
            if (t < Shocked.DownFor - 0.2f) Assert.IsTrue(s.Down, $"still down at {t:0.0} s");
        }
        Assert.AreEqual(1, cameTo, "they come to once");
        Assert.IsFalse(s.Down);
        Assert.IsFalse(s.HandsOpen);
    }

    [Test]
    public void ASecondStrikeNeverShortensTheFirst()
    {
        var s = new Shocked();
        s.Knock(10f);
        s.Knock(2f);
        s.Step(5f);
        Assert.IsTrue(s.Down, "the shorter knock-down does not cut the longer short");
        s.Jolt(3f);
        s.Jolt(0.1f);
        s.Step(9f);
        Assert.IsFalse(s.Down);
        Assert.AreEqual(2, s.Knocks);
        Assert.AreEqual(2, s.Jolts);

        var j = new Shocked();
        j.Jolt(3f);
        j.Jolt(0.1f);
        j.Step(1f);
        Assert.IsTrue(j.HandsOpen, "the shorter jolt does not cut the longer short");
    }

    [Test]
    public void HelpedUpTheyAreThemselvesAtOnce()
    {
        var s = new Shocked();
        s.Knock(Shocked.DownFor);
        s.Jolt(1f);
        s.Up();
        Assert.IsFalse(s.Down);
        Assert.IsFalse(s.HandsOpen);
        Assert.IsFalse(s.Step(0.1f), "helped up is not a later coming to");
    }
}
