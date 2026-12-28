using System.Collections.Generic;
using UnityEngine;

// One raised island's legend made from the island itself (K43, K45), the same on every machine: the great bird's passings and its crag, or the unicorn's nights over the ground its rocks and trunks leave. Slow (up to some seconds): a worker's.
public sealed class LegendIsle
{
    const float RootsFlare = 1.8f, LiesAcross = 0.8f;

    public RocIsland roc;
    public RocSigns signs;
    public UnicornIsland unicorn;
    public List<Vector3> solids;
    public System.Func<Vector2, bool> fresh;

    public static bool Holds(List<PlacedIsland> placed, System.Func<PlacedIsland, SiteGrant> grantOf, PlacedIsland p, LegendSettings settings) =>
        UnicornIsland.Has(p, grantOf(p), settings) || p.recipe.biome.id == "birdmount" && RocIsland.Among(placed, grantOf, settings).Contains(p);

    public static HashSet<int> BirdMountains(List<PlacedIsland> placed)
    {
        var seeds = new HashSet<int>();
        foreach (var p in placed)
            if (p.recipe.biome.id == "birdmount") seeds.Add(p.recipe.seed);
        return seeds;
    }

    public static LegendIsle Of(int seed, PlacedIsland p, IslandShape shape, IslandSites sites, RaisedIsland raised, PaceSettings pace, float hourShift, LegendSettings settings)
    {
        var isle = new LegendIsle { fresh = at => LegendGround.Fresh(shape, at) };
        if (p.recipe.biome.id == "birdmount")
        {
            isle.roc = new RocIsland(seed, p.key, p.centre, shape.recipe.LandReach, shape.Height, pace, hourShift, settings);
            isle.signs = RocSigns.Of(shape.Height, shape.recipe.LandReach);
        }
        else
        {
            isle.solids = Solids(raised);
            isle.unicorn = new UnicornIsland(seed, p.key, p.centre, Walked(shape, raised, isle.solids), sites?.draw, pace, hourShift, settings);
        }
        return isle;
    }

    public static LegendGround Walked(IslandShape shape, RaisedIsland raised, List<Vector3> solids) =>
        LegendGround.Of(shape, UnicornIsland.Cell, UnicornIsland.Steepest, solids, gone: raised.Of<BrokenCliffsStep.Made>().rock is { } rock ? at => rock.Changed(at.x, at.y) : null);

    public static List<Vector3> Solids(RaisedIsland raised)
    {
        var solids = new List<Vector3>();
        var rocks = raised.Of<RocksStep.Made>().rocks;
        if (rocks != null)
            foreach (var r in rocks.rocks) solids.Add(new Vector3(r.at.x, r.at.z, Mathf.Max(r.size.x, r.size.z) * 0.5f));
        foreach (var palm in raised.Of<PalmsStep.Made>().palms ?? new List<PalmGroves.Palm>()) solids.Add(new Vector3(palm.at.x, palm.at.z, 0.3f));
        if (!IslandPlantsStep.Plants(raised.plan)) return solids;
        var plants = raised.Of<IslandPlantsStep.Made>().walkedRound ?? throw new System.InvalidOperationException("asked for what stands on an island before its plants were made");
        foreach (var thing in plants.All()) solids.Add(new Vector3(thing.at.x, thing.at.y, thing.stem > 0f ? thing.stem * RootsFlare + 0.2f : thing.size * LiesAcross));
        return solids;
    }

    public static System.Func<Vector2, float> Drawn(RaisedIsland raised)
    {
        var rock = raised.Of<BrokenCliffsStep.Made>().rock;
        return at => rock != null && rock.Changed(at.x, at.y) ? rock.TopAt(at.x, at.y) : BeachPlants.GroundAt(raised.heights, raised.n, raised.step, raised.plan.half, at);
    }

    public static void KeepTheLedge(MadeIslands from, int seed, PlacedIsland p, IslandPlan plan, IslandShape shape)
    {
        if (p.recipe.biome.id != "birdmount" || !Holds(from.PlacedIn(seed), q => from.GrantOf(seed, q), p, LegendSettings.Default)) return;
        var signs = RocSigns.Of(shape.Height, shape.recipe.LandReach);
        if (signs == null) return;
        plan.planted.rounds.Add(new PlantedIsland.Round { at = signs.ledge, reach = RocSigns.LedgeReach });
        plan.planted.rounds.Add(new PlantedIsland.Round { at = signs.lip + signs.down * 6f, reach = 5f });
    }
}
