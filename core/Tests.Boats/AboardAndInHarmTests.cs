using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Aboard and in harm's way, in small sums: a jump goes over the ship's side only past her side and ends, and one down her hatch does not; a battened hatch bears a foot; the sail place says what it asks for, asks again after it is forgotten, and stops at furled and full; each sail's burn goes with it when another machine takes the boat; a heeling boat spills her cooking fire and the sea wets her side; a sail's and a hull's burns are counted, and the first smoke is the first; a sheet is renewed only near the village and comes back whole, and the crews' worn sheets are kept in one order; and oars row as swiftly in a gale as anyone can.
public class AboardAndInHarmTests
{
    const float Step = 0.02f;

    [Test]
    public void AJumpGoesOverHerSideOnlyPastHerSideOrHerEnds()
    {
        var d = BoatDesign.Ship;
        float half = HullPlan.HalfWidthAt(d, 0f, ShipPlan.MainDeck), y = ShipPlan.MainDeck;
        Assert.IsFalse(ShipWalk.OverHerSide(d, new Vector3(0f, y, 0f)));
        foreach (float side in new[] { -1f, 1f })
        {
            Assert.IsFalse(ShipWalk.OverHerSide(d, new Vector3(side * (half - 0.5f), y, 0f)), "by the rail, still aboard");
            Assert.IsTrue(ShipWalk.OverHerSide(d, new Vector3(side * (half - 0.1f), y, 0f)), "over the rail");
        }
        Assert.IsTrue(ShipWalk.OverHerSide(d, new Vector3(0f, y, ShipPlan.Stern - 0.5f)));
        Assert.IsTrue(ShipWalk.OverHerSide(d, new Vector3(0f, y, ShipPlan.Bow + 0.5f)));
        Assert.IsFalse(ShipWalk.OverHerSide(d, new Vector3(0f, y, ShipPlan.Stern + 1f)));
        Assert.IsTrue(ShipWalk.Walks(d));
        Assert.IsFalse(ShipWalk.Walks(BoatDesign.Raft));
        Assert.IsFalse(ShipWalk.Walks(null));
    }

    [Test]
    public void ABattenedHatchBearsAFootAndAnOpenOneDoesNot()
    {
        float z = (ShipPlan.HatchAft + ShipPlan.HatchFore) * 0.5f;
        Assert.IsTrue(ShipWalk.InHatch(0f, z));
        Assert.IsTrue(ShipWalk.InHatch(-ShipPlan.HatchHalf + 0.1f, z));
        foreach (var (x, at) in new[] { (ShipPlan.HatchHalf + 0.1f, z), (-ShipPlan.HatchHalf - 0.1f, z), (0f, ShipPlan.HatchAft - 0.1f), (0f, ShipPlan.HatchFore + 0.1f) })
            Assert.IsFalse(ShipWalk.InHatch(x, at), $"{x}, {at}: beside it");
        var over = new Vector3(0f, ShipPlan.MainDeck, z);
        Assert.AreEqual(ShipPlan.MainDeck, ShipWalk.FloorUnder(over, -9f, true), 1e-4f, "on the cover");
        Assert.Less(ShipWalk.FloorUnder(over, -9f), ShipPlan.MainDeck - 0.01f, "no floor at the deck's height over the open hatch");
        Assert.IsFalse(ShipWalk.UnderCover(over), "standing on it");
        Assert.IsTrue(ShipWalk.UnderCover(over + Vector3.down * 1f), "on the stair under it");
        Assert.IsFalse(ShipWalk.UnderCover(new Vector3(0f, ShipPlan.MainDeck - 1f, ShipPlan.HatchFore + 2f)), "below, clear of it");
    }

    [Test]
    public void TheHighestDeckAtAPlaceIsFoundAndNoneOffHer()
    {
        Assert.AreEqual(ShipPlan.WheelDeck, ShipWalk.TopAt(ShipPlan.Helm.x, ShipPlan.Helm.z, -9f), 1e-4f, "the wheel's deck, over the room under it");
        Assert.AreEqual(ShipPlan.MainDeck, ShipWalk.TopAt(0.6f, ShipPlan.MainMast.z, -9f), 1e-4f, "the main deck by the main mast, not the nest over it");
        Assert.AreEqual(-9f, ShipWalk.TopAt(40f, 0f, -9f));
    }

    static Sail[] Sails(int n, float set) => Enumerable.Range(0, n).Select(_ => new Sail(BoatDesign.Ship) { set = set }).ToArray();

