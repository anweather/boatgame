// The valley isle as a chemistry world (I26a, D41), without Unity: the isle's 1728 x 1728 cells made as the core's ground by the user's ruling on each look, every chunk asleep; a player on the 135-degree landing beach wakes the chunks within the valley's reach (4 chunks, kept to 6) and no others; grass lit beside them burns and spreads the same on every run and thread, whole or a tick in slices, every chance site counted and nothing drawn from the dice in five minutes of fire; fire keeps chunks awake past the keep, at most the cap's, so a fire burns on past the players' area and, walked away from, burns on in the cap's chunks; only the host or a lone player steps it.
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
    public const string FireGolden = "e7865650";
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

    static ValleyChemistry Make() => new ValleyChemistry(ValleyChemistry.ReadRules(RulesFolder()), Cells());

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
                if (made.T != "grass") return false;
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
            [MadeLook.Low] = ("grass", false), [MadeLook.Mid] = ("grass", false), [MadeLook.Field] = ("grass", false),
            [MadeLook.High] = ("brush", false), [MadeLook.Beach] = ("sand", false), [MadeLook.Cliff] = ("stone", false),
            [MadeLook.Road] = ("dirt", false), [MadeLook.Lake] = ("pit", true), [MadeLook.River] = ("river", true), [MadeLook.Sea] = ("pit", true),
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
                Assert.That(made.T, Is.EqualTo(want[ground.LookOf(x, y)].t), $"cell {x},{y}");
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
        Assert.That(Cells().Version, Is.EqualTo("valley-isle:" + ValleyCells.InputsOf(File.ReadAllText(Path.Combine(IsleFolder(), IsleFileGround.HeaderName)))));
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

    [Test, Category("Long")]
    public void GrassLitBesideAPlayerBurnsTheSameEverywhere()
    {
        var players = new[] { Landing() };
        double began = CpuMs();
        var once = Run(Lit(out var fire), players, 599);
        double tick = (CpuMs() - began) / 600;
        string first = once.world.CellHash();
        int caught = Caught(once, fire, 200);
        string second = Run(Lit(out _), players, 599).world.CellHash();
        string other = null;
        var thread = new Thread(() => other = Run(Lit(out _), players, 599).world.CellHash());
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
