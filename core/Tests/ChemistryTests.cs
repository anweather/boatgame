// The spell chemistry's rules as the game's (D41): the 5e game's chemistry core, vendored as a piece, run on the game's four rule files (materials.json, reactions.json, sim.json, elements.json in StreamingAssets/Chemistry) with every chance counted, without Unity.
using System;
using System.IO;
using System.Linq;
using System.Threading;
using Chem;
using NUnit.Framework;
using CellWorld = Chem.World;

public class ChemistryTests
{
    public static readonly string[] RuleFiles = { "materials.json", "reactions.json", "sim.json", "elements.json" };

    public const uint Seed = 7;
    public const string MeadowGolden = "39e9f6e2";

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
        Assert.That(Directory.GetFiles(RulesFolder(), "*.json").Select(Path.GetFileName).OrderBy(f => f), Is.EqualTo(RuleFiles.OrderBy(f => f)));
        Assert.DoesNotThrow(() => TheRules().WithMods(Array.Empty<ModPatch>()));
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

}
