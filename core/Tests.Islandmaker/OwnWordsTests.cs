// What the people of home, of the first landfall and of the nine cities say in their own words (#1567, OwnWords, SpokenLine, SpokenBook, CrewWatched, PeopleLines): no line of anybody's over two sentences or ninety letters, with a word of our world or of the screen, or one its voice never says; everybody with something for every hour in every weather; what the crew has done spoken of only when it has, and lately; nothing twice in an evening over a month of evenings; what is said once said once, and kept by the save; a word carried from one village to the other and its answer back; every machine making the same words.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class OwnWordsTests
{
    const int Longest = 90, FewestOfHome = 25, MostOfHome = 45, FewestHere = 3, Month = 30;
    static readonly TalkSettings S = TalkSettings.InPlay;
    static readonly string[] OurWorld = { "monday", "tuesday", "wednesday", "thursday", "friday", "saturday", "sunday", "january", "christmas", "okay", "ok", "minute hand", "kilometre", "kilometres", "engine", "electric", "phone", "photo", "plastic", "computer", "television", "car", "train", "plane", "movie", "coffee", "god", "hell", "english", "sir", "madam", "guys", "awesome", "robot", "battery", "police", "doctor", "school", "internet" };
    static readonly string[] TheScreens = { "press", "click", "button", "key", "keys", "mouse", "menu", "screen", "quest", "mission", "level", "points", "score", "inventory", "health", "player", "players", "game", "save", "load", "tutorial", "objective", "xp", "spawn", "controller", "map marker" };
    static readonly string[] HomeNever = { "late", "drowned", "luck" };
    static readonly string[] Carried = { "blue-mat", "blue-answer", "teeth", "teeth-answer", "red-strand", "strand-answer", "brother-song", "brother-answer", "crabs", "crabs-answer", "sail-word" };
    static readonly SpokenPart[] Parts = (SpokenPart[])System.Enum.GetValues(typeof(SpokenPart));
    static readonly TalkSign[] Signs = (TalkSign[])System.Enum.GetValues(typeof(TalkSign));

    static readonly Dictionary<int, List<Person>> homes = new();

    static List<Person> Home(int seed = 1)
    {
        lock (homes) return homes.TryGetValue(seed, out var p) ? p : homes[seed] = Townsfolk.Of(TalkTowns.Home(IslandPlan.Home(seed)));
    }

    static List<Person> NearVillage()
    {
        var t = TalkTests.Little("home");
        t.cast = PeopleLines.Near;
        t.place = 77;
        var ages = new[] { 0, 0, 2, 2, 0, 0, 2, 0, 1, 0, 0, 0 };
        var names = new[] { "Vaea", "Tovi", "Lise", "Pono", "Hano", "Meri", "Keo", "Ruma", "Isako", "Sina", "Fetu", "Maru" };
        t.calls = names;
        return names.Select((n, i) => new Person { town = t, index = i, name = n, home = t.homes[0], job = ages[i] == 2 ? Job.Child : Job.Grower, age = ages[i] == 2 ? AgeBand.Child : ages[i] == 1 ? AgeBand.Old : AgeBand.Grown }).ToList();
    }

    static List<Person> OfCity(string voice)
    {
        var t = TalkTests.Little(voice);
        t.people = 60;
        return Townsfolk.Of(t);
    }

    static IEnumerable<Person> Everybody() => Home().Concat(NearVillage()).Concat(CityVoices.All.Concat(CityVoices.Proposed).SelectMany(v => OfCity(v.id)));

    static SpokenWhen When(SpokenPart part, TalkSign sign, int evening = 10, bool after = false) => new() { part = part, sign = sign, evening = evening, after = after };

    static void Plain(string words, string who)
    {
        Assert.LessOrEqual(words.Length, Longest, $"{who}: \"{words}\"");
        Assert.IsFalse(words.Contains('{') || words.Contains('}') || words.Contains('|'), $"{who}: \"{words}\"");
        Assert.IsNotEmpty(words, who);
        foreach (var w in OurWorld.Concat(TheScreens)) Assert.IsFalse(TalkWords.HasWord(words, w), $"{who} says \"{w}\": \"{words}\"");
    }

    static int LongSentences(string words) => System.Text.RegularExpressions.Regex.Matches(words.Replace("...", ""), @"[.?!]+(\s|$)").Count;

    [Test]
    public void SentencesAreFewInEveryLine()
    {
        var long_ = new List<string>();
        foreach (var p in Everybody().GroupBy(p => OwnWords.KeyOf(p, new SpokenLine { words = "" })).Select(g => g.First()))
            foreach (var l in OwnWords.Of(p))
                if (LongSentences(OwnWords.Words(p, l)) > S.mostSentences) long_.Add($"{p.town.voice} {p.name}: {OwnWords.Words(p, l)}");
        Assert.IsEmpty(long_, $"{long_.Count} of more than two sentences:\n" + string.Join("\n", long_));
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(3)]
    public void EveryLineOfHomeIsShortAndOfThisWorldWithAnyWorldsNames(int seed)
    {
        foreach (var p in Home(seed))
            foreach (var l in OwnWords.Of(p))
            {
                Plain(OwnWords.Words(p, l), p.name);
                foreach (var w in HomeNever) Assert.IsFalse(TalkWords.HasWord(l.words, w), $"{p.name}: \"{l.words}\"");
            }
    }

    [Test]
    public void EveryLineOfTheLandfallAndTheCitiesIsShortAndOfThisWorld()
    {
        foreach (var p in NearVillage())
            foreach (var l in OwnWords.Of(p)) Plain(OwnWords.Words(p, l), p.name);
        foreach (var v in CityVoices.All.Concat(CityVoices.Proposed))
            foreach (var l in OwnWords.Read(v.says))
            {
                Plain(l.words, v.id);
                foreach (var w in v.never) Assert.IsFalse(TalkWords.HasWord(l.words, w), $"{v.id} never says \"{w}\": \"{l.words}\"");
            }
    }

    [Test]
    public void NoTwoOfAPlaceSayTheSame()
    {
        foreach (var all in new[] { Home(), NearVillage() })
        {
            var twice = all.SelectMany(p => OwnWords.Of(p).Where(l => !l.hello && l.words.Length > 12).Select(l => l.words)).GroupBy(w => w).Where(g => g.Count() > 1).Select(g => g.Key).ToList();
            Assert.IsEmpty(twice, string.Join("\n", twice));
        }
        foreach (var v in CityVoices.All.Concat(CityVoices.Proposed)) Assert.AreEqual(v.says.Length, v.says.Distinct().Count(), v.id);
    }

    [Test]
    public void EachOfHomeHasWhatTheyShould()
    {
        Assert.AreEqual(Settlement.HomeVillagePeople, PeopleLines.Count(PeopleLines.Home));
        Assert.AreEqual(Settlement.NearVillagePeople, PeopleLines.Count(PeopleLines.Near));
        foreach (var p in Home())
        {
            var lines = OwnWords.Of(p);
            Assert.That(lines.Count(l => !l.done.Any(CrewWatched.OfOne.Contains) && l.first is not (CrewLacks.Mast or CrewLacks.Sitting or CrewLacks.Night)), Is.InRange(FewestOfHome, MostOfHome), $"{p.name}, but for what is said of a parcel and in the first hour");
            Assert.AreEqual(3, lines.Count(l => l.often), $"{p.name}: three everybody knows");
            Assert.IsTrue(lines.Any(l => l.once), p.name);
            Assert.IsTrue(lines.Any(l => l.hello) && lines.Any(l => l.bye), p.name);
            Assert.IsTrue(lines.Any(l => l.signs.Contains(TalkSign.Rain) && l.signs.Count == 1), $"{p.name} in rain");
            Assert.IsTrue(lines.Any(l => l.signs.Count == 1 && (l.signs.Contains(TalkSign.WindRising) || l.signs.Contains(TalkSign.Storm))), $"{p.name} before a storm");
            Assert.IsTrue(lines.Any(l => l.after), $"{p.name} after one");
            Assert.IsTrue(lines.Any(l => l.parts.Contains(SpokenPart.Evening)), $"{p.name} at the fire");
            Assert.IsTrue(lines.Any(l => l.parts.Contains(SpokenPart.Work)), $"{p.name} by day");
            Assert.IsTrue(lines.Any(l => l.parts.Contains(SpokenPart.Night)), $"{p.name} half asleep");
            Assert.GreaterOrEqual(lines.SelectMany(l => l.done).Distinct().Count(d => CrewWatched.Deeds.Contains(d)), 4, $"{p.name} of what the crew has done");
        }
        foreach (var p in Home().Where(p => p.age == AgeBand.Child))
            foreach (var l in OwnWords.Of(p).Where(l => !l.once)) StringAssert.IsMatch("(^|\\W)[Nn]o(\\W|$)", l.words, $"children say no: {p.name}");
    }

    [Test]
    public void EverybodyHasSomethingForEveryHourInEveryWeather()
    {
        var book = new SpokenBook();
        foreach (var p in Everybody())
            foreach (var part in Parts)
                foreach (var sign in Signs)
                {
                    int n = OwnWords.Of(p).Count(l => !l.once && OwnWords.May(l, p, When(part, sign), book));
                    Assert.GreaterOrEqual(n, FewestHere, $"{p.town.voice} {p.name}, {p.age}, {part}, {sign}");
                }
    }

    [Test]
    public void EveryDeedSpokenOfIsOneTheGameCanTellOrAWordSomebodyGives()
    {
        var gives = PeopleOf().SelectMany(p => OwnWords.Of(p)).SelectMany(l => l.gives).ToHashSet();
        CollectionAssert.AreEquivalent(Carried, gives, "every word carried is given by somebody");
        var asked = PeopleOf().SelectMany(p => OwnWords.Of(p)).SelectMany(l => l.done).ToHashSet();
        foreach (var d in asked) Assert.IsTrue(CrewWatched.Deeds.Contains(d) || CrewWatched.BehindASwitch.Contains(d) || gives.Contains(d), d);
        foreach (var g in gives) CollectionAssert.Contains(asked, g, "every word given is answered");
        foreach (var d in CrewWatched.Deeds) Assert.GreaterOrEqual(Home().Concat(NearVillage()).Count(p => OwnWords.Of(p).Any(l => l.done.Contains(d))), 2, d);
    }

    [Test]
    public void AnOldOneOfTheNearVillageSpeaksOfTheLampsOnceByNightAndOnlyWhereThereAreSuchLamps()
    {
        var isako = NearVillage().Single(p => p.name == "Isako");
        var line = OwnWords.Of(isako).Single(l => l.done.Contains(CrewWatched.Lids));
        Assert.AreEqual("We had a lamp each, with lids. What we said with them is nobody's business.", line.words);
        var book = new SpokenBook();
        var dark = When(SpokenPart.Evening, TalkSign.Fair);
        Assert.IsFalse(OwnWords.May(line, isako, dark, book), "with no such lamps");
        book.DoneFirst(CrewWatched.Lids, dark.evening);
        Assert.IsFalse(OwnWords.May(line, isako, When(SpokenPart.Noon, TalkSign.Fair), book), "by day");
        Assert.AreSame(line, OwnWords.Pick(isako, dark, book));
        OwnWords.Said(isako, line, dark, book);
        Assert.IsFalse(OwnWords.May(line, isako, When(SpokenPart.Evening, TalkSign.Fair, 40), book), "never twice");
        Assert.AreEqual(1, NearVillage().Concat(Home()).Count(p => OwnWords.Of(p).Any(l => l.done.Contains(CrewWatched.Lids))));
    }

    [Test]
    public void ACityWrittenBeforeItsCodeHasFortyLinesForEveryWeatherAndWhoeverHasJustCome()
    {
        foreach (var (city, came) in new[] { ("peak", "basket"), ("hollow", "dark") })
        {
            var lines = OwnWords.Read(CityVoice.Of(city).says);
            Assert.GreaterOrEqual(lines.Length, 40, city);
            foreach (var sign in Signs.Where(s => s != TalkSign.Fair)) Assert.IsTrue(lines.Any(l => l.signs.Count == 1 && l.signs.Contains(sign)), $"{city} in {sign}");
            foreach (var part in new[] { SpokenPart.Noon, SpokenPart.Evening, SpokenPart.Night }) Assert.IsTrue(lines.Any(l => l.parts.Contains(part)), $"{city} at {part}");
            Assert.GreaterOrEqual(lines.Count(l => l.done.Contains(came)), 3, $"{city} to somebody who has just come");
            var crowd = OfCity(city).Where(p => p.age != AgeBand.Child).ToList();
            var book = new SpokenBook();
            book.Done(came, 10);
            var one = crowd.First();
            CollectionAssert.Contains(OwnWords.Pick(one, When(SpokenPart.Work, TalkSign.Fair), book).done, came, $"{city}: that comes first");
        }
    }

    static IEnumerable<Person> PeopleOf() => Home().Concat(NearVillage());

    [Test]
    public void WhatTheCrewDidIsSpokenOfOnlyWhenTheyDidItAndLately()
    {
        foreach (var p in PeopleOf())
            foreach (var l in OwnWords.Of(p).Where(l => l.done.Count > 0))
            {
                var now = When(l.parts.Count > 0 ? l.parts.First() : SpokenPart.Work, l.signs.Count > 0 ? l.signs.First() : TalkSign.Fair, 10, l.after);
                var book = new SpokenBook();
                Assert.IsFalse(OwnWords.May(l, p, now, book), $"{p.name}: {l.words}");
                foreach (var d in l.done) book.Done(OwnWords.DeedAt(p, d), 9);
                Assert.IsTrue(OwnWords.May(l, p, now, book), $"{p.name}: {l.words}");
                now.evening = 9 + OwnWords.FreshEvenings + 1;
                Assert.AreEqual(l.since, OwnWords.May(l, p, now, book), $"{p.name}, days on: {l.words}");
            }
    }

    [Test]
    public void AfterADeedItIsTheFirstThingTheySay()
    {
        var book = new SpokenBook();
        book.Done(CrewWatched.Back, 10);
        foreach (var p in Home().Where(p => OwnWords.Of(p).Any(l => l.done.Contains(CrewWatched.Back))))
        {
            var said = OwnWords.Pick(p, When(SpokenPart.Evening, TalkSign.Fair), book);
            CollectionAssert.Contains(said.done, CrewWatched.Back, p.name);
            OwnWords.Said(p, said, When(SpokenPart.Evening, TalkSign.Fair), book);
            Assert.IsEmpty(OwnWords.Pick(p, When(SpokenPart.Evening, TalkSign.Fair), book).done, $"{p.name}: and then of something else");
        }
    }

    [Test]
    public void NothingIsSaidTwiceInAnEveningAndWhatIsSaidOnceIsSaidOnce()
    {
        foreach (var all in new[] { Home(), NearVillage(), OfCity("cap") })
        {
            var book = new SpokenBook();
            var once = new HashSet<string>();
            for (int evening = 0; evening < Month; evening++)
            {
                var today = new HashSet<string>();
                int onceToday = 0;
                foreach (var part in Parts)
                    foreach (var p in all)
                    {
                        var now = When(part, Signs[evening % Signs.Length], evening);
                        book.Talked(OwnWords.KeyOf(p), evening);
                        for (int k = 0; k < S.ownLines; k++)
                        {
                            var l = OwnWords.Pick(p, now, book);
                            if (l == null) continue;
                            Assert.IsTrue(l.Fits(now), l.words);
                            string key = OwnWords.KeyOf(p, l);
                            Assert.IsTrue(today.Add(key), $"evening {evening}, {p.name} again: {l.words}");
                            if (l.once)
                            {
                                Assert.IsTrue(once.Add(key), l.words);
                                if (l.done.Count == 0) onceToday++;
                            }
                            OwnWords.Said(p, l, now, book);
                        }
                    }
                Assert.LessOrEqual(onceToday, 1, "one such in a whole place an evening");
            }
            if (all[0].town.cast != null) Assert.Greater(once.Count, 3, "and some are heard in a month");
        }
    }

    [Test]
    public void AStrangerIsNotToldWhatIsSaidOnce()
    {
        var book = new SpokenBook();
        for (int e = 0; e < Month; e++)
            foreach (var p in Home()) Assert.IsFalse(OwnWords.Pick(p, When(SpokenPart.Evening, TalkSign.Fair, e), book).once, p.name);
    }

    [Test]
    public void TheBookIsKeptByTheSaveAsText()
    {
        var book = new SpokenBook();
        var p = Home()[6];
        var now = When(SpokenPart.Evening, TalkSign.Fair);
        book.Done(CrewWatched.Back, 9);
        for (int e = 1; e < 5; e++) book.Talked(OwnWords.KeyOf(p), e);
        var once = OwnWords.Of(p).First(l => l.once && l.done.Count == 0);
        OwnWords.Said(p, once, now, book);
        var read = new SpokenBook();
        Assert.AreEqual(SpokenBook.ReadAs.Read, read.Take(book.Text()));
        Assert.AreEqual(book.Text(), read.Text());
        Assert.AreEqual(4, read.DaysTalked(OwnWords.KeyOf(p)));
        now.evening = 40;
        Assert.IsFalse(OwnWords.May(once, p, now, read), "still said once");
        Assert.AreEqual(SpokenBook.ReadAs.Empty, read.Take(""));
        Assert.AreEqual(SpokenBook.ReadAs.Newer, read.Take("spoken 99\n"));
        Assert.AreEqual(SpokenBook.ReadAs.WillNotRead, read.Take(book.Text() + "said nobody\n"));
        Assert.IsEmpty(read.Deeds, "a broken text leaves an empty book");
    }

    [Test]
    public void AWordIsCarriedFromOneVillageToTheOtherAndItsAnswerBack()
    {
        var book = new SpokenBook();
        Person vaea = NearVillage()[0], nek = Home()[5];
        Assert.IsFalse(OwnWords.Of(nek).Any(l => l.done.Contains("blue-mat") && OwnWords.May(l, nek, When(SpokenPart.Work, TalkSign.Fair), book)));
        OwnWords.Said(vaea, OwnWords.Of(vaea).First(l => l.gives.Contains("blue-mat")), When(SpokenPart.Work, TalkSign.Fair, 3), book);
        var told = OwnWords.Pick(nek, When(SpokenPart.Work, TalkSign.Fair, 9), book);
        CollectionAssert.Contains(told.done, "blue-mat", "days after, still to be said");
        OwnWords.Said(nek, told, When(SpokenPart.Work, TalkSign.Fair, 9), book);
        CollectionAssert.Contains(OwnWords.Pick(vaea, When(SpokenPart.Noon, TalkSign.Rain, 15), book).done, "blue-answer");
    }

    static CrewSeen Seen(bool home, bool boat = true, bool sail = true, bool storm = false, bool guest = false) => new() { anyHome = home, hasABoat = boat, hasASail = sail, inAStorm = storm, guest = guest };

    [Test]
    public void TheVillageSeesHowTheCrewCameHome()
    {
        static SpokenBook After(int days, params CrewSeen[] seen)
        {
            var book = new SpokenBook();
            CrewWatched.Step(book, Seen(true), 0);
            Assert.IsEmpty(book.Deeds);
            for (int k = 0; k < seen.Length; k++) CrewWatched.Step(book, seen[k], k == seen.Length - 1 ? days : 0);
            return book;
        }
        CollectionAssert.AreEquivalent(new string[0], After(1, Seen(false), Seen(true)).Deeds, "out for a day is nothing");
        CollectionAssert.AreEquivalent(new[] { CrewWatched.Back }, After(2, Seen(false), Seen(true)).Deeds);
        CollectionAssert.AreEquivalent(new[] { CrewWatched.NoSail }, After(0, Seen(false), Seen(true, sail: false)).Deeds);
        CollectionAssert.AreEquivalent(new[] { CrewWatched.Swam }, After(0, Seen(false), Seen(false, boat: false, sail: false), Seen(true, boat: false, sail: false)).Deeds);
        CollectionAssert.AreEquivalent(new[] { CrewWatched.Rode, CrewWatched.Guest }, After(0, Seen(false), Seen(false, storm: true), Seen(true, guest: true)).Deeds);
        var there = new SpokenBook();
        CrewWatched.Step(there, Seen(false, sail: false), 0, PeopleLines.Near);
        CrewWatched.Step(there, new CrewSeen { anyHome = true, hasABoat = true, noMast = true, landedNear = true }, 2, PeopleLines.Near);
        Assert.IsFalse(there.Has(CrewWatched.Back) || there.Has(CrewWatched.NoSail), "home knows nothing of who came to the other village");
        Assert.IsTrue(there.Has(CrewWatched.Near) && there.Has(CrewWatched.At(PeopleLines.Near, CrewWatched.Back)) && there.Has(CrewWatched.At(PeopleLines.Near, CrewWatched.NoSail)));
        CollectionAssert.AreEquivalent(new string[0], After(1, Seen(false, sail: false), Seen(true, sail: false)).Deeds, "she had no sail when they left");
        var first = new SpokenBook();
        CrewWatched.Step(first, new CrewSeen { anyHome = true, hut = true }, 4);
        CrewWatched.Step(first, new CrewSeen { anyHome = true, hut = true }, 9);
        Assert.AreEqual(4, first.DoneOn(CrewWatched.Hut), "a hut is new once");
    }

    [Test]
    public void TheOneWhoCountsSaysOfALampWhoseItIs()
    {
        var she = Home().Single(p => OwnWords.Of(p).Any(l => l.words.StartsWith("That lamp on your pole is ours")));
        string[] Says(bool found, SpokenPart part)
        {
            var book = new SpokenBook();
            CrewWatched.Step(book, new CrewSeen { anyHome = true, hasABoat = true, hasASail = true, lamp = true, lampFound = found }, 1);
            return OwnWords.Of(she).Where(l => l.done.Count > 0 && OwnWords.May(l, she, When(part, TalkSign.Fair, 1), book)).Select(l => l.words).ToArray();
        }
        Assert.That(Says(false, SpokenPart.Evening).Single(), Does.StartWith("That lamp on your pole is ours"));
        Assert.That(Says(true, SpokenPart.Evening).Single(), Does.StartWith("Whose was that lamp?"));
        Assert.IsEmpty(Says(true, SpokenPart.Work), "she trims it in the evening, not at the dock by day");
    }

    [Test]
    public void InATalkTheySayTheirOwnAndAnyMachineMakesTheSameWords()
    {
        var folk = new Folk(TalkTowns.Home(IslandPlan.Home(1)));
        var there = new Folk(TalkTowns.Home(IslandPlan.Home(1)));
        var round = new TalkRound(folk) { book = new SpokenBook() };
        var stands = folk.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = p.age == AgeBand.Child ? TalkMood.Child : TalkMood.Free, part = -1 }).ToArray();
        double now = 100.0;
        foreach (int who in new[] { 0, 7, 12 })
        {
            var h = new Hearer { id = 0, at = stands[who].at + new Vector2(0f, 3f), facing = Vector2.down, waving = true };
            var sent = new List<TalkSent>();
            for (double until = now + 30.0; now < until; now += 0.2) sent.AddRange(round.Step(now, stands, new[] { h }));
            h.waving = false;
            for (double until = now + 10.0; now < until; now += 0.2) sent.AddRange(round.Step(now, stands, new[] { h }));
            var own = sent.Where(s => s.kind == (int)TalkKind.Own).ToList();
            Assert.That(own.Count, Is.InRange(1, S.ownLines), folk.people[who].name);
            Assert.AreEqual(own.Count, own.Select(s => s.about).Distinct().Count());
            foreach (var s in sent.Where(s => s.IsLine))
            {
                Assert.IsNotEmpty(s.Said(folk, stands[who].at, S).ToString());
                Assert.AreEqual(s.Said(folk, stands[who].at, S).ToString(), s.Said(there, stands[who].at, S).ToString());
            }
        }
    }
}
