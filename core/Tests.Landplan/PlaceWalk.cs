// A sailor on foot in a built place (#1557): the place's solid boxes and its drawn ground looked down on as the sailor's own feet do (the highest top under a look from 3 m over them, a box the look starts in not met), walked out from its front over every step the sailor's rule allows, a body's width clear of what stands higher than a step and head room over it, down a drop but not back up it; then which rooms' floors were stood on, which places stood on have no way back out, and where a jump's higher look would lift a body through what is over it.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlaceWalk
{
    public const float Cell = 0.1f, Look = 3f, JumpLook = 4f, Body = 0.28f, Head = 1.8f, Over = 0.5f, Sub = 0.02f, Drop = 3f, Bin = 1f;

    readonly SitePlace place;
    readonly Func<Vector2, float> ground;
    readonly float half;
    readonly int n, bins;
    readonly List<PlaceSolid>[] binned;
    readonly Dictionary<(int, int), List<(float y, int id)>> stands = new();
    public readonly List<(int i, int j, float y)> states = new();
    readonly List<List<int>> from = new();
    public int trapped;
    public Vector3 firstTrapped;

    public PlaceWalk(SitePlace place, Func<Vector2, float> ground, float past = 2f)
    {
        this.place = place;
        this.ground = ground;
        half = place.side * 0.5f + past;
        n = Mathf.CeilToInt(half * 2f / Cell);
        bins = Mathf.CeilToInt(half * 2f / Bin) + 1;
        binned = new List<PlaceSolid>[bins * bins];
        for (int k = 0; k < binned.Length; k++) binned[k] = new List<PlaceSolid>();
        foreach (var s in place.solids)
        {
            var c = s.at - place.Middle;
            int x0 = BinOf(c.x - s.Reach), x1 = BinOf(c.x + s.Reach), z0 = BinOf(c.z - s.Reach), z1 = BinOf(c.z + s.Reach);
            for (int j = z0; j <= z1; j++)
                for (int i = x0; i <= x1; i++) binned[j * bins + i].Add(s);
        }
        Flood();
        WaysBack();
    }

    int BinOf(float v) => Mathf.Clamp(Mathf.FloorToInt((v + half) / Bin), 0, bins - 1);

    public Vector2 At(int i, int j) => new Vector2((i + 0.5f) * Cell - half, (j + 0.5f) * Cell - half);

    public float Feet(Vector2 p, float y, float look)
    {
        float best = ground(p);
        if (best > y + look) best = float.MinValue;
        foreach (var s in binned[BinOf(p.y) * bins + BinOf(p.x)])
            if (s.Upright(p.x + place.Middle.x, p.y + place.Middle.z, out _, out float hi) && hi <= y + look && hi > best) best = hi;
        return best;
    }

    static readonly Vector2[] Round = Rounds();

    static Vector2[] Rounds()
    {
        var r = new Vector2[13];
        for (int k = 0; k < 12; k++) r[k] = new Vector2(Mathf.Cos(k * Mathf.PI / 6f), Mathf.Sin(k * Mathf.PI / 6f)) * Body;
        return r;
    }

    bool Clear(Vector2 p, float y)
    {
        foreach (var off in Round)
        {
            var q = p + off;
            foreach (var s in binned[BinOf(q.y) * bins + BinOf(q.x)])
                if (s.Upright(q.x + place.Middle.x, q.y + place.Middle.z, out float lo, out float hi) && hi > y + Over && lo < y + Head) return false;
        }
        return true;
    }

    bool Goes(Vector2 a, float y, Vector2 b, out float at)
    {
        at = y;
        float run = (b - a).magnitude;
        int subs = Mathf.CeilToInt(run / Sub);
        for (int k = 1; k <= subs; k++)
        {
            var p = Vector2.Lerp(a, b, k / (float)subs);
            float g = Feet(p, at, Look);
            if (g - at >= Mathf.Max(run / subs * 1.5f, 0.02f) || at - g > Drop) return false;
            at = g;
        }
        return Clear(b, at);
    }

    int Stand(int i, int j, float y, Queue<int> todo)
    {
        if (!stands.TryGetValue((i, j), out var here)) stands[(i, j)] = here = new List<(float, int)>();
        foreach (var (at, id) in here)
            if (Mathf.Abs(at - y) < 0.05f) return id;
        int made = states.Count;
        here.Add((y, made));
        states.Add((i, j, y));
        from.Add(new List<int>());
        todo.Enqueue(made);
        return made;
    }

    readonly List<int> outside = new();

    void Flood()
    {
        var todo = new Queue<int>();
        for (int i = 0; i < n; i += 4)
        {
            var p = At(i, 0);
            float y = ground(p);
            if (Clear(p, y)) outside.Add(Stand(i, 0, y, todo));
        }
        while (todo.Count > 0)
        {
            int k = todo.Dequeue();
            var (i, j, y) = states[k];
            var p = At(i, j);
            for (int w = 0; w < 4; w++)
            {
                int a = i + (w == 0 ? 1 : w == 1 ? -1 : 0), b = j + (w == 2 ? 1 : w == 3 ? -1 : 0);
                if (a < 0 || b < 0 || a >= n || b >= n || !Goes(p, y, At(a, b), out float at)) continue;
                from[Stand(a, b, at, todo)].Add(k);
            }
        }
    }

    void WaysBack()
    {
        var back = new bool[states.Count];
        var todo = new Queue<int>();
        foreach (int k in outside)
            if (!back[k])
            {
                back[k] = true;
                todo.Enqueue(k);
            }
        while (todo.Count > 0)
            foreach (int k in from[todo.Dequeue()])
                if (!back[k])
                {
                    back[k] = true;
                    todo.Enqueue(k);
                }
        for (int k = 0; k < back.Length; k++)
        {
            if (back[k]) continue;
            var (i, j, y) = states[k];
            if (trapped++ == 0) firstTrapped = new Vector3(At(i, j).x, y, At(i, j).y);
        }
    }

    public float ShareStoodOn(KitRoom room)
    {
        int cells = 0, stood = 0;
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
            {
                var p = At(i, j);
                if (!room.Holds(p.x + place.Middle.x, p.y + place.Middle.z)) continue;
                cells++;
                if (stands.TryGetValue((i, j), out var here) && here.Exists(s => Mathf.Abs(s.y - room.lo.y) < 0.35f)) stood++;
            }
        return cells == 0 ? 0f : stood / (float)cells;
    }

    public int Lifted(out Vector3 first)
    {
        int lifted = 0;
        first = default;
        foreach (var (i, j, y) in states)
        {
            var p = At(i, j);
            if (Feet(p, y, JumpLook) <= y + 1.05f) continue;
            if (lifted++ == 0) first = new Vector3(p.x, y, p.y);
        }
        return lifted;
    }
}
