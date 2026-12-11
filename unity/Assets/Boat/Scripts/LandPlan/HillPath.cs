using System.Collections.Generic;
using UnityEngine;

// The hill path (B81): worn ground from the home village up to the shrine at the top of the island, as numbers.
// It leaves the clearing between two huts and climbs with the slope, never straight up a steep one: across it
// at a gentle grade, turning back on itself in a hairpin where a leg has run long enough (switchbacks). Where
// it runs, and the grade, are the island's plan's (D2). The ground under it is cut and filled to its level, a
// bench a few metres wide; the top is levelled round the shrine. Pure arithmetic, like the plan it shapes.
public sealed class HillPath
{
    public const float AgainOff = 7f, AgainFrom = 10f, ShrineAside = 3.6f;
    public const float Worn = 0.85f, Flat = 3f, Eased = 3.5f, Pad = 5.5f, Step = 1f, LegsApart = 14f, Tread = 0.05f, Approach = 0.35f, Swing = 50f, Walkable = 0.6f, WalkableDrawn = 0.75f, Bend = 18f;
    public static readonly float[] Grades = { 0.15f, 0.12f, 0.18f, 0.1f, 0.21f };

    public readonly List<Vector3> points = new();
    public Vector3 top;
    public float grade, length, straight;
    public int turns;

    const float Bucket = 8f;
    Vector2 low, high;
    int across, down;
    List<int>[] buckets;

    public Vector2 Top => new Vector2(top.x, top.z);
    public Vector2 Start => new Vector2(points[0].x, points[0].z);
    public Vector2 StormShrine => Top + Vector2.right * ShrineAside;
    public Vector2 CalmStone => Top - Vector2.right * ShrineAside;
    public float Winds => straight > 0f ? length / straight : 0f;

    public HillPath Moved(float east)
    {
        var p = new HillPath { top = top + new Vector3(east, 0f, 0f), grade = grade, length = length, straight = straight, turns = turns, low = low + new Vector2(east, 0f), high = high + new Vector2(east, 0f), across = across, down = down, buckets = buckets };
        foreach (var point in points) p.points.Add(point + new Vector3(east, 0f, 0f));
        return p;
    }

    public static HillPath Find(IslandPlan plan)
    {
        if (plan.kind != IslandKind.High || plan.villageRound <= 0f || plan.hills == 0) return null;
        var summit = Summit(plan, out float peak);
        return Find(plan, summit, peak);
    }

    sealed class Again
    {
        public readonly List<Vector3> kept = new();
        public Vector2 going;
        public float steepest;
        public GrownHome grown;

        public bool Near(Vector2 xz) => grown.KeptOutside(xz) < AgainOff;

        public bool Clear(HillPath p)
        {
            for (int i = kept.Count; i < p.points.Count; i++)
                if (Near(new Vector2(p.points[i].x, p.points[i].z))) return false;
            return true;
        }
    }

    public static HillPath FoundAgain(IslandPlan plan, HillPath today, IslandPlan todays)
    {
        if (today == null || plan.Grown == null) return null;
        var again = new Again { grown = plan.Grown, steepest = today.Steepest(todays, out _) };
        int from = 1;
        for (int i = 0; i < today.points.Count; i++)
            if (plan.Grown.KeptOutside(new Vector2(today.points[i].x, today.points[i].z)) < AgainFrom) from = i + 1;
        if (from >= today.points.Count - 1) return today;
        from = Mathf.Max(from, 2);
        for (int i = 0; i < from; i++) again.kept.Add(today.points[i]);
        var last = again.kept[from - 1] - again.kept[from - 2];
        again.going = new Vector2(last.x, last.z).normalized;
        var was = plan.path;
        plan.path = null;
        float peak = plan.Height(today.Top);
        var found = Find(plan, today.Top, peak, again) ?? Relevelled(plan, today, peak, again);
        plan.path = was;
        return found ?? today;
    }

    static HillPath Relevelled(IslandPlan plan, HillPath today, float peak, Again again)
    {
        var line = Begun(plan, Vector2.zero, again);
        for (int i = again.kept.Count; i + 1 < today.points.Count; i++) line.Add(new Vector2(today.points[i].x, today.points[i].z));
        var p = Made(plan, line, today.Top, peak, today.grade, today.turns, again);
        return again.Clear(p) && p.Steepest(plan, out _) <= again.steepest && p.SteepestDrawn(plan) <= WalkableDrawn ? p : null;
    }

