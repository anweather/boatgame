using System.Collections.Generic;
using UnityEngine;

// The way up an island of pools (brief 419) as its maker finds it, half a metre at a time: from the landing over the sand and on to the stone, by the basins and not by the wood, over nothing steeper than a body climbs with ease and nowhere its shoulders do not fit, to the mouth of the cleft; toward the cleft wherever it can, so not the shortest there is. None means the basins shut themselves off, and the island lays them again (PoolIsle).
public static class PoolWay
{
    public const float Step = 0.5f, Steepest = 1.2f, Drops = 0.7f, Shoulder = 0.7f, SandTo = 105f, Verge = 6f, SandDeep = 34f, Shut = 9000f, IntoTheCleft = 6f, Eager = 6f;
    const int MostTried = 240000, Row = 16384;

    public static bool InTheWood(PoolIsle isle, Vector2 p) => isle.Fan(p) < -Verge && ((p - isle.landing).magnitude > SandTo || isle.Inland(p) > SandDeep);

    public static float Ground(PoolIsle isle, Vector2 p)
    {
        float y = isle.Top(p);
        bool shut = y < 0.05f || InTheWood(isle, p) || isle.AnyCrag(p) && isle.Crag(new Vector3(p.x, y + 1.1f, p.y)) > -0.12f;
        return shut ? Shut : y;
    }

    public static List<Vector2> Find(PoolIsle isle)
    {
        var goal = isle.source - isle.way * IntoTheCleft;
        var high = new Dictionary<int, float>();
        var from = new Dictionary<int, int>();
        var far = new Dictionary<int, float>();
        var open = new List<List<int>>();
        Vector2 At(int c) => new Vector2(c % Row - Row / 2, c / Row - Row / 2) * (Step * 0.5f);
        float High(int c) => high.TryGetValue(c, out float known) ? known : high[c] = Ground(isle, At(c));
        void Open(int c, float gone)
        {
            int into = (int)(gone + Eager * (At(c) - goal).magnitude);
            while (open.Count <= into) open.Add(new List<int>());
            open[into].Add(c);
        }
        int start = (2 * Mathf.RoundToInt(isle.landing.y / Step) + Row / 2) * Row + 2 * Mathf.RoundToInt(isle.landing.x / Step) + Row / 2;
        far[start] = 0f;
        Open(start, 0f);
        for (int b = 0; b < open.Count && high.Count < MostTried; b++)
            while (open[b].Count > 0)
            {
                int c = open[b][^1];
                open[b].RemoveAt(open[b].Count - 1);
                if ((At(c) - goal).magnitude < Step) return Back(c, start, from, At);
                for (int k = 0; k < 8; k++) Go(isle, c, k, High, At, far, from, Open, ref b);
            }
        return null;
    }

    static readonly int[] Beside = { 1, -1, Row, -Row };
    static readonly int[] East = { 1, -1, 0, 0, 1, 1, -1, -1 }, North = { 0, 0, 1, -1, 1, -1, 1, -1 };

    static void Go(PoolIsle isle, int c, int k, System.Func<int, float> high, System.Func<int, Vector2> at, Dictionary<int, float> far, Dictionary<int, int> from, System.Action<int, float> open, ref int bucket)
    {
        int between = c + East[k] + Row * North[k], next = 2 * between - c;
        float run = k < 4 ? Step : Step * 1.41421356f, gone = far[c] + run;
        if (far.TryGetValue(next, out float was) && was <= gone + 0.01f) return;
        float a = high(c), b = high(next);
        if (b >= Shut || !Climbs(a, b, run)) return;
        float half = high(between);
        if (half >= Shut || !Climbs(a, half, run * 0.5f) || !Climbs(half, b, run * 0.5f)) return;
        foreach (int side in Beside)
            if (high(next + side) is var by && by > b + Shoulder && by < Shut) return;
        far[next] = gone;
        from[next] = c;
        open(next, gone);
        bucket = Mathf.Min(bucket, (int)(gone + Eager * (at(next) - (isle.source - isle.way * IntoTheCleft)).magnitude));
    }

    static bool Climbs(float from, float to, float run) => to - from < Steepest * run + 0.04f && from - to < Drops;

    static List<Vector2> Back(int c, int start, Dictionary<int, int> from, System.Func<int, Vector2> at)
    {
        var way = new List<Vector2> { at(c) };
        while (c != start) way.Add(at(c = from[c]));
        var up = new List<Vector2>();
        for (int k = way.Count - 1; k >= 0; k--) up.Add(way[k]);
        return up;
    }
}
