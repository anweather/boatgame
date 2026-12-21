// A made island worn by its age and its weather side (#1301): an age from 0 to 1 from the seed, leaning by biome, and a radial set of valleys carved into the raised ground, each as deep and as far toward the summit as the age and how squarely its slope faces the weather allow: none on a young island, deep and reaching the top on an old one's weather side, shallow or none on its lee.
using System.Collections.Generic;
using UnityEngine;

public sealed class Worn
{
    public const float YoungUnder = 0.3f, Deepest = 0.6f, HeadFrom = 0.35f, WidthLeast = 5f, WidthShare = 0.11f, Wander = 9f;
    const int Salt = 13010;

    public readonly IslandShape shape;
    public readonly Vector2 weather;
    public float age;
    readonly List<float> bearings = new();

    public Worn(IslandShape shape, Vector2 weatherFrom, float age)
    {
        this.shape = shape;
        weather = weatherFrom.normalized;
        this.age = age;
        int seed = shape.recipe.seed;
        int n = 14 + (int)(Seeded.Unit(seed, Salt) * 8f);
        for (int k = 0; k < n; k++) bearings.Add((k + 0.5f + (Seeded.Unit(seed, Salt + 1, k) - 0.5f) * 0.6f) * 360f / n);
    }

    public static float AgeOf(IslandRecipe r)
    {
        float u = Seeded.Unit(r.seed, Salt + 2);
        switch (r.biome.id)
        {
            case "cone": return Mathf.Lerp(0.03f, 0.3f, u);
            case "jungle":
            case "palms": return Mathf.Lerp(0.5f, 0.95f, u);
            default: return Mathf.Lerp(0.25f, 0.8f, u);
        }
    }

    public float Facing(float bearing) => IslandShape.Edge(-0.3f, 0.7f, Vector2.Dot(IslandShape.Compass(bearing), weather));

    public float Wear(float bearing) => age < YoungUnder ? 0f : Mathf.InverseLerp(YoungUnder, 1f, age) * Facing(bearing);

    public float Lift(Vector2 p, float h)
    {
        if (age < YoungUnder || h <= 0f) return h;
        float inland = shape.Inland(p, out float size);
        float u = Mathf.Clamp01(inland / size), r = p.magnitude;
        if (r < 1f) return h;
        float at = IslandShape.Bearing(p) + Wander * shape.Noise(new Vector2(r / 60f, 3.7f));
        float cut = 0f;
        foreach (float b in bearings)
        {
            float w = Wear(b);
            if (w <= 0.02f) continue;
            float off = Mathf.DeltaAngle(at, b) * Mathf.Deg2Rad * r;
            float half = (WidthLeast + WidthShare * size * w) * (1.25f - 0.5f * u);
            if (Mathf.Abs(off) > half) continue;
            float head = HeadFrom + (1f - HeadFrom) * w;
            float along = IslandShape.Edge(0f, 0.12f, u) * (1f - IslandShape.Edge(head - 0.15f, head, u));
            float across = 1f - IslandShape.Edge(0f, half, Mathf.Abs(off));
            cut = Mathf.Max(cut, Deepest * w * along * Mathf.Sqrt(across));
        }
        return h * (1f - cut);
    }

    public Color Paint(Vector2 p, float h, float slope, float peak)
    {
        if (h <= 0f) return new Color(0, 0, 0, 0);
        if (age < YoungUnder) return Color.Lerp(new Color(0.24f, 0.22f, 0.21f), new Color(0.35f, 0.33f, 0.3f), Mathf.Clamp01(h / peak));
        float w = Wear(IslandShape.Bearing(p));
        var green = Color.Lerp(new Color(0.6f, 0.58f, 0.4f), new Color(0.25f, 0.48f, 0.22f), Mathf.Clamp01(w * 1.5f));
        var soil = new Color(0.62f, 0.32f, 0.2f);
        return Color.Lerp(green, soil, Mathf.Clamp01((slope - 0.6f) * 2f) * w);
    }
}
