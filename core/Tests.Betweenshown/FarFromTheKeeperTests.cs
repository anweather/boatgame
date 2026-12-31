using System;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// A friend throws on an island the keeper's machine has not raised, for the host sails kilometres away: the island stands on the friend's machine alone, and on the keeper's its plan answers (LandBetween), so a thing comes down in the same place on both, on the hill and not under it.
public class FarFromTheKeeperTests
{
    const float Sea = 0f, Late = 0.15f;

    static float Hill(Vector2 at) => 40f - at.magnitude * 0.35f;

    sealed class Land : IGroundBetween
    {
        public bool raised;
        readonly LandBetween land = new(_ => Hill);

        public float Ground(Vector3 at) => land.Ground(at, raised ? Hill(new Vector2(at.x, at.z)) : null, raised, at.y - 40f);
        public float Sea(Vector3 at) => FarFromTheKeeperTests.Sea;
        public Vector3? Stops(Vector3 from, Vector3 to) => null;
    }

    static HandsOfOne Body(int who, Vector3 feet) => new() { who = who, chest = feet + Vector3.up * 1.1f, left = feet + new Vector3(-0.27f, 1.1f, 0.5f), right = feet + new Vector3(0.27f, 1.1f, 0.5f) };

    [TestCase(LooseKind.Coconut, 12f)]
    [TestCase(LooseKind.Torch, 8f)]
    [TestCase(LooseKind.Egg, 6f)]
    [TestCase(LooseKind.Bucket, 0f)]
    public void WhatAFriendThrowsOnAFarHillComesDownThereOnTheKeepersMachineToo(LooseKind kind, float fast)
    {
        var bodies = new List<HandsOfOne> { Body(0, new Vector3(6000f, 0f, 0f)), Body(1, new Vector3(3f, Hill(new Vector2(3f, 0f)), 0f)) };
        BetweenTwo host = new() { Kinds = LooseWays.Of }, friend = new() { Kinds = LooseWays.Of };
        host.Becomes(0, true, 100.0);
        friend.Becomes(1, false, 100.0);
        Land far = new(), near = new() { raised = true };
        var lies = new Vector3(3.3f, Hill(new Vector2(3.3f, 0.3f)) + 0.09f, 0.3f);
        host.Comes(LooseWays.Id(500), LooseWays.Of((int)kind), lies, lies);
        var under = new List<(double at, Action comes)>();
        Vector3? onHost = null, onFriend = null;
        bool took = false, threw = false;
        for (double now = 100.0; now < 108.0; now += 1.0 / 30.0)
        {
            foreach (var (_, comes) in under.FindAll(m => m.at <= now)) comes();
            under.RemoveAll(m => m.at <= now);
            host.Step(now, bodies, far);
            friend.Step(now, bodies, near);
            foreach (var x in host.ended) onHost ??= x.a;
            foreach (var x in friend.ended) onFriend ??= x.a;
            if (friend.Find(LooseWays.Id(500)) is { } it)
            {
                if (!took && now > 101.0) took = friend.Take(it, 0, ThingGrip.Right, bodies[1].chest, now);
                if (took && !threw && now > 102.0) threw = friend.LetGo(it, bodies[1].right, new Vector3(1f, 0.6f, 0f).normalized * fast, now);
            }
            if (friend.Asked() is { } asked) under.Add((now + Late, () => host.Hears(1, asked, now)));
            var told = host.Told();
            under.Add((now + Late, () => friend.Hears(told)));
        }
        Assert.That(threw, Is.True);
        Assert.That(onFriend, Is.Not.Null);
        Assert.That(onHost, Is.Not.Null);
        Assert.That((onHost.Value - onFriend.Value).magnitude, Is.LessThan(0.3f), $"it came down at {onHost} for the keeper and at {onFriend} for the friend");
        Assert.That(onHost.Value.y, Is.GreaterThan(20f), "under the hill, in the sea");
    }

    [Test]
    public void WhereTheIslandStandsHereItsOwnGroundIsTheGround()
    {
        int asked = 0;
        var land = new LandBetween(_ =>
        {
            asked++;
            return Hill;
        });
        Assert.That(land.Ground(Vector3.zero, 12f, true, -40f), Is.EqualTo(12f));
        Assert.That(asked, Is.Zero);
        for (int i = 0; i < 200; i++) land.Ground(new Vector3(i * 0.1f, 50f, 0f), null, false, -40f);
        Assert.That(asked, Is.EqualTo(1), "the plan is looked for at every step of a flight");
        Assert.That(new LandBetween(_ => null).Ground(Vector3.zero, null, false, -40f), Is.EqualTo(-40f), "over the open sea");
    }
}
