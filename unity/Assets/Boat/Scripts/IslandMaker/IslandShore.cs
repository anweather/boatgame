// A made island's shore read from its outline (I40, after experiment #1207): every loop of the waterline traced off the island's own ground, read finely only near the water (a twin's second lobe too) and walked with the land on its left; how far each place on it stands out of the chord across its neighbours, past its loop's mean (a point out, a bay in); the outermost shore on each whole bearing from the middle; the bays the beaches take, the biggest first; the cliffs on the most outstanding bearings; and, for the sea floor, how much beach and cliff the nearest shore is, smoothed.
using System;
using System.Collections.Generic;
using UnityEngine;

public enum ShorePlace
{
    Straight,
    Point,
    Bay,
}

public sealed class ShoreBay
{
    public int loop, from, to;
    public float score, bearing, halfArc;
    public bool found;
}

public sealed class IslandShore
{
    public const float SmallestRadius = 60f, PointFrom = 0.06f, CliffSoft = 0.08f, LeastHalfArc = 6f, BeachFrom = 0.6f, LongestBay = 1f / 3f, SteepestShore = 2f;
    public const int SmallestLoop = 8, BlockCells = 8;

    public readonly List<List<Vector2>> loops = new();
    public readonly List<float[]> stands = new();
    public readonly List<ShoreBay> bays = new();
    readonly List<float[]> shoreCliffs = new(), shoreBeaches = new();
    public readonly float step, scale, reach;
    readonly int[] loopOn = new int[360], placeOn = new int[360];
    readonly float[] standOn = new float[360];
    float cliffFrom = float.PositiveInfinity;
    float[] seaCliff, seaBeach;
    int seaCells;
    float seaHalf, seaCell;

    public static float StepOf(IslandRecipe r) => Mathf.Clamp(r.radius / 60f, 1.5f, 6f);

    public static float ScaleOf(IslandRecipe r) => Mathf.Clamp(r.radius * 0.45f, 30f, 150f);

    public static float ReachOf(IslandRecipe r) => r.OwnLandReach * 1.1f + 20f;

    public IslandShore(Func<Vector2, float> land, IslandRecipe recipe)
    {
        step = StepOf(recipe);
        scale = ScaleOf(recipe);
        reach = ReachOf(recipe);
        foreach (var traced in Trace(land, reach, step))
        {
            var loop = Resampled(traced, step);
            if (loop.Count < SmallestLoop) continue;
            if (Area(loop) < 0f) loop.Reverse();
            if (!LandOnTheLeft(land, loop)) continue;
            loops.Add(loop);
            stands.Add(Stands(loop));
        }
        Bearings();
    }

    public bool Read => loops.Count > 0;

    public int Wrap(int loop, int i)
    {
        int n = loops[loop].Count;
        return ((i % n) + n) % n;
    }

    public ShorePlace PlaceOf(float stand) => stand > PointFrom ? ShorePlace.Point : stand < -PointFrom ? ShorePlace.Bay : ShorePlace.Straight;

    public ShorePlace PlaceAt(int loop, int i) => PlaceOf(stands[loop][Wrap(loop, i)]);

    public ShorePlace PlaceOnBearing(float bearing)
    {
        int b = Mathf.FloorToInt(Mathf.Repeat(bearing, 360f)) % 360;
        return PlaceAt(loopOn[b], placeOn[b]);
    }

    public int LoopOnBearing(float bearing) => loopOn[Mathf.FloorToInt(Mathf.Repeat(bearing, 360f)) % 360];

    public float CliffAtShore(int loop, int i) => shoreCliffs.Count == 0 ? 0f : shoreCliffs[loop][Wrap(loop, i)];

    public float BeachAtShore(int loop, int i) => shoreBeaches.Count == 0 ? 0f : shoreBeaches[loop][Wrap(loop, i)];

    public Vector2 ShoreOnBearing(float bearing)
    {
        int b = Mathf.FloorToInt(Mathf.Repeat(bearing, 360f)) % 360;
        return loops[loopOn[b]][placeOn[b]];
    }

    public float StandOnBearing(float bearing)
    {
        float b = Mathf.Repeat(bearing, 360f);
        int lo = Mathf.FloorToInt(b) % 360, hi = (lo + 1) % 360;
        return Mathf.Lerp(standOn[lo], standOn[hi], b - Mathf.Floor(b));
    }

    public float CliffOnBearing(float bearing) => IslandShape.Edge(-CliffSoft, CliffSoft, StandOnBearing(bearing) - cliffFrom);

