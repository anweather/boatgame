using NUnit.Framework;

// How big the picture may be drawn (#1647): the sizes and their places in the menu.
public class PictureSizesTests
{
    [Test]
    public void TheMenuGoesFromByItselfThroughEverySize()
    {
        Assert.That(PictureSizes.AtMenuPlace(0), Is.EqualTo(PictureSizes.ByItself));
        for (int place = 0; place <= PictureSizes.Steps.Length; place++) Assert.That(PictureSizes.MenuPlace(PictureSizes.AtMenuPlace(place)), Is.EqualTo(place));
    }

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
