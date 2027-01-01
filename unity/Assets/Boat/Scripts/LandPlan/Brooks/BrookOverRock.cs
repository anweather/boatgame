// A brook where it meets an island's cut rock (brief 694): in squares that are the rock's own (BrookSquares) it keeps its bed where the old turf still lies there, and where the rock is cut away its water lies on the rock as that was left, and comes down over an edge in it by steps, each a small fall with its pool. Down a face higher than FallMost it goes unseen, among the stones where the ground begins to break off and out from those at its foot. Water never climbs: a low sill it has cut through, as deep as a brook cuts anywhere, before a higher one it stands as far back as the ground lets it, and a hollow in the rock is a pool; into a pit with no way out it does not run but goes under before it, so that it comes out no higher than it went in. At the shore it ends where the rock is under the sea. Where neither will do it goes in under the stones and comes out below, as every brook does where it cannot lie. A brook that meets no such square is handed back as it was.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class BrookOverRock
{
    public const float Lies = 0.04f, CutAway = 0.3f, Brimful = 0.12f, PoolMost = 0.75f, StepLeast = 0.06f, StepMost = 0.2f, Beside = 0.6f, ShortestLeft = 8f, CutThrough = Brook.DeepestCut, Stands = 0.25f, Uneven = 0.2f, BankAway = 1.3f, FallMost = 6f, SteepAtTheLip = 1.2f, NoHigher = 0.3f, UnderTheSea = -0.4f, Falls = 0.05f;

    const int Lip = 4;

    public static BrookLand Settled(BrookLand land, Func<Vector2, bool> rocks, Func<Vector2, float> top)
    {
        var brooks = new List<Brook>();
        bool any = false;
        foreach (var brook in land.brooks)
        {
            var over = Array.ConvertAll(brook.steps, s => rocks(s.at) && top(s.at) < land.before(s.at) - CutAway);
            any |= Array.Exists(brook.steps, s => rocks(s.at));
            if (Array.IndexOf(over, true) < 0)
            {
                brooks.Add(brook);
                continue;
            }
            brooks.AddRange(Laid(brook, over, land.before, top));
        }
        return any ? new BrookLand(land.seed, brooks, p => rocks(p) ? top(p) : land.before(p), rocks) { biome = land.biome } : land;
    }

    static List<Brook> Laid(Brook brook, bool[] over, Func<Vector2, float> ground, Func<Vector2, float> top)
    {
        var steps = brook.steps;
        int n = steps.Length, whole = n;
        while (n > 1 && Drowned(n - 1) && Drowned(n - 2)) n--;
        var most = new float[n];
        var wants = new float[n];
        for (int k = 0; k < n; k++)
        {
            float high = over[k] ? LiesOn(steps[k], top) : ground(steps[k].at);
            wants[k] = over[k] ? Mathf.Max(high + Lies, Brook.SeaLevel) : steps[k].level;
            most[k] = Mathf.Max(wants[k], over[k] ? high + PoolMost : Mathf.Clamp(Banks(steps[k], ground), high + Brimful, high + PoolMost));
        }
        var parts = new List<Brook>();
        var least = new float[n];
        int to = n;
        for (int k = n - 1; k >= 0; k--)
        {
            least[k] = k + 1 < to ? Mathf.Max(wants[k] - CutThrough, least[k + 1]) : wants[k] - CutThrough;
            if (k + 1 == to || least[k] <= most[k] && wants[k] - wants[k + 1] <= FallMost) continue;
            Keep(k + 1, to);
            for (float below = wants[k + 1] - NoHigher; k > 0 && wants[k] < below;) k--;
            if (wants[k] - wants[k + 1] > FallMost)
                while (k > Lip && wants[k - Lip] - wants[k] > SteepAtTheLip) k--;
            (to, least[k]) = (k + 1, wants[k] - CutThrough);
        }
        Keep(0, to);
        parts.Reverse();
        return parts;

        bool Drowned(int k) => over[k] && top(steps[k].at) < UnderTheSea;

        void Keep(int from, int till)
        {
            if ((till - from) * Brook.Every < ShortestLeft) return;
            var some = new BrookStep[till - from];
            Array.Copy(steps, from, some, 0, some.Length);
            var lies = new float[some.Length];
            for (int k = 0; k < lies.Length; k++) lies[k] = k == 0 ? wants[from] : Mathf.Max(least[from + k], Mathf.Min(lies[k - 1], wants[from + k]));
            InSteps(brook.seed + from, some, lies, over, from, top, till < n);
            parts.Add(brook.Part(some, from > 0 || brook.fromUnder, till < n || n == whole && brook.goesUnder));
        }
    }

    static float Banks(in BrookStep s, Func<Vector2, float> ground)
    {
        var side = new Vector2(-s.way.y, s.way.x) * (s.half + BankAway);
        return Mathf.Min(ground(s.at + side), ground(s.at - side));
    }

    static float LiesOn(in BrookStep s, Func<Vector2, float> top)
    {
        var side = new Vector2(-s.way.y, s.way.x) * (s.half * Beside);
        float a = top(s.at), b = top(s.at + side), c = top(s.at - side);
        float most = Mathf.Max(b, c), lies = Mathf.Max(Mathf.Min(a, most), a - Stands);
        return Mathf.Max(a, most) - lies < Uneven ? Mathf.Max(a, most) : lies;
    }

    static void InSteps(int seed, BrookStep[] s, float[] lies, bool[] over, int from, Func<Vector2, float> top, bool ends)
    {
        float held = float.MaxValue;
        int pool = 0;
        for (int k = 0; k < s.Length; k++)
        {
            bool rock = over[from + k], moved = rock || lies[k] != s[k].level;
            if (!moved)
            {
                if (k > 0 && held > lies[k] + Falls && held < float.MaxValue) Lets(ref s[k - 1], held - lies[k], seed, k);
                held = float.MaxValue;
                continue;
            }
            if (held == float.MaxValue) held = k > 0 ? Mathf.Max(s[k - 1].level, lies[k]) : lies[k];
            float step = Mathf.Lerp(StepLeast, StepMost, RiverNoise.Hash(seed + 21, pool, 1));
            if (held - lies[k] > step)
            {
                if (k > 0) Lets(ref s[k - 1], held - lies[k], seed, k);
                (held, pool) = (lies[k], pool + 1);
            }
            else if (k > 0) s[k - 1].drop = s[k - 1].tongueHalf = 0f;
            s[k].level = held;
            if (rock && held > top(s[k].at)) s[k].deep = Mathf.Clamp(held - top(s[k].at), Lies, PoolMost);
            s[k].still = 1f - s[k].quick;
        }
        if (ends) s[^1].drop = s[^1].tongueHalf = 0f;
    }

    static void Lets(ref BrookStep s, float falls, int seed, int k)
    {
        s.drop = falls;
        s.tongueHalf = s.half * Mathf.Lerp(0.55f, 1f, RiverNoise.Hash(seed + 5, k, 2));
        s.tongueAt = (RiverNoise.Hash(seed + 6, k, 3) * 2f - 1f) * (s.half - s.tongueHalf) * 0.9f;
    }
}
