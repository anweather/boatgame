using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's ring with one gap made and handed to the islands' plan (brief 440), as the islands cut in two are: its place by RingPlaces, its ground a made island's (MadeGround), its rim a rock of its own (RingCliffs), its wood the island maker's own plants, none on the bare rock, the way up, the landing or under the overhang. It is worked out when it is first asked for, and looked for to 60 km.
public sealed class RingIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly RingPlace place;
        readonly System.Lazy<RingIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(RingPlace place)
        {
            this.place = place;
            shape = new System.Lazy<RingIsle>(() => new RingIsle(place.seed, place.stormFrom));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(RingLand.Shape(Shape), Shape.half, RingLand.Step(Shape)));
        }

        public RingIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new RingCliffs(Shape, heights, n, step, half), LookOf(Shape)) { far = () => RingFar.Of(Shape) };

        public PlantedIsland Wood(int worldSeed)
        {
            var planted = new PlantedIsland { biome = RingLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Ground.Peak, bySquares = true, landing = Shape.landing };
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.landing, reach = LandingKept });
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.shelter.front, reach = RingShelter.RoomHalf + 6f });
            for (float s = 0f; s <= Shape.way.Length; s += WayKept) planted.rounds.Add(new PlantedIsland.Round { at = Shape.way.Along(s), reach = WayKept });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = RingLand.Step(Shape), peak = Shape.peak, seenTo = SeenTo, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float LandingKept = 12f, WayKept = 2.5f, SeenTo = 60000f;

    public static CliffLook LookOf(RingIsle isle) => CliffLook.Banded(isle.tint);

    readonly IslandWorld world;
    readonly Dictionary<int, List<Isle>> made = new();

    public RingIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    List<SpirePlace> Before(int worldSeed)
    {
        var stood = world.SpiresFrom is SpireIslesHanded spires ? spires.Of(worldSeed).ConvertAll(o => o.place) : new List<SpirePlace>();
        if (world.CutsFrom is CutIslesHanded cuts) stood.AddRange(cuts.Of(worldSeed).ConvertAll(o => new SpirePlace(SpireSize.Middle, o.place.seed, o.place.centre)));
        return stood;
    }

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            var all = RingPlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, Before(worldSeed)).ConvertAll(p => new Isle(p));
            foreach (var isle in all) Told?.Invoke(worldSeed, isle);
            return made[worldSeed] = all;
        }
    }

    public Isle Near(int worldSeed, Vector2 to, float within) => Of(worldSeed).Find(isle => World.Distance(isle.place.centre, to) < within);

    public Isle Under(IMadeGround ground)
    {
        lock (made) return made.Values.SelectMany(some => some).FirstOrDefault(isle => ReferenceEquals(isle.Ground, ground));
    }

    public List<SpireStood> Stood(int worldSeed) => Of(worldSeed).ConvertAll(isle => isle.Stood(worldSeed));

    public static RingIslesHanded Current => IslandWorld.Current.RingsFrom as RingIslesHanded;

    public void HandIn()
    {
        RockHanded.AndBeside(ground => Under(ground)?.Rock);
        world.StandRings(this);
    }
}
