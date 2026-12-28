using System.Collections.Generic;
using UnityEngine;

// A house and the streets that run beside it (#1785): a levelled street lies on a bank of its own, up to some metres over the land, and a house used to ask only the land under its front wall, so one beside a high lane stood sunk to its eaves. The plan tells each plot the highest street by its walls (CityPlot.beside), one farther off counted lower as its bank falls; the floor is raised toward it as far as steps can lead down from the door (Raised), and a house that would still stand sunk is taken off where the city has homes to spare, else lifted by a longer flight (Lay). It tells each plot of a city that dresses its houses' long walls, too, which of them somebody on a street sees (CityPlot.seen).
[System.Flags]
public enum PlotSides
{
    None = 0,
    Left = 1,
    Right = 2,
    Back = 4
}

public static class CityBeside
{
    public const float Within = 6f, Falls = 0.25f, Over = 0.7f, Up = 1.9f, UpLifted = 3.6f, UpWithoutSteps = 0.3f, Buried = 1.6f, Every = 0.5f, SightEvery = 4f, SightTo = 45f, SightOff = 0.4f;

    public static float Raised(CityPlot p, float floor, float before, bool steps) => Mathf.Max(floor, Mathf.Min(Mathf.Max(p.beside, p.floor) - Over, before + (!steps ? UpWithoutSteps : p.lifted ? UpLifted : Up)));

    internal static void Lay(CityWork w)
    {
        var plan = w.plan;
        var kit = KitBuildings.City(CityThemes.KitOf(plan.theme)?.id);
        bool steps = kit is { Stepped: true };
        var sunk = new List<(CityPlot plot, float by)>();
        foreach (var p in plan.plots)
        {
            p.beside = Highest(plan, p);
            if (!steps || p.type.floating || p.type.water) continue;
            float before = w.shape.Height(p.Building + p.front.normalized * (p.BuildingDepth * 0.5f)), by = p.beside - Raised(p, before, before, steps);
            if (by > Over + Buried) sunk.Add((p, by));
        }
        sunk.Sort((a, b) => b.by.CompareTo(a.by));
        foreach (var (p, _) in sunk)
        {
            float before = w.shape.Height(p.Building + p.front.normalized * (p.BuildingDepth * 0.5f));
            bool deep = steps && p.beside - before > UpLifted + Over + Buried && plan.Houses > plan.housesWanted && !plan.theme.Needed(p.type);
            if (kit.dress == null || !deep && !Spared(plan, p))
            {
                p.lifted = true;
                continue;
            }
            if (p.type.role == BuildingRole.PoorHouse) plan.poorWanted--;
            w.Unplace(p);
            plan.gave.Add($"a {p.type.name} taken off from under a street");
        }
        if (kit?.sides != null) Seen(plan);
    }

    static bool Spared(CityPlan plan, CityPlot p)
    {
        if (plan.theme.Needed(p.type) || p.type.role == BuildingRole.PoorHouse || p.street is { main: true }) return false;
        if (!CityPlans.Home(p)) return true;
        return plan.Rules.mostHouseholds <= 1 && plan.Houses > plan.housesWanted;
    }

    public static PlotSides Mirrored(PlotSides s) => (s & PlotSides.Back) | ((s & PlotSides.Left) != 0 ? PlotSides.Right : PlotSides.None) | ((s & PlotSides.Right) != 0 ? PlotSides.Left : PlotSides.None);

