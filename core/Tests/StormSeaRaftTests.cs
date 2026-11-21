// The raft rides the biggest great storm's 10 m sea (B141): laid on the sea at the heart of the stormy seas' and the open sea's biggest storm (GreatStormTests), one aboard holding on, for two minutes, it heaves with the sea and is neither thrown off it nor driven under, as on B107's lower sea there.
using NUnit.Framework;
using UnityEngine;

public class StormSeaRaftTests
{
    sealed class Holding : ICrew
    {
        public Vector3 Place { get; set; }
        public bool HasTiller { get; set; }
        public float Steer { get; set; }
        public float Throttle => 0f;
        public float OarPort => 0f;
        public float OarStarboard => 0f;
        public bool Bailing => false;
        public float Anchoring => 0f;
        public float High => BoatWeight.CrewHigh;
    }

    static (float heave, float heel, float flung, float under, float wettest, bool whole) Ride(SeaWaves waves)
    {
        waves.Advance(0.0);
        var boat = new CoreBoat(BoatDesign.Raft, new OpenSea(waves), Vector3.zero);
        boat.crew.Add(new Holding { Place = Vector3.zero });
        boat.LayOnSea();
        float low = float.MaxValue, high = float.MinValue, heel = 0f, flung = 0f, under = 0f, wettest = 0f;
        bool whole = true;
        float afloat = boat.water.Afloat(boat.body.mass);
        for (int i = 0; i < 80 * 120; i++)
        {
            boat.Tick();
            var p = boat.body.position;
            if (float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z)) { whole = false; break; }
            float sea = waves.Sample(new Vector2(p.x, p.z)).height;
            low = Mathf.Min(low, p.y);
            high = Mathf.Max(high, p.y);
            heel = Mathf.Max(heel, boat.Heel);
            flung = Mathf.Max(flung, p.y - afloat - sea);
            under = Mathf.Max(under, sea + afloat - p.y);
            wettest = Mathf.Max(wettest, boat.water.Submerged);
        }
        return (high - low, heel, flung, under, wettest, whole);
    }

    [TestCase("seas", Category = "Long")]
    [TestCase("seasout", Category = "Long")]
    public void TheRaftRidesATenMetreSea(string name)
    {
        var (before, now) = GreatStormTests.BiggestSeas(name);
        var b = Ride(before);
        var n = Ride(now);
        TestContext.Out?.WriteLine($"{name}: the raft, one aboard holding on, 2 min on B107's sea ({before.SignificantHeight:0.00} m): heaving {b.heave:0.0} m top to bottom, heeled at most {b.heel:0} deg, at most {b.flung:0.00} m over where it floats, {b.under:0.00} m under, at most {b.wettest:0.00} of its hull under; on the sea now ({now.SignificantHeight:0.00} m): {n.heave:0.0} m, {n.heel:0} deg, {n.flung:0.00} m over, {n.under:0.00} m under, {n.wettest:0.00} under");
        Assert.True(n.whole, $"{name}: the raft's sums stay numbers");
        Assert.Greater(now.SignificantHeight, before.SignificantHeight, $"{name}: the sea now is the higher");
        Assert.Greater(n.heave, 0.8f * now.SignificantHeight, $"{name}: it heaves with the sea");
        Assert.Less(n.flung, 3f, $"{name}: not thrown off the sea");
        Assert.Less(n.under, 3f, $"{name}: not driven under it");
    }
}
