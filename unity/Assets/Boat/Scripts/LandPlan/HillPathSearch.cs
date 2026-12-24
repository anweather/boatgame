using System.Collections.Generic;
using UnityEngine;

// The hill path searched for where walking up the slope found none (B81): the cheapest way over a grid of the island's ground, a heap of states (a cell and one of sixteen ways into it), each turn costing, no step steeper than the grade asked, grade after grade and looser and looser until one winds little enough and keeps its legs apart.
public static class HillPathSearch
{
    static readonly float[] Easier = { 0.15f, 0.12f, 0.18f, 0.1f, 0.21f, 0.24f, 0.27f, 0.08f, 0.3f };
    static readonly float[] Turning = { 1.5f, 0.8f, 3f };
    static readonly float[] Longest = { 3.2f, 4.5f, float.MaxValue };
    static readonly float[] Apart = { 9f, 0f };

    internal static HillPath Searched(IslandPlan plan, Vector2 wayOut, Vector2 summit, float peak, HillPathFound.Again again)
    {
        float walkable = again != null ? Mathf.Min(HillPath.Walkable, again.steepest) : HillPath.Walkable;
        var ground = new Ground(plan);
        var found = new HillPath[2, Easier.Length, Turning.Length];
        var tried = new bool[2, Easier.Length, Turning.Length];
        foreach (float apart in Apart)
            foreach (float most in Longest)
                for (int bank = 0; bank < 2; bank++)
                    for (int g = 0; g < Easier.Length; g++)
                        for (int t = 0; t < Turning.Length; t++)
                        {
                            if (!tried[bank, g, t])
                            {
                                tried[bank, g, t] = true;
                                found[bank, g, t] = Search(plan, ground, wayOut, summit, peak, Easier[g], Turning[t], bank == 1, again);
                            }
                            var p = found[bank, g, t];
                            if (p == null) break;
                            if (p.Winds >= 1.5f && p.Winds <= most && p.LegsAtLeast(apart) && (again == null || again.Clear(p)) && p.Steepest(plan, out _) <= walkable && p.SteepestDrawn(plan) <= HillPath.WalkableDrawn) return p;
                        }
        return null;
    }

    sealed class Ground
    {
        public const float Cell = 2f;
        public readonly Vector2 low;
        public readonly int n;
        public readonly float[] h, cost;
        public readonly int[] from;

        public Ground(IslandPlan plan)
        {
            float reach = plan.radius * 1.5f;
            low = plan.Anchor - Vector2.one * reach;
            n = Mathf.CeilToInt(reach * 2f / Cell) + 1;
            h = new float[n * n];
            cost = new float[n * n * Across.Length];
            from = new int[n * n * Across.Length];
            for (int j = 0; j < n; j++)
                for (int i = 0; i < n; i++)
                    h[j * n + i] = plan.Height(At(i, j));
        }

        public Vector2 At(int i, int j) => low + new Vector2(i, j) * Cell;

