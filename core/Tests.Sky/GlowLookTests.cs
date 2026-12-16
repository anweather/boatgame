using NUnit.Framework;

// The glow (X36): only what is past white glows, a fire's core does, and -no-glow turns it off.
public class GlowLookTests
{
    [Test]
    public void WhiteDoesNotGlowAFiresCoreDoes()
    {
        Assert.That(GlowLook.Threshold, Is.GreaterThan(1f));
        var core = FireHeat.Light(0.9f);
        Assert.That(core.r, Is.GreaterThan(GlowLook.Threshold));
    }

    [Test]
    public void NoGlowTurnsItOff()
    {
        Assert.That(GlowLook.Wanted(new[] { "Boat.exe" }), Is.True);
        Assert.That(GlowLook.Wanted(new[] { "Boat.exe", "-no-glow" }), Is.False);
    }
}
