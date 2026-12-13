// The boat workbench's plan (C179): every vessel on its own berth in a row with room between, found by its name; a mooring pulls a boat back to its place and heading; the eyes stand round and above the vessel and look at it; parts sorted into their groups by name; parts clear of every other and bare shapes found.
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

public class BoatWorkbenchPlanTests
{
    [Test]
    public void EveryVesselHasItsOwnBerthWithRoomBetween()
    {
        var all = BoatWorkbenchPlan.All;
        Assert.That(all.Length, Is.EqualTo(6));
        for (int i = 1; i < all.Length; i++)
        {
            float apart = BoatWorkbenchPlan.Berth(all[i]).x - BoatWorkbenchPlan.Berth(all[i - 1]).x;
            float needed = 0.5f * (BoatWorkbenchPlan.LengthOf(all[i]) + BoatWorkbenchPlan.LengthOf(all[i - 1]));
            Assert.That(apart, Is.GreaterThanOrEqualTo(needed + BoatWorkbenchPlan.Gap - 0.01f));
        }
        foreach (var v in all)
        {
            Assert.That(BoatWorkbenchPlan.TryNamed(BoatWorkbenchPlan.NameOf(v), out var found) && found == v);
            Assert.That(BoatWorkbenchPlan.TryNamed(v.ToString().ToLowerInvariant(), out found) && found == v);
        }
        Assert.That(BoatWorkbenchPlan.TryNamed("village-canoe", out var canoe) && canoe == BoatWorkbenchPlan.Vessel.VillageCanoe);
        Assert.That(BoatWorkbenchPlan.TryNamed("galleon", out _), Is.False);
    }

    [Test]
    public void AMooringPullsBackToItsPlaceAndHeading()
    {
        var held = BoatWorkbenchPlan.Held(new Vector3(3f, 0f, -2f), Vector3.zero);
        Assert.That(held.x, Is.LessThan(0f));
        Assert.That(held.z, Is.GreaterThan(0f));
        Assert.That(held.y, Is.EqualTo(0f));
        Assert.That(BoatWorkbenchPlan.Held(Vector3.zero, new Vector3(1f, 0f, 0f)).x, Is.LessThan(0f));
        Assert.That(BoatWorkbenchPlan.TurnHeld(0.3f, 0f), Is.LessThan(0f));
        Assert.That(BoatWorkbenchPlan.TurnHeld(0f, -0.5f), Is.GreaterThan(0f));
    }

    [Test]
    public void TheEyesStandRoundTheVesselAndLookAtIt()
    {
        var middle = new Vector3(40f, 0f, 0f);
        foreach (var v in BoatWorkbenchPlan.All)
        {
            float length = BoatWorkbenchPlan.LengthOf(v);
            for (float t = 0f; t < 1f; t += 0.125f)
            {
                var eye = BoatWorkbenchPlan.EyeAt(BoatWorkbenchPlan.Eye.Turntable, middle, length, t);
                var flat = new Vector2(eye.x - middle.x, eye.z - middle.z).magnitude;
                Assert.That(flat, Is.GreaterThan(length));
                Assert.That(eye.y, Is.GreaterThan(1f));
                var close = BoatWorkbenchPlan.EyeAt(BoatWorkbenchPlan.Eye.Orbit, middle, length, t);
                Assert.That(new Vector2(close.x - middle.x, close.z - middle.z).magnitude, Is.LessThan(flat));
            }
            var aboard = BoatWorkbenchPlan.EyeAt(BoatWorkbenchPlan.Eye.Aboard, middle, length, 0f);
            Assert.That(BoatWorkbenchPlan.LookAt(BoatWorkbenchPlan.Eye.Aboard, middle, length).z, Is.GreaterThan(aboard.z));
        }
    }

    [Test]
    public void PartsAreSortedIntoTheirGroupsAndFaultsFound()
    {
        Assert.That(BoatWorkbenchPlan.GroupOf("Sail"), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Rigging));
        Assert.That(BoatWorkbenchPlan.GroupOf("Mast step"), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Rigging));
        Assert.That(BoatWorkbenchPlan.GroupOf("Cabin table"), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Inside));
        Assert.That(BoatWorkbenchPlan.GroupOf("Steering oar"), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Gear));
        Assert.That(BoatWorkbenchPlan.GroupOf("Hull"), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Hull));
        Assert.That(BoatWorkbenchPlan.Bare("Cube"));
        Assert.That(BoatWorkbenchPlan.Bare("Hull look"), Is.False);
        var lows = new List<Vector3> { Vector3.zero, new(0.9f, 0f, 0f), new(5f, 5f, 5f) };
        var highs = new List<Vector3> { Vector3.one, new(2f, 1f, 1f), new(6f, 6f, 6f) };
        Assert.That(BoatWorkbenchPlan.FloatingClear(lows, highs), Is.EqualTo(new List<int> { 2 }));
        Assert.That(BoatWorkbenchPlan.FloatingClear(new List<Vector3> { Vector3.zero }, new List<Vector3> { Vector3.one }), Is.Empty);
    }
}
