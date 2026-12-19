// The chance moments dealt from a bag (experiment #1341, -chance-bag): off, every draw is today's to the bit; the book counts each kind's harmless signs since its last strike; on, each harmless sign raises the next one's odds, so a crew sees about the same strikes but no long run of bites that come to nothing; the bite's count travels to a crew member's book, which settles every bite as the host's does, and comes back from a save.
using NUnit.Framework;

public class ChanceBagTests
{
    const int Seed = 3;

    static (int signs, int struck, int longest) Fishing(int seed)
    {
        var book = new ChanceBook(seed);
        int signs = 0, struck = 0, run = 0, longest = 0;
        for (double now = 0; now < 3 * 3600; now += ChanceBook.Tick)
        {
            var end = book.IsWaiting ? book.Step(now, 1f) : book.Begin(ChanceKind.Bite, seed * 31L, now, 1f) ? book.Step(now, 1f) : ChanceEnd.None;
            if (end == ChanceEnd.Happened) { struck++; run = 0; }
            if (end == ChanceEnd.Passed) longest = System.Math.Max(longest, ++run);
            if (end is ChanceEnd.Happened or ChanceEnd.Passed) signs++;
        }
        return (signs, struck, longest);
    }

    [Test]
    public void OffEveryDrawIsTodays()
    {
        Assert.IsFalse(ChanceBag.On);
        foreach (var kind in new[] { ChanceKind.Lightning, ChanceKind.ChafedLine, ChanceKind.BigSea, ChanceKind.Bite })
        {
            var rule = ChanceRule.Of(kind);
            for (float sign = 0f; sign <= 2.5f; sign += 0.05f)
                Assert.AreEqual(rule.PerTick(sign), rule.PerTick(sign, 1f), $"{kind} at {sign}");
        }
    }

    [Test]
    public void TheBookCountsHarmlessSignsSinceTheLastStrike()
    {
        var book = new ChanceBook(Seed);
        int harmless = 0;
        for (int n = 0; n < 40; n++)
        {
            double began = n * ChanceBook.Gap;
            Assert.IsTrue(book.Begin(ChanceKind.Bite, 7, began, 1f));
            var end = book.Step(began + 10, 1f);
            harmless = end == ChanceEnd.Happened ? 0 : harmless + 1;
            Assert.AreEqual(harmless, book.Harmless(ChanceKind.Bite), $"sign {n}");
        }
    }

    [Test]
    public void FromTheBagTheSameStrikesAndShorterHarmlessRuns()
    {
        int signs = 0, struck = 0, longest = 0, bagSigns = 0, bagStruck = 0, bagLongest = 0;
        for (int seed = 1; seed <= 400; seed++)
        {
            var (s, k, l) = Fishing(seed);
            signs += s; struck += k; longest = System.Math.Max(longest, l);
        }
        ChanceBag.On = true;
        try
        {
            for (int seed = 1; seed <= 400; seed++)
            {
                var (s, k, l) = Fishing(seed);
                bagSigns += s; bagStruck += k; bagLongest = System.Math.Max(bagLongest, l);
            }
        }
        finally
        {
            ChanceBag.On = false;
        }
        Assert.AreEqual(signs, bagSigns);
        Assert.That(bagStruck, Is.EqualTo(struck).Within(struck / 20), "about the same strikes");
        Assert.That(bagLongest, Is.LessThan(longest), "the longest run of harmless bites shorter");
        Assert.That(bagLongest, Is.LessThanOrEqualTo(6));
    }

    [Test]
    public void TheBitesCountTravelsToTheCrewAndComesBackFromASave()
    {
        ChanceBag.On = true;
        try
        {
            var host = new ChanceBook(Seed);
            var crew = new ChanceBook(Seed);
            crew.Join(host.Shared, 0.0);
            int bites = 0, harmless = 0;
            for (int n = 0; n < 60; n++)
            {
                double began = 30.0 + n * ChanceBook.Gap;
                Assert.IsTrue(host.Begin(ChanceKind.Bite, 9, began, 1f));
                crew.Heard(host.Shared, began);
                var hostEnd = host.Step(began + 10, 1f);
                crew.Heard(host.Shared, began + 10);
                var crewEnd = crew.Step(began + 10.5, 1f);
                Assert.AreEqual(hostEnd, crewEnd, $"bite {n}: the crew member's book settles it as the host's");
                Assert.AreEqual(host.Harmless(ChanceKind.Bite), crew.Harmless(ChanceKind.Bite), $"bite {n}");
                crew.Heard(host.Shared, began + 10.5);
                Assert.AreEqual(host.Harmless(ChanceKind.Bite), crew.Harmless(ChanceKind.Bite), $"bite {n}, heard again");
                if (hostEnd == ChanceEnd.Happened) bites++; else harmless++;
            }
            Assert.That(bites, Is.GreaterThan(5));
            Assert.That(harmless, Is.GreaterThan(5));

            var json = new SaveJson();
            var saved = SaveGame.Parse(json.Write(new SaveGame { chance = host.Shared }), json, out _);
            var loaded = new ChanceBook(Seed);
            loaded.Load(saved.chance, 0.0);
            Assert.AreEqual(host.Harmless(ChanceKind.Bite), loaded.Harmless(ChanceKind.Bite), "the count comes back from a save");
        }
        finally
        {
            ChanceBag.On = false;
        }
    }
}
