// The way in the ring with one gap (brief 440), walked by the walker the other islands are proved with (WalkerReach, the sailor's own steps): from the landing in the lagoon under the overhang to the wall with the boats, and up the slope into the notch of the low rim, from where one sees both seas.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class RingIsleWalkedTests
{
    [Test]
    public void ABodyWithTwoHandsWalksFromTheLandingToTheWallAndUpIntoTheNotch([Values(440, 77, 5, 90210)] int seed)
    {
        var isle = new RingIsle(seed, seed == 440 ? 280f : seed * 37f % 360f);
        float reach = 60f;
        for (float s = 0f; s <= isle.way.Length; s += 10f) reach = Mathf.Max(reach, 50f + Mathf.Max(Mathf.Abs(isle.way.Along(s).x), Mathf.Abs(isle.way.Along(s).y)));
        var walked = WalkerReach.Of(p => isle.way.Near(p).off < 90f ? isle.StandsOn(p, isle.Ground(p)) : -20f, reach, new List<Vector2> { isle.landing }, seed);
        bool At(Vector2 p)
        {
            for (int j = -2; j <= 2; j++)
                for (int i = -2; i <= 2; i++)
                    if (walked.state[Mathf.RoundToInt(p.y - walked.origin.y + j) * walked.width + Mathf.RoundToInt(p.x - walked.origin.x + i)] == WalkerReach.Reached) return true;
            return false;
        }
        TestContext.Out?.WriteLine($"{seed}: {walked.Share * 100f:0}% of the land from the landing, the notch at {isle.StandsOn(isle.col, isle.Ground(isle.col)):0} m");
        for (float s = 2f; s < isle.way.Length - 12f; s += 12f) Assert.IsTrue(At(isle.way.Along(s)), $"stuck {s:0} m up the way of {isle.way.Length:0}");
        Assert.IsTrue(At(isle.col), "the notch is not reached");
        var wall = isle.shelter.front + isle.shelter.in_ * (RingShelter.RoomDeep - 2.2f);
        Assert.IsTrue(At(wall), "the wall with the boats is not reached");
        var eye = new Vector3(isle.col.x, isle.StandsOn(isle.col, isle.Ground(isle.col)) + 1.6f, isle.col.y);
        bool Sees(float to)
        {
            for (float b = isle.colBearing - 14f; b <= isle.colBearing + 14f; b += 1f)
            {
                var sea = IslandShape.Compass(b) * to;
                float t = 0f;
                while (t < 1f && isle.Rock(Vector3.Lerp(eye, new Vector3(sea.x, 0f, sea.y), t)) < 0f) t += 0.004f;
                if (t >= 1f) return true;
            }
            return false;
        }
        Assert.IsTrue(Sees(400f), "the lagoon is not seen from the notch");
        Assert.IsTrue(Sees(isle.ShoreAt(isle.colBearing) + 700f), "the open sea is not seen from the notch");
    }
}
