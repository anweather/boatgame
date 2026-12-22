using System;
using System.Collections.Generic;
using UnityEngine;

// What makes an island fit to play (D26): at least one landing, a beach a boat can come in to straight from the open sea, with nothing shoaler than a boat's draft on the way until the last stretch; some land; no land running off its own grid. The island maker rolls again until a recipe passes, so every island in the world has its beach.
public sealed class Landing
{
    public float bearing, arc;
    public Vector2 shore;
}

public static class IslandCheck
{
    public const float BearingStep = 3f, MarchStep = 2f, Draft = 0.8f, LastStretch = 40f, InlandLook = 10f, HighestBeach = 2.8f, MostlyRock = 900f;

    public static List<Landing> Landings(IslandShape shape) => Landings(shape.Height, p => shape.GroundAt(p), shape.recipe.Reach);

    public static List<Landing> Landings(Func<Vector2, float> height, Func<Vector2, IslandGround> ground, float from)
    {
        var found = new List<Landing>();
        int n = Mathf.RoundToInt(360f / BearingStep);
        var good = new bool[n];
        var shores = new Vector2[n];
        for (int k = 0; k < n; k++)
        {
            var way = IslandShape.Compass(k * BearingStep);
            good[k] = Landable(height, ground, way, from, out shores[k]);
        }
        int start = 0;
        while (start < n && good[start]) start++;
        if (start == n)
        {
            found.Add(new Landing { bearing = 0f, arc = 360f, shore = shores[0] });
            return found;
        }
        bool Good(int k) => good[((k % n) + n) % n];
        bool Bridged(int bad) => Good(bad + 1) && Good(bad + 2);
        for (int s = 0; s < n; s++)
        {
            int k = (start + s) % n;
            if (!good[k] || Good(k - 1) || (Good(k - 2) && Bridged(k - 1))) continue;
            int len = 0;
            while (len < n && (Good(k + len) || Bridged(k + len))) len++;
            if (len >= n) len = n - 1;
            int mid = (k + len / 2) % n;
            found.Add(new Landing { bearing = mid * BearingStep, arc = len * BearingStep, shore = shores[mid] });
        }
        if (found.Count == 0)
            for (int k = 0; k < n; k++)
                if (good[k])
                {
                    found.Add(new Landing { bearing = k * BearingStep, arc = 360f, shore = shores[k] });
                    break;
                }
        return found;
    }

    public static bool Landable(Func<Vector2, float> height, Func<Vector2, IslandGround> ground, Vector2 way, float from, out Vector2 shore)
    {
        shore = Vector2.zero;
        float shoalestBeforeLast = float.MinValue;
        var samples = new List<float>();
        float t = from;
        for (; t > 0f; t -= MarchStep)
        {
            float h = height(way * t);
            if (h > 0f) break;
            samples.Add(h);
        }
        if (t <= 0f) return false;
        shore = way * t;
        int last = Mathf.CeilToInt(LastStretch / MarchStep);
        for (int k = 0; k < samples.Count - last; k++) shoalestBeforeLast = Mathf.Max(shoalestBeforeLast, samples[k]);
        if (shoalestBeforeLast > -Draft) return false;
        var inland = way * (t - InlandLook);
        float up = height(inland);
        if (up > HighestBeach || up <= 0f) return false;
        var under = ground(way * (t - 2f));
        return under == IslandGround.Beach || under == IslandGround.Road;
    }

    public static List<string> Faults(IslandShape shape, IslandDraft draft)
    {
        var faults = new List<string>();
        if (Landings(shape).Count == 0) faults.Add("no landing: no beach a boat can reach from the open sea");
        if (draft.LandArea < MostlyRock) faults.Add($"too little land ({draft.LandArea:0} m2)");
        if (draft.LandAtTheEdge) faults.Add("land runs off the island's grid");
        return faults;
    }

    public static bool Fit(IslandShape shape) => Fit(shape, out _);

    public static bool Fit(IslandShape shape, out List<string> faults)
    {
        faults = Faults(shape, new IslandDraft(shape, 97));
        return faults.Count == 0;
    }
}
