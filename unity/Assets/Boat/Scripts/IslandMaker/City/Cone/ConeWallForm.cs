using System.Collections.Generic;
using UnityEngine;

// The form of a wall the cone's pen draws (ConePen.Wall): its line, its courses, its holes and their frames.
public sealed class ConeHole
{
    public float at, sill, wide, high, border = 0.17f;
    public bool round = true;
    public string trim = "cone.pumice", glass, bars = "cone.ohia";

    public float From => at - wide * 0.5f;
    public float To => at + wide * 0.5f;
    public float Top => sill + high;
    public float Spring => round ? Top - Mathf.Min(wide * 0.5f, high * 0.8f) : Top;

    public float Head(float x)
    {
        if (!round) return Top;
        float u = Mathf.Clamp((x - at) / (wide * 0.5f), -1f, 1f);
        return Spring + (Top - Spring) * Mathf.Sqrt(Mathf.Max(0f, 1f - u * u));
    }
}

public sealed class ConeWallForm
{
    public Vector3 from, along = Vector3.right, face = Vector3.back;
    public float length, high, thick = 0.42f, batter = 0.3f, course = 0.4f, stone = 0.85f, cap;
    public string[] tones = ConePen.Lavas, above;
    public float aboveFrom = 99f;
    public string inner = ConePen.Plaster, innerLow;
    public bool lined = true;
    public float lineHigh, band = -1f;
    public string bandLook;
    public readonly List<ConeHole> holes = new();
    public int seed;
}

public readonly struct ConeCell
{
    public readonly float xMin, yMin, xMax, yMax;

    public ConeCell(float x, float y, float wide, float high)
    {
        xMin = x;
        yMin = y;
        xMax = x + wide;
        yMax = y + high;
    }
}
