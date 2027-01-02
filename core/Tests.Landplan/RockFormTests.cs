// The four shapes of a loose rock (667), what stood as columns as broken masses (676), great outcrops in beds (684, CragBlocksTests): none dearer than its budget, no column a pipe, the forest island's rocks no dearer all told than they were before 667, every face turned outward, every foot under the ground on level land and on a slope and no deeper than a rock may lie, the same for the same seed; what each corner tells the shader fits the packed corner's bytes; and moss lies low and on the side away from the sun.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class RockFormTests
{
    static readonly IslandRocks.Kind[] Kinds = { IslandRocks.Kind.Outcrop, IslandRocks.Kind.Boulder, IslandRocks.Kind.Scree, IslandRocks.Kind.Stone, IslandRocks.Kind.Block, IslandRocks.Kind.Column };
    static readonly RockShape[] Shapes = { RockShape.Round, RockShape.Split, RockShape.Slabs, RockShape.Crumbled };
    const float FootDeepest = 0.3f;

    static float Level(Vector2 p) => 5f;

    static float Slope(Vector2 p) => 20f + 0.6f * p.x - 0.2f * p.y;

    static List<(List<Vector3> verts, IslandRocks.Kind kind, RockShape shape, Vector3 size)> All(System.Func<Vector2, float> ground)
    {
        var all = new List<(List<Vector3>, IslandRocks.Kind, RockShape, Vector3)>();
        foreach (var kind in Kinds)
            foreach (var shape in Shapes.Where(s => kind != IslandRocks.Kind.Block || s is RockShape.Split or RockShape.Crumbled))
                for (int seed = 0; seed < 40; seed++)
                {
                    var size = RockLump.SizeOf(kind, Seeded.Unit(seed, 1), Seeded.Unit(seed, 2), Seeded.Unit(seed, 3));
                    if (CragBlocks.Is(kind, size)) continue;
                    var up = new Vector3(ground(Vector2.zero) - ground(Vector2.right), 1f, ground(Vector2.zero) - ground(Vector2.up)).normalized;
                    var turn = Quaternion.FromToRotation(Vector3.up, Vector3.Lerp(Vector3.up, up, RockLump.TiltOf(kind)).normalized) * Quaternion.Euler(0f, 360f * Seeded.Unit(seed, 4), 0f);
                    var verts = new List<Vector3>();
                    var tris = new List<int>();
                    RockForm.Lay(seed, kind, shape, new Vector3(0f, ground(Vector2.zero) - Mathf.Min(RockLump.Sunk, size.y * 0.15f), 0f), size, turn, ground, verts, tris);
                    Assert.AreEqual(verts.Count, tris.Count);
                    all.Add((verts, kind, shape, size));
                }
        return all;
    }

    [Test]
    public void NoneIsDearerThanTheLumpItWas()
    {
        foreach (var (verts, kind, shape, size) in All(Level)) Assert.That(verts.Count / 3, Is.InRange(6, RockForm.Budget(kind, size)), $"{kind} {shape}");
    }

    [Test]
    public void EveryFootIsUnderTheGroundAndNoneDeeperThanARockMayLie()
    {
        foreach (var ground in new System.Func<Vector2, float>[] { Level, Slope })
            foreach (var (verts, kind, shape, size) in All(ground))
            {
                var over = verts.Select(v => v.y - ground(new Vector2(v.x, v.z))).ToList();
                var lowest = verts.OrderBy(v => v.y).First();
                Assert.That(lowest.y - ground(new Vector2(lowest.x, lowest.z)), Is.InRange(-FootDeepest, -0.05f), $"{kind} {shape}");
                Assert.That(over.Max(), Is.GreaterThan(RockCrag.Drawn(kind, size).y * 0.45f), $"{kind} {shape} stands out of the ground");
                foreach (var end in OpenEnds(verts)) Assert.Less(end.y - ground(new Vector2(end.x, end.z)), 0.001f, $"{kind} {shape} is open over the ground");
            }
    }

    static IEnumerable<Vector3> OpenEnds(List<Vector3> verts)
    {
        var used = new Dictionary<(Vector3, Vector3), Vector3>();
        for (int k = 0; k < verts.Count; k++)
        {
            Vector3 a = verts[k], b = verts[k / 3 * 3 + (k + 1) % 3];
            if (!used.Remove((b, a))) used[(a, b)] = (a + b) * 0.5f;
        }
        return used.Values;
    }

    [Test]
    public void ARoundOneFacesOutwardAllRound()
    {
        foreach (var (verts, kind, _, _) in All(Level).Where(r => r.shape == RockShape.Round && !RockCrag.Is(r.kind, r.size)))
        {
            var middle = new Vector3(0f, 5.05f, 0f);
            int inward = 0;
            for (int k = 0; k < verts.Count; k += 3)
                if (Vector3.Dot(Vector3.Cross(verts[k + 1] - verts[k], verts[k + 2] - verts[k]), (verts[k] + verts[k + 1] + verts[k + 2]) / 3f - middle) < -1e-4f) inward++;
            Assert.AreEqual(0, inward, kind.ToString());
        }
    }

    const int CornersOfTheForestIslandBefore667 = 311022;

    [Test]
    public void TheForestIslandsRocksAreNoDearerThanTheyWere()
    {
        var plan = IslandPlan.Forest(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        TestContext.Out?.WriteLine($"{made.verts.Length} corners, {made.rocks.Count} rocks");
        Assert.LessOrEqual(made.verts.Length, CornersOfTheForestIslandBefore667);
    }

    [Test]
    public void AGreatRockIsNoRowOfPipesAndNoTwoOfItsSidesMirrorEachOther()
    {
        int plumb = 0, sides = 0;
        foreach (var (verts, kind, _, size) in All(Level).Where(r => RockCrag.Is(r.kind, r.size)))
        {
            Assert.Less(verts.Max(v => v.y) - 5f, size.x * 2.2f, $"{kind} is no pole");
            for (int k = 0; k < verts.Count; k += 3)
            {
                var face = Vector3.Cross(verts[k + 1] - verts[k], verts[k + 2] - verts[k]);
                if (face.magnitude < 0.2f || Mathf.Abs(face.normalized.y) > 0.6f) continue;
                sides++;
                if (Mathf.Abs(face.normalized.y) < 0.035f) plumb++;
            }
        }
        Assert.Less(plumb, sides / 5, $"{plumb} of {sides} sides stand plumb");
    }

    [Test]
    public void TheSameSeedGivesTheSameRock()
    {
        var a = All(Slope);
        var b = All(Slope);
        for (int k = 0; k < a.Count; k++) CollectionAssert.AreEqual(a[k].verts, b[k].verts);
    }

    [Test]
    public void TheIslandsStoneSaysHowItWears()
    {
        int Slabs(StoneWear wear) => Enumerable.Range(0, 1000).Count(k => RockForm.Chosen(wear, IslandRocks.Kind.Boulder, false, k / 1000f) == RockShape.Slabs);
        Assert.Greater(Slabs(StoneWear.Flat), 3 * Slabs(StoneWear.Angular));
        Assert.Greater(Enumerable.Range(0, 1000).Count(k => RockForm.Chosen(StoneWear.Angular, IslandRocks.Kind.Boulder, true, k / 1000f) == RockShape.Round), 800, "water rolls them round");
        Assert.AreEqual(StoneWear.Round, RockForm.WearOf(null, IslandRocks.Kind.Boulder));
    }

    [Test]
    public void WhatACornerKnowsFitsItsBytes()
    {
        var plan = IslandPlan.Home(1);
        var heights = BeachPlants.Heights(plan, out int n, out float step);
        var made = IslandRocks.Build(plan, heights, n, step, null);
        var shapes = new int[4];
        foreach (var r in made.rocks)
        {
            shapes[(int)r.shape]++;
            float told = made.lichens[r.first].z;
            Assert.That(told, Is.InRange(1.09f, RockKnown.Shapes * RockEdges.Rounds + 0.91f));
            Assert.AreEqual((int)r.shape, Mathf.FloorToInt(told - 1f) % RockKnown.Shapes);
            Assert.AreEqual(r.round, Mathf.FloorToInt(told - 1f) / RockKnown.Shapes);
        }
        TestContext.Out?.WriteLine($"round {shapes[0]}, split {shapes[1]}, slabs {shapes[2]}, crumbled {shapes[3]}");
        Assert.That(shapes.Min(), Is.GreaterThan(100));
        Assert.IsTrue(made.colors.All(c => c.r is >= 0f and <= 1f && c.b is >= 0f and <= 1f && c.a is 0f or 1f));
        Assert.That(made.colors.Count(c => c.b == 0f), Is.GreaterThan(made.colors.Length / 10), "some corners lie on a broken edge");
    }

    [Test]
    public void MossLiesLowOnTheShadedSideAndNotByTheSalt()
    {
        float shaded = RockKnown.MossAt(1f, Vector3.forward, 0.1f, 1.5f), sunny = RockKnown.MossAt(1f, Vector3.back, 0.1f, 1.5f);
        Assert.Greater(shaded, 0.9f);
        Assert.Less(sunny, 0.2f);
        Assert.AreEqual(0f, RockKnown.MossAt(1f, Vector3.forward, 1.2f, 1.5f), 0.001f);
        Assert.AreEqual(0f, RockKnown.MossOfPlace(1.5f, false, 0f, 1f));
        Assert.Less(RockKnown.MossOfPlace(5f, true, 0f, 1f), 0.5f * RockKnown.MossOfPlace(5f, false, 0f, 1f));
    }
}
