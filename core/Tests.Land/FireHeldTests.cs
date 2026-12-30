using NUnit.Framework;

// The one great fire the ground knows (FireHeld): the nearest place that wants it has it, and one that wants it no more takes it from nobody else.
public class FireHeldTests
{
    [SetUp]
    public void Nobody() => FireHeld.Forget();

    [Test]
    public void AnIslandThatIsNotSeenDoesNotPutOutTheFireOfTheOneIStandOn()
    {
        object farm = new(), nearIsle = new();
        for (int frame = 0; frame < 3; frame++)
        {
            Assert.IsTrue(FireHeld.By(farm, true, 30f));
            Assert.IsFalse(FireHeld.By(nearIsle, false, 3000f));
            Assert.IsTrue(FireHeld.Elsewhere, "home's own fire does not take the ground's light back");
        }
        FireHeld.By(farm, false);
        Assert.IsFalse(FireHeld.Elsewhere);
    }

    [Test]
    public void OfTwoThatBurnTheNearestHasItWhicheverAsksFirst()
    {
        object farm = new(), village = new();
        Assert.IsTrue(FireHeld.By(village, true, 900f));
        Assert.IsTrue(FireHeld.By(farm, true, 40f));
        Assert.IsFalse(FireHeld.By(village, true, 900f));
        Assert.IsTrue(FireHeld.By(farm, true, 1000f), "it keeps it until the other is nearer");
        Assert.IsTrue(FireHeld.By(village, true, 200f));
        Assert.IsFalse(FireHeld.By(farm, true, 1000f));
    }
}
