// A sea anchor for deep water (B287): a cone on the anchor's line, paid out and hauled in by a hand as the stone is; slack it pulls nothing, dragged through the water it pulls the bow toward it by 0.5 rho Cd A u^2; in a great storm it holds the ship's bow to the sea where the stone finds no bottom, and she lives 12 minutes on it with nobody pumping (the user, 2026-11-24: some water is fine).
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

    [Test]
    public void SlackItPullsNothingDraggedItPullsTheBowTowardIt()
    {
        var d = BoatDesign.Ship;
        var cone = new SeaAnchor(d);
        var body = new PlainBody { mass = 143000f };
        cone.Restore(new Vector3(0f, -SeaAnchor.Hang, d.length * 0.5f + 10f), cone.line);
        cone.Step(body, 0f, Still, 0.0125f);
        Assert.AreEqual(0f, cone.Pull);
        cone.Restore(new Vector3(0f, -SeaAnchor.Hang, d.length * 0.5f + cone.line + 1f), cone.line);
        body.velocity = new Vector3(0f, 0f, -2f);
        cone.Step(body, 0f, Still, 0.0125f);
        float run = cone.line + 1f, u = 2f * run / Mathf.Sqrt(run * run + SeaAnchor.Hang * SeaAnchor.Hang);
        Assert.AreEqual(0.5f * SeaAnchor.WaterDensity * SeaAnchor.Drag * ShipPlan.SeaAnchorArea * u * u, cone.Pull, cone.Pull * 0.02f);
        Assert.Greater(body.Force.z, 0f);
        TestContext.Out?.WriteLine($"the ship dragging her 7 m2 cone at 2 m/s: {cone.Pull / 1000f:0.0} kN");
    }

    [Test]
    public void ABoatWithNoConeHasNone()
    {
        var cone = new SeaAnchor(BoatDesign.Raft);
        var body = new PlainBody();
        for (int i = 0; i < 100; i++) cone.Step(body, 1f, Still, 0.0125f);
        Assert.IsFalse(cone.Streamed);
    }

    [Test, Category("Long")]
    public void InAGreatStormTheConeHoldsTheShipsBowToTheSeaWhereTheStoneHoldsNothing()
    {
        var beamOn = QuickRun.Streams(3, 3, false, false);
        var stone = QuickRun.Streams(3, 3, false);
        var cone = QuickRun.Streams(3, 3, true, true, QuickRun.ShipLieSeconds, 0);
        TestContext.Out?.WriteLine(beamOn.line + "\n" + stone.line + "\n" + cone.line);
        Assert.Greater(beamOn.shipped, 1f, "beam-on she ships green water");
        Assert.IsFalse(stone.stoneHeld, "the stone in deep water");
        Assert.Greater(stone.offTheSea, 60f, "the stone: she falls off");
        Assert.Less(cone.offTheSea, 30f, "the cone: her bow to the sea");
        Assert.IsTrue(cone.Lived, "the cone: she lives 12 minutes on it with nobody pumping");
        Assert.That(cone.drift, Is.InRange(0.5f, 3f), "her drift on the cone");
    }
}
