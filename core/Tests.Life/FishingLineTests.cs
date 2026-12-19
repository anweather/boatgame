using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A bite on a fishing line (D23, B293): no twitch where there are no fish, more where birds are fishing over them; over many twitches about a third land a fish; hauled in, the fish or a bare hook, and a bare hook twitches no more until baited; the same on two machines stepped at different rates.
public class FishingLineTests
{
    const int Seed = 1;
    const float Noon = 12f;

    static ChanceEnd Trail(FishingLine line, ChanceBook book, ref double now, double seconds, double dt, System.Func<double, float> water)
    {
        for (double end = now + seconds; now < end;)
        {
            now += dt;
            var e = line.Step(book, now, water(now));
            if (e is ChanceEnd.Happened or ChanceEnd.Passed) return e;
        }
        return ChanceEnd.None;
    }

    static Colony FishingColony(out Vector2 ground, double clock)
    {
        var islands = new List<IslandPlan>();
        IslandPlan.Near(Seed, Vector2.zero, 20000f, islands);
        var colonies = new List<Colony>();
        foreach (var island in islands)
        {
            colonies.Clear();
            Colony.Of(island, colonies);
            foreach (var c in colonies)
            {
                if (c.kind.pirate || c.kind.hunter) continue;
                ground = c.Ground(clock);
                return c;
            }
        }
        ground = default;
        return null;
    }

    [Test]
    public void NoTwitchWhereThereAreNoFish()
    {
        var probe = new FishingLine(0);
        int dry = 0, wet = 0;
        for (int i = 0; i < 120; i++)
        {
            var at = new Vector2(-15000f + 250f * i + 37f * (i % 7), 9000f - 160f * i);
            double clock = 3600.0 + 97.0 * i;
            float water = probe.Water(Seed, at, Noon, clock, 0f);
            var line = new FishingLine(i);
            var book = new ChanceBook(Seed);
            double now = clock;
            Trail(line, book, ref now, 600.0, 1.0, _ => water);
            if (water <= 0f)
            {
                dry++;
                Assert.AreEqual(0, line.Twitches, $"no fish at {at}: no twitch in ten minutes");
                Assert.IsTrue(line.Baited);
            }
            else wet++;
        }
        Assert.Greater(dry, 30, "most of the open sea has no fish under a trailed line");
        Assert.AreEqual(0f, FishingLine.TwitchOdds(0f));

        var islands = new List<IslandPlan>();
        IslandPlan.Near(Seed, Vector2.zero, 20000f, islands);
        var shoals = new List<Shoal>();
        int reefs = 0, twitched = 0;
        foreach (var island in islands)
        {
            Shoal.Near(Seed, island.centre, island.half + 150f, shoals, new List<IslandPlan>());
            var school = shoals.Find(s => s.kind == FishKind.Bait);
            if (school == null) continue;
            double clock = 7200.0 + reefs * 311.0, now = clock;
            var mid = school.Middle(clock);
            var line = new FishingLine(1000 + reefs);
            var book = new ChanceBook(Seed);
            var at = new Vector2(mid.x, mid.z);
            Trail(line, book, ref now, 900.0, 5.0, t => line.Water(Seed, at, Noon, t, 0f));
            reefs++;
            if (line.Twitches > 0) twitched++;
            if (reefs == 12) break;
        }
        TestContext.Out?.WriteLine($"120 places at sea: {dry} with no fish (no twitch in ten minutes at any), {wet} over fish; trailed over {reefs} schools of baitfish off a reef for 15 minutes: {twitched} twitched");
        Assert.Greater(twitched, reefs / 2, "over a school a line twitches");
    }

    [Test]
    public void MoreTwitchesWhereBirdsAreFishing()
    {
        double clock = 40000.0;
        var colony = FishingColony(out var ground, clock);
        Assert.IsNotNull(colony, "a colony near home");
        var probe = new FishingLine(0);
        int birds = probe.BirdsOver(Seed, ground, Noon, clock, 0f);
        int schools = probe.Schools(Seed, ground, clock);
        float underBirds = probe.Water(Seed, ground, Noon, clock, 0f);
        Assert.Greater(birds, 0, $"the {colony.kind.name}s fish at their ground at noon");
        Assert.AreEqual(0, probe.BirdsOver(Seed, ground, Noon, clock, 1f), "a storm keeps them ashore");
        Assert.AreEqual(schools + FishingLine.BirdsFishing, underBirds);

        float WaitAt(float water)
        {
            double waited = 0;
            for (long place = 0; place < 2000; place++)
            {
                var line = new FishingLine(place);
                var book = new ChanceBook(Seed);
                double began = 5000.0 + place * 3.1, now = began;
                Trail(line, book, ref now, 3600.0, 1.0, _ => water);
                waited += (line.Twitches > 0 ? book.Last.moment.began : now) - began;
            }
            return (float)(waited / 2000.0);
        }
        float oneSchool = WaitAt(1f), withBirds = WaitAt(1f + FishingLine.BirdsFishing);
        TestContext.Out?.WriteLine($"the {colony.kind.name}s' ground at noon: {birds} birds fishing, {schools} schools within {FishingLine.Reach} m; the wait for a twitch over one school {oneSchool:0} s, under birds {withBirds:0} s");
        Assert.Less(withBirds, 0.5f * oneSchool, "under fishing birds a line twitches more than twice as soon");
    }

