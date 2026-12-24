using System.Collections.Generic;
using UnityEngine;

// A wall's end carried down to the sea (C55): the shortest way within ShoreTurnMost of its line that crosses no built ground, waterfront, stream, lake or other run, down a sea cliff of up to RockMost onto the rock at its foot, its last metres turned square onto the water; or joined to another run.
public static class CityWallShore
{
    public const float ShoreTurn = 5f, ShoreTurnMost = 90f, ShoreTurnCost = 1f, ShoreBack = 10f, CliffAcross = 15f, RockMost = 8f, CliffFoot = 2f, JoinReach = 40f, ApproachBack = 5f, ApproachMost = 20f, ObliqueCost = 12f, ShoreFall = 0.5f;

    internal static void ToTheShore(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, CityWallPoints hash, float sea)
    {
        int n = run.line.Count, back = Mathf.Min(n - 1, Mathf.RoundToInt(ShoreBack / CityWalls.Step));
        var end = atStart ? run.line[0] : run.line[n - 1];
        var from = atStart ? run.line[back] : run.line[n - 1 - back];
        var on = (end - from).normalized;
        var found = new List<(float cost, float reach, Vector2 way, int steps)>();
        string why = "no water within reach";
        void Search(bool terraces)
        {
            for (float turn = 0f; turn <= ShoreTurnMost; turn += ShoreTurn)
                foreach (float sign in turn == 0f ? new[] { 1f } : new[] { 1f, -1f })
                {
                    var way = (Vector2)(Quaternion.Euler(0f, 0f, turn * sign) * (Vector3)on);
                    float reach = Down(shape, plan, wall, run, end, way, hash, sea, out string stop, out int steps, terraces);
                    if (reach < 0f)
                    {
                        if (!terraces && (turn == 0f || stop.StartsWith("a sea cliff"))) why = stop;
                        continue;
                    }
                    float cost = reach * (1f + ShoreTurnCost * (1f - Mathf.Cos(turn * Mathf.Deg2Rad))) + Oblique(shape, end, way, reach, sea) * ObliqueCost;
                    found.Add((cost, reach, way, steps));
                }
        }
        List<Vector2> Laid((float cost, float reach, Vector2 way, int steps) c, out Vector2 facing)
        {
            facing = c.way;
            float approach = ApproachBack;
            while (approach < ApproachMost && approach < c.reach - CityWalls.Step && CityWallWater.FromWater(shape, end + c.way * (c.reach - approach), sea, ApproachBack + CityWallWater.ShoreStep) < ApproachBack) approach += CityWallWater.ShoreStep;
            var bend = end + c.way * (c.reach - approach);
            float toWater = CityWallWater.NearestWater(shape, bend, sea, out var head, ApproachBack * 2f);
            var straight = bend + head * Mathf.Max(0f, toWater - CityWallWater.ShoreStep);
            if (c.reach > approach + CityWalls.Step && toWater < ApproachBack * 2f && Clear(shape, plan, bend, straight, hash, sea))
            {
                facing = head;
                return new List<Vector2> { end, bend, straight };
            }
            return new List<Vector2> { end, end + c.way * c.reach };
        }
        List<Vector2> laid = null;
        Vector2 bestWay = default;
        int bestSteps = 0;
        bool Choose()
        {
            found.Sort((a, b) => a.cost.CompareTo(b.cost));
            foreach (var c in found)
            {
                var line = Laid(c, out var facing);
                if (AlongTheShore(shape, line, sea)) continue;
                laid = line;
                bestWay = facing;
                bestSteps = c.steps;
                return true;
            }
            if (found.Count > 0) why = "every way runs along the shore";
            found.Clear();
            return false;
        }
        Search(false);
        bool outlying = false;
        if (!Choose() && !(outlying = CityWallPast.NearOutlying(wall, end)) && !JoinsRun(shape, plan, wall, run, end, hash, sea))
        {
            Search(true);
            Choose();
        }
        if (laid == null)
        {
            if (outlying && CityWallPast.PastTheOutlying(shape, plan, wall, run, end, hash, sea, out var past, out var ringed, out var ring))
            {
                foreach (var t in ringed)
                {
                    if (t is CityPlot q) wall.outside.Remove(q);
                    else wall.outsideAreas.Remove((CityArea)t);
                    wall.backIn.Add(t);
                }
                if (ringed.Count > 0) wall.bounds.Add(ring);
                float carried = 0f;
                var prev = end;
                foreach (var q in past)
                {
                    Carry(shape, run, atStart, prev, q);
                    carried += (q - prev).magnitude;
                    prev = q;
                }
                CityWallWater.NearestWater(shape, prev, sea, out var facing, ApproachBack * 2f);
                if (facing.sqrMagnitude < 1e-6f) facing = (prev - past[Mathf.Max(0, past.Count - 2)]).normalized;
                CityWallTowers.AddTower(shape, wall, run, atStart, prev, facing, carried, sea, true);
                return;
            }
            if (Join(shape, plan, wall, run, atStart, end, hash, sea)) why = "joins another run";
            else CityWallTowers.OnTheCliffTop(shape, plan, wall, run, atStart, end, on, hash, sea);
            wall.inland.Add((end, why));
            return;
        }
        float length = 0f;
        for (int k = 1; k < laid.Count; k++)
        {
            Carry(shape, run, atStart, laid[k - 1], laid[k]);
            length += (laid[k] - laid[k - 1]).magnitude;
        }
        CityWallTowers.AddTower(shape, wall, run, atStart, laid[laid.Count - 1], bestWay, length, sea, false);
        wall.towers[wall.towers.Count - 1].terraces = bestSteps;
    }

