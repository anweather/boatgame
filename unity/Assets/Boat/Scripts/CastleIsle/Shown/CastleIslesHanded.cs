using System.Collections.Generic;
using UnityEngine;

// The island with the Japanese castle made and handed to the islands' plan (#1823), as the islands on a stem are: its place by CastleStandsIn, its ground a made island's (CastleIsleGround), what is built on it as the far view reads it (CastleIsleFar) handed with it. The island itself is worked out when its ground is first asked for, once for all worlds. What stands and grows on it near by is CastleInWorld's.
public sealed class CastleIslesHanded : ISpiresStood
{
    public const float Reach = 380f, SeenTo = 14000f;

    static readonly System.Lazy<CastleIsle> made = new(() => new CastleIsle());

    public static CastleIsle Whole => made.Value;

    public static readonly CliffLook Granite = new(new Color(0.50f, 0.48f, 0.44f), new Color(0.30f, 0.34f, 0.17f));

    public sealed class Isle
    {
        public readonly CastleIslePlace place;
        readonly System.Lazy<MadeGround> ground;
        readonly System.Lazy<CastleSpared> spared = new(() => new CastleSpared(Whole));

        public Isle(CastleIslePlace place)
        {
            this.place = place;
            ground = new System.Lazy<MadeGround>(() => new MadeGround(CastleIsleGround.Shape(Whole), CastleIsleRock.Half, CastleIsleGround.Step) { covers = (_, at, colour) => CastleIsleGround.Painted(Whole, at, colour) });
        }

        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public CastleSpared Spared => spared.Value;
        public RockHanded Far => new(Ground, (_, _, _, _) => null, Granite) { far = () => CastleFarWoods.With(FarOf(Whole.far), Whole.woods) };

        public SpireStood Stood() => new() { seed = CastleIsleRock.Seed % 1000, ground = Ground, centre = place.centre, half = CastleIsleRock.Half, reach = Reach, step = CastleIsleGround.Step, peak = CastleIsleGround.Peak, seenTo = SeenTo, planted = IslandPlantsSwitch.On ? spared.Value.Wood(place) : null, bare = spared.Value.bare, spared = () => spared.Value.Rounds() };
    }

    readonly IslandWorld world;
    readonly Dictionary<int, Isle> stands = new();

    public CastleIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    public static FarRock FarOf(CastleShape s) => new() { at = s.at.ToArray(), ways = s.up.ToArray(), colours = s.colour.ConvertAll(c => new Color(c.r, c.g, c.b, 0f)).ToArray(), tris = s.tris.ToArray() };

    public Isle Of(int worldSeed)
    {
        lock (stands)
        {
            if (stands.TryGetValue(worldSeed, out var known)) return known;
            var isle = CastleStandsIn.Of(world, worldSeed) is { } place ? new Isle(place) : null;
            stands[worldSeed] = isle;
            if (isle != null) Told?.Invoke(worldSeed, isle);
            return isle;
        }
    }

    public Isle Under(IMadeGround ground)
    {
        lock (stands)
            foreach (var isle in stands.Values)
                if (isle != null && isle.Grounded(ground)) return isle;
        return null;
    }

    public List<SpireStood> Stood(int worldSeed) => Of(worldSeed) is { } isle ? new List<SpireStood> { isle.Stood() } : new List<SpireStood>();

    public IEnumerable<Vector3> Circles(int worldSeed)
    {
        if (Of(worldSeed) is { } isle) yield return new Vector3(isle.place.centre.x, isle.place.centre.y, CastleIsleRock.Half);
    }

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Far);
        world.StandBeside(this);
    }

    public static CastleIslesHanded Current => IslandWorld.Current.Beside<CastleIslesHanded>();
}
