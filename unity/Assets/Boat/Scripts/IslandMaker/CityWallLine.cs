using System.Collections.Generic;
using UnityEngine;

// The line a city's wall stands on (C52): round the built ground as its cells show it, smoothed, moved out to a ridge's crest or a cliff within reach (Follow), pushed off what it would crowd, and cut into runs where it would stand by the water.
public static class CityWallLine
{
    public const int SmoothPasses = 10, FollowHalf = 5;
    public const float FollowMost = 20f, RidgeRise = 1f, AreaShare = 0.15f;
    public const float RunLeast = 60f, PushStep = 0.5f, PushMost = 4f, LandwardStep = 5f, LandwardReach = 60f;
    public const float FitMost = 6f;
    static readonly float[] LandwardTurns = { 0f, 30f, -30f };

    internal static CityWallGrid Line(CityWallSite site, HashSet<object> beyond, System.Func<Vector2, bool> outer = null, List<WallPoint> taken = null)
    {
        var (plan, wall) = (site.plan, site.wall);
        var town = new CityWallTown(plan, wall.style, beyond, outer);
        if (taken != null) town.built.AddRange(taken);
        var grid = town.Grid(out wall.stubs);
        site.built = new CityWallPoints(town.built);
        var against = new CityWallPoints(town.away);
        var outside = beyond == null ? new List<CityPlot>() : plan.plots.FindAll(beyond.Contains);
        if (beyond != null) outside.AddRange(plan.open.FindAll(beyond.Contains));
        var loops = grid.Outlines();
        float largest = 0f;
        foreach (var l in loops) largest = Mathf.Max(largest, Area(l));
        foreach (var loop in loops)
            if (Area(loop) >= largest * AreaShare) Round(site, loop, against, outside);
        foreach (var x in town.away) site.built.Add(x);
        return grid;
    }

    static void Round(CityWallSite site, List<Vector2> loop, CityWallPoints against, List<CityPlot> outside)
    {
        var wall = site.wall;
        var line = Resample(Smooth(loop), CityWalls.Step);
        var normals = Normals(line);
        var off = Follow(site.shape, line, normals, out var follows);
        var samples = new List<(Vector2 p, bool ok, WallFollows follow)>();
        var bound = new List<Vector2>();
        for (int i = 0; i < line.Count; i++)
        {
            var p = Fitted(site, Pushed(site, line[i], normals[i], off[i], against), bound, against, outside);
            bool near = site.built.TooNear(p);
            if (near) wall.cut++;
            if (follows[i] == WallFollows.Ridge) wall.ridges++;
            else if (follows[i] == WallFollows.Cliff) wall.cliffs++;
            samples.Add((p, !near && Dry(site.shape, p, site.sea) && Landward(site.shape, p, normals[i], site.sea) && !site.NearTheWaterfront(p), follows[i]));
            bound.Add(p);
        }
        wall.bounds.Add(bound);
        Runs(site.shape, wall, samples, wall.bounds.Count - 1);
    }

    static Vector2 Pushed(CityWallSite site, Vector2 on, Vector2 normal, float off, CityWallPoints against)
    {
        while (off > 0f && against.TooNear(on + normal * off)) off = Mathf.Max(0f, off - PushStep);
        var p = on + normal * off;
        for (float pushed = 0f; site.built.TooNear(p) && pushed < PushMost; pushed += PushStep) p += normal * PushStep;
        return p;
    }

    static Vector2 Fitted(CityWallSite site, Vector2 p, List<Vector2> bound, CityWallPoints against, List<CityPlot> outside)
    {
        if (Fits(site, p, against, outside)) return p;
        for (float r = PushStep; r <= FitMost; r += PushStep)
            for (int k = 0; k < 32; k++)
            {
                var q = p + IslandShape.Compass(k * 11.25f) * r;
                if (Fits(site, q, against, outside) && (bound.Count == 0 || (q - bound[bound.Count - 1]).magnitude <= CityWalls.Step * 1.5f)) return q;
            }
        return p;
    }

    static bool Fits(CityWallSite site, Vector2 p, CityWallPoints against, List<CityPlot> outside)
    {
        if (site.built.TooNear(p) || against.TooNear(p)) return false;
        float room = CityWallOutside.OutsideRoom(site.wall.style);
        foreach (var q in outside)
            if ((q.at - p).sqrMagnitude < 2500f && CityWallOutside.FromPlot(q, p) < room) return false;
        return true;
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
}
