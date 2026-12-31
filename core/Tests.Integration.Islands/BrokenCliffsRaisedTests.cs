using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// Islands raised with their cliffs broken (#1660, -broken-cliffs) as the game makes them, all but the drawing: the hole left out of the ground near and far, what grows and lies there on the new top, the birds on the new ledges, the far island's outline no farther from the near skin's than it is from today's cliffs, and nothing of it with the switch off.
[TestFixture(false), TestFixture(true), NonParallelizable, Property("Alone", "turns the broken cliffs on for every island made while it runs, and puts its own islands' world in place")]
public class BrokenCliffsRaisedTests
{
    static readonly Dictionary<string, RaisedIsland> raised = new();
    readonly bool inLayers;
    IslandWorld before;
    System.Action asWere;

    public BrokenCliffsRaisedTests(bool inLayers) => this.inLayers = inLayers;

    static string Folder()
    {
        for (var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory); d != null; d = d.Parent)
        {
            var at = Path.Combine(d.FullName, "unity", "Assets", "StreamingAssets", WallSets.FolderName);
            if (Directory.Exists(at)) return at;
        }
        throw new DirectoryNotFoundException(WallSets.FolderName);
    }

    [OneTimeSetUp]
    public void On()
    {
        var (works, ground, areas, fine, reach) = (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf);
        asWere = () => (IslandPlan.VillageWorks, IslandPlan.VillageGroundOf, IslandPlan.FineAreasOf, IslandPlan.VillageWorksDrawnFine, IslandPlan.VillageReachOf) = (works, ground, areas, fine, reach);
        before = IslandWorld.Use(new IslandWorld());
        HomeVillageLaid.Fill();
        CliffsAnswered.Fill();
        BrokenCliffsStep.Folder = Folder();
        BrokenCliffsStep.On = true;
        CliffLayersSwitch.On = inLayers;
    }

    [OneTimeTearDown]
    public void AsItWas()
    {
        CliffLayersSwitch.On = false;
        BrokenCliffsStep.On = false;
        BrokenCliffsStep.Folder = null;
        CliffsHanded.AnsweredBy(null);
        IslandWorld.Use(before);
        asWere();
        raised.Clear();
    }

    static IslandPlan Plan(int key)
    {
        var source = MadeIslands.Use(IslandWorld.Current);
        var p = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(q => q.key == key);
        source.Only = key;
        var found = new List<IslandPlan>();
        source.In(1, p.i, p.j, found);
        return found[0];
    }

    static BrokenCliffs Cliffs(BrokenCliffsStep.Made g) => ((IslandCliffs)g.rock).cliffs;

    static IEnumerable<BrokenCliffsStep.Handed> At(BrokenCliffsStep.Made g, int level) => Whole(g).Where(p => p.key.level == level);

    static IEnumerable<BrokenCliffsStep.Handed> Whole(BrokenCliffsStep.Made g) => g.kept.Concat(g.later.Whole());

    static RaisedIsland Raised(string which)
    {
        if (raised.TryGetValue(which, out var had)) return had;
        var island = new RaisedIsland(which == "home" ? IslandPlan.Home(1) : Plan(int.Parse(which)), 1);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        MadeWhole.Fill(island);
        var g = island.Of<BrokenCliffsStep.Made>();
        long bytes = Whole(g).Sum(p => (long)p.Bytes) + g.cores.Sum(c => (long)c.Bytes), solids = At(g, 1).Sum(p => 12L * p.solid.at.Length + 2L * p.solid.tris.Length);
        TestContext.Out.WriteLine($"{which}: {Cliffs(g).holes} squares of ground left out, {At(g, 0).Count()} chunks at 4 m, {At(g, 1).Count()} at 2 m, {bytes / 1e6:0.0} MB drawn and {solids / 1e6:0.0} MB solid kept");
        return raised[which] = island;
    }

    const string Jungle = "537591792";

    [TestCase("home")]
    [TestCase(Jungle)]
    public void TheGroundLeavesOutTheHoleNearAndFar(string which)
    {
        var island = Raised(which);
        var ground = island.Of<GroundStep.Made>();
        var cliffs = Cliffs(island.Of<BrokenCliffsStep.Made>());
        Assert.IsTrue(island.plan.Broken);
        Assert.Greater(cliffs.holes, 1000);
        float shut = island.step * 0.02f;
        bool InHole(Vector3 a, Vector3 b, Vector3 c)
        {
            var m = (a + b + c) / 3f;
            return cliffs.InHole(m.x, m.z) && cliffs.InHole(m.x + shut, m.z + shut);
        }
        for (int t = 0; t < ground.tris.Length; t += 3) Assert.IsFalse(InHole(island.verts[ground.tris[t]], island.verts[ground.tris[t + 1]], island.verts[ground.tris[t + 2]]));
        for (int t = 0; t < ground.farTris.Length; t += 3) Assert.IsFalse(InHole(ground.farVerts[ground.farTris[t]], ground.farVerts[ground.farTris[t + 1]], ground.farVerts[ground.farTris[t + 2]]));
        int both = 0;
        if (island.fine != null)
            for (int j = 0; j < island.n - 1; j++)
                for (int i = 0; i < island.n - 1; i++)
                    if (island.fine.Holds(i, j) && cliffs.hole[j * (island.n - 1) + i]) both++;
        Assert.Zero(both, "squares taken by the village's fine ground and by the broken rock");
        Assert.AreEqual(ground.farVerts.Length, ground.farNormals.Length);
        Assert.AreEqual(ground.farVerts.Length, ground.farColors.Length);
        if (island.plan.made != null) Assert.AreEqual(ground.farVerts.Length, ground.farLooks.Length);
    }

    [TestCase("home")]
    [TestCase(Jungle)]
    public void EveryFaceSeenFromTheSeaLiesInAChunk(string which)
    {
        var island = Raised(which);
        var g = island.Of<BrokenCliffsStep.Made>();
        var seen = new BrokenCliffs.Seen();
        int met = 0;
        float half = island.plan.half;
        for (int k = 0; k < 4000; k++)
        {
            float a = Seeded.Unit(k, 1, 16602) * Mathf.PI * 2f, side = (Seeded.Unit(k, 2, 16602) - 0.5f) * half, up = Seeded.Unit(k, 3, 16602) * 60f + 1f;
            var way = new Vector3(-Mathf.Cos(a), 0f, -Mathf.Sin(a));
            var at = new Vector3(-way.x * half - way.z * side, up, -way.z * half + way.x * side);
            float far = 0f;
            bool rock = false;
            for (; far < 2f * half && !rock; far += 0.5f)
            {
                var p = at + way * far;
                rock = Mathf.Abs(p.x) < half && Mathf.Abs(p.z) < half && p.y < Cliffs(g).Ground(p.x, p.z) && Cliffs(g).At(p, seen, out _) != RockSide.Air;
            }
            var hit = at + way * (far - 0.5f);
            if (!rock || !Cliffs(g).InHole(hit.x, hit.z)) continue;
            met++;
            for (int level = 0; level < CliffKey.Levels; level++)
            {
                float size = BrokenSkin.Size(CliffKey.CellOf(level));
                var key = new CliffKey(level, Mathf.FloorToInt(hit.x / size), Mathf.FloorToInt(hit.y / size), Mathf.FloorToInt(hit.z / size));
                Assert.IsTrue(g.stream.Listed(key), $"rock at {hit} under ground {Cliffs(g).Ground(hit.x, hit.z):0} m up lies in no {key.Cell} m chunk");
            }
        }
        TestContext.Out.WriteLine($"{which}: {met} faces met from the sea");
        Assert.Greater(met, 200);
    }

    [TestCase("home")]
    [TestCase(Jungle)]
    public void WhatGrowsAndLiesOnBrokenGroundIsOnItsTop(string which)
    {
        var island = Raised(which);
        var cliffs = Cliffs(island.Of<BrokenCliffsStep.Made>());
        var plants = island.Of<PlantsStep.Made>();
        var at = plants.beach.Select(p => p.at).Concat(plants.inland.Select(p => p.at)).Concat(plants.flora.Select(p => p.at)).ToList();
        int moved = 0;
        foreach (var p in at)
        {
            if (!cliffs.Changed(p.x, p.z)) continue;
            moved++;
            Assert.Less(Mathf.Abs(p.y - cliffs.TopAt(p.x, p.z)), 1.2f, $"a plant at {p}, the rock's top {cliffs.TopAt(p.x, p.z)}");
        }
        foreach (var r in island.Of<RocksStep.Made>().rocks.rocks) Assert.IsFalse(cliffs.Changed(r.at.x, r.at.z), $"an old rock at {r.at} on broken ground");
        int trees = 0, fell = 0, leans = 0;
        float off = 0f;
        foreach (var t in island.Of<BrokenCliffsStep.Made>().trees ?? new List<ForestTrees.Tree>())
        {
            var way = (t.tip - t.foot).normalized;
            if (way.y < 0.8f && t.kind != ForestTrees.Kind.Windfall)
            {
                fell++;
                Assert.Less(Mathf.Abs(t.foot.y - Mathf.Max(BrokenCliffsStep.FellNoLowerThan, cliffs.TopAt(t.Local.x, t.Local.y) + 0.3f)), 0.05f, $"a fallen tree at {t.foot} lies on the stones");
                continue;
            }
            if (!cliffs.InHole(t.Local.x, t.Local.y)) continue;
            trees++;
            if (way.y < 0.999f) leans++;
            float top = cliffs.TopAt(t.Local.x, t.Local.y);
            off = Mathf.Max(off, Mathf.Min(Mathf.Abs(top - t.foot.y), Mathf.Abs(top - cliffs.Drawn(t.Local.x, t.Local.y))));
        }
        foreach (var p in island.Of<PalmsStep.Made>().palms) Assert.IsFalse(cliffs.Changed(p.Foot.x, p.Foot.y) && Mathf.Abs(cliffs.TopAt(p.Foot.x, p.Foot.y) - cliffs.Drawn(p.Foot.x, p.Foot.y)) > 0.3f, "a palm's ground was cut away");
        TestContext.Out.WriteLine($"{which}: {at.Count} plants, {moved} of them on broken ground; {trees} trees by the cliffs, {leans} leaning, {fell} fallen, off their ground by {off:0.00} m at most");
        Assert.Less(off, 0.31f);
    }

    [Test]
    public void FallenStoneInAGullyIsAStairAndNoHill()
    {
        var rock = Cliffs(Raised(Jungle).Of<BrokenCliffsStep.Made>()).Worked();
        var stone = new Dictionary<(int x, int z), float>();
        for (int k = 0; 2 * k < rock.wedged.Length; k++) stone[(rock.wedged[2 * k], rock.wedged[2 * k + 1])] = rock.wedges[2 * k + 1] - rock.wedges[2 * k];
        Assert.Greater(stone.Count, 100);
        while (stone.Count > 0)
        {
            var from = stone.Keys.First();
            var heap = new Stack<(int x, int z)>(new[] { from });
            float much = 0f;
            while (heap.TryPop(out var at))
            {
                if (!stone.Remove(at, out float high)) continue;
                much += high;
                for (int d = 0; d < 9; d++) heap.Push((at.x + d % 3 - 1, at.z + d / 3 - 1));
            }
            Assert.Less(much, MostStone, $"cubic metres of stone in one heap from {from}");
        }
    }

    const float MostStone = 2000f;

    [Test]
    public void TheBirdsSitOnTheNewLedges()
    {
        var island = Raised(Jungle);
        var cliffs = Cliffs(island.Of<BrokenCliffsStep.Made>());
        var colonies = new List<Colony>();
        Colony.Make(island.plan, colonies);
        int sitting = 0, ledges = 0;
        foreach (var c in colonies)
            for (int b = 0; b < c.count; b++)
            {
                var now = c.At(b, 0f, 100.0, 0f);
                if (!now.perched) continue;
                sitting++;
                float x = now.at.x - island.plan.centre.x, z = now.at.z - island.plan.centre.y;
                float off = float.MaxValue;
                for (int k = 0; k < 5; k++) off = Mathf.Min(off, Mathf.Abs(now.at.y - Mathf.Max(0.4f, island.plan.Standing(new Vector2(now.at.x + (k == 1 ? OnTheLip : k == 2 ? -OnTheLip : 0f), now.at.z + (k == 3 ? OnTheLip : k == 4 ? -OnTheLip : 0f))))));
                Assert.Less(off, 0.5f, $"a {c.kind.name} sits {off:0.0} m off the ground under it");
                if (cliffs.Changed(x, z)) ledges++;
            }
        TestContext.Out.WriteLine($"{colonies.Count} colonies, {sitting} birds sitting, {ledges} on broken rock");
        Assert.Greater(sitting, 0);
    }

    const float OnTheLip = 0.02f;
    const int Columns = 1400;
    const float Wide = 1.05f, PixelAt1080 = 0.00097f;

    static float[] Outline(Vector3 eye, Vector3 middle, IEnumerable<(Vector3 a, Vector3 b)> edges)
    {
        var top = new float[Columns];
        for (int k = 0; k < Columns; k++) top[k] = float.MinValue;
        Vector3 ahead = new Vector3(middle.x - eye.x, 0f, middle.z - eye.z).normalized, right = new(ahead.z, 0f, -ahead.x);
        (float u, float v) Seen(Vector3 p)
        {
            var d = p - eye;
            float z = Mathf.Max(1f, Vector3.Dot(d, ahead));
            return ((Vector3.Dot(d, right) / z / Wide + 0.5f) * Columns, d.y / z);
        }
        foreach (var (a, b) in edges)
        {
            var (u0, v0) = Seen(a);
            var (u1, v1) = Seen(b);
            if (u0 > u1) (u0, v0, u1, v1) = (u1, v1, u0, v0);
            for (int k = Mathf.Max(0, Mathf.CeilToInt(u0)); k <= Mathf.Min(Columns - 1, Mathf.FloorToInt(u1)); k++)
                top[k] = Mathf.Max(top[k], u1 - u0 < 1e-4f ? Mathf.Max(v0, v1) : Mathf.Lerp(v0, v1, (k - u0) / (u1 - u0)));
        }
        return top;
    }

    static IEnumerable<(Vector3, Vector3)> Edges(IReadOnlyList<Vector3> at, IReadOnlyList<int> tris)
    {
        for (int t = 0; t < tris.Count; t += 3)
        {
            yield return (at[tris[t]], at[tris[t + 1]]);
            yield return (at[tris[t + 1]], at[tris[t + 2]]);
            yield return (at[tris[t + 2]], at[tris[t]]);
        }
    }

    static (float mean, float most20th) Apart(float[] a, float[] b)
    {
        var all = new List<float>();
        for (int k = 0; k < a.Length; k++)
            if (a[k] > 0.002f || b[k] > 0.002f) all.Add(Mathf.Abs(Mathf.Max(0f, a[k]) - Mathf.Max(0f, b[k])) / PixelAt1080);
        all.Sort();
        return all.Count == 0 ? (0f, 0f) : (all.Average(), all[all.Count * 19 / 20]);
    }

    [TestCase(Jungle)]
    public void TheIslandKeepsItsOutlineFromOneToTwelveKilometres(string which)
    {
        var island = Raised(which);
        var g = island.Of<BrokenCliffsStep.Made>();
        var ground = island.Of<GroundStep.Made>();
        PlanFacesFilled.Fill();
        var seen = new IslandSeen(island.plan);
        ForestFar.Shape Far() => ForestFar.Lay(seen, IslandFar.StepFor(seen), new List<ForestFar.Top>(), (p, local, up, top, rock, ashore, level) => default, IslandFar.DryFrom);
        var far = Far();
        var near = new List<(Vector3, Vector3)>(Edges(ground.farVerts, ground.farTris));
        foreach (var c in At(g, 0))
        {
            near.AddRange(Edges(c.rock.corners.Select(x => x.at).ToArray(), c.rock.tris.Select(t => (int)t).ToArray()));
            if (c.Turfed) near.AddRange(Edges((c.turf?.Select(x => x.position) ?? c.madeTurf.Select(x => x.position)).ToArray(), c.turfTris.Select(t => (int)t).ToArray()));
        }
        var middling = new List<(Vector3, Vector3)>(Edges(ground.farVerts, ground.farTris));
        foreach (var c in At(g, 1))
        {
            middling.AddRange(Edges(c.rock.corners.Select(x => x.at).ToArray(), c.rock.tris.Select(t => (int)t).ToArray()));
            if (c.Turfed) middling.AddRange(Edges((c.turf?.Select(x => x.position) ?? c.madeTurf.Select(x => x.position)).ToArray(), c.turfTris.Select(t => (int)t).ToArray()));
        }
        var old = Edges(island.verts, GroundTiles.Grid(island.n, island.n)).ToList();
        foreach (float away in new[] { 1000f, 2000f, 2500f, 4000f, 8000f, 12000f })
        {
            float handed = 0f, handed20 = 0f, today = 0f, today20 = 0f, finer = 0f, finer20 = 0f;
            for (int w = 0; w < 6; w++)
            {
                var eye = new Vector3(Mathf.Cos(w * 1.0472f) * away, 3f, Mathf.Sin(w * 1.0472f) * away);
                float[] skin = Outline(eye, Vector3.zero, near), shape = Outline(eye, Vector3.zero, Edges(far.verts, far.tris)), was = Outline(eye, Vector3.zero, old), fine = Outline(eye, Vector3.zero, middling);
                (float mean, float most) = Apart(skin, shape);
                (handed, handed20) = (Mathf.Max(handed, mean), Mathf.Max(handed20, most));
                (mean, most) = Apart(was, shape);
                (today, today20) = (Mathf.Max(today, mean), Mathf.Max(today20, most));
                (mean, most) = Apart(skin, fine);
                (finer, finer20) = (Mathf.Max(finer, mean), Mathf.Max(finer20, most));
            }
            TestContext.Out.WriteLine($"{away / 1000f:0.0} km: the far shape and the near skin {handed:0.00} pixels apart on average, {handed20:0.0} at the worst twentieth (today's cliffs {today:0.00} and {today20:0.0}); the 4 m skin and the 2 m {finer:0.00} and {finer20:0.0}");
            if (away < 2000f) continue;
            Assert.Less(handed, today + 0.95f, $"at {away} m");
            Assert.Less(handed20, today20 + 5.6f, $"at {away} m");
        }
    }

    [TestCase(Jungle)]
    public void AWalkAlongTheFootAsksOnePieceOfWorkAFrame(string which)
    {
        var island = Raised(which);
        var g = island.Of<BrokenCliffsStep.Made>();
        var stream = new CliffStream(g.rock.Chunks);
        foreach (var key in stream.Coarsest) stream.Standing(key);
        foreach (var key in stream.Feet) stream.Standing(key);
        var middle = stream.Feet.OrderByDescending(k => k.y).First().Middle;
        List<CliffKey> on = new(), off = new();
        var making = new Queue<(int ready, CliffKey key)>();
        var baking = new Queue<(int ready, CliffKey key)>();
        var bytes = new Dictionary<CliffKey, int>();
        int frames = 60 * 60, idle = 0, held = 0;
        long most = 0;
        for (int f = 0; f < frames; f++)
        {
            var eye = middle + new Vector3(Mathf.Sin(f * 0.0009f) * 120f, 0f, f * 0.07f - 120f);
            eye.y = Mathf.Max(0f, Cliffs(g).TopAt(eye.x, eye.z)) + 1.7f;
            stream.Look(eye);
            while (stream.Asks(out var key)) making.Enqueue((f + 6, key));
            var job = stream.Next();
            if (job.work == CliffWork.Nothing) idle++;
            else stream.Did(job, on, off);
            if (job.work == CliffWork.Lay) baking.Enqueue((f + 2, job.key));
            while (baking.Count > 0 && baking.Peek().ready <= f) stream.Baked(baking.Dequeue().key);
            while (making.Count > 0 && making.Peek().ready <= f)
            {
                var key = making.Dequeue().key;
                if (!bytes.ContainsKey(key)) bytes[key] = 0;
                stream.Made(key, false);
            }
            held = Mathf.Max(held, stream.Held - stream.Coarsest.Count - stream.Feet.Count);
        }
        var some = bytes.Keys.Where((_, k) => k % 6 == 0).ToList();
        var made = new BrokenCliffsStep.Handed[some.Count];
        LowWork.For(0, some.Count, k => made[k] = BrokenCliffsStep.Work(island.plan, g.rock, some[k]));
        most = made.Max(m => (long)m.Bytes);
        double each = made.Average(m => (double)m.Bytes);
        TestContext.Out.WriteLine($"a minute's walk, {frames * 0.07f:0} m: {bytes.Count} chunks made, {frames - idle} of {frames} frames with a piece of work, {held} chunks held at most ({held * each / 1e6:0.0} MB); a chunk {each / 1024:0} KB, the most {most / 1024} KB; the most made with the island {g.kept.Max(p => p.Bytes) / 1024} KB");
        Assert.Less(most, MostBytesAFrame);
        Assert.Less(Whole(g).Max(p => p.Bytes), 2 * MostBytesAFrame);
        Assert.Greater(idle, frames / 4);
    }

    const int MostBytesAFrame = 320 * 1024;

    [Test]
    public void NothingOfItWithTheSwitchOff()
    {
        BrokenCliffsStep.On = false;
        try
        {
            var plan = IslandPlan.Wreck(1);
            var island = new RaisedIsland(plan, 1);
            foreach (var step in RaisingStep.ByMake) step.Make(island);
            Assert.IsNull(island.Of<BrokenCliffsStep.Made>().rock);
            Assert.IsFalse(plan.Broken);
        }
        finally { BrokenCliffsStep.On = true; }
    }
}
