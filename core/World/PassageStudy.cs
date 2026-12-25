using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The winds-and-currents studies' passage (W14, W15; no part of play): the sea round a start and a city laid on a grid of every island's ground, a way by sea between them (the shortest, or the quickest for a crew that knows a steady wind and the currents), and a boat sailed along it in a wind and a current given as functions of place and world time, with C70's hurry (eight times on open sea easing to four as land closes, stopped by land ahead) and the share of the way that met a headwind.
public sealed class PassageStudy
{
    public const float Cell = 100f, Clear = 120f, Shoaler = -3f, Margin = 6000f, Smoothed = 20f, ReachOut = 150f;
    public const float Step = 10f, WindEvery = 60f, StopCosts = 6f, Stalled = 0.05f, MetresAKnot = 0.514444f;
    public const float OpenSea = 8f, Near = 4f, OpenLeast = 2000f, OpenFor = 600f, NearLeast = 1000f, NearFor = 300f;
    public const float Headwind = 45f;

    public sealed class Isle
    {
        public Vector2 centre;
        public float reach;
        public Func<Vector2, float> height;
    }

    public readonly int seed;
    public readonly Vector2 lo;
    public readonly int nx, nz;
    public readonly float[] ground, toLand;
    public readonly bool[] blocked;
    public readonly List<Isle> isles = new();

    PassageStudy(int seed, Vector2 lo, int nx, int nz)
    {
        this.seed = seed;
        this.lo = lo;
        this.nx = nx;
        this.nz = nz;
        ground = new float[nx * nz];
        toLand = new float[nx * nz];
        blocked = new bool[nx * nz];
    }

    public static Vector2 Start(int seed) => IslandPlan.Wreck(seed).centre;

    public static PassageStudy Around(int seed, IEnumerable<Isle> islands, IEnumerable<Vector2> points)
    {
        var pts = points.ToList();
        Vector2 lo = pts.Aggregate(Vector2.Min) - new Vector2(Margin, Margin), hi = pts.Aggregate(Vector2.Max) + new Vector2(Margin, Margin);
        var s = new PassageStudy(seed, lo, (int)((hi.x - lo.x) / Cell), (int)((hi.y - lo.y) / Cell));
        foreach (var p in new[] { IslandPlan.Home(seed), IslandPlan.Wreck(seed), IslandPlan.Forest(seed) })
            s.isles.Add(new Isle { centre = p.centre, reach = p.half + ReachOut, height = p.Height });
        foreach (var i in islands)
            if (i.centre.x >= lo.x - i.reach && i.centre.x <= hi.x + i.reach && i.centre.y >= lo.y - i.reach && i.centre.y <= hi.y + i.reach) s.isles.Add(i);
        for (int k = 0; k < s.ground.Length; k++) s.ground[k] = -1000f;
        System.Threading.Tasks.Parallel.ForEach(s.isles, i =>
        {
            var (i0, j0) = s.CellOf(i.centre - new Vector2(i.reach, i.reach));
            var (i1, j1) = s.CellOf(i.centre + new Vector2(i.reach, i.reach));
            for (int a = Math.Max(0, i0); a <= Math.Min(s.nx - 1, i1); a++)
                for (int b = Math.Max(0, j0); b <= Math.Min(s.nz - 1, j1); b++)
                {
                    var q = s.At(a, b);
                    if ((q - i.centre).sqrMagnitude > i.reach * i.reach) continue;
                    float h = i.height(q);
                    lock (s.ground)
                        if (h > s.ground[a + b * s.nx]) s.ground[a + b * s.nx] = h;
                }
        });
        int clear = Mathf.CeilToInt(Clear / Cell);
        for (int a = 0; a < s.nx; a++)
            for (int b = 0; b < s.nz; b++)
            {
                if (s.ground[a + b * s.nx] <= Shoaler) continue;
                for (int da = -clear; da <= clear; da++)
                    for (int db = -clear; db <= clear; db++)
                    {
                        int x = a + da, z = b + db;
                        if (x >= 0 && z >= 0 && x < s.nx && z < s.nz && (da * da + db * db) * Cell * Cell <= Clear * Clear + 1f) s.blocked[x + z * s.nx] = true;
                    }
            }
        s.Distances();
        return s;
    }

