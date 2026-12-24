// The way in the island cut in two (brief 421), walked by the walker the other islands are proved with (WalkerReach, the sailor's own steps): from the beach half way through the cut up the ravine, out along the cleft onto the stone wedged over the water, and on to the top.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class CutIsleWalkedTests
{
    [Test]
    public void ABodyWithTwoHandsWalksFromTheBeachToTheStoneAndToTheTop([Values(421, 77, 5, 90210)] int seed)
    {
        var isle = new CutIsle(seed, seed * 37f % 180f);
        float reach = 60f;
        for (float s = 0f; s <= isle.ravine.Length; s += 10f) reach = Mathf.Max(reach, 60f + Mathf.Max(Mathf.Abs(isle.ravine.Along(s).x), Mathf.Abs(isle.ravine.Along(s).y)));
        var walked = WalkerReach.Of(p => isle.StandsOn(p, isle.Ground(p)), reach, new List<Vector2> { isle.BeachMiddle }, seed);
        bool At(Vector2 p)
        {
            for (int j = -3; j <= 3; j++)
                for (int i = -3; i <= 3; i++)
                    if (walked.state[Mathf.RoundToInt(p.y - walked.origin.y + j) * walked.width + Mathf.RoundToInt(p.x - walked.origin.x + i)] == WalkerReach.Reached) return true;
            return false;
        }
        var stone = new Vector2(isle.stone.x, isle.stone.z);
        TestContext.Out?.WriteLine($"{seed}: {walked.Share * 100f:0}% of the land from the beach in the cut, the stone at {isle.StandsOn(stone, isle.Ground(stone)):0} m, the top at {isle.TopAt(isle.top):0}");
        Assert.IsTrue(At(isle.BeachMiddle), "the beach");
        for (float s = 5f; s < isle.ravine.Length; s += 15f) Assert.IsTrue(At(isle.ravine.Along(s)), $"stuck {s:0} m up the ravine");
        Assert.AreEqual(isle.stoneHigh, isle.StandsOn(stone, isle.Ground(stone)), 1.2f);
        Assert.IsTrue(At(stone), "the stone is not reached");
        Assert.IsTrue(At(isle.top + isle.across * (isle.side * 30f)), "the top is not reached");
    }
}
