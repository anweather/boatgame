// The chemistry reading warmth (W22, D57), without Unity: the valley isle's thin water, poured on the landing's meadow, freezes when the isle stands by the ice wall before dawn and never at home, and thaws again once it is warm; the same seed and warmth give the same cells and draw nothing from the dice; on a plain field the weather's snow falls as snow where it is cold and is held as rain where it is warm; and with no warmth handed in the core runs as it always did.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Chem;
using NUnit.Framework;
using UnityEngine;
using CellSky = Chem.Sky;
using CellWeather = Chem.WeatherKind;
using CellWorld = Chem.World;

public class ValleyWarmthTests
{
    public const int Pool = 12, Ticks = 720, Field = 64;
    public const float BeforeDawn = 5f, Afternoon = 14f;
    public static readonly Vector2 ByTheWall = new Vector2(IslandPlan.ValleyCentre.x, Warmth.WallLine);

    static string Find(params string[] rel)
    {
        string path = Path.Combine(rel);
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (dir != null && !Directory.Exists(Path.Combine(dir.FullName, path))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, path);
        return Path.Combine(dir.FullName, path);
    }

    static string RulesFolder() => Find("unity", "Assets", "StreamingAssets", "Chemistry");

    static ValleyCells cells;

    static ValleyCells Cells() => cells ??= ValleyCells.Read(Find("unity", "Assets", "StreamingAssets", "ValleyIsle"));

    static Vector2 landing;

    static Vector2 Landing()
    {
        if (landing == default) landing = IslandPlan.ValleyShore(IslandPlan.MakeValley(1, Cells().ground));
        return landing;
    }

    static ValleyChemistry Poured(Vector2 where, float hour, out (int x, int y) at)
    {
        var v = new ValleyChemistry(ValleyChemistry.ReadRules(RulesFolder()), Cells()) { Where = where, HomeHour = hour };
        var players = new List<Vector2> { Landing() };
        v.Step(players);
        Assert.That(v.MeadowNear(v.CellOf(Landing()).x, v.CellOf(Landing()).y, out at), "a meadow by the landing");
        Pour(v, at);
        return v;
    }

    static void Pour(ValleyChemistry v, (int x, int y) at)
    {
        for (int y = at.y; y < at.y + Pool; y++)
            for (int x = at.x; x < at.x + Pool; x++)
            {
                var c = v.world.At(x, y);
                if (c.Water > 0) continue;
                c.Water = 1;
                c.Liquid = 0;
            }
    }

    static void Run(ValleyChemistry v, int ticks, (int x, int y)? fed = null)
    {
        var players = new List<Vector2> { Landing() };
        for (int i = 0; i < ticks; i++)
        {
            if (fed is { } at) Pour(v, at);
            v.Step(players);
        }
    }

    static (int wet, int frozen) Count(ValleyChemistry v, (int x, int y) at)
    {
        int wet = 0, frozen = 0;
        for (int y = at.y; y < at.y + Pool; y++)
            for (int x = at.x; x < at.x + Pool; x++)
            {
                var c = v.world.At(x, y);
                if (c.Water > 0) wet++;
                if (c.Water > 0 && c.Frozen) frozen++;
            }
        return (wet, frozen);
    }

    [Test]
    public void TheIsleIsBelowFreezingByTheWallAndWarmAtHome()
    {
        var v = new ValleyChemistry(ValleyChemistry.ReadRules(RulesFolder()), Cells()) { Where = ByTheWall, HomeHour = BeforeDawn };
        var (cx, cy) = (Chunks.ChunkOf(v.CellOf(Landing()).x), Chunks.ChunkOf(v.CellOf(Landing()).y));
        Assert.That(v.DegreesOf(cx, cy), Is.LessThan(-10));
        v.Where = IslandPlan.ValleyCentre;
        Assert.That(v.DegreesOf(cx, cy), Is.GreaterThan(15));
    }

    [Test]
    public void ThinWaterFreezesByTheWallAndNotAtHome()
    {
        var wall = Poured(ByTheWall, BeforeDawn, out var at);
        Run(wall, Ticks, at);
        var (wet, frozen) = Count(wall, at);
        TestContext.Progress.WriteLine($"by the wall: {wet} of {Pool * Pool} wet, {frozen} frozen, {wall.Warmed.Froze} froze in all");
        Assert.That(wet, Is.EqualTo(Pool * Pool), "the pool is kept wet");
        Assert.That(frozen, Is.GreaterThan(wet * 3 / 4), "by the wall before dawn the thin water freezes");

        var home = Poured(IslandPlan.ValleyCentre, BeforeDawn, out at);
        Run(home, Ticks, at);
        Assert.That(Count(home, at).frozen, Is.EqualTo(0), "at home it never freezes");
        Assert.That(home.Warmed.Froze, Is.EqualTo(0));
    }

