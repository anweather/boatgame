using UnityEngine;

// What a steep city does otherwise (#1794): a way of stairs goes straight up where a cart's goes round, a terrace runs right up to it from either side, and where the hill falls away from a street the row of houses stands on its uphill side alone, their backs to the next face up, their doors to the view.
public static class Stairways
{
    public const float StairMinds = 0.6f, TooSteep = 0.62f, TooSteepDear = 40f, StreamDear = 8f, Comes = 1.2f, Reads = 6f, Falls = 0.12f;

    public static float Cost(LandRead read, int a, int b, float step)
    {
        var h = read.land.worn;
        if (h.v[b] < 0.5f) return float.MaxValue;
        float grade = Mathf.Abs(h.v[b] - h.v[a]) / step;
        return step * (1f + grade * StairMinds + Mathf.Max(0f, grade - TooSteep) * TooSteepDear + (read.toStream.v[b] < 2f ? StreamDear : 0f) + read.flood.v[b] * 0.6f);
    }

    public static bool Meets(Levelled l, Vector2 p)
    {
        foreach (var w in l.ways)
            if (w.stair && w.Nearest(p, out _) < w.half + Comes) return true;
        return false;
    }

    public static bool OnlyUphill(Levelled l, FreshWay w, int k, Vector2 side) => l.Recipe.ground.rows == RowsOn.Uphill && (l.Recipe.ground.rock && l.read.smooth[w.Flat(k) + side * Reads] < l.read.smooth[w.Flat(k) - side * Reads] || l.read.smooth[w.Flat(k) + side * Reads] < l.read.smooth[w.Flat(k)] - Falls * Reads);
}
