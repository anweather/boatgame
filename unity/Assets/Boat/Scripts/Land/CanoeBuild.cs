using UnityEngine;

// The village's canoe (B153), as numbers from the world's clock: it waits on its trestles, empty, for what is missing (two timber logs and five lumps of resin brought to the village's shore); once both logs are in it is hollowed, then shaped, then, once the resin is in too, sealed, and then it is launched and the crew's to sail. Each step takes game hours while the crew is away; the same every run.
public static class CanoeBuild
{
    public enum Step { Waiting, Hollowing, Shaping, Sealing, Launched }

    public const int Logs = 2, Lumps = 5;
    public const float HollowHours = 6f, ShapeHours = 4f, SealHours = 2f, YardRadius = 6f, YardAside = 14f, YardHigh = 0.8f, LaunchDeep = -1.2f;

    public static Step At(double logsIn, double lumpsIn, double now, double hourSeconds, out float share)
    {
        share = 0f;
        if (double.IsNaN(logsIn) || now < logsIn) return Step.Waiting;
        double shaped = logsIn + (HollowHours + ShapeHours) * hourSeconds;
        double hollowed = logsIn + HollowHours * hourSeconds;
        if (now < hollowed)
        {
            share = (float)((now - logsIn) / (HollowHours * hourSeconds));
            return Step.Hollowing;
        }
        if (now < shaped || double.IsNaN(lumpsIn))
        {
            share = Mathf.Clamp01((float)((now - hollowed) / (ShapeHours * hourSeconds)));
            return Step.Shaping;
        }
        double sealFrom = System.Math.Max(shaped, lumpsIn);
        if (now < sealFrom)
        {
            share = 1f;
            return Step.Shaping;
        }
        double sealed_ = sealFrom + SealHours * hourSeconds;
        if (now < sealed_)
        {
            share = (float)((now - sealFrom) / (SealHours * hourSeconds));
            return Step.Sealing;
        }
        share = 1f;
        return Step.Launched;
    }

    public static double LaunchedAt(double logsIn, double lumpsIn, double hourSeconds)
    {
        if (double.IsNaN(logsIn) || double.IsNaN(lumpsIn)) return double.NaN;
        return System.Math.Max(logsIn + (HollowHours + ShapeHours) * hourSeconds, lumpsIn) + SealHours * hourSeconds;
    }

    public static bool Yard(IslandPlan plan, out Vector3 yard, out Vector3 water, out Vector3 toSea)
    {
        toSea = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y).normalized;
        var side = new Vector3(toSea.z, 0f, -toSea.x);
        var from = new Vector3(plan.dockFrom.x, 0f, plan.dockFrom.y) + side * YardAside;
        yard = water = Vector3.zero;
        bool dry = false;
        for (float d = -40f; d <= 120f; d += 0.5f)
        {
            var at = from + toSea * d;
            float h = plan.Height(new Vector2(at.x, at.z));
            if (h >= YardHigh) { yard = new Vector3(at.x, h, at.z); dry = true; }
            else if (dry && h < LaunchDeep)
            {
                water = new Vector3(at.x, 0f, at.z) + toSea * 4f;
                return true;
            }
        }
        return false;
    }

    public static bool Waits(Step step, int logs, int lumps) => step == Step.Waiting && logs < Logs || step == Step.Shaping && lumps < Lumps;
}
