// The way up an island of pools (brief 419): of many seeds a body that lands on its beach walks, wades and scrambles from basin to basin, and not round by the wood,, by the sailor's own steps (WalkerReach), up to the cleft the warm water comes out of, and reaches most of the pools; the water is nowhere too deep to be a pool.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class PoolIsleWalkedTests
{
    static readonly Dictionary<int, PoolIsle> kept = new();
    static readonly Dictionary<int, PoolCliffs> raised = new();

    static PoolIsle Of(int seed)
    {
        lock (kept) return kept.TryGetValue(seed, out var isle) ? isle : kept[seed] = new PoolIsle(seed);
    }

    static PoolCliffs Raised(int seed)
    {
        lock (raised)
        {
            if (raised.TryGetValue(seed, out var known)) return known;
            var isle = Of(seed);
            int n = Mathf.CeilToInt(isle.half * 2f / PoolLand.Step(isle)) + 1;
            float step = isle.half * 2f / (n - 1);
            var high = new float[n * n];
            LowWork.For(0, n, j =>
            {
                for (int i = 0; i < n; i++) high[j * n + i] = isle.Height(new Vector2(i * step - isle.half, j * step - isle.half));
            });
            return raised[seed] = new PoolCliffs(isle, high, n, step, isle.half);
        }
    }

    [Test]
    public void ABodyGoesFromTheBeachToTheCleftFromPoolToPool([Values(1, 7, 12, 419, 90210)] int seed)
    {
        var isle = Of(seed);
        var rock = Raised(seed);
        for (float d = 60f; d < 300f; d += 10f) Assert.Less(isle.Top(isle.landing + isle.landing.normalized * d), -1.5f, $"no water for a boat {d} m off");
        var w = WalkerReach.Quickest(rock.ByThePools, isle.reach + 10f, isle.landing, 1.4f);
        var cleft = isle.source - isle.way * 14f;
        var way = w.WayTo(cleft);
        int reached = isle.basins.Count(b => b.Wet && !b.hangs && w.state[w.CellOf(b.at + b.Way(0f) * (0.5f * b.Edge(0f)))] == WalkerReach.Reached), wet = isle.basins.Count(b => b.Wet && !b.hangs);
        TestContext.Out?.WriteLine($"seed {seed}: the way is {way.Count} m, {(way.Count > 0 ? w.seconds[w.CellOf(cleft)] / 60f : 0f):0} minutes, through {isle.basins.Count(b => way.Any(p => b.Wet && b.Inside(p) > 0f && !b.hangs))} pools; {reached} of {wet} pools reached; highest step {way.Zip(way.Skip(1), (a, b) => rock.TopAt(b.x, b.y) - rock.TopAt(a.x, a.y)).DefaultIfEmpty().Max():0.00} m");
        Assert.Greater(way.Count, 100, "no way up to the cleft");
        Assert.Greater(reached, wet * 6 / 10);
        for (int k = 0; k < way.Count; k++)
            if (isle.Water(way[k], out float level)) Assert.Less(level - isle.Top(way[k]), 3f, $"too deep to be a pool at {way[k]}");
    }

    const float Fine = 0.25f;

    [Test]
    public void AndEveryStepOfItIsOneTheSailorTakesAQuarterOfAMetreAtATime([Values(1, 7, 12, 419, 90210)] int seed)
    {
        var isle = Of(seed);
        var rock = Raised(seed);
        var cleft = isle.source - isle.way * 14f;
        var stood = new Dictionary<(int, int), float>();
        var from = new Dictionary<(int, int), (int, int)>();
        var open = new PriorityQueue<(int i, int j), float>();
        Vector2 At((int i, int j) c) => new(c.i * Fine, c.j * Fine);
        float High((int, int) c)
        {
            if (stood.TryGetValue(c, out float known)) return known;
            var p = At(c);
            float y = rock.ByThePools(p);
            if (isle.AnyCrag(p))
                for (float over = 0.5f; over < 1.8f; over += 0.4f) if (isle.Crag(new Vector3(p.x, y + over, p.y)) > 0f) y = 900f;
            return stood[c] = y;
        }
        var start = (Mathf.RoundToInt(isle.landing.x / Fine), Mathf.RoundToInt(isle.landing.y / Fine));
        from[start] = start;
        open.Enqueue(start, 0f);
        (int, int)? there = null;
        while (open.TryDequeue(out var c, out _) && there == null)
        {
            if ((At(c) - cleft).magnitude < 1f)
            {
                there = c;
                break;
            }
            for (int k = 0; k < 9; k++)
            {
                if (k == 4) continue;
                int di = k % 3 - 1, dj = k / 3 - 1;
                var next = (c.i + di, c.j + dj);
                if (from.ContainsKey(next) || High(next) < 0.1f || High(next) > 800f || !WalkerReach.Steps(High(c), High(next), Fine * Mathf.Sqrt(di * di + dj * dj)) || High(next) < High(c) - 2.5f) continue;
                from[next] = c;
                open.Enqueue(next, (At(next) - cleft).magnitude - 1.5f * High(next));
            }
        }
        Assert.IsNotNull(there, $"no way up; {from.Count} places reached, the highest {from.Keys.Max(High):0} of {isle.head:0} m");
        var way = new List<(int, int)>();
        for (var c = there.Value; c != start; c = from[c]) way.Add(c);
        float steepest = way.Zip(way.Skip(1), (b, a) => (High(b) - High(a)) / (At(b) - At(a)).magnitude).Max(), wades = way.Select(c => isle.Water(At(c), out float level) ? level - High(c) : 0f).Max();
        TestContext.Out?.WriteLine($"seed {seed}: up to {High(there.Value):0} m by {way.Count} steps of a quarter metre, the steepest {steepest:0.00} up for 1 along, the deepest water {wades:0.0} m; {from.Count} places tried");
        Assert.Less(High(there.Value), isle.head + 2f);
    }

    [Test, Category("Long")]
    public void AndSoItIsOnFortyMore()
    {
        var shut = new List<int>();
        int again = 0;
        LowWork.For(0, 40, k =>
        {
            var isle = PoolIsle.Climbed(k == 0 ? 187137 : 5000 + 7919 * k);
            if (isle.laidAgain > 0) System.Threading.Interlocked.Increment(ref again);
            if (isle.climb == null) lock (shut) shut.Add(isle.seed);
        });
        TestContext.Out?.WriteLine($"{again} of 40 laid their basins again");
        Assert.IsEmpty(shut, "no way up to the cleft");
    }
}
