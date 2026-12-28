using System.Collections.Generic;
using UnityEngine;

// A city's buildings and stairs on the ground as its street beds cut it (C124): a building over its door or on a cut face set down to its street, a floor raised to a door that would stand in a bank, a stair carried on or cut back where it no longer meets the ground.
public static class CityOnTheBeds
{
    public const int SetDownRounds = 4;
    public const float FootMoves = 1f, CornerOff = 0.25f, ByAShelf = 16f, MostPadFill = 5f;

    internal static void StairsOnTheGroundAsLaid(CityWork w)
    {
        var plan = w.plan;
        foreach (var t in plan.stairs)
        {
            var end = t.street.way.points[t.street.way.points.Count - 1];
            if (t.square != null) t.foot = new Vector3(t.foot.x, end.y, t.foot.z);
            else
            {
                t.top = new Vector3(t.top.x, end.y, t.top.z);
                float under = w.shape.Height(new Vector2(t.foot.x, t.foot.z));
                if (Mathf.Abs(under - t.foot.y) < FootMoves) t.foot = new Vector3(t.foot.x, under, t.foot.z);
            }
        }
        foreach (var t in TerraceStairFit.Unfit(plan, w.shape.Height))
        {
            plan.stairs.Remove(t);
            var c = t.square != null ? null : TerraceAlong.Search(plan, t, w.shape.Height, out _);
            if (c != null && CarriedAlong(w, t, c)) plan.stairs.Add(c.stair);
            else plan.cutBack.Add(t);
        }
        foreach (var t in plan.cutBack)
            if (t.square == null) CityLandings.LandingToTheQuay(w, t);
    }

    static bool CarriedAlong(CityWork w, CityStair t, TerraceAlong.Carried c)
    {
        var plan = w.plan;
        var s = t.street;
        var bed = w.shape.beds.Carry(s, c.line);
        if (!TerraceStairFit.Fits(plan, c.stair, w.shape.Height))
        {
            w.shape.beds.Uncarry(bed);
            return false;
        }
        var end = new Vector2(t.top.x, t.top.z);
        var top = new Vector2(c.stair.top.x, c.stair.top.z);
        s.way.points.AddRange(c.line);
        s.way.Seal();
        c.stair.carriedFrom = t.top;
        foreach (var g in plan.signs)
            if (g.words == s.name && (g.at - end).magnitude < 0.01f) g.at = top;
        for (int k = 0; k < plan.quayLandings.Count; k++)
            if ((plan.quayLandings[k] - end).magnitude < StreetBedLaying.LandingOn) plan.quayLandings[k] = top;
        return true;
    }

