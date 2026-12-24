using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// What is made of the old song from what is seen of the crew (SongKeeping), step by step as play asks it: the shipwright's line heard through at dusk and not by day or by half; a far singer who sits by the gangway, comes when their bundle is carried aboard and not before, and sings alone at the fire the first night; once an evening, broken off by rain and sung again; a raised hand answered in turn; a crew that sails without them loses nothing; two machines told the same text have the same of everything, and a save at every step goes on; and the study's own crew of world 5, played through these rules, has the study's eight evenings.
public class SongKeepingTests
{
    const int Yard = 11, Second = 12, Third = 13, Fourth = 14, Fifth = 15;
    const double Day = 1200.0;

    public sealed class Played
    {
        public readonly List<SongKeeper> keepers;
        public SongKeeping keeping;
        public SongSeen seen;
        public readonly List<string> log = new();
        readonly System.Func<int, int, float> metres;

        public Played(IEnumerable<(int, float)> cities, System.Func<int, int, float> metres)
        {
            keepers = SongPieces.Of(cities);
            this.metres = metres;
            keeping = new SongKeeping(new SongTold(new SongStory(keepers)), metres);
            seen = new SongSeen { quay = -1, raisedTo = -1, listener = 0, atTheFire = 23, hour = 12f };
        }

        public SongStory Story => keeping.Story;

        public void Until(float hour, bool saves = false)
        {
            if (hour < seen.hour) { seen.day++; seen.evening++; seen.world += (24f - seen.hour) / 24.0 * Day; seen.hour = 0f; }
            while (seen.hour < hour)
            {
                seen.hour += 0.2f / (float)Day * 24f;
                seen.world += 0.2;
                Step();
            }
            if (saves) Saved();
        }

        public void Step()
        {
            if (!keeping.Step(seen)) return;
            Assert.IsTrue(SongTold.TryRead(keeping.told.Text(), keepers, out var other));
            Assert.AreEqual(keeping.told.Text(), other.Text(), "a friend's machine has the same");
        }

        public void Saved()
        {
            Assert.IsTrue(SongStory.TryRead(Story.Text(), keepers, out var story));
            keeping = new SongKeeping(new SongTold(story), metres);
            Step();
        }

        public void AtSea()
        {
            (seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.quay, seen.inEar, seen.atTheDoor) = (false, false, true, -1, false, false);
            Step();
        }

        public void AtHome()
        {
            (seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.quay, seen.bundle) = (true, true, false, -1, BundleIs.Nowhere);
            Step();
        }

        public void OnTheQuayOf(int place, bool inEar = true)
        {
            (seen.ashoreAtHome, seen.byTheVillage, seen.farFromHome, seen.quay, seen.inEar, seen.bundle) = (false, false, true, place, inEar, BundleIs.Nowhere);
            Step();
        }

        public void Brings(int place)
        {
            OnTheQuayOf(place);
            Until(18.9f);
            Assert.AreEqual(place, Story.Waits);
            seen.bundle = BundleIs.OnTheQuay;
            Until(19f);
            seen.bundle = BundleIs.InAHand;
            Until(19.1f);
            Assert.AreEqual(place, Story.Waits, "in a hand is not aboard");
            seen.bundle = BundleIs.Aboard;
            Until(19.2f);
            CollectionAssert.Contains(Story.Heard.Aboard.Values, place);
        }

        public string Evening()
        {
            FireSong sung = null;
            while (seen.hour < 21.5f)
            {
                Until(seen.hour + 0.02f);
                sung ??= keeping.told.fire;
            }
            return sung == null ? "nothing" : string.Concat(sung.lines.Select(l => !l.sung ? "_" : l.alone ? "a" : "x"));
        }
    }

    static Played Little() => new(new[] { (Yard, 21000f), (Second, 52000f), (Third, 80000f), (Fourth, 95000f), (Fifth, 111000f) }, (a, b) => System.Math.Abs(a - b) * 10000f);

