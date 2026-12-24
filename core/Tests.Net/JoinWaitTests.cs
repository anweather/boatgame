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
    public void WhoseFriendsGameClosedLeavesItsVoicesBeforeJoiningTheNextOne()
    {
        Assert.IsTrue(JoinWait.LeavesTheOldFirst(together: false, sessionKept: true, voiceKept: true), "else they would talk on in the channel of the game that closed");
        Assert.IsTrue(JoinWait.LeavesTheOldFirst(together: false, sessionKept: false, voiceKept: true));
        Assert.IsFalse(JoinWait.LeavesTheOldFirst(together: false, sessionKept: false, voiceKept: false), "the first game of an evening has nothing to leave");
        Assert.IsFalse(JoinWait.LeavesTheOldFirst(together: true, sessionKept: true, voiceKept: true), "a game that goes on is left by Leave alone");
    }

    [Test]
    public void ANeverEndingStartIsStillLetGo()
    {
        Assert.IsFalse(JoinWait.Holds(600f));
    }
}
