using UnityEngine;

// Where the combed cirrus's wisps lie (experiment #1491): the grid of wisps is laid the way their tails trail, back against the wind aloft, which is the steering wind turned Sheared off it, far enough that a crew looking at the sun set down the trade wind sees them lie across the sky and not end on. Every size in it divides Period, so the cirrus's drift can be given in the grid's own frame wrapped at Period (Offset) and the wisps never jump when the clouds' own drift wraps at the map's 120 km; SkyCommon.hlsl CombedCirrus reads it as _CirrusGrid (the drift along and across, then the way along).
public static class CirrusGrid
{
    public const float Sheared = 1.15f, Period = 360000f;

    public static Vector2 Along(Vector2 steering)
    {
        var w = steering.sqrMagnitude > 1e-12f ? steering.normalized : new Vector2(1f, 0f);
        float c = Mathf.Cos(Sheared), s = Mathf.Sin(Sheared);
        return new Vector2(w.y * s - w.x * c, -w.x * s - w.y * c);
    }

    public static Vector2 Offset(Vector2 along, double x, double z)
    {
        double a = x * along.x + z * along.y, c = -x * along.y + z * along.x;
        return new Vector2((float)Wrapped(a), (float)Wrapped(c));
    }

    static double Wrapped(double v) => v - Period * System.Math.Floor(v / Period);

    public static Vector4 Shown(Vector2 steering, double x, double z)
    {
        var along = Along(steering);
        var off = Offset(along, x, z);
        return new Vector4(off.x, off.y, along.x, along.y);
    }
}
