// What the finest skin of a broken cliff is told of its edges (711, CliffEdges): the triangles stay as many and as they lay, a block's three faces at a corner know each other, flat ground and inner corners are told of nothing, neighbours agree how deep the wear is, and the record lies as Unity lays it.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using NUnit.Framework;
using UnityEngine;

[Parallelizable(ParallelScope.All)]
public sealed class CliffEdgesTests
{
    static (CliffPiece.Corner[] corners, int[] tris) Block(Vector3 size, bool insideOut = false)
    {
        var corners = Enumerable.Range(0, 8).Select(k => new CliffPiece.Corner { at = new Vector3((k & 1) * size.x, (k >> 1 & 1) * size.y, (k >> 2) * size.z), way = CliffPiece.Packed(Vector3.up), look = new Color32((byte)k, 0, 0, 0) }).ToArray();
        var tris = new List<int>();
        foreach (var q in new[] { new[] { 0, 2, 3, 1 }, new[] { 4, 5, 7, 6 }, new[] { 0, 1, 5, 4 }, new[] { 2, 6, 7, 3 }, new[] { 0, 4, 6, 2 }, new[] { 1, 3, 7, 5 } })
            tris.AddRange(insideOut ? new[] { q[0], q[2], q[1], q[0], q[3], q[2] } : new[] { q[0], q[1], q[2], q[0], q[2], q[3] });
        return (corners, tris.ToArray());
    }

    static CliffPlane[] PlanesOf(CliffWornCorner c) => new[] { c.first, c.second, c.third, c.fourth };

    static Vector3 WayOf(CliffWornCorner[] c, ushort[] t, int f) => Vector3.Cross(c[t[f + 1]].at - c[t[f]].at, c[t[f + 2]].at - c[t[f]].at).normalized;

    [Test]
    public void TheRecordLiesAsUnityLaysIt()
    {
        static int At(string field) => (int)Marshal.OffsetOf<CliffWornCorner>(field);
        Assert.That(new[] { At("at"), At("first"), At("look"), At("way"), At("second"), At("third"), At("fourth"), Marshal.SizeOf<CliffWornCorner>() }, Is.EqualTo(new[] { 0, 12, 20, 24, 28, 36, 44, CliffWornCorner.Bytes }));
    }

    [Test]
    public void AFaceOfABlockKnowsTheFacesRoundItAndNoOther()
    {
        var (corners, tris) = Block(new Vector3(2f, 1.5f, 2.5f));
        var (worn, turned) = CliffEdges.Of(corners, tris, tris.Length);
        for (int f = 0; f < turned.Length; f += 3)
        {
            var mine = WayOf(worn, turned, f);
            var told = PlanesOf(worn[turned[f]]).Where(p => p.WideSeen > 0f).ToArray();
            Assert.That(told.Length, Is.EqualTo(4));
            foreach (var p in told)
            {
                Assert.That(Mathf.Abs(Vector3.Dot(p.Way, mine)), Is.LessThan(1e-3f));
                for (int c = 0; c < 3; c++) Assert.That(Vector3.Dot(p.Way, worn[turned[f + c]].at - worn[turned[f]].at) - p.off / 32767f * CliffPlane.Farthest, Is.LessThan(2e-3f));
            }
        }
    }

    [Test]
    public void TheHollowSideOfABlockIsToldOfNothing()
    {
        var (corners, tris) = Block(Vector3.one * 2f, true);
        Assert.That(CliffEdges.Of(corners, tris, tris.Length).corners.SelectMany(PlanesOf).All(p => p.WideSeen == 0f));
    }

    [Test]
    public void ASliverFoldedFlatOntoItsFaceIsNoEdge()
    {
        var corners = new[] { new Vector3(0f, 0f, 0f), new Vector3(0f, 0f, 2f), new Vector3(2f, 0f, 0f), new Vector3(1.4f, -0.01f, 0.3f) }.Select(p => new CliffPiece.Corner { at = p }).ToArray();
        Assert.That(CliffEdges.Of(corners, new[] { 0, 1, 2, 2, 1, 3 }, 6).corners.SelectMany(PlanesOf).All(p => p.wide == 0));
    }

