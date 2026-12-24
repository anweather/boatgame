// The ordinary islands' people as the game has them (HomesAlive, HomesTalk): out by the hour at their work, round the fire at dusk and abed at night, no one walking through a wall; the children down to the landing before a boat, a grown one behind them, all back at their work after; the same for two players whose boats are a moment apart; and what the place knows said once a visit, in the talk's own way.
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class HomesAliveTests
{
    const float Hour = 200f;

    static PeopleRows rows;
    static IReadOnlyDictionary<string, PersonFrame> frames;
    static readonly Dictionary<int, HomesWalks> walks = new();

    [OneTimeTearDown]
    public void LetGo() => walks.Clear();

    static string Text(string file)
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        return File.ReadAllText(Path.Combine(at.FullName, "unity", "Assets", "Boat", "People", file));
    }

    static HomesAlive Alive(int which)
    {
        rows ??= new PeopleRows(Text("people.txt"), Text("parts.txt"));
        frames ??= PersonFrame.Read(Text("bodies.txt"));
        var laid = HomesLandTests.Made(which).land.places[0];
        if (!walks.TryGetValue(which, out var ways)) walks[which] = ways = new HomesWalks(laid);
        return new HomesAlive(laid, Vector2.zero, rows, frames, Hour, ways);
    }

    const int TheGiantsVillage = 6;

    static PersonActing Acting()
    {
        var at = new DirectoryInfo(TestContext.CurrentContext.TestDirectory);
        while (!Directory.Exists(Path.Combine(at.FullName, "unity", "Assets"))) at = at.Parent;
        var moves = new PersonMoves();
        foreach (var f in Directory.GetFiles(Path.Combine(at.FullName, "unity", "Assets", "Boat", "People", "Moves"), "*.bytes")) moves.Add(Path.GetFileNameWithoutExtension(f), File.ReadAllBytes(f));
        return new PersonActing(moves);
    }

    static int Seen(HomesAlive a, float hour) => a.life.people.Count(p => a.life.Now(p, hour * Hour).seen);

    [Test]
    public void TheyAreOutByTheHourAndAbedAtNight([NUnit.Framework.Range(0, 10)] int which)
    {
        var a = Alive(which);
        Assert.AreEqual(a.laid.People, a.life.people.Count);
        foreach (float hour in new[] { 7f, 10f, 14.5f, 18.7f }) Assert.GreaterOrEqual(Seen(a, hour), Mathf.CeilToInt(a.laid.People * 0.8f), $"at {hour}");
        foreach (float hour in new[] { 1f, 4.9f, 22.5f, 23.9f }) Assert.AreEqual(0, Seen(a, hour), $"at {hour}");
        int works = a.life.people.Count(p => a.life.Now(p, 10f * Hour) is { seen: true, walks: false } n && n.stay.post.steady > 0f);
        Assert.Greater(works, 0, "nobody is at work");
        if (a.laid.home.kind != HomesKind.Farmstead) Assert.Greater(a.life.people.Count(p => a.life.Now(p, 19f * Hour) is { seen: true, walks: false } n && n.stay.post.circle is HomesFolk.Fire or HomesFolk.Bench), 3, "nobody sits by the fire");
    }

    [Test]
    public void NobodyWalksThroughAWallOrLeapsFromPlaceToPlace([NUnit.Framework.Range(0, 10)] int which)
    {
        var a = Alive(which);
        var wrong = new List<string>();
        foreach (var p in a.life.people)
        {
            Vector3? was = null;
            for (float t = 5f * Hour; t < 22f * Hour; t += 1f)
            {
                var n = a.life.Now(p, t);
                if (!n.seen)
                {
                    was = null;
                    continue;
                }
                var at = new Vector2(n.at.x, n.at.z);
                if (was is { } w && (new Vector2(w.x, w.z) - at).magnitude > 1.7f) wrong.Add($"{p.name} leaps {(new Vector2(w.x, w.z) - at).magnitude:0.0} m at {t / Hour:0.00}");
                was = n.at;
                foreach (var h in a.laid.houses)
                    if (h.Outside(at) < 0f && Vector2.Distance(at, h.Door(a.laid.hand)) > 1.1f && !OnThePorch(h, at, a.laid.hand)) wrong.Add($"{p.name} is in the wall of {h.lot.called} at {t / Hour:0.00}");
            }
        }
        Assert.LessOrEqual(wrong.Count, which == TheGiantsVillage ? 1 : 0, string.Join("\n", wrong.Take(12)));
    }

    static bool OnThePorch(HomesHouse h, Vector2 at, HomesHand hand) => at - h.Door(hand) is var off && Vector2.Dot(off, h.front) > -0.4f && Mathf.Abs(Vector2.Dot(off, h.Across)) < h.lot.wide * 0.5f;

    static float Sail(HomesAlive a, float t, float late = 0f)
    {
        float metres = 460f;
        for (int k = 0; k < 400; k++, t += 1f)
        {
            metres = Mathf.Max(8f, 460f - 3f * Mathf.Max(0f, k - late));
            a.Boat(t, metres);
        }
        return t;
    }

    [Test]
    public void ABoatBringsTheChildrenDownAndTheyGoBackAfter([NUnit.Framework.Range(0, 10)] int which)
    {
        var a = Alive(which);
        float t = 10.5f * Hour;
        Assert.IsNotEmpty(a.greeters);
        Assert.GreaterOrEqual(a.Teller, 0, "no grown one goes down");
        a.Boat(t, 460f);
        Assert.IsFalse(a.Greets);
        bool comes = a.Boat(t + 1f, 299f);
        Assert.AreEqual(comes, !a.TooFar);
        if (a.TooFar)
        {
            Assert.IsFalse(a.laid.byTheShore);
            Assert.IsFalse(a.Greets);
            Assert.IsTrue(a.greeters.All(w => !a.IsDown(w, t + 600f)), "nobody sets out who would come too late");
            return;
        }
        float there = t + 1f;
        while (there < t + 420f && !a.greeters.All(w => a.IsDown(w, there))) there += 1f;
        TestContext.Out?.WriteLine($"{a.laid.key}: {a.greeters.Count} come down, all there in {there - t:0} s");
        Assert.Less(there - t, a.laid.byTheShore ? 130f : 419f);
        for (float s = t + 2f; s < there; s += 1f) a.Boat(s, 200f);
        a.Boat(there + 1f, 20f);
        float after = there + 1f + HomesAlive.Beat + HomesAlive.Stays;
        Assert.IsTrue(a.greeters.All(w => a.IsDown(w, after - HomesAlive.Beat - 1f)), "they wait while she lands");
        a.Boat(after + 5f, 20f);
        float back = after + 420f;
        Assert.IsFalse(a.greeters.Any(w => a.IsDown(w, back)), "they go back to their work");
        Assert.IsFalse(a.Boat(back, 20f), "a boat that lies there brings nobody down again");
        a.Boat(back + 1f, 500f);
        Assert.IsTrue(a.Boat(back + 2f, 290f), "the next one does");
    }

    [Test]
    public void TwoPlayersSeeTheSamePeopleAtTheSameWork()
    {
        HomesAlive a = Alive(2), b = Alive(2);
        float t = 11f * Hour;
        Sail(a, t);
        Sail(b, t, 0.4f);
        for (float s = 5f * Hour; s < 22f * Hour; s += 37f)
            for (int i = 0; i < a.life.people.Count; i++)
            {
                LiveNow x = a.life.Now(a.life.people[i], s), y = b.life.Now(b.life.people[i], s);
                Assert.AreEqual(x.seen, y.seen);
                Assert.Less((x.at - y.at).magnitude, 0.01f, $"{a.life.people[i].name} at {s / Hour:0.0}");
                if (x.seen) Assert.AreEqual(x.act.name, y.act.name);
            }
    }

    [Test]
    public void WhatThePlaceKnowsIsSaidOnceAVisit([NUnit.Framework.Range(0, 10)] int which)
    {
        var a = Alive(which);
        float t = 10.5f * Hour;
        a.Boat(t, 460f);
        a.Boat(t + 1f, 299f);
        float there = t + 1f;
        while (there < t + 600f && !(a.IsDown(a.Teller, there) || a.TooFar && a.TellerNow(there) is { seen: true, walks: false } n && n.stay.post?.posture == Posture.Stand && n.stay.to > there + 30f)) there += 1f;
        there += 2f;
        a.Boat(there, 20f);
        var by = a.TellerNow(there).at + new Vector3(2f, 0f, 0f);
        Assert.IsNull(a.Hears(there, by + new Vector3(30f, 0f, 0f)), "said to nobody");
        string said = a.Hears(there, by);
        Assert.IsNotEmpty(said);
        Assert.AreEqual("talking, standing", a.TellerNow(there + 3f).act.name);
        Assert.IsNull(a.Hears(there + 20f, by), "said twice");
        var line = HomesTalk.Line(a, said, 1000.0);
        Assert.LessOrEqual(line.Sentences, 2);
        Assert.IsFalse(said.Any(char.IsDigit), said);
        Assert.IsNotEmpty(Murmur.Of(line));
        TestContext.Out?.WriteLine(said);
    }

    [Test]
    public void AShoreIsShownWithTheArmAlongTheWayAndTheEyesOverIt([NUnit.Framework.Range(0, 330, 66)] int bearing)
    {
        var a = Alive(2);
        var acting = Acting();
        float t = 10.5f * Hour;
        a.Boat(t, 460f);
        a.Boat(t + 1f, 299f);
        float there = t + 1f;
        while (there < t + 600f && !a.IsDown(a.Teller, there)) there += 1f;
        there += 2f;
        a.Boat(there, 20f);
        var from = a.TellerNow(there).at;
        var way = new Vector2(Mathf.Sin(bearing * Mathf.Deg2Rad), Mathf.Cos(bearing * Mathf.Deg2Rad));
        var one = a.life.people[a.Teller];
        a.shore = new Vector2(from.x, from.z) + way * 7000f;
        a.armOff = ShowsTheWay.ArmOff(acting, one.frame);
        Assert.IsNotNull(a.Hears(there, from + Vector3.right * 2f));
        var pose = new PersonPose(one.frame);
        float nearest = 180f, furthest = 0f;
        for (float s = there + LiveVillage.SaysFirst; s < there + HomesAlive.TellsFor; s += 0.1f)
        {
            var n = a.TellerNow(s);
            if (n.act.name != "pointing the way, standing" || n.share < 1f) continue;
            Assert.Less(Vector2.Angle(new Vector2(n.looks.Value.x - n.at.x, n.looks.Value.z - n.at.z), way), 1f);
            acting.Lay(pose, n.act, n.actTime, n.seat);
            for (int side = 0; side < 2; side++)
            {
                var reach = Quaternion.Euler(0f, n.turn, 0f) * (pose.at[PersonBones.Hand(side)] - pose.at[PersonBones.Head]);
                float far = new Vector2(reach.x, reach.z).magnitude;
                if (far <= furthest) continue;
                furthest = far;
                nearest = Vector2.Angle(new Vector2(reach.x, reach.z), way);
            }
        }
        TestContext.Out?.WriteLine($"the arm {nearest:0} degrees off the shore, {furthest:0.00} m out");
        Assert.Greater(furthest, 0.4f);
        Assert.Less(nearest, 12f);
        Assert.IsTrue(a.Asked(there + HomesAlive.AskedEvery + 1f, from + Vector3.right * 2f), "a raised hand is told again");
    }
}
