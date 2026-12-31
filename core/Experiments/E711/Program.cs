// What the worn edges of the cliffs cost to work out (711): the finest pieces round each island's greatest wall, the piece itself and then its edges on one thread, with how many corners and bytes they come to: dotnet run -c Release --project core/Experiments/E711 -- [world:key ...]; EYES=<metres>,... instead names eyes for the ashore bench that stand so far before the island's longest sharp edges, in clear air; loose: the edges of home's loose rocks in place of the cliffs'
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    const int Some = 10, Turns = 4;

    public static void Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "loose")
        {
            Loose();
            return;
        }
        string walls = Path.Combine(Environment.CurrentDirectory, "unity/Assets/StreamingAssets/Cliffs");
        foreach (string which in args.Length > 0 ? args : new[] { "1:537460720", "5:535756800", "1:537460768", "1:538378352", "4:534577232" })
        {
            var isle = new BrokenCliffsIsle(which);
            var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), isle.Page.WithoutColumns, isle.biome.wetness > CliffsKept.WetFrom);
            var open = new CliffOpen(of);
            var middle = Wall(of) / BrokenSkin.Size(0.5f);
            if (Environment.GetEnvironmentVariable("EYES") is { } asked)
            {
                Console.WriteLine($"{which} {string.Join(",", Eyes(of, middle, asked.Split(',').Select(float.Parse).ToArray()))}");
                continue;
            }
            var keys = BrokenSkin.Chunks(of, 0.5f).OrderBy(c => new Vector3(c.x - middle.x, c.y - middle.y, c.z - middle.z).sqrMagnitude).Take(Some).Select(c => new CliffKey(CliffKey.Finest, c.x, c.y, c.z)).ToArray();
            var pieces = keys.Select(k => CliffPiece.Made(of, open, k).rock).ToArray();
            double piece = Least(() => { foreach (var k in keys) CliffPiece.Made(of, open, k); }), edges = Least(() => { foreach (var p in pieces) CliffEdges.Of(p.corners, p.tris, p.curtain); });
            var worn = pieces.Select(p => CliffEdges.Of(p.corners, p.tris, p.curtain).corners).ToArray();
            int told = worn.Sum(w => w.Count(c => c.first.wide != 0)), full = worn.Sum(w => w.Count(c => c.fourth.wide != 0));
            Console.WriteLine($"{which} {isle.Page.WithoutColumns.name}: pieces {piece / Some:0.0} ms each, edges {edges / Some:0.0} ms; triangles {pieces.Sum(p => p.tris.Length / 3)}, corners {pieces.Sum(p => p.corners.Length)} to {worn.Sum(w => w.Length)}, {pieces.Sum(p => p.corners.Length) * CliffPiece.CornerBytes / 1024} to {worn.Sum(w => w.Length) * CliffWornCorner.Bytes / 1024} KB; {told} triangles by an edge, {full} by four");
        }
    }

    static void Loose()
    {
        var plan = IslandPlan.Home(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        var faces = Enumerable.Range(0, made.verts.Length).Select(k => Vector3.Cross(made.verts[k / 3 * 3 + 1] - made.verts[k / 3 * 3], made.verts[k / 3 * 3 + 2] - made.verts[k / 3 * 3]).normalized).ToArray();
        var clock = new double[2];
        for (int k = 0; k < 2; k++) clock[k] = double.MaxValue;
        for (int k = 0; k < Turns; k++)
        {
            clock[0] = Math.Min(clock[0], Whole(() => RockEdges.Of(made, faces)));
            clock[1] = Math.Min(clock[1], Whole(() => IslandRocks.Build(plan, heights, n, step, null)));
        }
        ulong print = 14695981039346656037;
        void Add(float v) => print = (print ^ (uint)BitConverter.SingleToInt32Bits(v)) * 1099511628211;
        for (int k = 0; k < made.edges.Length; k++)
            foreach (float v in new[] { made.edges[k].x, made.edges[k].y, made.edges[k].z, made.edges[k].w, made.turns[k].x, made.turns[k].y, made.inner[k] }) Add(v);
        Console.WriteLine($"print {print:x}");
        var hard = made.rocks.Where(r => !RockEdges.Lump(r)).ToArray();
        Console.WriteLine($"home: edges {clock[0]:0} ms of {clock[1]:0} ms for all the rocks; {made.rocks.Count} rocks, {hard.Length} with edges, {hard.Sum(r => r.count / 3)} of {made.verts.Length / 3} triangles, the biggest {hard.Max(r => r.count / 3)}, squares summed {hard.Sum(r => (long)(r.count / 3) * (r.count / 3)) / 1000000} million");
    }

    static double Whole(Action does)
    {
        long began = Environment.TickCount64;
        does();
        return Environment.TickCount64 - began;
    }

    const int Looked = 60, Apart = 9;

    static System.Collections.Generic.IEnumerable<string> Eyes(BrokenCliffs of, Vector3 middle, float[] metres)
    {
        var found = new System.Collections.Generic.List<(float much, Vector3 at, Vector3 way)>();
        foreach (var c in BrokenSkin.Chunks(of, 0.5f).OrderBy(c => new Vector3(c.x - middle.x, 2f * (c.y - middle.y), c.z - middle.z).sqrMagnitude).Take(Looked))
        {
            var (at, tris, _) = CliffPiece.Skin(of, new CliffKey(CliffKey.Finest, c.x, c.y, c.z), out _);
            var open = new System.Collections.Generic.Dictionary<(int, int), int>();
            Vector3 Way(int t) => Vector3.Cross(at[tris[3 * t + 1]] - at[tris[3 * t]], at[tris[3 * t + 2]] - at[tris[3 * t]]).normalized;
            for (int k = 0; k < tris.Length; k++)
            {
                int a = tris[k], b = tris[k - k % 3 + (k + 1) % 3];
                if (!open.TryGetValue((b, a), out int o)) { open[(a, b)] = k; continue; }
                Vector3 n = Way(k / 3), m = Way(o / 3);
                float turn = Vector3.Dot(n, m), longest = (at[a] - at[b]).magnitude;
                if (turn > 0.35f || turn < -0.5f || longest < 0.8f || Vector3.Dot(n, at[tris[o - o % 3 + (o + 2) % 3]] - at[a]) > 0f) continue;
                found.Add((longest, (at[a] + at[b]) * 0.5f, (n + m).normalized));
            }
        }
        var kept = new System.Collections.Generic.List<Vector3>();
        var seen = new BrokenCliffs.Seen();
        foreach (var (_, at, way) in found.OrderByDescending(f => f.much))
        {
            float far = metres[kept.Count % metres.Length];
            var flat = new Vector3(way.x, Math.Clamp(way.y, -0.15f, 0.3f), way.z).normalized;
            var eye = at + flat * far;
            if (kept.Any(k => (k - at).magnitude < Apart) || eye.y < 1f || eye.y - of.TopAt(eye.x, eye.z) < 1f || Enumerable.Range(1, 40).Any(k => of.At(at + flat * (0.15f + (far - 0.15f) * k / 40f), seen, out var _) != RockSide.Air)) continue;
            kept.Add(at);
            yield return FormattableString.Invariant($"@{eye.x:0.0}:{eye.y:0.0}:{eye.z:0.0}>{at.x:0.0}:{at.y:0.0}:{at.z:0.0}");
            if (kept.Count == 6) yield break;
        }
    }

    static double Spent() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static double Least(Action does)
    {
        double least = double.MaxValue;
        for (int k = 0; k < Turns; k++)
        {
            double began = Spent();
            does();
            least = Math.Min(least, Spent() - began);
        }
        return least;
    }

    static Vector3 Wall(BrokenCliffs of)
    {
        float most = 0f;
        var at = Vector3.zero;
        for (int j = 5; j < of.n - 5; j++)
            for (int i = 5; i < of.n - 5; i++)
            {
                float rise = Math.Abs(of.heights[j * of.n + i + 5] - of.heights[j * of.n + i - 5]) + Math.Abs(of.heights[(j + 5) * of.n + i] - of.heights[(j - 5) * of.n + i]);
                if (rise > most) (most, at) = (rise, new Vector3(i * of.step - of.half, of.heights[j * of.n + i], j * of.step - of.half));
            }
        return at;
    }
}
