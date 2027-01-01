using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's islands of pools made and handed to the islands' plan (brief 419), as the islands of spires are (SpireIslesHanded), beside them: their places by PoolPlaces on what already stands in that world, their ground a made island's (MadeGround), their stone and water PoolCliffs, their wood the island maker's own, none of it on the stone or the landing. An island is worked out when it is first asked for.
public sealed class PoolIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly PoolPlace place;
        readonly System.Lazy<PoolIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(PoolPlace place)
        {
            this.place = place;
            shape = new System.Lazy<PoolIsle>(() => PoolIsle.Climbed(place.seed));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(PoolLand.Shape(Shape), Shape.half, PoolLand.Step(Shape)));
        }

        public PoolIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public Vector2 LandingInWorld => place.centre + Shape.landing;
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new PoolCliffs(Shape, heights, n, step, half), Look) { far = () => PoolFar.Of(Shape) };

        public PlantedIsland Wood(int worldSeed)
        {
            var planted = new PlantedIsland { biome = PoolLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Ground.Peak, bySquares = true, landing = Shape.landing };
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.landing, reach = LandingKept });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = PoolLand.Step(Shape), peak = Shape.peak, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float LandingKept = 12f, SpiresReach = 3200f;
    public static readonly CliffLook Look = new(new Color(0.64f, 0.62f, 0.58f), new Color(0.32f, 0.4f, 0.18f));

    readonly IslandWorld world;
    readonly Dictionary<int, List<Isle>> made = new();

    public PoolIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            if (KindsApart.Shared(worldSeed) is { } shared) return made[worldSeed] = Isles(worldSeed, shared.pools);
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            if (world.SpiresFrom is SpireIslesHanded spires) kept = kept.Concat(spires.Of(worldSeed).Select(s => new Vector3(s.place.centre.x, s.place.centre.y, SpiresReach))).ToList();
            var all = PoolPlaces.Of(worldSeed, placed, kept);
            return made[worldSeed] = Isles(worldSeed, all);
        }
    }

    List<Isle> Isles(int worldSeed, List<PoolPlace> places)
    {
        var all = places.ConvertAll(p => new Isle(p));
        foreach (var isle in all) Told?.Invoke(worldSeed, isle);
        return all;
    }

    public Isle Nearest(int worldSeed, Vector2 to) => Of(worldSeed).OrderBy(isle => World.Distance(isle.place.centre, to)).FirstOrDefault();

    public Isle Under(IMadeGround ground)
    {
        lock (made) return made.Values.SelectMany(some => some).FirstOrDefault(isle => isle.Grounded(ground));
    }

    public List<SpireStood> Stood(int worldSeed)
    {
        var all = Of(worldSeed);
        var stood = new SpireStood[all.Count];
        LowWork.For(0, all.Count, k => stood[k] = all[k].Stood(worldSeed));
        return new List<SpireStood>(stood);
    }

    public IEnumerable<Vector3> Circles(int worldSeed)
    {
        foreach (var isle in Of(worldSeed)) yield return new Vector3(isle.place.centre.x, isle.place.centre.y, PoolPlaces.Reach);
    }

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Rock);
        world.StandPools(this);
    }

    public static PoolIslesHanded Current => IslandWorld.Current.PoolsFrom as PoolIslesHanded;
}
