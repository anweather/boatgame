// The first four hours of play for four crews on worlds 1 to 5 (PlayedVoyage.FirstEvenings), half an hour at a time: what is new to them, what water they cross again, when they are told of a shore and stand on one, and when the raft has what home sells for it.
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

[NonParallelizable]
public class FirstEveningsTests
{
    IslandWorld before;

    [OneTimeSetUp]
    public void TheSeaAsItIsInPlay() => before = SeaInPlay.Begins();

    [OneTimeTearDown]
    public void AsItWas() => SeaInPlay.Ends(before);

    const double Hours = 4.0;
    const int Halves = 8;
    static readonly (string name, int players, PlayedPace pace)[] Crews = { ("a pair", 2, PlayedPace.Ordinary), ("one alone", 1, PlayedPace.Ordinary), ("a slow pair", 2, PlayedPace.Slow), ("alone and slow", 1, PlayedPace.Slow) };

    static PlayedVoyage Played(int world, int players, PlayedPace pace, bool farther)
    {
        var v = new PlayedVoyage(world, players, pace);
        v.FirstEvenings(Hours, asks => asks.eachToAnotherShore = farther);
        return v;
    }

    static string Minute(double at) => double.IsNaN(at) ? "-" : $"{at / 60.0:0}";

    static double Bought(PlayedVoyage v, string good) => v.bought.TryGetValue(good, out double at) ? at : double.NaN;

    static void Told(string name, PlayedVoyage v) => TestContext.Out.WriteLine($"EVENING|{name}|{v.seed}|told {Minute(v.toldAt)}|reached {Minute(v.reached)}|rack {Minute(Bought(v, RaftEarned.RackGood))}|shelter {Minute(Bought(v, RaftEarned.ShelterGood))}|sail {Minute(Bought(v, HomeStall.Sail))}|coins {v.book.Asks.hoards.purses.Values.Sum(p => p.coins)}|jobs {v.book.Asks.jobs}|{string.Join("; ", v.trips.Select(t => $"{Minute(t.at)} {t.what}"))}|{string.Join(";", v.faults)}");

    static readonly int[] Worlds = { 1, 2, 3, 4, 5 };

    static void Holds(string name, PlayedVoyage v)
    {
        string who = $"{name}, world {v.seed}: {string.Join("; ", v.trips.Select(t => t.what))}";
        Assert.IsEmpty(v.faults, who);
        string Where(string trip) => trip.Replace("told: ", "").Split(" for ")[0];
        for (int k = 1; k < v.trips.Count; k++) Assert.AreNotEqual(Where(v.trips[k - 1].what), Where(v.trips[k].what), who);
        var first = v.trips.Take(4).Select(t => Where(t.what)).ToList();
        Assert.AreEqual(first.Count, first.Distinct().Count(), who);
    }

    [Test]
    public void APairIsToldOfAShoreAtOnceAndEachTripIsToAnotherShore()
    {
        var v = Played(5, 2, PlayedPace.Ordinary, true);
        Told("a pair", v);
        Holds("a pair", v);
        Assert.Less(v.toldAt, 1800.0);
        Assert.Less(v.reached, 6000.0);
        Assert.Less(Bought(v, RaftEarned.ShelterGood), 5400.0);
    }

    [Test]
    public void APairSentOutToSeeDrawsAShoreAndIsAnsweredAndPaid()
    {
        var v = new PlayedVoyage(5, 2, PlayedPace.Ordinary);
        v.SendsOutToSee();
        v.FirstEvenings(2.0, asks => asks.eachToAnotherShore = true);
        foreach (string line in v.log) TestContext.Out?.WriteLine(line);
        Holds("a pair sent out", v);
        Assert.IsTrue(v.log.Exists(l => l.Contains("hundredths of the shore of")), "a shore drawn and paid for");
        Assert.IsTrue(v.log.Exists(l => l.Contains("answered: ")), "a question answered");
    }

    [Test]
    [Category("Long")]
    public void TheTable([Values] bool farther)
    {
        var all = (from crew in Crews from world in Worlds select (crew, world)).AsParallel().AsOrdered().WithDegreeOfParallelism(4).WithMergeOptions(ParallelMergeOptions.NotBuffered).Select(x => (x.crew.name, v: Played(x.world, x.crew.players, x.crew.pace, farther))).ToList();
        foreach (var crew in all.GroupBy(x => x.name))
        {
            foreach (var (name, v) in crew) Told(name, v);
            var news = crew.Select(x => x.v.news).ToList();
            TestContext.Out.WriteLine($"ROW|{EveningsNew.Row(crew.Key, news, Halves)}|ways crossed again {news.Average(n => n.crossedAgain):0.0}, in another light {news.Average(n => n.inAnotherLight):0.0}, in another wind {news.Average(n => n.inAnotherWind):0.0}");
        }
        foreach (string line in all[0].v.log) TestContext.Out.WriteLine("  " + line);
        foreach (var (at, kind, what) in all[0].v.news.Firsts) TestContext.Out.WriteLine($"  NEW {at / 60.0,4:0} {kind} {what}");
        if (!farther) return;
        foreach (var (name, v) in all) Holds(name, v);
        foreach (var crew in all.GroupBy(x => x.name)) Assert.Greater(crew.Average(x => Enumerable.Range(0, Halves).Sum(h => x.v.news.Count(NewKind.Place, h))), 4.0, crew.Key);
    }
}
