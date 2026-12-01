// The spell chemistry's rules as the game's (D41): the 5e game's chemistry core, vendored as a piece, run on the game's six rule files (materials.json, reactions.json, sim.json, elements.json, spells.json, groups.json in StreamingAssets/Chemistry) with every chance counted and the patches' materials as kinds of their own whose fire crosses ground at the patches' metres a second, without Unity.
using System;
using System.IO;
using System.Linq;
using System.Threading;
using Chem;
using NUnit.Framework;
using CellWorld = Chem.World;

public class ChemistryTests
{
    public static readonly string[] RuleFiles = { "materials.json", "reactions.json", "sim.json", "elements.json", "spells.json", "groups.json" };

    public sealed class PatchMaterial
    {
        public string Patch, Kind;
        public double CatchHeat, BurnSeconds, HeatOut, DampHolds;
    }

    public static readonly PatchMaterial[] FromPatches =
    {
        new PatchMaterial { Patch = "plank", Kind = "plank", CatchHeat = 100, BurnSeconds = 120, HeatOut = 3.6, DampHolds = 5 },
        new PatchMaterial { Patch = "mast timber", Kind = "mast-timber", CatchHeat = 140, BurnSeconds = 480, HeatOut = 5.5, DampHolds = 10 },
        new PatchMaterial { Patch = "canvas", Kind = "canvas", CatchHeat = 50, BurnSeconds = 32, HeatOut = 10, DampHolds = 3 },
        new PatchMaterial { Patch = "thatch", Kind = "hut-thatch", CatchHeat = 40, BurnSeconds = 15, HeatOut = 60, DampHolds = 6 },
        new PatchMaterial { Patch = "tarred plank", Kind = "tarred-plank", CatchHeat = 75, BurnSeconds = 180, HeatOut = 10, DampHolds = 4 },
        new PatchMaterial { Patch = "woven wall", Kind = "wattle", CatchHeat = 60, BurnSeconds = 20, HeatOut = 30, DampHolds = 8 },
    };

    public const int TicksASecond = 6, LitLevel = 2;
    public const double HeatUnit = 10, CellMetres = 1.5, PatchMetres = 0.25, Scale = CellMetres / PatchMetres;
    public const uint Seed = 7;
    public const string MeadowGolden = "39e9f6e2", MeteorGolden = "102e478";

    static Rules rules;

    public static string RulesFolder()
    {
        var dir = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        string rel = Path.Combine("unity", "Assets", "StreamingAssets", "Chemistry");
        while (dir != null && !File.Exists(Path.Combine(dir.FullName, rel, RuleFiles[0]))) dir = dir.Parent;
        Assert.That(dir, Is.Not.Null, "the game's chemistry rules, " + rel);
        return Path.Combine(dir.FullName, rel);
    }

    public static Rules TheRules()
    {
        if (rules != null) return rules;
        string folder = RulesFolder();
        rules = Rules.FromJson(RuleFiles.ToDictionary(f => f, f => File.ReadAllText(Path.Combine(folder, f))));
        return rules;
    }

    static CellWorld Lit(string kind)
    {
        var w = new CellWorld(TheRules(), 64, 64, Seed, kind);
        w.Apply(32, 32, "fire");
        return w;
    }

    public static CellWorld Meadow() => Lit("grass");

    static CellWorld Run(CellWorld w, int ticks)
    {
        for (int t = 0; t < ticks; t++) w.Step();
        return w;
    }

    static int Caught(CellWorld w, string kind) => w.AllCells().Count(c => c.Fire > 0 || c.T != kind);

    [Test, Category("Smoke")]
    public void TheRulesLoadAndPassTheCoresOwnCheck()
    {
        Assert.That(Directory.GetFiles(RulesFolder(), "*.json").Select(Path.GetFileName).OrderBy(f => f), Is.EqualTo(RuleFiles.Append(StrikeRules.FileName).OrderBy(f => f)), "the six rule files and the game's own strikes.json");
        Assert.DoesNotThrow(() => TheRules().WithMods(Array.Empty<ModPatch>()));
        foreach (var m in FromPatches) Assert.That(TheRules().Terrain.ContainsKey(m.Kind), m.Kind);
    }

