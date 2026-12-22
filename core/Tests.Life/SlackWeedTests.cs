// Slack weed (#1324, SlackWeedField): its thickness by distance from the belts' edge as the experiment's README says; as many rows, fronds, coconuts and planks a square kilometre as that thickness asks; none 2.6 km out; rows along the belt's wind, each a line of clumps as long as the row; the same pieces whoever asks and wherever the eye came from; no seam at the world's.
using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class SlackWeedTests
{
    const int Seed = 1;

    static readonly WindBelts Belts = new(Seed);

    static Vector2 FromTheEdge(float x, float away) => new(x, 6338f + Belts.Edge(x) - Belts.Edge(0f) - away);

    static List<AdriftPiece> Seen(SlackWeedField field, Vector2 eye)
    {
        var pieces = new List<AdriftPiece>();
        field.Near(eye, pieces);
        return pieces;
    }

    [Test]
    public void ItThickensTowardTheEdgeAsTheExperimentMeasured()
    {
        var field = new SlackWeedField(Seed, Belts);
        foreach (var (away, thick) in new[] { (2500f, 0f), (2000f, 0.10f), (1500f, 0.35f), (1000f, 0.65f), (500f, 0.90f), (250f, 0.97f), (0f, 1f) })
            Assert.AreEqual(thick, field.Thickness(FromTheEdge(0f, away)), 0.006f, $"{away} m from the edge");
    }

    [Test]
    public void AsManyOfEachLieThereAsTheThicknessAsks()
    {
        var field = new SlackWeedField(Seed, Belts);
        var laid = new List<AdriftPiece>();
        const int columns = 450, rows = 40;
        int middle = Mathf.FloorToInt(6338f / SlackWeedField.Cell);
        for (int i = -columns / 2; i < columns / 2; i++)
            for (int j = middle - rows; j <= middle + rows; j++) field.Lay(i, j, laid);
        foreach (var (near, far) in new[] { (0f, 500f), (500f, 1000f), (1000f, 1500f), (1500f, 2000f), (2000f, 2500f) })
        {
            float area = 2f * (far - near) * columns * SlackWeedField.Cell / 1e6f, thick = 0f;
            for (int k = 0; k < 20; k++) thick += SlackWeedField.Profile(Mathf.Lerp(near, far, (k + 0.5f) / 20f)) / 20f;
            var here = laid.Where(p => Belts.FromEdge(p.at) >= near && Belts.FromEdge(p.at) < far && Mathf.Abs(p.at.y - FromTheEdge(p.at.x, 0f).y) < 3000f).ToList();
            foreach (var kind in SlackWeedField.Kinds)
            {
                float expected = kind.perKm2 * thick * area, count = here.Count(p => p.kind == kind.kind);
                TestContext.Out?.WriteLine($"{near:0} to {far:0} m, {kind.kind.name}: {count / area:0.00} a km2, asked {kind.perKm2 * thick:0.00}");
                Assert.AreEqual(expected, count, 4f * Mathf.Sqrt(expected) + 2f, $"{kind.kind.name} {near} to {far} m from the edge");
            }
        }
        Assert.IsFalse(laid.Any(p => Belts.FromEdge(p.at) > WindBelts.Slack + SlackWeedField.Fades), "none past where it fades out");
    }

    [Test]
    public void ItIsMoreAndMoreOnTheWayIn()
    {
        var field = new SlackWeedField(Seed, Belts);
        var counts = new[] { 4500f, 2500f, 1500f, 0f }.Select(away => Seen(field, FromTheEdge(0f, away)).Count).ToArray();
        TestContext.Out?.WriteLine($"pieces within reach 4.5, 2.5, 1.5 and 0 km from the edge: {string.Join(", ", counts)}");
        Assert.AreEqual(0, counts[0]);
        Assert.That(counts, Is.Ordered);
        Assert.Greater(counts[3], 2 * counts[1]);
    }

    [Test]
    public void ItsRowsLieAlongTheWindAndTheirClumpsMakeThemUp()
    {
        var field = new SlackWeedField(Seed, Belts);
        var laid = new List<AdriftPiece>();
        int middle = Mathf.FloorToInt(6338f / SlackWeedField.Cell);
        for (int i = -40; i < 40; i++) field.Lay(i, middle - 3, laid);
        var rows = laid.Where(p => p.kind == AdriftKind.Weed).ToList();
        Assert.Greater(rows.Count, 5);
        foreach (var row in rows)
        {
            Assert.GreaterOrEqual(Mathf.Abs(Vector2.Dot(row.Along, Belts.BeltWind(row.at).normalized)), Mathf.Cos(15.1f * Mathf.Deg2Rad));
            var clumps = new List<AdriftPiece>();
            SlackWeedField.Clumps(row, clumps);
            Assert.AreEqual(row.length, clumps.Sum(c => c.length), row.length * 0.2f);
            foreach (var clump in clumps) Assert.LessOrEqual((clump.at - row.at).magnitude, 0.5f * row.length + row.width);
        }
    }

    [Test]
    public void TwoAsksGiveTheSamePiecesWhereverTheEyeCameFrom()
    {
        var eye = FromTheEdge(0f, 300f);
        var travelled = new SlackWeedField(Seed, new WindBelts(Seed));
        Seen(travelled, FromTheEdge(5000f, 0f));
        var one = Seen(new SlackWeedField(Seed, Belts), eye);
        Assert.Greater(one.Count, 100);
        CollectionAssert.AreEqual(one, Seen(travelled, eye));
        foreach (var piece in one) Assert.LessOrEqual((piece.at - eye).magnitude, SlackWeedField.Within);
    }

    [Test]
    public void TheWorldsSeamDoesNotBreakIt()
    {
        var field = new SlackWeedField(Seed, Belts);
        var eastern = Seen(field, new Vector2(World.East - 10f, FromTheEdge(World.East - 10f, 0f).y));
        var western = Seen(field, new Vector2(World.West - 10f, FromTheEdge(World.East - 10f, 0f).y));
        Assert.Greater(eastern.Count(p => p.at.x > World.East), 20);
        Assert.AreEqual(eastern.Count, western.Count, 2f);
    }

    [Test]
    public void WhatItCosts()
    {
        var field = new SlackWeedField(Seed, Belts);
        var pieces = new List<AdriftPiece>();
        var eye = FromTheEdge(0f, 0f);
        const int frames = 200;
        double first = LandLitterTests.Ms(() => field.Near(eye, pieces));
        double near = LandLitterTests.Ms(() => { for (int f = 0; f < frames; f++) { pieces.Clear(); field.Near(eye, pieces); } }) / frames;
        TestContext.Out?.WriteLine($"weed at the edge: {pieces.Count} pieces; a new cell {first:0.00} ms, a frame's ask {near:0.0000} ms");
        Assert.Greater(pieces.Count, 0);
    }
}
