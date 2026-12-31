// A player's body sent over an island's ways (636): from every landing to the nearest way that leads inland, then along each way and back, over the ground and the broken rock as they stand. A way round is found within what the feet lift, with no jump (Goes), then walked by the body's own sums a frame at a time (OwnWalk). Says how many metres were walked and where one was held.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

public sealed class WaysWalked
{
    const float Cell = 0.5f, Climbs = 1.1f, Lifts = 0.4f, Strays = 14f, Every = 12f, Dt = 1f / 60f, Swims = 1.3f;
    const int Most = 400000;
    static readonly float[] Turns = { 0f, 0.6f, -0.6f, 1.2f, -1.2f };
    static readonly BodyNumbers numbers = OneBody.Numbers(false);

    readonly RaisedIsland island;
    readonly IBrokenRock rock;
    readonly Dictionary<(int, int), float> high = new();
    readonly StringBuilder said = new();
    double metres;
    int held, legs;

    public WaysWalked(RaisedIsland island) => (this.island, rock) = (island, island.Of<BrokenCliffsStep.Made>().rock);

    float High(int i, int j) => high.TryGetValue((i, j), out float h) ? h : high[(i, j)] = Stood(i * Cell, j * Cell);

    float Stood(float x, float z)
    {
        float half = island.plan.half - island.step;
        if (Mathf.Abs(x) > half || Mathf.Abs(z) > half) return -9f;
        return rock != null && rock.InHole(x, z) ? rock.TopAt(x, z) : BeachPlants.GroundAt(island.heights, island.n, island.step, island.plan.half, new Vector2(x, z));
    }

    float Feet(Vector2 p)
    {
        float x = p.x / Cell, z = p.y / Cell;
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(z);
        return IslandPlan.Between(High(i, j), High(i + 1, j), High(i, j + 1), High(i + 1, j + 1), x - i, z - j);
    }

    static (int, int) At(Vector2 p) => (Mathf.RoundToInt(p.x / Cell), Mathf.RoundToInt(p.y / Cell));

    List<Vector2> Way(Vector2 from, Vector2 to, Func<Vector2, bool> within)
    {
        var (start, end) = (At(from), At(to));
        var best = new Dictionary<(int, int), float> { [start] = 0f };
        var came = new Dictionary<(int, int), (int, int)>();
        var open = new PriorityQueue<(int i, int j), float>();
        open.Enqueue(start, 0f);
        for (int asked = 0; asked < Most && open.TryDequeue(out var at, out _); asked++)
        {
            if (Mathf.Abs(at.i - end.Item1) + Mathf.Abs(at.j - end.Item2) <= 2)
            {
                var line = new List<Vector2>();
                for (var k = at; ; k = came[k])
                {
                    line.Add(new Vector2(k.i, k.j) * Cell);
                    if (k == start) break;
                }
                line.Reverse();
                return line;
            }
            for (int k = 0; k < 9; k++)
            {
                int dx = k % 3 - 1, dz = k / 3 - 1;
                if (k == 4) continue;
                var next = (at.i + dx, at.j + dz);
                var p = new Vector2(next.Item1, next.Item2) * Cell;
                if (!within(p)) continue;
                float far = Cell * (dx != 0 && dz != 0 ? 1.41421f : 1f), rise = High(next.Item1, next.Item2) - High(at.i, at.j);
                if (High(next.Item1, next.Item2) < -Swims || rise > Climbs * far && !(rise <= Lifts && High(next.Item1 + dx, next.Item2 + dz) - High(at.i, at.j) <= Lifts)) continue;
                float sum = best[at] + far + 2f * Mathf.Abs(rise);
                if (best.TryGetValue(next, out float had) && had <= sum) continue;
                (best[next], came[next]) = (sum, at);
                open.Enqueue(next, sum + (p - to).magnitude);
            }
        }
        return null;
    }

    Vector3? Walked(List<Vector2> way)
    {
        var body = new BodyState { at = new Vector3(way[0].x, Feet(way[0]), way[0].y) };
        float waited = 0f;
        for (int next = 1; next < way.Count;)
        {
            var here = new Vector2(body.at.x, body.at.z);
            while (next < way.Count && ((way[next] - here).magnitude < 0.3f || next + 1 < way.Count && (way[next + 1] - here).magnitude <= (way[next + 1] - way[next]).magnitude)) (next, waited) = (next + 1, 0f);
            if (next >= way.Count) break;
            if (waited > 5f) return body.at;
            var heading = new Vector3(way[next].x - here.x, 0f, way[next].y - here.y).normalized;
            float now = Feet(here), deep = -now, then = now;
            body.swimming = deep > Swims;
            var step = OwnWalk.Strides(numbers, body, new OwnWalk.Seen { heading = heading, going = 1f, hauls = 1f, crouches = 1f, wearySlows = 1f, depth = Mathf.Max(deep, 0f) }, Dt);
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
        }
        for (int k = 1; k < way.Count; k++) metres += (way[k] - way[k - 1]).magnitude;
        return null;
    }

    void Leg(string what, Vector2 from, Vector2 to, Func<Vector2, bool> within)
    {
        legs++;
        var way = Way(from, to, within);
        var stuck = way == null ? new Vector3(from.x, Feet(from), from.y) : Walked(way);
        if (stuck is not { } at) return;
        held++;
        said.AppendLine($"    {what}: {(way == null ? "no way on" : "held")} at ({at.x:0.0}, {at.y:0.0}, {at.z:0.0}) toward ({to.x:0.0}, {Feet(to):0.0}, {to.y:0.0}){(rock != null && (rock.Changed(at.x, at.z) || rock.Changed(to.x, to.y)) ? ", on the rock" : "")}");
    }

    public string Said(string name)
    {
        var made = HomesLand.Under(island.plan.made);
        var lines = made.shape.ways.Select((w, k) => ($"way {k}", w.points.Select(p => new Vector2(p.x, p.z)).ToList())).ToList();
        if (island.plan.planted is { } planted) lines.AddRange(planted.trodden.Select((t, k) => ($"footpath {k}", t.ToList())));
        lines.RemoveAll(l => l.Item2.Count < 2);
        var landings = IslandCheck.Landings(made.shape).Select(l => l.shore).ToList();
        foreach (var (shore, k) in landings.Select((s, k) => (s, k)))
        {
            if (lines.Count == 0) break;
            var near = lines.SelectMany(l => l.Item2).OrderBy(p => (p - shore).sqrMagnitude).First();
            float round = (near - shore).magnitude * 0.5f + 40f;
            Leg($"landing {k}", shore, near, p => (p - (near + shore) * 0.5f).magnitude < round);
        }
        foreach (var (what, line) in lines)
            foreach (bool back in new[] { false, true })
            {
                var stops = new List<Vector2> { line[0] };
                foreach (var p in line)
                    if ((p - stops[^1]).magnitude > Every) stops.Add(p);
                if (back) stops.Reverse();
                for (int k = 1; k < stops.Count; k++)
                {
                    Vector2 a = stops[k - 1], b = stops[k];
                    Leg(what + (back ? " back" : ""), a, b, p => (p - (a + b) * 0.5f).magnitude < (a - b).magnitude * 0.5f + Strays);
                }
            }
        return $"{name}: {landings.Count} landings, {lines.Count} ways, {legs} legs, {metres:0} m walked, {held} held\n{said}".TrimEnd();
    }
}
