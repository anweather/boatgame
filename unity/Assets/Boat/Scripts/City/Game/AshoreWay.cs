using System;
using System.Collections.Generic;
using UnityEngine;

// The ways of the village's people over land at both ends of the crossing (#1631), from the ground alone, so that every machine has the same: from where they sit on the old beach after the storm (HomeVillageRuin) along the dock and the ship's pier to her gangway; and at the new home the nearest beach a ship lying still can land them on, over which side, and where on its sand each household comes to rest.
public static class AshoreWay
{
    public const float Farthest = 90f, Nearest = 6f, Dry = 0.15f, Rises = 0.7f, Within = 14f, Up = 5.5f, HouseholdsApart = 3.1f, Beside = 0.95f, OnTheBack = 0.62f, LeastDry = 0.45f;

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

    public static void Places(LandedBy land, Func<Vector2, float> ground, Vector3[] at, float[] turn)
    {
        var along = new Vector2(land.inland.y, -land.inland.x);
        float toTheSea = Mathf.Atan2(-land.inland.x, -land.inland.y) * Mathf.Rad2Deg;
        for (int h = 0; h < CarryPlan.Households.Length; h++)
        {
            int slot = h % 2 == 0 ? h / 2 : -(h + 1) / 2;
            for (int k = 0; k < CarryPlan.Households[h].Length; k++)
            {
                int who = CarryPlan.Households[h][k];
                var p = land.shore + along * (slot * HouseholdsApart + Beside * (k % 3 - 1)) + land.inland * (Up + 2.4f * (h % 2) + Beside * (k / 3));
                for (int more = 0; more < 12 && ground(p) < LeastDry; more++) p += land.inland;
                at[who] = new Vector3(p.x, ground(p), p.y);
                turn[who] = toTheSea + 45f * Mathf.Sin(who * 1.7f);
            }
        }
        var by = at[CarryPlan.GivesTheArm];
        var beside = new Vector2(by.x, by.z) + along * OnTheBack * 0.6f - land.inland * OnTheBack * 0.8f;
        at[CarryPlan.OldOne] = new Vector3(beside.x, ground(beside), beside.y);
        Singers(at, turn, land.inland, ground);
    }

    static void Singers(Vector3[] at, float[] turn, Vector2 inland, Func<Vector2, float> ground)
    {
        var along = new Vector2(inland.y, -inland.x);
        for (int who = CarryPlan.People; who < at.Length; who++)
        {
            int k = who - CarryPlan.People;
            var by = new Vector2(at[CarryPlan.Sings].x, at[CarryPlan.Sings].z) + inland * (1.9f + 0.9f * (k % 2)) + along * (0.95f * (k - 2));
            at[who] = new Vector3(by.x, ground(by), by.y);
            turn[who] = Mathf.Atan2(-inland.x, -inland.y) * Mathf.Rad2Deg + 25f * Mathf.Sin(who * 1.9f);
        }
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
        Singers(at, turn, -plan.site.toSea, p => HomeVillageAlive.Ground(plan, p));
    }

    public const double WalksDownFor = 240.0;

    public static Vector3[][] Down(HomeVillagePlan plan, Func<int, LiveNow> now, Func<Vector2, Vector2, IReadOnlyList<Vector2>> way, Vector3[] beach)
    {
        var down = new Vector3[beach.Length][];
        for (int who = 0; who < beach.Length; who++)
        {
            var n = now(who);
            if (!n.seen) continue;
            var line = new List<Vector3> { n.at };
            var to = new Vector2(beach[who].x, beach[who].z);
            foreach (var p in way(new Vector2(n.at.x, n.at.z), to))
                if ((new Vector2(line[^1].x, line[^1].z) - p).magnitude > 0.05f) line.Add(On(plan, p));
            if ((new Vector2(line[^1].x, line[^1].z) - to).magnitude > 0.05f) line.Add(beach[who]);
            down[who] = line.ToArray();
        }
        return down;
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
