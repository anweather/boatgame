// The island tool's `meets [seed:which ...] [--png <folder> <tag>] [--at x,y ...] [--across m] [--whole]` (C97): lays each city and prints where its main roads meet (CityMeetings.Find): each meeting's place from the market, its arms and their bearings, the narrowest angle between two arms, whether a place holds it (the market or a named place, and its use), and the road left on the ground within AreaReach of it (a street's ribbon or a small square of the streets' own surface, not on the market or a place); then every place and its size, the wall's gates, the houses and poor houses, the spurs (and those laid to a road's nearest point), what is absent and the furniture in the places; with --png a picture 100 m across (or --across) round each meeting (or each --at, from the market), or with --whole the city 100 m past its radius round the market at a metre a pixel, the streets by rank, the small squares cyan, the market and the places orange, the furniture white.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public static class MeetsTool
{
    public const float AreaReach = 20f, Sample = 0.5f, Across = 100f, PerPixel = 0.25f, WholeMargin = 100f, WholePerPixel = 1f;

    public static readonly (int seed, string which)[] Cities = { (13, "bone"), (1, "bone") };

    public static int Run(string[] args)
    {
        var chosen = new List<(int, string)>();
        string folder = null, tag = null;
        bool whole = false;
        float across = Across;
        var spots = new List<Vector2>();
        for (int k = 1; k < args.Length; k++)
        {
            if (args[k] == "--png") { folder = args[++k]; tag = args[++k]; continue; }
            if (args[k] == "--whole") { whole = true; continue; }
            if (args[k] == "--across") { across = float.Parse(args[++k], System.Globalization.CultureInfo.InvariantCulture); continue; }
            if (args[k] == "--at") { var xy = args[++k].Split(','); spots.Add(new Vector2(float.Parse(xy[0], System.Globalization.CultureInfo.InvariantCulture), float.Parse(xy[1], System.Globalization.CultureInfo.InvariantCulture))); continue; }
            chosen.Add((int.Parse(args[k].Split(':')[0]), args[k].Split(':')[1]));
        }
        if (chosen.Count == 0) chosen.AddRange(Cities);
        foreach (var (seed, which) in chosen)
        {
            var (_, shape, sites, _) = CityTool.Settled(seed, which);
            var plan = sites.city;
            if (plan == null) { Console.WriteLine($"seed {seed} has no {which} city"); continue; }
            var meetings = CityMeetings.Find(plan);
            Console.WriteLine($"## {plan.name} ({plan.theme.id}, seed {seed}; places from its market at {plan.market.x:0}, {plan.market.y:0}): {CityMeetings.Majors(plan).Count} major roads, {CityMeetings.Majors(plan).Sum(s => s.Length):0} m, {plan.plots.Count} plots, {plan.plots.Count(PlotsTool.Housing)} homes");
            if (plan.places != null) { Console.WriteLine($"laid: {plan.places}"); foreach (var l in plan.places.lines) Console.WriteLine($"  place: {l}"); }
            int n = 0, placed = 0, sharp = 0;
            float sharpArea = 0f, allArea = 0f;
            foreach (var m in meetings)
            {
                n++;
                bool isPlace = m.atMarket || m.place != null;
                if (isPlace) placed++;
                float area = WedgeArea(plan, m);
                allArea += area;
                if (m.degrees < CityMeetings.SquareLeast) { sharp++; sharpArea += area; }
                string what = m.atMarket ? "the market" : m.place != null ? $"{m.place.name} ({m.place.use}, {m.place.radius:0.0} m)" : "no place";
                Console.WriteLine($"  {n}. at {m.at.x - plan.market.x:0},{m.at.y - plan.market.y:0}: {m.arms.Count} arms ({string.Join(", ", m.arms.Select(a => $"{a.street.name ?? a.street.kind.ToString()} {Mathf.Repeat(a.bearing, 360f):0}"))}), narrowest {m.degrees:0} degrees, {what}; road in its wedges under {CityMeetings.SquareLeast:0} degrees not on a place {area:0} m2");
            }
            Console.WriteLine($"meetings {n}, a place {placed}, under {CityMeetings.SquareLeast:0} degrees {sharp}; road in their wedges under {CityMeetings.SquareLeast:0} degrees (between two arms, out to where their edges part) not on a place or the market: {sharpArea:0} m2");
            Console.WriteLine($"angles: {string.Join(" ", meetings.Select(m => $"{m.degrees:0}"))}");
            var places = plan.areas.Where(CityPlaces.IsPlace).ToList();
            if (plan.wall != null) Console.WriteLine($"gates {plan.wall.gates.Count}: {string.Join("; ", plan.wall.gates.Select(g => $"at {g.at.x - plan.market.x:0},{g.at.y - plan.market.y:0} {string.Join("/", g.streets.Select(s => $"{s.name ?? s.kind.ToString()} {s.rank}"))}"))}");
            Console.WriteLine($"places {places.Count}: {string.Join("; ", places.Select(p => $"{p.name} ({p.use}) {p.radius:0.0} m at {p.at.x - plan.market.x:0},{p.at.y - plan.market.y:0}"))}");
            Console.WriteLine($"houses {plan.plots.Count(p => p.type.role == BuildingRole.House)}, poor houses {plan.plots.Count(p => p.type.role == BuildingRole.PoorHouse)}, homes {plan.plots.Count(PlotsTool.Housing)} (wanted {plan.housesWanted}, poor {plan.poorWanted})");
            Console.WriteLine($"spurs {plan.spurs}, of them to a major road's nearest point {plan.nearestSpurs}; joins laid again off a sharp meeting {plan.unforked}");
            Console.WriteLine($"absent: {(plan.absent.Count == 0 ? "none" : string.Join("; ", plan.absent))}");
            Console.WriteLine($"furniture in the places: {string.Join(", ", places.SelectMany(p => plan.furniture.Where(f => (f.at - p.at).magnitude <= p.radius + 0.5f)).GroupBy(f => f.kind).Select(g => $"{g.Key} {g.Count()}"))}");
            if (folder == null) continue;
            Directory.CreateDirectory(folder);
            if (whole)
            {
                Draw(shape, plan, plan.market, 2f * plan.radius + WholeMargin, WholePerPixel).Save(Path.Combine(folder, $"{plan.theme.id}-seed{seed}-whole-{tag}.png"));
                continue;
            }
            var at = spots.Count > 0 ? spots.Select(s => plan.market + s).ToList() : meetings.Select(m => m.at).ToList();
            for (int k = 0; k < at.Count; k++)
                Draw(shape, plan, at[k], across, PerPixel * across / Across).Save(Path.Combine(folder, $"{plan.theme.id}-seed{seed}-{k + 1}-{tag}.png"));
        }
        return 0;
    }

    static bool InPlace(CityPlan plan, Vector2 p) => (p - plan.market).magnitude <= plan.marketRadius || CityPlaces.PlaceAt(plan, p) != null;

    static bool InJoint(CityPlan plan, Vector2 p) => plan.areas.Exists(a => (a.kind == CityJoins.Joint || a.kind == CityJoins.LaneJoint) && (a.at - p).magnitude <= a.radius);

    static CityStreet OnStreet(CityPlan plan, List<CityStreet> near, Vector2 p)
    {
        CityStreet best = null;
        foreach (var s in near)
            if (s.way.Nearest(p, out _) <= s.way.halfWidth && (best == null || s.rank < best.rank)) best = s;
        return best;
    }

    static List<CityStreet> Near(CityPlan plan, Vector2 at, float reach) => plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && s.way.points.Count > 1 && s.way.Nearest(at, out _) <= reach + s.way.halfWidth);

    public static float WedgeArea(CityPlan plan, CityMeetings.Meeting m)
    {
        float area = 0f;
        for (int k = 0; k < m.arms.Count; k++)
        {
            var a = m.arms[k];
            var b = m.arms[(k + 1) % m.arms.Count];
            float gap = Mathf.Repeat(b.bearing - a.bearing, 360f);
            if (gap >= CityMeetings.SquareLeast) continue;
            float reach = (a.street.way.halfWidth + b.street.way.halfWidth) / (2f * Mathf.Max(0.05f, Mathf.Sin(gap * 0.5f * Mathf.Deg2Rad)));
            var near = Near(plan, m.at, reach);
            for (float y = -reach; y <= reach; y += Sample)
                for (float x = -reach; x <= reach; x += Sample)
                {
                    if (x * x + y * y > reach * reach) continue;
                    if (Mathf.Repeat(Mathf.Atan2(y, x) * Mathf.Rad2Deg - a.bearing, 360f) > gap) continue;
                    var p = m.at + new Vector2(x, y);
                    if (InPlace(plan, p)) continue;
                    if (OnStreet(plan, near, p) != null || InJoint(plan, p)) area += Sample * Sample;
                }
        }
        return area;
    }

    public static float RoadArea(CityPlan plan, Vector2 at, float reach)
    {
        var near = Near(plan, at, reach);
        float area = 0f;
        for (float y = -reach; y <= reach; y += Sample)
            for (float x = -reach; x <= reach; x += Sample)
            {
                if (x * x + y * y > reach * reach) continue;
                var p = at + new Vector2(x, y);
                if (InPlace(plan, p)) continue;
                if (OnStreet(plan, near, p) != null || InJoint(plan, p)) area += Sample * Sample;
            }
        return area;
    }

    static Picture Draw(IslandShape shape, CityPlan plan, Vector2 at, float across, float perPixel)
    {
        int size = Mathf.RoundToInt(across / perPixel);
        var pic = new Picture(size, size);
        var corner = at - Vector2.one * (across * 0.5f);
        Vector2 World(int px, int py) => corner + new Vector2((px + 0.5f) * perPixel, (size - py - 0.5f) * perPixel);
        (int, int) Pixel(Vector2 p) => (Mathf.FloorToInt((p.x - corner.x) / perPixel), Mathf.FloorToInt(size - (p.y - corner.y) / perPixel));
        var near = Near(plan, at, across);
        var plots = plan.plots.Concat(plan.open).Where(p => (p.at - at).magnitude < across).ToList();
        for (int py = 0; py < size; py++)
            for (int px = 0; px < size; px++)
            {
                var w = World(px, py);
                (float r, float g, float b) c;
                var s = OnStreet(plan, near, w);
                if (InPlace(plan, w)) c = (0.93f, 0.62f, 0.3f);
                else if (InJoint(plan, w)) c = (0.45f, 0.8f, 0.85f);
                else if (s != null) c = s.rank == RoadRank.Major ? (0.3f, 0.3f, 0.33f) : s.rank == RoadRank.Minor ? (0.5f, 0.5f, 0.53f) : (0.7f, 0.68f, 0.62f);
                else if (plots.Exists(p => CityPlaces.RectOff(p.at, p.front, p.width, p.depth, w) <= 0f)) c = (0.6f, 0.4f, 0.33f);
                else
                {
                    float h = shape.Height(w);
                    c = h < 0f ? (0.2f, 0.4f, 0.65f) : (0.45f, 0.62f, 0.38f);
                }
                pic.Set(px, py, c.r, c.g, c.b);
            }
        foreach (var f in plan.furniture)
            if ((f.at - at).magnitude < across)
            {
                var (x, y) = Pixel(f.at);
                pic.Dot(x, y, 3, 1f, 1f, 1f);
            }
        return pic;
    }
}
