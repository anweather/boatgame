using System;
using System.Collections.Generic;
using UnityEngine;

// A room of the white salt city as it is being furnished: what of its floor is full, what is kept clear, whether every place one uses is still walked to from the door, and the things set down where there is room, or named as left out.
public sealed class SaltRoom
{
    const float Cell = 0.1f, Body = 0.2f;

    readonly KitRecipe r;
    readonly string home;
    public readonly float x0, z0, x1, z1, floor;
    readonly List<(float x0, float z0, float x1, float z1)> full = new(), clear = new();
    readonly List<Vector2> wanted = new();
    readonly Vector2 door;
    public readonly List<string> leftOut = new();

    public SaltRoom(KitRecipe r, string home, float x0, float z0, float x1, float z1, float floor, Vector2 door)
    {
        this.r = r;
        this.home = home;
        this.x0 = x0;
        this.z0 = z0;
        this.x1 = x1;
        this.z1 = z1;
        this.floor = floor;
        this.door = door;
    }

    public SaltRoom Keep(float ax, float az, float bx, float bz)
    {
        clear.Add((Mathf.Min(ax, bx), Mathf.Min(az, bz), Mathf.Max(ax, bx), Mathf.Max(az, bz)));
        return this;
    }

    public SaltRoom Filled(float ax, float az, float bx, float bz)
    {
        full.Add((Mathf.Min(ax, bx), Mathf.Min(az, bz), Mathf.Max(ax, bx), Mathf.Max(az, bz)));
        return this;
    }

    static bool Meet((float x0, float z0, float x1, float z1) a, (float x0, float z0, float x1, float z1) b) => a.x0 < b.x1 - 0.01f && b.x0 < a.x1 - 0.01f && a.z0 < b.z1 - 0.01f && b.z0 < a.z1 - 0.01f;

    bool Walked((float x0, float z0, float x1, float z1) more, Vector2 front)
    {
        int nx = Mathf.CeilToInt((x1 - x0) / Cell), nz = Mathf.CeilToInt((z1 - z0) / Cell);
        bool Free(int i, int j)
        {
            float x = x0 + (i + 0.5f) * Cell, z = z0 + (j + 0.5f) * Cell;
            bool Hit((float x0, float z0, float x1, float z1) f) => x > f.x0 - Body && x < f.x1 + Body && z > f.z0 - Body && z < f.z1 + Body;
            if (Hit(more)) return false;
            foreach (var f in full)
                if (Hit(f)) return false;
            return true;
        }
        var seen = new bool[nx, nz];
        var todo = new Queue<(int, int)>();
        void Go(int i, int j)
        {
            if (i < 0 || j < 0 || i >= nx || j >= nz || seen[i, j] || !Free(i, j)) return;
            seen[i, j] = true;
            todo.Enqueue((i, j));
        }
        int di = Mathf.Clamp(Mathf.FloorToInt((door.x - x0) / Cell), 0, nx - 1), dj = Mathf.Clamp(Mathf.FloorToInt((door.y - z0) / Cell), 0, nz - 1);
        for (int a = -3; a <= 3; a++)
            for (int b = -3; b <= 3; b++) Go(di + a, dj + b);
        while (todo.Count > 0)
        {
            var (i, j) = todo.Dequeue();
            Go(i + 1, j);
            Go(i - 1, j);
            Go(i, j + 1);
            Go(i, j - 1);
        }
        bool Near(Vector2 p)
        {
            int pi = Mathf.FloorToInt((p.x - x0) / Cell), pj = Mathf.FloorToInt((p.y - z0) / Cell);
            for (int a = -3; a <= 3; a++)
                for (int b = -3; b <= 3; b++)
                    if (pi + a >= 0 && pj + b >= 0 && pi + a < nx && pj + b < nz && seen[pi + a, pj + b]) return true;
            return false;
        }
        if (!Near(front)) return false;
        foreach (var w in wanted)
            if (!Near(w)) return false;
        return true;
    }

