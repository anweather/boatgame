// The talk's plain words and clock (D50, K31) held to the talk's docs where no other test does: numbers and coins said as words, a list joined with "and", a frame's slots filled and its sentences begun with a capital, sentences counted, a number word and a gesture known, a word found whole; the hour of the 20-minute day from the world's clock and back, a moment an hour of it; a reason's line a trade's own at work, else the reason's.
using System.Collections.Generic;
using NUnit.Framework;

public class TalkWordsRulesTests
{
    static readonly TalkSettings S = TalkSettings.Default;

    [Test]
    public void NumbersAreSaidAsWords()
    {
        Assert.AreEqual("one", TalkWords.Number(1));
        Assert.AreEqual("twelve", TalkWords.Number(12));
        Assert.AreEqual("twenty-one", TalkWords.Number(21));
        Assert.AreEqual("forty", TalkWords.Number(40));
        Assert.AreEqual("one hundred", TalkWords.Number(100));
        Assert.AreEqual("one hundred and five", TalkWords.Number(105));
        Assert.AreEqual("two thousand", TalkWords.Number(2000));
        Assert.AreEqual("one thousand two hundred and thirty-four", TalkWords.Number(1234));
    }

    [Test]
    public void CoinsAreSaidAsTheHandCountsThemAndARewardOfNothingIsThanks()
    {
        Assert.AreEqual("one gold, two silver and three bronze", TalkWords.Coins(123));
        Assert.AreEqual("one silver", TalkWords.Coins(10));
        Assert.AreEqual("six gold and five bronze", TalkWords.Coins(605));
        Assert.AreEqual("nothing", TalkWords.Coins(0));
        Assert.AreEqual("my thanks", TalkWords.Reward(new Reward()));
        var r = new Reward { coins = 5 };
        r.goods.Add(new KeyValuePair<string, int>("salt", 2));
        Assert.AreEqual("five bronze and two salt", TalkWords.Reward(r));
        var goodsOnly = new Reward();
        goodsOnly.goods.Add(new KeyValuePair<string, int>("pearl", 1));
        Assert.AreEqual("one pearl", TalkWords.Reward(goodsOnly));
    }

    [Test]
    public void AListIsJoinedWithAnd()
    {
        Assert.AreEqual("", TalkWords.List(new string[0]));
        Assert.AreEqual("salt", TalkWords.List(new[] { "salt" }));
        Assert.AreEqual("salt and flax", TalkWords.List(new[] { "salt", "flax" }));
        Assert.AreEqual("salt, flax and timber", TalkWords.List(new[] { "salt", "flax", "timber" }));
    }

    [Test]
    public void AFramesSlotsAreFilledAndEachSentenceBegunWithACapital()
    {
        var slots = new Dictionary<string, string> { ["good"] = "salt", ["name"] = "Tavik" };
        Assert.AreEqual("We are short of salt. Ask at Tavik.", TalkWords.Fill("we are short of {good}. ask at {name}.", slots));
        Assert.AreEqual("Short of.", TalkWords.Fill("  short of{missing}.  ", slots), "a slot not given is left empty");
        Assert.AreEqual("we are short of salt.", TalkWords.Fill("we are short of {good}.", slots, capital: false));
        Assert.AreEqual("Nothing to fill.", TalkWords.Fill("nothing to fill.", null));
    }

    [Test]
    public void EverySentenceIsBegunWithACapital()
    {
        Assert.AreEqual("Go now. Then wait? Yes! Good.", TalkWords.Capitalised("go now. then wait? yes! good."));
        Assert.AreEqual("'Tis the quay.", TalkWords.Capitalised("'tis the quay."));
        Assert.AreEqual("3 fish, no more.", TalkWords.Capitalised("3 fish, no more."), "a sentence begun by a figure is left as it is");
        Assert.AreEqual("Mt.Rik is far.", TalkWords.Capitalised("mt.Rik is far."), "a stop inside a word ends no sentence");
    }

    [Test]
    public void SentencesAreCounted()
    {
        Assert.AreEqual(0, TalkWords.Sentences(""));
        Assert.AreEqual(0, TalkWords.Sentences("   "));
        Assert.AreEqual(1, TalkWords.Sentences("Go now"));
        Assert.AreEqual(1, TalkWords.Sentences("Go now."));
        Assert.AreEqual(2, TalkWords.Sentences("Go now. Then wait."));
        Assert.AreEqual(2, TalkWords.Sentences("Where? Here!"));
        Assert.AreEqual(2, TalkWords.Sentences("Go now. Then wait"), "an unfinished last sentence still counts");
        Assert.AreEqual(1, TalkWords.Sentences("Mt.Rik is far."));
    }

