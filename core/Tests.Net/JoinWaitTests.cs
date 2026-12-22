// A joiner whose start takes half a minute is waited for, not dropped as it joins (B505).
using NUnit.Framework;

public class JoinWaitTests
{
    [Test, Category("Smoke")]
    public void TheHostWaitsOutTheSlowestStartSeenTwiceOver()
    {
        Assert.IsTrue(JoinWait.Holds(JoinWait.SlowestStartSeen * 2f), $"approval {JoinWait.ApprovalSeconds} s, silence {JoinWait.SilenceMs} ms");
    }

    [Test]
    public void ANeverEndingStartIsStillLetGo()
    {
        Assert.IsFalse(JoinWait.Holds(600f));
    }
}
