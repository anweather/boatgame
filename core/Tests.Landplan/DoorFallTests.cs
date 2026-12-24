using System;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The Evening Door's fall in its place (#1707), on the rock as the game reads it: the water comes down from the lip into its pool in the time a drop takes; the wall beside it is the ring's rock from the pool's shelf to over the edge, with no ground of the island's standing in it; the way goes in on the bay's side, behind the water and out again with no high step, dry of strands and with room overhead; and the pool is held on every side but where its stream leaves.
public class DoorFallTests
{
    static readonly Lazy<(DoorRock rock, EveningDoorIsle isle, DoorCliffs cliffs, FallingWater water)> laid = new(Lay);

    static (DoorRock, EveningDoorIsle, DoorCliffs, FallingWater) Lay()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string At() => Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", EveningDoorHanded.FolderName);
        while (!Directory.Exists(At())) d = d.Parent;
        var rock = DoorRock.Read(At());
        var isle = EveningDoorHanded.Read(At(), rock);
        int n = new IslandPlan { half = EveningDoorPlace.Half }.GridPoints(out float step);
        var heights = new float[n * n];
        for (int k = 0; k < heights.Length; k++) heights[k] = isle.Height(new Vector2(k % n * step - EveningDoorPlace.Half, k / n * step - EveningDoorPlace.Half));
        var cliffs = new DoorCliffs(rock, heights, n, step, EveningDoorPlace.Half);
        return (rock, isle, cliffs, FallingWater.Of(DoorFallWater.Place(), cliffs.TopAt));
    }

    [Test]
    public void TheWaterComesDownIntoItsPool()
    {
        var w = laid.Value.water;
        TestContext.Out.WriteLine($"{w.strands.Count} strands land at {w.lands}, {w.seconds:0.0} s in the air, struck {w.struck.Count} times; triangles {w.falling.tris.Count / 3}, {w.mist.tris.Count / 3} of mist, {w.pool.tris.Count / 3} of water");
        Assert.That(w.strands.Count, Is.GreaterThan(FallingWater.Strands(DoorFallWater.Flow) * 3 / 4));
        Assert.That(DoorFall.ToPool(new Vector2(w.lands.x, w.lands.z)), Is.LessThan(-3f));
        Assert.That(w.strands.Average(s => s[^1].free), Is.InRange(2.8f, 4f), "some sixty metres clear");
        Assert.That(w.struck.Count, Is.GreaterThan(5), "it strikes the shelf under the lip");
    }

    [Test]
    public void TheWallBesideItIsTheRingsRock()
    {
        var (_, isle, cliffs, _) = laid.Value;
        int all = 0, ground = 0;
        for (float u = -20f; u <= 20f; u += 1f)
            for (float s = -24f; s <= 26f; s += 1f)
            {
                var p = new Vector2(DoorFall.Edge.x, DoorFall.Edge.z) + DoorFall.Across * u + DoorFall.Out * s;
                float top = cliffs.TopAt(p.x, p.y);
                if (top < DoorFall.Floor + 5f) continue;
                all++;
                if (cliffs.Drawn(p.x, p.y) > top - 0.05f && !cliffs.InHole(p.x, p.y)) ground++;
            }
        TestContext.Out.WriteLine($"the island's own ground stands out of the wall at {ground} of {all} places");
        Assert.That(ground, Is.LessThan(all / 50));
    }

    [Test]
    public void OneWalksInBehindTheWaterAndOutAgain()
    {
        var (_, _, cliffs, water) = laid.Value;
        float last = float.NaN, worst = 0f, low = 99f;
        int behind = 0;
        for (int k = 1; k < DoorFall.Way.Length; k++)
        {
            var a = DoorFall.Way[k - 1];
            var b = DoorFall.Way[k];
            for (float t = 0f; t < 1f; t += 0.4f / (b - a).magnitude)
            {
                var p = Vector2.Lerp(a, b, t);
                float y = cliffs.TopAt(p.x, p.y, DoorFall.Floor + 3f);
                if (!float.IsNaN(last)) worst = Mathf.Max(worst, Mathf.Abs(y - last));
                last = y;
                low = Mathf.Min(low, y);
                if (DoorFall.Along(p).y > 1f) continue;
                behind++;
                for (float up = 0.5f; up <= 1.9f; up += 0.35f) Assert.That(cliffs.TopAt(p.x, p.y, y + up), Is.LessThan(y + 0.4f), $"room over the way at {p}");
                Assert.That(water.WetAt(new Vector3(p.x, y + 1.2f, p.y), Vector2.zero), Is.LessThan(1f), "one stands behind the water, not in it");
            }
        }
        TestContext.Out.WriteLine($"the way: the highest step in 0.4 m {worst:0.00} m, its lowest place {low:0.0} m, {behind} places of it behind the edge");
        Assert.That(worst, Is.LessThan(0.75f));
        Assert.That(low, Is.GreaterThan(DoorFall.PoolLevel - 0.2f), "no deeper than an ankle where it passes the pool");
        Assert.That(behind, Is.GreaterThan(8));
    }

    [Test]
    public void ThePoolIsHeldOnEverySide()
    {
        var (_, _, cliffs, _) = laid.Value;
        for (int k = 0; k < 90; k++)
        {
            var way = new Vector2(Mathf.Cos(k * 4f * Mathf.Deg2Rad), Mathf.Sin(k * 4f * Mathf.Deg2Rad));
            var from = (DoorFall.LandsAt + DoorFall.PoolMiddle) * 0.5f;
            float most = 0f, r = 0f;
            for (; r < 40f && DoorFall.ToPool(from + way * r) < 5f; r += 0.5f)
                if (DoorFall.ToPool(from + way * r) > 0f) most = Mathf.Max(most, cliffs.TopAt(from.x + way.x * r, from.y + way.y * r));
            if (DoorFall.ToOutlet(from + way * r) < 7f) continue;
            Assert.That(most, Is.GreaterThan(DoorFall.PoolLevel), $"the rim toward {way}");
        }
    }
}