    [Test]
    public void EveryChanceSiteIsCountedAndALongFireDrawsNothing()
    {
        var sim = TheRules().Sim.Chance;
        Assert.That(sim.Adapter, Is.EqualTo(ChanceParams.Counted));
        foreach (var name in ChanceSites.Names)
        {
            Assert.That(ChanceSites.TryParse(name, out var site), name);
            Assert.That(sim.AdapterOf(site), Is.EqualTo(ChanceParams.Counted), name);
        }
        var w = Run(Meadow(), 1800);
        var dealt = w.Chance.For(ChanceSite.FireSpread).Save()["dealt"];
        TestContext.Out?.WriteLine($"a meadow burning five minutes: {Caught(w, "grass")} cells caught, rng {w.RngState}, choices dealt by site: {dealt?.ToString(Newtonsoft.Json.Formatting.None)}");
        Assert.That(w.RngState, Is.EqualTo(Seed), "the dice' stream untouched after five minutes of fire");
        Assert.That(Caught(w, "grass"), Is.GreaterThan(1));
        Assert.That(dealt.Select(d => (string)d[0]), Is.EqualTo(new[] { "gas-pick" }), "the only choice a fire deals is which cell its smoke drifts into");
    }

    [Test]
    public void AMeadowLitAtOneCellGivesOneHashTwiceAndOnAnotherThread()
    {
        var once = Run(Meadow(), 600);
        string first = once.CellHash();
        string second = Run(Meadow(), 600).CellHash();
        string other = null;
        var thread = new Thread(() => other = Run(Meadow(), 600).CellHash());
        thread.Start();
        thread.Join();
        TestContext.Out?.WriteLine($"96 m of meadow lit at its middle, 600 ticks: {first}, {Caught(once, "grass")} cells caught");
        Assert.That(second, Is.EqualTo(first));
        Assert.That(other, Is.EqualTo(first));
        Assert.That(first, Is.EqualTo(MeadowGolden));
    }

    static double AloneSeconds(PatchMaterial m) => m.CatchHeat / m.HeatOut;

    static double CellTicks(PatchMaterial m) => Scale * AloneSeconds(m) * TicksASecond;

    [Test]
    public void ThePatchMaterialsAreKindsWithTheirNumbersConverted()
    {
        foreach (var m in FromPatches)
        {
            var t = TheRules().Terrain[m.Kind];
            Assert.That(t.Fuel, Is.EqualTo((int)(m.BurnSeconds * TicksASecond) + (int)Math.Round(CellTicks(m))), m.Kind + ": burns its seconds at 6 ticks a second, and as long again as its front takes to cross the cell");
            Assert.That(t.Heat, Is.EqualTo(m.HeatOut / HeatUnit).Within(0.005), m.Kind + ": its heat a second, 10 to the core's 1");
            Assert.That(t.Flammability, Is.EqualTo(HeatUnit / LitLevel / Scale / m.CatchHeat).Within(1).Percent, m.Kind + ": catches by its catch heat, six patches to a cell");
            Assert.That(t.Dampens, Is.EqualTo(m.DampHolds / (AloneSeconds(m) + m.DampHolds)).Within(0.006), m.Kind + ": damp, holds a flame off its seconds");
        }
    }

    static int TicksToLightTheNext(string kind)
    {
        var w = new CellWorld(TheRules(), 64, 64, Seed, "dirt");
        w.At(10, 10).T = kind;
        w.At(11, 10).T = kind;
        w.Apply(10, 10, "fire");
        for (int t = 1; t <= 12000; t++)
        {
            w.Step();
            if (w.At(11, 10).Fire > 0) return t;
        }
        return -1;
    }

    [Test]
    public void ABurningCellLightsTheNextInSixPatchesTime()
    {
        foreach (var m in FromPatches)
        {
            double want = CellTicks(m);
            int got = TicksToLightTheNext(m.Kind);
            TestContext.Out?.WriteLine($"{m.Kind}: lights the next cell in {got} ticks ({got / (double)TicksASecond:0.0} s); six patches of {m.CatchHeat}/{m.HeatOut} s is {want / TicksASecond:0.0} s");
            Assert.That(got, Is.InRange((int)(want * 7 / 8) - 1, (int)(want * 1.01) + 1), m.Kind);
        }
    }

