using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A world's islands cut in two made and handed to the islands' plan (brief 421), as the islands of spires are: their places by CutPlaces, their ground a made island's (MadeGround), their walls a rock of their own (CutCliffs), their wood the island maker's own plants, none on the bare rock, the way up or the landing. An island is worked out when it is first asked for.
public sealed class CutIslesHanded : ISpiresStood
{
    public sealed class Isle
    {
        public readonly CutPlace place;
        readonly System.Lazy<CutIsle> shape;
        readonly System.Lazy<MadeGround> ground;

        public Isle(CutPlace place)
        {
            this.place = place;
            shape = new System.Lazy<CutIsle>(() => new CutIsle(place.seed, place.cut));
            ground = new System.Lazy<MadeGround>(() => new MadeGround(CutLand.Shape(Shape), Shape.half, CutLand.Step(Shape)));
        }

        public CutIsle Shape => shape.Value;
        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public RockHanded Rock => new(Ground, (heights, n, step, half) => new CutCliffs(Shape, heights, n, step, half), LookOf(Shape)) { far = () => CutFar.Of(Shape) };

        public PlantedIsland Wood(int worldSeed)
        {
            var planted = new PlantedIsland { biome = CutLand.Biome.id, seed = unchecked(place.seed * 31 + worldSeed * 7919), weatherFrom = GroundLayers.WeatherFrom(worldSeed), peak = Ground.Peak, bySquares = true, landing = Shape.landing };
            planted.rounds.Add(new PlantedIsland.Round { at = Shape.landing, reach = LandingKept });
            for (float s = 0f; s <= Shape.ravine.Length; s += WayKept) planted.rounds.Add(new PlantedIsland.Round { at = Shape.ravine.Along(s), reach = WayKept });
            Ground.covers = (look, at, colour) => IslandGroundCovers.Cover(planted.biome, planted.seed, MadeGround.GroundOf(look), colour, at);
            Ground.trodden = IslandGroundCovers.Trodden(planted.biome);
            return planted;
        }

        public SpireStood Stood(int worldSeed) => new() { seed = place.seed % 1000, ground = Ground, centre = place.centre, half = Shape.half, reach = Shape.reach, step = CutLand.Step(Shape), peak = Shape.peak, planted = IslandPlantsSwitch.On ? Wood(worldSeed) : null };
    }

    public const float LandingKept = 12f, WayKept = 2.5f;

    public static CliffLook LookOf(CutIsle isle) => CliffLook.Banded(isle.tint);

    readonly IslandWorld world;
    readonly Dictionary<int, List<Isle>> made = new();

    public CutIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    public List<Isle> Of(int worldSeed)
    {
        lock (made)
        {
            if (made.TryGetValue(worldSeed, out var known)) return known;
            if (KindsApart.Shared(worldSeed) is { } shared) return made[worldSeed] = Isles(worldSeed, shared.cuts);
            var kept = world.HandMade(worldSeed);
            var placed = IslandLayout.All(worldSeed, kept);
            var spires = world.SpiresFrom is SpireIslesHanded others ? others.Of(worldSeed).ConvertAll(o => o.place) : new List<SpirePlace>();
            var all = CutPlaces.Of(worldSeed, placed, WorldSites.Make(worldSeed, placed), kept, spires);
            return made[worldSeed] = Isles(worldSeed, all);
        }
    }

    List<Isle> Isles(int worldSeed, List<CutPlace> places)
    {
        var all = places.ConvertAll(p => new Isle(p));
        foreach (var isle in all) Told?.Invoke(worldSeed, isle);
        return all;
    }

    public Isle Near(int worldSeed, Vector2 to, float within)
    {
        foreach (var isle in Of(worldSeed))
            if (World.Distance(isle.place.centre, to) < within) return isle;
        return null;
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

    public static CutIslesHanded Current => IslandWorld.Current.Beside<CutIslesHanded>();

    public IEnumerable<Vector3> Circles(int worldSeed)
    {
        foreach (var isle in Of(worldSeed)) yield return new Vector3(isle.place.centre.x, isle.place.centre.y, CutIsle.WidestHalf);
    }

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Rock);
        world.StandBeside(this);
    }
}
