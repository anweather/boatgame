using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Step 4 of a fresh city (#1792): the main ways, before any house and before any levelling: the easiest way for feet and carts from each place to the next and out to the fields, round a hill sooner than over it, over a stream square to it and only where it must; a way already trodden is easier than a new one, so the second runs along the first as far as it helps. Their points lie on the ground as it is.
public sealed class FreshWay
{
    public string name, why;
    public RoadRank rank;
    public CityStreetKind kind = CityStreetKind.Street;
    public float half;
    public bool main, bridge, terrace;
    public readonly List<Vector3> line = new();

    public float Length
    {
        get
        {
            float sum = 0f;
            for (int k = 1; k < line.Count; k++) sum += (Flat(k) - Flat(k - 1)).magnitude;
            return sum;
        }
    }

    public Vector2 Flat(int k) => new(line[k].x, line[k].z);

    public float Nearest(Vector2 p, out float y, out int at, out float share)
    {
        float best = float.MaxValue;
        (y, at, share) = (0f, 0, 0f);
        for (int k = 1; k < line.Count; k++)
        {
            Vector2 a = Flat(k - 1), ab = Flat(k) - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), d = (a + ab * t - p).sqrMagnitude;
            if (d >= best) continue;
            best = d;
            (y, at, share) = (Mathf.Lerp(line[k - 1].y, line[k].y, t), k, t);
        }
        return Mathf.Sqrt(best);
    }

    public float Nearest(Vector2 p, out float y) => Nearest(p, out y, out _, out _);
}

public sealed class FreshBridge
{
    public Vector2 from, to;
    public float y;
    public FreshWay on;
}

public sealed class MainWays
{
    public const float Trodden = 0.55f, StreamDear = 26f, Half = 3.4f, MinorHalf = 2.2f, Every = 4f, BridgeOver = 1.6f;

    public readonly Districts districts;
    public readonly List<FreshWay> all = new();
    public readonly List<FreshBridge> bridges = new();
    readonly LandField trodden;

    public MainWays(Districts d)
    {
        districts = d;
        trodden = d.read.land.worn.Like();
        Lay("Quay Street", d.quay, d.market, true, "from the landing to the market");
        Lay("Hall Street", d.market, d.great, true, "from the market up to the great house");
        if (d.hasFord) Lay("Bridge Street", d.market, d.ford, true, "from the market to the ford");
        Lay("Down Road", d.market, d.fields, true, "from the market inland to the fields");
        Lay("Tan Street", d.works, d.quay, false, "from the works to the ships, not through the market");
        if (all.Count > 0 && all[^1] is { name: "Tan Street" } tan && tan.Nearest(d.market, out _) < 30f) tan.why = "from the works to the market, and by Quay Street to the ships";
        Lay("Smith Street", d.works, d.market, false, "from the works to the market");
        Bridges();
    }

    float Cost(int a, int b, float step)
    {
        var read = districts.read;
        float own = districts.Cost(a, b, step);
        if (own == float.MaxValue) return own;
        if (read.toStream.v[b] < 2f) own += step * StreamDear / 4f;
        return trodden.v[b] > 0.5f && trodden.v[a] > 0.5f ? own * Trodden : own;
    }

    void Lay(string name, Vector2 from, Vector2 to, bool main, string why)
    {
        var h = districts.read.land.worn;
        var came = new int[h.v.Length];
        int start = h.CellOf(from), end = h.CellOf(to);
        var far = h.Walked(new[] { (start, 0f) }, Cost, came, float.MaxValue, c => c == end);
        if (far.v[end] == float.MaxValue) return;
        var cells = new List<int>();
        for (int c = end; c != start; c = came[c]) cells.Add(c);
        cells.Add(start);
        cells.Reverse();
        int first = 0;
        while (first < cells.Count - 1 && trodden.v[cells[first]] > 0.5f && trodden.v[cells[first + 1]] > 0.5f) first++;
        int last = cells.Count - 1;
        while (last > first && trodden.v[cells[last]] > 0.5f && trodden.v[cells[last - 1]] > 0.5f) last--;
        if (last - first < 2) return;
        var line = cells.GetRange(first, last - first + 1).ConvertAll(c => h.At(c));
        if (first == 0) line[0] = from;
        else line[0] = OnAWay(line[0]);
        if (last == cells.Count - 1) line[line.Count - 1] = to;
        else line[line.Count - 1] = OnAWay(line[line.Count - 1]);
        var way = new FreshWay { name = name, why = why, main = main, rank = main ? RoadRank.Major : RoadRank.Minor, half = main ? Half : MinorHalf };
        foreach (var p in FreshLines.Even(FreshLines.Eased(line, 5), Every)) way.line.Add(new Vector3(p.x, h[p], p.y));
        all.Add(way);
        foreach (var p in way.line)
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++) trodden.v[h.CellOf(new Vector2(p.x + dx * h.cell, p.z + dy * h.cell))] = 1f;
    }

    Vector2 OnAWay(Vector2 p)
    {
        var best = p;
        float least = 14f;
        foreach (var w in all)
            foreach (var q in w.line)
            {
                float d = (new Vector2(q.x, q.z) - p).magnitude;
                if (d < least) (least, best) = (d, new Vector2(q.x, q.z));
            }
        return best;
    }

    void Bridges()
    {
        var read = districts.read;
        foreach (var w in all)
            for (int k = 1; k < w.line.Count; k++)
                foreach (var (s, j) in Crossed(w.Flat(k - 1), w.Flat(k)))
                {
                    float half = FreshLand.Half(s, j) + 3.5f;
                    var way = (w.Flat(Mathf.Min(k + 1, w.line.Count - 1)) - w.Flat(Mathf.Max(0, k - 2))).normalized;
                    var at = read.land.Station(s, j);
                    if (bridges.Exists(b => (Vector2.Lerp(b.from, b.to, 0.5f) - at).magnitude < 16f)) continue;
                    bridges.Add(new FreshBridge { from = at - way * half, to = at + way * half, on = w, y = Mathf.Max(FreshLand.Bed(s, j) + BridgeOver, Mathf.Max(read.Height(at - way * half), read.Height(at + way * half))) });
                }
    }

    IEnumerable<(StreamBed, int)> Crossed(Vector2 a, Vector2 b)
    {
        var land = districts.read.land;
        foreach (var s in land.streams.all)
            for (int k = 1; k < s.many; k++)
                if (FreshLines.Cross(a, b, land.Station(s, k - 1), land.Station(s, k), out _)) yield return (s, k);
    }
}
