using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

// What comes ashore with a player lost at sea (B57), as numbers, in the core and the Editor: half of what was held is lost, rounded down, never a part of the raft or the new mast; the same loss gives the same choice and the same places; the rest lie 5 to 40 m from where the player comes to, on dry sand above the high water, apart from each other and from what lies there already, round every island of the seed. StrewnTests.Table() prints how often a beach had room.
public class StrewnTests
{
    static List<Strewn.Held> Things(params int[] ids)
    {
        var list = new List<Strewn.Held>();
        foreach (int id in ids) list.Add(new Strewn.Held { id = id });
        return list;
    }

    [Test]
    public void HalfIsLostRoundedDown()
    {
        int[] lost = { 0, 0, 1, 1, 2, 2, 3 };
        for (int n = 0; n < lost.Length; n++)
        {
            Assert.AreEqual(lost[n], Strewn.LostOf(n), $"{n} held");
            var ids = new int[n];
            for (int i = 0; i < n; i++) ids[i] = 100 + i * 3;
            Assert.AreEqual(lost[n], Strewn.Lost(1, new Vector2(120f, -40f), Things(ids)).Count, $"{n} held");
        }
    }

    [Test]
    public void TheSameLossChoosesTheSame()
    {
        var held = Things(100, 104, 51);
        var cameTo = new Vector2(212.4f, -88.1f);
        CollectionAssert.AreEqual(Strewn.Lost(1, cameTo, held), Strewn.Lost(1, cameTo, held));
        var chosen = new HashSet<int>();
        for (int x = 0; x < 40; x++) chosen.Add(Strewn.Lost(1, cameTo + new Vector2(x * 7f, 0f), held)[0]);
        Assert.Greater(chosen.Count, 1, "the place come to changes which is lost");
    }

    [Test]
    public void APartOfTheRaftOrTheNewMastIsNeverLost()
    {
        var held = new List<Strewn.Held>
        {
            new() { id = 100 }, new() { id = 101 }, new() { id = TheNewMast, needed = true },
        };
        for (int x = 0; x < 40; x++)
        {
            var lost = Strewn.Lost(1, new Vector2(x * 13f, x * 5f), held);
            Assert.AreEqual(1, lost.Count);
            CollectionAssert.DoesNotContain(lost, TheNewMast);
        }
        var parts = new List<Strewn.Held> { new() { id = 0, needed = true }, new() { id = 1, needed = true } };
        Assert.AreEqual(0, Strewn.Lost(1, Vector2.zero, parts).Count);
    }

    const int TheNewMast = -1;

    public struct Beach
    {
        public IslandPlan plan;
        public Vector2 cameTo;
    }

    public static List<Beach> Beaches(int seed, int bearings = 16)
    {
        var all = new List<Beach>();
        foreach (var plan in BeachPlantTests.Seeded(seed))
            for (int k = 0; k < bearings; k++)
            {
                float a = (k + 0.5f) * 2f * Mathf.PI / bearings;
                if (Strewn.Edge(plan, new Vector2(Mathf.Sin(a), Mathf.Cos(a)), Strewn.AboveSea, out var at)) all.Add(new Beach { plan = plan, cameTo = at });
            }
        return all;
    }

    [Test]
    public void TheRestLieOnDrySandNearAndApart()
    {
        int beaches = 0, roomy = 0;
        foreach (var b in Beaches(1, 8))
        {
            beaches++;
            var places = Strewn.Places(b.plan, b.cameTo, 1, 3);
            Assert.AreEqual(3, places.Count);
            bool all = true;
            for (int i = 0; i < places.Count; i++)
            {
                var p = places[i];
                var xz = new Vector2(p.at.x, p.at.z);
                Assert.AreEqual(b.plan.Height(xz), p.at.y, 0.01f);
                if (!p.onSand)
                {
                    all = false;
                    Assert.Less(p.fromCameTo, 5f, "a thing with no sand near lies beside where you come to");
                    continue;
                }
                Assert.That(p.fromCameTo, Is.InRange(Strewn.Nearest - 0.01f, Strewn.Furthest + 0.01f));
                Assert.GreaterOrEqual(p.at.y, LandLook.HighWaterAt(xz - b.plan.centre) + Strewn.AboveHighWater, "above the high water");
                Assert.IsTrue(Strewn.DrySand(b.plan, xz, out _, out _), "on dry sand, off the rocks");
                for (int j = 0; j < i; j++)
                    if (places[j].onSand) Assert.GreaterOrEqual(new Vector2(places[j].at.x - p.at.x, places[j].at.z - p.at.z).magnitude, Strewn.Apart - 0.01f);
            }
            if (all) roomy++;
        }
        Assert.Greater(beaches, 50);
        Assert.GreaterOrEqual(roomy, beaches * 3 / 4, $"{roomy} of {beaches} beaches had room on their sand for three things");
    }

    [Test]
    public void TheSameLossLaysTheSamePlaces()
    {
        foreach (var b in Beaches(1, 2))
        {
            var one = Strewn.Places(b.plan, b.cameTo, 1, 2);
            var two = Strewn.Places(b.plan, b.cameTo, 1, 2);
            for (int i = 0; i < one.Count; i++)
            {
                Assert.AreEqual(one[i].at, two[i].at);
                Assert.AreEqual(one[i].yaw, two[i].yaw);
            }
        }
    }

    [Test]
    public void ASecondLossLaysClearOfTheFirst()
    {
        foreach (var b in Beaches(1, 2))
        {
            var first = Strewn.Places(b.plan, b.cameTo, 1, 2);
            var lying = new List<Vector2>();
            foreach (var p in first) lying.Add(new Vector2(p.at.x, p.at.z));
            foreach (var p in Strewn.Places(b.plan, b.cameTo, 1, 2, lying))
                if (p.onSand)
                    foreach (var l in lying) Assert.GreaterOrEqual((l - new Vector2(p.at.x, p.at.z)).magnitude, Strewn.Apart - 0.01f);
        }
    }

    public static string Table(int seed = 1)
    {
        int beaches = 0, roomy = 0;
        float near = float.MaxValue, far = 0f;
        foreach (var b in Beaches(seed))
        {
            beaches++;
            bool all = true;
            foreach (var p in Strewn.Places(b.plan, b.cameTo, seed, 3))
            {
                all &= p.onSand;
                if (!p.onSand) continue;
                near = Mathf.Min(near, p.fromCameTo);
                far = Mathf.Max(far, p.fromCameTo);
            }
            if (all) roomy++;
        }
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "seed {0}: {1} of {2} beaches had room for three things on sand, {3:0.0} to {4:0.0} m from where come to", seed, roomy, beaches, near, far);
    }
}
