// Who asks for the ground here (GroundHere) hears whoever raises the islands and nobody else: the seed and the heights are theirs, and with no islands raised there is the first world and no ground, never an error.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class GroundHereTests
{
    sealed class Slope : IGroundHere
    {
        public int Seed => 13;
        public bool Ready => true;
        public bool Standing => true;
        public IEnumerable<IslandPlan> Plans => new IslandPlan[0];
        public float HeightAt(Vector2 xz) => xz.x + 10f * xz.y;
        public IslandPlan PlanAt(Vector2 xz) => null;
        public bool ShowsNear(IslandPlan plan) => false;
    }

    [TearDown]
    public void NoneRaised() => GroundHere.Now = null;

    [Test]
    public void WithNoIslandsRaisedItIsTheFirstWorldAndNoGround()
    {
        GroundHere.Now = null;
        Assert.AreEqual(GroundHere.FirstSeed, GroundHere.Seed);
        Assert.AreEqual(GroundHere.NoGround, GroundHere.HeightAt(new Vector3(3f, 8f, 4f)));
    }

    [Test]
    public void WhoeverRaisesTheIslandsAnswersForTheWorldAndItsGround()
    {
        GroundHere.Now = new Slope();
        Assert.AreEqual(13, GroundHere.Seed);
        Assert.AreEqual(43f, GroundHere.HeightAt(new Vector3(3f, 8f, 4f)));
    }
}
