// The near village's stall (#1571; NearStall) by the core's own rules for that village: it sells its salt and flax, pays more for home's coconuts than home does, never pays past what its chest can spare, and refuses an offer another hand has changed; no coin is made or lost; and the near isle is a place of its own to the asks.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class NearStallTests
{
    static (Economy e, NearStall stall) World(int seed)
    {
        var e = new Economy(seed);
        e.Add(Settlement.Home(seed, AskPlaces.Home, new[] { "flax", "coconut" }, new[] { "parrotfish" }));
        NearStall.Settle(e, seed);
        return (e, new NearStall(e));
    }

    [Test]
    public void ItSellsItsSaltAndFlaxAndBuysCoconuts()
    {
        for (int seed = 1; seed <= 10; seed++)
        {
            var (e, stall) = World(seed);
            Assert.AreSame(e.At(AskPlaces.Near), NearStall.Settle(e, seed));
            CollectionAssert.AreEqual(Settlement.NearVillageGoods, stall.ForSale().Select(o => o.good));
            var purse = new Hoard(HoardKind.Purse) { coins = 60 };
            var hand = new Hoard(HoardKind.Purse);
            hand.Add("coconut", 10);
            long before = e.Coins(purse, hand);
            var answer = stall.Answer("coconut", 10);
            Assert.IsNotNull(answer);
            Assert.Greater(answer.Value.coins, e.PaysFor(AskPlaces.Home, "coconut", 10), $"seed {seed}");
            Assert.AreEqual(answer.Value.coins, stall.Sell(answer.Value, hand, purse));
            Assert.AreEqual(0, hand.Has("coconut"));
            var salt = stall.ForSale()[0];
            Assert.IsTrue(stall.Buy(salt, purse, hand));
            Assert.AreEqual(1, hand.Has(salt.good));
            Assert.IsFalse(stall.Buy(salt, purse, hand), "the offer another hand has bought since");
            Assert.AreEqual(before, e.Coins(purse, hand));
        }
    }

    [Test]
    public void ItNeverPaysPastWhatItsChestCanSpare()
    {
        var (e, stall) = World(3);
        var purse = new Hoard(HoardKind.Purse);
        for (int k = 0; k < 200; k++)
        {
            if (stall.Answer("timber", 1) is not { } offer) break;
            var hand = new Hoard(HoardKind.Purse);
            hand.Add("timber", 1);
            Assert.Greater(stall.Sell(offer, hand, purse), 0);
            Assert.GreaterOrEqual(e.Spare(e.At(AskPlaces.Near)), 0);
        }
        Assert.IsNull(stall.Answer("timber", 500));
        Assert.IsNull(stall.Answer("salt", 1), "it has salt");
        Assert.IsNull(stall.Answer("coconut", 0));
    }

    sealed class Flat : IMadeGround
    {
        public float Peak => 24f;

        public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
        {
            coral = rock = 0f;
            ashore = 160f - local.magnitude;
            return ashore * 0.1f;
        }

        public MadeLook UnderAt(Vector2 local, out float sand)
        {
            sand = 0f;
            return MadeLook.Low;
        }

        public Vector3 WayAt(Vector2 local) => Vector3.zero;

        public Color Look(MadeLook look) => Color.white;

        public Color Look(MadeLook look, Vector2 local) => Color.white;

        public Color LookAt(Vector2 local) => Color.white;

        public MadeLook GroundAt(Vector2 local) => MadeLook.Low;

        public Color Stone(IslandRocks.Kind kind) => Color.white;

        public IReadOnlyList<WornPath> WornPaths(int seed) => System.Array.Empty<WornPath>();
    }

    [Test]
    public void TheNearIsleIsAPlaceOfItsOwnOnceItIsInTheSea()
    {
        var was = IslandWorld.Current;
        IslandWorld.Use(new IslandWorld());
        try
        {
            Assert.IsFalse(AskPlaces.Of(1, null).Any(p => p.key == AskPlaces.Near), "not without its isle");
            IslandWorld.Current.NearIsleGround = new Flat();
            var near = AskPlaces.Of(1, null).Single(p => p.key == AskPlaces.Near);
            CollectionAssert.AreEqual(new[] { AskPlaces.FlaxGood }, near.goods, "its salt is no thing in a hand");
            CollectionAssert.AreEqual(new[] { AskPlaces.FishGood }, near.fish);
            Assert.IsTrue(near.peopled);
            Assert.Less((near.at - IslandPlan.NearIsleCentre).magnitude, 1f);
        }
        finally { IslandWorld.Use(was); }
    }
}
