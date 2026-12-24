using System.Collections.Generic;
using UnityEngine;

// The line a city's wall stands on (C52): round the built ground as its cells show it, smoothed, moved out to a ridge's crest or a cliff within reach (Follow), pushed off what it would crowd, and cut into runs where it would stand by the water; with the short streets that would end outside (Stubs) taken in.
public static class CityWallLine
{
    public const int SmoothPasses = 10, FollowHalf = 5;
    public const float AmongHouses = 14f, LeaveReach = 30f, FollowMost = 20f, RidgeRise = 1f, AreaShare = 0.15f;
    public const float RunLeast = 60f, PushStep = 0.5f, PushMost = 4f, LandwardStep = 5f, LandwardReach = 60f;
    public const float FitMost = 6f;
    static readonly float[] LandwardTurns = { 0f, 30f, -30f };

    internal static CityWallPoints Line(IslandShape shape, CityPlan plan, CityWall wall, HashSet<object> beyond, float sea, out CityWallGrid grid, System.Func<Vector2, bool> outer = null, List<WallPoint> taken = null)
    {
        var style = wall.style;
        var built = BuiltGround(plan, style, beyond, outer, out var loose, out var outlying, out var away);
        if (taken != null) built.AddRange(taken);
        grid = new CityWallGrid(built, loose, CityWallGrid.Close + 40f);
        float room = style.Inner + style.clear;
        grid.Fill(built, away, room, CityWallOutside.OutsideRoom(style) + CityWalls.Step);
        built.AddRange(Stubs(grid, plan, loose, outlying, out wall.stubs));
        grid.Fill(built, away, room, CityWallOutside.OutsideRoom(style) + CityWalls.Step);
        var hash = new CityWallPoints(built);
        var against = new CityWallPoints(away);
        var outsidePlots = new List<CityPlot>();
        if (beyond != null)
        {
            foreach (var q in plan.plots)
                if (beyond.Contains(q)) outsidePlots.Add(q);
            foreach (var q in plan.open)
                if (beyond.Contains(q)) outsidePlots.Add(q);
        }
        float outsideRoom = CityWallOutside.OutsideRoom(style);
        bool Fits(Vector2 p)
        {
            if (hash.TooNear(p) || against.TooNear(p)) return false;
            foreach (var q in outsidePlots)
                if ((q.at - p).sqrMagnitude < 2500f && CityWallOutside.FromPlot(q, p) < outsideRoom) return false;
            return true;
        }
        var loops = grid.Outlines();
        float largest = 0f;
        foreach (var l in loops) largest = Mathf.Max(largest, Area(l));
        foreach (var loop in loops)
        {
            if (Area(loop) < largest * AreaShare) continue;
            var line = Resample(Smooth(loop), CityWalls.Step);
            var normals = Normals(line);
            var off = Follow(shape, line, normals, out var follows);
            var samples = new List<(Vector2 p, bool ok, WallFollows follow)>();
            for (int i = 0; i < line.Count; i++)
            {
                var n = normals[i];
                float o = off[i];
                while (o > 0f && against.TooNear(line[i] + n * o)) o = Mathf.Max(0f, o - PushStep);
                var p = line[i] + n * o;
                float pushed = 0f;
                while (hash.TooNear(p) && pushed < PushMost)
                {
                    pushed += PushStep;
                    p += n * PushStep;
                }
                if (!Fits(p))
                    for (float r = PushStep; r <= FitMost; r += PushStep)
                    {
                        bool found = false;
                        for (int k = 0; k < 32 && !found; k++)
                        {
                            var q = p + IslandShape.Compass(k * 11.25f) * r;
                            if (Fits(q) && (samples.Count == 0 || (q - samples[samples.Count - 1].p).magnitude <= CityWalls.Step * 1.5f))
                            {
                                p = q;
                                found = true;
                            }
                        }
                        if (found) break;
                    }
                bool near = hash.TooNear(p);
                if (near) wall.cut++;
                if (follows[i] == WallFollows.Ridge) wall.ridges++;
                else if (follows[i] == WallFollows.Cliff) wall.cliffs++;
                samples.Add((p, !near && Dry(shape, p, sea) && Landward(shape, p, n, sea) && !CityWallWater.NearTheWaterfront(plan, p), follows[i]));
            }
            var bound = new List<Vector2>();
            foreach (var x in samples) bound.Add(x.p);
            wall.bounds.Add(bound);
            Runs(shape, wall, samples, wall.bounds.Count - 1);
        }
        foreach (var x in away) hash.Add(x);
        return hash;
    }

