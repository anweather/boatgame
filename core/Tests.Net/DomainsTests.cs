using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The sea's domains and their wave masters (B228, D19 amended): who shares a domain, who masters it, and which machine runs each boat.
public class DomainsTests
{
    static List<(ulong, Vector2)> Players(params (ulong id, float x)[] at)
    {
        var list = new List<(ulong, Vector2)>();
        foreach (var p in at) list.Add((p.id, new Vector2(p.x, 0f)));
        return list;
    }

    [Test]
    public void PlayersNearEachOtherShareTheHostsDomainAndAFarOneMastersTheirOwn()
    {
        var m = Domains.Masters(Players((0, 0f), (1, 1500f), (2, 9000f)), 0);
        Assert.AreEqual(0UL, m[0]);
        Assert.AreEqual(0UL, m[1]);
        Assert.AreEqual(2UL, m[2]);
    }

    [Test]
    public void WithoutTheHostTheLowestPlayerNumberMastersAndAChainSharesOneDomain()
    {
        var m = Domains.Masters(Players((0, 0f), (3, 10000f), (1, 11800f), (2, 13600f)), 0);
        Assert.AreEqual(1UL, m[3]);
        Assert.AreEqual(1UL, m[1]);
        Assert.AreEqual(1UL, m[2]);
        Assert.AreEqual(0UL, m[0]);
    }

    [Test]
    public void ADomainPartsOnlyPastTheFartherDistanceSoPlayersNearTheLineDoNotFlicker()
    {
        var shared = Domains.Masters(Players((0, 0f), (1, 1900f)), 0);
        var stillShared = Domains.Masters(Players((0, 0f), (1, 2300f)), 0, shared);
        Assert.AreEqual(0UL, stillShared[1]);
        var parted = Domains.Masters(Players((0, 0f), (1, 2600f)), 0, stillShared);
        Assert.AreEqual(1UL, parted[1]);
        var notYetJoined = Domains.Masters(Players((0, 0f), (1, 2300f)), 0, parted);
        Assert.AreEqual(1UL, notYetJoined[1]);
    }

    [Test]
    public void TheSameMastersOnEveryMachineWhateverTheOrderThePlayersAreListedIn()
    {
        var a = Domains.Masters(Players((2, 9000f), (0, 0f), (1, 8000f)), 0);
        var b = Domains.Masters(Players((1, 8000f), (2, 9000f), (0, 0f)), 0);
        CollectionAssert.AreEquivalent(a, b);
        Assert.AreEqual(1UL, a[2]);
    }

    [Test]
    public void ABoatIsRunByHerCrewsMasterOrTheNearestPlayersAndSleepsFarFromEveryone()
    {
        var players = Players((0, 0f), (1, 6000f));
        var m = Domains.Masters(players, 0);
        Assert.AreEqual(1UL, Domains.BoatMaster(new ulong[] { 1 }, new Vector2(6000f, 0f), players, m, 0));
        Assert.AreEqual(0UL, Domains.BoatMaster(new ulong[0], new Vector2(500f, 0f), players, m, 0));
        Assert.AreEqual(1UL, Domains.BoatMaster(new ulong[0], new Vector2(5000f, 0f), players, m, 0));
        Assert.IsNull(Domains.BoatMaster(new ulong[0], new Vector2(3000f, 0f), players, m, 0), "a crewless boat 3 km from both sleeps");
        Assert.AreEqual(1UL, Domains.BoatMaster(new ulong[0], new Vector2(3700f, 0f), players, m, 0, 1), "she stays with the domain she was in until past the farther distance");
    }
}
