// The rules that make a river of any line water runs down on any island (#1756), so that a river needs no more than where it begins and passes: its level, never climbing and a little under the ground beside it; its width, growing with the way it has come; a fall where the ground is steepest, one in so many metres, each with its pool and a horseshoe of rock round it; sand where it crosses a beach. The valley isle's own river is asked for place by place (ValleyRiver) and takes its falls from here.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class RiverRules
{
    public const float Every = 14f, Under = 0.6f, LeastSlope = 0.002f, FallsFrom = 0.12f, FallsApart = 46f, FallsHigh = 2.4f, BeachUnder = 1.7f, Lowest = -0.35f, HalfFirst = 0.8f, HalfWhole = 3.1f, WholeAfter = 520f;

    public static float HalfAfter(float gone) => Mathf.Lerp(HalfFirst, HalfWhole, Mathf.Sqrt(Mathf.Clamp01(gone / WholeAfter)));

    public static List<RiverAsked> Down(IReadOnlyList<Vector2> line, Func<Vector2, float> ground, float from = 0f)
    {
        var at = new List<Vector2> { line[0] };
        for (int k = 1; k < line.Count; k++)
        {
            int parts = Mathf.Max(1, Mathf.RoundToInt((line[k] - line[k - 1]).magnitude / Every));
            for (int n = 1; n <= parts; n++) at.Add(Vector2.Lerp(line[k - 1], line[k], n / (float)parts));
        }
        var level = new float[at.Count];
        float gone = from, last = FallsApart, highest = float.MaxValue;
        for (int k = 0; k < at.Count; k++)
        {
            float beside = float.MaxValue;
            for (int r = -1; r <= 1; r++)
                for (int o = -1; o <= 1; o++) beside = Mathf.Min(beside, ground(at[k] + new Vector2(r, o) * 3f));
            float step = k > 0 ? (at[k] - at[k - 1]).magnitude : 0f;
            level[k] = highest = Mathf.Min(highest - step * LeastSlope, Mathf.Max(beside, Lowest) - Mathf.Min(Under, Mathf.Max(beside, 0f) * 0.4f));
        }
        var asked = new List<RiverAsked>();
        for (int k = 0; k < at.Count; k++)
        {
            if (k > 0) gone += (at[k] - at[k - 1]).magnitude;
            last += Every;
            float half = HalfAfter(gone), falls = 0f;
            float drop = k + 1 < at.Count ? level[k] - level[k + 1] : 0f;
            if (drop / Every > FallsFrom && drop > FallsHigh * 0.7f && last > FallsApart && k > 1 && level[k + 1] > 2f)
            {
                falls = Mathf.Min(FallsHigh, drop * 0.75f);
                last = 0f;
            }
            asked.Add(new RiverAsked(at[k].x, at[k].y, level[k], half, falls > 0f ? 0f : 0.9f, level[k] < BeachUnder && ground(at[k]) < BeachUnder + 0.8f && k > at.Count / 2, falls));
        }
        return asked;
    }

    public static RiverStill Head(RiverCourse course)
    {
        var first = course.steps[0];
        return new RiverStill { name = "head of the " + course.name, kind = RiverStill.Kind.Lake, at = first.at - first.way * 3f, half = new Vector2(5f, 4f) + Vector2.one * first.half, level = first.level, deep = 0.9f, shelf = 0.16f, ragged = 1.6f, seed = course.seed + 9 };
    }

    public static void WithFalls(RiverLand land, RiverCourse course)
    {
        for (int k = 0; k < course.falls.Count; k++)
        {
            var fall = course.falls[k];
            if (fall.bent) continue;
            var pool = new RiverStill { name = "under a fall", kind = RiverStill.Kind.UnderAFall, lip = fall.at, falls = fall.way, brim = fall.half * 0.85f, at = fall.at + fall.way * (Round(fall) * 0.72f), half = Vector2.one * Round(fall), level = fall.foot, deep = 0.55f + 0.36f * fall.High, shelf = 0.55f, ragged = 0.35f, seed = course.seed + 5 * k + 2 };
            land.stills.Add(pool);
            var wall = Horseshoe(land, fall, pool, course.seed + 70 + k * 20, out var wings);
            land.walls.Add(wall);
            RiverCrags.BareBanks(land, wall, wings, course.seed + 300 + k * 20);
            RiverCrags.Ledges(land, fall, course.seed + 77 + k * 20);
        }
    }

    static float Round(RiverFall fall) => Mathf.Max(fall.half * 1.35f, 0.6f + 0.95f * fall.High);

    static RiverWall Horseshoe(RiverLand land, RiverFall fall, RiverStill pool, int seed, out RiverWings wings)
    {
        const int Parts = 26;
        var wall = new RiverWall { foot = fall.foot - 0.7f, blocks = 0.42f, leans = 0.35f, seed = seed };
        var left = new Vector2(-fall.way.y, fall.way.x);
        for (int k = 0; k <= Parts; k++)
        {
            float turn = (0.5f - k / (float)Parts) * 0.58f;
            var way = left * -RiverNoise.Wave(turn) - fall.way * RiverNoise.Wave(turn + 0.25f);
            wall.line.Add(pool.at + way.normalized * (pool.half.x + 0.55f));
        }
        var out_ = wings = RiverCrags.Wings(land, fall, wall, seed);
        wall.top = p =>
        {
            var off = p - fall.at;
            float aside = Mathf.Abs(off.x * left.x + off.y * left.y), behind = RiverCrags.Shelf(land, p, (p - pool.at).normalized);
            if (out_.On(p, out float ledge)) return ledge;
            return Mathf.Lerp(fall.top - 0.16f, Mathf.Max(behind + 0.12f, fall.foot + 0.2f), RiverNoise.Ease(fall.half * 0.75f, fall.half + 0.9f, aside));
        };
        wall.footAt = p => out_.On(p, out _) ? land.At(p + out_.Facing(p) * 1.4f).ground - 0.9f : wall.foot;
        wall.under = p => land.At(p).ground;
        (wall.sprayFrom, wall.sprayTo, wall.sprayWide) = (fall.at + fall.way, 2.5f + 1.7f * fall.High, fall.half);
        (wall.gateHalf, wall.gateWay) = (fall.half, fall.way);
        return wall;
    }
}
