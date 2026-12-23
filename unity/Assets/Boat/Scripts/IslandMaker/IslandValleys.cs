using System.Collections.Generic;
using UnityEngine;

// The ground of a big island (D63, the valleys landform): many hills of a hill's own size, never one hill made larger, some of them along the coast so that they hide the sea from the low ground between, which rises gently inland; worked out once an island on a grid of Cell metres. The rain that falls on each cell is led down to the sea by a priority flood, and where the water of StreamFrom or more runs a valley is cut: its floor never rises on the way to the sea, and its sides climb at ValleySide from it, so a stream finds or makes a gap between the hills. The ground is read between the cells as a smooth sheet. Each tributary ends on the stream it joins, at that stream's bed.
public sealed class IslandValleys
{
    public const float Cell = 25f, HillEvery = 200000f, HillLeast = 170f, HillWidePerMetre = 1.4f, HillFromShore = 110f, LowFrom = 2.4f, LowRise = 0.014f, ValleySide = 0.42f, StreamFrom = 110000f, SpurAcross = 230f, LeastPeak = 60f, MostPeak = 240f;
    public const int FewestHills = 6, MostHills = 44, Lookings = 14, CreepAtLast = 3;

    public sealed class Stream
    {
        public readonly List<Vector2> at = new();
        public readonly List<float> drains = new();
        public int joins = -1, joinsAt = -1;
    }

    struct Hill
    {
        public Vector2 at, along;
        public float tall, wide, stretch;
    }

    readonly int n;
    readonly float reach, step;
    readonly float[] ground;
    public readonly List<Stream> streams = new();
    readonly List<Hill> hills = new();

    static readonly int[] Dx = { 1, 0, -1, 0, 1, -1, -1, 1 }, Dy = { 0, 1, 0, -1, 1, 1, -1, -1 };

    public static bool Suits(Biome b) => b != null && b.id != WorldSites.GiantBiome && b.id != "birdmount" && b.peak.y >= LeastPeak;

    public IslandValleys(IslandRecipe recipe, System.Func<Vector2, float> inland)
    {
        reach = recipe.OwnLandReach + 2f * Cell;
        n = Mathf.CeilToInt(2f * reach / Cell) + 1;
        step = 2f * reach / (n - 1);
        int count = n * n;
        var shore = new float[count];
        float land = 0f;
        for (int c = 0; c < count; c++)
        {
            shore[c] = inland(At(c));
            if (shore[c] > 0f) land += step * step;
        }
        float peak = Mathf.Max(recipe.peak, 1f);
        Raise(recipe.seed, peak, shore, land);
        ground = new float[count];
        for (int c = 0; c < count; c++)
        {
            if (shore[c] <= 0f) continue;
            var p = At(c);
            float sum = 0f;
            foreach (var h in hills)
            {
                var off = p - h.at;
                float x = Vector2.Dot(off, h.along) / h.stretch, y = off.x * h.along.y - off.y * h.along.x, e = (x * x + y * y) / (h.wide * h.wide);
                if (e > 9f) continue;
                float t = h.tall * Mathf.Exp(-e);
                sum += t * t * t;
            }
            float spur = 1f - Mathf.Abs(Grain(recipe.seed + 17, p / SpurAcross));
            ground[c] = LowFrom + LowRise * shore[c] + Mathf.Pow(sum, 1f / 3f) * Mathf.Lerp(0.72f, 1.08f, spur) * IslandShape.Edge(-20f, 90f, shore[c]);
        }
        var flow = new int[count];
        var order = new int[count];
        var rain = new float[count];
        int lands = Drain(shore, flow, order);
        Gather(flow, order, lands, rain);
        Cut(shore, flow, order, lands, rain);
        Creep(shore, CreepAtLast);
        float top = 0f;
        foreach (float h in ground) top = Mathf.Max(top, h);
        for (int c = 0; c < count; c++)
            if (ground[c] > 20f) ground[c] = 20f + (ground[c] - 20f) * (Mathf.Max(peak, 21f) - 20f) / Mathf.Max(top - 20f, 1f);
        Trace(shore, flow, order, lands, rain);
    }

    static float Grain(int seed, Vector2 p)
    {
        int i = Mathf.FloorToInt(p.x), j = Mathf.FloorToInt(p.y);
        float u = IslandShape.Edge(0f, 1f, p.x - i), v = IslandShape.Edge(0f, 1f, p.y - j);
        return 2f * Mathf.Lerp(Mathf.Lerp(Seeded.Grain(seed, i, j), Seeded.Grain(seed, i + 1, j), u), Mathf.Lerp(Seeded.Grain(seed, i, j + 1), Seeded.Grain(seed, i + 1, j + 1), u), v) - 1f;
    }

