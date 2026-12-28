using System.Collections.Generic;
using UnityEngine;

// How steeply a city's street climbs (#1783, brief 491): its line on the hill, held at the heights it must meet (a square's shelf, a greater street), made no steeper than SteepestOf anywhere between them (Graded: the hill's line eased from under and from over, so what is cut and what is filled about even out, a little more cut than filled, CutsMore), and never standing more than FillOf over the hill nor lying MostCut under it but where it comes down from a shelf that does (to ShelfFill and ShelfCut); only where those two ask too much is it steeper, a step of Steeper at a time. A stretch steeper than StepsFrom is laid in steps (City/Look/StreetSteps).
public static class StreetGrades
{
    public const float MainFill = 2.2f, LaneFill = 1.2f, MostCut = 3.5f, ShelfFill = 4f, ShelfCut = 6f, CutsMore = 0.7f, Steeper = 1.5f, SteepestOfAll = 0.96f;
    public const float PointsEvery = 3f, MainSteepest = 1f / 7.2f, LaneSteepest = 0.5f, StepsFrom = 0.25f, StepsClimb = 0.2f;

    public static float SteepestOf(CityStreet s) => s.rank == RoadRank.Lane ? LaneSteepest : MainSteepest;

    public static float FillOf(CityStreet s) => s.rank == RoadRank.Lane ? LaneFill : MainFill;

    public static void Pointed(List<Vector3> pts)
    {
        for (int k = pts.Count - 1; k >= 1; k--)
        {
            int n = Mathf.CeilToInt(new Vector2(pts[k].x - pts[k - 1].x, pts[k].z - pts[k - 1].z).magnitude / PointsEvery - 1e-3f);
            Vector3 a = pts[k - 1], b = pts[k];
            for (int j = n - 1; j >= 1; j--) pts.Insert(k, Vector3.Lerp(a, b, j / (float)n));
        }
    }

    public static void Graded(float[] y, float[] hill, float[] held, float[] run, float steepest, bool whole, float fill = float.MaxValue, float cut = float.MaxValue)
    {
        if (whole && fill < float.MaxValue)
            for (int k = 0; k < y.Length; k++) y[k] = Mathf.Clamp(y[k], hill[k] - cut, hill[k] + fill);
        Eased(y, held, run, steepest, whole);
        if (!whole || fill == float.MaxValue) return;
        float[] most = new float[y.Length], least = new float[y.Length];
        for (int k = 0; k < y.Length; k++) (least[k], most[k]) = float.IsNaN(held[k]) ? (float.MaxValue, float.MinValue) : (held[k] - hill[k], held[k] - hill[k]);
        var rise = new float[y.Length];
        for (int k = 1; k < y.Length; k++) rise[k] = run[k] * steepest;
        Spread(least, rise, true);
        Spread(most, rise, false);
        for (float grade = steepest * Steeper; grade < SteepestOfAll; grade *= Steeper)
        {
            bool over = false;
            for (int k = 0; k < y.Length; k++)
            {
                float to = Mathf.Clamp(y[k], hill[k] + Mathf.Min(-cut, Mathf.Max(-ShelfCut, least[k])), hill[k] + Mathf.Max(fill, Mathf.Min(ShelfFill, most[k])));
                over |= Mathf.Abs(to - y[k]) > 0.1f;
                y[k] = to;
            }
            if (!over) return;
            Eased(y, held, run, grade, true);
        }
    }

    static void Eased(float[] y, float[] held, float[] run, float steepest, bool whole)
    {
        int n = y.Length, last = -1;
        var rise = new float[n];
        for (int k = 1; k < n; k++) rise[k] = run[k] * steepest;
        for (int k = 0; k < n; k++)
        {
            if (float.IsNaN(held[k])) continue;
            if (last >= 0)
            {
                float room = 0f, over = Mathf.Abs(held[k] - held[last]);
                for (int j = last + 1; j <= k; j++) room += rise[j];
                if (over > room)
                    for (int j = last + 1; j <= k; j++) rise[j] *= over / room;
            }
            last = k;
        }
        float[] high = new float[n], low = new float[n];
        for (int k = 0; k < n; k++) (low[k], high[k]) = float.IsNaN(held[k]) ? (float.MinValue, float.MaxValue) : (held[k], held[k]);
        Spread(high, rise, true);
        Spread(low, rise, false);
        for (int k = 0; k < n; k++) y[k] = Mathf.Max(low[k], Mathf.Min(high[k], y[k]));
        if (!whole) return;
        var under = (float[])y.Clone();
        var above = (float[])y.Clone();
        Spread(under, rise, true);
        Spread(above, rise, false);
        for (int k = 0; k < n; k++) y[k] = Mathf.Lerp(above[k], under[k], CutsMore);
    }

    static void Spread(float[] y, float[] rise, bool least)
    {
        for (int k = 1; k < y.Length; k++) y[k] = least ? Mathf.Min(y[k], y[k - 1] + rise[k]) : Mathf.Max(y[k], y[k - 1] - rise[k]);
        for (int k = y.Length - 2; k >= 0; k--) y[k] = least ? Mathf.Min(y[k], y[k + 1] + rise[k + 1]) : Mathf.Max(y[k], y[k + 1] - rise[k + 1]);
    }
}
