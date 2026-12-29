using System.Collections.Generic;
using UnityEngine;

// How feet found their way on the castle island (#1823): the easiest line between two places over the worn land, dear where it is steeper than the way allows, along a steep side, in water or over what is barred; then one point every `Every` metres of it, for CastleIsleWay to bend smoothly through.
public static class CastleIsleRoute
{
    const float Every = 21f;
    const int W = CastleIsleWorn.Wide;
    static readonly (int x, int y)[] steps = { (1, 0), (0, 1), (-1, 0), (0, -1), (1, 1), (1, -1), (-1, 1), (-1, -1), (2, 1), (1, 2), (-1, 2), (-2, 1), (-2, -1), (-1, -2), (1, -2), (2, -1), (3, 1), (3, -1), (-3, 1), (-3, -1), (1, 3), (-1, 3), (1, -3), (-1, -3), (3, 2), (2, 3), (-3, 2), (-2, 3), (3, -2), (2, -3), (-3, -2), (-2, -3) };

    public static List<Vector2> Find(CastleIsleWorn worn, Vector2 from, Vector2 to, float highFrom, float highTo, float steepest, System.Func<Vector2, float> dear)
    {
        int Cell(Vector2 p) => (Mathf.RoundToInt(p.y / CastleIsleWorn.Cell) + W / 2) * W + Mathf.RoundToInt(p.x / CastleIsleWorn.Cell) + W / 2;
        int start = Cell(from), goal = Cell(to);
        if ((from - to).magnitude < 7f) return new List<Vector2> { from, to };
        var cost = new float[W * W];
        var back = new int[W * W];
        for (int c = 0; c < cost.Length; c++) cost[c] = float.MaxValue;
        float H(int c) => c == start ? highFrom : c == goal ? highTo : worn.high[c];
        var open = new Nearest();
        cost[start] = 0f;
        back[start] = -1;
        open.Put(start, 0f);
        while (open.Take(out int c, out float was))
        {
            if (was > cost[c]) continue;
            if (c == goal) break;
            int i = c % W, j = c / W;
            var p = CastleIsleWorn.At(c);
            float here = H(c), much = dear(p);
            foreach (var (x, y) in steps)
            {
                int a = i + x, b = j + y;
                if (a < 2 || b < 2 || a > W - 3 || b > W - 3) continue;
                int n = b * W + a;
                float l = Mathf.Sqrt(x * x + y * y) * CastleIsleWorn.Cell, rise = Mathf.Abs(H(n) - here) / l / steepest;
                float ex = (worn.high[c + 1] - worn.high[c - 1]) / 8f, ey = (worn.high[c + W] - worn.high[c - W]) / 8f, side = Mathf.Abs(ex * y - ey * x) * CastleIsleWorn.Cell / l;
                float sum = was + l * (1f + 1.2f * rise * rise + (rise > 0.85f ? 120f * (rise - 0.85f) : 0f) + 1.4f * side * side) * much;
                if (sum >= cost[n]) continue;
                cost[n] = sum;
                back[n] = c;
                open.Put(n, sum);
            }
        }
        var line = new List<Vector2>();
        for (int c = goal; c >= 0; c = back[c]) line.Add(CastleIsleWorn.At(c));
        line.Reverse();
        line[0] = from;
        line[line.Count - 1] = to;
        return Thinned(line);
    }

    static List<Vector2> Thinned(List<Vector2> line)
    {
        float run = 0f;
        for (int k = 1; k < line.Count; k++) run += (line[k] - line[k - 1]).magnitude;
        int n = Mathf.Max(1, Mathf.RoundToInt(run / Every));
        var kept = new List<Vector2>();
        float had = 0f;
        int seg = 1;
        for (int k = 0; k <= n; k++)
        {
            float want = run * k / n;
            while (seg < line.Count - 1 && had + (line[seg] - line[seg - 1]).magnitude < want) had += (line[seg] - line[seg++ - 1]).magnitude;
            kept.Add(Vector2.Lerp(line[seg - 1], line[seg], (want - had) / (line[seg] - line[seg - 1]).magnitude));
        }
        return kept;
    }

    public static List<Vector2> Eased(List<Vector2> kept)
    {
        for (int turn = 0; turn < 4; turn++)
            for (int k = 1; k + 1 < kept.Count; k++) kept[k] = Vector2.Lerp(kept[k], (kept[k - 1] + kept[k + 1]) * 0.5f, 0.5f);
        return kept;
    }

    sealed class Nearest
    {
        readonly List<(int cell, float cost)> all = new();

        public void Put(int cell, float cost)
        {
            int k = all.Count;
            all.Add((cell, cost));
            for (int up = (k - 1) / 2; k > 0 && all[up].cost > cost; k = up, up = (k - 1) / 2) (all[k], all[up]) = (all[up], all[k]);
        }

        public bool Take(out int cell, out float cost)
        {
            (cell, cost) = all.Count > 0 ? all[0] : (-1, 0f);
            if (all.Count == 0) return false;
            var last = all[^1];
            all.RemoveAt(all.Count - 1);
            if (all.Count == 0) return true;
            all[0] = last;
            for (int k = 0; ;)
            {
                int low = 2 * k + 1;
                if (low >= all.Count) return true;
                if (low + 1 < all.Count && all[low + 1].cost < all[low].cost) low++;
                if (all[low].cost >= last.cost) return true;
                (all[k], all[low]) = (all[low], all[k]);
                k = low;
            }
        }
    }
}
