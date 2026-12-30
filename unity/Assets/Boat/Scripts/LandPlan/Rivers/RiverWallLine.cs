// The line of a wall of rock by a river (#1756, RiverWall) laid out in even steps: where it runs, which way it faces, how high it stands and from what foot at each. The wall's shape (Land/RiverWallShape) and its columns (RiverColumnsLaid) are both made along it.
using System.Collections.Generic;
using UnityEngine;

public sealed class RiverWallLine
{
    public const float Sample = 0.5f;

    public RiverWall wall;
    public Vector2[] line, outs;
    public float[] tops, feet;
    public float every, low, lip = float.MaxValue;

    public int Across => line.Length - 1;

    public static RiverWallLine Of(RiverWall wall)
    {
        var line = new List<Vector2>();
        for (int k = 1; k < wall.line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((wall.line[k] - wall.line[k - 1]).magnitude / Sample));
            for (int n = 0; n < parts; n++) line.Add(Vector2.Lerp(wall.line[k - 1], wall.line[k], n / (float)parts));
        }
        line.Add(wall.line[wall.line.Count - 1]);
        for (int round = 0; round < (wall.broken ? 34 : wall.blocks < 1f ? 4 : 9); round++)
            for (int k = 1; k < line.Count - 1; k++) line[k] = line[k] * 0.5f + (line[k - 1] + line[k + 1]) * 0.25f;
        var on = new RiverWallLine { wall = wall, line = line.ToArray(), tops = new float[line.Count], feet = new float[line.Count], outs = new Vector2[line.Count] };
        float whole = 0f;
        for (int k = 1; k < line.Count; k++) whole += (line[k] - line[k - 1]).magnitude;
        on.every = whole / on.Across;
        GridRows.Each(line.Count, k =>
        {
            var way = (line[Mathf.Min(k + 2, on.Across)] - line[Mathf.Max(k - 2, 0)]).normalized;
            on.outs[k] = new Vector2(way.y, -way.x);
            on.feet[k] = wall.footAt != null ? wall.footAt(line[k]) : wall.foot;
            on.tops[k] = Mathf.Max(wall.top(line[k]), on.feet[k] + 0.1f);
        });
        on.low = Mathf.Min(on.feet);
        for (int k = 0; k < line.Count && wall.sprayTo > 0f; k++)
            if ((line[k] - wall.sprayFrom).magnitude < 4f) on.lip = Mathf.Min(on.lip, on.tops[k]);
        return on;
    }
}