        public int Nearest(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.y - low.y) / Cell), 0, n - 1) * n + Mathf.Clamp(Mathf.RoundToInt((p.x - low.x) / Cell), 0, n - 1);
    }

    static readonly int[] Across = { 1, 2, 1, 1, 0, -1, -1, -2, -1, -2, -1, -1, 0, 1, 1, 2 };
    static readonly int[] Down = { 0, 1, 1, 2, 1, 2, 1, 1, 0, -1, -1, -2, -1, -2, -1, -1 };

    static HillPath Search(IslandPlan plan, Ground ground, Vector2 wayOut, Vector2 summit, float peak, float g, float turnCost, bool bank, HillPathFound.Again again)
    {
        var line = HillPathFound.Begun(plan, wayOut, again);
        int start = ground.Nearest(line[line.Count - 1]) * Across.Length + WayNearest(again != null ? again.going : wayOut);
        int end = Cheapest(plan, ground, start, wayOut, summit, peak - 0.4f, g, turnCost, bank, again);
        if (end < 0) return null;
        var states = new List<int>();
        for (int s = end; s >= 0; s = ground.from[s]) states.Add(s);
        states.Reverse();
        Walked(ground, states, line);
        return HillPathFound.Made(plan, line, summit, peak, g, Turns(states), again);
    }

    static int WayNearest(Vector2 leaving)
    {
        int nearest = 0;
        float straightest = float.MinValue;
        for (int d = 0; d < Across.Length; d++)
        {
            float along = Vector2.Dot(new Vector2(Across[d], Down[d]).normalized, leaving);
            if (along > straightest)
            {
                straightest = along;
                nearest = d;
            }
        }
        return nearest;
    }

    static int Turns(List<int> states)
    {
        int ways = Across.Length, turns = 0;
        for (int k = 1; k < states.Count; k++)
        {
            int t = Mathf.Abs(states[k - 1] % ways - states[k] % ways);
            if (Mathf.Min(t, ways - t) >= ways / 4) turns++;
        }
        return turns;
    }

    static void Walked(Ground ground, List<int> states, List<Vector2> line)
    {
        int n = ground.n, ways = Across.Length;
        for (int k = 1; k < states.Count; k++)
        {
            var a = k == 1 ? line[line.Count - 1] : ground.At(states[k - 1] / ways % n, states[k - 1] / ways / n);
            var b = ground.At(states[k] / ways % n, states[k] / ways / n);
            int steps = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / HillPath.Step));
            for (int q = 1; q <= steps; q++) line.Add(Vector2.Lerp(a, b, q / (float)steps));
        }
    }

    static int Cheapest(IslandPlan plan, Ground ground, int first, Vector2 wayOut, Vector2 summit, float padLevel, float g, float turnCost, bool bank, HillPathFound.Again again)
    {
        int n = ground.n, ways = Across.Length;
        var cost = ground.cost;
        var from = ground.from;
        for (int i = 0; i < cost.Length; i++) cost[i] = float.MaxValue;
        var heap = new List<(float key, int state)>();
        cost[first] = 0f;
        from[first] = -1;
        Push(heap, 0f, first);
        while (heap.Count > 0)
        {
            var (key, state) = Pop(heap);
            int cell = state / ways, d0 = state % ways;
            float c0 = cost[state];
            if (key > c0 + Remaining(ground, cell, summit, padLevel, g) + 1e-3f) continue;
            var at = ground.At(cell % n, cell / n);
            if ((at - summit).magnitude < HillPath.Pad * 0.9f)
                return state;
            float h0 = ground.h[cell];
            for (int d = 0; d < ways; d++)
            {
                int turn = Mathf.Abs(d - d0);
                turn = Mathf.Min(turn, ways - turn);
                if (turn > ways / 2 - 1) continue;
                int i = cell % n + Across[d], j = cell / n + Down[d];
                if (i < 0 || j < 0 || i >= n || j >= n) continue;
                int next = j * n + i;
                var to = ground.At(i, j);
                float h1 = ground.h[next];
                if (h1 < 2f || !Open(plan, wayOut, to, bank) || again != null && again.Near(to)) continue;
                float run = (to - at).magnitude;
                bool approach = (to - summit).magnitude <= HillPath.Pad * 2f;
                float mid = Mathf.Abs(Mid(ground, at, to) - (h0 + h1) * 0.5f);
                if ((Mathf.Abs(h1 - h0) + mid * 2f) / run > (approach ? HillPath.Approach : g)) continue;
                float c = c0 + run + turn * turnCost;
                int s = next * ways + d;
                if (c >= cost[s]) continue;
                cost[s] = c;
                from[s] = state;
                Push(heap, c + Remaining(ground, next, summit, padLevel, g), s);
            }
        }
        return -1;
    }

    static float Remaining(Ground ground, int cell, Vector2 summit, float padLevel, float g)
    {
        var at = ground.At(cell % ground.n, cell / ground.n);
        float far = Mathf.Max(0f, (at - summit).magnitude - HillPath.Pad * 0.9f);
        float climb = Mathf.Max(0f, padLevel - ground.h[cell] - HillPath.Approach * HillPath.Pad * 2f) / g;
        return Mathf.Max(far, climb);
    }

    static float Mid(Ground ground, Vector2 a, Vector2 b)
    {
        float x = ((a.x + b.x) * 0.5f - ground.low.x) / Ground.Cell, z = ((a.y + b.y) * 0.5f - ground.low.y) / Ground.Cell;
        int i = Mathf.Clamp(Mathf.FloorToInt(x), 0, ground.n - 2), j = Mathf.Clamp(Mathf.FloorToInt(z), 0, ground.n - 2);
        float fx = x - i, fz = z - j;
        int n = ground.n;
        return Mathf.Lerp(Mathf.Lerp(ground.h[j * n + i], ground.h[j * n + i + 1], fx), Mathf.Lerp(ground.h[(j + 1) * n + i], ground.h[(j + 1) * n + i + 1], fx), fz);
    }

    static bool Open(IslandPlan plan, Vector2 wayOut, Vector2 at, bool bank)
    {
        var off = at - plan.village;
        if (off.magnitude >= plan.villageRound * (bank ? 1.05f : 1.6f)) return true;
        float along = Vector2.Dot(off, wayOut);
        return along > 18f && Mathf.Abs(Vector2.Dot(off, new Vector2(-wayOut.y, wayOut.x))) < 3f;
    }

    static void Push(List<(float key, int state)> heap, float key, int state)
    {
        heap.Add((key, state));
        int i = heap.Count - 1;
        while (i > 0)
        {
            int up = (i - 1) / 2;
            if (!Before(heap[i], heap[up])) break;
            (heap[i], heap[up]) = (heap[up], heap[i]);
            i = up;
        }
    }

    static (float key, int state) Pop(List<(float key, int state)> heap)
    {
        var top = heap[0];
        int last = heap.Count - 1;
        heap[0] = heap[last];
        heap.RemoveAt(last);
        int i = 0;
        while (true)
        {
            int l = i * 2 + 1, r = l + 1, m = i;
            if (l < heap.Count && Before(heap[l], heap[m])) m = l;
            if (r < heap.Count && Before(heap[r], heap[m])) m = r;
            if (m == i) break;
            (heap[i], heap[m]) = (heap[m], heap[i]);
            i = m;
        }
        return top;
    }

    static bool Before((float key, int state) a, (float key, int state) b) => a.key < b.key || (a.key == b.key && a.state < b.state);
}
