// The switch of home's waterfall made again (HomeFall, -home-fall, #1709): asked for it is on, and never at the menu's low detail.
using NUnit.Framework;

public class HomeFallTests
{
    [TestCase(true, 2, true)]
    [TestCase(true, 1, true)]
    [TestCase(true, 0, false)]
    [TestCase(false, 2, false)]
    public void ItRunsWhenAskedForButNotAtLowDetail(bool asked, int detail, bool runs) => Assert.AreEqual(runs, HomeFall.Chosen(asked, detail));
}