    public void FindBays(int beaches)
    {
        var taken = new List<bool[]>();
        var runs = new List<ShoreBay>();
        for (int l = 0; l < loops.Count; l++)
        {
            taken.Add(new bool[loops[l].Count]);
            Runs(l, runs);
        }
        runs.Sort((a, b) => a.score != b.score ? b.score.CompareTo(a.score) : a.loop != b.loop ? a.loop.CompareTo(b.loop) : a.from.CompareTo(b.from));
        foreach (var r in runs)
        {
            if (bays.Count >= beaches) break;
            Widen(r);
            if (Overlaps(r, taken[r.loop])) continue;
            Take(r, taken[r.loop]);
        }
        while (bays.Count < beaches)
        {
            int bestLoop = -1, best = -1;
            float least = float.PositiveInfinity;
            for (int l = 0; l < loops.Count; l++)
            {
                int k = Span(l);
                for (int i = 0; i < loops[l].Count; i++)
                {
                    bool clear = true;
                    for (int d = -2 * k; d <= 2 * k && clear; d++) clear = !taken[l][Wrap(l, i + d)];
                    if (clear && stands[l][i] < least)
                    {
                        least = stands[l][i];
                        bestLoop = l;
                        best = i;
                    }
                }
            }
            if (best < 0) break;
            int s = Span(bestLoop);
            Take(new ShoreBay { loop = bestLoop, from = best - s, to = best + s, found = false }, taken[bestLoop]);
        }
        foreach (var bay in bays) Aim(bay);
    }

    public void LayShore(float cliffShare, Func<float, float> beachOnBearing)
    {
        if (cliffShare > 0f)
        {
            var sorted = (float[])standOn.Clone();
            Array.Sort(sorted);
            cliffFrom = sorted[Mathf.Clamp(Mathf.RoundToInt((1f - cliffShare) * 360f), 0, 359)];
        }
        var at = new List<Vector2>();
        var cliff = new List<float>();
        var beach = new List<float>();
        for (int l = 0; l < loops.Count; l++)
        {
            var cliffs = new float[loops[l].Count];
            var beaches = new float[loops[l].Count];
            for (int i = 0; i < loops[l].Count; i++)
            {
                var p = loops[l][i];
                beaches[i] = beachOnBearing(IslandShape.Bearing(p));
                cliffs[i] = IslandShape.Edge(-CliffSoft, CliffSoft, stands[l][i] - cliffFrom) * (1f - beaches[i]);
                at.Add(p);
                cliff.Add(cliffs[i]);
                beach.Add(beaches[i]);
            }
            shoreCliffs.Add(cliffs);
            shoreBeaches.Add(beaches);
        }
        LaySea(at, cliff, beach);
    }

    public float SeaCliff(Vector2 p) => Sea(seaCliff, p);

    public float SeaBeach(Vector2 p) => Sea(seaBeach, p);

    float Sea(float[] field, Vector2 p)
    {
        if (field == null) return 0f;
        float x = Mathf.Clamp((p.x + seaHalf) / seaCell, 0f, seaCells - 1.001f), y = Mathf.Clamp((p.y + seaHalf) / seaCell, 0f, seaCells - 1.001f);
        int i = (int)x, j = (int)y;
        float tx = x - i, ty = y - j;
        int c = j * seaCells + i;
        return Mathf.Lerp(Mathf.Lerp(field[c], field[c + 1], tx), Mathf.Lerp(field[c + seaCells], field[c + seaCells + 1], tx), ty);
    }

    int Span(int loop) => Mathf.Max(2, Mathf.RoundToInt(scale / step));

    float[] Stands(List<Vector2> loop)
    {
        int n = loop.Count, k = Mathf.Max(2, Mathf.RoundToInt(scale / step));
        var stand = new float[n];
        float sum = 0f;
        for (int i = 0; i < n; i++)
        {
            var a = loop[((i - k) % n + n) % n];
            var b = loop[(i + k) % n];
            var along = (b - a).normalized;
            var off = loop[i] - a;
            stand[i] = -(along.x * off.y - along.y * off.x) / scale;
            sum += stand[i];
        }
        float mean = sum / n;
        for (int i = 0; i < n; i++) stand[i] -= mean;
        return stand;
    }

