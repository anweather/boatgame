// What home says in the first hour (-first-hour: FirstHour, TalkRound.saysHowTimePasses, Talker.how): every grown one has words for the new mast, for sitting down on far water and for the night, said at no other time; a crew bound over the water hears once that it should sit, one that is about by night hears once that it should lie down, nobody hears either before anybody has talked, and with the switch off nobody ever does.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FirstHourTests
{
    static readonly TalkSettings S = TalkSettings.InPlay;
    static Folk home;

    TalkRound round;
    TalkStand[] stands;
    double now;

    static int[] Grown => home.people.Where(p => p.age != AgeBand.Child).Select(p => p.index).ToArray();

    [OneTimeSetUp]
    public void Home() => home = new Folk(TalkTowns.Home(IslandPlan.Home(1)));

    [SetUp]
    public void Stood()
    {
        var book = new SpokenBook();
        book.Talked(OwnWords.KeyOf(home.people[Grown[0]]), 0);
        round = new TalkRound(home) { book = book, saysHowTimePasses = true };
        stands = home.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = p.age == AgeBand.Child ? TalkMood.Child : TalkMood.Free, part = -1 }).ToArray();
        stands[Grown[2]].at = new Vector2(0f, 4f);
        At(12f);
    }

    void At(float hour) => now = S.TimeOf(1.0, hour);

    List<string> Hears(double seconds, bool up = false)
    {
        var said = new List<string>();
        for (double until = now + seconds; now < until; now += 0.2)
            foreach (var s in round.Step(now, stands, new[] { new Hearer { id = 0, facing = up ? Vector2.up : Vector2.down, waving = up } }))
                if (s.kind == (int)TalkKind.First) said.Add(s.Said(home, stands[s.person].at, S).words);
        return said;
    }

    [Test]
    public void EveryGrownOneHasWordsForAllThreeAndSaysThemAtNoOtherTime()
    {
        foreach (var p in home.people)
            foreach (var (lacks, words) in new[] { (CrewLacks.Mast, new[] { "sand", "dock" }), (CrewLacks.Sitting, new[] { "sit" }), (CrewLacks.Night, new[] { "lie", "fire", "morning" }) })
            {
                var line = OwnWords.First(p, lacks);
                Assert.AreEqual(p.age == AgeBand.Child, line == null, $"{p.name}, {lacks}");
                if (line == null) continue;
                foreach (string word in words) StringAssert.Contains(word, line.words.ToLowerInvariant(), p.name);
                foreach (SpokenPart part in System.Enum.GetValues(typeof(SpokenPart)))
                    Assert.IsFalse(OwnWords.May(line, p, new SpokenWhen { part = part }, new SpokenBook()), line.words);
            }
    }

    [Test]
    public void ACrewBoundOverTheWaterHearsOnceThatItShouldSit()
    {
        Assert.IsEmpty(Hears(20.0), "nobody is bound anywhere");
        round.Tells(-1, 0, TalkKind.First);
        var said = Hears(30.0);
        Assert.AreEqual(1, said.Count);
        Assert.IsTrue(said[0].ToLowerInvariant().Contains("sit"), said[0]);
        round.Tells(-1, 0, TalkKind.First);
        Assert.IsEmpty(Hears(30.0), "once a game");
        var kept = new SpokenBook();
        kept.Take(round.book.Text());
        round = new TalkRound(home) { book = kept, saysHowTimePasses = true };
        round.Tells(-1, 0, TalkKind.First);
        Assert.IsEmpty(Hears(30.0), "nor after a load");
    }

    [Test]
    public void AGameSavedBetweenTakingTheJobAndHearingOfItStillHearsIt()
    {
        round.Tells(-1, 3, TalkKind.First);
        var kept = new SpokenBook();
        kept.Take(round.book.Text());
        round = new TalkRound(home) { book = kept, saysHowTimePasses = true };
        var said = Hears(30.0);
        Assert.AreEqual(1, said.Count);
        StringAssert.Contains("sit", said[0].ToLowerInvariant());
        Assert.IsEmpty(Hears(30.0), "once");
    }

    [Test]
    public void AShoreOwedForTheFirstJobIsToldAfterALoadToo()
    {
        KnownHere.From = _ => new ShoreTold { number = 7 };
        try
        {
            round.Tells(-1, 3, TalkKind.Shore);
            var kept = new SpokenBook();
            kept.Take(round.book.Text());
            round = new TalkRound(home) { book = kept };
            int told = 0;
            for (double until = now + 60.0; now < until; now += 0.2)
                foreach (var s in round.Step(now, stands, new[] { new Hearer { id = 0, facing = Vector2.down } }))
                    if (s.kind == (int)TalkKind.Shore) told++;
            Assert.AreEqual(1, told);
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test]
    public void ByNightTheyHearOfTheMorningAndOfTheSeaAfterIt()
    {
        At(21f);
        round.Tells(-1, 0, TalkKind.First);
        var said = Hears(40.0);
        Assert.AreEqual(2, said.Count, string.Join(" / ", said));
        StringAssert.Contains("morning", said[0]);
        StringAssert.Contains("sit", said[1].ToLowerInvariant());
    }

    [Test]
    public void NobodyIsToldBeforeAnybodyHasTalkedNorWithTheSwitchOff()
    {
        round.book = new SpokenBook();
        round.meetsFirst = false;
        round.Tells(-1, 0, TalkKind.First);
        Assert.IsEmpty(Hears(20.0));
        Stood();
        round.saysHowTimePasses = false;
        At(21f);
        round.Tells(-1, 0, TalkKind.First);
        Assert.IsEmpty(Hears(20.0));
    }

    [Test]
    public void AHeldHandIsToldInTheSameTalkAndOnlyOnce()
    {
        At(21f);
        Assert.AreEqual(1, Hears(60.0, true).Count(w => w.Contains("morning")));
    }

    [Test]
    public void TheMastComesFirstAndNobodyAsksForACanoe()
    {
        Assert.AreEqual(CrewLacks.Mast, FirstHour.AtTheDock(true, CrewLacks.Wood, false));
        Assert.AreEqual(CrewLacks.Nothing, FirstHour.AtTheDock(false, CrewLacks.Wood, false));
        Assert.AreEqual(CrewLacks.Resin, FirstHour.AtTheDock(false, CrewLacks.Resin, true), "one who has brought logs is told what is next");
    }
}
