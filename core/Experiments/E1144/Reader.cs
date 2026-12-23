using System;
using System.Linq;
using UnityEngine;

// A reader told nothing of the storm's track, given only the drawn picture: it finds the rain's columns, looks below the storm's own base for cloud standing out past them, on one side (moving that way) or on both (coming if it lies dark across the rain's front, going if the rain hides it), and failing that which way the tower's upper part leans; and says left, right, coming, going, or that it can't tell.
public static class Reader
{
    public enum Says { CantTell, Left, Right, Coming, Going }

    const float SkyDarker = 0.85f, FrontDarker = 0.8f, LeanLeast = 0.06f, BaseClear = 0.92f;

    public static Says Read(View v, float far, float radius, bool lean)
    {
        int horizon = v.RowOf(0.003f), sides = v.RowOf(View.ElevationOf(ShelfTrial.Base * BaseClear, far + radius)), near = v.RowOf(View.ElevationOf(ShelfTrial.Base * BaseClear, far));
        int first = v.width, last = -1;
        for (int x = 0; x < v.width; x++)
            if (Dark(v, x, horizon))
            {
                first = Math.Min(first, x);
                last = Math.Max(last, x);
            }
        if (last < 0) return Says.CantTell;
        int left = 0, right = 0, least = Math.Max(2, v.width / 100);
        for (int y = sides; y < horizon; y++)
        {
            left = Math.Max(left, Enumerable.Range(0, first).Count(x => Dark(v, x, y)));
            right = Math.Max(right, Enumerable.Range(last + 1, v.width - last - 1).Count(x => Dark(v, x, y)));
        }
        if (Math.Max(left, right) >= least)
        {
            if (Math.Abs(left - right) > 0.5f * (left + right)) return left > right ? Says.Left : Says.Right;
            float darkest = 1f;
            for (int y = near; y < horizon; y++) darkest = Mathf.Min(darkest, Across(v, first, last, y) / Across(v, first, last, horizon));
            return darkest < FrontDarker ? Says.Coming : Says.Going;
        }
        if (!lean) return Says.CantTell;
        int high = v.RowOf(View.ElevationOf(6500f, far + radius));
        float middle = 0f, n = 0f;
        for (int x = 0; x < v.width; x++)
        {
            var c = v.colour[high * v.width + x];
            if (c.z - c.x > 0.6f * (View.Clear(v.ElevationAt(high)).z - View.Clear(v.ElevationAt(high)).x)) continue;
            middle += x;
            n++;
        }
        if (n < least || n > 0.95f * v.width) return Says.CantTell;
        float off = middle / n - 0.5f * (first + last);
        return Mathf.Abs(off) < LeanLeast * (last - first + 1) ? Says.CantTell : off < 0f ? Says.Left : Says.Right;
    }

    static bool Dark(View v, int x, int row) => v.Light(x, row) < SkyDarker * Lum(View.Clear(v.ElevationAt(row)));

    static float Lum(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;

    static float Across(View v, int first, int last, int row)
    {
        float sum = 0f;
        int from = first + (last - first) / 4, to = last - (last - first) / 4;
        for (int x = from; x <= to; x++) sum += v.Light(x, row);
        return sum / (to - from + 1);
    }
}
