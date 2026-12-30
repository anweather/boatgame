using System.Collections.Generic;
using UnityEngine;

// The castle island's firm things (CastleSolid) as Unity's colliders want them (#1823): a box by its middle, its size and its turn about the upright; or, where it rises along its own x as a stair or a ramp does, the eight corners of a wedge, never thinner than Under at its low end. In the island's own metres.
public readonly struct CastleFirm
{
    public const float Thinnest = 0.04f, Under = 0.3f;
    public readonly bool slopes;
    public readonly Vector3 middle, size;
    public readonly float yaw, rise;

    CastleFirm(CastleSolid s)
    {
        slopes = s.rise != 0f;
        float tall = Mathf.Max(Thinnest, s.high - s.low);
        middle = new Vector3(s.x, s.high - tall * 0.5f, s.z);
        size = new Vector3(Mathf.Max(Thinnest, 2f * s.halfX), tall, Mathf.Max(Thinnest, 2f * s.halfZ));
        yaw = -Mathf.Atan2(s.sin, s.cos) * Mathf.Rad2Deg;
        rise = s.rise;
    }

    public static List<CastleFirm> All(IEnumerable<CastleSolid> solids)
    {
        var all = new List<CastleFirm>();
        foreach (var s in solids) all.Add(new CastleFirm(s));
        return all;
    }

    public Vector3[] Corners()
    {
        var all = new Vector3[8];
        for (int k = 0; k < 8; k++)
        {
            float x = k % 2 - 0.5f, z = k / 2 % 2 - 0.5f;
            all[k] = new Vector3(x * size.x, k >= 4 ? 0.5f * size.y + (k % 2 == 1 ? rise : 0f) : k % 2 == 1 ? Mathf.Min(-0.5f * size.y, 0.5f * size.y + rise - Under) : -0.5f * size.y, z * size.z);
        }
        return all;
    }

    public static readonly int[] Faces = { 0, 1, 3, 0, 3, 2, 4, 6, 7, 4, 7, 5, 0, 4, 5, 0, 5, 1, 2, 3, 7, 2, 7, 6, 0, 2, 6, 0, 6, 4, 1, 5, 7, 1, 7, 3 };
}
