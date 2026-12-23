using System;
using System.Collections.Generic;
using UnityEngine;

// The ways of the village's people over land at both ends of the crossing (#1631), from the ground alone, so that every machine has the same: from where they sit on the old beach after the storm (HomeVillageRuin) along the dock and the ship's pier to her gangway; and at the new home the nearest beach a ship lying still can land them on, over which side, and where on its sand each household comes to rest.
public static class AshoreWay
{
    public const float Farthest = 90f, Nearest = 6f, Dry = 0.15f, Rises = 0.7f, Within = 14f, Up = 5.5f, HouseholdsApart = 3.1f, Beside = 0.95f, OnTheBack = 0.62f, Room = 0.75f, Together = 7f, LeastDry = 0.45f;

    public static bool Find(Vector3 ship, float heading, Func<Vector2, float> ground, out LandedBy land)
    {
        land = default;
        var here = new Vector2(ship.x, ship.z);
        float best = float.PositiveInfinity;
        for (int k = 0; k < 32; k++)
        {
            float a = k * Mathf.PI / 16f;
            var way = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
            for (float d = Nearest; d <= Farthest && d < best; d += 1f)
            {
                if (ground(here + way * d) < Dry) continue;
                if (ground(here + way * (d + Within)) >= Rises && Even(here + way * d, way, ground))
                {
                    best = d;
                    float right = way.x * Mathf.Cos(heading * Mathf.Deg2Rad) - way.y * Mathf.Sin(heading * Mathf.Deg2Rad);
                    land = new LandedBy { there = true, side = right >= 0f ? 1 : -1, shore = here + way * d, inland = way };
                }
                break;
            }
        }
        return land.there;
    }

    static bool Even(Vector2 shore, Vector2 way, Func<Vector2, float> ground)
    {
        float was = ground(shore);
        for (float d = 1f; d <= Within; d += 1f)
        {
            float g = ground(shore + way * d);
            if (g < 0f || Mathf.Abs(g - was) > 0.7f) return false;
            was = g;
        }
        return true;
    }

    static bool Taken(Vector2 p, Vector3[] at, List<int> set)
    {
        foreach (int i in set)
            if ((new Vector2(at[i].x, at[i].z) - p).magnitude < Room) return true;
        return false;
    }

    public static void Places(LandedBy land, Func<Vector2, float> ground, Vector3[] at, float[] turn)
    {
        var along = new Vector2(land.inland.y, -land.inland.x);
        float toTheSea = Mathf.Atan2(-land.inland.x, -land.inland.y) * Mathf.Rad2Deg;
        var set = new List<int>();
        for (int h = 0; h < CarryPlan.Households.Length; h++)
        {
            int slot = h % 2 == 0 ? h / 2 : -(h + 1) / 2;
            for (int k = 0; k < CarryPlan.Households[h].Length; k++)
            {
                int who = CarryPlan.Households[h][k];
                var p = land.shore + along * (slot * HouseholdsApart + Beside * (k % 3 - 1)) + land.inland * (Up + 2.4f * (h % 2) + Beside * (k / 3));
                for (int more = 0; more < 40 && (ground(p) < LeastDry || Taken(p, at, set)); more++) p += land.inland * 0.4f;
                set.Add(who);
                at[who] = new Vector3(p.x, ground(p), p.y);
                turn[who] = toTheSea + 45f * Mathf.Sin(who * 1.7f);
            }
        }
        foreach (var (giver, old) in new List<(int, int)>(CarryPlan.Arms) { CarryPlan.PotBetween })
            if (Vector2.Dot(new Vector2(at[giver].x - at[old].x, at[giver].z - at[old].z), along) < 0f) (at[giver], at[old]) = (at[old], at[giver]);
        var by = at[CarryPlan.GivesTheArm];
        var beside = new Vector2(by.x, by.z) - along * OnTheBack * 0.6f - land.inland * OnTheBack * 0.8f;
        at[CarryPlan.OldOne] = new Vector3(beside.x, ground(beside), beside.y);
    }

    public const float Cell = 3f, Steepest = 0.8f, WayDry = 0.1f;
    const int MostCells = 60;

