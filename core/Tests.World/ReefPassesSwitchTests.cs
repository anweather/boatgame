// The switch of the reef's passes off the stream mouths (experiment #1234): off unless -reef-passes is given.
using NUnit.Framework;

public class ReefPassesSwitchTests
{
    [Test]
    public void OffUnlessAskedFor()
    {
        Assert.IsFalse(ReefPasses.On);
        Assert.AreEqual("-reef-passes", ReefPasses.Flag);
    }
}
