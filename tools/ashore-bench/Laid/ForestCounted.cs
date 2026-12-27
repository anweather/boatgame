// The forest island's trees counted (#1647): what of them the game hands over for a picture and for each of the sun's four squares of shadow, as it drew them before (every tree near enough to shade the view in the picture too, and all that shade in every square) and as it does now (ForestStand: a square of the wood behind the eye only throws its shade, and only into the squares it reaches). `forest-trees <seed> <x:z:up>><x:z:up> [hour]`, the places from the island's middle, heights over the ground.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class ForestCounted
{
    const float ShadedFromBefore = 120f;

    public static int Said(string[] args)
    {
        int seed = int.Parse(args[1]);
        var plan = IslandPlan.Forest(seed);
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        float[] V(string s) => s.Split(':').Select(x => float.Parse(x, CultureInfo.InvariantCulture)).ToArray();
        var ends = args[2].Split('>').Select(V).Select(v => new Vector3(v[0], BeachPlants.GroundAt(island.heights, island.n, island.step, plan.half, new Vector2(v[0], v[1])) + v[2], v[1])).ToArray();
        float hour = args.Length > 3 ? float.Parse(args[3], CultureInfo.InvariantCulture) : 15.5f;
        var eye = ends[0];
        var view = new SeenFrame(eye, ends[1] - eye, Vector3.up, 60f, 16f / 9f, Sky.SunDirection(hour, Warmth.Latitude(plan.centre.y)));
        var trees = BrokenCliffsStep.TreesOf(island) ?? ForestTrees.Place(plan);
        foreach (string way in new[] { "before", "now" })
        {
            long picture = 0;
            var rings = new long[4];
            var ringDraws = new int[4];
            foreach (var square in trees.GroupBy(t => At(t, ForestStand.Square)))
            {
                var (lo, hi) = Box(square);
                float away = Away(lo, hi, eye);
                bool handed = view.Pictures(lo, hi) || way == "before" && away <= ShadedFromBefore;
                foreach (var kind in square.GroupBy(t => t.kind))
                {
                    if (ForestTrees.Low(kind.Key) && away > ForestStand.LowDrawn) continue;
                    long tris = kind.Count() * Triangles(kind.Key, away);
                    if (handed) picture += tris;
                    if (way == "before" && ForestStand.Shades(kind.Key) && away < ForestStand.ShadowReach)
                        for (int r = 0; r < 4; r++) rings[r] += tris;
                }
            }
            if (way == "now")
                foreach (var square in trees.Where(t => ForestStand.Shades(t.kind)).GroupBy(t => (At(t, ShadeSquares.Across), t.kind)))
                {
                    var (lo, hi) = Box(square);
                    if (Away(lo, hi, eye) >= ForestStand.ShadowReach) continue;
                    for (int r = 0; r < 4; r++)
                        if (view.Shades(r, lo, hi))
                        {
                            rings[r] += square.Count() * Triangles(square.Key.kind, 0f);
                            ringDraws[r]++;
                        }
                }
            Console.WriteLine($"{way}: the picture {picture / 1000f:0.0} thousand triangles, and as many before it for the depth; into the sun's squares {string.Join(", ", rings.Select(r => (r / 1000f).ToString("0.0")))}, by square and kind {string.Join(", ", ringDraws)} times");
        }
        return 0;
    }

    static long Triangles(ForestTrees.Kind kind, float away) => ForestShapes.Of(kind, away < (kind == ForestTrees.Kind.Bush ? ForestStand.ShrubWhole : ForestStand.Whole)).tris.Count / 3;

    static (int, int) At(ForestTrees.Tree t, float across) => (Mathf.FloorToInt(t.foot.x / across), Mathf.FloorToInt(t.foot.z / across));

    static float Away(Vector3 lo, Vector3 hi, Vector3 eye) => (Vector3.Max(lo, Vector3.Min(hi, eye)) - eye).magnitude;

    static (Vector3 lo, Vector3 hi) Box(IEnumerable<ForestTrees.Tree> trees)
    {
        Vector3 lo = Vector3.one * float.MaxValue, hi = Vector3.one * float.MinValue;
        foreach (var t in trees)
        {
            ForestShapes.Stand(t, Vector2.zero, out var at, out _, out _);
            float reach = (t.kind == ForestTrees.Kind.Windfall ? t.height : t.height * 0.45f) + 2f;
            var middle = at + (t.tip - t.foot) * 0.5f;
            lo = Vector3.Min(lo, middle - Vector3.one * reach);
            hi = Vector3.Max(hi, middle + Vector3.one * reach);
        }
        return (lo, hi);
    }
}
