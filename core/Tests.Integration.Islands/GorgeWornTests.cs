// The worn gorge of the made island nearest home (#203): a body walks from the sea to the pool, behind the falls and up the wall to the bridge on the rock as it stands; the pools are deep enough to fall and swim in; the bend hides the falls until it is passed, and from the bridge the lip and the pool are in sight; the ground meets the island's own at its edge; every machine cuts the same rock; and off, nothing of it is made.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class GorgeWornTests
{
    const int Nearest = 537460770;

    static RaisedIsland island;
    static GorgeRock rock;

    static RaisedIsland Raised(bool worn)
    {
        GorgesAnswered.Fill();
        GorgeSwitch.On = worn;
        try
        {
            var placed = IslandLayout.All(1, IslandWorld.Current.HandMade(1)).First(p => p.key == Nearest);
            var source = MadeIslands.Use();
            source.Only = Nearest;
            var into = new List<IslandPlan>();
            source.In(1, placed.i, placed.j, into);
            var made = new RaisedIsland(into[0], 1);
            foreach (var step in RaisingStep.ByMake)
                if (step is GroundStep or GorgeRaisingStep) step.Make(made);
            return made;
        }
        finally
        {
            GorgeSwitch.On = false;
        }
    }

    [OneTimeSetUp]
    public void Raise()
    {
        island = Raised(true);
        rock = JoinedRock.GorgeIn(island.Of<BrokenCliffsStep.Made>().rock);
    }

    [OneTimeTearDown]
    public void LetGo()
    {
        IslandWorld.Current.Source = null;
        GorgeHeard.Forget(GorgeRaisingStep.KeyOf(island));
        (island, rock) = (null, null);
    }

    static void Walk(string what, IEnumerable<Vector2> way, float from, float steepest = 1.5f)
    {
        float y = from, worst = 0f;
        var was = way.First();
        y = rock.TopAt(was.x, was.y, y + 1.5f);
        foreach (var next in way.Skip(1))
        {
            int parts = Mathf.CeilToInt((next - was).magnitude / 0.25f);
            for (int k = 1; k <= parts; k++)
            {
                var p = Vector2.Lerp(was, next, k / (float)parts);
                float to = rock.TopAt(p.x, p.y, y + 1.2f), run = (next - was).magnitude / parts;
                worst = Mathf.Max(worst, (to - y) / run);
                Assert.Less((to - y) / run, steepest, $"{what}: a step too steep at {rock.line.given.seed} {p}, from {y:0.0} to {to:0.0}");
                Assert.Greater(to - y, -0.9f, $"{what}: a drop at {p}, from {y:0.0} to {to:0.0}");
                for (float over = 0.6f; over < 1.75f; over += 0.35f) Assert.Less(rock.solid.Rock(new Vector3(p.x, to + over, p.y)), 0f, $"{what}: rock at a walker's head at {p}, {over:0.0} up from {to:0.0}");
                y = to;
            }
            was = next;
        }
        TestContext.Out?.WriteLine($"{what}: steepest {worst:0.00}");
    }

    static Vector2 On(float s, float n)
    {
        var p = rock.line.Place(s, n, 0f);
        return new Vector2(p.x, p.z);
    }

    static float Bank(float s)
    {
        var step = rock.line.steps[(int)s];
        return step.channel + step.half + 1.3f;
    }

    [Test]
    public void ABodyWalksFromTheSeaToThePoolBesideTheStream()
    {
        var way = new List<Vector2>();
        for (float s = rock.line.Length - 12f; s > 24f; s -= 1f) way.Add(On(s, Bank(s)));
        Walk("up the stream", way, rock.line.Water(rock.line.Length - 12f) + 1.5f);
    }

    [Test]
    public void AndOnRoundThePoolBehindTheFallsIntoTheCave()
    {
        var way = new List<Vector2>();
        for (float turn = 0.95f; turn < 2.35f; turn += 0.06f) way.Add(On(GorgeLine.PoolAt + 10.1f * Mathf.Cos(turn), 10.1f * Mathf.Sin(turn)));
        var first = rock.line.steps[0];
        way.Add(first.at - first.down * 2.5f + rock.line.Across(0) * 2.2f);
        way.Add(first.at - first.down * 6.4f);
        Walk("behind the falls", way, rock.line.Water(12f) + 1f);
    }

    [Test]
    public void AndUpTheWallInTwoTurnsToTheBridge()
    {
        var way = new List<Vector2>();
        for (float s = rock.line.WayFrom - 0.5f; s > GorgeLine.TurnAt - 1.5f; s -= 0.5f) way.Add(On(s, rock.solid.Kerb(s, 0) + (s < 36f ? 0.55f : 1f)));
        for (float s = GorgeLine.TurnAt - 1.5f; s < rock.line.topAt; s += 0.5f) way.Add(On(s, rock.solid.Kerb(s, 1) + (s < 36f ? 1.3f : 1f)));
        rock.line.WayHigh(rock.line.WayFrom - 0.5f, 0, out float low);
        Walk("up the wall", way, low);
        var bridge = island.Of<GorgeRaisingStep.Made>().things.bridge;
        var end = way[^1];
        Assert.Less((new Vector2(bridge.a.x, bridge.a.z) - end).magnitude, 9f, "the way comes up by the bridge");
        way = new List<Vector2> { end, new(bridge.a.x, bridge.a.z) };
        Walk("to the first plank", way, rock.TopAt(end.x, end.y));
    }

    [Test]
    public void WhoFallsFromTheBridgeFallsIntoDeepWater()
    {
        var bridge = island.Of<GorgeRaisingStep.Made>().things.bridge;
        float along = (bridge.gone + 1f) * RopeBridge.PlankEvery;
        foreach (float d in new[] { -1f, 0f, 1f })
        {
            var p = bridge.Place(along + d, 0f, 0f);
            Assert.IsTrue(GorgeWading.At(rock, p, out float level, out _), "water under the missing plank");
            Assert.Greater(level - rock.TopAt(p.x, p.z, level + 0.2f), 2.5f, "deep under the missing plank");
            Assert.Greater(p.y - level, 25f);
        }
        var pool = rock.line.Place(GorgeLine.PoolAt, 0f, 0f);
        Assert.IsTrue(GorgeWading.At(rock, pool, out float still, out _));
        Assert.Greater(still - rock.TopAt(pool.x, pool.z, still + 0.2f), 2f, "one can swim in the pool");
    }

    [Test]
    public void TheStreamKeepsToItsBed()
    {
        var stream = island.Of<GorgeRaisingStep.Made>().water.stream;
        for (int k = 0; k < stream.at.Count; k++)
        {
            float n = stream.uv[k].x, s = stream.uv[k].y;
            if (s < GorgeLine.PoolAt + GorgeLine.PoolRound + 2f) continue;
            var step = rock.line.steps[Mathf.Clamp((int)s, 0, rock.line.Length - 1)];
            Assert.LessOrEqual(Mathf.Abs(n - step.channel), step.half + GorgeWater.Widest + 0.01f, $"water {n:0.0} m aside at {s:0}");
            Assert.GreaterOrEqual(stream.more[k].y, -GorgeWater.Bank);
        }
    }

    static bool Sees(Vector3 eye, Vector3 at)
    {
        float far = (at - eye).magnitude;
        for (float d = 0.5f; d < far - 1f; d += 0.25f)
            if (rock.solid.Rock(Vector3.Lerp(eye, at, d / far)) > 0f) return false;
        return true;
    }

    [Test]
    public void TheBendHidesTheFallsAndTheBridgeShowsThem()
    {
        var made = island.Of<GorgeRaisingStep.Made>();
        Vector3 lip = made.water.lip + Vector3.up * 0.3f, foot = made.water.foot + Vector3.up * 1.5f;
        var middle = made.things.bridge.Place(made.things.bridge.length * 0.5f, 0f, 1.62f);
        Assert.IsTrue(Sees(middle, lip), "the lip from the bridge");
        Assert.IsTrue(Sees(middle, foot), "the pool from the bridge");
        float first = 0f;
        for (float s = 230f; s > 30f && first == 0f; s -= 2f)
        {
            var at = On(s, Bank(s));
            if (Sees(new Vector3(at.x, rock.TopAt(at.x, at.y, rock.line.Water(s) + 3f) + 1.62f, at.y), foot)) first = s;
        }
        TestContext.Out?.WriteLine($"the foot of the falls is first seen {first:0} m from it");
        Assert.That(first, Is.InRange(40f, 130f));
    }

    [Test]
    public void TheRockMeetsTheIslandsOwnGroundAtItsEdge()
    {
        float worst = 0f;
        for (int j = 1; j < island.n - 2; j++)
            for (int i = 1; i < island.n - 2; i++)
            {
                if (!rock.Hole(i, j)) continue;
                for (int c = 0; c < 4; c++)
                {
                    int a = i + c % 2, b = j + c / 2;
                    if (rock.Hole(a, b) && rock.Hole(a - 1, b) && rock.Hole(a, b - 1) && rock.Hole(a - 1, b - 1)) continue;
                    float x = a * island.step - island.plan.half, z = b * island.step - island.plan.half;
                    worst = Mathf.Max(worst, Mathf.Abs(rock.TopAt(x, z) - rock.Drawn(x, z)));
                }
            }
        TestContext.Out?.WriteLine($"worst step at the edge {worst:0.00} m");
        Assert.Less(worst, 0.6f);
    }

    [Test]
    public void EveryMachineCutsTheSameRockAndAChunkIsNotTooHeavy()
    {
        var key = rock.Chunks.At(CliffKey.Near)[rock.Chunks.At(CliffKey.Near).Count / 2];
        CliffPiece one = rock.Piece(key, out _), other = JoinedRock.GorgeIn(Raised(true).Of<BrokenCliffsStep.Made>().rock).Piece(key, out _);
        CollectionAssert.AreEqual(one.rock.corners.Select(c => c.at).ToArray(), other.rock.corners.Select(c => c.at).ToArray());
        int most = 0;
        for (int level = 0; level < CliffKey.Levels; level++)
        {
            var keys = rock.Chunks.At(level);
            long sum = 0;
            for (int k = 0; k < keys.Count; k += level == CliffKey.Finest ? 23 : level == CliffKey.Near ? 5 : 1)
            {
                var piece = rock.Piece(keys[k], out _);
                Assert.LessOrEqual(piece.rock.corners.Length, CliffPacked.MostCorners);
                most = Mathf.Max(most, piece.Bytes);
                sum += piece.Triangles;
            }
            TestContext.Out?.WriteLine($"{CliffKey.CellOf(level)} m: {keys.Count} chunks, {sum} triangles in those asked");
        }
        TestContext.Out?.WriteLine($"the most a chunk {most / 1024} KB");
        Assert.Less(most, 700 * 1024);
    }

    [Test]
    public void OffNothingOfItIsMade()
    {
        var plain = Raised(false);
        Assert.IsNull(plain.Of<BrokenCliffsStep.Made>().rock);
        Assert.IsNull(plain.Of<GorgeRaisingStep.Made>().rock);
    }

    [Test]
    public void TheCaveIsDarkAtItsBackAndOpensToTheDayAtItsMouth()
    {
        var box = GorgeDark.Laid(rock);
        const float Eyes = GorgeLine.CaveFloor + 1.6f;
        float back = box.At(GorgeDark.Along(rock.line, -8f, Eyes)).sky, mouth = box.At(GorgeDark.Along(rock.line, 1f, Eyes)).sky;
        TestContext.Out?.WriteLine(string.Join(", ", Enumerable.Range(0, 9).Select(k => $"{-10f + 2f * k} m: {box.At(GorgeDark.Along(rock.line, -10f + 2f * k, Eyes)).sky:0.000}")));
        Assert.Less(back, 0.12f, "at its back");
        Assert.Greater(back, 0.0005f);
        Assert.Greater(mouth, 2f * back, "at its mouth");
        Assert.Less(box.Count, GorgeDark.Most);
    }
}
