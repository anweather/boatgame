using NUnit.Framework;

// How big the picture is drawn (#1647): the player's choice before all, else what this card was brought down to, with low detail never over 75 and another card beginning anew.
public class PictureSizesTests
{
    const string Card = "Some Card 5", Other = "Other Card 7";

    [TestCase(1, false, 100, Card, 100)]
    [TestCase(1, false, 75, Card, 75)]
    [TestCase(1, false, 75, Other, 100, TestName = "Another card begins anew")]
    [TestCase(1, true, 67, Card, 100, TestName = "A detail given draws it whole")]
    [TestCase(2, false, 67, Card, 100, TestName = "High detail draws it whole")]
    [TestCase(0, false, 100, "", 75)]
    [TestCase(0, false, 67, Card, 67)]
    [TestCase(0, true, 67, Card, 75)]
    [TestCase(1, false, 40, Card, 100, TestName = "A size there is none of is the whole one")]
    public void ByItself(int detail, bool given, int kept, string keptFor, int drawn) =>
        Assert.That(PictureSizes.Drawn(PictureSizes.ByItself, detail, given, kept, keptFor, Card), Is.EqualTo(drawn));

    [Test]
    public void ASizeThePlayerChoseStandsOverAllElse([Values(100, 85, 75, 67)] int chosen, [Values(0, 1, 2)] int detail, [Values] bool given) =>
        Assert.That(PictureSizes.Drawn(chosen, detail, given, 75, Card, Card), Is.EqualTo(chosen));

    [Test]
    public void TheMenuGoesFromByItselfThroughEverySize()
    {
        Assert.That(PictureSizes.AtMenuPlace(0), Is.EqualTo(PictureSizes.ByItself));
        for (int place = 0; place <= PictureSizes.Steps.Length; place++) Assert.That(PictureSizes.MenuPlace(PictureSizes.AtMenuPlace(place)), Is.EqualTo(place));
    }

    [Test]
    public void ASizeThereIsNoneOfIsByItself() => Assert.That(PictureSizes.Drawn(3, 1, false, 85, Card, Card), Is.EqualTo(85));

    [Test]
    public void EachStepIsSmallerAndUrpDoesNotTakeItForTheWholePicture()
    {
        const int UrpCallsWhole = 95;
        for (int i = 1; i < PictureSizes.Steps.Length; i++)
        {
            Assert.That(PictureSizes.Steps[i], Is.LessThan(PictureSizes.Steps[i - 1]));
            Assert.That(PictureSizes.Steps[i], Is.LessThan(UrpCallsWhole));
        }
    }
}
