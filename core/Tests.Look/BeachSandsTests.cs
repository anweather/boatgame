using NUnit.Framework;
using UnityEngine;

// An island's sand is its own rock's: coral pale, lava the dark warm grey that black sand is in the sun, a high island's gold between them, some low islands pink, and the same island always the same.
public class BeachSandsTests
{
    [Test]
    public void SandIsOfItsIslandsRock()
    {
        for (int seed = 1; seed <= 200; seed++)
        {
            float coral = GroundPalette.Brightness(BeachSands.For(IslandKind.Cay, seed)), gold = GroundPalette.Brightness(BeachSands.For(IslandKind.High, seed));
            Assert.That(coral, Is.GreaterThan(gold - 0.05f));
            Assert.That(gold, Is.GreaterThan(0.6f));
            Assert.That(GroundPalette.Brightness(BeachSands.For(IslandKind.Tall, seed)), Is.InRange(0.33f, 0.4f));
            Assert.That(BeachSands.For(IslandKind.Atoll, seed), Is.EqualTo(BeachSands.For(IslandKind.Atoll, seed)));
        }
    }

    [Test]
    public void BlackSandIsBrownAndNotBlue()
    {
        Assert.That(BeachSands.Lava.r, Is.GreaterThan(BeachSands.Lava.g + 0.02f));
        Assert.That(BeachSands.Lava.g, Is.GreaterThan(BeachSands.Lava.b + 0.02f));
    }

    [Test]
    public void AboutOneLowIslandInFiveIsPink()
    {
        int pink = 0;
        for (int seed = 1; seed <= 2000; seed++)
            if (BeachSands.For(IslandKind.Cay, seed).Equals(BeachSands.Pink)) pink++;
        Assert.That(pink / 2000f, Is.EqualTo(BeachSands.PinkShare).Within(0.04f));
    }

    [Test]
    public void AGeneratedIslandsSandLeansTowardItsCliffs()
    {
        Color beach = new(0.8f, 0.7f, 0.5f), dark = new(0.2f, 0.2f, 0.2f);
        Assert.That(GroundPalette.Brightness(BeachSands.OfRock(beach, dark)), Is.LessThan(GroundPalette.Brightness(beach)).And.GreaterThan(GroundPalette.Brightness(dark)));
    }
}
