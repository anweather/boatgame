using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The castle town handed to the islands' plan (#1824), as the islands of pools and the cut islands are: one a world, where CastlePlace puts it, its ground a made island's (MadeGround), its ocean cliff a rock of its own (CastleShore), its wood the pines' own kept off the town. Planned when it is first asked for.
public sealed class CastleHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly int world;
        public readonly Vector2 centre;
        readonly Lazy<CastlePlan> plan;
        readonly Lazy<MadeGround> ground;
        readonly Lazy<KeptGround> paved;
        readonly Lazy<(CastleFar far, List<CastleTree> trees)> laid;

        public Isle(int world, Vector2 centre, Func<CastlePlan> planned)
        {
            (this.world, this.centre) = (world, centre);
            plan = new Lazy<CastlePlan>(planned);
            ground = new Lazy<MadeGround>(() => new MadeGround(CastleIsleLand.Shape(Plan), CastleIsleLand.Half, CastleIsleLand.Step));
            paved = new Lazy<KeptGround>(() => CastlePaving.Bare(Plan));
            laid = new Lazy<(CastleFar, List<CastleTree>)>(() => (CastleFar.Of(new CastleTown(Plan).Faces), CastleTrees.Of(Plan)));
        }

        public CastlePlan Plan => plan.Value;
        public CastleFar Far => laid.Value.far;
        public List<CastleTree> Trees => laid.Value.trees;
        public KeptGround Paved => paved.Value;
        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new CastleShore(Plan, heights, n, step, half), Look) { far = () => CastleFar.Rock(Plan) };

        public PlantedIsland Wood()
        {
            var planted = new PlantedIsland { biome = CastleIsleLand.BiomeId, seed = unchecked(Plan.recipe.seed * 31 + world * 7919), weatherFrom = GroundLayers.WeatherFrom(world), peak = Ground.Peak, bySquares = true, wild = (_, gone) => new CastleWoods(Plan, Trees, Paved, gone) };
            foreach (var w in Plan.ways) planted.streets.Add(new PlantedIsland.Street { line = new List<Vector2>(w.line.points), half = w.half, wear = 1f });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood() => new() { seed = CastlePlace.Salt, ground = Ground, centre = centre, half = CastleIsleLand.Half, reach = CastleIsleLand.Reach, step = CastleIsleLand.Step, peak = Ground.Peak, planted = IslandPlantsSwitch.On ? Wood() : null, bare = Paved };
    }

    public static readonly CliffLook Look = CliffLook.Of(CastleRock.Page, new Color(0.62f, 0.59f, 0.53f), new Color(0.4f, 0.44f, 0.26f));

    readonly IslandWorld world;
    readonly Func<CastlePlan> planned;
    readonly Dictionary<int, Isle> made = new();

    public CastleHanded(IslandWorld world, Func<CastlePlan> planned) => (this.world, this.planned) = (world, planned);

    public Action<Isle> Told { get; set; }
    public int Gates { get; set; }

    public Isle Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            var kept = world.HandMade(worldSeed);
            var isle = CastlePlace.Of(worldSeed, IslandLayout.All(worldSeed, kept), kept, Others(worldSeed)) is { } at ? new Isle(worldSeed, at, planned) : null;
            if (isle != null) Told?.Invoke(isle);
            return made[worldSeed] = isle;
        }
    }

    List<Vector2> Others(int seed)
    {
        var all = new List<Vector2>();
        if (KindsApart.Asked != NewKinds.None) all.AddRange(KindsApart.Of(seed, KindsApart.Asked, KindsApart.HillLines).Stood);
        if (CastleIsleSwitch.On && CastleStandsIn.Of(world, seed) is { } isle) all.Add(isle.centre);
        if (world.SpiresFrom is SpireIslesHanded spires) all.AddRange(spires.Of(seed).Select(o => o.place.centre));
        if (world.PoolsFrom is PoolIslesHanded pools) all.AddRange(pools.Of(seed).Select(o => o.place.centre));
        if (world.Beside<CutIslesHanded>() is { } cuts) all.AddRange(cuts.Of(seed).Select(o => o.place.centre));
        if (world.Beside<StemIslesHanded>() is { } stems) all.AddRange(stems.Of(seed).Select(o => o.place.centre));
        return all;
    }

    public Isle Under(IMadeGround ground)
    {
        lock (made) return made.Values.FirstOrDefault(isle => isle != null && isle.Grounded(ground));
    }

    public List<SpireStood> Stood(int worldSeed) => Of(worldSeed) is { } isle ? new List<SpireStood> { isle.Stood() } : new List<SpireStood>();

    public IEnumerable<Vector3> Circles(int worldSeed)
    {
        if (Of(worldSeed) is { } isle) yield return new Vector3(isle.centre.x, isle.centre.y, CastleIsleLand.Half);
    }

    public static CastleHanded Current => IslandWorld.Current.Beside<CastleHanded>();

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Rock);
        world.StandBeside(this);
    }
}
