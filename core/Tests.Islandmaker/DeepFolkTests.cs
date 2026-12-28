using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

// The people of the city under the sea in the game (DeepFolk, brief 361), on a small cast made by hand: by day at their work, by night in their beds, and never put elsewhere while one looks.
public class DeepFolkTests
{
    static readonly string[] Acts = { DeepFolk.Still, DeepFolk.Asleep, DeepFolk.Greeting, DeepFolk.Swimming, DeepFolk.Bell, DeepFolk.Load, "taking it badly", "shouting, arms flung", "shouting, pointing at it", "leading by the wrist", DeepHands.Points, DeepHands.Shrugs, DeepHands.Hears, DeepHands.Lights, DeepHands.Heart, DeepHands.Over, DeepHands.Leans, DeepHands.Darts, DeepHands.Shakes };

    static DeepPerson One(int number, Vector3 at) => new() { number = number, day = new DeepLying { at = at } };

    static DeepFolk Town(out DeepCast cast, params DeepPerson[] souls)
    {
        cast = new DeepCast { souls = souls, carried = new DeepPerson[0], playing = new DeepPerson[0], walking = new DeepPerson[0], feeder = One(90, Vector3.zero), driver = One(91, Vector3.zero), helper = One(92, Vector3.zero), bows = new DeepBow[0], pens = new Vector4[0] };
        var build = new DeepFolkKept.Build { name = "one", height = 1.7f, eyeHigh = 1.6f, clips = Acts.Select((a, i) => new DeepFolkKept.Clip { act = a, row = i * 2, frames = 2, loops = true, seconds = 1f }).ToArray(), rows = Acts.Length * 2 };
        build.bones = new ushort[build.rows * 27 * 8];
        return new DeepFolk(new DeepFolkKept { bones = 27, builds = new[] { build }, cast = cast }, new DeepSolid { lines = new Vector3[0][] }, (_, _) => true);
    }

    static readonly Vector3 Far = new(0f, 0f, -20f), Toward = Vector3.forward;

    [Test]
    public void OneGoesToBedOnlyWhileNobodyLooks()
    {
        var p = One(0, Vector3.zero);
        (p.hasBed, p.bed) = (true, new DeepLying { at = new Vector3(3f, 0f, 0f), tilt = -1.4f });
        var folk = Town(out _, p);
        folk.Goes(0f, 0.1f, 0f, Far, Toward);
        folk.Goes(1f, 0.1f, 0.9f, Far, Toward);
        Assert.That(p.asleep, Is.False);
        folk.Goes(2f, 0.1f, 0.9f, Far, -Toward);
        Assert.That(p.asleep, Is.True);
        Assert.That(p.now.at, Is.EqualTo(p.bed.at));
        folk.Goes(3f, 0.1f, 0f, Far, -Toward);
        Assert.That(p.asleep, Is.False);
        Assert.That(p.now.at, Is.EqualTo(p.day.at));
    }

    [Test]
    public void OneWhoIsComeNearIsGladGreetsAndTurns()
    {
        var p = One(0, Vector3.zero);
        var folk = Town(out _, p);
        var eye = new Vector3(1.5f, 1f, 0f);
        for (int i = 0; i < 60; i++) folk.Goes(i * 0.1f, 0.1f, 0f, eye, Vector3.left);
        Assert.That(folk.Met, Is.SameAs(p));
        Assert.That(p.feels, Is.EqualTo(DeepFeeling.Glad));
        Assert.That(Acts[p.act], Is.EqualTo(DeepFolk.Greeting));
        Assert.That(p.now.yaw, Is.EqualTo(Mathf.PI * 0.5f).Within(0.05f));
        folk.Goes(7f, 0.1f, 0f, Far, Toward);
        Assert.That(Acts[p.act], Is.EqualTo(DeepFolk.Still));
    }

    [Test]
    public void TheTwoWhoQuarrelShoutByTurns()
    {
        DeepPerson a = One(0, Vector3.zero), b = One(1, Vector3.right * 2f);
        (a.pose, b.pose) = (DeepPose.QuarrelsGrower, DeepPose.QuarrelsHerder);
        var folk = Town(out _, a, b);
        folk.Goes(1f, 0.1f, 0f, Far, Toward);
        Assert.That((Acts[a.act], Acts[b.act]), Is.EqualTo(("shouting, pointing at it", "taking it badly")));
        folk.Goes(5f, 0.1f, 0f, Far, Toward);
        Assert.That((Acts[a.act], Acts[b.act]), Is.EqualTo(("taking it badly", "shouting, arms flung")));
    }

    [Test]
    public void AnErrandIsBroughtThereAndTheBearerSwimsHome()
    {
        var p = One(0, Vector3.zero);
        (p.hasErrand, p.thing, p.errand) = (true, "jar", new DeepErrand { from = Vector3.zero, to = new Vector3(8.5f, 0f, 0f), long_ = 8.5f });
        var folk = Town(out _, p);
        var acts = new List<string>();
        for (float t = 0f; t < 25f; t += 0.25f)
        {
            folk.Goes(t, 0.25f, 0f, Far, Toward);
            if (acts.LastOrDefault() != Acts[p.act]) acts.Add(Acts[p.act]);
        }
        Assert.That(acts, Is.EqualTo(new[] { DeepFolk.Load, DeepFolk.Bell, DeepFolk.Greeting, DeepFolk.Swimming, DeepFolk.Still }));
    }

