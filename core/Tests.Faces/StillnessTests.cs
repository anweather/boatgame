using NUnit.Framework;

// Two places may each know that the air is dead: the hush after the great storm at home and the lee of the mountain. Neither takes the other's word away.
public class StillnessTests
{
    static float Hush() => 0.8f;
    static float Lee() => 0.3f;

    [TearDown]
    public void NobodySaysSo()
    {
        Sounds.StillsNoMore(Hush);
        Sounds.StillsNoMore(Lee);
    }

    [Test]
    public void TheStillestIsHeardWhoeverCameLast()
    {
        Sounds.Stills(Hush);
        Sounds.Stills(Lee);
        Assert.AreEqual(0.2f, Sounds.Stirring, 1e-5f);
    }

    [Test]
    public void OneThatGoesLeavesTheOther()
    {
        Sounds.Stills(Hush);
        Sounds.Stills(Lee);
        Sounds.StillsNoMore(Lee);
        Assert.AreEqual(0.2f, Sounds.Stirring, 1e-5f);
        Sounds.StillsNoMore(Hush);
        Assert.AreEqual(1f, Sounds.Stirring);
    }
}
