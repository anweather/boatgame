using System.Collections.Generic;
using UnityEngine;

// The sea's mesh as a plan (F05, D20, unity/docs/sea-and-waves.md "The sea reaches the horizon"): how far it reaches (past the horizon of an eye 2 km up on the world's shape, IWorldShape.Horizon, or as far as the clear air lets anything be seen on a flat world), and where its rows of vertices lie, fine near the eye and thinning with the distance from the eye in three dimensions (an eye high over the sea gets no fine middle: its height, kept in steps, is in the sum), then faster past Reach.SeaReach, where no wave is drawn. Its triangles are drawn ring by ring from the middle out (NearFirst), so whichever way one looks a near crest hides the water behind it before a card shades it. The mesh is flat; the drawing bends it (Air.hlsl's WorldBent).
public static class SeaRings
{
    public const float HighestEye = 500f, FarthestEye = 2000f, PastHorizon = 1.05f, FlatFarthest = 350000f, FarGrowth = 1.2f, FirstHeightStep = 64f, HeightSlack = 0.1f;

    public static float ReachFor(IWorldShape shape)
    {
        float horizon = shape.Horizon(FarthestEye);
        return Mathf.Max(Reach.SeaReach, float.IsInfinity(horizon) ? FlatFarthest : Mathf.Min(horizon * PastHorizon, FlatFarthest));
    }

    public static float HeightStep(float eyeOver)
    {
        if (eyeOver < FirstHeightStep) return 0f;
        float step = FirstHeightStep;
        while (step * 2f <= Mathf.Min(eyeOver, HighestEye)) step *= 2f;
        return step;
    }

    public static float HeightStep(float eyeOver, float held)
    {
        float fresh = HeightStep(eyeOver);
        if (fresh == held) return held;
        float slack = Mathf.Max(Mathf.Max(fresh, held), FirstHeightStep) * HeightSlack;
        return HeightStep(eyeOver + slack) == held || HeightStep(eyeOver - slack) == held ? held : fresh;
    }

    public static float Spacing(float r, float fine, float fineHalf, float growth, float height)
    {
        float seen = Mathf.Sqrt(r * r + height * height);
        return fine + Mathf.Max(0f, seen - fineHalf) * (growth - 1f) + Mathf.Max(0f, r - Reach.SeaReach) * (FarGrowth - growth);
    }

    public static List<float> Stops(float fine, float fineHalf, float reach, float growth, float height)
    {
        var half = new List<float>();
        if (height <= 0f)
        {
            for (float x = 0f; x < fineHalf; x += fine) half.Add(x);
            float last = half[half.Count - 1], step = fine * growth;
            for (float x = last + step; x < Mathf.Min(reach, Reach.SeaReach); step *= growth, x += step) half.Add(x);
        }
        else
            for (float x = 0f; x < Mathf.Min(reach, Reach.SeaReach); x += Spacing(x, fine, fineHalf, growth, height)) half.Add(x);
        if (reach > Reach.SeaReach)
        {
            float x = half[half.Count - 1], step = x - half[half.Count - 2];
            for (step *= FarGrowth, x += step; x < reach; step *= FarGrowth, x += step) half.Add(x);
        }
        half.Add(reach);
        var stops = new List<float>(half.Count * 2);
        for (int i = half.Count - 1; i > 0; i--) stops.Add(-half[i]);
        stops.AddRange(half);
        return stops;
    }

    public static (Vector3[] positions, int[] triangles, Vector3[] normals) Grid(List<float> stops)
    {
        int n = stops.Count;
        var positions = new Vector3[n * n];
        for (int j = 0; j < n; j++)
            for (int i = 0; i < n; i++)
                positions[j * n + i] = new Vector3(stops[i], 0f, stops[j]);
        var triangles = NearFirst(n, stops.IndexOf(0f));
        var normals = new Vector3[positions.Length];
        System.Array.Fill(normals, Vector3.up);
        return (positions, triangles, normals);
    }

    public static int[] NearFirst(int n, int middle)
    {
        int cells = n - 1, t = 0;
        var triangles = new int[cells * cells * 6];
        if (middle < 0) middle = cells / 2;
        void Cell(int i, int j)
        {
            if (i < 0 || j < 0 || i >= cells || j >= cells) return;
            int a = j * n + i, b = a + 1, c = a + n, d = c + 1;
            triangles[t++] = a;
            triangles[t++] = c;
            triangles[t++] = b;
            triangles[t++] = b;
            triangles[t++] = c;
            triangles[t++] = d;
        }
        int rings = Mathf.Max(middle, cells - middle);
        for (int ring = 0; ring < rings; ring++)
        {
            int low = middle - 1 - ring, high = middle + ring;
            for (int i = low; i <= high; i++) Cell(i, low);
            for (int j = low + 1; j < high; j++) Cell(low, j);
            for (int j = low + 1; j < high; j++) Cell(high, j);
            for (int i = low; i <= high; i++) Cell(i, high);
        }
        return triangles;
    }

    public static int RingOf(int cell, int n, int middle)
    {
        int j = cell / n, i = cell % n;
        return Mathf.Max(i >= middle ? i - middle : middle - 1 - i, j >= middle ? j - middle : middle - 1 - j);
    }
}