    public static bool AlongTheShore(IslandShape shape, List<Vector2> line, float sea)
    {
        for (int k = 1; k < line.Count; k++)
        {
            var a = line[k - 1];
            float len = (line[k] - a).magnitude;
            var d = (line[k] - a) / Mathf.Max(len, 1e-3f);
            for (float t = 0f; t < len; t += 1f)
            {
                var p = a + d * t;
                if (CityWallWater.FromWater(shape, p, sea, CityWallWater.ShoreClear + 1f) >= CityWallWater.ShoreClear) continue;
                if (Mathf.Abs(CityWallWater.FromWater(shape, p - d * 0.5f, sea, CityWallWater.ShoreClear + 1f) - CityWallWater.FromWater(shape, p + d * 0.5f, sea, CityWallWater.ShoreClear + 1f)) < ShoreFall) return true;
            }
        }
        return false;
    }

    static void Carry(IslandShape shape, CityWallRun run, bool atStart, Vector2 end, Vector2 to)
    {
        var added = new List<Vector2>();
        float reach = (to - end).magnitude;
        var way = (to - end) / Mathf.Max(reach, 1e-4f);
        for (float t = CityWalls.Step; t < reach - CityWalls.Step * 0.5f; t += CityWalls.Step) added.Add(end + way * t);
        added.Add(to);
        foreach (var p in added)
        {
            int k = atStart ? 0 : run.line.Count;
            run.line.Insert(k, p);
            run.foot.Insert(k, shape.Height(p));
            run.follows.Insert(k, WallFollows.Shore);
        }
        if (atStart) run.shoreStart += added.Count;
        else run.shoreEnd += added.Count;
    }

