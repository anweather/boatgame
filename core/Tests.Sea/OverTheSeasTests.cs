// A light far off over the seas (OverTheSeas): in still water it is there to the world's edge; in a swell it goes in the trough and comes again on the crest; a high one is always there.
using NUnit.Framework;

public class OverTheSeasTests
{
    const float World = 2000000f;

    [Test]
    public void InStillWaterItIsSeenToTheWorldsEdge()
    {
        Assert.That(OverTheSeas.Seen(1.6f, 2f, 1000f, World, 0f), Is.EqualTo(1f));
        Assert.That(OverTheSeas.Seen(1.6f, 2f, 4000f, World, 0f), Is.GreaterThan(0.9f));
        Assert.That(OverTheSeas.Seen(1.6f, 2f, 7000f, World, 0f), Is.Zero);
    }

    [Test]
    public void OnASwellItDipsAndComesAgain()
    {
        Assert.That(OverTheSeas.Seen(1.6f + 0.6f, 2f, 1100f, World, 1.8f), Is.GreaterThan(0.95f), "up on a crest");
        Assert.That(OverTheSeas.Seen(1.6f - 0.8f, 2f, 1100f, World, 1.8f), Is.LessThan(0.05f), "down in the trough");
    }

    [Test]
    public void AHighLightStaysAndANearOneToo()
    {
        Assert.That(OverTheSeas.Seen(0.9f + 0.6f, 25f, 3800f, World, 1.8f), Is.EqualTo(1f));
        Assert.That(OverTheSeas.Seen(0.5f, 2f, 100f, World, 3f), Is.EqualTo(1f));
    }

    [Test]
    public void TheLineRunsLowestBetweenTheTwo()
    {
        float low = OverTheSeas.Lowest(1.7f, 2f, 3000f, World);
        Assert.That(low, Is.LessThan(1.7f));
        Assert.That(low, Is.EqualTo(1.85f - 3000f * 3000f / (8f * World)).Within(0.02f));
    }
}
