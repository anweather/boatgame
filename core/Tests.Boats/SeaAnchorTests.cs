// A sea anchor for deep water (B287): a cone on the anchor's line, paid out and hauled in by a hand as the stone is; slack it pulls nothing, dragged through the water it pulls the bow toward it by 0.5 rho Cd A u^2; in a great storm it holds the ship's bow to the sea where the stone finds no bottom, and she lives 12 minutes on it with nobody pumping (the user, 2026-11-24: some water is fine). Since B314 its line pulls at her stem near the water, stretches, runs while it is paid out, and pulls only once the cone is in the water, so streamed by a hand while she lies beam-on she comes head to sea and lives.
using NUnit.Framework;
using UnityEngine;

public class SeaAnchorTests
{
    static float Still(Vector3 at) => 0f;

    [Test]
    public void AHandPaysItOutAndHaulsItIn()
    {
        var cone = new SeaAnchor(BoatDesign.Ship);
        var body = new PlainBody { mass = 1000f };
        for (int i = 0; i < 80; i++) cone.Step(body, 1f, Still, 0.0125f);
        Assert.AreEqual(cone.lets * 1f, cone.Out, 0.05f);
        for (int i = 0; i < 400; i++) cone.Step(body, -1f, Still, 0.0125f);
        Assert.IsFalse(cone.Streamed);
    }

    static float Dragged(SeaAnchor cone, PlainBody body, System.Func<float, Vector3> velocityAt, float seconds, out float most)
    {
        most = 0f;
        int steps = Mathf.RoundToInt(seconds / 0.0125f);
        for (int i = 0; i < steps; i++)
        {
            body.velocity = velocityAt(i * 0.0125f);
            body.Pushes.Clear();
            cone.Step(body, 0f, Still, 0.0125f);
            most = Mathf.Max(most, cone.Pull);
            body.position += body.velocity * 0.0125f;
        }
        return cone.Pull;
    }

    [Test]
    public void SlackItPullsNothingDraggedItPullsTheBowTowardIt()
    {
        var d = BoatDesign.Ship;
        var cone = new SeaAnchor(d);
        var body = new PlainBody { mass = 143000f };
        cone.Restore(new Vector3(0f, -SeaAnchor.Hang, cone.stem.z + 10f), cone.line);
        cone.Step(body, 0f, Still, 0.0125f);
        Assert.AreEqual(0f, cone.Pull);
        cone.Restore(new Vector3(0f, -SeaAnchor.Hang, cone.stem.z + cone.line), cone.line);
        float pull = Dragged(cone, body, t => new Vector3(0f, 0f, -2f), 60f, out _);
        Assert.AreEqual(cone.DragFactor * 2f * 2f, pull, pull * 0.03f, "dragged at 2 m/s its pull settles at its drag at 2 m/s");
        Assert.Greater(body.Force.z, 0f);
        Assert.AreEqual(cone.line * (1f + cone.stretch), Vector3.Distance(cone.Cone, body.TransformPoint(cone.stem)), 0.3f, "the line stretched by its stretch at 2 m/s");
        TestContext.Out?.WriteLine($"the ship dragging her 7 m2 cone at 2 m/s: {pull / 1000f:0.0} kN");
    }

    [Test]
    public void ItPullsAtHerStemNearTheWater()
    {
        foreach (var d in new[] { BoatDesign.Canoe, BoatDesign.Ship })
        {
            var cone = new SeaAnchor(d);
            Assert.LessOrEqual(cone.stem.y, 0f, d.name + ": never over her gunwale");
            Assert.LessOrEqual(cone.stem.y, BoatStep.WaterlineOf(d) + SeaAnchor.StemOver + 1e-4f, d.name);
            Assert.AreEqual(d.WaterlineLength * 0.5f, cone.stem.z, 1e-4f, d.name);
        }
        Assert.Less(SeaAnchor.StemOf(BoatDesign.Ship).y - ShipPlan.Waterline, 1f, "the ship's line pulls under a metre over her waterline");
        Assert.Greater(QuickRun.PostOf(BoatDesign.Ship).y - SeaAnchor.StemOf(BoatDesign.Ship).y, 1.5f, "well under the post where the hand works it");
    }

    [Test]
    public void HangingInTheAirOffTheStemItPullsNothing()
    {
        var d = BoatDesign.Ship;
        var cone = new SeaAnchor(d);
        var body = new PlainBody { mass = 143000f, position = new Vector3(0f, 4f, 0f), velocity = new Vector3(0f, 3f, -2f) };
        for (int i = 0; i < 8; i++)
        {
            cone.Step(body, 1f, Still, 0.0125f);
            Assert.AreEqual(0f, cone.Pull, "half a metre out from a stem 2 m over the sea");
        }
        Assert.Less(cone.Out, 0.6f);
        Assert.AreEqual(0f, cone.Wet);
        Assert.Greater(cone.Cone.y, 0f, "the cone hangs over the sea");
    }

    [Test]
    public void WhileTheHandPaysOutTheLineRunsAndPullsNothing()
    {
        var d = BoatDesign.Ship;
        var cone = new SeaAnchor(d);
        var body = new PlainBody { mass = 143000f };
        float most = 0f;
        for (int i = 0; i < 2000 && cone.Out < cone.line; i++)
        {
            body.velocity = new Vector3(0f, 0f, -3f);
            cone.Step(body, 1f, Still, 0.0125f);
            most = Mathf.Max(most, cone.Pull);
            body.position += body.velocity * 0.0125f;
        }
        Assert.AreEqual(cone.line, cone.Out, 1e-3f);
        Assert.AreEqual(0f, most);
    }

