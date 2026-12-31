using NUnit.Framework;

// The clouds' march with its askings shifted (NoStripes, #1795): off unless asked for, and only in the two forms of the sky that have its compiled form.
public class NoStripesTests
{
    [Test]
    public void OffUnlessAskedFor() => Assert.That(NoStripes.On, Is.False);

    [Test]
    public void DrawnOnlyWithTheSkysLooksAndOnlyWhenAsked()
    {
        foreach (string looks in new[] { SkyLooks.All, SkyLooks.Mixed })
        {
            Assert.That(NoStripes.Drawn(looks, true), Is.True);
            Assert.That(NoStripes.Drawn(looks, false), Is.False);
        }
        foreach (string looks in new[] { SkyLooks.None, SkyLooks.Fluff, SkyLooks.Heaps }) Assert.That(NoStripes.Drawn(looks, true), Is.False);
    }
}
