using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;

// Paving as a substance of the material library (#1769): the two dials do each its own work, no roll is thrown, what is gone stays gone, and the plain C# speaks of the stones the shader draws.
public class PavingTests
{
    const float Half = 1.6f, Long = 24f;
    static readonly PavingSubstance[] Kinds = PavingLaying.All.Select(l => new PavingSubstance(SubstanceKind.Sarsen, l)).ToArray();

    static PavingLaid Road(PavingSubstance paving, float age, float upkeep, int seed = 7, float turn = 0f, float damp = 0.5f) =>
        new(paving, seed, new Vector2(0f, -Half), new Vector2(Long, Half), p => new PavingAt(Mathf.Min(Half - Mathf.Abs(p.y), Mathf.Min(p.x, Long - p.x)), Half, age, upkeep, damp), turn);

    static int Gone(PavingLaid laid, float from = 0.2f, float to = 9f) => Enumerable.Range(0, laid.Count).Count(k => laid.Lies(k).edge > from && laid.Lies(k).edge <= to && !laid[k].held);
    static int All(PavingLaid laid, float from = 0.2f, float to = 9f) => Enumerable.Range(0, laid.Count).Count(k => laid.Lies(k).edge > from && laid.Lies(k).edge <= to);

    [Test]
    public void AnOldRoadWellKeptIsWornButWhole([ValueSource(nameof(Kinds))] PavingSubstance paving, [Values(0f, 0.5f, 1f)] float age)
    {
        var laid = Road(paving, age, 1f);
        Assert.AreEqual(0, Gone(laid));
        var inside = Enumerable.Range(0, laid.Count).Where(k => laid.Lies(k).edge > 0.2f).Select(k => laid[k]).ToList();
        Assert.Less(inside.Max(s => s.sunk), 0.45f, "none is buried");
        if (age == 0f) Assert.AreEqual(0f, inside.Max(s => s.sunk));
        else Assert.Greater(inside.Max(s => s.sunk) - inside.Min(s => s.sunk), 0.05f, "unevenly");
        Assert.AreEqual(0, laid.Growths().Count(g => g.inHollow));
    }

