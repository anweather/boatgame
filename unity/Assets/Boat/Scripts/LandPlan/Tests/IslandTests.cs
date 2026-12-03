using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// The islands (D13): the seed fixes which there are and their shapes; they stand far apart, each in
// deep water; every kind turns up; and the start has its island.
public class IslandTests
{
    static List<IslandPlan> Region(int seed, int squares = 9)
    {
        var all = new List<IslandPlan>();
        for (int j = -squares; j <= squares; j++)
            for (int i = -squares; i <= squares; i++)
            {
                var p = IslandPlan.For(seed, i, j);
                if (p != null) all.Add(p);
            }
        return all;
    }

    [Test]
    public void SameSeedSameIslands()
    {
        var a = Region(3, 4);
        var b = Region(3, 4);
        var c = Region(4, 4);
        Assert.AreEqual(a.Count, b.Count);
        for (int i = 0; i < a.Count; i++)
        {
            Assert.AreEqual(a[i].centre, b[i].centre);
            Assert.AreEqual(a[i].kind, b[i].kind);
            var at = a[i].centre + new Vector2(a[i].half * 0.3f, -a[i].half * 0.2f);
            Assert.AreEqual(a[i].Height(at), b[i].Height(at), 1e-5f);
        }
        bool differs = a.Count != c.Count;
        for (int i = 1; i < Mathf.Min(a.Count, c.Count) && !differs; i++) differs = a[i].centre != c[i].centre;
        Assert.IsTrue(differs, "another seed gave the same islands");
    }

    // The haze hides anything past about 2 km: with 2.5 km of open sea between any two islands' ground,
    // none is ever seen from another.
    [Test]
    public void IslandsAreFarApart()
    {
        var all = Region(1);
        Assert.Greater(all.Count, 150, "too few islands");
        for (int a = 0; a < all.Count; a++)
            for (int b = a + 1; b < all.Count; b++)
            {
                float between = (all[a].centre - all[b].centre).magnitude - all[a].half - all[b].half;
                Assert.Greater(between, 2500f, $"{all[a].kind} at {all[a].centre} and {all[b].kind} at {all[b].centre}");
            }
    }

    [Test]
    public void EveryKindTurnsUp()
    {
        var seen = new HashSet<IslandKind>();
        foreach (var p in Region(1)) seen.Add(p.kind);
        Assert.AreEqual(4, seen.Count);
    }

    // An island's ground ends in deep water on every side (nothing is cut off at the edge of its square
    // of ground), it has land above the sea, and the land is where it should be for its kind.
    [Test]
    public void EachIslandIsWholeAndStandsInDeepWater()
    {
        var all = Region(1, 5);
        foreach (var p in all)
        {
            for (int k = 0; k < 40; k++)
            {
                float t = k / 40f * 2f - 1f;
                foreach (var edge in new[] { new Vector2(t, -1f), new Vector2(t, 1f), new Vector2(-1f, t), new Vector2(1f, t) })
                    Assert.Less(p.Height(p.centre + edge * p.half), -15f, $"{p.kind} at {p.centre}: shallow at its edge");
            }
            float highest = float.MinValue, middle = p.Height(p.centre);
            for (int j = 0; j < 60; j++)
                for (int i = 0; i < 60; i++)
                    highest = Mathf.Max(highest, p.Height(p.centre + new Vector2(i / 59f * 2f - 1f, j / 59f * 2f - 1f) * p.half));
            Assert.Greater(highest, 1f, $"{p.kind} at {p.centre}: no land");
            if (p.kind == IslandKind.Atoll) Assert.Less(middle, -0.3f, "an atoll has no land in its middle (a coral head may come near the surface)");
            if (p.kind == IslandKind.Cay) Assert.Less(highest, 4.5f, "a cay is low");
            if (p.kind == IslandKind.Islet) Assert.Greater(highest, 8f, "an islet is a steep rock");
            Assert.Less(highest, 100f, $"{p.kind}: a mountain");
        }
    }

    [Test]
    public void TheStartHasItsIsland()
    {
        var home = IslandPlan.For(1, 0, 0);
        Assert.NotNull(home);
        Assert.AreEqual(IslandKind.High, home.kind);
        Assert.AreEqual(new Vector2(0f, 300f), home.centre);
        // The start itself is in deep water, clear of the reef.
        Assert.Less(home.Height(Vector2.zero), -15f);
        var near = new List<IslandPlan>();
        IslandPlan.Near(1, Vector2.zero, 3000f, near);
        Assert.AreEqual(2, near.Count, "the start should see its island, the wreck island, and no other");
        // The wreck island: a first crossing away from the village, with its beach and its raft's place.
        var wreck = IslandPlan.Wreck(1);
        Assert.AreEqual(IslandPlan.WreckAway, (wreck.dockFrom - home.DockHead).magnitude, 20f, "the first crossing, from the raft's place to the dock's head");
        Assert.Greater((wreck.centre - home.centre).magnitude, home.half + wreck.half + 20f, "the two islands' grounds do not overlap");
        Assert.Less(home.Height(wreck.centre), -15f, "the wreck island stands in deep water, clear of the home island's reef and rocks");
        Assert.Greater(wreck.Height(wreck.village), 0.8f, "you come to on dry sand");
        Assert.That(wreck.Height(wreck.dockFrom), Is.InRange(-1.4f, -0.6f), "the raft is built in water that floats it");
    }
}
