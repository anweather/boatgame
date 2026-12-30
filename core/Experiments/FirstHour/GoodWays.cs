// Which worlds have a good way in for the last boat (LastBoatHome.WaterOf, LeadingPlace) and why the others have none: `first-hour <first> ways <last>` a line a world without one, each of the eleven lines through the gap with where it fails (how shallow it is and how far in, no room for the low lamp, none for one behind it and why), and whether a canoe comes from the open sea to the village's shore at all, by any way with Draught of water under her.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class GoodWays
{
    public const float Draught = 0.35f, Cell = 3f, Round = 260f;

    static Vector2 Turned(Vector2 v, float turn)
    {
        float a = turn * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a);
        return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c);
    }

    static string Along(Func<Vector2, float> height, Vector2 gap, Vector2 way, Func<Vector2, bool> taken, Func<Vector2, bool> house)
    {
        float least = float.MaxValue, at = 0f, t = -LeadingPlace.Outside;
        for (; t < LeadingPlace.Farthest; t += LeadingPlace.Step)
        {
            float h = height(gap + way * t);
            if (h > -LeadingPlace.Deep && Enumerable.Range(0, 11).Select(k => height(gap + way * (t + 4f * k))).TakeWhile(x => x >= -LeadingPlace.Deep - 0.3f).Any(x => x > LeadingPlace.StoneOver)) break;
            if (-h < least) (least, at) = (-h, t);
            if (least < LeadingPlace.Deep) return FormattableString.Invariant($"only {least:0.0} m deep {Mathf.Abs(at):0} m {(at < 0f ? "outside" : "inside")} the gap");
        }
        if (t >= LeadingPlace.Farthest) return "meets no shore";
        float shore = t;
        while (shore < LeadingPlace.Farthest && height(gap + way * shore) < LeadingPlace.StoneOver) shore += 1f;
        var stone = gap + way * shore;
        string On(Vector2 p) => house(p) ? "a house" : taken(p) ? "the village's round" : new Vector2(height(p + Vector2.right) - height(p - Vector2.right), height(p + Vector2.up) - height(p - Vector2.up)).magnitude * 0.5f >= LeadingPlace.Steepest ? "too steep" : null;
        if (On(stone) is { } low) return $"no room for the low lamp: {low}";
        var behind = new List<string>();
        for (float back = LeadingPlace.BackMost; back >= LeadingPlace.BackLeast; back -= LeadingPlace.BackStep)
        {
            var pole = stone + way * back;
            behind.Add(On(pole) ?? (height(pole) < height(stone) + LeadingPlace.PoleRises ? "no higher" : "hidden by the ground"));
        }
        return "no room behind the low lamp: " + string.Join(", ", behind.GroupBy(b => b).OrderByDescending(g => g.Count()).Select(g => g.Key));
    }

    static (bool comes, float narrow) Canoe(Func<Vector2, float> height, Vector2 gap, Vector2 village, Vector2 inward, float draught)
    {
        int n = Mathf.CeilToInt(Round * 2f / Cell);
        var from = gap - inward * 60f;
        var corner = (gap + village) * 0.5f - Vector2.one * Round;
        (int, int) Of(Vector2 p) => (Mathf.RoundToInt((p.x - corner.x) / Cell), Mathf.RoundToInt((p.y - corner.y) / Cell));
        var seen = new HashSet<(int, int)>();
        var next = new Queue<(int, int)>();
        next.Enqueue(Of(from));
        seen.Add(Of(from));
        float nearest = float.PositiveInfinity;
        while (next.Count > 0)
        {
            var (x, y) = next.Dequeue();
            var p = corner + new Vector2(x, y) * Cell;
            nearest = Mathf.Min(nearest, (p - village).magnitude);
            foreach (var (dx, dy) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var q = (x + dx, y + dy);
                if (q.Item1 < 0 || q.Item2 < 0 || q.Item1 > n || q.Item2 > n || seen.Contains(q) || height(corner + new Vector2(q.Item1, q.Item2) * Cell) > -draught) continue;
                seen.Add(q);
                next.Enqueue(q);
            }
        }
        return (nearest < float.PositiveInfinity, nearest);
    }

    public static IEnumerable<string> Of(int from, int to)
    {
        var all = Enumerable.Range(from, to - from + 1).AsParallel().AsOrdered().WithMergeOptions(ParallelMergeOptions.NotBuffered).Select(w =>
        {
            var island = IslandPlan.Home(w);
            var plan = HomeVillageLaid.PlanOf(island);
            if (island.Grown is not { } g) return $"{w}: the island is not grown";
            var houses = plan.huts.ConvertAll(h => (h.at, reach: Mathf.Max(h.wide, h.deep) * 0.6f));
            if (LeadingMarks.AtHome(island, houses) != null) return null;
            var inward = (g.origin - g.gap).normalized;
            bool House(Vector2 p) => houses.Exists(h => (p - h.at).magnitude < h.reach + LeadingMarks.ClearOfWalls);
            bool Taken(Vector2 p) => (p - island.village).magnitude < island.villageRound + LeadingMarks.ClearOfTheRound;
            var lines = Enumerable.Range(-5, 11).Select(k => (turn: k * 8, why: Along(island.Height, g.gap, Turned(inward, k * LeadingPlace.TurnStep), Taken, House)));
            float shore = Enumerable.Range(0, 100).Select(k => (k: k * 2f, h: island.Height(Vector2.Lerp(island.village, g.gap, k / 99f)))).Where(x => x.h < -Draught).Select(x => (Vector2.Lerp(island.village, g.gap, x.k / 198f) - island.village).magnitude).DefaultIfEmpty(float.NaN).First();
            string canoe = string.Join(", ", new[] { 0.35f, 0.6f, 0.95f }.Select(d => FormattableString.Invariant($"{d:0.00} m of water comes to {Canoe(island.Height, g.gap, island.village, inward, d).narrow:0} m of the fire")));
            return FormattableString.Invariant($"{w}: the gap {(g.gap - island.village).magnitude:0} m from the fire, {island.Height(g.gap):0.0} m; the shore {shore:0} m from the fire; a boat that needs {canoe}\n") + string.Join("\n", lines.GroupBy(l => l.why).Select(l => $"    {string.Join(",", l.Select(x => x.turn))} degrees: {l.Key}"));
        });
        int none = 0;
        foreach (string line in all)
        {
            if (line == null) continue;
            none++;
            yield return line;
        }
        yield return $"{none} of {to - from + 1} worlds, {from} to {to}, have no good way in";
    }
}
