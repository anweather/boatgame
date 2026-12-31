// A big island held only round the eye (#1727), on world 1's jungle of 823 m: worked out again a square at a time, its ground is what it was when every point was kept (corners, ways they face, colours, looks, the coarse ground, the solid tiles, each square's shapes), its rocks' levels and its paths' stones the same; what is drawn round the eye is what stands there, low plants and trunks once each; the wood sounds as it did; and the vastest island, made, holds no more than its share.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the island plants' and the cliffs' switches and puts its own islands' world in place, which every island fixture reads")]
public class BigIslandTests
{
    const int Jungle = 537591792;
    internal const int Vastest = 534577152;
    const float MostHeldMB = 200f;

    IslandWorld before;
    (bool plants, bool cliffs, string folder) was;

    [SetUp]
    public void Mine()
    {
        was = (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder);
        before = IslandWorld.Use(new IslandWorld());
        IslandPlantsSwitch.On = BrokenCliffsStep.On = true;
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Walls();
    }

    [TearDown]
    public void PutBack()
    {
        MadeIslands.Stop();
        IslandWorld.Use(before);
        (IslandPlantsSwitch.On, BrokenCliffsStep.On, BrokenCliffsStep.Folder) = was;
    }

    internal static string Walls()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    internal static IslandPlan Plan(int key)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        source.Only = key;
        var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == key);
        var found = new List<IslandPlan>();
        source.In(1, placed.i, placed.j, found);
        return found[0];
    }

    static RaisedIsland Made(IslandPlan plan, bool bySquares, Predicate<RaisingStep> which)
    {
        plan.planted.bySquares = bySquares;
        var island = new RaisedIsland(plan, 1);
        foreach (var step in RaisingStep.ByMake)
            if (which(step)) step.Make(island);
        return island;
    }

    static bool Land(RaisingStep s) => s is GroundStep or BrokenCliffsStep or PalmsStep or FlaxStep or RocksStep or PathStonesStep;

    [Test]
    public void ItsGroundRocksAndStonesAreWhatTheyWereWhenAllWasKept()
    {
        var plan = Plan(Jungle);
        Assert.IsTrue(plan.planted.bySquares);
        var kept = Made(plan, false, Land);
        MadeWhole.Fill(kept);
        var big = Made(plan, true, Land);
        var (a, b) = (kept.Of<GroundStep.Made>(), big.Of<GroundStep.Made>());
        Assert.IsNull(big.verts, "a big island keeps no corners");
        Assert.IsNull(b.squares);
        for (int k = 0; k < b.points.Tiles; k++)
        {
            var tile = b.points.TileOf(k);
            Assert.IsTrue(tile.verts.AsSpan().SequenceEqual(a.tiles[k].verts), $"solid tile {k}");
            Assert.IsTrue(tile.tris.AsSpan().SequenceEqual(a.tiles[k].tris), $"solid tile {k}");
        }
        var squares = Enumerable.Range(0, b.points.Squares).Select(b.points.SquareOf).Where(s => s != null).ToList();
        Assert.AreEqual(a.squares.Count, squares.Count);
        MadeWhole.Fill(big);
        for (int s = 0; s < squares.Count; s += 7)
            for (int l = 0; l < squares[s].of.levels.Count; l++)
            {
                var (one, other) = (a.squares[s].levels[l], squares[s].of.levels[l]);
                Assert.IsTrue(one.tris.AsSpan().SequenceEqual(other.tris), $"square {s}, level {l}");
                Assert.IsTrue(one.corners.Select(c => kept.verts[c]).SequenceEqual(other.corners.Select(c => squares[s].points[c].position)), $"square {s}, level {l}");
            }
        Same(kept.heights, big.heights, "heights");
        Same(kept.verts, big.verts, "corners");
        Same(kept.normals, big.normals, "ways");
        Same(kept.colors, big.colors, "colours");
        Same(kept.colorBytes, big.colorBytes, "the grass's colours");
        Same(kept.looks, big.looks, "looks");
        Same(kept.overs, big.overs, "looks over them");
        Same(a.tris, b.tris, "triangles");
        Same(a.farVerts, b.farVerts, "the coarse ground");
        Same(a.farNormals, b.farNormals, "the coarse ground's ways");
        Same(a.farColors, b.farColors, "the coarse ground's colours");
        Same(a.farLooks, b.farLooks, "the coarse ground's looks");
        Same(a.farTris, b.farTris, "the coarse ground's triangles");
        var (rocks, squared) = (kept.Of<RocksStep.Made>().cut, big.Of<RocksStep.Made>().cut);
        Assert.AreEqual(rocks.Count, squared.Count);
        for (int k = 0; k < rocks.Count; k++) Same(rocks[k].levels[0].verts, squared[k].levels[0].verts, $"rocks {k}");
        Assert.AreEqual(kept.Of<PathStonesStep.Made>().pieces.Sum(p => p.levels[0].verts.Length), big.Of<PathStonesStep.Made>().pieces.Sum(p => p.levels[0].verts.Length));
    }

    static void Same<T>(T[] a, T[] b, string what) where T : struct => Assert.IsTrue(MemoryMarshal.AsBytes(a.AsSpan()).SequenceEqual(MemoryMarshal.AsBytes(b.AsSpan())), what);

    [Test]
    public void RoundTheEyeStandsAllThatStandsThere()
    {
        var island = Made(Plan(Jungle), true, _ => true);
        var g = island.Of<IslandPlantsStep.Made>();
        var landing = island.plan.planted.rounds[0].at;
        var stones = island.Of<PathStonesStep.Made>().near;
        g.lowNear.Look(landing, true);
        g.trunksNear.Look(landing, true);
        stones.Look(landing, true);
        var drawn = new Dictionary<Vector3, int>();
        void Count(IslandPlantStand.Laid laid)
        {
            foreach (var m in laid.patches.SelectMany(p => p.kinds.Values).SelectMany(x => x))
            {
                var at = new Vector3(m.m03, m.m13, m.m23) - island.Centre;
                if ((new Vector2(at.x, at.z) - landing).magnitude < 480f) drawn[Rounded(at)] = drawn.TryGetValue(Rounded(at), out int n) ? n + 1 : 1;
            }
        }
        Count(g.laid);
        while (g.lowNear.Arrived(out _, out var low))
            if (low != null) Count(low.laid);
        var wanted = IslandPlantsStep.Whole(island).Where(p => (p.Local - landing).magnitude < 480f).GroupBy(p => Rounded(p.at)).ToDictionary(x => x.Key, x => x.Count());
        TestContext.Out?.WriteLine($"{wanted.Values.Sum()} plants within 480 m of the landing");
        Assert.Greater(wanted.Count, 5000);
        Assert.AreEqual(wanted.Values.Sum(), drawn.Values.Sum());
        var solid = new HashSet<Vector3>();
        while (g.trunksNear.Arrived(out _, out var trunks))
            foreach (var t in trunks ?? new List<PlantedPiece>()) Assert.IsTrue(solid.Add(t.at));
        Assert.IsTrue(g.tall.Where(t => (t.Local - landing).magnitude < IslandPlantsStep.TrunksWithin).All(t => solid.Contains(t.at)));
        int laid = 0;
        while (stones.Arrived(out _, out var piece)) laid += piece?.levels[0].tris.Length ?? 0;
        Assert.Greater(laid, 0, "stones on the path from the landing");
    }

    static Vector3 Rounded(Vector3 at) => new(Mathf.Round(at.x * 20f), 0f, Mathf.Round(at.z * 20f));

    [Test]
    public void TheWoodSoundsAsItDid()
    {
        var island = Made(Plan(Jungle), true, _ => true);
        var g = island.Of<IslandPlantsStep.Made>();
        var whole = WoodVoices.From(IslandPlantsStep.Whole(island));
        var at = g.tall[g.tall.Count / 2].Local;
        g.lowNear.Look(at, true);
        while (g.lowNear.Arrived(out var square, out var low)) g.wood.Beside(square.x, square.z, low?.wood);
        for (int k = 0; k < 40; k++)
        {
            var ear = at + new Vector2(Mathf.Cos(k), Mathf.Sin(k)) * (k * 9f);
            var (then, now) = (new WoodVoices.Heard[WoodVoices.Count], new WoodVoices.Heard[WoodVoices.Count]);
            whole.At(ear, 7f, then);
            g.wood.At(ear, 7f, now);
            for (int v = 0; v < WoodVoices.Count; v++) Assert.AreEqual(then[v].loud, now[v].loud, 1e-3f, $"voice {v} at {ear}");
        }
    }

    [Test, Category("Long")]
    public void TheVastestIslandIsHeldInItsShare()
    {
        long from = GC.GetTotalMemory(true), with = WithTheVastest(out int trunks), without = GC.GetTotalMemory(true);
        float held = (with - without) / 1e6f;
        TestContext.Out?.WriteLine($"{held:0} MB held, {trunks} trunks; {(without - from) / 1e6f:0} MB stay with the {Environment.ProcessorCount} threads that made it");
        Assert.Greater(held, 50f);
        Assert.Less(held, MostHeldMB);
    }

    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.NoInlining)]
    static long WithTheVastest(out int trunks)
    {
        var island = Made(Plan(Vastest), true, _ => true);
        (island.Of<BrokenCliffsStep.Made>().rock as ILooksAgain)?.LookAgain();
        trunks = island.Of<IslandPlantsStep.Made>().tall.Count;
        long with = GC.GetTotalMemory(true);
        GC.KeepAlive(island);
        MadeIslands.Stop();
        IslandWorld.Use(new IslandWorld());
        return with;
    }
}
