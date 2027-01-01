// What a great city has laid over and against an island's broken rock (brief 719), told to the rock's second look for hollows: the skin of its streets and squares, which stays where the rock is cut from under it, and its walls, steps and houses. The look had walked the rock as if none of it stood there, and called a way out what a wall had shut. Everything is kept by the piece, with the square it reaches over, so that a look takes only what lies in it.
using System.Collections.Generic;
using UnityEngine;

public sealed class StandsOnRock
{
    const float Square = 32f, Near = 1.25f, Under = 0.5f, Steps = 0.4f, Head = 2f;

    public readonly System.Func<float, float, float> ground;
    readonly FineGround skin;
    readonly List<(WalkedColumns.Solid solid, Vector2 lo, Vector2 hi)> all = new();
    readonly Dictionary<(int x, int z), List<(float lo, float hi)>> walls = new();

    public StandsOnRock(FineGround skin, System.Func<float, float, float> ground, IEnumerable<WalkedColumns.Solid> town)
    {
        (this.skin, this.ground) = (skin, ground);
        foreach (var s in Skin(skin)) Add(s);
        foreach (var s in town)
        {
            Add(s);
            Walled(s);
        }
    }

    void Walled(WalkedColumns.Solid s)
    {
        for (int t = 0; t + 2 < s.triangles.Count; t += 3)
        {
            Vector3 lo = Vector3.Min(s.triangles[t], Vector3.Min(s.triangles[t + 1], s.triangles[t + 2])), hi = Vector3.Max(s.triangles[t], Vector3.Max(s.triangles[t + 1], s.triangles[t + 2]));
            for (int z = Mathf.CeilToInt(lo.z - Near); z <= Mathf.FloorToInt(hi.z + Near); z++)
                for (int x = Mathf.CeilToInt(lo.x - Near); x <= Mathf.FloorToInt(hi.x + Near); x++) Walled(x, z, lo.y, hi.y);
        }
    }

    void Walled(int x, int z, float lo, float hi)
    {
        if (!walls.TryGetValue((x, z), out var here)) walls[(x, z)] = here = new List<(float, float)>();
        int had = here.FindIndex(w => w.lo <= hi && lo <= w.hi);
        if (had < 0) here.Add((lo, hi));
        else here[had] = (Mathf.Min(here[had].lo, lo), Mathf.Max(here[had].hi, hi));
    }

    public bool Bars(int x, int z, float floor)
    {
        if (Over(x, z, out float street) && street > floor + Under) return true;
        if (!walls.TryGetValue((x, z), out var here)) return false;
        foreach (var (lo, hi) in here)
            if (lo < floor + Head && hi > floor + Steps) return true;
        return false;
    }

    void Add(WalkedColumns.Solid s)
    {
        if (s.triangles.Count == 0) return;
        Vector2 lo = Vector2.one * float.MaxValue, hi = -lo;
        foreach (var p in s.triangles) (lo, hi) = (Vector2.Min(lo, new Vector2(p.x, p.z)), Vector2.Max(hi, new Vector2(p.x, p.z)));
        all.Add((s, lo, hi));
    }

    static List<WalkedColumns.Solid> Skin(FineGround skin)
    {
        var all = new List<WalkedColumns.Solid>();
        var squares = new Dictionary<(int, int), WalkedColumns.Solid>();
        for (int t = 0; skin != null && t < skin.tris.Length; t += 3)
        {
            Vector3 a = skin.verts[skin.tris[t]], b = skin.verts[skin.tris[t + 1]], c = skin.verts[skin.tris[t + 2]];
            var key = (Mathf.FloorToInt(a.x / Square), Mathf.FloorToInt(a.z / Square));
            if (!squares.TryGetValue(key, out var square)) all.Add(squares[key] = square = new WalkedColumns.Solid("worked ground"));
            square.Face(a, b, c);
        }
        return all;
    }

    public void Into(List<WalkedColumns.Solid> solids, Vector2 lo, Vector2 hi)
    {
        foreach (var (solid, from, to) in all)
            if (from.x < hi.x && lo.x < to.x && from.y < hi.y && lo.y < to.y) solids.Add(solid);
    }

    public bool Over(float x, float z, out float high)
    {
        high = 0f;
        return skin != null && skin.HeightAt(new Vector2(x, z), out high);
    }
}