    [Test]
    public void AStoneOnceGoneStaysGoneAndAgeTakesNone([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        PavingLaid before = null;
        foreach (float upkeep in new[] { 1f, 0.8f, 0.6f, 0.4f, 0.2f, 0f })
        {
            var now = Road(paving, 0.3f, upkeep);
            if (before != null)
                for (int k = 0; k < now.Count; k++) Assert.IsFalse(now[k].held && !before[k].held, $"stone {k} came back at {upkeep}");
            before = now;
        }
        Assert.AreEqual(Gone(Road(paving, 0f, 0.1f)), Gone(Road(paving, 1f, 0.1f)));
    }

    [Test]
    public void TheMiddleOfAForsakenWayStaysClearest([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        var laid = Road(paving, 0.5f, 0f);
        float sides = Gone(laid, 0.2f, 0.6f) / (float)All(laid, 0.2f, 0.6f), middle = Gone(laid, 1.1f) / (float)All(laid, 1.1f);
        Assert.That(sides, Is.InRange(0.3f, 0.8f));
        Assert.That(middle, Is.InRange(0.02f, 0.35f));
        Assert.Greater(sides, middle * 1.5f);
        var grown = laid.Growths().ToList();
        Assert.Greater(grown.Count(g => Mathf.Abs(g.at.y) > 0.9f), 2 * grown.Count(g => Mathf.Abs(g.at.y) < 0.5f));
        Assert.Less(Road(paving, 0.5f, 0.5f).Growths().Count(), grown.Count);
        Assert.AreEqual(0, Road(paving, 0f, 1f).Growths().Count());
    }

    [Test]
    public void NothingGrowsOnAStone([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        var laid = Road(paving, 0.7f, 0f, turn: 24f);
        foreach (var g in laid.Growths())
        {
            Assert.IsTrue(laid.StoneAt(g.at, out var stone, out float inside));
            if (g.inHollow) Assert.IsTrue(!stone.held || inside < 0.1f * paving.laying.wide, $"{g.kind} at {g.at}");
            else Assert.Less(inside, 0.03f, $"{g.kind} at {g.at} in a joint");
        }
    }

    [Test]
    public void AFriendSeesTheSameStones([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        CollectionAssert.AreEqual(Road(paving, 0.6f, 0.3f).cells, Road(paving, 0.6f, 0.3f).cells);
        CollectionAssert.AreNotEqual(Road(paving, 0.6f, 0.3f).cells, Road(paving, 0.6f, 0.3f, 8).cells);
        Assert.AreEqual(Road(paving, 0.6f, 0.3f).Growths().Select(g => g.at), Road(paving, 0.6f, 0.3f).Growths().Select(g => g.at));
    }

    [Test]
    public void AFootFindsTheHollowThatIsDrawn([ValueSource(nameof(Kinds))] PavingSubstance paving, [Values(0f, 37f)] float turn)
    {
        var laid = Road(paving, 0.2f, 0f, turn: turn);
        int hollows = 0;
        for (int k = 0; k < laid.Count; k++)
        {
            if (laid.Lies(k).edge < 0.3f) continue;
            float drop = laid.DropAt(laid.Middle(k));
            Assert.That(drop, Is.InRange(0f, 0.08f), "shallow enough to need no new ground");
            Assert.AreEqual(laid[k].held ? 255 - Mathf.RoundToInt(laid[k].sunk * 254f) : 0, laid.cells[k * 4]);
            if (!laid[k].held && drop > 0.01f) hollows++;
        }
        Assert.Greater(hollows, 5);
        Assert.AreEqual(0f, laid.DropAt(new Vector2(500f, 500f)));
    }

    [Test]
    public void EveryPlaceHasTheStoneWhoseMiddleItLiesBy([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        for (int k = 0; k < 400; k++)
        {
            var p = new Vector2(Seeded.Unit(3, k, 1) * 40f - 20f, Seeded.Unit(3, k, 2) * 40f - 20f);
            var stone = PavingPattern.At(paving.laying, p);
            Assert.Less((stone.middle - PavingPattern.MiddleOf(paving.laying, stone.own)).magnitude, 2e-3f);
            Assert.AreEqual(stone.own, PavingPattern.At(paving.laying, stone.middle).own);
            Assert.That(stone.inside, Is.InRange(-0.1f * paving.laying.wide, paving.laying.wide));
        }
    }

    [Test]
    public void TheMeanSaysWhatShareIsGone([ValueSource(nameof(Kinds))] PavingSubstance paving)
    {
        var laid = Road(paving, 0f, 0f);
        float gone = Gone(laid) / (float)All(laid), said = Enumerable.Range(0, laid.Count).Where(k => laid.Lies(k).edge > 0.2f).Average(k => PavingLaid.GoneShare(laid.Lies(k), 0.5f));
        Assert.AreEqual(said, gone, 0.09f);
    }

    static string Text(params string[] path)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Resources"))) d = d.Parent;
        return File.ReadAllText(Path.Combine(new[] { d.FullName, "unity", "Assets" }.Concat(path).ToArray()));
    }

    static float Number(string text, string name) => float.Parse(Regex.Match(text, $@"\b{name} = ([\d.]+)").Groups[1].Value, CultureInfo.InvariantCulture);

    [Test]
    public void TheCaveCityAsksForTheLibrarysPaving()
    {
        var cave = PavingSubstance.Cave;
        string shader = Text("Boat", "Scripts", "Materials", "Shaders", "Paving.hlsl");
        Assert.AreEqual(cave.laying.wide, Number(shader, "FlagWide"));
        Assert.AreEqual(cave.laying.corner, Number(shader, "CornerRound"));
        Assert.AreEqual(cave.laying.Rim(0.5f), Number(shader, "RimWide"), 1e-4f);
        Assert.AreEqual(cave.laying.Open(0.5f), Number(shader, "JointDeep"), 1e-4f);
        StringAssert.Contains("0.0135 +", shader);
        Assert.AreEqual(cave.laying.Joint(0.5f), 0.0135f, 1e-4f);
        var worn = Regex.Match(Text("Resources", "Hollow rock.mat"), @"_RockFresh: \{r: ([\d.]+), g: ([\d.]+), b: ([\d.]+)");
        for (int c = 0; c < 3; c++) Assert.AreEqual(new[] { cave.Light.r, cave.Light.g, cave.Light.b }[c], float.Parse(worn.Groups[c + 1].Value, CultureInfo.InvariantCulture), 0.002f, "the cave stone's light");
        StringAssert.Contains("Materials/Shaders/Paving.hlsl", Text("Boat", "Scripts", "Land", "Shaders", "PavedRock.hlsl"));
    }

    [Test]
    public void TheLibrarysNoiseIsTheBrokenRocksOwn()
    {
        string paving = Text("Boat", "Scripts", "Materials", "Shaders", "Paving.hlsl"), rock = Text("Boat", "Scripts", "Land", "Shaders", "RockNoises.hlsl");
        foreach (string name in new[] { "Hash", "Noise", "Seen" })
        {
            string Of(string text, string kind) => Regex.Match(text, $@"float {kind}{name}\(.*?\n}}", RegexOptions.Singleline).Value.Replace("Paving", "Rock");
            Assert.IsNotEmpty(Of(rock, "Rock"), name);
            Assert.AreEqual(Of(rock, "Rock"), Of(paving, "Paving"));
        }
    }
}