    [Test]
    public void TheSailPlaceGoesAStepAtATimeFromFurledToFullAndNoFurther()
    {
        var o = new WheelOrders();
        var sails = Sails(3, 0f);
        Assert.IsTrue(o.Give(SailOrder.Furled, 1, sails));
        Assert.AreEqual((SailOrder.Half, 0.5f, 1), (o.Order, o.Wanted, o.Changes));
        Assert.IsTrue(o.CastOffAsked, "sail wanted casts her off");
        Assert.IsTrue(o.Give(o.Order, 1, sails));
        Assert.AreEqual((SailOrder.Full, 1f, 2), (o.Order, o.Wanted, o.Changes));
        Assert.IsFalse(o.Give(o.Order, 1, sails), "full is full");
        Assert.AreEqual(2, o.Changes);
        o.Give(SailOrder.Half, -1, sails);
        Assert.AreEqual((SailOrder.Furled, 0f), (o.Order, o.Wanted));
        o.Set(7f);
        Assert.AreEqual(1f, o.Wanted);
        o.Forget();
        Assert.IsFalse(o.Given || o.CastOffAsked);
        o.Work(sails, null, 1f);
        Assert.AreEqual(0f, sails[0].set, "with no order the crew leave her sails alone");
        Assert.AreEqual(("Full sail", "Half sail", "Furl the sails"), (WheelOrders.Said(SailOrder.Full), WheelOrders.Said(SailOrder.Half), WheelOrders.Said(SailOrder.Furled)));
        Assert.AreEqual(0f, WheelOrders.OffTheBow(new Vector3(0f, 0f, -5f)), 1e-3f, "a wind from dead ahead");
        Assert.AreEqual(180f, WheelOrders.OffTheBow(new Vector3(0f, 0f, 5f)), 1e-3f);
    }

    [Test]
    public void TheCrewTrimTheSheetToTheWindAsWellAsHaulTheSail()
    {
        var o = new WheelOrders();
        var sails = Sails(2, 1f);
        foreach (var s in sails)
        {
            s.sheet = 40f;
            s.Apply(new PlainBody { mass = 1000f }, new Vector3(0f, 0f, 8f), Step);
        }
        o.Set(SailOrder.Full);
        o.Work(sails, new[] { true }, 0.5f);
        Assert.AreEqual(40f, sails[0].sheet, "a player has that one");
        Assert.AreEqual(60f, sails[1].sheet, 0.01f, "let out toward square before the wind");
    }

    [Test]
    public void EachSailsBurnAndTheBoatsLeaksGoWithHerToAnotherMachine()
    {
        BoatStep Ship()
        {
            var d = new BoatDesign { masts = 4, mastSpread = 3f, sailArea = 40f, mass = 9000f, length = 14f, beam = 4f, depth = 1.5f };
            return new BoatStep(d, d.sailArea, BoatFireTests.WaterOf(d), new List<ICrew>(), new PlainBody { mass = d.mass }, _ => 0f, _ => -100f, _ => Vector3.zero);
        }
        var had = Ship();
        for (int m = 0; m < 4; m++) had.Sails[m].Burn(0.1f * (m + 1));
        had.Sails[2].SheetParted = true;
        had.Bilge.holed = 3f;
        had.Bilge.fought = 1f;
        had.Bilge.burnt = 0.5f;
        var given = Ship();
        BoatKeepings.Of(had, 0f, false, Vector3.zero, Vector3.zero).Into(given);
        for (int m = 0; m < 4; m++)
        {
            Assert.AreEqual(0.1f * (m + 1), given.Sails[m].Burnt, 1e-6f, $"mast {m}");
            Assert.AreEqual(m == 2, given.Sails[m].SheetParted, $"mast {m}");
        }
        Assert.AreEqual((3f, 1f, 0.5f), (given.Bilge.holed, given.Bilge.fought, given.Bilge.burnt));
        var kept = new BoatKeepings { holed = 1f };
        Assert.IsFalse(kept.SameButMotion(new BoatKeepings { holed = 2f }), "a new hole is told at once");
    }

    [Test]
    public void AHeelingBoatSpillsHerCookingFireAndTheSeaWetsHerSide()
    {
        var set = BoatPatches.Raft();
        var d = BoatDesign.Raft;
        var step = new BoatStep(d, d.sailArea, BoatFireTests.WaterOf(d), new List<ICrew>(), new PlainBody { mass = d.mass }, _ => 0f, _ => -100f, _ => Vector3.zero);
        var fire = new BoatFire(d, set, step.Bilge, step.Sails);
        var hearth = fire.fire.LightCookingFire(set.PlaceOf(0));
        fire.Step(new PatchAir(0f, 0f, Vector3.zero), 10f, _ => -50f);
        Assert.IsFalse(hearth.Spilt);
        Assert.AreEqual(0, set.CountOf(i => set.WetnessOf(i) != Wetness.Dry), "high and dry");
        Assert.Less(fire.FirstSmoke, 0.0);
        fire.Step(new PatchAir(0f, 0f, Vector3.zero), 30f, _ => -50f);
        Assert.IsTrue(hearth.Spilt);
        fire.Step(new PatchAir(0f, 0f, Vector3.zero), 0f, _ => 5f);
        Assert.AreEqual(set.Count, set.CountOf(i => set.WetnessOf(i) == Wetness.Soaked), "a sea over all of her");
    }

