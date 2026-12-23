// What TownWalked asks of a settlement and its buildings: where a walk starts, a building's recipe and how it stands, the floors a person should reach in it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownWalkMaker
{
    public static KitRecipe Recipe(SettlementBuilding h, Func<float, float, float> height) => h.kit == null ? null : SettlementKinds.Make(h, CottageDress.Below(h, height));

    public static (Vector3 corner, Quaternion turn) Stands(SettlementBuilding h, string key) => PlaceList.Find(key).stands(h, 0f);

    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r)
    {
        if (r.storeys.Count > 0) return r.storeys.Select(s => (s.lo, s.hi)).ToList();
        return r.rooms.GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).Select(g => (g.Select(q => q.lo).Aggregate(Vector3.Min), g.Select(q => q.hi).Aggregate(Vector3.Max))).ToList();
    }

    const float OpenWindow = 0.3f;

    public static IEnumerable<(Vector3 at, float round, Vector3 from, bool outside)> Windows(KitRecipe r)
    {
        foreach (var s in r.storeys)
            foreach (var (at, size, look) in s.windows) yield return (at, look == null ? OpenWindow : size, s.faces ? Inward(s, at) : (s.lo + s.hi) * 0.5f, !s.Holds(new Vector3(at.x, s.lo.y, at.z)));
    }

    static Vector3 Inward(KitStorey s, Vector3 at)
    {
        var quarter = (s.hi - s.lo) * 0.25f;
        return new Vector3(Mathf.Clamp(at.x, s.lo.x + quarter.x, s.hi.x - quarter.x), (s.lo.y + s.hi.y) * 0.5f, Mathf.Clamp(at.z, s.lo.z + quarter.z, s.hi.z - quarter.z));
    }

    public static IEnumerable<(string name, Vector2[] line, float half)> Ways(SettlementPlan plan) => PlaceList.Find(plan.key).Ways;
}
