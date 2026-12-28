using System;
using System.Collections.Generic;
using UnityEngine;

// The sleeping hills handed to the islands' world (brief 407, -sleeping-hill): each line of SleepingHillPlace.All given its free water among the world's islands and cities, its ground made only when somebody comes near, and in the greatest one's ground the openings of the city in the cave and its two ways (HollowWays). Where the city's hall then stands is CityStands.
public sealed class HillsHanded : IStandingIsles
{
    public const float SmokeTop = 1050f, SmokeWide = 5f, StormHides = 0.35f, HolesFine = 0.5f, MouthsFine = 0.75f, OpenPast = 0.35f, SlitPast = 0.05f, CaveMeshFrom = -12.8f, CoveMeshFrom = -124f;

    static readonly Lazy<HollowWays> ways = new(() => new HollowWays());

    public static HollowWays Ways => ways.Value;

    public static HillsHanded Now => IslandWorld.Current.Standing as HillsHanded;

    public static Vector3? CityStands => Now?.greatest is not { } g ? null : new Vector3(g.centre.x + HillCape.Hall.x, 0f, g.centre.y + HillCape.Hall.y);

    public StandingIsle greatest { get; private set; }

    public SleepingHill Greatest => greatest == null ? null : HillOf(System.Array.Find(lines, l => l.key == greatest.key));

    public readonly HillLine[] lines;
    readonly bool madeIslands;
    readonly Dictionary<int, IReadOnlyList<StandingIsle>> kept = new();
    static readonly Dictionary<(int, HillSize), SleepingHill> hills = new();
    IReadOnlyList<GroundOpening> openings;

    public HillsHanded(HillLine[] lines, bool madeIslands) => (this.lines, this.madeIslands) = (lines, madeIslands);

    public static HillsHanded HandIn(IslandWorld world, HillLine[] lines, bool madeIslands, int worldSeed)
    {
        var handed = new HillsHanded(lines, madeIslands);
        world.Standing = handed;
        foreach (var isle in handed.In(worldSeed))
            if (isle.key == SleepingHillPlace.TheCitys) handed.greatest = isle;
        return handed;
    }

    public static void Stop(IslandWorld world) => world.Standing = null;

    public static SleepingHill HillOf(HillLine line)
    {
        lock (hills) return hills.TryGetValue((line.seed, line.size), out var known) ? known : hills[(line.seed, line.size)] = new SleepingHill(line.seed, line.size);
    }

    public IReadOnlyList<StandingIsle> In(int worldSeed)
    {
        lock (kept)
        {
            if (kept.TryGetValue(worldSeed, out var known)) return known;
            if (KindsApart.Shared(worldSeed) is { } shared) return kept[worldSeed] = shared.hills.ConvertAll(h => Isle(h.line, HillOf(h.line), h.at));
            var others = Neighbours(worldSeed, madeIslands);
            var stand = new List<StandingIsle>();
            foreach (var line in lines)
            {
                var hill = HillOf(line);
                if (SleepingHillPlace.Choose(line, hill.reach, others) is not { } at) continue;
                others.Add(new HillNeighbour(at, hill.reach, SleepingHillPlace.ClearOfAnIsland));
                stand.Add(Isle(line, hill, at));
            }
            return kept[worldSeed] = stand;
        }
    }

    public static List<HillNeighbour> Neighbours(int worldSeed, bool madeIslands)
    {
        var others = new List<HillNeighbour>();
        var plain = new IslandWorld();
        var handMade = plain.HandMade(worldSeed);
        foreach (var c in handMade) others.Add(new HillNeighbour(new Vector2(c.x, c.y), c.z, SleepingHillPlace.ClearOfAnIsland));
        if (madeIslands)
        {
            var placed = IslandLayout.All(worldSeed, handMade);
            var sites = WorldSites.Make(worldSeed, placed);
            foreach (var p in placed) others.Add(new HillNeighbour(p.centre, p.recipe.LandReach, sites.GrantOf(p) == SiteGrant.City ? SleepingHillPlace.ClearOfACity : SleepingHillPlace.ClearOfAnIsland));
            return others;
        }
        int west = -World.SquaresAround / 2, south = -World.SquaresNorthSouth / 2;
        for (int j = south; j < south + World.SquaresNorthSouth; j++)
            for (int i = west; i < west + World.SquaresAround; i++)
                if (plain.For(worldSeed, i, j) is { } p) others.Add(new HillNeighbour(p.centre, p.half, SleepingHillPlace.ClearOfAnIsland));
        return others;
    }

    StandingIsle Isle(HillLine line, SleepingHill hill, Vector2 at)
    {
        bool city = line.size == HillSize.Great;
        var hole = city ? HillCape.Pins[0].at : default;
        return new StandingIsle
        {
            key = line.key, centre = at, reach = hill.reach, half = SleepingHillIsle.HalfOf(hill), step = SleepingHillIsle.StepOf(line.size), peak = hill.peak, seed = line.seed * 71 + 407,
            smoke = city ? new IslandSmoke(hole, HillCape.Pins[0].height, HillCape.Pins[0].height + SmokeTop, SmokeWide, StormHides, false) : default,
            ground = new Lazy<IMadeGround>(() => Ground(hill)),
            openings = city ? () => openings ??= OpeningsOf(hill) : null,
        };
    }

    public static MadeGround Ground(SleepingHill hill)
    {
        var isle = new SleepingHillIsle(hill);
        IslandPlan.PointsOf(isle.half, isle.step, out float step);
        return new MadeGround(isle.shape, isle.half, step);
    }

    public static float Open(Vector2 p, float high)
    {
        var ways = HillCape.InWays(p);
        return ways.x < (ways.y < -40f ? CoveMeshFrom : CaveMeshFrom) ? -1f : Ways.Air(new Vector3(ways.x, high, ways.y));
    }

    public static IReadOnlyList<GroundOpening> OpeningsOf(SleepingHill hill)
    {
        GroundOpening Of(string name, Vector2 at, float reach, float fine, float past = OpenPast) => new() { name = name, at = at, reach = reach, fine = fine, height = hill.Height, air = p => Open(new Vector2(p.x, p.z), p.y) - past };
        return new[]
        {
            Of("the hole in the roof", HillCape.Pins[0].at, 14f, HolesFine), Of("the slit", HillCape.Pins[1].at, 6f, HolesFine, SlitPast),
            Of("the sea cave's mouth", HillCape.OnIsland(-8f, -6f), 26f, MouthsFine), Of("the river's mouth", HillCape.OnIsland(-54f, -95f), 20f, MouthsFine),
            Of("the water gate", HillCape.Hall + new Vector2(143f, -156f), 26f, MouthsFine),
        };
    }
}
