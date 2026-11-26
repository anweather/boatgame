// The talk's rules (D50) on a small town laid by hand and on every city's voice: the same seed and moment give the same people and the same lines; no line is longer than two sentences or names a button or a key, nor says what its voice never says; every voice says every kind of line; the way is the plan's and the far way the sun's; an ask said aloud is the board's ask; talk starts with a look, is heard by both players near, takes and refuses the ask by the token and ends with a leave-taking; the voices say what the compendium says.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using NUnit.Framework;
using UnityEngine;

public class TalkTests
{
    static readonly TalkSettings S = TalkSettings.Default;

    public static readonly string[] Interface = { "press", "click", "button", "buttons", "key", "keys", "keyboard", "mouse", "trigger", "bumper", "gamepad", "controller", "joystick", "thumbstick", "menu", "hud", "lmb", "rmb", "ctrl", "spacebar", "inventory", "quest", "objective", "tutorial", "e", "f", "q", "r", "x", "y", "lb", "rb", "lt", "rt" };

    public static TalkTown Little(string voice, int seed = 1)
    {
        var t = new TalkTown { seed = seed, place = 4242, name = "Tavik", voice = voice, people = 60, kind = SettlementKind.Village };
        var high = new TalkStreet { name = "High Street", word = "the main street", rank = 0 };
        high.points.Add(new Vector2(0f, -100f));
        high.points.Add(new Vector2(0f, 100f));
        var cross = new TalkStreet { name = "Cross Street", word = "the street", rank = 0 };
        cross.points.Add(new Vector2(-100f, 0f));
        cross.points.Add(new Vector2(100f, 0f));
        var lane = new TalkStreet { word = "the lane", rank = 2 };
        lane.points.Add(new Vector2(50f, 0f));
        lane.points.Add(new Vector2(50f, -80f));
        t.streets.Add(high);
        t.streets.Add(cross);
        t.streets.Add(lane);
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Market, name = "the market", at = new Vector2(-6f, 10f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quay, name = "the quay", at = new Vector2(0f, -100f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Great, name = "the hall", at = new Vector2(0f, 104f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Inn, name = "Ker's inn", owner = "Ker", trade = "innkeeper", at = new Vector2(8f, 60f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Shop, name = "Fal's smithy", owner = "Fal", trade = "smith", at = new Vector2(-70f, 8f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quarter, name = "Lomu Rows", at = new Vector2(50f, -50f) });
        t.spots.Add(new TalkSpot { kind = TalkSpotKind.Quarter, name = "Tavar Hill", at = new Vector2(0f, 80f) });
        for (int k = 0; k < 8; k++) t.homes.Add(new TalkHome { at = new Vector2(54f, -10f - 9f * k), quarter = "Lomu Rows", street = "the lane" });
        t.neighbours.Add(new TalkNeighbour { place = 1, name = "Midisle", offset = new Vector2(7000f, 600f), peopled = false });
        t.neighbours.Add(new TalkNeighbour { place = 2, name = "Eastisle", offset = new Vector2(20000f, 0f), peopled = true });
        t.neighbours.Add(new TalkNeighbour { place = 3, name = "Northisle", offset = new Vector2(0f, 10000f), peopled = true });
        foreach (var n in t.neighbours) t.names[n.place] = n.name;
        return t;
    }

    static Ask SomeAsk(int giver)
    {
        var a = new Ask { id = "4242:3:0", archetype = "carry", giver = giver, offered = 0, until = double.PositiveInfinity };
        a.steps.Add(new AskStep { kind = DeedKind.Got, what = "parcel", where = giver, need = 1 });
        a.steps.Add(new AskStep { kind = DeedKind.Gave, what = "parcel", where = 2, need = 1 });
        a.reward.coins = 123;
        return a;
    }

    public static IEnumerable<TalkLine> EveryKind(Person p, TalkTown t, double now)
    {
        var graph = new StreetGraph(t, S);
        var ask = SomeAsk(t.place);
        yield return Speech.Greeting(p, now, S);
        yield return Speech.Nod(p, now, S);
        yield return Speech.LeaveTaking(p, now, S);
        yield return Speech.Yes(p, now, S);
        yield return Speech.No(p, now, S);
        yield return Speech.Thanks(p, now, S);
        yield return Speech.WhereILive(p, now, S);
        yield return Speech.Way(p, graph, p.home.at, t.Spot(TalkSpotKind.Market), now, S);
        yield return Speech.WayFar(p, t.neighbours[1], now, S);
        yield return Speech.Unknown(p, now, S);
        foreach (TalkSign sign in System.Enum.GetValues(typeof(TalkSign))) yield return Speech.Weather(p, sign, now, S);
        yield return Speech.Ask(p, ask, now, S);
        yield return Speech.Taken(p, now, S);
        yield return Speech.Refused(p, now, S);
        ask.state = AskState.Done;
        yield return Speech.Done(p, ask, now, S);
        yield return Speech.Heard(p, new TalkNews { kind = NewsKind.Short, good = "resin", place = 2 }, now, S);
        yield return Speech.Heard(p, new TalkNews { kind = NewsKind.Plenty, good = "salt", place = 3 }, now, S);
    }

    [Test]
    public void TheSameSeedGivesTheSamePeopleAndTheSameMomentTheSameLines()
    {
        foreach (var v in CityVoices.All)
        {
            var a = Townsfolk.Of(Little(v.id));
            var b = Townsfolk.Of(Little(v.id));
            Assert.AreEqual(a.Count, b.Count);
            for (int k = 0; k < a.Count; k++)
            {
                Assert.AreEqual(a[k].name, b[k].name, v.id);
                Assert.AreEqual(a[k].trade, b[k].trade, v.id);
                Assert.AreEqual(a[k].home.at, b[k].home.at, v.id);
            }
            Assert.AreEqual(a.Count, a.Select(p => p.name).Distinct().Count(), $"{v.id}: two people of one town share a name");
            Assert.AreEqual("Ker", a[0].name);
            Assert.AreEqual("innkeeper", a[0].trade);
            Assert.AreEqual("Fal", a[1].name);
            foreach (double now in new[] { 1000.0, 1000.0 + S.momentSeconds * 0.5, 50000.0 })
                for (int k = 0; k < 12; k++)
                {
                    var one = EveryKind(a[k], a[k].town, now).Select(l => l.ToString()).ToList();
                    var two = EveryKind(b[k], b[k].town, now).Select(l => l.ToString()).ToList();
                    CollectionAssert.AreEqual(one, two, $"{v.id} person {k} at {now}");
                }
            var other = Townsfolk.Of(Little(v.id, 2));
            Assert.That(Enumerable.Range(2, 20).Count(k => other[k].name != a[k].name), Is.GreaterThan(10), $"{v.id}: another seed, other people");
        }
    }

    [Test]
    public void VarietyComesFromThePersonAndTheHour()
    {
        foreach (var v in CityVoices.All.Where(x => x.greetings.Length > 2))
        {
            var people = Townsfolk.Of(Little(v.id));
            var byPerson = Enumerable.Range(0, 40).Select(k => Speech.Greeting(people[k], 5000.0, S).ToString()).Distinct().Count();
            var byHour = Enumerable.Range(0, 40).Select(k => Speech.Greeting(people[3], 5000.0 + k * S.momentSeconds, S).ToString()).Distinct().Count();
            Assert.That(byPerson, Is.GreaterThan(1), v.id);
            Assert.That(byHour, Is.GreaterThan(1), v.id);
        }
    }

    [Test]
    public void NoLineIsLongerThanTwoSentencesOrNamesAButtonOrSaysWhatItsVoiceNeverSays()
    {
        int lines = 0;
        foreach (var v in CityVoices.All)
        {
            var people = Townsfolk.Of(Little(v.id));
            foreach (var p in people.Take(30))
                for (int m = 0; m < 6; m++)
                    foreach (var line in EveryKind(p, p.town, 3000.0 + m * 7 * S.momentSeconds))
                    {
                        lines++;
                        Assert.That(line.Sentences, Is.LessThanOrEqualTo(S.mostSentences), $"{v.id} {line.kind}: \"{line.words}\"");
                        foreach (var w in Interface) Assert.IsFalse(TalkWords.HasWord(line.words, w), $"{v.id} {line.kind} says \"{w}\": \"{line.words}\"");
                        foreach (var w in v.never) Assert.IsFalse(TalkWords.HasWord(line.words, w), $"{v.id} {line.kind} says \"{w}\", which it never says: \"{line.words}\"");
                        Assert.IsFalse(line.words.Contains("{") || line.words.Contains("}"), $"{v.id} {line.kind}: a slot not filled: \"{line.words}\"");
                    }
        }
        TestContext.Out?.WriteLine($"{lines} lines checked");
    }

    [Test]
    public void EveryCitysVoiceProducesEveryKindOfLine()
    {
        Assert.AreEqual(9, CityVoices.All.Length);
        foreach (var v in CityVoices.All)
        {
            var p = Townsfolk.Of(Little(v.id))[5];
            var kinds = new HashSet<TalkKind>();
            foreach (var line in EveryKind(p, p.town, 4000.0))
            {
                Assert.IsTrue(line.words.Length > 0 || line.gesture != null, $"{v.id} {line.kind} said nothing");
                kinds.Add(line.kind);
            }
            CollectionAssert.AreEquivalent(Speech.Every, kinds, v.id);
            foreach (TalkSign sign in System.Enum.GetValues(typeof(TalkSign))) Assert.IsTrue(v.weather.ContainsKey(Speech.Key(sign)), $"{v.id} has no {sign}");
            foreach (var k in new[] { "noon", "dusk", "market", "days", "none", "soon" }) Assert.IsTrue(v.by.ContainsKey(k), $"{v.id} has no by {k}");
            foreach (Job j in System.Enum.GetValues(typeof(Job))) Assert.IsTrue(v.jobs.ContainsKey(j.ToString()), $"{v.id} has no word for {j}");
            foreach (TalkSpotKind k in System.Enum.GetValues(typeof(TalkSpotKind)))
                if (k < TalkSpotKind.Shop) Assert.IsTrue(v.places.ContainsKey(TalkSpot.Key(k)), $"{v.id} has no word for {k}");
        }
    }

    [Test]
    public void TheWayIsByThePlansStreetsAndItsLandmarks()
    {
        var t = Little("chalk");
        var p = Townsfolk.Of(t)[6];
        var line = Speech.Way(p, new StreetGraph(t, S), new Vector2(50f, -70f), t.Spot(TalkSpotKind.Market), 0.0, S);
        TestContext.Out?.WriteLine(line);
        Assert.IsTrue(line.route.found);
        Assert.AreEqual(2, line.route.legs.Count);
        Assert.AreEqual("the lane", line.route.legs[0].street.TalkSaid);
        Assert.AreEqual("Cross Street", line.route.legs[1].street.TalkSaid);
        Assert.AreEqual(TalkSpotKind.Market, line.route.legs[1].mark.kind);
        StringAssert.StartsWith("Up the lane, then up Cross Street to the fleeces.", line.words);
        StringAssert.Contains("right", line.words, "walking west along Cross Street, the market lies ahead on its north side");
        var bone = Townsfolk.Of(Little("bone"))[6];
        var b = Speech.Way(bone, new StreetGraph(bone.town, S), new Vector2(50f, -70f), bone.town.Spot(TalkSpotKind.Market), 0.0, S);
        StringAssert.Contains("evening side", b.words, "the market lies west of the lane's end: the bone city says the evening side");
        var here = Speech.Way(p, new StreetGraph(t, S), new Vector2(2f, 10f), t.Spot(TalkSpotKind.Market), 0.0, S);
        Assert.IsTrue(here.route.here);
    }

    [Test]
    public void TheWayOverTheSeaIsBySunAndSeamark()
    {
        Assert.AreEqual("into the sunrise", Directions.Sun(90f));
        Assert.AreEqual("into the sunset", Directions.Sun(270f));
        Assert.AreEqual("toward the noon sun", Directions.Sun(180f));
        Assert.AreEqual("away from the noon sun", Directions.Sun(0f));
        Assert.AreEqual("left of the sunrise", Directions.Sun(45f));
        var t = Little("chalk");
        var p = Townsfolk.Of(t)[4];
        var line = Speech.WayFar(p, t.neighbours[1], 0.0, S);
        TestContext.Out?.WriteLine(line);
        StringAssert.Contains("Eastisle", line.words);
        StringAssert.Contains("into the sunrise", line.words);
        StringAssert.Contains("past Midisle", line.words);
        double days = S.pace.Seconds(20f) / S.daySeconds;
        StringAssert.Contains(TalkWords.Number((int)System.Math.Round(days)) + " days by canoe", line.words.ToLowerInvariant());
        var north = Speech.WayFar(p, t.neighbours[2], 0.0, S);
        StringAssert.DoesNotContain("past", north.words);
    }

    sealed class LittleSea : IAskWorld
    {
        static readonly Dictionary<int, Vector2> At = new() { [4242] = Vector2.zero, [1] = new Vector2(7000f, 600f), [2] = new Vector2(20000f, 0f), [3] = new Vector2(0f, 10000f), [5] = new Vector2(-5000f, -3000f) };

        public IReadOnlyList<int> Near(int place, int most) => At.Keys.Where(k => k != place).OrderBy(k => (At[k] - At[place]).magnitude).Take(most).ToList();
        public bool Charted(int place) => place != 3;
        public bool Sighted(int place) => place != 5;
        public string[] GoodsOf(int place) => new[] { "flax", "resin", "salt" };
        public string[] FishOf(int place) => new[] { "mackerel" };
        public string[] BeastsOf(int place) => new[] { "wolf" };
        public string[] WrecksOf(int place) => new[] { "grain barge" };
        public bool Peopled(int place) => place != 1;
        public float KmBetween(int a, int b) => (At[a] - At[b]).magnitude / 1000f;
    }

    [Test]
    public void AnAskSpokenIsTheBoardsAsk()
    {
        var t = Little("chalk");
        t.names[5] = "Westisle";
        var people = Townsfolk.Of(t);
        var kinds = new HashSet<string>();
        for (int day = 0; day < 60; day++)
            foreach (var ask in AskBoard.For(1, t.place, day, new LittleSea()))
            {
                kinds.Add(ask.archetype);
                double now = ask.offered + 0.3 * S.daySeconds;
                var who = Townsfolk.AskerOf(people, ask);
                Assert.AreNotEqual(Job.Child, who.job);
                foreach (var v in CityVoices.All)
                {
                    var p = Townsfolk.Of(Little(v.id))[who.index];
                    p.town.names[5] = "Westisle";
                    var line = Speech.Ask(p, ask, now, S);
                    var said = line.ask;
                    foreach (var st in ask.steps)
                        if (st.where != ask.giver && st.where != Deed.Anywhere && st.where != Deed.AtSea && ask.archetype != "find")
                        {
                            CollectionAssert.Contains(said.places, st.where, $"{ask}");
                            StringAssert.Contains(p.town.NameOf(st.where), line.words, $"{v.id}: {ask}");
                        }
                    foreach (int n in said.numbers) StringAssert.Contains(TalkWords.Number(n), line.words.ToLowerInvariant(), $"{v.id}: {ask}");
                    if (ask.steps.Count > 0 && (ask.archetype == "fetch" || ask.archetype == "gather" || ask.archetype == "catch" || ask.archetype == "supply")) CollectionAssert.Contains(said.numbers, ask.steps[0].need, $"{ask}");
                    StringAssert.Contains(TalkWords.Reward(ask.reward), line.words.ToLowerInvariant(), $"{v.id}: {ask}");
                    Assert.That(said.byTime, Is.LessThanOrEqualTo(ask.until), $"{v.id}: said {said.byKey}, by {said.byTime:0} past the ask's {ask.until:0}: {ask}");
                    if (double.IsPositiveInfinity(ask.until)) Assert.AreEqual("none", said.byKey);
                    StringAssert.Contains(said.By(v), line.words.ToLowerInvariant().Replace("?", ""), $"{v.id}: {ask}");
                    StringAssert.Contains(v.token, line.gesture);
                    var done = Speech.Done(p, ask, now, S);
                    StringAssert.Contains(TalkWords.Reward(ask.reward), done.words.ToLowerInvariant(), $"{v.id}");
                }
            }
        TestContext.Out?.WriteLine("kinds said: " + string.Join(", ", kinds.OrderBy(x => x)));
        Assert.That(kinds.Count, Is.GreaterThanOrEqualTo(10));
    }

    [Test]
    public void ADeadlineIsSaidInTheWorldsOwnTermsAndNeverPastTheBoards()
    {
        var t = Little("chalk");
        var p = Townsfolk.Of(t)[3];
        double day3 = S.TimeOf(3, 0f);
        double now = S.TimeOf(3, 8f);
        (double until, string key)[] cases =
        {
            (S.TimeOf(3, 8.5f), "soon"),
            (S.TimeOf(3, 10f), "market"),
            (S.TimeOf(3, 13f), "noon"),
            (S.TimeOf(3, 19f), "dusk"),
            (S.TimeOf(4, 9.5f), "days"),
            (S.TimeOf(6, 23f), "days"),
            (double.PositiveInfinity, "none"),
        };
        foreach (var (until, key) in cases)
        {
            var ask = SomeAsk(t.place);
            ask.until = until;
            var said = SpokenAsk.Of(ask, t, now, S);
            Assert.AreEqual(key, said.byKey, $"until {until - day3:0} s into day 3");
            Assert.That(said.byTime, Is.LessThanOrEqualTo(until));
        }
        var far = SomeAsk(t.place);
        far.until = S.TimeOf(6, 23f);
        Assert.AreEqual("within three days", SpokenAsk.Of(far, t, now, S).By(CityVoice.Of("chalk")));
    }

    static Talker Meet(string voice, out Person who, out Ask ask, out Journal journal)
    {
        var t = Little(voice);
        who = Townsfolk.Of(t)[7];
        ask = SomeAsk(t.place);
        journal = new Journal();
        return new Talker(who, new Vector2(0f, 30f)) { ask = ask, journal = journal, graph = new StreetGraph(t, S) };
    }

    [Test]
    public void TalkStartsWithALookIsHeardByBothAndEndsWithALeaveTaking()
    {
        var talker = Meet("chalk", out var who, out var ask, out var journal);
        talker.ask = null;
        var a = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.down };
        var b = new Hearer { id = 1, at = new Vector2(4f, 26f), facing = Vector2.up };
        var both = new List<Hearer> { a, b };
        var said = talker.Step(100.0, both, S);
        Assert.IsEmpty(said, "looking away, no one is greeted at once");
        a.facing = Vector2.up;
        Assert.IsEmpty(talker.Step(100.2, both, S), "not yet looked at long enough");
        said = talker.Step(100.2 + S.lookSeconds, both, S);
        Assert.AreEqual(1, said.Count);
        Assert.AreEqual(TalkKind.Greeting, said[0].line.kind);
        Assert.AreEqual(0, said[0].to);
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, said[0].heard, "both players near hear it");
        talker.ask = ask;
        var all = new List<TalkSaid>();
        for (double now = 101.0; now < 101.0 + 3 * S.followSeconds; now += 0.5) all.AddRange(talker.Step(now, both, S));
        Assert.AreEqual(TalkKind.Ask, all[0].line.kind, "they speak first when they want something");
        Assert.IsTrue(talker.tokenOut);
        a.tookToken = true;
        said = talker.Step(110.0, both, S);
        Assert.AreEqual(TalkKind.Taken, said[0].line.kind);
        Assert.AreEqual(AskState.Taken, ask.state);
        CollectionAssert.Contains(journal.asks, ask);
        a.tookToken = false;
        a.at = new Vector2(0f, 30f - S.leaveMetres - 2f);
        said = talker.Step(112.0, both, S);
        Assert.AreEqual(TalkKind.LeaveTaking, said[0].line.kind);
        Assert.AreEqual(-1, talker.talkingTo);
        a.at = new Vector2(0f, 28f);
        talker.Step(113.0, both, S);
        said = talker.Step(113.0 + S.lookSeconds, both, S);
        Assert.AreEqual(TalkKind.Nod, said[0].line.kind, "greeted once a day, nodded to after");
    }

    [Test]
    public void TheNearestLookerIsAddressedAndAHandHeldOutAsksTheWay()
    {
        var talker = Meet("giant", out var who, out var ask, out var journal);
        talker.ask = null;
        var a = new Hearer { id = 3, at = new Vector2(0f, 27.5f), facing = Vector2.up };
        var b = new Hearer { id = 1, at = new Vector2(0f, 32.5f), facing = Vector2.down };
        var both = new List<Hearer> { a, b };
        talker.Step(0.0, both, S);
        var said = talker.Step(S.lookSeconds, both, S);
        Assert.AreEqual(1, said[0].to, "two at the same distance: the lower number");
        b.at = new Vector2(0f, 33f);
        a.facing = (talker.who.town.Spot(TalkSpotKind.Inn).at - a.at).normalized;
        b.handOut = true;
        b.facing = (talker.who.town.Spot(TalkSpotKind.Inn).at - b.at).normalized;
        said = talker.Step(1.0, both, S);
        Assert.AreEqual(TalkKind.Way, said[0].line.kind);
        Assert.AreEqual(talker.who.town.Spot(TalkSpotKind.Inn).at, said[0].line.route.target, "the way to where the hand points");
        Assert.IsEmpty(talker.Step(1.5, both, S).Where(x => x.line.kind == TalkKind.Way), "the hand still held out asks once");
    }

    [Test]
    public void WalkingOffWithTheTokenOutRefusesAndAWarningIsCalledUnasked()
    {
        var talker = Meet("hulks", out var who, out var ask, out var journal);
        var a = new Hearer { id = 0, at = new Vector2(0f, 30f - S.callMetres + 1f), facing = Vector2.right };
        var one = new List<Hearer> { a };
        talker.sign = TalkSign.Storm;
        var said = talker.Step(0.0, one, S);
        Assert.AreEqual(TalkKind.Weather, said[0].line.kind, "a danger's sign is called out unasked");
        Assert.IsEmpty(talker.Step(1.0, one, S));
        said = talker.Step(S.callGapSeconds, one, S);
        Assert.AreEqual(TalkKind.Ask, said[0].line.kind, "then the ask, the token held out");
        Assert.IsEmpty(talker.Step(S.callGapSeconds * 2, one, S), "said once, not again within the call's wait");
        a.at = new Vector2(0f, 28f);
        a.facing = Vector2.up;
        talker.Step(20.0, one, S);
        said = talker.Step(20.0 + S.lookSeconds, one, S);
        Assert.AreEqual(TalkKind.Greeting, said[0].line.kind);
        Assert.IsTrue(talker.tokenOut, "the token stays out while they are talked to");
        a.at = new Vector2(0f, 10f);
        said = talker.Step(40.0, one, S);
        Assert.AreEqual(TalkKind.Refused, said[0].line.kind, "walking off with it not taken refuses it");
        Assert.AreEqual(AskState.Offered, ask.state);
        Assert.IsEmpty(journal.asks);
    }

    [Test]
    public void TheTokenGivenBackWithTheAskDoneIsThankedAndPaid()
    {
        var talker = Meet("salt", out var who, out var ask, out var journal);
        var a = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.up };
        var one = new List<Hearer> { a };
        ask.state = AskState.Taken;
        talker.Step(0.0, one, S);
        talker.Step(S.lookSeconds, one, S);
        a.givesToken = ask.id;
        var said = talker.Step(1.0, one, S);
        Assert.AreEqual(TalkKind.No, said[0].line.kind, "not done yet");
        ask.state = AskState.Done;
        said = talker.Step(2.0, one, S);
        Assert.AreEqual(TalkKind.Done, said[0].line.kind);
        StringAssert.Contains("one gold, two silver and three bronze", said[0].line.words.ToLowerInvariant());
    }

