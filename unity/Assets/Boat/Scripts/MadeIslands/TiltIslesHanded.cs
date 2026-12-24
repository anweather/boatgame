using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's tilted islands made and handed to the islands' plan (brief 441), as the islands cut in two are: their places by TiltPlaces, clear of the spires and the cuts, their ground a made island's (MadeGround), their walls the layered rock (CutCliffs), their grass, heather and wind-bent thorn the island maker's own plants, none on the bare rock, the way up or the landing. An island is worked out when it is first asked for.
public sealed class TiltIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly TiltPlace place;
        readonly System.Lazy<TiltIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(TiltPlace place)
        {
            this.place = place;
            shape = new System.Lazy<TiltIsle>(() => new TiltIsle(place.seed));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(TiltLand.Shape(Shape), Shape.half, TiltLand.Step(Shape)));
        }

        public TiltIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new CutCliffs(Shape, heights, n, step, half), ((ILayeredIsle)Shape).Look) { far = () => CutFar.Of(Shape) };

        public PlantedIsland Wood(int worldSeed)
        {
            var planted = new PlantedIsland { biome = TiltLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Ground.Peak, bySquares = true, landing = Shape.landing };
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.landing, reach = LandingKept });
            for (float s = 0f; s <= Shape.way.Length; s += WayKept) planted.rounds.Add(new PlantedIsland.Round { at = Shape.way.Along(s), reach = WayKept });
            planted.rounds.Add(new PlantedIsland.Round { at = new Vector2(BushesBelow * Shape.longWay - ShortGrass, 0f), reach = ShortGrass });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = TiltLand.Step(Shape), peak = Shape.peak, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float LandingKept = 12f, WayKept = 2.5f, ShortGrass = 4000f, BushesBelow = 0.14f;

    readonly IslandWorld world;
    readonly Dictionary<int, List<Isle>> made = new();

    public TiltIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            var spires = world.SpiresFrom is SpireIslesHanded others ? others.Of(worldSeed).ConvertAll(o => o.place) : new List<SpirePlace>();
            if (world.CutsFrom is CutIslesHanded cuts) spires = spires.Concat(cuts.Of(worldSeed).ConvertAll(o => new SpirePlace(SpireSize.Middle, o.place.seed, o.place.centre))).ToList();
            var all = TiltPlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, spires).ConvertAll(p => new Isle(p));
            foreach (var isle in all) Told?.Invoke(worldSeed, isle);
            return made[worldSeed] = all;
        }
    }

    public Isle Near(int worldSeed, Vector2 to, float within)
    {
        foreach (var isle in Of(worldSeed))
            if (World.Distance(isle.place.centre, to) < within) return isle;
        return null;
    }

    public Isle Under(IMadeGround ground)
    {
        lock (made) return made.Values.SelectMany(some => some).FirstOrDefault(isle => ReferenceEquals(isle.Ground, ground));
    }

    public List<SpireStood> Stood(int worldSeed)
    {
        var all = Of(worldSeed);
        var stood = new SpireStood[all.Count];
        LowWork.For(0, all.Count, k => stood[k] = all[k].Stood(worldSeed));
        return new List<SpireStood>(stood);
    }

    public static TiltIslesHanded Current => IslandWorld.Current.TiltsFrom as TiltIslesHanded;

    public void HandIn()
    {
        RockHanded.AndBeside(ground => Under(ground)?.Rock);
        world.StandTilts(this);
    }
}
