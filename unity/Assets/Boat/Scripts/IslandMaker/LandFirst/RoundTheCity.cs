using System.Collections.Generic;
using UnityEngine;

// An island settled round a great city that was planned land first (#1794): the city's ground and streets lie there already, so its sites are placed clear of it, their works done, and their paths begin at the nearest end of its streets or at a beach and never run through it. Today's order, sites and paths first and the city over them, is IslandMaker's own.
public static class RoundTheCity
{
    public const float Clear = 14f;

    public static IslandSites Settled(IslandShape shape, CityOrder order)
    {
        var first = FirstIslands.Laid(shape, order);
        if (first == null) return null;
        var city = first.plan;
        shape.worn = first.ground;
        shape.lived = first.lived;
        shape.beds = first.beds;
        var sites = SitePlanner.Plan(shape, SiteGrant.City, city);
        sites.order = order;
        var streets = Streets(city);
        sites.sites.RemoveAll(s => s.type.work != SiteWork.City && (In(city, streets, s.at, s.type.radius) || city.lashed && s.type.kind == SiteKind.Underground));
        return IslandCheck.WhileItsStreetsStand(shape, () => Settled(shape, first, sites));
    }

    static IslandSites Settled(IslandShape shape, LaidFirst first, IslandSites sites)
    {
        var city = first.plan;
        IslandMaker.Work(shape, sites);
        shape.works.AddRange(first.works);
        var streets = city.ships != null ? new List<Way>() : city.streets.ConvertAll(s => s.way);
        shape.ways.AddRange(streets);
        IslandMaker.Trodden(shape, sites);
        shape.ways.RemoveAll(w => streets.Contains(w) || Through(city, w));
        sites.city = city;
        return sites;
    }

    static List<(Way way, LineBox box)> Streets(CityPlan city) => city.streets.ConvertAll(s => (s.way, new LineBox(s.way.points)));

    public static bool In(CityPlan city, Vector2 at, float past) => In(city, Streets(city), at, past);

    static bool In(CityPlan city, List<(Way way, LineBox box)> streets, Vector2 at, float past)
    {
        foreach (var p in city.plots)
            if ((p.at - at).magnitude < past + Clear + 0.5f * Mathf.Max(p.width, p.depth)) return true;
        foreach (var (way, box) in streets)
            if (!box.Beyond(at, past + way.halfWidth) && way.Nearest(at, out _) < past + way.halfWidth) return true;
        return false;
    }

    static bool Through(CityPlan city, Way way)
    {
        foreach (var q in way.points)
        {
            var at = new Vector2(q.x, q.z);
            foreach (var p in city.plots)
            {
                var off = at - p.at;
                if (Mathf.Abs(Vector2.Dot(off, p.front)) < p.depth * 0.5f + way.halfWidth && Mathf.Abs(Vector2.Dot(off, p.Side)) < p.width * 0.5f + way.halfWidth) return true;
            }
        }
        return false;
    }
}
