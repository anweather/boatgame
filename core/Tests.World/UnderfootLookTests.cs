// The ground near the eye (#1709, -ground-underfoot): off unless asked for, not yet in everything new, and nothing of it at the menu's low detail.
using NUnit.Framework;

public class UnderfootLookTests
{
    [Test]
    public void OffUnlessAskedForAndNotYetInEverythingNew()
    {
        Assert.IsFalse(UnderfootLook.On);
        CollectionAssert.DoesNotContain(AllNew.Given(new[] { AllNew.Flag }), UnderfootLook.Flag);
    }

    [Test]
    public void NothingAtLowDetail()
    {
        bool was = UnderfootLook.On;
        try
        {
            UnderfootLook.On = true;
            Assert.IsFalse(UnderfootLook.Drawn(0));
            Assert.IsTrue(UnderfootLook.Drawn(1));
            UnderfootLook.On = false;
            Assert.IsFalse(UnderfootLook.Drawn(2));
        }
        finally
        {
            UnderfootLook.On = was;
        }
    }
}
