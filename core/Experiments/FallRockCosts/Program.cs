// What the great fall's rock costs to make on another cliff (654): today's rock and the fall's in turn, each made afresh, its plan with the coarse rock, then the chunks round the island's greatest wall at 1 m and at half a metre on one thread; processor time, the least of three, with the triangles. dotnet run --project core/Experiments/FallRockCosts -c Release -- <world:key> ...
using System;
using System.IO;
using System.Linq;
using UnityEngine;

public static class Program
{
    const int Times = 3;
    static readonly int[] levels = { CliffKey.Near, CliffKey.Finest }, chunks = { 8, 10 };

    public static void Main(string[] args)
    {
        string walls = Path.Combine(Environment.CurrentDirectory, "unity/Assets/StreamingAssets/Cliffs");
        foreach (string which in args.Length > 0 ? args : new[] { "5:535756800", "1:538247280" })
        {
            var isle = new BrokenCliffsIsle(which);
            var pages = new[] { isle.Page, isle.Page == LayerPage.SandstoneLedges ? LayerPage.FallenSandstone : LayerPage.FallenGrit };
            var least = pages.Select(_ => new[] { 1e9, 1e9, 1e9 }).ToArray();
            var triangles = pages.Select(_ => new int[2]).ToArray();
            for (int turn = 0; turn < Times; turn++)
                for (int p = 0; p < pages.Length; p++) Once(isle, walls, pages[(p + turn) % 2], least[(p + turn) % 2], triangles[(p + turn) % 2]);
            Console.WriteLine($"{isle.name}: {pages[0].name} / {pages[1].name}");
            foreach (var (k, what) in new[] { (0, "plan and coarse rock"), (1, "1 m pieces"), (2, "half-metre pieces") })
                Console.WriteLine($"  {what}: {least[0][k]:0} to {least[1][k]:0} ms, {100 * (least[1][k] / least[0][k] - 1):+0;-0}%{(k == 0 ? "" : $"; triangles {triangles[0][k - 1]} to {triangles[1][k - 1]}")}");
        }
    }

    static double Spent() => 1000.0 * System.Diagnostics.Process.GetCurrentProcess().TotalProcessorTime.TotalSeconds;

    static void Once(BrokenCliffsIsle isle, string walls, LayerPage page, double[] least, int[] triangles)
    {
        double from = Spent();
        var of = new BrokenCliffs(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(walls, isle.Rock), isle.kept, default, page, isle.biome.wetness > CliffsKept.WetFrom);
        least[0] = Math.Min(least[0], Spent() - from);
        var open = new CliffOpen(of);
        for (int l = 0; l < levels.Length; l++)
        {
            float size = BrokenSkin.Size(CliffKey.CellOf(levels[l]));
            var middle = Wall(of) / size;
            var keys = BrokenSkin.Chunks(of, CliffKey.CellOf(levels[l])).OrderBy(c => (new Vector3(c.x, c.y, c.z) - middle).sqrMagnitude).Take(chunks[l]).ToList();
            triangles[l] = 0;
            from = Spent();
            foreach (var c in keys)
            {
                var key = new CliffKey(levels[l], c.x, c.y, c.z);
                var (at, tris, faces) = CliffPiece.Skin(of, key, out int raw);
                CliffPiece.Made(of, open, key, (at, tris, faces), raw);
                triangles[l] += tris.Length / 3;
            }
            least[l + 1] = Math.Min(least[l + 1], Spent() - from);
        }
    }

    static Vector3 Wall(BrokenCliffs of)
    {
        const int Round = 5;
        float most = 0f;
        var at = Vector3.zero;
        for (int j = Round; j < of.n - Round; j++)
            for (int i = Round; i < of.n - Round; i++)
            {
                float rise = Mathf.Abs(of.heights[j * of.n + i + Round] - of.heights[j * of.n + i - Round]) + Mathf.Abs(of.heights[(j + Round) * of.n + i] - of.heights[(j - Round) * of.n + i]);
                if (rise > most) (most, at) = (rise, new Vector3(i * of.step - of.half, of.heights[j * of.n + i], j * of.step - of.half));
            }
        return at;
    }
}
