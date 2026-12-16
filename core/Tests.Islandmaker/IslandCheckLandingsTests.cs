// The landing check's rays (B486): a shore landable all round but for lone unlandable rays is one landing round the island, not none; two unlandable rays together still part the shore into landings.
using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class IslandCheckLandingsTests
{
    const float Shore = 100f, From = 300f;

    static int Rays => Mathf.RoundToInt(360f / IslandCheck.BearingStep);

    static float Height(Vector2 p) => p.magnitude <= Shore ? 1f : -5f;

    static List<Landing> LandingsWhereRocky(Func<int, bool> rocky)
    {
        IslandGround Ground(Vector2 p)
        {
            int ray = Mathf.RoundToInt(IslandShape.Bearing(p) / IslandCheck.BearingStep) % Rays;
            return rocky(ray) ? IslandGround.Cliff : IslandGround.Beach;
        }
        return IslandCheck.Landings(Height, Ground, From);
    }

    [Test]
    public void AShoreLandableOnAllButTwoLoneRaysHasALanding()
    {
        var landings = LandingsWhereRocky(ray => ray == 30 || ray == 67);
        Assert.AreEqual(1, landings.Count, "118 of 120 rays are landable");
        Assert.AreEqual(360f, landings[0].arc);
        foreach (var l in landings) Assert.Greater(l.shore.magnitude, Shore - IslandCheck.MarchStep * 2f);
    }

    [Test]
    public void AShoreLandableOnAllButEveryThirdRayIsOneLanding()
    {
        var landings = LandingsWhereRocky(ray => ray % 3 == 0);
        Assert.AreEqual(1, landings.Count);
        Assert.AreEqual(360f, landings[0].arc);
    }

    [Test]
    public void AShoreLandableAllRoundIsOneLandingAtNorth()
    {
        var landings = LandingsWhereRocky(_ => false);
        Assert.AreEqual(1, landings.Count);
        Assert.AreEqual(0f, landings[0].bearing);
        Assert.AreEqual(360f, landings[0].arc);
    }

    [Test]
    public void TwoRocksTogetherSplitTheShoreIntoTwoLandings()
    {
        var landings = LandingsWhereRocky(ray => ray == 10 || ray == 11 || ray == 70 || ray == 71);
        Assert.AreEqual(2, landings.Count);
    }
}
