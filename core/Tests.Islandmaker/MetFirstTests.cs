// The first hand raised (TalkRound.MeetsFirst, Talker.hails): the nearest grown one of the village with free hands within six metres of a crew that has never talked raises their own hand to the nearest of them, says the one line that knows what the crew lacks, and waits a while for an answer; once in a save, never to a crew that has talked, and by nobody while a player's hand is up; a crew that raises its hand first hears the same line. Every grown one of home has that line, for the wood and for the resin, by the cloud over the forest island, which stands toward the noon sun.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MetFirstTests
{
    static readonly TalkSettings S = TalkSettings.InPlay;
    static Folk home;

    Folk folk;
    TalkRound round;
    TalkStand[] stands;
    double now;

    static int[] Grown => home.people.Where(p => p.age != AgeBand.Child).Select(p => p.index).ToArray();

    static int AChild => home.people.First(p => p.age == AgeBand.Child).index;

    [OneTimeSetUp]
    public void Home() => home = new Folk(TalkTowns.Home(IslandPlan.Home(1)));

    [SetUp]
    public void Stood()
    {
        folk = home;
        round = new TalkRound(folk) { book = new SpokenBook(), lacks = CrewLacks.Wood };
        stands = folk.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = p.age == AgeBand.Child ? TalkMood.Child : TalkMood.Free, part = -1 }).ToArray();
        now = 1000.0;
    }

    void Stand(int who, float x, float y, TalkMood mood = TalkMood.Free) => stands[who] = new TalkStand { at = new Vector2(x, y), mood = mood, part = -1 };

    static Hearer Player(int id = 0, bool up = false, float x = 0f, float y = 0f, bool looksAway = false) => new() { id = id, at = new Vector2(x, y), facing = looksAway ? Vector2.down : Vector2.up, waving = up };

    List<TalkSent> Run(double seconds, params Hearer[] who)
    {
        var all = new List<TalkSent>();
        for (double until = now + seconds; now < until; now += 0.2) all.AddRange(round.Step(now, stands, who));
        return all;
    }

    static List<TalkSent> Firsts(IEnumerable<TalkSent> sent) => sent.Where(s => s.kind == (int)TalkKind.First).ToList();

    string Words(TalkSent s) => s.Said(folk, stands[s.person].at, S).words;

    [Test, Category("Smoke")]
    public void TheNearestGrownOneRaisesTheirHandToTheNearestPlayerAndSaysWhatTheyLack()
    {
        Stand(AChild, 0f, 1f, TalkMood.Child);
        Stand(Grown[2], 0f, 5.5f);
        Stand(Grown[3], 1f, 4f);
        var sent = Run(1.0, Player(looksAway: true), Player(1, x: 1f, y: 0.5f, looksAway: true));
        CollectionAssert.AreEqual(new[] { (Grown[3], 1, TalkSent.Opens), (Grown[3], 1, (int)TalkKind.First) }, sent.Select(s => (s.person, s.to, s.kind)));
        StringAssert.Contains("ogs", Words(sent[1]));
        StringAssert.Contains("cloud", Words(sent[1]));
        Assert.IsTrue(sent[1].read);
    }

    [Test, Category("Smoke")]
    public void ItIsOnceForACrewThatHasNeverTalked()
    {
        Stand(Grown[2], 0f, 4f);
        Assert.AreEqual(1, Firsts(Run(60.0, Player(looksAway: true))).Count);
        Stand(Grown[2], 200f, 0f);
        Stand(Grown[4], 0f, 4f);
        Assert.IsEmpty(Run(60.0, Player(looksAway: true)).Where(s => s.IsLine), "nor anybody else after");
        var kept = new SpokenBook();
        kept.Take(round.book.Text());
        round = new TalkRound(folk) { book = kept, lacks = CrewLacks.Wood };
        Assert.IsEmpty(Run(20.0, Player(looksAway: true)).Where(s => s.IsLine), "nor after a load");
    }

    [Test]
    public void PastSixMetresOrWithFullHandsNobodyDoes()
    {
        Stand(Grown[2], 0f, S.firstMetres + 0.1f);
        Stand(Grown[3], 0f, 3f, TalkMood.Laden);
        Stand(Grown[4], 1f, 3f, TalkMood.Working);
        Stand(Grown[5], 2f, 3f, TalkMood.Asleep);
        Stand(Grown[6], 3f, 3f, TalkMood.Hurrying);
        Assert.IsEmpty(Firsts(Run(5.0, Player(looksAway: true))));
        Stand(Grown[2], 0f, S.firstMetres - 0.1f);
        Assert.AreEqual(Grown[2], Firsts(Run(1.0, Player(looksAway: true))).Single().person);
    }

    [Test, Category("Smoke")]
    public void AHandRaisedInAnswerGoesOnWithTheTalkAndNoneEndsIt()
    {
        Stand(Grown[2], 0f, 3f);
        var first = Firsts(Run(1.0, Player())).Single();
        double out_ = first.at + Murmur.Seconds(Murmur.Said(first.Said(folk, stands[first.person].at, S)));
        Assert.IsEmpty(Run(out_ + 4.0 - now, Player()).Where(s => s.kind == TalkSent.Ends || s.IsLine), "they wait");
        var answered = Run(12.0, Player(up: true));
        Assert.IsFalse(answered.Any(s => s.kind == TalkSent.Opens || s.kind == TalkSent.Ends), "the same talk goes on");
        Assert.IsTrue(answered.Any(s => s.kind == (int)TalkKind.Own));

        Stood();
        Stand(Grown[2], 0f, 3f);
        var alone = Run(30.0, Player());
        Assert.AreEqual(1, alone.Count(s => s.kind == TalkSent.Ends));
        double ends = alone.First(s => s.kind == TalkSent.Ends).at;
        Assert.That(ends, Is.InRange(out_ - 1000.0 + 1000.0 + S.firstWaitsSeconds, out_ + S.firstWaitsSeconds + 3.0));
    }

    [Test]
    public void ACrewThatRaisesItsHandFirstHearsItAfterTheGreeting()
    {
        Stand(Grown[2], 0f, 4f);
        var lines = Run(15.0, Player(up: true)).Where(s => s.IsLine).Select(s => (TalkKind)s.kind).ToList();
        CollectionAssert.AreEqual(new[] { TalkKind.Greeting, TalkKind.First }, lines.Take(2));
        Assert.AreEqual(1, lines.Count(k => k == TalkKind.First));
    }

    [Test]
    public void ATalkWithAChildLeavesItForTheFirstGrownOne()
    {
        Stand(AChild, 0f, 3f, TalkMood.Child);
        var child = Run(20.0, Player(up: true));
        Assert.IsTrue(child.Any(s => s.kind == TalkSent.Opens));
        Assert.IsEmpty(Firsts(child));
        Stand(AChild, 300f, 0f, TalkMood.Child);
        Stand(Grown[2], 0f, 3f);
        Assert.AreEqual(1, Firsts(Run(5.0, Player(looksAway: true))).Count);
    }

    [Test]
    public void TheLineKnowsWhatIsLackingAndWithNothingLackingTheyOnlyGreet()
    {
        Stand(Grown[2], 0f, 3f);
        round.lacks = CrewLacks.Resin;
        StringAssert.Contains("esin", Words(Firsts(Run(1.0, Player())).Single()));
        Stood();
        Stand(Grown[2], 0f, 3f);
        round.lacks = CrewLacks.Nothing;
        CollectionAssert.AreEqual(new[] { TalkSent.Opens, (int)TalkKind.Greeting }, Run(1.0, Player()).Select(s => s.kind));
    }

    [Test, Category("Smoke")]
    public void EveryGrownOneOfHomeHasThemInTheirOwnWordsAndNoChildDoes()
    {
        foreach (var p in home.people)
        {
            var wood = OwnWords.First(p, CrewLacks.Wood);
            var resin = OwnWords.First(p, CrewLacks.Resin);
            Assert.AreEqual(p.age == AgeBand.Child, wood == null && resin == null, p.name);
            if (p.age == AgeBand.Child) continue;
            foreach (var word in new[] { "logs", "resin", "cloud" }) Assert.IsTrue(TalkWords.HasWord(wood.words, word), $"{p.name}, {word}: {wood.words}");
            Assert.IsTrue(TalkWords.HasWord(resin.words, "resin"), resin.words);
            Assert.IsTrue(new[] { "logs", "stream" }.Any(w => TalkWords.HasWord(resin.words, w)), resin.words);
            var book = new SpokenBook();
            foreach (SpokenPart part in System.Enum.GetValues(typeof(SpokenPart)))
                Assert.IsFalse(OwnWords.May(wood, p, new SpokenWhen { part = part }, book), "said at no other time");
        }
    }

    [TestCase(1)]
    [TestCase(2)]
    [TestCase(13)]
    public void TheForestIslandStandsTowardTheNoonSunAsTheySay(int seed)
    {
        var way = IslandPlan.Forest(seed).centre - IslandPlan.Home(seed).village;
        float bearing = Mathf.Repeat(Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg, 360f);
        TestContext.Out.WriteLine($"{bearing:0} degrees, {way.magnitude / 1000f:0.0} km");
        Assert.AreEqual("toward the noon sun", Directions.Sun(bearing));
        var plan = IslandPlan.Home(seed);
        foreach (var (from, name) in new[] { (plan.DockHead, "the dock"), (plan.village, "the fire") })
        {
            var to = (IslandPlan.Forest(seed).centre - from).normalized;
            float steepest = Enumerable.Range(5, 600).Max(k => (plan.Height(from + to * (k * 5f)) - Mathf.Max(plan.Height(from), 1f) - 1.7f) / (k * 5f));
            TestContext.Out.WriteLine($"from {name} the ground hides {Mathf.Atan(steepest) * Mathf.Rad2Deg:0.0} degrees over the level that way");
        }
    }
}
