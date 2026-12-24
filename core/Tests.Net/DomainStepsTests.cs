using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The host loading a save made at a great city (#1573): through the wait for the city every boat stays the host's, so the load can lay them all at the quay; the masters are worked out again a second after it is done, and as often as before when nothing loads.
public class DomainStepsTests
{
    const ulong Host = 0, Friend = 1;
    const float CityReady = 7.8f, Frame = 1f / 60f;

    static ulong? RunBy(ulong[] crew, Vector2 boat, (ulong, Vector2)[] players)
    {
        var masters = Domains.Masters(players, Host);
        return Domains.BoatMaster(crew, boat, players, masters, Host);
    }

    static (bool raftHosts, bool friendsHosts, int steps) Load(float seconds)
    {
        var steps = new DomainSteps();
        steps.Hold();
        var atCity = (Host, new Vector2(9000f, 0f));
        ulong? raft = Host, friends = Host;
        int count = 0;
        for (float t = 0f; t < seconds; t += Frame)
        {
            if (!steps.Due(t)) continue;
            count++;
            raft = RunBy(new ulong[0], Vector2.zero, new[] { atCity });
            friends = RunBy(new[] { Friend }, Vector2.zero, new[] { atCity, (Friend, Vector2.zero) });
        }
        return (raft == Host, friends == Host, count);
    }

    [Test]
    public void EveryBoatIsStillTheHostsWhenTheCityIsReady([Values(1.5f, CityReady, 28f)] float seconds)
    {
        var (raft, friends, steps) = Load(seconds);
        TestContext.Out?.WriteLine($"ready after {seconds} s: the empty raft the host's {raft}, a friend's boat the host's {friends}, masters worked out {steps} times");
        Assert.IsTrue(raft, "the empty raft 9 km off does not fall asleep where she lies");
        Assert.IsTrue(friends, "a friend's boat is not handed back before it is laid");
    }

    [Test]
    public void ThenTheMastersAreWorkedOutASecondAfterTheLoadAndEverySecond()
    {
        var steps = new DomainSteps();
        Assert.IsTrue(steps.Due(0f));
        Assert.IsFalse(steps.Due(0.5f));
        steps.Hold();
        Assert.IsFalse(steps.Due(20f));
        steps.Release(20f);
        Assert.IsFalse(steps.Due(20.5f));
        Assert.IsTrue(steps.Due(21f));
        Assert.IsTrue(steps.Due(22f));
    }
}