    public static Vector3[] UpTheBeach(LandedBy land, Vector2 fire, Func<Vector2, float> ground)
    {
        var from = land.shore + land.inland * Up;
        var to = fire + (from - fire).normalized * AboardAlive.GathersAt;
        var line = new List<Vector2> { from };
        if (Walkable(from, to, ground)) line.Add(to);
        else line.AddRange(Round(from, to, ground) ?? new List<Vector2> { to });
        var way = new List<Vector3>();
        for (int k = 0; k < line.Count; k++)
        {
            var was = k > 0 ? line[k - 1] : line[k];
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[k] - was).magnitude / 2f));
            for (int j = k > 0 ? 1 : parts; j <= parts; j++)
            {
                var p = Vector2.Lerp(was, line[k], (float)j / parts);
                way.Add(new Vector3(p.x, ground(p), p.y));
            }
        }
        float clear = 0f;
        while (way.Count > 2 && clear < Together)
        {
            clear += (way[1] - way[0]).magnitude;
            way.RemoveAt(0);
        }
        return way.ToArray();
    }

    public static bool Walkable(Vector2 a, Vector2 b, Func<Vector2, float> ground)
    {
        float far = (b - a).magnitude, was = ground(a);
        int parts = Mathf.Max(1, Mathf.CeilToInt(far));
        for (int k = 1; k <= parts; k++)
        {
            float g = ground(Vector2.Lerp(a, b, (float)k / parts));
            if (g < WayDry || Mathf.Abs(g - was) > Steepest * Mathf.Max(0.2f, far / parts)) return false;
            was = g;
        }
        return true;
    }

    static List<Vector2> Round(Vector2 from, Vector2 to, Func<Vector2, float> ground)
    {
        var cost = new Dictionary<(int x, int z), (float gone, (int x, int z) by)> { [(0, 0)] = (0f, (0, 0)) };
        var open = new List<(int x, int z)> { (0, 0) };
        var shut = new HashSet<(int x, int z)>();
        Vector2 At((int x, int z) c) => from + new Vector2(c.x, c.z) * Cell;
        while (open.Count > 0)
        {
            int next = 0;
            float least = float.PositiveInfinity;
            for (int k = 0; k < open.Count; k++)
            {
                float whole = cost[open[k]].gone + (to - At(open[k])).magnitude;
                if (whole < least) (least, next) = (whole, k);
            }
            var c = open[next];
            open.RemoveAt(next);
            shut.Add(c);
            if ((At(c) - to).magnitude < Cell * 2f && Walkable(At(c), to, ground))
            {
                var back = new List<Vector2> { to };
                for (; c != (0, 0); c = cost[c].by) back.Add(At(c));
                back.Add(from);
                back.Reverse();
                return Straightened(back, ground);
            }
            for (int x = -1; x <= 1; x++)
                for (int z = -1; z <= 1; z++)
                {
                    var n = (x: c.x + x, z: c.z + z);
                    if (shut.Contains(n) || Mathf.Abs(n.x) > MostCells || Mathf.Abs(n.z) > MostCells) continue;
                    float gone = cost[c].gone + (At(n) - At(c)).magnitude;
                    bool known = cost.TryGetValue(n, out var was);
                    if (known && was.gone <= gone || !Walkable(At(c), At(n), ground)) continue;
                    cost[n] = (gone, c);
                    if (!known) open.Add(n);
                }
        }
        return null;
    }

    static List<Vector2> Straightened(List<Vector2> way, Func<Vector2, float> ground)
    {
        var kept = new List<Vector2>();
        for (int k = 0; k < way.Count - 1;)
        {
            int far = way.Count - 1;
            while (far > k + 1 && !Walkable(way[k], way[far], ground)) far--;
            kept.Add(way[k = far]);
        }
        return kept;
    }

    public static void Beach(HomeVillagePlan plan, IReadOnlyList<HomeSheltered> people, Vector3[] at, float[] turn)
    {
        var taken = new bool[people.Count];
        for (int who = 0; who < CarryPlan.People; who++)
        {
            int hut = HomeCast.All[who].hut, found = -1;
            for (int k = 0; k < people.Count && found < 0; k++)
                if (!taken[k] && people[k].hut == hut) found = k;
            var p = found >= 0 ? people[found].beach : plan.site.middle;
            if (found >= 0) taken[found] = true;
            at[who] = new Vector3(p.x, HomeVillageAlive.Ground(plan, p), p.y);
            turn[who] = Mathf.Atan2(plan.site.toSea.x, plan.site.toSea.y) * Mathf.Rad2Deg + 40f * Mathf.Sin(who * 2.1f);
        }
    }

    public static Vector3[] ToTheGangway(HomeVillagePlan plan, Vector2 pierFrom, Vector2 pierWay, float pierLong, Vector3 gangwayFoot)
    {
        const float deck = 1f;
        Vector2 dock = plan.site.dockFrom, head = plan.site.DockHead;
        var way = new List<Vector3> { On(plan, dock - plan.site.toSea * 1.5f), new(dock.x, Mathf.Max(deck, HomeVillageAlive.Ground(plan, dock)), dock.y), new(head.x, deck, head.y), new(pierFrom.x, deck, pierFrom.y) };
        float along = Vector2.Dot(new Vector2(gangwayFoot.x, gangwayFoot.z) - pierFrom, pierWay);
        if (along > OwnRaftPlan.PierRamp + 1f)
        {
            var ramp = pierFrom + pierWay * OwnRaftPlan.PierRamp;
            way.Add(new Vector3(ramp.x, OwnRaftPlan.PierHigh, ramp.y));
        }
        var beside = pierFrom + pierWay * Mathf.Clamp(along - 0.6f, 0f, pierLong);
        way.Add(new Vector3(beside.x, Mathf.Lerp(deck, OwnRaftPlan.PierHigh, Mathf.Clamp01(along / OwnRaftPlan.PierRamp)), beside.y));
        way.Add(gangwayFoot);
        return way.ToArray();
    }

    static Vector3 On(HomeVillagePlan plan, Vector2 p) => new(p.x, HomeVillageAlive.Ground(plan, p), p.y);
}