    [Test]
    public void TheHerdIsDrivenOutInTheMorningAndHomeBeforeNoon()
    {
        Assert.That(DeepFolk.Herded(-0.9f, out _, out _, out float night), Is.False);
        Assert.That(night, Is.EqualTo(0f));
        Assert.That(DeepFolk.Herded(-0.7f, out _, out var on, out float out_), Is.True);
        Assert.That(out_, Is.EqualTo(1f));
        Assert.That(on.x, Is.LessThan(0f));
        Assert.That(DeepFolk.Herded(-0.2f, out _, out var home, out _), Is.True);
        Assert.That(home.x, Is.GreaterThan(0f));
        DeepFolk.Herded(0f, out _, out _, out float noon);
        Assert.That(noon, Is.EqualTo(0f));
    }

    [Test]
    public void TheHandThatComesTakesOneByTheWrist()
    {
        var folk = Town(out var cast);
        var solid = new DeepSolid { lines = new Vector3[0][], homes = new DeepSolid.House[0], bells = new[] { new DeepAir { at = Vector3.right * 500f, wide = 2f, high = 3f } }, rock = Enumerable.Repeat((sbyte)120, 8).ToArray(), nx = 2, ny = 2, nz = 2, cell = 100f, far = new byte[] { 9 }, ax = 1, ay = 1, az = 1, airCell = 100f, edge = new float[1] };
        var hand = new DeepRescue(solid, new Vector3(50f, 50f, 50f), 0f);
        for (int i = 0; i < 30; i++)
        {
            hand.Step(0.1f);
            folk.Helps(hand, 0.1f);
        }
        Assert.That(Acts[cast.helper.act], Is.EqualTo("leading by the wrist"));
        Assert.That(Vector3.Distance(cast.helper.now.at, hand.eye), Is.LessThan(1.2f));
    }

    static DeepFolk Raised(DeepPerson[] souls, Vector3 eye, Vector3 way, float seconds, float h, bool storm, List<string> signs, int evening = 3, bool raised = true)
    {
        var folk = Town(out _, souls);
        folk.Goes(0f, 0.1f, h, eye, way);
        string last = null;
        for (float t = 0.1f; t < seconds; t += 0.1f)
        {
            folk.Raises(raised, evening, h, storm, eye, way, 0.1f);
            folk.Goes(t, 0.1f, h, eye, way);
            string now = folk.Hands.Greets ? "greets" : folk.Hands.Says?.means;
            if (now != null && now != last) signs.Add(now);
            last = now;
        }
        return folk;
    }

    [Test]
    public void ARaisedHandIsAnsweredWithBothAndThenInSignsNoneTwice()
    {
        var p = One(0, new Vector3(0f, 0f, 6f));
        var signs = new List<string>();
        var folk = Raised(new[] { p }, new Vector3(0f, 1f, 0f), Vector3.forward, 60f, 0f, false, signs);
        Assert.That(signs[0], Is.EqualTo("greets"));
        Assert.That(signs.Count, Is.GreaterThan(3));
        CollectionAssert.AllItemsAreUnique(signs);
        Assert.That(folk.Met, Is.SameAs(p), "six metres off, and it is they who answer");
        Assert.That(p.now.yaw, Is.EqualTo(Mathf.PI).Within(0.1f).Or.EqualTo(-Mathf.PI).Within(0.1f));
    }

    [Test]
    public void NobodyAnswersAHandThatIsNotUpNorInTheirSleepNorBehindOne()
    {
        var signs = new List<string>();
        Raised(new[] { One(0, new Vector3(0f, 0f, 6f)) }, new Vector3(0f, 1f, 0f), Vector3.forward, 5f, 0f, false, signs, raised: false);
        Raised(new[] { One(0, new Vector3(0f, 0f, 6f)) }, new Vector3(0f, 1f, 0f), Vector3.back, 5f, 0f, false, signs);
        var sleeps = One(0, new Vector3(0f, 0f, 6f));
        (sleeps.hasBed, sleeps.bed, sleeps.asleep, sleeps.away) = (true, sleeps.day, false, false);
        var folk = Town(out _, sleeps);
        folk.Goes(0f, 0.1f, 0.95f, Far, Vector3.back);
        folk.Goes(1f, 0.1f, 0.95f, Far, Vector3.back);
        Assert.That(sleeps.asleep, Is.True);
        folk.Raises(true, 3, 0.95f, false, new Vector3(0f, 1f, 0f), Vector3.forward, 0.1f);
        Assert.That(folk.Hands.Whom, Is.Null);
        Assert.That(signs, Is.Empty);
    }

