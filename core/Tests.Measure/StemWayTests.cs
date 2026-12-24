// The way up an island on a stem (brief 420) by the walker the other islands are proved with (WalkerReach.Steps, the sailor's own steps): from the shingle where the raft lands, round the shaft, out into the wood and to the edge of the hole, dry-footed, with room for a body all the way and no drop.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class StemWayTests
{
    const float Pace = 0.25f, Tall = 1.8f, Shoulders = 0.3f;

    static List<Vector3> Walked(StemIsle isle)
    {
        var line = new List<Vector3>();
        for (int k = 2; k < isle.way.Count; k++) line.Add(isle.way[k]);
        for (int k = 1; k < isle.trail.Count; k++) line.Add(new Vector3(isle.trail[k].x, float.NaN, isle.trail[k].y));
        var spot = isle.Spot;
        line.Add(new Vector3(spot.x, float.NaN, spot.z));
        var at = line[0];
        at.y = isle.FloorAt(new Vector2(at.x, at.z), at.y + 1.2f);
        var gone = new List<Vector3> { at };
        foreach (var to in line.Skip(1))
            while (true)
            {
                var off = new Vector3(to.x - at.x, 0f, to.z - at.z);
                if (off.magnitude < 0.01f) break;
                var step = off.normalized * Mathf.Min(Pace, off.magnitude);
                float floor = isle.FloorAt(new Vector2(at.x + step.x, at.z + step.z), at.y + 1f);
                Assert.IsTrue(WalkerReach.Steps(at.y, floor, step.magnitude), $"a step of {floor - at.y:0.00} m up at {at}");
                Assert.Less(at.y - floor, 1f, $"a drop at {at}");
                at = new Vector3(at.x + step.x, floor, at.z + step.z);
                gone.Add(at);
            }
        return gone;
    }

    [Test]
    public void ABodyGoesFromTheLandingRoundTheShaftToTheHole([Values(1, 7, 12, 420, 90210)] int seed)
    {
        var isle = new StemIsle(seed);
        var gone = Walked(isle);
        foreach (var at in gone)
        {
            Assert.Greater(at.y, 0.4f, $"wet feet at {at}");
            for (float y = 0.6f; y <= Tall; y += 0.4f)
                for (int k = 0; k < 4; k++)
                {
                    var p = at + new Vector3(k == 0 ? Shoulders : k == 1 ? -Shoulders : 0f, y, k == 2 ? Shoulders : k == 3 ? -Shoulders : 0f);
                    Assert.Less(isle.Rock(p), 0.05f, $"no room for a body at {at}, {y:0.0} m up");
                }
        }
        float climbed = gone[^1].y - gone[0].y, far = gone.Zip(gone.Skip(1), (a, b) => (b - a).magnitude).Sum();
        TestContext.Out?.WriteLine($"{seed}: {far:0} m on foot, {climbed:0} m up");
        Assert.Greater(climbed, 80f);
        Assert.Less((gone[^1] - isle.Spot).magnitude, 1f);
    }
}
