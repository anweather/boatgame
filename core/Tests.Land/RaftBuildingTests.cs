// The raft one builds first and what two hands do with a part of her (RaftBuilding, PartInHands), as the game and the page of the first ten minutes both ask them.
using NUnit.Framework;
using UnityEngine;

public class RaftBuildingTests
{
    [Test]
    public void TheMastFindsNoPlaceBeforeTheLastLogIsIn()
    {
        var raft = new RaftBuilding();
        for (int i = RaftBuilding.AtStart; i < RaftBuilding.Logs; i++)
        {
            Assert.IsFalse(raft.Lay(LooseKind.Mast), $"the mast stood with {i} logs");
            Assert.IsTrue(raft.Lay(LooseKind.Log));
        }
        Assert.IsFalse(raft.Lay(LooseKind.Log), "a seventh log went in");
        Assert.IsFalse(raft.Whole);
        Assert.IsTrue(raft.Lay(LooseKind.Mast));
        Assert.IsTrue(raft.Whole);
        Assert.IsFalse(raft.Takes(LooseKind.Torch));
    }

    [Test]
    public void TheLogsGoInFromOutsideSoThatTheGapsAreLeftInTheMiddle()
    {
        var across = new float[RaftBuilding.Logs];
        for (int i = 0; i < across.Length; i++) across[i] = RaftBuilding.Across(i, 0.4f);
        Assert.AreEqual(new[] { -1f, 1f, -0.6f, 0.6f, -0.2f, 0.2f }, across);
    }

    [Test]
    public void AHandFindsALogAnywhereAlongItAndNotPastItsEnd()
    {
        var eye = new Vector3(0f, 1.6f, 0f);
        Vector3 a = new Vector3(-2f, 0.2f, 1.5f), b = new Vector3(2f, 0.2f, 1.5f);
        foreach (float x in new[] { -1.8f, 0f, 1.8f })
        {
            Assert.IsTrue(PartInHands.Toward(eye, (new Vector3(x, 0.2f, 1.5f) - eye).normalized, a, b, 3.2f, out var point, out float off));
            Assert.Less(off, 1e-3f);
            Assert.AreEqual(x, point.x, 1e-3f);
        }
        PartInHands.Toward(eye, (new Vector3(3.2f, 0.2f, 1.5f) - eye).normalized, a, b, 9f, out _, out float past);
        Assert.Greater(past, PartInHands.TakenWithin);
        Assert.IsFalse(PartInHands.Toward(eye, Vector3.back, a, b, 3.2f, out _, out _), "behind one's back");
    }

    [Test]
    public void ALogIsCarriedAcrossBeforeTheEyes()
    {
        var eyes = new Vector3(4f, 1.6f, 7f);
        foreach (float yaw in new[] { 0f, 90f, 215f })
        {
            var ahead = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Assert.AreEqual(0f, Vector3.Dot(PartInHands.Across(yaw) * Vector3.forward, ahead), 1e-5f);
            Assert.AreEqual(PartInHands.Carried.z, Vector3.Dot(PartInHands.At(eyes, yaw) - eyes, ahead), 1e-5f);
        }
    }

    [Test]
    public void WhatIsMissingIsMarkedWhileOneCarriesAndForANewcomerAfterTheFirstLogToo()
    {
        var raft = new RaftBuilding();
        Assert.IsTrue(raft.ShowsWhatIsMissing(true, false, 2));
        Assert.IsFalse(raft.ShowsWhatIsMissing(false, true, 2), "before the first log nothing is given away");
        raft.Lay(LooseKind.Log);
        Assert.IsFalse(raft.ShowsWhatIsMissing(false, false, 2), "as it always was");
        Assert.IsTrue(raft.ShowsWhatIsMissing(false, true, 2));
        raft.Set(RaftBuilding.Logs, false);
        Assert.IsFalse(raft.ShowsWhatIsMissing(true, false, 2), "as it always was, the mast's foot is not marked");
        Assert.IsTrue(raft.ShowsWhatIsMissing(false, true, 2));
        raft.Lay(LooseKind.Mast);
        Assert.IsFalse(raft.ShowsWhatIsMissing(true, true, 2));
    }

    [Test]
    public void ALogGoesInFromTwoStepsFartherOnlyWhereThatIsAsked()
    {
        Vector3 site = Vector3.zero, crew = new Vector3(0f, 0f, -5f), eye = new Vector3(0f, 1.6f, -5f);
        Assert.IsFalse(CastawayPlaces.Lays(true, crew, site, site, eye, Vector3.up, 2f));
        Assert.IsTrue(CastawayPlaces.Lays(true, crew, site, site, eye, Vector3.up, 2f, true));
        var foot = new Vector3(0f, 0.2f, 1.4f);
        Assert.IsFalse(CastawayPlaces.Lays(false, crew, site, foot, eye, Vector3.up, 2f));
        Assert.IsTrue(CastawayPlaces.Lays(false, crew, site, foot, eye, Vector3.up, 2f, true), "the mast from the same place as the logs");
        Assert.IsFalse(CastawayPlaces.Lays(true, crew * 1.2f, site, site, eye, Vector3.up, 2f, true));
    }
}