    static int[] FrontAlongAStrip(string kind, int cells)
    {
        var w = new CellWorld(TheRules(), 64, 64, Seed, "dirt");
        for (int x = 0; x < cells; x++) w.At(10 + x, 10).T = kind;
        w.Apply(10, 10, "fire");
        var caught = Enumerable.Repeat(-1, cells).ToArray();
        caught[0] = 0;
        for (int t = 1; t <= 40000 && caught[cells - 1] < 0; t++)
        {
            w.Step();
            for (int x = 1; x < cells; x++) if (caught[x] < 0 && w.At(10 + x, 10).Fire > 0) caught[x] = t;
        }
        return caught;
    }

    [Test]
    public void AFireCrossesTheGroundAtThePatchesMetresASecond()
    {
        foreach (var m in FromPatches)
        {
            var caught = FrontAlongAStrip(m.Kind, 5);
            Assert.That(caught.Last(), Is.GreaterThan(0), m.Kind + ": the front reaches the strip's end");
            double cells = CellMetres * 3 / ((caught[4] - caught[1]) / (double)TicksASecond);
            double patches = PatchMetres / AloneSeconds(m);
            TestContext.Out?.WriteLine($"{m.Kind}: the front {cells * 100:0.00} cm a second over cells, {patches * 100:0.00} over patches");
            Assert.That(cells, Is.EqualTo(patches).Within(15).Percent, m.Kind);
        }
    }

    [Test]
    public void BoatPlankBurnsSlowerThanLandWood()
    {
        var plank = TheRules().Terrain["plank"];
        var wood = TheRules().Terrain["wood"];
        Assert.That(plank.Flammability, Is.LessThan(wood.Flammability), "catches less readily");
        Assert.That(plank.Fuel, Is.GreaterThan(wood.Fuel), "burns longer");
        Assert.That(plank.Heat, Is.LessThan(wood.Heat), "gives less heat");
        int plankTicks = TicksToLightTheNext("plank"), woodTicks = TicksToLightTheNext("wood");
        var deck = Run(Lit("plank"), 600);
        var bridge = Run(Lit("wood"), 600);
        TestContext.Out?.WriteLine($"one cell to the next: plank {plankTicks} ticks, land wood {woodTicks}; a 96 m floor lit at its middle, 100 s on: plank {Caught(deck, "plank")} cells caught, land wood {Caught(bridge, "wood")}");
        Assert.That(plankTicks, Is.GreaterThan(woodTicks * 5));
        Assert.That(Caught(deck, "plank"), Is.LessThan(Caught(bridge, "wood")));
    }

    static CellWorld MeteorOnTheMeadow()
    {
        var w = new CellWorld(TheRules(), 64, 64, Seed, "grass");
        w.Cast("meteor", 32, 32, 0);
        return w;
    }

    [Test]
    public void AMeteorOnTheMeadowLightsAFireThatSpreadsTheSameTwice()
    {
        Assert.That(TheRules().Sim.Weather.MeteorSpell, Is.EqualTo("meteor"));
        var early = Run(MeteorOnTheMeadow(), 12);
        int burst = Caught(early, "grass");
        var once = Run(MeteorOnTheMeadow(), 600);
        string first = once.CellHash(), second = Run(MeteorOnTheMeadow(), 600).CellHash();
        TestContext.Out?.WriteLine($"a meteor on 96 m of meadow: {burst} cells caught 2 s after, {Caught(once, "grass")} at tick 600, {first}, rng {once.RngState}");
        Assert.That(burst, Is.GreaterThan(1));
        Assert.That(Caught(once, "grass"), Is.GreaterThan(burst * 4), "its fire spreads past the burst");
        Assert.That(second, Is.EqualTo(first));
        Assert.That(once.RngState, Is.EqualTo(Seed));
        Assert.That(first, Is.EqualTo(MeteorGolden));
    }
}
