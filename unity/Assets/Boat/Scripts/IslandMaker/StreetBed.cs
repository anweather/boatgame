using System.Collections.Generic;
using UnityEngine;

// What a city sets into its island's ground, piece by piece (StreetBeds keeps them): a street's bed (StreetBed), its line at the heights it is laid at with the line as it was before, and an open place's level ground (LevelGround, brief 489): a disc at one height, the ground beyond it held within a bank that rises and falls at StreetBeds.Bank from its edge and steepens past SteepFrom, so a deep cut closes within BankReach; a place with a shelf (SquareShelf) keeps that level to the shelf's edge and steps beyond it.
public sealed class StreetBed
{
    public float half;
    public int steps;
    public bool carried;
    public CityStreet street;
    public readonly List<Vector3> path = new(), before = new();

    public int Segments => Mathf.Max(1, path.Count - 1);

    public void Nearest(int k, Vector2 p, out float off, out float y)
    {
        var a3 = path[Mathf.Min(k, path.Count - 1)];
        var b3 = path[Mathf.Min(k + 1, path.Count - 1)];
        var a = new Vector2(a3.x, a3.z);
        var ab = new Vector2(b3.x, b3.z) - a;
        float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
        off = (a + ab * t - p).magnitude - half;
        y = Mathf.Lerp(a3.y, b3.y, t);
    }

    public void Bounds(int k, out Vector2 low, out Vector2 high)
    {
        var a = path[Mathf.Min(k, path.Count - 1)];
        var b = path[Mathf.Min(k + 1, path.Count - 1)];
        float r = half + StreetBeds.Reach;
        low = Vector2.Min(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) - new Vector2(r, r);
        high = Vector2.Max(new Vector2(a.x, a.z), new Vector2(b.x, b.z)) + new Vector2(r, r);
    }
}

public sealed class LevelGround
{
    public const float SteepFrom = 12f, Steepens = 0.6f, BankReach = 18f;
    public Vector2 at;
    public float radius, y;
    public bool fillsTheSea, small;
    public SquareShelf shelf;

    public float Off(Vector2 p) => shelf != null ? shelf.Off(p) : (p - at).magnitude - radius;

    public static float Bank(float off)
    {
        float steep = Mathf.Max(0f, off - SteepFrom);
        return off * StreetBeds.Bank + steep * steep * Steepens;
    }

    public float Banked(float off, float h)
    {
        if (shelf != null) return shelf.Shaped(off, h);
        if (off >= BankReach) return h;
        float bank = Bank(Mathf.Max(0f, off - StreetBeds.Shoulder));
        return Mathf.Clamp(h, y - bank, y + bank);
    }

    public static float Round(List<LevelGround> about, Vector2 p, float h)
    {
        foreach (var l in about)
            if (l.shelf == null) h = l.Banked(l.Off(p), h);
        return Shelved(about, p, h);
    }

    static float Shelved(List<LevelGround> about, Vector2 p, float h)
    {
        float past = float.MaxValue;
        while (true)
        {
            LevelGround next = null;
            float off = float.MinValue;
            foreach (var l in about)
                if (l.shelf != null && l.Off(p) is var o && o < past && o > off) (next, off) = (l, o);
            if (next == null) return h;
            h = next.Banked(off, h);
            past = off;
        }
    }

    public static bool ByAShelf(List<LevelGround> about, Vector2 p)
    {
        foreach (var l in about)
            if (l.shelf != null && l.shelf.Off(p) <= StreetBeds.ShelfReaches) return true;
        return false;
    }
}
