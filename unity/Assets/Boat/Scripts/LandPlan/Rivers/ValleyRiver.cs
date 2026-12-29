// The valley isle's river (#1756): what the 5e game's file has as a painted stripe from the walled rock to the lake, made a river from its spring under that rock to the sea: down the slope in steps and over two falls, across the stones it has filled the valley with, in bends through the meadow, into the lake and out of it through the ridge, and along behind a spit of sand to its mouth; a brook to the lake from the west, a rill to the river from the east. The rock over the spring stands as a wall of its own (RiverWall), with a hollow where the water comes out.
using System;
using System.Collections.Generic;
using UnityEngine;

public static class ValleyRiver
{
    public const int Seed = 1756;
    public const float SpringLevel = 39.9f, LakeLevel = 2.7f, SeawardFrom = 318f;

    public static readonly Vector2 Spring = new(124f, 228f), Lake = new(31f, -150f), LakeHalf = new(90f, 50f), Mouth = new(236f, -190f), End = new(127f, 216f);

    static readonly RiverAsked[] Down =
    {
        new(124f, 224f, 39.9f, 2.6f, 0f), new(123f, 217f, 39.88f, 2.2f, 0f), new(120f, 211f, 39.3f, 1.6f, 0.3f), new(108f, 203f, 36.4f, 1.6f, 0.4f), new(95f, 191f, 32.2f, 1.7f, 0.4f, falls: 1.3f), new(100f, 175f, 25.6f, 1.8f, 0.4f), new(114f, 166f, 21.6f, 1.9f, 0.3f), new(112f, 158f, 19.6f, 2.0f, 0f, falls: 4.8f),
        new(110f, 148f, 14.6f, 2.3f, 0.3f), new(112f, 124f, 11.9f, 2.3f, 0.8f), new(118f, 98f, 9.3f, 2.4f), new(110f, 72f, 7.6f, 2.6f), new(102f, 48f, 6.3f, 2.7f), new(100f, 18f, 5.1f, 2.8f), new(90f, -12f, 4.35f, 2.9f), new(96f, -45f, 3.65f, 3.0f), new(94f, -78f, 3.1f, 3.0f), new(86f, -104f, 2.74f, 3.1f, 0.4f), new(74f, -122f, 2.7f, 3.4f, 0f),
    };

    static readonly RiverAsked[] Out =
    {
        new(80f, -166f, 2.7f, 3.2f, 0f), new(94f, -182f, 2.68f, 3.0f, 0.3f), new(114f, -204f, 2.3f, 2.9f, 0.5f), new(136f, -224f, 1.6f, 3.1f, 0.5f), new(156f, -238f, 0.95f, 3.5f, 0.3f), new(172f, -236f, 0.55f, 4.4f, 0.2f, true), new(188f, -218f, 0.36f, 5.4f, 0.2f, true), new(201f, -200f, 0.3f, 4.8f, 0.2f, true), new(217f, -195f, 0.24f, 3.8f, 0.2f, true), new(238f, -205f, 0.05f, 3.6f, 0.1f, true), new(254f, -216f, -0.25f, 6f, 0f, true),
    };

    static readonly RiverAsked[] East = { new(204f, 66f, 21f, 0.55f, 0.6f), new(184f, 71f, 13.2f, 0.6f, 0.6f), new(164f, 66f, 10.2f, 0.7f, 0.8f), new(140f, 70f, 8.6f, 0.8f, 1f), new(112f, 64f, 7.25f, 0.9f, 0.3f) };

    static readonly RiverAsked[] West = { new(-196f, 24f, 14f, 0.5f, 0.6f), new(-170f, 12f, 8.2f, 0.6f, 0.7f), new(-134f, -18f, 5.6f, 0.8f, 1.2f), new(-98f, -52f, 4.4f, 0.9f, 1.3f), new(-72f, -92f, 3.5f, 1f, 1.1f), new(-44f, -122f, 2.72f, 1.1f, 0.3f), new(-28f, -136f, 2.7f, 1.3f, 0f) };

