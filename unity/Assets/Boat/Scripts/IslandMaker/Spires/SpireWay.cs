using System.Collections.Generic;
using UnityEngine;

// The way up an island of spires (brief 427), found in its land and cut into it as a ledge a body can walk: from the landing past a brow from which one looks down on one's own raft, over the saddle, on a small one on to the foot of the highest needle and half way round it, on a middle one to the needle a rope hangs from. It is looked for on a coarse grid (the shortest way that is nowhere steeper than it must be and keeps off the needles), smoothed, given a height that nowhere climbs faster than Steepest, and the land beside it is cut or filled no further than its banks need. Metres from the island's middle; the same for the same island on every machine. Plain sums, any thread.
public sealed class SpireWay
{
    public const float Steepest = 0.5f, Easy = 0.34f, Apart = 2f, Cuts = 2.2f, Fills = 1.5f, BankReach = 44f, Square = 16f, Headroom = 1.6f, OffTheRock = 2f, Terrace = 3.2f, TerraceLong = 7f, BrowLeast = 18f, ViewBanks = 1.2f;

    public readonly List<Vector3> line = new();
    public readonly float half, length;
    public readonly int saddleAt, browAt = -1;

    readonly Vector2 raft;
    readonly Dictionary<(int, int), List<int>> near = new();

    public Vector3 Top => line[^1];
    public Vector3 Saddle => line[saddleAt];

    public static float Half(SpireIsle isle) => Mathf.Max(1.8f, SpireLand.Step(isle) * 0.8f);

    SpireWay(SpireIsle isle, List<Vector2> flat, Vector2 saddle, Vector2? brow)
    {
        half = Half(isle);
        raft = isle.RaftLies;
        var high = Graded(flat.ConvertAll(isle.Land));
        for (int k = 0; k < flat.Count; k++) line.Add(new Vector3(flat[k].x, high[k], flat[k].y));
        length = (line.Count - 1) * Apart;
        for (int k = 0; k < line.Count; k++)
        {
            if ((flat[k] - saddle).sqrMagnitude < (flat[saddleAt] - saddle).sqrMagnitude) saddleAt = k;
            if (brow is { } over && (browAt < 0 || (flat[k] - over).sqrMagnitude < (flat[browAt] - over).sqrMagnitude)) browAt = k;
            Keep(k, flat[k], half + BankReach);
        }
    }

    void Keep(int k, Vector2 at, float off)
    {
        for (int j = At(at.y - off); j <= At(at.y + off); j++)
            for (int i = At(at.x - off); i <= At(at.x + off); i++)
            {
                if (!near.TryGetValue((i, j), out var some)) near[(i, j)] = some = new List<int>();
                some.Add(k);
            }
    }

    static int At(float v) => Mathf.FloorToInt(v / Square);

    static float[] Graded(List<float> land)
    {
        int n = land.Count;
        var up = land.ToArray();
        var down = land.ToArray();
        for (int k = 1; k < n; k++) (up[k], down[k]) = (Mathf.Max(up[k], up[k - 1] - Steepest * Apart), Mathf.Min(down[k], down[k - 1] + Steepest * Apart));
        for (int k = n - 2; k >= 0; k--) (up[k], down[k]) = (Mathf.Max(up[k], up[k + 1] - Steepest * Apart), Mathf.Min(down[k], down[k + 1] + Steepest * Apart));
        for (int k = 0; k < n; k++) up[k] = 0.5f * (up[k] + down[k]);
        return up;
    }

    float WideAt(int k)
    {
        float from = Mathf.Min(Mathf.Abs(k - saddleAt), line.Count - 1 - k) * Apart / TerraceLong;
        return half + Terrace * Mathf.Exp(-from * from);
    }

    public bool Nearest(Vector2 p, out float off, out float high) => Nearest(p, out off, out high, out _);

    bool Nearest(Vector2 p, out float off, out float high, out float wide)
    {
        (off, high, wide) = (float.MaxValue, 0f, half);
        if (!near.TryGetValue((At(p.x), At(p.y)), out var some)) return false;
        foreach (int k in some)
        {
            if (k + 1 >= line.Count) continue;
            Vector3 a = line[k], b = line[k + 1];
            Vector2 from = new(a.x, a.z), along = new(b.x - a.x, b.z - a.z);
            float t = Mathf.Clamp01(Vector2.Dot(p - from, along) / Mathf.Max(along.sqrMagnitude, 1e-6f)), d = (p - from - along * t).magnitude;
            if (d < off) (off, high, wide) = (d, Mathf.Lerp(a.y, b.y, t), WideAt(k));
        }
        return off < half + BankReach;
    }

    public float Cut(Vector2 p, float land)
    {
        if (!Nearest(p, out float off, out float high, out float wide)) return land;
        float past = Mathf.Max(0f, off - wide);
        land = Mathf.Clamp(land, high - past * Fills, high + past * Cuts);
        return browAt < 0 || past <= 0f ? land : Mathf.Min(land, UnderTheView(p));
    }

    float UnderTheView(Vector2 p)
    {
        Vector2 from = new(line[browAt].x, line[browAt].z), way = raft - from, d = p - from;
        float far = way.magnitude, along = Vector2.Dot(d, way) / far, aside = Mathf.Abs(d.x * way.y - d.y * way.x) / far;
        if (along < 0f || along > BankReach) return float.MaxValue;
        return line[browAt].y + 1.1f - line[browAt].y * along / far + ViewBanks * Mathf.Max(0f, aside - 2.5f - 0.15f * along);
    }

