// The bird cliffs' painting, handed to the kit by the island maker, has its colour on the whole written down with the kit's own (PaintedMeans).
using NUnit.Framework;
using UnityEngine;

public class CliffFaceMeanTests
{
    [Test]
    public void ItIsWhatAveragingItGives()
    {
        RookeryFacePaint.Hand();
        var painting = KitPaintings.Of(CityLooks.BirdRock);
        var is_ = painting.Averaged();
        Assert.That(PaintedMeans.Of(painting), Is.Not.Null);
        var said = PaintedMeans.Of(painting).Value;
        Assert.That((Mathf.Abs(said.r - is_.r) < 1e-5f, Mathf.Abs(said.g - is_.g) < 1e-5f, Mathf.Abs(said.b - is_.b) < 1e-5f), Is.EqualTo((true, true, true)), $"{is_.r:R} {is_.g:R} {is_.b:R}");
    }
}
