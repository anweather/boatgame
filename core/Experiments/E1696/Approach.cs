// A ship's way in to a reef (#1696): a line toward an island at a bearing, and where on it the water first grows too thin for her keel, from which every distance is counted back to her stem.
using System;
using UnityEngine;

public sealed class Approach
{
    public const float Clear = 0.4f, Step = 0.5f;
    public static float Thin => ShipPlan.Draft + Clear;

    public readonly IslandPlan plan;
    public readonly Vector2 lip, way;
    public readonly float yaw;
    public readonly bool found;

    public Approach(IslandPlan plan, float yaw, float aside = 0f)
    {
        this.plan = plan;
        this.yaw = yaw;
        way = new Vector2(Mathf.Sin(yaw * Mathf.Deg2Rad), Mathf.Cos(yaw * Mathf.Deg2Rad));
        var from = plan.centre - way * plan.half * 1.4f + new Vector2(way.y, -way.x) * aside;
        for (float d = 0f; d < plan.half * 1.4f; d += Step)
        {
            var at = from + way * d;
            if (plan.Height(at) < -Thin) continue;
            lip = at;
            found = true;
            return;
        }
    }

    public Vector2 Stem(float off) => lip - way * off;

    public Vector2 EyeAt(Vector3 onBoard, float off) => Stem(off) + way * (onBoard.z - ShipPlan.Bow) + new Vector2(way.y, -way.x) * onBoard.x;

    public static float SunYaw(float hour)
    {
        var s = Sky.SunDirection(hour, Warmth.Latitude(World.HomeCentre.y));
        return Mathf.Atan2(s.x, s.z) * Mathf.Rad2Deg;
    }
}
