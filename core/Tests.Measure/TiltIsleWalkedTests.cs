// The way up the tilted island (brief 441), walked by the walker the other islands are proved with (WalkerReach, the sailor's own steps): from the beach up the meadow to the lip, and into the fold where the stream runs.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class TiltIsleWalkedTests
{
    [Test]
    public void ABodyWithTwoHandsWalksFromTheBeachToTheLip([Values(441, 78, 5, 90210)] int seed)
    {
        var isle = new TiltIsle(seed);
        var walked = WalkerReach.Of(p => isle.StandsOn(p, isle.Ground(p)), isle.reach, new List<Vector2> { isle.landing + new Vector2(-12f, 0f) }, seed);
        bool At(Vector2 p)
        {
            for (int j = -2; j <= 2; j++)
                for (int i = -2; i <= 2; i++)
                    if (walked.state[Mathf.RoundToInt(p.y - walked.origin.y + j) * walked.width + Mathf.RoundToInt(p.x - walked.origin.x + i)] == WalkerReach.Reached) return true;
            return false;
        }
        TestContext.Out?.WriteLine($"{seed}: {walked.Share * 100f:0}% of the land from the beach, {isle.way.Length:0} m to the lip at {isle.lipHigh:0} m");
        for (float s = 15f; s < isle.way.Length; s += 15f) Assert.IsTrue(At(isle.way.Along(s)), $"stuck {s:0} m up the meadow");
        Assert.IsTrue(At(isle.lip - isle.lipOut * 1.2f), "the lip is not reached");
        Assert.IsTrue(At(isle.stream.Along(0.5f * isle.stream.Length)), "the fold is not reached");
    }
}
