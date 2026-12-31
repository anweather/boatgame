using UnityEngine;

// Where the lake's overflow goes (701): from a notch in the crest down a stair of eleven great steps cut along the gap's east wall, into the pool at the dam's foot.
public static class DamSpill
{
    public const int Steps = 11;
    public static readonly Vector2 From = DamSite.At(DamSite.SpillAt, -1.6f), Foot = new(17f, -152f), Goes = (Foot - From).normalized;
    public static readonly float Long = (Foot - From).magnitude, Tread = Long / Steps, Rise = (DamSite.SpillSill - 5.4f) / Steps;

    public static int Which(float along) => Mathf.Clamp(Mathf.FloorToInt(along / Tread), 0, Steps);

    public static float High(float along) => DamSite.SpillSill - Rise * Which(along);

    public static float Degrees => Mathf.Atan2(Goes.y, Goes.x) * Mathf.Rad2Deg;
}
