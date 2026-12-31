using UnityEngine;

// The castle's pond (#1823): where it lies, how high its banks and its water stand, and how far a place is from its water's edge, below nought in the water; its island is no water. The land digs it by this, the bridges find its shore by it, the koi keep inside it.
public static class CastlePond
{
    public const float High = 22.4f, Water = 21.9f;
    public static readonly Vector2 At = new(-41f, 22f);

    public static float Off(Vector2 p)
    {
        var d = p - At;
        float a = Mathf.Atan2(d.y, d.x), r = 17.5f * (1f + 0.07f * Mathf.Sin(3f * a + 0.6f) + 0.05f * Mathf.Sin(5f * a + 2f)), wide = new Vector2(d.x / 1.12f, d.y / 0.9f).magnitude;
        return Mathf.Max(wide - r, 5.2f + 0.5f * Mathf.Sin(3f * a) - d.magnitude);
    }
}
