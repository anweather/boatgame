// Fallen stones wedged where broken rock would hold a player (brief 619, WedgedStones, BrokenCliffsWedged): they fill from one height to another and leave the cave under them open, they are told and read back the same, and rock that is a hundred random cubes is tidied just as its skin tidies it.
using System;
using NUnit.Framework;

public class WedgedStonesTests
{
    static WedgedStones Some()
    {
        var some = new WedgedStones(new int[0], new float[0]);
        for (int z = -2; z <= 2; z++)
            for (int x = -2; x <= 2; x++) some.Wedge(x, z, 3f, 6f);
        return some;
    }

    [TestCase(0f, 5.9f, 0f, true)]
    [TestCase(0.5f, 4f, -0.5f, true)]
    [TestCase(0f, 6.1f, 0f, false)]
    [TestCase(0f, 2.9f, 0f, false)]
    [TestCase(2.4f, 5f, 0f, true)]
    [TestCase(2.6f, 5f, 0f, false)]
    [TestCase(3f, 5f, 0f, false)]
    public void StoneLiesFromItsFootToItsTopAndNoFurther(float x, float y, float z, bool stone) => Assert.That(Some().Holds(x, y, z), Is.EqualTo(stone));

    [Test]
    public void AColumnWedgedTwiceReachesOverBoth()
    {
        var some = Some();
        some.Wedge(0, 0, 1f, 4f);
        Assert.That(some.Holds(0f, 1.5f, 0f) && some.Holds(0f, 5.5f, 0f), Is.True);
        Assert.That(some.Holds(1f, 1.5f, 0f), Is.False);
    }

    [Test]
    public void AStoneBesideOneThatHangsHighClosesTheChinkUnderIt()
    {
        var some = new WedgedStones(new int[0], new float[0]);
        for (int z = 0; z <= 1; z++)
        {
            some.Wedge(0, z, 20f, 26f);
            some.Wedge(1, z, 0f, 5f);
        }
        Assert.That(some.Holds(0.7f, 2f, 0.5f), Is.True, "nearer the low stone there is stone from its foot up");
        Assert.That(some.Holds(0.3f, 2f, 0.5f), Is.False, "nearer the high one the cave under it is left");
    }

    [Test]
    public void TwoLayingsAreTheSameWhereNoStoneDiffers()
    {
        WedgedStones some = Some(), more = new(some);
        Assert.That(WedgedStones.Same(some, more, -9, -9, 9, 9), Is.True);
        more.Wedge(5, 0, 1f, 8f);
        Assert.That(WedgedStones.Same(some, more, -9, -9, 4, 9), Is.True);
        Assert.That(WedgedStones.Same(some, more, -9, -9, 9, 9, out float least, out float most), Is.False);
        Assert.That((least, most), Is.EqualTo((1f, 8f)));
        Assert.That(WedgedStones.Same(null, some, 3, 3, 9, 9), Is.True);
        Assert.That(WedgedStones.Same(null, some, 2, 2, 9, 9), Is.False);
    }

    [Test]
    public void AStoneThatAddsNothingIsNotLaid()
    {
        var some = Some();
        Assert.That(some.Wedge(1, 1, 3.5f, 6f), Is.False);
        Assert.That(some.Wedge(1, 1, 3.5f, 6.2f), Is.True);
        Assert.That(some.Wedge(9, 9, 0f, 1f), Is.True);
    }

    [Test]
    public void ToldAndReadBackItIsTheSame()
    {
        var some = Some();
        some.Wedge(-40, 7, -3f, 2f);
        some.Told(out var at, out var spans);
        var again = new WedgedStones(at, spans);
        Assert.That(again.Count, Is.EqualTo(26));
        Assert.That(again.Holds(-40f, 0f, 7f), Is.True);
        again.Told(out var at2, out var spans2);
        Assert.That(at2, Is.EqualTo(at));
        Assert.That(spans2, Is.EqualTo(spans));
    }

    [Test]
    public void BitsAreTidiedAsTheSkinTidiesCubes()
    {
        var r = new Random(619);
        for (int k = 0; k < 20000; k++)
        {
            bool here = r.Next(2) == 0;
            var beside = new uint[6];
            int stone = 0;
            for (int b = 0; b < 6; b++) stone += (int)(beside[b] = (uint)r.Next(2));
            uint tidy = CliffHold.Tidied(here ? 1u : 0u, beside[0], beside[1], beside[2], beside[3], beside[4], beside[5]);
            Assert.That(tidy, Is.EqualTo((here ? stone > 1 : stone >= 5) ? 1u : 0u), $"{here} with {stone}");
        }
    }
}
