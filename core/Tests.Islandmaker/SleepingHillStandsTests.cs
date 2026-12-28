using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The sleeping hills in a world (brief 407): each found free water at its line's distance, the greatest on the latitude of its Light, far and near alike; nothing changed while none is handed in; and the greatest one's ground left open where the caves open, with no gap beside the openings.
public class SleepingHillStandsTests
{
    static readonly HillsHanded far = new(SleepingHillPlace.All, true), plain = new(SleepingHillPlace.All, false), near = new(new[] { SleepingHillPlace.NearHome }, true);

    [Test]
    public void EachStandsInFreeWaterAtItsDistance([Values(1, 2, 3, 4, 5, 6)] int world, [Values] bool madeIslands)
    {
        var stands = (madeIslands ? far : plain).In(world);
        var others = HillsHanded.Neighbours(world, madeIslands);
        Assert.AreEqual(SleepingHillPlace.All.Length, stands.Count);
        foreach (var s in stands)
        {
            var line = SleepingHillPlace.All.First(l => l.key == s.key);
            Assert.IsTrue(SleepingHillPlace.Free(s.centre, s.reach, others));
            Assert.AreEqual(line.away, World.Distance(s.centre, World.HomeCentre), 24000f, s.key);
            Assert.Greater(World.Distance(s.centre, World.HomeCentre), 38000f);
        }
        for (int i = 0; i < stands.Count; i++)
            for (int j = 0; j < i; j++) Assert.Greater(World.Distance(stands[i].centre, stands[j].centre), stands[i].reach + stands[j].reach + SleepingHillPlace.ClearOfAnIsland);
    }

    [Test]
    public void TheNearPlaceIsFoundByTheSameRule([Values(1, 2, 3, 4, 5, 6)] int world)
    {
        var stands = near.In(world);
        Assert.AreEqual(1, stands.Count);
        Assert.Less(World.Distance(stands[0].centre, World.HomeCentre), World.Distance(far.In(world).First(s => s.key == SleepingHillPlace.TheCitys).centre, World.HomeCentre));
    }

    [Test]
    public void ItsNoonSunMakesTheTownsLight([Values(1, 2, 3)] int world)
    {
        foreach (var handed in new[] { far, near })
        {
            var at = handed.In(world).First(s => s.key == SleepingHillPlace.TheCitys).centre + HillCape.Hall;
            float latitude = Warmth.Latitude(at.y);
            foreach (float minutes in new[] { -17f, 0f, 9f })
                Assert.Less((HollowLaying.Beam.Spot(Sky.SunDirection(12f + minutes / 60f, latitude), HollowPlan.MarketHigh) - HollowSun.Spot(minutes, HollowPlan.MarketHigh)).magnitude, 1.5f);
        }
    }

    [Test]
    public void AWorldKnowsThemOnlyWhenTheyAreHandedIn()
    {
        var world = new IslandWorld();
        var into = new List<IslandPlan>();
        var stands = plain.In(1);
        foreach (var s in stands)
        {
            world.NearInWorld(1, s.centre, 3000f, into);
            var before = into.Select(p => p.centre).ToList();
            CollectionAssert.DoesNotContain(before, s.centre);
            world.Standing = plain;
            world.NearInWorld(1, s.centre, 3000f, into);
            var plan = into.Single(p => (p.centre - s.centre).magnitude < 0.1f);
            Assert.AreEqual(s.half, plan.half);
            Assert.IsFalse(s.ground.IsValueCreated, "its ground waits until somebody is near");
            world.Standing = null;
            world.NearInWorld(1, s.centre, 3000f, into);
            CollectionAssert.AreEqual(before, into.Select(p => p.centre).ToList());
        }
    }

    [Test]
    public void TheCityStandsUnderTheHill()
    {
        var world = new IslandWorld();
        var before = IslandWorld.Use(world);
        try
        {
            HillsHanded.HandIn(world, SleepingHillPlace.All, true, 1);
            var s = far.In(1).First(i => i.key == SleepingHillPlace.TheCitys);
            Assert.AreEqual(new Vector3(s.centre.x + HillCape.Hall.x, 0f, s.centre.y + HillCape.Hall.y), HollowLaying.Middle);
        }
        finally
        {
            HillsHanded.Stop(world);
            IslandWorld.Use(before);
        }
        Assert.AreEqual(new Vector3(3300f, 60f, 31300f), HollowLaying.Middle);
    }

