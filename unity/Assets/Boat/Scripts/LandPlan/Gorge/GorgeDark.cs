// The cave behind a worn gorge's falls as the light is laid into it (LaidLight): the rock round it at one fineness, from the same solid the rock is drawn from, and the box of cells for what stands in it.
using System.Collections.Generic;
using UnityEngine;

public static class GorgeDark
{
    public const float Beyond = 9f, Cell = 0.7f;
    public const int Most = 60000;
    static readonly Vector3 Granite = new(0.2f, 0.19f, 0.17f);

    public static Vector3 Along(GorgeLine line, float s, float up)
    {
        var lip = line.steps[0];
        var at = lip.at + lip.down * s;
        return new Vector3(at.x, line.steps[8].water + up, at.y);
    }

    public static (Vector3 low, Vector3 high) Box(GorgeLine line)
    {
        Vector3 back = Along(line, -GorgeLine.CaveDeep, 0f), front = Along(line, 3f, 0f), wide = new(GorgeLine.CaveWide + 2f, 0f, GorgeLine.CaveWide + 2f);
        return (Vector3.Min(back, front) - wide + Vector3.down * 2f, Vector3.Max(back, front) + wide + Vector3.up * (GorgeLine.CaveTall + 3f));
    }

    public static LaidPlace Place(GorgeRock rock)
    {
        var (low, high) = Box(rock.line);
        low -= Vector3.one * Beyond;
        high += Vector3.one * Beyond;
        var at = new List<Vector3>();
        var tris = new List<int>();
        float size = new CliffKey(CliffKey.Near, 0, 0, 0).Size;
        for (int z = Mathf.FloorToInt(low.z / size); z <= Mathf.FloorToInt(high.z / size); z++)
            for (int y = Mathf.FloorToInt(low.y / size); y <= Mathf.FloorToInt(high.y / size); y++)
                for (int x = Mathf.FloorToInt(low.x / size); x <= Mathf.FloorToInt(high.x / size); x++) Skin(rock.solid, new CliffKey(CliffKey.Near, x, y, z), at, tris);
        var way = new Vector3[at.Count];
        LowWork.For(0, way.Length, i => way[i] = rock.solid.Out(at[i], 0.3f));
        return new LaidPlace { at = at.ToArray(), way = way, white = System.Array.ConvertAll(way, _ => Granite), tris = tris.ToArray(), rays = 128, evened = 2, reach = 80f };
    }

    static void Skin(GorgeSolid solid, CliffKey key, List<Vector3> at, List<int> tris)
    {
        if (!GorgeSkin.Meets(solid, key)) return;
        var skin = GorgeSkin.Made(solid, key);
        int first = at.Count;
        at.AddRange(skin.at);
        foreach (int t in skin.tris) tris.Add(first + t);
    }

    public static DarkBox Laid(GorgeRock rock)
    {
        var (low, high) = Box(rock.line);
        return new DarkBox(low, high, Cell, Most, new LaidLight(Place(rock)), p => rock.solid.Rock(p) > 0f);
    }
}
