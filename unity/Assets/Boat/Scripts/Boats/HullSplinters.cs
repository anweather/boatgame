using System.Collections.Generic;
using UnityEngine;

// The splinters round a hole in the ship's hull (PatchesShown draws them): at each end of a broken plank whose neighbour still holds, four slivers of its wood, their length, lie and place from the plank's own number.
public static class HullSplinters
{
    const int AtAnEnd = 4;

    public static IEnumerable<(Vector3 at, Quaternion turn, Vector3 size)> Of(Patches set, int i)
    {
        var skin = set.SkinOf(i);
        var (col, row) = set.SpotOf(i);
        var p = set.PlaceOf(i);
        float side = Mathf.Sign(p.x), size = set.SizeOf(i);
        for (int k = 0; k < 2 * AtAnEnd; k++)
        {
            int dc = k < AtAnEnd ? 1 : -1, dr = k % AtAnEnd - 1;
            int j = skin.At(col + dc, row);
            if (j >= 0 && set.Broken(j)) continue;
            uint h = (uint)(i * 2654435761u) ^ (uint)(k * 40503);
            float u = (h & 1023) / 1023f, v = ((h >> 10) & 1023) / 1023f, w = ((h >> 20) & 1023) / 1023f;
            yield return (p + new Vector3(side * 0.02f, (dr * 0.3f + (v - 0.5f) * 0.2f) * size, dc * size * (0.4f + 0.3f * w)),
                Quaternion.Euler((w - 0.5f) * 24f, side * dc * (k % 2 == 0 ? 1f : -1f) * (14f + 26f * v), (u - 0.5f) * 30f),
                new Vector3(0.018f + 0.016f * v, 0.03f + 0.03f * w, 0.16f + 0.24f * u));
        }
    }
}
