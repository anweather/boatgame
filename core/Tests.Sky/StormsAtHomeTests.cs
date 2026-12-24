// Ordinary storms over home (#1706, StormsAtHome): off, none; on, one every few evenings with a front, none in the first hour, never two in a row, always in the evening, of an ordinary size; the same whoever asks, in whatever order; overhead at the village when it is said to be; its signs a day before and in their order, wisps before any swell where the great storm's swell comes before any cloud; the great storm's days free of it, and one on its way let past before that one begins; and the weather far from home as it was.
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;

public class StormsAtHomeTests
{
    const double Evening = 3.0 * 3600.0;

    static PaceSettings On()
    {
        var pace = PaceSettings.Default;
        pace[StormsAtHome.On] = 1f;
        return pace;
    }

    static StormsAtHome.Front[] Fronts(int seed, double evenings) => StormsAtHome.Until(seed, On(), evenings * Evening).Where(f => f.overheadAt < evenings * Evening).ToArray();

    static StormsAtHome.Front First(int seed) => Fronts(seed, 8)[0];

    static WeatherAhead.Moment Over(int seed, double world, PaceSettings pace) => WeatherAhead.At(seed, StormsAtHome.Village(seed), world, pace, 0f, 15f, new WeatherCells.Systems());

    [Test]
    public void OffThereAreNone()
    {
        var pace = PaceSettings.Default;
        Assert.IsFalse(StormsAtHome.Comes(pace));
        double comes = First(2).overheadAt;
        Assert.IsFalse(StormsAtHome.Nearest(2, pace, comes, 1000.0, 1000.0, out _));
        Assert.Less(Over(2, comes + 120.0, pace).storm, 0.05f);
        var given = PaceSettings.FromFlags(new[] { "-storms-at-home" }, "-", pace, out bool any);
        Assert.IsTrue(any && StormsAtHome.Comes(given), "the switch alone turns them on");
    }

    [Test]
    public void OneComesEveryFewEveningsAndNeverTwoInARow()
    {
        int seen = 0;
        foreach (int seed in new[] { 1, 2, 5, 9, 14, 17 })
        {
            var fronts = Fronts(seed, 12);
            Assert.That(fronts.Length, Is.InRange(3, 8), $"seed {seed}");
            Assert.GreaterOrEqual(fronts[0].overheadAt - StormsAtHome.CirrusLead - StormsAtHome.Ramp, 3000.0, "the first hour is a new crew's own");
            Assert.GreaterOrEqual(fronts[0].overheadAt, 3600.0);
            for (int i = 1; i < fronts.Length; i++) Assert.GreaterOrEqual(fronts[i].overheadAt - fronts[i - 1].overheadAt, StormsAtHome.Apart);
            foreach (var f in fronts)
            {
                float hour = On().HourAt(StormsAtHome.WorldOf(f.overheadAt, On()), 0f, StormsAtHome.Village(seed));
                Assert.That(hour, Is.InRange(StormsAtHome.EveningFrom - 0.05f, StormsAtHome.EveningTo + 0.05f));
                Assert.That(f.size, Is.InRange(Storms.ShowerBelow, 0.7f), "an ordinary one, with a tower and no great one's spread");
                Assert.That(f.Over, Is.InRange(300f, 540f));
                Assert.Less(System.Math.Abs(f.overheadAt - f.crosses), 600.0, "it comes with its front");
            }
            if (fronts[0].overheadAt < 2.0 * Evening) seen++;
        }
        Assert.GreaterOrEqual(seen, 5, "an evening or two and a crew has seen one");
    }

    [Test]
    public void ReadInPiecesOrAllAtOnceItIsTheSame()
    {
        var asked = On();
        foreach (int seed in new[] { 3, 11 })
        {
            var whole = Fronts(seed, 8);
            asked.weatherStart = 1e-6;
            for (double t = 0.0; t < 8.0 * Evening; t += 1700.0) StormsAtHome.Until(seed, asked, t);
            var pieces = StormsAtHome.Until(seed, asked, 8.0 * Evening).Where(f => f.overheadAt < 8.0 * Evening).ToArray();
            Assert.AreEqual(whole.Length, pieces.Length);
            for (int i = 0; i < whole.Length; i++)
            {
                Assert.AreEqual(whole[i].key, pieces[i].key);
                Assert.AreEqual(whole[i].overheadAt, pieces[i].overheadAt, 1e-2);
            }
        }
        var together = new int[8];
        Parallel.For(0, 8, i => together[i] = StormsAtHome.Until(23, On(), 4.0 * Evening + i * 3000.0).Where(f => f.overheadAt < 4.0 * Evening).Sum(f => f.key % 1000));
        Assert.AreEqual(1, together.Distinct().Count());
    }

    [Test]
    public void ItIsOverheadWhenItIsSaidToBeAndBlowsHalfAGale()
    {
        foreach (int seed in new[] { 2, 4, 6 })
        {
            var f = First(seed);
            var pace = On();
            double comes = StormsAtHome.WorldOf(f.overheadAt, pace), goes = StormsAtHome.WorldOf(f.Leaves, pace);
            Assert.AreEqual(0.5f, Over(seed, comes, pace).storm, 0.05f);
            Assert.AreEqual(0.5f, Over(seed, goes, pace).storm, 0.05f);
            var heart = Over(seed, 0.5 * (comes + goes), pace);
            Assert.Greater(heart.storm, 0.95f);
            Assert.That(heart.strength, Is.InRange(3f, 4.6f), "never the great one's five and more");
            Assert.Less(Over(seed, comes - 60.0, pace).storm, 0.05f);
        }
    }

