using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's islands of spires made and handed to the islands' plan (brief 406), each with its rock and its shape from afar: their places by SpirePlaces on what already stands in that world, their ground a made island's (MadeGround, so its sand, wood and stone are the island maker's looks), their spires a rock of their own (SpireCliffs). An island is worked out when it is first asked for; the plan of where they stand is kept by the world's seed.
public sealed class SpireIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly SpirePlace place;
        readonly System.Lazy<SpireIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(SpirePlace place)
        {
            this.place = place;
            shape = new System.Lazy<SpireIsle>(() => new SpireIsle(place.seed, place.size));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(SpireLand.Shape(Shape), Shape.half, SpireLand.Step(Shape)));
        }

        public SpireIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public Vector2 LandingInWorld => place.centre + Shape.landing;
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new SpireCliffs(Shape, heights, n, step, half), CliffLook.Peak) { far = () => SpireFar.Of(Shape) };
        public TownSpot Seats(TownSpot spot) => new(spot.key, place.centre, spot.size, Shape.half - spot.size * 0.5f, spot.sea);

        public PlantedIsland Wood(int worldSeed)
        {
            var planted = new PlantedIsland { biome = SpireLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Ground.Peak, bySquares = true, landing = Shape.landing };
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.landing, reach = LandingKept });
            foreach (var s in Shape.spires)
                foreach (var b in s.blades) planted.rounds.Add(new PlantedIsland.Round { at = b.at, reach = b.round * SpireBlade.FinAcross });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = SpireLand.Step(Shape), peak = Shape.peak, seenTo = Shape.Great ? GreatSeenTo : 0f, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float GreatSeenTo = 110000f, LandingKept = 12f;

    readonly IslandWorld world;
    readonly SpireAsked? great;
    readonly Dictionary<int, List<Isle>> made = new();

    public SpireIslesHanded(IslandWorld world, SpireAsked? great = null) => (this.world, this.great) = (world, great);

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            var all = SpirePlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, great).ConvertAll(p => new Isle(p));
            foreach (var isle in all) Told?.Invoke(worldSeed, isle);
            return made[worldSeed] = all;
        }
    }

    public System.Action<int, Isle> Told { get; set; }

    public Isle Nearest(int worldSeed, SpireSize size, Vector2 to)
    {
        Isle best = null;
        foreach (var isle in Of(worldSeed))
            if (isle.place.size == size && (best == null || World.Distance(isle.place.centre, to) < World.Distance(best.place.centre, to))) best = isle;
        return best;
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

    public void HandIn()
    {
        RockHanded.Beside(ground => Under(ground)?.Rock);
        world.StandSpires(this);
    }

    public static SpireIslesHanded Current => IslandWorld.Current.SpiresFrom as SpireIslesHanded;
}
