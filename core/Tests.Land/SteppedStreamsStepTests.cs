// What stands by the stepped streams (experiment #1151, SteppedStreamsStep): off, as the game is by default, it is not one of the raising steps and the forest island's ground and stream are made as before; on, the drawn ground lies under the water and its banks over it, and no stone of the stream is drowned or left hanging.
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable, Property("Alone", "turns the stepped streams on, which every island's ground and ribbon reads")]
public class SteppedStreamsStepTests
{
    [TearDown]
    public void SwitchedOffAgain() => SteppedStreams.On = false;

    static RaisedIsland Forest(bool stepped)
    {
        var plan = IslandPlan.MakeForest(2, IslandPlan.MakeHome(2));
        SteppedStreams.On = stepped;
        var island = new RaisedIsland(plan, 2);
        new GroundStep().Make(island);
        new WaterfallStep().Make(island);
        new RocksStep().Make(island);
        new PathStonesStep().Make(island);
        new SteppedStreamsStep().Make(island);
        SteppedStreams.On = false;
        return island;
    }

    static float Top(IslandRocks.Made rocks, IslandRocks.Rock r) => Enumerable.Range(r.first, r.count).Max(v => rocks.verts[v].y);

    static float WaterToday(RaisedIsland was, Vector2 at)
    {
        var t = was.plan.tall;
        float best = float.MaxValue, water = 0f;
        float Shown(int k) => Mathf.Max(t.streamLevel[k], WaterfallStep.Drawn(was, t.stream[k]) + FallsShape.OverGround);
        for (int k = 0; k + 1 < t.stream.Count; k++)
        {
            var ab = t.stream[k + 1] - t.stream[k];
            float share = Mathf.Clamp01(Vector2.Dot(at - t.stream[k], ab) / ab.sqrMagnitude), off = (at - t.stream[k] - ab * share).sqrMagnitude;
            if (off >= best) continue;
            best = off;
            water = Mathf.Lerp(Shown(k), Shown(k + 1), share);
        }
        return water;
    }

    static float Drawn(RaisedIsland island, Vector2 xz) => SteppedStreams.Drawn(island.fine, xz - island.plan.centre, WaterfallStep.Drawn(island, xz));

    [Test]
    public void OffItIsNotOneOfTheRaisingSteps()
    {
        Assert.That(SteppedStreams.On, Is.False);
        Assert.That(new SteppedStreamsStep().Taken, Is.False);
        Assert.That(RaisingStep.All.OfType<SteppedStreamsStep>(), Is.Empty);
    }

    [Test]
    public void OnTheWaterLiesInItsBedAndItsStonesStandInIt()
    {
        var was = Forest(false);
        var now = Forest(true);
        Assert.That(was.fine, Is.Null, "off, the forest island has no fine ground");
        Assert.That(was.heights, Is.EqualTo(now.heights), "the island's own heights are the same either way");
        var stream = SteppedStreams.Of(now.plan)[1];
        foreach (var p in stream.points.Where(p => p.stepped && p.along > stream.drops[0].foot && p.along < stream.runs[^1].to - 1f))
        {
            Assert.That(Drawn(now, p.at), Is.LessThan(p.level), $"the ground under the water at {p.along:0.0} m");
            var row = p.side + new Vector2(p.side.y, -p.side.x) * p.slant;
            foreach (float side in new[] { -1f, 1f })
            {
                float bank = Enumerable.Range(0, 5).Max(k => Drawn(now, p.at + row * (side * (p.half + 0.2f * k))));
                Assert.That(bank, Is.GreaterThan(p.level - 0.25f), $"its bank at {p.along:0.0} m");
            }
        }
        var before = was.Of<RocksStep.Made>().rocks;
        var after = now.Of<RocksStep.Made>().rocks;
        Assert.That(after.rocks.Count, Is.EqualTo(before.rocks.Count));
        int inStream = 0;
        for (int k = 0; k < before.rocks.Count; k++)
        {
            Vector2 a = new Vector2(before.rocks[k].at.x, before.rocks[k].at.z) + now.plan.centre, b = new Vector2(after.rocks[k].at.x, after.rocks[k].at.z) + now.plan.centre;
            if (!stream.Near(a) || !stream.InTheWater(a, true)) continue;
            inStream++;
            float stoodOut = Top(before, before.rocks[k]) - WaterToday(was, a), standsOut = Top(after, after.rocks[k]) - stream.LevelAt(stream.Nearest(b, out _));
            Assert.That(standsOut, Is.EqualTo(stoodOut).Within(0.12f), $"stone {k} stands out of the water as it did");
        }
        Assert.That(inStream, Is.GreaterThan(10));
        Assert.That(now.Of<PathStonesStep.Made>().pieces.Sum(p => p.tris.Length), Is.GreaterThan(was.Of<PathStonesStep.Made>().pieces?.Sum(p => p.tris.Length) ?? 0), "stones at the lips");
    }
}
