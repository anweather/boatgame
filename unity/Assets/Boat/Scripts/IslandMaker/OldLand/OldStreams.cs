using System;
using System.Collections.Generic;
using UnityEngine;

// The water in the valleys it wore (#1770): the longest of an old island's streams that run to the sea, as river works laid like any other (RiverWork) before the ways are, kept clear of the river, the places and each other. Where a bed drops steeply its water lands in a pool wider than the stream, so a valley one follows ends at a fall. Only on land that is wet.
public static class OldStreams
{
    public const float LeastWet = 0.5f, Cut = 0.8f, ClearOfRiver = 45f, ClearOfPlace = 8f, Reach = 14f, DropFrom = 0.55f, PoolHalf = 4.6f, PoolCut = 0.5f, LeastPoolDrop = 3f;
    public const int Most = 4;
    public const float PlungeMost = 12f;

    public static bool Plunges(GorgePlan plan)
    {
        for (int k = 1; k < plan.river.Count; k++)
            if (plan.river[k - 1].bed - plan.river[k].bed > PlungeMost) return true;
        return false;
    }

    public static void Lay(IslandShape shape, IslandSites plan)
    {
        var old = shape.Old;
        if (old == null || shape.recipe.wetness < LeastWet && !shape.Clothed) return;
        int laid = 0;
        foreach (var line in old.streams)
        {
            if (laid >= Most) break;
            if (!Clear(shape, plan, line)) continue;
            int open = Landable(shape, line);
            var work = new RiverWork(Bedded(shape, line), Reach);
            shape.rivers.Add(work);
            if (Landable(shape, line) < open) shape.rivers.Remove(work);
            else laid++;
        }
    }

    public static GorgePlan Kept(IslandShape shape)
    {
        if (shape.Old?.gorge is not { } young) return null;
        int cut = Mathf.Max(0, young.falls - OldLand.AboveFalls);
        var plan = new GorgePlan { falls = young.falls - cut, bridge = young.bridge - cut, walkFrom = young.walkFrom - cut, bridgeA = young.bridgeA, bridgeB = young.bridgeB, rimWalkFrom = young.rimWalkFrom, lookout = young.lookout, deck = young.deck, fallDrop = young.fallDrop, aboveDeck = young.aboveDeck, belowDeck = young.belowDeck };
        plan.river.AddRange(young.river.GetRange(cut, young.river.Count - cut));
        return plan;
    }

    static int Landable(IslandShape shape, List<Vector3> line)
    {
        var mouth = line[line.Count - 1];
        int nearest = Mathf.RoundToInt(IslandShape.Bearing(new Vector2(mouth.x, mouth.y)) / IslandCheck.BearingStep), many = 0;
        for (int k = -3; k <= 3; k++)
            if (IslandCheck.Landable(q => shape.Height(q), q => shape.GroundAt(q), IslandShape.Compass((nearest + k) * IslandCheck.BearingStep), shape.recipe.Reach, out _)) many++;
        return many;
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