    [Test]
    public void ASnatchIsTakenUpByTheLinesStretch()
    {
        var d = BoatDesign.Ship;
        var cone = new SeaAnchor(d);
        var body = new PlainBody { mass = 143000f };
        cone.Restore(new Vector3(0f, -SeaAnchor.Hang, cone.stem.z + cone.line), cone.line);
        Dragged(cone, body, t => new Vector3(0f, 0f, -1f), 60f, out _);
        Dragged(cone, body, t => new Vector3(0f, 0f, t < 0.5f ? -5f : -1f), 3f, out float most);
        float rigid = cone.DragFactor * 5f * 5f;
        Assert.Less(most, rigid * 0.5f, "jerked at 5 m/s for half a second the line stretches");
        TestContext.Out?.WriteLine($"the ship jerked at 5 m/s for 0.5 s on her cone: the line's most {most / 1000f:0.0} kN, where a line that did not stretch pulled {rigid / 1000f:0.0} kN");
    }

    [Test]
    public void ABoatWithNoConeHasNone()
    {
        var cone = new SeaAnchor(BoatDesign.Raft);
        var body = new PlainBody();
        for (int i = 0; i < 100; i++) cone.Step(body, 1f, Still, 0.0125f);
        Assert.IsFalse(cone.Streamed);
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void InAGreatStormTheConeHoldsTheShipsBowToTheSeaWhereTheStoneHoldsNothing()
    {
        var lay = SideBySide.Runs(() => QuickRun.Streams(3, 3, false, false), () => QuickRun.Streams(3, 3, false), () => QuickRun.Streams(3, 3, true, true, QuickRun.ShipLieSeconds, 0));
        var (beamOn, stone, cone) = (lay[0], lay[1], lay[2]);
        TestContext.Out?.WriteLine(beamOn.line + "\n" + stone.line + "\n" + cone.line);
        Assert.Greater(beamOn.shipped, 1f, "beam-on she ships green water");
        Assert.IsFalse(stone.stoneHeld, "the stone in deep water");
        Assert.Greater(stone.offTheSea, 60f, "the stone: she falls off");
        Assert.Less(cone.offTheSea, 40f, "the cone: her bow to the sea (B338: 34 degrees on average with the storm's gusts, under 30 before them)");
        Assert.IsTrue(cone.Lived, "the cone: she lives 12 minutes on it with nobody pumping");
        Assert.That(cone.drift, Is.InRange(0.5f, 3f), "her drift on the cone");
    }

    [Test, Category("Long"), Parallelizable(ParallelScope.Self)]
    public void StreamedByAHandWhileSheLiesBeamOnInAGreatStormSheComesHeadToSeaAndLives()
    {
        var r = QuickRun.StreamsByHand(3, 3, 90f, QuickRun.ShipLieSeconds, 0, 30f, QuickRun.ShipLieSeconds);
        TestContext.Out?.WriteLine(r.line + $"; over her last {QuickRun.EndWatched:0} s {r.offAtTheEnd:0} degrees off head to sea on average\n" + string.Join("\n", r.marks));
        Assert.IsTrue(r.Lived, "she lives 12 minutes on it with nobody pumping");
        Assert.Less(r.offAtTheEnd, 30f, "her bow has come to the sea");
        Assert.Less(r.snatch, 150000f, "no snatch the size of her righting moment (B338: her cone of 14 m2 pulls 102 kN at most, 57 kN on 7 m2 before; the 922 kN snatch of B314 is what this guards against)");
    }
    [Test]
    public void ABoatMovedTakesHerConeInFirstAndHerLinePullsNothing()
    {
        var ship = new CoreBoat(BoatDesign.Ship, new OpenSea(new SeaWaves()), Vector3.zero);
        ship.LayOnSea();
        var step = ship.step;
        var stem = ship.body.TransformPoint(step.SeaAnchor.stem);
        step.ConeOnLine = true;
        step.SeaAnchor.Restore(new Vector3(stem.x, -SeaAnchor.Hang, stem.z + step.SeaAnchor.line), step.SeaAnchor.line);
        ship.body.position += new Vector3(step.SeaAnchor.line * 3f, 0f, 0f);
        step.SeaAnchor.Step(ship.body, 0f, Still, 0.0125f);
        float leftBehind = step.SeaAnchor.Pull;
        TestContext.Out?.WriteLine($"the ship moved {step.SeaAnchor.line * 3f:0} m with her cone left behind: {leftBehind / 1000f:0} kN on her line");
        Assert.Greater(leftBehind, 3e5f, "a cone left behind yanks her by hundreds of kilonewtons");

        step.SeaAnchor.Restore(new Vector3(stem.x, -SeaAnchor.Hang, stem.z + step.SeaAnchor.line), step.SeaAnchor.line);
        step.TakeInAnchors();
        Assert.IsFalse(step.ConeOnLine);
        Assert.IsFalse(step.SeaAnchor.Streamed);
        Assert.IsFalse(step.Anchor.Out > 0f);
        ship.body.position += new Vector3(100f, 0f, 0f);
        float most = 0f;
        for (int i = 0; i < 800; i++)
        {
            ship.Tick();
            most = Mathf.Max(most, Mathf.Max(step.SeaAnchor.Pull, step.Anchor.Pull));
        }
        Assert.AreEqual(0f, most, "taken in, nothing pulls in the next 10 s");
    }
}
