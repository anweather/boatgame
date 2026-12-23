// The landing check's rays (B486): a shore landable all round but for lone unlandable rays is one landing round the island, not none; two unlandable rays together still part the shore into landings; and every landable ray lies in a landing's arc however the unlandable ones fall, a lone landable ray just past a lone unlandable one too.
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

    static bool Covered(List<Landing> landings, int ray)
    {
        foreach (var l in landings)
            if (l.arc >= 360f || Mathf.Abs(Mathf.DeltaAngle(ray * IslandCheck.BearingStep, l.bearing)) <= l.arc * 0.5f + IslandCheck.BearingStep) return true;
        return false;
    }

    [Test]
    public void EveryLandableRayLiesInALanding()
    {
        var patterns = new Func<int, bool>[]
        {
            ray => ray == 30 || ray == 67,
            ray => ray % 2 == 0,
            ray => ray % 3 == 0,
            ray => ray == 10 || ray == 12 || ray == 13 || ray == 50 || ray == 51,
            ray => ray >= 40 && ray < 80 && ray % 2 == 1,
            ray => (ray * 7) % 11 < 3,
        };
        for (int k = 0; k < patterns.Length; k++)
        {
            var rocky = patterns[k];
            var landings = LandingsWhereRocky(rocky);
            for (int ray = 0; ray < Rays; ray++)
                if (!rocky(ray)) Assert.IsTrue(Covered(landings, ray), $"pattern {k}: ray {ray} is landable but in no landing");
        }
    }

    [Test]
    public void TwoRocksTogetherSplitTheShoreIntoTwoLandings()
    {
        var landings = LandingsWhereRocky(ray => ray == 10 || ray == 11 || ray == 70 || ray == 71);
        Assert.AreEqual(2, landings.Count);
    }

    static bool Lands(Func<float, float> bed, IslandGround ground = IslandGround.Beach) =>
        IslandCheck.Landable(p => bed(p.magnitude), _ => ground, Vector2.up, From, out _);

    static float Beach(float out1) => out1 < Shore ? (Shore - out1) * 0.1f : -(out1 - Shore) * 0.1f;

    [Test]
    public void ABoatLandsOnAGentleBeachAndOnARoadToTheWaterButNotOnRock()
    {
        Assert.IsTrue(IslandCheck.Landable(p => Beach(p.magnitude), _ => IslandGround.Beach, Vector2.up, From, out var shore));
        Assert.AreEqual(Shore, shore.magnitude, IslandCheck.MarchStep, "where the water meets the sand");
        Assert.IsTrue(Lands(Beach, IslandGround.Road));
        Assert.IsFalse(Lands(Beach, IslandGround.Cliff));
    }

    [Test]
    public void AReefFarOutShutsABeachUntilAGapIsDeepEnoughForABoat()
    {
        float Reef(float r, float over) => r > 200f && r < 215f ? -over : Beach(r);
        Assert.IsFalse(Lands(r => Reef(r, 0.4f)), "aground on the reef");
        Assert.IsFalse(Lands(r => Reef(r, 0.7f)), "a boat draws more than that");
        Assert.IsTrue(Lands(r => Reef(r, 1f)), "over the reef");
        Assert.IsTrue(Lands(r => r > 110f && r < 120f ? -0.3f : Beach(r)), "shoal water on the last stretch is a beach's own");
    }

    [Test]
    public void NoLandingUnderACliffOrOnASandbarWithSeaBehindIt()
    {
        Assert.IsFalse(Lands(r => r < Shore ? (Shore - r) * 0.5f : Beach(r)), "five metres up ten metres in is no beach");
        Assert.IsFalse(Lands(r => r < Shore - 6f ? -1f : Beach(r)), "a bar with the sea behind it");
        Assert.IsFalse(Lands(_ => -5f), "no land at all");
    }
}
