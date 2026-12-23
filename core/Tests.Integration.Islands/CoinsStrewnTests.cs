// Half a purse on a real beach (#1561): the coins that fall out where a player washes up lie in three piles at the places the strewn things' own rule gives (land), on the home island and the forest island of seeds 1 to 5, and the same loss at the same place gives the same piles on two runs, read back from the save too.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CoinsStrewnTests
{
    static CrewAsks Lost(int seed, IslandPlan plan, Vector2 cameTo)
    {
        var asks = new CrewAsks(seed, new HomeSea(HomePlaces.Of(seed, null)));
        asks.Home.chest.MoveCoins(asks.Purse("ann"), 57, "handed out");
        var places = Strewn.Places(plan, cameTo, seed, CrewHoards.MostPiles);
        asks.hoards.WashedUp("ann", places.ConvertAll(p => p.at));
        return asks;
    }

    [Test]
    public void TheSameLossAtTheSamePlaceGivesTheSamePiles([NUnit.Framework.Range(1, 5)] int seed)
    {
        foreach (var plan in new[] { IslandPlan.Home(seed), IslandPlan.Forest(seed) })
        {
            var cameTo = plan.centre + Vector2.down * plan.radius;
            var one = Lost(seed, plan, cameTo);
            var two = Lost(seed, plan, cameTo);
            string text = AsksSaved.Write(one);
            Assert.AreEqual(text, AsksSaved.Write(two));
            Assert.AreEqual(AsksSaved.Read.Read, AsksSaved.Parse(text, seed, one.sea, out var back));
            CollectionAssert.AreEqual(one.hoards.piles.Select(p => (p.number, p.hoard.coins, p.at)), back.hoards.piles.Select(p => (p.number, p.hoard.coins, p.at)));
            Assert.AreEqual((28, 29, 3), (one.Purse("ann").coins, one.hoards.piles.Sum(p => p.hoard.coins), one.hoards.piles.Count));
            Assert.AreEqual(3, one.hoards.piles.Select(p => p.at).Distinct().Count());
            foreach (var pile in back.hoards.piles.ToList()) back.hoards.PickUp(pile, "ann");
            Assert.AreEqual(57, back.Purse("ann").coins);
        }
    }
}
