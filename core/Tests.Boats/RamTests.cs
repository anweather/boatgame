using NUnit.Framework;
using UnityEngine;

// Ramming (D24, B295): the ship's bow into a canoe's side holes the canoe at 3 m/s and not at 0.5, her own stem holed less; the strike pushes the two apart through their bodies, the push the same both ways; and no fight's holes sink a boat her full crew is bailing, in still water and in a fresh sea; each side hearing the blow alone (Ramming.HoledOn) is holed as the pair's sum holes it.
public class RamTests
{
    static readonly OpenSea Still = new OpenSea(new SeaWaves());

    static (CoreBoat ship, CoreBoat canoe, Vector3 at) Laid(OpenSea sea, float speed)
    {
        var ship = new CoreBoat(BoatDesign.Ship, sea, Vector3.zero);
        var canoe = new CoreBoat(BoatDesign.Canoe, sea, new Vector3(0f, 0f, BoatDesign.Ship.length * 0.5f + BoatDesign.Canoe.beam * 0.5f), 90f);
        ship.LayOnSea();
        canoe.LayOnSea();
        ship.body.velocity = Vector3.forward * speed;
        var at = ship.body.TransformPoint(new Vector3(0f, 0f, BoatDesign.Ship.length * 0.5f));
        at.y = 0f;
        return (ship, canoe, at);
    }

    [Test]
    public void TheShipRammingACanoeBeamOnHolesItAt3AndNotAtHalf()
    {
        foreach (float speed in new[] { 0.5f, 1f, 2f, 3f, 4f })
        {
            var (ship, canoe, at) = Laid(Still, speed);
            var blow = Ramming.Strike(ship.body, ship.design, ship.step.Bilge, canoe.body, canoe.design, canoe.step.Bilge, at, Vector3.forward, CoreBody.PhysicsStep);
            Assert.IsTrue(blow.Struck);
            TestContext.Out?.WriteLine($"{speed:0.0} m/s: the canoe loses {blow.bLoses:0.00} m/s, holed {blow.bHoled:0.00} L/s; the ship loses {blow.aLoses:0.000} m/s, holed {blow.aHoled:0.00} L/s");
            if (speed <= 0.5f) Assert.AreEqual(0f, canoe.step.Bilge.fought, "at 0.5 m/s it isn't holed");
            if (speed >= 3f) Assert.Greater(canoe.step.Bilge.fought, 1f, "at 3 m/s it is holed");
            Assert.LessOrEqual(blow.aHoled, blow.bHoled, "the rammer's bow holed less");
        }
        var even = Ramming.Of(260f, Vector3.forward * 5f, true, 260f, Vector3.zero, false, Vector3.forward);
        Assert.AreEqual(even.bHoled * Ramming.StemHoled, even.aHoled, 1e-5f, "two canoes alike: the stem takes half the hole the side does");
        Assert.IsFalse(Ramming.Of(260f, Vector3.zero, true, 260f, Vector3.forward, false, Vector3.forward).Struck, "drawing apart, no blow");
    }

    [Test]
    public void EachSideHearingTheBlowAloneIsHoledAsThePairIs()
    {
        float ship = new CoreBoat(BoatDesign.Ship, Still, Vector3.zero).body.mass, canoe = new CoreBoat(BoatDesign.Canoe, Still, Vector3.zero).body.mass;
        foreach (float speed in new[] { 0.5f, 1f, 2f, 3f, 4f, 6f })
        {
            var blow = Ramming.Of(ship, Vector3.forward * speed, true, canoe, Vector3.zero, false, Vector3.forward);
            Assert.AreEqual(blow.aHoled, Ramming.HoledOn(ship, canoe, speed, true), 1e-5f, $"the ship at {speed} m/s");
            Assert.AreEqual(blow.bHoled, Ramming.HoledOn(canoe, ship, speed, false), 1e-5f, $"the canoe at {speed} m/s");
            Assert.AreEqual(blow.bLoses, Ramming.Loses(canoe, ship, speed), 1e-5f);
        }
        Assert.AreEqual(0f, Ramming.HoledOn(canoe, ship, 0.5f, false), "at 0.5 m/s the canoe isn't holed");
        Assert.Greater(Ramming.HoledOn(canoe, ship, 3f, false), 1f, "at 3 m/s it is");
        Assert.AreEqual(0f, Ramming.HoledOn(canoe, ship, -3f, false), "drawing apart, no blow");
        Assert.AreEqual(0f, Ramming.HoledOn(canoe, 0f, 3f, false), "nothing with no mass");
    }

