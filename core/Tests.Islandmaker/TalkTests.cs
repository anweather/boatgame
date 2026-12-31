// The talk's rules (D50) on a small town laid by hand and on every city's voice: the same seed and moment give the same people and the same lines; no line is longer than two sentences or names a button or a key, nor says what its voice never says; every voice says every kind of line; the way is the plan's and the far way the sun's; an ask said aloud is the board's ask; a look gets a nod and a wave opens talk, heard by both players near (the words read only by the player addressed, the murmur by the rest), takes and refuses the ask by the token, pays from the town's chest, and ends with a wave or a walk off; a reason is said in passing, and not again to one player within ten minutes; each city's murmur has its own rhythm; the voices say what the compendium says.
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
        yield return Speech.Shore(p, new ShoreTold { number = 1, at = Vector2.zero, toward = new Vector2(3000f, 4000f), biome = "palms", sign = "a still cloud" }, now, S);
        yield return Speech.Echo(p, now, S);
        KnownHere.Board.Question = _ => "There is smoke over that one of a morning. Whose is it?";
        KnownHere.Board.Answer = _ => "So somebody has the kettle on.";
        yield return Speech.Sent(p, 7, now, S);
        yield return Speech.Answered(p, 7, now, S);
        KnownHere.Board.Question = KnownHere.Board.Answer = null;
        KnownHere.Two.Question = _ => "That one is so green it is nearly black. Is there any ground under it?";
        KnownHere.Two.Answer = _ => "Ground, and ferns as tall as a house.";
        KnownHere.Two.Found = _ => "The red one last. I have seen that done across the water.";
        yield return Speech.Wonders(p, 7, now, S);
        yield return Speech.Settles(p, 7, now, S);
        yield return Speech.Knows(p, 9, now, S);
        KnownHere.Wall.Question = KnownHere.Wall.Mistaken = KnownHere.Wall.Lacking = _ => "Your friend carried that stone up. Where does it lie?";
        foreach (var kind in new[] { TalkKind.AsksOfTheWall, TalkKind.WrongOfTheWall, TalkKind.WondersAtTheWall }) yield return Speech.OfTheWall(p, kind, 10, now, S);
        KnownHere.Wall.Forget();
        KnownHere.Two.Question = KnownHere.Two.Answer = KnownHere.Two.Found = null;
        yield return Speech.Whose(p, "That is Ruma's.", now, S);
        yield return Speech.Cloth(p, 1, now, S);
        yield return Speech.Why(p, 1, now, S);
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
        for (int k = 0; k < OwnWords.Of(p).Length; k += 7) yield return Speech.Own(p, k, now, S);
        yield return Speech.Reason(p, Reasons.Line(p, new DayPart { why = "market", doing = Doing.Market }, 1), now, S);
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
            CollectionAssert.AreEquivalent(Speech.Every.Where(k => k != TalkKind.First), kinds, $"{v.id}: only home meets a crew first");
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

    public sealed class LittleSea : IAskWorld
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

    const int BoardDays = 60, WaitingDays = 60;

    static List<Ask> BoardOrWaiting(int place, int day)
    {
        var sea = new LittleSea();
        if (day < BoardDays) return AskBoard.For(1, place, day, sea);
        var waiting = System.Array.FindAll(Archetype.All, k => !k.DoneBy(AskBoat.Raft));
        return new List<Ask> { waiting[day % waiting.Length].Make(new AskSeed(1, place, day, 0), sea) };
    }

    [Test]
    public void AnAskSpokenIsTheBoardsAsk()
    {
        var t = Little("chalk");
        t.names[5] = "Westisle";
        var people = Townsfolk.Of(t);
        var kinds = new HashSet<string>();
        for (int day = 0; day < BoardDays + WaitingDays; day++)
            foreach (var ask in BoardOrWaiting(t.place, day))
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
                    Assert.That(said.byTime, Is.LessThanOrEqualTo(ask.DueBy(now)), $"{v.id}: said {said.byKey}, by {said.byTime:0} past the ask's {ask.DueBy(now):0}: {ask}");
                    if (double.IsPositiveInfinity(ask.DueBy(now))) Assert.AreEqual("none", said.byKey);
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
    public void EveryAskOnTheBoardIsGivenByAPersonWithARealNeed()
    {
        var t = Little("chalk");
        t.people = 120;
        var folk = new Folk(t);
        var kinds = new Dictionary<string, int>();
        for (int day = 0; day < BoardDays + WaitingDays; day++)
        {
            var board = BoardOrWaiting(t.place, day);
            var given = AskGivers.Board(folk, board, day, DaySky.Fair(), null);
            var own = folk.Asks(day, DaySky.Fair(), null);
            Assert.AreEqual(board.Count + own.Count, given.Count, "no ask without a giver");
            var people = new HashSet<Person>();
            foreach (var g in given)
            {
                var a = g.ask;
                kinds[a.archetype] = kinds.TryGetValue(a.archetype, out var n) ? n + 1 : 1;
                Assert.IsNotNull(g.who, a.ToString());
                Assert.AreEqual(g.who.name, a.by, "the board knows who hung the token");
                Assert.AreNotEqual(AgeBand.Child, g.who.age, "never a child");
                Assert.IsTrue(people.Add(g.who), $"day {day}: {g.who.name} gives two asks");
                if (a.archetype == "people")
                {
                    Assert.IsTrue(own.Exists(x => x.ask.id == a.id && x.who == g.who), "a need's ask is given by who has the need");
                    continue;
                }
                var (jobs, _) = AskGivers.ByKind[a.archetype];
                string good = a.steps[0].what;
                if (a.archetype == "fetch" && folk.people.Exists(p => p.age != AgeBand.Child && System.Array.IndexOf(folk.settings.Uses(p.job), good) >= 0)) CollectionAssert.Contains(folk.settings.Uses(g.who.job), good, $"{a.archetype}: {g}");
                else if (a.archetype == "raise") Assert.IsTrue(g.who.age == AgeBand.Old || folk.HouseholdOf(g.who).Exists(p => p.age == AgeBand.Old), $"the wreck's bell is asked for by the household whose old one lost it: {g}");
                else if (a.archetype == "hunt") Assert.IsTrue(System.Array.IndexOf(jobs, g.who.job) >= 0 && (g.who.work.zone == TalkZone.Waterfront || g.who.work.zone == TalkZone.Garden || g.who.work.zone == TalkZone.None), $"the beast troubles the giver's ground: {g}");
                else if (a.archetype != "fetch") CollectionAssert.Contains(jobs, g.who.job, $"{a.archetype}: {g}");
                var talker = new Talker(g.who, folk.Day(g.who, day).At(10f)) { ask = a, journal = new Journal() };
                var h = new Hearer { id = 0, at = talker.at + new Vector2(0f, 2f), facing = Vector2.down };
                var one = new List<Hearer> { h };
                double now = a.offered + 0.4 * S.daySeconds;
                h.waving = true;
                talker.Step(now, one, S);
                h.waving = false;
                var said = new List<TalkSaid>();
                for (double x = now; x < now + 3 * S.followSeconds; x += 0.5) said.AddRange(talker.Step(x, one, S));
                Assert.IsTrue(said.Exists(x => x.line.kind == TalkKind.Ask), $"the giver offers it face to face: {g}");
            }
        }
        TestContext.Out?.WriteLine("asks given: " + string.Join(", ", kinds.OrderBy(k => k.Key).Select(k => $"{k.Key} {k.Value}")));
        Assert.That(kinds.Keys, Has.Member("raise").And.Member("hunt"));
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

    [Test]
    public void ATownMadeFromACitysPlanStandsWhereItsIslandDoes()
    {
        var plan = new CityPlan { theme = CityThemes.All.First(t => t.id == "bone"), name = "Mawas", centre = new Vector2(-65f, -46f) };
        var island = new Vector2(101146f, 24585f);
        Assert.AreEqual(plan.Laid(island), TalkTowns.From(13, 1, plan, island).centre, "its hour is read there (#1587)");
        Assert.AreEqual(World.HomeCentre, TalkTowns.From(13, 1, plan).centre, "no place given: home's sky");
    }

    [Test]
    public void ADeadlineInATownSixHoursEastIsSaidByThatTownsOwnSky()
    {
        var t = Little("chalk");
        t.centre = new Vector2(World.HomeCentre.x + World.Around / 4f, World.HomeCentre.y);
        Assert.AreEqual(14f, S.HourAt(S.TimeOf(3, 8f), t.centre), 1e-3f, "the town's sky is six hours ahead of home's");
        double now = S.TimeOf(3, 8f);
        (double until, string key, double by)[] cases =
        {
            (S.TimeOf(3, 11f), "soon", S.TimeOf(3, 11f)),
            (S.TimeOf(3, 13f), "dusk", S.TimeOf(3, 12f)),
            (S.TimeOf(4, 4f), "market", S.TimeOf(4, 3f)),
        };
        foreach (var (until, key, by) in cases)
        {
            var ask = SomeAsk(t.place);
            ask.until = until;
            var said = SpokenAsk.Of(ask, t, now, S);
            Assert.AreEqual(key, said.byKey, $"until home's hour {S.HourAt(until):0}, the town's {S.HourAt(until, t.centre):0}");
            Assert.AreEqual(by, said.byTime, 1e-6, key);
            Assert.That(said.byTime, Is.LessThanOrEqualTo(until));
        }
    }

    static Talker Meet(string voice, out Person who, out Ask ask, out Journal journal)
    {
        var t = Little(voice);
        who = Townsfolk.Of(t)[7];
        ask = SomeAsk(t.place);
        journal = new Journal();
        return new Talker(who, new Vector2(0f, 30f)) { ask = ask, journal = journal, graph = new StreetGraph(t, S) };
    }

    static void Wave(Talker talker, Hearer h, List<Hearer> all, double now)
    {
        h.waving = true;
        talker.Step(now, all, S);
        h.waving = false;
    }

    static List<TalkSaid> WaveSaid(Talker talker, Hearer h, List<Hearer> all, double now)
    {
        h.waving = true;
        var said = talker.Step(now, all, S);
        h.waving = false;
        talker.Step(now + 0.05, all, S);
        return said;
    }

    [Test]
    public void ALookGetsANodAndAWaveOpensTalkHeardByBothAndAWaveEndsIt()
    {
        var talker = Meet("chalk", out var who, out var ask, out var journal);
        talker.ask = null;
        var a = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.up };
        var b = new Hearer { id = 1, at = new Vector2(4f, 26f), facing = Vector2.up };
        var both = new List<Hearer> { a, b };
        Assert.IsEmpty(talker.Step(100.0, both, S), "not yet looked at long enough");
        var said = talker.Step(100.0 + S.lookSeconds, both, S);
        Assert.AreEqual(TalkKind.Nod, said[0].line.kind, "a look alone gets a nod");
        Assert.IsTrue(string.IsNullOrEmpty(said[0].line.words));
        Assert.AreEqual(-1, talker.talkingTo, "a look opens no talk");
        for (double now = 101.0; now < 101.0 + 4 * S.followSeconds; now += 0.5) Assert.IsEmpty(talker.Step(now, both, S), "looked at, they say nothing more");
        a.facing = Vector2.down;
        Assert.IsEmpty(WaveSaid(talker, a, both, 115.0), "a wave not toward them is no wave to them");
        a.facing = Vector2.up;
        said = WaveSaid(talker, a, both, 116.0);
        Assert.AreEqual(TalkKind.Greeting, said[0].line.kind);
        Assert.AreEqual(0, said[0].to);
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, said[0].heard, "both players near hear it");
        CollectionAssert.AreEqual(new[] { 0 }, said[0].words, "only the player addressed reads the words");
        CollectionAssert.AreEqual(new[] { 1 }, said[0].murmur, "the other hears the murmur");
        Assert.IsNotEmpty(said[0].Beats);
        talker.ask = ask;
        var all = new List<TalkSaid>();
        a.facing = Vector2.left;
        for (double now = 117.0; now < 117.0 + 3 * S.followSeconds; now += 0.5) all.AddRange(talker.Step(now, both, S));
        Assert.AreEqual(TalkKind.Ask, all[0].line.kind, "they speak first when they want something, looked at or not");
        Assert.IsTrue(talker.tokenOut);
        a.tookToken = true;
        said = talker.Step(130.0, both, S);
        Assert.AreEqual(TalkKind.Taken, said[0].line.kind);
        Assert.AreEqual(AskState.Taken, ask.state);
        CollectionAssert.Contains(journal.asks, ask);
        a.tookToken = false;
        a.facing = Vector2.up;
        said = WaveSaid(talker, a, both, 131.0);
        Assert.AreEqual(TalkKind.LeaveTaking, said[0].line.kind, "a second wave ends it");
        Assert.AreEqual(-1, talker.talkingTo);
        said = WaveSaid(talker, a, both, 132.0);
        Assert.AreEqual(TalkKind.Nod, said[0].line.kind, "greeted once a day, nodded to after");
        Assert.AreEqual(0, talker.talkingTo);
        a.at = new Vector2(0f, 30f - S.leaveMetres - 2f);
        Assert.IsEmpty(talker.Step(133.0, both, S), "walking off ends it, the leave-taking not said twice within ten minutes");
        Assert.AreEqual(-1, talker.talkingTo, "walking off ends it too");
    }

    [Test]
    public void TheNearestWaverIsAddressedAndAHandHeldOutAsksTheWay()
    {
        var talker = Meet("giant", out var who, out var ask, out var journal);
        talker.ask = null;
        var a = new Hearer { id = 3, at = new Vector2(0f, 27.5f), facing = Vector2.up };
        var b = new Hearer { id = 1, at = new Vector2(0f, 32.5f), facing = Vector2.down };
        var far = new Hearer { id = 0, at = new Vector2(0f, 30f + S.waveMetres + 1f), facing = Vector2.down };
        var all = new List<Hearer> { a, b, far };
        far.waving = true;
        Assert.IsEmpty(talker.Step(0.0, all, S).Where(x => x.line.kind == TalkKind.Greeting), "a wave from beyond reach opens nothing");
        a.waving = b.waving = true;
        var said = talker.Step(0.5, all, S);
        Assert.AreEqual(1, said[0].to, "two at the same distance: the lower number");
        a.waving = b.waving = far.waving = false;
        b.at = new Vector2(0f, 33f);
        b.handOut = true;
        b.facing = (talker.who.town.Spot(TalkSpotKind.Inn).at - b.at).normalized;
        said = talker.Step(1.0, all, S);
        Assert.AreEqual(TalkKind.Way, said[0].line.kind);
        Assert.AreEqual(talker.who.town.Spot(TalkSpotKind.Inn).at, said[0].line.route.target, "the way to where the hand points");
        Assert.IsEmpty(talker.Step(1.5, all, S).Where(x => x.line.kind == TalkKind.Way), "the hand still held out asks once");
    }

    [Test]
    public void WalkingOffWithTheTokenOutRefusesAndAWarningAndTheAskAreCalledUnasked()
    {
        var talker = Meet("hulks", out var who, out var ask, out var journal);
        var a = new Hearer { id = 0, at = new Vector2(0f, 30f - S.callMetres + 1f), facing = Vector2.right };
        var one = new List<Hearer> { a };
        talker.sign = TalkSign.Storm;
        var said = talker.Step(0.0, one, S);
        Assert.AreEqual(TalkKind.Weather, said[0].line.kind, "a danger's sign is called out unasked");
        CollectionAssert.AreEqual(new[] { 0 }, said[0].words, "called to them, they read it");
        Assert.IsEmpty(talker.Step(1.0, one, S));
        said = talker.Step(S.callGapSeconds, one, S);
        Assert.AreEqual(TalkKind.Ask, said[0].line.kind, "then the ask, the token held out");
        Assert.IsEmpty(talker.Step(S.callGapSeconds * 2, one, S), "said once, not again within the call's wait");
        a.at = new Vector2(0f, 28f);
        a.facing = Vector2.up;
        said = WaveSaid(talker, a, one, 20.0);
        Assert.AreEqual(TalkKind.Greeting, said[0].line.kind);
        Assert.IsTrue(talker.tokenOut, "the token stays out while they are talked to");
        a.at = new Vector2(0f, 10f);
        said = talker.Step(40.0, one, S);
        Assert.AreEqual(TalkKind.Refused, said[0].line.kind, "walking off with it not taken refuses it");
        Assert.AreEqual(AskState.Offered, ask.state);
        Assert.IsEmpty(journal.asks);
    }

    [Test]
    public void TheTokenGivenBackWithTheAskDoneIsThankedAndPaidFromTheTownsChest()
    {
        var talker = Meet("salt", out var who, out var ask, out var journal);
        var chest = new Hoard(HoardKind.Chest);
        chest.coins = 1000;
        talker.chest = chest;
        var purse = new Hoard(HoardKind.Purse);
        var a = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.up, purse = purse };
        var one = new List<Hearer> { a };
        journal.Take(ask, 0.0);
        WaveSaid(talker, a, one, 0.0);
        a.givesToken = ask.id;
        var said = talker.Step(1.0, one, S);
        Assert.AreEqual(TalkKind.No, said[0].line.kind, "not done yet");
        Assert.AreEqual(0, purse.coins);
        ask.state = AskState.Done;
        said = talker.Step(2.0, one, S);
        Assert.AreEqual(TalkKind.Done, said[0].line.kind);
        StringAssert.Contains("one gold, two silver and three bronze", said[0].line.words.ToLowerInvariant());
        Assert.AreEqual(123, purse.coins, "paid into the purse");
        Assert.AreEqual(1000 - 123, chest.coins, "from the town's chest");
        Assert.AreEqual(AskState.Paid, ask.state);
    }

    static (Hearer a, List<Hearer> one, Hoard purse) GivesTheTokenBack(Talker talker, Ask ask)
    {
        var purse = new Hoard(HoardKind.Purse);
        var a = new Hearer { id = 0, at = new Vector2(0f, 28f), facing = Vector2.up, purse = purse };
        var one = new List<Hearer> { a };
        WaveSaid(talker, a, one, 0.0);
        a.givesToken = ask.id;
        return (a, one, purse);
    }

    [Test]
    public void AChestShortOfTheRewardIsThankedWithWhatItPaid()
    {
        var talker = Meet("salt", out _, out var ask, out var journal);
        talker.chest = new Hoard(HoardKind.Chest) { coins = 50 };
        journal.Take(ask, 0.0);
        ask.state = AskState.Done;
        var (_, one, purse) = GivesTheTokenBack(talker, ask);
        var said = talker.Step(2.0, one, S);
        Assert.AreEqual(TalkKind.Done, said[0].line.kind);
        Assert.AreEqual(50, purse.coins, "all the chest had");
        StringAssert.Contains(TalkWords.Coins(50), said[0].line.words.ToLowerInvariant(), "names what it paid");
        StringAssert.DoesNotContain("one gold", said[0].line.words.ToLowerInvariant(), "not the reward it could not pay");
        said = talker.Step(2.0 + S.repeatSeconds, one, S);
        Assert.AreNotEqual(TalkKind.Done, said.Count > 0 ? said[0].line.kind : TalkKind.Nod, "paid once, not thanked with the pay again");
    }

    [Test]
    public void ADeliverysTokenIsSentOnByItsGiverAndPaidWhereItIsDelivered()
    {
        var talker = Meet("salt", out _, out var ask, out var journal);
        ask.onDelivery = true;
        talker.chest = new Hoard(HoardKind.Chest) { coins = 1000 };
        journal.Take(ask, 0.0);
        ask.state = AskState.Done;
        Assert.AreEqual(2, ask.PaysAt);
        var (_, one, purse) = GivesTheTokenBack(talker, ask);
        var said = talker.Step(2.0, one, S);
        Assert.AreEqual(TalkKind.WayFar, said[0].line.kind, "its giver sends them on to where it pays");
        StringAssert.Contains("Eastisle", said[0].line.words);
        Assert.AreEqual(0, purse.coins);
        Assert.AreEqual(AskState.Done, ask.state);

        var there = TalkTests.Little("salt");
        there.place = 2;
        var chestThere = new Hoard(HoardKind.Chest) { coins = 1000 };
        var far = new Talker(Townsfolk.Of(there)[7], new Vector2(0f, 30f)) { journal = journal, chest = chestThere, graph = new StreetGraph(there, S) };
        var (_, oneThere, _) = GivesTheTokenBack(far, ask);
        oneThere[0].purse = purse;
        said = far.Step(2.0, oneThere, S);
        Assert.AreEqual(TalkKind.Done, said[0].line.kind, "thanked where it is delivered");
        Assert.AreEqual(123, purse.coins, "and paid there");
        Assert.AreEqual(1000 - 123, chestThere.coins, "from that town's chest");
        Assert.AreEqual(AskState.Paid, ask.state);
    }

    [Test]
    public void AReasonIsSaidInPassingAMurmurUnlessCloseAndNeverAgainToOnePlayerWithinTenMinutes()
    {
        var t = Little("rookery");
        var people = Townsfolk.Of(t);
        var memory = new TalkMemory();
        var one = new Talker(people[3], new Vector2(0f, 30f)) { reason = "Birds in. Nets up.", memory = memory };
        var two = new Talker(people[4], new Vector2(0f, 60f)) { reason = "Birds in. Nets up.", memory = memory };
        var a = new Hearer { id = 0, at = new Vector2(0f, 30f - S.passMetres + 1f), facing = Vector2.right };
        var b = new Hearer { id = 1, at = new Vector2(0f, 30f + S.passMetres + 3f), facing = Vector2.right };
        var both = new List<Hearer> { a, b };
        var said = one.Step(0.0, both, S);
        Assert.AreEqual(TalkKind.Reason, said[0].line.kind, "said as they pass");
        Assert.AreEqual(0, said[0].to);
        Assert.IsEmpty(said[0].words, "a passer-by not close hears only the murmur");
        CollectionAssert.AreEquivalent(new[] { 0, 1 }, said[0].murmur);
        Assert.IsEmpty(one.Step(1.0, both, S), "now and then, not every step");
        a.at = new Vector2(0f, 60f - S.passWordsMetres + 0.5f);
        b.at = new Vector2(100f, 100f);
        said = two.Step(2.0, both, S);
        Assert.AreEqual(TalkKind.Reason, said[0].line.kind);
        CollectionAssert.AreEqual(new[] { 0 }, said[0].words, "close, they read it");
        Assert.IsEmpty(two.Step(2.0 + S.reasonEverySeconds, both, S), "the same words are not said again to them by anyone");
        Assert.IsEmpty(one.Step(2.0 + S.reasonEverySeconds, new List<Hearer> { new Hearer { id = 0, at = new Vector2(0f, 31f) } }, S));
        said = two.Step(2.0 + S.repeatSeconds, both, S);
        Assert.AreEqual(TalkKind.Reason, said[0].line.kind, "ten minutes on, they may hear it again");
    }

    [Test]
    public void EachCitysMurmurHasItsOwnRhythm()
    {
        var timing = new Dictionary<string, (float secondsASyllable, float pitch, float loud)>();
        foreach (var v in CityVoices.All.Concat(CityVoices.Proposed))
        {
            Assert.IsNotNull(v.murmur, v.id);
            var t = Little(v.id);
            var p = Townsfolk.Of(t).First(x => x.age == AgeBand.Grown);
            var line = new TalkLine { kind = TalkKind.Heard, who = p, moment = 7, words = "The wind is getting up by noon. Twelve jars, then home?" };
            var beats = Murmur.Of(line);
            int syllables = line.words.Split(' ').Sum(Murmur.Syllables);
            Assert.AreEqual(syllables + (int)v.murmur.lead, beats.Count, $"{v.id}: a beat a syllable");
            for (int k = 1; k < beats.Count; k++) Assert.That(beats[k].at, Is.GreaterThanOrEqualTo(beats[k - 1].End - 1e-5f), $"{v.id}: beats in order");
            CollectionAssert.AreEqual(beats.Select(x => x.at), Murmur.Of(line).Select(x => x.at), $"{v.id}: the same line, the same murmur");
            var child = Townsfolk.Of(t).First(x => x.age == AgeBand.Child);
            Assert.Greater(Murmur.Of(new TalkLine { who = child, moment = 7, words = line.words }).Average(x => x.pitch), beats.Average(x => x.pitch) + 1f, $"{v.id}: a child speaks higher");
            Assert.That(beats[beats.Count - 1].pitch - beats[beats.Count - 3].pitch, Is.EqualTo(v.murmur.question).Within(0.01f), $"{v.id}: a question's end");
            Assert.IsEmpty(Murmur.Of(Speech.Nod(p, 0.0, S)), $"{v.id}: a nod is silent");
            float pace = Murmur.Seconds(beats) / beats.Count;
            timing[v.id] = (pace, beats.Average(x => x.pitch) - Murmur.PitchOf(p), beats.Average(x => x.loud));
            TestContext.Out?.WriteLine($"{v.id}: {beats.Count} beats in {Murmur.Seconds(beats):0.00} s, {pace:0.000} s a beat, pitch {timing[v.id].pitch:+0.0;-0.0}, loud {timing[v.id].loud:0.00}");
        }
        Assert.AreEqual(timing.Count, timing.Values.Select(x => (System.Math.Round(x.secondsASyllable, 3), System.Math.Round(x.pitch, 1), System.Math.Round(x.loud, 2))).Distinct().Count(), "no two cities murmur alike");
        Assert.Less(timing["hulks"].secondsASyllable, timing["bone"].secondsASyllable * 0.6f, "the hagglers fast, the echo slow");
        Assert.Greater(timing["rookery"].loud, timing["giant"].loud * 2f, "the cliff shouts over the birds, the giant's back hushes");
        Assert.Greater(timing["peak"].loud, timing["hollow"].loud * 1.8f, "the peak throws its words at the wind, the hollow keeps them near");
        Assert.Greater(timing["hollow"].secondsASyllable, timing["peak"].secondsASyllable * 1.3f, "the hollow slow, the peak short");
        Assert.Greater(timing["peak"].pitch, timing["hollow"].pitch + 4f, "the peak up, the hollow low");
        var salt = Townsfolk.Of(Little("salt"))[2];
        var counted = Murmur.Of(new TalkLine { who = salt, moment = 3, words = "Twelve jars." });
        Assert.That(counted[1].at - counted[0].End, Is.GreaterThanOrEqualTo(CityVoice.Of("salt").murmur.afterNumber), "the salt city pauses after a number");
        Assert.AreEqual(1, Murmur.Syllables("jar"));
        Assert.AreEqual(2, Murmur.Syllables("twenty"));
        Assert.AreEqual(1, Murmur.Syllables("home"));
        Assert.AreEqual(3, Murmur.Syllables("twenty-one"));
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
        var voices = CityVoices.All.Concat(CityVoices.Villages).Concat(CityVoices.Proposed).ToList();
        CollectionAssert.AreEquivalent(folders.Where(f => File.Exists(Path.Combine(root, "docs", "design", "cities", f, "voice.json"))), voices.Select(v => v.id));
        foreach (var v in voices)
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
            Assert.AreEqual((t.GetProperty("shore").GetString(), t.GetProperty("shoreWaits").GetString(), t.GetProperty("shoreEcho").GetString(), t.GetProperty("cloth").GetString()), (v.shore, v.shoreWaits, v.shoreEcho, v.cloth), v.id);
            CollectionAssert.AreEqual(List(t.GetProperty("never")), v.never, v.id);
            foreach (var w in t.GetProperty("weather").EnumerateObject()) CollectionAssert.AreEqual(List(w.Value), v.weather[w.Name], v.id);
            if (!CityVoices.All.Contains(v)) continue;
            var theme = CityThemes.Find(v.plan);
            Assert.IsNotNull(theme, $"{v.id}'s plan id {v.plan} is no theme");
            Assert.AreEqual(theme.name, v.name, v.id);
        }
    }
}