    static bool Clear(IslandShape shape, CityPlan plan, Vector2 a, Vector2 b, CityWallPoints hash, float sea)
    {
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += CityWallWater.ShoreStep)
        {
            var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
            if (hash.TooNear(p) || CityWallWater.NearTheWaterfront(plan, p) || CityWallWater.Wet(shape, p, sea) || shape.GroundAt(p) == IslandGround.River) return false;
        }
        return true;
    }

    public static float Oblique(IslandShape shape, Vector2 end, Vector2 way, float reach, float sea)
    {
        float back = Mathf.Min(ApproachBack, reach);
        return back - Mathf.Min(back, CityWallWater.FromWater(shape, end + way * (reach - back), sea, back + CityWallWater.ShoreStep));
    }

    static bool JoinsRun(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, CityWallPoints hash, float sea) => JoinTo(shape, plan, wall, run, end, hash, sea, out _);

    static bool Join(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, bool atStart, Vector2 end, CityWallPoints hash, float sea)
    {
        if (!JoinTo(shape, plan, wall, run, end, hash, sea, out var to)) return false;
        Carry(shape, run, atStart, end, to);
        return true;
    }

    static bool JoinTo(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, CityWallPoints hash, float sea, out Vector2 to)
    {
        float nearest = JoinReach;
        to = default;
        foreach (var r in wall.runs)
        {
            if (r == run) continue;
            foreach (var (a, b) in r.Segments())
            {
                var ab = b - a;
                float u = ab.sqrMagnitude > 1e-6f ? Mathf.Clamp01(Vector2.Dot(end - a, ab) / ab.sqrMagnitude) : 0f;
                var q = a + ab * u;
                float d = (q - end).magnitude;
                if (d < nearest)
                {
                    nearest = d;
                    to = q;
                }
            }
        }
        if (nearest >= JoinReach) return false;
        var way = (to - end) / Mathf.Max(nearest, 1e-4f);
        for (float t = CityWallWater.ShoreStep; t < nearest - CityWalls.Step; t += CityWallWater.ShoreStep)
            if (hash.TooNear(end + way * t) || !CityWallLine.Dry(shape, end + way * t, sea) || CityWallWater.NearTheWaterfront(plan, end + way * t)) return false;
        return true;
    }

    static float Down(IslandShape shape, CityPlan plan, CityWall wall, CityWallRun run, Vector2 end, Vector2 way, CityWallPoints hash, float sea, out string stop, out int steps, bool terraces)
    {
        stop = "";
        steps = 0;
        float cliffTop = -1f, cliffHigh = 0f, above = shape.Height(end);
        for (float t = CityWallWater.ShoreStep; t <= CityWallWater.ShoreReach; t += CityWallWater.ShoreStep)
        {
            var p = end + way * t;
            float h = shape.Height(p, out _, out bool lake);
            if (lake)
            {
                stop = "a lake";
                return -1f;
            }
            if (h < sea)
            {
                if (cliffTop >= 0f && cliffHigh - sea > RockMost)
                {
                    stop = $"a sea cliff {cliffHigh - sea:0} m high";
                    return -1f;
                }
                float dry = t - CityWallWater.ShoreStep;
                if (dry < CityWalls.Step)
                {
                    stop = "the waterfront";
                    return -1f;
                }
                return dry;
            }
            var ground = shape.GroundAt(p);
            if (ground == IslandGround.River)
            {
                stop = "a stream";
                return -1f;
            }
            if (hash.TooNear(p))
            {
                stop = "the built ground";
                return -1f;
            }
            if (CityWallWater.NearTheWaterfront(plan, p))
            {
                stop = "the waterfront";
                return -1f;
            }
            if (t > CityWallWater.ShoreStep && Crosses(wall, run, end + way * (t - CityWallWater.ShoreStep), p))
            {
                stop = "another run";
                return -1f;
            }
            if (ground == IslandGround.Cliff)
            {
                float top = cliffTop < 0f ? t : cliffTop;
                if (t - top > CliffAcross)
                {
                    stop = "a cliff";
                    return -1f;
                }
                if (cliffTop < 0f)
                {
                    cliffTop = t;
                    cliffHigh = h;
                }
                cliffHigh = Mathf.Max(cliffHigh, h);
                continue;
            }
            if (cliffTop >= 0f && h > sea + CliffFoot)
            {
                if (!terraces || h >= above - CliffFoot || cliffHigh - h > RockMost)
                {
                    stop = "a cliff";
                    return -1f;
                }
                steps++;
                cliffTop = -1f;
            }
            if (cliffTop < 0f) above = h;
        }
        stop = "no water within reach";
        return -1f;
    }

    internal static bool Crosses(CityWall wall, CityWallRun self, Vector2 a, Vector2 b)
    {
        foreach (var r in wall.runs)
        {
            if (r == self) continue;
            foreach (var (p, q) in r.Segments())
                if (CityLines.Cross(a, b, p, q, out _)) return true;
        }
        return false;
    }
}
