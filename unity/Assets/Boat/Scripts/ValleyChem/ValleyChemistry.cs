using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Chem;
using UnityEngine;
using CellWorld = Chem.World;

// The valley isle as a chemistry world (I26a, D41): the game's chemistry rules over the isle's cells (ValleyCells), every chunk asleep as it is made, world metres turned to the isle's cells around IslandPlan.ValleyCentre, and a step that wakes the chunks near the players (the core's ChunkPlanner) and then steps the world once. The valley's own reach, twice the core's (the user, 2026-12-05): a chunk wakes within 4 chunks of a player (about 400 m) and stays awake to 6 (about 580 m); sim.json is not changed. Beyond, a fire freezes until someone comes back: no chunk lingers past the keep (the core's linger would carry a fire on, 16 chunks at a time, each for 5 minutes more, away from everyone). The 5e game's own weather (its rain, storms and meteor showers) never acts on the valley: its calm lasts for ever, so the cells change only by what is done to them.
public sealed class ValleyChemistry
{
    public static readonly string[] RuleFiles = { "materials.json", "reactions.json", "sim.json", "elements.json", "spells.json", "groups.json" };

    public const int WakeChunks = 4, KeepChunks = 6, LingerChunks = 0;

    public const uint Seed = 1;

    public const int NoWeatherOfItsOwn = int.MaxValue;

    public readonly CellWorld world;
    public readonly ValleyCells cells;
    readonly ChunkPlanner planner = new ChunkPlanner();
    readonly List<(int x, int y)> near = new List<(int x, int y)>();

    public ValleyChemistry(Rules rules, ValleyCells cells, uint seed = Seed)
    {
        if (rules == null) throw new ArgumentNullException(nameof(rules));
        this.cells = cells ?? throw new ArgumentNullException(nameof(cells));
        world = new CellWorld(rules, cells.W, cells.H, seed);
        world.MakeFrom(cells);
        world.SetAllActive(false);
    }

    public static Rules ReadRules(string folder) =>
        ValleyRules(Rules.FromJson(RuleFiles.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(folder, f)))));

    public static Rules ValleyRules(Rules rules)
    {
        StreamingParams reach = rules.Sim.Streaming;
        reach.Reach = WakeChunks;
        reach.Keep = KeepChunks;
        reach.LingerChunks = LingerChunks;
        WeatherParams sky = rules.Sim.Weather;
        sky.CalmPeriods = NoWeatherOfItsOwn;
        return rules;
    }

    public static ValleyChemistry Read(string rulesFolder, string isleFolder, uint seed = Seed) =>
        new ValleyChemistry(ReadRules(rulesFolder), ValleyCells.Read(isleFolder), seed);

    public float CellMetres => cells.ground.cell;

    public (int x, int y) CellOf(Vector2 at)
    {
        var local = at - IslandPlan.ValleyCentre;
        return (Mathf.FloorToInt(local.x / CellMetres + cells.W * 0.5f), Mathf.FloorToInt(cells.H * 0.5f - local.y / CellMetres));
    }

    public Vector2 MetresOf(int x, int y) => IslandPlan.ValleyCentre + cells.ground.Middle(x, y);

    public int Awake => world.ActiveChunks.Count;

    public const int LightReach = 1, MeadowReach = 40;
    public const string Fire = "fire", Water = "water", Meadow = "grass";

    public int Light(int x, int y)
    {
        int lit = 0;
        for (int dy = -LightReach; dy <= LightReach; dy++)
            for (int dx = -LightReach; dx <= LightReach; dx++)
            {
                world.Apply(x + dx, y + dy, Fire);
                if (world.IsActiveAt(x + dx, y + dy) && world.At(x + dx, y + dy).Fire > 0) lit++;
            }
        return lit;
    }

    public int Wet(int x, int y, int reach, int power)
    {
        int wet = 0;
        for (int dy = -reach; dy <= reach; dy++)
            for (int dx = -reach; dx <= reach; dx++)
            {
                if (dx * dx + dy * dy > reach * reach || !world.IsActiveAt(x + dx, y + dy)) continue;
                world.Apply(x + dx, y + dy, Water, power);
                wet++;
            }
        return wet;
    }

    public int DouseAll()
    {
        var burning = new List<(int x, int y)>();
        foreach (var (cx, cy) in world.ActiveChunks)
        {
            var all = world.ChunkCells(cx, cy);
            for (int i = 0; i < all.Length; i++)
                if (all[i].Fire > 0) burning.Add(((cx << Chunks.Shift) + (i & Chunks.Mask), (cy << Chunks.Shift) + (i >> Chunks.Shift)));
        }
        foreach (var (x, y) in burning) world.Apply(x, y, Water);
        return burning.Count;
    }

    public bool MeadowNear(int x, int y, out (int x, int y) at)
    {
        var made = new Cell();
        for (int r = 0; r < MeadowReach; r++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r || !AllMeadow(x + dx, y + dy, made)) continue;
                    at = (x + dx, y + dy);
                    return true;
                }
        at = (x, y);
        return false;
    }

    bool AllMeadow(int x, int y, Cell made)
    {
        for (int dy = -LightReach; dy <= LightReach; dy++)
            for (int dx = -LightReach; dx <= LightReach; dx++)
            {
                cells.Make(x + dx, y + dy, made);
                if (made.T != Meadow) return false;
            }
        return true;
    }

    public void Step(IReadOnlyList<Vector2> players)
    {
        near.Clear();
        if (players != null)
            foreach (var p in players) near.Add(CellOf(p));
        if (near.Count == 0)
        {
            if (Awake > 0) world.SetAllActive(false);
        }
        else ChunkStreaming.Apply(world, planner.Plan(world, near));
        world.Step();
    }
}
