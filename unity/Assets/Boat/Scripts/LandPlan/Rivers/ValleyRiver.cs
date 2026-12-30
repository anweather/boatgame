// The valley isle's river (#1756): what the 5e game's file has as a painted stripe from the walled rock to the lake, made a river from its spring under that rock to the sea: down the slope in steps and over two falls, across the stones it has filled the valley with, in bends through the meadow, into the lake and out of it through the ridge, and along behind a spit of sand to its mouth; a brook to the lake from the west, a rill to the river from the east. The isle's two other stripes, on the high ground in the south and the east, are made rivers by the rules alone (RiverRules). The rock over the spring stands as a wall of its own (RiverWall), with a hollow where the water comes out.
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
        new(80f, -166f, 2.7f, 3.2f, 0f), new(94f, -182f, 2.68f, 3.0f, 0.3f), new(114f, -204f, 2.3f, 2.9f, 0.5f), new(136f, -224f, 1.6f, 3.1f, 0.5f), new(156f, -238f, 1.1f, 3.5f, 0.3f), new(172f, -236f, 0.86f, 4.4f, 0.2f, true), new(188f, -218f, 0.78f, 5.4f, 0.2f, true), new(201f, -200f, 0.72f, 4.8f, 0.2f, true), new(217f, -195f, 0.58f, 3.8f, 0.2f, true), new(238f, -205f, 0.12f, 3.6f, 0.1f, true), new(254f, -216f, -0.25f, 6f, 0f, true),
    };

    static readonly RiverAsked[] East = { new(204f, 66f, 21f, 0.55f, 0.6f), new(184f, 71f, 13.2f, 0.6f, 0.6f), new(164f, 66f, 10.2f, 0.7f, 0.8f), new(140f, 70f, 8.6f, 0.8f, 1f), new(112f, 64f, 7.25f, 0.9f, 0.3f) };

    static readonly RiverAsked[] West = { new(-196f, 24f, 14f, 0.5f, 0.6f), new(-170f, 12f, 8.2f, 0.6f, 0.7f), new(-134f, -18f, 5.6f, 0.8f, 1.2f), new(-98f, -52f, 4.4f, 0.9f, 1.3f), new(-72f, -92f, 3.5f, 1f, 1.1f), new(-44f, -122f, 2.72f, 1.1f, 0.3f), new(-28f, -136f, 2.7f, 1.3f, 0f) };

    public static readonly Vector2 ReedLake = new(806f, 88f);

    static readonly (string name, Vector2[] line, float come)[] Others =
    {
        ("south river", new Vector2[] { new(3f, -556f), new(9f, -579f), new(3f, -609f), new(-40f, -669f), new(-75f, -729f), new(-81f, -774f), new(-63f, -849f), new(-31f, -909f), new(-6f, -969f), new(2f, -1005f), new(0f, -1044f), new(-6f, -1080f), new(-8f, -1096f) }, 160f),
        ("cove brook", new Vector2[] { new(2f, -540f), new(1f, -515f), new(3f, -489f), new(0f, -459f), new(1f, -440f), new(3f, -428f) }, 0f),
        ("east river", new Vector2[] { new(778f, 70f), new(759f, 57f), new(699f, 49f), new(639f, 30f), new(579f, 18f), new(530f, 10f), new(496f, 5f), new(466f, 1f), new(446f, -8f), new(434f, -18f) }, 120f),
    };

    public static float Away(Vector2 p, bool mainAlone = false)
    {
        float nearest = float.MaxValue;
        void Line(int many, Func<int, Vector2> at)
        {
            for (int k = 1; k < many; k++)
            {
                Vector2 from = at(k - 1), way = at(k) - from;
                nearest = Mathf.Min(nearest, (p - from - way * Mathf.Clamp01(Vector2.Dot(p - from, way) / way.sqrMagnitude)).magnitude);
            }
        }
        foreach (var asked in mainAlone ? new[] { Down } : new[] { Down, Out, East, West }) Line(asked.Length, k => asked[k].at);
        if (!mainAlone)
            foreach (var (_, line, _) in Others) Line(line.Length, k => line[k]);
        foreach (var (at, half, off) in new[] { (Lake, LakeHalf, 0f), (ReedLake, new Vector2(33f, 30f), 0f), (RockAt, new Vector2(RockHalf.x * 0.92f, 20f), 21f) })
        {
            var d = p - at;
            nearest = Mathf.Min(nearest, off + new Vector2(Mathf.Max(Mathf.Abs(d.x) - half.x, 0f), Mathf.Max(Mathf.Abs(d.y) - half.y, 0f)).magnitude);
        }
        return nearest;
    }

    public static RiverLand Of(Func<Vector2, float> before, Func<Vector2, bool> sea = null, bool broken = false)
    {
        var main = new RiverCourse("river", Seed, Down);
        var courses = new List<RiverCourse> { main, new("outlet", Seed + 100, Out), new("rill", Seed + 200, East), new("brook", Seed + 300, West) };
        foreach (var (name, line, come) in Others) courses.Add(new RiverCourse(name, Seed + 100 + 100 * courses.Count, RiverRules.Down(line, before, come)) { plain = true });
        var stills = new List<RiverStill>
        {
            new() { name = "spring", kind = RiverStill.Kind.Spring, at = Spring, half = new Vector2(9.5f, 8f), level = SpringLevel, deep = 6f, shelf = 0.3f, ragged = 1.2f, seed = Seed + 1 },
            new() { name = "lake", kind = RiverStill.Kind.Lake, at = Lake, half = LakeHalf, level = LakeLevel, deep = 2.6f, shelf = 0.07f, ragged = 4.5f, seed = Seed + 6 },
            new() { name = "reed lake", kind = RiverStill.Kind.Lake, at = ReedLake, half = new Vector2(33f, 30f), level = before(ReedLake + new Vector2(-42f, 0f)) - 0.75f, deep = 2.6f, shelf = 0.09f, ragged = 3.5f, seed = Seed + 8 },
        };
        stills.Add(RiverRules.Head(courses[4]));
        stills.Add(RiverRules.Head(courses[5]));
        var more = new List<RiverSource>();
        for (int k = 0; k < 28; k++)
        {
            float turn = k / 28f;
            var way = new Vector2(RiverNoise.Wave(turn + 0.25f), RiverNoise.Wave(turn));
            var rim = Lake + new Vector2(way.x * (LakeHalf.x + 6f), way.y * (LakeHalf.y + 6f));
            more.Add(new RiverSource { at = rim, high = LakeLevel + 0.75f, slope = 0.03f });
        }
        var land = new RiverLand(Seed, before, courses, stills, more, broken ? BrokenCrag.Worked : Worked) { seaward = Seaward, sea = sea };
        var rock = new RiverWall { crag = true, foot = RockFoot - 3f, hollow = Spring + new Vector2(0f, 14f), hollowWide = 6.5f, hollowHigh = 11f, hollowDeep = 5f, seed = Seed + 50 };
        foreach (var (e, n) in broken ? BrokenCrag.Before : RockFront) rock.line.Add(RockAt + new Vector2(e * RockHalf.x, n * RockHalf.y));
        rock.top = p =>
        {
            float e = Mathf.Abs(p.x - RockAt.x) / RockHalf.x, own = (broken ? BrokenCrag.Top(p) : RockTop(p)) + 3.2f * RiverNoise.At(Seed + 46, p.x / 13f, p.y / 13f) + 1.6f * RiverNoise.At(Seed + 47, p.x / 4.1f, p.y / 4.1f);
            return Mathf.Max(own, land.Base(p + new Vector2(0f, 3f)) + 0.5f) - 6f * RiverNoise.Ease(0.98f, 1.08f, e);
        };
        land.walls.Add(rock);
        foreach (var course in courses) RiverRules.WithFalls(land, course);
        rock.under = p => land.At(p).ground;
        (rock.sprayFrom, rock.sprayTo) = (rock.hollow, 9f);
        foreach (var (at, way, length, high) in new[] { (new Vector2(86f, 236f), Vector2.right, 9f, 1.6f), (new Vector2(160f, 236f), Vector2.right, 10f, 1.8f), (new Vector2(146f, 230f), Vector2.right, 6f, 1.1f), (new Vector2(72f, 238f), Vector2.right, 8f, 2f), (new Vector2(174f, 240f), Vector2.right, 8f, 1.7f) }) RiverCrags.Ledge(land, at, way, -Vector2.up, length, high, Seed + 60 + (int)at.x);
        return land;
    }

    static float RockTop(Vector2 p)
    {
        float u = Mathf.Clamp01(Mathf.Abs(p.x - RockAt.x + 4f) / RockHalf.x), broken = RiverNoise.Hash(Seed + 48, Mathf.FloorToInt((p.x + 3f * RiverNoise.Along(Seed + 49, p.y / 7f)) / 8.5f), 3);
        return RockFoot + RockHigh * (1f - 0.62f * u * u - 0.2f * broken * RiverNoise.Ease(0.15f, 0.6f, u)) + TowerHigh * RiverNoise.Ease(TowerHalf + 7f, TowerHalf, Mathf.Abs(p.x - Tower)) * (1f - 0.25f * broken);
    }

    static readonly (float e, float n)[] RockFront = { (-1.08f, 0.35f), (-0.94f, 0f), (-0.8f, -0.5f), (-0.66f, -0.6f), (-0.55f, -0.98f), (-0.3f, -1.04f), (-0.06f, -0.92f), (0.18f, -1.0f), (0.42f, -1.06f), (0.56f, -0.78f), (0.7f, -0.7f), (0.82f, -0.25f), (0.96f, 0f), (1.08f, 0.4f) };

    static float Front(float e)
    {
        int k = 1;
        while (k < RockFront.Length - 1 && RockFront[k].e < e) k++;
        var (a, b) = (RockFront[k - 1], RockFront[k]);
        return Mathf.Lerp(a.n, b.n, Mathf.Clamp01((e - a.e) / (b.e - a.e)));
    }

    static float Seaward(Vector2 p) => p.y < -330f || p.x > 420f ? 0f : RiverNoise.Ease(SeawardFrom - 22f, SeawardFrom + 4f, p.x - p.y);

    public static readonly Vector2 RockAt = new(127f, 259f), RockHalf = new(58f, 19f);
    public const float RockFoot = 41f, RockHigh = 35f, Tower = 118f, TowerHalf = 9f, TowerHigh = 19f;

    static float Worked(Vector2 p, float was)
    {
        var d = p - RockAt;
        if (p.x > 142f && p.x < 172f && p.y > 208f && p.y < 244f) was = Mathf.Lerp(was, Mathf.Min(was, 39.5f + (p.y - 212f) * 0.12f + Mathf.Max(p.x - 162f, 0f) * 0.9f), RiverNoise.Ease(142f, 147f, p.x) * RiverNoise.Ease(208f, 213f, p.y) * RiverNoise.Ease(172f, 166f, p.x));
        float e = Mathf.Abs(d.x) / RockHalf.x, outside = Front(d.x / RockHalf.x) * RockHalf.y - d.y;
        if (e > 1.12f || outside > 12f || d.y > 90f) return was;
        float foot = Mathf.Min(was, RockFoot + 0.8f), rolls = 1.2f * RiverNoise.At(Seed + 41, p.x / 9f, p.y / 9f), top = Mathf.Max(was, RockTop(p) - 1.5f + rolls - Mathf.Max(-outside - 8f, 0f) * 0.4f);
        if (e < 0.65f && d.y < 21f) top = RockTop(p) - 1.5f + rolls;
        return Mathf.Lerp(was, Mathf.Lerp(foot, top, RiverNoise.Ease(3.5f, 10f, -outside - 6.5f * RiverNoise.Ease(9f, 4f, (p - Spring - new Vector2(0f, 14f)).magnitude))), RiverNoise.Ease(1.1f, 0.88f, e) * RiverNoise.Ease(11f, 5f, outside));
    }
}
