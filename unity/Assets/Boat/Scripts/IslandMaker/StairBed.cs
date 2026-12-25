using UnityEngine;

// A plan stair cut into the bank (C137, the user: "Draw real flights"): once the plan's stairs are final (StairBeds.Lay, last in CityLayouts.Lay), each stair of a kit whose stair is cut (KitStair.cut) is laid by TerraceFlights on the plan's ground and kept on it (CityStair.laid, so play draws the very flights cut for), and each of its flights and landings is a stair bed: the drawn ground (StreetBeds.Drawn) under it and within a grid step of it (Reaches: any of a grid point's six triangles that could reach it) is cut to CutUnder under its lowest tread there (a flight: its pitch line less half a drawn riser, KitStair.Rise, at the point's place along it) but never more than FootUnder under its foot, or to FloorUnder under a landing's floor, the lower winning (so a walker meets no ledge stepping onto the ramp at the foot or the landing's floor from the street: one of 0.1 m stopped the walk); the plan's own ground (IslandShape.Height) is left as it is, so nothing the plan laid on it moves. The kit draws the flight's sides down to the ground, so no tread lies under the ground and none stands on air.
public sealed class StairBed
{
    public const float CutUnder = 0.25f, FloorUnder = 0.04f, FootUnder = 0.03f;

    public Vector2 at, along;
    public float from, to, wide, y, rise, run;
    public bool flight;

    public static StairBed Of(TerraceFlights.Flight f) => new()
    {
        at = f.footAt,
        along = f.Up,
        from = -KitStair.Going * 0.5f - KitStair.Nosing,
        to = f.Run + KitStair.Overlap,
        wide = KitStair.Wide,
        y = f.y0,
        rise = f.Rise,
        run = f.Run,
        flight = true,
    };

    public static StairBed Of(TerraceFlights.Landing l)
    {
        var across = l.Turn * Vector3.forward;
        return new StairBed
        {
            at = l.centre - new Vector2(across.x, across.z) * (l.deep * 0.5f),
            along = new Vector2(across.x, across.z),
            from = 0f,
            to = l.deep,
            wide = l.wide,
            y = l.y,
        };
    }

    public bool Reaches(Vector2 p, float grid)
    {
        var d = p - at;
        float u = Vector2.Dot(d, along), x = Mathf.Abs(d.x * along.y - d.y * along.x);
        float outU = Mathf.Max(0f, Mathf.Max(from - u, u - to)), outX = Mathf.Max(0f, x - wide * 0.5f);
        return outU * outU + outX * outX <= grid * grid;
    }

    public float Cut(Vector2 p)
    {
        if (!flight) return y - FloorUnder;
        float u = Mathf.Clamp(Vector2.Dot(p - at, along), from, to);
        return Mathf.Max(y - FootUnder, y + Mathf.Clamp((u + TerraceStairFit.Tread * 0.5f) * rise / run, 0f, rise) - KitStair.Rise * 0.5f - CutUnder);
    }
}

public static class StairBeds
{
    public static int Lay(IslandShape shape, CityPlan plan)
    {
        shape.beds.ClearStairs();
        foreach (var t in plan.stairs) t.laid = null;
        if (plan.theme == null || !KitStair.Cuts(plan.theme.kit)) return 0;
        foreach (var t in plan.stairs)
        {
            var w = TerraceFlights.Lay(t, shape.Height);
            if (!w.Fits) continue;
            t.laid = w;
            foreach (var f in w.flights) shape.beds.AddStair(StairBed.Of(f));
            foreach (var l in w.landings) shape.beds.AddStair(StairBed.Of(l));
        }
        return shape.beds.Stairs.Count;
    }
}
