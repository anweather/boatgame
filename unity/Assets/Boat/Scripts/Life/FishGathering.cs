using System.Collections.Generic;
using UnityEngine;

// Where the open sea's fish gather (#1619, from experiment #1323): thin everywhere, and up to one more along a stream's foam line, in the slack water past an island's waters on its down-current side, and past a channel current's outflow, the largest of them counting; times the world's one scale, set by its belts' width so that the open sea holds as many fish in all as when they were spread evenly (Crowding makes up for the crowded squares, which hold one ground at most). The sea is read in Tile squares, each with currents of its own gathered round its middle, never the boats' set, so a place answers the same whoever asks, from wherever, on any thread. Places are the world's (World.Of). Plain C#, built in the core.
public sealed class FishGathering
{
    public const float Thin = 0.2f, FoamBand = 250f, SlackOff = 300f, SlackRadius = 500f, OutflowRadius = 500f, LeastStream = 0.2f;
    public const float FoamLine = SeaCurrents.StreamHalf + SeaCurrents.StreamFade * 0.5f;
    public const float Crowding = 1.015f;
    public const float Tile = 1000f, Gather = 5000f;
    public const int TilesKept = 256;

    readonly SeaCurrents currents;
    readonly List<(Vector2 at, float strength)> slacks = new();
    readonly List<(Vector2 at, float radius)> outflows = new();
    readonly Vector2 from;
    public readonly float scale;

    public FishGathering(WindBelts belts, IReadOnlyList<IslandPlan> islands, Vector2 from)
    {
        this.from = from;
        scale = ScaleOf(belts.width);
        var isles = new List<(Vector2 centre, float radius)>();
        foreach (var p in islands) isles.Add((p.centre, p.radius * Mathf.Sqrt(Mathf.Max(1f, p.stretch))));
        currents = new SeaCurrents(belts, isles);
        for (int i = 0; i < isles.Count; i++)
        {
            if (isles[i].radius < SeaCurrents.LeastRadius) continue;
            var centre = isles[i].centre;
            float share = currents.StreamShare(centre);
            if (share < LeastStream) continue;
            slacks.Add((centre + currents.StreamWay(centre) * (islands[i].half + PlanWater.IslandWaters + SlackOff), share));
        }
        foreach (var c in currents.channels)
        {
            var middle = c.a + (c.b - c.a).normalized * (c.ra + c.gap * 0.5f);
            outflows.Add((middle + c.way * c.half * 1.25f, Mathf.Max(OutflowRadius, c.gap * 0.5f)));
        }
    }

    public static float ScaleOf(float beltWidth) => Crowding / (Thin + 2f * FoamBand * Mathf.Sqrt(Mathf.PI) / beltWidth);

    public const float MostTimes = Crowding * (Thin + 1f) / Thin;

    public bool Covers(Vector2 at) => at.x >= from.x && at.y >= from.y && at.x < from.x + Tile && at.y < from.y + Tile;

    public float FromFoam(Vector2 at)
    {
        var belts = currents.belts;
        return Mathf.Abs(Mathf.Abs(belts.Across(at) - belts.Band(at) - 0.5f) * belts.width - FoamLine);
    }

    public float Rich(Vector2 at)
    {
        float rich = Falling(FromFoam(at) / FoamBand);
        foreach (var s in slacks) rich = Mathf.Max(rich, s.strength * Falling((at - s.at).magnitude / SlackRadius));
        foreach (var o in outflows) rich = Mathf.Max(rich, Falling((at - o.at).magnitude / o.radius));
        return rich;
    }

    static float Falling(float far) => far < 3f ? Mathf.Exp(-far * far) : 0f;

    public float Times(Vector2 at) => scale * (Thin + Rich(at));

    static readonly Dictionary<(int seed, int i, int j), FishGathering> tiles = new();
    static (IslandWorld world, int sources, bool grown, float width, float offset) tilesOf;

    public static FishGathering Of(int worldSeed, Vector2 at)
    {
        var belts = WindBelts.For(worldSeed, Pace.Settings);
        var world = IslandWorld.Current;
        var sums = (world, world.Sources, world.Options.homeGrown, belts.width, belts.offset);
        var key = (worldSeed, Mathf.FloorToInt(at.x / Tile), Mathf.FloorToInt(at.y / Tile));
        lock (tiles)
        {
            if (tilesOf != sums || tiles.Count >= TilesKept)
            {
                tiles.Clear();
                tilesOf = sums;
            }
            if (tiles.TryGetValue(key, out var kept)) return kept;
        }
        var islands = new List<IslandPlan>();
        var corner = new Vector2(key.Item2 * Tile, key.Item3 * Tile);
        IslandPlan.NearInWorld(worldSeed, corner + new Vector2(0.5f, 0.5f) * Tile, Gather, islands);
        var made = new FishGathering(belts, islands, corner);
        lock (tiles)
            if (tilesOf == sums) tiles[key] = made;
        return made;
    }

    public static float At(int worldSeed, Vector2 world) => Of(worldSeed, world).Times(world);
}
