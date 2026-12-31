// How big each loose thing is to the look and in the hand (LooseSizes): every kind that is not the raft's own part or a pole has a length and a thickness, and what is long to the look is not a lump in the hand.
using NUnit.Framework;

public class LooseSizesTests
{
    [Test]
    public void EveryKindHasASize()
    {
        foreach (LooseKind kind in System.Enum.GetValues(typeof(LooseKind)))
        {
            Assert.That(LooseSizes.Length(kind), Is.InRange(0.05f, 6f), kind.ToString());
            Assert.That(LooseSizes.InTheHand(kind).radius, Is.InRange(0.01f, 0.35f), kind.ToString());
        }
    }

    [Test]
    public void ALongThingIsHeldAlongItsLength()
    {
        foreach (var kind in new[] { LooseKind.Torch, LooseKind.Flax, LooseKind.OldSail, LooseKind.Timber }) Assert.That(LooseSizes.InTheHand(kind).length, Is.EqualTo(LooseSizes.Length(kind)), kind.ToString());
        Assert.That(LooseSizes.InTheHand(LooseKind.Coconut).length, Is.Zero);
    }
}
