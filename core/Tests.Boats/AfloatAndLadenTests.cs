using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// How a boat sails, floats and carries, in small sums: the best trim follows the wind and stops where the yard does; a burnt sail pulls less for good and a split mast's sail comes back furled; water in a boat weighs what water does and stays where it is while she goes steadily; her crew bail once she is sailed; a leap off a wave is timed; the ship's oar lids shut before the sea is in and open six seconds after it; a load at the ends makes her slow to pitch; boats are lashed clear of each other and ropes pull only past their slack; and a raft of one's own is laid clear of the dock on water with room round it.
public class AfloatAndLadenTests
{
    const float Step = 0.02f;

    sealed class Hand : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle { get; set; }
        public float OarPort { get; set; }
        public float OarStarboard { get; set; }
        public bool Bailing { get; set; }
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static (BoatStep step, PlainBody body) Afloat(BoatDesign d, System.Func<Vector3, float> sea = null, Vector3 wind = default, params ICrew[] crew)
    {
        var body = new PlainBody { mass = d.mass };
        return (new BoatStep(d, d.sailArea, BoatFireTests.WaterOf(d), new List<ICrew>(crew), body, sea ?? (_ => 0f), _ => -100f, _ => wind), body);
    }

    [Test]
    public void TheBestTrimLetsTheSheetOutAsTheWindGoesAftAndStopsWhereTheYardDoes()
    {
        static float Best(Vector3 windOver)
        {
            var sail = new Sail(BoatDesign.Raft);
            sail.Apply(new PlainBody { mass = 800f }, windOver, Step);
            return sail.BestSheet();
        }
        Assert.AreEqual(70f, Best(new Vector3(6f, 0f, 0f)), 0.5f, "a wind from abeam");
        Assert.AreEqual(70f, Best(new Vector3(-6f, 0f, 0f)), 0.5f, "from the other side the same");
        Assert.AreEqual(88f, Best(new Vector3(0f, 0f, 6f)), 0.5f, "from astern, squared off");
        Assert.AreEqual(38f, Best(new Vector3(1f, 0f, -6f)), 0.5f, "a square yard goes no closer");
        var canoe = new BoatDesign { squareSail = false };
        var sheeted = new Sail(canoe) { sheet = 1f };
        sheeted.Apply(new PlainBody { mass = 250f }, new Vector3(6f, 0f, 0f), Step);
        Assert.AreEqual(12f, sheeted.sheet, "a fore-and-aft sail hauled hard in comes closer than a yard can");
    }

