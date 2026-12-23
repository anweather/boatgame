// The five singers of world 5 as living bodies wherever the old song's story has them (SingersAlive, SongKeeping, SongWay): standing on their quay by day, sitting and singing with a moving mouth at dusk, walking to the gangway and sitting there, over the side after their bundle and on it while the boat turns, and at home by the fire with everybody; two machines handed the same text have them in the same place at every step, one of them told only now; the shipwright of the nearest city stays and goes on singing; what they say names the next city truly, a bearing by the sun within a sixteenth of the circle and the days within one of the ship's own, in every one of twenty worlds.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SingersAliveTests
{
    const int World5 = 5, Day = 3;

    static HomeVillageAlive home;
    static PeopleRows rows;
    static Dictionary<string, PersonFrame> frames;
    static List<SongCity> cities;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        frames = PersonFrame.Read(File.ReadAllText(People("bodies.txt")));
        home = HomeVillageAlive.Of(IslandPlan.Home(World5), rows, frames, Day);
        cities = SongCities.Of(World5);
    }

    static SingersAlive Machine() => new(home, cities, rows, frames, World5);

    static List<SongKeeper> Keepers => SongPieces.Of(cities.Select(c => (c.place, c.FromHome)));

    static readonly SingerStand Quay = new() { seat = new Vector3(500f, 1.2f, 800f), seatTurn = 90f, gangway = new Vector3(505f, 1.2f, 803f), gangwayTurn = 90f };

    static double World_(float hour) => Day * 1200.0 + home.SecondsAt(hour);

    [Test]
    public void FromTheQuayToTheFireTwoMachinesHaveThemInTheSamePlace()
    {
        var keeping = new SongKeeping(new SongTold(new SongStory(Keepers)), (a, b) => SongCities.Between(cities, a, b));
        SingersAlive one = Machine(), other = Machine();
        int hulks = cities.FindIndex(c => c.kind == "hulks"), place = cities[hulks].place;
        var seen = new SongSeen { quay = place, inEar = true, raisedTo = -1, atTheFire = 23, day = Day, evening = Day, farFromHome = true };
        var did = new List<string>();
        LiveNow last = default;
        float deckTurn = 0f;
        for (float hour = 16.5f; hour < 20.5f; hour += 0.004f)
        {
            double world = World_(hour);
            (seen.world, seen.hour) = (world, hour);
            if (hour > 18.3f) seen.bundle = BundleIs.Aboard;
            else if (keeping.Story.Waits == place) seen.bundle = BundleIs.OnTheQuay;
            if (hour > 18.7f) (seen.quay, seen.inEar, seen.farFromHome, seen.ashoreAtHome, seen.byTheVillage) = (-1, false, false, true, true);
            keeping.Step(seen);
            Assert.IsTrue(SongTold.TryRead(keeping.told.Text(), Keepers, out var told));
            deckTurn += 0.3f;
            var deck = new SingerDeck { there = true, top = new Vector3(508f, 1.1f + 0.2f * Mathf.Sin(hour * 90f), 803f), turn = deckTurn };
            float t = home.SecondsAt(hour);
            foreach (var m in new[] { one, other })
            {
                m.DayBegan = _ => world - t;
                m.Settles(m == one ? keeping.told : told, Day, null, _ => null);
            }
            LiveNow a = one.Now(hulks, t, world, hour, keeping.told, hour > 18.7f ? null : Quay, deck, null), b = other.Now(hulks, t, world, hour, told, hour > 18.7f ? null : Quay, deck, null);
            Assert.AreEqual((a.seen, a.at, a.turn, a.act, a.share), (b.seen, b.at, b.turn, b.act, b.share), $"at {hour:0.00}");
            Assert.AreEqual(one.Voice(hulks, t, world, hour, keeping.told), other.Voice(hulks, t, world, hour, told));
            Assert.IsTrue(a.seen, $"at {hour:0.00}");
            string doing = keeping.Story.LivesAtHome(place) ? "at home" : keeping.Story.Heard.Aboard.Count > 0 ? "aboard" : keeping.Story.Waits == place ? "by the gangway" : one.Voice(hulks, t, world, hour, keeping.told) > 0.2f ? "sings" : QuaySong.At(hour) ? "sits" : "stands";
            if (did.Count == 0 || did[did.Count - 1] != doing && !did.Contains(doing)) did.Add(doing);
            if (last.seen && doing != "at home" && a.share >= 1f) Assert.Less((a.at - last.at).magnitude, 0.7f, $"no jump at {hour:0.00}, {doing}");
            last = doing == "at home" ? default : a;
        }
        TestContext.Out?.WriteLine(string.Join(", then ", did));
        CollectionAssert.AreEqual(new[] { "stands", "sits", "sings", "by the gangway", "aboard", "at home" }, did);
        Assert.AreEqual("fire", one.life.people[hulks].StayAt(home.SecondsAt(20.3f)).post.place);
    }

    [Test]
    public void TheShipwrightStaysAndGoesOnSinging()
    {
        var keeping = new SongKeeping(new SongTold(new SongStory(Keepers)), (a, b) => SongCities.Between(cities, a, b));
        var machine = Machine();
        var seen = new SongSeen { quay = cities[0].place, inEar = true, raisedTo = -1, farFromHome = true };
        float loudest = 0f;
        for (float hour = 17.5f; hour < 20f; hour += 0.01f)
        {
            (seen.world, seen.hour) = (World_(hour), hour);
            keeping.Step(seen);
            var n = machine.Now(0, home.SecondsAt(hour), seen.world, hour, keeping.told, Quay, default, null);
            Assert.IsTrue(n.seen);
            Assert.AreEqual("scraping a hull", n.act.name);
            if (hour > 19f) loudest = Mathf.Max(loudest, machine.Voice(0, home.SecondsAt(hour), seen.world, hour, keeping.told) ?? 0f);
        }
        Assert.IsTrue(keeping.Story.Heard.Knows(SongPieces.SailLine));
        Assert.Greater(loudest, 0.3f, "with the line long learned");
    }

    static float Bearing(string words)
    {
        var all = new[] { "away from the noon sun", "left of the sunrise", "into the sunrise", "right of the sunrise", "toward the noon sun", "left of the sunset", "into the sunset", "right of the sunset" };
        int k = System.Array.FindIndex(all, words.Contains);
        Assert.GreaterOrEqual(k, 0, words);
        return k * 45f;
    }

    [Test]
    [Category("Long")]
    public void EveryCitysLineSaidNamesACityThatKeepsAWantedLineAndTheWayIsTrue()
    {
        var worlds = Enumerable.Range(1, 20).AsParallel().AsOrdered().Select(seed => (seed, cities: SongCities.Of(seed))).ToList();
        foreach (var (seed, five) in worlds)
        {
            var keepers = SongPieces.Of(five.Select(c => (c.place, c.FromHome)));
            var story = new SongStory(keepers);
            for (int at = five[0].place; at >= 0;)
            {
                story.HeardThrough(at);
                story.BundleAboard(at);
                int next = story.Heard.Next(at, (a, b) => SongCities.Between(five, a, b));
                var city = five.Find(c => c.place == at);
                var lines = SongWay.Lines(Singers.Of(city.kind), new SingerWords(at, 0, SingerSays.Next, next, 0.0), city.centre, five, 24, default, n => n, TalkSettings.InPlay);
                if (next < 0)
                {
                    Assert.IsEmpty(lines, "with the whole song nobody names a city");
                    break;
                }
                var to = five.Find(c => c.place == next);
                var off = World.Offset(city.centre, to.centre);
                Assert.AreEqual(2, lines.Count);
                foreach (var l in lines) StringAssert.Contains(to.name, l);
                foreach (var l in lines) Assert.LessOrEqual(TalkWords.Sentences(l), 3, l);
                float bearing = Mathf.Atan2(off.x, off.y) * Mathf.Rad2Deg;
                Assert.LessOrEqual(Mathf.Abs(Mathf.DeltaAngle(Bearing(lines[1].ToLowerInvariant()), bearing)), 22.6f, lines[1]);
                double days = off.magnitude / ShipsMetresASecond / 1200.0;
                Assert.LessOrEqual(System.Math.Abs(days - Directions.Days(off.magnitude / 1000f, TalkSettings.InPlay)), 1.0, $"{lines[1]}: she takes {days:0.0}");
                if (seed == World5) TestContext.Out?.WriteLine($"{Singers.Of(city.kind).name}, at {city.name}: {string.Join(" / ", lines)}  ({off.magnitude / 1000f:0} km, she takes {days:0.0} days)");
                at = next;
            }
            Assert.IsTrue(story.Heard.Aboard.Count == 3, $"world {seed}");
        }
    }

    static readonly float ShipsMetresASecond = MeanOfHerSpeeds();

    static float MeanOfHerSpeeds()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "docs", "research"))) d = d.Parent;
        var rows = File.ReadAllLines(Path.Combine(d.FullName, "docs", "research", "ship-to-the-door", "ship-speeds.txt")).Where(l => l.StartsWith("the ship|")).ToArray();
        return rows.SelectMany(l => l.Split('|')[2].Split(' ')).Average(v => float.Parse(v, System.Globalization.CultureInfo.InvariantCulture)) * 0.5144f;
    }
}
