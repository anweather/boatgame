// The home village talking, as a machine shows it (#1567, TalkShown, WordsLaid, TalkWeather): somebody walking slows, stands, turns to the player and goes on to where they were going, never jumping; somebody at work keeps their hands at it; the words are for the one spoken to and the murmur for all; a second machine told the same has them in the same place; the lettering keeps every word, no wider than the look takes in, beside the head and turned to the reader; the day's weather is known by the hour and the islands about by name.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomeVillageTalksTests
{
    const int Day = 3;

    static HomeVillageAlive alive;
    static PersonActing acting;

    static string People(params string[] parts)
    {
        var d = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(d.FullName, "unity", "Assets", "Boat", "People"))) d = d.Parent;
        return Path.Combine(d.FullName, "unity", "Assets", "Boat", "People", Path.Combine(parts));
    }

    [OneTimeSetUp]
    public void Made()
    {
        var rows = new PeopleRows(File.ReadAllText(People("people.txt")), File.ReadAllText(People("parts.txt")));
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(People("Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        acting = new PersonActing(moves);
        alive = HomeVillageAlive.Of(IslandPlan.Home(1), rows, PersonFrame.Read(File.ReadAllText(People("bodies.txt"))), Day, null, at => "Isle" + (int)Mathf.Abs(at.x));
    }

    static TalkSent Sent(int person, int kind, double at, int about = -1, int to = 0, bool read = true) => new(person, to, kind, about, read, at);

    static (int who, float t) Somebody(System.Func<LiveNow, bool> like, float lasts = 6f)
    {
        for (float t = 6f * alive.secondsAnHour; t < 20f * alive.secondsAnHour; t += 1f)
            foreach (var p in alive.life.people)
                if (like(alive.life.Now(p, t)) && like(alive.life.Now(p, t + lasts)) && alive.life.Now(p, t).stay == alive.life.Now(p, t + lasts).stay) return (p.index, t);
        Assert.Fail("nobody does so all day");
        return default;
    }

    static (int who, float t) Walker() => Somebody(n => n.seen && n.walks && n.stay.Walks && n.pace > 0.7f && n.act.thing == PersonThing.None && n.act.name == "walking");

    [Test]
    public void SomebodyWalkingStopsTurnsToThePlayerAndGoesOnWithNoJump()
    {
        var (who, t0) = Walker();
        var shown = new TalkShown(alive, acting);
        var before = alive.life.Now(alive.life.people[who], t0);
        var side = Quaternion.Euler(0f, before.turn + 100f, 0f) * Vector3.forward * 3f;
        var eyes = before.at + side + Vector3.up * 1.6f;
        const float dt = 0.02f;
        LiveNow was = shown.Now(who, t0, null, dt);
        float still = 0f, facing = 180f;
        for (float t = t0 + dt; t < t0 + 45f; t += dt)
        {
            if (Mathf.Abs(t - t0 - 1f) < dt * 0.5f)
            {
                shown.Heard(Sent(who, TalkSent.Opens, 0.0), t);
                shown.Heard(Sent(who, (int)TalkKind.Greeting, 0.0), t);
            }
            if (Mathf.Abs(t - t0 - 9f) < dt * 0.5f) shown.Heard(Sent(who, TalkSent.Ends, 8.0), t);
            var n = shown.Now(who, t, shown.Talks(who) ? eyes : null, dt);
            if (!n.seen) break;
            Assert.Less((n.at - was.at).magnitude, 0.06f, $"{t - t0:0.00}");
            if (t - t0 < 11f) Assert.Less(Mathf.Abs(Mathf.DeltaAngle(was.turn, n.turn)), 8f, $"{t - t0:0.00}");
            if (t - t0 > 3f && t - t0 < 8.5f)
            {
                still += (n.at - was.at).magnitude;
                facing = Mathf.Abs(Mathf.DeltaAngle(n.turn, Mathf.Atan2(eyes.x - n.at.x, eyes.z - n.at.z) * Mathf.Rad2Deg));
                Assert.IsFalse(n.walks);
            }
            was = n;
        }
        Assert.Less(still, 0.01f);
        Assert.Less(facing, 6f);
        Assert.Less((shown.Now(who, t0 + 60f, null).at - alive.life.Now(alive.life.people[who], t0 + 60f).at).magnitude, 0.02f, "caught up");
    }

    [Test]
    public void SomebodyAtWorkKeepsAtItAndOnlyLooks()
    {
        var (who, t) = Somebody(n => n.seen && !n.walks && TalkShown.KeepsAt(n.act) && n.share >= 1f, 5f);
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, TalkSent.Opens, 0.0), t);
        shown.Heard(Sent(who, (int)TalkKind.Greeting, 0.0), t);
        var eyes = alive.life.Now(alive.life.people[who], t).at + new Vector3(2f, 1.6f, 1f);
        var n = shown.Now(who, t + 1f, eyes, 0.02f);
        Assert.IsTrue(n.act.atWork);
        Assert.AreEqual(new Vector2(eyes.x, eyes.z), new Vector2(n.looks.Value.x, n.looks.Value.z));
        Assert.Less(n.looks.Value.y, eyes.y - 0.05f, "a nod with the hands still at it");
        Assert.AreEqual(eyes, shown.Now(who, t + 3f, eyes, 0.02f).looks);
        var does = n.act;
        for (float s = 1f; s < 25f; s += 0.5f) Assert.AreEqual(does, shown.Now(who, t + s, eyes, 0.5f).act, "the same work the whole talk");
    }

    [Test]
    public void ANodToALookIsSeenOnTheBodyWithNoWordsAndNoStopping()
    {
        var (who, t) = Somebody(n => n.seen && !n.walks && n.act.posture == Posture.Seat && !n.act.atWork && n.share >= 1f, 4f);
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, (int)TalkKind.Nod, 0.0, read: false), t);
        var eyes = alive.life.Now(alive.life.people[who], t).at + new Vector3(2f, 1.6f, 1f);
        shown.Now(who, t + 0.3f, eyes, 0.1f);
        Assert.AreEqual("nodding", VillageLife.Does(shown.Now(who, t + 0.9f, eyes, 0.1f).act));
        Assert.AreEqual(0, shown.SpeaksTo(who, t + 0.9f));
        Assert.IsEmpty(shown.Words(0, t + 0.9f));
        Assert.IsEmpty(shown.Begun());
        Assert.AreEqual(alive.life.Now(alive.life.people[who], t + 3.5f).act, shown.Now(who, t + 3.5f, null).act);
    }

    [Test]
    public void SomebodyWavedAtFromFurtherOffStopsTurnsHailsBackAndGoesOn()
    {
        var (who, t) = Walker();
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, (int)TalkKind.Greeting, 0.0, read: false), t);
        var from = alive.life.Now(alive.life.people[who], t);
        var eyes = from.at + Quaternion.Euler(0f, from.turn + 90f, 0f) * Vector3.forward * 10f + Vector3.up * 1.6f;
        LiveNow n = default;
        for (float s = 0f; s < 1.6f; s += 0.02f) n = shown.Now(who, t + s, eyes, 0.02f);
        Assert.AreEqual("hailing", VillageLife.Does(n.act));
        Assert.IsFalse(n.walks);
        Assert.Less(Mathf.Abs(Mathf.DeltaAngle(n.turn, Mathf.Atan2(eyes.x - n.at.x, eyes.z - n.at.z) * Mathf.Rad2Deg)), 20f);
        Assert.IsEmpty(shown.Words(0, t + 1f), "a hail over the lane is no words in the air");
        Assert.Less((shown.Now(who, t + 40f, null).at - alive.life.Now(alive.life.people[who], t + 40f).at).magnitude, 0.02f, "and on their way");
    }

    [Test]
    public void TheHandIsRaisedInAnswerThoughTheBodyIsAskedForInTheVeryFrameItWasSaid()
    {
        var (who, t) = Walker();
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, TalkSent.Opens, 0.0), t);
        shown.Heard(Sent(who, (int)TalkKind.Greeting, 0.0), t);
        var eyes = alive.life.Now(alive.life.people[who], t).at + new Vector3(2f, 1.6f, 1f);
        shown.Now(who, t, eyes, 0.02f);
        shown.Now(who, t + 0.02f, eyes, 0.02f);
        Assert.AreEqual("greeting", VillageLife.Does(shown.Now(who, t + 0.8f, eyes, 0.02f).act));
    }

    [Test]
    public void SomebodyPickingFruitLetsItWait()
    {
        var (who, t) = Somebody(n => n.seen && VillageLife.Does(n.act) == "picking fruit" && n.share >= 1f, 3f);
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, TalkSent.Opens, 0.0), t);
        shown.Heard(Sent(who, (int)TalkKind.WhereILive, 0.0), t);
        var eyes = alive.life.Now(alive.life.people[who], t).at + new Vector3(2f, 1.6f, 1f);
        for (float s = 0.1f; s < 1.2f; s += 0.1f) shown.Now(who, t + s, eyes, 0.1f);
        Assert.AreEqual("talking", VillageLife.Does(shown.Now(who, t + 1.3f, eyes, 0.1f).act));
        Assert.AreEqual(TalkMood.Free, TalkShown.MoodOf(alive.life.Now(alive.life.people[who], t), false, false));
    }

    [Test]
    public void SomebodyLadenStandsWithTheirLoad()
    {
        var (who, t) = Somebody(n => n.seen && n.walks && n.act.thing != PersonThing.None && n.act.posture == Posture.Go, 4f);
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(who, TalkSent.Opens, 0.0), t);
        var n = shown.Now(who, t + 3f, null);
        Assert.AreEqual(alive.life.Now(alive.life.people[who], t).act, n.act);
        var pose = new PersonPose(alive.life.people[who].frame);
        acting.Lay(pose, n.act, n.actTime, n.seat);
        Assert.Less(Mathf.Abs(pose.at[PersonBones.Foot(0)].z - pose.at[PersonBones.Foot(1)].z), 0.16f, "feet together");
        Assert.AreEqual(TalkMood.Laden, TalkShown.MoodOf(alive.life.Now(alive.life.people[who], t), false, false));
        Assert.AreEqual(TalkMood.Hurrying, TalkShown.MoodOf(alive.life.Now(alive.life.people[who], t), false, true));
        Assert.AreEqual(TalkMood.Away, TalkShown.MoodOf(default, false, false));
    }

    [Test]
    public void TheWordsAreForTheOneSpokenToAndTheVoiceIsForAll()
    {
        var shown = new TalkShown(alive, acting);
        shown.Heard(Sent(HomeCast.Kas, TalkSent.Opens, 100.0), 500f);
        shown.Heard(Sent(HomeCast.Kas, (int)TalkKind.Weather, 100.0, (int)TalkSign.WindRising), 500f);
        Assert.AreEqual(1, shown.Words(0, 501f).Count());
        Assert.IsEmpty(shown.Words(1, 501f), "a second player reads nothing");
        var voice = shown.Begun();
        Assert.AreEqual(1, voice.Count);
        Assert.Greater(voice[0].hum.notes.Count, 6);
        Assert.IsEmpty(shown.Begun());
        Assert.Greater(Enumerable.Range(0, 100).Max(k => shown.Voice(HomeCast.Kas, 500f + 0.03f * k)), 0.5f);
        shown.Heard(Sent(HomeCast.Kas, (int)TalkKind.WhereILive, 104.0), 504f);
        Assert.AreEqual(2, shown.Words(0, 504.1f).Count(), "the last fades as the next comes");
        Assert.AreEqual(1, shown.Words(0, 504.6f).Count());
        shown.Heard(Sent(HomeCast.Kas, TalkSent.Ends, 107.0), 507f);
        Assert.IsEmpty(shown.Words(0, 520f));
        shown.Heard(Sent(HomeCast.Kas, (int)TalkKind.Reason, 120.0, 0, 0, false), 521f);
        Assert.IsEmpty(shown.Words(0, 521.5f), "said in passing and not close: a murmur alone");
    }

    [Test]
    public void TheHostGoneInTheMiddleOfAFriendsTalkTheVillagerGoesOnWithTheirDay()
    {
        var (who, t0) = Walker();
        var friends = new VillageTalking(alive, acting, new SpokenBook());
        friends.Hear(Sent(who, TalkSent.Opens, 0.0, to: 1), 0.0, t0);
        friends.LetsGoOfTheUndecided(t0 + 5f);
        Assert.IsFalse(friends.shown.Talks(who), "nobody decides this talk any more");
        Assert.Less((friends.shown.Now(who, t0 + 60f, null).at - alive.life.Now(alive.life.people[who], t0 + 60f).at).magnitude, 0.02f, "caught up with their day");
        friends.Decide(100.0, t0 + 70f, new List<Hearer>());
        friends.Hear(Sent(who, TalkSent.Opens, 100.0), 100.0, t0 + 70f);
        friends.DecidesNoMore(t0 + 71f);
        Assert.IsFalse(friends.shown.Talks(who), "joined in the middle of one's own talk");
    }

    [Test]
    public void TwoMachinesToldTheSameHaveThemInTheSamePlace()
    {
        var (who, t0) = Walker();
        TalkShown a = new(alive, acting), b = new(alive, acting);
        a.Heard(Sent(who, TalkSent.Opens, 0.0), t0 + 1f);
        a.Heard(Sent(who, TalkSent.Ends, 5.0), t0 + 6f);
        for (float t = t0; t < t0 + 3f; t += 0.02f) a.Now(who, t, null, 0.02f);
        b.Heard(Sent(who, TalkSent.Opens, 0.0), t0 + 1f);
        b.Heard(Sent(who, TalkSent.Opens, 0.0), t0 + 1f);
        b.Heard(Sent(who, TalkSent.Ends, 5.0), t0 + 6f);
        foreach (float t in new[] { 2f, 5f, 6.4f, 7f, 12f, 20f })
            Assert.Less((a.Now(who, t0 + t, null).at - b.Now(who, t0 + t, null).at).magnitude, 1e-4f, $"{t}");
    }

    [Test, Category("Smoke")]
    public void BothOfTwoPlayersSeeWhoRaisesTheirHandToWhomAndOneReadsTheWords()
    {
        var (who, t0) = Somebody(n => n.seen && TalkShown.MoodOf(n, false, false) == TalkMood.Free && !n.walks && n.act.posture == Posture.Stand && n.share >= 1f, 8f);
        if (alive.Folk.people[who].age == AgeBand.Child) (who, t0) = Somebody(n => n.seen && n.walks && n.act.thing == PersonThing.None && n.act.posture == Posture.Go, 8f);
        TalkShown first = new(alive, acting), second = new(alive, acting);
        var at = alive.life.Now(alive.life.people[who], t0).at;
        var round = new TalkRound(alive.Folk) { book = new SpokenBook(), lacks = CrewLacks.Wood };
        var stands = alive.Folk.people.Select((p, i) => new TalkStand { at = i == who ? new Vector2(at.x, at.z) : new Vector2(5000f + i, 0f), mood = p.age == AgeBand.Child ? TalkMood.Child : TalkMood.Free, part = -1 }).ToArray();
        var near = new Hearer { id = 1, at = stands[who].at + new Vector2(4f, 0f), facing = Vector2.right };
        var far = new Hearer { id = 0, at = stands[who].at + new Vector2(0f, 9f), facing = Vector2.up };
        var sent = round.Step(1000.0, stands, new[] { far, near });
        CollectionAssert.AreEqual(new[] { (who, 1, TalkSent.Opens), (who, 1, (int)TalkKind.First) }, sent.Select(s => (s.person, s.to, s.kind)));
        foreach (var s in sent)
        {
            first.Heard(s, t0);
            second.Heard(s, t0);
        }
        var eyes = at + new Vector3(4f, 1.6f, 0f);
        for (float t = t0 + 0.05f; t < t0 + 1.5f; t += 0.05f)
        {
            var a = first.Now(who, t, eyes, 0.05f);
            var b = second.Now(who, t, eyes, 0.05f);
            Assert.AreEqual(a.act, b.act);
            Assert.AreEqual(a.turn, b.turn, 1e-3f);
        }
        Assert.AreEqual("greeting", VillageLife.Does(first.Now(who, t0 + 1.5f, eyes, 0.05f).act), "their hand is up");
        foreach (var shown in new[] { first, second }) Assert.AreEqual(1, shown.TalksTo(who));
        Assert.AreEqual(1, second.Words(1, t0 + 1.5f).Count(), "the one they raise it to reads the words");
        Assert.IsEmpty(first.Words(0, t0 + 1.5f), "the other hears them");
        Assert.AreEqual(1, first.Begun().Count);
    }

    static float Advance(char c) => c is 'i' or 'l' or '.' or ',' or ' ' ? 0.28f : 0.55f;

    [Test]
    public void EveryLetterIsLaidNoWiderThanThereIsRoomAndComesWithItsBeat()
    {
        const string words = "Toward the fire by the garden path to the fire, then away from the fire by the hill path to the shrine. Look right.";
        foreach (float wide in new[] { 9f, 13f, 20f })
        {
            var all = WordsLaid.Several(words, wide, WordsJudged.Advance);
            Assert.That(all, Is.Not.Empty);
            foreach (var block in all)
            {
                Assert.AreEqual(words.Count(c => c != ' '), block.letters.Count);
                Assert.LessOrEqual(block.wide, wide + 1e-3f);
                Assert.AreEqual(block.lines, block.letters.Select(l => l.row).Distinct().Count());
                CollectionAssert.AreEqual(block.letters.Select(l => l.word), block.letters.Select(l => l.word).OrderBy(w => w));
            }
        }
        Assert.AreEqual(2, WordsLaid.Of("No wind. Paddle.", 7f, WordsJudged.Advance).lines, "a sentence, a line");
        var line = new TalkLine { who = alive.Folk.people[0], words = words, moment = 1 };
        var beats = Murmur.Said(line);
        Assert.AreEqual(beats.Max(b => b.word), WordsLaid.Of(words, 9f, WordsJudged.Advance).letters.Max(l => l.word));
        Assert.AreEqual(0f, WordsLaid.Come(beats, 9, 0.2f));
        Assert.AreEqual(1f, WordsLaid.Come(beats, 23, Murmur.Seconds(beats)));
        float from = beats.First(b => b.word == 5).at;
        Assert.Greater(WordsLaid.BeingSaid(beats, 5, from + 0.15f), 0.9f);
        Assert.AreEqual(0f, WordsLaid.BeingSaid(beats, 5, Murmur.Seconds(beats) + 1f));
        Assert.AreEqual(4f + 24f / 3f + 1f, WordsLaid.Lasts(words, 4f), 1e-3f, "a third of a second a word after the last one, and a second more");
    }

    [Test]
    public void TheIslandsAboutAreKnownByNameAndTheDaysWeatherByTheHour()
    {
        var town = alive.Folk.town;
        Assert.That(town.neighbours.Count, Is.InRange(1, TalkTowns.IslandsKnown));
        Assert.IsTrue(town.neighbours.All(n => n.name.StartsWith("Isle") && n.Km is > 0.2f and < 21f));
        var s = TalkSettings.Default;
        var at = World.Of(alive.plan.site.middle);
        var signs = new HashSet<TalkSign>();
        for (int day = 0; day < 6; day++)
        {
            var sky = TalkTowns.SkyOf(1, at, day, s);
            CollectionAssert.AreEqual(sky.signs, TalkTowns.SkyOf(1, at, day, s).signs);
            foreach (var g in sky.signs) signs.Add(g);
        }
        TestContext.Out.WriteLine(string.Join(", ", signs));
        Assert.Greater(signs.Count, 1);
    }

    [Test]
    public void AStormFarOffKeepsNobodyInAndOneOverThemDoes()
    {
        var s = TalkSettings.Default;
        int hours = 0, inSight = 0;
        for (int seed = 1; seed <= 4; seed++)
        {
            var at = World.Of(HomeVillageLaid.PlanOf(IslandPlan.Home(seed)).site.middle);
            for (int day = 0; day < 7; day++)
            {
                var sky = TalkTowns.SkyOf(seed, at, day, s);
                for (int h = 6; h < 20; h++)
                {
                    double when = s.TimeOf(day, h + 0.5f) - Warmth.DaysEast(at.x) * s.daySeconds;
                    var now = TalkTowns.Here(seed, at, when, s.HourAt(when, at));
                    bool over = now.stormOverhead > TalkTowns.StormOverhead;
                    hours++;
                    if (!over && now.nearestStorm.any && now.nearestStorm.km < 25f) inSight++;
                    Assert.AreEqual(over, sky.signs[h] == TalkSign.Storm, $"seed {seed}, day {day}, {h}:30, the nearest {now.nearestStorm.km:0.0} km off");
                }
            }
        }
        TestContext.Out.WriteLine($"of {hours} hours of daylight a storm stood within 25 km, and not over them, in {inSight}");
        Assert.Greater(inSight, hours / 4, "a storm somewhere about is nothing rare");
    }
}
