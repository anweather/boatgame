// What TownWalked asks of a settlement and its buildings: where a walk starts, a building's recipe and how it stands, the floors a person should reach in it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownWalkMaker
{
    public static KitMesh Drawn(string key)
    {
        var place = PlaceList.Find(key);
        return KitMesh.Followed(() => place.kit == null ? place.Ground.Built() : QuarterPieces.Village(place.Plan, place.Ground.Height));
    }

    public static (Vector3 corner, Quaternion turn) Stands(SettlementBuilding h, string key) => PlaceList.Find(key)?.stands(h, 0f) ?? MadePlace.Upright(h);

    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r)
    {
        if (r.storeys.Count > 0) return r.storeys.Select(s => (s.lo - Vector3.up * s.underfoot, s.hi)).ToList();
        return r.rooms.GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).Select(g => (g.Select(q => q.lo).Aggregate(Vector3.Min), g.Select(q => q.hi).Aggregate(Vector3.Max))).ToList();
    }

    const float OpenWindow = 0.3f, LightsRound = 1f;

    public static IEnumerable<(Vector3 at, float round, Vector3[] from, bool outside)> Windows(KitRecipe r)
    {
        foreach (var s in r.storeys)
            foreach (var (at, size, look) in s.windows) yield return (at, look == null ? Mathf.Min(OpenWindow, size * 0.45f) : size > LightsRound ? OpenWindow : size, s.faces || Long(s) ? Inward(s, at) : new[] { (s.lo + s.hi) * 0.5f }, s.faces && !s.Holds(new Vector3(at.x, s.lo.y, at.z)));
    }

    const float LongRoom = 1.25f;

    static bool Long(KitStorey s) => Mathf.Max(s.hi.x - s.lo.x, s.hi.z - s.lo.z) > LongRoom * Mathf.Min(s.hi.x - s.lo.x, s.hi.z - s.lo.z);

    static Vector3[] Inward(KitStorey s, Vector3 at)
    {
        var quarter = (s.hi - s.lo) * 0.25f;
        float side = Mathf.Min(at.x - s.lo.x, s.hi.x - at.x), end = Mathf.Min(at.z - s.lo.z, s.hi.z - at.z);
        float x = Mathf.Clamp(at.x, s.lo.x + quarter.x, s.hi.x - quarter.x), z = Mathf.Clamp(at.z, s.lo.z + quarter.z, s.hi.z - quarter.z);
        float y = (s.lo.y + s.hi.y) * 0.5f;
        return new[] { new Vector3(side < end ? x : at.x, y, side < end ? at.z : z), new Vector3(x, y, z) };
    }

    public static IEnumerable<(string name, Vector2[] line, float half)> Ways(SettlementPlan plan) => PlaceList.Find(plan.key).Ways;

    public static IEnumerable<(string name, Vector3[] line, float half)> Heights(string key) => PlaceList.Find(key).Heights;
}
