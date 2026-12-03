using NUnit.Framework;

public class ClockAsksTests
{
    [Test]
    public void TheHigherAskerWinsAndGivingUpRestoresTheOther()
    {
        var asks = new GameClock.Asks<float>();
        Assert.IsFalse(asks.Stands(out _), "nobody asks");
        asks.Take("the bench", GameClock.Rank.Measurer, 6f);
        asks.Take("the host", GameClock.Rank.Network, 1f);
        asks.Take("the menu", GameClock.Rank.Menu, 3f);
        Assert.IsTrue(asks.Stands(out float speed));
        Assert.AreEqual(1f, speed, "the network's word over the menu's and a measurer's");
        Assert.AreEqual("the host", asks.Holder);
        asks.GiveUp("the host");
        asks.Stands(out speed);
        Assert.AreEqual(3f, speed, "the menu's again");
        Assert.AreEqual("the menu", asks.Holder);
        asks.GiveUp("the menu");
        asks.Stands(out speed);
        Assert.AreEqual(6f, speed, "the measurer's again");
        asks.GiveUp("the bench");
        Assert.IsFalse(asks.Stands(out _));
        Assert.IsNull(asks.Holder);
    }

    [Test]
    public void OfOneRankTheLatestStands()
    {
        var asks = new GameClock.Asks<float>();
        asks.Take("a", GameClock.Rank.Menu, 2f);
        asks.Take("b", GameClock.Rank.Menu, 6f);
        asks.Stands(out float speed);
        Assert.AreEqual(6f, speed);
        asks.Take("a", GameClock.Rank.Menu, 12f);
        asks.Stands(out speed);
        Assert.AreEqual(12f, speed, "asking again makes it the latest");
    }

    [Test]
    public void TheClocksSpeedIsTheStandingAsk()
    {
        Assert.AreEqual(1f, GameClock.Speed, "nobody asks: the shared clock's own speed");
        try
        {
            GameClock.AskSpeed("a test", GameClock.Rank.Measurer, 6f);
            Assert.AreEqual(6f, GameClock.Speed);
            GameClock.Faster();
            Assert.AreEqual(12f, GameClock.Speed, "the menu's ask over the measurer's");
            Assert.AreEqual(GameClock.TheMenu, GameClock.SpeedHolder);
            GameClock.AskSpeed("a host", GameClock.Rank.Network, 1f);
            Assert.AreEqual(1f, GameClock.Speed, "the network's over the menu's");
            GameClock.GiveUpSpeed("a host");
            Assert.AreEqual(12f, GameClock.Speed);
            GameClock.SpeedNormal();
            Assert.AreEqual(6f, GameClock.Speed);
        }
        finally
        {
            GameClock.GiveUpSpeed("a host");
            GameClock.SpeedNormal();
            GameClock.GiveUpSpeed("a test");
        }
        Assert.AreEqual(1f, GameClock.Speed);
    }

    [Test]
    public void TheWorldsTimeNeverJumpsBackWhenAnAheadIsGivenUp()
    {
        double was = GameClock.Ahead;
        try
        {
            GameClock.AskAhead("a host", GameClock.Rank.Network, was + 100.0);
            Assert.AreEqual(was + 100.0, GameClock.Ahead, 1e-9);
            GameClock.MoveAhead(5.0);
            Assert.AreEqual(was + 100.0, GameClock.Ahead, 1e-9, "a move under a held ahead does not show");
            GameClock.GiveUpAhead("a host");
            Assert.AreEqual(was + 100.0, GameClock.Ahead, 1e-9, "the clock goes on from where the world was");
            Assert.IsNull(GameClock.AheadHolder);
        }
        finally
        {
            GameClock.GiveUpAhead("a host");
            GameClock.MoveAheadTo(was);
        }
    }

    [Test]
    public void AnAskedSourceStandsOverTheClocksOwn()
    {
        try
        {
            GameClock.AskSource("a test", GameClock.Rank.Measurer, () => 42.0);
            Assert.AreEqual(42.0, GameClock.Now, 1e-9);
            GameClock.AskSource("a menu", GameClock.Rank.Menu, () => 7.0);
            Assert.AreEqual(7.0, GameClock.Now, 1e-9);
            Assert.AreEqual("a menu", GameClock.SourceHolder);
            GameClock.GiveUpSource("a menu");
            Assert.AreEqual(42.0, GameClock.Now, 1e-9);
        }
        finally
        {
            GameClock.GiveUpSource("a menu");
            GameClock.GiveUpSource("a test");
        }
        Assert.IsNull(GameClock.SourceHolder);
    }
}