    void Distances()
    {
        const float Diagonal = 1.41421356f;
        for (int k = 0; k < toLand.Length; k++) toLand[k] = ground[k] > Hurry.Shallow ? 0f : float.MaxValue;
        for (int b = 0; b < nz; b++)
            for (int a = 0; a < nx; a++) Relax(a, b, new[] { (-1, 0, 1f), (0, -1, 1f), (-1, -1, Diagonal), (1, -1, Diagonal) });
        for (int b = nz - 1; b >= 0; b--)
            for (int a = nx - 1; a >= 0; a--) Relax(a, b, new[] { (1, 0, 1f), (0, 1, 1f), (1, 1, Diagonal), (-1, 1, Diagonal) });
    }

    void Relax(int a, int b, (int da, int db, float d)[] from)
    {
        int k = a + b * nx;
        foreach (var (da, db, d) in from)
        {
            int x = a + da, z = b + db;
            if (x < 0 || z < 0 || x >= nx || z >= nz) continue;
            float v = toLand[x + z * nx];
            if (v < float.MaxValue && v + d * Cell < toLand[k]) toLand[k] = v + d * Cell;
        }
    }

    public Vector2 At(int i, int j) => lo + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);

    public (int, int) CellOf(Vector2 w) => ((int)Mathf.Floor((w.x - lo.x) / Cell), (int)Mathf.Floor((w.y - lo.y) / Cell));

    public bool Inside(int i, int j) => i >= 0 && j >= 0 && i < nx && j < nz;

    public bool Free(Vector2 w)
    {
        var (i, j) = CellOf(w);
        return Inside(i, j) && !blocked[i + j * nx];
    }

    public float GroundAt(Vector2 w)
    {
        var (i, j) = CellOf(w);
        return Inside(i, j) ? ground[i + j * nx] : -1000f;
    }

    public float LandNear(Vector2 w)
    {
        var (i, j) = CellOf(w);
        return Inside(i, j) ? toLand[i + j * nx] : float.MaxValue;
    }

    public Vector2 OffShore(Vector2 start, Vector2 toward)
    {
        var d = (toward - start).normalized;
        for (float m = 0f; m < Margin; m += Cell * 0.5f)
            if (Free(start + d * m)) return At(CellOf(start + d * m).Item1, CellOf(start + d * m).Item2);
        return start;
    }

    public Vector2 OffCity(Vector2 centre, float reach, Vector2 from)
    {
        var best = centre;
        float bestD = float.MaxValue;
        float r = reach + 2f * Cell;
        var (i0, j0) = CellOf(centre - new Vector2(r, r));
        var (i1, j1) = CellOf(centre + new Vector2(r, r));
        for (int a = Math.Max(0, i0); a <= Math.Min(nx - 1, i1); a++)
            for (int b = Math.Max(0, j0); b <= Math.Min(nz - 1, j1); b++)
            {
                if (blocked[a + b * nx]) continue;
                var q = At(a, b);
                float d = (q - centre).magnitude + 0.05f * (q - from).magnitude;
                if (d < bestD)
                {
                    bestD = d;
                    best = q;
                }
            }
        return best;
    }

    public List<Vector2> Way(Vector2 from, Vector2 to, Func<Vector2, Vector2, float> secondsAMetre = null)
    {
        var start = CellOf(from);
        var goal = CellOf(to);
        float least = secondsAMetre == null ? 1f : float.MaxValue;
        if (secondsAMetre != null)
            for (int k = 0; k < 16; k++)
            {
                float a = k * Mathf.PI / 8f;
                least = Mathf.Min(least, secondsAMetre(from, new Vector2(Mathf.Cos(a), Mathf.Sin(a))));
            }
        least = Mathf.Max(least * 0.5f, 1e-3f);
        float Cost(Vector2 a, Vector2 b)
        {
            var d = b - a;
            float m = d.magnitude;
            return secondsAMetre == null ? m : m * secondsAMetre((a + b) * 0.5f, d / Mathf.Max(m, 1e-3f));
        }
        var dist = new float[nx * nz];
        var prev = new int[nx * nz];
        for (int k = 0; k < dist.Length; k++)
        {
            dist[k] = float.MaxValue;
            prev[k] = -1;
        }
        int s0 = start.Item1 + start.Item2 * nx, g0 = goal.Item1 + goal.Item2 * nx;
        var open = new PriorityQueue<int, float>();
        dist[s0] = 0f;
        open.Enqueue(s0, 0f);
        var done = new bool[nx * nz];
        while (open.Count > 0)
        {
            int c = open.Dequeue();
            if (done[c]) continue;
            done[c] = true;
            if (c == g0) break;
            int i = c % nx, j = c / nx;
            for (int di = -1; di <= 1; di++)
                for (int dj = -1; dj <= 1; dj++)
                {
                    int a = i + di, b = j + dj;
                    if ((di == 0 && dj == 0) || !Inside(a, b) || blocked[a + b * nx]) continue;
                    int n = a + b * nx;
                    float d = dist[c] + Cost(At(i, j), At(a, b));
                    if (d >= dist[n]) continue;
                    dist[n] = d;
                    prev[n] = c;
                    open.Enqueue(n, d + (At(a, b) - At(goal.Item1, goal.Item2)).magnitude * least);
                }
        }
        var cells = new List<Vector2>();
        if (prev[g0] < 0 && g0 != s0) return cells;
        for (int c = g0; c >= 0; c = prev[c]) cells.Add(At(c % nx, c / nx));
        cells.Reverse();
        cells[0] = from;
        cells[cells.Count - 1] = to;
        return Straightened(cells, Cost);
    }

    List<Vector2> Straightened(List<Vector2> points, Func<Vector2, Vector2, float> cost)
    {
        var w = new List<Vector2> { points[0] };
        var along = new float[points.Count];
        for (int k = 1; k < points.Count; k++) along[k] = along[k - 1] + cost(points[k - 1], points[k]);
        bool Clear(int from, int to)
        {
            var a = points[from];
            var b = points[to];
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Smoothed));
            float c = 0f;
            for (int k = 1; k <= n; k++)
            {
                var p = Vector2.Lerp(a, b, k / (float)n);
                if (k < n && !Free(p)) return false;
                c += cost(Vector2.Lerp(a, b, (k - 1) / (float)n), p);
            }
            return c <= (along[to] - along[from]) * 1.0001f + 1e-3f;
        }
        int at = 0;
        while (at < points.Count - 1)
        {
            int next = at + 1;
            int hi = points.Count - 1;
            for (int k = hi; k > at + 1; k--)
                if (Clear(at, k))
                {
                    next = k;
                    break;
                }
            w.Add(points[next]);
            at = next;
        }
        return w;
    }

    public static float LengthOf(List<Vector2> w)
    {
        float m = 0f;
        for (int i = 1; i < w.Count; i++) m += (w[i] - w[i - 1]).magnitude;
        return m;
    }

    public static IEnumerable<Vector2> Along(List<Vector2> w, float every)
    {
        for (int i = 1; i < w.Count; i++)
        {
            var d = w[i] - w[i - 1];
            int n = Mathf.Max(1, Mathf.CeilToInt(d.magnitude / every));
            for (int k = 0; k < n; k++) yield return w[i - 1] + d * (k / (float)n);
        }
        if (w.Count > 0) yield return w[w.Count - 1];
    }

    public static float MadeGood(Func<float, float> speedAt, float off)
    {
        off = Mathf.Abs(Mathf.DeltaAngle(0f, off));
        float best = 0f;
        for (float sailed = off; sailed <= 180f; sailed += 1f)
            best = Mathf.Max(best, speedAt(sailed) * Mathf.Cos((sailed - off) * Mathf.Deg2Rad));
        return best;
    }

    public const float TableLevels = 6f, TableLevelStep = 0.05f;

    public static Func<float, float, float> MadeGoodTabled(Func<float, float, float> speedAt)
    {
        int levels = Mathf.RoundToInt(TableLevels / TableLevelStep) + 1;
        var table = new float[levels, 181];
        System.Threading.Tasks.Parallel.For(0, levels, l =>
        {
            for (int o = 0; o <= 180; o++) table[l, o] = MadeGood(x => speedAt(l * TableLevelStep, x), o);
        });
        return (level, off) =>
        {
            float l = Mathf.Clamp(level, 0f, TableLevels) / TableLevelStep;
            float o = Mathf.Clamp(Mathf.Abs(Mathf.DeltaAngle(0f, off)), 0f, 180f);
            int l0 = Mathf.Min((int)l, levels - 2), o0 = Mathf.Min((int)o, 179);
            float fl = l - l0, fo = o - o0;
            return Mathf.Lerp(Mathf.Lerp(table[l0, o0], table[l0, o0 + 1], fo), Mathf.Lerp(table[l0 + 1, o0], table[l0 + 1, o0 + 1], fo), fl);
        };
    }

    public static float OffTheWind(Vector2 heading, Vector2 windToward) => windToward.sqrMagnitude < 1e-8f ? 180f : Vector2.Angle(heading, -windToward);

    public static float OpenFrom(float speed) => OpenLeast + speed * OpenFor;

    public static float NearFrom(float speed) => NearLeast + speed * NearFor;

    public static float TopFor(float landNear, float speed)
    {
        float open = OpenFrom(speed), near = NearFrom(speed);
        if (landNear >= open) return OpenSea;
        if (landNear <= near) return Near;
        return Mathf.Lerp(Near, OpenSea, (landNear - near) / (open - near));
    }

    public bool LandAhead(Vector2 at, Vector2 heading, float speed)
    {
        float reach = Hurry.Ahead(speed);
        for (float d = Hurry.AheadStep; d <= reach; d += Hurry.AheadStep)
            if (GroundAt(at + heading * d) > Hurry.Shallow) return true;
        return false;
    }

    public sealed class Sailed
    {
        public double worldSeconds;
        public float plainMinutes, hurriedMinutes, stalledMinutes, headwindMinutes, openSeaMinutes, km, carriedKm;
        public int landStops;
        public bool arrived;
        public float HeadwindShare => plainMinutes > 0f ? headwindMinutes / plainMinutes : 0f;
    }

    public Sailed Sail(List<Vector2> way, Func<float, float, float> madeGood, Func<Vector2, double, Vector2> windAt, Func<Vector2, double, Vector2> currentAt, double depart, double mostWorld = 3600.0 * 60.0)
    {
        var s = new Sailed();
        var points = Along(way, Step).ToList();
        int at = 0;
        float into = 0f;
        double world = depart, windRead = double.NegativeInfinity;
        Vector2 wind = Vector2.zero, current = Vector2.zero;
        float landNear = float.MaxValue;
        bool stoppedWas = false;
        double hurried = 0;
        while (at < points.Count - 1 && world - depart < mostWorld)
        {
            var here = Vector2.Lerp(points[at], points[at + 1], into);
            var leg = points[at + 1] - points[at];
            var dir = leg.sqrMagnitude > 1e-6f ? leg.normalized : Vector2.up;
            if (world - windRead >= WindEvery)
            {
                wind = windAt(here, world);
                current = currentAt != null ? currentAt(here, world) : Vector2.zero;
                landNear = LandNear(here);
                windRead = world;
            }
            float level = WeatherCells.Strength(wind.magnitude);
            float off = OffTheWind(dir, wind);
            float through = madeGood(level, off);
            float carried = Vector2.Dot(current, dir);
            float v = Mathf.Max(0f, through + carried);
            float top = TopFor(landNear, v);
            bool stopped = LandAhead(here, dir, v);
            if (stopped && !stoppedWas) s.landStops++;
            hurried += stopped ? Step : Step / top;
            if (stopped && !stoppedWas) hurried += StopCosts;
            stoppedWas = stopped;
            if (off < Headwind) s.headwindMinutes += Step / 60f;
            if (!stopped && top >= OpenSea) s.openSeaMinutes += Step / 60f;
            if (v < Stalled) s.stalledMinutes += Step / 60f;
            s.plainMinutes += Step / 60f;
            float go = v * Step;
            s.km += go / 1000f;
            s.carriedKm += carried * Step / 1000f;
            world += Step;
            while (go > 0f && at < points.Count - 1)
            {
                float length = Mathf.Max(1e-3f, (points[at + 1] - points[at]).magnitude);
                float left = length * (1f - into);
                if (go < left)
                {
                    into += go / length;
                    go = 0f;
                }
                else
                {
                    go -= left;
                    at++;
                    into = 0f;
                }
            }
        }
        s.arrived = at >= points.Count - 1;
        s.worldSeconds = world - depart;
        s.hurriedMinutes = (float)(hurried / 60.0);
        return s;
    }

    public static Func<float, float, float> SpeedOf(float[] levels, float[] offs, float[,] knots) => (level, off) =>
    {
        float AtLevel(int l)
        {
            if (off < offs[0]) return 0f;
            for (int i = 1; i < offs.Length; i++)
                if (off <= offs[i]) return Mathf.Lerp(knots[l, i - 1], knots[l, i], Mathf.InverseLerp(offs[i - 1], offs[i], off)) * MetresAKnot;
            return knots[l, offs.Length - 1] * MetresAKnot;
        }
        if (level <= 0f) return 0f;
        if (level < levels[0]) return AtLevel(0) * level / levels[0];
        for (int l = 1; l < levels.Length; l++)
            if (level <= levels[l]) return Mathf.Lerp(AtLevel(l - 1), AtLevel(l), Mathf.InverseLerp(levels[l - 1], levels[l], level));
        return AtLevel(levels.Length - 1);
    };
}
