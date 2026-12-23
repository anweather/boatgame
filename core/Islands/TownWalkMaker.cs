// What TownWalked asks of a settlement and its buildings: where a walk starts, a building's recipe and how it stands, the floors a person should reach in it.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public static class TownWalkMaker
{
    public static KitRecipe Recipe(SettlementBuilding h, Func<float, float, float> height) => h.kit == null ? null : SettlementKinds.Make(h, CottageDress.Below(h, height));

    public static (Vector3 corner, Quaternion turn) Stands(SettlementBuilding h, string key) => PlaceList.Find(key)?.stands(h, 0f) ?? MadePlace.Upright(h);

    const float LoftLitFrom = 0.38f;

    static bool Stilts(string key) => key == StiltQuarter.Key || key == StiltQuarter.LowKey;

    public static List<(Vector3 lo, Vector3 hi)> Floors(KitRecipe r, string key)
    {
        if (r.storeys.Count > 0) return r.storeys.Select(s => (Stilts(key) && s.lo.y > 1f ? s.lo - Vector3.up * LoftLitFrom : s.lo, s.hi)).ToList();
        return r.rooms.GroupBy(q => Mathf.RoundToInt(q.lo.y * 5f)).OrderBy(g => g.Key).Select(g => (g.Select(q => q.lo).Aggregate(Vector3.Min), g.Select(q => q.hi).Aggregate(Vector3.Max))).ToList();
    }

    const float OpenWindow = 0.3f, LightsRound = 1f;

    static bool WalkedFirst(string key) => HulkLanding.Has(key) || key == GiantLanding.Key || key == RookeryLanding.Key;

    public static bool StraightSided(string key) => HulkLanding.Has(key);

    public static IEnumerable<(Vector3 at, float round, Vector3[] from, bool outside)> Windows(KitRecipe r, string key)
    {
        foreach (var s in r.storeys)
            foreach (var (at, size, look) in s.windows)
                yield return WalkedFirst(key)
                    ? (at, size > LightsRound ? OpenWindow : size, new[] { (s.lo + s.hi) * 0.5f }, false)
                    : (at, look == null ? Mathf.Min(OpenWindow, size * 0.45f) : size, s.faces ? Inward(s, at) : new[] { (s.lo + s.hi) * 0.5f }, !s.Holds(new Vector3(at.x, s.lo.y, at.z)));
    }

    static Vector3[] Inward(KitStorey s, Vector3 at)
    {
        var quarter = (s.hi - s.lo) * 0.25f;
        float side = Mathf.Min(at.x - s.lo.x, s.hi.x - at.x), end = Mathf.Min(at.z - s.lo.z, s.hi.z - at.z);
        float x = Mathf.Clamp(at.x, s.lo.x + quarter.x, s.hi.x - quarter.x), z = Mathf.Clamp(at.z, s.lo.z + quarter.z, s.hi.z - quarter.z);
        float y = (s.lo.y + s.hi.y) * 0.5f;
        return new[] { new Vector3(side < end ? x : at.x, y, side < end ? at.z : z), new Vector3(x, y, z) };
    }

    public static IEnumerable<(string name, Vector2[] line, float half)> Ways(SettlementPlan plan) => PlaceList.Find(plan.key).Ways;

    public static IEnumerable<(string name, Vector3[] line, float half)> Heights(string key, SettlementPlan plan, Func<float, float, float> ground)
    {
        if (key == HulkLanding.Key) return HulkLanding.Plan.ways.Select(w => (w.name, w.line.Select((p, i) => new Vector3(p.x, w.up[Mathf.Min(i, w.up.Length - 1)], p.y)).ToArray(), w.half));
        if (key == RookeryLanding.Key) return RookeryLanding.Plan.ways.Select(w => (w.name, w.line, w.halves.Min()));
        if (key == GiantLanding.Key) return GiantLandingGround.Plan.ways.Where(w => w.kind != GiantWay.Door).Select(w => (w.name, w.line.Select(p => new Vector3(p.x, ground(p.x, p.y), p.y)).ToArray(), w.half));
        if (HulkLanding.Has(key) || key == ConeLanding.Key || key == SaltQuarter.Key) return Array.Empty<(string, Vector3[], float)>();
        return Ways(plan).Select(w => (w.name, w.line.Select(p => new Vector3(p.x, ground(p.x, p.y), p.y)).ToArray(), w.half));
    }
}
