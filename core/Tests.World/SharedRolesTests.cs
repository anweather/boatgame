// Who a machine plays as through the network's port (#1385): one still joining (listening, the shared world not yet spawned here) plays as alone and keeps its world, never as crew, so nothing is sent before the connection is up; once joined it is crew, the host the keeper.
using NUnit.Framework;

public class SharedRolesTests
{
    [Test]
    public void F6ToF9AreTheHostsWhoeverRunsTheRaft()
    {
        bool friend = SharedRoles.Keeper(joined: true, host: false), host = SharedRoles.Keeper(joined: true, host: true), alone = SharedRoles.Keeper(joined: false, host: true);
        Assert.IsFalse(SharedRoles.MaySkipAhead(friend), "a friend's machine that runs the raft sends it nowhere");
        Assert.IsFalse(SharedRoles.TakesTheRaftBackFirst(friend, raftRunHere: false));
        Assert.IsTrue(SharedRoles.MaySkipAhead(host) && SharedRoles.MaySkipAhead(alone));
        Assert.IsTrue(SharedRoles.TakesTheRaftBackFirst(host, raftRunHere: false), "run by a friend two kilometres off, or asleep there");
        Assert.IsFalse(SharedRoles.TakesTheRaftBackFirst(host, raftRunHere: true));
    }

    [Test]
    public void AloneIsTheKeeperAndNotTogether()
    {
        Assert.IsFalse(SharedRoles.Together(joined: false, listening: false));
        Assert.IsFalse(SharedRoles.Crew(joined: false, listening: false, host: true));
        Assert.IsTrue(SharedRoles.Keeper(joined: false, host: true));
    }

    [Test]
    public void StillJoiningPlaysAsAloneNotAsCrew()
    {
        Assert.IsFalse(SharedRoles.Together(joined: false, listening: true), "listening while the connection is under way is not together yet");
        Assert.IsFalse(SharedRoles.Crew(joined: false, listening: true, host: false), "no crew's send before the shared world is spawned here");
        Assert.IsTrue(SharedRoles.Keeper(joined: false, host: false), "it keeps its own world meanwhile");
    }

    [Test]
    public void JoinedACrewMemberIsCrewAndTheHostTheKeeper()
    {
        Assert.IsTrue(SharedRoles.Together(joined: true, listening: true));
        Assert.IsTrue(SharedRoles.Crew(joined: true, listening: true, host: false));
        Assert.IsFalse(SharedRoles.Keeper(joined: true, host: false));
        Assert.IsTrue(SharedRoles.Together(joined: true, listening: true));
        Assert.IsFalse(SharedRoles.Crew(joined: true, listening: true, host: true));
        Assert.IsTrue(SharedRoles.Keeper(joined: true, host: true));
    }

    [Test]
    public void LeftTheSessionIsAloneAgain()
    {
        Assert.IsFalse(SharedRoles.Together(joined: true, listening: false));
        Assert.IsFalse(SharedRoles.Crew(joined: true, listening: false, host: false));
    }
}
