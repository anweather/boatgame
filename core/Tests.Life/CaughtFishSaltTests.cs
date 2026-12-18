// A landed fish (G03, CaughtFish): a good of its kind while fresh and while going off, none once spoiled; salted with exactly a quarter of its weight it keeps, and it is salted once; the salt is untouched when it cannot be salted.
using NUnit.Framework;

public class CaughtFishSaltTests
{
    const double M = 60.0;

    static CaughtFish Snapper(float kg = 4f) => new(LineFishKind.Of("reef snapper"), kg, 0.0);

    [Test]
    public void ItIsAGoodOfItsKindUntilItSpoils()
    {
        var f = Snapper();
        Assert.AreEqual("reef snapper", f.Good(10 * M));
        Assert.AreEqual(Freshness.GoingOff, f.At(CaughtFish.GoesOffAfterMinutes * M));
        Assert.AreEqual("reef snapper", f.Good(60 * M), "going off, it is still a fish to sell");
        Assert.AreEqual(Freshness.Spoiled, f.At(CaughtFish.SpoilsAfterMinutes * M));
        Assert.IsNull(f.Good(CaughtFish.SpoilsAfterMinutes * M));
    }

    [Test]
    public void ExactlyAQuarterOfItsWeightSaltsItOnce()
    {
        var f = Snapper(4f);
        float salt = 1f;
        Assert.IsTrue(f.Salt(ref salt, 89 * M), "going off but not yet spoiled");
        Assert.AreEqual(0f, salt, 1e-6f);
        salt = 3f;
        Assert.IsFalse(f.Salt(ref salt, 90 * M), "salted once");
        Assert.AreEqual(3f, salt, "no salt spent salting it again");
        var late = Snapper(4f);
        salt = 3f;
        Assert.IsFalse(late.Salt(ref salt, CaughtFish.SpoilsAfterMinutes * M));
        Assert.AreEqual(3f, salt, "no salt spent on a spoiled fish");
        var tooLittle = Snapper(4f);
        salt = 0.99f;
        Assert.IsFalse(tooLittle.Salt(ref salt, 0.0));
        Assert.AreEqual(0.99f, salt, "no salt spent when there is too little");
        Assert.AreEqual(Freshness.Fresh, tooLittle.At(0.0));
    }
}
