// The way made out of a crater (brief 708, BrokenCliffsCrater), on a made-up volcano whose inner wall nobody climbs: whoever swims in its lake is held until the rock has looked again, then one ledge leads from the water over the rim, no step of it higher than a stair, its foot seen from the lake; and a hollow one walks out of gets none.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CraterWayTests
{
    const int N = 160;
    const float Step = 2f, Half = 159f, Rim = 90f, Lake = 74f, High = 46f, HeldLeast = 150f;

    static BrokenCliffs Volcano(float gentleSide)
    {
        var heights = new float[N * N];
        for (int k = 0; k < heights.Length; k++)
        {
            var at = new Vector2(k % N * Step - Half, k / N * Step - Half);
            float r = at.magnitude, wall = Mathf.Lerp(-8f, High, Mathf.Clamp01((r - Lake) / (Rim - Lake)));
            float outside = High - (r - Rim) * 1.05f;
            heights[k] = Mathf.Max(-12f, Mathf.Min(wall, outside));
            if (at.x > 0f && Mathf.Abs(at.y) < gentleSide) heights[k] = Mathf.Min(heights[k], 1f);
        }
        return new BrokenCliffs(heights, N, Step, Half, 708, WallSets.Of(CliffHeadland.Folder, "basalt"), new List<KeptRound>(), default, LayerPage.BasaltFlows.WithoutColumns);
    }

    static WalkedColumns Walked(BrokenCliffs of)
    {
        var a = new WalkedColumns.Asked { cell = 0.5f, lo = Vector2.one * -(Half - 4f), hi = Vector2.one * (Half - 4f), ground = (x, z) => of.InHole(x, z) ? float.NaN : of.Drawn(x, z), water = (_, _) => 0f };
        var chunks = BrokenSkin.Chunks(of, 1f);
        var solids = new WalkedColumns.Solid[chunks.Count];
        LowWork.For(0, chunks.Count, k =>
        {
            var (at, tris) = CliffPiece.Underfoot(of, new CliffKey(CliffKey.Near, chunks[k].x, chunks[k].y, chunks[k].z));
            solids[k] = new WalkedColumns.Solid("rock", tris.Length);
            solids[k].Mesh(at, tris);
        });
        a.solids.AddRange(solids);
        return new WalkedColumns(a);
    }

    static float Largest(BrokenCliffs of)
    {
        var places = Walked(of).Places();
        foreach (var h in places.Take(3)) TestContext.Out?.WriteLine($"{h.area} m2, {h.lo} to {h.hi}, {h.short_} short");
        return places.Select(h => h.area).DefaultIfEmpty(0f).Max();
    }

    [Test]
    public void ALedgeLeadsFromTheLakeOverTheRim()
    {
        var of = Volcano(0f);
        Assert.That(Largest(of), Is.GreaterThan(1000f), "the crater holds before");
        of.LookAgain();
        Assert.That(Largest(of), Is.LessThan(HeldLeast));
        var way = of.WaysOut[0];
        Assert.That(way[^1].y, Is.LessThan(2f), "it begins at the water");
        Assert.That(way[0].y, Is.GreaterThan(6f), "and ends high up");
        for (int k = 1; k < way.Count; k++) Assert.That(Mathf.Abs(way[k].y - way[k - 1].y), Is.LessThanOrEqualTo(0.5f));
        Assert.That(way.Count(p => Seen(of, new Vector3(0f, 1.4f, 0f), p + Vector3.up * 0.5f)), Is.GreaterThan(way.Count / 3), "one sees it from the middle of the lake");
    }

    static bool Seen(BrokenCliffs of, Vector3 eye, Vector3 at)
    {
        int parts = Mathf.CeilToInt((at - eye).magnitude);
        for (int k = 1; k < parts - 1; k++)
        {
            var p = Vector3.Lerp(eye, at, k / (float)parts);
            if (of.TopAt(p.x, p.z) > p.y) return false;
        }
        return true;
    }

    [Test]
    public void ACraterWithABrokenSideGetsNone()
    {
        var of = Volcano(12f);
        of.LookAgain();
        Assert.That(of.WaysOut, Is.Empty);
    }

    [Test]
    public void EveryBlockStoneFellIntoIsListed()
    {
        var of = Volcano(0f);
        var rock = new IslandCliffs(of, UnderTheSea(new CliffChunks(of)));
        rock.LookAgain();
        foreach (var p in of.WaysOut[0])
            for (int level = CliffKey.Coarsest; level < CliffKey.Levels; level++)
            {
                float size = new CliffKey(level, 0, 0, 0).Size;
                var key = new CliffKey(level, Mathf.FloorToInt(p.x / size), Mathf.FloorToInt((p.y - 0.3f) / size), Mathf.FloorToInt(p.z / size));
                Assert.That(rock.Chunks.Listed(key), $"{key}, the ledge at {p}");
            }
    }

    static int[] UnderTheSea(CliffChunks all)
    {
        var told = new List<int>();
        for (int level = CliffKey.Coarsest; level < CliffKey.Levels; level++)
        {
            var low = all.At(level).Where(key => key.y < 0).ToList();
            told.Add(low.Count);
            told.AddRange(low.SelectMany(key => new[] { key.x, key.y, key.z }));
        }
        return told.ToArray();
    }

    [Test]
    public void TheLedgeIsOneAndIsWalkedByItself()
    {
        var of = Volcano(0f);
        of.LookAgain();
        Assert.That(of.WaysOut.Count, Is.EqualTo(1));
        Assert.That(LedgeWalk.Walked(Walked(of).asked, of.WaysOut[0]));
    }

    [Test]
    public void AWayThatIsBrokenOffIsNotWalked()
    {
        var way = Enumerable.Range(0, 30).Select(k => new Vector3(0f, 0.5f * (29 - k), k)).ToList();
        Assert.That(LedgeWalk.Walked(Stairs(way, _ => true), way));
        Assert.That(LedgeWalk.Walked(Stairs(way, p => p.z < 12f || p.z > 16f), way), Is.False);
    }

    static WalkedColumns.Asked Stairs(List<Vector3> way, System.Func<Vector3, bool> there)
    {
        var steps = new WalkedColumns.Solid("rock");
        foreach (var p in way.Where(there)) steps.Box(p - Vector3.up, new Vector3(3f, 2f, 1f), Quaternion.identity);
        var a = new WalkedColumns.Asked();
        a.solids.Add(steps);
        return a;
    }

    [Test]
    public void KeptAndReadBackTheLedgeIsTheSame()
    {
        var of = Volcano(0f);
        of.LookAgain();
        var told = of.Worked();
        var way = of.WaysOut[0];
        var again = new WedgedStones(told.wedged, told.wedges);
        Assert.That(way.Count(p => again.HighAt(p.x, p.z) > p.y - 0.6f), Is.GreaterThan(way.Count / 3));
    }
}
