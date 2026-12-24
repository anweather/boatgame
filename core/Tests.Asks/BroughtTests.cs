using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What a crew brings to the three far towns, played by rules alone (BroughtRound, BroughtPlaces, BroughtThings, CrewHoards.GivenBack): what lies still in a place is taken once and answered with a gift a moment later, a friend's machine that is told the book sees the same town, and the strongbox the sea gives back holds every coin.
public class BroughtTests
{
    static ThingLying Lies(int id, Brought thing, bool still = true, bool burns = false) => new() { id = id, thing = thing, gotAt = 0.0, still = still, burns = burns, by = "ann" };

    [Test]
    public void TwoFishLaidDownAreTakenAndAKiteLiesReadyAMomentLater()
    {
        var book = new CityBook();
        var round = new BroughtRound();
        book.There(FarTown.Peak, 0.0);
        Assert.IsEmpty(round.Takes(book, FarTown.Peak, new[] { Lies(7, Brought.Fish, false) }, 10.0), "one still swinging is in nobody's rack yet");
        Assert.AreEqual(new[] { 7 }, round.Takes(book, FarTown.Peak, new[] { Lies(7, Brought.Fish) }, 11.0));
        Assert.AreEqual(TownGift.None, round.Gives(book, FarTown.Peak, 30.0));
        round.Takes(book, FarTown.Peak, new[] { Lies(8, Brought.Fish), Lies(9, Brought.Timber) }, 40.0);
        Assert.AreEqual(TownGift.None, round.Gives(book, FarTown.Peak, 40.0));
        Assert.AreEqual(TownGift.Kite, round.Gives(book, FarTown.Peak, 40.0 + BroughtRound.AnswersAfter));
        Assert.AreEqual(TownGift.None, round.Gives(book, FarTown.Peak, 90.0));
        Assert.IsTrue(CityMarks.Of(book, FarTown.Peak, 0.1).bench, "timber is taken though nobody showed a place for it");
    }

    [Test]
    public void ALampThatWentOutIsNotTakenAndNothingIsHandedForAFlame()
    {
        var book = new CityBook();
        var round = new BroughtRound();
        Assert.IsEmpty(round.Takes(book, FarTown.Deep, new[] { Lies(1, Brought.Flame) }, 5.0));
        Assert.AreEqual(new[] { 1 }, round.Takes(book, FarTown.Deep, new[] { Lies(1, Brought.Flame, burns: true) }, 6.0));
        for (double t = 6.0; t < 20.0; t += 1.0) Assert.AreEqual(TownGift.None, round.Gives(book, FarTown.Deep, t), "what they give is an answer to a hand on the rim");
        Assert.AreEqual(1, CityMarks.Of(book, FarTown.Deep, 0.1).flames);
    }

    [Test]
    public void AFriendsMachineToldTheBookSeesTheSameTowns()
    {
        CityBook host = new(), friend = new();
        var round = new BroughtRound();
        var random = new System.Random(417);
        for (int step = 0; step < 400; step++)
        {
            double now = step * 700.0;
            var town = (FarTown)random.Next(3);
            host.There(town, GameDay.Of(now));
            round.Takes(host, town, new[] { new ThingLying { id = step, thing = (Brought)random.Next(7), gotAt = now, still = true, burns = true, by = "ben" } }, now);
            round.Gives(host, town, now);
            if (step % 5 != 0) continue;
            Assert.AreEqual(CityBookText.ReadAs.Read, CityBookText.Into(friend, CityBookText.Of(host)));
            foreach (FarTown t in System.Enum.GetValues(typeof(FarTown)))
            {
                CityMarks a = CityMarks.Of(host, t, GameDay.Of(now) + 3.0), b = CityMarks.Of(friend, t, GameDay.Of(now) + 3.0);
                Assert.That((b.fish, b.palms, b.stagePlanks, b.flames, b.boat, b.oilFire), Is.EqualTo((a.fish, a.palms, a.stagePlanks, a.flames, a.boat, a.oilFire)));
                Assert.AreEqual(a.palmHigh, b.palmHigh, 0.001f);
            }
        }
        Assert.Less(CityBookText.Of(host).Length, 900, "the whole book is short enough to send at every change");
    }

