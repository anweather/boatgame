// The village's resting places (L16, RestingPlaces): on twenty seeds the village lays the same places from the same seed, two on each of the fire's four logs, three on the bench, three beds in every hut, the dock's edges and its head's end; each bed lies within its hut's wall with the head on the mat; each dock place has the water or the beach 0.4 m or more below it and faces out; no two places' spots crowd each other; a boat's thwarts lie along its middle; an empty hand meets the place looked at within reach, a taken spot is passed over and a full place refused.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RestingPlacesTests
{
    static int Count(List<RestingPlaces.Place> places, RestingPlaces.Kind kind) => places.Count(p => p.kind == kind);

    [Test]
    public void TheSameForTheSameSeed()
    {
        var a = RestingPlaces.Of(1);
        var b = RestingPlaces.Of(1);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].kind, b[i].kind);
            Assert.AreEqual(a[i].at, b[i].at);
            Assert.AreEqual(a[i].facing, b[i].facing);
            Assert.AreEqual(a[i].takes, b[i].takes);
        }
        var other = RestingPlaces.Of(2);
        Assert.IsFalse(a.Zip(other, (x, y) => x.at == y.at).All(same => same), "another seed, another village");
    }

    [Test]
    public void WhatTheVillageLays()
    {
        for (int seed = 1; seed <= 20; seed++)
        {
            var places = RestingPlaces.Of(seed);
            var plan = IslandPlan.Home(seed);
            var middle = new Vector3(plan.village.x, plan.villageLevel, plan.village.y);
            if (seed == 1)
                foreach (var kind in System.Enum.GetValues(typeof(RestingPlaces.Kind)).Cast<RestingPlaces.Kind>().Where(k => k != RestingPlaces.Kind.Thwart))
                    TestContext.Out?.WriteLine($"{kind}: {Count(places, kind)} places, {places.Where(p => p.kind == kind).Sum(p => p.takes)} spots, {(kind == RestingPlaces.Kind.Bed ? "lying" : "sitting")}");
            Assert.AreEqual(VillageLayout.Logs, Count(places, RestingPlaces.Kind.FireLog), $"seed {seed}: the four logs, two on each");
            Assert.AreEqual(1, Count(places, RestingPlaces.Kind.Bench));
            Assert.AreEqual(HutPlan.Huts * VillageLayout.BedsAHut, Count(places, RestingPlaces.Kind.Bed));
            Assert.That(Count(places, RestingPlaces.Kind.DockEdge), Is.GreaterThanOrEqualTo(8), $"seed {seed}: the dock's edges");
            Assert.That(Count(places, RestingPlaces.Kind.DockHead), Is.GreaterThanOrEqualTo(6), $"seed {seed}: the dock's head");
            foreach (var p in places)
            {
                Assert.AreEqual(p.kind == RestingPlaces.Kind.Bed ? Rest.Pose.Lying : Rest.Pose.Sitting, p.pose);
                Assert.AreEqual(p.pose, Rest.PoseOf(p.Code));
                Assert.AreEqual(p.Edge, Rest.EdgeOf(p.Code));
                Assert.That(p.takes, Is.InRange(1, 3));
                if (p.kind == RestingPlaces.Kind.FireLog)
                {
                    Assert.AreEqual(plan.villageLevel + VillageLayout.LogUp + VillageLayout.LogThick * 0.5f, p.at.y, 1e-4f, "on the log's top");
                    for (int k = 0; k < p.takes; k++)
                        Assert.That(Flat(p.Spot(k) - middle), Is.GreaterThan(1.2f), "clear of the fire's stones");
                    Assert.That(Vector3.Dot(p.Way, (middle - p.at).normalized), Is.GreaterThan(0.75f), "one sits facing the fire");
                }
                if (p.kind == RestingPlaces.Kind.Bench) Assert.That(Vector3.Dot(p.Way, middle - p.at), Is.GreaterThan(0f), "the bench faces the fire");
                if (p.kind == RestingPlaces.Kind.DockEdge || p.kind == RestingPlaces.Kind.DockHead)
                {
                    var below = p.at + p.Way * (Rest.EdgeIn + Rest.EdgeReach * 0.5f);
                    Assert.That(VillageLayout.DeckUp - plan.Height(new Vector2(below.x, below.z)), Is.GreaterThan(Rest.EdgeDrop), $"seed {seed}: a drop below the dock's edge");
                    var from = new Vector3(plan.dockFrom.x, VillageLayout.DeckUp, plan.dockFrom.y);
                    var way = new Vector3(plan.villageWay.x, 0f, plan.villageWay.y);
                    var off = p.at - from;
                    var across = off - way * Vector3.Dot(off, way);
                    bool end = Mathf.Abs(Vector3.Dot(p.Way, way)) > 0.9f;
                    Assert.That(end ? Vector3.Dot(p.Way, way) : Vector3.Dot(p.Way, across), Is.GreaterThan(0f), "faces out over the edge");
                }
            }
            for (int i = 0; i < HutPlan.Huts; i++)
            {
                var h = HutPlan.Of(seed, middle, Mathf.Atan2(plan.villageWay.x, plan.villageWay.y) * Mathf.Rad2Deg, i);
                var beds = places.Where(p => p.kind == RestingPlaces.Kind.Bed && p.hut == i).ToList();
                Assert.AreEqual(VillageLayout.BedsAHut, beds.Count);
                foreach (var b in beds)
                {
                    var head = b.at - b.Way * Rest.HeadAt;
                    Assert.IsTrue(HutPlan.Inside(h, b.at + Vector3.up * 0.5f), $"seed {seed} hut {i}: the bed inside");
                    Assert.That(Flat(head - h.middle), Is.LessThan(h.r - 0.25f), $"seed {seed} hut {i}: the head clear of the wall");
                    var mat = VillageLayout.BedMiddle(h, b.facing + 180f);
                    Assert.That(Flat(head - mat), Is.LessThan(VillageLayout.BedLong * 0.5f), "the head on the mat");
                    Assert.That(Flat(b.at - h.middle), Is.GreaterThan(1.2f), "clear of the hut's hearth");
                    Assert.AreEqual(VillageLayout.BedTop(h), b.at.y, 1e-5f);
                }
                for (int a = 0; a < beds.Count; a++)
                    for (int c = a + 1; c < beds.Count; c++)
                        Assert.That(Flat(beds[a].at - beds[c].at), Is.GreaterThan(VillageLayout.BedWide), "the mats apart");
            }
            var spots = places.SelectMany(p => Enumerable.Range(0, p.takes).Select(k => p.Spot(k))).ToList();
            for (int a = 0; a < spots.Count; a++)
                for (int c = a + 1; c < spots.Count; c++)
                    Assert.That(Flat(spots[a] - spots[c]), Is.GreaterThanOrEqualTo(RestingPlaces.Room), $"seed {seed}: spots {a} and {c} apart");
        }
    }

    static float Flat(Vector3 v) => new Vector2(v.x, v.z).magnitude;

    [Test]
    public void ABoatsThwarts()
    {
        Assert.AreEqual(2, RestingPlaces.Thwarts(BoatDesign.Canoe).Count);
        Assert.AreEqual(2, RestingPlaces.Thwarts(BoatDesign.Raft).Count);
        Assert.AreEqual(0, RestingPlaces.Thwarts(BoatDesign.Float).Count);
        foreach (var d in new[] { BoatDesign.Raft, BoatDesign.Canoe, BoatDesign.Longship })
        {
            var t = RestingPlaces.Thwarts(d);
            Assert.AreEqual(d.rowers, t.Count, d.name);
            foreach (var p in t)
            {
                Assert.AreEqual(0f, p.at.x);
                Assert.That(Mathf.Abs(p.at.z), Is.LessThan(d.WaterlineLength * 0.5f), d.name);
                Assert.AreEqual(Rest.Pose.Sitting, p.pose);
                Assert.IsFalse(p.Edge);
            }
            for (int k = 0; k + 1 < t.Count; k++) Assert.That(t[k + 1].at.z - t[k].at.z, Is.GreaterThanOrEqualTo(RestingPlaces.Room), d.name);
        }
    }

    [Test]
    public void AHandMeetsThePlaceLookedAt()
    {
        var places = RestingPlaces.Of(1);
        int bench = places.FindIndex(p => p.kind == RestingPlaces.Kind.Bench);
        var b = places[bench];
        var eye = b.at + b.Way * 1.2f + Vector3.up * 1.2f;
        Assert.IsTrue(RestingPlaces.Meets(places, eye, b.at - eye, null, out var seat));
        Assert.AreEqual(bench, seat.place);
        Assert.AreEqual(1, seat.spot, "the middle of the bench, looked at");
        Assert.AreEqual(Rest.Pose.Sitting, seat.pose);
        Assert.IsTrue(seat.edge, "the legs over the bench's edge");
        Assert.AreEqual(b.facing, seat.facing);
        Assert.IsFalse(RestingPlaces.Meets(places, eye, -(b.at - eye), null, out _), "looking away");
        Assert.IsFalse(RestingPlaces.Meets(places, b.at + b.Way * 3f + Vector3.up * 1.2f, -b.Way, null, out _), "out of reach");
        var sitters = new List<Vector3> { b.Spot(1) };
        Assert.IsTrue(RestingPlaces.Meets(places, eye, b.at - eye, sitters, out seat));
        Assert.AreEqual(bench, seat.place);
        Assert.AreNotEqual(1, seat.spot, "the middle taken: the spot beside it");
        sitters.Add(b.Spot(0));
        sitters.Add(b.Spot(2));
        Assert.AreEqual(-1, RestingPlaces.FreeSpot(b, sitters), "a full bench");
        Assert.IsFalse(RestingPlaces.Meets(places, eye, b.at - eye, sitters, out seat) && seat.place == bench, "a full bench takes nobody");
        var bed = places.First(p => p.kind == RestingPlaces.Kind.Bed);
        var standing = bed.at + bed.Way * 1f + Vector3.up * 1.6f;
        Assert.IsTrue(RestingPlaces.Meets(places, standing, bed.at - standing, null, out seat));
        Assert.AreEqual(Rest.Pose.Lying, seat.pose, "a bed lies you down");
        Assert.IsFalse(seat.edge);
    }

    [Test]
    public void GettingUpIsAsItWas()
    {
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Lying, false, true, false, true, true, true), "walking off a bed stands you up");
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Sitting, false, true, false, true, true, true), "walking off a log stands you up");
        Assert.AreEqual(Rest.Pose.Sitting, Rest.Next(Rest.Pose.Lying, true, false, false, true, true, true), "the rest key on a bed sits you up");
        Assert.AreEqual(Rest.Pose.Up, Rest.Next(Rest.Pose.Lying, false, false, false, false, true, true), "both hands carrying: up");
    }
}
