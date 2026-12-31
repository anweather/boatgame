using System.Collections.Generic;
using UnityEngine;

// Which island is made before which (brief 561): the nearest shore, but what lies ahead of the crew counts as nearer than it is and what lies astern as farther (AheadCounts), and an island one stands on or is within a stone's throw of comes before all, whichever way one looks. The island maker's worker and the raising of what it knows (MakingTurns) ask the same.
public static class WhoComesFirst
{
    public const float AheadCounts = 0.5f, UnderWay = 1f, AtItsShore = 150f;

    public static float Rank(Vector2 toItsMiddle, float reach, Vector2 going)
    {
        float middle = toItsMiddle.magnitude, away = middle - reach, pace = going.magnitude;
        if (away <= AtItsShore || pace < UnderWay) return away;
        float ahead = Vector2.Dot(toItsMiddle, going) / (middle * pace);
        return AtItsShore + (away - AtItsShore) * (1f - AheadCounts * ahead);
    }
}

public static class MakingTurns
{
    public const int AtOnce = 2;

    public static int Before(IReadOnlyList<(float rank, bool begun)> unmade, int which)
    {
        int before = 0;
        for (int k = 0; k < unmade.Count; k++)
            if (k != which && (unmade[k].rank < unmade[which].rank || unmade[k].rank == unmade[which].rank && k < which)) before++;
        return before;
    }

    public static bool Due(IReadOnlyList<(float rank, bool begun)> unmade, int which, bool forTwo) => !unmade[which].begun && Before(unmade, which) < (forTwo ? AtOnce : 1);

    public static float Nearest(IReadOnlyList<(float rank, bool begun)> unmade)
    {
        float nearest = float.MaxValue;
        foreach (var (rank, _) in unmade) nearest = Mathf.Min(nearest, rank);
        return nearest;
    }
}

public sealed class EyeGoing
{
    public const float Over = 2f, Fastest = 400f;

    Vector2 was;
    double when = double.NaN;

    public Vector2 Pace { get; private set; }

    public Vector2 Look(Vector2 at, double seconds)
    {
        float since = double.IsNaN(when) ? 0f : (float)(seconds - when);
        if (!double.IsNaN(when) && since <= 0f) return Pace;
        var pace = since > 0f ? (at - was) / since : Vector2.zero;
        Pace = pace.magnitude > Fastest ? Vector2.zero : Vector2.Lerp(Pace, pace, Mathf.Clamp01(since / Over));
        (was, when) = (at, seconds);
        return Pace;
    }
}
