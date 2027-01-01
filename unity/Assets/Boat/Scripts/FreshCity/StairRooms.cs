using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The room a stair has of its own in a cliff city (#1794, brief 630): it leaves its gallery square and level, climbs beside it in a strip that no other way touches, straight, along the gallery's own bend, or back over itself with a landing at the turn, and comes level and square to the edge of the next. Every such stair between two ways is thought of, the cheapest first, and the first that keeps clear of all that is there is cut; it is cut before any house is placed, so the houses leave it its room.
public static class StairRooms
{
    public const int Tried = 6000;
    public const float Grade = 0.66f, Steepest = 0.72f, Gap = 0.35f, SameHeight = 0.3f, Most = 60f, MostOfAll = 110f, RisesCost = 0.5f, DugCost = 1.5f, DugMost = 13f, BuiltMost = 8f, TurnsCost = 5f, Every = 1f, Landing = 1.2f, OntoAStair = 2.4f, Laps = 0.3f, Stretch = 3f, Outside = 0.6f, Dogleg = 30f, Tread = 0.4f, AHouseCost = 1.5f, HouseSide = 1f;

    sealed class Way
    {
        public float cost;
        public FreshWay from, to;
        public List<Vector3> line;
    }

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector3 At(Vector2 p, float y) => new(p.x, y, p.y);

    static Vector2 Right(Vector2 way) => new(way.y, -way.x);

    public static FreshWay Between(SideStreets streets, List<FreshWay> from, List<FreshWay> to, System.Func<Vector2, bool> may = null, System.Func<FreshWay, int, bool> leaves = null, float dearest = float.MaxValue, float most = Most)
    {
        float half = streets.level.Recipe.streets.laneHalf;
        var found = new List<Way>();
        foreach (var w in from)
            foreach (var o in to)
                if (o != w) Thought(found, streets.level, w, o, half, leaves, most);
        found.Sort((a, b) => a.cost != b.cost ? a.cost.CompareTo(b.cost) : a.line[0].x != b.line[0].x ? a.line[0].x.CompareTo(b.line[0].x) : a.line[^1].x.CompareTo(b.line[^1].x));
        int tried = 0;
        foreach (var way in found)
        {
            if (way.cost > dearest) return null;
            if (may != null && !may((Flat(way.line[0]) + Flat(way.line[^1])) * 0.5f)) continue;
            if (tried++ > Tried) return null;
            if (Free(streets, way, half)) return streets.Stair(Stretched(StairBends.Rested(way.line, line => Free(streets, new Way { from = way.from, to = way.to, line = line }, half))), "a stair in the rock beside the gallery");
        }
        return null;
    }

    static List<Vector3> Stretched(List<Vector3> line)
    {
        var laid = new List<Vector3> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((Flat(line[k]) - Flat(line[k - 1])).magnitude / Stretch));
            for (int j = 1; j <= n; j++) laid.Add(Vector3.Lerp(line[k - 1], line[k], j / (float)n));
        }
        return laid;
    }

    static void Thought(List<Way> found, Levelled level, FreshWay from, FreshWay to, float half, System.Func<FreshWay, int, bool> leaves, float most)
    {
        for (int i = 0; i < from.line.Count; i++)
        {
            if (leaves != null && !leaves(from, i) || AtABend(from, i)) continue;
            foreach (var off in Leaves(from, i, half)) Left(found, level, from, to, i, off, half, most);
        }
    }

    static void Left(List<Way> found, Levelled level, FreshWay from, FreshWay to, int i, Vector2 off, float half, float most)
    {
        for (int j = 0; j < to.line.Count; j++)
            if (!AtABend(to, j) && (from.Flat(i) - to.Flat(j)).magnitude <= most) Reached(found, level, from, to, from.line[i], off, j, half);
        Turned(found, level, from, to, i, off, half);
    }

    static void Reached(List<Way> found, Levelled level, FreshWay from, FreshWay to, Vector3 a, Vector2 off, int j, float half)
    {
        Vector3 b = to.line[j];
        if (from.Within(Flat(b), from.half)) return;
        foreach (var on in Leaves(to, j, half))
        {
            float run = (on - off).magnitude;
            if (Mathf.Abs(a.y - b.y) > (run - half * 2f) * Grade || run < half) continue;
            Landed(found, level, from, to, 0f, new List<Vector3> { a, At(off, a.y), At(on, b.y), b }, half);
            Bent(found, level, from, to, a, off, b, on, half);
        }
    }

    static bool AtABend(FreshWay w, int k) => StairLandings.Bends(w, k) || k > 0 && StairLandings.Bends(w, k - 1) || k < w.line.Count - 1 && StairLandings.Bends(w, k + 1);

    static IEnumerable<Vector2> Leaves(FreshWay w, int k, float half)
    {
        var p = w.Flat(k);
        float off = w.half + half + Gap;
        for (int side = 0; side < 2; side++) yield return p + Levelled.Side(w, k, side) * off;
        if (k == 0) yield return p + (p - w.Flat(1)).normalized * (half + Gap);
        if (k == w.line.Count - 1) yield return p + (p - w.Flat(k - 1)).normalized * (half + Gap);
    }

    static (float along, float off) On(FreshWay w, Vector2 p)
    {
        w.Nearest(p, out _, out int k, out float share);
        float gone = 0f;
        for (int j = 1; j < k; j++) gone += (w.Flat(j) - w.Flat(j - 1)).magnitude;
        Vector2 a = w.Flat(k - 1), way = w.Flat(k) - a;
        return (gone + way.magnitude * share, Vector2.Dot(p - a - way * share, Right(way.normalized)));
    }

    static Vector2? Beside(FreshWay w, float along, float off)
    {
        if (along < 0f) return null;
        for (int k = 1; k < w.line.Count; k++)
        {
            Vector2 a = w.Flat(k - 1), way = w.Flat(k) - a;
            float far = way.magnitude;
            if (along > far)
            {
                along -= far;
                continue;
            }
            float t = along / Mathf.Max(0.01f, far);
            return a + way * t + Vector2.Lerp(Levelled.Side(w, k - 1, 1), Levelled.Side(w, k, 1), t).normalized * off;
        }
        return null;
    }

    static void Bent(List<Way> found, Levelled level, FreshWay from, FreshWay to, Vector3 a, Vector2 off, Vector3 b, Vector2 on, float half)
    {
        foreach (var w in new[] { from, to })
        {
            var (s0, d0) = On(w, off);
            var (s1, d1) = On(w, on);
            int n = Mathf.RoundToInt(Mathf.Abs(s1 - s0) / 3f);
            if (n < 2 || d0 * d1 <= 0f) continue;
            var line = new List<Vector3> { At(Flat(a), a.y), At(off, a.y) };
            for (int k = 1; k < n; k++)
                if (Beside(w, Mathf.Lerp(s0, s1, k / (float)n), Mathf.Lerp(d0, d1, k / (float)n)) is { } p) line.Add(At(p, 0f));
            line.Add(At(on, b.y));
            line.Add(At(Flat(b), b.y));
            Landed(found, level, from, to, 0.5f, line, half);
        }
    }

    static void Landed(List<Way> found, Levelled level, FreshWay from, FreshWay to, float turns, List<Vector3> line, float half)
    {
        int last = line.Count - 2;
        float low = line[1].y, high = line[last].y, run = 0f, gone = 0f;
        for (int k = 2; k <= last; k++) run += (Flat(line[k]) - Flat(line[k - 1])).magnitude;
        float flat = Mathf.Min(half + Tread, run * 0.4f), climbs = run - flat * 2f;
        if (Mathf.Abs(high - low) > climbs * Grade) return;
        var laid = new List<Vector3> { line[0], line[1] };
        for (int k = 2; k <= last; k++)
        {
            float far = (Flat(line[k]) - Flat(line[k - 1])).magnitude;
            foreach (float turn in new[] { flat, run - flat })
                if (turn > gone && turn < gone + far) laid.Add(At(Vector2.Lerp(Flat(line[k - 1]), Flat(line[k]), (turn - gone) / far), turn == flat ? low : high));
            gone += far;
            if (k < last) laid.Add(At(Flat(line[k]), Mathf.Lerp(low, high, (gone - flat) / climbs)));
        }
        laid.Add(line[last]);
        laid.Add(line[last + 1]);
        Add(found, level, from, to, turns, laid);
    }

    static void Turned(List<Way> found, Levelled level, FreshWay from, FreshWay to, int i, Vector2 off, float half)
    {
        var (s, d) = On(from, off);
        if (Mathf.Abs(d) < half || to.Nearest(off, out float rises) > Dogleg) return;
        float a = from.line[i].y, apart = (half * 2f + Gap) * Mathf.Sign(d);
        foreach (float hand in new[] { -1f, 1f })
            foreach (float back in new[] { 0f, 3f, -3f })
            {
                float rise = Mathf.Abs(rises - a), flights = rise / Grade, first = (flights - back) * 0.5f, second = flights - first, flat = half + Tread;
                if (first < 2f || second < 2f) continue;
                var line = new List<Vector3> { from.line[i], At(off, a) };
                if (!Flight(line, from, s, s + hand * flat, d, a, a) || !Flight(line, from, s + hand * flat, s + hand * (flat + first), d, a, Mathf.Lerp(a, rises, first / flights))) continue;
                float mid = line[^1].y, over = s + hand * (flat + first), turn = over + hand * half;
                if (Beside(from, turn, d) is not { } corner || Beside(from, turn, d + apart) is not { } round || Beside(from, over, d + apart) is not { } next) continue;
                line.Add(At(corner, mid));
                line.Add(At(round, mid));
                line.Add(At(next, mid));
                if (!Flight(line, from, over, over - hand * second, d + apart, mid, rises) || !Flight(line, from, over - hand * second, over - hand * (second + flat), d + apart, rises, rises)) continue;
                var top = Flat(line[^1]);
                float gap = to.Nearest(top, out float y, out int k, out float share);
                if (gap > Dogleg * 0.5f || gap < half || Mathf.Abs(y - rises) > SameHeight * 2f || k < 1) continue;
                line.Add(Vector3.Lerp(to.line[k - 1], to.line[k], share));
                Add(found, level, from, to, 1f, line);
            }
    }

    static bool Flight(List<Vector3> line, FreshWay by, float from, float to, float off, float low, float high)
    {
        int n = Mathf.Max(1, Mathf.RoundToInt(Mathf.Abs(to - from) / 3f));
        for (int k = 1; k <= n; k++)
        {
            if (Beside(by, Mathf.Lerp(from, to, k / (float)n), off) is not { } p) return false;
            line.Add(At(p, Mathf.Lerp(low, high, k / (float)n)));
        }
        return true;
    }

    static void Add(List<Way> found, Levelled level, FreshWay from, FreshWay to, float turns, List<Vector3> line)
    {
        line[0] = Lapped(from, line[0], line[1]);
        line[line.Count - 1] = Lapped(to, line[^1], line[^2]);
        float whole = 0f, dug = 0f, taken = 0f;
        for (int k = 1; k < line.Count; k++)
        {
            float run = (Flat(line[k]) - Flat(line[k - 1])).magnitude;
            if (Mathf.Abs(line[k].y - line[k - 1].y) > run * Steepest) return;
            var p = Vector3.Lerp(line[k - 1], line[k], 0.5f);
            dug += run * Mathf.Abs(level.before[Flat(p)] - p.y);
            whole += run;
            if (InARow(from, Flat(p), level) || InARow(to, Flat(p), level)) taken += run;
        }
        foreach (var (w, end) in new[] { (from, line[0]), (to, line[^1]) })
            if (w.Nearest(Flat(end), out _, out int k, out _) >= 0f && StairLandings.ClimbsBy(w, k)) turns += OntoAStair;
        found.Add(new Way { cost = whole + taken * AHouseCost + turns * TurnsCost + Mathf.Abs(line[0].y - line[^1].y) * RisesCost + dug * DugCost / Mathf.Max(1f, whole), from = from, to = to, line = line });
    }

    static Vector3 Lapped(FreshWay w, Vector3 end, Vector3 next) => (Flat(next) - Flat(end)).magnitude is var far && far < w.half + Gap * 2f ? end + (end - next) / Mathf.Max(far, 0.01f) * Laps : end;

    static bool InARow(FreshWay w, Vector2 p, Levelled level) => w.terrace && w.Within(p, w.half + level.HouseDeep) && w.Nearest(p, out float y) > w.half && level.before[p] > y + HouseSide;

    static bool Free(SideStreets streets, Way way, float half)
    {
        var level = streets.level;
        for (int k = 1; k < way.line.Count - 1; k++)
            if (way.from.Within(Flat(way.line[k]), way.from.half * Outside) || way.to.Within(Flat(way.line[k]), way.to.half * Outside)) return false;
        var stood = new List<(Vector3 at, float gone)>();
        float gone = 0f;
        for (int k = 1; k < way.line.Count; k++)
        {
            Vector3 a = way.line[k - 1], b = way.line[k];
            float far = (Flat(b) - Flat(a)).magnitude;
            int n = Mathf.Max(1, Mathf.CeilToInt(far / Every));
            for (int j = 0; j <= n; j++) stood.Add((Vector3.Lerp(a, b, j / (float)n), gone + far * j / n));
            gone += far;
        }
        foreach (var (p, on) in stood)
        {
            var at = Flat(p);
            if (!streets.MayCut(at, p.y) || level.before[at] - p.y is var dug && (dug > DugMost || dug < -BuiltMost)) return false;
            foreach (var w in level.ways)
            {
                if (!w.Within(at, w.half + half + Gap - 0.05f)) continue;
                w.Nearest(at, out float y);
                if (Mathf.Abs(y - p.y) > SameHeight) return false;
                if (on > way.from.half + half + Gap + Landing && gone - on > way.to.half + half + Gap + Landing && w.Within(at, w.half)) return false;
            }
        }
        for (int i = 0; i < stood.Count; i += 2)
            for (int j = i + 2; j < stood.Count; j += 2)
                if (Mathf.Abs(stood[i].at.y - stood[j].at.y) > SameHeight && stood[j].gone - stood[i].gone > half * 4f && (Flat(stood[i].at) - Flat(stood[j].at)).magnitude < half * 2f + Gap - 0.1f) return false;
        return true;
    }
}
