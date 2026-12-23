// What TownWalked asks of a settlement and its buildings: where a walk starts, a building's recipe and how it stands, the floors a person should reach in it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownWalkMaker
{
    public static KitRecipe Recipe(SettlementBuilding h, Func<float, float, float> height) => h.kit == null ? null : QuarterPieces.Kinds(h, CottageDress.Below(h, height));

    public static (Vector3 corner, Quaternion turn) Stands(SettlementBuilding h, string key) => (new Vector3(CottageDress.Corner(h).x, h.floor, CottageDress.Corner(h).y), Quaternion.Euler(0f, h.Turn, 0f));

    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r)
    {
        if (r.storeys.Count > 0) return r.storeys.Select(s => (s.lo, s.hi)).ToList();
        return r.rooms.GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).Select(g => (g.Select(q => q.lo).Aggregate(Vector3.Min), g.Select(q => q.hi).Aggregate(Vector3.Max))).ToList();
    }

    public const bool PanesOut = false;

    public static IEnumerable<(Vector3 at, float round, Vector3 from)> Windows(KitRecipe r)
    {
        foreach (var s in r.storeys)
            foreach (var (at, size, _) in s.windows) yield return (at, size, (s.lo + s.hi) * 0.5f);
    }

    public static IEnumerable<(string name, Vector2[] line, float half)> Ways(SettlementPlan plan)
    {
        if (plan.key == CapLanding.Key) return CapLanding.Plan.ways.Select(w => (w.name, w.line, w.half));
        return plan.ways.Select((w, i) => ($"way {i}", w.line, w.half));
    }
}