    [Test]
    public void EachThingHasOnePlaceAndEachGiftLiesOutOfIt()
    {
        foreach (var w in CityWants.All) Assert.AreEqual(1, BroughtPlaces.All.Count(p => p.town == w.town && p.thing == w.thing), $"{w.town} {w.thing}");
        Assert.AreEqual(CityWants.All.Length, BroughtPlaces.All.Length);
        var cake = BroughtPlaces.GivesAt(FarTown.Peak, TownGift.SaltCake).at;
        Assert.IsNull(BroughtPlaces.For(FarTown.Peak, Brought.Salt, new Vector3(100f, 4f, 92f)));
        Assert.IsNotNull(BroughtPlaces.For(FarTown.Peak, Brought.Salt, BroughtPlaces.Of(FarTown.Peak, Brought.Salt).at + Vector3.up * 0.3f));
        Assert.IsFalse(BroughtPlaces.Of(FarTown.Peak, Brought.Salt).Holds(cake + Vector3.left * 3f));
    }

    static int Triangles(System.Action<KitRecipe> make)
    {
        var r = TradeThings.New("tried");
        make(r);
        var mesh = KitMesh.Made();
        mesh.Add(r, Vector3.zero, Quaternion.identity);
        foreach (var s in mesh.skins)
            foreach (var v in s.vertices) Assert.IsFalse(float.IsNaN(v.x + v.y + v.z), s.look);
        return mesh.skins.Sum(s => s.triangles.Count) / 3;
    }

    [Test]
    public void WhatStandsThereIsFewTrianglesAndGrows()
    {
        var counted = new List<(string what, int many)>
        {
            ("a full rack", Triangles(r => { BroughtThings.Rack(r); BroughtGoods.Fish(r, 8); })),
            ("the oil fire", Triangles(BroughtThings.OilFire)),
            ("the cloth", Triangles(r => BroughtThings.HungCloth(r, 15f, 2.4f, CityLooks.Indigo, CityLooks.Indigo))),
            ("the gate's lamp", Triangles(BroughtThings.GatePost)),
            ("the whole stage", Triangles(r => BroughtThings.Stage(r, 28))),
            ("the boat", Triangles(BroughtThings.Skiff)),
            ("three palms and flax", Triangles(r => BroughtThings.Box(r, 3, 3.4f, 2, 0.85f))),
            ("the glass", Triangles(r => BroughtThings.Glass(r, true))),
            ("the kite", Triangles(r => BroughtThings.Kite(r, 1.3f))),
        };
        foreach (var (what, many) in counted)
        {
            TestContext.Out?.WriteLine($"{what}: {many}");
            Assert.That(many, Is.InRange(10, 7000), what);
        }
        Assert.Greater(Triangles(r => BroughtThings.Box(r, 1, 2f, 0, 0f)), Triangles(r => BroughtThings.Box(r, 1, 0.3f, 0, 0f)));
        Assert.AreEqual(Triangles(r => BroughtGoods.Fish(r, 8)), Triangles(r => BroughtGoods.Fish(r, 12)), "no fish hangs where no hook is");
    }

    [Test]
    public void TheStrongboxComesBackWithEveryCoin()
    {
        var economy = new Economy(1);
        var hoards = new CrewHoards(economy);
        hoards.strongbox.coins = 340;
        var wreck = hoards.ShipLost(new Vector3(5000f, -20f, 0f));
        Assert.IsTrue(wreck.Sunk);
        Assert.AreEqual(0, hoards.PickUp(wreck, "ann"));
        var back = hoards.GivenBack(wreck, Vector3.up);
        Assert.IsFalse(back.Sunk);
        Assert.AreEqual(340, back.hoard.coins);
        Assert.IsNull(hoards.GivenBack(wreck, Vector3.up), "once");
        Assert.AreEqual(340, hoards.PickUp(back, "ann"));
        Assert.AreEqual(340, hoards.Purse("ann").coins);
        Assert.AreEqual(0, hoards.piles.Count);
        Assert.AreEqual(0, economy.lying.Count);
    }
}