    void Bearings()
    {
        var far = new float[360];
        for (int b = 0; b < 360; b++)
        {
            loopOn[b] = -1;
            far[b] = -1f;
        }
        for (int l = 0; l < loops.Count; l++)
            for (int i = 0; i < loops[l].Count; i++)
            {
                int b = Mathf.FloorToInt(IslandShape.Bearing(loops[l][i])) % 360;
                float r = loops[l][i].magnitude;
                if (r > far[b])
                {
                    far[b] = r;
                    loopOn[b] = l;
                    placeOn[b] = i;
                }
            }
        if (loops.Count == 0) return;
        var filled = (float[])far.Clone();
        for (int b = 0; b < 360; b++)
            if (filled[b] < 0f)
                for (int d = 1; d < 180; d++)
                {
                    int left = (b + 360 - d) % 360, right = (b + d) % 360;
                    if (far[left] >= 0f) { loopOn[b] = loopOn[left]; placeOn[b] = placeOn[left]; break; }
                    if (far[right] >= 0f) { loopOn[b] = loopOn[right]; placeOn[b] = placeOn[right]; break; }
                }
        for (int b = 0; b < 360; b++) standOn[b] = stands[loopOn[b]][placeOn[b]];
    }

    void Runs(int l, List<ShoreBay> runs)
    {
        var stand = stands[l];
        int n = stand.Length, start = 0;
        while (start < n && stand[start] < -PointFrom) start++;
        for (int s = 0; s < n; s++)
        {
            int i = (start + s) % n;
            if (stand[i] >= -PointFrom || stand[(i + n - 1) % n] < -PointFrom) continue;
            int len = 0;
            float score = 0f;
            while (len < n && stand[(i + len) % n] < -PointFrom)
            {
                score -= stand[(i + len) % n] * step;
                len++;
            }
            runs.Add(new ShoreBay { loop = l, from = i, to = i + len - 1, score = score, found = true });
        }
    }

    void Widen(ShoreBay r)
    {
        var stand = stands[r.loop];
        int k = Span(r.loop), bestFrom = r.from, bestTo = r.to;
        float most = float.NegativeInfinity;
        for (int d = 0; d <= 2 * k; d++)
            if (stand[Wrap(r.loop, r.from - d)] > most) { most = stand[Wrap(r.loop, r.from - d)]; bestFrom = r.from - d; }
        most = float.NegativeInfinity;
        for (int d = 0; d <= 2 * k; d++)
            if (stand[Wrap(r.loop, r.to + d)] > most) { most = stand[Wrap(r.loop, r.to + d)]; bestTo = r.to + d; }
        r.from = bestFrom;
        r.to = bestTo;
    }

    bool Overlaps(ShoreBay r, bool[] taken)
    {
        for (int i = r.from; i <= r.to; i++)
            if (taken[Wrap(r.loop, i)]) return true;
        return r.to - r.from >= loops[r.loop].Count * LongestBay;
    }

    void Take(ShoreBay r, bool[] taken)
    {
        for (int i = r.from; i <= r.to; i++) taken[Wrap(r.loop, i)] = true;
        bays.Add(r);
    }

    void Aim(ShoreBay bay)
    {
        var loop = loops[bay.loop];
        float mid = IslandShape.Bearing(loop[Wrap(bay.loop, (bay.from + bay.to) / 2)]);
        float lo = 0f, hi = 0f;
        for (int i = bay.from; i <= bay.to; i++)
        {
            float d = Mathf.DeltaAngle(mid, IslandShape.Bearing(loop[Wrap(bay.loop, i)]));
            lo = Mathf.Min(lo, d);
            hi = Mathf.Max(hi, d);
        }
        bay.bearing = Mathf.Repeat(mid + (lo + hi) * 0.5f, 360f);
        bay.halfArc = Mathf.Max((hi - lo) * 0.5f, LeastHalfArc);
    }