    [Test]
    public void TheStrikePushesThemApart()
    {
        var (ship, canoe, at) = Laid(Still, 3f);
        var before = ship.body.mass * ship.body.velocity + canoe.body.mass * canoe.body.velocity;
        Ramming.Strike(ship.body, ship.design, ship.step.Bilge, canoe.body, canoe.design, canoe.step.Bilge, at, Vector3.forward, CoreBody.PhysicsStep);
        ship.Tick();
        canoe.Tick();
        float apart = Vector3.Dot(canoe.body.GetPointVelocity(at) - ship.body.GetPointVelocity(at), Vector3.forward);
        var after = ship.body.mass * ship.body.velocity + canoe.body.mass * canoe.body.velocity;
        TestContext.Out?.WriteLine($"after the blow: the canoe {canoe.body.velocity.z:0.00} m/s, the ship {ship.body.velocity.z:0.00} m/s, drawing apart at {apart:0.00} m/s at the bow");
        Assert.Greater(apart, 0f, "drawing apart");
        Assert.Greater(canoe.body.velocity.z, 3f, "the canoe thrown on ahead of the ship");
        Assert.Less(ship.body.velocity.z, 3f, "the ship checked");
        Assert.AreEqual(before.z, after.z, before.z * 0.05f, "one push, the same both ways");
    }

    static OpenSea Flat() => new OpenSea(new SeaWaves());

    static (float most, bool swamped, float water) Fight(BoatDesign d, OpenSea sea, int bailing, float minutes)
    {
        var boat = new CoreBoat(d, sea, Vector3.zero);
        boat.LayOnSea();
        boat.bailing = bailing;
        var bilge = boat.step.Bilge;
        float most = 0f;
        bool swamped = false;
        int steps = (int)(minutes * 60f / CoreBody.PhysicsStep);
        for (int i = 0; i < steps; i++)
        {
            if (i % (int)(30f / CoreBody.PhysicsStep) == 0)
                for (int k = 0; k < 4; k++) bilge.Fought(Bilge.HoledBy(8f));
            boat.Tick();
            if (i * CoreBody.PhysicsStep > 60f) most = Mathf.Max(most, bilge.Fill);
            swamped |= bilge.Swamped;
        }
        return (most, swamped, bilge.Water);
    }

    static OpenSea Fresh()
    {
        var waves = new SeaWaves();
        waves.Build(7, new SeaWeather { windStrength = 0.5f, windToward = Vector2.up });
        return new OpenSea(waves);
    }

    static void Bailed(BoatDesign d, float minutes, float unbailedMinutes)
    {
        var b = new Bilge(d, new CoreBoat(d, Still, Vector3.zero).water);
        for (int k = 0; k < 50; k++) b.Fought(12f);
        Assert.LessOrEqual(b.fought + d.leak, Bilge.FoughtShare * b.FullCrewBails + 1e-4f, $"{d.name}: a fight's holes let in at most three quarters of what her crew bails");
        int crew = Mathf.Max(1, d.rowers);
        var fights = SideBySide.Runs(() => Fight(d, Flat(), crew, minutes), () => Fight(d, Fresh(), crew, minutes), () => Fight(d, Flat(), 0, unbailedMinutes));
        float still = fights[0].most, sea = fights[1].most, shipped = fights[2].water;
        bool unbailed = fights[2].swamped;
        Assert.IsFalse(fights[0].swamped, $"{d.name}, bailed, still water");
        Assert.IsFalse(fights[1].swamped, $"{d.name}, bailed, a fresh sea");
        Assert.Less(Mathf.Max(still, sea), 0.1f, $"{d.name}: bailed, she never holds a tenth of what she can");
        float expected = (b.FoughtMost + d.leak) * 0.001f * (unbailedMinutes * 60f - 1f);
        Assert.IsTrue(unbailed || shipped > 0.8f * expected, $"{d.name}: left unbailed she takes in the holes' water ({shipped:0.00} of {expected:0.00} m3)");
        TestContext.Out?.WriteLine($"{d.name}: fought holes at most {b.FoughtMost:0.0} L/s against her crew's {b.FullCrewBails:0.0}; bailed {minutes} minutes, rammed every 30 s, fullest {still:P0} in still water, {sea:P0} in a fresh sea; unbailed {unbailedMinutes} minutes she {(unbailed ? "swamps" : $"takes in {shipped:0.0} m3 of her {b.Hold:0.0}")}");
    }

    [Test]
    public void AFightsHolesStayUnderWhatHerCrewBails()
    {
        foreach (var d in new[] { BoatDesign.Canoe, BoatDesign.Longship, BoatDesign.Ship, BoatDesign.Raft })
        {
            var b = new Bilge(d, new CoreBoat(d, Still, Vector3.zero).water);
            for (int k = 0; k < 50; k++) b.Fought(Bilge.HoledBy(10f));
            if (b.Hold <= 0f) Assert.AreEqual(0f, b.fought, $"{d.name} holds no water");
            else Assert.AreEqual(b.FoughtMost, b.fought, 1e-4f, $"{d.name}: fifty blows, held at the most");
            Assert.LessOrEqual(b.fought + d.leak, Bilge.FoughtShare * b.FullCrewBails + 1e-4f, d.name);
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void NoFightAloneSinksACanoeHerFullCrewIsBailing() => Bailed(BoatDesign.Canoe, 10f, 10f);

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void NoFightAloneSinksTheShipHerFullCrewIsBailing() => Bailed(BoatDesign.Ship, 6f, 2f);
}