    static GroundPatch[] Patches(out float[] heights, out int n, out float step, out float half, SleepingHill hill)
    {
        half = SleepingHillIsle.HalfOf(hill);
        n = IslandPlan.PointsOf(half, SleepingHillIsle.StepGreat, out step);
        var h = heights = new float[n * n];
        int wide = n;
        float s = step, from = -half;
        var openings = HillsHanded.OpeningsOf(hill);
        System.Threading.Tasks.Parallel.For(0, n, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                var p = new Vector2(from + i * s, from + j * s);
                if (openings.Any(o => Mathf.Abs(p.x - o.at.x) < o.reach + 14f && Mathf.Abs(p.y - o.at.y) < o.reach + 14f)) h[j * wide + i] = hill.Height(p);
            }
        });
        float st = step, ha = half;
        return openings.Select(o => GroundPatch.Of(o, h, wide, st, ha)).ToArray();
    }

    [Test]
    public void TheGroundIsOpenWhereTheCavesAreAndNowhereElse()
    {
        var hill = new SleepingHill(1, HillSize.Great);
        var patches = Patches(out var heights, out int n, out float step, out float half, hill);
        Assert.AreEqual(5, patches.Length);
        foreach (var p in patches)
        {
            Assert.Greater(p.left, 0, $"{p.name} is shut");
            Assert.Greater(p.tris.Length, 0, $"{p.name} is all gone");
            int k = Mathf.RoundToInt(step / (p.verts[1].x - p.verts[0].x)), wide = (p.i1 - p.i0) * k + 1, tall = (p.j1 - p.j0) * k + 1;
            for (int c = 0; c < wide * tall; c++)
            {
                int a = c % wide, b = c / wide;
                if (a != 0 && b != 0 && a != wide - 1 && b != tall - 1) continue;
                int i = Mathf.Min(p.i0 + a / k, p.i1 - 1), j = Mathf.Min(p.j0 + b / k, p.j1 - 1), g = j * n + i;
                Assert.AreEqual(IslandPlan.Between(heights[g], heights[g + 1], heights[g + n], heights[g + n + 1], (a - (i - p.i0) * k) / (float)k, (b - (j - p.j0) * k) / (float)k), p.verts[c].y, 1e-3f, $"{p.name} beside the grid");
            }
        }
        float Opened(string name) => patches.First(p => p.name == name).opened;
        Assert.That(Opened("the hole in the roof"), Is.InRange(100f, 260f), "square metres of sky");
        Assert.That(Opened("the slit"), Is.InRange(0.5f, 14f));
        Assert.That(Opened("the sea cave's mouth"), Is.InRange(50f, 260f));
        Assert.That(Opened("the river's mouth"), Is.InRange(12f, 900f));
    }

    [Test]
    public void ShutInRockOneSeesNoSeaAndOutOfDoorsNoCity()
    {
        var hill = new SleepingHill(1, HillSize.Great);
        float Ground(Vector3 hall) => hill.Height(HillCape.Hall + new Vector2(hall.x, hall.z));
        bool Shut(Vector3 hall) => HollowOutside.Shut(hall, Ground(hall));
        bool City(Vector3 hall) => HollowOutside.CitySeen(hall, Ground(hall));
        foreach (var p in new[] { new Vector3(178f, 3f, 72f), new Vector3(90f, 8f, 32f), new Vector3(20f, 5f, -125f), new Vector3(248f, 2f, -84f) }) Assert.IsTrue(Shut(HollowWays.ToHall(p)), $"in the ways at {p}");
        Assert.IsTrue(Shut(new Vector3(5f, 4.6f, 22f)), "in the market");
        Assert.IsFalse(Shut(HollowWays.ToHall(WaysPlace.OnFoot + Vector3.up * 1.6f)), "the day behind one in the sea cave");
        Assert.IsFalse(Shut(HollowWays.ToHall(BlackRiver.Begin + Vector3.up * 1.6f)), "in the cove");
        Assert.IsFalse(Shut(new Vector3(134f, 2.5f, -122f)), "by the water gate");
        var back = SleepingHillStands.Back(hill) - HillCape.Hall;
        Assert.IsFalse(Shut(new Vector3(back.x, hill.Height(HillCape.Hall + back) + 1.7f, back.y)));
        Assert.IsFalse(City(new Vector3(back.x, hill.Height(HillCape.Hall + back) + 1.7f, back.y)));
        var hole = SleepingHillStands.Hole - HillCape.Hall;
        Assert.IsTrue(City(new Vector3(hole.x, hill.Height(SleepingHillStands.Hole) + 1.7f, hole.y)), "at the hole's edge one sees the lamps");
        Assert.IsFalse(City(new Vector3(0f, hill.Height(HillCape.Hall) + 1.7f, 0f)), "on the hill over the town");
    }

    [Test]
    public void OneIsSetDownOnDryLand()
    {
        var hill = new SleepingHill(1, HillSize.Great);
        foreach (var p in new[] { SleepingHillStands.Beach(hill), SleepingHillStands.Cove, SleepingHillStands.Hole, SleepingHillStands.Back(hill) })
        {
            Assert.Greater(hill.Height(p), 0.4f, $"at {p}");
            Assert.Less(hill.Slope(p, 1f), 0.8f, $"at {p}");
            Assert.Less(HillsHanded.Open(p, hill.Height(p)), 0f, $"no hole under one's feet at {p}");
        }
    }
}
