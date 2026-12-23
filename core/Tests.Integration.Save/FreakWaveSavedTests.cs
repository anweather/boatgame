// A freak wave coming when the game is saved comes the same after a load (#1582, D23): its moment settles as foretold, and the wave running in the water is in the save.
using System.Collections.Generic;
using NUnit.Framework;

public class FreakWaveSavedTests
{
    const float GreatStorm = 6f;
    const double ToPeak = 62.0, SavedAfter = 10.0;
    static readonly string[] Boats = { "Ship" };
    static readonly SaveJson Json = new();

    static ChanceSettled SettledOf(FreakWaves freaks, ChanceBook book, double from)
    {
        for (double t = from; t < from + 2.0 * ToPeak; t += 1.0)
        {
            freaks.Step(book, Boats, t, GreatStorm, ToPeak, out _);
            if (!book.IsWaiting) return book.Last;
        }
        return default;
    }

    static (FreakWaves freaks, ChanceBook book, double began, FreakFate fate) Raised(int seed)
    {
        var freaks = new FreakWaves();
        var book = new ChanceBook(seed);
        for (double t = 0.0; t < 2.0 * FreakWaves.Hour; t += 1.0)
            if (freaks.Step(book, Boats, t, GreatStorm, ToPeak, out var fate) != null) return (freaks, book, t, fate);
        throw new AssertionException($"seed {seed}: no freak wave in two hours of great storm");
    }

    [Test]
    public void SavedWhileItComesItSettlesAfterTheLoadAsWithoutIt()
    {
        int breaks = 0;
        for (int seed = 1; seed <= 20; seed++)
        {
            var (freaks, book, began, fate) = Raised(seed);
            if (fate.breaks) breaks++;
            var written = Json.Write(new SaveGame { world = began + SavedAfter, chance = book.Shared, freakWaves = freaks.Saved() });
            var read = SaveGame.Parse(written, Json, out _);
            var again = new FreakWaves();
            again.Load(read.freakWaves);
            var bookAgain = new ChanceBook(seed);
            bookAgain.Load(read.chance, read.world);
            var kept = SettledOf(freaks, book, began + SavedAfter);
            var loaded = SettledOf(again, bookAgain, read.world);
            Assert.That(kept.end == ChanceEnd.Happened, Is.EqualTo(fate.breaks), $"seed {seed}: as foretold with no load");
            Assert.That(loaded.At, Is.EqualTo(kept.At), $"seed {seed}: settled at the same moment");
            Assert.That(loaded.end, Is.EqualTo(kept.end), $"seed {seed}: settled the same");
        }
        Assert.That(breaks, Is.InRange(1, 19), "some break aboard and some roll under");
    }

    [Test]
    public void TheWavesRunningInTheWaterAreInTheSaveAndAnOlderSaveHasNone()
    {
        const string running = "120.5 8.25 -40 0.6 0 0.8 24690 -31 2064385\n1 2 3 4 5 6 24700 -1 0";
        var read = SaveGame.Parse(Json.Write(new SaveGame { rogues = running }), Json, out _);
        Assert.That(read.rogues, Is.EqualTo(running));
        foreach (int version in new[] { 33, 34 })
        {
            var older = SaveGame.Parse("{\"version\": " + version + ", \"world\": 1.0}", Json, out _);
            Assert.That(older.rogues, Is.Empty, $"version {version}");
            Assert.That(older.RoguesKept, Is.False, $"version {version}");
        }
        Assert.That(read.RoguesKept, Is.True);
    }
}