    [Test]
    public void WhatHandsSayFitsTheHourAndTheWaterOverhead()
    {
        List<string> By(float h, bool storm)
        {
            var signs = new List<string>();
            Raised(new[] { One(0, new Vector3(0f, 0f, 6f)) }, new Vector3(0f, 1f, 0f), Vector3.forward, 40f, h, storm, signs);
            return signs;
        }
        Assert.That(By(0f, true)[1], Does.StartWith("The big water"));
        Assert.That(By(0f, false), Has.None.StartsWith("The big water").And.None.StartsWith("The lamps"));
        Assert.That(By(0.5f, false)[1], Does.StartWith("The lamps"));
    }

    [Test]
    public void EveryKindOfPersonHasThreeSignsOfTheirOwnAndNoneIsLikeAnother()
    {
        foreach (var kind in new[] { "herder", "gossip-round", "gossip-long", "child", "elder", "deepling", "grower", "keeper", "father", "small" }) Assert.That(DeepHands.All.Count(s => s.who == kind), Is.EqualTo(3), kind);
        CollectionAssert.AllItemsAreUnique(DeepHands.All.Select(s => s.means));
        foreach (var s in DeepHands.All) Assert.That(System.Text.RegularExpressions.Regex.Matches(s.means, @"[.?!]+(\s|$)").Count, Is.InRange(1, 2), s.means);
    }

    [Test]
    public void WhoIsAngryIsLeftAloneAndLoweringTheHandEndsIt()
    {
        var p = One(0, new Vector3(0f, 0f, 6f));
        p.usual = DeepFeeling.Angry;
        var signs = new List<string>();
        Raised(new[] { p }, new Vector3(0f, 1f, 0f), Vector3.forward, 6f, 0f, false, signs);
        Assert.That(signs, Is.Empty);
        var q = One(0, new Vector3(0f, 0f, 6f));
        var folk = Raised(new[] { q }, new Vector3(0f, 1f, 0f), Vector3.forward, 6f, 0f, false, signs);
        for (float t = 6f; t < 14f; t += 0.1f)
        {
            folk.Raises(false, 3, 0f, false, new Vector3(0f, 1f, 0f), Vector3.forward, 0.1f);
            folk.Goes(t, 0.1f, 0f, new Vector3(0f, 1f, 0f), Vector3.forward);
        }
        Assert.That(folk.Hands.Whom, Is.Null);
        Assert.That(Acts[q.act], Is.EqualTo(DeepFolk.Still));
    }

    static DeepFolk Street(out DeepPerson bearer, out DeepPerson quarrels)
    {
        var b = One(0, Vector3.zero);
        (b.hasErrand, b.thing, b.errand) = (true, "jar", new DeepErrand { from = Vector3.zero, to = new Vector3(8.5f, 0f, 0f), long_ = 8.5f });
        DeepPerson one = One(1, Vector3.left * 4f), two = One(2, Vector3.left * 6f);
        (one.pose, two.pose) = (DeepPose.QuarrelsGrower, DeepPose.QuarrelsHerder);
        (bearer, quarrels) = (b, one);
        return Town(out _, b, one, two);
    }

    [TestCase(1f / 90f, 1f / 20f, 0f)]
    [TestCase(1f / 24f, 1f / 60f, 31.7f)]
    [TestCase(1f / 60f, 1f / 15f, 212.3f)]
    public void TwoFriendsSeeEverybodyInOnePlaceByTheHostsClockAtAnyFrameRateAndWheneverOneJoins(float hosts, float friends, float joins)
    {
        DeepFolk host = Street(out var hers, out var quarrel), friend = Street(out var his, out var too);
        float next = 0f;
        for (float t = 0f; t < joins; t += hosts) host.Goes(t, hosts, 0f, Far, Toward);
        for (int i = 0; i < 1500; i++)
        {
            float t = joins + i * hosts;
            host.Goes(t, hosts, 0f, Far, Toward);
            if (t < joins + next) continue;
            next += friends;
            friend.Goes(t, friends, 0f, Far, Toward);
            Assert.That((hers.now.at - his.now.at).magnitude, Is.LessThan(0.01f), $"at {t:0.0} s");
            Assert.That(Acts[too.act], Is.EqualTo(Acts[quarrel.act]));
        }
    }

    [Test]
    public void WhatFriendsSeeTogetherGoesByTheClockTheyShareAndNotByEachGamesOwn()
    {
        string scripts = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(Here()), "../../unity/Assets/Boat/Scripts/City");
        foreach (var (file, call) in new[] { ("Game/Deep/DeepInWorld.cs", "folk.Goes("), ("Game/Deep/DeepInWorld.cs", "DeepFishes.All("), ("Game/FarTowns/BroughtInPlay.cs", "lamps.Step("), ("Scene/TownFolkShown.cs", " Step(") })
            foreach (var line in System.IO.File.ReadAllLines(System.IO.Path.Combine(scripts, file)).Where(l => l.Contains(call) && !l.Contains("void ")))
                Assert.That(line, Does.Contain("(float)GameClock.Now").And.Not.Contain("GameClock.Time"), $"{file}: Time is this game's own since it began, Now the host's");
    }

    static string Here([System.Runtime.CompilerServices.CallerFilePath] string file = "") => file;
}
