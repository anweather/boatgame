// A room as the light is laid into it (LaidLight): its floor, walls, roof and the doorways and windows it is lit by, from the few numbers its house was planned with, so that what stands in it is as dark as it is. A box turned about its middle, or round where its half deep is nought.
using System.Collections.Generic;
using UnityEngine;

public struct DarkOpening
{
    public Vector3 at;
    public float wide, low, high;
}

public sealed class DarkRoom
{
    public const float Fine = 0.6f, Thick = 0.12f, Beyond = 0.8f, Lap = 0.15f, Cell = 0.3f;
    public const int Most = 40000;
    const int Round = 20;
    static readonly Vector3 Daub = new(0.42f, 0.35f, 0.26f);

    public readonly List<Vector3> at = new(), way = new(), white = new();
    public readonly List<int> tris = new();

    public static LaidPlace Laid(Vector3 floor, float turn, float halfWide, float halfDeep, float high, DarkOpening[] openings, Vector3 white)
    {
        var room = new DarkRoom();
        bool round = halfDeep <= 0f;
        int sides = round ? Round : 4;
        var corner = Corners(sides, turn, halfWide, halfDeep);
        room.walls = corner;
        var into = new List<DarkOpening>[sides];
        for (int k = 0; k < sides; k++) into[k] = new List<DarkOpening>();
        foreach (var o in openings) into[SideOf(corner, sides, o.at - floor)].Add(o);
        for (int k = 0; k < sides; k++) room.Side(floor, corner[k], corner[k + 1], high, into[k], white);
        room.Flat(floor, corner, sides, Vector3.up, white * 0.6f);
        room.Flat(floor + Vector3.up * high, corner, sides, Vector3.down, white * 0.7f);
        room.Flat(floor + Vector3.up * (high + Thick), corner, sides, Vector3.up, white * 0.7f);
        return new LaidPlace { at = room.at.ToArray(), way = room.way.ToArray(), white = room.white.ToArray(), tris = room.tris.ToArray(), rays = 96, evened = 1, holes = System.Array.ConvertAll(openings, o => room.Hole(o, floor, corner, sides, high)), indoors = p => room.Within(p - floor, high) };
    }

    public static DarkBox Box(Vector4 at, Vector4 size, DarkOpening[] openings) => Asked(at, size, openings).Lay();

    public static DarkAsk Asked(Vector4 at, Vector4 size, DarkOpening[] openings)
    {
        var floor = new Vector3(at.x, at.y, at.z);
        float reach = size.z < 0f ? size.x : Mathf.Sqrt(size.x * size.x + size.z * size.z);
        var place = Laid(floor, Mathf.Atan2(size.w, at.w), size.x, size.z < 0f ? 0f : size.z, size.y, openings, Daub);
        var around = new Vector3(reach + Beyond, 0f, reach + Beyond);
        return new DarkAsk { place = place, low = floor - around - Vector3.up * 0.2f, high = floor + around + Vector3.up * (size.y + Beyond), cell = Cell, most = Most, indoors = place.indoors };
    }

    Vector3[] walls;

    bool Within(Vector3 p, float high)
    {
        if (p.y < -Lap || p.y > high + Lap) return false;
        for (int k = 0; k + 1 < walls.Length; k++)
            if (Vector3.Dot(Vector3.Cross(Vector3.up, walls[k + 1] - walls[k]), new Vector3(p.x, 0f, p.z) - walls[k]) > 0f) return false;
        return true;
    }

    LaidHole Hole(DarkOpening o, Vector3 floor, Vector3[] corner, int sides, float high)
    {
        int k = SideOf(corner, sides, o.at - floor);
        var way = (corner[k + 1] - corner[k]).normalized;
        float top = Mathf.Min(o.high, high);
        return new LaidHole { at = floor + corner[k] + way * Vector3.Dot(o.at - floor - corner[k], way) + Vector3.up * ((o.low + top) * 0.5f), across = way * (o.wide * 0.5f), along = Vector3.up * ((top - o.low) * 0.5f) };
    }

