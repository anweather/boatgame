// The islands' leaf sheets as numbers (#1709): every sheet has its eight pictures, each once, its bark or lone leaf in the cells that never thin; a corner lies in its own picture's cell; a kind of island has one sheet; and two sheets at most are held, the nearest islands', none changed over a small difference.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class IslandLeavesTests
{
    [Test]
    public void EverySheetHasEightPicturesEachOnce([Values] LeafSheet sheet)
    {
        var on = IslandLeaves.On(sheet);
        Assert.AreEqual(IslandLeaves.Cells, on.Length);
        Assert.AreEqual(on.Length, on.Distinct().Count());
        foreach (var p in on)
        {
            int cell = IslandLeaves.CellOf(sheet, p);
            if (p.ToString().EndsWith("Bark", StringComparison.Ordinal) || p == LeafPicture.Taro) Assert.GreaterOrEqual(cell, IslandLeaves.AloneFrom, p.ToString());
            var c = IslandLeaves.Corner(sheet, p, 0.5f, 0.5f, 1f, 0f);
            Vector2 at = c - new Vector2(Mathf.Floor(c.x), Mathf.Floor(c.y));
            Assert.AreEqual(cell, Mathf.FloorToInt(at.x * CutLeaves.Across) + CutLeaves.Across * Mathf.FloorToInt(at.y * CutLeaves.Down));
            foreach (float half in IslandLeaves.HalfWide(p)) Assert.That(half, Is.InRange(0.05f, 0.5f));
        }
    }

    [Test]
    public void EveryPictureIsOnSomeSheetAndEverySheetOnSomeIsland()
    {
        foreach (LeafPicture p in Enum.GetValues(typeof(LeafPicture))) Assert.IsTrue(Enum.GetValues(typeof(LeafSheet)).Cast<LeafSheet>().Any(s => IslandLeaves.Has(s, p)), p.ToString());
        var used = new[] { "pines", "jungle", "mangrove", "downs", "palms", "thorn", "dryreef" }.Select(IslandLeaves.Of).Append(LeafSheet.Forest).Append(IslandLeaves.Of(PlantFields.ConeBiome, true)).Append(IslandLeaves.Of(PlantFields.GiantBiome, true));
        CollectionAssert.AreEquivalent(Enum.GetValues(typeof(LeafSheet)), used.Select(s => s.Value));
        Assert.IsNull(IslandLeaves.Of("ice"));
    }

    [Test]
    public void TheTwoNearestAreHeldAndNotChangedOverALittle()
    {
        var held = new LeafSheetsHeld();
        Assert.IsTrue(held.Wants(LeafSheet.Fells, 900f, 0.0, out _));
        Assert.IsTrue(held.Wants(LeafSheet.Jungle, 1500f, 0.0, out _));
        Assert.IsFalse(held.Wants(LeafSheet.Dry, 1400f, 0.0, out var gone));
        Assert.IsNull(gone);
        Assert.IsTrue(held.Wants(LeafSheet.Dry, 500f, 0.1, out gone));
        Assert.AreEqual(LeafSheet.Jungle, gone);
        Assert.IsFalse(held.Wants(LeafSheet.Jungle, 1500f, 0.2, out _));
        Assert.AreEqual(LeafSheetsHeld.Most, held.Count);
    }

    [Test]
    public void OneNoLongerDrawnGivesWay()
    {
        var held = new LeafSheetsHeld();
        held.Wants(LeafSheet.Fells, 10f, 0.0, out _);
        held.Wants(LeafSheet.Jungle, 2000f, 9.0, out _);
        Assert.IsTrue(held.Wants(LeafSheet.Dry, 2500f, 9.0, out var gone));
        Assert.AreEqual(LeafSheet.Fells, gone);
    }

    [Test]
    public void TwoIslandsOfOneSheetHoldItByTheNearer()
    {
        var held = new LeafSheetsHeld();
        held.Wants(LeafSheet.Fells, 100f, 1.0, out _);
        held.Wants(LeafSheet.Fells, 2400f, 1.0, out _);
        held.Wants(LeafSheet.Jungle, 200f, 1.0, out _);
        Assert.IsTrue(held.Wants(LeafSheet.Dry, 90f, 1.0, out var gone));
        Assert.AreEqual(LeafSheet.Jungle, gone);
    }
}
