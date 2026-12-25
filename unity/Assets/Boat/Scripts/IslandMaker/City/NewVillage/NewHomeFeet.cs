using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Linq;
using UnityEngine;

// How somebody walks in the new village (#1631, 206): round whatever stands or will stand there and rather on the worn ways than on the grass, which is what wears them. A half-metre grid over the village and its shore, blocked where a body cannot be (the homes, the pieces, the shore's things, what comes later: NewHomeLife), and the shortest way over it with a metre of grass dearer than a metre of path, pulled straight where nothing is in between. Made once a plan; a way once found is kept. The same on every machine.
public sealed class NewHomeFeet
{
    public const float Cell = 0.5f, Body = 0.32f, OffTheWay = 1.45f, UnderARoof = 6f, Post = 0.12f, Past = 34f, Wade = 0.25f, Steepest = 1.1f;
    static readonly (int x, int y, float far)[] next = { (1, 0, 1f), (-1, 0, 1f), (0, 1, 1f), (0, -1, 1f), (1, 1, 1.4142f), (1, -1, 1.4142f), (-1, 1, 1.4142f), (-1, -1, 1.4142f) };

    readonly HomeVillagePlan plan;
    readonly int across, up;
    readonly Vector2 from;
    readonly float[] cost, high;
    readonly ConcurrentDictionary<(int, int), List<Vector2>> found = new();
    readonly Lazy<(int[] of, int[] cells, int widest)> grounds;

    static readonly ConditionalWeakTable<HomeVillagePlan, NewHomeFeet> known = new();

    public static NewHomeFeet On(NewVillagePlan plan)
    {
        var life = NewHomeLife.On(plan);
        return On(plan.village, life, plan.camp);
    }

    public static NewHomeFeet On(HomeVillagePlan plan, NewHomeLife life, NewCamp camp) => known.GetValue(plan, p => new NewHomeFeet(p, life, camp));

    NewHomeFeet(HomeVillagePlan plan, NewHomeLife life, NewCamp camp)
    {
        this.plan = plan;
        grounds = new Lazy<(int[] of, int[] cells, int widest)>(Grounds);
        Vector2 lo = plan.site.middle, hi = lo;
        void Take(Vector2 p) => (lo, hi) = (Vector2.Min(lo, p), Vector2.Max(hi, p));
        foreach (var h in plan.huts) Take(h.at);
        foreach (var s in plan.shore) Take(s.at);
        foreach (var p in life.places) Take(p.at);
        Take(camp.fire);
        Take(plan.Piece(HomePieceKind.Landing).at);
        from = lo - Vector2.one * Past;
        across = Mathf.CeilToInt((hi.x - lo.x + 2f * Past) / Cell) + 1;
        up = Mathf.CeilToInt((hi.y - lo.y + 2f * Past) / Cell) + 1;
        cost = new float[across * up];
        high = new float[across * up];
        for (int k = 0; k < cost.Length; k++)
        {
            var p = At(k);
            high[k] = plan.Ground(p);
            cost[k] = high[k] < Wade ? float.PositiveInfinity : OffTheWay;
        }
        foreach (var w in plan.ways) Ease(w.line, w.wide * 0.5f);
        foreach (var h in plan.huts) {
            if (h.form != HomeForm.Shed)
            {
                Block(h.at, Mathf.Max(h.wide, h.deep), p => h.Outside(p) - (h.raise == HomeRaise.Stilts ? 0.55f : 0.35f));
                continue;
            }
            Roofed(h.at, Mathf.Max(h.wide, h.deep), p => h.Outside(p));
            foreach (var q in h.posts) Block(q, 1f, p => (p - q).magnitude - Post);
        }
        foreach (var h in plan.huts)
            if (h.raise == HomeRaise.Stilts) Block(h.Door, 4f, p => HomeWay.Segment(p, h.Door, h.stepFoot) - 0.65f);
        foreach (var piece in plan.pieces)
            if (piece.keep > 0f && NewVillage.WorkOf(piece.kind) < 0 && piece.kind is not (HomePieceKind.CanoeYard or HomePieceKind.TorchRack)) 
            {
                if (piece.kind is HomePieceKind.Shelter or HomePieceKind.Stall)
                {
                    bool loom = piece.kind == HomePieceKind.Shelter;
                    var half = piece.half - Vector2.one * (loom ? 0.4f : 0f);
                    Roofed(piece.at, piece.half.magnitude + 1f, p => piece.Outside(p));
                    foreach (float x in loom ? new[] { -1f, 0f, 1f } : new[] { -1f, 1f })
                        foreach (float z in new[] { -1f, 1f }) Block(piece.at + piece.Across * (x * half.x) + piece.Along * (z * half.y), 1f, p => (p - (piece.at + piece.Across * (x * half.x) + piece.Along * (z * half.y))).magnitude - Post);
                    if (!loom) Block(piece.at + piece.Along * (half.y - 0.2f), 3f, p => HomeWay.Segment(p, piece.at + piece.Along * (half.y - 0.2f) - piece.Across * half.x, piece.at + piece.Along * (half.y - 0.2f) + piece.Across * half.x) - 0.25f);
                }
                else Block(piece.at, piece.half.magnitude + 1f, p => piece.Outside(p) - (piece.kind == HomePieceKind.Fire ? 0.5f : 0f));
            }
        foreach (var s in plan.shore)
        {
            bool floats = s.kind == HomeShoreKind.Canoe && !s.upturned && s.hut != HomeVillageData.Shed;
            Block(s.at, s.lng + 1f, p => Mathf.Min(s.Outside(p), floats ? HomeWay.Segment(p, s.at + s.Across * 0.9f - s.Along * (s.lng * 0.3f), s.at + s.Across * 0.9f + s.Along * (s.lng * 0.36f)) - 0.95f : float.MaxValue));
        }
        foreach (var o in life.places)
            if (o.thing.solid)
            {
                if (o.points.Count == 0) Block(o.at, o.thing.half.magnitude + 1f, p => o.Outside(p) - (o.thing.kind == LifeKind.Garden ? 0.25f : 0f));
                else
                    foreach (var q in o.points) Block(q, 1.5f, p => (p - q).magnitude - o.thing.half.x);
            }
        foreach (var l in life.lamps)
            if (l is { } lamp) Block(lamp, 1f, p => (p - lamp).magnitude - 0.1f);
        foreach (var s in life.stumps) Block(s, 1f, p => (p - s).magnitude - 0.3f);
        foreach (var g in life.greens) Block(g.at, 1f, p => (p - g.at).magnitude - 0.15f);
        Block(camp.fire, 3f, p => (p - camp.fire).magnitude - 1f);
        foreach (var s in camp.seats) Block(s, 2f, p => (p - s).magnitude - 0.85f);
        foreach (var s in camp.stacks) Block(s.at, 2f, p => (p - s.at).magnitude - s.half.magnitude);
    }

