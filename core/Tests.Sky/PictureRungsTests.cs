using NUnit.Framework;

// The ladder a slow graphics card goes down (#1647): the samples go before the size, a weak card begins without them, another card begins anew, and what the player chose stands over it.
public class PictureRungsTests
{
    const string Card = "Some Card 5", Other = "Other Card 7";
    const int Itself = EdgeSmoothing.ByItself, AnySize = PictureSizes.ByItself, None = PictureRungs.Unknown;

    static PictureRungs.Drawn Drawn(int smoothing, int size, int detail, bool given, bool weak, int kept, string keptFor = Card) =>
        PictureRungs.On(PictureRungs.Standing(smoothing, size, detail, given, weak, kept, keptFor, Card), smoothing, size);

    static void Is(PictureRungs.Drawn drawn, int size, int samples, bool filter)
    {
        Assert.That(drawn.size, NUnit.Framework.Is.EqualTo(size));
        Assert.That(drawn.samples, NUnit.Framework.Is.EqualTo(samples));
        Assert.That(drawn.filter, NUnit.Framework.Is.EqualTo(filter));
    }

    [Test]
    public void AQuickCardKeepsTheWholePictureWithFourSamples() => Is(Drawn(Itself, AnySize, 1, false, false, None), 100, 4, false);

    [Test]
    public void AWeakCardBeginsWithTheEdgeFilterAndTheWholePicture() => Is(Drawn(Itself, AnySize, 1, false, true, None), 100, 1, true);

    [TestCase(0, 100, 4, false)]
    [TestCase(1, 100, 1, true)]
    [TestCase(2, 85, 1, true)]
    [TestCase(3, 75, 1, true)]
    [TestCase(4, 67, 1, true)]
    public void EachRungAsItIsDrawn(int kept, int size, int samples, bool filter) => Is(Drawn(Itself, AnySize, 1, false, true, kept), size, samples, filter);

    [TestCase(100, 1, false)]
    [TestCase(75, 1, true)]
    [TestCase(75, 0, false)]
    [TestCase(100, 0, false)]
    public void OnlyASmallerPictureOverLowDetailIsSharpenedAsItIsSpread(int size, int detail, bool sharpened) => Assert.That(PictureRungs.Sharpened(size, detail), NUnit.Framework.Is.EqualTo(sharpened));

    [Test]
    public void AnotherCardBeginsAnew()
    {
        Is(Drawn(Itself, AnySize, 1, false, false, 4, Other), 100, 4, false);
        Is(Drawn(Itself, AnySize, 1, false, true, 0, Other), 100, 1, true);
    }

    [Test]
    public void LowDetailIsNeverOver75AndMayGoTo67()
    {
        Is(Drawn(Itself, AnySize, 0, false, false, None), 75, 1, true);
        Is(Drawn(Itself, AnySize, 0, false, false, 0), 75, 1, true);
        Is(Drawn(Itself, AnySize, 0, false, false, 4), 67, 1, true);
        Is(Drawn(Itself, AnySize, 0, true, false, 4), 75, 1, true);
    }

    [Test]
    public void HighDetailAndADetailAToolGaveAreWholeWithSamplesOnAnyCard([Values] bool weak)
    {
        Is(Drawn(Itself, AnySize, 2, false, weak, 4), 100, 4, false);
        Is(Drawn(Itself, AnySize, 1, true, weak, 4), 100, 4, false);
    }

    [Test]
    public void SmoothingSwitchedOnStandsOnEveryRungAndSoDoesOff([Values(-1, 0, 1, 2, 3, 4)] int kept, [Values(0, 1, 2)] int detail, [Values] bool weak)
    {
        var on = Drawn(EdgeSmoothing.On, AnySize, detail, false, weak, kept);
        Assert.That((on.samples, on.filter), NUnit.Framework.Is.EqualTo((4, false)));
        var off = Drawn(EdgeSmoothing.Off, AnySize, detail, false, weak, kept);
        Assert.That((off.samples, off.filter), NUnit.Framework.Is.EqualTo((1, false)));
        Assert.That(on.size, NUnit.Framework.Is.EqualTo(off.size));
    }

    [Test]
    public void ASizeThePlayerChoseStandsOnEveryRung([Values(100, 85, 75, 67)] int chosen, [Values(-1, 0, 1, 4)] int kept, [Values(0, 1, 2)] int detail) =>
        Assert.That(Drawn(Itself, chosen, detail, false, false, kept).size, NUnit.Framework.Is.EqualTo(chosen));

    [Test]
    public void ASizeThereIsNoneOfIsByItself() => Is(Drawn(Itself, 3, 1, false, false, 2), 85, 1, true);

    [Test]
    public void WhatThePlayerChoseIsNoRungToSpendFifteenSecondsOn()
    {
        Assert.That(PictureRungs.Range(Itself, AnySize, 1), NUnit.Framework.Is.EqualTo((0, 4)));
        Assert.That(PictureRungs.Range(EdgeSmoothing.On, AnySize, 1), NUnit.Framework.Is.EqualTo((1, 4)), "only the size is left to go down");
        Assert.That(PictureRungs.Range(Itself, 85, 1), NUnit.Framework.Is.EqualTo((0, 1)), "only the samples are left to go");
        Assert.That(PictureRungs.Range(EdgeSmoothing.On, 85, 1), NUnit.Framework.Is.EqualTo((1, 1)));
        Assert.That(PictureRungs.Range(Itself, AnySize, 0), NUnit.Framework.Is.EqualTo((3, 4)));
    }

    [Test]
    public void TheMenuGoesFromByItselfToOnToOffAndBackToWhatIsKept()
    {
        Assert.That(EdgeSmoothing.AtMenuPlace(0), NUnit.Framework.Is.EqualTo(Itself));
        for (int place = 0; place <= EdgeSmoothing.LastMenuPlace; place++) Assert.That(EdgeSmoothing.MenuPlace(EdgeSmoothing.AtMenuPlace(place)), NUnit.Framework.Is.EqualTo(place));
        Assert.That(EdgeSmoothing.MenuPlace(7), NUnit.Framework.Is.EqualTo(0));
    }
}
