// The talks of a whole place (#1567, TalkRound): which of three standing close a raised hand is meant for, one hand one person and one person one hand, a talk open while the hand is up and ended once the line is out when it is lowered, a lowered hand held out still asking the way, nobody talking while they run from the rain, only a nod, and a talk broken off by it, a wave from further off hailed back and opening the talk once one is near, a sleeper only stirring, a child and somebody laden soon done, one voice calling out at a time, and the few numbers sent making the same words on another machine.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class TalkRoundTests
{
    static readonly TalkSettings S = TalkSettings.InPlay;

    Folk folk;
    TalkRound round;
    TalkStand[] stands;
    double now;

    [SetUp]
    public void Stood()
    {
        folk = new Folk(TalkTests.Little("home"));
        round = new TalkRound(folk);
        stands = folk.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = TalkMood.Free, part = -1 }).ToArray();
        now = 100.0;
    }

    static Hearer Me(int id = 0, bool up = true, bool out_ = false, float x = 0f, float y = 0f, float toward = 0f) => new() { id = id, at = new Vector2(x, y), facing = new Vector2(Mathf.Sin(toward * Mathf.Deg2Rad), Mathf.Cos(toward * Mathf.Deg2Rad)), waving = up, handOut = out_ };

    void Stand(int who, float x, float y, TalkMood mood = TalkMood.Free) => stands[who] = new TalkStand { at = new Vector2(x, y), mood = mood, part = -1 };

    List<TalkSent> Run(double seconds, params Hearer[] who)
    {
        var all = new List<TalkSent>();
        for (double until = now + seconds; now < until; now += 0.2) all.AddRange(round.Step(now, stands, who));
        return all;
    }

    static int Opened(IEnumerable<TalkSent> all) => all.Where(s => s.kind == TalkSent.Opens).Select(s => s.person).DefaultIfEmpty(-1).First();

    [Test]
    public void OfThreeStandingCloseTheOneLookedAtIsMeant()
    {
        Stand(3, -0.9f, 3f);
        Stand(4, 0f, 3.2f);
        Stand(5, 0.9f, 3f);
        Assert.AreEqual(4, round.Meant(Me(), stands));
        Assert.AreEqual(3, round.Meant(Me(toward: -17f), stands));
        Assert.AreEqual(5, round.Meant(Me(toward: 17f), stands));
        Assert.AreEqual(-1, round.Meant(Me(toward: 180f), stands));
        Stand(3, 60f, 0f);
        Stand(5, 70f, 0f);
        Stand(4, 0f, 5.3f);
        Assert.AreEqual(-1, round.Meant(Me(toward: 0f, x: 0f, y: -1f), stands), "past five metres nobody is meant");
        Stand(3, -0.9f, 3f);
        Stand(4, 0f, 3.2f);
        Stand(5, 0.9f, 3f);
        var sent = Run(1.0, Me(toward: 17f));
        Assert.AreEqual(5, Opened(sent));
        Assert.AreEqual(1, sent.Count(s => s.kind == TalkSent.Opens));
    }

    [Test]
    public void TheTalkIsOpenWhileTheHandIsUpAndEndsAfterTheLineWhenItIsLowered()
    {
        Stand(4, 0f, 3f);
        var up = Run(12.0, Me());
        Assert.AreEqual(TalkKind.Greeting, (TalkKind)up.First(s => s.IsLine).kind);
        Assert.IsFalse(up.Any(s => s.kind == TalkSent.Ends), "the hand is up");
        Assert.GreaterOrEqual(up.Count(s => s.IsLine), 2);
        var down = Run(8.0, Me(up: false));
        Assert.AreEqual(1, down.Count(s => s.kind == TalkSent.Ends));
        Assert.IsTrue(down.Any(s => s.kind == (int)TalkKind.LeaveTaking));
        Assert.IsEmpty(Run(20.0, Me(up: false)).Where(s => s.IsLine && s.kind != (int)TalkKind.Nod), "and that is all");
    }

    [Test]
    public void AnEarlierSaveOpenedInTheSameEveningFindsThemTalkingAsEver()
    {
        Stand(4, 0f, 3f);
        now = 1000.0;
        var before = Run(12.0, Me());
        round.ClockWentBack(now, now - 600.0);
        now -= 600.0;
        var back = Run(12.0, Me());
        Assert.AreEqual(1, back.Count(s => s.kind == TalkSent.Ends), "the talk of the evening that is no more is over");
        Assert.AreEqual(4, Opened(back));
        CollectionAssert.AreEqual(before.Where(s => s.IsLine).Select(s => s.kind), back.Where(s => s.IsLine).Select(s => s.kind), "and they say what they said then");
    }

    [Test]
    public void NoLineBeginsBeforeTheOneBeforeItIsOut()
    {
        Stand(4, 0f, 3f);
        round.sign = TalkSign.WindRising;
        var lines = Run(25.0, Me()).Where(s => s.IsLine).ToList();
        Assert.GreaterOrEqual(lines.Count, 3);
        for (int i = 1; i < lines.Count; i++)
            Assert.GreaterOrEqual(lines[i].at, lines[i - 1].at + Murmur.Seconds(Murmur.Said(lines[i - 1].Said(folk, stands[4].at, S))) - 0.01);
    }

    [Test]
    public void AQuickWaveIsGreetedBeforeItIsLeft()
    {
        Stand(4, 0f, 3f);
        var sent = Run(0.4, Me());
        sent.AddRange(Run(8.0, Me(up: false)));
        CollectionAssert.AreEqual(new[] { TalkSent.Opens, (int)TalkKind.Greeting, (int)TalkKind.LeaveTaking, TalkSent.Ends }, sent.Select(s => s.kind));
    }

    [Test]
    public void AHandLoweredToPointAsksTheWayAndTheTalkGoesOn()
    {
        Stand(4, 0f, 3f);
        Run(3.0, Me());
        var sent = Run(3.0, Me(up: false, out_: true));
        Assert.IsTrue(sent.Any(s => s.kind is (int)TalkKind.Way or (int)TalkKind.WayFar or (int)TalkKind.Unknown));
        Assert.IsFalse(sent.Any(s => s.kind == TalkSent.Ends));
        var line = sent.First(s => s.kind is (int)TalkKind.Way or (int)TalkKind.WayFar or (int)TalkKind.Unknown);
        Assert.IsNotEmpty(line.Said(folk, stands[4].at, S).words);
    }

    [Test]
    public void AHandHeldOutTowardAnIslandAsksTheWayOverTheSea()
    {
        folk.town.neighbours.Clear();
        folk.town.neighbours.Add(new TalkNeighbour { place = 9, name = "Vamote", offset = Quaternion.Euler(0f, 0f, 0f) * new Vector3(0f, 7000f, 0f) });
        folk.town.spots.RemoveAll(s => Vector2.Angle(Vector2.up, s.at - new Vector2(0f, 0f)) < 40f);
        Stand(4, 0f, 3f);
        Run(3.0, Me());
        var far = Run(2.0, Me(up: false, out_: true)).First(s => s.kind == (int)TalkKind.WayFar);
        Assert.AreEqual(0, far.about);
        StringAssert.Contains("Vamote", far.Said(folk, stands[4].at, S).words);
    }

    [Test]
    public void WhoRunsFromTheRainOnlyNodsAndATalkIsBrokenOffByIt()
    {
        Stand(4, 0f, 3f, TalkMood.Hurrying);
        CollectionAssert.AreEqual(new[] { (int)TalkKind.Nod }, Run(5.0, Me()).Select(s => s.kind), "they saw it");
        Stand(4, 0f, 3f);
        Assert.AreEqual(4, Opened(Run(1.0, Me(up: false)).Concat(Run(2.0, Me()))));
        Stand(4, 0f, 3f, TalkMood.Hurrying);
        var sent = Run(5.0, Me());
        CollectionAssert.AreEqual(new[] { TalkSent.Ends }, sent.Select(s => s.kind), "no word of leave: they are off");
    }

    [Test]
    public void ASleeperStirsAndSaysNothingAndSomebodyAwakeIsMeantBeforeThem()
    {
        Stand(4, 0f, 2f, TalkMood.Asleep);
        CollectionAssert.AreEqual(new[] { TalkSent.Stirs }, Run(6.0, Me()).Select(s => s.kind));
        Run(0.4, Me(up: false));
        Stand(5, 0.8f, 4f);
        Assert.AreEqual(5, Opened(Run(1.0, Me())));
    }

    [Test]
    public void AWaveFromFurtherOffIsHailedBackAndOpensTheTalkOnceNear()
    {
        Stand(4, 0f, 11f);
        var far = Run(6.0, Me());
        CollectionAssert.AreEqual(new[] { (4, (int)TalkKind.Greeting) }, far.Select(s => (s.person, s.kind)), "hailed back once, no talk yet");
        Assert.AreEqual(4, Opened(Run(1.0, Me(y: 7f))), "the hand still up, one walks up to them");
        Run(8.0, Me(up: false, y: 7f));
        CollectionAssert.IsEmpty(Run(6.0, Me(y: -30f)), "nobody near, nobody answers");
    }

    [Test]
    public void AHandAskewIsStillMeantForWhoIsNear()
    {
        Stand(4, 0f, 3f);
        Assert.AreEqual(4, Opened(Run(1.0, Me(toward: 35f))));
    }

    [Test]
    public void SomebodyInAnothersTalkNodsToASecondHand()
    {
        Stand(4, 0f, 3f);
        Run(1.0, Me());
        var sent = Run(1.0, Me(), Me(1, x: 0.4f));
        CollectionAssert.AreEqual(new[] { (4, (int)TalkKind.Nod) }, sent.Where(s => s.to == 1).Select(s => (s.person, s.kind)));
    }

    [TestCase(TalkMood.Working)]
    [TestCase(TalkMood.Laden)]
    [TestCase(TalkMood.Child)]
    public void WhoHasTheirHandsFullAnswersToo(TalkMood mood)
    {
        Stand(4, 0f, 3f, mood);
        Assert.AreEqual((int)TalkKind.Greeting, Run(1.0, Me()).First(s => s.IsLine).kind);
    }

    [TestCase(TalkMood.Child, 2)]
    [TestCase(TalkMood.Laden, 3)]
    public void AChildAndSomebodyLadenAreSoonDoneThoughTheHandIsUp(TalkMood mood, int lines)
    {
        Stand(4, 0f, 3f, mood);
        var sent = Run(30.0, Me());
        Assert.AreEqual(1, sent.Count(s => s.kind == TalkSent.Ends));
        Assert.LessOrEqual(sent.TakeWhile(s => s.kind != TalkSent.Ends).Count(s => s.IsLine), lines + 1);
    }

    [Test]
    public void OnePersonIsNotTakenFromSomebodyElsesTalk()
    {
        Stand(4, 0f, 3f);
        Stand(5, 1.2f, 3.4f);
        Run(1.0, Me());
        var second = Me(1, x: 0.4f);
        var sent = Run(1.0, Me(), second);
        Assert.AreEqual(5, Opened(sent.Where(s => s.to == 1)));
        Assert.AreEqual(0, round.talkers[4].talkingTo);
        Assert.AreEqual(1, round.talkers[5].talkingTo);
    }

    [Test]
    public void ADangerIsCalledOutByOneVoiceNotByAll()
    {
        for (int i = 3; i < 12; i++) Stand(i, -4f + i, 6f);
        round.sign = TalkSign.WindRising;
        var calls = Run(60.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Weather).ToList();
        Assert.AreEqual(1, calls.Count);
        Assert.AreEqual(TalkSign.WindRising, (TalkSign)calls[0].about);
        Assert.IsNotEmpty(calls[0].Said(folk, Vector2.zero, S).words);
    }

    [Test]
    public void WhatIsSentMakesTheSameWordsAndMurmurOnAnotherMachine()
    {
        Stand(4, 0f, 3f);
        round.sign = TalkSign.Fog;
        var there = new Folk(TalkTests.Little("home"));
        var lines = Run(20.0, Me()).Where(s => s.IsLine).ToList();
        Assert.GreaterOrEqual(lines.Count, 3);
        foreach (var s in lines)
        {
            TalkLine a = s.Said(folk, stands[4].at, S), b = s.Said(there, stands[4].at, S);
            Assert.AreEqual(a.ToString(), b.ToString());
            CollectionAssert.AreEqual(Murmur.Said(a).Select(x => (x.at, x.pitch)), Murmur.Said(b).Select(x => (x.at, x.pitch)));
        }
    }

    [Test]
    public void ALeanedLineTakesAsLongAsItsRhythmSaysAndSoundsEveryWord()
    {
        var line = new TalkLine { who = folk.people[4], moment = 3, words = "The wind is getting up by noon. Twelve jars, then home?" };
        List<MurmurBeat> of = Murmur.Of(line), said = Murmur.Said(line);
        Assert.AreEqual(Murmur.Seconds(of), Murmur.Seconds(said), 1e-3f);
        CollectionAssert.AreEqual(Enumerable.Range(0, 11), said.Select(b => b.word).Distinct());
        Assert.AreEqual(2, said.Count(b => b.ends));
        Assert.Greater(said.Where(b => b.ends).Min(b => b.seconds), said.Where(b => b.small).Max(b => b.seconds) * 1.5f);
        foreach (var word in new[] { "sea", "harbour", "quayside", "thirty-two", "--", "people" }) Assert.AreEqual(Murmur.Syllables(word), Murmur.Sounds(word).Count, word);
    }

    static readonly ShoreTold Told = new() { number = 7, from = 1, to = 2, at = Vector2.zero, toward = new Vector2(-4000f, 1450f), biome = "palms", sign = "a still cloud" };

    [Test, NonParallelizable]
    public void ARaisedHandIsToldTheShoreThisPlaceKnowsAndAnotherMachineHasTheSameWords()
    {
        KnownHere.From = _ => Told;
        KnownHere.Numbered = n => n == 7 ? Told : null;
        try
        {
            Stand(4, 0f, 3f);
            var sent = Run(40.0, Me());
            var shore = sent.Single(s => s.kind == (int)TalkKind.Shore);
            Assert.AreEqual(4, shore.person);
            var there = shore.Said(new Folk(TalkTests.Little("home")), Vector2.zero, S);
            Assert.AreEqual("Two hands right of where the sun goes down. You will see a cloud that does not move.", there.words);
            Run(8.0, Me(up: false));
            Assert.IsEmpty(Run(30.0, Me()).Where(s => s.kind == (int)TalkKind.Shore), "not the same shore twice from one mouth");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void WhoeverStandsNearestSaysWhatTheBoardAsksAtOnceAndWhatTheySayToTheChart()
    {
        KnownHere.Board.Question = place => $"What is on {place}?";
        KnownHere.Board.Answer = place => place == 9 ? "Goats." : null;
        try
        {
            Stand(4, 0f, 7f);
            Stand(5, 0f, 9f);
            Run(1.0, Me(up: false));
            round.SaysOfTheBoard(0, TalkKind.Sent, 9, now);
            round.SaysOfTheBoard(0, TalkKind.Answered, 9, now);
            var said = Run(8.0, Me(up: false)).Where(s => s.kind is (int)TalkKind.Sent or (int)TalkKind.Answered).ToList();
            CollectionAssert.AreEqual(new[] { (4, "What is on 9?"), (4, "Goats.") }, said.Select(s => (s.person, s.Said(folk, Vector2.zero, S).words)));
            round.SaysOfTheBoard(0, TalkKind.Answered, 3, now);
            Assert.IsEmpty(Run(5.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Answered), "with nothing to say nobody says anything");
            Stand(4, 0f, 40f);
            Stand(5, 0f, 40f);
            round.SaysOfTheBoard(0, TalkKind.Sent, 9, now);
            Run(SaidOfTheBoard.WaitsFor + 1.0, Me(up: false));
            Stand(4, 0f, 4f);
            Assert.IsEmpty(Run(5.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Sent), "too late to be said");
            Stand(4, 0f, 40f);
            round.SaysOfTheBoard(0, TalkKind.Sent, 9, now);
            round.ClockWentBack(now, now - 5.0);
            now -= 5.0;
            Stand(4, 0f, 4f);
            Assert.IsEmpty(Run(5.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Sent), "asked for in an evening that is no more");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void WhoeverIsOwedAShoreIsToldItOnceByTheFirstGrownOneNearWithNobodyAsking()
    {
        KnownHere.From = _ => Told;
        KnownHere.Numbered = n => n == 7 ? Told : null;
        try
        {
            Stand(4, 0f, 40f);
            round.Tells(-1, 0, TalkKind.Shore);
            Assert.IsEmpty(Run(10.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Shore), "nobody near");
            Stand(4, 0f, 4f);
            var said = Run(20.0, Me(up: false)).Single(s => s.kind == (int)TalkKind.Shore);
            Assert.AreEqual((4, 0, 7), (said.person, said.to, said.about));
            Assert.IsEmpty(Run(30.0, Me(up: false)).Where(s => s.kind == (int)TalkKind.Shore), "once");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    static readonly ShoreTold Second = new() { number = 8, from = ~1L, to = 3, at = Vector2.zero, toward = new Vector2(0f, -6000f), biome = "downs", sign = "the land" };

    static void KnowsTwo()
    {
        KnownHere.From = _ => Told;
        KnownHere.Two.Other = _ => Second;
        KnownHere.Numbered = n => n == 7 ? Told : n == 8 ? Second : null;
    }

    int[] GrownPair()
    {
        var grown = folk.people.Where(p => p.age != AgeBand.Child).Select(p => p.index).ToArray();
        return new[] { grown.First(i => i % 2 == 0), grown.First(i => i % 2 == 1) };
    }

    [Test, NonParallelizable]
    public void TwoFriendsWhoSpeakWithTwoPeopleComeAwayWithTwoShores()
    {
        KnowsTwo();
        try
        {
            var pair = GrownPair();
            var heard = new List<int>();
            foreach (int who in pair)
            {
                Stand(who, 0f, 3f);
                heard.Add(Run(30.0, Me()).Single(s => s.kind == (int)TalkKind.Shore).about);
                Run(8.0, Me(up: false));
                Stand(who, 500f, 500f);
            }
            CollectionAssert.AreEqual(new[] { 7, 8 }, heard);
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void ByTheFireTheOtherAnswersWithTheOtherShore()
    {
        KnowsTwo();
        int overheard = -1;
        KnownHere.Overheard = () => overheard;
        KnownHere.Overhears = e => overheard = e;
        try
        {
            now = S.TimeOf(3, 19f);
            var pair = GrownPair();
            stands[pair[0]] = new TalkStand { at = new Vector2(0f, 4f), mood = TalkMood.Free, part = -1, byFire = true };
            stands[pair[1]] = new TalkStand { at = new Vector2(1.5f, 4.5f), mood = TalkMood.Free, part = -1, byFire = true };
            var sent = Run(25.0, Me(up: false, toward: 180f));
            CollectionAssert.AreEquivalent(new[] { 7, 8 }, sent.Where(s => s.kind == (int)TalkKind.Shore).Select(s => s.about));
            Assert.IsEmpty(sent.Where(s => s.kind == (int)TalkKind.Echo));
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void AShoreIsToldWithItsQuestionAndOnceTheyAreHomeItIsPutAgainAndAnsweredAWhileLater()
    {
        KnownHere.From = _ => Told;
        KnownHere.Numbered = n => n == 7 ? Told : null;
        KnownHere.Two.Question = n => n == 7 ? "So what do they sit under?" : null;
        KnownHere.Two.Answer = _ => "Oaks.";
        int open = 0;
        KnownHere.Two.ToAnswer = _ => open;
        KnownHere.Two.Answers = _ => open = 0;
        try
        {
            Stand(4, 0f, 3f);
            var told = Run(30.0, Me()).Where(s => s.kind is (int)TalkKind.Shore or (int)TalkKind.Wonders or (int)TalkKind.Settles).Select(s => s.kind).ToList();
            CollectionAssert.AreEqual(new[] { (int)TalkKind.Shore, (int)TalkKind.Wonders }, told);
            Run(8.0, Me(up: false));
            open = 7;
            var home = Run(40.0, Me(up: false)).Where(s => s.kind is (int)TalkKind.Wonders or (int)TalkKind.Settles).ToList();
            CollectionAssert.AreEqual(new[] { "So what do they sit under?", "Oaks." }, home.Select(s => s.Said(folk, Vector2.zero, S).words));
            Assert.Greater(home[1].at - home[0].at, ThreeHours.ThinksFor, "time for the two who have been to say it first");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void AnAnswerNobodyStayedForIsAskedForAgain()
    {
        KnownHere.Two.Question = _ => "What was there?";
        KnownHere.Two.Answer = _ => "Goats.";
        int open = 7;
        KnownHere.Two.ToAnswer = _ => open;
        KnownHere.Two.Answers = _ => open = 0;
        try
        {
            Stand(4, 0f, 3f);
            for (int k = 0; k < 100 && !Run(0.2, Me(up: false)).Exists(s => s.kind == (int)TalkKind.Wonders); k++) { }
            Assert.IsEmpty(Run(30.0, Me(up: false, y: -80f)).Where(s => s.kind == (int)TalkKind.Settles));
            Assert.AreEqual(7, open);
            Assert.AreEqual(1, Run(60.0, Me(up: false)).Count(s => s.kind == (int)TalkKind.Settles));
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void AThingFromAFarShoreIsKnownByWhoeverIsNearAndSpokenOfOnce()
    {
        round.book = new SpokenBook();
        KnownHere.Two.Found = thing => thing == 9 ? "The red one last." : null;
        try
        {
            Stand(4, 0f, 3f);
            var with = Me(up: false);
            with.holds = 9;
            var said = Run(40.0, with).Where(s => s.kind == (int)TalkKind.Knows).ToList();
            Assert.AreEqual(1, said.Count);
            Assert.AreEqual("The red one last.", said[0].Said(folk, Vector2.zero, S).words);
            with.holds = 5;
            Assert.IsEmpty(Run(40.0, with).Where(s => s.kind == (int)TalkKind.Knows), "a thing nobody knows");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void ByTheFireOneTellsAnotherOnceAnEveningAndOnlyWhenSomebodyIsThereToOverhear()
    {
        int overheard = -1;
        KnownHere.From = _ => Told;
        KnownHere.Overheard = () => overheard;
        KnownHere.Overhears = e => overheard = e;
        try
        {
            now = S.TimeOf(3, 19f);
            var grown = folk.people.Where(p => p.age != AgeBand.Child).Select(p => p.index).Take(2).ToArray();
            stands[grown[0]] = new TalkStand { at = new Vector2(0f, 4f), mood = TalkMood.Free, part = -1, byFire = true };
            stands[grown[1]] = new TalkStand { at = new Vector2(1.5f, 4.5f), mood = TalkMood.Free, part = -1, byFire = true };
            Assert.IsEmpty(Run(20.0, Me(up: false, y: -60f)).Where(s => s.IsLine), "nobody by");
            var sent = Run(25.0, Me(up: false, toward: 180f));
            var says = sent.Single(s => s.kind == (int)TalkKind.Shore);
            var back = sent.Single(s => s.kind == (int)TalkKind.Echo);
            Assert.AreEqual((says.person, KnownHere.Neighbour + back.person), (back.to - KnownHere.Neighbour, says.to));
            Assert.Greater(back.at, says.at + 2.0);
            Assert.IsEmpty(Run(60.0, Me(up: false, toward: 180f)).Where(s => s.kind == (int)TalkKind.Shore), "once an evening");
            now = S.TimeOf(4, 12f);
            Assert.IsEmpty(Run(20.0, Me(up: false, toward: 180f)).Where(s => s.kind == (int)TalkKind.Shore), "not at noon");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void ARaisedHandIsToldOnceThatAClothLiesOnTheBoard()
    {
        KnownHere.Cloth = _ => 1;
        try
        {
            Stand(4, 0f, 3f);
            var cloth = Run(40.0, Me()).Single(s => s.kind == (int)TalkKind.Cloth);
            Assert.AreEqual((4, 1), (cloth.person, cloth.about));
            Assert.AreEqual("There is a cloth on the board. It is not ours.", cloth.Said(new Folk(TalkTests.Little("home")), Vector2.zero, S).words, "another machine makes the same words");
            Run(8.0, Me(up: false));
            Assert.IsEmpty(Run(30.0, Me()).Where(s => s.kind == (int)TalkKind.Cloth), "not twice from one mouth");
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test, NonParallelizable]
    public void WhoeverSitsByTheFireSaysWhyOnceToTheOneWhoSitsNearest()
    {
        int unsaid = 1;
        KnownHere.WhyUnsaid = () => unsaid;
        KnownHere.SaysWhy = n => unsaid = 0;
        try
        {
            now = S.TimeOf(3, 12f);
            int grown = folk.people.First(p => p.age != AgeBand.Child).index;
            stands[grown] = new TalkStand { at = new Vector2(0f, 4f), mood = TalkMood.Free, part = -1, byFire = true };
            Assert.IsEmpty(Run(20.0, Me(up: false, toward: 180f)).Where(s => s.kind == (int)TalkKind.Why), "not at noon");
            now = S.TimeOf(3, 19f);
            Assert.IsEmpty(Run(20.0, Me(up: false, y: -60f)).Where(s => s.kind == (int)TalkKind.Why), "nobody of the crew by");
            var why = Run(40.0, Me(id: 2, up: false, toward: 180f)).Single(s => s.kind == (int)TalkKind.Why);
            Assert.AreEqual((grown, 2, true, 0), (why.person, why.to, why.read, unsaid));
            Assert.AreEqual(ClothWords.Whys[0], why.Said(folk, Vector2.zero, S).words);
        }
        finally
        {
            KnownHere.Reset();
        }
    }

    [Test]
    public void TheGiftsWordsAreEachPeoplesOwnAndNeverSayHowLongItWas()
    {
        var voices = CityVoices.All.Concat(CityVoices.Villages).Select(v => v.id).ToArray();
        var said = voices.Select(ClothWords.Lies).ToArray();
        Assert.AreEqual(voices.Length, said.Distinct().Count());
        foreach (var words in said)
        {
            StringAssert.Contains("cloth", words.ToLowerInvariant());
            StringAssert.Contains("board", words.ToLowerInvariant());
            Assert.LessOrEqual(words.Split(' ').Length, 17, words);
        }
        foreach (var v in CityVoices.All)
            foreach (var never in v.never) StringAssert.DoesNotContain(never.ToLowerInvariant(), v.cloth.ToLowerInvariant(), v.id);
        foreach (var why in ClothWords.Whys) Assert.AreEqual(6, why.Split(' ').Length, why);
        Assert.AreEqual(VillageGift.Most, ClothWords.Whys.Distinct().Count(), "a different one each time");
        foreach (var words in said.Concat(ClothWords.Whys))
            foreach (var pity in new[] { "long", "late", "slow", "behind", "poor", "help", "day", "week", "coin", "silver", "bronze", "last" })
                Assert.IsFalse(words.ToLowerInvariant().Split(' ', '.', ',', '?').Contains(pity), $"{pity}: {words}");
    }

    [Test]
    public void WithNobodyTalkingARoundMakesOnlyTheListItHandsOver()
    {
        for (int i = 0; i < stands.Length; i++) Stand(i, 2f + 0.4f * (i * 5 % stands.Length), 6f);
        var hearers = new List<Hearer> { Me(up: false), Me(1, up: false, x: 1f) };
        Run(30.0, hearers.ToArray());
        const int Times = 500;
        long was = System.GC.GetAllocatedBytesForCurrentThread();
        for (int k = 0; k < Times; k++) round.Step(now, stands, hearers);
        long each = (System.GC.GetAllocatedBytesForCurrentThread() - was) / Times;
        TestContext.Out?.WriteLine($"{each} bytes a round");
        Assert.Less(each, 200);
    }
}
