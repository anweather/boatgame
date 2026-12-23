using System.Collections.Generic;
using UnityEngine;

// A city plan's streets as play lays them, seen from above (C84): each street a ribbon as wide as its way along its points sampled every Step, its sides square to its line there (CityPaving's ribbon, triangle for triangle), rasterised on a grid of Cell, the market's circle (its square, laid after the streets meet) and the small squares where they meet, the plots, open plots and greens beside them; where two streets' surfaces lie on one another by more than Seam (Overlap; the island's own paths on one another apart), each meeting of a street's end with another street or two streets crossing and its angle (a Sliver where it is under SquareLeast degrees off the other, no square is laid over it and the two do not meet end to end), and each end whose middle comes within GapReach of another street's surface, or of the street it meets at its corners, with bare ground between (a Gap; a house between is a dead end, and a wider street handing over to a narrower one end to end has shoulders, not a gap); the widths by rank as laid and as seen (the surface across a street's middle at every point, other streets' surfaces counted).
public sealed class CityStreetSurface
{
    public const float Seam = 0.05f, Cell = 0.5f, Step = 2f, Margin = 20f, SquareLeast = 60f, GapReach = 10f, Touch = 0.75f, MeetReach = 1.5f;

    public readonly CityPlan plan;
    public readonly List<CityStreet> streets = new();
    public readonly Vector2 origin;
    public readonly int width, height;
    public readonly byte[] count, deep;
    public readonly int[] first, second, stamp, deepStamp;
    public readonly bool[] square, built;
    public readonly List<Vector2> joints = new();

    public sealed class Meeting
    {
        public CityStreet street, other;
        public Vector2 at;
        public float degrees;
        public bool end, ends, squared;
    }

    public sealed class Gap
    {
        public CityStreet street;
        public Vector2 at;
        public float metres;
    }

    public readonly List<Meeting> meetings = new();
    public readonly List<Gap> gaps = new();

    public static bool Drawn(CityStreet s) => s.kind != CityStreetKind.Bridge && s.way.points.Count >= 2;

    public static float HalfOf(CityStreet s) => Mathf.Max(0.6f, s.way.halfWidth);

