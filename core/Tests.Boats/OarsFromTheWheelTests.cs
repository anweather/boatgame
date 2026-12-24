// The two oar orders given at the wheel (#1711, D51, D52): her sails all in and the hand still held back, her crew back her oars for as long as it is held; left or right held with it, one side pulls against the other; let go they rest; tied up, or with a hand at her oar place, the wheel leaves the oars alone; and what each does to the ship from 8 knots.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.Children)]
public class OarsFromTheWheelTests
{
    const float Dt = CoreBody.PhysicsStep, Knot = 0.514444f;

    static CoreBoat Laid(BoatDesign d, QuickRun.WheelHand hand, float knots = 0f)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = 1f;
        w.gusts = 0f;
        w.windToward = new Vector2(0f, 1f);
        var waves = new SeaWaves();
        waves.Build(QuickRun.Seed, w);
        var boat = new CoreBoat(d, new OpenSea(waves) { strength = 1f }, Vector3.zero, 30f);
        boat.crew.Add(hand);
        boat.LayOnSea();
        boat.time = QuickRun.TourClock;
        boat.wind = w.Wind;
        boat.step.SetAll(0f);
        boat.body.velocity = boat.body.Forward * (knots * Knot);
        return boat;
    }

    static void Run(CoreBoat boat, float seconds)
    {
        for (float t = 0f; t < seconds; t += Dt) boat.Tick(Dt);
    }

    static float Ahead(CoreBoat b) => Vector3.Dot(b.body.velocity, b.body.Forward);

    [Test]
    public void BackIsHeardOnlyOnceTheSailIsInAndTheHandIsHeldOn()
    {
        var o = new WheelOrders();
        var sails = new[] { new Sail(BoatDesign.Ship) };
        o.Set(1f);
        float furled = -1f, backed = -1f;
        for (float t = 0f; t < 5f && backed < 0f; t += Dt)
        {
            o.Hear(-1f, sails, Dt);
            bool said = o.HearTheOars(-1f, Dt);
            if (furled < 0f && o.Wanted <= 0f) furled = t;
            if (said) backed = t;
        }
        Assert.That(furled, Is.EqualTo(1f / WheelOrders.SetRate).Within(0.05f));
        Assert.That(backed - furled, Is.EqualTo(WheelOrders.BackAfter).Within(0.05f), "a hand that stops at furled backs nothing");
        Assert.AreEqual("Back the oars", o.Said());
        o.HearTheOars(0f, Dt);
        Assert.IsFalse(o.OarsBack, "let go: the oars rest");
        Assert.AreEqual("Furl the sails", o.Said());
    }

    [Test]
    public void LeftOrRightWithItPullsOneSideAgainstTheOther()
    {
        Assert.AreEqual((-1f, -1f), WheelOrders.Backed(0f));
        Assert.AreEqual((1f, -1f), WheelOrders.Backed(1f), "the bow to starboard");
        Assert.AreEqual((-1f, 1f), WheelOrders.Backed(-1f));
        Assert.AreEqual((0f, -1f), WheelOrders.Backed(0.5f), "a stick half over holds that side");
    }

    [Test]
    public void BackedFromTheWheelTheShipStopsAndGoesAstern()
    {
        var hand = new QuickRun.WheelHand { Place = ShipPlan.Helm, Throttle = -1f };
        var ship = Laid(BoatDesign.Ship, hand, 8f);
        var from = ship.body.position;
        float t = 0f, gone = 0f;
        for (; t < 60f && Ahead(ship) > 0f; t += Dt)
        {
            ship.Tick(Dt);
            gone = (ship.body.position - from).magnitude;
        }
        TestContext.Out?.WriteLine($"stopped from 8 knots in {t:0} s and {gone:0} m");
        Assert.That(gone, Is.LessThan(50f));
        Run(ship, 10f);
        Assert.That(Ahead(ship), Is.LessThan(-0.3f), "held on she goes astern");
        Assert.IsTrue(ship.step.CrewRowing);
        hand.Throttle = 0f;
        Run(ship, 0.1f);
        Assert.AreEqual(0f, ship.step.Oars.port);
        Assert.IsFalse(ship.step.Oars.manned);
    }

    [Test]
    public void OneSideAgainstTheOtherTurnsHerShorterThanHerRudderDoes()
    {
        (float metres, float seconds) Turned(bool oars)
        {
            var hand = new QuickRun.WheelHand { Place = ShipPlan.Helm, Steer = 1f, Throttle = oars ? -1f : 0f };
            var ship = Laid(BoatDesign.Ship, hand, 8f);
            var way = ship.body.Forward;
            Vector3 Stem() => ship.body.position + ship.body.Forward * ShipPlan.Bow;
            var from = Stem();
            float most = 0f, began = ship.Yaw, t = 0f;
            for (; t < 90f && Mathf.DeltaAngle(began, ship.Yaw) < 90f; t += Dt)
            {
                ship.Tick(Dt);
                most = Mathf.Max(most, Vector3.Dot(Stem() - from, way));
            }
            return (most, t);
        }
        var byOars = Turned(true);
        var byRudder = Turned(false);
        TestContext.Out?.WriteLine($"from 8 knots, sails in, her stem goes on {byOars.metres:0} m in {byOars.seconds:0} s with the oars, {byRudder.metres:0} m by the rudder alone");
        Assert.That(byOars.seconds, Is.LessThan(60f));
        Assert.That(byOars.metres, Is.LessThan(50f).And.LessThan(byRudder.metres * 0.7f));
    }

    [Test]
    public void TiedUpOrWithAHandAtHerOarPlaceTheWheelLeavesTheOarsAlone()
    {
        var hand = new QuickRun.WheelHand { Place = ShipPlan.Helm, Throttle = -1f };
        var ship = Laid(BoatDesign.Ship, hand);
        var rower = new QuickRun.OarHand { Place = ShipPlan.RowingPlaces[0], Stroke = 1f };
        ship.crew.Add(rower);
        Run(ship, 2f);
        Assert.Greater(ship.step.Oars.port, 0.5f, "a friend at the oar place rows as they will");
        ship.crew.Remove(rower);
        Run(ship, 0.1f);
        Assert.Less(ship.step.Oars.port, -0.9f);
        ship.step.tied = true;
        ship.step.post = ship.body.position;
        ship.step.tieLength = 100f;
        Run(ship, 0.1f);
        Assert.AreEqual(0f, ship.step.Oars.port);
    }

    [Test]
    public void TheCanoesCrewBackHerTooAndTheRaftHasNoneToAsk()
    {
        var canoe = Laid(BoatDesign.Canoe, new QuickRun.WheelHand { Place = new Vector3(0f, 0f, -2f), Throttle = -1f });
        Run(canoe, 6f);
        Assert.Less(Ahead(canoe), -0.2f);
        var raft = Laid(BoatDesign.Raft, new QuickRun.WheelHand { Place = new Vector3(0f, 0f, -2f), Throttle = -1f });
        Run(raft, 3f);
        Assert.AreEqual(0f, raft.step.Oars.port);
        Assert.IsFalse(raft.step.Orders.OarsBack);
    }
}
