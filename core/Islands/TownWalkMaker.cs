// What TownWalked asks of a settlement and its buildings: where a walk starts, a building's recipe and how it stands, the floors a person should reach in it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownWalkMaker
{
    public static KitRecipe Recipe(SettlementBuilding h, Func<float, float, float> height) => h.kit == null ? null : SettlementKinds.Make(h, CottageDress.Below(h, height));

    public static (Vector3 corner, Quaternion turn) Stands(SettlementBuilding h, string key) => (new Vector3(CottageDress.Corner(h).x, h.floor, CottageDress.Corner(h).y), Quaternion.Euler(0f, h.Turn, 0f));

    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r)
    {
        if (r.lits.Count > 0) return r.lits.Select(l => (l.lo - Vector3.up * (l.lo.y > 1f ? 0.38f : 0f), l.hi)).OrderBy(l => l.Item1.y).ToList();
        return r.rooms.GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).Select(g => (g.Select(q => q.lo).Aggregate(Vector3.Min), g.Select(q => q.hi).Aggregate(Vector3.Max))).ToList();
    }

    public const bool PanesOut = true;

    public static IEnumerable<(Vector3 at, float round, Vector3 from)> Windows(KitRecipe r)
    {
        foreach (var l in r.lits)
            foreach (var q in l.panes) yield return (new Vector3(q.x, q.y, q.z), 0.3f, (l.lo + l.hi) * 0.5f);
    }

    public static IEnumerable<(string name, Vector2[] line, float half)> Ways(SettlementPlan plan)
    {
        return plan.ways.Select((w, i) => ($"way {i}", w.line, w.half));
    }
}
