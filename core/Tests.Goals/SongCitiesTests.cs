using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The old song's five cities in sixty worlds (SongCities, SongPieces): five cities and four lines in every one, the line that says where to sail only in the two farthest, and a crew that goes where each singer sends it has the whole song in four cities; the table of who keeps what, and how far each lies, is printed.
[Category("Long")]
public class SongCitiesTests
{
    public const int Worlds = 60;

    static readonly (int seed, List<SongCity> cities)[] all = Enumerable.Range(1, Worlds).AsParallel().AsOrdered().Select(seed => (seed, SongCities.Of(seed))).ToArray();

    static List<SongKeeper> Keepers(List<SongCity> cities) => SongPieces.Of(cities.Select(c => (c.place, c.FromHome)));

    [Test]
    public void EveryWorldHasItsFiveCitiesAndItsFourLines()
    {
        TestContext.Out?.WriteLine("| world | the yard's, line 3 | line 4 | line 2 | line 1 | line 1 |");
        foreach (var (seed, cities) in all)
        {
            TestContext.Out?.WriteLine($"| {seed} | {string.Join(" | ", cities.Select(c => $"{c.name}, {c.kind}, {c.FromHome / 1000f:0} km"))} |");
            Assert.AreEqual(5, cities.Count, $"world {seed}");
            Assert.AreEqual(5, cities.Select(c => c.kind).Distinct().Count(), $"world {seed}: five cities nothing alike");
            var keepers = Keepers(cities);
            Assert.AreEqual(SongPieces.Lines, keepers.Select(k => k.line).Distinct().Count());
            Assert.AreEqual(cities.Skip(3).Select(c => c.place), keepers.Where(k => k.line == SongPieces.MorningLine).Select(k => k.place));
        }
    }

    [Test]
    public void GoingWhereEachSingerSendsYouEndsWithTheWholeSong()
    {
        foreach (var (seed, cities) in all)
        {
            var story = new SongStory(Keepers(cities));
            int at = cities[0].place, called = 0;
            float km = 0f;
            while (at >= 0)
            {
                called++;
                story.HeardThrough(at);
                story.BundleAboard(at);
                int next = story.Heard.Next(at, (a, b) => SongCities.Between(cities, a, b));
                if (next >= 0) km += SongCities.Between(cities, at, next) / 1000f;
                at = next;
            }
            story.LandsAtHome(9);
            Assert.IsTrue(story.Heard.Whole, $"world {seed}");
            Assert.AreEqual(4, called, $"world {seed}");
            TestContext.Out?.WriteLine($"world {seed}: {km:0} km from city to city");
        }
    }

    [Test]
    public void TheSameWorldTwiceIsTheSame()
    {
        foreach (var (seed, cities) in all.Take(5)) Assert.AreEqual(cities.Select(c => (c.place, c.kind, c.name)), SongCities.Of(seed).Select(c => (c.place, c.kind, c.name)));
    }
}
