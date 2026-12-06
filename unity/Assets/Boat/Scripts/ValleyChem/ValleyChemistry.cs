using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Chem;
using UnityEngine;
using CellWorld = Chem.World;

// The valley isle as a chemistry world (I26a, D41): the game's chemistry rules over the isle's cells (ValleyCells), every chunk asleep as it is made, world metres turned to the isle's cells around IslandPlan.ValleyCentre, and a step that wakes the chunks near the players (the core's ChunkPlanner) and then steps the world once, whole or in slices (StepSome, I26c). The valley's own reach, twice the core's (the user, 2026-12-05): a chunk wakes within 4 chunks of a player (about 400 m) and stays awake to 6 (about 580 m); sim.json is not changed. Fire keeps chunks awake (the user, 2026-12-06): past the keep a chunk still changing stays awake and wakes the neighbour its edge burns into, the nearest FireKeepsChunks of them at most, each for sim.json's lingerTicks (5 minutes); beyond the cap a fire freezes until someone comes back. Only the host or a lone player steps it (SteppedHere, I26c), every chance site counted (D23: DiceSites 0, the dice' stream untouched). The 5e game's own weather (its rain, storms and meteor showers) never acts on the valley: its calm lasts for ever, so the cells change only by what is done to them.
public sealed class ValleyChemistry
{
    public static readonly string[] RuleFiles = { "materials.json", "reactions.json", "sim.json", "elements.json", "spells.json", "groups.json" };

    public const int WakeChunks = 4, KeepChunks = 6, FireKeepsChunks = 24;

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
        reach.LingerChunks = FireKeepsChunks;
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

    public int KeptByFire => planner.Lingering.Count;

    public string Hash() => world.CellHash();

    public uint Rng => world.RngState;

    public static bool SteppedHere(bool together, bool hosting) => !together || hosting;

    public static int DiceSites(Rules rules)
    {
        int dice = 0;
        for (int i = 0; i < ChanceSites.Count; i++)
            if (rules.Sim.Chance.AdapterOf((ChanceSite)i) == ChanceParams.Dice) dice++;
        return dice;
    }

    public int DiceSites() => DiceSites(world.Rules);

    public const int LightReach = 1, MeadowReach = 40;
    public const string Fire = "fire", Water = "water";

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
                if (!ValleyCells.IsGrass(made.T)) return false;
            }
        return true;
    }

    public void Step(IReadOnlyList<Vector2> players)
    {
        world.FinishTick();
        Plan(players);
        world.Step();
    }

    public bool StepSome(IReadOnlyList<Vector2> players, Func<bool> over)
    {
        if (!world.TickInProgress) Plan(players);
        return world.StepSome(over);
    }

    public const float FullWind = 8f;
    public const int Thousand = 1000;

    public Vector2 Wind { get; set; }

    int owedAcross, owedAlong;

    public static (int across, int along, int acrossDir, int alongDir) WindShares(Vector2 toward)
    {
        float speed = toward.magnitude;
        if (speed < 1e-3f) return (0, 0, -1, -1);
        int windy = Mathf.RoundToInt(Thousand * Mathf.Clamp01(speed / FullWind));
        float east = Mathf.Abs(toward.x), north = Mathf.Abs(toward.y);
        int across = Mathf.RoundToInt(windy * east / (east + north));
        return (across, windy - across, toward.x >= 0 ? East : West, toward.y >= 0 ? North : South);
    }

    public const int North = 0, East = 1, South = 2, West = 3;

    void Blow()
    {
        if (world.Wind is { ticks: > 1 }) return;
        var (across, along, acrossDir, alongDir) = WindShares(Wind);
        owedAcross += across;
        owedAlong += along;
        if (owedAcross >= owedAlong && owedAcross >= Thousand)
        {
            owedAcross -= Thousand;
            world.Wind = (acrossDir, 1);
        }
        else if (owedAlong >= Thousand)
        {
            owedAlong -= Thousand;
            world.Wind = (alongDir, 1);
        }
        else world.Wind = null;
    }

    void Plan(IReadOnlyList<Vector2> players)
    {
        Blow();
        near.Clear();
        if (players != null)
            foreach (var p in players) near.Add(CellOf(p));
        if (near.Count == 0)
        {
            if (Awake > 0) world.SetAllActive(false);
        }
        else ChunkStreaming.Apply(world, planner.Plan(world, near));
    }
}
