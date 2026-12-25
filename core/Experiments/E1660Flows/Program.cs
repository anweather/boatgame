// Every high island's cliffs in layers of their own rock (#1660): `e1660flows often <worlds>` counts the islands of the rocks with no page yet; `e1660flows voyage <seed>` lists the cliffs a world's first voyage passes; `e1660flows lay <seed:key> <folder> [far,mid,near,foot|all]` lays an island for the sea bench from those eyes; `e1660flows cost <seed:key>` times its rock, blocks and then layers, and counts its triangles. PLAIN=1 in the environment leaves the layers out.
using System;
using System.Globalization;
using System.Linq;

public static class E1660FlowsProgram
{
    const string Walls = "unity/Assets/StreamingAssets/Cliffs";

    static BrokenCliffs Broken(BrokenCliffsIsle isle) => new(isle.heights, isle.n, isle.step, isle.half, isle.RockSeed, WallSets.Of(Walls, isle.Rock), isle.kept, WorldSites.WeatherFrom(isle.seed), Plain ? null : PageOf(isle), isle.biome.wetness > CliffsKept.WetFrom);

    static bool Plain => Environment.GetEnvironmentVariable("PLAIN") == "1";

    static LayerPage PageOf(BrokenCliffsIsle isle) => isle.shape == null ? null : CliffsKept.PageOf(isle.biome.id);

    static int Often(int worlds)
    {
        var all = Enumerable.Range(1, worlds).SelectMany(seed => IslandLayout.All(seed, MadeIslands.Use(new IslandWorld()).InWorld.HandMade(seed)).Select(p => (seed, p)));
        foreach (var kind in all.Where(a => CliffsKept.PageOf(a.p.recipe.biome.id) == null).GroupBy(a => a.p.recipe.biome.id).OrderByDescending(g => g.Count()))
            Console.WriteLine($"{kind.Key} ({CliffsKept.RockOf(kind.Key)}): {kind.Count()} islands, {kind.Count(a => a.p.recipe.peak > 40f)} over 40 m; {string.Join(", ", kind.OrderByDescending(a => a.p.recipe.peak).Take(4).Select(a => $"{a.seed}:{a.p.key} {a.p.recipe.peak:0} m"))}");
        return 0;
    }

    public static int Main(string[] args)
    {
        CultureInfo.DefaultThreadCurrentCulture = CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        if (args[0] == "often") return Often(int.Parse(args[1]));
        if (args[0] == "voyage") return VoyageCliffs.Main(int.Parse(args[1]));
        if (args[0] == "cost") return CliffCosts.Of(new BrokenCliffsIsle(args[1]), Walls);
        if (args[0] == "lay")
        {
            var isle = new BrokenCliffsIsle(args[1]);
            return Seen.Lay(isle, Broken(isle), args[2], args.Length > 3 ? args[3] : "all");
        }
        Console.WriteLine($"no such word: {args[0]}");
        return 1;
    }
}