    static HillPath Find(IslandPlan plan, Vector2 summit, float peak, Again again = null)
    {
        var way = WayOut(plan, summit);
        float walkable = again != null ? Mathf.Min(Walkable, again.steepest) : Walkable;
        foreach (float g in Grades)
        {
            HillPath best = null;
            for (int sense = 1; sense >= -1; sense -= 2)
            {
                var p = Walk(plan, way, summit, peak, g, sense, again);
                if (p != null && again != null && !again.Clear(p)) p = null;
                if (p != null && (p.Steepest(plan, out _) > walkable || p.SteepestDrawn(plan) > WalkableDrawn)) p = null;
                if (p != null && p.Winds >= 1.5f && p.Winds <= 3.2f && (best == null || Mathf.Abs(p.Winds - 2f) < Mathf.Abs(best.Winds - 2f))) best = p;
            }
            if (best != null) return best;
        }
        return Searched(plan, way, summit, peak, again);
    }

    static readonly float[] Easier = { 0.15f, 0.12f, 0.18f, 0.1f, 0.21f, 0.24f, 0.27f, 0.08f, 0.3f };
    static readonly float[] Turning = { 1.5f, 0.8f, 3f };
    static readonly float[] Longest = { 3.2f, 4.5f, float.MaxValue };
    static readonly float[] Apart = { 9f, 0f };

