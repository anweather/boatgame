// Things let go in the surf (#1686, step 4): a swimmer who swims straight back, goes aside first or only floats, a raft rowed out and in by the gap and beside it, and a log, each stepped through the surf's own sway and the steady stream, and where they were each second.
using System;
using System.Collections.Generic;
using UnityEngine;

public sealed class Track
{
    public readonly List<Vector2> path = new();
    public float time, furthest, backIn = float.PositiveInfinity;
    public bool there;
}

public static class Tracks
{
    public const float Swims = 1.2f, SwimsHard = 1.62f, SwayCarries = 0.6f, StandsIn = 1f, Aside = 20f, FloatsFrom = 0.6f, Clear = 1.1f, WellIn = 0.7f, Step = 0.1f, Beside = 40f;

    static Track Run(RipFlow flow, Vector2 from, double began, float most, float sway, Func<Vector2, Vector2> own, Func<Vector2, bool> there)
    {
        var track = new Track();
        var at = from;
        int steps = Mathf.RoundToInt(most / Step);
        for (int n = 0; n <= steps; n++)
        {
            double now = began + n * Step;
            track.time = n * Step;
            track.furthest = Mathf.Max(track.furthest, flow.Off(at));
            if (track.furthest > flow.surfWide * Clear && flow.Off(at) < flow.surfWide * WellIn) track.backIn = Mathf.Min(track.backIn, track.time);
            if (n % 10 == 0) track.path.Add(at);
            if (there(at))
            {
                track.there = true;
                return track;
            }
            at += (own(at) + flow.Steady(at, now) + flow.Sway(at, now) * sway) * Step;
        }
        return track;
    }

    static Vector2 Break(RipFlow flow, float beside) => new(flow.beach.at + beside, flow.beach.Edge(flow.beach.at + beside) - flow.surfWide);

    static bool Stands(RipFlow flow, Vector2 at) => flow.Depth(at) < StandsIn;

    public static Track StraightIn(RipFlow flow, double began, float most, float beside = 0f, float swims = Swims) =>
        Run(flow, Break(flow, beside), began, most, SwayCarries, _ => Vector2.up * swims, p => Stands(flow, p));

    public static Track AsideFirst(RipFlow flow, double began, float most, float beside = 0f)
    {
        float far = flow.beach.at + beside + Aside;
        bool past = false;
        return Run(flow, Break(flow, beside), began, most, SwayCarries, p => (past |= p.x >= far) ? Vector2.up * Swims : Vector2.right * Swims, p => Stands(flow, p));
    }

    public static Track Floating(RipFlow flow, double began, float most, float beside, float outShare = 1f) =>
        Run(flow, new Vector2(flow.beach.at + beside, flow.beach.Edge(flow.beach.at + beside) - flow.surfWide * outShare), began, most, SwayCarries, _ => Vector2.zero, p => Stands(flow, p));

    public static Track Log(RipFlow flow, double began, float most, float beside, float outShare) =>
        Run(flow, new Vector2(flow.beach.at + beside, flow.beach.Edge(flow.beach.at + beside) - flow.surfWide * outShare), began, most, 1f, _ => Vector2.zero, p => flow.Depth(p) < 0.25f);

    static float Shore(RipFlow flow, float along)
    {
        float off = 0f;
        while (flow.Depth(new Vector2(along, flow.beach.Edge(along) - off)) < FloatsFrom) off += 0.25f;
        return off;
    }

    public static Track Out(RipFlow flow, double began, float rows, float beside, float most)
    {
        float along = flow.beach.at + beside;
        return Run(flow, new Vector2(along, flow.beach.Edge(along) - Shore(flow, along)), began, most, 1f, p => Kept(p, along, -rows), p => flow.Off(p) > flow.surfWide * Clear);
    }

    public static Track In(RipFlow flow, double began, float rows, float beside, float most)
    {
        float along = flow.beach.at + beside, shore = Shore(flow, along);
        return Run(flow, new Vector2(along, flow.beach.Edge(along) - flow.surfWide * Clear), began, most, 1f, p => Kept(p, along, rows), p => flow.Off(p) < shore);
    }

    static Vector2 Kept(Vector2 at, float along, float rows)
    {
        float aside = Mathf.Clamp((along - at.x) * 0.2f, -0.5f, 0.5f) * Mathf.Abs(rows);
        return new Vector2(aside, Mathf.Sign(rows) * Mathf.Sqrt(rows * rows - aside * aside));
    }
}
