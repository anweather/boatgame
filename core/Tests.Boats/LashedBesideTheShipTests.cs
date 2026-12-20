// A raft lashed alongside the ship (B521, #1443): LashPlan puts her at her own waterline, not at the ship's frame's height, so in a calm sea she floats and her beams hold, as two canoes lashed do.
using NUnit.Framework;
using UnityEngine;

public class LashedBesideTheShipTests
{
    static CoreBoat Lashed(BoatDesign keep, BoatDesign join, out CoreBoat.LashedHull hull)
    {
        var boat = new CoreBoat(keep, new OpenSea(new SeaWaves()), Vector3.zero);
        hull = boat.Lash(join, new Vector3(keep.beam, 0f, 0f), LashPlan.MostBeams);
        boat.beamStrength = LashPlan.Strength(800f, join, hull.at.x);
        boat.LayOnSea();
        for (int i = 0; i < 10f / CoreBody.PhysicsStep; i++) boat.Tick();
        return boat;
    }

    [Test]
    public void TheRaftSitsAtHerWaterlineBesideTheShip()
    {
        var at = LashPlan.Placed(BoatDesign.Ship, BoatDesign.Raft, new Vector3(5f, 0f, 0f));
        Assert.That(at.y, Is.EqualTo(LashPlan.FloatsAt(BoatDesign.Raft) - LashPlan.FloatsAt(BoatDesign.Ship)).Within(1e-4f));
        Assert.That(Mathf.Abs(at.y), Is.GreaterThan(0.5f));
    }

    [Test]
    public void ACanoeBesideACanoeStaysLevelWithHer()
    {
        Assert.That(LashPlan.Placed(BoatDesign.Canoe, BoatDesign.Canoe, new Vector3(2f, 0f, 0f)).y, Is.EqualTo(0f).Within(1e-4f));
    }

    [Test]
    public void TheRaftsBeamsHoldBesideTheShipInACalm()
    {
        var boat = Lashed(BoatDesign.Ship, BoatDesign.Raft, out var hull);
        TestContext.Out?.WriteLine($"raft at {hull.at}, strain at most {boat.mostStrain:0.00}, heel {boat.Heel:0.0} deg");
        Assert.That(boat.BeamSnapped, Is.False);
        Assert.That(boat.Heel, Is.LessThan(5f));
    }
}
