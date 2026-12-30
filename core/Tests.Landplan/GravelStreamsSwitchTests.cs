// The switch of the gravel along the streams (#1819): off unless it is asked for by its own name.
using NUnit.Framework;

public sealed class GravelStreamsSwitchTests
{
    [Test]
    public void ItIsOffUnlessAsked()
    {
        Assert.IsFalse(GravelStreams.On);
        Assert.IsFalse(GravelStreams.Asked(null));
        Assert.IsFalse(GravelStreams.Asked(new[] { "-land-first" }));
        Assert.IsTrue(GravelStreams.Asked(new[] { "-land-first", GravelStreams.Flag }));
    }
}