    static HillPath Searched(IslandPlan plan, Vector2 wayOut, Vector2 summit, float peak, Again again)
    {
        float walkable = again != null ? Mathf.Min(Walkable, again.steepest) : Walkable;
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
                            if (p.Winds >= 1.5f && p.Winds <= most && p.LegsAtLeast(apart) && (again == null || again.Clear(p)) && p.Steepest(plan, out _) <= walkable && p.SteepestDrawn(plan) <= WalkableDrawn) return p;
                        }
        return null;
    }

    bool LegsAtLeast(float apart)
    {
        const float along = 40f;
        int skip = Mathf.CeilToInt(along / Step);
        for (int i = 0; i < points.Count; i++)
            for (int j = i + skip; j < points.Count; j++)
            {
                float dx = points[i].x - points[j].x, dz = points[i].z - points[j].z;
                if (dx * dx + dz * dz < apart * apart) return false;
            }
        return true;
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

    static List<Vector2> Begun(IslandPlan plan, Vector2 wayOut, Again again)
    {
        var line = new List<Vector2>();
        if (again != null)
            foreach (var q in again.kept) line.Add(new Vector2(q.x, q.z));
        else
            for (float r = 6f; r < 20f; r += Step) line.Add(plan.village + wayOut * r);
        return line;
    }

    static HillPath Search(IslandPlan plan, Ground ground, Vector2 wayOut, Vector2 summit, float peak, float g, float turnCost, bool bank, Again again)
    {
        int n = ground.n, ways = Across.Length;
        var line = Begun(plan, wayOut, again);
        var leaving = again != null ? again.going : wayOut;
        int start = ground.Nearest(line[line.Count - 1]);
        var cost = ground.cost;
        var from = ground.from;
        for (int i = 0; i < cost.Length; i++) cost[i] = float.MaxValue;
        var heap = new List<(float key, int state)>();
        int startWay = 0;
        float straightest = float.MinValue;
        for (int d = 0; d < ways; d++)
        {
            float along = Vector2.Dot(new Vector2(Across[d], Down[d]).normalized, leaving);
            if (along > straightest)
            {
                straightest = along;
                startWay = d;
            }
        }
        int first = start * ways + startWay;
        cost[first] = 0f;
        from[first] = -1;
        Push(heap, 0f, first);
        float padLevel = peak - 0.4f;
        int end = -1;
        while (heap.Count > 0)
        {
            var (key, state) = Pop(heap);
            int cell = state / ways, d0 = state % ways;
            float c0 = cost[state];
            if (key > c0 + Remaining(ground, cell, summit, padLevel, g) + 1e-3f) continue;
            var at = ground.At(cell % n, cell / n);
            if ((at - summit).magnitude < Pad * 0.9f)
            {
                end = state;
                break;
            }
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
                bool approach = (to - summit).magnitude <= Pad * 2f;
                float mid = Mathf.Abs(Mid(ground, at, to) - (h0 + h1) * 0.5f);
                if ((Mathf.Abs(h1 - h0) + mid * 2f) / run > (approach ? Approach : g)) continue;
                float c = c0 + run + turn * turnCost;
                int s = next * ways + d;
                if (c >= cost[s]) continue;
                cost[s] = c;
                from[s] = state;
                Push(heap, c + Remaining(ground, next, summit, padLevel, g), s);
            }
        }
        if (end < 0) return null;
        var cells = new List<int>();
        for (int s = end; s >= 0; s = from[s]) cells.Add(s);
        cells.Reverse();
        int turns = 0;
        for (int k = 1; k < cells.Count; k++)
        {
            int a = cells[k - 1] % ways, b = cells[k] % ways, t = Mathf.Abs(a - b);
            if (Mathf.Min(t, ways - t) >= ways / 4) turns++;
        }
        for (int k = 1; k < cells.Count; k++)
        {
            var a = k == 1 ? line[line.Count - 1] : ground.At(cells[k - 1] / ways % n, cells[k - 1] / ways / n);
            var b = ground.At(cells[k] / ways % n, cells[k] / ways / n);
            int steps = Mathf.Max(1, Mathf.RoundToInt((b - a).magnitude / Step));
            for (int q = 1; q <= steps; q++) line.Add(Vector2.Lerp(a, b, q / (float)steps));
        }
        return Made(plan, line, summit, peak, g, turns, again);
    }

    static float Remaining(Ground ground, int cell, Vector2 summit, float padLevel, float g)
    {
        var at = ground.At(cell % ground.n, cell / ground.n);
        float far = Mathf.Max(0f, (at - summit).magnitude - Pad * 0.9f);
        float climb = Mathf.Max(0f, padLevel - ground.h[cell] - Approach * Pad * 2f) / g;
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

    static Vector2 Summit(IslandPlan plan, out float peak)
    {
        peak = float.MinValue;
        var at = plan.centre;
        float reach = plan.radius * 1.4f;
        for (float z = -reach; z <= reach; z += 3f)
            for (float x = -reach; x <= reach; x += 3f)
            {
                var p = plan.centre + new Vector2(x, z);
                float h = plan.Height(p);
                if (h > peak)
                {
                    peak = h;
                    at = p;
                }
            }
        var rough = at;
        for (float z = -3f; z <= 3f; z += 0.5f)
            for (float x = -3f; x <= 3f; x += 0.5f)
            {
                var p = rough + new Vector2(x, z);
                float h = plan.Height(p);
                if (h > peak)
                {
                    peak = h;
                    at = p;
                }
            }
        return at;
    }

    static Vector2 WayOut(IslandPlan plan, Vector2 summit)
    {
        float facing = Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg;
        var toTop = (summit - plan.village).normalized;
        var best = toTop;
        float most = float.MinValue;
        for (int i = 0; i < 5; i++)
        {
            float a = (facing + 76f + i * 52f) * Mathf.Deg2Rad;
            var w = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            float d = Vector2.Dot(w, toTop);
            if (d > most)
            {
                most = d;
                best = w;
            }
        }
        return best;
    }

    static Vector2 Gradient(IslandPlan plan, Vector2 p)
    {
        const float d = 1.5f;
        float dx = plan.Height(p + new Vector2(d, 0f)) - plan.Height(p - new Vector2(d, 0f));
        float dz = plan.Height(p + new Vector2(0f, d)) - plan.Height(p - new Vector2(0f, d));
        return new Vector2(dx, dz) / (2f * d);
    }

    static HillPath Walk(IslandPlan plan, Vector2 wayOut, Vector2 summit, float peak, float g, int sense, Again again)
    {
        var line = Begun(plan, wayOut, again);
        var p = line[line.Count - 1];
        float leg = 0f, nearest = (summit - p).magnitude, sinceNearer = 0f;
        int s = sense, turns = 0;
        var going = again != null ? again.going : wayOut;
        for (int k = 0; k < 2500; k++)
        {
            if ((p - summit).magnitude < Pad * 0.9f) return Made(plan, line, summit, peak, g, turns, again);
            var grad = Gradient(plan, p);
            float slope = grad.magnitude;
            var toTop = (summit - p).normalized;
            bool approach = (p - summit).magnitude <= Pad * 2f;
            float swing = approach ? 0f : Swing * s * Mathf.Deg2Rad;
            var aim = toTop * Mathf.Cos(swing) + new Vector2(-toTop.y, toTop.x) * Mathf.Sin(swing);
            var way = aim;
            float rise = Vector2.Dot(grad, aim);
            float longest = Mathf.Lerp(20f, 38f, Seeded.Path(plan.seed, turns));
            if (Mathf.Abs(rise) > g && !approach)
            {
                way = Traverse(grad, aim, g * Mathf.Sign(rise), s);
                longest = Mathf.Max(longest, Mathf.Clamp(LegsApart * slope / g, 26f, 90f) * (Vector2.Dot(way, toTop) > 0.3f ? 1.5f : 0.7f));
            }
            if (!approach)
            {
                bool shore = plan.Height(p + way * 6f) < 2f;
                bool village = (p + way * 4f - plan.village).magnitude < plan.villageRound * 1.6f || again != null && again.Near(p + way * 4f);
                if (leg > 8f && (leg > longest || shore || village))
                {
                    s = -s;
                    leg = 0f;
                    turns++;
                    swing = -swing;
                    aim = toTop * Mathf.Cos(swing) + new Vector2(-toTop.y, toTop.x) * Mathf.Sin(swing);
                    rise = Vector2.Dot(grad, aim);
                    way = Mathf.Abs(rise) > g ? Traverse(grad, aim, g * Mathf.Sign(rise), s) : aim;
                }
                else if (shore && leg <= 8f) return null;
                leg += Step;
            }
            float angle = Vector2.SignedAngle(going, way);
            if (Mathf.Abs(angle) > Bend)
            {
                var up = Gradient(plan, p);
                float toward = Mathf.Abs(angle) > 150f ? Mathf.Sign(Vector2.SignedAngle(going, up.sqrMagnitude > 1e-6f ? up : toTop)) : Mathf.Sign(angle);
                float a = toward * Bend * Mathf.Deg2Rad;
                way = new Vector2(going.x * Mathf.Cos(a) - going.y * Mathf.Sin(a), going.x * Mathf.Sin(a) + going.y * Mathf.Cos(a));
            }
            going = way;
            p += way * Step;
            line.Add(p);
            float far = (summit - p).magnitude;
            if (far < nearest - 2f)
            {
                nearest = far;
                sinceNearer = 0f;
            }
            else if ((sinceNearer += Step) > 220f) return null;
        }
        return null;
    }

    static Vector2 Traverse(Vector2 grad, Vector2 toward, float grade, int side)
    {
        var aside = new Vector2(-toward.y, toward.x) * side;
        float along = Vector2.Dot(grad, toward), off = Vector2.Dot(grad, aside);
        float r = Mathf.Sqrt(along * along + off * off), d = Mathf.Atan2(off, along), turn = Mathf.Acos(Mathf.Clamp(grade / r, -1f, 1f));
        float best = float.MaxValue;
        foreach (float c in new[] { d + turn, d - turn })
        {
            float f = Mathf.Repeat(c, Mathf.PI * 2f);
            if (f < best) best = f;
        }
        return toward * Mathf.Cos(best) + aside * Mathf.Sin(best);
    }

    static HillPath Made(IslandPlan plan, List<Vector2> line, Vector2 summit, float peak, float g, int turns, Again again)
    {
        int held = again != null ? again.kept.Count : 0;
        line.Add(summit + (line[line.Count - 1] - summit).normalized * (Pad * 0.85f));
        var smooth = new List<Vector2>(line);
        for (int pass = 0; pass < 10; pass++)
            for (int i = Mathf.Max(1, held); i + 1 < smooth.Count; i++)
                smooth[i] = smooth[i] * 0.5f + (smooth[i - 1] + smooth[i + 1]) * 0.25f;
        var even = new List<Vector2> { smooth[0] };
        if (held > 0) even = new List<Vector2>(line.GetRange(0, held));
        float carry = 0f;
        for (int i = Mathf.Max(1, held); i < smooth.Count; i++)
        {
            var a = smooth[i - 1];
            var b = smooth[i];
            float seg = (b - a).magnitude;
            float t = Step - carry;
            while (t <= seg)
            {
                even.Add(a + (b - a) * (t / seg));
                t += Step;
            }
            carry = seg - (t - Step);
        }
        if ((even[even.Count - 1] - smooth[smooth.Count - 1]).magnitude > 0.2f) even.Add(smooth[smooth.Count - 1]);

        int n = even.Count;
        var level = new float[n];
        for (int i = 0; i < n; i++) level[i] = i < held ? again.kept[i].y : plan.Height(even[i]);
        for (int pass = 0; pass < 8; pass++)
            for (int i = Mathf.Max(1, held); i + 1 < n; i++)
                level[i] = level[i] * 0.5f + (level[i - 1] + level[i + 1]) * 0.25f;
        float padLevel = peak - 0.4f;
        if (held == 0) level[0] = plan.villageLevel;
        level[n - 1] = padLevel;
        float Most(Vector2 at) => (at - summit).magnitude < Pad * 2.4f ? Approach : g + 0.04f;
        for (int pass = 0; pass < 4; pass++)
        {
            for (int i = Mathf.Max(1, held); i < n; i++)
            {
                float most = Most(even[i]) * (even[i] - even[i - 1]).magnitude;
                level[i] = Mathf.Clamp(level[i], level[i - 1] - most, level[i - 1] + most);
            }
            for (int i = held; i < n; i++)
                if ((even[i] - summit).magnitude <= Pad * 1.3f) level[i] = padLevel;
            for (int i = n - 2; i >= held; i--)
            {
                float most = Most(even[i]) * (even[i + 1] - even[i]).magnitude;
                level[i] = Mathf.Clamp(level[i], level[i + 1] - most, level[i + 1] + most);
            }
            if (held == 0) level[0] = plan.villageLevel;
        }

        var path = new HillPath { grade = g, turns = turns, top = new Vector3(summit.x, padLevel, summit.y) };
        for (int i = 0; i < n; i++)
        {
            path.points.Add(new Vector3(even[i].x, level[i], even[i].y));
            if (i > 0) path.length += (even[i] - even[i - 1]).magnitude;
        }
        path.straight = (summit - even[0]).magnitude;
        path.Index();
        return path;
    }

    void Index()
    {
        float reach = Flat + Eased + 0.5f;
        low = new Vector2(float.MaxValue, float.MaxValue);
        high = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in points)
        {
            low = Vector2.Min(low, new Vector2(p.x, p.z));
            high = Vector2.Max(high, new Vector2(p.x, p.z));
        }
        low -= Vector2.one * (reach + Pad * 2f);
        high += Vector2.one * (reach + Pad * 2f);
        across = Mathf.CeilToInt((high.x - low.x) / Bucket) + 1;
        down = Mathf.CeilToInt((high.y - low.y) / Bucket) + 1;
        buckets = new List<int>[across * down];
        for (int i = 0; i + 1 < points.Count; i++)
        {
            float x0 = Mathf.Min(points[i].x, points[i + 1].x) - reach, x1 = Mathf.Max(points[i].x, points[i + 1].x) + reach;
            float z0 = Mathf.Min(points[i].z, points[i + 1].z) - reach, z1 = Mathf.Max(points[i].z, points[i + 1].z) + reach;
            for (int bz = Cell(z0, low.y); bz <= Cell(z1, low.y); bz++)
                for (int bx = Cell(x0, low.x); bx <= Cell(x1, low.x); bx++)
                {
                    int b = bz * across + bx;
                    (buckets[b] ??= new List<int>()).Add(i);
                }
        }
    }

    static int Cell(float v, float from) => Mathf.FloorToInt((v - from) / Bucket);

    public float From(Vector2 xz, out float level, out int segment)
    {
        level = 0f;
        segment = -1;
        if (buckets == null || xz.x < low.x || xz.y < low.y || xz.x > high.x || xz.y > high.y) return float.MaxValue;
        int bx = Cell(xz.x, low.x), bz = Cell(xz.y, low.y);
        if (bx < 0 || bz < 0 || bx >= across || bz >= down) return float.MaxValue;
        var list = buckets[bz * across + bx];
        if (list == null) return float.MaxValue;
        float best = float.MaxValue;
        foreach (int i in list)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).sqrMagnitude;
            if (d < best)
            {
                best = d;
                level = Mathf.Lerp(points[i].y, points[i + 1].y, t);
                segment = i;
            }
        }
        return best < float.MaxValue ? Mathf.Sqrt(best) : float.MaxValue;
    }

    public float From(Vector2 xz) => From(xz, out _, out _);

    public WornPath AsWorn(int seed)
    {
        var line = new List<Vector2>();
        foreach (var p in points) line.Add(new Vector2(p.x, p.z));
        return WornPath.Along(line, Worn, 1f, PathGround.Lawn, seed);
    }

    public float Graded(Vector2 xz, float h)
    {
        float k = (xz - Top).magnitude / Pad;
        if (k < 1.8f) h = Mathf.Lerp(top.y, h, Mathf.SmoothStep(0f, 1f, (k - 1f) / 0.8f));
        if (k < 1f) return h;
        float strength = Bench(xz, out float level);
        if (strength > 0f) h = Mathf.Lerp(h, level, strength * Mathf.SmoothStep(0f, 1f, (k - 1f) / 0.25f));
        return h;
    }

    float Bench(Vector2 xz, out float level)
    {
        level = 0f;
        if (buckets == null || xz.x < low.x || xz.y < low.y || xz.x > high.x || xz.y > high.y) return 0f;
        int bx = Cell(xz.x, low.x), bz = Cell(xz.y, low.y);
        if (bx < 0 || bz < 0 || bx >= across || bz >= down) return 0f;
        var list = buckets[bz * across + bx];
        if (list == null) return 0f;
        float strength = 0f, sum = 0f, weights = 0f;
        foreach (int i in list)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).magnitude;
            if (d >= Flat + Eased) continue;
            float w = 1f - Mathf.SmoothStep(0f, 1f, (d - Flat) / Eased);
            float near = d + 0.3f;
            float weight = w / (near * near * near * near);
            strength = Mathf.Max(strength, w);
            sum += Mathf.Lerp(points[i].y, points[i + 1].y, t) * weight;
            weights += weight;
        }
        if (weights > 0f) level = sum / weights;
        return strength;
    }

    public float Steepest(IslandPlan plan, out Vector2 where) => Steepest(plan, plan.Height, out where);

    public float SteepestDrawn(IslandPlan plan)
    {
        int n = plan.GridPoints(out float step);
        var heights = new Dictionary<int, float>();
        return Steepest(plan, xz => plan.DrawnAt(xz, n, step, heights), out _);
    }

    float Steepest(IslandPlan plan, System.Func<Vector2, float> ground, out Vector2 where)
    {
        var was = plan.path;
        plan.path = this;
        float most = 0f;
        where = Start;
        var before = Start;
        float h0 = ground(before);
        for (int i = 1; i < points.Count; i++)
        {
            var a = new Vector2(points[i - 1].x, points[i - 1].z);
            var b = new Vector2(points[i].x, points[i].z);
            for (int k = 1; k <= 4; k++)
            {
                var q = Vector2.Lerp(a, b, k / 4f);
                float h = ground(q), run = (q - before).magnitude;
                if (run > 1e-4f && Mathf.Abs(h - h0) / run > most)
                {
                    most = Mathf.Abs(h - h0) / run;
                    where = q;
                }
                before = q;
                h0 = h;
            }
        }
        plan.path = was;
        return most;
    }

    public Vector2 Side(int i)
    {
        int a = Mathf.Clamp(i - 1, 0, points.Count - 1), b = Mathf.Clamp(i + 1, 0, points.Count - 1);
        var along = new Vector2(points[b].x - points[a].x, points[b].z - points[a].z).normalized;
        return new Vector2(-along.y, along.x);
    }

    public Vector3 Ahead(Vector3 at, float by, ref int along)
    {
        var xz = new Vector2(at.x, at.z);
        float best = float.MaxValue;
        int from = along;
        for (int i = from; i + 1 < points.Count && i < from + 12; i++)
        {
            var a = new Vector2(points[i].x, points[i].z);
            var b = new Vector2(points[i + 1].x, points[i + 1].z);
            var ab = b - a;
            float t = Mathf.Clamp01(Vector2.Dot(xz - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
            float d = (a + ab * t - xz).sqrMagnitude;
            if (d < best)
            {
                best = d;
                along = i;
            }
        }
        float left = by;
        var p = points[along];
        for (int k = along + 1; k < points.Count; k++)
        {
            float seg = (points[k] - p).magnitude;
            if (seg >= left) return p + (points[k] - p) * (left / seg);
            left -= seg;
            p = points[k];
        }
        return points[points.Count - 1];
    }
}
