// The lightning charm's bolt (X24, docs/design/spells/lightning.md): it takes the tallest thing standing 2 m or more over the sea within 30 m of the aim, the nearer of two as tall, else the water or the ground; in the water it knocks down within 7.5 m (the chemistry core's own conduct flood on its cells) and jolts out to 25 m; thunder at the speed of sound. On the game's strikes.json, without Unity.
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using NUnit.Framework;

public class LightningStrikeTests
{
    static StrikeRules rules;

    static StrikeRules Rules() => rules ??= StrikeRules.FromJson(File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), StrikeRules.FileName)));

    const int Ship = 7, Canoe = 9, Sailor = 3;

    static readonly double[] ShipTrucks = { 20.4 + 2.2, 17.9 + 2.2, 15.4 + 2.2 };
    static readonly double[] ShipMastsZ = { 0, 9, -9 };

    static List<TallThing> ShipAt(double x, double z)
    {
        var tall = new List<TallThing>();
        for (int m = 0; m < 3; m++) tall.Add(new TallThing(BoltOn.Mast, Ship, m, x, ShipTrucks[m], z + ShipMastsZ[m]));
        return tall;
    }

    static LightningBolt Bolt(double aimX, double aimZ, IReadOnlyList<TallThing> tall, bool overLand = false, long tick = 600) =>
        LightningStrike.Resolve(new MeteorCast(aimX, aimZ - 100, aimX, aimZ, tick), Rules(), tall, overLand);

    [Test]
    public void ItsNumbersAreTheDesignsFromTheRules()
    {
        var r = Rules();
        Assert.AreEqual(200, r.LightningReach);
        Assert.AreEqual(18, r.LightningGatherTicks, "3 s at the core's 6 ticks a second");
        Assert.AreEqual(30, r.LightningStrikingDistance);
        Assert.AreEqual(2, r.LightningStandsOver);
        Assert.AreEqual(7.5, r.LightningKnockDown);
        Assert.AreEqual(25, r.LightningJolt);
        Assert.AreEqual(2, r.LightningThrowsDownOver);
        Assert.AreEqual(1, r.LightningSideFlash);
        var far = LightningStrike.Aim(new MeteorCast(0, 0, 0, 500, 0), r);
        Assert.That(far.z, Is.EqualTo(200).Within(1e-9), "past its reach it falls short along the line");
        Assert.IsTrue(far.isShort);
        Assert.AreEqual(618, LightningStrike.StrikeTick(new MeteorCast(0, 0, 0, 10, 600), r));
    }

    [Test]
    public void ItsKnockDownIsTheChemistryCoresOwnConductFloodOnItsCells()
    {
        string sim = File.ReadAllText(Path.Combine(ChemistryTests.RulesFolder(), "sim.json"));
        int limit = int.Parse(Regex.Match(sim, @"""conductLimit""\s*:\s*(\d+)").Groups[1].Value);
        double disc = LightningStrike.ConductDisc(limit, Rules().CellMetres);
        TestContext.Out?.WriteLine($"conductLimit {limit} cells of {Rules().CellMetres} m: a disc of {disc:0.00} m; the bolt knocks down within {Rules().LightningKnockDown} m");
        Assert.That(Rules().LightningKnockDown, Is.EqualTo(disc).Within(0.25));
    }

    [Test]
    public void ABoltAimedBesideTheShipTakesHerMainMastsTruck()
    {
        var tall = ShipAt(0, 0);
        foreach (var (x, z) in new[] { (12.0, 9.0), (-20.0, -9.0), (0.0, 25.0), (5.0, 0.0) })
        {
            var b = Bolt(x, z, tall);
            TestContext.Out?.WriteLine($"aimed at ({x}, {z}): {b.On} {b.Part}, {b.Top:0.0} m over the sea at ({b.X}, {b.Z})");
            Assert.AreEqual(BoltOn.Mast, b.On);
            Assert.AreEqual(Ship, b.Id);
            Assert.AreEqual(0, b.Part, "her main mast, the tallest, though another stands nearer the aim");
        }
        var beyond = Bolt(31.5, 0, tall);
        Assert.AreEqual(BoltOn.Water, beyond.On, "her main mast 31.5 m off: the water at the aim");
        Assert.AreEqual(31.5, beyond.X);
        var fore = Bolt(0, 38, tall);
        Assert.AreEqual(1, fore.Part, "only her fore mast within 30 m");
    }

    [Test]
    public void ABoltBesideACanoeWithASailorStandingTakesTheSailor()
    {
        var tall = new List<TallThing> { new(BoltOn.Body, Sailor, 0, 50, 2.1, 50) };
        var b = Bolt(60, 55, tall);
        Assert.AreEqual(BoltOn.Body, b.On);
        Assert.AreEqual(Sailor, b.Id);
        var kneeling = Bolt(60, 55, new List<TallThing> { new(BoltOn.Body, Sailor, 0, 50, 1.2, 50) });
        Assert.AreEqual(BoltOn.Water, kneeling.On, "kneeling, under 2 m over the sea: the water");
        var withShip = new List<TallThing>(tall);
        withShip.AddRange(ShipAt(70, 50));
        Assert.AreEqual(BoltOn.Mast, Bolt(60, 55, withShip).On, "the ship's mast near: the taller");
    }

    [Test]
    public void TwoAsTallTheNearerTheAimThenTheLowerIdTakesIt()
    {
        var tall = new List<TallThing> { new(BoltOn.Mast, 5, 0, 10, 6.004, 0), new(BoltOn.Mast, 4, 0, -12, 6.001, 0) };
        Assert.AreEqual(5, Bolt(0, 0, tall).Id, "as tall to the centimetre: the nearer");
        var even = new List<TallThing> { new(BoltOn.Mast, 5, 0, 10, 6, 0), new(BoltOn.Mast, 4, 0, -10, 6, 0) };
        Assert.AreEqual(4, Bolt(0, 0, even).Id, "as tall and as near: the lower id");
        Assert.AreEqual(4, Bolt(0, 0, new List<TallThing> { even[1], even[0] }).Id, "whatever the order");
    }

    [Test]
    public void OnOpenWaterItKnocksDownWithin7AndAHalfMetresAndJoltsTo25()
    {
        var b = Bolt(100, 100, new List<TallThing>());
        Assert.AreEqual(BoltOn.Water, b.On);
        Assert.AreEqual(100, b.X);
        Assert.AreEqual(100, b.Z);
        var harms = new Dictionary<double, WaterHarm> { [0] = WaterHarm.KnockedDown, [5] = WaterHarm.KnockedDown, [7.5] = WaterHarm.KnockedDown, [7.6] = WaterHarm.Jolted, [15] = WaterHarm.Jolted, [25] = WaterHarm.Jolted, [25.1] = WaterHarm.None, [30] = WaterHarm.None };
        foreach (var (d, harm) in harms)
        {
            TestContext.Out?.WriteLine($"a swimmer {d} m off: {LightningStrike.InWater(d, Rules())}");
            Assert.AreEqual(harm, LightningStrike.InWater(d, Rules()), $"{d} m");
        }
        Assert.AreEqual(BoltOn.Ground, Bolt(100, 100, new List<TallThing>(), overLand: true).On, "over land, nothing tall: the ground");
    }

    [Test]
    public void OnAMastItThrowsDownThoseAloftAndKnocksDownThoseAtItsFoot()
    {
        Assert.IsTrue(LightningStrike.ThrowsDown(2.5, Rules()));
        Assert.IsFalse(LightningStrike.ThrowsDown(1.8, Rules()));
        Assert.IsTrue(LightningStrike.SideFlash(0.9, Rules()));
        Assert.IsFalse(LightningStrike.SideFlash(1.4, Rules()));
    }

    [Test]
    public void ThunderComesAtTheSpeedOfSound()
    {
        Assert.That(LightningStrike.ThunderSeconds(100), Is.EqualTo(0.29).Within(0.01));
        Assert.That(LightningStrike.ThunderSeconds(300), Is.EqualTo(0.87).Within(0.01));
        Assert.That(LightningStrike.ThunderSeconds(1000), Is.EqualTo(2.9).Within(0.05), "three seconds a kilometre");
        Assert.IsTrue(LightningStrike.Cracks(2400));
        Assert.IsFalse(LightningStrike.Cracks(2600));
    }

    [Test]
    public void WhatItStruckGoesAsOneNumberAndComesBackTheSame()
    {
        foreach (var on in new[] { BoltOn.Water, BoltOn.Mast, BoltOn.Body, BoltOn.Ground })
            for (int part = 0; part < 4; part++)
            {
                var b = new LightningBolt { On = on, Part = part };
                Assert.AreEqual((on, part), LightningBolt.OfCode(b.Code));
            }
        var same = Bolt(3, 4, ShipAt(0, 0));
        var again = Bolt(3, 4, ShipAt(0, 0));
        Assert.AreEqual((same.On, same.Id, same.Part, same.X, same.Top, same.Z, same.StrikesAt), (again.On, again.Id, again.Part, again.X, again.Top, again.Z, again.StrikesAt), "no roll: the same cast and the same things, the same bolt");
    }
}
