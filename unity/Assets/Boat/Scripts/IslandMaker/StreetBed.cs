using System.Collections.Generic;
using UnityEngine;

// What a city sets into its island's ground, piece by piece (StreetBeds keeps them): a street's bed (StreetBed), its line at the heights it is laid at with the line as it was before, and an open place's level ground (LevelGround, brief 489): a disc at one height, the ground beyond it held within a bank that rises and falls at StreetBeds.Bank from its edge and steepens past SteepFrom, so a deep cut closes within BankReach; a bed's stretches lie ready as plain numbers (Flat) from when it is added, for its path stays as it is from then on; a place with a shelf (SquareShelf) keeps that level to the shelf's edge and steps beyond it.
public sealed class StreetBed
{
    public float half;
    public int steps;
    public bool carried;
    public float under = StreetBeds.DrawnUnder;
    public CityStreet street;
    public readonly List<Vector3> path = new(), before = new();

    public int Segments => Mathf.Max(1, path.Count - 1);

    public readonly float[][] walls = new float[2][];
    public float[] along, stands;

    public float Stands(int k, Vector2 p)
    {
        if (stands == null) return 0f;
        Vector3 a = path[Mathf.Min(k, path.Count - 1)], b = path[Mathf.Min(k + 1, path.Count - 1)];
        Vector2 ab = new(b.x - a.x, b.z - a.z);
        return Mathf.Lerp(stands[Mathf.Min(k, stands.Length - 1)], stands[Mathf.Min(k + 1, stands.Length - 1)], Vector2.Dot(p - new Vector2(a.x, a.z), ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
    }

    public float Length => along[along.Length - 1];

    public void Measured()
    {
        flat = null;
        along = new float[path.Count];
        for (int k = 1; k < path.Count; k++) along[k] = along[k - 1] + new Vector2(path[k].x - path[k - 1].x, path[k].z - path[k - 1].z).magnitude;
    }

    public float Walled(int k, Vector2 p)
    {
        if (walls[0] == null && walls[1] == null) return 0f;
        Vector3 a = path[Mathf.Min(k, path.Count - 1)], b = path[Mathf.Min(k + 1, path.Count - 1)];
        Vector2 d = p - new Vector2(a.x, a.z), ab = new(b.x - a.x, b.z - a.z);
        var on = walls[d.x * ab.y - d.y * ab.x > 0f ? 1 : 0];
        if (on == null) return 0f;
        float t = Mathf.Clamp01(Vector2.Dot(d, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), at = Mathf.Min((along[k] + t * (along[Mathf.Min(k + 1, along.Length - 1)] - along[k])) / EarthRuns.Every, on.Length - 1.001f);
        int i = Mathf.Max(0, Mathf.FloorToInt(at));
        return Mathf.Lerp(on[i], on[Mathf.Min(i + 1, on.Length - 1)], at - i);
    }

    const int PerSegment = 7;
    [System.NonSerialized] float[] flat;

    float[] Flat()
    {
        var made = new float[Segments * PerSegment];
        for (int k = 0; k < Segments; k++)
        {
            Vector3 a = path[Mathf.Min(k, path.Count - 1)], b = path[Mathf.Min(k + 1, path.Count - 1)];
            var ab = new Vector2(b.x, b.z) - new Vector2(a.x, a.z);
            int s = k * PerSegment;
            (made[s], made[s + 1], made[s + 2], made[s + 3], made[s + 4], made[s + 5], made[s + 6]) = (a.x, a.z, ab.x, ab.y, Mathf.Max(ab.sqrMagnitude, 1e-6f), a.y, b.y);
        }
        return made;
    }

    public void Nearest(int k, Vector2 p, out float off, out float y) => NearestWithin(k, p, float.MaxValue, out off, out y);

    public bool NearestWithin(int k, Vector2 p, float reach, out float off, out float y)
    {
        var f = flat ??= Flat();
        int s = k * PerSegment;
        float ax = f[s], ay = f[s + 1], bx = f[s + 2], by = f[s + 3], t = ((p.x - ax) * bx + (p.y - ay) * by) / f[s + 4];
        if (t < 0f) t = 0f;
        else if (t > 1f) t = 1f;
        float x = ax + bx * t - p.x, z = ay + by * t - p.y, d = x * x + z * z, most = reach + half + LineBox.Slack;
        (off, y) = (float.MaxValue, 0f);
        if (d > most * most) return false;
        off = Mathf.Sqrt(d) - half;
        y = f[s + 5] + (f[s + 6] - f[s + 5]) * t;
        return true;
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

    public float Banked(Vector2 p, float off, float h)
    {
        if (shelf != null) return shelf.Shaped(p, off, h);
        if (off >= BankReach) return h;
        float bank = Bank(Mathf.Max(0f, off - StreetBeds.Shoulder));
        return Mathf.Clamp(h, y - bank, y + bank);
    }

    public static float Round(List<LevelGround> about, Vector2 p, float h)
    {
        foreach (var l in about)
            if (l.shelf == null) h = l.Banked(p, l.Off(p), h);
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
            h = next.Banked(p, off, h);
            past = off;
        }
    }
}
