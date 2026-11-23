using System.Collections.Generic;
using UnityEngine;

// The island maker's islands handed to the islands' plan (K02): installed as IslandPlan.Source, it lays a world's islands out once a seed (the seascapes, D31; the great sites and the five cities, D27), makes each island the first time it is asked for (shaped, its sites planned and its ground worked, D26 to D28, D32) and gives it as an IslandPlan whose ground is the made island's own (MadeGround), wrapped east to west with the world. Home, the wreck cay and the forest island stay the plan's own. Safe to ask from any thread.
public sealed class MadeGround : IMadeGround
{
    public readonly IslandShape shape;

    public MadeGround(IslandShape shape) => this.shape = shape;

    public float Shape(Vector2 local, out float coral, out float rock, out float ashore)
    {
        float h = shape.Height(local, out float inland, out _);
        ashore = inland;
        coral = inland < 0f ? shape.ReefAt(local, inland) : 0f;
        float beach = shape.BeachAt(local);
        rock = inland > -10f ? shape.CliffAt(local, beach) * (1f - IslandShape.Edge(20f, 60f, inland)) : 0f;
        return h;
    }
}

public sealed class MadeIslands : IIslandSource
{
    sealed class Laid
    {
        public readonly Dictionary<Vector2Int, List<PlacedIsland>> bySquare = new();
        public WorldSites sites;
        public readonly Dictionary<int, IslandPlan> made = new();
        public readonly Dictionary<int, IslandSites> plans = new();
    }

    readonly Dictionary<int, Laid> worlds = new();

    public static MadeIslands Use()
    {
        var source = new MadeIslands();
        IslandPlan.Source = source;
        return source;
    }

    public static void Stop() => IslandPlan.Source = null;

    Laid Of(int worldSeed)
    {
        lock (worlds)
        {
            if (worlds.TryGetValue(worldSeed, out var w)) return w;
            w = new Laid();
            var avoid = new List<Vector3>();
            foreach (var p in new[] { IslandPlan.Home(worldSeed), IslandPlan.Wreck(worldSeed), IslandPlan.Forest(worldSeed) }) avoid.Add(new Vector3(p.centre.x, p.centre.y, p.half));
            var placed = IslandLayout.All(worldSeed, avoid);
            foreach (var p in placed)
            {
                var at = new Vector2Int(p.i, p.j);
                if (!w.bySquare.TryGetValue(at, out var list)) w.bySquare[at] = list = new List<PlacedIsland>();
                list.Add(p);
            }
            w.sites = WorldSites.Make(worldSeed, placed);
            worlds[worldSeed] = w;
            return w;
        }
    }

    public IslandSites SitesOf(int worldSeed, int key)
    {
        var w = Of(worldSeed);
        lock (w) return w.plans.TryGetValue(key, out var s) ? s : null;
    }

    public void In(int worldSeed, int i, int j, List<IslandPlan> into)
    {
        long round = World.Rounds(i, 0.0, IslandRecipe.Square, World.SquaresAround);
        int baseI = (int)(i - round * World.SquaresAround);
        var w = Of(worldSeed);
        if (!w.bySquare.TryGetValue(new Vector2Int(baseI, j), out var list)) return;
        foreach (var p in list) into.Add(Plan(w, p).Moved(round * World.Around));
    }

    IslandPlan Plan(Laid w, PlacedIsland p)
    {
        lock (w)
            if (w.made.TryGetValue(p.key, out var known)) return known;
        var shape = IslandMaker.Fitted(p.recipe, out _);
        var sites = IslandMaker.Settle(shape, w.sites.GrantOf(p));
        var r = shape.recipe;
        var plan = new IslandPlan
        {
            kind = r.form == Landform.Shelf ? IslandKind.Cay : IslandKind.High,
            seed = r.seed,
            centre = p.centre,
            half = Mathf.Ceil(r.Reach / 8f) * 8f,
            radius = r.radius,
            stretch = r.stretch,
            turn = r.turn,
            rough = r.rough,
            peak = r.peak,
            reefAt = r.reef == ReefKind.None ? 0f : r.radius + r.reefOut,
            reefWidth = r.reefWidth,
            lagoon = r.lagoon,
            palms = r.biome.id == "palms" ? 1f : 0f,
            rocks = 0,
            made = new MadeGround(shape),
        };
        lock (w)
        {
            if (w.made.TryGetValue(p.key, out var raced)) return raced;
            w.made[p.key] = plan;
            w.plans[p.key] = sites;
            return plan;
        }
    }
}
