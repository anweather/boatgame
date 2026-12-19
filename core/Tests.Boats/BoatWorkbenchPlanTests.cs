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

    [Test]
    public void PartsAreGroupedByTheirRoleNotTheirName()
    {
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Ship's parts", "Inside", "FreshPlank" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Inside));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Ship's parts", "Hull", "FreshPlank" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Hull));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Look", "Sheet", "Cleat" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Rigging));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Look", "Anchor", "Post" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Gear));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Look", "Rig 2", "Mast" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Rigging));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Ship's parts", "Oar 12", "Oar FreshPlank" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Gear));
        Assert.That(BoatWorkbenchPlan.GroupOf(new[] { "Look", "Thwarts", "Thwarts Rope" }), Is.EqualTo(BoatWorkbenchPlan.PartGroup.Hull));
    }

    [Test]
    public void TheRunsLeaveTheRowAndTheDockLiesAcrossTheBows()
    {
        foreach (var v in BoatWorkbenchPlan.All) Assert.That(BoatWorkbenchPlan.RunFrom(v).z, Is.LessThan(-BoatWorkbenchPlan.LengthOf(v)));
        var toward = new Vector2(0.8f, 0.6f);
        float h = BoatWorkbenchPlan.ReachHeading(toward) * Mathf.Deg2Rad;
        var way = new Vector2(Mathf.Sin(h), Mathf.Cos(h));
        Assert.That(Mathf.Abs(Vector2.Dot(way, toward)), Is.LessThan(0.01f));
        Assert.That(way.y, Is.LessThan(0f));
        var (from, to) = BoatWorkbenchPlan.Dock;
        foreach (var v in BoatWorkbenchPlan.AtTheDock)
        {
            Assert.That(BoatWorkbenchPlan.Berth(v).x, Is.InRange(from.x, to.x));
            Assert.That(from.z - 0.5f * BoatWorkbenchPlan.DockWide, Is.GreaterThan(0.5f * BoatWorkbenchPlan.LengthOf(v) + 1f));
        }
        Assert.That(BoatWorkbenchPlan.Berth(BoatWorkbenchPlan.Vessel.Ship).x, Is.GreaterThan(to.x + BoatWorkbenchPlan.LengthOf(BoatWorkbenchPlan.Vessel.Ship) * 0.5f));
        Assert.That(BoatWorkbenchPlan.Piles(30f), Is.GreaterThanOrEqualTo(10));
    }

    static void Square(List<Vector3> c, List<int> o, int owner, float y, float x0, float size, bool up = true)
    {
        var a = new Vector3(x0, y, 0f); var b = new Vector3(x0 + size, y, 0f); var d = new Vector3(x0, y, size); var e = new Vector3(x0 + size, y, size);
        if (up) { c.AddRange(new[] { a, d, b, b, d, e }); } else { c.AddRange(new[] { a, b, d, b, e, d }); }
        o.Add(owner); o.Add(owner);
    }

    [Test]
    public void FacesLaidOnEachOtherAreFoundFighting()
    {
        var c = new List<Vector3>(); var o = new List<int>();
        Square(c, o, 0, 1f, 0f, 1f);
        Square(c, o, 1, 1.001f, 0.5f, 1f);
        Square(c, o, 2, 1f, 3f, 1f);
        Square(c, o, 3, 1f, 4f, 1f);
        Square(c, o, 4, 1f, 6f, 1f);
        Square(c, o, 5, 1f, 6f, 1f, false);
        Square(c, o, 6, 1.2f, 0f, 1f);
        var pairs = BoatWorkbenchPlan.Fighting(c, o);
        Assert.That(pairs.Count, Is.EqualTo(1));
        Assert.That((pairs[0].a, pairs[0].b), Is.EqualTo((0, 1)));
        Assert.That(o[pairs[0].at], Is.AnyOf(0, 1));
    }

    [Test]
    public void ASawToothedEdgeIsFoundJaggedAndAStraightOneIsNot()
    {
        var straight = new List<Vector3>(); var tris = new List<int>();
        for (int i = 0; i <= 4; i++) { straight.Add(new Vector3(i, 0f, 0f)); straight.Add(new Vector3(i, 1f, 0f)); }
        for (int i = 0; i < 4; i++) tris.AddRange(new[] { 2 * i, 2 * i + 1, 2 * i + 2, 2 * i + 2, 2 * i + 1, 2 * i + 3 });
        Assert.That(BoatWorkbenchPlan.Teeth(straight, tris), Is.EqualTo(0));
        var saw = new List<Vector3>(straight);
        for (int i = 0; i <= 4; i++) saw[2 * i] = new Vector3(i + (i % 2 == 0 ? 0.9f : -0.9f), 0f, 0f);
        Assert.That(BoatWorkbenchPlan.Teeth(saw, tris), Is.GreaterThan(0));
    }

    [Test]
    public void TheSeaIsCountedOnlyWhereItShowsInsideTheHull()
    {
        Assert.That(BoatWorkbenchPlan.Inside(new Vector2(0.2f, 0.2f), Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 1f)));
        Assert.That(BoatWorkbenchPlan.Inside(new Vector2(0.8f, 0.8f), Vector2.zero, new Vector2(1f, 0f), new Vector2(0f, 1f)), Is.False);
        var with = new byte[] { 10, 10, 10, 200, 200, 200, 10, 10, 10, 200, 200, 200 };
        var without = new byte[] { 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10, 10 };
        var (shows, inside) = BoatWorkbenchPlan.SeaShows(with, without, new[] { true, true, true, false });
        Assert.That(shows, Is.EqualTo(1));
        Assert.That(inside, Is.EqualTo(3));
    }

    [Test]
    public void TwoTrianglesCrossOnlyWhereOneGoesThroughTheOther()
    {
        var a0 = new Vector3(-1f, 0f, -1f); var a1 = new Vector3(1f, 0f, -1f); var a2 = new Vector3(0f, 0f, 1f);
        Assert.That(BoatWorkbenchPlan.TrianglesCross(a0, a1, a2, new Vector3(0f, -1f, 0f), new Vector3(0f, 1f, 0.2f), new Vector3(0.2f, 1f, 0f)), Is.True);
        Assert.That(BoatWorkbenchPlan.TrianglesCross(a0, a1, a2, new Vector3(0f, 0.1f, 0f), new Vector3(0f, 1f, 0.2f), new Vector3(0.2f, 1f, 0f)), Is.False);
        Assert.That(BoatWorkbenchPlan.TrianglesCross(a0, a1, a2, new Vector3(5f, -1f, 0f), new Vector3(5f, 1f, 0.2f), new Vector3(5.2f, 1f, 0f)), Is.False);
        var grid = new BoatWorkbenchPlan.TriangleGrid();
        grid.Add(a0, a1, a2, 7);
        Assert.That(grid.Crossed(new Vector3(0f, -1f, 0f), new Vector3(0f, 1f, 0.2f), new Vector3(0.2f, 1f, 0f)), Is.EqualTo(7));
        Assert.That(grid.Crossed(new Vector3(0f, -1f, 0f), new Vector3(0f, 1f, 0.2f), new Vector3(0.2f, 1f, 0f), o => o != 7), Is.EqualTo(-1));
        Assert.That(grid.Crossed(new Vector3(9f, -1f, 0f), new Vector3(9f, 1f, 0.2f), new Vector3(9.2f, 1f, 0f)), Is.EqualTo(-1));
    }
}