    [Test]
    public void TheTrianglesStayAsTheyWereAndEachHasItsPlanesOnACornerOfItsOwn()
    {
        var (corners, tris) = Block(new Vector3(2f, 1.5f, 2.5f));
        var (worn, turned) = CliffEdges.Of(corners, tris, tris.Length);
        Assert.That(turned.Length, Is.EqualTo(tris.Length));
        for (int f = 0; f < tris.Length; f += 3)
        {
            var now = Enumerable.Range(0, 3).Select(c => worn[turned[f + c]].at).ToArray();
            var was = Enumerable.Range(0, 3).Select(c => corners[tris[f + c]].at).ToArray();
            Assert.That(Enumerable.Range(0, 3).Any(s => Enumerable.Range(0, 3).All(c => now[(c + s) % 3] == was[c])), "turned, never turned over");
        }
        Assert.That(Enumerable.Range(0, turned.Length / 3).Select(f => turned[3 * f]).Distinct().Count(), Is.EqualTo(turned.Length / 3));
    }

    [Test]
    public void OnlyAStoneClosedAllRoundIsNotSkin()
    {
        var (corners, tris) = Block(new Vector3(2f, 1.5f, 2.5f));
        Assert.That(CliffEdges.Of(corners, tris, tris.Length).corners.All(c => c.fourth.wide >= 0));
        int[] open = tris.Skip(6).ToArray();
        var (worn, turned) = CliffEdges.Of(corners, open, open.Length);
        for (int f = 0; f < turned.Length; f += 3) Assert.That(worn[turned[f]].fourth.wide, Is.EqualTo(-1));
    }

    [Test]
    public void WhatHangsBeyondTheSkinIsToldOfNothing()
    {
        var (corners, tris) = Block(Vector3.one * 2f);
        var (worn, turned) = CliffEdges.Of(corners, tris, 0);
        Assert.That(worn.SelectMany(PlanesOf).All(p => p.wide == 0) && turned.Select(t => (int)t).SequenceEqual(tris));
    }

    [Test]
    public void APlaneIsReadAsItWasTold()
    {
        for (int k = 0; k < 400; k++)
        {
            float U(int s) => Seeded.Unit(711, k, s) * 2f - 1f;
            var way = new Vector3(U(1), U(2), U(3)).normalized;
            float off = U(4) * 8f, wide = 0.07f + 0.07f * U(5);
            var p = CliffPlane.Of(way, off, wide, 0.1f * U(6));
            Assert.That((p.Way - way).magnitude, Is.LessThan(2e-4f));
            Assert.That(p.off / 32767f * CliffPlane.Farthest, Is.EqualTo(off).Within(5e-4f));
            Assert.That(p.WideSeen, Is.EqualTo(wide).Within(1.1e-3f));
            Assert.That(p.wide, Is.GreaterThan(0));
        }
        Assert.That(CliffPlane.Skin.wide, Is.LessThan(0));
        Assert.That(default(CliffPlane).WideSeen, Is.Zero);
    }

    [Test]
    public void TheShaderReadsByTheSameNumbers()
    {
        string shader = File.ReadAllText(Path.Combine(RepoRoot(), "unity/Assets/Boat/Scripts/Land/Shaders/WornRock.hlsl"));
        foreach (var (name, value) in new[] { ("EdgeReaches", CliffEdges.Reaches), ("PlaneFarthest", CliffPlane.Farthest), ("PlaneWidest", CliffPlane.Widest), ("PlaneSteepest", CliffPlane.Steepest), ("EdgeWidest", CliffEdges.Wide), ("Broken", CliffEdges.Broken) })
            Assert.That(shader, Does.Match($@"\b{name} = {value.ToString(System.Globalization.CultureInfo.InvariantCulture)}(\.0)?[,;]"), name);
    }

    static string RepoRoot()
    {
        string at = TestContext.CurrentContext.TestDirectory;
        while (!Directory.Exists(Path.Combine(at, "unity/Assets"))) at = Path.GetDirectoryName(at);
        return at;
    }
}