    [Test]
    public void AboutAThirdOfTwitchesLandAFish()
    {
        int lines = 3000, fish = 0, bare = 0;
        for (long place = 0; place < lines; place++)
        {
            var line = new FishingLine(place);
            var book = new ChanceBook(Seed);
            double now = 200.0 + place * 1.3;
            var end = Trail(line, book, ref now, 3600.0, 0.5, _ => 1f);
            Assert.AreEqual(1, line.Twitches);
            Assert.GreaterOrEqual(book.Last.At - book.Last.moment.began, ChanceRule.Bite.lasts, "the float bobs 6 s before it is settled");
            var haul = line.HaulIn(book, now);
            if (end == ChanceEnd.Happened) Assert.AreEqual(LineHaul.Fish, haul);
            else Assert.AreEqual(LineHaul.BareHook, haul);
            if (haul == LineHaul.Fish) fish++;
            else bare++;
        }
        float rate = fish / (float)lines;
        TestContext.Out?.WriteLine($"{lines} twitches: {fish} fish ({rate:0.000}), {bare} bare hooks");
        Assert.AreEqual(1f / 3f, rate, 0.03f, "about one in three");
    }

    [Test]
    public void ABareHookTwitchesNoMoreUntilBaited()
    {
        var book = new ChanceBook(Seed);
        var line = new FishingLine(7);
        double now = 0.0;
        ChanceEnd end;
        do end = Trail(line, book, ref now, 3600.0, 0.5, _ => 3f);
        while (end == ChanceEnd.None);
        Assert.IsFalse(line.Baited);
        int twitches = line.Twitches;
        now += ChanceBook.Gap;
        Trail(line, book, ref now, 3600.0, 0.5, _ => 3f);
        Assert.AreEqual(twitches, line.Twitches, "bait gone or a fish on, the float lies still");
        Assert.AreEqual(end == ChanceEnd.Happened ? LineHaul.Fish : LineHaul.BareHook, line.HaulIn(book, now));
        Assert.AreEqual(LineHaul.BareHook, line.HaulIn(book, now), "the fish taken off, the hook is bare");
        line.Bait();
        Trail(line, book, ref now, 3600.0, 0.5, _ => 3f);
        Assert.AreEqual(twitches + 1, line.Twitches, "baited, it twitches again");

        var early = new FishingLine(8);
        var other = new ChanceBook(Seed);
        double t = 0.0;
        while (!early.Waiting(other)) Trail(early, other, ref t, 1.0, 0.5, _ => 3f);
        Assert.AreEqual(LineHaul.BareHook, early.HaulIn(other, t), "hauled in while it bobs, the bait is gone");
        Assert.IsFalse(other.IsWaiting);
    }

    [Test]
    public void TheSameOnTwoMachines()
    {
        int hostBites = 0, joinBites = 0;
        for (long place = 0; place < 300; place++)
        {
            var hostLine = new FishingLine(place);
            var hostBook = new ChanceBook(Seed);
            var joinLine = new FishingLine(place);
            var joinBook = new ChanceBook(Seed);
            double a = 100.0 + place, b = a;
            var hostEnd = Trail(hostLine, hostBook, ref a, 3600.0, 1.0 / 60.0, _ => 1.5f);
            var joinEnd = Trail(joinLine, joinBook, ref b, 3600.0, 1.0 / 23.0, _ => 1.5f);
            Assert.AreEqual(hostEnd, joinEnd, $"line {place}");
            Assert.AreEqual(hostBook.Last.moment.began, joinBook.Last.moment.began, $"line {place}: the twitch at the same moment");
            Assert.AreEqual(hostBook.Last.tick, joinBook.Last.tick, $"line {place}");
            if (hostEnd == ChanceEnd.Happened || hostEnd == ChanceEnd.Passed) hostBites++;
            if (joinEnd == ChanceEnd.Happened || joinEnd == ChanceEnd.Passed) joinBites++;
        }
        TestContext.Out?.WriteLine($"{hostBites} of 300 lines bit");
        Assert.That(hostBites, Is.GreaterThan(150), "most lines bite in an hour");
        Assert.AreEqual(hostBites, joinBites, "as many bites on the other machine");
    }

    [Test]
    public void ABigClockJumpNeverSettlesABiteUnseen()
    {
        int settled = 0, stale = 0;
        for (long place = 0; place < 2000; place++)
        {
            var book = new ChanceBook(Seed);
            var line = new FishingLine(place);
            double now = 1000.0 + place * 13.0;
            line.Step(book, now, 3f);
            if (book.IsWaiting) continue;
            now += 3600.0;
            var end = line.Step(book, now, 3f);
            if (end is ChanceEnd.Happened or ChanceEnd.Passed) settled++;
            if (book.IsWaiting && book.Waiting.began + ChanceBook.Seen <= now) stale++;
        }
        Assert.AreEqual(0, settled, "an hour's jump of the clock settles no bite the crew never saw twitch");
        Assert.AreEqual(0, stale, "a twitch begun on the jump is one the crew can still see");
    }
}