    Vector2 At(int k) => from + new Vector2(k % across, k / across) * Cell;

    int Of(Vector2 p) => Mathf.Clamp(Mathf.RoundToInt((p.x - from.x) / Cell), 0, across - 1) + across * Mathf.Clamp(Mathf.RoundToInt((p.y - from.y) / Cell), 0, up - 1);

    void Near(Vector2 at, float round, Action<int> each)
    {
        int n = Mathf.CeilToInt(round / Cell), c = Of(at), x = c % across, y = c / across;
        for (int j = Mathf.Max(0, y - n); j <= Mathf.Min(up - 1, y + n); j++)
            for (int i = Mathf.Max(0, x - n); i <= Mathf.Min(across - 1, x + n); i++) each(j * across + i);
    }

    void Block(Vector2 at, float round, Func<Vector2, float> outside) => Near(at, round + 1f, k =>
    {
        if (outside(At(k)) < Body) cost[k] = float.PositiveInfinity;
    });

    void Roofed(Vector2 at, float round, Func<Vector2, float> outside) => Near(at, round + 1f, k =>
    {
        if (outside(At(k)) < 0f && !float.IsInfinity(cost[k])) cost[k] = UnderARoof;
    });

    void Ease(IReadOnlyList<Vector2> line, float half)
    {
        for (int i = 1; i < line.Count; i++)
        {
            Vector2 a = line[i - 1], b = line[i];
            Near((a + b) * 0.5f, (b - a).magnitude * 0.5f + half, k =>
            {
                if (cost[k] > 1f && !float.IsInfinity(cost[k]) && HomeWay.Segment(At(k), a, b) <= half + 0.1f) cost[k] = 1f;
            });
        }
    }

    public void Take(IEnumerable<LifeTrail> trails)
    {
        foreach (var t in trails) Ease(t.line, t.wide * 0.5f);
        found.Clear();
    }

    public bool Joined(Vector2 a, Vector2 b)
    {
        int s = Freed(Of(a)), t = Freed(Of(b));
        return s == t || found.GetOrAdd((s, t), _ => Found(s, t)) is var line && line.Count > 0 && !Torn(line);
    }

    bool Torn(List<Vector2> line) => line.Count == 2 && !Straight(Of(line[0]), Of(line[1]), float.MaxValue);

    public bool Free(Vector2 p) => !float.IsInfinity(cost[Of(p)]);

    public bool Reached(Vector2 p) => Free(p) && grounds.Value.of[Of(p)] == grounds.Value.widest;

    (int[] of, int[] cells, int widest) Grounds()
    {
        var of = new int[cost.Length];
        Array.Fill(of, -1);
        var cells = new List<int>();
        var open = new Stack<int>();
        for (int k = 0; k < cost.Length; k++)
        {
            if (of[k] >= 0 || float.IsInfinity(cost[k])) continue;
            of[k] = cells.Count;
            int many = 0;
            for (open.Push(k); open.Count > 0; many++)
            {
                int at = open.Pop();
                foreach (var step in next)
                    if (Steps(at, step, out int o, out _) && of[o] < 0)
                    {
                        of[o] = cells.Count;
                        open.Push(o);
                    }
            }
            cells.Add(many);
        }
        return (of, cells.ToArray(), cells.IndexOf(cells.Max()));
    }

