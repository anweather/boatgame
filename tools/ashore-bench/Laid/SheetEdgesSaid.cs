// Where the water sheets of every river and brook end in sight (brief 628): `ashorelaid.dll sheet-edges valley|<world> ... [--where]` says of each world's rivers and brooks how many metres of cut edge show, at the mouths and elsewhere, the worst islands first; `sheet-map <file.ppm> <x> <z> <half>` draws the valley's sheets from above, blue water, brown wet sand, red an edge in sight.
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;

public static class SheetEdgesSaid
{
    public static RiverLand Valley() => (ValleyIsleDress.Rivered(ValleyIsleDress.Of(IsleFileGround.Read("unity/Assets/StreamingAssets/ValleyIsle").Eased(true)).Ground)).land;

    static List<RiverWater.Piece> Sheets(RiverLand land) => RiverWater.Whole(land, new RiverThings(land, Color.black).stones);

    public static int Say(string[] what, bool where)
    {
        foreach (string world in what)
        {
            var clock = System.Diagnostics.Stopwatch.StartNew();
            var said = new List<(float mouth, float rest, string line, List<SheetEdges.Edge> at)>();
            if (world == "valley")
            {
                var land = Valley();
                var stones = new RiverThings(land, Color.black).stones;
                double best = double.MaxValue;
                for (int n = 0; n < 5; n++)
                {
                    double from = clock.Elapsed.TotalMilliseconds;
                    RiverWater.Whole(land, stones);
                    best = Math.Min(best, clock.Elapsed.TotalMilliseconds - from);
                }
                var sheets = Sheets(land);
                Console.WriteLine($"the valley's sheets: {sheets.Sum(p => p.tris.Count) / 3} triangles, laid in {best:0} ms");
                said.Add(Line("valley", sheets, false));
                Through(land, sheets);
            }
            else
            {
                int seed = int.Parse(world);
                var source = MadeIslands.Use();
                var all = source.PlacedIn(seed).Where(p => p.recipe.radius >= 60f && source.GrantOf(seed, p) != SiteGrant.City).OrderByDescending(p => p.recipe.radius).ToList();
                Parallel.ForEach(Partitioner.Create(all, EnumerablePartitionerOptions.NoBuffering), p =>
                {
                    var lines = One(source, seed, p);
                    lock (said) said.AddRange(lines);
                });
            }
            Console.WriteLine($"{world}: {said.Count} with water, {said.Count(s => s.mouth > 0f)} with a cut edge at a mouth or on sand, {said.Sum(s => s.mouth):0} m of it, {said.Sum(s => s.rest):0} m elsewhere; {clock.Elapsed.TotalSeconds:0} s");
            Console.WriteLine($"  dry sand through the sheet in {through} of {asked} triangles on sand, at {withDry} rivers");
            (through, asked, withDry) = (0, 0, 0);
            foreach (var s in said.OrderByDescending(s => s.mouth).Take(where ? 12 : 4)) Console.WriteLine("  " + s.line + (where ? "\n" + string.Join("\n", s.at.OrderByDescending(e => e.shown).Take(8).Select(e => $"      {e.Middle.x:0.0},{e.Middle.z:0.0} at {e.Middle.y:0.00}: shown {e.shown:0.00}, deep {e.deep:0.00}, sand {e.sand:0.0}")) : ""));
        }
        return 0;
    }

    static List<(float, float, string, List<SheetEdges.Edge>)> One(MadeIslands source, int seed, PlacedIsland p)
    {
        var to = new List<(float, float, string, List<SheetEdges.Edge>)>();
        var (shape, sites) = source.SettledOf(seed, p);
        if (shape.rivers.Count == 0) return to;
        float half = Mathf.Ceil(shape.recipe.Reach / 8f) * 8f;
        int n = new IslandPlan { half = half, radius = shape.recipe.radius }.GridPoints(out float step);
        var maker = new MadeGround(shape, half, step);
        string name = $"{seed} {p.key} {p.recipe.biome.id}";
        var river = IslandRivers.Of(shape, sites, maker);
        if (river != null)
        {
            var sheets = Sheets(river.land);
            to.Add(Line(name + " river", sheets, false));
            Through(river.land, sheets);
        }
        var brook = IslandBrooks.Of(shape, river != null ? river : maker, maker, n, step, half, null, null);
        if (brook != null) to.Add(Line(name + " brook", BrookWater.Of(brook.land), true));
        return to;
    }

