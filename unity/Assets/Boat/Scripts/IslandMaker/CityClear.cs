// Where a great city's street furniture may stand (C46): clear of every street's own width (StreetClear past its edge; the market's square open ground, so no street counts in it), of every doorway's step (DoorHalf either side of a door's middle, DoorClear out from its wall, as play draws a door), of every walled building (BuildingClear round it; one that holds water, Open, stands on posts over open ground or water, as play draws it, and a market's hall is its stalls' floor), of the quay's moorings (MooringClear round each) and of the pieces already stood (Apart); Stand finds the nearest such place to one asked for, slid along its line first (Slides, so a row keeps its rhythm), then stepped off round it (Rings, Turns). Since C52, clear of the city's wall by its kind's outer half and WallClear (AtTheWall).
using System.Collections.Generic;
using UnityEngine;

public static class CityClear
{
    public const float StreetClear = 0.15f, DoorClear = 1.6f, DoorHalf = 0.8f, MooringClear = 1.5f, WallClear = 1.5f, BuildingClear = 0.3f, Apart = 1.2f;
    public static readonly float[] Slides = { 0f, 2f, -2f, 4f, -4f, 6f, -6f, 8f, -8f };
    public static readonly float[] Rings = { 1f, 2f, 3f, 4f, 6f, 8f };
    public const int Turns = 8;

    public static bool InTheSquare(CityPlan plan, Vector2 at) => plan.OffTheMarket(at) < 0f || CityPlaces.PlaceAt(plan, at) != null;

    public static bool OnAWay(CityPlan plan, Vector2 at, float clear = StreetClear)
    {
        if (InTheSquare(plan, at)) return false;
        foreach (var s in plan.streets)
            if (s.way.points.Count > 1 && s.way.Nearest(at, out _) < s.way.halfWidth + clear) return true;
        return false;
    }

    public static IEnumerable<(Vector2 at, Vector2 front)> Doors(CityPlan plan)
    {
        foreach (var q in plan.plots)
        {
            if (!Drawn(q)) continue;
            var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
            yield return (q.Building + front * (q.BuildingDepth * 0.5f), front);
        }
    }

    public static bool Drawn(CityPlot p) => p.type.role != BuildingRole.Street && p.type.role != BuildingRole.Furniture;

    public static bool Open(CityPlot p) => p.type.role == BuildingRole.Market || p.type.water || p.type.floating || p.type.wades || p.type.role == BuildingRole.Shipyard;

    public static bool InADoorway(Vector2 at, Vector2 door, Vector2 front)
    {
        var d = at - door;
        float outward = Vector2.Dot(d, front), side = Mathf.Abs(Vector2.Dot(d, new Vector2(front.y, -front.x)));
        return outward > -0.3f && outward < DoorClear && side < DoorHalf;
    }

    public static bool AtADoor(CityPlan plan, Vector2 at)
    {
        foreach (var (door, front) in Doors(plan))
            if (InADoorway(at, door, front)) return true;
        return false;
    }

    public static bool InABuilding(CityPlan plan, Vector2 at)
    {
        foreach (var q in plan.plots)
        {
            if (!Drawn(q) || Open(q)) continue;
            var front = q.front.sqrMagnitude > 1e-6f ? q.front.normalized : Vector2.up;
            var d = at - q.Building;
            if (Mathf.Abs(Vector2.Dot(d, front)) < q.BuildingDepth * 0.5f + BuildingClear && Mathf.Abs(Vector2.Dot(d, new Vector2(front.y, -front.x))) < q.BuildingWidth * 0.5f + BuildingClear) return true;
        }
        return false;
    }

    public static bool AtAMooring(CityPlan plan, Vector2 at)
    {
        foreach (var e in plan.waterfront)
            if (e.kind == CityEdgeKind.Quay)
                foreach (var m in e.moorings)
                    if ((at - m).magnitude < MooringClear) return true;
        return false;
    }

    public static bool AtTheWall(CityPlan plan, Vector2 at) => plan.wall != null && plan.wall.Stands && plan.wall.Nearest(at) < plan.wall.style.Outer + WallClear;

    public static bool Free(CityPlan plan, Vector2 at) => !OnAWay(plan, at) && !AtADoor(plan, at) && !AtAMooring(plan, at) && !InABuilding(plan, at) && !AtTheWall(plan, at) && !plan.oldTrees.Exists(t => (new Vector2(t.x, t.y) - at).sqrMagnitude < (t.z + Apart) * (t.z + Apart));

    public static bool ClearOfOthers(CityPlan plan, Vector2 at)
    {
        foreach (var f in plan.furniture)
            if ((f.at - at).magnitude < Apart) return false;
        return true;
    }

    static bool Room(CityPlan plan, Vector2 at) => Free(plan, at) && ClearOfOthers(plan, at);

    public static bool Stand(CityPlan plan, Vector2 asked, Vector2 along, out Vector2 at, bool stepOff = true)
    {
        var a = along.sqrMagnitude > 1e-6f ? along.normalized : Vector2.right;
        foreach (float by in Slides)
        {
            at = asked + a * by;
            if (Room(plan, at)) return true;
        }
        if (stepOff)
            foreach (float r in Rings)
                for (int k = 0; k < Turns; k++)
                {
                    float turn = k * Mathf.PI * 2f / Turns;
                    at = asked + new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)) * r;
                    if (Room(plan, at)) return true;
                }
        at = asked;
        return false;
    }
}
