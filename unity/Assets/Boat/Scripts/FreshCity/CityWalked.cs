using System;
using System.Collections.Generic;
using UnityEngine;

// Where feet get to in a fresh city from its landing (#1794): over the ground as levelled and along the streets at their height, half a metre a step and never up or down more than StepUp at once, through no house. A door is reached when they come before it at its own height.
public sealed class CityWalked
{
    public const float StepUp = 0.45f, DoorWithin = 1.6f, DoorStep = 0.8f, PastTheEdge = 0.2f;

    readonly LandField g;
    readonly float doorStep;
    readonly float[] high;
    readonly bool[] reached;

    public CityWalked(Levelled level, FreshPlots plots)
    {
        g = level.ground;
        doorStep = LashedGround.StepOf(level.Recipe, DoorStep);
        high = new float[g.v.Length];
        reached = new bool[g.v.Length];
        for (int c = 0; c < high.Length; c++) high[c] = float.NaN;
        foreach (var w in level.ways)
            for (int k = 1; k < w.line.Count; k++) Along(w, k);
        for (int c = 0; c < high.Length; c++)
            if (float.IsNaN(high[c]) && g.v[c] > 0.3f) high[c] = g.v[c];
        foreach (var h in plots.all)
        {
            var box = new SquareOblong(h.at, h.front, h.wide - 0.4f, h.deep - 0.4f);
            foreach (int c in Box(h.at, h.at, (h.wide + h.deep) * 0.5f))
                if (box.Off(g.At(c)) <= 0f) high[c] = float.NaN;
        }
        Spread(level.courts[0].at);
    }

    void Along(FreshWay w, int k)
    {
        Vector2 a = w.Flat(k - 1), b = w.Flat(k);
        foreach (int c in Box(a, b, w.half + PastTheEdge))
        {
            var at = g.At(c);
            if (FreshLines.Off(at, a, b) > w.half + PastTheEdge) continue;
            float share = Mathf.Clamp01(Vector2.Dot(at - a, b - a) / Mathf.Max(1e-4f, (b - a).sqrMagnitude)), y = Mathf.Lerp(w.line[k - 1].y, w.line[k].y, share);
            if (float.IsNaN(high[c]) || Mathf.Abs(y - g.v[c]) < Mathf.Abs(high[c] - g.v[c])) high[c] = y;
        }
    }

    void Spread(Vector2 from)
    {
        var open = new Queue<int>();
        foreach (int c in Box(from, from, 2f)) Into(open, c, high[c]);
        while (open.Count > 0)
        {
            int c = open.Dequeue(), x = c % g.wide, y = c / g.wide;
            if (x > 0) Into(open, c - 1, high[c]);
            if (y > 0) Into(open, c - g.wide, high[c]);
            if (x < g.wide - 1) Into(open, c + 1, high[c]);
            if (y < g.wide - 1) Into(open, c + g.wide, high[c]);
        }
    }

    void Into(Queue<int> open, int c, float from)
    {
        if (reached[c] || float.IsNaN(high[c]) || Mathf.Abs(high[c] - from) > StepUp) return;
        reached[c] = true;
        open.Enqueue(c);
    }

    public bool Came(Vector2 p) => g.Holds(p) && reached[g.CellOf(p)];

    public float High(Vector2 p) => high[g.CellOf(p)];

    public bool ToTheDoor(FreshPlot h)
    {
        var door = h.at + h.front * (h.deep * 0.5f + 0.4f);
        foreach (int c in Box(door, door, DoorWithin))
            if (reached[c] && (g.At(c) - door).magnitude < DoorWithin && Mathf.Abs(high[c] - h.y) < doorStep) return true;
        return false;
    }

    IEnumerable<int> Box(Vector2 a, Vector2 b, float past)
    {
        var reach = new Vector2(past, past);
        int low = g.CellOf(Vector2.Min(a, b) - reach), top = g.CellOf(Vector2.Max(a, b) + reach);
        for (int j = low / g.wide; j <= top / g.wide; j++)
            for (int i = low % g.wide; i <= top % g.wide; i++) yield return j * g.wide + i;
    }
}
