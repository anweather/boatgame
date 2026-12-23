// The valley isle as a chemistry world (I26a, D41), without Unity: the isle's 1728 x 1728 cells made as the core's ground by the user's ruling on each look, every chunk asleep; a player on the 135-degree landing beach wakes the chunks within the valley's reach (4 chunks, kept to 6) and no others; grass lit beside them burns and spreads the same on every run and thread, whole, a tick in slices or a part at a time (the first wake a chunk a part, a fire walked away from and back to), every chance site counted and nothing drawn from the dice in five minutes of fire; fire keeps chunks awake past the keep, at most the cap's, so a fire burns on past the players' area and, walked away from, burns on in the cap's chunks; only the host or a lone player steps it.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Threading;
using Chem;
using NUnit.Framework;
using UnityEngine;

public class ValleyChemistryTests
{
    public const int Side = 27, Chunked = Side * Side, MostWoken = (2 * ValleyChemistry.WakeChunks + 1) * (2 * ValleyChemistry.WakeChunks + 1);
    public const long MostMakeBytes = 64L << 20;
    public const double MostMakeSeconds = 5;
    public const string FireGolden = "ef29f24b";
    public static readonly (int x, int y) BroadMeadow = (474, 1258);

    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, path);
        return Path.Combine(dir.FullName, path);
    }

    static double CpuMs() => Process.GetCurrentProcess().TotalProcessorTime.TotalMilliseconds;

    static string RulesFolder() => Find("unity", "Assets", "StreamingAssets", "Chemistry");

    static string IsleFolder() => Find("unity", "Assets", "StreamingAssets", "ValleyIsle");

    static ValleyCells cells;

    static ValleyCells Cells() => cells ??= ValleyCells.Read(IsleFolder());

    static float meanHour = -1f;

    public static float MeanHour()
    {
        if (meanHour >= 0f) return meanHour;
        var water = new GrassWater(IslandPlan.ValleyCentre);
        float hour = Warmth.Coldest;
        while (water.WetnessOf(water.ClearAt(hour)) != 0) hour += 0.1f;
        return meanHour = hour;
    }

    static ValleyChemistry Make() => new ValleyChemistry(ValleyChemistry.ReadRules(RulesFolder()), Cells()) { HomeHour = MeanHour() };

    static Vector2 landing;

    static Vector2 Landing()
    {
        if (landing != default) return landing;
        landing = IslandPlan.ValleyShore(IslandPlan.MakeValley(1, Cells().ground));
        return landing;
    }

    static (int cx, int cy) ChunkOf((int x, int y) cell) => (Chunks.ChunkOf(cell.x), Chunks.ChunkOf(cell.y));

    static bool Meadow(ValleyChemistry v, int x, int y, Cell made)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++)
            {
                v.cells.Make(x + dx, y + dy, made);
                if (!ValleyCells.IsGrass(made.T)) return false;
            }
        return true;
    }

    static (int x, int y) GrassBeside(ValleyChemistry v, (int x, int y) at)
    {
        var made = new Cell();
        for (int r = 1; r < 40; r++)
            for (int dy = -r; dy <= r; dy++)
                for (int dx = -r; dx <= r; dx++)
                {
                    if (Math.Max(Math.Abs(dx), Math.Abs(dy)) != r) continue;
                    if (Meadow(v, at.x + dx, at.y + dy, made)) return (at.x + dx, at.y + dy);
                }
        Assert.Fail("no meadow within 60 m of the landing");
        return at;
    }

    static int Burning(ValleyChemistry v, (int x, int y) lit, int reach)
    {
        int n = 0;
        for (int y = Math.Max(0, lit.y - reach); y <= Math.Min(v.cells.H - 1, lit.y + reach); y++)
            for (int x = Math.Max(0, lit.x - reach); x <= Math.Min(v.cells.W - 1, lit.x + reach); x++)
                if (v.world.At(x, y).Fire > 0) n++;
        return n;
    }

    static int Caught(ValleyChemistry v, (int x, int y) lit, int reach)
    {
        var made = new Cell();
        int n = 0;
        for (int y = lit.y - reach; y <= lit.y + reach; y++)
            for (int x = lit.x - reach; x <= lit.x + reach; x++)
            {
                if (x < 0 || y < 0 || x >= v.cells.W || y >= v.cells.H) continue;
                var c = v.world.At(x, y);
                v.cells.Make(x, y, made);
                if (c.Fire > 0 || c.T != made.T) n++;
            }
        return n;
    }

    static void Light(ValleyChemistry v, (int x, int y) at)
    {
        for (int dy = -1; dy <= 1; dy++)
            for (int dx = -1; dx <= 1; dx++) v.world.Apply(at.x + dx, at.y + dy, "fire");
    }

    static ValleyChemistry Lit(out (int x, int y) fire)
    {
        var v = Make();
        var at = new[] { Landing() };
        v.Step(at);
        fire = GrassBeside(v, v.CellOf(Landing()));
        Light(v, fire);
        return v;
    }

    public static readonly Vector2 LightWind = new Vector2(3f, -2f);

    static ValleyChemistry Blown(ValleyChemistry v)
    {
        v.Wind = LightWind;
        return v;
    }

    static ValleyChemistry Run(ValleyChemistry v, IReadOnlyList<Vector2> players, int ticks)
    {
        for (int t = 0; t < ticks; t++) v.Step(players);
        return v;
    }

    [Test, Category("Smoke")]
    public void EachLookIsTheGroundTheUserRuled()
    {
        var want = new Dictionary<MadeLook, (string t, bool water)>
        {
            [MadeLook.Low] = ("grass", false),
            [MadeLook.Mid] = ("grass", false),
            [MadeLook.Field] = ("grass", false),
            [MadeLook.High] = ("brush", false),
            [MadeLook.Beach] = ("sand", false),
            [MadeLook.Cliff] = ("stone", false),
            [MadeLook.Road] = ("dirt", false),
            [MadeLook.Lake] = ("pit", true),
            [MadeLook.River] = ("river", true),
            [MadeLook.Sea] = ("pit", true),
        };
        var rules = ValleyChemistry.ReadRules(RulesFolder());
        foreach (MadeLook look in Enum.GetValues(typeof(MadeLook)))
        {
            var g = ValleyCells.Of(look);
            Assert.That(g.terrain, Is.EqualTo(want[look].t), look.ToString());
            Assert.That(g.water > 0, Is.EqualTo(want[look].water), look.ToString());
            Assert.That(rules.Terrain.ContainsKey(g.terrain), look + ": " + g.terrain + " is a kind of the game's rules");
        }
        var made = new Cell();
        var ground = Cells().ground;
        for (int y = 0; y < ground.h; y += 37)
            for (int x = 0; x < ground.w; x += 41)
            {
                Cells().Make(x, y, made);
                var look = ground.LookOf(x, y);
                if (want[look].t == ValleyCells.Grass) Assert.That(made.T, Is.EqualTo(Cells().GrassAt(look, x, y)), $"cell {x},{y}: the grass of its place");
                else Assert.That(made.T, Is.EqualTo(want[look].t), $"cell {x},{y}");
            }
    }

    [Test, Category("Smoke")]
    public void TheValleysReachIsTwiceTheCoresFireKeepsTheCapsChunksNoWeatherAndSimJsonUnchanged()
    {
        var rules = ValleyChemistry.ReadRules(RulesFolder());
        var plain = Rules.FromJson(ValleyChemistry.RuleFiles.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(RulesFolder(), f))));
        Assert.That(rules.Sim.Streaming.Reach, Is.EqualTo(4));
        Assert.That(rules.Sim.Streaming.Keep, Is.EqualTo(6));
        Assert.That(rules.Sim.Streaming.Reach, Is.EqualTo(2 * plain.Sim.Streaming.Reach), "twice the core's reach");
        Assert.That(rules.Sim.Streaming.Keep, Is.EqualTo(2 * plain.Sim.Streaming.Keep), "twice the core's keep");
        Assert.That(rules.Sim.Streaming.LingerChunks, Is.EqualTo(ValleyChemistry.FireKeepsChunks), "fire keeps at most the cap's chunks past the keep");
        Assert.That(rules.Sim.Streaming.LingerTicks, Is.EqualTo(plain.Sim.Streaming.LingerTicks), "each for sim.json's linger");
        Assert.That(rules.Sim.Streaming.CatchUpTicks, Is.EqualTo(plain.Sim.Streaming.CatchUpTicks), "sim.json's catch-up");
        Assert.That(rules.Sim.Streaming.PacksPerTick, Is.EqualTo(plain.Sim.Streaming.PacksPerTick), "sim.json's packing");
        Assert.That(rules.Sim.Weather.CalmPeriods, Is.EqualTo(int.MaxValue), "the 5e game's weather never acts on the valley");
        Assert.That(plain.Sim.Weather.CalmPeriods, Is.EqualTo(2), "sim.json's own calm unchanged");
        Assert.That(Cells().Version, Is.EqualTo("valley-isle:" + ValleyCells.InputsOf(File.ReadAllText(Path.Combine(IsleFolder(), IsleFileGround.HeaderName))) + ":grass-" + ValleyChemistry.Seed));
    }

    [Test]
    public void TheWorldIsMadeAsleepInItsChunks()
    {
        GC.Collect();
        GC.WaitForPendingFinalizers();
        long before = GC.GetTotalMemory(true);
        double began = CpuMs();
        var fresh = ValleyCells.Read(IsleFolder());
        double read = (CpuMs() - began) / 1000;
        var v = new ValleyChemistry(ValleyChemistry.ReadRules(RulesFolder()), fresh);
        double made = (CpuMs() - began) / 1000;
        long bytes = GC.GetTotalMemory(true) - before;
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY made: {v.world.ChunkCoords.Count} chunks of {Chunks.Size} x {Chunks.Size} cells, {v.Awake} awake; {bytes / 1048576.0:0.0} MB held with its isle's file (bound {MostMakeBytes >> 20} MB); read {read:0.00} s, made {made:0.00} s of CPU (bound {MostMakeSeconds:0} s)");
        Assert.That(v.world.W, Is.EqualTo(1728));
        Assert.That(v.world.H, Is.EqualTo(1728));
        Assert.That(v.world.ChunkCoords.Count, Is.EqualTo(Chunked));
        Assert.That(v.Awake, Is.Zero, "every chunk asleep as it is made");
        Assert.That(bytes, Is.LessThan(MostMakeBytes));
        Assert.That(made, Is.LessThan(MostMakeSeconds));
        GC.KeepAlive(v);
    }

    [Test]
    public void APlayerOnTheLandingWakesOnlyTheChunksNearThem()
    {
        var v = Make();
        var player = v.CellOf(Landing());
        var home = ChunkOf(player);
        var far = (cx: home.cx >= Side / 2 ? home.cx - 10 : home.cx + 10, cy: home.cy);
        string farBefore = v.world.ChunkHash(far.cx, far.cy);
        long before = GC.GetTotalMemory(true);
        double began = CpuMs();
        v.Step(new[] { Landing() });
        double wake = (CpuMs() - began);
        long woken = GC.GetTotalMemory(true) - before;
        int awake = v.Awake;
        var players = new[] { Landing() };
        Run(v, players, 30);
        began = CpuMs();
        Run(v, players, 120);
        double tick = (CpuMs() - began) / 120;
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a player on the landing at ({Landing().x:0}, {Landing().y:0}), cell {player}, chunk {home}: {awake} chunks woken (at most {MostWoken}) in {wake:0} ms of CPU, {woken / 1048576.0:0.0} MB more held; a tick {tick:0.00} ms of CPU with {v.Awake} awake; the chunk {far} 10 away asleep, its hash {farBefore} then {v.world.ChunkHash(far.cx, far.cy)}");
        Assert.That(Cells().ground.LookOf(player.x, player.y), Is.EqualTo(MadeLook.Beach).Or.EqualTo(MadeLook.Sea), "the landing is the beach");
        Assert.That(awake, Is.GreaterThan(0));
        Assert.That(awake, Is.LessThanOrEqualTo(MostWoken));
        Assert.That(v.world.ActiveChunks.All(c => Math.Max(Math.Abs(c.cx - home.cx), Math.Abs(c.cy - home.cy)) <= ValleyChemistry.WakeChunks), "only chunks within the valley's reach");
        Assert.That(v.world.IsActive(far.cx, far.cy), Is.False);
        Assert.That(v.world.ChunkHash(far.cx, far.cy), Is.EqualTo(farBefore));
    }

    static ValleyChemistry Sliced(ValleyChemistry v, IReadOnlyList<Vector2> players, int ticks)
    {
        for (int t = 0; t < ticks;)
            if (v.StepOne(players)) t++;
        return v;
    }

    [Test, Category("Long")]
    public void GrassLitBesideAPlayerBurnsTheSameEverywhere()
    {
        var players = new[] { Landing() };
        double began = CpuMs();
        var once = Run(Blown(Lit(out var fire)), players, 599);
        double tick = (CpuMs() - began) / 600;
        string first = once.world.CellHash();
        int caught = Caught(once, fire, 200);
        string sliced = Sliced(Blown(Lit(out _)), players, 599).world.CellHash();
        Assert.That(sliced, Is.EqualTo(first), "a part at a time, the same");
        string second = Run(Blown(Lit(out _)), players, 599).world.CellHash();
        string other = null;
        var thread = new Thread(() => other = Run(Blown(Lit(out _)), players, 599).world.CellHash());
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY grass lit at cell {fire} beside the landing, tick {once.world.Tick}: {caught} cells caught, {Burning(once, fire, 200)} burning, {once.Awake} chunks awake, a tick {tick:0.00} ms of CPU; hash {first}, again {second}, on another thread {other}; rng {once.world.RngState}");
        Assert.That(once.world.Tick, Is.EqualTo(600));
        Assert.That(caught, Is.GreaterThan(9), "it spreads");
        Assert.That(second, Is.EqualTo(first));
        Assert.That(other, Is.EqualTo(first));
        Assert.That(once.world.RngState, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        Assert.That(first, Is.EqualTo(FireGolden));
    }

    [Test, Category("Smoke")]
    public void EveryChanceSiteInThePlayRulesIsCounted()
    {
        var plain = Rules.FromJson(ValleyChemistry.RuleFiles.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(RulesFolder(), f))));
        var valley = ValleyChemistry.ReadRules(RulesFolder());
        foreach (var rules in new[] { plain, valley })
        {
            for (int i = 0; i < ChanceSites.Count; i++)
                Assert.That(rules.Sim.Chance.AdapterOf((ChanceSite)i), Is.EqualTo(ChanceParams.Counted), ChanceSites.NameOf((ChanceSite)i) + " is counted (D23)");
            Assert.That(ValleyChemistry.DiceSites(rules), Is.Zero);
        }
    }

    [Test, Category("Smoke")]
    public void OnlyTheHostOrALonePlayerStepsIt()
    {
        Assert.That(ValleyChemistry.SteppedHere(together: false, hosting: false), Is.True, "alone");
        Assert.That(ValleyChemistry.SteppedHere(together: true, hosting: true), Is.True, "the host");
        Assert.That(ValleyChemistry.SteppedHere(together: true, hosting: false), Is.False, "a joiner");
    }

    [Test]
    public void ATickInSlicesIsTheTickWhole()
    {
        var players = new[] { Landing() };
        var whole = Run(Lit(out _), players, 90);
        var sliced = Lit(out _);
        int ticks = 0, slices = 0;
        while (ticks < 90)
        {
            slices++;
            if (sliced.StepSome(players, () => true)) ticks++;
        }
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY 90 ticks of fire whole, hash {whole.world.CellHash()}; in {slices} slices, hash {sliced.world.CellHash()}");
        Assert.That(slices, Is.GreaterThan(ticks), "a tick is cut");
        Assert.That(sliced.world.Tick, Is.EqualTo(whole.world.Tick));
        Assert.That(sliced.world.CellHash(), Is.EqualTo(whole.world.CellHash()));
    }

    [Test]
    public void TheFirstWakeIsCutAChunkAPartAndIsTheWakeWhole()
    {
        var players = new[] { Landing() };
        var whole = Make();
        whole.Step(players);
        var cut = Make();
        var parts = new Dictionary<ValleyChemistry.Part, int>();
        int mostWokenAtOnce = 0, mostUnpackedAtOnce = 0;
        bool ticked = false;
        while (!ticked)
        {
            var part = cut.Coming;
            parts[part] = parts.TryGetValue(part, out int n) ? n + 1 : 1;
            int awake = cut.Awake, unpacked = cut.world.UnpackedCount;
            ticked = cut.StepOne(players);
            if (part == ValleyChemistry.Part.Switch) mostWokenAtOnce = Math.Max(mostWokenAtOnce, cut.Awake - awake);
            if (part == ValleyChemistry.Part.Unpack) mostUnpackedAtOnce = Math.Max(mostUnpackedAtOnce, cut.world.UnpackedCount - unpacked);
        }
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY the first wake in parts: {string.Join(", ", parts.Select(p => p.Key + " " + p.Value))}; at most {mostWokenAtOnce} chunk woken and {mostUnpackedAtOnce} unpacked a part; {cut.Awake} awake, hash {cut.world.CellHash()}, whole {whole.world.CellHash()}");
        Assert.That(parts[ValleyChemistry.Part.Plan], Is.EqualTo(1));
        Assert.That(parts[ValleyChemistry.Part.Switch], Is.EqualTo(MostWoken), "each chunk woken in a part of its own");
        Assert.That(parts[ValleyChemistry.Part.Unpack], Is.EqualTo(cut.world.UnpackedCount), "each chunk unpacked in a part of its own");
        Assert.That(mostWokenAtOnce, Is.EqualTo(1));
        Assert.That(mostUnpackedAtOnce, Is.EqualTo(1));
        Assert.That(cut.Awake, Is.EqualTo(whole.Awake));
        Assert.That(cut.world.Tick, Is.EqualTo(whole.world.Tick));
        Assert.That(cut.world.CellHash(), Is.EqualTo(whole.world.CellHash()));
        Assert.That(cut.Busy, Is.False);
    }

    [Test]
    public void ADeedMidWakeFinishesTheTickFirst()
    {
        var players = new[] { Landing() };
        var whole = Make();
        whole.Step(players);
        var cut = Make();
        for (int i = 0; i < 40; i++) cut.StepOne(players);
        Assert.That(cut.Busy, "mid wake");
        Assert.That(cut.Finish(), Is.True, "the tick finished");
        Assert.That(cut.Busy, Is.False);
        Assert.That(cut.world.Tick, Is.EqualTo(whole.world.Tick));
        Assert.That(cut.world.CellHash(), Is.EqualTo(whole.world.CellHash()));
        Assert.That(cut.Finish(), Is.False, "nothing left to finish");
    }

    [Test, Category("Smoke")]
    public void TheGrassIsDryOrLushByPlaceFixedByTheSeed()
    {
        var ground = Cells().ground;
        var again = ValleyCells.Read(IsleFolder());
        var other = new ValleyCells(ground, ValleyCells.InputsOf(File.ReadAllText(Path.Combine(IsleFolder(), IsleFileGround.HeaderName))), ValleyChemistry.Seed + 1);
        var kinds = new Dictionary<string, int> { [ValleyCells.DryGrass] = 0, [ValleyCells.Grass] = 0, [ValleyCells.LushGrass] = 0 };
        var lushBy = new Dictionary<MadeLook, (int lush, int all)>();
        int grass = 0, differ = 0;
        for (int y = 0; y < ground.h; y += 7)
            for (int x = 0; x < ground.w; x += 5)
            {
                var look = ground.LookOf(x, y);
                if (ValleyCells.Of(look).terrain != ValleyCells.Grass) continue;
                string kind = Cells().At(x, y).terrain;
                Assert.That(again.At(x, y).terrain, Is.EqualTo(kind), "the same seed, the same grass");
                if (other.At(x, y).terrain != kind) differ++;
                kinds[kind]++;
                grass++;
                lushBy.TryGetValue(look, out var n);
                lushBy[look] = (n.lush + (kind == ValleyCells.LushGrass ? 1 : 0), n.all + 1);
            }
        string shares = string.Join(", ", kinds.Select(k => $"{k.Key} {100.0 * k.Value / grass:0}%"));
        string byLook = string.Join(", ", lushBy.Select(k => $"{k.Key} {100.0 * k.Value.lush / k.Value.all:0}% lush"));
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY the grass: {grass} cells sampled: {shares}; {byLook}; {100.0 * differ / grass:0}% another kind under seed {ValleyChemistry.Seed + 1}; made {other.Version}");
        foreach (var k in kinds) Assert.That((double)k.Value / grass, Is.InRange(0.1, 0.75), k.Key + "'s share");
        Assert.That((double)differ / grass, Is.GreaterThan(0.2), "another seed, other grass");
        double Lush(MadeLook look) => (double)lushBy[look].lush / lushBy[look].all;
        Assert.That(Lush(MadeLook.Low), Is.GreaterThan(Lush(MadeLook.Mid)), "the low grass is wetter");
        if (lushBy.ContainsKey(MadeLook.Field)) Assert.That(Lush(MadeLook.Mid), Is.GreaterThan(Lush(MadeLook.Field)), "the fields' grass drier");
    }

    [Test, Category("Smoke")]
    public void TheWindBlowsOnItsShareOfTicksTowardItsTwoWays()
    {
        Assert.That(ValleyChemistry.WindShares(Vector2.zero), Is.EqualTo((0, 0, -1, -1)), "still");
        Assert.That(ValleyChemistry.WindShares(new Vector2(4f, 0f)), Is.EqualTo((500, 0, ValleyChemistry.East, ValleyChemistry.North)), "a light wind east, half the ticks");
        Assert.That(ValleyChemistry.WindShares(new Vector2(0f, -16f)), Is.EqualTo((0, 650, ValleyChemistry.East, ValleyChemistry.South)), "a strong wind south, most ticks");
        Assert.That(ValleyChemistry.WindShares(new Vector2(-3f, 3f)), Is.EqualTo((256, 255, ValleyChemistry.West, ValleyChemistry.North)), "north-west, shared");
        Assert.That(ValleyChemistry.WindShares(new Vector2(3f, -2f)).across + ValleyChemistry.WindShares(new Vector2(3f, -2f)).along, Is.EqualTo(451), "a light wind as I33 blew it");
        int last = 0;
        for (float speed = 0.5f; speed <= 40f; speed += 0.5f)
        {
            int share = ValleyChemistry.WindyShare(speed);
            Assert.That(share, Is.GreaterThanOrEqualTo(last), $"rising at {speed} m/s");
            Assert.That(share, Is.LessThan(ValleyChemistry.Thousand), $"never every tick, at {speed} m/s");
            last = share;
        }
        Assert.That(new[] { 4f, 8f, 12f, 16f }.Select(ValleyChemistry.WindyShare), Is.EqualTo(new[] { 500, 600, 633, 650 }), "half the ticks in a light wind, rising to 70% in a gale");
    }

    public const int FireMinute = 360, FireSeen = 200;

    static string embers = "";

    static bool[,] BurntInAMinute(Vector2 wind, out string hash)
    {
        var v = Make();
        var here = new[] { v.MetresOf(BroadMeadow.x, BroadMeadow.y) };
        v.Wind = wind;
        v.Step(here);
        Light(v, BroadMeadow);
        Run(v, here, FireMinute - 1);
        hash = v.world.CellHash();
        embers = v.EmbersLit == 0 ? $"embers {v.EmbersThrown} thrown, none lit" : $"embers {v.EmbersThrown} thrown, {v.EmbersLit} lit, {(double)v.EmbersAheadSum / v.EmbersLit:0.0} cells ahead of their front on average, {v.EmbersPastTheHead} past the head";
        Assert.That(v.world.RngState, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        var made = new Cell();
        var burnt = new bool[2 * FireSeen + 1, 2 * FireSeen + 1];
        for (int dy = -FireSeen; dy <= FireSeen; dy++)
            for (int dx = -FireSeen; dx <= FireSeen; dx++)
            {
                int x = BroadMeadow.x + dx, y = BroadMeadow.y + dy;
                var c = v.world.At(x, y);
                v.cells.Make(x, y, made);
                burnt[dx + FireSeen, dy + FireSeen] = c.Fire > 0 || c.T != made.T;
            }
        return burnt;
    }

    static (int north, int east, int south, int west) Reaches(bool[,] burnt)
    {
        int n = 0, e = 0, s = 0, w = 0;
        for (int dy = -FireSeen; dy <= FireSeen; dy++)
            for (int dx = -FireSeen; dx <= FireSeen; dx++)
            {
                if (!burnt[dx + FireSeen, dy + FireSeen]) continue;
                n = Math.Max(n, -dy);
                s = Math.Max(s, dy);
                e = Math.Max(e, dx);
                w = Math.Max(w, -dx);
            }
        return (n, e, s, w);
    }

    static double Ragged(bool[,] burnt, int side)
    {
        var (n, e, s, w) = Reaches(burnt);
        int from = side % 2 == 0 ? -w : -n, to = side % 2 == 0 ? e : s;
        int quarter = (to - from) / 4;
        var edge = new List<int>();
        for (int a = from + quarter; a <= to - quarter; a++)
        {
            int far = -1;
            for (int d = 0; d <= FireSeen; d++)
            {
                int dx = side switch { 0 => a, 1 => d, 2 => a, _ => -d }, dy = side switch { 0 => -d, 1 => a, 2 => d, _ => a };
                if (burnt[dx + FireSeen, dy + FireSeen]) far = d;
            }
            if (far >= 0) edge.Add(far);
        }
        double mean = edge.Average();
        return Math.Sqrt(edge.Sum(d => (d - mean) * (d - mean)) / edge.Count);
    }

    [Test]
    public void AMeadowFireBurnsARaggedFrontLongerDownwind()
    {
        var still = BurntInAMinute(Vector2.zero, out string stillHash);
        var blown = BurntInAMinute(new Vector2(4f, 0f), out string blownHash);
        var s = Reaches(still);
        var b = Reaches(blown);
        var ragged = Enumerable.Range(0, 4).Select(side => Ragged(still, side)).ToArray();
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a minute of fire on the broad meadow, still: reaches north {s.north}, east {s.east}, south {s.south}, west {s.west} cells, each side's front out of line by {string.Join(", ", ragged.Select(r => r.ToString("0.0")))} cells (north, east, south, west), hash {stillHash}; a light wind east (4 m/s): north {b.north}, east {b.east}, south {b.south}, west {b.west}, hash {blownHash}");
        foreach (double r in ragged) Assert.That(r, Is.GreaterThan(RaggedCells), "a ragged front, not a square's straight side");
        Assert.That(Math.Max(s.east, s.west), Is.LessThan(1.4 * Math.Min(s.east, s.west)), "still, as far east as west");
        Assert.That(b.east, Is.GreaterThan(1.3 * b.west), "longer downwind");
        Assert.That(b.east, Is.GreaterThan(1.2 * s.east), "the wind drives it on");
    }

    public const double RaggedCells = 2;

    public const double RaggedInEveryWind = 3;

    public static readonly Vector2[] EveryWind = { new Vector2(4f, 0f), new Vector2(8f, 0f), new Vector2(12f, 0f), new Vector2(16f, 0f), new Vector2(8.485f, 8.485f) };

    [Test]
    public void AMeadowFireStaysRaggedInEveryWind()
    {
        int lightEast = 0;
        foreach (var wind in EveryWind)
        {
            var burnt = BurntInAMinute(wind, out string hash);
            var r = Reaches(burnt);
            var ragged = Enumerable.Range(0, 4).Select(side => Ragged(burnt, side)).ToArray();
            TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a minute of fire on the broad meadow, wind {wind.x:0.0},{wind.y:0.0} ({wind.magnitude:0.0} m/s), shares {ValleyChemistry.WindShares(wind)}: reaches north {r.north}, east {r.east}, south {r.south}, west {r.west}; out of line {string.Join(", ", ragged.Select(x => x.ToString("0.0")))} (north, east, south, west); {embers}; hash {hash}");
            Assert.That(r.east, Is.GreaterThan(r.west), "longer downwind");
            if (wind.y > 0)
            {
                Assert.That(Math.Min(ragged[0], ragged[1]), Is.GreaterThan(RaggedCells), "a diagonal wind's two downwind sides ragged");
                Assert.That(r.north, Is.GreaterThan(r.south), "longer downwind, north too");
            }
            else
            {
                Assert.That(ragged[1], Is.GreaterThanOrEqualTo(RaggedInEveryWind), $"the downwind front ragged at {wind.magnitude:0} m/s");
                if (lightEast == 0) lightEast = r.east;
                Assert.That(r.east, Is.GreaterThanOrEqualTo(lightEast), "a stronger wind drives it as far as a light one at least");
            }
        }
    }

    public static readonly Vector2[] StraightWinds = { new Vector2(4f, 0f), new Vector2(8f, 0f), new Vector2(12f, 0f), new Vector2(16f, 0f) };

    [Test, Category("Smoke")]
    public void EmbersFlyOnlyInAStrongWindMoreAndFurtherAsItRises()
    {
        Assert.That(ValleyChemistry.EmberShare(LightWind.magnitude), Is.Zero, "none in the golden's light wind");
        Assert.That(ValleyChemistry.EmberShare(ValleyChemistry.HalfWind), Is.Zero, "none at 4 m/s");
        int lastShare = 0, lastCells = 0;
        for (float speed = 4.5f; speed <= 40f; speed += 0.5f)
        {
            int share = ValleyChemistry.EmberShare(speed), cells = ValleyChemistry.EmberCells(speed);
            Assert.That(share, Is.GreaterThanOrEqualTo(lastShare), $"more at {speed} m/s");
            Assert.That(share, Is.LessThan(ValleyChemistry.Thousand), $"never every tick, at {speed} m/s");
            Assert.That(cells, Is.GreaterThanOrEqualTo(lastCells), $"further at {speed} m/s");
            lastShare = share;
            lastCells = cells;
        }
        Assert.That(StraightWinds.Select(w => ValleyChemistry.EmberShare(w.magnitude)), Is.EqualTo(new[] { 0, 56, 111, 167 }), "an ember every 18, 9 and 6 ticks at 8, 12 and 16 m/s");
        Assert.That(StraightWinds.Select(w => ValleyChemistry.EmberCells(w.magnitude)), Is.EqualTo(new[] { 2, 4, 6, 8 }), "the nearest an ember lands ahead");
    }

    [Test]
    public void AStrongerWindDrivesTheFireFurtherDownwind()
    {
        int last = 0, light = 0;
        foreach (var wind in StraightWinds)
        {
            var r = Reaches(BurntInAMinute(wind, out string hash));
            if (light == 0) light = r.east;
            TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a minute of fire on the broad meadow, wind {wind.magnitude:0} m/s east: reaches east {r.east}, west {r.west}; {embers}; hash {hash}");
            Assert.That(r.east, Is.GreaterThan(last), $"further downwind at {wind.magnitude:0} m/s than in a lighter wind");
            last = r.east;
        }
        Assert.That(last, Is.GreaterThan(1.5 * light), "a gale drives it half as far again as a light wind");
    }

    static ValleyChemistry Gale(bool sliced)
    {
        var v = Make();
        var here = new[] { v.MetresOf(BroadMeadow.x, BroadMeadow.y) };
        v.Wind = StraightWinds[^1];
        v.Step(here);
        Light(v, BroadMeadow);
        return sliced ? Sliced(v, here, FireMinute - 1) : Run(v, here, FireMinute - 1);
    }

    [Test, Category("Long")]
    public void AGalesEmbersLandTheSameEverywhere()
    {
        var once = Gale(false);
        string first = once.world.CellHash(), sliced = Gale(true).world.CellHash(), other = null;
        var thread = new Thread(() => other = Gale(false).world.CellHash());
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a minute of fire in a gale: {once.EmbersLit} of {once.EmbersThrown} embers lit; hash {first}, a part at a time {sliced}, on another thread {other}; rng {once.world.RngState}");
        Assert.That(once.EmbersLit, Is.GreaterThan(0), "embers flew and lit");
        Assert.That(sliced, Is.EqualTo(first), "a part at a time, the same");
        Assert.That(other, Is.EqualTo(first), "on another thread, the same");
        Assert.That(once.world.RngState, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
    }

    public static readonly Vector2 EdgeEye = new Vector2(-254f, -592f), EdgeFire = new Vector2(-640f, -592f);
    public const int PastTheEdgeTicks = 2880, KeepEdgeCell = 256;

    [Test, Category("Long")]
    public void AFireBurnsOnPastTheKeepInAtMostTheCapsChunksAndDrawsNoDice()
    {
        var v = Make();
        var eye = new[] { IslandPlan.ValleyCentre + EdgeEye };
        v.Step(eye);
        var (x, y) = v.CellOf(IslandPlan.ValleyCentre + EdgeFire);
        Assert.That(v.MeadowNear(x, y, out var fire), "a meadow by I26b's fire above the edge");
        v.Light(fire.x, fire.y);
        var home = ChunkOf(v.CellOf(eye[0]));
        Assert.That(home.cx - ValleyChemistry.KeepChunks, Is.EqualTo(KeepEdgeCell / Chunks.Size), "the keep's west edge");
        int mostBeyond = 0, mostKept = 0, mostAwake = 0;
        double began = CpuMs();
        for (int t = 0; t < PastTheEdgeTicks; t++)
        {
            v.Step(eye);
            int beyond = v.world.ActiveChunks.Count(c => Math.Max(Math.Abs(c.cx - home.cx), Math.Abs(c.cy - home.cy)) > ValleyChemistry.KeepChunks);
            mostBeyond = Math.Max(mostBeyond, beyond);
            mostKept = Math.Max(mostKept, v.KeptByFire);
            mostAwake = Math.Max(mostAwake, v.Awake);
        }
        double tick = (CpuMs() - began) / PastTheEdgeTicks;
        var made = new Cell();
        int west = int.MaxValue, past = 0;
        for (int cy = 0; cy < v.cells.H; cy++)
            for (int cx = 0; cx < v.cells.W; cx++)
            {
                var c = v.world.At(cx, cy);
                v.cells.Make(cx, cy, made);
                if (c.Fire == 0 && c.T == made.T) continue;
                west = Math.Min(west, cx);
                if (cx < KeepEdgeCell) past++;
            }
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY I26b's fire above the edge (cell {fire}, the eye's chunk {home}, the keep's west edge cell {KeepEdgeCell}) run {PastTheEdgeTicks} ticks: caught west to cell {west}, {past} cells past the keep's edge; at most {mostBeyond} chunks awake past the keep, {mostKept} kept by fire (cap {ValleyChemistry.FireKeepsChunks}), {mostAwake} awake in all; a tick {tick:0.00} ms of CPU; rng {v.world.RngState}, dice sites {v.DiceSites()}, hash {v.world.CellHash()}");
        Assert.That(past, Is.GreaterThan(0), "the fire burns on past the keep's edge");
        Assert.That(west, Is.LessThan(KeepEdgeCell - Chunks.Size / 2), "well past it, not stopped at the edge");
        Assert.That(mostBeyond, Is.LessThanOrEqualTo(ValleyChemistry.FireKeepsChunks));
        Assert.That(mostKept, Is.LessThanOrEqualTo(ValleyChemistry.FireKeepsChunks));
        Assert.That(v.world.Tick, Is.GreaterThanOrEqualTo(5 * 60 * 6), "five minutes of fire");
        Assert.That(v.world.RngState, Is.EqualTo(ValleyChemistry.Seed), "the dice' stream untouched");
        Assert.That(v.DiceSites(), Is.Zero);
    }

    public const int AwayPastTheLinger = 1900;

    [Test, Category("Long")]
    public void WalkedAwayAndBackAPartAtATimeIsTheSameAsWhole()
    {
        var hashes = new List<string>();
        foreach (bool cut in new[] { false, true })
        {
            var v = Make();
            var here = new[] { v.MetresOf(BroadMeadow.x, BroadMeadow.y) };
            var away = new[] { here[0] + new Vector2(3000f, 3000f) };
            Func<ValleyChemistry, Vector2[], int, ValleyChemistry> run = cut ? Sliced : Run;
            run(v, here, 1);
            Light(v, BroadMeadow);
            run(v, here, 299);
            run(v, away, AwayPastTheLinger);
            int catchUpParts = 0;
            if (cut)
                for (int t = 0; t < 120;)
                {
                    if (v.Coming == ValleyChemistry.Part.CatchUp) catchUpParts++;
                    if (v.StepOne(here)) t++;
                }
            else run(v, here, 120);
            var caught = v.world.ActiveChunks.Where(c => v.world.CaughtUp(c.cx, c.cy) > 0).ToList();
            int caughtUp = caught.Count, caughtTicks = caught.Sum(c => v.world.CaughtUp(c.cx, c.cy));
            hashes.Add(v.world.CellHash());
            TestContext.Out?.WriteLine($"VALLEY CHEMISTRY walked away {AwayPastTheLinger} ticks and back {(cut ? "a part at a time" : "whole")}: {v.Awake} awake, {caughtUp} caught up on waking ({caughtTicks} ticks, {catchUpParts} catch-up parts), rng {v.Rng}, hash {hashes[^1]}");
            Assert.That(caughtUp, Is.GreaterThan(0), "chunks left burning past their linger caught up when woken");
            if (cut) Assert.That(catchUpParts, Is.EqualTo(caughtTicks - caughtUp), "a woken chunk's catch-up a tick a part, its first in its switch");
            Assert.That(v.Rng, Is.EqualTo(ValleyChemistry.Seed));
        }
        Assert.That(hashes[1], Is.EqualTo(hashes[0]), "the fire left, caught up and woken again a part at a time burns as whole");
    }

    [Test]
    public void WalkedAwayFromAFireItBurnsOnInTheCapsChunksAndGoesOnOnReturn()
    {
        var made = new Cell();
        Assert.That(Meadow(Make(), BroadMeadow.x, BroadMeadow.y, made), "the valley's broad meadow is grass");
        var v = Make();
        var here = new[] { v.MetresOf(BroadMeadow.x, BroadMeadow.y) };
        var away = new[] { here[0] + new Vector2(3000f, 3000f) };
        v.Step(here);
        var fire = BroadMeadow;
        Light(v, fire);
        Run(v, here, 299);
        int left = Caught(v, fire, 300);
        Run(v, away, 120);
        int awakeAway = v.Awake, keptAway = v.KeptByFire;
        string gone = v.world.CellHash();
        int caughtAway = Caught(v, fire, 300);
        Run(v, away, 600);
        string later = v.world.CellHash();
        int caughtLater = Caught(v, fire, 300), awakeLater = v.Awake;
        double worst = 0;
        double began = CpuMs();
        for (int t = 0; t < 300; t++)
        {
            double one = CpuMs();
            v.Step(here);
            worst = Math.Max(worst, CpuMs() - one);
        }
        double tick = (CpuMs() - began) / 300;
        int caughtBack = Caught(v, fire, 300);
        TestContext.Out?.WriteLine($"VALLEY CHEMISTRY a meadow lit at cell {fire} beside a player, walked away at tick 300 with {left} cells caught; 120 ticks after, {caughtAway} caught, {awakeAway} chunks awake ({keptAway} kept by fire, cap {ValleyChemistry.FireKeepsChunks}); 600 ticks on {caughtLater} caught, {awakeLater} awake, the hash {gone} then {later}; back 300 ticks: {caughtBack} caught, {v.Awake} awake, a tick {tick:0.00} ms of CPU, the dearest {worst:0} ms (the woken chunks' catch-up)");
        Assert.That(awakeAway, Is.InRange(1, ValleyChemistry.FireKeepsChunks), "the burning chunks kept awake, at most the cap's");
        Assert.That(later, Is.Not.EqualTo(gone), "it burns on with nobody near");
        Assert.That(caughtLater, Is.GreaterThan(caughtAway));
        Assert.That(caughtBack, Is.GreaterThan(caughtLater), "and goes on when they come back");
    }
}
