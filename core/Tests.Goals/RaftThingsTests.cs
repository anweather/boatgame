using System.Linq;
using NUnit.Framework;

// What the village sells for the raft (#1656): bare she carries 150 kg and her crew reaches 8 km; with the rack 420 kg, seven logs and not two; with the shelter 14 km; each once; and an ask's pay is by a bare raft's reach whatever she has.
public class RaftThingsTests
{
    [Test]
    public void TheRackCarriesMoreAndTheShelterReachesFarther()
    {
        var raft = new RaftFit();
        Assert.AreEqual((150f, 8f), (raft.HoldKg(), raft.ReachKm()));
        Assert.IsTrue(raft.Add(RaftThings.Rack));
        Assert.IsFalse(raft.Add(RaftThings.Rack), "once");
        Assert.AreEqual((420f, 8f), (raft.HoldKg(), raft.ReachKm()));
        Assert.AreEqual(7, (int)(raft.HoldKg() / Goods.Of(ShipPrice.Timber).kg));
        Assert.IsTrue(raft.Add(RaftThings.Shelter));
        Assert.AreEqual((420f, 14f), (raft.HoldKg(), raft.ReachKm()));
        Assert.AreEqual(500f, raft.HoldKg(new CrewPace { raftKg = 500f }), "never less than she had");
        Assert.AreEqual(AskBoat.Canoe, AskPace.Default.SlowestThatCan(raft.ReachKm()), "a job past 8 km still pays a canoe's rate");
    }

    [Test]
    public void EachIsOfferedAfterTheFirstJobsAndUntilItIsBought()
    {
        var raft = new RaftFit();
        foreach (var t in RaftThings.All)
        {
            Assert.IsFalse(raft.Offered(t, t.afterStanding - 1));
            Assert.IsTrue(raft.Offered(t, t.afterStanding));
            raft.Add(t);
            Assert.IsFalse(raft.Offered(t, 99));
            Assert.AreSame(t, RaftThings.Find(t.name));
        }
        Assert.AreEqual(RaftThings.All.Length, raft.Names.Count());
    }
}