    bool Try(string name, float wide, float deep, float x, float z, float turn, Action<KitRecipe> make, bool low)
    {
        bool across = Mathf.Abs(turn) % 180f < 1f;
        float hx = (across ? wide : deep) * 0.5f, hz = (across ? deep : wide) * 0.5f;
        var into = Quaternion.Euler(0f, turn, 0f) * Vector3.forward;
        Vector2 middle = new(x + into.x * deep * 0.5f, z + into.z * deep * 0.5f), front = new(x + into.x * (deep + 0.3f), z + into.z * (deep + 0.3f));
        var box = (middle.x - hx, middle.y - hz, middle.x + hx, middle.y + hz);
        if (box.Item1 < x0 - 0.02f || box.Item2 < z0 - 0.02f || box.Item3 > x1 + 0.02f || box.Item4 > z1 + 0.02f) return false;
        foreach (var f in full)
            if (Meet(f, box)) return false;
        foreach (var f in clear)
            if (Meet(f, box)) return false;
        if (!low && !Walked(box, front)) return false;
        if (!low)
        {
            full.Add(box);
            wanted.Add(front);
        }
        else clear.Add(box);
        SaltThings.Put(r, name, x, floor, z, turn, make);
        return true;
    }

    public SaltRoom Against(int wall, string name, float wide, float deep, Action<KitRecipe> make, float from = 0.5f, bool low = false)
    {
        for (int w = 0; w < 4; w++)
        {
            int side = (wall + w) % 4;
            bool across = side < 2;
            float lo = (across ? x0 : z0) + wide * 0.5f + 0.02f, hi = (across ? x1 : z1) - wide * 0.5f - 0.02f;
            if (hi < lo) continue;
            float start = Mathf.Lerp(lo, hi, from);
            for (float off = 0f; off <= hi - lo + 0.1f; off += 0.12f)
                foreach (float s in new[] { 1f, -1f })
                {
                    float u = start + s * off;
                    if (u < lo - 0.001f || u > hi + 0.001f) continue;
                    var (x, z, turn) = side switch { 0 => (u, z0, 0f), 1 => (u, z1, 180f), 2 => (x0, u, 90f), _ => (x1, u, -90f) };
                    if (Try(name, wide, deep, x, z, turn, make, low)) return this;
                }
        }
        leftOut.Add(name);
        if (!low) r.placed.Add("left out: " + name);
        return this;
    }

    public SaltRoom Middle(string name, float wide, float deep, Action<KitRecipe> make, float u = 0.5f, float v = 0.5f, float turn = 0f, bool low = false)
    {
        for (float off = 0f; off < 2.4f; off += 0.15f)
            for (int k = 0; k < 8; k++)
            {
                float a = k * 0.785398f, x = Mathf.Lerp(x0, x1, u) + Mathf.Cos(a) * off, z = Mathf.Lerp(z0, z1, v) + Mathf.Sin(a) * off - deep * 0.5f;
                if (Try(name, wide, deep, x, z, turn, make, low)) return this;
            }
        leftOut.Add(name);
        if (!low) r.placed.Add("left out: " + name);
        return this;
    }

    public SaltRoom Hung(int wall, string name, float along, float high, Action<KitRecipe> make)
    {
        var (x, z, turn) = wall switch { 0 => (Mathf.Lerp(x0, x1, along), z0, 0f), 1 => (Mathf.Lerp(x0, x1, along), z1, 180f), 2 => (x0, Mathf.Lerp(z0, z1, along), 90f), _ => (x1, Mathf.Lerp(z0, z1, along), -90f) };
        SaltThings.Put(r, name, x, floor + high, z, turn, make);
        return this;
    }

    public SaltRoom Lamp(float u, float v, float under)
    {
        SaltThings.Put(r, "hanging lantern", Mathf.Lerp(x0, x1, u), floor + under, Mathf.Lerp(z0, z1, v), 0f, k =>
        {
            SaltParts.Bar(k, CityLooks.Rope, new Vector3(0f, -0.62f, 0f), Vector3.zero, 0.02f);
            SaltParts.Lantern(k, new Vector3(0f, -0.88f, 0f), 0.3f, false);
        });
        return this;
    }
}