    void Cut(float[] shore, int[] flow, int[] order, int lands, float[] rain)
    {
        float from = StreamFrom / (step * step);
        var open = new WayFinder.Heap();
        for (int k = lands - 1; k >= 0; k--)
        {
            int c = order[k], to = flow[c];
            if (rain[c] < from) continue;
            if (shore[to] > 0f) ground[to] = Mathf.Min(ground[to], ground[c]);
            open.Push(c, ground[c]);
        }
        while (open.Count > 0)
        {
            int c = open.Pop(out float level);
            if (level > ground[c]) continue;
            int x = c % n, y = c / n;
            for (int d = 0; d < 8; d++)
            {
                int ox = x + Dx[d], oy = y + Dy[d];
                if (ox < 0 || oy < 0 || ox >= n || oy >= n) continue;
                int o = oy * n + ox;
                float most = level + ValleySide * step * (d < 4 ? 1f : 1.4142f);
                if (shore[o] <= 0f || most >= ground[o]) continue;
                ground[o] = most;
                open.Push(o, most);
            }
        }
    }

    Vector2 At(int c) => new Vector2(-reach + c % n * step, -reach + c / n * step);

    void Raise(int seed, float peak, float[] shore, float land)
    {
        int want = Mathf.Clamp(Mathf.RoundToInt(land / HillEvery), FewestHills, MostHills);
        float P(int k) => Seeded.Plan(seed, 2000 + k);
        for (int k = 0; k < want; k++)
        {
            float share = k == 0 ? 1f : Mathf.Lerp(0.35f, 0.9f, P(k * 40 + 30)), tall = peak * share, wide = Mathf.Max(HillLeast * Mathf.Lerp(0.85f, 1.3f, P(k * 40 + 31)), tall * HillWidePerMetre), turn = P(k * 40 + 32) * Mathf.PI;
            var best = Vector2.zero;
            float most = 0f;
            for (int t = 0; t < Lookings; t++)
            {
                int i = Mathf.Min(n - 1, (int)(float)(P(k * 40 + t * 2) * n)), j = Mathf.Min(n - 1, (int)(float)(P(k * 40 + t * 2 + 1) * n));
                float from = shore[j * n + i] - wide * 0.55f;
                if (from < HillFromShore) continue;
                var p = At(j * n + i);
                from = 600f;
                foreach (var h in hills) from = Mathf.Min(from, (h.at - p).magnitude - 0.6f * (h.wide + wide));
                if (from <= most) continue;
                most = from;
                best = p;
            }
            if (most > 0f) hills.Add(new Hill { at = best, along = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)), tall = tall, wide = wide, stretch = Mathf.Lerp(1f, 1.9f, P(k * 40 + 33)) });
        }
    }

    int Drain(float[] shore, int[] flow, int[] order)
    {
        var open = new WayFinder.Heap();
        var done = new bool[flow.Length];
        for (int c = 0; c < flow.Length; c++)
        {
            flow[c] = -1;
            if (shore[c] > 0f) continue;
            done[c] = true;
            ground[c] = 0f;
            int x = c % n, y = c / n;
            for (int d = 0; d < 8; d++)
            {
                int ox = x + Dx[d], oy = y + Dy[d];
                if (ox < 0 || oy < 0 || ox >= n || oy >= n || shore[oy * n + ox] <= 0f) continue;
                open.Push(c, 0f);
                break;
            }
        }
        int lands = 0;
        while (open.Count > 0)
        {
            int c = open.Pop(out float level);
            if (flow[c] >= 0) order[lands++] = c;
            int x = c % n, y = c / n;
            for (int d = 0; d < 8; d++)
            {
                int ox = x + Dx[d], oy = y + Dy[d];
                if (ox < 0 || oy < 0 || ox >= n || oy >= n) continue;
                int o = oy * n + ox;
                if (done[o]) continue;
                done[o] = true;
                flow[o] = c;
                open.Push(o, Mathf.Max(ground[o], level + 1e-4f));
            }
        }
        return lands;
    }

    void Creep(float[] shore, int passes)
    {
        var next = new float[ground.Length];
        for (int pass = 0; pass < passes; pass++)
        {
            for (int c = n + 1; c < ground.Length - n - 1; c++)
                next[c] = shore[c] <= 0f ? 0f : 0.5f * ground[c] + 0.125f * (ground[c - 1] + ground[c + 1] + ground[c - n] + ground[c + n]);
            System.Array.Copy(next, ground, next.Length);
        }
    }

    void Gather(int[] flow, int[] order, int lands, float[] rain)
    {
        for (int c = 0; c < rain.Length; c++) rain[c] = 0f;
        for (int k = 0; k < lands; k++) rain[order[k]] = 1f;
        for (int k = lands - 1; k >= 0; k--)
            if (flow[flow[order[k]]] >= 0) rain[flow[order[k]]] += rain[order[k]];
    }

    void Trace(float[] shore, int[] flow, int[] order, int lands, float[] rain)
    {
        float from = StreamFrom / (step * step);
        var runs = new float[flow.Length];
        var fed = new bool[flow.Length];
        var heads = new List<int>();
        for (int k = 0; k < lands; k++)
        {
            int c = order[k];
            runs[c] = runs[flow[c]] + (At(c) - At(flow[c])).magnitude;
            if (rain[c] >= from) fed[flow[c]] = true;
        }
        for (int k = 0; k < lands; k++)
            if (rain[order[k]] >= from && !fed[order[k]]) heads.Add(order[k]);
        heads.Sort((a, b) => runs[a] != runs[b] ? runs[b].CompareTo(runs[a]) : a.CompareTo(b));
        var held = new Dictionary<int, (int stream, int k)>();
        foreach (int head in heads)
        {
            var s = new Stream();
            var cells = new List<int>();
            int c = head;
            for (; c >= 0; c = flow[c])
            {
                if (held.TryGetValue(c, out var met))
                {
                    s.joins = met.stream;
                    s.joinsAt = met.k;
                    s.at.Add(streams[met.stream].at[met.k]);
                    s.drains.Add(rain[c] * step * step);
                    break;
                }
                cells.Add(c);
                s.at.Add(At(c));
                s.drains.Add((flow[c] >= 0 ? rain[c] : rain[cells[Mathf.Max(0, cells.Count - 2)]]) * step * step);
                if (shore[c] <= 0f) break;
            }
            if (s.at.Count < 5) continue;
            for (int pass = 0; pass < 2; pass++)
                for (int k = 1; k < s.at.Count - 1; k++) s.at[k] = (s.at[k - 1] + s.at[k] * 2f + s.at[k + 1]) * 0.25f;
            for (int k = 0; k < cells.Count; k++) held[cells[k]] = (streams.Count, k);
            streams.Add(s);
        }
    }

    public float Height(Vector2 p)
    {
        float fx = (p.x + reach) / step, fy = (p.y + reach) / step;
        int i = Mathf.FloorToInt(fx), j = Mathf.FloorToInt(fy);
        if (i < 1 || j < 1 || i >= n - 2 || j >= n - 2) return 0f;
        float u = fx - i, v = fy - j;
        Weights(u, out float a0, out float a1, out float a2, out float a3);
        Weights(v, out float b0, out float b1, out float b2, out float b3);
        int c = (j - 1) * n + i - 1;
        float R(int r) => a0 * ground[r] + a1 * ground[r + 1] + a2 * ground[r + 2] + a3 * ground[r + 3];
        return b0 * R(c) + b1 * R(c + n) + b2 * R(c + 2 * n) + b3 * R(c + 3 * n);
    }

    static void Weights(float t, out float a, out float b, out float c, out float d)
    {
        float s = 1f - t, tt = t * t, ttt = tt * t;
        a = s * s * s / 6f;
        b = (3f * ttt - 6f * tt + 4f) / 6f;
        c = (-3f * ttt + 3f * tt + 3f * t + 1f) / 6f;
        d = ttt / 6f;
    }

    public const float StreamLeastHalf = 1.4f, StreamMostHalf = 4.5f, StreamHalfPerMetre = 0.0014f;

    public static List<RiverWork> Works(IslandValleys valleys, Vector2 origin, System.Func<Vector2, float> height, System.Func<Vector2, bool> open)
    {
        var works = new List<RiverWork>();
        var plans = new GorgePlan[valleys.streams.Count];
        for (int s = 0; s < plans.Length; s++)
        {
            var stream = valleys.streams[s];
            if (stream.joins >= 0 && plans[stream.joins] == null) continue;
            if (!stream.at.TrueForAll(q => open(origin + q))) continue;
            var plan = new GorgePlan();
            float lowest = float.MaxValue, least = stream.joins >= 0 ? plans[stream.joins].river[stream.joinsAt].bed : 0f;
            for (int k = 0; k < stream.at.Count; k++)
            {
                var at = origin + stream.at[k];
                float ground = Mathf.Max(height(at), 0f);
                lowest = Mathf.Min(lowest, ground - Gorge.StreamCut);
                plan.river.Add(new RiverPoint { at = at, ground = ground, bed = Mathf.Max(lowest, least), halfWidth = Mathf.Clamp(StreamLeastHalf + StreamHalfPerMetre * Mathf.Sqrt(stream.drains[k]), StreamLeastHalf, StreamMostHalf), wall = Gorge.StreamBank });
            }
            plans[s] = plan;
            works.Add(new RiverWork(plan, StreamReach));
        }
        return works;
    }

    public const float StreamReach = 24f;
}
