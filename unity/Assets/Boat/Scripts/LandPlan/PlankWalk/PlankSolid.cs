// What a body and its feet meet on a plank walk (brief 700): one closed slab under all the boards, from inside the rock to the edge, with no slit at the gaps one sees through, so that nobody's foot or leg is caught between board and rock; the footholds are steps in it, the niche's and the hollow's floors part of it. And a rock told by asking whether a place is rock, for the cliffs as the game breaks and draws them.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class PlankSolid
{
    public const float Thick = 0.3f, IntoTheRock = 0.6f;

    public readonly List<Vector3> at = new();
    public readonly List<int> tris = new();

    public PlankSolid(PlankWalk walk, PlankStair stair) : this(walk)
    {
        foreach (var (from, to, up, _) in stair.Treads())
        {
            Vector3 q(float along, float off) => walk.line.Place(along, up, off);
            for (float s = from; s < to - 0.01f; s += PlankFeet.Rung)
            {
                float e = Mathf.Min(s + PlankFeet.Rung, to);
                Box(q(s, stair.Outer(s) - PlankStair.Wide - IntoTheRock), q(e, stair.Outer(e) - PlankStair.Wide - IntoTheRock), q(e, stair.Outer(e) + 0.05f), q(s, stair.Outer(s) + 0.05f));
            }
        }
    }

    public PlankSolid(PlankWalk walk)
    {
        var cuts = new List<float> { 0f };
        for (float s = PlankFeet.Rung; s < walk.length; s += PlankFeet.Rung) cuts.Add(s);
        foreach (var f in walk.footholds) cuts.AddRange(new[] { f.from, f.to });
        cuts.Add(walk.length);
        cuts.Sort();
        for (int k = 1; k < cuts.Count; k++)
            if (cuts[k] - cuts[k - 1] > 0.01f) Slab(walk, cuts[k - 1], cuts[k]);
        Floor(walk, walk.niche);
        Floor(walk, walk.hollow);
    }

    static float Within(PlankWalk walk, float along) => Mathf.Min(walk.rock.Face(along, walk.Up(along)), walk.Inner(along)) - IntoTheRock;

    void Slab(PlankWalk walk, float from, float to)
    {
        float middle = (from + to) * 0.5f, a = walk.Tread(walk.Hewn(middle) ? middle : from + 0.005f), b = walk.Tread(walk.Hewn(middle) ? middle : to - 0.005f);
        Box(walk.line.Place(from, a, Within(walk, from)), walk.line.Place(to, b, Within(walk, to)), walk.line.Place(to, b, walk.Outer(to)), walk.line.Place(from, a, walk.Outer(from)));
    }

    void Floor(PlankWalk walk, PlankRoom room)
    {
        float y = walk.Tread(room.along), face = walk.rock.Face(room.along, room.up + 0.4f), from = room.along - room.half - 0.8f, to = room.along + room.half + 0.8f;
        Box(walk.line.Place(from, y, face - room.deep - 0.2f), walk.line.Place(to, y, face - room.deep - 0.2f), walk.line.Place(to, y, walk.Inner(to)), walk.line.Place(from, y, walk.Inner(from)));
    }

    void Box(Vector3 a, Vector3 b, Vector3 c, Vector3 d)
    {
        int n = at.Count;
        var down = Vector3.down * Thick;
        at.AddRange(new[] { a, b, c, d, a + down, b + down, c + down, d + down });
        foreach (int k in new[] { 0, 1, 2, 0, 2, 3, 4, 6, 5, 4, 7, 6, 3, 2, 6, 3, 6, 7, 0, 5, 1, 0, 4, 5, 1, 5, 6, 1, 6, 2, 0, 3, 7, 0, 7, 4 }) tris.Add(n + k);
        Vector3 up = Vector3.Cross(b - a, c - a);
        if (up.y >= 0f) return;
        for (int k = tris.Count - 36; k < tris.Count; k += 3) (tris[k + 1], tris[k + 2]) = (tris[k + 2], tris[k + 1]);
    }
}

public sealed class PlankAskedRock : IWholeRock
{
    public const float Looks = 14f, Coarse = 0.6f;

    readonly PlankLine line;
    readonly Func<Vector3, bool> rock;
    readonly Dictionary<(int, int), float> known = new();

    public PlankAskedRock(PlankLine line, Func<Vector3, bool> rock) => (this.line, this.rock) = (line, rock);

    public float Face(float along, float up)
    {
        float u = along * 4f, v = up * 4f;
        int i = Mathf.FloorToInt(u), j = Mathf.FloorToInt(v);
        return Mathf.Lerp(Mathf.Lerp(Known(i, j), Known(i + 1, j), u - i), Mathf.Lerp(Known(i, j + 1), Known(i + 1, j + 1), u - i), v - j);
    }

    public const float Beside = 0.3f;

    public float Gone(float along, float up, float half, float high, float deep)
    {
        int gone = 0, asked = 0;
        float face = Face(along, up + 0.4f), wide = half + Beside, tall = high + 2f * Beside;
        for (int k = 0; k < 125; k++)
        {
            float a = wide * (k % 5 - 2) * 0.5f, y = tall * (k / 5 % 5) * 0.25f - Beside, d = 0.6f + (deep + Beside - 0.6f) * (k / 25) * 0.25f;
            if (Mathf.Abs(a) < half && y > 0f && y < high && d < deep) continue;
            asked++;
            if (!rock(line.Place(along + a, up + y, face - d))) gone++;
        }
        return gone / (float)asked;
    }

    float Known(int i, int j)
    {
        if (known.TryGetValue((i, j), out float face)) return face;
        float along = i * 0.25f, up = j * 0.25f, off = Looks;
        while (off > -Looks && !rock(line.Place(along, up, off))) off -= Coarse;
        float a = off, b = off + Coarse;
        for (int k = 0; k < 5; k++)
        {
            float m = (a + b) * 0.5f;
            if (rock(line.Place(along, up, m))) a = m;
            else b = m;
        }
        return known[(i, j)] = (a + b) * 0.5f;
    }
}