    static Vector3[] Corners(int sides, float turn, float halfWide, float halfDeep)
    {
        Vector3 across = new(Mathf.Cos(turn), 0f, Mathf.Sin(turn)), along = new(-across.z, 0f, across.x);
        var corner = new Vector3[sides + 1];
        for (int k = 0; k <= sides; k++)
        {
            float a = (k + 0.5f) * Mathf.PI * 2f / sides, x = Mathf.Cos(a), z = Mathf.Sin(a);
            corner[k] = halfDeep <= 0f ? new Vector3(x, 0f, z) * (halfWide / Mathf.Cos(Mathf.PI / sides)) : across * (halfWide * Mathf.Sign(x)) + along * (halfDeep * Mathf.Sign(z));
        }
        return corner;
    }

    static int SideOf(Vector3[] corner, int sides, Vector3 to)
    {
        to.y = 0f;
        float best = float.MaxValue;
        int side = 0;
        for (int k = 0; k < sides; k++)
        {
            var wall = corner[k + 1] - corner[k];
            float off = (corner[k] + wall * Mathf.Clamp01(Vector3.Dot(to - corner[k], wall) / wall.sqrMagnitude) - to).magnitude;
            if (off < best) (best, side) = (off, k);
        }
        return side;
    }

    void Side(Vector3 floor, Vector3 a, Vector3 b, float high, List<DarkOpening> openings, Vector3 white)
    {
        a += floor;
        b += floor;
        var way = (b - a).normalized;
        float whole = (b - a).magnitude, done = 0f;
        openings.Sort((p, q) => Vector3.Dot(p.at - a, way).CompareTo(Vector3.Dot(q.at - a, way)));
        foreach (var o in openings)
        {
            float middle = Vector3.Dot(o.at - a, way), from = Mathf.Clamp(middle - o.wide * 0.5f, done, whole), till = Mathf.Clamp(middle + o.wide * 0.5f, from, whole);
            if (from > done + 0.01f) Wall(a + way * done, a + way * from, 0f, high, white);
            if (till > from + 0.01f && o.low > 0.02f) Wall(a + way * from, a + way * till, 0f, o.low, white);
            if (till > from + 0.01f && o.high < high - 0.02f) Wall(a + way * from, a + way * till, o.high, high, white);
            done = till;
        }
        if (done < whole - 0.01f) Wall(a + way * done, b, 0f, high, white);
    }

    void Wall(Vector3 a, Vector3 b, float low, float high, Vector3 white)
    {
        var inward = Vector3.Cross(Vector3.up, b - a).normalized;
        inward = -inward;
        Sheet(a + Vector3.up * low, b - a, Vector3.up * (high - low), inward, white);
        Sheet(a + Vector3.up * low - inward * Thick, b - a, Vector3.up * (high - low), -inward, white);
    }

    void Sheet(Vector3 from, Vector3 across, Vector3 along, Vector3 faces, Vector3 white)
    {
        int u = Mathf.Max(1, Mathf.CeilToInt(across.magnitude / Fine)), v = Mathf.Max(1, Mathf.CeilToInt(along.magnitude / Fine)), first = at.Count;
        for (int j = 0; j <= v; j++)
            for (int i = 0; i <= u; i++) Corner(from + across * (i / (float)u) + along * (j / (float)v), faces, white);
        for (int j = 0; j < v; j++)
            for (int i = 0; i < u; i++)
            {
                int a = first + j * (u + 1) + i, b = a + 1, c = a + u + 1;
                tris.AddRange(new[] { a, b, c, b, c + 1, c });
            }
    }

    void Flat(Vector3 middle, Vector3[] corner, int sides, Vector3 faces, Vector3 white)
    {
        const int Rings = 5;
        int first = at.Count;
        for (int r = 0; r <= Rings; r++)
            for (int k = 0; k <= sides; k++) Corner(middle + corner[k] * (r / (float)Rings), faces, white);
        for (int r = 0; r < Rings; r++)
            for (int k = 0; k < sides; k++)
            {
                int a = first + r * (sides + 1) + k, b = a + 1, c = a + sides + 1;
                tris.AddRange(new[] { a, b, c, b, c + 1, c });
            }
    }

    void Corner(Vector3 p, Vector3 faces, Vector3 of)
    {
        at.Add(p);
        way.Add(faces);
        white.Add(of);
    }
}