    [Test]
    public void TheYardsLineIsLearnedByHearingItThroughAtDusk()
    {
        var p = Little();
        p.OnTheQuayOf(Yard);
        p.Until(17.3f);
        Assert.AreEqual(0, p.Story.Heard.Known, "nobody sings by day");
        p.Until(17.6f);
        Assert.AreEqual(SingerDoes.SingsOnTheQuay, p.keeping.told.moments[Yard].does);
        p.seen.inEar = false;
        p.Until(17.65f);
        p.seen.inEar = true;
        p.Until(17.8f);
        Assert.AreEqual(0, p.Story.Heard.Known, "half of it is not it");
        p.Until(19f, true);
        Assert.IsTrue(p.Story.Heard.Knows(SongPieces.SailLine));
        Assert.AreEqual(SongStory.Nobody, p.Story.Waits);
    }

    [Test]
    public void TheFirstEveningTheVillageSingsItsOwnLineAndStopsAtTheNext()
    {
        var p = Little();
        p.Until(12f);
        p.AtHome();
        Assert.AreEqual("x_", p.Evening());
        Assert.AreEqual(0, p.Story.Heard.Known, "the shipwright is still to be heard, and names the next city");
        Assert.AreEqual(SongPieces.LineOf(p.Story.keepers, Yard), SongPieces.VillageLine);
        p.Until(12f);
        Assert.AreEqual("x_", p.Evening(), "and every evening until somebody has come");
    }

    [Test]
    public void ASingerComesWithTheirBundleAndSingsAloneTheFirstNight()
    {
        var p = Little();
        p.OnTheQuayOf(Yard);
        p.Until(19f);
        var next = p.keeping.told.said[Yard];
        Assert.AreEqual((SingerSays.Next, Second), (next.says, next.about), "the shipwright names the nearest city that has more of it");
        p.AtSea();
        p.Brings(Second);
        Assert.AreEqual((SingerSays.Next, Third), (p.keeping.told.said[Second].says, p.keeping.told.said[Second].about));
        p.AtSea();
        p.Until(12f, true);
        p.AtHome();
        Assert.AreEqual(SingerDoes.ComesAshore, p.keeping.told.moments[Second].does);
        Assert.AreEqual("__xa", p.Evening());
        Assert.AreEqual(SingerSays.AtTheFire, p.keeping.told.said[Second].says);
        p.Until(12f);
        Assert.AreEqual("__xx", p.Evening(), "and with everybody the next");
    }

    [Test]
    public void RainBreaksItOffAndItIsSungAgainThatEveningButOnlyOnceThrough()
    {
        var p = Little();
        p.OnTheQuayOf(Yard);
        p.Until(19f);
        p.AtSea();
        p.Until(12f);
        p.AtHome();
        p.Until(18.9f);
        Assert.IsNotNull(p.keeping.told.fire);
        p.seen.wet = true;
        p.Step();
        Assert.IsNull(p.keeping.told.fire);
        p.seen.wet = false;
        p.Step();
        Assert.IsNotNull(p.keeping.told.fire, "it has not been sung through");
        p.Until(20.1f);
        Assert.IsNull(p.keeping.told.fire);
        p.seen.hour = 19f;
        p.Step();
        Assert.IsNull(p.keeping.told.fire, "once an evening");
        p.Until(12f);
        p.seen.atTheFire = 5;
        Assert.AreEqual("nothing", p.Evening(), "not with nobody there");
    }

    [Test]
    public void ACrewThatSailsWithoutThemFindsThemTheNextEvening()
    {
        var p = Little();
        p.OnTheQuayOf(Second);
        p.Until(19f);
        Assert.AreEqual(Second, p.Story.Waits);
        p.AtSea();
        Assert.AreEqual(SongStory.Nobody, p.Story.Waits);
        p.Until(12f, true);
        p.Brings(Second);
        p.seen.bundle = BundleIs.OnTheQuay;
        p.Step();
        Assert.AreEqual(Second, p.Story.Waits, "set ashore again they sit down on it again");
        p.seen.bundle = BundleIs.Aboard;
        p.Until(19.4f, true);
        p.AtSea();
        CollectionAssert.Contains(p.Story.Heard.Aboard.Values, Second);
    }

