// The circles a roost's birds fly over it in alarm (#1590), on seeds 1 to 20, the grown home among their islands: none passes under the ground or through the crown of a palm or a forest tree, on the way up or at the top, and all stay close over the roost.
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class RoostCircleTests
{
    const int Seeds = 20, Places = 19;
    const float Night = 2f, FrondsOver = 1.2f, CrownWide = 8f, Around = 60f, InSight = 110f;

    struct Crown
    {
        public Vector2 at;
        public float top, reach;
    }

    static List<Colony> Found(int seed)
    {
        var plans = new List<IslandPlan>();
        IslandPlan.Near(seed, World.HomeCentre, 8000f, plans);
        plans.Add(IslandPlan.MakeGrownHome(seed));
        var all = new List<Colony>();
        foreach (var plan in plans) Colony.Of(plan, all);
        all.RemoveAll(c => c.hunter == null);
        return all;
    }

    static Vector2 Flat(Vector3 at) => new(at.x, at.z);

    static List<Crown> Crowns(IslandPlan plan, int seed, List<Colony> roosts)
    {
        var crowns = new List<Crown>();
        foreach (var p in PalmGroves.Place(plan, seed))
            crowns.Add(new Crown { at = plan.centre + p.Crown, top = p.at.y + p.height * FrondsOver, reach = Mathf.Max(p.crown, p.height * 0.5f) });
        if (plan.Grown == null) return crowns;
        foreach (var t in GrownForest.Place(plan, HeightsNear(plan, roosts, out int n, out float step), n, step))
            if (!ForestTrees.Low(t.kind)) crowns.Add(new Crown { at = plan.centre + new Vector2(t.tip.x, t.tip.z), top = t.tip.y, reach = CrownWide });
        return crowns;
    }

    static float[] HeightsNear(IslandPlan plan, List<Colony> roosts, out int n, out float step)
    {
        n = plan.GridPoints(out step);
        var heights = new float[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var xz = plan.centre + new Vector2(-plan.half + i * step, -plan.half + j * step);
                if (roosts.Exists(c => (Flat(c.roost) - xz).magnitude < Around)) heights[j * n + i] = plan.Height(xz);
            }
        return heights;
    }

    static IEnumerable<Vector3> Circling(Colony c, int bird, float alarm)
    {
        for (int k = 0; k < Places; k++) yield return c.At(bird, Night, k, 0f, new ColonyNow { alarm = alarm }).at;
    }

    static readonly Dictionary<int, List<Colony>> known = new();

    static List<Colony> Hunted(int seed)
    {
        lock (known)
            if (known.TryGetValue(seed, out var kept)) return kept;
        var found = Found(seed);
        lock (known) return known[seed] = found;
    }

    [Test]
    public void NoBirdCirclesUnderTheGroundOnItsWayUpOrAtTheTop()
    {
        int roosts = 0, under = 0;
        float lowest = float.MaxValue, furthest = 0f;
        var gate = new object();
        Parallel.For(1, Seeds + 1, seed =>
        {
            foreach (var c in Hunted(seed))
            {
                float low = float.MaxValue, far = 0f;
                for (int bird = 0; bird < c.count; bird++)
                    foreach (float alarm in new[] { 0.2f, 0.5f, 0.8f, 1f })
                        foreach (var at in Circling(c, bird, alarm))
                        {
                            low = Mathf.Min(low, at.y - c.island.Height(Flat(at)));
                            far = Mathf.Max(far, (at - c.roost).magnitude);
                        }
                lock (gate)
                {
                    roosts++;
                    if (low < 0f) under++;
                    lowest = Mathf.Min(lowest, low);
                    furthest = Mathf.Max(furthest, far);
                }
            }
        });
        string found = $"{roosts} roosts: birds under the ground at {under}; the lowest {lowest:0.0} m over it, the furthest {furthest:0} m from its roost";
        TestContext.Out?.WriteLine(found);
        Assert.That(roosts, Is.GreaterThan(Seeds * 2));
        Assert.That(under, Is.Zero, found);
        Assert.That(furthest, Is.LessThan(InSight), "within sight of the roost");
    }

    static void NoneThroughACrown(int from, int to)
    {
        int forested = 0, through = 0;
        Parallel.For(from, to + 1, seed =>
        {
            foreach (var island in Hunted(seed).GroupBy(c => c.island))
            {
                var crowns = Crowns(island.Key, seed, island.ToList());
                foreach (var c in island)
                {
                    var near = crowns.FindAll(t => (t.at - Flat(c.roost)).magnitude < Around);
                    if (near.Count > 0) Interlocked.Increment(ref forested);
                    if (Enumerable.Range(0, c.count).Any(bird => Circling(c, bird, 1f).Any(at => near.Exists(t => at.y < t.top && (t.at - Flat(at)).magnitude < t.reach))))
                        Interlocked.Increment(ref through);
                }
            }
        });
        TestContext.Out?.WriteLine($"{forested} roosts with trees round them: a circle goes through a crown at {through}");
        Assert.That(forested, Is.GreaterThan(to - from));
        Assert.That(through, Is.Zero);
    }

    [Test]
    public void NoBirdCirclesThroughACrown() => NoneThroughACrown(1, 2);

    [Test, Category("Long")]
    public void NoBirdCirclesThroughACrownOnAnySeed() => NoneThroughACrown(3, Seeds);
}
