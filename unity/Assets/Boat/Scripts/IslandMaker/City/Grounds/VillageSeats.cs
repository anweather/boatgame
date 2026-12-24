using System;
using System.Collections.Generic;
using UnityEngine;

// Where one sits or lies in a village, read from the very recipes it is drawn from (#1667): each rest a recipe names, and a bench whose recipe names none, sat on in the middle of its top with its back to the way it was laid from. In the village's own frame.
public static class VillageSeats
{
    public const string ABench = "a bench";
    public const float LowestSeat = 0.2f, HighestSeat = 0.75f, ASitter = 0.6f;

    public static List<LaidSeat> Of(SettlementPlan plan, Func<float, float, float> ground)
    {
        var all = new List<LaidSeat>();
        foreach (var (recipe, corner, turn, mirrored, _) in KitMesh.Gathered(() => QuarterPieces.Village(plan, ground)).gathered) Add(all, recipe, corner, turn, mirrored);
        return all;
    }

    public static void Add(List<LaidSeat> into, KitRecipe r, Vector3 corner, Quaternion turn, bool mirrored)
    {
        Vector3 At(Vector3 p) => corner + turn * (mirrored ? new Vector3(r.frontage - p.x, p.y, p.z) : p);
        foreach (var s in r.rests)
            if (s.pose != RestPose.Lean) into.Add(new LaidSeat(At(s.at), KitRest.Bearing(turn, mirrored ? -s.facing : s.facing), s.lying, Mathf.Max(1, s.takes)));
        if (r.type != ABench || r.rests.Count > 0 || !Top(r, out var top, out float wide)) return;
        into.Add(new LaidSeat(At(top), KitRest.Bearing(turn, 180f), false, Mathf.Clamp(Mathf.FloorToInt(wide / ASitter), 1, 3)));
    }

    static bool Top(KitRecipe r, out Vector3 top, out float wide)
    {
        top = default;
        wide = 0f;
        Vector3 low = Vector3.positiveInfinity, high = -Vector3.positiveInfinity;
        foreach (var s in r.near)
        {
            s.Bounds(out var lo, out var hi);
            low = Vector3.Min(low, lo);
            high = Vector3.Max(high, hi);
        }
        foreach (var g in r.grown)
            foreach (var v in g.vertices)
            {
                low = Vector3.Min(low, v);
                high = Vector3.Max(high, v);
            }
        if (low.x > high.x) return false;
        wide = high.x - low.x;
        top = new Vector3((low.x + high.x) * 0.5f, Mathf.Clamp(high.y, LowestSeat, HighestSeat), (low.z + high.z) * 0.5f);
        return true;
    }
}
