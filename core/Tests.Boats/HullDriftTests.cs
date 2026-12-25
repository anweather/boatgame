// Each boat let go with no sail, oars or wind in the scripted run's swell with the sea's drift on (-sea-drift, B418, B419, experiment #1130): over five minutes she drifts down the swell, as flotsam does, never up it past a few metres a minute and never down it past ten (the water's own drift there is 1.5).
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.Children)]
public class HullDriftTests
{
    const float Dt = CoreBody.PhysicsStep;

    [Test, Category("Long")]
    public void NoBoatLetGoInASwellRunsAlongHerKeel([Values(0, 1, 2, 3)] int boat)
    {
        QuickRun.SwellSaid(out var w);
        w.windStrength = 0f;
        w.gusts = 0f;
        w.windToward = w.swellToward;
        var waves = new SeaWaves { drifts = true };
        waves.Build(QuickRun.Seed, w);
        var sea = new OpenSea(waves) { strength = 0f };
        var way = new Vector3(w.swellToward.x, 0f, w.swellToward.y).normalized;
        waves.Advance(0.0);
        var b = QuickRun.SeaBoat(boat, sea, Mathf.Atan2(way.x, way.z) * Mathf.Rad2Deg);
        b.wind = Vector3.zero;
        b.step.Sail.set = 0f;
        for (int s = 0; s < Mathf.RoundToInt(20f / Dt); s++) b.Tick(Dt);
        var from = b.body.position;
        for (int s = 0; s < Mathf.RoundToInt(300f / Dt); s++) b.Tick(Dt);
        float down = Vector3.Dot(b.body.position - from, way) / 5f;
        Assert.That(down, Is.InRange(-3f, 10f), $"{QuickRun.SeaBoats[boat]}: {down:0.0} m a minute down the swell");
    }
}
