// What people ask from their own hands (#1567): two or three a day over a hundred days, never of a good the board asks for that day, no person twice, always one that can be done at home, each said in its asker's own words in no more than two sentences and in this world's words; and the talk that goes with it: the token held out as the ask is said and waiting while the raised hand is lowered to take it, taken, given back, refused by walking off, the pay held out as the last thing is laid in the hand and as a hand is raised to them later, thanked for in a line of their own, all of it the same words on another machine from the few numbers sent.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class ErrandsTests
{
    static readonly TalkSettings S = TalkSettings.InPlay;

    static Folk Home() => new(TalkTowns.Home(HomeVillageLaid.PlanOf(IslandPlan.Home(1)), null));

    static readonly string[][] Boards = { new[] { "coconut", "fish" }, new[] { "coconut", "fish", "resin" }, new[] { "fish", "flax" }, new[] { "coconut" }, new string[0], new[] { "coconut", "fish", "flax", "resin" } };

    [Test]
    public void TwoOrThreeADayEachOnesOwnLackNeverTheBoards()
    {
        var folk = Home();
        var asked = new Dictionary<string, int>();
        var askers = new HashSet<int>();
        int three = 0;
        for (int day = 0; day < 100; day++)
        {
            var board = Boards[day % Boards.Length];
            var asks = Errands.Of(folk, day, day * S.daySeconds, S.daySeconds, board, p => p == day % 24);
            var again = Errands.Of(folk, day, day * S.daySeconds, S.daySeconds, board, p => p == day % 24);
            CollectionAssert.AreEqual(asks.Select(a => a.ToString()), again.Select(a => a.ToString()));
            Assert.That(asks.Count, Is.InRange(2, 3), $"day {day}");
            three += asks.Count == 3 ? 1 : 0;
            Assert.AreEqual(asks.Count, asks.Select(HandAsks.PersonOf).Distinct().Count());
            Assert.IsTrue(asks.Exists(a => Errands.IsNear(a.steps[0].what)), $"day {day}: nothing to do at home");
            foreach (var a in asks)
            {
                int person = HandAsks.PersonOf(a);
                Assert.AreNotEqual(day % 24, person, "busy");
                Assert.AreNotEqual(AgeBand.Child, folk.people[person].age);
                CollectionAssert.DoesNotContain(board, a.steps[0].what, $"day {day}");
                Assert.AreEqual((folk.people[person].name, Errands.Pays(a.steps[0].what) * a.steps[0].need), (a.by, a.reward.coins));
                Assert.Greater(a.reward.coins, 0);
                askers.Add(person);
                asked[a.steps[0].what] = (asked.TryGetValue(a.steps[0].what, out int n) ? n : 0) + 1;
            }
        }
        TestContext.Out?.WriteLine($"{three} days of three; {string.Join(", ", asked.Select(g => $"{g.Key} {g.Value}"))}; {askers.Count} askers");
        Assert.That(three, Is.InRange(25, 75));
        Assert.GreaterOrEqual(askers.Count, 13);
        Assert.AreEqual(5, asked.Count);
    }

    [Test]
    public void EachSaysTheirLackAndTheirPayInTheirOwnWords()
    {
        var folk = Home();
        var paid = new HashSet<string>();
        foreach (var p in folk.people)
        {
            var lines = OwnWords.Of(p);
            var lacks = lines.Where(l => l.lacks != null).ToList();
            if (p.age == AgeBand.Child || p.index == HomeCast.Viri)
            {
                Assert.IsEmpty(lacks, p.name);
                continue;
            }
            Assert.AreEqual((2, 1), (lacks.Count, lines.Count(l => l.paid)), p.name);
            foreach (var l in lacks)
            {
                Assert.Greater(Errands.Pays(l.lacks), 0, $"{p.name}: {l.lacks}");
                StringAssert.StartsWith(TalkWords.Number(l.lacking) + " ", l.words.StartsWith("a ") ? "one " : l.words);
                var ask = new Ask { id = Errands.HandId(0, p.index), archetype = "hand", giver = folk.town.place, words = OwnWords.Words(p, l), until = 2 * S.daySeconds };
                ask.steps.Add(new AskStep { what = l.lacks, need = l.lacking });
                ask.reward.coins = Errands.Pays(l.lacks) * l.lacking;
                var said = Speech.Ask(p, ask, 0.0, S);
                Assert.LessOrEqual(said.Sentences, S.mostSentences, said.words);
                StringAssert.DoesNotContain("{", said.words);
                TestContext.Out?.WriteLine($"{p.name}: {said.words}");
            }
            string thanks = Speech.Paid(p, 0.0, S).words;
            Assert.IsTrue(paid.Add(thanks), thanks);
            TestContext.Out?.WriteLine($"{p.name}, paying: {thanks}");
        }
        Assert.AreEqual(15, paid.Count);
    }

    const int Nek = 5;

    Folk folk;
    TalkRound round;
    TalkStand[] stands;
    Ask job;
    double now;

    [SetUp]
    public void Stood()
    {
        folk = Home();
        job = Errands.Of(folk, 0, 0.0, S.daySeconds, new string[0])[0];
        job = new Ask { id = Errands.HandId(0, Nek), archetype = "hand", by = "Nek", giver = folk.town.place, words = "two bundles of flax, the sail is short a hand", until = 3 * S.daySeconds };
        job.steps.Add(new AskStep { kind = DeedKind.Gave, what = "flax", where = folk.town.place, need = 2 });
        job.reward.coins = 16;
        round = new TalkRound(folk) { asked = p => p == Nek ? job : null };
        stands = folk.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = TalkMood.Free, part = -1 }).ToArray();
        stands[Nek] = new TalkStand { at = new Vector2(0f, 1.5f), mood = TalkMood.Free, part = -1 };
        now = 100.0;
    }

    static Hearer Me(bool up, float y = 0f) => new() { id = 0, at = new Vector2(0f, y), facing = Vector2.up, waving = up };

    List<TalkSent> Run(double seconds, params Hearer[] who)
    {
        var all = new List<TalkSent>();
        for (double until = now + seconds; now < until; now += 0.2) all.AddRange(round.Step(now, stands, who));
        return all;
    }

    static bool Has(IEnumerable<TalkSent> all, TalkKind kind) => all.Any(s => s.kind == (int)kind);

    [Test]
    public void TheTokenWaitsWhileTheHandComesDownToTakeIt()
    {
        var up = Run(9.0, Me(true));
        Assert.IsTrue(Has(up, TalkKind.Ask), string.Join(", ", up.Select(s => s.kind)));
        Assert.IsTrue(round.talkers[Nek].HoldsOut);
        var down = Run(6.0, Me(false));
        Assert.IsFalse(down.Any(s => s.kind == TalkSent.Ends), "it waits");
        job.state = AskState.Taken;
        round.Tells(Nek, 0, TalkKind.Taken);
        var taken = Run(8.0, Me(false));
        Assert.IsTrue(Has(taken, TalkKind.Taken));
        Assert.IsFalse(Has(taken, TalkKind.Refused));
        Assert.IsTrue(taken.Any(s => s.kind == TalkSent.Ends), "and then the talk is over");
        Assert.IsFalse(round.talkers[Nek].HoldsOut);
    }

    [Test]
    public void LeftInTheHandItIsPutAwayWithAWord([Values] bool walksOff)
    {
        Run(9.0, Me(true));
        var after = walksOff ? Run(2.0, Me(false, -9f)) : Run(S.offerSeconds + 6.0, Me(false));
        Assert.IsTrue(Has(after, TalkKind.Refused));
        Assert.AreEqual(1, after.Count(s => s.kind == TalkSent.Ends));
        Assert.AreEqual(AskState.Offered, job.state);
    }

    [Test]
    public void SomebodyWhoseHandsCannotLeaveTheirWorkAsksNothing()
    {
        stands[Nek].handsBusy = true;
        Assert.IsFalse(Has(Run(20.0, Me(true)), TalkKind.Ask));
    }

    [Test]
    public void ThePayIsHeldOutAsTheLastThingIsGivenAndAgainWhenAskedForLater()
    {
        job.state = AskState.Taken;
        job.steps[0].done = 1;
        round.Tells(Nek, 0, TalkKind.Yes);
        var one = Run(3.0, Me(false));
        Assert.IsTrue(Has(one, TalkKind.Yes));
        Assert.IsFalse(one.Any(s => s.kind == TalkSent.Opens), "one of two: a word and no more");
        job.steps[0].done = 2;
        job.state = AskState.Done;
        round.Tells(Nek, 0, TalkKind.Yes);
        var last = Run(4.0, Me(false));
        Assert.IsTrue(last.Any(s => s.kind == TalkSent.Opens));
        Assert.IsTrue(round.talkers[Nek].HoldsOut);
        Assert.IsFalse(last.Any(s => s.kind == TalkSent.Ends));
        var gone = Run(3.0, Me(false, -20f));
        Assert.IsTrue(gone.Any(s => s.kind == TalkSent.Ends));
        var later = Run(3.0, Me(true));
        Assert.IsTrue(later.Any(s => s.kind == TalkSent.Opens));
        Assert.IsTrue(round.talkers[Nek].HoldsOut, "raise a hand and it is there");
        job.state = AskState.Paid;
        round.Tells(Nek, 0, TalkKind.Done);
        var paid = Run(9.0, Me(false));
        Assert.IsTrue(Has(paid, TalkKind.Done));
        Assert.IsTrue(paid.Any(s => s.kind == TalkSent.Ends));
        Assert.IsFalse(round.talkers[Nek].HoldsOut);
    }

    [Test]
    public void AnotherMachineSaysTheSameWordsFromWhatWasSent()
    {
        var there = Home();
        var sent = Run(9.0, Me(true));
        round.Tells(Nek, 0, TalkKind.Taken);
        round.Tells(Nek, 0, TalkKind.Done);
        sent.AddRange(Run(1.0, Me(true)));
        var kinds = new List<TalkKind>();
        foreach (var s in sent.Where(s => s.IsLine))
        {
            var line = new TalkSent(s.person, s.to, s.kind, s.about, s.read, s.at).Said(there, stands[Nek].at, S, p => p == Nek ? job : null);
            Assert.AreEqual(s.Said(folk, stands[Nek].at, S, p => p == Nek ? job : null).words, line.words);
            kinds.Add((TalkKind)s.kind);
        }
        CollectionAssert.IsSupersetOf(kinds, new[] { TalkKind.Greeting, TalkKind.Ask, TalkKind.Taken, TalkKind.Done });
        var ask = sent.First(s => s.kind == (int)TalkKind.Ask).Said(there, default, S, _ => job).words;
        TestContext.Out?.WriteLine(ask);
        StringAssert.StartsWith("Two bundles of flax", ask);
    }

    [Test]
    public void AFarJobIsThereLongEnoughForARaftThereAndBack([NUnit.Framework.Range(1, 6)] int world)
    {
        var home = IslandPlan.Home(world);
        double there = (IslandPlan.Forest(world).centre - home.DockHead).magnitude / BoatPace.Raft;
        Assert.Less(2.0 * there + 600.0, Errands.FarDays * GameDay.Seconds, "for resin, at the raft's own fair pace, with ten minutes ashore");
    }
}
