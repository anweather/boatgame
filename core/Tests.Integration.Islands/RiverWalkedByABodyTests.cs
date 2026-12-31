// The Valley Island's river walked as the game's body walks (#1756), from its mouth to its spring and back, with no jump: over the ground as it is drawn and everything that is solid in the river (stones, trunks, rock and banks, as one stands on them), a way found within what the feet lift (OwnWalk), then walked by the body's own sums, a frame at a time; and the same with the valley worn, its rock broken by the river (#1770).
using System;
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[TestFixture(false)]
[TestFixture(true)]
public class RiverWalkedByABodyTests
{
    readonly bool worn;

    public RiverWalkedByABodyTests(bool worn) => this.worn = worn;

    const float Cell = 0.25f, Drawn = 0.5f, Within = 12f, ByTheWater = 4f, Strays = 2.5f, Climbs = 1.1f, Lifts = 0.4f, Swims = 1.3f;

    static readonly float[] Turns = { 0f, 0.6f, -0.6f, 1.2f, -1.2f };
    static readonly BodyNumbers numbers = OneBody.Numbers(false);
    RiverLand land;
    RiverThings things;
    Vector2 low;
    int wide, tall;
    float[] high, ground;
    bool[] shut;

    [OneTimeSetUp]
    public void Lay()
    {
        var folder = TestContext.CurrentContext.TestDirectory;
        while (!System.IO.Directory.Exists(System.IO.Path.Combine(folder, "unity/Assets/StreamingAssets/ValleyIsle"))) folder = System.IO.Path.GetDirectoryName(folder);
        var world = new IslandWorld();
        ValleyIsleDress.HandIn(world, System.IO.Path.Combine(folder, "unity/Assets/StreamingAssets/ValleyIsle"), true, worn);
        var isle = RiverGround.In(world.ValleyGround);
        land = isle.land;
        var made = new RiverMade(land, Color.black);
        things = made.things;
        var way = new[] { land.courses[1], land.courses[0] };
        low = way.SelectMany(c => c.steps).Aggregate(Vector2.one * float.MaxValue, (m, s) => Vector2.Min(m, s.at)) - Vector2.one * (Within + 2f);
        var top = way.SelectMany(c => c.steps).Aggregate(Vector2.one * float.MinValue, (m, s) => Vector2.Max(m, s.at)) + Vector2.one * (Within + 2f);
        (wide, tall) = ((int)((top.x - low.x) / Cell) + 1, (int)((top.y - low.y) / Cell) + 1);
        high = new float[wide * tall];
        ground = new float[wide * tall];
        shut = new bool[wide * tall];
        int dw = (int)((top.x - low.x) / Drawn) + 2, dt = (int)((top.y - low.y) / Drawn) + 2;
        var drawn = new float[dw * dt];
        GridRows.Each(dt, j =>
        {
            for (int i = 0; i < dw; i++)
            {
                var p = low + new Vector2(i, j) * Drawn;
                drawn[j * dw + i] = land.WaterNear(p, 0f, Within) ? isle.HeightAt(p) : 1000f;
            }
        });
        GridRows.Each(tall, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                float x = i * Cell / Drawn, y = j * Cell / Drawn;
                int a = (int)x, b = (int)y, k = b * dw + a;
                ground[j * wide + i] = high[j * wide + i] = IslandPlan.Between(drawn[k], drawn[k + 1], drawn[k + dw], drawn[k + dw + 1], x - a, y - b);
            }
        });
        for (int k = 0; k < high.Length; k++) if (high[k] > 60f) Shut(Of(k), 2f * Cell);
        foreach (var lot in made.lots) Stood(RiverPieces.Made(made.things, lot, RiverKey.Solid));
        foreach (var tree in made.Grown().Where(p => p.stem > 0f)) Shut(tree.Local, tree.stem + 0.3f);
    }

    void Shut(Vector2 at, float round)
    {
        for (int j = (int)((at.y - round - low.y) / Cell); j <= (at.y + round - low.y) / Cell; j++)
            for (int i = (int)((at.x - round - low.x) / Cell); i <= (at.x + round - low.x) / Cell; i++)
                if (i >= 0 && j >= 0 && i < wide && j < tall && (low + new Vector2(i, j) * Cell - at).sqrMagnitude < round * round) shut[j * wide + i] = true;
    }

    void Stood(RiverPieces.Piece piece)
    {
        for (int t = 0; t < piece.tris.Count; t += 3)
        {
            Vector3 a = piece.at[piece.tris[t]], b = piece.at[piece.tris[t + 1]], c = piece.at[piece.tris[t + 2]];
            float area = (b.x - a.x) * (c.z - a.z) - (c.x - a.x) * (b.z - a.z);
            if (Mathf.Abs(area) < 1e-6f) continue;
            for (int j = Mathf.CeilToInt((Mathf.Min(a.z, Mathf.Min(b.z, c.z)) - low.y) / Cell); j <= (Mathf.Max(a.z, Mathf.Max(b.z, c.z)) - low.y) / Cell; j++)
                for (int i = Mathf.CeilToInt((Mathf.Min(a.x, Mathf.Min(b.x, c.x)) - low.x) / Cell); i <= (Mathf.Max(a.x, Mathf.Max(b.x, c.x)) - low.x) / Cell; i++)
                {
                    if (i < 0 || j < 0 || i >= wide || j >= tall) continue;
                    float x = low.x + i * Cell, z = low.y + j * Cell, u = ((b.x - x) * (c.z - z) - (c.x - x) * (b.z - z)) / area, v = ((c.x - x) * (a.z - z) - (a.x - x) * (c.z - z)) / area, w = 1f - u - v;
                    if (u < 0f || v < 0f || w < 0f) continue;
                    high[j * wide + i] = Mathf.Max(high[j * wide + i], u * a.y + v * b.y + w * c.y);
                }
        }
    }

    int At(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y - low.y) / Cell), 0, tall - 1) * wide + Mathf.Clamp(Mathf.RoundToInt((p.x - low.x) / Cell), 0, wide - 1);

    Vector2 Of(int k) => low + new Vector2(k % wide, k / wide) * Cell;

    float Water(Vector2 p)
    {
        var here = land.At(p);
        return Mathf.Max(here.Deep > 0f && here.level > -100f ? here.level : -1000f, 0f);
    }

    float Feet(Vector2 p)
    {
        float x = Mathf.Clamp((p.x - low.x) / Cell, 0f, wide - 1.01f), y = Mathf.Clamp((p.y - low.y) / Cell, 0f, tall - 1.01f);
        int i = (int)x, j = (int)y, k = j * wide + i;
        return IslandPlan.Between(high[k], high[k + 1], high[k + wide], high[k + wide + 1], x - i, y - j);
    }

    bool Goes(int from, int to, int past, float far)
    {
        float rise = high[to] - high[from], deep = Water(Of(from)) - high[from];
        if (shut[to] || high[to] > 900f) return false;
        if (rise <= Climbs * far) return true;
        return rise <= Lifts && deep < Swims && high[past] - high[from] <= Lifts;
    }

    List<Vector2> Way(Vector2 from, Vector2 to, out Vector2 reached)
    {
        int start = At(from), end = At(to);
        var best = new float[wide * tall];
        var came = new int[wide * tall];
        Array.Fill(best, float.MaxValue);
        var open = new PriorityQueue<int, float>();
        (best[start], came[start]) = (0f, -1);
        open.Enqueue(start, 0f);
        while (open.TryDequeue(out int at, out float cost))
        {
            if (at == end) break;
            if (cost > best[at]) continue;
            int x = at % wide, y = at / wide;
            for (int k = 0; k < 9; k++)
            {
                int dx = k % 3 - 1, dy = k / 3 - 1, i = x + dx, j = y + dy;
                if (k == 4 || i < 1 || j < 1 || i >= wide - 1 || j >= tall - 1) continue;
                int next = j * wide + i, past = Mathf.Clamp(j + dy, 0, tall - 1) * wide + Mathf.Clamp(i + dx, 0, wide - 1);
                float far = Cell * (dx != 0 && dy != 0 ? 1.41421f : 1f), deep = Water(Of(next)) - high[next];
                if (!Goes(at, next, past, far)) continue;
                float sum = cost + far * (1f + Mathf.Abs(high[next] - high[at]) / far + (deep > 0.15f ? 0.7f + 2f * Mathf.Min(deep, 1.5f) : 0f) + (high[next] > ground[next] + 0.05f ? 0.6f : 0f)) * (land.WaterNear(Of(next), 0f, ByTheWater) ? 1f : Strays);
                if (sum >= best[next]) continue;
                (best[next], came[next]) = (sum, at);
                open.Enqueue(next, sum);
            }
        }
        var line = new List<Vector2>();
        reached = to;
        if (best[end] == float.MaxValue)
        {
            reached = Enumerable.Range(0, best.Length).Where(k => best[k] < float.MaxValue).Select(Of).OrderBy(p => (p - to).sqrMagnitude).First();
            return line;
        }
        for (int at = end; at >= 0; at = came[at]) line.Add(Of(at));
        line.Reverse();
        return line;
    }

    (float seconds, float deepest, bool held) Walked(List<Vector2> way)
    {
        const float Dt = 1f / 60f;
        var body = new BodyState { at = new Vector3(way[0].x, Feet(way[0]), way[0].y) };
        float seconds = 0f, deepest = 0f, waited = 0f;
        int next = 1;
        while (next < way.Count && seconds < 3600f && waited < 4f)
        {
            var here = new Vector2(body.at.x, body.at.z);
            while (next < way.Count && ((way[next] - here).magnitude < 0.15f || next + 1 < way.Count && (way[next + 1] - here).magnitude <= (way[next + 1] - way[next]).magnitude)) (next, waited) = (next + 1, 0f);
            if (next >= way.Count) break;
            var heading = new Vector3(way[next].x - here.x, 0f, way[next].y - here.y).normalized;
            float now = Feet(here), deep = Water(here) - now;
            deepest = Mathf.Max(deepest, deep);
            body.swimming = deep > Swims;
            var step = OwnWalk.Strides(numbers, body, new OwnWalk.Seen { heading = heading, going = 1f, hauls = 1f, crouches = 1f, wearySlows = 1f, depth = Mathf.Max(deep, 0f) }, Dt);
            float then = now;
            foreach (float turn in Turns)
            {
                float co = Mathf.Cos(turn), si = Mathf.Sin(turn);
                var goes = new Vector3(step.x * co - step.z * si, 0f, step.x * si + step.z * co);
                var to = here + new Vector2(goes.x, goes.z);
                float there = Feet(to), further = Feet(to + new Vector2(goes.x, goes.z).normalized * OwnWalk.FootLong);
                bool ontoIt = OwnWalk.LowThing(numbers, body, goes, now, there) && OwnWalk.Level(numbers, now, further);
                then = OwnWalk.Goes(numbers, body, goes, new Vector3(to.x, body.at.y, to.y), now, there, false, Vector2.up, Dt, ontoIt);
                if (body.at.x == to.x && body.at.z == to.y) break;
            }
            if (body.swimming) body.at.y = then;
            else OwnWalk.Falls(numbers, body, then, false, deep, Dt);
            waited += Dt;
            seconds += Dt;
        }
        if (next < way.Count) TestContext.Out?.WriteLine($"held at {body.at}, {next} of {way.Count}; ahead " + string.Join(" ", Enumerable.Range(0, 6).Select(k => $"{Feet(Vector2.Lerp(new Vector2(body.at.x, body.at.z), way[Mathf.Min(next + 1, way.Count - 1)], k / 5f)) - body.at.y:0.00}")));
        return (seconds, deepest, next < way.Count);
    }

    [Test]
    public void OneStepsOverTheThinEndOfATrunkThatLiesAcross()
    {
        int across = 0;
        foreach (var trunk in things.trunks.Where(t => t.across && land.Beside(new Vector2(t.to.x, t.to.z), 0, out _)))
        {
            Vector2 tip = new(trunk.to.x, trunk.to.z), along = (tip - new Vector2(trunk.from.x, trunk.from.z)).normalized, over = new(-along.y, along.x), at = tip - along * 0.6f;
            foreach (float side in new[] { 1f, -1f })
            {
                var way = Enumerable.Range(0, 17).Select(k => at + over * (side * (k - 8) * Cell)).ToList();
                Assert.That(Walked(way).held, Is.False, $"over the trunk at {at}, from side {side}");
            }
            across++;
        }
        Assert.That(across, Is.GreaterThan(0));
    }

    [Test]
    public void OneWalksFromTheMouthToTheSpringAndBack()
    {
        foreach (var (from, to, what) in new[] { (ValleyRiver.Mouth, ValleyRiver.End, "up"), (ValleyRiver.End, ValleyRiver.Mouth, "down") })
        {
            var way = Way(from, to, out var reached);
            if (way.Count == 0 && land.Beside(reached, 0, out var spot)) TestContext.Out?.WriteLine($"{what}: stopped at {reached}, {spot.along:0} m down the river, {spot.aside:0.0} m aside");
            Assert.That(way.Count, Is.GreaterThan(0), $"{what}: no way past {reached}");
            var (seconds, deepest, held) = Walked(way);
            TestContext.Out?.WriteLine($"{what}: {way.Zip(way.Skip(1), (a, b) => (b - a).magnitude).Sum():0} m, {seconds / 60f:0.0} minutes, {deepest:0.0} m deep at the most");
            Assert.That(held, Is.False, what);
            foreach (var trunk in things.trunks.Where(t => t.across))
            {
                Vector2 a = new(trunk.from.x, trunk.from.z), b = new(trunk.to.x, trunk.to.z), middle = (a + b) * 0.5f;
                var by = way.OrderBy(p => (p - middle).sqrMagnitude).First();
                TestContext.Out?.WriteLine($"{what}: past the trunk {Vector2.Dot(by - a, (b - a).normalized):0.0} m from its root, {(b - a).magnitude:0.0} m long, over {Feet(by) - land.At(by).ground:0.00} m");
            }
        }
    }
}