    static void Seen(CityPlan plan)
    {
        var stood = new List<Vector2>();
        foreach (var s in plan.streets)
            for (int i = 1; i < s.way.points.Count; i++)
            {
                Vector3 a = s.way.points[i - 1], b = s.way.points[i];
                float step = SightEvery / Mathf.Max(SightEvery, (b - a).magnitude);
                for (float t = 0f; t <= 1f; t += step) stood.Add(new Vector2(Mathf.Lerp(a.x, b.x, t), Mathf.Lerp(a.z, b.z, t)));
            }
        foreach (var p in plan.plots)
        {
            Vector2 front = p.front.normalized, side = new(front.y, -front.x);
            var round = plan.plots.FindAll(o => o != p && (o.Building - p.Building).magnitude < SightTo + 20f);
            var eyes = stood.FindAll(q => (q - p.Building).magnitude < SightTo);
            p.seen = PlotSides.None;
            if (FromAStreet(p, side, front, p.BuildingWidth, p.BuildingDepth, eyes, round)) p.seen |= PlotSides.Left;
            if (FromAStreet(p, -side, front, p.BuildingWidth, p.BuildingDepth, eyes, round)) p.seen |= PlotSides.Right;
            if (FromAStreet(p, -front, side, p.BuildingDepth, p.BuildingWidth, eyes, round)) p.seen |= PlotSides.Back;
        }
    }

    static bool FromAStreet(CityPlot p, Vector2 outward, Vector2 along, float deep, float long_, List<Vector2> eyes, List<CityPlot> round)
    {
        foreach (float at in new[] { -0.3f, 0f, 0.3f })
        {
            var from = p.Building + outward * (deep * 0.5f + SightOff) + along * (long_ * at);
            foreach (var eye in eyes)
                if (Vector2.Dot(eye - from, outward) > 0.25f * (eye - from).magnitude && !round.Exists(o => Between(o, from, eye))) return true;
        }
        return false;
    }

    static bool Between(CityPlot o, Vector2 a, Vector2 b)
    {
        Vector2 front = o.front.normalized, side = new(front.y, -front.x), from = a - o.Building, way = b - a;
        float enter = 0f, leave = 1f;
        return Slab(Vector2.Dot(from, side), Vector2.Dot(way, side), o.BuildingWidth * 0.5f, ref enter, ref leave) && Slab(Vector2.Dot(from, front), Vector2.Dot(way, front), o.BuildingDepth * 0.5f, ref enter, ref leave);
    }

    static bool Slab(float from, float way, float half, ref float enter, ref float leave)
    {
        if (Mathf.Abs(way) < 1e-5f) return Mathf.Abs(from) < half;
        float a = (-half - from) / way, b = (half - from) / way;
        enter = Mathf.Max(enter, Mathf.Min(a, b));
        leave = Mathf.Min(leave, Mathf.Max(a, b));
        return enter < leave;
    }

    public static float Highest(CityPlan plan, CityPlot p)
    {
        float most = float.MinValue;
        foreach (var s in plan.streets)
        {
            if (!s.level || s.kind == CityStreetKind.Bridge) continue;
            float round = s.way.halfWidth + Within + (p.BuildingWidth + p.BuildingDepth) * 0.5f;
            var line = s.way.points;
            for (int i = 1; i < line.Count; i++)
                if (Mathf.Max(line[i - 1].y, line[i].y) > most && Off(line[i - 1], line[i], p.Building) <= round) most = Mathf.Max(most, Along(p, line[i - 1], line[i], s.way.halfWidth));
        }
        return most;
    }

    static float Along(CityPlot p, Vector3 a, Vector3 b, float half)
    {
        float most = float.MinValue, step = Every / Mathf.Max(Every, (b - a).magnitude);
        Vector2 front = p.front.normalized, side = new(front.y, -front.x);
        for (float t = 0f; t <= 1f; t += step)
        {
            var q = Vector3.Lerp(a, b, t);
            var to = new Vector2(q.x, q.z) - p.Building;
            float x = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(to, side)) - p.BuildingWidth * 0.5f), z = Mathf.Max(0f, Mathf.Abs(Vector2.Dot(to, front)) - p.BuildingDepth * 0.5f), away = Mathf.Sqrt(x * x + z * z) - half;
            if (away < Within) most = Mathf.Max(most, q.y - Falls * Mathf.Max(0f, away));
        }
        return most;
    }

    static float Off(Vector3 a, Vector3 b, Vector2 at)
    {
        Vector2 from = new(a.x, a.z), along = new Vector2(b.x, b.z) - from;
        float t = Mathf.Clamp01(Vector2.Dot(at - from, along) / Mathf.Max(1e-4f, along.sqrMagnitude));
        return (from + along * t - at).magnitude;
    }
}
