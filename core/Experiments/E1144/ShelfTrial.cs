using UnityEngine;

// The trial shelf cloud of experiment #1144 and a plain stand-in for the storm it rides on, as shares of cloud and rain at a point: a storm's rain (its disc, base to sea), its dark deck and its tower leaning downwind as the game's do (2.5 km by the top of the sky), and the shelf, a wedge under the base on the side the storm drifts to, its lip on the gust front (#1142), its underside near level, its top sloping down from the storm's base to the lip, in layers.
public static class ShelfTrial
{
    public const float Base = Sky.DefaultCloudBase, Top = Sky.DefaultCloudTop, Lean = 2500f, DeckThick = 950f;
    public const float Bottom = 500f, LipTop = 800f, InnerTop = 1700f, Lead = 1000f, Fades = 180f;

    public struct Storm
    {
        public Vector2 at, way;
        public float radius, size, summit;
    }

    public static Storm Of(Vector2 at, Vector2 way, float size) =>
        new() { at = at, way = way.normalized, size = size, radius = Storms.Radius(size), summit = Mathf.Lerp(Base + 3500f, Top, Mathf.InverseLerp(0.3f, 0.85f, size)) };

    public static float Strength(float size) => S(Storms.ShowerBelow, 0.45f, size);

    public static float Rain(in Storm s, Vector3 p) => p.y > Base ? 0f : S(s.radius + 150f, s.radius - 150f, Off(s, p).magnitude) * Mathf.Lerp(0.5f, 1f, s.size);

    public static float Cloud(in Storm s, Vector3 p)
    {
        if (p.y < Base || p.y > s.summit) return 0f;
        var lean = s.way * ((p.y - Base) / (Top - Base) * Lean);
        float d = (new Vector2(p.x, p.z) - lean - s.at).magnitude;
        float bulge = 500f * (Lumps(p / 2600f) - 0.5f) + 260f * (Lumps(p / 900f) - 0.5f);
        float deck = p.y < Base + DeckThick ? S(s.radius + 200f, s.radius - 200f, d + bulge) : 0f;
        float up = (p.y - Base) / (s.summit - Base), wide = s.radius * Mathf.Lerp(0.8f, 0.5f, up) * (up > 0.85f ? 1.35f : 1f);
        float tower = S(wide + 150f, wide - 150f, d + bulge) * S(1f, 0.94f, up);
        return Mathf.Max(deck, tower);
    }

    public static float Shelf(in Storm s, Vector3 p, float lead = Lead)
    {
        if (p.y < Bottom - 100f || p.y > InnerTop) return 0f;
        float strength = Strength(s.size);
        if (strength <= 0f) return 0f;
        var off = Off(s, p);
        float d = off.magnitude;
        if (d < s.radius - 300f || d > s.radius + lead) return 0f;
        float side = S(0.15f, 0.55f, Vector2.Dot(off, s.way) / Mathf.Max(d, 1f));
        if (side <= 0f) return 0f;
        float x = Mathf.Clamp01((d - s.radius) / lead), ragged = 90f * (Lumps(p / 700f) - 0.5f);
        float top = Mathf.Lerp(InnerTop, LipTop, Mathf.Pow(x, 0.7f)) * Mathf.Lerp(0.75f, 1f, side) + ragged;
        float bottom = Bottom + ragged * 0.6f + 120f * x * x;
        float layers = 0.75f + 0.25f * Mathf.Sin((p.y - 250f * x) / 45f);
        return strength * side * layers * S(bottom, bottom + 60f, p.y) * S(top, top - 60f, p.y) * S(1f, 1f - Fades / lead, x);
    }

    static Vector2 Off(in Storm s, Vector3 p) => new Vector2(p.x, p.z) - s.at;

    static float S(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    static float Lumps(Vector3 q)
    {
        int x0 = Mathf.FloorToInt(q.x), y0 = Mathf.FloorToInt(q.y), z0 = Mathf.FloorToInt(q.z);
        float fx = S(0f, 1f, q.x - x0), fy = S(0f, 1f, q.y - y0), fz = S(0f, 1f, q.z - z0);
        float V(int x, int y, int z) => Seeded.Cell(1, x, y, 1144 + z);
        float a = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0), V(x0 + 1, y0, z0), fx), Mathf.Lerp(V(x0, y0 + 1, z0), V(x0 + 1, y0 + 1, z0), fx), fy);
        float b = Mathf.Lerp(Mathf.Lerp(V(x0, y0, z0 + 1), V(x0 + 1, y0, z0 + 1), fx), Mathf.Lerp(V(x0, y0 + 1, z0 + 1), V(x0 + 1, y0 + 1, z0 + 1), fx), fy);
        return Mathf.Lerp(a, b, fz);
    }
}
