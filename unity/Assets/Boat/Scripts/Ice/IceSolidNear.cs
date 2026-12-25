using System.Collections.Generic;
using UnityEngine;

// Where this machine makes the ice solid (#1380): round each eye it floats a hull for, the camera's and every boat's it runs (IceFaces.HullsRunHere, B228: a domain's master runs a friend's boat up to a couple of kilometres off), never the camera's alone; the drifting ice within DriftWithin of an eye, taken from the camera's laid set where that set holds every piece the eye needs (Covers) and from a small set laid round the eye itself otherwise (AroundReach, laid again past AroundMove or AroundEvery), and the wall's face within a half span of each eye near it, the spans joined into runs of the strip's columns (WallRuns), made again when an eye moves along it (Moved).
public static class IceSolidNear
{
    public const float DriftWithin = 320f, AroundMove = 100f, AroundEvery = 60f, Biggest = 60f, GrowlerMost = 10f;
    public const float AroundReach = DriftWithin + AroundMove + Biggest;

    public static void Eyes(Vector2 camera, System.Action<List<Vector2>> runHere, List<Vector2> into)
    {
        into.Clear();
        into.Add(camera);
        runHere?.Invoke(into);
    }

    public static bool Within(Vector2 at, float reach, IReadOnlyList<Vector2> eyes)
    {
        for (int i = 0; i < eyes.Count; i++)
            if (World.Distance(at, eyes[i]) <= reach) return true;
        return false;
    }

    public static bool Solid(in IceDrift.Piece p, float x, IReadOnlyList<Vector2> eyes) => IceDrift.Solid(p) && Within(new Vector2(x, p.z), DriftWithin + p.size, eyes);

    public static bool IceAbout(Vector2 eye) => IceWall.Line - eye.y < IceDrift.FirstFrom + AroundReach;

    public static bool Covers(Vector2 laidRound, Vector2 eye) => World.Distance(laidRound, eye) + DriftWithin + GrowlerMost <= IceDrift.GrowlerReach;

    public static bool Fresh(Vector2 laidRound, double laidAt, Vector2 eye, double now) => World.Distance(laidRound, eye) <= AroundMove && now - laidAt >= 0.0 && now - laidAt <= AroundEvery;

    public static void WallRuns(float middle, IReadOnlyList<float> xs, float half, List<(int lo, int hi)> into)
    {
        into.Clear();
        int last = IceStrip.Columns - 1;
        for (int i = 0; i < xs.Count; i++)
        {
            if (Mathf.Abs(World.Toward(middle, xs[i])) > IceStrip.Span - half) continue;
            int lo = Mathf.Max(0, IceStrip.ColumnOf(middle, xs[i] - half)), hi = Mathf.Min(last, IceStrip.ColumnOf(middle, xs[i] + half));
            if (hi > lo) into.Add((lo, hi));
        }
        into.Sort((a, b) => a.lo.CompareTo(b.lo));
        int n = 0;
        for (int i = 0; i < into.Count; i++)
        {
            if (n > 0 && into[i].lo <= into[n - 1].hi + 1) into[n - 1] = (into[n - 1].lo, Mathf.Max(into[n - 1].hi, into[i].hi));
            else into[n++] = into[i];
        }
        into.RemoveRange(n, into.Count - n);
    }

    public static bool Overlaps(IReadOnlyList<(int lo, int hi)> runs, int lo, int hi)
    {
        for (int i = 0; i < runs.Count; i++)
            if (lo <= runs[i].hi && hi >= runs[i].lo) return true;
        return false;
    }

    public static bool Moved(IReadOnlyList<float> was, IReadOnlyList<float> now, float by)
    {
        if (was.Count != now.Count) return true;
        for (int i = 0; i < now.Count; i++)
            if (Mathf.Abs(World.Toward(was[i], now[i])) > by) return true;
        return false;
    }
}