    void LaySea(List<Vector2> at, List<float> cliff, List<float> beach)
    {
        if (at.Count == 0) return;
        seaHalf = reach + IslandShape.ShoreShelf;
        seaCell = Mathf.Max(step * 2f, 3f);
        seaCells = Mathf.CeilToInt(2f * seaHalf / seaCell) + 1;
        int n = seaCells;
        var nearest = new int[n * n];
        var gap = new float[n * n];
        for (int c = 0; c < nearest.Length; c++)
        {
            nearest[c] = -1;
            gap[c] = float.PositiveInfinity;
        }
        Vector2 Centre(int i, int j) => new Vector2(-seaHalf + i * seaCell, -seaHalf + j * seaCell);
        for (int s = 0; s < at.Count; s++)
        {
            int i = Mathf.Clamp(Mathf.RoundToInt((at[s].x + seaHalf) / seaCell), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt((at[s].y + seaHalf) / seaCell), 0, n - 1);
            float d = (Centre(i, j) - at[s]).sqrMagnitude;
            if (d < gap[j * n + i])
            {
                gap[j * n + i] = d;
                nearest[j * n + i] = s;
            }
        }
        void Try(int i, int j, int fromI, int fromJ)
        {
            if (fromI < 0 || fromJ < 0 || fromI >= n || fromJ >= n) return;
            int s = nearest[fromJ * n + fromI];
            if (s < 0) return;
            float d = (Centre(i, j) - at[s]).sqrMagnitude;
            if (d < gap[j * n + i])
            {
                gap[j * n + i] = d;
                nearest[j * n + i] = s;
            }
        }
        for (int j = 0; j < n; j++)
        {
            for (int i = 0; i < n; i++)
            {
                Try(i, j, i - 1, j);
                Try(i, j, i - 1, j - 1);
                Try(i, j, i, j - 1);
                Try(i, j, i + 1, j - 1);
            }
            for (int i = n - 1; i >= 0; i--) Try(i, j, i + 1, j);
        }
        for (int j = n - 1; j >= 0; j--)
        {
            for (int i = n - 1; i >= 0; i--)
            {
                Try(i, j, i + 1, j);
                Try(i, j, i + 1, j + 1);
                Try(i, j, i, j + 1);
                Try(i, j, i - 1, j + 1);
            }
            for (int i = 0; i < n; i++) Try(i, j, i - 1, j);
        }
        seaCliff = new float[n * n];
        seaBeach = new float[n * n];
        for (int c = 0; c < seaCliff.Length; c++)
        {
            seaCliff[c] = nearest[c] < 0 ? 0f : cliff[nearest[c]];
            seaBeach[c] = nearest[c] < 0 ? 0f : beach[nearest[c]];
        }
        int wide = Mathf.Max(1, Mathf.RoundToInt(IslandShape.ShoreShelf * 0.5f / seaCell));
        seaCliff = ByDistance(seaCliff, gap, n, wide);
        seaBeach = ByDistance(seaBeach, gap, n, wide);
    }

    static float[] ByDistance(float[] field, float[] gap, int n, int wide)
    {
        var near = Blurred(Blurred(field, n, 1), n, 1);
        var far = Blurred(Blurred(field, n, wide), n, wide);
        var o = new float[field.Length];
        for (int c = 0; c < o.Length; c++) o[c] = Mathf.Lerp(near[c], far[c], IslandShape.Edge(0f, IslandShape.ShoreShelf, Mathf.Sqrt(gap[c])));
        return o;
    }

    static float[] Blurred(float[] field, int n, int r)
    {
        var across = new float[field.Length];
        var o = new float[field.Length];
        for (int j = 0; j < n; j++) Box(field, across, j * n, 1, n, r);
        for (int i = 0; i < n; i++) Box(across, o, i, n, n, r);
        return o;
    }

    static void Box(float[] from, float[] to, int first, int stride, int n, int r)
    {
        float sum = 0f;
        int count = 0;
        for (int k = 0; k < Mathf.Min(r, n); k++)
        {
            sum += from[first + k * stride];
            count++;
        }
        for (int k = 0; k < n; k++)
        {
            int enter = k + r, leave = k - r - 1;
            if (enter < n)
            {
                sum += from[first + enter * stride];
                count++;
            }
            if (leave >= 0)
            {
                sum -= from[first + leave * stride];
                count--;
            }
            to[first + k * stride] = sum / count;
        }
    }

    static bool LandOnTheLeft(Func<Vector2, float> land, List<Vector2> loop)
    {
        int inside = 0;
        for (int i = 0; i < loop.Count; i += Mathf.Max(1, loop.Count / 16))
        {
            var a = loop[i];
            var b = loop[(i + 1) % loop.Count];
            var along = b - a;
            if (along.sqrMagnitude < 1e-8f) continue;
            along.Normalize();
            var left = new Vector2(-along.y, along.x);
            var mid = (a + b) * 0.5f;
            inside += land(mid + left * 0.5f) > 0f ? 1 : -1;
        }
        return inside > 0;
    }

    static void ReadNearTheShore(Func<Vector2, float> land, Func<int, int, Vector2> at, float[] v, int n, float grid)
    {
        var read = new bool[n * n];
        float Read(int i, int j)
        {
            int k = j * n + i;
            if (read[k]) return v[k];
            read[k] = true;
            return v[k] = land(at(i, j));
        }
        float far = BlockCells * grid * 1.4143f * SteepestShore;
        for (int j = 0; j < n - 1; j += BlockCells)
            for (int i = 0; i < n - 1; i += BlockCells)
            {
                int i1 = Mathf.Min(i + BlockCells, n - 1), j1 = Mathf.Min(j + BlockCells, n - 1);
                float a = Read(i, j), b = Read(i1, j), c = Read(i, j1), d = Read(i1, j1);
                bool sea = Mathf.Max(Mathf.Max(a, b), Mathf.Max(c, d)) < -far, inland = Mathf.Min(Mathf.Min(a, b), Mathf.Min(c, d)) > far;
                for (int y = j; y <= j1; y++)
                    for (int x = i; x <= i1; x++)
                        if (!sea && !inland) Read(x, y);
                        else if (!read[y * n + x]) v[y * n + x] = a;
            }
    }

