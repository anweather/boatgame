using System.Collections.Generic;
using UnityEngine;

// The ground of a big island (D63, the valleys landform): many hills of a hill's own size, never one hill made larger, and between them valleys cut by streams that join on their way to the sea. Worked out once an island on a grid of Cell metres: the hills are raised at places spread over the land, the rain that falls on each cell is led down to the sea by a priority flood, and each cell stands over the one it drains to by a slope that is steep where little water runs and gentle where much does, no steeper than Steepest, the water led again on the new ground each round. The ground is read between the cells as a smooth sheet. The streams are the lines where the water of StreamFrom or more runs, each tributary ending on the stream it joins, at that stream's bed.
public sealed class IslandValleys
{
    public const float Cell = 25f, HillEvery = 620000f, HillLeast = 280f, HillMost = 430f, Low = 0.1f, Steepest = 0.5f, StreamFrom = 220000f, ShoreRise = 90f, LeastPeak = 60f, MostPeak = 280f;
    public const int Rounds = 10, FewestHills = 5, MostHills = 18, Lookings = 12;

    public sealed class Stream
    {
        public readonly List<Vector2> at = new();
        public readonly List<float> drains = new();
        public int joins = -1, joinsAt = -1;
    }

    readonly int n;
    readonly float reach, step;
    readonly float[] ground;
    public readonly List<Stream> streams = new();
    public readonly List<Vector3> hills = new();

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
        Raise(recipe.seed, shore, land);
        var lift = new float[count];
        ground = new float[count];
        for (int c = 0; c < count; c++)
        {
            if (shore[c] <= 0f) continue;
            var p = At(c);
            float most = Low;
            foreach (var h in hills)
            {
                float dx = p.x - h.x, dy = p.y - h.y, s = Mathf.Lerp(HillLeast, HillMost, h.z);
                most = Mathf.Max(most, Mathf.Lerp(0.35f, 1f, h.z) * Mathf.Exp(-(dx * dx + dy * dy) / (s * s)));
            }
            float grain = Seeded.Grain(recipe.seed + 631, c % n, c / n);
            lift[c] = most * Mathf.Lerp(0.6f, 1.4f, grain) * Mathf.Lerp(0.3f, 1f, IslandShape.Edge(0f, ShoreRise, shore[c]));
            ground[c] = 0.05f * shore[c] + 30f * most + 6f * grain;
        }
        var flow = new int[count];
        var order = new int[count];
        var rain = new float[count];
        float carve = 1f, peak = Mathf.Max(recipe.peak, 1f);
        for (int round = 0; round < Rounds; round++)
        {
            int lands = Drain(shore, flow, order);
            Gather(flow, order, lands, rain);
            float highest = 0f;
            for (int k = 0; k < lands; k++)
            {
                int c = order[k], to = flow[c];
                float run = step * (c % n != to % n && c / n != to / n ? 1.4142f : 1f);
                float slope = Mathf.Min(Steepest, carve * lift[c] / Mathf.Sqrt(rain[c]));
                float stands = Mathf.Max(ground[to], 0f) + slope * run;
                ground[c] = round < Rounds - 2 ? 0.5f * (ground[c] + stands) : stands;
                highest = Mathf.Max(highest, stands);
            }
            carve *= Mathf.Clamp(peak / Mathf.Max(highest, 0.1f), 0.4f, 2.5f);
        }
        float top = 0f;
        foreach (float h in ground) top = Mathf.Max(top, h);
        if (top > peak)
            for (int c = 0; c < count; c++) ground[c] *= peak / top;
        int all = Drain(shore, flow, order);
        Gather(flow, order, all, rain);
        Trace(shore, flow, order, all, rain);
    }

    Vector2 At(int c) => new Vector2(-reach + c % n * step, -reach + c / n * step);

    void Raise(int seed, float[] shore, float land)
    {
        int want = Mathf.Clamp(Mathf.RoundToInt(land / HillEvery), FewestHills, MostHills);
        for (int k = 0; k < want; k++)
        {
            var best = Vector2.zero;
            float most = -1f;
            for (int t = 0; t < Lookings; t++)
            {
                int i = Mathf.Min(n - 1, (int)(Seeded.Plan(seed, 2000 + k * 40 + t * 2) * n)), j = Mathf.Min(n - 1, (int)(Seeded.Plan(seed, 2001 + k * 40 + t * 2) * n));
                float from = shore[j * n + i];
                if (from < 200f) continue;
                var p = At(j * n + i);
                foreach (var h in hills) from = Mathf.Min(from, 0.6f * (new Vector2(h.x, h.y) - p).magnitude);
                if (from <= most) continue;
                most = from;
                best = p;
            }
            if (most > 0f) hills.Add(new Vector3(best.x, best.y, k == 0 ? 1f : Seeded.Plan(seed, 2900 + k)));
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
