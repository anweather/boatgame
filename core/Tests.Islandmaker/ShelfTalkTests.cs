// What home's people say of the crew's own wall (-our-shelf; ShelfTalk): by the fire of an evening one asks once where a thing is from, and asks the friend who did not carry it; nobody answers it; the evening after it is told a little wrong to the one beside; by day one by the wall wonders now and then at a kind that is not there; and with no wall not a word.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

[NonParallelizable]
public class ShelfTalkTests
{
    Folk folk;
    TalkRound round;
    TalkStand[] stands;
    double now;
    int asked, wrong, lacks;

    [SetUp]
    public void Stood()
    {
        KnownHere.Reset();
        folk = new Folk(TalkTests.Little("home"));
        round = new TalkRound(folk) { meetsFirst = false };
        stands = folk.people.Select((p, i) => new TalkStand { at = new Vector2(500f + 40f * i, 500f), mood = TalkMood.Free, part = -1 }).ToArray();
        (asked, wrong, lacks) = (-1, 0, -1);
    }

    [TearDown]
    public void Forgotten() => KnownHere.Reset();

    void Walled()
    {
        var w = KnownHere.Wall;
        w.Asks = day => asked == day ? 0 : 5;
        w.Asked = (_, _, day) => asked = day;
        w.CarriedBy = (player, _) => player == 1;
        w.Wrong = _ => (wrong, -1);
        w.ToldWrong = _ => wrong = 0;
        w.Lacks = (_, _) => lacks;
        w.Wondered = _ => lacks = -1;
        w.At = () => new Vector2(0f, 6f);
        w.Question = about => about % 2 == 1 ? "You carried it." : "Your friend carried it.";
        w.Mistaken = _ => "Out of a fish.";
        w.Lacking = _ => "No stones.";
    }

    double At(float hour) => TalkSettings.InPlay.TimeOf(3, hour) - TalkSettings.InPlay.Here(0.0, World.Of(folk.town.centre));

    static Hearer Me(int id, float x) => new() { id = id, at = new Vector2(x, 0f), facing = Vector2.up };

    List<int> Grown => Enumerable.Range(0, folk.people.Count).Where(i => folk.people[i].age != AgeBand.Child).Take(2).ToList();

    void ByTheFire()
    {
        for (int k = 0; k < 2; k++) stands[Grown[k]] = new TalkStand { at = new Vector2(-1f + 2f * k, 3f), mood = TalkMood.Free, part = -1, byFire = true };
    }

    List<TalkSent> Run(double seconds, params Hearer[] who)
    {
        var all = new List<TalkSent>();
        for (double until = now + seconds; now < until; now += 0.2) all.AddRange(round.Step(now, stands, who).Where(s => s.kind is (int)TalkKind.AsksOfTheWall or (int)TalkKind.WrongOfTheWall or (int)TalkKind.WondersAtTheWall));
        return all;
    }

    [Test]
    public void OneByTheFireAsksOnceAndAsksTheFriendWhoDidNotCarryIt()
    {
        Walled();
        ByTheFire();
        now = At(18.6f);
        var said = Run(60.0, Me(1, -1f), Me(0, 1f));
        Assert.AreEqual(1, said.Count, "once an evening");
        Assert.AreEqual((int)TalkKind.AsksOfTheWall, said[0].kind);
        Assert.AreEqual(0, said[0].to);
        Assert.AreEqual("Your friend carried it.", said[0].Said(folk, Vector2.zero, TalkSettings.InPlay).words);
    }

    [Test]
    public void OneWhoIsAloneIsAskedOfTheirOwnThing()
    {
        Walled();
        ByTheFire();
        now = At(18.6f);
        Assert.AreEqual("You carried it.", Run(30.0, Me(1, 0f)).Single().Said(folk, Vector2.zero, TalkSettings.InPlay).words);
    }

    [Test]
    public void TheEveningAfterItIsToldWrongToTheOneBeside()
    {
        Walled();
        ByTheFire();
        wrong = 5;
        asked = int.MaxValue;
        KnownHere.Wall.Asks = _ => 0;
        now = At(18.6f);
        var said = Run(60.0, Me(0, 0f));
        Assert.AreEqual((int)TalkKind.WrongOfTheWall, said.Single().kind);
        Assert.GreaterOrEqual(said[0].to, KnownHere.Neighbour);
        Assert.AreNotEqual(said[0].person, said[0].to - KnownHere.Neighbour);
    }

    [Test]
    public void ByDayOneByTheWallWondersAndNobodyAsks()
    {
        Walled();
        lacks = 0;
        stands[Grown[0]] = new TalkStand { at = new Vector2(0f, 4f), mood = TalkMood.Free, part = -1 };
        now = At(11f);
        Assert.AreEqual((int)TalkKind.WondersAtTheWall, Run(40.0, Me(0, 0f)).Single().kind);
        lacks = 0;
        stands[Grown[0]] = new TalkStand { at = new Vector2(0f, -8f), mood = TalkMood.Free, part = -1 };
        Assert.IsEmpty(Run(40.0, Me(0, 0f)), "only beside the wall");
    }

    [Test]
    public void WithNoWallNobodySaysAWordOfOne()
    {
        ByTheFire();
        now = At(18.6f);
        Assert.IsEmpty(Run(60.0, Me(0, 0f)));
    }
}
