// Where the pool under a fall has cut the slope beside the stream above it, that stream's water does not stand over the cut (728): deep water lies only in a stream's bed or in a pool, never metres of it beside a fall with nothing to hold it, where one swam in, dropped out of its side and did not come up again.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class WaterByAFallTests
{
    const float High = 20f, Drop = 3f, Shallow = 0.6f, Round = 9f, Apart = 0.25f;

    static RiverLand Land(int seed)
    {
        static float Ground(Vector2 p) => High + 1f - 0.01f * p.y - Drop * Mathf.SmoothStep(0f, 1f, p.y / 3f);
        var asked = new List<RiverAsked>();
        for (int k = -4; k <= 4; k++) asked.Add(new RiverAsked(0f, 14f * k, High - 0.14f * k - (k > 0 ? Drop : 0f), 1.2f, 0f, false, k == 0 ? Drop : 0f));
        var course = new RiverCourse("made up", seed, asked) { plain = true, walled = true };
        var land = new RiverLand(seed, Ground, new List<RiverCourse> { course }, new List<RiverStill>());
        RiverRules.WithFalls(land, course);
        return land;
    }

    static bool InABed(RiverLand land, Vector2 p) => land.Beside(p, 0, out var place) && Mathf.Abs(place.aside) < place.step.half || land.stills.Exists(s => s.Out(p) < 0f);

    [Test]
    public void NoDeepWaterStandsBesideAFallWithNothingToHoldIt([Values(1, 2, 3, 4, 5, 6)] int seed)
    {
        var land = Land(seed);
        var fall = land.courses[0].falls[0];
        float worst = 0f;
        var at = Vector2.zero;
        for (float z = -Round; z <= Round; z += Apart)
            for (float x = -Round; x <= Round; x += Apart)
            {
                var p = fall.at + new Vector2(x, z);
                if (InABed(land, p) || !RiverWading.At(land, new Vector3(p.x, 0f, p.y), out float level, out _)) continue;
                float deep = level - land.At(p).ground;
                if (deep > worst) (worst, at) = (deep, p - fall.at);
            }
        Assert.That(worst, Is.LessThan(Shallow), $"deep water at {at} from the lip");
    }

    [Test]
    public void TheStreamAndThePoolKeepTheirWater([Values(1, 2, 3)] int seed)
    {
        var land = Land(seed);
        var fall = land.courses[0].falls[0];
        Assert.That(land.At(fall.at - fall.way * 4f).Deep, Is.GreaterThan(0.1f));
        Assert.That(land.At(land.stills[0].at).level, Is.EqualTo(land.stills[0].level).Within(0.05f));
        Assert.That(land.At(land.stills[0].at).Deep, Is.GreaterThan(0.3f));
    }
}