    [Test]
    public void NumbersAndCoinsAreSaidAsWords()
    {
        Assert.AreEqual("seven", TalkWords.Number(7));
        Assert.AreEqual("twenty-one", TalkWords.Number(21));
        Assert.AreEqual("three hundred and five", TalkWords.Number(305));
        Assert.AreEqual("one gold, two silver and three bronze", TalkWords.Coins(123));
        Assert.AreEqual("four silver", TalkWords.Coins(40));
        Assert.AreEqual(2, TalkWords.Sentences("Well. You're stood at it."));
        Assert.AreEqual(1, TalkWords.Sentences("Is it on your left?"));
        Assert.AreEqual(2, TalkWords.Sentences("Fog. Stay near"));
        Assert.AreEqual("Up the lane. Then down", TalkWords.Capitalised("up the lane. then down"));
    }

    static string Root()
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "docs", "design", "cities"))) d = d.Parent;
        return d?.FullName;
    }

    static string[] List(JsonElement e) => e.EnumerateArray().Select(x => x.GetString()).ToArray();

    static Dictionary<string, string> Map(JsonElement e) => e.EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetString());

    [Test]
    public void TheVoicesSayWhatTheCompendiumSays()
    {
        string root = Root();
        Assert.IsNotNull(root, "the repository's docs/design/cities not found above the tests");
        var folders = Directory.GetDirectories(Path.Combine(root, "docs", "design", "cities")).Select(Path.GetFileName).Where(f => !f.StartsWith("_")).OrderBy(f => f).ToList();
        CollectionAssert.AreEquivalent(folders, CityVoices.All.Select(v => v.id));
        foreach (var v in CityVoices.All)
        {
            using var doc = JsonDocument.Parse(File.ReadAllText(Path.Combine(root, "docs", "design", "cities", v.id, "voice.json")));
            var j = doc.RootElement;
            var t = j.GetProperty("talk");
            Assert.AreEqual(j.GetProperty("name").GetString(), v.name, v.id);
            CollectionAssert.AreEqual(List(j.GetProperty("greetings")), v.greetings, v.id);
            CollectionAssert.AreEqual(List(j.GetProperty("leaveTakings")), v.leaveTakings, v.id);
            CollectionAssert.AreEqual(List(j.GetProperty("yes")), v.yes, v.id);
            CollectionAssert.AreEqual(List(j.GetProperty("no")), v.no, v.id);
            CollectionAssert.AreEqual(List(j.GetProperty("thanks")), v.thanks, v.id);
            Assert.AreEqual(t.GetProperty("token").GetString(), v.token, v.id);
            Assert.AreEqual(t.GetProperty("leg").GetString(), v.leg, v.id);
            CollectionAssert.AreEqual(Map(t.GetProperty("places")), v.places, v.id);
            CollectionAssert.AreEqual(Map(t.GetProperty("by")), v.by, v.id);
            CollectionAssert.AreEqual(List(t.GetProperty("ask")), v.ask, v.id);
            CollectionAssert.AreEqual(List(t.GetProperty("wayFar")), v.wayFar, v.id);
            CollectionAssert.AreEqual(List(t.GetProperty("never")), v.never, v.id);
            foreach (var w in t.GetProperty("weather").EnumerateObject()) CollectionAssert.AreEqual(List(w.Value), v.weather[w.Name], v.id);
            var theme = CityThemes.Find(v.plan);
            Assert.IsNotNull(theme, $"{v.id}'s plan id {v.plan} is no theme");
            Assert.AreEqual(theme.name, v.name, v.id);
        }
    }
}
