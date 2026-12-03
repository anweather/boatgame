// Race to the bell (G3): the finish goes by the stamp each strike carries, not by when it reaches the host; finishes within 0.15 s tie; a strike from someone not racing is the bell's plain one; later finishers are rung once and cut no notch.
using NUnit.Framework;

public class BellRaceTests
{
    const int Host = 0, Joiner = 1, Third = 2, Walker = 7;

    [Test]
    public void OrderIsByStampNotByWhenItArrives()
    {
        var round = VillageRounds.PlayingLetGo(Host, Joiner);
        var race = new BellRace(round);
        double s = VillageRounds.Start;
        Assert.AreEqual(BellStrike.Finish, race.Strike(Host, s + 40.10));
        Assert.IsFalse(race.Step(s + 40.12), "the host waits a moment for a stamp on its way");
        Assert.AreEqual(BellStrike.Finish, race.Strike(Joiner, s + 39.90), "the joiner's strike arrives later but was struck first");
        Assert.IsTrue(race.Step(s + 40.10 + BellRace.SettleFor));
        Assert.AreEqual(Joiner, race.Order[0].racer);
        CollectionAssert.AreEqual(new[] { Joiner }, round.Winners);
        Assert.AreEqual(1, round.Notches(Joiner));
        Assert.AreEqual(0, round.Notches(Host));
        Assert.AreEqual(BellRace.WinnerTolls, race.Tolls(Joiner));
        Assert.AreEqual(BellRace.LaterTolls, race.Tolls(Host));
    }

    [Test]
    public void FinishesWithinASixthOfASecondTie()
    {
        var round = VillageRounds.PlayingLetGo(Host, Joiner, Third);
        var race = new BellRace(round);
        double s = VillageRounds.Start;
        race.Strike(Host, s + 50.00);
        race.Strike(Joiner, s + 50.14);
        race.Strike(Third, s + 50.16);
        race.Step(s + 51.0);
        CollectionAssert.AreEqual(new[] { Host, Joiner }, round.Winners);
        Assert.AreEqual(0, round.Notches(Third));
    }

    [Test]
    public void OnlyRacersStrikesCountAndLaterOnesRingOnce()
    {
        var round = VillageRounds.PlayingLetGo(Host, Joiner);
        var race = new BellRace(round);
        double s = VillageRounds.Start;
        Assert.AreEqual(BellStrike.Plain, race.Strike(Walker, s + 5.0), "not racing: the bell's own strike, a raft as now");
        Assert.AreEqual(BellStrike.Plain, race.Strike(Host, s - 1.0), "struck before the start");
        Assert.AreEqual(BellStrike.Finish, race.Strike(Host, s + 30.0));
        Assert.AreEqual(BellStrike.Again, race.Strike(Host, s + 30.5));
        race.Step(s + 31.0);
        Assert.AreEqual(RoundPhase.Over, round.Phase, "the round ends at the first finish");
        Assert.AreEqual(BellStrike.Later, race.Strike(Joiner, s + 45.0));
        Assert.AreEqual(BellRace.LaterTolls, race.Tolls(Joiner));
        Assert.AreEqual(0, round.Notches(Joiner));
        Assert.AreEqual(0, race.Tolls(Walker));
    }
}