    [Test]
    public void ARaisedHandIsAnsweredInTurnAndNobodyNamesACityOnceItIsWhole()
    {
        var p = Little();
        p.OnTheQuayOf(Second, false);
        var got = new List<SingerSays>();
        SingerSays Raise(int place)
        {
            p.seen.raisedTo = place;
            p.Step();
            p.seen.raisedTo = -1;
            p.seen.world += 60.0;
            return p.keeping.told.said[place].says;
        }
        Assert.AreEqual(SingerSays.Market, Raise(Second));
        p.Brings(Second);
        p.AtSea();
        for (int k = 0; k < 4; k++) got.Add(Raise(Second));
        CollectionAssert.IsSubsetOf(new[] { SingerSays.Aboard, SingerSays.WayThere, SingerSays.Called }, got);
        foreach (int place in new[] { Yard, Third, Fifth })
        {
            p.Story.HeardThrough(place);
            p.Story.BundleAboard(place);
        }
        p.AtHome();
        Assert.IsTrue(p.Story.Heard.Whole);
        for (int k = 0; k < 6; k++)
            foreach (int place in new[] { Yard, Second, Fifth }) Assert.IsFalse(Raise(place) is SingerSays.Next or SingerSays.WayThere);
    }

    [Test]
    public void TheStudysCrewOfWorldFiveHasTheStudysEightEvenings()
    {
        var cities = SongCities.Of(5);
        var p = new Played(cities.Select(c => (c.place, c.FromHome)), (a, b) => SongCities.Between(cities, a, b));
        int Named(string name) => cities.Find(c => c.name == name).place;
        string Next(string from) => cities.Find(c => c.place == p.keeping.NextFrom(Named(from))).name;
        string ToldAtTheFire(string by)
        {
            var words = p.keeping.told.said[Named(by)];
            Assert.AreEqual(SingerSays.AtTheFire, words.says);
            return cities.Find(c => c.place == words.about).name;
        }

        p.OnTheQuayOf(Named("Sagorith"));
        p.Until(19f, true);
        Assert.AreEqual("Kes", Next("Sagorith"), "evening 1: the shipwright sings a line and names Kes");
        p.AtSea();
        p.Brings(Named("Kes"));
        p.AtSea();
        p.Until(10f, true);
        p.AtHome();
        Assert.AreEqual("__xa", p.Evening(), "evening 2: the fire sings two lines and stops");
        Assert.AreEqual("Topath", ToldAtTheFire("Kes"), "whoever has come names the next from where they now live");
        p.AtSea();
        p.Brings(Named("Topath"));
        p.AtSea();
        p.Until(10f, true);
        p.AtHome();
        Assert.AreEqual("_axx", p.Evening(), "evening 3: the third line; the fire still stops");
        Assert.AreEqual("Kar", ToldAtTheFire("Topath"));
        p.AtSea();
        p.seen.atTheDoor = true;
        p.Until(12f, true);
        p.seen.atTheDoor = false;
        Assert.IsTrue(p.Story.SeenTheDoor, "evening 4: they land on an empty island with an arch in it");
        Assert.IsFalse(p.Story.Heard.SaysWhereToSail);
        p.AtSea();
        p.Brings(Named("Kar"));
        p.AtSea();
        p.Until(10f, true);
        p.AtHome();
        Assert.IsTrue(p.Story.Heard.SaysWhereToSail);
        Assert.AreEqual(0.0, p.Story.StormGivenAt);
        Assert.AreEqual("axxx", p.Evening(), "evening 6: the song is sung to its end");
        Assert.Greater(p.Story.StormGivenAt, 0.0, "that night the swell comes in with no wind behind it");
        Assert.AreEqual(-1, p.keeping.NextFrom(Named("Kar")));
        Assert.AreEqual(-1, p.keeping.told.said[Named("Kar")].about);
        Assert.AreEqual(3, p.Story.HomeOn.Count);
        Assert.IsTrue(p.Story.SingsAt(Named("Sane")) == false, "one city still unseen, and nothing owed there");
    }
}
