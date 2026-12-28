using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A sum over everything a world's making gives, to the last bit of every number: the home island, the isle nearest it and a great city, each planned, its ground's tiles worked out and raised by every raising step's made half (its grid, rocks, palms, plants, stones and looks), the starting village as laid and the world's sites; and one for each part of it, so that where two machines or two builds differ is told (Parts). Kept for seeds 1 to 20 by RaisedTheSameTests, and said by a built game with -world-prints (WorldPrintsSaid), written out number by number where a trace is asked for (PrintSum), so that friends on two machines stand on the same ground (#1791).
public static class WorldPrint
{
    static (List<PlacedIsland> placed, WorldSites sites) World(int seed)
    {
        var placed = IslandLayout.All(seed, IslandWorld.Current.HandMade(seed));
        return (placed, WorldSites.Make(seed, placed));
    }

    public static PrintSum Home(int seed, string trace = null) => Raised(new PrintSum(trace), IslandWorld.Current.Home(seed), seed);

    public static PrintSum Isle(int seed, string trace = null)
    {
        var (placed, sites) = World(seed);
        var home = IslandWorld.Current.Home(seed).centre;
        return Made(seed, placed.Where(p => !sites.cityKeys.Contains(p.key)).OrderBy(p => (p.centre - home).sqrMagnitude).First(), sites, trace);
    }

    public static PrintSum City(int seed, string trace = null)
    {
        var (placed, sites) = World(seed);
        int key = sites.cityKeys.OrderBy(k => sites.ThemeOf(k).id is "bone" or "chalk" ? 0 : 1).First();
        return Made(seed, placed.First(p => p.key == key), sites, trace);
    }

    public static PrintSum Village(int seed, string trace = null)
    {
        var sum = new PrintSum(trace);
        sum.Part("the village", HomeVillageLaid.PlanOf(IslandWorld.Current.Home(seed)));
        return sum;
    }

    public static PrintSum Sites(int seed, string trace = null)
    {
        var (placed, sites) = World(seed);
        var sum = new PrintSum(trace);
        sum.Part("the islands' places", placed);
        sum.Part("the sites", sites);
        return sum;
    }

    static PrintSum Made(int seed, PlacedIsland p, WorldSites world, string trace)
    {
        var sum = new PrintSum(trace);
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, world.GrantOf(p), world.OrderOf(p));
        foreach (var (name, part) in new (string, object)[]
                 {
                     ("recipe", shape.recipe), ("beaches", shape.beachBearings), ("works", shape.works), ("ways", shape.ways), ("fields", shape.fields), ("rivers", shape.rivers), ("floats", shape.floats),
                     ("banks", shape.banks.All.ToList()), ("beds", shape.beds), ("gorge", shape.gorge), ("hinterland", shape.hinterland), ("sites", sites),
                 }) sum.Part(name, part);
        var plan = MadeIslands.Outline(p);
        plan.outline = false;
        plan.peak = p.recipe.peak;
        plan.GridPoints(out float step);
        if (sites.city != null)
        {
            var bare = new CityBare(sites.city, plan.half);
            plan.bare = bare.Bare;
            plan.built = bare.built;
        }
        plan.made = new MadeGround(shape, plan.half, step);
        return Raised(sum, plan, seed);
    }

    static PrintSum Raised(PrintSum sum, IslandPlan plan, int seed)
    {
        var island = new RaisedIsland(plan, seed);
        foreach (var step in RaisingStep.ByMake) step.Make(island);
        sum.Part("island", island);
        foreach (var (name, made) in new (string, object)[]
                 {
                     ("ground", island.Of<GroundStep.Made>()), ("rocks", island.Of<RocksStep.Made>()), ("palms", island.Of<PalmsStep.Made>()), ("plants", island.Of<PlantsStep.Made>()),
                     ("path stones", island.Of<PathStonesStep.Made>()), ("ground's look", island.Of<GroundLookStep.Made>()), ("cliffs", island.Of<CliffRockStep.Made>()),
                 }) sum.Part(name, made);
        sum.Part("stones' faces", Faces(island.Of<PathStonesStep.Made>().pieces?.Select(p => (p.levels[0].verts, p.levels[0].normals, p.levels[0].colors, p.levels[0].tris))));
        return sum;
    }

    static List<int> Faces(IEnumerable<(Vector3[] at, Vector3[] ways, Color[] colours, int[] tris)> pieces)
    {
        var faces = new List<int>();
        foreach (var (at, ways, colours, tris) in pieces ?? Array.Empty<(Vector3[], Vector3[], Color[], int[])>())
        {
            int Corner(int sum, int i) => Cornered(sum, at[i], ways[i], colours[i]);
            for (int t = 0; t < tris.Length; t += 3) faces.Add(Corner(Corner(Corner(17, tris[t]), tris[t + 1]), tris[t + 2]));
        }
        faces.Sort();
        return faces;
    }

    static int Cornered(int sum, Vector3 at, Vector3 way, Color colour)
    {
        foreach (float f in new[] { at.x, at.y, at.z, way.x, way.y, way.z, colour.r, colour.g, colour.b }) sum = unchecked(sum * 1000003 ^ BitConverter.SingleToInt32Bits(f));
        return sum;
    }
}
