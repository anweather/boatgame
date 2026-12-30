// What a loose thing does when it is thrown, dropped or caught (-between-two), as plain sums and no chance: a torch lights what it passes, a full bucket puts out what it passes and is empty where it lands, a caught fish slips out of the hand until it has been caught three times, an egg breaks, a coconut on a head makes it swim for a moment and nothing more, and what falls in the sea near home comes back a little with each wave.
using UnityEngine;

public static class WhatItDoes
{
    public const float SlipsAfter = 0.55f, HopsUp = 3.1f, HopsOn = 0.5f, BreaksFrom = 2.5f, SpillsFrom = 2.2f, LightsWithin = 1f, DousesWithin = 1.5f, FillsUnder = 0.05f;
    public const double LateCatch = 0.4;
    public const float WobblesFor = 1.1f, WobblesBy = 0.055f, WobblesFrom = 0.3f, HomeFrom = 70f, HomeBy = 0.9f, HomeMost = 0.5f, Feels = 5f;

    public static bool Slips(BetweenTwo all, SharedThing x, in HandsOfOne me, Vector3 ahead, double now)
    {
        var g = x.grips[0];
        return x.kind.slips > 0f && x.mark > 0f && g.who == all.Me && now - g.since >= SlipsAfter && all.LetGo(x, me.Palm(g.hand), ahead * HopsOn + Vector3.up * HopsUp, now);
    }

    public static bool Fills(LooseKind kind, float full, Vector3 at, float sea) => MayFill(kind, full) && at.y < sea - FillsUnder;

    public static bool MayFill(LooseKind kind, float full) => kind == LooseKind.Bucket && full < 1f;

    public const float RestsDryBy = 1f, AsksRestingEvery = 0.25f;

    public static bool AsksTheSea(bool mayFill, bool floats, bool rests, float high, float seaWas, double since) => (mayFill || floats) && !(rests && since < AsksRestingEvery && high > seaWas + RestsDryBy);

    public static bool Breaks(LooseKind kind, Vector3 met, bool wet) => kind == LooseKind.Egg && !wet && met.magnitude > BreaksFrom;

    public static bool Spills(LooseKind kind, float full, Vector3 met) => kind == LooseKind.Bucket && full > 0f && met.magnitude > SpillsFrom;

    public static bool Passed(Vector3 from, Vector3 to, Vector3 at, float within)
    {
        var way = to - from;
        float t = Mathf.Clamp01(Vector3.Dot(at - from, way) / Mathf.Max(1e-6f, way.sqrMagnitude));
        return (from + way * t - at).sqrMagnitude < within * within;
    }

    static (float on, float up) Lively(LooseKind kind) => kind switch
    {
        LooseKind.Coconut => (0.62f, 0.34f),
        LooseKind.Fish => (0.85f, 0.12f),
        LooseKind.Log or LooseKind.Timber or LooseKind.Mast => (1f, 0f),
        LooseKind.Torch or LooseKind.Hook or LooseKind.Oar or LooseKind.MarkPole => (0.35f, 0.12f),
        LooseKind.Bucket or LooseKind.Mould or LooseKind.Basket => (0.5f, 0.22f),
        LooseKind.Egg => (0.7f, 0f),
        LooseKind.MarkStone => (0.1f, 0f),
        _ => (0.25f, 0.05f),
    };

    public static Vector3 GoesOn(LooseKind kind, Vector3 met, bool onAHead, bool wet = false)
    {
        if (wet) return met * 0.35f;
        var (on, up) = Lively(kind);
        return onAHead ? new Vector3(-met.x * 0.18f, 1.6f, -met.z * 0.18f) : new Vector3(met.x * on, Mathf.Abs(met.y) * up, met.z * on);
    }

    public static Vector3 Wobbles(float since, float kilos)
    {
        if (since < 0f || since >= WobblesFor || kilos < WobblesFrom) return Vector3.zero;
        float how = (1f - since / WobblesFor) * WobblesBy * Mathf.Clamp(kilos, 0.6f, 2f);
        return new Vector3(Mathf.Sin(since * 13f), -Mathf.Abs(Mathf.Sin(since * 8f)) * 0.7f, Mathf.Sin(since * 9f + 1f) * 0.5f) * how;
    }

    public static Vector3 HomeWithTheWaves(System.Func<Vector2, float> bed, Vector3 at, float sea, float rising, Vector3 going)
    {
        var here = new Vector2(at.x, at.z);
        var up = new Vector2(bed(here + Vector2.right * Feels) - bed(here - Vector2.right * Feels), bed(here + Vector2.up * Feels) - bed(here - Vector2.up * Feels));
        if (rising <= 0f || at.y > sea + 0.5f || up.sqrMagnitude < 1e-4f) return Vector3.zero;
        up = up.normalized;
        if (going.x * up.x + going.z * up.y > HomeMost) return Vector3.zero;
        return new Vector3(up.x, 0f, up.y) * (HomeBy * Mathf.Clamp01(rising * 3f));
    }
}