    static void Runs(IslandShape shape, CityWall wall, List<(Vector2 p, bool ok, WallFollows follow)> samples, int loop)
    {
        int start = samples.FindIndex(s => !s.ok);
        if (start < 0)
        {
            var whole = new CityWallRun { closed = true, loop = loop };
            foreach (var s in samples) Add(shape, whole, s.p, s.follow);
            wall.runs.Add(whole);
            return;
        }
        CityWallRun run = null;
        for (int i = 1; i <= samples.Count; i++)
        {
            var s = samples[(start + i) % samples.Count];
            if (!s.ok)
            {
                if (run != null && run.Length >= RunLeast) wall.runs.Add(run);
                run = null;
                continue;
            }
            run ??= new CityWallRun { loop = loop };
            Add(shape, run, s.p, s.follow);
        }
        if (run != null && run.Length >= RunLeast) wall.runs.Add(run);
    }

    static void Add(IslandShape shape, CityWallRun run, Vector2 p, WallFollows follow)
    {
        run.line.Add(p);
        run.foot.Add(shape.Height(p));
        run.follows.Add(follow);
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

    static List<Vector2> Smooth(List<Vector2> loop)
    {
        var a = new List<Vector2>(loop);
        var b = new List<Vector2>(loop);
        int n = a.Count;
        for (int pass = 0; pass < SmoothPasses; pass++)
        {
            for (int i = 0; i < n; i++) b[i] = a[(i + n - 1) % n] * 0.25f + a[i] * 0.5f + a[(i + 1) % n] * 0.25f;
            (a, b) = (b, a);
        }
        return a;
    }

    static List<Vector2> Resample(List<Vector2> loop, float step)
    {
        var o = new List<Vector2>();
        float carry = 0f;
        for (int i = 0; i < loop.Count; i++)
        {
            var p = loop[i];
            var q = loop[(i + 1) % loop.Count];
            float len = (q - p).magnitude;
            float t = carry;
            while (t < len)
            {
                o.Add(Vector2.Lerp(p, q, t / len));
                t += step;
            }
            carry = t - len;
        }
        return o;
    }

    static List<Vector2> Normals(List<Vector2> line)
    {
        var o = new List<Vector2>();
        int n = line.Count;
        for (int i = 0; i < n; i++)
        {
            var d = line[(i + 2) % n] - line[(i + n - 2) % n];
            d = d.sqrMagnitude > 1e-6f ? d.normalized : Vector2.right;
            o.Add(new Vector2(d.y, -d.x));
        }
        return o;
    }

    static float[] Follow(IslandShape shape, List<Vector2> line, List<Vector2> normals, out WallFollows[] follows)
    {
        int n = line.Count;
        var off = new float[n];
        follows = new WallFollows[n];
        for (int i = 0; i < n; i++)
        {
            follows[i] = WallFollows.Ground;
            var p0 = line[i];
            var dir = normals[i];
            float from = shape.Natural(p0), top = from, at = 0f;
            bool fell = false;
            for (float t = CityWalls.Step; t <= FollowMost; t += CityWalls.Step)
            {
                var p = p0 + dir * t;
                if (shape.OnACliff(p))
                {
                    off[i] = t - CityWalls.Step;
                    follows[i] = WallFollows.Cliff;
                    break;
                }
                float h = shape.Natural(p);
                if (h > top)
                {
                    top = h;
                    at = t;
                    fell = false;
                }
                else if (h < top - 0.3f) fell = true;
            }
            if (follows[i] == WallFollows.Ground && fell && top - from >= RidgeRise)
            {
                off[i] = at;
                follows[i] = WallFollows.Ridge;
            }
        }
        var median = new float[n];
        var window = new List<float>();
        for (int i = 0; i < n; i++)
        {
            window.Clear();
            for (int k = -FollowHalf; k <= FollowHalf; k++) window.Add(off[(i + k + n) % n]);
            window.Sort();
            median[i] = window[FollowHalf];
        }
        var smooth = new float[n];
        for (int i = 0; i < n; i++)
        {
            float t = 0f;
            for (int k = -FollowHalf; k <= FollowHalf; k++) t += median[(i + k + n) % n];
            smooth[i] = t / (FollowHalf * 2 + 1);
            if (smooth[i] < CityWalls.Step * 0.5f) follows[i] = WallFollows.Ground;
        }
        return smooth;
    }

    static List<WallPoint> BuiltGround(CityPlan plan, WallStyle style, HashSet<object> beyond, System.Func<Vector2, bool> outer, out List<(CityStreet street, Vector2 at, bool end)> loose, out System.Func<Vector2, bool> outlying, out List<WallPoint> away)
    {
        float pad = style.Inner + style.clear;
        var built = new List<WallPoint>();
        away = new List<WallPoint>();
        var houses = new Dictionary<long, List<Vector2>>();
        var far = new Dictionary<long, List<Vector2>>();
        void Mark(Dictionary<long, List<Vector2>> into, Vector2 p)
        {
            long key = CityWallPoints.Key(p, CityWallPoints.Cell);
            if (!into.TryGetValue(key, out var l)) into[key] = l = new List<Vector2>();
            l.Add(p);
        }
        foreach (var (thing, points) in CityWallOutside.Things(plan))
            foreach (var p in points)
            {
                if (beyond != null && beyond.Contains(thing))
                {
                    Mark(far, p);
                    away.Add(new WallPoint(p, CityWallOutside.OutsideRoom(style)));
                    continue;
                }
                built.Add(new WallPoint(p, pad));
                Mark(houses, p);
            }
        outlying = p => Among(far, p);
        bool AmongThem(Vector2 p) => Among(houses, p);
        loose = new List<(CityStreet, Vector2, bool)>();
        foreach (var s in plan.streets)
        {
            var along = new List<Vector2>(CityWalls.Along(s.way, CityWalls.Step));
            for (int k = 0; k < along.Count; k++)
            {
                var p = along[k];
                if (!outlying(p) && (AmongThem(p) || !s.island && (outer == null || !outer(p)) && (s.rank != RoadRank.Major || (p - plan.market).magnitude <= plan.radius))) built.Add(new WallPoint(p, s.way.halfWidth + style.Inner + CityWalls.StreetPad));
                else loose.Add((s, p, k == 0 || k == along.Count - 1));
            }
        }
        return built;
    }

    static bool Among(Dictionary<long, List<Vector2>> houses, Vector2 p)
    {
        int cx = Mathf.FloorToInt(p.x / CityWallPoints.Cell), cy = Mathf.FloorToInt(p.y / CityWallPoints.Cell), reach = Mathf.CeilToInt(AmongHouses / CityWallPoints.Cell);
        for (int dy = -reach; dy <= reach; dy++)
            for (int dx = -reach; dx <= reach; dx++)
                if (houses.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                    foreach (var q in l)
                        if ((q - p).sqrMagnitude < AmongHouses * AmongHouses) return true;
        return false;
    }

    public static bool Dry(IslandShape shape, Vector2 p, float sea)
    {
        if (CityWallWater.Wet(shape, p, sea) || shape.GroundAt(p) == IslandGround.River) return false;
        for (int k = 0; k < 16; k++)
            if (CityWallWater.Wet(shape, p + IslandShape.Compass(k * 22.5f) * CityWallWater.ShoreClear, sea)) return false;
        for (int k = 0; k < 8; k++)
            if (CityWallWater.Wet(shape, p + IslandShape.Compass(k * 45f + 22.5f) * CityWallWater.ShoreClear * 0.5f, sea)) return false;
        return true;
    }

    public static bool Landward(IslandShape shape, Vector2 p, Vector2 outward, float sea)
    {
        foreach (float turn in LandwardTurns)
        {
            var d = (Vector2)(Quaternion.Euler(0f, 0f, turn) * (Vector3)outward);
            for (float t = LandwardStep; t <= LandwardReach; t += LandwardStep)
                if (CityWallWater.Wet(shape, p + d * t, sea)) return false;
        }
        return true;
    }

    static List<WallPoint> Stubs(CityWallGrid grid, CityPlan plan, List<(CityStreet street, Vector2 at, bool end)> loose, System.Func<Vector2, bool> outlying, out int enclosed)
    {
        var outside = new List<(CityStreet street, Vector2 at, bool end)>();
        var kept = new List<WallPoint>();
        foreach (var l in loose)
            if (grid.Inside(l.at)) kept.Add(new WallPoint(l.at, l.street.way.halfWidth + CityWalls.StreetPad));
            else outside.Add(l);
        var parent = new int[outside.Count];
        for (int i = 0; i < parent.Length; i++) parent[i] = i;
        int Find(int i)
        {
            while (parent[i] != i) i = parent[i] = parent[parent[i]];
            return i;
        }
        var cells = new Dictionary<long, List<int>>();
        for (int i = 0; i < outside.Count; i++)
        {
            long key = CityWallPoints.Key(outside[i].at, CityWalls.Step * 2f);
            if (!cells.TryGetValue(key, out var l)) cells[key] = l = new List<int>();
            l.Add(i);
        }
        for (int i = 0; i < outside.Count; i++)
        {
            var p = outside[i].at;
            int cx = Mathf.FloorToInt(p.x / (CityWalls.Step * 2f)), cy = Mathf.FloorToInt(p.y / (CityWalls.Step * 2f));
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                    if (cells.TryGetValue(((long)(cx + dx) << 32) ^ (uint)(cy + dy), out var l))
                        foreach (int j in l)
                            if ((outside[j].at - p).sqrMagnitude <= CityWalls.Step * CityWalls.Step * 1.6f) parent[Find(i)] = Find(j);
        }
        var leaves = new Dictionary<int, bool>();
        for (int i = 0; i < outside.Count; i++)
        {
            var p = outside[i].at;
            bool far = outside[i].end && grid.FromBuilt(p) > LeaveReach || outlying(p);
            int root = Find(i);
            leaves[root] = (leaves.TryGetValue(root, out bool l) && l) || far;
        }
        enclosed = 0;
        foreach (var kv in leaves)
            if (!kv.Value) enclosed++;
        for (int i = 0; i < outside.Count; i++)
            if (!leaves[Find(i)]) kept.Add(new WallPoint(outside[i].at, outside[i].street.way.halfWidth + CityWalls.StreetPad));
        return kept;
    }
}