    static List<List<Vector2>> Trace(Func<Vector2, float> land, float reach, float grid)
    {
        int n = Mathf.CeilToInt(2f * reach / grid) + 1;
        var v = new float[n * n];
        Vector2 At(int i, int j) => new Vector2(-reach + i * grid, -reach + j * grid);
        ReadNearTheShore(land, At, v, n, grid);
        int edges = 2 * n * n;
        var linkA = new int[edges];
        var linkB = new int[edges];
        var point = new Vector2[edges];
        for (int e = 0; e < edges; e++) linkA[e] = linkB[e] = -1;
        int H(int i, int j) => j * n + i;
        int V(int i, int j) => n * n + j * n + i;
        Vector2 Cut(int i0, int j0, int i1, int j1)
        {
            float a = v[j0 * n + i0], b = v[j1 * n + i1];
            return Vector2.Lerp(At(i0, j0), At(i1, j1), a / (a - b));
        }
        void Link(int a, int b)
        {
            if (linkA[a] < 0) linkA[a] = b; else linkB[a] = b;
            if (linkA[b] < 0) linkA[b] = a; else linkB[b] = a;
        }
        var cuts = new int[4];
        for (int j = 0; j < n - 1; j++)
            for (int i = 0; i < n - 1; i++)
            {
                bool a = v[j * n + i] > 0f, b = v[j * n + i + 1] > 0f, c = v[(j + 1) * n + i + 1] > 0f, d = v[(j + 1) * n + i] > 0f;
                int count = 0;
                if (a != b) { cuts[count++] = H(i, j); point[H(i, j)] = Cut(i, j, i + 1, j); }
                if (b != c) { cuts[count++] = V(i + 1, j); point[V(i + 1, j)] = Cut(i + 1, j, i + 1, j + 1); }
                if (c != d) { cuts[count++] = H(i, j + 1); point[H(i, j + 1)] = Cut(i, j + 1, i + 1, j + 1); }
                if (d != a) { cuts[count++] = V(i, j); point[V(i, j)] = Cut(i, j, i, j + 1); }
                if (count == 2) Link(cuts[0], cuts[1]);
                else if (count == 4)
                {
                    float mid = (v[j * n + i] + v[j * n + i + 1] + v[(j + 1) * n + i + 1] + v[(j + 1) * n + i]) * 0.25f;
                    if ((mid > 0f) == a)
                    {
                        Link(cuts[0], cuts[1]);
                        Link(cuts[2], cuts[3]);
                    }
                    else
                    {
                        Link(cuts[0], cuts[3]);
                        Link(cuts[1], cuts[2]);
                    }
                }
            }
        var loops = new List<List<Vector2>>();
        var seen = new bool[edges];
        for (int start = 0; start < edges; start++)
        {
            if (linkA[start] < 0 || seen[start]) continue;
            var loop = new List<Vector2>();
            int prev = -1, at = start;
            while (!seen[at])
            {
                seen[at] = true;
                loop.Add(point[at]);
                int next = -1;
                if (linkA[at] >= 0 && linkA[at] != prev && !seen[linkA[at]]) next = linkA[at];
                else if (linkB[at] >= 0 && linkB[at] != prev && !seen[linkB[at]]) next = linkB[at];
                if (next < 0) break;
                prev = at;
                at = next;
            }
            loops.Add(loop);
        }
        return loops;
    }

    static float Area(List<Vector2> loop)
    {
        float a = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var p = loop[i];
            var q = loop[(i + 1) % loop.Count];
            a += p.x * q.y - q.x * p.y;
        }
        return a * 0.5f;
    }

    static List<Vector2> Resampled(List<Vector2> loop, float step)
    {
        var o = new List<Vector2> { loop[0] };
        float carry = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var a = loop[i];
            var b = loop[(i + 1) % loop.Count];
            float seg = (b - a).magnitude, t = step - carry;
            while (t <= seg)
            {
                o.Add(Vector2.Lerp(a, b, t / seg));
                t += step;
            }
            carry = seg - (t - step);
        }
        if (o.Count > 1 && (o[o.Count - 1] - o[0]).magnitude < step * 0.5f) o.RemoveAt(o.Count - 1);
        return o;
    }
}
