// The fjord test ground (C143's biome grounds): its walls rise hundreds of metres straight out of water at the water level, a U in section; the hanging valley's floor hangs some 200 m over the fjord and ends in a notch its stream cut, the fall dropping from it to a fan; scree cones lie at the angle of repose under their couloirs, their blocks largest at the toe; the delta at the head is flat with a site for a quarter by the water; birch and heather grow only where the slope eases low down; nothing evenly spaced, the same every time, and the ground goes on past the edges.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class FjordGroundTests
{
    static readonly FjordGroundScatter scatter = FjordGroundScatter.Make();

    [Test]
    public void TheWallsRiseHundredsOfMetresStraightOutOfTheWaterAsAU()
    {
        float lowest = float.MaxValue, steepest = float.MaxValue, lowerSum = 0f, upperSum = 0f;
        int sections = 0;
        for (float z = 60f; z <= 480f; z += 30f)
        {
            float axis = FjordGround.Along(FjordGround.Axis, z);
            if (z <= 400f) Assert.Less(FjordGround.Height(axis, z), FjordGround.Water - 30f, $"deep water in the middle at {z}, short of the delta's front");
            foreach (int side in new[] { -1, 1 })
            {
                if (side > 0 && Mathf.Abs(z - FjordGround.HangingZ(FjordGround.LipX)) < 110f) continue;
                float rim = 0f;
                var at = new Dictionary<float, float>();
                for (float d = 0f; d < 420f; d += 1f)
                {
                    float h = FjordGround.Height(axis + side * d, z);
                    rim = Mathf.Max(rim, h);
                    foreach (float band in new[] { 0f, 100f, 180f, 280f })
                        if (!at.ContainsKey(band) && h >= band) at[band] = d;
                }
                lowest = Mathf.Min(lowest, rim);
                float lower = 100f / (at[100f] - at[0f]), upper = 100f / (at[280f] - at[180f]);
                steepest = Mathf.Min(steepest, upper);
                lowerSum += lower;
                upperSum += upper;
                sections++;
            }
        }
        TestContext.Out?.WriteLine($"the lowest rim over the fjord {lowest:0} m; the wall's mean slope from the water to 100 m {lowerSum / sections:0.00}, from 180 to 280 m {upperSum / sections:0.00}, the least of those {steepest:0.00}");
        Assert.Greater(lowest, 280f, "walls hundreds of metres high, so they feel huge");
        Assert.Greater(upperSum / sections, 1.6f, "steep: about 60 degrees high on the wall");
        Assert.Greater(upperSum / sections, lowerSum / sections, "a U: steeper higher up, easing to its foot");
        Assert.Greater(steepest, 1.8f, "no section slumps to a hillside");
    }

    [Test]
    public void TheWaterSitsAtTheWaterLevelAndTheRiverRunsAtItToTheSea()
    {
        var line = FjordGround.RiverLine;
        int points = 0;
        for (int i = 0; i < line.Length; i++)
        {
            var p = line[i];
            if (p.x < 0f || p.y < 0f || p.x > FjordGround.Size || p.y > FjordGround.Size) continue;
            points++;
            Assert.Less(FjordGround.Height(p.x, p.y), FjordGround.Water - 0.5f, $"the river's bed under the water at {p}");
        }
        Assert.Greater(points, 20);
        Assert.AreEqual(FjordCover.Water, FjordGround.Cover(400f, 300f));
    }

    [Test]
    public void TheHangingValleyHangsOverTheFjordAndEndsInANotchWithItsFall()
    {
        var top = FjordGround.FallTop;
        var foot = FjordGround.FallFoot;
        float lip = FjordGround.Height(top.x, top.y);
        float floor = 0f;
        int n = 0;
        foreach (var p in FjordGround.HangingStream)
        {
            if (p.x - top.x < 120f || p.x > FjordGround.Size) continue;
            floor += FjordGround.Height(p.x, p.y);
            n++;
        }
        floor /= n;
        float beside = 0.5f * (FjordGround.Height(top.x + 20f, top.y + 30f) + FjordGround.Height(top.x + 20f, top.y - 30f));
        TestContext.Out?.WriteLine($"the lip {lip:0} m at {top}, the valley's floor {floor:0} m, beside the notch {beside:0} m, the fall's foot {FjordGround.Height(foot.x, foot.y):0} m at {foot}, the fan's top {FjordGround.FanTop:0} m");
        Assert.Greater(lip, 170f, "the valley hangs high over the fjord");
        Assert.Less(FjordGround.Height(foot.x, foot.y), 30f, "the fall drops nearly to the water");
        Assert.Greater(lip - FjordGround.Height(foot.x, foot.y), 150f);
        Assert.Less(Vector2.Distance(top, foot), 140f, "a fall, not a long slope");
        Assert.Greater(floor, lip - 5f, "the floor above the notch is the valley's, the lip cut down into it");
        Assert.Greater(beside, lip + 8f, "a notch: the lip's ground stands lower than beside it");
        Assert.AreEqual(FjordForm.Fan, FjordGround.Form(foot.x - 30f, foot.y));
        Assert.Less(FjordGround.Height(foot.x - 30f, foot.y), FjordGround.FanTop, "the fan falls away from the fall's foot");
    }

    [Test]
    public void ScreeConesLieAtTheAngleOfReposeUnderTheirCouloirsAndTheirToesEase()
    {
        Assert.GreaterOrEqual(FjordGround.Cones.Length, 10);
        float apexSlopes = 0f, toeSlopes = 0f;
        int scree = 0, samples = 0;
        foreach (var c in FjordGround.Cones)
        {
            float a = AlongCone(c, 0.2f), b = AlongCone(c, 0.85f);
            apexSlopes += a;
            toeSlopes += b;
            var mid = c.apex + c.down * c.toe * 0.4f;
            for (int k = -3; k <= 3; k++)
            {
                var q = mid + new Vector2(-c.down.y, c.down.x) * k * 2f;
                samples++;
                if (FjordGround.Cover(q.x, q.y) == FjordCover.Scree) scree++;
            }
            var up = c.couloir[c.couloir.Length / 2];
            Assert.Greater(FjordGround.Height(up.x, up.y), c.top, "its couloir comes down from above it");
        }
        apexSlopes /= FjordGround.Cones.Length;
        toeSlopes /= FjordGround.Cones.Length;
        TestContext.Out?.WriteLine($"{FjordGround.Cones.Length} cones; the mean slope near the apex {apexSlopes:0.00}, near the toe {toeSlopes:0.00}; scree {scree} of {samples} samples on their upper flanks");
        Assert.That(apexSlopes, Is.InRange(0.55f, 0.95f), "near the angle of repose, 30 to 40 degrees");
        Assert.Less(toeSlopes, apexSlopes - 0.1f, "concave: the toe eases");
        Assert.Greater(scree, samples * 0.6f);
    }

    [Test]
    public void BlocksOnTheConesAreLargestAtTheToe()
    {
        float nearSum = 0f, farSum = 0f;
        int near = 0, far = 0;
        foreach (var s in scatter.stones)
        {
            if (FjordGroundScatter.RunOut(s.at.x, s.at.z, out float share) <= 0f) continue;
            if (share < 0.35f) { nearSum += s.size; near++; }
            else if (share > 0.8f) { farSum += s.size; far++; }
        }
        TestContext.Out?.WriteLine($"blocks near the apexes {near}, mean {nearSum / near:0.00} m; at the toes {far}, mean {farSum / far:0.00} m");
        Assert.Greater(near, 200);
        Assert.Greater(far, 200);
        Assert.Greater(farSum / far, 1.6f * nearSum / near);
    }

    [Test]
    public void TheDeltaHoldsASiteForAQuarterFlatAndByTheWater()
    {
        var site = FjordGround.Site;
        float middle = FjordGround.Height(site.x, site.y), most = 0f, steepest = 0f, water = float.MaxValue;
        for (float dx = -FjordGround.SiteRadius; dx <= FjordGround.SiteRadius; dx += 1f)
            for (float dz = -FjordGround.SiteRadius; dz <= FjordGround.SiteRadius; dz += 1f)
            {
                if (dx * dx + dz * dz > FjordGround.SiteRadius * FjordGround.SiteRadius) continue;
                float x = site.x + dx, z = site.y + dz;
                most = Mathf.Max(most, Mathf.Abs(FjordGround.Height(x, z) - middle));
                steepest = Mathf.Max(steepest, FjordGround.Slope(x, z));
                Assert.AreEqual(FjordForm.Plain, FjordGround.Form(x, z));
            }
        for (float a = 0f; a < 360f; a += 5f)
            for (float r = FjordGround.SiteRadius; r < 120f; r += 1f)
            {
                float x = site.x + r * Mathf.Cos(a * Mathf.Deg2Rad), z = site.y + r * Mathf.Sin(a * Mathf.Deg2Rad);
                if (FjordGround.Height(x, z) < FjordGround.Water)
                {
                    water = Mathf.Min(water, r - FjordGround.SiteRadius);
                    break;
                }
            }
        TestContext.Out?.WriteLine($"the site {2f * FjordGround.SiteRadius:0} m across at {middle:0.00} m: within {most:0.00} m of its middle, steepest {steepest:0.000}, the water {water:0} m from its edge");
        Assert.GreaterOrEqual(2f * FjordGround.SiteRadius, 24f);
        Assert.Greater(middle, FjordGround.Water + 0.8f, "dry");
        Assert.Less(most, 0.5f);
        Assert.Less(steepest, 0.1f, "near-flat: no more than 1 in 10 anywhere on it");
        Assert.Less(water, 30f, "by the water");
    }

    [Test]
    public void BirchAndHeatherGrowOnlyWhereTheSlopeEasesLowDown()
    {
        Assert.Greater(scatter.trees.Count, 300);
        foreach (var t in scatter.trees)
        {
            Assert.Less(t.at.y, 230f);
            Assert.Greater(t.at.y, FjordGround.Water + 1f);
            Assert.Less(FjordGround.Slope(t.at.x, t.at.z), 0.76f);
            var cover = FjordGround.Cover(t.at.x, t.at.z);
            Assert.That(cover, Is.AnyOf(FjordCover.Grass, FjordCover.Heather, FjordCover.Moss), $"a birch on {cover}");
        }
        var kinds = new Dictionary<FjordPlantKind, int>();
        foreach (var p in scatter.plants)
        {
            Assert.Greater(p.at.y, FjordGround.Water - 0.1f, "nothing grows under the water");
            kinds[p.kind] = kinds.TryGetValue(p.kind, out int k) ? k + 1 : 1;
        }
        TestContext.Out?.WriteLine($"{scatter.trees.Count} birches, {scatter.stones.Count} stones; plants: {string.Join(", ", kinds)}");
        Assert.Greater(kinds[FjordPlantKind.Heather], 5000);
        Assert.Greater(kinds[FjordPlantKind.Rush], 300);
        Assert.Greater(kinds[FjordPlantKind.Fern], 300);
    }

    [Test]
    public void NothingIsEvenlySpacedAndItIsTheSameEveryTime()
    {
        var gaps = new List<float>();
        var trees = scatter.trees;
        for (int i = 0; i < trees.Count; i++)
        {
            float best = float.MaxValue;
            for (int j = 0; j < trees.Count; j++)
                if (j != i) best = Mathf.Min(best, Vector2.Distance(new Vector2(trees[i].at.x, trees[i].at.z), new Vector2(trees[j].at.x, trees[j].at.z)));
            gaps.Add(best);
        }
        float mean = 0f, squares = 0f;
        foreach (var g in gaps) mean += g;
        mean /= gaps.Count;
        foreach (var g in gaps) squares += (g - mean) * (g - mean);
        float spread = Mathf.Sqrt(squares / gaps.Count) / mean;
        TestContext.Out?.WriteLine($"a birch's nearest neighbour {mean:0.0} m on average, spread {spread:0.00} of it");
        Assert.Greater(spread, 0.3f, "clumps and gaps, not a grid");
        var again = FjordGroundScatter.Make();
        Assert.AreEqual(scatter.trees.Count, again.trees.Count);
        Assert.AreEqual(scatter.stones.Count, again.stones.Count);
        Assert.AreEqual(scatter.plants.Count, again.plants.Count);
        Assert.AreEqual(scatter.stones[scatter.stones.Count / 2].at, again.stones[again.stones.Count / 2].at);
    }

    [Test]
    public void TheGroundGoesOnPastItsEdges()
    {
        for (float t = 0f; t <= FjordGround.Size; t += 50f)
        {
            Assert.AreEqual(FjordGround.Height(-0.5f, t), FjordGround.Height(0.5f, t), 2.5f, $"the west edge at {t}");
            Assert.AreEqual(FjordGround.Height(t, -0.5f), FjordGround.Height(t, 0.5f), 2.5f, $"the south edge at {t}");
            Assert.AreEqual(FjordGround.Height(t, FjordGround.Size - 0.5f), FjordGround.Height(t, FjordGround.Size + 0.5f), 2.5f, $"the north edge at {t}");
        }
        Assert.Greater(FjordGround.Height(-150f, 300f), 300f, "the west wall goes on");
        Assert.Less(FjordGround.Height(FjordGround.Along(FjordGround.Axis, -200f), -200f), FjordGround.Water - 20f, "the fjord goes on south");
        Assert.AreEqual(FjordGround.Height(-200f, 300f), FjordGround.Shape(-200f, 300f, out _), 0.01f, "past the grid the ground is its own shape");
    }

    static float AlongCone(FjordCone c, float share)
    {
        var p = c.apex + c.down * c.toe * share;
        var q = p + c.down * 4f;
        return (FjordGround.Height(p.x, p.y) - FjordGround.Height(q.x, q.y)) / 4f;
    }
}
