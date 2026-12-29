using System.Collections.Generic;
using UnityEngine;

// What a great city's landward edge is once it is made (C52, CityWalls makes it): its style, its runs from shore to shore with what each followed, its gates, towers and piers, what is left outside it, and why there is none where there is none.
public enum WallKind
{
    Open,
    Wall,
    Bank,
    Fence,
    Stones,
}

public enum WallFollows
{
    Ground,
    Shore,
    Cliff,
    Ridge,
}

public sealed class WallStyle
{
    public WallKind kind;
    public string name, gate, pier, tower, turret, watchtower;
    public float high, thick, outer, outerDeep, clear, gateHigh, pierWide, postEvery, towerHigh, towerWide, turretHigh, turretWide, watchHigh, watchWide;

    public float Inner => thick * 0.5f;

    public float Outer => thick * 0.5f + outer;
}

public sealed class CityGate
{
    public Vector2 at, along, outward;
    public float width, foot;
    public CityStreet street;
    public readonly List<CityStreet> streets = new();
}

public sealed class CityWallTower
{
    public Vector2 at, facing;
    public float high, wide, foot, ground, fromWater, carried, overSea, fromEdge, fromEnd;
    public IslandGround stands;
    public CityWallRun run;
    public bool atStart, past, cliffTop;
    public int terraces;
}

public sealed class CityWallRun
{
    public bool closed;
    public int loop, shoreStart, shoreEnd;
    public readonly List<Vector2> line = new();
    public readonly List<float> foot = new();
    public readonly List<WallFollows> follows = new();

    public float Length
    {
        get
        {
            float t = 0f;
            for (int k = 1; k < line.Count; k++) t += (line[k] - line[k - 1]).magnitude;
            if (closed && line.Count > 2) t += (line[0] - line[line.Count - 1]).magnitude;
            return t;
        }
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Segments()
    {
        for (int k = 1; k < line.Count; k++) yield return (line[k - 1], line[k]);
        if (closed && line.Count > 2) yield return (line[line.Count - 1], line[0]);
    }

    public bool ToTheShore(int segment) => segment < shoreStart || segment >= line.Count - 1 - shoreEnd;

    public IEnumerable<(Vector2 a, Vector2 b)> Landward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (!ToTheShore(k++)) yield return s;
    }

    public IEnumerable<(Vector2 a, Vector2 b)> Shoreward()
    {
        int k = 0;
        foreach (var s in Segments())
            if (ToTheShore(k++)) yield return s;
    }
}

public sealed class CityWall
{
    public WallStyle style;
    public string none;
    public readonly List<CityWallRun> runs = new();
    public readonly List<List<Vector2>> bounds = new();
    public readonly List<CityGate> gates = new();
    public readonly List<Vector2> piers = new();
    public readonly List<CityWallTower> towers = new();
    public readonly List<CityWallTower> turrets = new();
    public readonly List<CityWallTower> watchtowers = new();
    public readonly List<(Vector2 at, string why)> inland = new();
    public readonly List<CityPlot> outside = new();
    public readonly List<CityArea> outsideAreas = new();
    public readonly List<Vector2> seaEnds = new();
    public readonly List<object> backIn = new();
    public CityStreet landGate;
    public int stubs, ridges, cliffs, cut, loopsIn;

    public bool Stands => runs.Count > 0;

    public float Length
    {
        get
        {
            float t = 0f;
            foreach (var r in runs) t += r.Length;
            return t;
        }
    }

    public float Nearest(Vector2 p)
    {
        float best = float.MaxValue;
        foreach (var r in runs)
        {
            var line = r.line;
            for (int k = 1; k < line.Count; k++) best = Mathf.Min(best, CityLines.Segment(p, line[k - 1], line[k]));
            if (r.closed && line.Count > 2) best = Mathf.Min(best, CityLines.Segment(p, line[line.Count - 1], line[0]));
        }
        return best;
    }

    public bool Inside(Vector2 p)
    {
        foreach (var l in bounds)
            if (CityLines.Within(l, p)) return true;
        return false;
    }

    public bool InAGate(Vector2 p, float slack = 0f)
    {
        foreach (var g in gates)
        {
            var d = p - g.at;
            if (Mathf.Abs(Vector2.Dot(d, g.along)) <= g.width * 0.5f + slack && Mathf.Abs(Vector2.Dot(d, g.outward)) <= g.street.way.halfWidth + 20f) return true;
        }
        return false;
    }
}
