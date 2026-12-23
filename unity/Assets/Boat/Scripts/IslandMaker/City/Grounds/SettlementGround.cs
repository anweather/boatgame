using System;
using System.Collections.Generic;
using UnityEngine;

// The ground a settlement's maker is handed (D56, C162; GLOSSARY: the ground it is handed, site marks): the height at a place, the water and its level, where the ground is wet, its look, the way the prevailing weather comes from, a seed and the bounds the plan may use, with the site's marks (its lane, brook, river or stream as lines, its green as a point, its widths as numbers, a river's reach as a field) in the ground's own frame; filled by a test ground, by the home island's plan and by a made island's shape, so a maker reads this and never a ground by name. SettlementSums are the sums every maker shares, a fixed hash of a place among them.
public interface ISettlementGround
{
    int Seed { get; }
    SettlementBounds Bounds { get; }
    float Water { get; }
    Vector2 Weather { get; }
    float Height(float x, float z);
    float WaterAt(float x, float z);
    bool Wet(float x, float z);
    TestLook Look(float x, float z);
    SiteMarks Marks { get; }
}

public readonly struct SettlementBounds
{
    public readonly Vector2 min, max;

    public SettlementBounds(Vector2 min, Vector2 max)
    {
        this.min = min;
        this.max = max;
    }

    public Vector2 Size => max - min;

    public bool Holds(Vector2 p) => p.x >= min.x && p.x <= max.x && p.y >= min.y && p.y <= max.y;
}

public sealed class SiteMarks
{
    public static readonly SiteMarks None = new();

    readonly Dictionary<string, Vector2[]> lines = new();
    readonly Dictionary<string, Vector2> points = new();
    readonly Dictionary<string, float> numbers = new();
    readonly Dictionary<string, Func<float, float, float>> fields = new();

    public SiteMarks Line(string name, Vector2[] line)
    {
        lines[name] = line;
        return this;
    }

    public SiteMarks Point(string name, Vector2 at)
    {
        points[name] = at;
        return this;
    }

    public SiteMarks Number(string name, float value)
    {
        numbers[name] = value;
        return this;
    }

    public SiteMarks Field(string name, Func<float, float, float> field)
    {
        fields[name] = field;
        return this;
    }

    public Vector2[] LineOf(string name) => lines.TryGetValue(name, out var l) ? l : throw new KeyNotFoundException($"the site has no line {name}");

    public Vector2 PointOf(string name) => points.TryGetValue(name, out var p) ? p : throw new KeyNotFoundException($"the site has no point {name}");

    public float NumberOf(string name) => numbers.TryGetValue(name, out var n) ? n : throw new KeyNotFoundException($"the site has no number {name}");

    public float FieldAt(string name, float x, float z) => fields.TryGetValue(name, out var f) ? f(x, z) : throw new KeyNotFoundException($"the site has no field {name}");

    public bool Has(string name) => lines.ContainsKey(name) || points.ContainsKey(name) || numbers.ContainsKey(name) || fields.ContainsKey(name);
}

public static class SettlementSums
{
    public static float Hash(int x, int y, int salt) => TestGround.Hash(x, y, salt);

    public static float Noise(float x, float y, int salt) => TestGround.Noise(x, y, salt);

    public static Vector2[] Curve(Vector2[] points, int steps) => ForestGround.Curve(points, steps);

    public static float Nearest(Vector2[] line, Vector2 p, out float fromEnd) => ForestGround.Nearest(line, p, out fromEnd);

    public static Vector2 Downhill(ISettlementGround g, float x, float z)
    {
        const float h = 1f;
        return new Vector2(g.Height(x - h, z) - g.Height(x + h, z), g.Height(x, z - h) - g.Height(x, z + h)) / (2f * h);
    }

    public static float Uphill(ISettlementGround g, Vector2 at)
    {
        const float h = 4f;
        float dx = g.Height(at.x + h, at.y) - g.Height(at.x - h, at.y);
        float dz = g.Height(at.x, at.y + h) - g.Height(at.x, at.y - h);
        return Mathf.Atan2(dx, dz) * Mathf.Rad2Deg;
    }
}
