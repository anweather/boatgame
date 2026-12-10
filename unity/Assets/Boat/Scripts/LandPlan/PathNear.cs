using UnityEngine;

// How far each place near the hill path is from its middle line (F63), as a map a byte a cell in the island's own frame: 0 on the line, 255 at Range or past it, so the ground's shader draws the path's worn earth with a ragged edge and the grass's shader brings its blades up to it, shorter and flatter over the last metre, at a cell's fineness, not the ground's 3 m grid.
public sealed class PathNear
{
    public const float Cell = 0.33f, Range = 4f;
    public readonly Vector2 corner;
    public readonly int wide, deep;
    public readonly byte[] cells;

    PathNear(Vector2 corner, int wide, int deep)
    {
        this.corner = corner;
        this.wide = wide;
        this.deep = deep;
        cells = new byte[wide * deep];
    }

    public Vector2 Per => new(1f / (wide * Cell), 1f / (deep * Cell));

    public static PathNear Of(IslandPlan plan)
    {
        var path = plan?.path;
        if (path == null || path.points.Count < 2) return null;
        var lo = new Vector2(float.MaxValue, float.MaxValue);
        var hi = new Vector2(float.MinValue, float.MinValue);
        foreach (var p in path.points)
        {
            lo = Vector2.Min(lo, new Vector2(p.x, p.z));
            hi = Vector2.Max(hi, new Vector2(p.x, p.z));
        }
        lo -= Vector2.one * (Range + Cell);
        hi += Vector2.one * (Range + Cell);
        var map = new PathNear(lo - plan.centre, Mathf.CeilToInt((hi.x - lo.x) / Cell), Mathf.CeilToInt((hi.y - lo.y) / Cell));
        for (int j = 0; j < map.deep; j++)
            for (int i = 0; i < map.wide; i++)
            {
                var world = lo + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
                map.cells[j * map.wide + i] = (byte)Mathf.RoundToInt(Mathf.Clamp01(path.From(world) / Range) * 255f);
            }
        return map;
    }

    public float At(Vector2 local)
    {
        int i = Mathf.FloorToInt((local.x - corner.x) / Cell), j = Mathf.FloorToInt((local.y - corner.y) / Cell);
        if (i < 0 || j < 0 || i >= wide || j >= deep) return Range;
        return cells[j * wide + i] / 255f * Range;
    }
}
