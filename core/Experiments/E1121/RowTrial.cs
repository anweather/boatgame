// The experiment's row along a lane: a side's houses in order along it, each pair of neighbours whose front corners lie within JoinMost of each other given one shared side wall on the line splitting the bend (through the point where their fronts meet, turned halfway between their fronts), and the bent test lanes laid the way TownCore.Rows lays a row.
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class RowTrial
{
    public const float JoinMost = 3f, Parallel = 0.3f;

    public static float Along(List<Vector2> lane, Vector2 p)
    {
        float best = float.PositiveInfinity, at = 0f, walked = 0f;
        for (int k = 1; k < lane.Count; k++)
        {
            var a = lane[k - 1];
            var d = lane[k] - a;
            float len = d.magnitude;
            if (len < 1e-5f) continue;
            float t = Mathf.Clamp(Vector2.Dot(p - a, d) / (len * len), 0f, 1f);
            float dist = (a + d * t - p).magnitude;
            if (dist < best) { best = dist; at = walked + t * len; }
            walked += len;
        }
        return at;
    }

    public static Vector2 At(List<Vector2> lane, float s, out Vector2 dir)
    {
        float walked = 0f;
        for (int k = 1; k < lane.Count; k++)
        {
            var a = lane[k - 1];
            var d = lane[k] - a;
            float len = d.magnitude;
            if (len < 1e-5f) continue;
            if (walked + len >= s || k == lane.Count - 1)
            {
                dir = d / len;
                return a + d * Mathf.Clamp01((s - walked) / len);
            }
            walked += len;
        }
        dir = Vector2.right;
        return lane[lane.Count - 1];
    }

    public static float Length(List<Vector2> lane)
    {
        float l = 0f;
        for (int k = 1; k < lane.Count; k++) l += (lane[k] - lane[k - 1]).magnitude;
        return l;
    }

    public static List<FootprintTrial> Ordered(List<Vector2> lane, IEnumerable<FootprintTrial> side) => side.OrderBy(h => Along(lane, (h.frontA + h.frontB) * 0.5f)).ToList();

    static bool Meet(Vector2 p, Vector2 d, Vector2 q, Vector2 e, out Vector2 at)
    {
        float den = d.x * e.y - d.y * e.x;
        at = p;
        if (Mathf.Abs(den) < 1e-6f) return false;
        float t = ((q.x - p.x) * e.y - (q.y - p.y) * e.x) / den;
        at = p + d * t;
        return true;
    }

    public static List<FootprintTrial> Joined(List<FootprintTrial> ordered, out int joins)
    {
        var fa = ordered.Select(h => h.frontA).ToList();
        var fb = ordered.Select(h => h.frontB).ToList();
        var ba = ordered.Select(h => h.backA).ToList();
        var bb = ordered.Select(h => h.backB).ToList();
        joins = 0;
        for (int i = 0; i + 1 < ordered.Count; i++)
        {
            var h = ordered[i];
            var o = ordered[i + 1];
            if ((h.frontB - o.frontA).magnitude > JoinMost) continue;
            var dh = (h.frontB - h.frontA).normalized;
            var dO = (o.frontB - o.frontA).normalized;
            var mid = (h.frontB + o.frontA) * 0.5f;
            var p = mid;
            if (Vector2.Angle(dh, dO) > Parallel && Meet(h.frontA, dh, o.frontA, dO, out var meet) && (meet - mid).magnitude <= JoinMost) p = meet;
            var inward = -(h.Front + o.Front).normalized;
            if (!Meet(h.frontA, dh, p, inward, out var hf) || !Meet(h.backA, (h.backB - h.backA).normalized, p, inward, out var hb)) continue;
            if (!Meet(o.frontA, dO, p, inward, out var of) || !Meet(o.backA, (o.backB - o.backA).normalized, p, inward, out var ob)) continue;
            fb[i] = hf;
            bb[i] = hb;
            fa[i + 1] = of;
            ba[i + 1] = ob;
            joins++;
        }
        var kept = new List<FootprintTrial>();
        for (int i = 0; i < ordered.Count; i++) kept.Add(ordered[i].With(fa[i], fb[i], bb[i], ba[i]));
        return kept;
    }

    public static (float overlap, float gap) BetweenNeighbours(List<FootprintTrial> ordered, float cell = 0.1f)
    {
        float overlap = 0f, gap = 0f;
        for (int i = 0; i + 1 < ordered.Count; i++)
        {
            var h = ordered[i];
            var o = ordered[i + 1];
            if ((h.frontB - o.frontA).magnitude > JoinMost) continue;
            var pts = h.Corners.Concat(o.Corners).ToArray();
            float x0 = pts.Min(p => p.x), x1 = pts.Max(p => p.x), y0 = pts.Min(p => p.y), y1 = pts.Max(p => p.y);
            var mid = (h.frontB + o.frontA) * 0.5f;
            var inward = -(h.Front + o.Front).normalized;
            float deep = Mathf.Min(h.Depth, o.Depth);
            for (float y = y0 + cell * 0.5f; y < y1; y += cell)
                for (float x = x0 + cell * 0.5f; x < x1; x += cell)
                {
                    var q = new Vector2(x, y);
                    bool inH = h.Contains(q), inO = o.Contains(q);
                    if (inH && inO) overlap += cell * cell;
                    else if (!inH && !inO && Past(q, h.frontB, h.backB, h.frontA) && Past(q, o.frontA, o.backA, o.frontB))
                    {
                        float d = Vector2.Dot(q - mid, inward);
                        if (d >= 0f && d <= deep) gap += cell * cell;
                    }
                }
        }
        return (overlap, gap);
    }

    static bool Past(Vector2 q, Vector2 a, Vector2 b, Vector2 inside)
    {
        var e = b - a;
        float Side(Vector2 p) => e.x * (p.y - a.y) - e.y * (p.x - a.x);
        return Side(q) * Side(inside) < 0f;
    }

    public static List<Vector2> Part(List<Vector2> lane, float from, float to)
    {
        var part = new List<Vector2> { At(lane, from, out _) };
        float walked = 0f;
        for (int k = 1; k < lane.Count; k++)
        {
            walked += (lane[k] - lane[k - 1]).magnitude;
            if (walked > from && walked < to) part.Add(lane[k]);
        }
        part.Add(At(lane, to, out _));
        return part;
    }

    public static List<Vector2> Curved(params (float length, float turn)[] pieces)
    {
        const float step = 0.5f;
        var p = Vector2.zero;
        float heading = 0f;
        var lane = new List<Vector2> { p };
        foreach (var (length, turn) in pieces)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt(length / step));
            for (int k = 0; k < n; k++)
            {
                heading += turn * Mathf.Deg2Rad / n;
                p += new Vector2(Mathf.Sin(heading), Mathf.Cos(heading)) * (length / n);
                lane.Add(p);
            }
        }
        return lane;
    }

    public static List<Vector2> Bent(float skew, float pitch, int houses, float straight) => Curved((straight, 0f), (pitch * houses, 2f * skew * houses), (straight, 0f));

    public static List<FootprintTrial> LaidRow(List<Vector2> lane, float from, float to, float pitch, float front, float depth, int side, RidgeTrial ridge, int seed, int idFrom, bool asRowsLays)
    {
        var row = new List<FootprintTrial>();
        int n = 0;
        for (float t = from + pitch * 0.5f, step = pitch; t <= to - pitch * 0.5f + 1e-3f; t += step)
        {
            var c = At(lane, t, out var dir);
            var normal = new Vector2(-dir.y, dir.x) * side;
            var house = FootprintTrial.Rectangle(c + normal * front, -normal, pitch, depth, 0f, Eaves(seed, idFrom + n), ridge, WallOf(seed, idFrom + n), idFrom + n, dir);
            if (asRowsLays && row.Any(o => Overlaps(o, house, TownCore.Overlap)))
            {
                step = TownCore.Slide;
                continue;
            }
            row.Add(house);
            n++;
            step = pitch;
        }
        return row;
    }

    public static bool Overlaps(FootprintTrial a, FootprintTrial b, float slack)
    {
        var pa = a.Corners;
        var pb = b.Corners;
        foreach (var poly in new[] { pa, pb })
            for (int k = 0; k < 4; k++)
            {
                var e = poly[(k + 1) % 4] - poly[k];
                if (e.sqrMagnitude < 1e-8f) continue;
                var axis = new Vector2(-e.y, e.x).normalized;
                float a0 = pa.Min(p => Vector2.Dot(p, axis)), a1 = pa.Max(p => Vector2.Dot(p, axis));
                float b0 = pb.Min(p => Vector2.Dot(p, axis)), b1 = pb.Max(p => Vector2.Dot(p, axis));
                if (Mathf.Min(a1, b1) - Mathf.Max(a0, b0) <= slack) return false;
            }
        return true;
    }

    public static float Eaves(int seed, int i) => Seeded.Unit(seed, i, 1121) < 0.3f ? KitBuildings.Storey * 2f : KitBuildings.Storey + 0.9f;

    public static Color WallOf(int seed, int i)
    {
        float u = Seeded.Unit(seed, i, 1122);
        return Color.Lerp(new Color(0.62f, 0.6f, 0.56f), new Color(0.8f, 0.77f, 0.7f), u);
    }
}