    [Test]
    public void ANumberWordIsKnownAndNoIsNotOne()
    {
        foreach (var w in new[] { "one", "Seven.", "twenty-one", "Ten,", "hundred", "thousand", "forty?" })
            Assert.IsTrue(TalkWords.IsNumberWord(w), w);
        foreach (var w in new[] { "no", "none", "boat", "", "-", "tenth" })
            Assert.IsFalse(TalkWords.IsNumberWord(w), w);
    }

    [Test]
    public void AVoicesEntryBegunWithAOrAnIsAGesture()
    {
        Assert.IsTrue(TalkWords.Gesture("a nod"));
        Assert.IsTrue(TalkWords.Gesture("an open hand"));
        Assert.IsFalse(TalkWords.Gesture("and so it goes"));
        Assert.IsFalse(TalkWords.Gesture("aye."));
        Assert.IsFalse(TalkWords.Gesture("Fair winds."));
    }

    [Test]
    public void AWordIsFoundOnlyWhole()
    {
        Assert.IsTrue(TalkWords.HasWord("By the Quay, at dusk.", "quay"));
        Assert.IsTrue(TalkWords.HasWord("By the Quay, at dusk.", "at dusk"));
        Assert.IsFalse(TalkWords.HasWord("By the quayside.", "quay"));
        Assert.IsFalse(TalkWords.HasWord("Press on.", "e"));
        Assert.IsTrue(TalkWords.HasWord("Don't press it.", "press"));
        Assert.IsTrue(TalkWords.HasWord("Don't press it.", "don't"));
    }

    [Test]
    public void TheWorldsClockBeginsAtSevenAndADayIsTwentyMinutes()
    {
        Assert.AreEqual(GameDay.Minutes * 60.0, S.daySeconds, 1e-9);
        Assert.AreEqual(S.startHour, S.HourAt(0.0), 1e-4f);
        Assert.AreEqual(S.startHour + 12f, S.HourAt(S.daySeconds / 2.0), 1e-4f);
        Assert.AreEqual(S.startHour, S.HourAt(S.daySeconds), 1e-4f);
        Assert.AreEqual(0.0, S.Day(0.0));
        double midnight = S.daySeconds * (24f - S.startHour) / 24.0;
        Assert.AreEqual(0.0, S.Day(midnight - 1.0), "the first day runs to midnight");
        Assert.AreEqual(1.0, S.Day(midnight + 1.0));
        Assert.AreEqual(0f, S.HourAt(midnight), 1e-3f);
    }

    [Test]
    public void ATimeOfADayAndHourIsThatDayAndHourAgain()
    {
        foreach (double day in new[] { 0.0, 1.0, 3.0, 40.0 })
            foreach (float hour in new[] { S.startHour, S.dawnHour, S.marketHour, S.noonHour, S.duskHour, S.bedHour, 23.5f })
            {
                double t = S.TimeOf(day, hour);
                Assert.AreEqual(hour, S.HourAt(t), 1e-3f, $"day {day} hour {hour}");
                Assert.AreEqual(day, S.Day(t + 1e-6), $"day {day} hour {hour}");
            }
        Assert.Less(S.TimeOf(0.0, S.dawnHour), 0.0, "the first day's dawn was before the clock began");
    }

    [Test]
    public void AMomentIsAnHourOfTheTwentyMinuteDay()
    {
        Assert.AreEqual(S.daySeconds / 24.0, S.momentSeconds, 1e-9);
        Assert.AreEqual(0, S.Moment(0.0));
        Assert.AreEqual(0, S.Moment(S.momentSeconds - 0.001));
        Assert.AreEqual(1, S.Moment(S.momentSeconds));
        Assert.AreEqual(24, S.Moment(S.daySeconds));
    }

    [Test]
    public void AReasonAtWorkIsTheTradesOwnLineElseTheWorkLine()
    {
        Assert.IsNull(Reasons.LinesOf(null, "home"));
        int checkedVoices = 0;
        foreach (var v in CityVoices.All)
        {
            Assert.IsNull(Reasons.LinesOf(v, null), v.id);
            Assert.IsNull(Reasons.LinesOf(v, "no such reason"), v.id);
            if (v.reasons == null) continue;
            if (v.reasons.TryGetValue("work", out var work))
                Assert.AreSame(work, Reasons.LinesOf(v, "work:no such trade"), $"{v.id}: a trade with no line of its own says the work line");
            if (v.work == null) continue;
            foreach (var t in v.work)
            {
                Assert.AreSame(t.Value, Reasons.LinesOf(v, "work:" + t.Key), $"{v.id} {t.Key}");
                checkedVoices++;
            }
        }
        Assert.Greater(checkedVoices, 0, "some voice has a trade's own line");
    }
}
