using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// What a player sees of a deck's wet, heat and fire that only small sums hold: the sea soaks what it covers and its spray only damps the boards just over it; a bucket and a dropped lantern reach no further than they land; a torch takes its time to light a plank; the cooking fire spills once, past its roll, on either side; a low roof keeps the rain off; a soaked deck steams and does not smoke; the feet slip on the board they stand on, not the deck overhead; a post stands from its foot to its head; each thing keeps its own fire and its own dials; a broken numbers file is read once it is mended.
public class WaterFireAndFeetTests
{
    const float Size = 0.25f;

    static (Patches set, Patches.Skin deck) Deck(int n)
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, n, n);
        set.Finish();
        return (set, deck);
    }

    [Test]
    public void TheSeaSoaksTheBoardsItCoversAndItsSprayOnlyDampsThoseJustOverIt()
    {
        var set = new Patches();
        var side = set.AddGrid("side", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.up * Size, 1, 10);
        set.Finish();
        var weather = new PatchWeather(set);
        Assert.AreEqual(4, weather.SoakUnder(_ => 1f), "a metre of water covers four boards of a quarter metre");
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(side.At(0, 3)));
        Assert.AreEqual(Wetness.Damp, set.WetnessOf(side.At(0, 4)), "an eighth of a metre over the water");
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(side.At(0, 5)), "over the spray");
        set = new Patches();
        side = set.AddGrid("side", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.up * Size, 1, 10);
        set.Finish();
        new PatchWeather(set).SoakUnder(_ => 1f, 0f);
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(side.At(0, 4)), "a sea with no spray damps nothing over it");
    }

    [Test]
    public void ABucketWetsNoFurtherThanItLands()
    {
        var (set, deck) = Deck(9);
        var weather = new PatchWeather(set);
        weather.Bucket(set.PlaceOf(deck.At(4, 4)));
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(deck.At(4, 4)));
        Assert.AreEqual(Wetness.Soaked, set.WetnessOf(deck.At(6, 4)), "half a metre off");
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(deck.At(6, 5)), "a hand further");
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(deck.At(0, 4)));
    }

    [Test]
    public void ALanternDroppedHeatsTheBoardItBreaksOnAndNotTheNext()
    {
        var (set, deck) = Deck(9);
        var fire = new PatchFire(new PatchWeather(set));
        Assert.AreEqual(1, fire.DropLantern(set.PlaceOf(deck.At(4, 4))));
        Assert.Greater(set.HeatOf(deck.At(4, 4)), 0f);
        Assert.AreEqual(0f, set.HeatOf(deck.At(5, 4)), "a quarter metre off, its oil has not run there");
    }

    [Test]
    public void ATorchHeldToADryPlankTakesAboutTwentySecondsToLightIt()
    {
        var (set, deck) = Deck(1);
        var fire = new PatchFire(new PatchWeather(set));
        while (!set.Burning(0) && set.Seconds < 120.0)
        {
            fire.HoldFlame(0);
            fire.Step(new PatchAir(0f, 0f, Vector3.zero));
        }
        Assert.That(set.Seconds, Is.InRange(15.0, 30.0));
    }

    [Test]
    public void TheCookingFireSpillsOnceAndOnlyRolledPastTwentyFiveDegreesToEitherSide()
    {
        foreach (float side in new[] { -1f, 1f })
        {
            var (set, deck) = Deck(9);
            var fire = new PatchFire(new PatchWeather(set));
            var hearth = fire.LightCookingFire(set.PlaceOf(deck.At(4, 4)));
            Assert.IsFalse(fire.Roll(side * 24f), "safe on its hearth");
            Assert.IsTrue(hearth.Lit);
            Assert.IsTrue(fire.Roll(side * 26f), "spilt");
            Assert.IsFalse(hearth.Lit);
            Assert.AreEqual(26f, hearth.SpiltAtRoll, 1e-4f);
            float heat = set.HeatOf(deck.At(4, 4));
            Assert.Greater(heat, 0f);
            Assert.IsFalse(fire.Roll(side * 40f), "its embers are out of it already");
            Assert.AreEqual(heat, set.HeatOf(deck.At(4, 4)));
        }
    }

    [Test]
    public void ALowRoofKeepsTheRainOffTheBoardsUnderIt()
    {
        var set = new Patches();
        var deck = set.AddGrid("deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 4, 4);
        set.AddGrid("shelf", PatchMaterial.Plank, new Vector3(0f, 0.5f, 0f), Vector3.right * Size, Vector3.forward * Size, 4, 2);
        set.Finish();
        var weather = new PatchWeather(set);
        for (int s = 0; s < 4 * 130; s++) weather.Step(new PatchAir(1f, 0f, Vector3.zero));
        Assert.AreEqual(Wetness.Dry, set.WetnessOf(deck.At(1, 0)), "half a metre under the shelf");
        Assert.AreEqual(Wetness.Damp, set.WetnessOf(deck.At(1, 3)), "beside it, open to the sky");
    }

    [Test]
    public void ASoakedDeckNearAFireSteamsAndDoesNotSmokeButPitchOnItDoes()
    {
        var (set, _) = Deck(2);
        float warm = PatchMaterial.Plank.catchHeat * 0.4f;
        for (int i = 0; i < 3; i++) set.Wet(i, Wetness.Soaked);
        set.Pitch(1);
        for (int i = 0; i < 2; i++) set.Heat(i, warm);
        Assert.IsTrue(set.Steams(0));
        Assert.IsFalse(set.Smokes(0), "soaked wood gives steam");
        Assert.IsFalse(set.CouldCatch(0));
        Assert.IsTrue(set.Smokes(1), "pitch smokes on wet wood");
        Assert.IsTrue(set.CouldCatch(1));
        Assert.IsFalse(set.Steams(2), "cold, it gives nothing");
    }

    [Test]
    public void APatchBurntThroughIsAllBurntAndOneAlightOnlyPartly()
    {
        var (set, _) = Deck(1);
        set.Light(0);
        for (int s = 0; s < 4 * 60; s++) set.Step(0f);
        Assert.AreEqual(0.5f, set.BurntShare(0), 0.01f, "half way through a plank's two minutes");
        for (int s = 0; s < 4 * 61; s++) set.Step(0f);
        Assert.IsTrue(set.BurntThrough(0));
        Assert.AreEqual(1f, set.BurntShare(0));
    }

    [Test]
    public void TheFeetSlipOnTheBoardTheyStandOnNotTheDeckOverhead()
    {
        var set = new Patches();
        var lower = set.AddGrid("lower deck", PatchMaterial.Plank, Vector3.zero, Vector3.right * Size, Vector3.forward * Size, 4, 4);
        var upper = set.AddGrid("main deck", PatchMaterial.Plank, new Vector3(0f, 2f, 0f), Vector3.right * Size, Vector3.forward * Size, 4, 4);
        set.Finish();
        for (int i = upper.first; i < upper.End; i++) set.Wet(i, Wetness.Soaked);
        set.Wet(lower.At(0, 0), Wetness.Soaked);
        var feet = set.PlaceOf(lower.At(2, 2));
        Assert.AreEqual(1f, PatchGrip.GripUnder(set, feet), "dry underfoot, soaked overhead");
        Assert.AreEqual(lower.At(2, 2), PatchGrip.Underfoot(set, feet + new Vector3(0.1f, 0f, 0.05f)), "the nearest board");
        Assert.Less(PatchGrip.GripUnder(set, set.PlaceOf(lower.At(0, 0))), 1f, "on the soaked board");
        Assert.Less(PatchGrip.GripUnder(set, feet + Vector3.up * 2f), 1f, "up on the main deck");
    }

    [Test]
    public void APostStandsFromItsFootToItsHead()
    {
        var set = new Patches();
        var foot = new Vector3(3f, 1f, -2f);
        var post = PatchShapes.Strip(set, "post", PatchMaterial.Plank, foot, foot + Vector3.up * 2f);
        set.Finish();
        Assert.AreEqual(8, post.Count, "two metres of quarter metres");
        Assert.Less((set.PlaceOf(post.first) - (foot + Vector3.up * 0.125f)).magnitude, 1e-4f);
        Assert.Less((set.PlaceOf(post.End - 1) - (foot + Vector3.up * 1.875f)).magnitude, 1e-4f);
    }

    [Test]
    public void EachThingKeepsItsOwnFireAndHowReadilyItCatchesAndOneTheSaveCannotReadSaysSo()
    {
        PatchThings.ForgetAll();
        try
        {
            var (ship, _) = Deck(3);
            var (dock, _) = Deck(3);
            ship.Light(4);
            ship.Dials = PatchDials.Flammable(2f);
            dock.Wet(0, Wetness.Soaked);
            PatchThings.Keep("the ship", Deck(3).set);
            PatchThings.Keep("the ship", ship);
            PatchThings.Keep("the dock", dock);
            Assert.AreEqual(2, PatchThings.All.Count, "laid again, the ship is one ship");
            var saved = PatchThings.Kept();
            PatchThings.Forget("the dock");
            Assert.IsNull(PatchThings.Of("the dock"));
            Assert.AreSame(ship, PatchThings.Of("the ship").set);

            PatchThings.ForgetAll();
            var (shipAgain, _) = Deck(3);
            var (dockAgain, _) = Deck(3);
            var (hut, _) = Deck(2);
            PatchThings.Keep("the ship", shipAgain);
            PatchThings.Keep("the dock", dockAgain);
            PatchThings.Keep("the hut", hut);
            saved.Add(new PatchThings.Saved("the hut", saved[0].state, new List<PaceRecord.Named>()));
            var said = PatchThings.Load(name => saved.Where(s => s.thing == name).Select(s => (PatchThings.Saved?)s).FirstOrDefault());
            Assert.IsTrue(shipAgain.Burning(4), "the ship burns where she burnt");
            Assert.AreEqual(PatchDials.Flammable(2f), shipAgain.Dials, "as readily as before");
            Assert.AreEqual(Wetness.Soaked, dockAgain.WetnessOf(0));
            Assert.AreEqual(0, dockAgain.BurningCount);
            Assert.AreEqual(1, said.Count, "a hut built otherwise since is as new, and that is said");
            StringAssert.StartsWith("the hut: ", said[0]);
        }
        finally
        {
            PatchThings.ForgetAll();
        }
    }

    [Test]
    public void ANumbersFileThatWillNotReadKeepsTheLastGoodOnesAndIsReadOnceMended()
    {
        string path = Path.Combine(Path.GetTempPath(), "boat-patches-" + System.Guid.NewGuid().ToString("N") + ".json");
        try
        {
            string good = PatchRules.Default.With(PatchRule.FirePace, 2f).ToJson();
            var at = new System.DateTime(2026, 12, 23, 0, 0, 0, System.DateTimeKind.Utc);
            File.WriteAllText(path, good);
            File.SetLastWriteTimeUtc(path, at);
            var file = new PatchRulesFile(path);
            Assert.AreEqual(2f, file.Rules[PatchRule.FirePace]);
            File.WriteAllText(path, new string('x', good.Length));
            File.SetLastWriteTimeUtc(path, at.AddSeconds(5));
            Assert.IsFalse(file.Poll());
            Assert.IsNotNull(file.Fault);
            Assert.AreEqual(2f, file.Rules[PatchRule.FirePace], "the last good numbers");
            File.WriteAllText(path, good.Replace("\"firePace\": 2", "\"firePace\": 3"));
            File.SetLastWriteTimeUtc(path, at.AddSeconds(5));
            Assert.IsTrue(file.Poll(), "mended in the same second, to the same length");
            Assert.AreEqual(3f, file.Rules[PatchRule.FirePace]);
            Assert.IsNull(file.Fault);
        }
        finally
        {
            File.Delete(path);
        }
    }
}