    public CityStreetSurface(CityPlan plan)
    {
        this.plan = plan;
        foreach (var s in plan.streets)
            if (Drawn(s)) streets.Add(s);
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var s in streets)
            foreach (var p in s.way.points)
            {
                lo = Vector2.Min(lo, new Vector2(p.x, p.z));
                hi = Vector2.Max(hi, new Vector2(p.x, p.z));
            }
        if (streets.Count == 0) lo = hi = plan.centre;
        origin = lo - Vector2.one * Margin;
        width = Mathf.CeilToInt((hi.x - lo.x + 2f * Margin) / Cell);
        height = Mathf.CeilToInt((hi.y - lo.y + 2f * Margin) / Cell);
        count = new byte[width * height];
        deep = new byte[width * height];
        first = new int[width * height];
        second = new int[width * height];
        stamp = new int[width * height];
        deepStamp = new int[width * height];
        square = new bool[width * height];
        built = new bool[width * height];
        for (int k = 0; k < first.Length; k++) first[k] = -1;
        for (int i = 0; i < streets.Count; i++) Lay(i);
        foreach (var p in plan.plots) Rect(p.at, p.front, p.width, p.depth);
        foreach (var p in plan.open) Rect(p.at, p.front, p.width, p.depth);
        foreach (var a in plan.areas)
            if (a.radius <= 0f && a.width > 0f && a.depth > 0f) Rect(a.at, a.front, a.width, a.depth);
        if (plan.marketRadius > 0f) Disc(plan.market, plan.marketRadius);
        foreach (var a in plan.areas)
            if ((a.kind == CityYard.Square || CityJoins.IsJoint(a)) && a.radius > 0f) Disc(a.at, a.radius);
        Meet();
    }

    public static List<Vector2> Line(CityStreet s)
    {
        var pts = s.way.points;
        var line = new List<Vector2> { new(pts[0].x, pts[0].z) };
        for (int i = 1; i < pts.Count; i++)
        {
            var a = new Vector2(pts[i - 1].x, pts[i - 1].z);
            var b = new Vector2(pts[i].x, pts[i].z);
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Step));
            for (int j = 1; j <= n; j++) line.Add(Vector2.Lerp(a, b, j / (float)n));
        }
        return line;
    }

    public static (Vector2 l, Vector2 r) Sides(List<Vector2> line, int i, float half)
    {
        var dir = (i + 1 < line.Count ? line[i + 1] : line[i]) - (i > 0 ? line[i - 1] : line[i]);
        if (dir.sqrMagnitude < 1e-6f) dir = Vector2.up;
        dir.Normalize();
        var side = new Vector2(dir.y, -dir.x);
        return (line[i] - side * half, line[i] + side * half);
    }

    public int Index(Vector2 p)
    {
        int x = Mathf.FloorToInt((p.x - origin.x) / Cell), y = Mathf.FloorToInt((p.y - origin.y) / Cell);
        return x < 0 || y < 0 || x >= width || y >= height ? -1 : y * width + x;
    }

    public Vector2 At(int c) => origin + new Vector2((c % width + 0.5f) * Cell, (c / width + 0.5f) * Cell);

    void Lay(int id)
    {
        var s = streets[id];
        var line = Line(s);
        float half = HalfOf(s);
        var l = new Vector2[line.Count];
        var r = new Vector2[line.Count];
        for (int i = 0; i < line.Count; i++) (l[i], r[i]) = Sides(line, i, half);
        for (int i = 0; i + 1 < line.Count; i++)
        {
            Triangle(id, l[i], l[i + 1], r[i]);
            Triangle(id, r[i], l[i + 1], r[i + 1]);
        }
    }

    void Triangle(int id, Vector2 a, Vector2 b, Vector2 c)
    {
        var lo = Vector2.Min(a, Vector2.Min(b, c));
        var hi = Vector2.Max(a, Vector2.Max(b, c));
        int x0 = Mathf.Max(0, Mathf.FloorToInt((lo.x - origin.x) / Cell)), x1 = Mathf.Min(width - 1, Mathf.FloorToInt((hi.x - origin.x) / Cell));
        int y0 = Mathf.Max(0, Mathf.FloorToInt((lo.y - origin.y) / Cell)), y1 = Mathf.Min(height - 1, Mathf.FloorToInt((hi.y - origin.y) / Cell));
        float area = Cross(b - a, c - a);
        if (Mathf.Abs(area) < 1e-6f) return;
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var p = origin + new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell);
                float w0 = Cross(b - a, p - a), w1 = Cross(c - b, p - b), w2 = Cross(a - c, p - c);
                bool inside = area > 0f ? w0 >= 0f && w1 >= 0f && w2 >= 0f : w0 <= 0f && w1 <= 0f && w2 <= 0f;
                if (!inside) continue;
                int k = y * width + x;
                float sg = area > 0f ? 1f : -1f;
                bool within = sg * w0 >= Seam * (b - a).magnitude && sg * w1 >= Seam * (c - b).magnitude && sg * w2 >= Seam * (a - c).magnitude;
                if (within && deepStamp[k] != id + 1)
                {
                    deepStamp[k] = id + 1;
                    if (deep[k] < 255) deep[k]++;
                }
                if (stamp[k] == id + 1) continue;
                stamp[k] = id + 1;
                if (count[k] == 0) first[k] = id;
                else if (count[k] == 1) second[k] = id;
                if (count[k] < 255) count[k]++;
            }
    }

    void Disc(Vector2 at, float radius)
    {
        int x0 = Mathf.Max(0, Mathf.FloorToInt((at.x - radius - origin.x) / Cell)), x1 = Mathf.Min(width - 1, Mathf.FloorToInt((at.x + radius - origin.x) / Cell));
        int y0 = Mathf.Max(0, Mathf.FloorToInt((at.y - radius - origin.y) / Cell)), y1 = Mathf.Min(height - 1, Mathf.FloorToInt((at.y + radius - origin.y) / Cell));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
                if ((origin + new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell) - at).magnitude <= radius) square[y * width + x] = true;
    }

    void Rect(Vector2 at, Vector2 front, float w, float d)
    {
        var side = new Vector2(front.y, -front.x);
        float r = 0.5f * Mathf.Sqrt(w * w + d * d);
        int x0 = Mathf.Max(0, Mathf.FloorToInt((at.x - r - origin.x) / Cell)), x1 = Mathf.Min(width - 1, Mathf.FloorToInt((at.x + r - origin.x) / Cell));
        int y0 = Mathf.Max(0, Mathf.FloorToInt((at.y - r - origin.y) / Cell)), y1 = Mathf.Min(height - 1, Mathf.FloorToInt((at.y + r - origin.y) / Cell));
        for (int y = y0; y <= y1; y++)
            for (int x = x0; x <= x1; x++)
            {
                var o = origin + new Vector2((x + 0.5f) * Cell, (y + 0.5f) * Cell) - at;
                if (Mathf.Abs(Vector2.Dot(o, side)) <= w * 0.5f && Mathf.Abs(Vector2.Dot(o, front)) <= d * 0.5f) built[y * width + x] = true;
            }
    }

    public bool Built(Vector2 p)
    {
        int k = Index(p);
        return k >= 0 && built[k];
    }

    static float Cross(Vector2 a, Vector2 b) => a.x * b.y - a.y * b.x;

    public bool Covered(Vector2 p, CityStreet but = null)
    {
        int k = Index(p);
        if (k < 0 || count[k] == 0) return false;
        if (but == null || count[k] > 1) return true;
        return streets[first[k]] != but;
    }

    public bool OnSquare(Vector2 p)
    {
        int k = Index(p);
        return k >= 0 && square[k];
    }

    public bool InMarket(Vector2 p) => (p - plan.market).magnitude <= plan.marketRadius;

    bool Overlaps(int k, bool countMarket, bool islands) => deep[k] > 1 && !square[k] && (countMarket || !InMarket(At(k))) && IslandsOnly(k) == islands;

    bool IslandsOnly(int k) => streets[first[k]].island && streets[second[k]].island;

    public float OverlapMetres(bool countMarket = false, bool islands = false)
    {
        int n = 0;
        for (int k = 0; k < count.Length; k++)
            if (Overlaps(k, countMarket, islands)) n++;
        return n * Cell * Cell;
    }

    public List<Vector2> OverlapCells(bool countMarket = false)
    {
        var cells = new List<Vector2>();
        for (int k = 0; k < count.Length; k++)
            if (Overlaps(k, countMarket, false)) cells.Add(At(k));
        return cells;
    }

    public (CityStreet, CityStreet) OverlapPair(Vector2 p)
    {
        int k = Index(p);
        return (streets[first[k]], streets[second[k]]);
    }

    public IEnumerable<(CityStreet, CityStreet)> OverlapCellPairs()
    {
        for (int k = 0; k < count.Length; k++)
            if (Overlaps(k, false, false)) yield return (streets[first[k]], streets[second[k]]);
    }

    public IEnumerable<Meeting> Slivers()
    {
        foreach (var m in meetings)
            if (m.degrees < SquareLeast && !m.squared && !m.ends) yield return m;
    }

    static float Degrees(Vector2 a, Vector2 b)
    {
        float d = Vector2.Angle(a, b);
        return d > 90f ? 180f - d : d;
    }

    static Vector2 DirAt(List<Vector2> line, int i)
    {
        var d = line[Mathf.Min(line.Count - 1, i + 1)] - line[Mathf.Max(0, i - 1)];
        return d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.up;
    }

    public static float Nearest(List<Vector2> line, Vector2 p, out int segment, out Vector2 foot)
    {
        float best = float.MaxValue;
        segment = 0;
        foot = line[0];
        for (int i = 1; i < line.Count; i++)
        {
            var a = line[i - 1];
            var ab = line[i] - a;
            float t = ab.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude) : 0f;
            var q = a + ab * t;
            float d = (q - p).magnitude;
            if (d < best)
            {
                best = d;
                segment = i - 1;
                foot = q;
            }
        }
        return best;
    }

    void Meet()
    {
        var lines = new List<List<Vector2>>();
        foreach (var s in streets) lines.Add(Line(s));
        var boxes = lines.ConvertAll(l => new LineBox(l));
        for (int i = 0; i < streets.Count; i++)
        {
            var s = streets[i];
            var line = lines[i];
            for (int e = 0; e < 2; e++)
            {
                int at = e == 0 ? 0 : line.Count - 1;
                var p = line[at];
                if (InMarket(p)) continue;
                var outward = e == 0 ? (line[0] - line[1]).normalized : (line[at] - line[at - 1]).normalized;
                Meeting best = null;
                float bestOff = float.MaxValue;
                for (int j = 0; j < streets.Count; j++)
                {
                    if (j == i || boxes[j].Beyond(p, HalfOf(streets[j]) + Mathf.Max(MeetReach + HalfOf(s), GapReach))) continue;
                    float d = Nearest(lines[j], p, out int seg, out var foot);
                    float off = d - HalfOf(streets[j]);
                    if (off > MeetReach + HalfOf(s) && off > GapReach) continue;
                    if (off <= MeetReach && off < bestOff)
                    {
                        bestOff = off;
                        var lj = lines[j];
                        bool atEnd = (p - lj[0]).magnitude <= HalfOf(s) + HalfOf(streets[j]) || (p - lj[lj.Count - 1]).magnitude <= HalfOf(s) + HalfOf(streets[j]);
                        best = new Meeting { street = s, other = streets[j], at = foot, end = true, ends = atEnd, degrees = Degrees(outward, DirAt(lj, seg + 1)), squared = OnSquare(foot) };
                    }
                }
                if (best != null) meetings.Add(best);
                var (l, r) = Sides(line, at, HalfOf(s));
                float worst = -1f;
                int met = -1;
                for (float t = 0f; t <= GapReach; t += Cell * 0.5f)
                {
                    var q = p + outward * t;
                    if (Built(q)) break;
                    int k = Index(q);
                    if (OnSquare(q)) { worst = t; break; }
                    if (k >= 0 && count[k] > 0 && (streets[first[k]] != s || count[k] > 1)) { worst = t; met = streets[first[k]] != s ? first[k] : second[k]; break; }
                }
                bool near = worst >= 0f;
                bool handover = met >= 0 && ((p - lines[met][0]).magnitude <= HalfOf(s) + HalfOf(streets[met]) || (p - lines[met][lines[met].Count - 1]).magnitude <= HalfOf(s) + HalfOf(streets[met]));
                if (near && met >= 0 && !handover)
                    foreach (var q0 in new[] { l, r })
                        for (float t = 0f; t <= GapReach; t += Cell * 0.5f)
                        {
                            var q = q0 + outward * t;
                            if (Built(q)) break;
                            int k = Index(q);
                            if (k < 0 || count[k] == 0 || OnSquare(q)) continue;
                            if (first[k] == met || count[k] > 1 && second[k] == met) { worst = Mathf.Max(worst, t); break; }
                            if (streets[first[k]] != s) break;
                        }
                if (near && worst > Touch) gaps.Add(new Gap { street = s, at = p, metres = worst });
            }
        }
        var drawn = lines.ConvertAll(l => new CrossingRuns(l));
        for (int i = 0; i < streets.Count; i++)
            for (int j = i + 1; j < streets.Count; j++)
                foreach (var (at, degrees) in Crossings(drawn[i], drawn[j]))
                    if (!InMarket(at)) meetings.Add(new Meeting { street = streets[i], other = streets[j], at = at, degrees = degrees, squared = OnSquare(at) });
    }

    public static IEnumerable<(Vector2 at, float degrees)> Crossings(List<Vector2> a, List<Vector2> b) => Crossings(new CrossingRuns(a), new CrossingRuns(b));

    static List<(Vector2 at, float degrees)> Crossings(CrossingRuns of, CrossingRuns with)
    {
        Vector2[] a = of.line, b = with.line;
        var found = new List<(Vector2, float)>();
        for (int i = 1; i < a.Length; i++)
        {
            var p = a[i - 1];
            var r = a[i] - p;
            for (int run = 0; run < with.Count; run++)
            {
                if (with.Misses(run, p, r)) continue;
                for (int j = with.From(run), to = with.To(run); j < to; j++)
                {
                    var q = b[j - 1];
                    var s = b[j] - q;
                    float den = Cross(r, s);
                    if (Mathf.Abs(den) < 1e-6f) continue;
                    float t = Cross(q - p, s) / den, u = Cross(q - p, r) / den;
                    bool endA = (i == 1 && t < 0.02f) || (i == a.Length - 1 && t > 0.98f);
                    bool endB = (j == 1 && u < 0.02f) || (j == b.Length - 1 && u > 0.98f);
                    if (t < 0f || t > 1f || u < 0f || u > 1f || endA || endB) continue;
                    var at = p + r * t;
                    bool again = false;
                    foreach (var (o, _) in found)
                        if ((o - at).magnitude < 4f) again = true;
                    if (!again) found.Add((at, Degrees(r, s)));
                }
            }
        }
        return found;
    }

    public float SeenAcross(CityStreet s, Vector2 p, Vector2 dir)
    {
        var side = new Vector2(dir.y, -dir.x);
        float half = HalfOf(s), most = half + 30f, l = 0f, r = 0f;
        for (float t = Cell * 0.5f; t <= most; t += Cell * 0.5f)
        {
            if (!Covered(p + side * t)) break;
            r = t;
        }
        for (float t = Cell * 0.5f; t <= most; t += Cell * 0.5f)
        {
            if (!Covered(p - side * t)) break;
            l = t;
        }
        return l + r;
    }

    public SortedDictionary<RoadRank, (float laid, float middle, float wide, float metres)> Widths()
    {
        var by = new SortedDictionary<RoadRank, List<float>>();
        var laid = new SortedDictionary<RoadRank, float>();
        var metres = new SortedDictionary<RoadRank, float>();
        foreach (var s in streets)
        {
            if (s.island) continue;
            var line = Line(s);
            if (!by.TryGetValue(s.rank, out var l)) by[s.rank] = l = new List<float>();
            laid[s.rank] = Mathf.Max(laid.TryGetValue(s.rank, out var w) ? w : 0f, HalfOf(s) * 2f);
            for (int i = 0; i < line.Count; i++)
                if (!InMarket(line[i])) l.Add(SeenAcross(s, line[i], DirAt(line, i)));
            metres[s.rank] = (metres.TryGetValue(s.rank, out var m) ? m : 0f) + s.Length;
        }
        var result = new SortedDictionary<RoadRank, (float, float, float, float)>();
        foreach (var kv in by)
        {
            kv.Value.Sort();
            if (kv.Value.Count == 0) continue;
            result[kv.Key] = (laid[kv.Key], kv.Value[kv.Value.Count / 2], kv.Value[Mathf.Min(kv.Value.Count - 1, (int)(kv.Value.Count * 0.95f))], metres[kv.Key]);
        }
        return result;
    }
}
