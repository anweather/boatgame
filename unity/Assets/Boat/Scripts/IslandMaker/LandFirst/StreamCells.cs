using System.Collections.Generic;
using UnityEngine;

// Where the streams of worn land run (#1794): how far each cell near one is from its middle and how high over its water, kept for those cells alone; a place is wet where both, read between the cells as the planner read them, are under a stream's half width and depth.
public sealed class StreamCells
{
    public const float Half = 0.8f, Deep = 1f;

    readonly int wide;
    readonly float cell;
    readonly Vector2 from;
    readonly Dictionary<int, Vector2> near = new();
    public StreamRuns runs;

    public StreamCells(LandField to, LandField over)
    {
        (wide, cell, from) = (to.wide, to.cell, to.from);
        for (int c = 0; c < to.v.Length; c++)
        {
            if (c % wide == wide - 1 || c / wide == wide - 1 || Mathf.Min(Mathf.Min(to.v[c], to.v[c + 1]), Mathf.Min(to.v[c + wide], to.v[c + wide + 1])) >= Half) continue;
            foreach (int o in new[] { c, c + 1, c + wide, c + wide + 1 }) near[o] = new Vector2(to.v[o], over.v[o]);
        }
    }

    public bool Wet(Vector2 p)
    {
        if (near.Count == 0 || p.x < from.x || p.y < from.y || p.x > from.x + (wide - 1) * cell || p.y > from.y + (wide - 1) * cell) return false;
        float x = Mathf.Clamp((p.x - from.x) / cell, 0f, wide - 1.001f), y = Mathf.Clamp((p.y - from.y) / cell, 0f, wide - 1.001f);
        int i = (int)x, j = (int)y, c = j * wide + i;
        if (!near.TryGetValue(c, out var a) || !near.TryGetValue(c + 1, out var b) || !near.TryGetValue(c + wide, out var d) || !near.TryGetValue(c + wide + 1, out var e)) return false;
        return Mathf.Lerp(Mathf.Lerp(a.x, b.x, x - i), Mathf.Lerp(d.x, e.x, x - i), y - j) < Half && Mathf.Lerp(Mathf.Lerp(a.y, b.y, x - i), Mathf.Lerp(d.y, e.y, x - i), y - j) < Deep;
    }
}
