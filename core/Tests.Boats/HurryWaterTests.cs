using NUnit.Framework;
using UnityEngine;

// Water aboard stops a hurried passage by what the hull holds (B351): the raft holds none and keeps the least, the canoe's fiftieth is under it, the ship's is a fiftieth of her hold, far more than a bucket or two.
public class HurryWaterTests
{
    static float Hold(BoatDesign d) => new Bilge(d, new CoreBoat(d, new OpenSea(new SeaWaves()), Vector3.zero).water).Hold;

    [Test]
    public void TheHurryStopsForWaterAboardByWhatEachHullHolds()
    {
        float raft = Hold(BoatDesign.Raft), canoe = Hold(BoatDesign.Canoe), ship = Hold(BoatDesign.Ship);
        foreach (var (name, hold) in new[] { ("raft", raft), ("canoe", canoe), ("ship", ship) })
            TestContext.Out?.WriteLine($"{name}: holds {hold:0.000} m3 before she floats awash; the hurry stops at {Hurry.WaterTroubles(hold):0.000} m3 aboard ({Hurry.WaterTroubles(hold) / Bilge.Bucket:0.0} buckets, {Hurry.WaterTroubles(hold) * 1025f:0} kg)");
        Assert.AreEqual(0f, raft);
        Assert.AreEqual(Hurry.WaterAt, Hurry.WaterTroubles(raft));
        Assert.AreEqual(Hurry.WaterAt, Hurry.WaterTroubles(canoe));
        Assert.Greater(ship, canoe);
        Assert.AreEqual(ship * Hurry.WaterShare, Hurry.WaterTroubles(ship), 1e-4f);
        Assert.Greater(Hurry.WaterTroubles(ship), 10f * Hurry.WaterAt, "a bucket or two aboard the ship does not stop her hurry");
        Assert.Less(Hurry.WaterTroubles(ship), 0.1f * ship, "under the tenth her crew keeps her under when bailing");
    }
}
