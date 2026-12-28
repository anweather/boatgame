// The Light in the hollow: the sun's true path for a place 30 degrees north and any day's height of the sun, and where its beam through the one hole in the mountain falls, so that the spot, the people who follow it and the marks in the floor all come from the same sums.
using UnityEngine;

public static class HollowSun
{
    public const float North = 30f, Today = -10f, Minutes = 40f, MouthHigh = 150f, MouthRadius = 6f, SunHalfWide = 0.00465f;

    public static readonly Vector3 Mouth = new(8f, MouthHigh, -101.3f);

    public static Vector3 Toward(float minutesFromNoon, float declination = Today)
    {
        float h = minutesFromNoon * 0.25f * Mathf.Deg2Rad, d = declination * Mathf.Deg2Rad, p = North * Mathf.Deg2Rad;
        return new Vector3(-Mathf.Cos(d) * Mathf.Sin(h), Mathf.Sin(p) * Mathf.Sin(d) + Mathf.Cos(p) * Mathf.Cos(d) * Mathf.Cos(h), Mathf.Cos(p) * Mathf.Sin(d) - Mathf.Sin(p) * Mathf.Cos(d) * Mathf.Cos(h));
    }

    public static Vector3 Spot(float minutesFromNoon, float up, float declination = Today)
    {
        var s = Toward(minutesFromNoon, declination);
        return Mouth - s * ((MouthHigh - up) / s.y);
    }

    public static float Lit(Vector3 at, float minutesFromNoon, float declination = Today)
    {
        var s = Toward(minutesFromNoon, declination);
        float along = (MouthHigh - at.y) / s.y;
        var q = at + s * along;
        float off = new Vector2(q.x - Mouth.x, q.z - Mouth.z).magnitude, soft = Mathf.Max(0.05f, along * SunHalfWide);
        return Mathf.Clamp01((MouthRadius + soft - off) / (2f * soft)) * Open(minutesFromNoon);
    }

    public static float Open(float minutesFromNoon) => Mathf.Clamp01((Minutes * 0.5f - Mathf.Abs(minutesFromNoon)) / 2.5f);

    public static float DayMark(float up, float declination) => Spot(0f, up, declination).z;
}