    [Test]
    public void IceByTheWallThawsOnceTheIsleIsWarm()
    {
        var v = Poured(ByTheWall, BeforeDawn, out var at);
        Run(v, Ticks, at);
        Assert.That(Count(v, at).frozen, Is.GreaterThan(0));
        v.Where = IslandPlan.ValleyCentre;
        v.HomeHour = Afternoon;
        Run(v, Ticks / 4);
        Assert.That(Count(v, at).frozen, Is.EqualTo(0), "warm, it all thaws, faster than it froze");
        Assert.That(v.Warmed.Thawed, Is.GreaterThan(0));
    }

    [Test]
    public void TheSameSeedAndWarmthGiveTheSameCells()
    {
        var a = Poured(ByTheWall, BeforeDawn, out var at);
        var b = Poured(ByTheWall, BeforeDawn, out _);
        Run(a, Ticks, at);
        Run(b, Ticks, at);
        Assert.That(a.Warmed.Froze, Is.GreaterThan(0));
        Assert.That(b.Hash(), Is.EqualTo(a.Hash()));
        Assert.That(a.Rng, Is.EqualTo(ValleyChemistry.Seed), "nothing drawn from the dice");
        Assert.That(a.DiceSites(), Is.EqualTo(0));
    }

    [Test]
    public void EachChunkIsSweptOnceInEveryFreezeTurnAndNoTickSweepsThemAll()
    {
        const int every = 24;
        var perTick = new int[every];
        for (int cy = 0; cy < 27; cy++)
            for (int cx = 0; cx < 27; cx++)
            {
                int turns = 0;
                for (int t = 1000; t < 1000 + every; t++)
                    if (CellWarmth.TurnOf(cx, cy, t, every)) { turns++; perTick[t % every]++; }
                Assert.That(turns, Is.EqualTo(1));
            }
        Assert.That(perTick.Max(), Is.LessThan(27 * 27 / every * 2));
    }

    [Test]
    public void FrozenIsWhereTheCoreLeftItWithNoWarmthGiven()
    {
        var plain = new CellWorld(Rules.FromJson(RuleTexts()), Field, Field, 1);
        var warmed = new CellWarmth(plain, (x, y) => 0);
        for (int i = 0; i < 100; i++)
        {
            warmed.BetweenTicks();
            plain.Step();
        }
        Assert.That(warmed.Froze + warmed.Thawed + warmed.Melted, Is.EqualTo(0), "at 0 degrees nothing freezes or thaws");
        Assert.That(plain.WeatherSet.HasValue, Is.False);
    }

    static Dictionary<string, string> RuleTexts() =>
        ValleyChemistry.RuleFiles.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(RulesFolder(), f)));

    static (int snowy, int rain, int snow) Weathered(double degrees, out int snowsAt)
    {
        var rules = Rules.FromJson(RuleTexts());
        var sim = rules.Sim;
        int length = CellSky.Ticks(sim, sim.Weather.PeriodMinutes), period = sim.Weather.CalmPeriods;
        while (CellSky.KindOf(sim, 1, period) != CellWeather.Snow) period++;
        snowsAt = period;
        var world = new CellWorld(rules, Field, Field, 1);
        var warmth = new CellWarmth(world, (x, y) => degrees);
        int until = period * length + length / 2;
        while (world.Tick < until)
        {
            warmth.BetweenTicks();
            world.Step();
        }
        int snowy = 0;
        for (int y = 0; y < Field; y++)
            for (int x = 0; x < Field; x++)
            {
                var c = world.At(x, y);
                if (c.Cover == sim.Weather.SnowCover || c.Cover == sim.Weather.BankCover) snowy++;
            }
        return (snowy, world.Weather.Rain, world.Weather.Snow);
    }

    [Test]
    public void SnowFallsAsRainWhereItIsWarm()
    {
        var cold = Weathered(-5, out int period);
        var warm = Weathered(10, out _);
        TestContext.Progress.WriteLine($"the first snow in period {period}: cold {cold}, warm {warm}");
        Assert.That(cold.snow, Is.EqualTo(100), "below freezing it snows");
        Assert.That(cold.rain, Is.EqualTo(0));
        Assert.That(cold.snowy, Is.GreaterThan(Field * Field / 2), "and the snow lies");
        Assert.That(warm.rain, Is.EqualTo(100), "warm, it rains as hard instead");
        Assert.That(warm.snow, Is.EqualTo(0));
        Assert.That(warm.snowy, Is.EqualTo(0), "and no snow lies");
    }

    [Test]
    public void TheChancesGrowWithTheDegreesOffFreezing()
    {
        Assert.That(CellWarmth.Chance(0.05, -5), Is.EqualTo(0.05).Within(1e-9));
        Assert.That(CellWarmth.Chance(0.05, -15), Is.EqualTo(0.15).Within(1e-9));
        Assert.That(CellWarmth.Chance(0.05, 26), Is.EqualTo(0.26).Within(1e-9));
        Assert.That(CellWarmth.Chance(0.5, 30), Is.EqualTo(1.0));
        Assert.That(CellWarmth.Rains(0.5), Is.False);
        Assert.That(CellWarmth.Rains(1.5), Is.True);
    }
}
