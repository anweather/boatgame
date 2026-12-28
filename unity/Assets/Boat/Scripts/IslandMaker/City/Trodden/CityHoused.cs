using System.Collections.Generic;
using UnityEngine;

// Which of a great city's houses stands at a place, looked up by squares (#1790): so that nothing is laid under a wall, with none of its plots walked through for each stone.
public sealed class CityHoused
{
    const float Square = 16f;
    readonly Dictionary<(int, int), List<CityPlot>> squares = new();

    public CityHoused(CityPlan plan)
    {
        foreach (var p in plan.plots)
            if (CityClear.Drawn(p)) Know(p);
    }

    void Know(CityPlot p)
    {
        float reach = (p.BuildingWidth + p.BuildingDepth) * 0.5f + 1f;
        for (int x = Mathf.FloorToInt((p.Building.x - reach) / Square); x <= Mathf.FloorToInt((p.Building.x + reach) / Square); x++)
            for (int z = Mathf.FloorToInt((p.Building.y - reach) / Square); z <= Mathf.FloorToInt((p.Building.y + reach) / Square); z++)
            {
                if (!squares.TryGetValue((x, z), out var held)) squares[(x, z)] = held = new List<CityPlot>();
                held.Add(p);
            }
    }

    public bool Holds(Vector2 at, float round)
    {
        if (!squares.TryGetValue((Mathf.FloorToInt(at.x / Square), Mathf.FloorToInt(at.y / Square)), out var held)) return false;
        foreach (var p in held)
        {
            Vector2 front = p.front.sqrMagnitude > 1e-6f ? p.front.normalized : Vector2.up, off = at - p.Building;
            if (Mathf.Abs(Vector2.Dot(off, front)) < p.BuildingDepth * 0.5f + round && Mathf.Abs(off.x * front.y - off.y * front.x) < p.BuildingWidth * 0.5f + round) return true;
        }
        return false;
    }
}
