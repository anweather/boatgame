using System.Collections.Generic;
using UnityEngine;

// Which great city each island's people look to, and how much they take after it (C30): an island belongs to the nearest city across the sea and the world's wrap, or, within 8 km of a sea lane, to the nearer end of the lane, and an archipelago belongs whole to the city its main island belongs to; its distance share is its distance to its city over how far from that city, on the same bearing, the next city's region begins. By the share a town takes its city's street plan (under 0.35), its house's shape (under 0.55), its roof (under 0.75) and its colour and mark (to the edge); where the two nearest cities are within a fifth of each other it takes the plan of the nearer and the roof of the farther. Its materials are always its own biome's.
public sealed class CityTraits
{
    public CityTheme plan, house, roof, colour, mark;

    public string Line()
    {
        var parts = new List<string>();
        if (plan != null) parts.Add("plan " + plan.id);
        if (house != null) parts.Add("house " + house.id);
        if (roof != null) parts.Add("roof " + roof.id);
        if (colour != null) parts.Add("colour " + colour.id);
        if (mark != null) parts.Add("mark " + mark.id);
        return parts.Count == 0 ? "its own" : string.Join(", ", parts);
    }
}

public sealed class Region
{
    public int key, city, other = -1;
    public Vector2 centre;
    public float d, D, share;
    public bool byLane, byArchipelago, edge;
    public CityTraits traits = new();
}

public sealed class CityRegions
{
    public const float LaneKm = 8f, PlanBelow = 0.35f, HouseBelow = 0.55f, RoofBelow = 0.75f, EdgeWithin = 1.2f;

    public readonly List<int> cityKeys = new();
    public readonly List<Vector2> cityAt = new();
    public readonly List<CityTheme> cityThemes = new();
    public readonly Dictionary<int, Region> byKey = new();
    public readonly List<Region> all = new();

    public static CityRegions Make(WorldSites ws, IList<PlacedIsland> placed)
    {
        var r = new CityRegions();
        foreach (var key in ws.cityKeys)
        {
            r.cityKeys.Add(key);
            r.cityAt.Add(ws.CentreOf(key));
            r.cityThemes.Add(ws.ThemeOf(key));
        }
        var lanes = new List<(int a, int b)>();
        foreach (var lane in ws.lanes)
        {
            int a = r.cityAt.FindIndex(c => (c - lane.a).sqrMagnitude < 1f), b = r.cityAt.FindIndex(c => (c - lane.b).sqrMagnitude < 1f);
            if (a >= 0 && b >= 0) lanes.Add((a, b));
        }
        var mains = new Dictionary<(int, int), PlacedIsland>();
        foreach (var p in placed)
            if (p.sea == Seascape.Archipelago && (!mains.TryGetValue((p.i, p.j), out var m) || p.k < m.k)) mains[(p.i, p.j)] = p;
        var own = new Dictionary<int, Region>();
        foreach (var p in placed)
        {
            var region = r.Of(p.key, p.centre, lanes);
            own[p.key] = region;
        }
        foreach (var p in placed)
        {
            var region = own[p.key];
            if (p.sea == Seascape.Archipelago && mains.TryGetValue((p.i, p.j), out var main) && main != p && r.cityKeys.IndexOf(p.key) < 0)
            {
                var head = own[main.key];
                if (head.city != region.city)
                {
                    region = r.Toward(p.key, p.centre, head.city);
                    region.byArchipelago = true;
                }
            }
            r.Traits(region);
            r.byKey[p.key] = region;
            r.all.Add(region);
        }
        return r;
    }

    public Region At(Vector2 centre, int key, WorldSites ws)
    {
        var lanes = new List<(int a, int b)>();
        foreach (var lane in ws.lanes)
        {
            int a = cityAt.FindIndex(c => (c - lane.a).sqrMagnitude < 1f), b = cityAt.FindIndex(c => (c - lane.b).sqrMagnitude < 1f);
            if (a >= 0 && b >= 0) lanes.Add((a, b));
        }
        var region = Of(key, centre, lanes);
        Traits(region);
        return region;
    }

    Region Of(int key, Vector2 at, List<(int a, int b)> lanes)
    {
        int self = cityKeys.IndexOf(key);
        if (self >= 0) return Toward(key, at, self);
        int nearest = 0;
        for (int c = 1; c < cityAt.Count; c++)
            if (World.Distance(at, cityAt[c]) < World.Distance(at, cityAt[nearest])) nearest = c;
        float laneBest = LaneKm * 1000f;
        int byLane = -1;
        foreach (var (a, b) in lanes)
        {
            var pa = cityAt[a];
            var pb = World.Near(cityAt[b], pa);
            var q = World.Near(at, pa);
            var ab = pb - pa;
            float t = Mathf.Clamp01(Vector2.Dot(q - pa, ab) / Mathf.Max(ab.sqrMagnitude, 1f));
            float off = (pa + ab * t - q).magnitude;
            if (off >= laneBest) continue;
            laneBest = off;
            byLane = World.Distance(at, cityAt[a]) <= World.Distance(at, cityAt[b]) ? a : b;
        }
        var region = Toward(key, at, byLane >= 0 ? byLane : nearest);
        region.byLane = byLane >= 0 && byLane != nearest;
        return region;
    }

    Region Toward(int key, Vector2 at, int city)
    {
        var region = new Region { key = key, centre = at, city = city };
        var from = cityAt[city];
        var toward = World.Offset(from, at);
        region.d = toward.magnitude;
        float D = float.MaxValue, half = float.MaxValue;
        var u = region.d > 1f ? toward / region.d : Vector2.zero;
        float second = float.MaxValue;
        for (int c = 0; c < cityAt.Count; c++)
        {
            if (c == city) continue;
            var w = World.Offset(from, cityAt[c]);
            half = Mathf.Min(half, w.magnitude * 0.5f);
            float along = 2f * Vector2.Dot(u, w);
            if (along > 1e-3f) D = Mathf.Min(D, w.sqrMagnitude / along);
            float there = World.Distance(at, cityAt[c]);
            if (there < second)
            {
                second = there;
                region.other = c;
            }
        }
        if (D == float.MaxValue) D = half == float.MaxValue ? Mathf.Max(region.d, 1f) : Mathf.Max(region.d, half);
        region.D = Mathf.Max(D, 1f);
        region.share = Mathf.Clamp01(region.d / region.D);
        region.edge = region.d > 1f && region.other >= 0 && second <= region.d * EdgeWithin;
        return region;
    }

    void Traits(Region region)
    {
        var mine = cityThemes[region.city];
        var t = region.traits;
        t.plan = t.house = t.roof = null;
        t.colour = t.mark = mine;
        if (region.edge)
        {
            t.plan = mine;
            t.roof = cityThemes[region.other];
            return;
        }
        if (region.share < PlanBelow) t.plan = mine;
        if (region.share < HouseBelow) t.house = mine;
        if (region.share < RoofBelow) t.roof = mine;
    }
}
