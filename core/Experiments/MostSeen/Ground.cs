// One island as the count's eyes see it: its heights on a grid of 4 m or coarser, what covers each cell (sand, grass, rock, a path, a field), and everything that stands on it as an upright shape with a foot, a height and a reach (a palm, a tree, a bush, a hut, a town's house, a villager), sorted into squares so an eye asks only for what is near.
using System.Collections.Generic;
using UnityEngine;

public struct Standing
{
    public Vector2 at;
    public float foot, high, reach, stem;
    public Thing thing;
}

public sealed class Ground
{
    public const float Square = 32f;

    public string name, theme = "", biome = "";
    public Vector2 centre, landing, landingOut, spot, top;
    public bool home, wreck, forest, town, peopled;
    public float half, step;
    public int n;
    public float[] heights;
    public Thing[] cover;
    public bool[] wooded;
    public readonly List<Standing> all = new();
    readonly Dictionary<(int, int), List<Standing>> squares = new();
    public float tallest;

    public float At(Vector2 local)
    {
        float x = (local.x + half) / step, y = (local.y + half) / step;
        int i = (int)x, j = (int)y;
        if (x < 0f || y < 0f || i >= n - 1 || j >= n - 1) return -30f;
        float u = x - i, v = y - j;
        int k = j * n + i;
        return (heights[k] * (1f - u) + heights[k + 1] * u) * (1f - v) + (heights[k + n] * (1f - u) + heights[k + n + 1] * u) * v;
    }

    public int Cell(Vector2 local)
    {
        int i = Mathf.Clamp(Mathf.RoundToInt((local.x + half) / step), 0, n - 1), j = Mathf.Clamp(Mathf.RoundToInt((local.y + half) / step), 0, n - 1);
        return j * n + i;
    }

    public void Add(Thing thing, Vector2 at, float foot, float high, float reach, float stem = 0f)
    {
        var s = new Standing { thing = thing, at = at, foot = foot, high = high, reach = reach, stem = stem };
        all.Add(s);
        var key = (Mathf.FloorToInt(at.x / Square), Mathf.FloorToInt(at.y / Square));
        if (!squares.TryGetValue(key, out var list)) squares[key] = list = new List<Standing>();
        list.Add(s);
        tallest = Mathf.Max(tallest, high);
        if (thing != Thing.Tree && thing != Thing.Palm) return;
        wooded[Cell(at)] = true;
    }

    public List<Standing> SquareOf(int i, int j) => squares.TryGetValue((i, j), out var list) ? list : null;

    public static float SeenTo(Standing s) => Mathf.Clamp(Mathf.Max(s.high, s.reach * 2f) * 45f, 40f, s.thing == Thing.TownHouse || s.thing == Thing.HomeHut || s.thing == Thing.CountryHome ? 1500f : 260f);

    public Vector2 ShoreToward(Vector2 way)
    {
        for (float r = half * 1.3f; r > 0f; r -= step * 0.5f)
            if (At(way * r) > 0.6f) return way * r;
        return Vector2.zero;
    }
}