    public static RiverLand Of(Func<Vector2, float> before)
    {
        var main = new RiverCourse("river", Seed, Down);
        var falls = main.falls;
        var courses = new List<RiverCourse> { main, new("outlet", Seed + 100, Out), new("rill", Seed + 200, East), new("brook", Seed + 300, West) };
        var stills = new List<RiverStill>
        {
            new() { name = "spring", kind = RiverStill.Kind.Spring, at = Spring, half = new Vector2(9.5f, 8f), level = SpringLevel, deep = 6f, shelf = 0.3f, ragged = 1.2f, seed = Seed + 1 },
            Under(falls[0], 2.6f, 1.3f, 2),
            Under(falls[1], 5.2f, 2.3f, 4),
            new() { name = "lake", kind = RiverStill.Kind.Lake, at = Lake, half = LakeHalf, level = LakeLevel, deep = 4.2f, shelf = 0.075f, ragged = 4.5f, seed = Seed + 6 },
        };
        var more = new List<RiverSource>();
        for (int k = 0; k < 28; k++)
        {
            float turn = k / 28f;
            var way = new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn));
            var rim = Lake + new Vector2(way.x * (LakeHalf.x + 6f), way.y * (LakeHalf.y + 6f));
            more.Add(new RiverSource { at = rim, high = LakeLevel + 0.75f, slope = 0.03f });
        }
        var land = new RiverLand(Seed, before, courses, stills, more, Worked) { seaward = Seaward };
        var rock = new RiverWall { foot = RockFoot - 3f, top = p => RockTop(p) + 3.2f * RiverNoise.At(Seed + 46, p.x / 13f, p.y / 13f) + 1.6f * RiverNoise.At(Seed + 47, p.x / 4.1f, p.y / 4.1f), hollow = Spring + new Vector2(0f, 14f), hollowWide = 6.5f, hollowHigh = 11f, hollowDeep = 5f, seed = Seed + 50 };
        foreach (var (e, n) in new[] { (-1f, 1f), (-1f, 0.2f), (-1f, -0.55f), (-0.86f, -0.92f), (-0.5f, -1.02f), (-0.1f, -0.92f), (0.3f, -1.0f), (0.75f, -1.03f), (0.97f, -0.8f), (1.02f, -0.3f), (1f, 0.4f), (1f, 1f) }) rock.line.Add(RockAt + new Vector2(e * RockHalf.x, n * RockHalf.y));
        land.walls.Add(rock);
        for (int k = 0; k < falls.Count; k++) land.walls.Add(Horseshoe(land, falls[k], stills[k + 1], Seed + 70 + k * 20));
        foreach (var wall in land.walls) wall.under = p => land.At(p).ground;
        return land;
    }

    static RiverStill Under(RiverFall fall, float round, float deep, int salt) => new() { name = "under a fall", kind = RiverStill.Kind.UnderAFall, at = fall.at + fall.way * (round * 0.72f), half = new Vector2(round, round), level = fall.foot, deep = deep, shelf = 0.55f, ragged = 0.35f, seed = Seed + salt };

    static float RockTop(Vector2 p)
    {
        float u = Mathf.Clamp01(Mathf.Abs(p.x - RockAt.x + 4f) / (RockHalf.x + 6f));
        return RockFoot + RockHigh * (1f - 0.55f * u * u * u);
    }

    static RiverWall Horseshoe(RiverLand land, RiverFall fall, RiverStill pool, int seed)
    {
        const int Parts = 26;
        var wall = new RiverWall { foot = fall.foot - 0.7f, blocks = 0.42f, leans = 0.35f, seed = seed };
        var left = new Vector2(-fall.way.y, fall.way.x);
        for (int k = 0; k <= Parts; k++)
        {
            float turn = (0.5f - k / (float)Parts) * 0.68f;
            var way = left * -RiverNoise.Wave(turn) - fall.way * RiverNoise.Wave(turn + 0.25f);
            wall.line.Add(pool.at + way.normalized * (pool.half.x + 0.55f));
        }
        wall.top = p =>
        {
            var off = p - fall.at;
            float aside = Mathf.Abs(off.x * left.x + off.y * left.y), behind = land.At(p + (p - pool.at).normalized * 2.4f).ground;
            return Mathf.Lerp(fall.top - 0.16f, Mathf.Max(behind + 0.12f, fall.foot + 0.2f), RiverNoise.Ease(fall.half * 0.75f, fall.half + 0.9f, aside));
        };
        return wall;
    }

    static float Seaward(Vector2 p) => RiverNoise.Ease(SeawardFrom - 22f, SeawardFrom + 4f, p.x - p.y);

    static readonly Vector2 RockAt = new(127f, 259f), RockHalf = new(35f, 19f);
    public const float RockFoot = 41f, RockHigh = 35f;

    static float Worked(Vector2 p, float was)
    {
        var d = p - RockAt;
        if (p.x > 142f && p.x < 172f && p.y > 208f && p.y < 244f) was = Mathf.Lerp(was, Mathf.Min(was, 39.5f + (p.y - 212f) * 0.12f + Mathf.Max(p.x - 162f, 0f) * 0.9f), RiverNoise.Ease(142f, 147f, p.x) * RiverNoise.Ease(208f, 213f, p.y) * RiverNoise.Ease(172f, 166f, p.x));
        float qx = Mathf.Abs(d.x) - RockHalf.x, qy = Mathf.Abs(d.y) - RockHalf.y;
        if (qx > 12f || qy > 12f) return was;
        float outside = new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qy, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qy), 0f), up = RiverNoise.Ease(-3.5f, -10f, outside);
        float around = RockFoot + 3.5f * RiverNoise.Ease(-6f, 14f, d.y), rolls = 1.2f * RiverNoise.At(Seed + 41, p.x / 9f, p.y / 9f);
        return Mathf.Lerp(was, Mathf.Lerp(Mathf.Min(was, around + 0.8f), RockTop(p) - 1.5f + rolls, up), RiverNoise.Ease(11f, 5f, outside));
    }
}