    [Test]
    public void AFullSailDoesNotLuffAndOneLetOutIntoTheWindDoes()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 45f };
        var body = new PlainBody { mass = 800f };
        for (int i = 0; i < 100; i++) sail.Apply(body, new Vector3(6f, 0f, 0f), Step);
        Assert.IsFalse(sail.Luffing);
        sail.sheet = 88f;
        for (int i = 0; i < 100; i++) sail.Apply(body, new Vector3(6f, 0f, 0f), Step);
        Assert.IsTrue(sail.Luffing, "in line with the wind, it flaps");
        sail.set = 0f;
        sail.Apply(body, new Vector3(6f, 0f, 0f), Step);
        Assert.IsFalse(sail.Luffing, "furled, there is nothing to flap");
    }

    [Test]
    public void ASailGoesOverToTheOtherSideWhenTheWindDoes()
    {
        var sail = new Sail(BoatDesign.Raft) { sheet = 45f };
        var body = new PlainBody { mass = 800f };
        for (int i = 0; i < 100; i++) sail.Apply(body, new Vector3(6f, 0f, 0f), Step);
        float was = sail.Boom;
        for (int i = 0; i < 100; i++) sail.Apply(body, new Vector3(-6f, 0f, 0f), Step);
        Assert.AreEqual(45f, Mathf.Abs(was), 0.1f);
        Assert.AreEqual(-was, sail.Boom, 0.1f);
    }

    [Test]
    public void ABurntSailPullsLessForGoodAndASplitMastsSailComesBackFurledAndStillBurnt()
    {
        var sail = new Sail(BoatDesign.Raft) { set = 1f };
        float whole = sail.area;
        sail.Burn(0.5f);
        sail.Burn(0.75f);
        Assert.AreEqual(whole * 0.25f, sail.area, 1e-3f, "three quarters of it gone");
        sail.Burn(0.2f);
        Assert.AreEqual(whole * 0.25f, sail.area, 1e-3f, "cloth does not grow back");
        sail.SplitMast();
        sail.SplitMast();
        Assert.AreEqual(0f, sail.area);
        sail.MendMast();
        Assert.AreEqual(whole * 0.25f, sail.area, 1e-3f);
        Assert.AreEqual(0f, sail.set, "to be raised again");
        sail.Burn(7f);
        Assert.AreEqual((0f, 1f), (sail.area, sail.Burnt), "all of it, and no more than all");
    }

    [Test]
    public void ACubicMetreOfWaterWeighsATonAndABucketTakesEightLitresOfIt()
    {
        var d = BoatDesign.Canoe;
        var water = BoatFireTests.WaterOf(d);
        var bilge = new Bilge(d, water);
        bilge.Pour(0.4f);
        Assert.AreEqual(410f, bilge.Mass, 1f);
        Assert.That(bilge.Depth, Is.InRange(0.1f, d.depth), "ankle deep and more, under her gunwale");
        Assert.IsFalse(bilge.Swamped);
        bilge.Pour(9f);
        Assert.AreEqual(bilge.Hold, bilge.Water, 1e-5f);
        Assert.IsTrue(bilge.Swamped);
        bilge.bailers = 1;
        var body = new PlainBody { mass = d.mass, position = new Vector3(0f, 50f, 0f) };
        for (float t = 0f; t < 13.1f; t += Step) bilge.Step(body, water, Step);
        Assert.AreEqual(0.08f, bilge.Hold - bilge.Water, 0.0085f, "ten buckets in thirteen seconds");
    }

    [Test]
    public void TheWaterInHerStaysWhereItIsWhileSheGoesSteadilyAndPilesUpWhenSheIsChecked()
    {
        var d = BoatDesign.Canoe;
        var water = BoatFireTests.WaterOf(d);
        var bilge = new Bilge(d, water);
        bilge.Pour(0.2f);
        var body = new PlainBody { mass = d.mass, position = new Vector3(0f, 50f, 0f), velocity = new Vector3(0f, 0f, 4f) };
        for (float t = 0f; t < 10f; t += Step) bilge.Step(body, water, Step);
        Assert.AreEqual(0f, bilge.Centre.z, 0.02f, "at a steady four metres a second");
        for (float t = 0f; t < 1f; t += Step)
        {
            body.velocity -= new Vector3(0f, 0f, 2f * Step);
            bilge.Step(body, water, Step);
        }
        Assert.Greater(bilge.Centre.z, 0.05f, "checked, it runs forward");
    }

    [Test]
    public void ABoatEmptiedLeaksNoMore()
    {
        var d = BoatDesign.Canoe;
        var bilge = new Bilge(d, BoatFireTests.WaterOf(d));
        bilge.Fought(2f);
        bilge.holed = 3f;
        bilge.Pour(0.1f);
        bilge.Empty();
        Assert.AreEqual((0f, 0f, 0f), (bilge.Water, bilge.fought, bilge.holed));
        Assert.AreEqual(1f, Bilge.Facing(new Vector3(1f, 0.6f, 0f), new Vector3(-3f, 0f, 0f)), 1e-5f, "heeled, her side still faces the crest square on");
    }

    [Test]
    public void TheCanoesCrewBailOnceSheIsSailedAndWetButTheShipsPumpAndTheRaftNeedNone()
    {
        var (canoe, _) = Afloat(BoatDesign.Canoe);
        canoe.Bilge.Pour(0.1f);
        Assert.IsFalse(canoe.CrewBail(BoatDesign.Canoe), "nobody has her helm yet");
        canoe.Orders.Set(SailOrder.Half);
        Assert.IsTrue(canoe.CrewBail(BoatDesign.Canoe));
        canoe.Bilge.Show(0f);
        Assert.IsFalse(canoe.CrewBail(BoatDesign.Canoe), "dry");
        var (ship, _) = Afloat(BoatDesign.Ship);
        ship.Bilge.Pour(50f);
        ship.Orders.Set(SailOrder.Half);
        Assert.IsFalse(ship.CrewBail(BoatDesign.Ship));
    }

    [Test]
    public void OnlyTheHandOnTheTillerOrdersHerSail()
    {
        var idler = new Hand { Throttle = 1f };
        var helm = new Hand { HasTiller = true, Throttle = 0f };
        var (step, _) = Afloat(BoatDesign.Raft, crew: new ICrew[] { idler, helm });
        step.SetAll(0f);
        step.HearTheWheel(BoatDesign.Raft, 0.1f);
        Assert.IsFalse(step.Orders.Given);
        helm.Throttle = 1f;
        step.HearTheWheel(BoatDesign.Raft, 0.1f);
        Assert.Greater(step.Orders.Wanted, 0f);
    }

    [Test]
    public void ALeapOffAWaveIsTimedAndItsLandingFelt()
    {
        var (step, body) = Afloat(BoatDesign.Canoe);
        for (int i = 0; i < 3; i++) step.Fly(true, 0f, 0.5f);
        Assert.AreEqual(1.5f, step.Flying);
        step.Fly(false, body.mass * 9.81f * 2f, 0.5f);
        Assert.AreEqual((0f, 1.5f, 1.5f), (step.Flying, step.LongestFlight, step.TimeFlying));
        Assert.AreEqual(2f, step.Slam, 1e-4f, "twice her weight");
        step.Fly(true, 0f, 0.5f);
        Assert.AreEqual(1.5f, step.LongestFlight);
        Assert.AreEqual(2f, step.HardestSlam, 1e-4f);
    }

    [Test]
    public void TurningTheRaftAtRestPullsOneOarAndBacksTheOther()
    {
        var (step, _) = Afloat(BoatDesign.Raft);
        step.Step(BoatDesign.Raft, 0f, 0f, 1f, 0, true, Step);
        Assert.AreEqual((0.7f, -0.7f), (step.Oars.port, step.Oars.starboard));
    }

    [Test]
    public void TheShipsOarLidsShutBeforeTheSeaIsInAndOpenSixSecondsAfterItHasGone()
    {
        var d = BoatDesign.Ship;
        float sill = d.ports.Min(p => p.y), sea = sill - 0.5f;
        var (step, _) = Afloat(d, _ => sea);
        void For(float seconds)
        {
            for (float t = 0f; t < seconds; t += Step) step.Step(d, 0f, 0f, 0f, 0, true, Step);
        }
        For(1f);
        Assert.IsFalse(step.PortsShut);
        sea = sill + 0.05f;
        For(0.1f);
        Assert.IsTrue(step.PortsShut);
        Assert.AreEqual(0f, step.PortsWater, "not a drop");
        sea = sill - 0.5f;
        For(5.5f);
        Assert.IsTrue(step.PortsShut, "the next crest may come");
        For(1f);
        Assert.IsFalse(step.PortsShut);
    }

    [Test]
    public void TheWindOnAFurledRaftPushesItDownwindByWhatStandsOverTheWater()
    {
        var (step, _) = Afloat(BoatDesign.Raft, wind: new Vector3(10f, 0f, 0f));
        step.SetAll(0f);
        step.Step(BoatDesign.Raft, 0f, 0f, 0f, 0, true, Step);
        Assert.AreEqual(92f, step.WindageForce.x, 1f, "a metre and a half of it in a fresh breeze");
        Assert.AreEqual(0f, step.WindageForce.z, 1e-3f);
    }

    [Test]
    public void ALoadAtTheEndsMakesHerSlowToPitchAndOverboardCountsAtHerSide()
    {
        static BoatWeight Laden(float z)
        {
            var w = new BoatWeight();
            w.Hull(745f, Vector3.zero, 0f, Vector3.zero, new Vector3(1000f, 1500f, 500f), 745f);
            w.Load(75f, new Vector3(0f, 0f, z));
            w.Load(75f, new Vector3(0f, 0f, -z));
            w.Sum();
            return w;
        }
        var middle = Laden(0f);
        var ends = Laden(2f);
        Assert.AreEqual(895f, ends.Mass, 1e-3f);
        Assert.AreEqual(new Vector3(600f, 600f, 0f), ends.Inertia - middle.Inertia, "two of seventy-five kilos, two metres out: slower to pitch and to turn, no slower to roll");
        var w = Laden(2f);
        Assert.IsTrue(w.Spread);
        w.Clear();
        w.Hull(745f, Vector3.zero, 372.5f, new Vector3(1f, 0f, 0f), new Vector3(1000f, 1500f, 500f), 745f);
        w.Sum();
        Assert.IsFalse(w.Spread, "alone again");
        Assert.AreEqual(1250f, w.Inertia.x, 0.1f, "half her weight of water in her makes her a quarter slower");
        Assert.AreEqual(1f / 3f, w.Centre.x, 1e-4f, "and shifts her weight toward it");
        var d = BoatDesign.Raft;
        Assert.AreEqual(new Vector3(1.2f, 1.4f, -2f), BoatWeight.OnDeck(d, new Vector3(9f, 9f, -9f)));
        Assert.AreEqual(new Vector3(-1.2f, -0.4f, 2f), BoatWeight.OnDeck(d, new Vector3(-9f, -9f, 9f)));
        Assert.AreEqual(745f, BoatWeight.HullMass(d), "the raft without her sailor");
        Assert.AreEqual(BoatDesign.Float.mass, BoatWeight.HullMass(BoatDesign.Float), "a float never had one");
    }

    [Test]
    public void BoatsAreLashedClearOfEachOtherOnBeamsOverBothGunwales()
    {
        BoatDesign raft = BoatDesign.Raft, canoe = BoatDesign.Canoe;
        var port = LashPlan.Placed(raft, canoe, new Vector3(-0.2f, 0f, 9f));
        Assert.AreEqual(-(1.2f + 0.4f + 0.4f), port.x, 1e-4f, "on the side it was brought to, a gap between");
        Assert.AreEqual(1.2f, port.z, 1e-4f, "no further along than a third of her");
        Assert.AreEqual(3f, LashPlan.Placed(raft, canoe, new Vector3(3f, 0f, 0f)).x, "brought wider, it stays wider");
        Assert.AreEqual(5.9f, LashPlan.Farthest(raft, raft), 1e-4f, "a spar reaches no further");
        var at = new Vector3(2f, 0.1f, 0.5f);
        var beams = Enumerable.Range(0, LashPlan.MostBeams).Select(n => LashPlan.BeamAt(raft, canoe, at, n)).ToList();
        Assert.AreEqual(4, beams.Select(b => b.z).Distinct().Count(), "each in its own place");
        foreach (var b in beams)
        {
            Assert.AreEqual(1f, b.x, "half way over");
            Assert.LessOrEqual(Mathf.Abs(b.z - 0.5f), 2f * 0.6f + 1e-4f, "within the shorter hull");
            Assert.GreaterOrEqual(b.y, 0.1f + LashPlan.Gunwale(canoe, b.z - 0.5f), "over her gunwale");
        }
        Assert.AreEqual(0f, LashPlan.Gunwale(canoe, 0f));
        Assert.AreEqual(canoe.sheer, LashPlan.Gunwale(canoe, 40f), 1e-5f, "highest at her ends");
        Assert.AreEqual(-2f, LashPlan.OutriggerAt(canoe).x, "the float two metres out to port");
    }

    [Test]
    public void AMooringRopePullsOnlyPastItsSlackLevelAndPartsAtHalfTheWeightOnIt()
    {
        Assert.AreEqual(Vector3.zero, LashPlan.RopePull(new Vector3(0.29f, 3f, 0f), Vector3.zero, 800f), "slack, however she rises");
        var pull = LashPlan.RopePull(new Vector3(0f, 1f, 1.3f), Vector3.zero, 800f);
        Assert.AreEqual(-877f, pull.z, 2f, "a metre past it");
        Assert.AreEqual(0f, pull.y);
        Assert.Less(LashPlan.RopePull(new Vector3(0f, 0f, 1.3f), new Vector3(0f, 0f, 0.5f), 800f).z, pull.z, "harder while she draws away");
        Assert.IsFalse(LashPlan.RopeParts(new Vector3(3900f, 0f, 0f), 800f));
        Assert.IsTrue(LashPlan.RopeParts(new Vector3(3950f, 0f, 0f), 800f));
        Assert.IsTrue(LashPlan.Roped(BoatDesign.Ship, BoatDesign.Raft), "a raft beside the ship is roped");
        Assert.IsFalse(LashPlan.Roped(BoatDesign.Raft, BoatDesign.Canoe), "a canoe beside a raft is lashed");
    }

    [Test]
    public void AnOwnRaftIsLaidWithRoomRoundItClearOfTheDockAndKeptByItsOwner()
    {
        Assert.IsTrue(OwnRaftPlan.Afloat(Vector2.zero, _ => -3f, 0f));
        Assert.IsFalse(OwnRaftPlan.Afloat(Vector2.zero, p => p.x > 2f ? 1f : -3f, 0f), "a bank three metres off leaves no room");
        Assert.IsFalse(OwnRaftPlan.Afloat(Vector2.zero, p => p.y < -2f ? 1f : -3f, 0f));
        Vector2 from = new Vector2(50f, 20f), sea = new Vector2(0f, 1f);
        Assert.IsFalse(OwnRaftPlan.ClearOfDock(new Vector2(52f, 30f), from, sea, 30f, 3f), "beside the walk");
        Assert.IsTrue(OwnRaftPlan.ClearOfDock(new Vector2(60f, 30f), from, sea, 30f, 3f));
        Assert.IsTrue(OwnRaftPlan.ClearOfDock(new Vector2(50f, 60f), from, sea, 30f, 3f), "well off its end");
        Assert.AreEqual(new Vector2(0f, 1f), OwnRaftPlan.Facing(new Vector2(10f, 10f), new Vector2(10f, 15f)), "bow away from who asked");
        var berth = new Vector2(700f, -300f);
        Assert.IsFalse(OwnRaftPlan.LaidAgainAtBerth(berth + new Vector2(2f, 0f), berth), "swung a little at her berth");
        Assert.IsTrue(OwnRaftPlan.LaidAgainAtBerth(berth + new Vector2(5f, 0f), berth));
        var pier = new OwnRaftPlan.Pier { high = 2f };
        Assert.AreEqual((0.6f, 1.3f, 2f), (pier.HighAt(0f, 0.6f), pier.HighAt(4f, 0.6f), pier.HighAt(30f, 0.6f)), "a ramp of eight metres up to the pier");
        var book = new OwnRaftBook(3);
        book.Set(1, "Ada");
        book.Set(0, "");
        Assert.AreEqual((1, "Ada"), (book.Of("Ada"), book.OwnerOf(1)));
        Assert.AreEqual(0, book.Take("Bo"), "a raft saved as nobody's is free");
    }

    [Test]
    public void LightningThrowsDownOnlyWhoIsAloftAndAFurledSailHalvesItsSign()
    {
        Assert.IsFalse(MastLightning.ThrowsDown(1.5f), "standing on a chest");
        Assert.IsTrue(MastLightning.ThrowsDown(3f), "up the ladder");
        Assert.AreEqual((0.5f, 1f), (MastLightning.TakenIn(0f), MastLightning.TakenIn(1f)));
    }
}