    static int through, asked, withDry;

    static void Through(RiverLand land, List<RiverWater.Piece> sheets)
    {
        var (dry, of) = SheetEdges.Through(land, sheets);
        System.Threading.Interlocked.Add(ref through, dry);
        System.Threading.Interlocked.Add(ref asked, of);
        if (dry > 0) System.Threading.Interlocked.Increment(ref withDry);
    }

    static (float, float, string, List<SheetEdges.Edge>) Line(string name, List<RiverWater.Piece> pieces, bool brook)
    {
        var all = SheetEdges.Of(pieces, brook);
        var mouth = SheetEdges.AtTheMouth(all);
        float m = SheetEdges.Long(mouth), r = SheetEdges.Long(all) - m;
        return (m, r, $"{name}: {m:0.0} m at the mouth, {r:0.0} m elsewhere", mouth);
    }

    public static int Map(string file, float x, float z, float half)
    {
        const int N = 900;
        var land = Valley();
        var dots = new byte[N * N * 3];
        void Put(float px, float pz, byte r, byte g, byte b)
        {
            int i = (int)((px - x + half) / (2f * half) * N), j = N - 1 - (int)((pz - z + half) / (2f * half) * N);
            if (i < 0 || j < 0 || i >= N || j >= N) return;
            (dots[(j * N + i) * 3], dots[(j * N + i) * 3 + 1], dots[(j * N + i) * 3 + 2]) = (r, g, b);
        }
        for (int j = 0; j < N; j++)
            for (int i = 0; i < N; i++)
            {
                var p = new Vector2(x - half + (i + 0.5f) * 2f * half / N, z - half + (N - 1 - j + 0.5f) * 2f * half / N);
                float g = land.At(p).ground;
                byte v = (byte)Mathf.Clamp(150f + g * 60f, 90f, 240f);
                Put(p.x, p.y, g < 0f ? (byte)90 : v, g < 0f ? (byte)130 : v, g < 0f ? (byte)170 : (byte)(v * 0.8f));
            }
        var pieces = Sheets(land);
        foreach (var p in pieces)
            for (int t = 0; t < p.tris.Count; t += 3)
                for (int k = 0; k < 60; k++)
                {
                    float u = (k % 8 + 0.5f) / 8f, v = (k / 8 + 0.5f) / 8f;
                    if (u + v > 1f) continue;
                    int a = p.tris[t], b = p.tris[t + 1], c = p.tris[t + 2];
                    Vector3 at = p.at[a] * (1f - u - v) + p.at[b] * u + p.at[c] * v;
                    var more = p.more[a] * (1f - u - v) + p.more[b] * u + p.more[c] * v;
                    float shown = SheetEdges.Shown(more, p.way[a] * (1f - u - v) + p.way[b] * u + p.way[c] * v, at.y);
                    if (shown > 0.03f) Put(at.x, at.z, more.x > 0f ? (byte)20 : (byte)110, (byte)(70 + 60 * (1f - shown)), more.x > 0f ? (byte)190 : (byte)40);
                }
        foreach (var e in SheetEdges.Of(pieces, false))
            for (int k = 0; k <= 12; k++) Put(Mathf.Lerp(e.from.x, e.to.x, k / 12f), Mathf.Lerp(e.from.z, e.to.z, k / 12f), 255, 0, 0);
        using var f = File.Create(file);
        f.Write(System.Text.Encoding.ASCII.GetBytes($"P6 {N} {N} 255\n"));
        f.Write(dots);
        return 0;
    }
}
