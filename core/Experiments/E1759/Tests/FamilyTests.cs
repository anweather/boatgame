// The family of four and where each lies (#1759): every kind closed and unlike the others, one kind leading at each sort of place with its neighbour never more than a third, a slab on its flat side, the distance grid true to the stone, and each stone told of the stones it touches.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class FamilyTests
{
    static readonly Lazy<OneRock[]> of = new(OneRock.Family);

    static OneRockLaid Laid(Func<Vector2, float> ground, float stream = 1e9f)
    {
        var l = new OneRockLaid(of.Value, 1, ground, _ => true) { stream = _ => stream };
        l.Island(new Vector2(-160f, -160f), new Vector2(160f, 160f));
        l.Joined();
        return l;
    }

    static float Share(OneRockLaid l, int kind) => l.rocks.Count(r => r.which == kind) / (float)l.rocks.Count;

    [Test]
    public void FourKindsKeepTheirOutlineAsTheyCoarsen()
    {
        Assert.AreEqual(4, of.Value.Length);
        foreach (var rock in of.Value)
            for (int k = 0; k < 4; k++)
            {
                Vector3 Reach(RockForm f) => f.at.Aggregate(Vector3.Max) - f.at.Aggregate(Vector3.Min);
                Assert.LessOrEqual(rock.forms[k].Triangles, OneRock.Fineness[k]);
                for (int a = 0; a < 3; a++) Assert.AreEqual(1f, Reach(rock.forms[k])[a] / Reach(rock.forms[0])[a], 0.2f, $"form {k}, axis {a}");
            }
    }

    [Test]
    public void TheWornOneIsSmoothButNoBallAndTheSlabIsFlat()
    {
        Vector3 Reach(int k) => of.Value[k].forms[0].at.Aggregate(Vector3.Max) - of.Value[k].forms[0].at.Aggregate(Vector3.Min);
        var worn = Reach(OneRockLaid.Worn);
        Assert.Greater(worn.x / worn.y, 1.3f);
        var slab = Reach(OneRockLaid.Slab);
        Assert.Greater(slab.z / slab.y, 1.9f);
        float Sharp(int k)
        {
            var f = of.Value[k].forms[0];
            return Enumerable.Range(0, f.Triangles).Average(t => 1f - Vector3.Dot(f.ways[f.tris[3 * t]], f.ways[f.tris[3 * t + 1]]));
        }
        Assert.Less(Sharp(OneRockLaid.Worn), Sharp(OneRockLaid.Weathered));
    }

    [Test]
    public void TheDistanceGridIsTrueToTheStone()
    {
        foreach (var rock in of.Value)
        {
            Assert.Greater(rock.within.Count(p => rock.off.Of(p) < 0.04f) / (float)rock.within.Length, 0.97f);
            var f = rock.forms[0];
            Assert.Less(f.at.Average(p => Mathf.Abs(rock.off.Of(p))), 0.05f);
            Assert.AreEqual(5f - f.at.Max(p => p.y), rock.off.Of(new Vector3(0f, 5f, 0f)), 0.6f);
        }
    }

    [Test]
    public void ThePlaceSaysWhichKindLeadsAndItsNeighbourStandsAmongItHereAndThere()
    {
        float Rough(Vector2 p) => 0.5f * RockNoise.At(p.x / 40f, p.y / 40f, 3);
        void Leads(OneRockLaid l, int lead, int among)
        {
            Assert.Greater(l.rocks.Count, 60);
            Assert.Greater(Share(l, lead), 0.66f);
            Assert.That(Share(l, among), Is.InRange(0.01f, 0.34f));
        }
        Leads(Laid(p => 1f + 0.4f * Rough(p)), OneRockLaid.Worn, OneRockLaid.Weathered);
        Leads(Laid(p => 30f + Rough(p), 3f), OneRockLaid.Worn, OneRockLaid.Weathered);
        Leads(Laid(p => 30f + Rough(p)), OneRockLaid.Weathered, OneRockLaid.Worn);
        Leads(Laid(p => 120f + 0.4f * p.y + Rough(p)), OneRockLaid.Weathered, OneRockLaid.Broken);
        Leads(Laid(p => 220f + 1.1f * p.y + Rough(p)), OneRockLaid.Broken, OneRockLaid.Weathered);
    }

    [Test]
    public void SlabsLeadOnLedgesAndLieOnTheirFlatSide()
    {
        static float Stairs(Vector2 p)
        {
            float u = p.y / 14f + 20f, k = Mathf.Floor(u);
            return 12f * (k + Mathf.Clamp01((u - k - 0.6f) / 0.4f));
        }
        var slabs = Laid(Stairs).rocks.Where(r => r.which == OneRockLaid.Slab).ToArray();
        Assert.Greater(slabs.Length, 20);
        Assert.Greater(slabs.Average(r => Mathf.Abs((r.turn * Vector3.up).y)), 0.8f);
    }

    [Test]
    public void AStoneIsToldOfTheStonesItTouches()
    {
        var l = Laid(p => 30f + 8f * RockNoise.At(p.x / 30f, p.y / 30f, 3));
        int touching = 0;
        foreach (var r in l.rocks)
        {
            if (r.besideOne < 0) continue;
            touching++;
            var other = l.rocks[r.besideOne];
            float least = of.Value[r.which].forms[2].at.Min(p => of.Value[other.which].off.Of(other.Into(r.Of(p))) * other.size);
            Assert.Less(least, OneRockLaid.Joins + 0.01f);
        }
        Assert.Greater(touching, 20);
    }

    [Test]
    public void APlacePutIntoARockComesBackOutTheSame()
    {
        var r = new LaidRock { at = new Vector3(3f, 4f, 5f), turn = Quaternion.Euler(20f, 130f, 250f), size = 2.3f, mirrored = true };
        var p = new Vector3(0.4f, -0.7f, 0.2f);
        Assert.Less((r.Into(r.Of(p)) - p).magnitude, 1e-4f);
    }
}
