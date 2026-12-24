using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;

// The nine who might come home with a crew (Singers): each kind of city has one, no two alike in name, trade, body or what they bring; everything they say is one or two short sentences in their own city's voice, never a word that city never says, and nobody explains: not the song, not the thing, not what is to come; at home they have a line for every hour and for fog, rain and wind where it is theirs; the sheet of the nine is printed.
public class SingersTests
{
    const int MostWords = 24;

    static readonly string[] NobodySays = { "song", "verse", "missing", "lacking", "you need", "goal", "quest", "find", "the door", "island", "in case", "useful", "for the new", "new home", "voyage", "storm" };

    static IEnumerable<string> Said(CitySinger s) => new[] { s.market, s.asks, s.called, s.waits, s.stays, Singers.FireWords(s, 24), Singers.NextWords(s, "Kes") }.Concat(s.aboard).Concat(s.home.Select((l, k) => SpokenLine.Read(l, k).words));

    [Test]
    public void EveryKindOfCityHasOneAndNoTwoAreAlike()
    {
        Assert.AreEqual(CityVoices.All.Select(v => v.plan).OrderBy(x => x), Singers.All.Select(s => s.kind).OrderBy(x => x));
        foreach (var of in new System.Func<CitySinger, object>[] { s => s.name, s => s.trade, s => s.brings, s => s.body, s => s.thing, s => s.upper })
            Assert.AreEqual(Singers.All.Length, Singers.All.Select(of).Distinct().Count());
        foreach (var s in Singers.All) Assert.IsNotNull(s.Voice, s.kind);
    }

    [Test]
    public void TheySpeakShortlyInTheirOwnCitysVoiceAndExplainNothing()
    {
        foreach (var s in Singers.All)
            foreach (var words in Said(s))
            {
                TestContext.Out?.WriteLine($"{s.name}, {s.kind}: {words}");
                Assert.LessOrEqual(TalkWords.Sentences(words), 2, words);
                Assert.LessOrEqual(words.Split(' ').Length, MostWords, words);
                foreach (var w in s.Voice.never) Assert.IsFalse(TalkWords.HasWord(words, w), $"{s.kind} never says \"{w}\": {words}");
                foreach (var w in NobodySays) Assert.IsFalse(TalkWords.HasWord(words, w), $"\"{w}\": {words}");
            }
        Assert.AreEqual(Singers.All.Sum(s => Said(s).Count()), Singers.All.SelectMany(Said).Distinct().Count(), "nobody says what another does");
    }

    [Test]
    public void TheAskersAskAndTheTerseAreTerse()
    {
        foreach (var words in Said(Singers.Of("giant"))) StringAssert.EndsWith("?", words);
        foreach (var words in Said(Singers.Of("cliff"))) Assert.LessOrEqual(words.Split(' ').Length, 9, words);
        Assert.AreEqual("Twenty-four of you. Twenty-five.", Singers.FireWords(Singers.Of("grid"), 24));
        Assert.AreEqual("Twenty-six of you. Twenty-seven.", Singers.FireWords(Singers.Of("grid"), 26));
    }

    [Test]
    public void AtHomeTheyHaveALineForEveryHourAndTheirOwnWeather()
    {
        foreach (var s in Singers.All)
        {
            Assert.IsTrue(SpokenLine.Read(s.home[0], 0).hello, s.name);
            for (float hour = 0.5f; hour < 24f; hour += 1f)
            {
                var words = Singers.HomeWords(s, new SpokenWhen { part = SpokenWhen.PartAt(hour), sign = TalkSign.Fair }, (long)(hour * 7), n => n);
                Assert.IsNotEmpty(words);
                StringAssert.DoesNotContain("{", words);
            }
        }
        Assert.AreEqual("I will ring it till they are all in.", Singers.HomeWords(Singers.Of("cone"), new SpokenWhen { part = SpokenPart.Work, sign = TalkSign.Fog }, 5, n => n));
    }
}
