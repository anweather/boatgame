using System.Collections.Generic;
using UnityEngine;

// A city's names and signs (C30): each street by its kind's word, a short one by the street it joins, its quarters, and the signs at the quay, the corners, the gates and the shops.
public static class CityWords
{
    public const float NameLeast = 20f;

    public static void NameAll(CityWork w)
    {
        var plan = w.plan;
        int salt = 600;
        var order = new List<CityStreet>(plan.streets);
        order.Sort((a, b) => b.Length.CompareTo(a.Length));
        foreach (var s in order)
        {
            if (s.name != null || s.Length < NameLeast) continue;
            s.name = w.Name(salt++, Word(w, s));
        }
        foreach (var s in order)
        {
            if (s.name != null) continue;
            CityStreet best = null;
            foreach (var o in plan.streets)
                if (o != s && o.name != null && !o.borrowed && (best == null || o.Length > best.Length) && (o.way.Nearest(CityStreetEnds.End(s, true), out _) <= o.way.halfWidth + s.way.halfWidth + CityRoads.JoinWithin || o.way.Nearest(CityStreetEnds.End(s, false), out _) <= o.way.halfWidth + s.way.halfWidth + CityRoads.JoinWithin)) best = o;
            if (best != null)
            {
                s.name = best.name;
                s.borrowed = true;
            }
            else s.name = w.Name(salt++, Word(w, s));
        }
    }

    static string Word(CityWork w, CityStreet s) => s.kind switch
    {
        CityStreetKind.Main => s.rank == RoadRank.Major ? "Street" : "Way",
        CityStreetKind.Street => "Street",
        CityStreetKind.Lane => "Lane",
        CityStreetKind.Stair => "Stair",
        CityStreetKind.Dike => "Dike",
        CityStreetKind.Spine => "Spine",
        CityStreetKind.Rib => "Rib",
        CityStreetKind.Girth => "Girth",
        CityStreetKind.Walkway => w.afloat ? "Gangway" : "Walk",
        CityStreetKind.Bridge => "Bridge",
        CityStreetKind.Gallery => "Gallery",
        _ => "Terrace",
    };

    public static bool Signed(CityStreet s) => s.rank != RoadRank.Lane;

    internal static void Quarters(CityWork w)
    {
        var plan = w.plan;
        var words = w.theme.quarterWords;
        Vector2 Mean(System.Predicate<CityPlot> which, Vector2 none)
        {
            var sum = Vector2.zero;
            int n = 0;
            foreach (var p in plan.plots)
                if (which(p))
                {
                    sum += p.at;
                    n++;
                }
            return n == 0 ? none : sum / n;
        }
        plan.quarters.Add(new CityQuarter { kind = "market", at = plan.market, name = w.Name(40, words[0]) });
        plan.quarters.Add(new CityQuarter { kind = "harbour", at = plan.quay, name = w.Name(41, words[1]) });
        plan.quarters.Add(new CityQuarter { kind = "poor", at = Mean(p => p.standing == Standing.Low, plan.quay), name = w.Name(42, words[2]) });
        plan.quarters.Add(new CityQuarter { kind = "high", at = Mean(p => p.standing == Standing.High, plan.centre), name = w.Name(43, words[3]) });
        plan.quarters.Add(new CityQuarter { kind = "works", at = Mean(p => p.type.zone == CityZone.Craft, plan.centre), name = w.Name(44, words[4]) });
        plan.quarters.Add(new CityQuarter { kind = "fields", at = plan.centre - (plan.quay - plan.centre).normalized * plan.radius * 0.8f, name = w.Name(45, words[5]) });
        foreach (var p in plan.plots)
        {
            CityQuarter best = null;
            foreach (var q in plan.quarters)
                if (best == null || (q.at - p.at).sqrMagnitude < (best.at - p.at).sqrMagnitude) best = q;
            p.quarter = best.name;
        }
        foreach (var p in plan.open) p.quarter = QuarterOf(plan, p.at);
        foreach (var a in plan.areas)
            if (a.kind == CityOpen.Green) a.quarter = QuarterOf(plan, a.at);
    }

    static string QuarterOf(CityPlan plan, Vector2 at)
    {
        CityQuarter best = null;
        foreach (var q in plan.quarters)
            if (best == null || (q.at - at).sqrMagnitude < (best.at - at).sqrMagnitude) best = q;
        return best?.name;
    }

    internal static void GateSigns(CityWork w)
    {
        var plan = w.plan;
        foreach (var g in plan.wall.gates)
            if (g.street.rank == RoadRank.Major) plan.signs.Add(new CitySign { on = "gate", at = g.at, facing = g.outward, words = plan.name, picture = w.theme.mark });
    }

    internal static void Sign(CityWork w)
    {
        var plan = w.plan;
        plan.signs.Add(new CitySign { on = "quay", at = plan.quay, facing = plan.seaward, words = plan.name, picture = w.theme.mark });
        foreach (var s in plan.streets)
            if (s.name != null && !s.borrowed && Signed(s))
            {
                plan.signs.Add(new CitySign { on = "street corner", at = CityStreetEnds.End(s, true), facing = Vector2.up, words = s.name });
                plan.signs.Add(new CitySign { on = "street corner", at = CityStreetEnds.End(s, false), facing = Vector2.up, words = s.name });
            }
        foreach (var p in plan.plots)
            if (p.type.role == BuildingRole.Shop) plan.signs.Add(new CitySign { on = p.type.name, at = p.at + p.front * (p.depth * 0.5f), facing = p.front, words = p.name, picture = p.type.sign });
        if (plan.great != null) plan.signs.Add(new CitySign { on = plan.great.type.name, at = plan.great.at + plan.great.front * (plan.great.depth * 0.5f), facing = plan.great.front, picture = w.theme.mark });
    }
}
