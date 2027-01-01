using System.Collections.Generic;
using UnityEngine;

// The island with the dam made and handed to the islands' plan (702), as the castle's is: its place by DamStandsIn, its ground a made island's (DamIsleGround), its wall, overflow and lake as they are read from the sea (DamIsleFar) handed with it. The island itself is worked out when its ground is first asked for, once for all worlds. What stands and flows on it near by is DamInWorld's.
public sealed class DamIslesHanded : ISpiresStood
{
    public const float SeenTo = 14000f;

    static readonly System.Lazy<DamIsle> made = new(() => new DamIsle());

    public static DamIsle Whole => made.Value;

    public static readonly CliffLook Stone = new(new Color(0.52f, 0.48f, 0.41f), new Color(0.30f, 0.34f, 0.17f));

    public sealed class Isle
    {
        public readonly Vector2 centre;
        readonly System.Lazy<MadeGround> ground = new(() => new MadeGround(DamIsleGround.Shape(Whole), DamLand.Half, DamIsleGround.Step) { covers = (_, at, colour) => DamIsleGround.Painted(Whole, at, colour) });
        readonly System.Lazy<DamSpared> spared = new(() => new DamSpared(Whole));

        public Isle(Vector2 centre) => this.centre = centre;

        public MadeGround Ground => ground.Value;
        public bool Grounded(IMadeGround asked) => ground.IsValueCreated && ReferenceEquals(ground.Value, asked);
        public DamSpared Spared => spared.Value;
        public RockHanded Far => new(Ground, (_, _, _, _) => null, Stone) { far = () => CastleFarWoods.With(CastleIslesHanded.FarOf(DamIsleFar.Make()), Whole.woods.all) };

        public SpireStood Stood() => new() { seed = DamSite.Seed, ground = Ground, centre = centre, half = DamLand.Half, reach = DamIsleGround.Reach, step = DamIsleGround.Step, peak = DamIsleGround.Peak, seenTo = SeenTo, planted = IslandPlantsSwitch.On ? spared.Value.Wood() : null, bare = spared.Value.bare, spared = () => spared.Value.Rounds() };
    }

    readonly IslandWorld world;
    readonly Dictionary<int, Isle> stands = new();

    public DamIslesHanded(IslandWorld world) => this.world = world;

    public System.Action<int, Isle> Told { get; set; }

    public Isle Of(int worldSeed)
    {
        lock (stands)
        {
            if (stands.TryGetValue(worldSeed, out var known)) return known;
            var isle = DamStandsIn.Of(world, worldSeed) is { } at ? new Isle(at) : null;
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
        if (Of(worldSeed) is { } isle) yield return new Vector3(isle.centre.x, isle.centre.y, DamLand.Half);
    }

    public void HandIn()
    {
        RockHanded.AlsoBeside(ground => Under(ground)?.Far);
        world.StandBeside(this);
    }

    public static DamIslesHanded Current => IslandWorld.Current.Beside<DamIslesHanded>();
}
