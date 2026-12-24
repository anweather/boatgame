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
    public void TheSeaAsItIsInPlay()
    {
        before = IslandWorld.Current;
        var sea = new IslandWorld();
        IslandWorld.Use(sea);
        NearIsleHanded.HandInLaid(sea);
        MadeIslands.Use();
        HomesLand.On = true;
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        HomesLand.On = false;
        IslandWorld.Use(before);
    }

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

    static readonly int[] Worlds = (System.Environment.GetEnvironmentVariable("EVENINGS") ?? "1").Split(',').Select(int.Parse).ToArray();

    [Test]
    public void TheTable([Values] bool farther)
    {
        var all = (from crew in Crews from world in Worlds select (crew, world)).AsParallel().AsOrdered().WithDegreeOfParallelism(4).WithMergeOptions(ParallelMergeOptions.NotBuffered).Select(x => (x.crew.name, v: Played(x.world, x.crew.players, x.crew.pace, farther))).ToList();
        foreach (var crew in all.GroupBy(x => x.name))
        {
            foreach (var (name, v) in crew) Told(name, v);
            TestContext.Out.WriteLine("ROW|" + EveningsNew.Row(crew.Key, crew.Select(x => x.v.news).ToList(), Halves));
        }
        foreach (string line in all[0].v.log) TestContext.Out.WriteLine("  " + line);
        foreach (var (at, kind, what) in all[0].v.news.Firsts) TestContext.Out.WriteLine($"  NEW {at / 60.0,4:0} {kind} {what}");
    }
}
