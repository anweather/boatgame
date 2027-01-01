using System.Collections.Generic;
using UnityEngine;

// A path's middle line led round what stands in it (699): a block is gone round, never cut. Handed the line and the blocks as rounds (x, z, reach); each point too near a block is moved out past it, and the line is eased so that no corner is sharp. Its two ends stay where they are.
public static class StepsWay
{
    const float Every = 0.5f;
    const int Rounds = 60;

    public static List<Vector2> Round(IReadOnlyList<Vector2> line, IReadOnlyList<Vector3> blocks, float halfWide)
    {
        var to = Evenly(line, Every);
        for (int round = 0; round < Rounds; round++)
        {
            for (int i = 1; i + 1 < to.Count; i++) to[i] = to[i] * 0.5f + (to[i - 1] + to[i + 1]) * 0.25f;
            for (int i = 1; i + 1 < to.Count; i++)
                to[i] = Cleared(to[i], (to[i + 1] - to[i - 1]).normalized, blocks, halfWide);
        }
        return Evenly(to, Every);
    }

    static Vector2 Cleared(Vector2 at, Vector2 ahead, IReadOnlyList<Vector3> blocks, float halfWide)
    {
        var side = new Vector2(-ahead.y, ahead.x);
        for (int b = 0; b < blocks.Count; b++)
        {
            var middle = new Vector2(blocks[b].x, blocks[b].y);
            var off = at - middle;
            float clear = blocks[b].z + halfWide, along = Vector2.Dot(off, ahead);
            if (off.magnitude < clear) at = middle + ahead * along + side * ((Vector2.Dot(off, side) >= 0f ? 1f : -1f) * Mathf.Sqrt(Mathf.Max(clear * clear - along * along, 0f)));
        }
        return at;
    }

    public static List<Vector2> Evenly(IReadOnlyList<Vector2> line, float every)
    {
        float whole = 0f;
        for (int i = 1; i < line.Count; i++) whole += (line[i] - line[i - 1]).magnitude;
        int many = Mathf.Max(1, Mathf.RoundToInt(whole / every));
        var to = new List<Vector2>();
        to.Add(line[0]);
        float gone = 0f;
        int at = 1;
        for (int n = 1; n < many; n++)
        {
            float want = whole * n / many;
            while (at < line.Count - 1 && gone + (line[at] - line[at - 1]).magnitude < want)
            {
                gone += (line[at] - line[at - 1]).magnitude;
                at++;
            }
            float piece = Mathf.Max((line[at] - line[at - 1]).magnitude, 1e-5f);
            to.Add(Vector2.Lerp(line[at - 1], line[at], Mathf.Clamp01((want - gone) / piece)));
        }
        to.Add(line[line.Count - 1]);
        return to;
    }
}
