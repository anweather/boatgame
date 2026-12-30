// The streams of the islands not made land first, for the ashore bench (#1819): `streams <seed> <how many>` says of the nearest islands which have one, how long and how broad, and what its map takes to make; the eyes `run<stream>:<station>:<metres aside>:<up>:<stations ahead>` stand by one as they do on a fresh city's island, the same with -gravel-streams and without, and `run<stream>:<share>%:...` that share of the way down it.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

public static class StreamsSeen
{
    public static int Find(int seed, int many)
    {
        IslandPlantsSwitch.On = true;
        var source = MadeIslands.Use();
        foreach (var p in IslandLayout.All(seed, IslandWorld.Current.HandMade(seed)).OrderBy(p => (p.centre - World.HomeCentre).magnitude).Take(many))
        {
            source.Only = p.key;
            var into = new List<IslandPlan>();
            source.In(seed, p.i, p.j, into);
            if (into.Count == 0 || HomesLand.Under(into[0].made) is not { } ground || StreamRuns.On(ground.shape.rivers) is not { } runs) continue;
            ground.gravel = true;
            var told = ground.Stations;
            var plan = into[0];
            int n = plan.GridPoints(out float step);
            var heights = new float[n * n];
            for (int k = 0; k < heights.Length; k++) heights[k] = ground.Shape(new Vector2(k % n * step - plan.half, k / n * step - plan.half), out _, out _, out _);
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var fine = GravelFine.On(ground, heights, n, step, plan.half);
            double took = clock.Elapsed.TotalMilliseconds;
            var each = Enumerable.Range(0, runs.first.Length).Select(s => (from: runs.first[s], to: s + 1 < runs.first.Length ? runs.first[s + 1] : runs.Many));
            Console.WriteLine($"{seed}\t{p.key}\t{p.recipe.biome.id}\t{p.recipe.radius:0} m\t{(p.centre - World.HomeCentre).magnitude / 1000f:0.0} km\t{(fine == null ? 0 : fine.squares)} squares, {(fine == null ? 0 : (fine.dots.Length * 2 + fine.at.Length + fine.lines.Length * 4) / 1024)} KB, {took:0} ms\t{string.Join("  ", each.Select(e => $"{e.to - e.from}/{told.Skip(e.from).Take(e.to - e.from).Count(t => t.inland >= 1f)} half {runs.half[e.from]:0.0}-{runs.half[e.to - 1]:0.0} from {runs.bed[e.from]:0} m"))}");
        }
        return 0;
    }

    public static (Vector3, Vector3)? Eye(IslandShape shape, Func<Vector2, float> height, string name)
    {
        if (!name.StartsWith("run", StringComparison.Ordinal) || (shape.Runs ?? StreamRuns.On(shape.rivers)) is not { } runs) return null;
        var v = name.Substring(3).Split(':');
        float Said(int k) => float.Parse(v[k].TrimEnd('%'), CultureInfo.InvariantCulture);
        int from = runs.first[(int)Said(0)], to = (int)Said(0) + 1 < runs.first.Length ? runs.first[(int)Said(0) + 1] : runs.Many;
        int k = Mathf.Clamp(v[1].EndsWith('%') ? (int)((to - from) * Said(1) / 100f) : (int)Said(1), 0, to - from - 1);
        Vector2 At(int n) => new(runs.x[from + Mathf.Clamp(n, 0, to - from - 1)], runs.z[from + Mathf.Clamp(n, 0, to - from - 1)]);
        var way = (At(k + 2) - At(k - 2)).normalized;
        Vector2 eye = At(k) + new Vector2(-way.y, way.x) * Said(2), at = At(k + (int)Said(4));
        return (new Vector3(eye.x, Mathf.Max(height(eye), 0f) + Said(3), eye.y), new Vector3(at.x, height(at) + 0.3f, at.y));
    }
}
