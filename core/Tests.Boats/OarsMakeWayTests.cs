// Oars always make way (B354, the user's rule): every boat rowed ahead makes at least her floor straight into any wind from fresh to strong, pulled by her oars, never faster than in a calm; in a calm and a light wind she rows as before; into a gale she makes no way and rows as before B354 (B357), but turns and makes way across and before it. Her crew man her oars on the canoe as on the ship (B349): a second player takes a crew place and adds nothing, while the raft's one or two players each add their hands.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OarsMakeWayTests
{
    static readonly (QuickRun.Oared boat, float[] knots)[] Before =
    {
        (QuickRun.Oared.Raft, new[] { 5.68f, 5.15f, 4.29f, 3.51f, -5.46f, -7.23f }),
        (QuickRun.Oared.Canoe, new[] { 8.46f, 7.99f, 7.42f, 6.66f, -0.17f, -5.29f }),
        (QuickRun.Oared.Ship, new[] { 9.80f, 9.46f, 6.23f, 3.92f, -1.27f, -2.15f }),
    };

    public const float FloorWithin = 0.25f;

    static BoatDesign DesignOf(QuickRun.Oared o) => o switch
    {
        QuickRun.Oared.Raft => BoatDesign.Raft,
        QuickRun.Oared.Canoe => BoatDesign.Canoe,
        _ => BoatDesign.Ship,
    };

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void EveryBoatRowedStraightIntoTheWindMakesHerFloorUpToAStrongWindAndNoneIntoAGale()
    {
        var runs = Before.SelectMany(b => Enumerable.Range(0, 6).Select(w => (b.boat, w, was: b.knots[w])))
            .Select(p => (p.boat, p.w, p.was, run: System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.RowedStraightIntoTheWind(p.boat, p.w), System.Threading.Tasks.TaskCreationOptions.LongRunning))).ToArray();
        foreach (var r in runs) TestContext.Out?.WriteLine($"{r.run.Result.line} (before: {r.was:0.00})");
        foreach (var r in runs)
        {
            float floor = DesignOf(r.boat).oarsFloor, knots = r.run.Result.knots;
            string said = $"{QuickRun.Name(r.boat)} at wind level {r.w}";
            float calm = Before.First(b => b.boat == r.boat).knots[0];
            if (r.w <= 1) Assert.That(knots, Is.EqualTo(r.was).Within(0.05f), $"{said}: as before");
            if (r.w == 2 || r.w == 3) Assert.GreaterOrEqual(knots, floor - FloorWithin, $"{said}: her floor");
            if (r.w >= 4) Assert.LessOrEqual(knots, 0f, $"{said}: no way into a gale");
            if (r.w == 2 || r.w == 3) Assert.GreaterOrEqual(knots, r.was - 0.05f, $"{said}: never less than before");
            if (r.w == 2 || r.w == 3) Assert.Less(knots, calm, $"{said}: never more than her way in a calm");
        }
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void InAGaleSheStillTurnsAndMakesWayAcrossAndBeforeIt()
    {
        var runs = QuickRun.AllOared.SelectMany(o => new[] { 90f, 180f }.Select(off => (o, off)))
            .Select(p => (p.o, p.off, run: System.Threading.Tasks.Task.Factory.StartNew(() => QuickRun.RowedOffTheWind(p.o, p.off), System.Threading.Tasks.TaskCreationOptions.LongRunning))).ToArray();
        foreach (var r in runs) TestContext.Out?.WriteLine(r.run.Result.line);
        foreach (var r in runs)
        {
            var a = r.run.Result;
            string said = $"{QuickRun.Name(r.o)} {r.off:0} degrees off a gale";
            if (r.o == QuickRun.Oared.Ship) Assert.Less(a.endedOff, QuickRun.TurnedWithin, $"{said}: she answers, slowly, and is held there");
            else Assert.Less(a.turnTime, QuickRun.TurnMost, $"{said}: she answers, turned there");
            Assert.Greater(a.knots, 0f, $"{said}: way made");
        }
    }

    static PlainBody Rowed(BoatDesign d, float port, float starboard, float wind, float speed = 0f)
    {
        var oars = new Oars(d) { manned = true, port = port, starboard = starboard };
        var body = new PlainBody { mass = d.mass, centre = new Vector3(0f, -d.depth + d.centreOfMassHeight, 0f), velocity = Vector3.forward * speed };
        for (int i = 0; i < 40; i++)
        {
            body.Pushes.Clear();
            oars.HoldFloor(body, BoatStep.WaterlineOf(d), Vector3.zero, Vector3.back * wind, 0.2f);
        }
        return body;
    }

    [Test]
    public void TheCrewPullHerStraightAheadUpToHerFloorThroughHerOars()
    {
        float fresh = SeaWeather.Speeds[2], gale = SeaWeather.Speeds[4];
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Ship })
        {
            var held = Rowed(d, 1f, 1f, fresh);
            Assert.Greater(held.Force.z, 0f, $"{d.name}: pulled ahead under her floor");
            Assert.That(held.Torque.y, Is.EqualTo(0f).Within(1e-2f * held.Force.z), $"{d.name}: straight");
            Assert.That(held.Pushes.Count, Is.EqualTo(2), $"{d.name}: at her oars, one place a side");
            Assert.That(held.Force.z, Is.EqualTo(d.mass * Oars.FloorMost).Within(1e-2f * d.mass), $"{d.name}: held short, the crew dig in as hard as they can");
            Assert.That(Rowed(d, 1f, 1f, SeaWeather.Speeds[3]).Force.z, Is.EqualTo(held.Force.z).Within(1e-2f), $"{d.name}: as hard in a strong wind");
            Assert.That(Rowed(d, 1f, 1f, gale).Force.z, Is.EqualTo(0f), $"{d.name}: a gale, nothing");
            Assert.That(Rowed(d, 1f, 1f, fresh, d.oarsFloor * HullWater.Swiftness / Oars.Knots + 0.01f).Force.z, Is.EqualTo(0f), $"{d.name}: past her floor nothing");
            Assert.That(Rowed(d, 1f, 1f, SeaWeather.Speeds[1]).Force.z, Is.EqualTo(0f), $"{d.name}: a light wind, nothing");
            Assert.That(Rowed(d, 1f, 1f, SeaWeather.Speeds[5]).Force.z, Is.EqualTo(0f), $"{d.name}: a storm, nothing");
            Assert.That(Rowed(d, 1f, -1f, fresh).Force.z, Is.EqualTo(0f), $"{d.name}: turning on the spot, nothing");
            Assert.That(Rowed(d, -1f, -1f, fresh).Force.z, Is.EqualTo(0f), $"{d.name}: backing, nothing");
            Assert.That(Rowed(d, 0.5f, 0.5f, fresh, d.oarsFloor * HullWater.Swiftness / Oars.Knots * 0.5f + 0.01f).Force.z, Is.EqualTo(0f), $"{d.name}: half ahead, half her floor");
        }
        float halfway = SeaWeather.Speeds[3] + (SeaWeather.Speeds[4] - SeaWeather.Speeds[3]) * 0.5f;
        Assert.That(Oars.FloorStrength(halfway), Is.EqualTo(0.5f).Within(1e-5f), "half faded halfway from a strong wind to a gale");
        Assert.That(Oars.FloorStrength(gale), Is.EqualTo(0f), "a gale: none");
        Assert.That(Oars.FloorStrength(SeaWeather.Speeds[3]), Is.EqualTo(1f), "strong: whole");
    }

    [Test]
    public void EachBoatsFloorIsUnderHerWayInACalm()
    {
        Assert.That(BoatDesign.Raft.oarsFloor, Is.EqualTo(1.5f));
        Assert.That(BoatDesign.Canoe.oarsFloor, Is.EqualTo(2.5f));
        Assert.That(BoatDesign.Ship.oarsFloor, Is.EqualTo(2f));
        foreach (var b in Before) Assert.Less(DesignOf(b.boat).oarsFloor, b.knots[0], $"{QuickRun.Name(b.boat)}: her floor under her way in a calm");
    }

    static float Paddled(BoatDesign d, params float[] efforts)
    {
        var boat = new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero, 0f);
        foreach (var e in efforts) boat.crew.Add(new QuickRun.Rower { Place = Vector3.zero, OarPort = e, OarStarboard = e });
        boat.Weigh();
        boat.LayOnSea();
        boat.Tick();
        return boat.step.Oars.port;
    }

    [Test]
    public void TheCanoesCrewManHerPaddlesAndTheRaftsPlayersEachAddTheirHands()
    {
        Assert.That(Paddled(BoatDesign.Canoe, 1f), Is.EqualTo(1f), "the canoe: one player paddles with her whole crew");
        Assert.That(Paddled(BoatDesign.Canoe, 1f, 1f), Is.EqualTo(1f), "the canoe: a second player adds nothing");
        Assert.That(Paddled(BoatDesign.Canoe, 0.5f, 0.5f), Is.EqualTo(0.5f).Within(1e-5f), "the canoe: two at half effort, half effort (her crew's pace)");
        Assert.That(Paddled(BoatDesign.Raft, 0.5f, 0.5f), Is.EqualTo(1f).Within(1e-5f), "the raft: two at half effort add up, as before");
        Assert.That(Paddled(BoatDesign.Raft, 1f), Is.EqualTo(1f), "the raft: one player at both oars");
    }
}
