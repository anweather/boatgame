using System.Collections.Generic;
using UnityEngine;

// One end of a wall's run carried to the sea (C55): by the shortest way within ShoreTurnMost of its line that crosses no built ground, waterfront, stream, lake or other run, its last metres turned square onto the water and a coastal tower at their foot; past the outlying homes in its way; or, where it cannot reach the sea, joined to another run or given a tower on the cliff's top.
internal sealed class CityWallEnd
{
    public const float ShoreBack = 10f, JoinReach = 40f, ApproachMost = 20f, ObliqueCost = 12f;

    readonly CityWallSite site;
    readonly CityWallRun run;
    readonly bool atStart;
    readonly Vector2 end, on;
    string why = "no water within reach";

    struct Way
    {
        public float cost, reach;
        public Vector2 way;
        public int steps;
    }

    CityWallEnd(CityWallSite site, CityWallRun run, bool atStart)
    {
        this.site = site;
        this.run = run;
        this.atStart = atStart;
        int n = run.line.Count, back = Mathf.Min(n - 1, Mathf.RoundToInt(ShoreBack / CityWalls.Step));
        end = atStart ? run.line[0] : run.line[n - 1];
        var from = atStart ? run.line[back] : run.line[n - 1 - back];
        on = (end - from).normalized;
    }

    public static void ToTheShore(CityWallSite site, CityWallRun run, bool atStart) => new CityWallEnd(site, run, atStart).ToTheShore();

    void ToTheShore()
    {
        if (Straight(false)) return;
        bool outlying = CityWallPast.NearOutlying(site.wall, end);
        if (!outlying && !JoinsRun(out _) && Straight(true)) return;
        if (outlying && CityWallPast.PastTheOutlying(site, run, end, out var past, out var ringed, out var ring)) RoundTheOutlying(past, ringed, ring);
        else Inland();
    }

    bool Straight(bool terraces)
    {
        var ways = Ways(terraces);
        ways.Sort((a, b) => a.cost.CompareTo(b.cost));
        foreach (var w in ways)
        {
            var line = Laid(w, out var facing);
            if (CityWallShore.AlongTheShore(site.shape, line, site.sea)) continue;
            CarryAlong(line, 1, line[0], facing, false).terraces = w.steps;
            return true;
        }
        if (ways.Count > 0) why = "every way runs along the shore";
        return false;
    }

    List<Way> Ways(bool terraces)
    {
        var found = new List<Way>();
        bool ahead = true;
        foreach (var (way, turned) in CityWallShore.Turned(on))
        {
            float reach = CityWallShore.Down(site, run, end, way, terraces, out string stop, out int steps);
            if (reach >= 0f) found.Add(new Way { cost = reach * turned + CityWallShore.Oblique(site.shape, end, way, reach, site.sea) * ObliqueCost, reach = reach, way = way, steps = steps });
            else if (!terraces && (ahead || stop.StartsWith("a sea cliff"))) why = stop;
            ahead = false;
        }
        return found;
    }

    List<Vector2> Laid(Way w, out Vector2 facing)
    {
        facing = w.way;
        float approach = CityWallShore.ApproachBack;
        while (approach < ApproachMost && approach < w.reach - CityWalls.Step && site.FromWater(end + w.way * (w.reach - approach), CityWallShore.ApproachBack + CityWallWater.ShoreStep) < CityWallShore.ApproachBack) approach += CityWallWater.ShoreStep;
        var bend = end + w.way * (w.reach - approach);
        float toWater = site.NearestWater(bend, out var head, CityWallShore.ApproachBack * 2f);
        var straight = bend + head * Mathf.Max(0f, toWater - CityWallWater.ShoreStep);
        if (w.reach > approach + CityWalls.Step && toWater < CityWallShore.ApproachBack * 2f && Clear(bend, straight))
        {
            facing = head;
            return new List<Vector2> { end, bend, straight };
        }
        return new List<Vector2> { end, end + w.way * w.reach };
    }

    bool Clear(Vector2 a, Vector2 b)
    {
        float len = (b - a).magnitude;
        for (float t = 0f; t <= len; t += CityWallWater.ShoreStep)
        {
            var p = Vector2.Lerp(a, b, len > 0f ? t / len : 0f);
            if (site.built.TooNear(p) || site.NearTheWaterfront(p) || site.Wet(p) || site.shape.GroundAt(p) == IslandGround.River) return false;
        }
        return true;
    }

    void RoundTheOutlying(List<Vector2> past, List<object> ringed, List<Vector2> ring)
    {
        foreach (var t in ringed)
        {
            if (t is CityPlot q) site.wall.outside.Remove(q);
            else site.wall.outsideAreas.Remove((CityArea)t);
            site.wall.backIn.Add(t);
        }
        if (ringed.Count > 0) site.wall.bounds.Add(ring);
        var last = past[past.Count - 1];
        site.NearestWater(last, out var facing, CityWallShore.ApproachBack * 2f);
        if (facing.sqrMagnitude < 1e-6f) facing = (last - past[Mathf.Max(0, past.Count - 2)]).normalized;
        CarryAlong(past, 0, end, facing, true);
    }

    void Inland()
    {
        if (JoinsRun(out var to))
        {
            Carry(end, to);
            why = "joins another run";
        }
        else CityWallCliffTops.OnTheCliffTop(site, run, atStart, end, on);
        site.wall.inland.Add((end, why));
    }

    CityWallTower CarryAlong(List<Vector2> line, int first, Vector2 from, Vector2 facing, bool past)
    {
        float carried = 0f;
        for (int k = first; k < line.Count; k++)
        {
            Carry(from, line[k]);
            carried += (line[k] - from).magnitude;
            from = line[k];
        }
        return CityWallTowers.AddTower(site, run, atStart, from, facing, carried, past);
    }

    void Carry(Vector2 from, Vector2 to)
    {
        var added = new List<Vector2>();
        float reach = (to - from).magnitude;
        var way = (to - from) / Mathf.Max(reach, 1e-4f);
        for (float t = CityWalls.Step; t < reach - CityWalls.Step * 0.5f; t += CityWalls.Step) added.Add(from + way * t);
        added.Add(to);
        foreach (var p in added)
        {
            int k = atStart ? 0 : run.line.Count;
            run.line.Insert(k, p);
            run.foot.Insert(k, site.shape.Height(p));
            run.follows.Insert(k, WallFollows.Shore);
        }
        if (atStart) run.shoreStart += added.Count;
        else run.shoreEnd += added.Count;
    }

    bool JoinsRun(out Vector2 to)
    {
        float nearest = JoinReach;
        to = default;
        foreach (var r in site.wall.runs)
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
            if (site.built.TooNear(end + way * t) || !CityWallLine.Dry(site.shape, end + way * t, site.sea) || site.NearTheWaterfront(end + way * t)) return false;
        return true;
    }
}
