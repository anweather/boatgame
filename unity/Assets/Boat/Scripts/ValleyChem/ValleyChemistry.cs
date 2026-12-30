using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Chem;
using UnityEngine;
using CellWorld = Chem.World;

// The valley isle as a chemistry world (I26a, D41): the game's chemistry rules over the isle's cells (ValleyCells), every chunk asleep as it is made, world metres turned to the isle's cells around IslandPlan.ValleyCentre, and a step that wakes the chunks near the players (the core's ChunkPlanner) and then steps the world once, whole or a part at a time (StepOne, I32): the plan, each chunk the waking unpacks and each it switches on or off, one a part, then the core's slices of the tick, so the first wake's 81 chunks and a woken chunk's catch-up are not one frame, and a tick a part at a time is the tick whole. The valley's own reach, twice the core's (the user, 2026-12-05): a chunk wakes within 4 chunks of a player (about 400 m) and stays awake to 6 (about 580 m); sim.json is not changed. Fire keeps chunks awake (the user, 2026-12-06): past the keep a chunk still changing stays awake and wakes the neighbour its edge burns into, the nearest FireKeepsChunks of them at most, each for sim.json's lingerTicks (5 minutes); beyond the cap a fire freezes until someone comes back. A deed (Light, Wet, DouseAll) notes the chunks it touched for the look. The files are read on a worker (Ahead) and the world made from them on the thread that steps it (MakeWhereItIsStepped, under a millisecond), for the core lets only the thread that made a world unpack its chunks. Only the host or a lone player steps it (SteppedHere, I26c), every chance site counted (D23: DiceSites 0, the dice' stream untouched). The 5e game's own weather (its rain, storms and meteor showers) never acts on the valley: its calm lasts for ever, so the cells change only by what is done to them. Past 4 m/s the wind throws embers (I36): on a counted share of ticks rising with its speed, one flies from a burning cell of the downwind front, picked by the core's counted chance, and lands further ahead the stronger the wind, lighting the grass or brush it falls on as a spot of its own. The isle reads the world's warmth (W22, D57): before each tick's plan its thin water freezes or thaws and its snow melts by the air's temperature over each chunk (CellWarmth, from Warmth.Air at Where, the isle's own place unless a test moves it, and HomeHour, which play hands in), so the valley at home never freezes and the same isle by the ice wall does. The fire knows the slope and the hour (#1621): after the plan the cells above a burning one are owed their uphill share (UphillFire, Part.Climb), and the grass is dry or lush by its place and by the isle's water at HomeHour under the fog and rain handed in (GrassWater, WeatherAgo), an awake chunk's grass made again a chunk a tick when that moves and a waking chunk's before it is switched on (GrassByHour, Part.Grass).
public sealed class ValleyChemistry
{
    public static readonly string[] RuleFiles = { "materials.json", "reactions.json", "sim.json", "elements.json", "spells.json", "groups.json" };

    public const int WakeChunks = 4, KeepChunks = 6, FireKeepsChunks = 24;

    public const uint Seed = 1;

    public const int NoWeatherOfItsOwn = int.MaxValue;

    public readonly CellWorld world;
    public readonly ValleyCells cells;
    public readonly ValleyWind wind;
    readonly ChunkPlanner planner = new ChunkPlanner();
    readonly List<(int x, int y)> near = new List<(int x, int y)>();

