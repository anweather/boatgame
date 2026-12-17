using NUnit.Framework;

// The hurry's stretch (HurryStretch, R19): what fades in the water and the air lasts longer by half the hurry past one, and never shorter.
public class HurryStretchTests
{
    [Test]
    public void NotHurriedNothingIsStretched()
    {
        Assert.That(HurryStretch.Of(1f), Is.EqualTo(1f));
        Assert.That(HurryStretch.Of(0.5f), Is.EqualTo(1f), "slower than play stretches nothing and shortens nothing");
        Assert.That(HurryStretch.Of(0f), Is.EqualTo(1f));
    }

    [Test]
    public void StretchedByHalfTheHurryPastOne()
    {
        Assert.That(HurryStretch.Of(3f), Is.EqualTo(2f).Within(1e-6f));
        Assert.That(HurryStretch.Of(11f), Is.EqualTo(6f).Within(1e-6f));
        Assert.That(HurryStretch.Of(2f) - HurryStretch.Of(1f), Is.EqualTo(HurryStretch.Of(5f) - HurryStretch.Of(4f)).Within(1e-6f), "the same each step of the hurry");
    }
}
