using NUnit.Framework;

// How many threads work beside the game while one plays (CoresLeft): four cores are the picture's, and three threads are left on a small machine.
public class CoresLeftTests
{
    [TestCase(4, 3)]
    [TestCase(6, 3)]
    [TestCase(8, 4)]
    [TestCase(16, 12)]
    public void WhileOnePlaysThePictureHasCoresOfItsOwn(int cores, int threads) => Assert.That(CoresLeft.WhilePlayed(cores), Is.EqualTo(threads));
}
