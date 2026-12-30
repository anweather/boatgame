// The way a walker finds from a river's mouth to its spring (#1756): over the ground as it is made and the stones laid on it, no steeper than a foot holds, wading where it is shallow and never swimming, slower in the water, on the steep and off the river; told metre by metre with the time it takes, so that a test, a page and a picture all go the same way.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWalk
{
    public const float Cell = 0.75f, Pace = 1.7f, Steepest = 0.95f, Deepest = 0.75f, WadesFrom = 0.12f, Strays = 3.5f;

    public readonly List<Vector3> way = new();
    public float seconds, length, waded, steepest, deepest;

    public Vector2 reached;

    public bool Found => way.Count > 0;

    public static RiverWalk Of(RiverLand land, RiverThings things, Vector2 from, Vector2 to, float within = 0f)
    {
        var walk = new RiverWalk();
        Vector2 low = Vector2.Min(land.low, Vector2.Min(from, to)) - Vector2.one * 14f, high = Vector2.Max(land.high, Vector2.Max(from, to)) + Vector2.one * 14f;
        int wide = (int)((high.x - low.x) / Cell) + 1, tall = (int)((high.y - low.y) / Cell) + 1;
        var ground = new float[wide * tall];
        var deep = new float[wide * tall];
        Sounded(land, low, wide, tall, within, ground, deep);
        foreach (var s in things.stones)
        {
            if (!s.stepping) continue;
            int i = Mathf.RoundToInt((s.at.x - low.x) / Cell), j = Mathf.RoundToInt((s.at.z - low.y) / Cell);
            if (i < 0 || j < 0 || i >= wide || j >= tall) continue;
            (ground[j * wide + i], deep[j * wide + i]) = (Mathf.Max(ground[j * wide + i], s.level + 0.1f), 0f);
        }
        int At(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y - low.y) / Cell), 0, tall - 1) * wide + Mathf.Clamp(Mathf.RoundToInt((p.x - low.x) / Cell), 0, wide - 1);
        int start = At(from), end = At(to);
        var best = new float[wide * tall];
        var came = new int[wide * tall];
        System.Array.Fill(best, float.MaxValue);
        var open = new SortedSet<(float cost, int at)>();
        best[start] = 0f;
        came[start] = -1;
        open.Add((0f, start));
        while (open.Count > 0)
        {
            var (cost, at) = open.Min;
            open.Remove((cost, at));
            if (at == end) break;
            int x = at % wide, y = at / wide;
            for (int k = 0; k < 8; k++)
            {
                int dx = k < 3 ? k - 1 : k < 5 ? (k - 3) * 2 - 1 : k - 6, dy = k < 3 ? -1 : k < 5 ? 0 : 1, i = x + dx, j = y + dy;
                if (i < 0 || j < 0 || i >= wide || j >= tall) continue;
                int next = j * wide + i;
                float far = Cell * (dx != 0 && dy != 0 ? 1.41421356f : 1f), rise = Mathf.Abs(ground[next] - ground[at]) / far;
                if (rise > Steepest || deep[next] > Deepest) continue;
                float slow = 1f + 1.1f * rise + (deep[next] > WadesFrom ? 0.6f + deep[next] * 1.2f : 0f), sum = cost + far / Pace * slow * (land.WaterNear(low + new Vector2(i, j) * Cell) ? 1f : Strays);
                if (sum >= best[next]) continue;
                if (best[next] < float.MaxValue) open.Remove((best[next], next));
                (best[next], came[next]) = (sum, at);
                open.Add((sum, next));
            }
        }
        if (best[end] == float.MaxValue)
        {
            walk.reached = Nearest(best, low, wide, to);
            return walk;
        }
        for (int at = end; at >= 0; at = came[at]) walk.way.Add(new Vector3(low.x + at % wide * Cell, ground[at], low.y + at / wide * Cell));
        walk.way.Reverse();
        walk.Told(p => deep[At(p)]);
        return walk;
    }

    static Vector2 Nearest(float[] best, Vector2 low, int wide, Vector2 to)
    {
        var (found, least) = (low, float.MaxValue);
        for (int at = 0; at < best.Length; at++)
        {
            var p = low + new Vector2(at % wide, at / wide) * Cell;
            if (best[at] < float.MaxValue && (p - to).sqrMagnitude < least) (found, least) = (p, (p - to).sqrMagnitude);
        }
        return found;
    }

    static void Sounded(RiverLand land, Vector2 low, int wide, int tall, float within, float[] ground, float[] deep)
    {
        GridRows.Each(tall, j =>
        {
            for (int i = 0; i < wide; i++)
            {
                if (within > 0f && !land.WaterNear(low + new Vector2(i, j) * Cell, 0f, within))
                {
                    deep[j * wide + i] = 100f;
                    continue;
                }
                var here = land.At(low + new Vector2(i, j) * Cell);
                (ground[j * wide + i], deep[j * wide + i]) = (here.ground, Mathf.Max(here.level > -100f ? here.Deep : 0f, here.ground < 0f ? -here.ground : 0f));
            }
        });
    }

    void Told(System.Func<Vector2, float> deep)
    {
        for (int k = 1; k < way.Count; k++)
        {
            Vector3 a = way[k - 1], b = way[k];
            float far = new Vector2(b.x - a.x, b.z - a.z).magnitude, wet = deep(new Vector2(b.x, b.z));
            length += far;
            seconds += far / Pace * (1f + 1.1f * Mathf.Abs(b.y - a.y) / far + (wet > WadesFrom ? 0.6f + wet * 1.2f : 0f));
            if (wet > WadesFrom) waded += far;
            steepest = Mathf.Max(steepest, Mathf.Abs(b.y - a.y) / far);
            deepest = Mathf.Max(deepest, wet);
        }
    }
}
