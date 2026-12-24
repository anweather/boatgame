using System.Collections.Generic;
using UnityEngine;

// The towers on a city's wall (C55, C93): the coastal tower at each flank's end, a turret where another run meets the sea, a tower on a cliff's top, and the watchtowers along the straight between them.
public static class CityWallTowers
{
    public const float TurretShare = 1.5f;
    public const float WatchEvery = 150f, WatchClear = 40f, WatchSearch = 30f, WatchFallMost = 2f, WatchStreetClear = 1f, WatchSample = 1f, WatchStraight = 6f, WatchBend = 10f;
    public const float CliffBack = 2f, CliffBackMost = 12f, DrumFallMost = 1f;

    internal static float LowestRound(IslandShape shape, Vector2 p, float half)
    {
        float foot = shape.Height(p);
        for (int q = 0; q < 16; q++) foot = Mathf.Min(foot, shape.Height(p + IslandShape.Compass(q * 22.5f) * half));
        return foot;
    }

    public static int CliffTopsOnTheGroundAsLaid(IslandShape shape, CityPlan plan)
    {
        var wall = plan.wall;
        if (wall == null) return 0;
        float sea = CityShore.Line(shape, plan);
        int moved = 0;
        foreach (var t in wall.towers)
        {
            if (!t.cliffTop) continue;
            float half = t.wide * 0.5f;
            if (SafeFoot(shape, plan, t.at, half, null, sea) && shape.Height(t.at) - LowestRound(shape, t.at, half) < DrumFallMost) continue;
            var end = t.atStart ? t.run.line[0] : t.run.line[t.run.line.Count - 1];
            var none = new CityWallPoints(new List<WallPoint>());
            float best = float.MaxValue, back = -1f, edge = 0f;
            var way = t.facing;
            for (float turn = 0f; turn <= CityWallShore.ShoreTurnMost; turn += CityWallShore.ShoreTurn)
                foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
                {
                    var w = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)t.facing);
                    float e = SeaCliffEdge(shape, plan, wall, t.run, end, w, none, sea);
                    if (e < 0f) continue;
                    float b = CliffSetBack(shape, plan, wall.style, end, w, e, null, sea);
                    if (b < 0f) continue;
                    float cost = (e - b) * (1f + CityWallShore.ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad)));
                    if (cost >= best) continue;
                    best = cost;
                    back = b;
                    edge = e;
                    way = w;
                }
            if (back < 0f) continue;
            var at = end + way * (edge - back);
            t.facing = way;
            float foot = shape.Height(at);
            for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * half));
            t.at = at;
            t.foot = foot;
            t.ground = shape.Height(at);
            t.fromWater = CityWallWater.FromWater(shape, at, sea);
            t.stands = shape.GroundAt(at);
            t.overSea = t.ground - sea;
            t.fromEdge = back - half;
            t.fromEnd = (at - end).magnitude;
            moved++;
        }
        return moved;
    }

    internal static void Watchtowers(IslandShape shape, CityPlan plan, CityWall wall)
    {
        var style = wall.style;
        if (style.watchtower == null) return;
        float half = style.watchWide * 0.5f;
        foreach (var run in wall.runs)
        {
            var at = new List<Vector2>();
            var along = new List<float>();
            var dir = new List<Vector2>();
            var landward = new List<bool>();
            int seg = 0;
            float t0 = 0f;
            foreach (var (a, b) in run.Segments())
            {
                float len = (b - a).magnitude;
                bool land = !run.ToTheShore(seg++);
                if (len < 1e-4f) continue;
                int n = Mathf.Max(1, Mathf.CeilToInt(len / WatchSample));
                for (int k = 0; k < n; k++)
                {
                    at.Add(Vector2.Lerp(a, b, (k + 0.5f) / n));
                    along.Add(t0 + len * (k + 0.5f) / n);
                    dir.Add((b - a) / len);
                    landward.Add(land);
                }
                t0 += len;
            }
            float length = t0;
            bool Strong(int i)
            {
                var p = at[i];
                if (!run.closed && (along[i] < WatchClear + half || along[i] > length - WatchClear - half)) return true;
                foreach (var g in wall.gates)
                    if ((p - g.at).magnitude < g.width * 0.5f + style.pierWide + WatchClear + half) return true;
                foreach (var t in wall.towers)
                    if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
                foreach (var t in wall.turrets)
                    if ((p - t.at).magnitude < t.wide * 0.5f + WatchClear + half) return true;
                return false;
            }
            bool Clear(int i)
            {
                if (!landward[i]) return false;
                if (CityClear.OnAWay(plan, at[i], half + WatchStreetClear)) return false;
                for (int j = i - 1; j >= 0 && along[i] - along[j] <= WatchStraight; j--)
                    if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
                for (int j = i + 1; j < at.Count && along[j] - along[i] <= WatchStraight; j++)
                    if (Vector2.Angle(dir[i], dir[j]) > WatchBend || !landward[j]) return false;
                if (along[i] < WatchStraight && !run.closed || along[i] > length - WatchStraight && !run.closed) return false;
                float lo = float.MaxValue, hi = float.MinValue;
                for (int k = 0; k < 8; k++)
                {
                    float h = shape.Height(at[i] + IslandShape.Compass(k * 45f) * (half * 1.41f));
                    lo = Mathf.Min(lo, h);
                    hi = Mathf.Max(hi, h);
                }
                return hi - lo <= WatchFallMost;
            }
            var strong = new bool[at.Count];
            for (int i = 0; i < at.Count; i++) strong[i] = Strong(i);
            for (int a = 0; a < at.Count;)
            {
                if (strong[a]) { a++; continue; }
                int b = a;
                while (b < at.Count && !strong[b]) b++;
                float from = along[a], to = along[b - 1], free = to - from;
                int count = Mathf.Max(0, Mathf.RoundToInt((free + (WatchClear + half) * 2f) / WatchEvery) - 1);
                for (int k = 1; k <= count; k++)
                {
                    float want = from + free * k / (count + 1);
                    int best = -1;
                    float bestOff = float.MaxValue;
                    for (int i = a; i < b; i++)
                    {
                        float off = Mathf.Abs(along[i] - want);
                        if (off <= WatchSearch && off < bestOff && Clear(i) && !wall.watchtowers.Exists(w => (w.at - at[i]).magnitude < WatchEvery * 0.5f))
                        {
                            bestOff = off;
                            best = i;
                        }
                    }
                    if (best < 0) continue;
                    var p = at[best];
                    float foot = LowestRound(shape, p, half);
                    var n = new Vector2(dir[best].y, -dir[best].x);
                    bool outIn = wall.Inside(p + n * 3f), inIn = wall.Inside(p - n * 3f);
                    if (outIn != inIn ? outIn : Vector2.Dot(n, p - plan.market) < 0f) n = -n;
                    wall.watchtowers.Add(new CityWallTower
                    {
                        at = p,
                        facing = n,
                        high = style.watchHigh,
                        wide = style.watchWide,
                        foot = foot,
                        ground = shape.Height(p),
                        stands = shape.GroundAt(p),
                        run = run,
                        fromEnd = run.closed ? -1f : Mathf.Min(along[best], length - along[best]),
                    });
                }
                a = b;
            }
        }
    }

    internal static void Flanks(IslandShape shape, CityPlan plan, CityWall wall, float sea)
    {
        if (wall.towers.Count <= 2) return;
        var inland = plan.seaward.sqrMagnitude > 1e-6f ? -plan.seaward.normalized : (plan.market - plan.quay).normalized;
        CityWallTower lo = null, hi = null;
        float least = float.MaxValue, most = float.MinValue;
        foreach (var t in wall.towers)
        {
            float a = Vector2.SignedAngle(inland, t.at - plan.market);
            if (a < least)
            {
                least = a;
                lo = t;
            }
            if (a > most)
            {
                most = a;
                hi = t;
            }
        }
        foreach (var t in wall.towers)
            if (t != lo && t != hi)
            {
                wall.seaEnds.Add(t.at);
                var shared = wall.turrets.Find(u => (u.at - t.at).magnitude < wall.style.turretWide * TurretShare);
                var at = shared != null ? (shared.at + t.at) * 0.5f : t.at;
                float foot = shape.Height(at);
                for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * wall.style.turretWide * 0.5f));
                if (shared != null)
                {
                    shared.at = at;
                    shared.facing = (shared.facing + t.facing).normalized;
                    shared.foot = foot;
                    shared.ground = shape.Height(at);
                    shared.fromWater = CityWallWater.FromWater(shape, at, sea);
                    shared.carried = Mathf.Max(shared.carried, t.carried);
                    shared.stands = shape.GroundAt(at);
                    continue;
                }
                wall.turrets.Add(new CityWallTower
                {
                    at = at,
                    facing = t.facing,
                    high = wall.style.turretHigh,
                    wide = wall.style.turretWide,
                    foot = foot,
                    ground = t.ground,
                    fromWater = t.fromWater,
                    carried = t.carried,
                    stands = t.stands,
                    run = t.run,
                    atStart = t.atStart,
                    past = t.past,
                });
            }
        wall.towers.RemoveAll(t => t != lo && t != hi);
    }

    public static bool AtATurret(CityWall wall, Vector2 end) => wall.turrets.Exists(t => (t.at - end).magnitude < t.wide * TurretShare);

    internal static void AddTower(IslandShape shape, CityWall wall, CityWallRun run, bool atStart, Vector2 at, Vector2 facing, float carried, float sea, bool past)
    {
        var style = wall.style;
        float foot = shape.Height(at);
        for (int k = 0; k < 16; k++) foot = Mathf.Min(foot, shape.Height(at + IslandShape.Compass(k * 22.5f) * style.towerWide * 0.5f));
        wall.towers.Add(new CityWallTower
        {
            at = at,
            facing = facing,
            high = style.towerHigh,
            wide = style.towerWide,
            foot = foot,
            ground = shape.Height(at),
            fromWater = CityWallWater.FromWater(shape, at, sea),
            carried = carried,
            stands = shape.GroundAt(at),
            run = run,
            atStart = atStart,
            past = past,
        });
    }

    internal static bool OnTheCliffTop(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, Vector2 end, Vector2 on, CityWallPoints hash, float sea)
    {
        float best = float.MaxValue, bestBack = 0f, bestEdge = 0f;
        Vector2 bestWay = default;
        for (float turn = 0f; turn <= CityWallShore.ShoreTurnMost; turn += CityWallShore.ShoreTurn)
            foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
            {
                var way = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)on);
                float edge = SeaCliffEdge(shape, plan, wall, run, end, way, hash, sea);
                if (edge < 0f) continue;
                float back = CliffSetBack(shape, plan, wall.style, end, way, edge, hash, sea);
                if (back < 0f) continue;
                float cost = (edge - back) * (1f + CityWallShore.ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad)));
                if (cost < best)
                {
                    best = cost;
                    bestBack = back;
                    bestEdge = edge;
                    bestWay = way;
                }
            }
        if (best == float.MaxValue) return false;
        var at = end + bestWay * (bestEdge - bestBack);
        AddTower(shape, wall, run, atStart, at, bestWay, 0f, sea, false);
        var tower = wall.towers[wall.towers.Count - 1];
        tower.cliffTop = true;
        tower.overSea = tower.ground - sea;
        tower.fromEdge = bestBack - tower.wide * 0.5f;
        tower.fromEnd = (at - end).magnitude;
        return true;
    }

    static float SeaCliffEdge(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Vector2 way, CityWallPoints hash, float sea)
    {
        float rise = -1f;
        for (float t = CityWallWater.ShoreStep; t <= CityWallWater.ShoreReach; t += CityWallWater.ShoreStep)
        {
            var p = end + way * t;
            float h = shape.Height(p, out _, out bool lake);
            if (lake) return -1f;
            if (h < sea)
            {
                if (rise < 0f || t - rise > CityWallShore.CliffAcross) return -1f;
                float top = shape.Height(end + way * Mathf.Max(0f, rise - CityWallWater.ShoreStep));
                return top - sea > CityWallShore.RockMost ? rise : -1f;
            }
            var ground = shape.GroundAt(p);
            if (ground == IslandGround.River || hash.TooNear(p) || CityWallWater.NearTheWaterfront(plan, p)) return -1f;
            if (wall != null && CityWallShore.Crosses(wall, run, end + way * (t - CityWallWater.ShoreStep), p)) return -1f;
            if (ground == IslandGround.Cliff)
            {
                if (rise < 0f) rise = t;
            }
            else rise = -1f;
        }
        return -1f;
    }

    static float CliffSetBack(IslandShape shape, CityPlan plan, WallStyle style, Vector2 end, Vector2 way, float edge, CityWallPoints hash, float sea)
    {
        float half = style.towerWide * 0.5f;
        for (float back = half + CliffBack; back <= half + CliffBackMost && back < edge; back += CityWallWater.ShoreStep)
        {
            var at = end + way * (edge - back);
            if (SafeFoot(shape, plan, at, half, hash, sea) && shape.Height(at) - LowestRound(shape, at, half) < DrumFallMost) return back;
        }
        return -1f;
    }

    internal static bool SafeFoot(IslandShape shape, CityPlan plan, Vector2 at, float half, CityWallPoints hash, float sea)
    {
        if (CityWallWater.Wet(shape, at, sea) || shape.OnACliff(at) || (hash != null && hash.TooNear(at))) return false;
        for (int k = 0; k < 16; k++)
        {
            var p = at + IslandShape.Compass(k * 22.5f) * (half + CliffBack);
            var ground = shape.GroundAt(p);
            if (CityWallWater.Wet(shape, p, sea) || ground == IslandGround.Cliff || ground == IslandGround.River || ground == IslandGround.Road) return false;
        }
        foreach (var s in plan.streets)
            foreach (var q in CityWalls.Along(s.way, CityWalls.Step))
                if ((q - at).sqrMagnitude < Sq(s.way.halfWidth + CityWalls.StreetPad + half)) return false;
        foreach (var q in plan.plots)
            if ((q.at - at).sqrMagnitude < 2500f && CityWallOutside.FromPlot(q, at) < half + CliffBack) return false;
        foreach (var q in plan.open)
            if ((q.at - at).sqrMagnitude < 2500f && CityWallOutside.FromPlot(q, at) < half + CliffBack) return false;
        return true;
    }

    static float Sq(float x) => x * x;
}
