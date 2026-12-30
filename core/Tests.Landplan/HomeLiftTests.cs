// A save made on the home island's other shape (C160), loaded on this one: whatever lay on ground that has since risen over it is lifted clear of it, and all else, above the ground, at sea or on the village's kept ground, stays where it was left; a save made on the same shape moves nothing.
using NUnit.Framework;
using UnityEngine;

public class HomeLiftTests
{
    [Test]
    public void WhatTheRisenGroundWouldBuryIsLiftedAndNothingElseIsMoved()
    {
        IslandPlan was = IslandPlan.MakeKeptHome(1), now = IslandPlan.MakeHome(1);
        var lift = new HomeLift(was, now);
        int buried = 0, kept = 0;
        for (float x = -700f; x <= 300f; x += 25f)
            for (float y = -500f; y <= 500f; y += 25f)
            {
                var at = now.village + new Vector2(x, y);
                float before = HomeLift.GroundOf(was, at), after = HomeLift.GroundOf(now, at);
                float lay = Mathf.Max(before, 0f);
                var thing = new Vector3(at.x, lay, at.y);
                var found = lift.Onto(thing);
                Assert.AreEqual(thing.x, found.x);
                Assert.AreEqual(thing.z, found.z);
                if (lift.OnKeptGround(at))
                {
                    kept++;
                    Assert.AreEqual(thing.y, found.y, $"moved on the village's kept ground at {at}");
                }
                else if (after > lay + 0.1f)
                {
                    buried++;
                    Assert.AreEqual(after + HomeLift.Clear, found.y, 1e-3f, $"left under the ground at {at}");
                }
                else if (after < lay) Assert.AreEqual(thing.y, found.y, $"moved where nothing buries it at {at}");
                var high = new Vector3(at.x, 400f, at.y);
                Assert.AreEqual(high, lift.Onto(high), "a thing up in the air");
            }
        Assert.Greater(buried, 50);
        Assert.Greater(kept, 5);
        Assert.IsTrue(lift.OnKeptGround(now.village));
    }

    [Test]
    public void ASaveMadeOnTheSameShapeMovesNothing()
    {
        Assert.IsNull(HomeLift.For(1, true, new IslandWorld()));
        Assert.IsNotNull(HomeLift.For(1, false, new IslandWorld()));
    }

    [Test]
    public void AThingInACaveIsNotPutOnTheHillAboveHoweverFarBelowItItsFloorIs()
    {
        Assert.IsTrue(HomeLift.InACave(false, true, true), "rock over it and a floor deep below");
        Assert.IsTrue(HomeLift.InACave(true, false, false), "a cave is there by its plan, and not laid yet");
        Assert.IsFalse(HomeLift.InACave(false, false, false), "buried where the hill rose");
        Assert.IsFalse(HomeLift.InACave(false, false, true), "buried, and a cave far under it");
        Assert.IsFalse(HomeLift.InACave(false, true, false), "a stone's belly over it and nothing below");
    }

    [Test]
    public void WhoeverWasSavedWhereAHillHasSinceRisenStandsOnIt()
    {
        Assert.AreEqual(new Vector3(3f, 42f + HomeLift.Clear, 4f), HomeLift.OutOf(new Vector3(3f, 30f, 4f), 42f));
        Assert.IsNull(HomeLift.OutOf(new Vector3(3f, 41.8f, 4f), 42f), "on the ground");
        Assert.IsNull(HomeLift.OutOf(new Vector3(3f, 50f, 4f), 42f), "on a floor above it");
        Assert.IsNull(HomeLift.OutOf(new Vector3(3f, 0f, 4f), float.NegativeInfinity), "no land there");
        Assert.IsNotNull(HomeLift.OutOf(new Vector3(3f, 41.8f, 4f), 42f, HomeLift.Buried), "a coconut is smaller than a player");
        Assert.IsNull(HomeLift.OutOf(new Vector3(3f, 42.05f, 4f), 42f, HomeLift.Buried), "one that lies on the ground");
    }
}