    bool Steps(int k, (int x, int y, float far) step, out int o, out float rise)
    {
        int x = k % across, y = k / across, i = x + step.x, j = y + step.y;
        (o, rise) = (j * across + i, 0f);
        if (i < 0 || j < 0 || i >= across || j >= up || float.IsInfinity(cost[o])) return false;
        if (step.x != 0 && step.y != 0 && (float.IsInfinity(cost[y * across + i]) || float.IsInfinity(cost[j * across + x]))) return false;
        rise = Mathf.Abs(high[o] - high[k]) / (step.far * Cell);
        return rise <= Steepest;
    }

    (int s, int t) OnOneGround(int s, int t)
    {
        if (float.IsInfinity(cost[s]) || float.IsInfinity(cost[t])) return (s, t);
        var (of, cells, _) = grounds.Value;
        if (of[s] == of[t]) return (s, t);
        return cells[of[s]] >= cells[of[t]] ? (s, Freed(t, of[s])) : (Freed(s, of[t]), t);
    }

    int Freed(int k, int ground = -1)
    {
        bool Taken(int o) => float.IsInfinity(cost[o]) || ground >= 0 && grounds.Value.of[o] != ground;
        if (!Taken(k)) return k;
        for (float r = Cell; r < 9f; r += Cell)
        {
            int best = -1;
            float least = float.MaxValue;
            for (int a = 0; a < 24; a++)
            {
                var p = At(k) + HomeVillageSite.Compass(a * 15f) * r;
                int o = Of(p);
                float far = (At(o) - At(k)).sqrMagnitude;
                if (Taken(o) || far >= least) continue;
                (best, least) = (o, far);
            }
            if (best >= 0) return best;
        }
        return k;
    }

    bool Straight(int a, int b, float most = 0f)
    {
        Vector2 p = At(a), q = At(b);
        float l = (q - p).magnitude;
        most = Mathf.Max(most, Mathf.Max(cost[a], cost[b]));
        int n = Mathf.CeilToInt(l / (Cell * 0.2f));
        for (int i = 1; i < n; i++)
        {
            float c = cost[Of(Vector2.Lerp(p, q, (float)i / n))];
            if (float.IsInfinity(c) || c > most) return false;
        }
        return true;
    }

    bool Runs(Vector2 a, Vector2 b)
    {
        int n = Mathf.CeilToInt((b - a).magnitude / (Cell * 0.2f));
        for (int i = 1; i < n; i++)
            if (!Free(Vector2.Lerp(a, b, (float)i / n))) return false;
        return true;
    }

    public List<Vector2> Way(Vector2 a, Vector2 b)
    {
        var (s, t) = OnOneGround(Freed(Of(a)), Freed(Of(b)));
        var middle = found.GetOrAdd((s, t), _ => Found(s, t));
        var line = new List<Vector2> { a };
        for (int i = 0; i < middle.Count; i++)
        {
            bool end = i == 0 || i == middle.Count - 1;
            if (end && (middle[i] - (i == 0 ? a : b)).magnitude < Cell * 0.8f && middle.Count > 1 && Runs(i == 0 ? a : b, i == 0 ? middle[1] : line[line.Count - 1])) continue;
            if ((middle[i] - line[line.Count - 1]).magnitude > 0.05f) line.Add(middle[i]);
        }
        if ((b - line[line.Count - 1]).magnitude > 0.02f) line.Add(b);
        else line[line.Count - 1] = b;
        if (line.Count == 1) line.Add(b);
        return line;
    }

    List<Vector2> Found(int s, int t)
    {
        var far = new Dictionary<int, float> { [s] = 0f };
        var was = new Dictionary<int, int>();
        var done = new HashSet<int>();
        var open = new SortedSet<(float, int)> { (0f, s) };
        var to = At(t);
        while (open.Count > 0)
        {
            var (_, k) = open.Min;
            open.Remove(open.Min);
            if (k == t) break;
            if (!done.Add(k)) continue;
            foreach (var step in next)
            {
                if (!Steps(k, step, out int o, out float rise) || done.Contains(o)) continue;
                float d = far[k] + step.far * Cell * 0.5f * (cost[k] + cost[o]) * (1f + rise);
                if (far.TryGetValue(o, out float before) && before <= d) continue;
                far[o] = d;
                was[o] = k;
                open.Add((d + (At(o) - to).magnitude, o));
            }
        }
        if (s != t && !was.ContainsKey(t)) return new List<Vector2> { At(s), At(t) };
        var cells = new List<int> { t };
        while (cells[cells.Count - 1] != s) cells.Add(was[cells[cells.Count - 1]]);
        cells.Reverse();
        var line = new List<Vector2> { At(s) };
        for (int i = 0; i < cells.Count - 1;)
        {
            int j = Mathf.Min(cells.Count - 1, i + 40);
            while (j > i + 1 && !Straight(cells[i], cells[j])) j--;
            line.Add(At(cells[j]));
            i = j;
        }
        return line;
    }
}