    [Test]
    public void ABurntSailAndHullAreCountedAndTheFirstSmokeIsTheFirst()
    {
        var set = BoatPatches.Raft();
        var sail = set.Skins.First(s => BoatPatches.RoleOf(s).part == BoatPatches.Part.Sail);
        var mine = new Sail(BoatDesign.Raft);
        var harm = new FireHarm(set, new[] { mine });
        Assert.AreEqual(0f, harm.SailBurnt(0));
        set.Light(sail.first);
        set.Step(0f);
        harm.Watch();
        double first = harm.FirstSmoke;
        Assert.AreEqual(set.Seconds, first, 1e-4);
        for (int s = 0; s < 40; s++) set.Step(0f);
        harm.Watch();
        Assert.AreEqual(first, harm.FirstSmoke, "it stays the first");
        for (int i = sail.first; i < sail.first + sail.Count / 2; i++) set.Break(i);
        Assert.AreEqual(sail.Count / 2 / (float)sail.Count, harm.SailBurnt(0), 1e-5f);
        Assert.AreEqual((0f, 0f, -1.0), (harm.SailBurnt(1), harm.SailBurnt(-1), harm.MastFellAt(9)), "no such mast");
        Assert.IsFalse(harm.MastDown(9) || harm.MastDown(-1) || harm.MastDown(0));
        harm.Rig();
        Assert.AreEqual(harm.SailBurnt(0), harm.SailLost(0), 1e-5f, "what is burnt no longer pulls");
        Assert.AreEqual(0f, harm.SailLost(5));
    }

    [Test]
    public void ASheetIsRenewedOnlyTiedUpNearTheVillagesHearthAndComesBackWhole()
    {
        var hearth = new Vector3(100f, 4f, 200f);
        Assert.IsTrue(ChafedLines.RenewsAt(hearth + new Vector3(80f, 30f, 0f), hearth, true), "however high the hearth stands");
        Assert.IsFalse(ChafedLines.RenewsAt(hearth + new Vector3(100f, 0f, 0f), hearth, true));
        Assert.IsFalse(ChafedLines.RenewsAt(hearth, hearth, false), "not tied up");
        var lines = new ChafedLines();
        lines.Load(new List<ChafeSaved>
        {
            new() { boat = "raft", mast = 0, chafe = 1f, parted = true, knots = 2 },
            new() { boat = "canoe", mast = 0, chafe = 0.5f },
            new() { boat = "ship", mast = 2, chafe = 0.2f },
            new() { boat = "ship", mast = 0, chafe = 9f },
        });
        Assert.AreEqual(new[] { "canoe 0", "raft 0", "ship 0", "ship 2" }, lines.Saved().Select(s => $"{s.boat} {s.mast}").ToArray(), "the same order in every save");
        Assert.AreEqual(1f, lines.SavedOf("ship", 0).chafe, "worn through is worn through");
        Assert.AreEqual(0.5f, lines.Find("raft", 0).Shortened, "two knots, half a metre");
        Assert.AreEqual(1, lines.Renew(null, "raft", 0.0));
        Assert.IsFalse(lines.Parted("raft", 0));
        Assert.AreEqual(0, lines.Renew(null, "raft", 0.0), "nothing left to renew");
        Assert.IsTrue(lines.Worn("canoe"), "the other boats' are as they were");
        Assert.AreEqual(4, new[] { ChafedLines.PlaceOf("ship", 0), ChafedLines.PlaceOf("ship", 1), ChafedLines.PlaceOf("ship", 2), ChafedLines.PlaceOf("raft", 0) }.Distinct().Count(), "each sheet parts by its own luck");
    }

    [Test]
    public void OarsHurryInAWorkingWindAndAreAHandsOwnInAStorm()
    {
        var speeds = SeaWeather.Speeds;
        Assert.AreEqual(1f, Oars.SwiftIn(0f));
        Assert.AreEqual(1f, Oars.SwiftIn(speeds[3]), 1e-5f, "up to a strong wind");
        Assert.AreEqual(0f, Oars.SwiftIn(speeds[4]), 1e-5f, "none of it in a gale");
        var d = BoatDesign.Ship;
        var oars = new Oars(d);
        oars.Swift(speeds[4]);
        Assert.AreEqual((d.pushPerRower, d.placePower, d.strokeSpeed), (oars.push, oars.placePower, oars.strokeSpeed));
        oars.Swift(0f);
        Assert.Greater(oars.placePower, d.placePower * 5f);
        oars.port = -0.5f;
        oars.starboard = 1f;
        Assert.AreEqual(1f / 3f, oars.Strength(-0.5f), 1e-5f, "backing one side takes its share of the strength");
        Assert.AreEqual(2f / 3f, oars.Strength(1f), 1e-5f);
        Assert.Less(oars.PullAt(-1f, 0f).x, -1f, "the port oars pull to port");
        Assert.Greater(oars.PullAt(1f, 0f).x, 1f);
    }

    [Test]
    public void ATillerGoesHardOverInUnderASecondAndNoQuickerForTwoHands()
    {
        var one = new Rudder(BoatDesign.Raft);
        var two = new Rudder(BoatDesign.Raft);
        float t = 0f;
        for (; one.set < Rudder.Most && t < 5f; t += Step)
        {
            one.Turn(1f, Step);
            two.Turn(2f, Step);
            Assert.AreEqual(one.set, two.set);
        }
        Assert.AreEqual(0.88f, t, 0.05f);
        one.Turn(1f, 1f);
        Assert.AreEqual(35f, one.set, "and no further than hard over");
    }
}