    [Test]
    public void ItsSignsComeADayBeforeAndInTheirOrder()
    {
        foreach (int seed in new[] { 2, 4, 6 })
        {
            var f = First(seed);
            var pace = On();
            double comes = StormsAtHome.WorldOf(f.overheadAt, pace);
            var signs = WeatherAhead.SignsBefore(seed, StormsAtHome.Village(seed), comes, pace);
            Assert.GreaterOrEqual(comes - signs.cirrus, pace.DaySeconds, "a day before");
            Assert.Less(signs.cirrus, signs.high);
            Assert.IsTrue(signs.InOrder);
            Assert.IsFalse(signs.Bare);
            var birds = StormsAtHome.Village(seed);
            Assert.AreEqual(0f, StormsAtHome.BirdsIn(seed, birds, comes - StormsAtHome.BirdsLead - 5.0, pace));
            Assert.AreEqual(1f, StormsAtHome.BirdsIn(seed, birds, comes - StormsAtHome.BirdsLead + 5.0, pace));
            Assert.AreEqual(0f, StormsAtHome.BirdsIn(seed, birds + new Vector2(9000f, 0f), comes, pace));
        }
    }

    static (float swell, float cloud) SeenAt(int seed, double world, PaceSettings pace, bool home)
    {
        var raised = new List<Storms.Raised>();
        Storms.Raising(seed, pace.Weather(world), pace, StormsAtHome.Village(seed), 1000f, 7200.0, 600.0, raised);
        float swell = 0f;
        foreach (var r in raised)
            if (home ? r.atHome : r.ruin) swell = StormSwell.Height(r, StormsAtHome.Village(seed), Storms.Clock(pace.Weather(world), pace));
        float cloud = home ? StormsAtHome.At(seed, pace.Weather(world), pace, StormsAtHome.Village(seed)).disc.cirrus : RuiningStorm.SignAt(RuinSign.HighCloud, pace, world);
        return (swell, cloud);
    }

    [Test]
    public void TheWispsComeBeforeTheSwellAndTheGreatOnesSwellBeforeAnyCloud()
    {
        var pace = On();
        var f = First(2);
        double comes = StormsAtHome.WorldOf(f.overheadAt, pace);
        var (swell, cloud) = SeenAt(2, comes - StormsAtHome.SwellLead - 20.0, pace, true);
        Assert.AreEqual(0f, swell);
        Assert.Greater(cloud, 0.9f);
        Assert.Greater(SeenAt(2, comes - StormsAtHome.SwellLead * 0.5, pace, true).swell, 0.3f);

        var great = RuiningStorm.Begin(PaceSettings.Default, 3000.0);
        double strikes = RuiningStorm.OverheadAt(great), days = RuiningStorm.SignSeconds(great);
        (swell, cloud) = SeenAt(2, strikes - 0.82 * days, great, false);
        Assert.Greater(swell, 0.3f);
        Assert.AreEqual(0f, cloud);
        Assert.Greater(days, 2.0 * StormsAtHome.CirrusLead, "and it is days before, where the ordinary one's first sign is a day before");
    }

    [Test]
    public void TheGreatStormHasItsDaysToItself()
    {
        foreach (int seed in new[] { 2, 4, 6, 15 })
        {
            var f = First(seed);
            foreach (double before in new[] { 1100.0, 300.0, -100.0 })
            {
                double asked = StormsAtHome.WorldOf(f.overheadAt - before, On());
                var pace = RuiningStorm.BeginAfterAny(seed, On(), asked);
                double begun = RuiningStorm.BegunAt(pace);
                Assert.AreEqual(StormsAtHome.WorldOf(f.Leaves, pace) + RuiningStorm.MendedIn, begun, 1.0, "the one on its way passes and is mended first");
                Assert.Greater(Over(seed, StormsAtHome.WorldOf(f.overheadAt, pace) + 120.0, pace).storm, 0.9f, "and is not taken out of the sky");
                Assert.IsFalse(StormsAtHome.Nearest(seed, pace, Storms.Clock(pace.Weather(begun), pace), 20.0 * Evening, 0.0, out _), "and no other comes");
            }
            double clear = f.overheadAt - 3000.0;
            Assert.AreEqual(clear, RuiningStorm.BegunAt(RuiningStorm.BeginAfterAny(seed, On(), clear)), 1.0, "with none on its way it begins at once");
            var early = RuiningStorm.BeginAfterAny(seed, On(), clear);
            Assert.IsFalse(StormsAtHome.Nearest(seed, early, f.overheadAt, 1300.0, 1300.0, out _));
        }
    }

    [Test]
    public void FarFromHomeTheSkyIsAsItWas()
    {
        const int seed = 2;
        var f = First(seed);
        PaceSettings on = On(), off = PaceSettings.Default;
        WeatherCells.Systems a = new(), b = new();
        var way = WeatherCells.Steering(seed);
        foreach (var at in new[] { new Vector2(way.y, -way.x) * 20000f, way * 40000f, way * -40000f })
            for (float u = -1200f; u < 800f; u += 100f)
            {
                double weather = on.Weather(StormsAtHome.WorldOf(f.overheadAt + u, on));
                var place = StormsAtHome.Village(seed) + at;
                WeatherCells.Now(seed, weather, on, place, a, 1000f);
                WeatherCells.Now(seed, weather, off, place, b, 1000f);
                WeatherCells.Local x = WeatherCells.At(seed, place, Vector2.zero, a), y = WeatherCells.At(seed, place, Vector2.zero, b);
                Assert.AreEqual((y.storm, y.cirrus, y.high, y.tops, y.humidity), (x.storm, x.cirrus, x.high, x.tops, x.humidity), $"{u}");
            }
    }
}
