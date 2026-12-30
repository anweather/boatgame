// The list of places no house of the starting village may be moved onto (HomeLived, in the island maker) is the people's own places (HomePosts, in the city's game side), each with the house it goes with, and none is missing.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeLivedTests
{
    static readonly string[] stayPut = { "fire", "sails", "dock", "dockhead", "elders" };

    static bool Listed(HomePost p)
    {
        int with = p.place switch { "shed" => HomeVillageData.Shed, "wright" => HomeVillageData.Boatwright, _ => -1 };
        return HomeLived.Places.Any(l => l.goesWith == with && Mathf.Abs(l.u - p.u) < 0.02f && Mathf.Abs(l.v - p.v) < 0.02f && Mathf.Abs(l.turn - p.turn) < 0.5f);
    }

    [Test]
    public void EveryPlaceOfTheirsRoundTheHousesIsKeptFreeOfHouses() =>
        Assert.IsEmpty(HomePosts.All.Where(p => !p.ring && System.Array.IndexOf(stayPut, p.place) < 0 && !Listed(p)).Select(p => $"{HomeCast.All[p.who].hut} {p.place} {p.u} {p.v}"));

    [Test]
    public void TheKeepersPlaceAtTheStallIsOneOfThem()
    {
        var stall = HomeVillageWorks.StallAt;
        Assert.IsTrue(HomeLived.Places.Any(l => (new Vector2(l.u, l.v) - stall - new Vector2(0.35f, -0.2f)).magnitude < 0.02f));
    }

    [Test]
    public void TheOldCouplesPlacesAreOnTheirBench()
    {
        foreach (var p in HomePosts.All.Where(p => p.place == "elders"))
        {
            Assert.AreEqual(HomeVillageWorks.OldBench.y, p.v, 0.01f);
            Assert.Less(Mathf.Abs(p.u - HomeVillageWorks.OldBench.x), HomeLived.BenchHalf);
        }
    }
}
