using System.Collections.Generic;
using UnityEngine;

// The places the two-player runs lay their boats and players at: the way from the village's dock out to sea, open water a way off it, and the ground.
public static class RunPlaces
{
    public const float OffDock = 70f, Afloat = 0.2f;

    const int WaysTried = 24;

    public static Vector3 Seaward(int seed)
    {
        var home = IslandPlan.Home(seed);
        return new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
    }

    public static Vector3 OnTheDock => Village.Instance.DockHead + Vector3.up * 0.2f;

    public static bool OpenWater(float off, float deepUnder, float plansWithin, out Vector3 at, out Vector3 way)
    {
        var dock = Village.Instance.DockHead;
        int seed = Village.Instance.seed;
        var home = IslandPlan.Home(seed);
        var plans = new List<IslandPlan>();
        float start = Mathf.Atan2(home.villageWay.y, home.villageWay.x);
        for (int i = 0; i < WaysTried; i++)
        {
            float a = start + i * Mathf.PI / 12f;
            way = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            at = dock + way * off;
            if (Deep(seed, new Vector2(at.x, at.z), deepUnder, plansWithin, plans)) return true;
        }
        at = way = Vector3.zero;
        return false;
    }

    static bool Deep(int seed, Vector2 xz, float under, float within, List<IslandPlan> plans)
    {
        plans.Clear();
        IslandPlan.Near(seed, xz, within, plans);
        foreach (var plan in plans)
            if (plan.Shape(xz, out _, out _, out _) > under) return false;
        return true;
    }

    public static float Ground(Vector3 p) => Islands.Instance != null ? Islands.Instance.HeightAt(new Vector2(p.x, p.z)) : -100f;

    public static Vector3 Uphill(Vector3 p)
    {
        const float e = 0.5f;
        return new Vector3(Ground(p + Vector3.right * e) - Ground(p - Vector3.right * e), 0f, Ground(p + Vector3.forward * e) - Ground(p - Vector3.forward * e)).normalized;
    }

    public static float Yaw(Vector3 d) => Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;

    public static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);
}
