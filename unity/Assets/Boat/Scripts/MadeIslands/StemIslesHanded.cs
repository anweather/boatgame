using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's islands on a stem made and handed to the islands' plan (brief 420), each with its rock, its shape from afar and its wood: the ground is the sea's bed, the land in the air a rock of its own (StemCliffs), and the island maker's own jungle is planted on that land (PlantedIsland.over), each tree set on the rock. Nothing of it is made before somebody asks for the islands of a world.
public sealed class StemIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly StemPlace place;
        readonly System.Lazy<StemIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(StemPlace place)
        {
            this.place = place;
            shape = new System.Lazy<StemIsle>(() => new StemIsle(place.seed));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(StemLand.Shape(Shape), Shape.half, StemLand.Step(Shape)));
        }

        public StemIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public Vector3 MooredInWorld => new Vector3(place.centre.x, 0f, place.centre.y) + Shape.Moored;
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new StemCliffs(Shape, heights, n, step, half), CliffLook.Stem) { far = () => StemFar.Of(Shape) };

        public PlantedIsland Wood(int worldSeed)
        {
            var above = new MadeGround(StemLand.Above(Shape), Shape.half, StemLand.Step(Shape));
            var planted = new PlantedIsland { biome = StemLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Shape.peak, bySquares = true, over = above };
            planted.rounds.Add(new PlantedIsland.Round { at = Vector2.zero, reach = StemIsle.ShaftIn + StemIsle.LedgeWide + ClearOfTheWay });
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.hole, reach = StemIsle.HoleWide + ClearOfTheHole });
            for (int k = 1; k < Shape.trail.Count; k++) planted.Add(Shape.trail[k - 1], Shape.trail[k], PlantedIsland.TroddenHalf);
            above.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = StemLand.Step(Shape), peak = Shape.peak, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float ClearOfTheWay = 3f, ClearOfTheHole = 7f;

    readonly IslandWorld world;
    readonly List<SpireAsked> asked;
    readonly Dictionary<int, List<Isle>> made = new();

    public StemIslesHanded(IslandWorld world, List<SpireAsked> asked = null) => (this.world, this.asked) = (world, asked);

    public System.Action<int, Isle> Told { get; set; }

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            if (KindsApart.Shared(worldSeed) is { } shared) return made[worldSeed] = Isles(worldSeed, shared.stems);
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            var spires = world.SpiresFrom is SpireIslesHanded of ? of.Of(worldSeed).ConvertAll(isle => isle.place) : new List<SpirePlace>();
            var all = StemPlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, spires, asked);
            return made[worldSeed] = Isles(worldSeed, all);
        }
    }

    List<Isle> Isles(int worldSeed, List<StemPlace> places)
    {
        var all = places.ConvertAll(p => new Isle(p));
        foreach (var isle in all) Told?.Invoke(worldSeed, isle);
        return all;
    }

    public Isle Nearest(int worldSeed, Vector2 to)
    {
        Isle best = null;
        foreach (var isle in Of(worldSeed))
            if (best == null || World.Distance(isle.place.centre, to) < World.Distance(best.place.centre, to)) best = isle;
        return best;
    }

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
        foreach (var isle in Of(worldSeed)) yield return new Vector3(isle.place.centre.x, isle.place.centre.y, StemIsle.WidestHalf);
    }

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Rock);
        world.StandBeside(this);
    }

    public static StemIslesHanded Current => IslandWorld.Current.Beside<StemIslesHanded>();
}