    public ValleyChemistry(Rules rules, ValleyCells cells, uint seed = Seed)
    {
        if (rules == null) throw new ArgumentNullException(nameof(rules));
        this.cells = cells?.Own() ?? throw new ArgumentNullException(nameof(cells));
        world = new CellWorld(rules, cells.W, cells.H, seed);
        world.MakeFrom(this.cells);
        world.SetAllActive(false);
        wind = new ValleyWind(world, Touch);
        Warmed = new CellWarmth(world, DegreesOf);
        Uphill = new UphillFire(world, this.cells);
        Hourly = new GrassByHour(world, this.cells);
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

    public sealed class Ahead
    {
        readonly Rules rules;
        readonly ValleyCells cells;

        Ahead(Rules rules, ValleyCells cells) => (this.rules, this.cells) = (rules, cells);

        public int W => cells.W;

        public int H => cells.H;

        public static Ahead Read(string rulesFolder, string isleFolder, uint seed = Seed, IMadeGround stands = null) => new Ahead(ReadRules(rulesFolder), ValleyCells.Read(isleFolder, seed, stands));

        public ValleyChemistry MakeWhereItIsStepped(uint seed = Seed) => new ValleyChemistry(rules, cells, seed);
    }

    public float CellMetres => cells.ground.cell;

    public CellWarmth Warmed { get; }

    public UphillFire Uphill { get; }

    public GrassByHour Hourly { get; }

    Vector2 where = IslandPlan.ValleyCentre;
    GrassWater water;

    public Vector2 Where
    {
        get => where;
        set
        {
            if (where != value) water = null;
            where = value;
        }
    }

    public GrassWater Water => water ??= new GrassWater(where);

    public Func<float, (float fog, float rain)> WeatherAgo { get; set; }

    public Vector2 Wind { get => wind.Toward; set => wind.Toward = value; }

    public float HomeHour { get; set; } = Warmth.HomeHour;

    public double DegreesOf(int cx, int cy)
    {
        int middle = Chunks.Size / 2;
        var at = MetresOf((cx << Chunks.Shift) + middle, (cy << Chunks.Shift) + middle) - IslandPlan.ValleyCentre + Where;
        return Warmth.Air(at, HomeHour, Warmth.Ground.Island);
    }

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
    public const string Fire = "fire", Poured = "water";

    readonly HashSet<(int cx, int cy)> touched = new HashSet<(int cx, int cy)>();

    public IReadOnlyCollection<(int cx, int cy)> Touched => touched;

    public void Looked() => touched.Clear();

    void Touch(int x, int y)
    {
        StirredAt = world.Tick;
        if (x >= 0 && y >= 0 && x < cells.W && y < cells.H) touched.Add((Chunks.ChunkOf(x), Chunks.ChunkOf(y)));
    }

    public int StirredAt { get; private set; }

    public bool Settled
    {
        get
        {
            if (Busy) return false;
            foreach (var (cx, cy) in world.ActiveChunks)
                if (!world.IsSettled(cx, cy)) return false;
            return true;
        }
    }

    public void OnlyTheGrassesHour()
    {
        Hourly.Clear();
        if (Awake == 0) return;
        Water.At(HomeHour, WeatherAgo);
        cells.HourWetness = Water.Wetness;
        Hourly.NextInTurn();
        while (Hourly.Waiting > 0) Hourly.MakeOne();
    }

    public int Light(int x, int y)
    {
        int lit = 0;
        for (int dy = -LightReach; dy <= LightReach; dy++)
            for (int dx = -LightReach; dx <= LightReach; dx++)
            {
                world.Apply(x + dx, y + dy, Fire);
                Touch(x + dx, y + dy);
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
                world.Apply(x + dx, y + dy, Poured, power);
                Touch(x + dx, y + dy);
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
        foreach (var (x, y) in burning)
        {
            world.Apply(x, y, Poured);
            Touch(x, y);
        }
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

    public enum Part { Plan, Climb, Unpack, Grass, Switch, CatchUp, Begin, Slice }

    readonly List<ChunkSwitch> switches = new List<ChunkSwitch>();
    readonly List<(int cx, int cy)> unpacks = new List<(int cx, int cy)>();
    readonly HashSet<(int cx, int cy)> unpacking = new HashSet<(int cx, int cy)>();
    int switchAt, unpackAt;
    bool planned;

    static readonly Func<bool> Once = () => true;
    static readonly Func<bool> Never = () => false;

    public bool Busy => planned || world.TickInProgress || world.CatchUpPending;

    public Part Coming => !Busy ? Part.Plan : Uphill.Climbing ? Part.Climb : unpackAt < unpacks.Count ? Part.Unpack : Hourly.Waiting > 0 ? Part.Grass : world.CatchUpPending ? Part.CatchUp : switchAt < switches.Count ? Part.Switch : world.TickInProgress ? Part.Slice : Part.Begin;

    public bool StepOne(IReadOnlyList<Vector2> players)
    {
        switch (Coming)
        {
            case Part.Plan:
                Plan(players);
                return false;
            case Part.Climb:
                Uphill.Climb();
                return false;
            case Part.Grass:
                Hourly.MakeOne();
                return false;
            case Part.Unpack:
                var (cx, cy) = unpacks[unpackAt++];
                if (world.IsPacked(cx, cy)) world.Unpack(cx, cy);
                return false;
            case Part.Switch:
                var s = switches[switchAt++];
                if (world.HasChunk(s.CX, s.CY)) world.SetActiveSome(s.CX, s.CY, s.Active, Once);
                return false;
            case Part.CatchUp:
                world.CatchUpSome(Once);
                return false;
            case Part.Begin:
                planned = false;
                return world.StepSome(Once);
            default:
                return world.StepSome(Once);
        }
    }

    public bool StepSome(IReadOnlyList<Vector2> players, Func<bool> over)
    {
        while (true)
        {
            if (StepOne(players)) return true;
            if (over()) return false;
        }
    }

    public bool Finish() => Busy && StepSome(null, Never);

    public void Step(IReadOnlyList<Vector2> players)
    {
        Finish();
        Plan(players);
        StepSome(players, Never);
    }

    void Plan(IReadOnlyList<Vector2> players)
    {
        wind.Blow();
        wind.Throw();
        Warmed.BetweenTicks();
        near.Clear();
        switches.Clear();
        unpacks.Clear();
        unpacking.Clear();
        Hourly.Clear();
        switchAt = unpackAt = 0;
        planned = true;
        if (players != null)
            foreach (var p in players) near.Add(CellOf(p));
        if (near.Count == 0)
        {
            if (Awake > 0) world.SetAllActive(false);
            Uphill.Begin();
            return;
        }
        Water.At(HomeHour, WeatherAgo);
        cells.HourWetness = Water.Wetness;
        Uphill.Begin();
        Hourly.NextInTurn();
        switches.AddRange(planner.Plan(world, near));
        foreach (var s in switches)
        {
            if (!s.Active || !world.HasChunk(s.CX, s.CY) || world.IsActive(s.CX, s.CY)) continue;
            Hourly.Waking(s.CX, s.CY);
            for (int dy = -1; dy <= 1; dy++)
                for (int dx = -1; dx <= 1; dx++)
                {
                    int cx = s.CX + dx, cy = s.CY + dy;
                    if (world.HasChunk(cx, cy) && world.IsPacked(cx, cy) && unpacking.Add((cx, cy))) unpacks.Add((cx, cy));
                }
        }
    }
}
