// The host's islands as a friend is sent them (#1399): the switch and the seed come back whole for every int seed, the largest and smallest among them, so a friend is never put on another world.
using NUnit.Framework;

public class IslandsSentTests
{
    [Test]
    public void EverySeedComesBackWholeWithItsSwitch()
    {
        foreach (int seed in new[] { 0, 1, -1, 1 << 30, -(1 << 30) - 1, 1234567890, int.MaxValue, int.MinValue })
            foreach (bool made in new[] { false, true })
            {
                long sent = IslandsSent.Pack(made, seed);
                Assert.AreEqual(seed, IslandsSent.Seed(sent), $"seed {seed}, made {made}");
                Assert.AreEqual(made, IslandsSent.Made(sent), $"seed {seed}, made {made}");
            }
    }

    [Test]
    public void OnlyTheHandMadeIslandsOnSeedZeroAreSentAsNothing()
    {
        Assert.AreEqual(0L, IslandsSent.Pack(false, 0));
        Assert.AreNotEqual(0L, IslandsSent.Pack(true, 0));
        Assert.AreNotEqual(0L, IslandsSent.Pack(false, int.MinValue));
    }
}