    public static bool Clear(SpireIsle isle, Vector2 p, float off)
    {
        if (!isle.AnyNear(p)) return true;
        float land = isle.Land(p);
        return isle.Spires(new Vector3(p.x, land + 0.4f, p.y), true) < -off && isle.Spires(new Vector3(p.x, land + Headroom, p.y), true) < -off;
    }

    public Vector2 Brow(SpireIsle isle)
    {
        var at = new Vector2(line[browAt].x, line[browAt].z);
        return at + (isle.RaftLies - at).normalized * half;
    }

    public static float Over(SpireIsle isle, Vector3 eye, Vector2 raft, float least)
    {
        var from = new Vector2(eye.x, eye.z);
        float far = (raft - from).magnitude, over = 9f;
        for (float d = 5f; d < far - 12f && over > least; d += d < 60f ? 5f : 9f)
        {
            var p = Vector2.Lerp(from, raft, d / far);
            float at = Mathf.Lerp(eye.y, 1f, d / far);
            over = Mathf.Min(over, isle.Spires(new Vector3(p.x, at, p.y), true) > -1f ? -99f : at - isle.Land(p));
        }
        return over;
    }

    static Vector2? BrowOf(SpireIsle isle, Vector2 saddle, float off)
    {
        Vector2? best = null;
        float step = Mathf.Clamp(isle.reach / 60f, 5f, 16f), most = 0f, ahead = (saddle - isle.landing).magnitude;
        int n = Mathf.CeilToInt(ahead * 1.2f / step);
        for (int j = -n; j <= n; j++)
            for (int i = -n; i <= n; i++)
            {
                var p = isle.landing + new Vector2(i, j) * step;
                float land = isle.Land(p), detour = (p - isle.landing).magnitude + (saddle - p).magnitude - ahead, worth = Mathf.Min(land / isle.massif, 0.6f) - 0.5f * detour / ahead;
                if (land < BrowLeast || worth <= most || !Clear(isle, p, off)) continue;
                var eye = p + (isle.RaftLies - p).normalized * Half(isle);
                if (Over(isle, new Vector3(eye.x, land + 1.65f, eye.y), isle.RaftLies, 1f) > 1f) (most, best) = (worth, p);
            }
        return best;
    }

    static Vector2 SaddleOf(SpireIsle isle, float off)
    {
        Vector2 way = IslandShape.Compass(isle.longBearing), side = new(way.y, -way.x), best = isle.middle + way * (0.43f * isle.reach);
        float lowest = float.MaxValue;
        for (float t = 0.3f; t <= 0.56f; t += 0.02f)
        {
            var crest = Vector2.zero;
            float high = float.MinValue;
            for (float s = -0.12f; s <= 0.12f; s += 0.01f)
            {
                var p = isle.middle + way * (t * isle.reach) + side * (s * isle.reach);
                float land = isle.Land(p);
                if (land > high && Clear(isle, p, off + 3f)) (high, crest) = (land, p);
            }
            if (high > 0f && high < lowest) (lowest, best) = (high, crest);
        }
        return best;
    }

    public static Vector2 Beside(SpireIsle isle, Vector2 needle, Vector2 toward, float off)
    {
        var way = (toward - needle).normalized;
        for (float d = off; d < 0.5f * isle.reach; d += 1f)
            if (Clear(isle, needle + way * d, off)) return needle + way * d;
        return needle + way * off;
    }

    public static SpireWay Of(SpireIsle isle, SpireRope rope)
    {
        float off = Half(isle) + OffTheRock;
        var saddle = SaddleOf(isle, off);
        var brow = BrowOf(isle, saddle, off);
        var stops = new List<Vector2> { isle.landing };
        if (brow is { } over) stops.Add(over);
        stops.Add(saddle);
        if (rope != null) stops.Add(Beside(isle, new Vector2(rope.near.x, rope.near.z), new Vector2(rope.far.x, rope.far.z), off));
        else
        {
            var needle = isle.Tallest.blades[0].heart;
            stops.Add(Beside(isle, needle, saddle, off));
            stops.Add(Beside(isle, needle, needle * 2f - saddle, off));
        }
        var search = new SpireSearch(isle, off);
        var flat = new List<Vector2> { isle.landing };
        for (int k = 1; k < stops.Count; k++)
        {
            var leg = search.Between(stops[k - 1], stops[k]);
            if (leg == null) return null;
            flat.AddRange(leg.GetRange(1, leg.Count - 1));
        }
        return new SpireWay(isle, Even(Smooth(Smooth(flat))), saddle, brow);
    }

    static List<Vector2> Smooth(List<Vector2> line)
    {
        var soft = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            soft.Add(Vector2.Lerp(line[k - 1], line[k], 0.25f));
            soft.Add(Vector2.Lerp(line[k - 1], line[k], 0.75f));
        }
        soft.Add(line[^1]);
        return soft;
    }

    static List<Vector2> Even(List<Vector2> line)
    {
        var even = new List<Vector2> { line[0] };
        float left = Apart;
        for (int k = 1; k < line.Count; k++)
        {
            var from = line[k - 1];
            float run = (line[k] - from).magnitude, done = 0f;
            while (run - done >= left)
            {
                done += left;
                even.Add(Vector2.Lerp(from, line[k], done / run));
                left = Apart;
            }
            left -= run - done;
        }
        return even;
    }
}
