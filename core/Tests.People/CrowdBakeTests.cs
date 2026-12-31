// The crowd's cheap people (CrowdMesh, CrowdBake, CrowdDrawn, CrowdCost): a baked person stands where the whole one does to within a finger's breadth, between frames too, and what a build and a town cost in bytes, draws and points is counted and held.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class CrowdBakeTests
{
    static readonly string[] builds = { "man", "grower", "old-woman", "boy" };

    [Test]
    public void ABakedPersonStandsWhereTheWholeOneDoes()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        foreach (var b in builds)
        {
            var shape = PeopleFiles.Shape(b);
            var mesh = new CrowdMesh(shape);
            var bake = new CrowdBake(PeopleFiles.Frames[b], acting);
            var pose = new PersonPose(PeopleFiles.Frames[b]);
            foreach (var a in PersonActs.All)
            {
                float t = 0.437f * acting.SecondsOf(a);
                acting.Lay(pose, a, t);
                float seated = PersonShape.SeatedShare(pose), worst = 0f, sum = 0f;
                int n = 0;
                var one = new CrowdOne { now = bake.At(a, t), share = 1f, hat = true };
                for (int v = 0; v < mesh.Vertices; v += 37, n++)
                {
                    CrowdDrawn.Point(mesh, bake, one, v, out var at, out _);
                    Vector3 p = mesh.points[v] + mesh.seated[v] * seated, whole = Vector3.zero;
                    for (int k = 0; k < 2; k++)
                    {
                        int bone = k == 0 ? mesh.first[v] : mesh.second[v];
                        whole += (pose.at[bone] + pose.whole[bone] * (p - pose.frame.joints[bone])) * (k == 0 ? mesh.share[v] : 1f - mesh.share[v]);
                    }
                    worst = Mathf.Max(worst, (at - whole).magnitude);
                    sum += (at - whole).magnitude;
                }
                Assert.Less(sum / n, a.posture == Posture.Go ? 0.02f : 0.012f, $"{b}, {a.name}");
                Assert.Less(worst, 0.09f, $"{b}, {a.name}");
            }
        }
    }

    [Test]
    public void AWholePersonIsAHeadARestAndAHatAndOnlyTheHeadHasAFace()
    {
        foreach (var b in PeopleFiles.Frames.Keys)
        {
            var shape = new PersonShape(b, System.IO.File.ReadAllBytes(PeopleFiles.Shipped("Whole", b + ".bytes")));
            var whole = new PersonWhole(shape);
            Assert.AreEqual(shape.Triangles * 3, whole.parts.Sum(p => p.triangles.Length), b);
            foreach (var f in PersonFace.Names) Assert.IsTrue(whole.parts[0].shapes.ContainsKey(f), $"{b} {f}");
            foreach (var f in PeopleRows.FaceNumbers) Assert.IsTrue(whole.parts[0].shapes.ContainsKey(f), $"{b} {f}");
            Assert.LessOrEqual(whole.parts[1].shapes.Count, 1, b);
            float lost = 0f;
            foreach (var kv in shape.shapes.Where(k => k.Key != PersonShape.Seated))
                for (int i = 0; i < kv.Value.of.Length; i++)
                    if (shape.bones[kv.Value.of[i] * 4] is not (PersonBones.Head or PersonBones.Neck) && !kv.Key.StartsWith("Jaw")) lost = Mathf.Max(lost, kv.Value.by[i].magnitude);
            Assert.Less(lost, 0.02f, b);
            Assert.LessOrEqual(shape.painted.Count, 700, b);
            Assert.LessOrEqual(whole.parts.Sum(p => p.points.Length), 20000, b);
        }
    }

    [Test]
    public void ABakedHeadTurnsToWhomItLooksAtWhereverThePersonStands()
    {
        var bake = new CrowdBake(PeopleFiles.Frames["man"], new PersonActing(PeopleFiles.Moves));
        var eyes = Vector3.up * PeopleFiles.Frames["man"].EyeHeight;
        var act = PersonActs.Of("listening, standing");
        foreach (var at in new[] { Vector3.zero, new Vector3(500f, 3f, -300f), new Vector3(42300f, 4f, 288f) })
            foreach (float turn in new[] { 0f, 70f, 200f })
                foreach (float aside in new[] { -50f, -10f, 0f, 35f })
                {
                    var to = at + eyes + Quaternion.Euler(0f, turn + aside, 0f) * Vector3.forward * 6f;
                    var n = new LiveNow { seen = true, act = act, share = 1f, at = at, turn = turn, looks = to };
                    Assert.AreEqual(aside * Mathf.Deg2Rad * PersonLife.HeadShare, CrowdDrawn.Of(bake, n, eyes, false).headTurn, 0.01f, $"at {at} facing {turn}, looked at from {aside}");
                    n.tipped = Quaternion.Euler(0f, turn, 0f);
                    Assert.AreEqual(aside * Mathf.Deg2Rad * PersonLife.HeadShare, CrowdDrawn.Of(bake, n, eyes, false).headTurn, 0.01f, "on a deck");
                }
    }

    [Test]
    public void HalvesKeepWhatTheyAreGiven()
    {
        foreach (float v in new[] { 0f, 1f, -1f, 0.7071f, -0.0123f, 1.89f, 0.00002f, -3.5f }) Assert.AreEqual(v, CrowdBake.Whole(CrowdBake.Halved(v)), Mathf.Max(0.0006f * Mathf.Abs(v), 1e-6f));
    }

    [Test]
    public void ABuildIsSmallAndATownOfAHundredAndFiftyIsFewDraws()
    {
        var acting = new PersonActing(PeopleFiles.Moves);
        var meshes = new Dictionary<string, CrowdMesh>();
        foreach (var f in PeopleFiles.Frames.Keys) meshes[f] = new CrowdMesh(PeopleFiles.Shape(f));
        var bake = new CrowdBake(PeopleFiles.Frames["man"], acting);
        int points = bake.rows * meshes["man"].Vertices * 8;
        TestContext.Out.WriteLine($"a build: {bake.rows} frames of {bake.clips.Count} acts, {bake.Bytes / 1024} KB of bones; its points by the frame would be {points / 1048576} MB");
        Assert.Less(bake.Bytes, 1750000);
        Assert.Greater(points / bake.Bytes, 50);
        var metres = Enumerable.Range(0, 150).Select(i => 3f + 57f * Mathf.Sqrt(i / 149f)).ToList();
        var worn = Enumerable.Range(0, 150).Select(i => PeopleFiles.Frames.Keys.ElementAt(i % 16)).ToList();
        var bill = CrowdCost.Bill(metres, worn, meshes, 12000, 6800, bake.Bytes, 12);
        TestContext.Out.WriteLine($"a town of 150: {bill.whole} whole, {bill.baked} baked, {bill.plain} plain; {bill.draws} draws and {bill.shadowDraws} for shadows, {bill.vertices} points, {bill.triangles} triangles, {bill.bones} bones, {bill.bytes / 1048576} MB");
        Assert.LessOrEqual(bill.draws, 120);
        Assert.LessOrEqual(bill.vertices, 550000);
        Assert.LessOrEqual(bill.bytes, 27L * 1048576);
        Assert.LessOrEqual(bill.whole, CrowdCost.MostWhole);
    }

    [Test]
    public void AtLowDetailTheNearestTwoAreWholeAndEverybodyElseIsStillThemselves()
    {
        var metres = Enumerable.Range(0, 40).Select(i => 2f + i).ToList();
        List<CrowdLevel> full = CrowdCost.Levels(metres), low = CrowdCost.Levels(metres, true);
        Assert.AreEqual(CrowdCost.LowMostWhole, low.Count(l => l == CrowdLevel.Whole));
        Assert.AreEqual(10, full.Count(l => l == CrowdLevel.Whole));
        Assert.AreEqual(CrowdLevel.Baked, low[5]);
        foreach (var levels in new[] { full, low, CrowdCost.Levels(new[] { 60f, 149f }), CrowdCost.Levels(new[] { 60f, 149f }, true) })
        {
            Assert.IsFalse(levels.Contains(CrowdLevel.Plain), "nobody is a peg from the water");
            Assert.IsFalse(levels.Contains(CrowdLevel.None), "nobody seen at one detail is gone at another");
        }
    }

    [Test]
    public void ChildrenTakeAfterBothParents()
    {
        var rows = new PeopleRows(System.IO.File.ReadAllText(PeopleFiles.Shipped("people.txt")), System.IO.File.ReadAllText(PeopleFiles.Shipped("parts.txt")));
        PersonRow mother = PersonKin.Named(rows, "Fisher"), father = PersonKin.Named(rows, "Salt maker"), own = PersonKin.Named(rows, "Child 2");
        PersonRow one = PersonKin.ChildOf(own, mother, father, 5), two = PersonKin.ChildOf(own, mother, father, 6), again = PersonKin.ChildOf(own, mother, father, 5);
        Assert.AreEqual(one.face, again.face);
        Assert.AreNotEqual(one.face, two.face);
        foreach (var c in new[] { one, two })
        {
            Assert.That(c.skin.r, Is.InRange(System.Math.Min(mother.skin.r, father.skin.r), System.Math.Max(mother.skin.r, father.skin.r)));
            float To(PersonRow p) => Enumerable.Range(0, 16).Sum(i => Mathf.Abs(c.face[i] - p.face[i]));
            float strangers = rows.All.Where(p => p != mother && p != father).Average(To);
            Assert.Less((To(mother) + To(father)) * 0.5f, strangers);
        }
    }

    [Test]
    public void PeopleGraveAfterAStormAreStillDrawnFromTheirBake()
    {
        var bake = new CrowdBake(PeopleFiles.Frames["man"], new PersonActing(PeopleFiles.Moves));
        foreach (var a in PersonActs.All)
            Assert.AreEqual(bake.At(a, 0.7f).from, bake.At(PersonActs.Gravely(a), 0.7f).from);
    }

    [Test]
    public void OnceTheCardHasTheMovesOnlyTheNeckIsKept()
    {
        var bake = new CrowdBake(PeopleFiles.Frames["man"], new PersonActing(PeopleFiles.Moves));
        var neck = Enumerable.Range(0, bake.rows).Select(row => bake.Bone(row, PersonBones.Neck)).ToList();
        int bytes = bake.Bytes;
        bake.Handed();
        bake.Handed();
        Assert.IsNull(bake.halves);
        Assert.AreEqual(bytes, bake.Bytes);
        CollectionAssert.AreEqual(neck, Enumerable.Range(0, bake.rows).Select(row => bake.Bone(row, PersonBones.Neck)));
        Assert.Throws<System.InvalidOperationException>(() => bake.Bone(0, PersonBones.Neck + 1));
    }
}
