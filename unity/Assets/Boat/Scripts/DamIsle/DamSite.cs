using UnityEngine;

// Where the dam stands and its measures (701): a wall of fitted stone bowed against the lake across the one gap in a ring of hills. A place on it is told by `s`, metres along the crest from its middle (east is more), and `off`, metres from the crest's middle line toward the lake. Metres: x east, z north, y over the sea.
public static class DamSite
{
    public const int Seed = 701;
    public const float Bow = 75f, Line = -118f, CrestHigh = 32f, Foot = 5f, CrestHalf = 2.1f, Batter = 0.36f, LakeBatter = 0.05f, HalfLong = 41f;
    public const float SpillAt = 25.5f, SpillHalf = 4.5f, SpillSill = 28.9f, GateAt = 4.5f, MouthApart = 2.6f, MouthHalf = 1.6f, MouthSill = 17f, MouthHigh = 2.6f;
    public static readonly Vector2 Centre = new(0f, Line - Bow), Basin = new(5f, 5f), Village = new(-38f, 4f), Pool = new(5f, -141f), Shingle = new(62f, -10f), Lookout = new(-70f, -10f);

    public static Vector2 At(float s, float off)
    {
        float a = s / Bow;
        return Centre + new Vector2(Mathf.Sin(a), Mathf.Cos(a)) * (Bow + off);
    }

    public static (float s, float off) On(Vector2 p)
    {
        var d = p - Centre;
        return (Mathf.Atan2(d.x, d.y) * Bow, d.magnitude - Bow);
    }

    public static float Degrees(float s) => -s / Bow * Mathf.Rad2Deg;

    public static float Face(float high) => -CrestHalf - Batter * Mathf.Max(0f, CrestHigh - high);

    public static float LakeFace(float high) => CrestHalf + LakeBatter * Mathf.Max(0f, CrestHigh - high);
}
