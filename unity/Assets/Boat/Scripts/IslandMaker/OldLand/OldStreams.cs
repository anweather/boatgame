using System;
using System.Collections.Generic;
using UnityEngine;

// The water in the valleys it wore (#1770): the longest of an old island's streams that run to the sea, as river works laid like any other (RiverWork) before the ways are, kept clear of the river, the places and each other. Where a bed drops steeply its water lands in a pool wider than the stream, so a valley one follows ends at a fall. Only on land that is wet.
public static class OldStreams
{
    public const float LeastWet = 0.5f, Cut = 0.8f, ClearOfRiver = 45f, ClearOfPlace = 8f, Reach = 14f, DropFrom = 0.55f, PoolHalf = 4.6f, PoolCut = 0.5f, LeastPoolDrop = 3f;
    public const int Most = 4;

    public static void Lay(IslandShape shape, IslandSites plan)
    {
        var old = shape.Old;
        if (old == null || shape.recipe.wetness < LeastWet && !shape.Clothed) return;
        float wide = Shore(shape);
        int laid = 0;
        foreach (var line in old.streams)
        {
            if (laid >= Most) break;
            if (!Clear(shape, plan, line)) continue;
            var work = new RiverWork(Bedded(shape, line), Reach);
            shape.rivers.Add(work);
            if (Shore(shape) < wide) shape.rivers.Remove(work);
            else laid++;
        }
    }

    static float Shore(IslandShape shape)
    {
        float sum = 0f;
        foreach (var l in IslandCheck.Landings(shape)) sum += l.arc;
        return sum;
    }

    static bool Clear(IslandShape shape, IslandSites plan, List<Vector3> line)
    {
        foreach (var q in line)
        {
            var p = new Vector2(q.x, q.y);
            if (shape.LakeOn(p) != null) return false;
            if (shape.rivers.Exists(r => r.plan.river.Exists(o => (o.at - p).sqrMagnitude < ClearOfRiver * ClearOfRiver))) return false;
            if (plan.sites.Exists(s => (s.at - p).magnitude < s.type.radius + ClearOfPlace)) return false;
        }
        return true;
    }

    static GorgePlan Bedded(IslandShape shape, List<Vector3> line)
    {
        var plan = new GorgePlan();
        float lowest = float.MaxValue;
        for (int k = 0; k < line.Count; k++)
        {
            var at = new Vector2(line[k].x, line[k].y);
            float ground = Mathf.Max(shape.Natural(at), 0f), bed = Mathf.Max(0f, Mathf.Min(lowest, ground - Cut)), half = line[k].z;
            if (k > 0 && lowest - bed > Mathf.Max(LeastPoolDrop, DropFrom * (at - plan.river[k - 1].at).magnitude))
            {
                half = PoolHalf;
                bed = Mathf.Max(0f, bed - PoolCut);
            }
            lowest = bed;
            plan.river.Add(new RiverPoint { at = at, ground = ground, bed = bed, halfWidth = half, wall = Gorge.StreamBank });
        }
        return plan;
    }
}
