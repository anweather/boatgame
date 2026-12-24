// A boat with no sail or oars is carried by the sea's steady currents (W18): the raft and the ship laid on a still sea in a stream down a wind belt's middle and in the channel between two islands 1 km apart drift the current's way, the channel's laid with their bows its way, each a minute after a minute to take up its speed: the ship at nearly the speed set, the raft at nearly all of it too, its damping held against the moving water (BoatStep.DampedInTheWater, the user's answer of 2026-12-21, #1524).
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class SeaCurrentDriftTests
{
    static (float carried, float along) Drift(BoatDesign d, SeaCurrents currents, Vector2 at, bool bowTheCurrentsWay = false)
    {
        var sea = new OpenSea(new SeaWaves()) { currents = new SeaCurrentWaters(currents) };
        var way = currents.At(at).normalized;
        var boat = new CoreBoat(d, sea, new Vector3(at.x, 0f, at.y), bowTheCurrentsWay ? Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg : 0f);
        boat.step.SetAll(0f);
        boat.LayOnSea();
        int minute = Mathf.RoundToInt(60f / CoreBody.PhysicsStep);
        for (int i = 0; i < minute; i++) boat.Tick();
        var from = boat.body.position;
        for (int i = 0; i < minute; i++) boat.Tick();
        var moved = boat.body.position - from;
        var flat = new Vector2(moved.x, moved.z);
        return (flat.magnitude, Vector2.Dot(flat, way));
    }

    static IEnumerable<TestCaseData> Boats()
    {
        yield return new TestCaseData("raft");
        yield return new TestCaseData("ship");
    }

    static BoatDesign Design(string name) => name == "ship" ? BoatDesign.Ship : BoatDesign.Raft;

    static float Least(string name) => name == "ship" ? 0.85f : 0.9f;

    [TestCaseSource(nameof(Boats))]
    public void ABoatWithNoSailIsCarriedByAStream(string name)
    {
        var belts = new WindBelts(1);
        var currents = new SeaCurrents(belts, new List<(Vector2, float)>());
        var at = new Vector2(0f, belts.offset + belts.Edge(0f) + belts.width * 0.5f);
        float speed = currents.At(at).magnitude;
        var (carried, along) = Drift(Design(name), currents, at);
        TestContext.Out?.WriteLine($"{name} in a stream of {speed:0.00} m/s ({speed * 60f:0} m a minute): carried {carried:0} m a minute, {along:0} m of it the stream's way");
        Assert.AreEqual(SeaCurrents.StreamSpeed, speed, 0.01f);
        Assert.Greater(along, Least(name) * speed * 60f);
        Assert.Less(carried, 1.05f * speed * 60f);
    }

    [TestCaseSource(nameof(Boats))]
    public void ABoatWithNoSailIsCarriedThroughAChannel(string name)
    {
        var belts = new WindBelts(1);
        float mid = belts.offset + belts.Edge(0f) + belts.width * 0.25f;
        var currents = new SeaCurrents(belts, new[] { (new Vector2(-1000f, mid), 500f), (new Vector2(1000f, mid), 500f) });
        var at = new Vector2(0f, mid);
        float speed = currents.At(at).magnitude;
        var (carried, along) = Drift(Design(name), currents, at, bowTheCurrentsWay: true);
        TestContext.Out?.WriteLine($"{name} in a channel 1000 m wide running {speed:0.00} m/s ({speed * 60f:0} m a minute): carried {carried:0} m a minute, {along:0} m of it the channel's way");
        Assert.Greater(speed, 1.5f);
        Assert.Greater(along, Least(name) * speed * 60f);
        Assert.Less(carried, 1.05f * speed * 60f);
    }
}
