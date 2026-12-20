using NUnit.Framework;

// The debug panel's words (B485): the test helm's keys in plain words, the skip points by the glossary's word, and the readout in plain words with the sailing word in brackets, none of the old helm's words left.
public class HelmWordsTests
{
    static readonly string[] Old = { "sheet in/out", "auto-trim", "reef/furl", "Backspace reset", "Tab next boat", "jump to the raft", "Jump to", "stalled (let out)", "drawing", "leeway", "swamped", "shipping water" };

    [Test]
    public void TheTestHelmsKeysSayWhatTheyDoInPlainWords()
    {
        StringAssert.StartsWith("Test helm (F1):", HelmWords.TestHelmKeys);
        StringAssert.Contains("the sail's rope in and out", HelmWords.TestHelmKeys);
        StringAssert.Contains("Tab the test helm's next boat", HelmWords.TestHelmMore);
        StringAssert.Contains("Backspace puts it back at its start", HelmWords.TestHelmMore);
        StringAssert.Contains("Skip points:", HelmWords.SkipPoints);
        Assert.AreEqual("Skip to:", HelmWords.SkipTo);
    }

    [Test]
    public void TheReadoutUsesThePlainWordsWithTheSailingWordInBrackets()
    {
        Assert.AreEqual(HelmWords.Furled, HelmWords.Trim(true, true, true));
        StringAssert.Contains("flapping (luffing)", HelmWords.Trim(false, true, false));
        Assert.AreEqual("stalled: ease the sail out", HelmWords.Trim(false, false, true));
        Assert.AreEqual("pulling", HelmWords.Trim(false, false, false));
        Assert.AreEqual("head to wind (in irons)", HelmWords.PointOfSail(30f, false));
        Assert.AreEqual("close reach", HelmWords.PointOfSail(50f, false));
        Assert.AreEqual("head to wind (in irons)", HelmWords.PointOfSail(50f, true));
        Assert.AreEqual("wind 40° off the bow", HelmWords.WindOffTheBow(40f));
        Assert.AreEqual("sideways drift 7°", HelmWords.SidewaysDrift(7f));
        Assert.AreEqual("full of water", HelmWords.Full);
        Assert.AreEqual("taking on water", HelmWords.TakingOn);
    }

    [Test]
    public void NoneOfTheOldHelmsWordsAreLeft()
    {
        var all = string.Join(" | ", HelmWords.TestHelmKeys, HelmWords.TestHelmMore, HelmWords.SkipPoints, HelmWords.SkipTo,
            HelmWords.Trim(false, true, false), HelmWords.Trim(false, false, true), HelmWords.Trim(false, false, false), HelmWords.PointOfSail(10f, false), HelmWords.Full, HelmWords.TakingOn, HelmWords.SidewaysDrift(3f));
        foreach (var old in Old) StringAssert.DoesNotContain(old, all);
    }
}
