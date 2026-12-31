using System;
using System.Collections.Generic;
using UnityEngine;

// A long stair of a cliff city is no ruled line (brief 644): where its room lets it, its longest straight flight is broken by a landing to rest on, somewhere past a third of the way up and never at the same share of it, and bends there, to one side or the other. The widest bend its own place asks for is tried first, then the other side, then less, then a landing alone; a stair with room for none of them stays straight. A very long one is broken twice or three times.
public static class StairBends
{
    public const float LandingLong = 1.3f, Steepest = 0.75f, Shortest = 10f, LongestLeft = 15f, FirstShare = 0.34f, LastShare = 0.66f, BendLeast = 0.9f, BendMost = 2.4f;
    public const int MostLandings = 3;
    const int Salt = 6440;

    static Vector2 Flat(Vector3 p) => new(p.x, p.z);

    static Vector3 At(Vector2 p, float y) => new(p.x, y, p.y);

    public static List<Vector3> Rested(List<Vector3> line, Func<List<Vector3>, bool> free)
    {
        float longest = Shortest;
        for (int turn = 0; turn < MostLandings; turn++, longest = LongestLeft)
        {
            int k = LongestClimb(line, out float run);
            if (run < longest || Broken(line, k, free) is not { } bent) return line;
            line = bent;
        }
        return line;
    }

    static List<Vector3> Broken(List<Vector3> line, int k, Func<List<Vector3>, bool> free)
    {
        var a = Flat(line[k - 1]);
        float U(int n) => Seeded.Unit(Salt + n, Mathf.RoundToInt(a.x * 4f), Mathf.RoundToInt(a.y * 4f));
        float share = Mathf.Lerp(FirstShare, LastShare, U(0)), bend = Mathf.Lerp(BendLeast, BendMost, U(1)) * (U(2) < 0.5f ? 1f : -1f);
        foreach (float by in new[] { bend, -bend, bend * 0.5f, -bend * 0.5f, 0f })
            if (Bent(line, k, share, by) is { } bent && free(bent)) return bent;
        return null;
    }

    static int LongestClimb(List<Vector3> line, out float run)
    {
        int longest = 0;
        run = 0f;
        for (int k = 1; k < line.Count; k++)
            if (Mathf.Abs(line[k].y - line[k - 1].y) > 0.05f && (Flat(line[k]) - Flat(line[k - 1])).magnitude is var far && far > run) (longest, run) = (k, far);
        return longest;
    }

    static List<Vector3> Bent(List<Vector3> line, int k, float share, float by)
    {
        Vector2 a = Flat(line[k - 1]), b = Flat(line[k]), way = (b - a).normalized;
        var mid = Vector2.Lerp(a, b, share) + new Vector2(way.y, -way.x) * by;
        Vector2 low = mid - way * (LandingLong * 0.5f), high = mid + way * (LandingLong * 0.5f);
        float first = (low - a).magnitude, second = (b - high).magnitude, rise = line[k].y - line[k - 1].y;
        if (Mathf.Abs(rise) > (first + second) * Steepest) return null;
        float y = line[k - 1].y + rise * first / (first + second);
        var bent = line.GetRange(0, k);
        bent.Add(At(low, y));
        bent.Add(At(high, y));
        bent.AddRange(line.GetRange(k, line.Count - k));
        return bent;
    }
}
