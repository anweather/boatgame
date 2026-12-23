using System.Linq;
using NUnit.Framework;

// The cargo rack and the shelter at home's stall (#1656): neither is for sale to a crew that has done nothing for the village, both are after its first jobs; the rack for coins, the shelter for coins and six flax lying on the mat, which go into it; each once, whoever buys; what the raft has is in the save; and no coin is made or lost.
public class RaftAtTheStallTests
{
    const string Ann = "ann", Bo = "bo";

    static CrewAsks Begun(int standing)
    {
        var asks = new CrewAsks(1, HomeBoardTests.SeaOf(1));
        asks.Advance(HomeBoardTests.At(0));
        asks.journal.Stands(HomeSea.Home, standing);
        asks.Home.chest.MoveCoins(asks.Purse(Ann), 200);
        return asks;
    }

    static StallOffer Of(CrewAsks asks, RaftThing thing) => asks.stall.ForSale().Single(o => o.good == thing.name);

    [Test]
    public void NothingForTheRaftUntilTheFirstJobsAreDone()
    {
        Assert.IsFalse(Begun(RaftThings.AfterStanding - 1).stall.ForSale().Any(o => RaftThings.Find(o.good) != null));
        var sale = Begun(RaftThings.AfterStanding).stall.ForSale();
        Assert.LessOrEqual(sale.Count, HomeStall.Places);
        Assert.AreEqual(new[] { "1 cargo rack for 6 silver", "1 raft shelter for 9 silver and 6 flax" }, sale.Where(o => RaftThings.Find(o.good) != null).Select(o => o.ToString()).ToArray());
    }

    [Test]
    public void TheRackIsBoughtOnceAndIsInTheSave()
    {
        var asks = Begun(2);
        long coins = asks.Coins;
        var rack = Of(asks, RaftThings.Rack);
        Assert.IsFalse(asks.stall.Buy(rack, Bo), "Bo has no coins");
        Assert.IsTrue(asks.stall.Buy(rack, Ann));
        Assert.IsFalse(asks.stall.Buy(rack, Ann), "it is sold once");
        Assert.AreEqual(CrewPace.Default.raftKg, asks.raft.HoldKg(), "in the hand it holds nothing yet");
        asks.raft.Fit(RaftEarned.Rack);
        Assert.AreEqual((140, coins), (asks.Purse(Ann).coins, asks.Coins));
        Assert.AreEqual(RaftThings.Rack.holdKg, asks.raft.HoldKg());
        string text = AsksSaved.Write(asks);
        Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, 1, asks.sea, out var back));
        Assert.AreEqual(text, AsksSaved.Write(back));
        Assert.IsTrue(back.raft.Has(RaftThings.Rack));
        Assert.IsFalse(back.raft.Has(RaftThings.Shelter));
        Assert.IsFalse(back.stall.ForSale().Any(o => o.good == RaftThings.Rack.name));
    }

    [Test]
    public void TheSheltersFlaxLiesOnTheMatAndGoesIntoIt()
    {
        var asks = Begun(2);
        for (int k = 0; k < 5; k++) asks.stall.Lay(k, AskPlaces.FlaxGood, 0.0);
        var shelter = Of(asks, RaftThings.Shelter);
        Assert.IsFalse(asks.stall.Buy(shelter, Ann), "five are not six");
        Assert.AreEqual(200, asks.Purse(Ann).coins);
        for (int k = 5; k < 8; k++) asks.stall.Lay(k, AskPlaces.FlaxGood, 0.0);
        var seen = asks.stall.Answers(0.0).Find(a => a.good == AskPlaces.FlaxGood);
        Assert.IsTrue(asks.stall.Buy(shelter, Ann));
        asks.raft.Fit(RaftEarned.Shelter);
        Assert.AreEqual(new[] { 0, 1, 2, 3, 4, 5 }, asks.stall.gone.ToArray(), "the bundles the game takes off the mat");
        Assert.AreEqual(110, asks.Purse(Ann).coins);
        Assert.AreEqual(14f, asks.raft.ReachKm());
        Assert.IsEmpty(asks.stall.Sell(seen, Bo, 0.0), "the answer for eight bundles is gone with six of them");
        Assert.AreEqual(2, asks.stall.Answers(0.0).Find(a => a.good == AskPlaces.FlaxGood).count);
    }
}
