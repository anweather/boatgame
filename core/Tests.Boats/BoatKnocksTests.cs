using NUnit.Framework;

// A boat's strikes and slams counted between machines (#1577): heard once by each when they happen, and never again when she changes machines, however long after.
public class BoatKnocksTests
{
    sealed class Machine
    {
        public readonly BoatKnocks knocks = new();
        public float struckAt = -100f, struckBy;
        public int heard;

        public void Struck(float at, float by)
        {
            struckAt = at;
            struckBy = by;
            heard++;
        }

        public BoatKeepings Runs(BoatKeepings kept, float now, float slam = 0f)
        {
            knocks.Ran(struckAt, struckBy, slam, now);
            return knocks.Into(kept);
        }

        public void Copies(BoatKeepings kept, float now)
        {
            if (knocks.Heard(kept).struck) Struck(now, kept.struckBy);
        }

        public void ChangesHands(BoatKeepings kept, float now) => knocks.Begin(kept, struckAt, now);
    }

    [Test]
    public void AStrikeIsHeardOnceByEachThoughTheBoatChangesMachinesHalfAnHourLater()
    {
        Machine host = new(), friend = new();
        var kept = new BoatKeepings();
        host.ChangesHands(kept, 0f);
        friend.ChangesHands(kept, 0f);
        friend.Struck(10f, 6.5f);
        kept = friend.Runs(kept, 10f);
        host.Copies(kept, 10.1f);
        Assert.AreEqual((1, 1), (host.heard, friend.heard), "heard as it happens");

        float later = 10f + 1800f;
        host.ChangesHands(kept, later);
        friend.ChangesHands(kept, later);
        kept = host.Runs(kept, later + 0.02f);
        friend.Copies(kept, later + 0.1f);
        TestContext.Out?.WriteLine($"half an hour later the host runs her: {kept.strikes} strikes counted, the friend has heard {friend.heard}");
        Assert.AreEqual(1, kept.strikes);
        Assert.AreEqual(1, friend.heard);

        host.Struck(later + 60f, 4f);
        kept = host.Runs(kept, later + 60f);
        friend.Copies(kept, later + 60.1f);
        Assert.AreEqual(2, friend.heard, "a new one is heard");
        Assert.AreEqual(4f, friend.struckBy);
    }

    [Test]
    public void HardSlamsAreCountedAtMostEveryThirdOfASecondAndNotOneLeftFromBefore()
    {
        var machine = new Machine();
        machine.ChangesHands(new BoatKeepings(), 100f);
        Assert.AreEqual(0, machine.Runs(default, 100.02f, 1.2f).slams, "what her step last held as she changed machines");
        Assert.AreEqual(1, machine.Runs(default, 100.4f, 1.2f).slams);
        Assert.AreEqual(1, machine.Runs(default, 100.5f, 1.2f).slams);
        Assert.AreEqual(2, machine.Runs(default, 100.8f, 1.2f).slams);
        Assert.AreEqual(2, machine.Runs(default, 102f, 0.5f).slams);
    }
}
