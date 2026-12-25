// Where the sea breaks white round the Evening Door's foot (#1660): the bed the surf is asked from, with the great fallen blocks and the wall's own broken shelf laid into it, so waves shoal, break and run back there by the sums every shore has. Only the surf reads it; the ground, the depth a keel needs and the way in are as they were.
using System.Collections.Generic;
using UnityEngine;

public static class RockShoals
{
    public const float LeastRound = 2.2f, Skirt = 9f, Awash = -0.2f, Shelf = -0.35f, ShelfWide = 30f, AtTheWall = 12f, WallFrom = 4f, SeawayHalf = 62f, SeawayTo = 40f;

    public static float[] Laid(float[] heights, int n, float step, float half, DoorRock rock)
    {
        var bed = new float[heights.Length];
        for (int k = 0; k < bed.Length; k++) bed[k] = heights[k];
        int reach = Mathf.CeilToInt(ShelfWide / step);
        for (int j = reach; j < n - reach; j++)
            for (int i = reach; i < n - reach; i++)
            {
                int k = j * n + i;
                if (heights[k] > -0.3f || heights[k] < -14f || InTheSeaway(i * step - half, j * step - half)) continue;
                float near = ToTheWall(heights, n, k, reach) * step;
                if (near <= ShelfWide) bed[k] = Mathf.Max(bed[k], Mathf.Lerp(Shelf, heights[k], Mathf.Clamp01((near - AtTheWall) / (ShelfWide - AtTheWall))));
            }
        foreach (var s in Blocks(rock)) Rise(bed, heights, n, step, half, s, 0.8f * rock.Round(s));
        return bed;
    }

    static float ToTheWall(float[] heights, int n, int k, int reach)
    {
        float near = float.MaxValue;
        for (int b = -reach; b <= reach; b++)
            for (int a = -reach; a <= reach; a++)
                if (heights[k + b * n + a] > WallFrom) near = Mathf.Min(near, Mathf.Sqrt(a * a + b * b));
        return near;
    }

    static void Rise(float[] bed, float[] heights, int n, float step, float half, DoorRockStone s, float round)
    {
        float far = round + Skirt;
        for (int j = Mathf.Max(0, Mathf.CeilToInt((s.at.z - far + half) / step)); j <= Mathf.Min(n - 1, Mathf.FloorToInt((s.at.z + far + half) / step)); j++)
            for (int i = Mathf.Max(0, Mathf.CeilToInt((s.at.x - far + half) / step)); i <= Mathf.Min(n - 1, Mathf.FloorToInt((s.at.x + far + half) / step)); i++)
            {
                float off = new Vector2(i * step - half - s.at.x, j * step - half - s.at.z).magnitude - round;
                if (off < Skirt) bed[j * n + i] = Mathf.Max(bed[j * n + i], Mathf.Lerp(Awash, heights[j * n + i], Mathf.Clamp01(off / Skirt)));
            }
    }

    static bool InTheSeaway(float x, float z) => x < SeawayTo && Mathf.Abs(z - RockColumns.North) < SeawayHalf;

    public static List<DoorRockStone> Blocks(DoorRock rock)
    {
        var all = new List<DoorRockStone>();
        foreach (var s in rock.stones)
            if (rock.Round(s) is var round && round > LeastRound && s.at.y - round < 0f && s.at.y + 0.6f * round > 0f) all.Add(s);
        return all;
    }
}