    internal static void OnTheBeds(CityWork w)
    {
        var (shape, plan) = (w.shape, w.plan);
        if (plan.theme.afloat || shape.beds.Count == 0) return;
        float line = CityShore.Line(shape, plan);
        SetDown(shape, plan, line);
        var was = new List<CityPlot>(plan.plots);
        plan.offTheBeds = CityRehoused.OffCliffsAtTheEnd(w);
        foreach (var p in plan.plots.ToArray())
            if (!p.type.floating && CityPlotRules.OffItsGround(shape, p) && !Kept(shape, plan, p, line))
            {
                w.Unplace(p);
                plan.offTheBeds++;
                plan.gave.Add($"a {p.type.name} taken off a street bed's cut face");
            }
        CityRehoused.FrontsBuiltAgain(w, was);
        if (plan.Rules.Squares) CityStandings.PoorAgain(w);
        foreach (var p in plan.plots)
            if (!was.Contains(p) && !p.type.floating && !p.type.water && OnAShelf(plan, p, out float top)) shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, top, true);
            else if (!was.Contains(p) && !p.type.floating && OverItsDoor(shape, plan, p) && DoorHeight(shape, plan, p, out float door))
            {
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, door);
                plan.doorsSetDown++;
            }
        foreach (var p in plan.plots)
            if (!p.type.floating && !p.type.water && shape.beds.NearALevel(p.Building, LevelGround.BankReach)) p.floor = HighestUnder(shape, p, line);
        foreach (var p in plan.plots)
            if (!p.type.floating) p.floor = Mathf.Max(p.floor, line);
        DoorsRaised(shape, plan, line);
        EarthRuns.Along(shape, plan);
        foreach (var p in plan.plots.ToArray())
            if (!p.type.floating && CityPlotRules.OffItsGround(shape, p) && !Kept(shape, plan, p, line))
            {
                w.Unplace(p);
                plan.offTheBeds++;
                plan.gave.Add($"a {p.type.name} taken off a street's bank");
            }
    }

    static bool Kept(IslandShape shape, CityPlan plan, CityPlot p, float line)
    {
        if (!plan.theme.Needed(p.type)) return false;
        float top = Mathf.Max(line, DoorHeight(shape, plan, p, out float door) ? door : shape.Height(p.Building));
        shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, top, true);
        p.floor = Mathf.Max(top, HighestUnder(shape, p, line));
        return true;
    }

    static void SetDown(IslandShape shape, CityPlan plan, float line)
    {
        var setDown = new HashSet<CityPlot>();
        var doors = new HashSet<CityPlot>();
        foreach (var p in plan.plots)
            if (!p.type.floating && !p.type.water && OnAShelf(plan, p, out float top))
            {
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, top, true);
                setDown.Add(p);
            }
        for (int round = 0; round < SetDownRounds; round++)
        {
            int laid = 0;
            foreach (var p in plan.plots.FindAll(p => !p.type.floating && !OnAShelf(plan, p, out _) && (CityPlotRules.OnACliff(shape, p) || !doors.Contains(p) && OverItsDoor(shape, plan, p))))
            {
                float y;
                if (OverItsDoor(shape, plan, p))
                {
                    if (!DoorHeight(shape, plan, p, out y)) continue;
                    doors.Add(p);
                }
                else if (!StreetHeight(shape, p, out y)) continue;
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, y);
                setDown.Add(p);
                laid++;
            }
            if (laid == 0) break;
        }
        foreach (var p in plan.plots)
            if (!p.type.floating && !p.type.water && !OnAShelf(plan, p, out _) && (!setDown.Contains(p) || CityPlotRules.OnACliff(shape, p)) && Padded(shape, plan, p)) setDown.Add(p);
        foreach (var p in plan.plots)
            if (!p.type.floating && !OnAShelf(plan, p, out _) && OverItsDoor(shape, plan, p) && DoorHeight(shape, plan, p, out float door))
            {
                shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, door);
                doors.Add(p);
                setDown.Add(p);
            }
        plan.doorsSetDown = doors.Count;
        plan.setDown = setDown.Count;
        foreach (var p in setDown) p.floor = HighestUnder(shape, p, line);
    }

    internal static bool OutOfReach(IslandShape shape, CityPlan plan, CityPlot p)
    {
        if (shape.beds.Count == 0 || plan.Rules.doorStep <= 0f || !DoorHeight(shape, plan, p, out float y)) return false;
        float lowest = float.MaxValue;
        foreach (var q in p.Points(CityPlans.Cell, true)) lowest = Mathf.Min(lowest, shape.Height(q));
        return lowest - y > StreetBeds.Deepest;
    }

    static bool OnAShelf(CityPlan plan, CityPlot p, out float top)
    {
        top = 0f;
        float most = 0f;
        foreach (var a in plan.areas)
        {
            if (a.shelf == null || a.shelf.Off(p.Building) > p.BuildingWidth + p.BuildingDepth) continue;
            foreach (var q in p.Points(CityPlans.Cell, true))
                if (a.shelf.Off(q) is var off && off < most) (most, top) = (off, a.top);
        }
        return most < 0f;
    }

    static bool Padded(IslandShape shape, CityPlan plan, CityPlot p)
    {
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = shape.Height(q);
            (lowest, highest) = (Mathf.Min(lowest, h), Mathf.Max(highest, h));
        }
        if (!CityPlotRules.OnACliff(shape, p) && (highest - lowest <= CornerOff || !plan.areas.Exists(a => a.shelf != null && a.shelf.Off(p.Building) <= ByAShelf))) return false;
        if (!DoorHeight(shape, plan, p, out float y)) y = (lowest + highest) * 0.5f;
        if (highest - y > StreetBeds.Deepest || y - lowest > MostPadFill) return false;
        shape.beds.SetDown(p.Building, p.front, p.BuildingWidth, p.BuildingDepth, y, true);
        return true;
    }

    static float HighestUnder(IslandShape shape, CityPlot p, float line)
    {
        foreach (var q in p.Points(CityPlans.Cell, true)) line = Mathf.Max(line, shape.Height(q));
        return line;
    }

    static void DoorsRaised(IslandShape shape, CityPlan plan, float line)
    {
        plan.doorsRaised = 0;
        if (plan.Rules.doorStep <= 0f) return;
        foreach (var p in plan.plots)
        {
            if (!CityPlans.Home(p)) continue;
            p.floor = HighestUnder(shape, p, line);
            if (!DoorHeight(shape, plan, p, out float y) || y - p.floor <= plan.Rules.doorStep) continue;
            p.floor = y;
            plan.doorsRaised++;
        }
    }

    static bool OverItsDoor(IslandShape shape, CityPlan plan, CityPlot p)
    {
        if (plan.Rules.doorStep <= 0f || !CityPlans.Home(p) || !DoorHeight(shape, plan, p, out float y)) return false;
        float lowest = float.MaxValue, highest = float.MinValue;
        foreach (var q in p.Points(CityPlans.Cell, true))
        {
            float h = shape.Height(q);
            lowest = Mathf.Min(lowest, h);
            highest = Mathf.Max(highest, h);
        }
        return highest - y > plan.Rules.doorStep && lowest - y <= StreetBeds.Deepest;
    }

    public static bool DoorHeight(IslandShape shape, CityPlan plan, CityPlot p, out float y)
    {
        y = 0f;
        var face = CityPlotRules.Face(p);
        float best = float.MaxValue;
        foreach (var b in shape.beds.All)
            for (int k = 0; k < b.Segments; k++)
            {
                b.Nearest(k, face, out float off, out float at);
                if (off < best) { best = off; y = at; }
            }
        foreach (var a in plan.areas)
            if (LevelPlaces.Set(a) && (face - a.at).magnitude - a.radius < best)
            {
                best = (face - a.at).magnitude - a.radius;
                y = a.top;
            }
        return best <= plan.Rules.buildingLine + StreetBeds.Shoulder;
    }

    static bool StreetHeight(IslandShape shape, CityPlot p, out float y)
    {
        y = 0f;
        var door = p.Building + p.front * (p.BuildingDepth * 0.5f);
        float best = float.MaxValue;
        foreach (var b in shape.beds.All)
        {
            if (p.street != null && b.street != p.street) continue;
            for (int k = 0; k < b.Segments; k++)
            {
                b.Nearest(k, door, out float off, out float at);
                if (off < best) { best = off; y = at; }
            }
        }
        if (best > CityRoads.FrontWithin) return false;
        float lowest = float.MaxValue;
        foreach (var q in p.Points(CityPlans.Cell, true)) lowest = Mathf.Min(lowest, shape.Height(q));
        return y < lowest && lowest - y <= StreetBeds.Deepest;
    }
}
