// What the raft's and the ship's new surfaces are painted with (#1709): each painting is even enough to repeat, keeps its look's colour, is made quickly, and every point laid on wood, line, leaf or mat falls on the painting's own part.
using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class AboardPaintTests
{
    static readonly string[] Aboard = { CityLooks.LaidLine, CityLooks.RaftLog, CityLooks.RaftLogWet, CityLooks.RaftPole, CityLooks.RoofLeaf, CityLooks.RoofHem, CityLooks.RoofThatch, CityLooks.RoofUnder, CityLooks.SplitFish, CityLooks.RaftMat, CityLooks.RaftMatWorn, CityLooks.ThrownClay, CityLooks.SackCloth, CityLooks.WrapRed, CityLooks.WrapBlue, CityLooks.WaterCask, CityLooks.DeckWood, CityLooks.DeckWoodTrod };

    static float Light(Color c) => 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;

    [Test]
    public void EachIsPaintedAndNowhereBlackOrWhite([ValueSource(nameof(Aboard))] string look)
    {
        var p = KitPaintings.Of(look);
        Assert.IsNotNull(p, look);
        var pixels = p.Pixels();
        TestContext.Out?.WriteLine($"{look}: {p.width} by {p.height}, mean {p.Mean}");
        Assert.That(pixels.All(c => float.IsFinite(c.r + c.g + c.b)), look);
        float light = pixels.Average(c => Light(c));
        Assert.That(light, Is.InRange(0.08f, 0.8f), look);
        Assert.That(pixels.Count(c => Light(c) < 0.02f) / (float)pixels.Length, Is.LessThan(0.02f), $"{look} has black holes");
    }

    [Test]
    public void AWetLogIsDarkerThanADryOneAndTheTroddenDeckPaler()
    {
        Assert.Less(Light(KitMesh.ColourOf(CityLooks.RaftLogWet)), Light(KitMesh.ColourOf(CityLooks.RaftLog)));
        Assert.Greater(Light(KitMesh.ColourOf(CityLooks.DeckWoodTrod)), Light(KitMesh.ColourOf(CityLooks.DeckWood)));
    }

    [Test]
    public void WoodsSidesAndEndsKeepToTheirOwnPartsOfThePainting()
    {
        for (int key = 0; key < 200; key++)
        {
            for (float along = 0f; along <= 4.5f; along += 0.5f) Assert.That(AboardPaint.OnWood(key * 0.1f, 0.15f, along, 4.5f, key).y, Is.InRange(0f, AboardPaint.SideTo));
            for (float a = 0f; a < 6.3f; a += 0.4f) Assert.That(AboardPaint.OnEnd(0.95f * Mathf.Cos(a), 0.95f * Mathf.Sin(a), key).y, Is.InRange(AboardPaint.EndsFrom, 1f));
        }
    }

    [Test]
    public void GrainMeetsItselfRoundAPole() =>
        Assert.That((AboardPaint.OnWood(0f, 0.1f, 1f, 2f, 3) - AboardPaint.OnWood(2f * Mathf.PI, 0.1f, 1f, 2f, 3)).magnitude, Is.LessThan(1e-3f));

    [Test]
    public void ALinesTurnsRunOnAndLieAsSteeplyWhateverItsThickness()
    {
        float thin = AboardPaint.OnLine(0f, 1f, 0.02f).x, thick = AboardPaint.OnLine(0f, 2f, 0.04f).x;
        Assert.That(thin, Is.EqualTo(thick).Within(1e-4f));
    }

    [Test]
    public void PaintedAheadIsThePaintingAndATownsWarmingLeavesItAlone()
    {
        var p = KitPaintings.Of(CityLooks.LaidLine);
        var plain = p.Pixels();
        p.Ahead();
        Assert.That(p.Pixels(), Is.EqualTo(plain));
        Assert.That(Aboard.All(KitPaintings.OnlyAboard));
        Assert.That(KitPaintings.OnlyAboard(CityLooks.DeadCoral), Is.False);
    }
}
